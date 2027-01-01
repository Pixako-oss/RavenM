using HarmonyLib;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Steamworks;
using UnityEngine;

namespace RavenM
{
    /// <summary>
    /// The host decides when a match is over and who has won. Everyone else would have to find out on their own, which
    /// fails as soon as their soldiers or points differ a little.
    /// </summary>
    public static class MatchEnd
    {
        // Also reaches someone who was still loading. The host stays for a few seconds longer than this.
        private const float RESEND_TIME = 10f;
        private const float RESEND_INTERVAL = 1f;

        private static VictoryUi endedMatch;
        private static int winner;
        private static float resendUntil;
        private static float nextSend;

        private static bool isApplying;
        private static bool hostContinues;

        private static bool IsGuest => IngameNetManager.instance.IsClient && !IngameNetManager.instance.IsHost;

        /// <summary>
        /// Is this a match that only the host may end? The other modes have their own way, or are made by scripts.
        /// </summary>
        public static bool IsWaitingForHost => IsGuest && !isApplying
            && (GameModeBase.activeGameMode is BattleMode || GameModeBase.activeGameMode is DominationMode
                || GameModeBase.activeGameMode is PointMatch || GameModeBase.activeGameMode is SkirmishMode);

        /// <summary>
        /// The option for battles without an end. That of the host counts for everyone.
        /// </summary>
        public static bool IsNeverending(OptionToggle.Id id) => isApplying ? hostContinues : Options.GetToggle(id);

        public static void BeforeEnd(ref bool allowContinueBattle)
        {
            if (isApplying)
                allowContinueBattle = hostContinues;
        }

        public static void OnEnded(int winningTeam)
        {
            if (!IngameNetManager.instance.IsHost)
                return;

            endedMatch = VictoryUi.instance;
            winner = winningTeam;
            resendUntil = Time.unscaledTime + RESEND_TIME;
            Plugin.logger.LogInfo($"The match is over, team {winner} won.");
            Send();
        }

        /// <summary>
        /// Called regularly on the host.
        /// </summary>
        public static void Update()
        {
            if (endedMatch != null && endedMatch == VictoryUi.instance && Time.unscaledTime >= nextSend && Time.unscaledTime < resendUntil)
                Send();
        }

        private static void Send()
        {
            nextSend = Time.unscaledTime + RESEND_INTERVAL;

            using var stream = new MemoryStream();
            using (var writer = new ProtocolWriter(stream))
            {
                writer.Write(winner);
                writer.Write(!GameManager.gameOver);
            }
            IngameNetManager.instance.SendPacketToServer(stream.ToArray(), PacketType.MatchEnd, Constants.k_nSteamNetworkingSend_Reliable);
        }

        public static void Receive(ProtocolReader reader)
        {
            int winningTeam = reader.ReadInt32();
            bool continues = reader.ReadBoolean();

            if (!IsGuest || VictoryUi.instance == null || VictoryUi.GameHasEnded() || GameModeBase.activeGameMode == null)
                return;

            Plugin.logger.LogInfo($"The host ended the match, team {winningTeam} won.");

            bool isHostOnly = IsWaitingForHost;
            hostContinues = continues;
            isApplying = true;
            try
            {
                if (isHostOnly)
                    GameModeBase.activeGameMode.Win(winningTeam);
                else
                    VictoryUi.EndGame(winningTeam);
            }
            finally
            {
                isApplying = false;
            }
        }
    }

    [HarmonyPatch(typeof(VictoryUi), nameof(VictoryUi.EndGame))]
    public class MatchEndPatch
    {
        static bool Prefix(ref bool allowContinueBattle, out bool __state)
        {
            __state = VictoryUi.GameHasEnded();
            if (MatchEnd.IsWaitingForHost)
                return false;

            MatchEnd.BeforeEnd(ref allowContinueBattle);
            return true;
        }

        static void Postfix(int winner, bool __state)
        {
            if (!__state && VictoryUi.GameHasEnded())
                MatchEnd.OnEnded(winner);
        }

        static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            return instructions.MethodReplacer(AccessTools.Method(typeof(Options), nameof(Options.GetToggle)),
                AccessTools.Method(typeof(MatchEnd), nameof(MatchEnd.IsNeverending)));
        }
    }

    /// <summary>
    /// These also store the result after the end of the match. Skirmish has its own patch.
    /// </summary>
    [HarmonyPatch]
    public class MatchWinPatch
    {
        static IEnumerable<MethodBase> TargetMethods()
        {
            yield return AccessTools.DeclaredMethod(typeof(GameModeBase), nameof(GameModeBase.Win));
            yield return AccessTools.DeclaredMethod(typeof(BattleMode), nameof(BattleMode.Win));
            yield return AccessTools.DeclaredMethod(typeof(DominationMode), nameof(DominationMode.Win));
        }

        static bool Prefix() => !MatchEnd.IsWaitingForHost;
    }
}

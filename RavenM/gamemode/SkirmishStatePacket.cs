using HarmonyLib;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Reflection.Emit;
using UnityEngine;

namespace RavenM
{
    [HarmonyPatch(typeof(SkirmishMode), "SpawnReinforcementWave")]
    public class SkirmishWavePatch
    {
        public static bool CanSpawnWave = false;

        static bool Prefix()
        {
            // A wave that lands after the end would black out the victory camera and spawn the player into it.
            if (GameManager.gameOver)
                return false;

            if (!IngameNetManager.instance.IsClient || IngameNetManager.instance.IsHost)
                return true;

            return CanSpawnWave;
        }
    }

    [HarmonyPatch(typeof(SkirmishMode), "PlayerTakeOverBot", MethodType.Enumerator)]
    public class SkirmishDontTakeOverPlayerPatch {
        static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            foreach (var instruction in instructions)
            {
                if (instruction.opcode == OpCodes.Call && (MethodInfo)instruction.operand == typeof(ActorManager).GetMethod("AliveActorsOnTeam", BindingFlags.Public | BindingFlags.Static))
                {
                    instruction.operand = typeof(SkirmishDontTakeOverPlayerPatch).GetMethod("AliveActorsDetour", BindingFlags.NonPublic | BindingFlags.Static);
                }

                yield return instruction;
            }
        }

        static List<Actor> AliveActorsDetour(int team)
        {
            List<Actor> output = new List<Actor>();

            // Already back in the battle, so there is nobody to take over. The game fades in again for an empty list.
            if (LocalPlayer.actor != null && !LocalPlayer.actor.dead)
                return output;

            foreach (var actor in ActorManager.AliveActorsOnTeam(team)) {
                // The game casts every controller to this type while the screen is black, and any other one would
                // stop the sequence there.
                if (actor == null || !(actor.controller is AiActorController))
                    continue;

                var controller = actor.controller as NetActorController;

                if (controller == null || (controller.Flags & (int)ActorStateFlags.AiControlled) != 0)
                    output.Add(actor);
            }
            return output;
        }
    }

    /// <summary>
    /// A dead player's screen fades to black before they take over a bot. The game stops that sequence when the match
    /// ends, but doesn't fade in again, so the screen can stay black.
    /// </summary>
    [HarmonyPatch(typeof(SkirmishMode), nameof(SkirmishMode.Win))]
    public class SkirmishEndPatch
    {
        private static readonly FieldInfo takeOverCoroutine = AccessTools.Field(typeof(SkirmishMode), "takeOverCoroutine");
        private static readonly FieldInfo takeOverTarget = AccessTools.Field(typeof(SkirmishMode), "takeOverTarget");
        private static readonly FieldInfo takeOverTargetAction = AccessTools.Field(typeof(SkirmishMode), "takeOverTargetAction");
        private static readonly FieldInfo spawningReinforcements = AccessTools.Field(typeof(SkirmishMode), "spawningReinforcements");
        private static readonly MethodInfo playerTakeOverBot = AccessTools.Method(typeof(SkirmishMode), "PlayerTakeOverBot");

        static bool Prefix(SkirmishMode __instance, out bool __state)
        {
            __state = false;
            if (MatchEnd.IsWaitingForHost)
                return false;

            __state = takeOverCoroutine.GetValue(__instance) != null
                && LocalPlayer.actor != null && LocalPlayer.actor.dead;
            return true;
        }

        static void Postfix(SkirmishMode __instance, bool __state)
        {
            // Nothing that is still running may fade out or move the camera during the victory animation.
            if (GameManager.gameOver)
            {
                __instance.StopAllCoroutines();
                // Otherwise a player who dies now still gets the camera of the wave that was just stopped.
                var spawning = (bool[])spawningReinforcements.GetValue(__instance);
                spawning[0] = spawning[1] = false;
            }

            if (!__state)
                return;

            var target = takeOverTarget.GetValue(__instance) as Actor;
            if (target != null)
                target.isInvulnerable = false;

            var action = (TimedAction)takeOverTargetAction.GetValue(__instance);
            action.Stop();
            takeOverTargetAction.SetValue(__instance, action);

            // The victory animation fades in on its own.
            if (GameManager.gameOver)
                return;

            Plugin.logger.LogInfo("The battle goes on after the end of the match, taking over a bot again.");
            FpsActorController.ReleaseThirdPersonCameraControl();
            EffectUi.FadeIn(EffectUi.FadeType.FullScreen, 0.5f, Color.black);
            __instance.StartCoroutine(TakeOverAgain(__instance));
        }

        private static IEnumerator TakeOverAgain(SkirmishMode skirmish)
        {
            // The game may start the sequence itself right after this.
            yield return null;

            if (takeOverCoroutine.GetValue(skirmish) == null && LocalPlayer.actor != null && LocalPlayer.actor.dead)
                takeOverCoroutine.SetValue(skirmish, skirmish.StartCoroutine((IEnumerator)playerTakeOverBot.Invoke(skirmish, null)));
        }
    }

    /// <summary>
    /// The game only counts the soldiers again when one dies or a wave lands. Clients get theirs from the host one by
    /// one after that, so they show the numbers of the host instead.
    /// </summary>
    [HarmonyPatch(typeof(SkirmishMode), "UpdateActorUI")]
    public class SkirmishSoldierCountPatch
    {
        private static SkirmishMode currentSkirmish;
        private static int[] hostCount;

        public static void SetHostCount(SkirmishMode skirmish, int[] count)
        {
            currentSkirmish = skirmish;
            hostCount = count;
            Show(skirmish);
        }

        static void Postfix(SkirmishMode __instance)
        {
            if (!IngameNetManager.instance.IsClient || IngameNetManager.instance.IsHost)
                return;

            // Numbers of an earlier match.
            if (hostCount == null || currentSkirmish != __instance)
                return;

            Show(__instance);
        }

        private static void Show(SkirmishMode skirmish)
        {
            skirmish.blueInfantry.text = hostCount[0].ToString();
            skirmish.redInfantry.text = hostCount[1].ToString();
        }
    }

    public class SkirmishStatePacket
    {
        public float Domination;

        public bool[] SpawningReinforcements;

        public int[] WavesRemaining;

        public int[] SpawnPointOwners;

        public int TimeToDominate;

        public int[] AliveSoldiers;
    }
}

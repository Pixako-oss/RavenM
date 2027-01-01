using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using HarmonyLib;
using Ravenfield.Campaign;
using Ravenfield.Configuration;
using RavenM.Conquest;
using Steamworks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RavenM
{
    /// <summary>
    /// The Instant Action page takes over the settings of the last match. Those of a campaign battle don't belong there.
    /// </summary>
    [HarmonyPatch(typeof(InstantActionConfigMenu), "Start")]
    public class RestoreMenuSettingsPatch
    {
        static void Prefix()
        {
            CampaignBattle.RestoreMenuSettings();
        }
    }

    /// <summary>
    /// Runs the battles of the host's campaign as RavenM matches.
    /// Only the host has the campaign itself. Everyone else waits in the lobby while the host is on
    /// the campaign board, joins each battle, and comes back to the lobby when it ends.
    /// </summary>
    public static class CampaignBattle
    {
        public const string LOBBYDATA_STATE = "campaign";
        public const string LOBBYDATA_STATE_NONE = "";
        public const string LOBBYDATA_STATE_BOARD = "board";
        public const string LOBBYDATA_STATE_BATTLE = "battle";
        public const string LOBBYDATA_BATTLE_HEADER = "campaignBattle";
        public const string LOBBYDATA_BATTLE_CHUNK = "campaignBattle_";
        private const string MESSAGE_REQUEST = "campaignBattleRequest:";
        private const string MESSAGE_DATA = "campaignBattleData:";

        /// <summary>
        /// Does this client fight against the host? Chosen by the player in the lobby menu.
        /// </summary>
        public static bool fightAgainstHost = false;

        /// <summary>
        /// The battle that waits for everyone to finish loading. Host only.
        /// </summary>
        private static MapEntryData pendingEntry;
        private static GameModeParameters pendingParameters;

        // The battle that could not be started here, so that we only report it once.
        private static string failedMatchId = string.Empty;

        public static bool HasPendingStart => pendingEntry != null;

        /// <summary>
        /// Is the host's campaign running, from the lobby's point of view?
        /// </summary>
        public static bool IsLobbyInCampaign => LobbySystem.instance.GetLobbyData(LOBBYDATA_STATE) != LOBBYDATA_STATE_NONE;

        /// <summary>
        /// Is this level part of the campaign but not a battle, such as the board or a cutscene?
        /// `CampaignState.IsInLobbyScene()` can't tell, as it still sees the previous map while a level is starting.
        /// </summary>
        public static bool IsNonBattleLevel(MapEntryData entry)
        {
            if (!CampaignState.HasActiveCampaign())
                return false;

            return entry.isNoGameplayScene
                || string.Equals(entry.sceneName, CampaignState.GetActiveCampaign().lobbyScene.sceneName, StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsOnBoard()
        {
            return BoardGame.IsOnBoard
                || CampaignState.HasActiveCampaign() && GameManager.IsIngame(out bool isNoGameplayScene) && isNoGameplayScene;
        }

        #region Menu settings

        /// <summary>
        /// The menu is only shown for a moment, as the next level is already loading.
        /// </summary>
        public static bool isLevelStarting = false;

        private static GameModeParameters menuParameters;
        private static MapEntryData menuMap;

        /// <summary>
        /// Keep what is set up on the Instant Action page. Has to run before a battle starts from the menu.
        /// </summary>
        public static void RememberMenuSettings()
        {
            var menu = InstantActionConfigMenu.instance;
            // The settings from before the first of several battles may still be waiting.
            if (menuParameters != null || menu == null || menu.selectedGameMode == null)
                return;

            var fields = Traverse.Create(menu);
            int Number(string field, int fallback) => int.TryParse(fields.Field(field).GetValue<TMP_InputField>().text, out int value) ? value : fallback;

            var parameters = new GameModeParameters
            {
                gameMode = menu.selectedGameMode,
                configuration = menu.gameModeConfiguration,
                nightMode = fields.Field("nightToggle").GetValue<Toggle>().isOn,
                configFlags = fields.Field("configFlagsToggle").GetValue<Toggle>().isOn,
                playerTeam = fields.Field("playerTeamDD").GetValue<TMP_Dropdown>().value,
            };
            if (parameters.playerTeam > 1)
                parameters.playerTeam = GameManager.SPECTATOR_TEAM;
            parameters.configuration.SetInt(ConfigurationData.ID_TEAM_COUNT_BLUE, Number("botAmountEagleIF", 25));
            parameters.configuration.SetInt(ConfigurationData.ID_TEAM_COUNT_RED, Number("botAmountRavenIF", 25));
            parameters.configuration.SetFloat(ConfigurationData.ID_RESPAWN_TIME, Number("respawnTimeIF", 5));
            parameters.configuration.SetDropdown(ConfigurationData.ID_GAME_LENGTH, fields.Field("gameLengthDD").GetValue<TMP_Dropdown>().value);

            menuMap = fields.Field("selectedMap").GetValue<MapEntryData>();
            menuParameters = menuMap != null ? parameters : null;
        }

        public static void RestoreMenuSettings()
        {
            if (menuParameters == null || isLevelStarting)
                return;

            GameManager.instance.hasNonDefaultGameModeParameters = true;
            GameManager.instance.gameModeParameters = menuParameters;
            GameManager.instance.lastMapEntry = menuMap;
            menuParameters = null;
            menuMap = null;
        }

        #endregion

        #region Host

        /// <summary>
        /// The host is going to the campaign board, so the current battle is over.
        /// </summary>
        public static void OnEnterBoard()
        {
            var lobby = LobbySystem.instance;

            ClearPendingStart();
            StopSharing();
            CampaignBoardSync.Close();
            lobby.SetLobbyDataDedup("started", "false");
            lobby.SetLobbyDataDedup(LOBBYDATA_STATE, LOBBYDATA_STATE_BOARD);
            SteamMatchmaking.SetLobbyMemberData(lobby.ActualLobbyID, "ready", "no");

            IngameNetManager.instance.CloseMatch("the campaign board is loading");
        }

        public static void WaitForMembers(MapEntryData entry, GameModeParameters parameters)
        {
            Plugin.logger.LogInfo("Campaign battle is waiting for all members to load.");
            pendingEntry = entry;
            pendingParameters = parameters;
        }

        public static void ClearPendingStart()
        {
            pendingEntry = null;
            pendingParameters = null;
            LobbySystem.instance.IntentionToStart = false;
        }

        /// <summary>
        /// The campaign script has already committed to the battle at this point, so it can only be delayed
        /// and not cancelled.
        /// </summary>
        public static void UpdatePendingStart()
        {
            if (!HasPendingStart)
                return;

            var lobby = LobbySystem.instance;
            if (lobby.InLobby && !lobby.HasCommittedToStart && !lobby.AreAllMembersLoaded())
                return;

            var entry = pendingEntry;
            var parameters = pendingParameters;
            ClearPendingStart();
            GameManager.StartLevel(entry, parameters);
        }

        /// <summary>
        /// Share the settings of the battle that is about to start. Has to run before `started` is set.
        /// </summary>
        public static void Publish(MapEntryData entry, GameModeParameters parameters, string matchId)
        {
            var lobby = LobbySystem.instance;
            var gameInfo = GameManager.instance.gameInfo;

            var packet = new CampaignBattlePacket
            {
                MatchId = matchId,
                MapScene = entry.IsOfficial() ? entry.sceneName : FileName(entry.sceneName),
                MapName = entry.GetName() ?? string.Empty,
                MapIsOfficial = entry.IsOfficial(),
                MapWorkshopId = entry.sourceMod.workshopItemId.m_PublishedFileId,
                GameMode = parameters.gameMode != null ? parameters.gameMode.name : string.Empty,
                NightMode = parameters.nightMode,
                ConfigFlags = parameters.configFlags,
                PlayerHasAllWeapons = parameters.playerHasAllWeapons,
                HostTeam = parameters.playerTeam,
                Configuration = SerializeConfiguration(parameters.configuration),
            };

            for (int i = 0; i < 2; i++)
                packet.Teams[i] = JsonUtility.ToJson(new SerializedTeamInfo(gameInfo.team[i]));

            foreach (var mutator in gameInfo.activeMutators)
                packet.Mutators.Add(JsonUtility.ToJson(new SerializedMutatorInfo(mutator)));

            var chunks = packet.Encode(out string header);
            for (int i = 0; i < chunks.Count; i++)
                lobby.SetLobbyDataDedup(LOBBYDATA_BATTLE_CHUNK + i, chunks[i]);
            lobby.SetLobbyDataDedup(LOBBYDATA_BATTLE_HEADER, header);
            sharedMessages = LobbyBlobMessages.Create(MESSAGE_DATA, header, chunks);
            lobby.SetLobbyDataDedup(LOBBYDATA_STATE, LOBBYDATA_STATE_BATTLE);
            lobby.SetLobbyMemberDataDedup("team", TeamToLobbyData(parameters.playerTeam));
            lobby.currentGameMode = lobby.GetGameMode(packet.GameMode);

            Plugin.logger.LogInfo($"Published campaign battle {header}: {packet.GameMode} on {packet.MapName} ({packet.MapScene})");
        }

        private const float SEND_INTERVAL = 2f;

        // The battle that is running, or null. Host only.
        private static List<string> sharedMessages;
        private static float nextSend;

        /// <summary>
        /// The battle is over, so nobody can join it any more.
        /// </summary>
        public static void StopSharing()
        {
            sharedMessages = null;
        }

        /// <summary>
        /// Steam doesn't tell us when lobby data gets lost, so players ask for it if they miss something.
        /// </summary>
        private static void SendBattle(CSteamID member)
        {
            // All of them get the same messages.
            if (sharedMessages == null || Time.unscaledTime < nextSend)
                return;
            nextSend = Time.unscaledTime + SEND_INTERVAL;

            Plugin.logger.LogWarning($"{member} did not get the campaign battle from the lobby data. Sending it in {sharedMessages.Count} messages.");
            foreach (string message in sharedMessages)
                ChatManager.instance.SendLobbyChat(message);
        }

        #endregion

        #region Client

        /// <summary>
        /// Follow the host's campaign from the lobby.
        /// </summary>
        /// <returns>false if the host is not playing a campaign</returns>
        public static bool UpdateClient()
        {
            var lobby = LobbySystem.instance;
            string state = lobby.GetLobbyData(LOBBYDATA_STATE);

            if (state == LOBBYDATA_STATE_NONE)
            {
                StopWaiting();
                JoinedMatchId = string.Empty;
                return false;
            }

            try
            {
                CampaignBoardSync.UpdateClient();
            }
            catch (Exception e)
            {
                // A board we can't read must not keep us out of the battles.
                Plugin.logger.LogError($"Cannot read the campaign board: {e}");
            }

            if (state != LOBBYDATA_STATE_BATTLE)
            {
                StopWaiting();
                // The host's side is only known once a battle starts. It is Eagle unless the campaign says otherwise.
                lobby.SetLobbyMemberDataDedup("team", TeamToLobbyData(ClientTeam(0)));
                return true;
            }

            string matchId = lobby.GetLobbyData(LobbySystem.HASH_LOBBYDATA_MATCHID);
            try
            {
                var packet = FindBattle(matchId);
                matchId = packet?.MatchId ?? matchId;

                // The host does not wait for guests.
                if (matchId != string.Empty && failedMatchId == matchId)
                {
                    StopWaiting();
                    lobby.SetLobbyMemberDataDedup("team", LobbySystem.HASH_LOBBYDATAM_TEAM_GUEST);
                    return true;
                }

                if (!ModManager.instance.contentHasFinishedLoading
                    || lobby.GetLobbyMemberData(SteamUser.GetSteamID(), "loaded") != "yes")
                {
                    Wait("A battle is running. You join it when your mods have loaded.", false);
                    return true;
                }
                // Lobby data may still be on its way.
                if (packet == null)
                {
                    Wait("A battle is running. Waiting for its settings from the host.", true);
                    return true;
                }
                // The host may already be in the next battle, without us knowing.
                if (lobby.HasFinishedMatch(packet.MatchId))
                {
                    Wait("Waiting for the host to leave the last battle.", true);
                    return true;
                }

                StopWaiting();
                Start(packet);
            }
            catch (Exception e)
            {
                Plugin.logger.LogError($"Cannot join campaign battle {matchId}: {e}");
                failedMatchId = matchId;
                lobby.ReadyToPlay = false;
                lobby.NotificationText = $"Cannot join this campaign battle: {e.Message}\nYou can join the next one.";
            }
            return true;
        }

        private const float REQUEST_DELAY = 4f;
        private const float MAX_REQUEST_DELAY = 30f;

        // The last battle from the lobby data, so that it is not unpacked in every frame.
        private static string decodedHeader;
        private static CampaignBattlePacket decodedPacket;

        // The battle that the host has sent to us in messages, or null.
        private static CampaignBattlePacket sentPacket;
        private static LobbyBlobMessages receivedMessages = new LobbyBlobMessages(MESSAGE_DATA);

        private static bool isWaiting;
        private static float nextRequest;
        private static float requestDelay;

        /// <summary>
        /// Why we have not joined the battle that is running, or empty.
        /// </summary>
        public static string WaitReason { get; private set; } = string.Empty;

        /// <summary>
        /// The battle that we have joined last, or empty after any other match. The lobby data may be behind.
        /// </summary>
        public static string JoinedMatchId { get; private set; } = string.Empty;

        /// <returns>null if we don't know the current battle yet</returns>
        private static CampaignBattlePacket FindBattle(string matchId)
        {
            var lobby = LobbySystem.instance;
            if (sentPacket != null && !lobby.HasFinishedMatch(sentPacket.MatchId))
                return sentPacket;
            if (lobby.GetLobbyData(LobbySystem.HASH_LOBBYDATA_STARTED) != LobbySystem.HASH_LOBBYDATA_STARTED_YES)
                return null;

            string header = lobby.GetLobbyData(LOBBYDATA_BATTLE_HEADER);
            if (header != decodedHeader || decodedPacket == null)
            {
                decodedPacket = null;
                if (!CampaignBattlePacket.TryDecode(header, i => lobby.GetLobbyData(LOBBYDATA_BATTLE_CHUNK + i), out var packet))
                    return null;
                decodedHeader = header;
                decodedPacket = packet;
            }
            return decodedPacket.MatchId == matchId ? decodedPacket : null;
        }

        /// <param name="canRequest">Can the host help by sending the battle again?</param>
        private static void Wait(string reason, bool canRequest)
        {
            WaitReason = reason;
            if (!isWaiting)
            {
                isWaiting = true;
                requestDelay = REQUEST_DELAY;
                nextRequest = Time.unscaledTime + requestDelay;
            }
            if (Time.unscaledTime < nextRequest)
                return;

            requestDelay = Mathf.Min(requestDelay * 2f, MAX_REQUEST_DELAY);
            nextRequest = Time.unscaledTime + requestDelay;

            var lobby = LobbySystem.instance;
            string header = lobby.GetLobbyData(LOBBYDATA_BATTLE_HEADER);
            Plugin.logger.LogWarning($"Not in the campaign battle yet: {reason} Match \"{lobby.GetLobbyData(LobbySystem.HASH_LOBBYDATA_MATCHID)}\", "
                + $"started \"{lobby.GetLobbyData(LobbySystem.HASH_LOBBYDATA_STARTED)}\", settings \"{header}\" with {lobby.GetLobbyData(LOBBYDATA_BATTLE_CHUNK + 0).Length} characters");
            if (canRequest)
                ChatManager.instance.SendLobbyChat(MESSAGE_REQUEST);
        }

        private static void StopWaiting()
        {
            isWaiting = false;
            WaitReason = string.Empty;
            sentPacket = null;
        }

        /// <summary>
        /// Forget everything about the lobby we were in.
        /// </summary>
        public static void OnLeaveLobby()
        {
            StopWaiting();
            StopSharing();
            receivedMessages = new LobbyBlobMessages(MESSAGE_DATA);
            decodedHeader = null;
            decodedPacket = null;
            JoinedMatchId = string.Empty;
        }

        /// <param name="sender">As reported by Steam, not by the message</param>
        /// <returns>true if this was not something to show in the chat</returns>
        public static bool OnLobbyMessage(CSteamID sender, string message)
        {
            var lobby = LobbySystem.instance;
            if (message == MESSAGE_REQUEST)
            {
                if (lobby.IsLobbyOwner)
                    SendBattle(sender);
                return true;
            }
            if (!message.StartsWith(MESSAGE_DATA, StringComparison.Ordinal))
                return false;

            // Everyone gets it, but only those who are waiting need it.
            if (lobby.IsLobbyOwner || sender != lobby.OwnerID || !isWaiting)
                return true;
            try
            {
                receivedMessages.Add(message);
                if (CampaignBattlePacket.TryDecode(receivedMessages.Header, receivedMessages.GetChunk, out var packet))
                {
                    Plugin.logger.LogInfo($"The host has sent campaign battle {packet.MatchId} in messages.");
                    sentPacket = packet;
                }
            }
            catch (Exception e)
            {
                Plugin.logger.LogError($"Cannot read the campaign battle from the host: {e}");
            }
            return true;
        }

        private static void Start(CampaignBattlePacket packet)
        {
            var lobby = LobbySystem.instance;

            // Resolve everything first, so that nothing is changed if we can't join.
            var entry = ResolveMap(packet);
            // Falling back to another mode would desync the match.
            var gameMode = GameManager.GetBuiltInGameModeByName(packet.GameMode)
                ?? throw new Exception($"the game mode \"{packet.GameMode}\" is not supported.");

            var gameInfo = new GameInfoContainer(DeserializeTeam(packet, 0), DeserializeTeam(packet, 1));
            foreach (string mutator in packet.Mutators)
            {
                var info = JsonUtility.FromJson<SerializedMutatorInfo>(mutator);
                int count = gameInfo.activeMutators.Count;
                info.Deserialize(gameInfo);
                if (gameInfo.activeMutators.Count == count)
                    Plugin.logger.LogError($"Mutator \"{info.name}\" of the campaign battle is missing.");
            }

            var parameters = new GameModeParameters
            {
                gameMode = gameMode,
                configuration = DeserializeConfiguration(packet.Configuration),
                nightMode = packet.NightMode,
                configFlags = packet.ConfigFlags,
                playerHasAllWeapons = packet.PlayerHasAllWeapons,
                playerTeam = ClientTeam(packet.HostTeam),
            };
            // The host spawns all bots.
            parameters.configuration.SetInt(ConfigurationData.ID_TEAM_COUNT_BLUE, 0);
            parameters.configuration.SetInt(ConfigurationData.ID_TEAM_COUNT_RED, 0);

            Plugin.logger.LogInfo($"Joining campaign battle {packet.MatchId}: {packet.GameMode} on {packet.MapName} as team {parameters.playerTeam}");

            lobby.SetLobbyMemberDataDedup("team", TeamToLobbyData(parameters.playerTeam));
            lobby.currentGameMode = lobby.GetGameMode(packet.GameMode);
            // We replace the game info below, so the lists cached for Instant Action are outdated.
            lobby.CleanModConfigList();

            RememberMenuSettings();
            GameManager.SetGameInfo(gameInfo);
            GameManager.SetGameModeParameters(parameters);
            lobby.ReadyToPlay = true;
            JoinedMatchId = packet.MatchId;
            GameManager.StartLevel(entry, parameters);
            // The game enables this by the local clock outside of its own campaign.
            parameters.halloweenMode = false;
        }

        private static MapEntryData ResolveMap(CampaignBattlePacket packet)
        {
            MapEntryData entry = null;

            if (packet.MapIsOfficial)
            {
                entry = ModManager.instance.builtInMapEntries.FirstOrDefault(
                        x => string.Equals(x.sceneName, packet.MapScene, StringComparison.OrdinalIgnoreCase))
                    ?? GameManager.ResolveMapByName(packet.MapScene);
            }
            else
            {
                foreach (var mod in ModManager.instance.GetActiveMods())
                {
                    if (mod.workshopItemId.m_PublishedFileId != packet.MapWorkshopId)
                        continue;

                    entry = mod.mapEntries.Values.FirstOrDefault(
                        x => string.Equals(FileName(x.sceneName), packet.MapScene, StringComparison.OrdinalIgnoreCase));
                    if (entry != null)
                        break;
                }
            }

            return entry ?? throw new Exception($"the map \"{packet.MapName}\" was not found.");
        }

        private static TeamInfo DeserializeTeam(CampaignBattlePacket packet, int team)
        {
            return JsonUtility.FromJson<SerializedTeamInfo>(packet.Teams[team]).Deserialize(team);
        }

        private static int ClientTeam(int hostTeam)
        {
            // The host may be spectating.
            if (hostTeam != 1)
                hostTeam = 0;
            return fightAgainstHost ? 1 - hostTeam : hostTeam;
        }

        #endregion

        /// <summary>
        /// Mod folders are different for every player, and hosts may use another OS.
        /// </summary>
        private static string FileName(string path)
        {
            return path.Substring(path.LastIndexOfAny(new char[] { '/', '\\' }) + 1);
        }

        private static string TeamToLobbyData(int team)
        {
            if (team == 0)
                return LobbySystem.HASH_LOBBYDATAM_TEAM_E;
            if (team == 1)
                return LobbySystem.HASH_LOBBYDATAM_TEAM_R;
            return LobbySystem.HASH_LOBBYDATAM_TEAM_I;
        }

        private static Dictionary<string, string> SerializeConfiguration(ConfigurationData data)
        {
            var fields = new Dictionary<string, string>();
            if (data == null)
                return fields;

            foreach (var field in data.integers)
                fields["i:" + field.Key] = field.Value.ToString(CultureInfo.InvariantCulture);
            foreach (var field in data.floats)
                fields["f:" + field.Key] = field.Value.ToString("R", CultureInfo.InvariantCulture);
            foreach (var field in data.ranges)
                fields["r:" + field.Key] = field.Value.ToString("R", CultureInfo.InvariantCulture);
            foreach (var field in data.bools)
                fields["b:" + field.Key] = field.Value.ToString();
            foreach (var field in data.strings)
                fields["s:" + field.Key] = field.Value ?? string.Empty;
            foreach (var field in data.dropdowns)
                fields["d:" + field.Key] = field.Value.ToString(CultureInfo.InvariantCulture);
            return fields;
        }

        private static ConfigurationData DeserializeConfiguration(Dictionary<string, string> fields)
        {
            var data = new ConfigurationData();
            foreach (var field in fields)
            {
                string id = field.Key.Substring(2);
                switch (field.Key[0])
                {
                    case 'i': data.SetInt(id, int.Parse(field.Value, CultureInfo.InvariantCulture)); break;
                    case 'f': data.SetFloat(id, float.Parse(field.Value, CultureInfo.InvariantCulture)); break;
                    case 'r': data.SetRange(id, float.Parse(field.Value, CultureInfo.InvariantCulture)); break;
                    case 'b': data.SetBool(id, bool.Parse(field.Value)); break;
                    case 's': data.SetString(id, field.Value); break;
                    case 'd': data.SetDropdown(id, int.Parse(field.Value, CultureInfo.InvariantCulture)); break;
                }
            }
            return data;
        }
    }
}

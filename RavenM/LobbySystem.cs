using System.Collections.Generic;
using System.Reflection;
using System.IO;
using System.IO.Compression;
using UnityEngine;
using Steamworks;
using HarmonyLib;
using System;
using System.Diagnostics;
using System.Linq;
using RavenM.RSPatch.Wrapper;
using RavenM.Conquest;
using RavenM.UI;
using System.Text.RegularExpressions;
using Ravenfield.Campaign;
using Ravenfield.Mutator.Configuration;
using SimpleJSON;
using System.Globalization;
using Ravenfield.Trigger;
using UnityEngine.UI;
using System.Threading.Tasks;
using TMPro;
using System.Runtime.Serialization;

namespace RavenM
{
    [HarmonyPatch(typeof(ModManager), nameof(ModManager.OnGameManagerStart))]
    public class CleanupListPatch
    {
        static void Prefix(ModManager __instance)
        {
            if (__instance.noContentMods)
                __instance.noWorkshopMods = true;
        }
    }

    [HarmonyPatch(typeof(GameManager), nameof(GameManager.StartLevel))]
    public class OnStartPatch
    {
        static bool Prefix(MapEntryData entry, ref GameModeParameters parameters)
        {
            if (LobbySystem.instance.InLobby && !LobbySystem.instance.IsLobbyOwner && !LobbySystem.instance.ReadyToPlay)
            {
                LobbySystem.instance.NotificationText = LobbySystem.instance.isChatOnlyLobby ? "You are in chat only mode now, use `/chatonly` to refresh" : "Please wait for host to start game...";
                return false;
            }
            LobbySystem.instance.NotificationText = "";
            //OptionsPatch.SetConfigValues(false);

            // The campaign board is a level too, but not a match.
            if (CampaignBattle.IsNonBattleLevel(entry))
            {
                BoardGame.Leave();
                if (LobbySystem.instance.InLobby && LobbySystem.instance.IsLobbyOwner)
                    CampaignBattle.OnEnterBoard();
                CampaignBattle.isLevelStarting = true;
                return true;
            }

            if (BoardGame.IsFinishedBattle(parameters))
                return false;
            bool isConquestBattle = BoardGame.IsBattle(parameters);
            // The host has chosen to play something else.
            if (!isConquestBattle)
                BoardGame.Leave();

            bool isCampaignBattle = LobbySystem.instance.InLobby && LobbySystem.instance.IsLobbyOwner && (isConquestBattle || CampaignState.HasActiveCampaign());

            // Only start if all members are ready.
            if (LobbySystem.instance.LobbyDataReady && LobbySystem.instance.IsLobbyOwner)
            {
                if (!LobbySystem.instance.HasCommittedToStart && !LobbySystem.instance.AreAllMembersLoaded())
                {
                    LobbySystem.instance.IntentionToStart = true;
                    if (isCampaignBattle)
                        CampaignBattle.WaitForMembers(entry, parameters);
                    return false;
                }
                LobbySystem.instance.HasCommittedToStart = false;
            }

            if (LobbySystem.instance.IsLobbyOwner)
            {
                IngameNetManager.instance.OpenRelay();

                string matchId = Guid.NewGuid().ToString("N");
                if (isCampaignBattle)
                {
                    parameters ??= GameManager.instance.gameModeParameters;
                    CampaignBattle.Publish(entry, parameters, matchId);
                }
                else
                    LobbySystem.instance.SetLobbyDataDedup(CampaignBattle.LOBBYDATA_STATE, CampaignBattle.LOBBYDATA_STATE_NONE);

                LobbySystem.instance.SetLobbyDataDedup(LobbySystem.HASH_LOBBYDATA_MATCHID, matchId);
                LobbySystem.instance.SetLobbyDataDedup("started", "yes");
            }

            LobbySystem.instance.ReadyToPlay = false;
            CampaignBattle.isLevelStarting = true;
            return true;
        }
    }

    [HarmonyPatch(typeof(LoadoutUi), nameof(LoadoutUi.OnDeployClick))]
    public class FirstDeployPatch
    {
        /// <summary>
        /// Has everyone who takes part loaded the map?
        /// </summary>
        public static bool IsEveryoneReady()
        {
            foreach (var memberId in LobbySystem.instance.GetLobbyMembers())
            {
                if (SteamMatchmaking.GetLobbyMemberData(LobbySystem.instance.ActualLobbyID, memberId, "ready") != "yes")
                {
                    // Ignore players that just joined and are loading mods.
                    if (SteamMatchmaking.GetLobbyMemberData(LobbySystem.instance.ActualLobbyID, memberId, "loaded") != "yes")
                        continue;

                    // Guests stay in the lobby.
                    if (SteamMatchmaking.GetLobbyMemberData(LobbySystem.instance.ActualLobbyID, memberId, "team") == LobbySystem.HASH_LOBBYDATAM_TEAM_GUEST)
                        continue;

                    return false;
                }
            }
            return true;
        }

        static bool Prefix()
        {
            if (LobbySystem.instance.InLobby)
            {
                // Ignore players who joined mid-game.
                if ((bool)typeof(LoadoutUi).GetField("hasAcceptedLoadoutOnce", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(LoadoutUi.instance))
                    return true;

                // Wait for everyone to load in first.
                if (!IsEveryoneReady())
                    return false;
            }
            if (IngameNetManager.instance.IsHost || LobbySystem.instance.IsLobbyOwner)
            {
                Plugin.logger.LogInfo("SendNetworkGameObjectsHashesPacket()");
                WLobby.SendNetworkGameObjectsHashesPacket();
            }
            return true;
        }
    }

    // runs after `StartLevel`
    [HarmonyPatch(typeof(GameManager), "StartGame")]
    public class FinalizeStartPatch
    {
        // Maps sometimes have their own vehicles. We need to tag them.
        static void Prefix()
        {
            if (!LobbySystem.instance.InLobby)
                return;

            // The game will destroy any vehicles that have already spawned. Ignore them.
            var ignore = UnityEngine.Object.FindObjectsOfType<Vehicle>();
            Plugin.logger.LogInfo($"Ignore list: {ignore.Length}");

            var map = GameManager.instance.lastMapEntry;

            foreach (var vehicle in Resources.FindObjectsOfTypeAll<Vehicle>())
            {
                if (!vehicle.TryGetComponent(out PrefabTag _) && !Array.Exists(ignore, x => x == vehicle))
                {
                    Plugin.logger.LogDebug($"Detected map vehicle with name: {vehicle.name}, and from map: {map.metaData.displayName}.");

                    var tag = vehicle.gameObject.AddComponent<PrefabTag>();
                    tag.NameHash = vehicle.name.GetHashCode();
                    tag.Mod = (ulong)map.metaData.displayName.GetHashCode();
                    IngameNetManager.PrefabCache[new Tuple<int, ulong>(tag.NameHash, tag.Mod)] = vehicle.gameObject;
                }
            }

            foreach (var projectile in Resources.FindObjectsOfTypeAll<Projectile>())
            {
                if (!projectile.TryGetComponent(out PrefabTag _))
                {
                    Plugin.logger.LogDebug($"Detected map projectile with name: {projectile.name}, and from map: {map.metaData.displayName}.");

                    var tag = projectile.gameObject.AddComponent<PrefabTag>();
                    tag.NameHash = projectile.name.GetHashCode();
                    tag.Mod = (ulong)map.metaData.displayName.GetHashCode();
                    IngameNetManager.PrefabCache[new Tuple<int, ulong>(tag.NameHash, tag.Mod)] = projectile.gameObject;
                }
            }

            foreach (var destructible in Resources.FindObjectsOfTypeAll<Destructible>())
            {
                var prefab = DestructiblePacket.Root(destructible);

                if (!prefab.TryGetComponent(out PrefabTag _))
                {
                    Plugin.logger.LogDebug($"Detected map destructible with name: {prefab.name}, and from map: {map.metaData.displayName}.");

                    IngameNetManager.TagPrefab(prefab, (ulong)map.metaData.displayName.GetHashCode());
                }
            }

            var registeredRoots = new HashSet<GameObject>(IngameNetManager.instance.ClientDestructibles.Values);

            foreach (var destructible in UnityEngine.Object.FindObjectsOfType<Destructible>())
            {
                // One shot created destructibles -- not cool!
                var root = DestructiblePacket.Root(destructible);

                if (!registeredRoots.Add(root))
                    continue;

                // FIXME: Shitty hack. The assumption is map destructibles are consistent
                // and thus will always spawn in the same positions regardless of the
                // client run. I have no idea how correct this assumption actually is.
                int id = root.transform.position.GetHashCode() ^ root.name.GetHashCode();

                if (root.TryGetComponent(out GuidComponent guid))
                    id = guid.guid;
                else
                    root.AddComponent<GuidComponent>().guid = id;

                IngameNetManager.instance.ClientDestructibles[id] = root;
                DestructibleParts.Of(root);

                Plugin.logger.LogDebug($"Registered new destructible root with name: {root.name} and id: {id}");
            }

            IngameNetManager.instance.MapWeapons.Clear();
            foreach (var triggerEquipWeapon in Resources.FindObjectsOfTypeAll<TriggerEquipWeapon>())
            {
                if (triggerEquipWeapon.weaponType == TriggerEquipWeapon.WeaponType.FromWeaponEntry
                    && triggerEquipWeapon.weaponEntry != null
                    && !WeaponManager.instance.allWeapons.Contains(triggerEquipWeapon.weaponEntry))
                {
                    var entry = triggerEquipWeapon.weaponEntry;

                    // waow isNull check from ravenmcn
                    if (string.IsNullOrEmpty(entry.name))
                    {
                        Plugin.logger.LogDebug($"Detected map weapon with null name: {entry.name}, skipped.");
                        continue;
                    }
                    Plugin.logger.LogDebug($"Detected map weapon with name: {entry.name}, and from map: {map.metaData.displayName}.");
                    IngameNetManager.instance.MapWeapons.Add(entry);
                }
            }
        }

        static void Postfix()
        {
            if (!LobbySystem.instance.LobbyDataReady)
                return;

            if (LobbySystem.instance.IsLobbyOwner)
                IngameNetManager.instance.StartAsServer();
            else
                IngameNetManager.instance.StartAsClient(LobbySystem.instance.OwnerID);

            SteamMatchmaking.SetLobbyMemberData(LobbySystem.instance.ActualLobbyID, "ready", "yes");
        }
    }

    [HarmonyPatch(typeof(MainMenu), nameof(MainMenu.GoBack))]
    public class GoBackPatch
    {
        static bool Prefix()
        {
            if (LobbySystem.instance.InLobby && (int)typeof(MainMenu).GetField("page", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(MainMenu.instance) == MainMenu.PAGE_MENU)
                return false;

            return true;
        }
    }

    [HarmonyPatch(typeof(InstantActionConfigMenu), "SetGameMode")]
    public class SetGameModePatch
    {
        static void Postfix(GameModeInfo info)
        {
            LobbySystem.instance.currentGameMode
                = LobbySystem.instance.GetGameMode(info == null
                    ? "" : info.name 
                    , info.sourceMod.isOfficialContent);
        }
    }


    [HarmonyPatch]
    public class ModConfigPatch
    {
        [HarmonyPatch(typeof(VehicleEntryObject), "Select")]
        [HarmonyPatch(typeof(MutatorEntryObject), "Select")]
        [HarmonyPatch(typeof(SkinEntryObject), "Select")]
        [HarmonyPatch(typeof(WeaponEntryObject), "Select")]
        [HarmonyPatch(typeof(GameModeEntryObject), "Select")]
        [HarmonyPatch(typeof(MapEntryObject), "Select")]
        [HarmonyPatch(typeof(VehicleEntryObject), "ChangeRarityTier")]
        [HarmonyPatch(typeof(WeaponEntryObject), "ChangeRarityTier")]
        [HarmonyPatch(typeof(InstantActionConfigMenu), "LoadGameConfiguration")]
        [HarmonyPatch(typeof(InstantActionConfigMenu), "SelectGameConfiguration")]
        [HarmonyPrefix]
        public static bool Prefix()
        {
            if (!LobbySystem.instance.InLobby)
            {
                Plugin.logger.LogDebug("Non-lobby state, skip!");
                return true;
            }
            if (LobbySystem.instance.IsLobbyOwner)
            {
                Plugin.logger.LogDebug("Mod config changed!");
                LobbySystem.instance.isListChanged = true;
                return true;
            }
            else if (!LobbySystem.instance.isChangingList)
            {
                Plugin.logger.LogDebug("Mod config blocked!");
                return false;
            }
            return true;
        }
    }

    [HarmonyPatch(typeof(MainMenu), "OpenPageIndex")]
    public class OpenPageIndexPatch
    {
        static bool Prefix(int index)
        {
            if (LobbySystem.instance == null || !LobbySystem.instance.InLobby)
            {
                Plugin.logger.LogDebug("Non-lobby state, skip!");
                return true;
            }
            else if (LobbySystem.instance.IsLobbyOwner)
                return true;

            if (index == MainMenu.PAGE_INSTANT_ACTION & GameObject.FindObjectOfType<MapPicker>(includeInactive: true).gameObject.activeInHierarchy)
                return true;
            if (index == MainMenu.PAGE_TEAM_CONFIG & LobbySystem.instance.isChangingList)
                return false;
            return true;
        }
    }

    [HarmonyPatch(typeof(ModManager), nameof(ModManager.FinalizeLoadedModContent))]
    public class AfterModsLoadedPatch
    {
        static void Postfix()
        {
            // Skin
            Plugin.logger.LogInfo("OnAfterModsLoaded");
            ModManager.instance.actorSkins.Sort((x, y) => x.name.CompareTo(y.name));
            ModManager.instance.ContentChanged();

            // Sort vehicles
            var moddedVehicles = ModManager.AllVehiclePrefabs().ToList();
            // Not `CompareTo()`, as its order depends on the language of the system.
            moddedVehicles.Sort((x, y) => string.CompareOrdinal(x.name, y.name));
            LobbySystem.instance.sortedModdedVehicles = moddedVehicles;

            // Sort mutators
            ModManager.instance.loadedMutators.Sort((x, y) => x.name.CompareTo(y.name));

            // Map picker reload, can you believe the ravens didnt it after mod reloading???
            // though it maybe fixed after i raised the issue
            // and i hate map picker
            var mapPicker = GameObject.FindObjectOfType<MapPicker>(includeInactive: true);
            var mapPickerTraversed = Traverse.Create(mapPicker);
            mapPickerTraversed.Method("ClearAllEntries");
            mapPickerTraversed.Method("SetBuiltInEntries");
            mapPickerTraversed.Method("SetCustomEntries");


            if (!LobbySystem.instance.InLobby || !LobbySystem.instance.LobbyDataReady || LobbySystem.instance.IsLobbyOwner || LobbySystem.instance.ModsToDownload.Count > 0)
                return;

            SteamMatchmaking.SetLobbyMemberData(LobbySystem.instance.ActualLobbyID, "loaded", "yes");
        }
    }

    [HarmonyPatch(typeof(SteamMatchmaking), nameof(SteamMatchmaking.LeaveLobby))]
    public class OnLobbyLeavePatch
    {
        static void Postfix()
        {
            LobbySystem.instance.InLobby = false;
            LobbySystem.instance.ReadyToPlay = true;
            LobbySystem.instance.LobbyDataReady = false;
            if (LobbySystem.instance.LoadedServerMods)
                LobbySystem.instance.RequestModReload = true;
            LobbySystem.instance.IsLobbyOwner = false;
            LobbySystem.instance.returnToPlayPage = false;
            LobbySystem.instance.requestedSide = -1;
            LobbySystem.instance.shouldHideInLobbyMenu = false;
            LobbySystem.instance.shouldShowMoreOptions = false;

            BoardGame.Leave();
            CampaignBoardSync.OnLeaveLobby();
            CampaignBattle.OnLeaveLobby();
            ChatManager.instance.ResetChat();
        }
    }

    [HarmonyPatch(typeof(GameManager), nameof(GameManager.ReturnToMenu))]
    public class LeaveOnEndGame
    {
        static void Prefix()
        {
            if (!LobbySystem.instance.InLobby || LobbySystem.instance.IsLobbyOwner)
                return;

            // Exit the lobby if we actually want to leave.
            if (new StackFrame(2).GetMethod()?.Name == "Menu")
                SteamMatchmaking.LeaveLobby(LobbySystem.instance.ActualLobbyID);
        }

        static void Postfix()
        {
            CampaignBattle.isLevelStarting = false;
            if (!LobbySystem.instance.InLobby)
                return;

            if (LobbySystem.instance.IsLobbyOwner)
            {
                CampaignBattle.ClearPendingStart();
                CampaignBattle.StopSharing();
                LobbySystem.instance.SetLobbyDataDedup("started", "false");
                LobbySystem.instance.SetLobbyDataDedup(CampaignBattle.LOBBYDATA_STATE,
                    BoardGame.OnReturnToMenu() ? CampaignBattle.LOBBYDATA_STATE_BOARD : CampaignBattle.LOBBYDATA_STATE_NONE);
            }
            else if (GameManager.gameOver || IngameNetManager.instance.hostClosedMatch)
            {
                // The host may take a bit longer to leave. Don't join the match we just finished again.
                LobbySystem.instance.finishedMatchId = CampaignBattle.JoinedMatchId != string.Empty ? CampaignBattle.JoinedMatchId
                    : LobbySystem.instance.GetLobbyData(LobbySystem.HASH_LOBBYDATA_MATCHID);
            }

            SteamMatchmaking.SetLobbyMemberData(LobbySystem.instance.ActualLobbyID, "ready", "no");
        }
    }

    [HarmonyPatch(typeof(ModManager), nameof(ModManager.GetActiveMods))]
    public class ActiveModsPatch
    {
        static bool Prefix(ModManager __instance, ref List<ModInformation> __result)
        {
            if (!GameManager.IsConnectedToSteam())
            {
                Plugin.logger.LogWarning("Steam isnt running, unloading self");
                InitMessageGUI.overwrittenStringToShow = "RavenM unloaded as Steam is not running.";
                Plugin.instance.UnloadSelf();
                return true;
            }
            if (LobbySystem.instance.LoadedServerMods && LobbySystem.instance.ServerMods.Count > 0)
            {
                __result = new List<ModInformation>();
                foreach (var mod in __instance.mods)
                {
                    if (LobbySystem.instance.ServerMods.Contains(mod.workshopItemId))
                    {
                        __result.Add(mod);
                    }
                }
                return false;
            }

            return true;
        }
    }

    public enum BuiltInGameMode
    {
        PointMatch,
        Domination,
        Skirmish,
        SpecOps,
        Haunted,
        Battle,
        Test,
        None
    }

    public class LobbySystem : MonoBehaviour
    {
        public static LobbySystem instance;

        public bool PrivateLobby = true;
        public string LobbyName = "My Lobby";

        public bool ShowOnList = false;

        public bool MidgameJoin = false;
        public bool EnableGodInspect = false;
        public bool EnableWallhack = false;
        public bool AllowClientDifference = true;

        public bool InLobby = false;

        // whether the client has already entered the lobby after steam fetching its data
        public bool LobbyDataReady = false;

        public string LobbyMemberCap = "250";

        /// <summary>
        /// Current lobby id
        /// </summary>
        public CSteamID ActualLobbyID = CSteamID.Nil;

        /// <summary>
        /// Is cilent the host?
        /// </summary>
        public bool IsLobbyOwner = false;

        public bool hasRequestLobbyListBefore = false;

        /// <summary>
        /// Current lobby owner's steam id
        /// </summary>
        public CSteamID OwnerID = CSteamID.Nil;

        public string LobbyNote = string.Empty;

        public bool ReadyToPlay = false;

        public List<PublishedFileId_t> ServerMods = new List<PublishedFileId_t>();

        public List<PublishedFileId_t> ModsToDownload = new List<PublishedFileId_t>();

        /// <summary>
        /// Works only when there are mods to download
        /// </summary>
        public bool LoadedServerMods = false;

        public bool RequestModReload = false;

        public BuiltInGameMode currentGameMode = BuiltInGameMode.Battle;

        // used for mod config list to avoid set up game config too many times, list index is team index
        public List<Dictionary<VehicleSpawner.VehicleSpawnType, string>> currentVehicleList;
        public List<Dictionary<TurretSpawner.TurretSpawnType, string>> currentTurretList;
        public List<string> currentWeaponList;
        public List<string> currentSkinList;
        public List<string> currentMutatorList;

        /// <summary>
        /// Is the plugin changing the mod config, if yes, the patch will allow the action
        /// </summary>
        public bool isChangingList = false;
        // for host itself and only used at host side
        public bool isListChanged = true;

        private float nextListUpdateTime = 0f;

        /// <summary>
        /// We refer to these by index, so everyone needs them in the same order.
        /// </summary>
        private static List<GameObject> GetSortedModdedTurrets()
        {
            var turrets = ModManager.AllTurretPrefabs().ToList();
            turrets.Sort((x, y) => string.CompareOrdinal(x.name, y.name));
            return turrets;
        }

        /// <summary>
        /// How often the download of a mod has failed.
        /// </summary>
        private readonly Dictionary<PublishedFileId_t, int> failedDownloads = new Dictionary<PublishedFileId_t, int>();

        public Texture2D LobbyBackground = new Texture2D(1, 1);

        public List<CSteamID> OpenLobbies = new List<CSteamID>();

        /// <summary>
        /// The lobby that was looked up by its code. It may be hidden from the list.
        /// </summary>
        public CSteamID RequestedLobby = CSteamID.Nil;

        public bool IsSearchingLobbies = false;

        public float LobbySearchTime = float.NegativeInfinity;

        /// <summary>
        /// The lobby of an accepted Steam invite, until the menu is ready to join it.
        /// </summary>
        private CSteamID invitedLobby = CSteamID.Nil;

        private Callback<GameLobbyJoinRequested_t> joinRequestedCallback;

        public List<CSteamID> CurrentBannedMembers = new List<CSteamID>();

        public CSteamID SelectedMemberPrompt = CSteamID.Nil;

        public string NotificationText = string.Empty;

        public bool nameTagsEnabled = true;

        public bool nameTagsForTeamOnly = false;

        public List<GameObject> sortedModdedVehicles = new List<GameObject>();

        public Dictionary<string, Tuple<String, float>> LobbySetCache = new Dictionary<string, Tuple<String, float>>();

        public Dictionary<string, Tuple<String, float>> LobbySetMemberCache = new Dictionary<string, Tuple<String, float>>();

        public static readonly float SET_DEADLINE = 5f; // Seconds

        public bool IntentionToStart = false;

        public bool HasCommittedToStart = false;

        /// <summary>
        /// Control to hide that menu in lobby
        /// </summary>
        public bool shouldHideInLobbyMenu = false;
        public bool shouldShowMoreOptions = false;

        private Vector2 guiScrollPosition = Vector2.zero;
        private Vector2 guiScrollPosition2 = Vector2.zero;

        public bool isChatOnlyLobby = false;

        /// <summary>
        /// Last match that ended normally for this client
        /// </summary>
        public string finishedMatchId = string.Empty;

        public static string HASH_LOBBYDATAM_TEAM_E = "E";
        public static string HASH_LOBBYDATAM_TEAM_R = "R";
        public static string HASH_LOBBYDATAM_TEAM_I = "I";
        public static string HASH_LOBBYDATAM_TEAM_GUEST = "G";
        public static string HASH_LOBBYDATA_TRUE = "true";
        public static string HASH_LOBBYDATA_BUILDID = "build_id";
        public static string HASH_LOBBYDATA_STARTED = "started";
        public static string HASH_LOBBYDATA_STARTED_YES = "yes";
        public static string HASH_LOBBYDATA_MATCHID = "matchId";
        public static string HASH_LOBBYDATA_HOTJOIN = "hotjoin";
        public static string HASH_LOBBYDATA_MUTATORCOUNT = "mutatorCount";
        public static string HASH_LOBBYDATAH_MUTATOR = "mutatorConfig";


        private void Awake()
        {
            instance = this;

            LobbyBackground.SetPixel(0, 0, Color.black);
            LobbyBackground.Apply();
        }

        private void Start()
        {
            Callback<LobbyEnter_t>.Create(OnLobbyEnter);
            Callback<DownloadItemResult_t>.Create(OnItemDownload);
            Callback<LobbyMatchList_t>.Create(OnLobbyList);
            Callback<LobbyDataUpdate_t>.Create(OnLobbyData);
            joinRequestedCallback = Callback<GameLobbyJoinRequested_t>.Create(OnJoinRequested);

            CleanModConfigList();
        }

        public void OpenStorageDirectory()
        {
            if (!Directory.Exists(Plugin.storageDirectoryPath))
                Directory.CreateDirectory(Plugin.storageDirectoryPath);
            System.Diagnostics.Process.Start(Plugin.storageDirectoryPath);
        }

        public readonly Dictionary<BuiltInGameMode, string> BuiltInGameModeDict
            = new Dictionary<BuiltInGameMode, string>()
            {
                { BuiltInGameMode.None, "None"},
                { BuiltInGameMode.PointMatch, "Point Match"},
                {BuiltInGameMode.Domination, "Domination"},
                {BuiltInGameMode.Skirmish, "Skirmish"},
                {BuiltInGameMode.Battle, "Battle"},
                {BuiltInGameMode.SpecOps, "Spec Ops"},
                {BuiltInGameMode.Haunted, "Haunted"},
                {BuiltInGameMode.Test, "Test"}
            };

        public BuiltInGameMode GetGameMode(string name, bool isOfficial = true)
        {
            foreach (var key in BuiltInGameModeDict.Keys)
            {
                if (BuiltInGameModeDict[key] == name)
                    return key;
            }
            return BuiltInGameMode.None;
        }

        public GameModeInfo GetGameModeInfo(BuiltInGameMode mode, bool isOfficial = true)
        {
            return GameManager.GetBuiltInGameModeByName(
                mode == BuiltInGameMode.None
                    ? BuiltInGameModeDict[BuiltInGameMode.Battle] : BuiltInGameModeDict[mode]);
        }

        public void SaveAndOpenErrorLogFile()
        {
            var directory = Plugin.storageDirectoryPath + "/ErrorLog/";
            if (!Directory.Exists(directory))
                Directory.CreateDirectory(directory);
            File.Copy(Application.consoleLogPath, directory + $"{DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss")}.log.txt");
            System.Diagnostics.Process.Start(directory);
        }

        public void SaveLobbyInfo()
        {
            var directory = Plugin.storageDirectoryPath + "/LobbyInfo/";
            if (!Directory.Exists(directory)) Directory.CreateDirectory(directory);
            using (StreamWriter writer = new StreamWriter(directory + $"{DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss")}-{ActualLobbyID.GetAccountID().ToString()}.json"))
            {
                var json = new JSONObject();
                json["utcTime"] = DateTime.Now.ToString();
                json["lobbyId"] = ActualLobbyID.GetAccountID().ToString();
                json["actualLobbyID"] = ActualLobbyID.ToString();
                json["owner"] = OwnerID.ToString();
                json["build_id"] = GetLobbyData("build_id");
                json["lobbyname"] = GetLobbyData("lobbyname");
                json["gameMode"] = GetLobbyData("gameMode");
                json["nightMode"] = GetLobbyData("nightMode");
                json["respawnTime"] = GetLobbyData("respawnTime");
                json["botAmountEagle"] = GetLobbyData("botAmountEagle");
                json["botAmountRaven"] = GetLobbyData("botAmountRaven");
                json["gameLength"] = GetLobbyData("gameLength");
                json["map"] = GetLobbyData("map");
                json["started"] = GetLobbyData("started");
                json["isOfficalMap"] = GetLobbyData("isOfficalMap");
                json["lobbyNote"] = GetLobbyData("lobbyNote");
                json["isOfficalMap"] = GetLobbyData("isOfficalMap");
                json["hidden"] = GetLobbyData("hidden") == HASH_LOBBYDATA_TRUE;
                json["hotjoin"] = GetLobbyData("hotjoin") == HASH_LOBBYDATA_TRUE;
                json["nameTags"] = GetLobbyData("nameTags") == HASH_LOBBYDATA_TRUE;
                json["nameTagsForTeamOnly"] = GetLobbyData("nameTagsForTeamOnly") == HASH_LOBBYDATA_TRUE;
                json["photoModeEnabled"] = GetLobbyData("photoModeEnabled") == HASH_LOBBYDATA_TRUE;
                json["wallhack"] = GetLobbyData("wallhack") == HASH_LOBBYDATA_TRUE;
                json["photoModeEnabled"] = GetLobbyData("photoModeEnabled") == HASH_LOBBYDATA_TRUE;
                json["wallhack"] = GetLobbyData("wallhack") == HASH_LOBBYDATA_TRUE;
                json["mods"] = GetLobbyData("mods");
                json["modtotalsize"] = GetLobbyData("modtotalsize");
                //json["players"] = string.Join(", ", GetLobbyMembers());
                json["mutators"] = GetLobbyData("mutators");
                for (int i = 0; i < 2; i++)
                {
                    json[$"{i}weapons"] = GetLobbyData(i + "weapons");
                    foreach (var vehicleDict in GameManager.instance.gameInfo.team[i].vehicleSlot)
                    {
                        var type = vehicleDict.Key;
                        json[$"{i}vehicle_{type}"] = GetLobbyData(i + "vehicle_" + type);
                    }
                    foreach (var turretPrefab in GameManager.instance.gameInfo.team[i].turretSlot)
                    {
                        var type = turretPrefab.Key;
                        json[$"{i}turret_{type}"] = GetLobbyData(i + "turret_" + type);
                    }
                    json[$"{i}skin"] = GetLobbyData(i + "skin");
                    json[$"{i}color"] = GetLobbyData(i + "color");
                    json[$"{i}name"] = GetLobbyData(i + "name");
                }
                for (int jsonChatIndex = 0; jsonChatIndex <= ChatManager.instance.FullChatLinkLastRealIndex; jsonChatIndex++)
                {
                    // yeee code from `ChatManager`
                    // i dont want to use `FullChatLinkLastRealIndex`, but it maybe safer?
                    var buf = new byte[4096];
                    int len = SteamMatchmaking.GetLobbyChatEntry(ActualLobbyID, jsonChatIndex, out CSteamID user, buf, buf.Length, out EChatEntryType chatType);
                    string chat = ChatManager.instance.DecodeLobbyChat(buf, len);
                    if (user != CSteamID.Nil)
                    {
                        json["chatMessage"][jsonChatIndex]["user"] = user.ToString();
                        json["chatMessage"][jsonChatIndex]["message"] = chat;
                    }
                }
                int jsonIndex = 0;
                foreach (var user in GetLobbyMembers())
                {
                    json["players"][jsonIndex] = user.ToString();
                    jsonIndex++;
                }
                writer.Write(json.ToString());
                writer.Close();
            }
        }

        public void CleanModConfigList()
        {
            currentVehicleList = new List<Dictionary<VehicleSpawner.VehicleSpawnType, string>>();
            currentTurretList = new List<Dictionary<TurretSpawner.TurretSpawnType, string>>();
            currentWeaponList = new List<string>();
            currentSkinList = new List<string>();
            currentMutatorList = new List<string>();
            for (int i = 0; i < 2; i++)
            {
                currentVehicleList.Add(new Dictionary<VehicleSpawner.VehicleSpawnType, string>());
                currentTurretList.Add(new Dictionary<TurretSpawner.TurretSpawnType, string>());
                foreach (var type in VehicleSpawner.ALL_VEHICLE_TYPES)
                {
                    currentVehicleList[i].Add(type, null);
                }

                foreach (var type in TurretSpawner.ALL_TURRET_TYPES)
                {
                    currentTurretList[i].Add(type, null);
                }
                currentWeaponList.Add(null);
                currentSkinList.Add(null);
            }
        }

        public List<CSteamID> GetLobbyMembers()
        {
            int len = SteamMatchmaking.GetNumLobbyMembers(ActualLobbyID);
            var ret = new List<CSteamID>(len);

            for (int i = 0; i < len; i++)
            {
                ret.Add(SteamMatchmaking.GetLobbyMemberByIndex(ActualLobbyID, i));
            }

            return ret;
        }

        public bool AreAllMembersLoaded()
        {
            return GetLobbyMembers().All(memberId => GetLobbyMemberData(memberId, "loaded") == "yes");
        }

        public bool HasFinishedMatch(string matchId)
        {
            return !string.IsNullOrEmpty(matchId) && matchId == finishedMatchId;
        }

        public void SetLobbyDataDedup(string key, string value)
        {
            if (!InLobby || !LobbyDataReady || !IsLobbyOwner)
                return;

            // De-dup any lobby values since apparently Steam doesn't do that for you.
            if (LobbySetCache.TryGetValue(key, out Tuple<String, float> oldValue) && oldValue.Item1 == value && Time.time < oldValue.Item2)
                return;

            if (!SteamMatchmaking.SetLobbyData(ActualLobbyID, key, value))
                Plugin.logger.LogError($"Steam refused the lobby data \"{key}\" with {value?.Length ?? 0} characters.");
            LobbySetCache[key] = new Tuple<String, float>(value, Time.time + SET_DEADLINE);
        }

        public void SetLobbyMemberDataDedup(string key, string value)
        {
            if (!InLobby || !LobbyDataReady)
                return;

            // De-dup any lobby values since apparently Steam doesn't do that for you.
            if (LobbySetMemberCache.TryGetValue(key, out Tuple<String, float> oldValue) && oldValue.Item1 == value && Time.time < oldValue.Item2)
                return;

            SteamMatchmaking.SetLobbyMemberData(ActualLobbyID, key, value);
            LobbySetMemberCache[key] = new Tuple<String, float>(value, Time.time + SET_DEADLINE);
        }

        private void OnLobbyData(LobbyDataUpdate_t pCallback)
        {
            var lobby = new CSteamID(pCallback.m_ulSteamIDLobby);

            if (pCallback.m_bSuccess == 0 && lobby == RequestedLobby)
            {
                RequestedLobby = CSteamID.Nil;
                if (!InLobby)
                    NotificationText = "There is no lobby with this code. It may have been closed.";
            }

            if (pCallback.m_bSuccess == 0 || SteamMatchmaking.GetLobbyDataCount(lobby) == 0 || SteamMatchmaking.GetLobbyData(lobby, "hidden") == "true")
                OpenLobbies.Remove(lobby);
        }

        public bool IsClientIdMatched(CSteamID id)
        {
            return Plugin.BuildGUID == SteamMatchmaking.GetLobbyData(id, HASH_LOBBYDATA_BUILDID);
        }

        private void OnLobbyEnter(LobbyEnter_t pCallback)
        {
            if (!InLobby)
            {
                Plugin.logger.LogInfo("Joined a lobby after this was cancelled. Leaving it again.");
                SteamMatchmaking.LeaveLobby(new CSteamID(pCallback.m_ulSteamIDLobby));
                return;
            }

            Plugin.logger.LogInfo("Joined lobby!");
            CurrentBannedMembers.Clear();
            LobbySetCache.Clear();
            LobbySetMemberCache.Clear();
            finishedMatchId = string.Empty;
            CleanModConfigList();
            isListChanged = true;
            isChatOnlyLobby = false;
            RequestModReload = false;
            LoadedServerMods = false;
            ChatManager.instance.FullChatLinkLastRealIndex = 0;
            IngameNetManager.instance.isConnectedToServer = false;
            //instantActionConfigMenu.Method("SetMap", GameManager.GetGameModePrefab(currentGameMode)).GetValue();

            if (pCallback.m_EChatRoomEnterResponse != (uint)EChatRoomEnterResponse.k_EChatRoomEnterResponseSuccess)
            {
                NotificationText = $"Unknown error joining lobby. (Does it still exist?)\nCode: {pCallback.m_EChatRoomEnterResponse}";
                InLobby = false;
                return;
            }

            LobbyDataReady = true;
            ActualLobbyID = new CSteamID(pCallback.m_ulSteamIDLobby);

            ChatManager.instance.AppendToChatLink(ChatManager.HASH_USER_NULL, $"Lobby joined! Press {ChatManager.instance.GlobalChatKeybind} or {ChatManager.instance.TeamChatKeybind} to chat.");
            ChatManager.instance.AppendToChatLink(ChatManager.HASH_USER_NULL, "Use `/help` for availdable commands.");
            ChatManager.instance.AppendToChatLink(ChatManager.HASH_USER_NULL, $"");


            if (IsLobbyOwner)
            {
                OwnerID = SteamUser.GetSteamID();
                SetLobbyDataDedup("owner", OwnerID.ToString());
                SetLobbyDataDedup("build_id", Plugin.BuildGUID);
                SetLobbyDataDedup("lobbyname", LobbyName);
                if (!ShowOnList)
                    SetLobbyDataDedup("hidden", "true");
                if (MidgameJoin)
                    SetLobbyDataDedup("hotjoin", "true");
                if (nameTagsEnabled)
                    SetLobbyDataDedup("nameTags", "true");
                if (nameTagsForTeamOnly)
                    SetLobbyDataDedup("nameTagsForTeamOnly", "true");
                if (EnableGodInspect)
                    SetLobbyDataDedup("photoModeEnabled", "true");
                if (EnableWallhack)
                    SetLobbyDataDedup("wallhack", "true");
                if (LobbyNote != "")
                    // ok it's not a good idea to set the key to `customAnnouncement`, as in the cn build the announcement only can be seen after entering lobby  
                    SetLobbyDataDedup("lobbyNote", LobbyNote);


                bool needsToReload = false;
                List<PublishedFileId_t> mods = new List<PublishedFileId_t>();

                foreach (var mod in ModManager.instance.GetActiveMods())
                {
                    if (mod.workshopItemId.ToString() == "0")
                    {
                        mod.enabled = false;
                        needsToReload = true;
                    }
                    else
                        mods.Add(mod.workshopItemId);
                }

                if (needsToReload)
                    ModManager.instance.ReloadModContent();
                SetLobbyDataDedup("owner", OwnerID.ToString());
                SetLobbyDataDedup("mods", string.Join(",", mods.ToArray()));
                SteamMatchmaking.SetLobbyMemberData(ActualLobbyID, "loaded", "yes");
                SetLobbyDataDedup("started", "false");

                // have i said this part is from personperhaps?? when he is available
                ulong totalModSize = 0;

                foreach (PublishedFileId_t mod in mods)
                {
                    SteamUGC.GetItemInstallInfo(mod, out ulong size, out string folder, (1024 * 32), out uint timestamp);
                    Plugin.logger.LogInfo($"Checking mod {mod.m_PublishedFileId}, size: {size}");
                    totalModSize += size;
                }

                if (totalModSize > 0)
                {
                    SetLobbyDataDedup("modtotalsize", $"{Math.Round(totalModSize / Math.Pow(1024, 2), 2)}MB");
                }
                else
                {
                    SetLobbyDataDedup("modtotalsize", " Vanilla");
                }

            }
            else
            {
                OwnerID = new CSteamID(ulong.Parse(SteamMatchmaking.GetLobbyData(ActualLobbyID, "owner")));
                Plugin.logger.LogInfo($"Host ID: {OwnerID}");

                MainMenu.instance.OpenPageIndex(MainMenu.PAGE_INSTANT_ACTION);
                ReadyToPlay = false;

                /*
                if (Plugin.BuildGUID != SteamMatchmaking.GetLobbyData(ActualLobbyID, "build_id") && !AllowClientDifference)
                {
                    Plugin.logger.LogInfo("Build ID mismatch! Leaving lobby.");
                    NotificationText = "You cannot join this lobby because you and the host are using different versions of RavenM.";
                    SteamMatchmaking.LeaveLobby(ActualLobbyID);
                    return;
                }
                */
                if (!IsClientIdMatched(ActualLobbyID))
                {
                    isChatOnlyLobby = true;
                    ChatManager.instance.AppendToChatLink(ChatManager.HASH_USER_NULL, "You are chat only now due to client id mismatch so you will not enter game", ChatManager.HASH_COLOR_RED);
                }


                ServerMods.Clear();
                ModsToDownload.Clear();
                failedDownloads.Clear();
                string[] mods = SteamMatchmaking.GetLobbyData(ActualLobbyID, "mods").Split(',');
                foreach (string mod_str in mods)
                {
                    if (mod_str == string.Empty)
                        continue;
                    PublishedFileId_t mod_id = new PublishedFileId_t(ulong.Parse(mod_str));
                    if (mod_id.ToString() == "0")
                        continue;

                    ServerMods.Add(mod_id);

                    bool alreadyHasMod = false;
                    foreach (var mod in ModManager.instance.mods)
                    {
                        if (mod.workshopItemId == mod_id)
                        {
                            alreadyHasMod = true;
                            break;
                        }
                    }

                    if (!alreadyHasMod)
                    {
                        ModsToDownload.Add(mod_id);
                    }
                }
                SteamMatchmaking.SetLobbyMemberData(ActualLobbyID, "modsDownloaded", (ServerMods.Count - ModsToDownload.Count).ToString());
                TriggerModRefresh();
                bool nameTagsConverted = bool.TryParse(SteamMatchmaking.GetLobbyData(ActualLobbyID, "nameTags"), out bool nameTagsOn);
                if (nameTagsConverted)
                {
                    nameTagsEnabled = nameTagsOn;
                }
                else
                {
                    nameTagsEnabled = false;
                }
                bool nameTagsTeamOnlyConverted = bool.TryParse(SteamMatchmaking.GetLobbyData(ActualLobbyID, "nameTagsForTeamOnly"), out bool nameTagsForTeamOnlyOn);
                if (nameTagsTeamOnlyConverted)
                {
                    nameTagsForTeamOnly = nameTagsForTeamOnlyOn;
                }
                else
                {
                    nameTagsForTeamOnly = false;
                }
                if (SteamMatchmaking.GetLobbyData(ActualLobbyID, HASH_LOBBYDATA_STARTED) == HASH_LOBBYDATA_STARTED_YES && SteamMatchmaking.GetLobbyData(ActualLobbyID, HASH_LOBBYDATA_HOTJOIN) != HASH_LOBBYDATA_TRUE)
                {
                    isChatOnlyLobby = true;
                    /*
                    Plugin.logger.LogInfo("The game has already started :( Leaving lobby.");
                    NotificationText = "This lobby has already started a match and has disabled mid-game joining or is playing a gamemode that does not support it.";
                    SteamMatchmaking.LeaveLobby(ActualLobbyID);
                    */
                    ChatManager.instance.AppendToChatLink(ChatManager.HASH_USER_NULL, IsClientIdMatched(ActualLobbyID) ? "You are chat only now due to already started game, you can refresh it by command `/chatonly` when host is back from game" : "You are chat only now due to client id mismatch so you will not enter game", ChatManager.HASH_COLOR_RED);

                }
                EnableGodInspect = SteamMatchmaking.GetLobbyData(ActualLobbyID, "photoModeEnabled") == "true";
                EnableWallhack = SteamMatchmaking.GetLobbyData(ActualLobbyID, "wallhack") == "true";
                return;
            }
        }

        private void OnItemDownload(DownloadItemResult_t pCallback)
        {
            Plugin.logger.LogInfo($"Downloaded mod! {pCallback.m_nPublishedFileId} {pCallback.m_eResult}");
            if (ModsToDownload.Contains(pCallback.m_nPublishedFileId))
            {
                if (pCallback.m_eResult != EResult.k_EResultOK)
                {
                    failedDownloads.TryGetValue(pCallback.m_nPublishedFileId, out int failures);
                    failedDownloads[pCallback.m_nPublishedFileId] = ++failures;

                    if (failures < 3)
                        TriggerModRefresh();
                    else
                        NotificationText = $"Steam could not download a mod of this lobby ({pCallback.m_nPublishedFileId}: {pCallback.m_eResult}). Subscribe to it in the workshop, or join again to retry.";
                    return;
                }

                var mod = (ModInformation)typeof(ModManager).GetMethod("AddWorkshopItemAsMod", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(ModManager.instance, new object[] { pCallback.m_nPublishedFileId });
                mod.hideInModList = true;
                mod.enabled = false;

                ModsToDownload.Remove(pCallback.m_nPublishedFileId);

                if (InLobby && LobbyDataReady)
                    SteamMatchmaking.SetLobbyMemberData(ActualLobbyID, "modsDownloaded", (ServerMods.Count - ModsToDownload.Count).ToString());

                TriggerModRefresh();
            }
        }

        public string GetLobbyMemberData(CSteamID memberId, string key)
        {
            return SteamMatchmaking.GetLobbyMemberData(ActualLobbyID, memberId, key);
        }

        public string GetLobbyData(string key)
        {
            return SteamMatchmaking.GetLobbyData(ActualLobbyID, key);
        }

        public void TriggerModRefresh()
        {
            if (ModsToDownload.Count == 0)
            {
                Plugin.logger.LogInfo($"All server mods downloaded.");

                if (InLobby && LobbyDataReady && !IsLobbyOwner)
                {
                    List<bool> oldState = new List<bool>();

                    foreach (var mod in ModManager.instance.mods)
                    {
                        oldState.Add(mod.enabled);

                        mod.enabled = ServerMods.Contains(mod.workshopItemId);
                    }

                    // Clones the list of enabled mods.
                    ModManager.instance.ReloadModContent();
                    LoadedServerMods = true;

                    for (int i = 0; i < ModManager.instance.mods.Count; i++)
                        ModManager.instance.mods[i].enabled = oldState[i];
                }
            }
            else
            {
                var mod_id = ModsToDownload[0];
                bool isDownloading = SteamUGC.DownloadItem(mod_id, true);
                Plugin.logger.LogInfo($"Downloading mod with id: {mod_id} -- {isDownloading}");
            }
        }

        private void StartAsClient()
        {
            ReadyToPlay = true;
            var instantActionConfigMenu = Traverse.Create(InstantActionConfigMenu.instance);
            //No initial bots! Many errors otherwise!
            instantActionConfigMenu.Field("botAmountEagleIF").GetValue<TMP_InputField>().text = 0.ToString();
            instantActionConfigMenu.Field("botAmountRavenIF").GetValue<TMP_InputField>().text = 0.ToString();

            Plugin.logger.LogInfo("Check game parameters");
            // TO DO: further check for some modded game mode
            // can you fxxkin believe when you restart and back to here from ingame, the game mode is wrong one, the default value??? so the non-host client will stick into wrong mode. of course this is also because the game mode is set only when its changed
            instantActionConfigMenu.Method("SetGameMode", GetGameModeInfo(currentGameMode), !IsLobbyOwner).GetValue();

            instantActionConfigMenu.Method("StartGame").GetValue();
        }

        private void OnLobbyList(LobbyMatchList_t pCallback)
        {
            Plugin.logger.LogInfo("Got lobby list.");

            IsSearchingLobbies = false;
            LobbySearchTime = Time.unscaledTime;
            OpenLobbies.Clear();
            for (int i = 0; i < pCallback.m_nLobbiesMatching; i++)
                AddOpenLobby(SteamMatchmaking.GetLobbyByIndex(i));

            // Steam leaves out lobbies that are only for friends.
            int friendCount = SteamFriends.GetFriendCount(EFriendFlags.k_EFriendFlagImmediate);
            for (int i = 0; i < friendCount; i++)
            {
                var friend = SteamFriends.GetFriendByIndex(i, EFriendFlags.k_EFriendFlagImmediate);
                if (SteamFriends.GetFriendGamePlayed(friend, out var game)
                    && game.m_gameID.AppID() == SteamUtils.GetAppID()
                    && game.m_steamIDLobby.IsValid())
                    AddOpenLobby(game.m_steamIDLobby);
            }
        }

        private void AddOpenLobby(CSteamID lobby)
        {
            if (OpenLobbies.Contains(lobby))
                return;
            Plugin.logger.LogInfo($"Requesting lobby data for {lobby} -- {SteamMatchmaking.RequestLobbyData(lobby)}");
            OpenLobbies.Add(lobby);
        }

        /// <summary>
        /// A friend's invite was accepted while the game is running. If it isn't, Steam starts it with `+connect_lobby`.
        /// </summary>
        private void OnJoinRequested(GameLobbyJoinRequested_t pCallback)
        {
            Plugin.logger.LogInfo($"Invited to lobby {pCallback.m_steamIDLobby}");
            if (!InLobby || pCallback.m_steamIDLobby != ActualLobbyID)
                invitedLobby = pCallback.m_steamIDLobby;
        }

        /// <summary>
        /// Invites are not joined during a match, but once the player is back in the menu.
        /// </summary>
        private void UpdateInvite()
        {
            if (invitedLobby == CSteamID.Nil || MainMenu.instance == null || !ModManager.instance.contentHasFinishedLoading
                || InLobby && !LobbyDataReady)
                return;

            var lobby = invitedLobby;
            invitedLobby = CSteamID.Nil;
            if (InLobby)
                LeaveLobby();
            JoinLobby(lobby);
        }

        public void RefreshLobbies()
        {
            hasRequestLobbyListBefore = true;
            IsSearchingLobbies = true;
            LobbySearchTime = Time.unscaledTime;
            RequestedLobby = CSteamID.Nil;
            // Steam only looks nearby by default, but friends may live anywhere.
            SteamMatchmaking.AddRequestLobbyListDistanceFilter(ELobbyDistanceFilter.k_ELobbyDistanceFilterWorldwide);
            SteamMatchmaking.RequestLobbyList();
        }

        /// <summary>
        /// Show a lobby in the browser that may not be on the list.
        /// </summary>
        public void FindLobby(CSteamID lobby)
        {
            RequestedLobby = lobby;
            LobbySearchTime = Time.unscaledTime;
            SteamMatchmaking.RequestLobbyData(lobby);
        }

        /// <param name="code">The number that the lobby shows, or a full Steam id</param>
        public static bool TryParseLobbyId(string code, out CSteamID lobby)
        {
            lobby = CSteamID.Nil;
            if (uint.TryParse(code, out uint id))
                lobby = new CSteamID(new AccountID_t(id), (uint)EChatSteamIDInstanceFlags.k_EChatInstanceFlagLobby | (uint)EChatSteamIDInstanceFlags.k_EChatInstanceFlagMMSLobby, EUniverse.k_EUniversePublic, EAccountType.k_EAccountTypeChat);
            else if (ulong.TryParse(code, out ulong fullId))
                lobby = new CSteamID(fullId);
            return lobby.IsValid() && lobby.IsLobby();
        }

        // yeah some compatible ability with ravenm cn build
        public static bool HasPassword(CSteamID lobby)
        {
            return !string.IsNullOrEmpty(SteamMatchmaking.GetLobbyData(lobby, "lobbyPasssword"));
        }

        /// <summary>
        /// Open a lobby with the current settings.
        /// </summary>
        public void HostLobby()
        {
            if (InLobby)
                return;

            returnToPlayPage = MenuPage == MainMenu.PAGE_PLAY;
            if (returnToPlayPage)
                MainMenu.instance.OpenPageIndex(MainMenu.PAGE_INSTANT_ACTION);

            InLobby = true;
            IsLobbyOwner = true;
            LobbyDataReady = false;
            SteamMatchmaking.CreateLobby(PrivateLobby ? ELobbyType.k_ELobbyTypeFriendsOnly : ELobbyType.k_ELobbyTypePublic, int.Parse(LobbyMemberCap));

            ChatManager.instance.AppendToChatLink(ChatManager.HASH_USER_NULL, "Waiting Steam... If you are stuck in here for a long time, use `/forceback` to cancel");
        }

        public void JoinLobby(CSteamID lobby)
        {
            if (InLobby)
                return;

            if (HasPassword(lobby))
            {
                NotificationText = "This lobby has a password, which RavenM can't use yet.";
                return;
            }

            InLobby = true;
            IsLobbyOwner = false;
            LobbyDataReady = false;
            SteamMatchmaking.JoinLobby(lobby);
        }

        public void LeaveLobby()
        {
            // Everything else is reset by `OnLobbyLeavePatch`.
            SteamMatchmaking.LeaveLobby(ActualLobbyID);
            ModsToDownload.Clear();
        }

        /// <summary>
        /// Host only. Members leave by themselves when they are told to, and can't come back to this lobby.
        /// </summary>
        public void KickMember(CSteamID member)
        {
            if (!IsLobbyOwner || member == OwnerID)
                return;

            CurrentBannedMembers.Add(member);
            ChatManager.instance.SendLobbyChat($"/ban {member}");
            ChatManager.instance.AppendToChatLink(ChatManager.HASH_USER_NULL, $"Kicked {SteamFriends.GetFriendPersonaName(member)}");
        }

        private const string SIDE_MESSAGE = "setSide:";

        // The side to take once the Instant Action page is there, or -1
        internal int requestedSide = -1;

        /// <summary>
        /// In Spec Ops, everyone plays on the host's side. A campaign has its own sides.
        /// </summary>
        public bool IsSideFixed => GetLobbyData("gameMode") == BuiltInGameModeDict[BuiltInGameMode.SpecOps] && !CampaignBattle.IsLobbyInCampaign;

        /// <summary>
        /// Change our own side, both for Instant Action and for a campaign.
        /// </summary>
        /// <param name="team">0 for Eagle, 1 for Raven</param>
        public void SetSide(int team)
        {
            // The host is always on the blue side of a campaign.
            if (IsLobbyOwner && CampaignBattle.IsLobbyInCampaign)
                return;

            requestedSide = team;
            CampaignBattle.fightAgainstHost = team == 1;
        }

        /// <summary>
        /// Host only. Every player reports their own side, so this asks them to change it.
        /// </summary>
        public void MoveMember(CSteamID member, int team)
        {
            if (!IsLobbyOwner || IsSideFixed)
                return;

            if (member == SteamUser.GetSteamID())
                SetSide(team);
            else
                ChatManager.instance.SendLobbyChat($"{SIDE_MESSAGE}{member.m_SteamID}:{team}");
        }

        /// <param name="sender">As reported by Steam, not by the message</param>
        /// <returns>true if this was a change of sides and not something to show in the chat</returns>
        public bool OnSideMessage(CSteamID sender, string message)
        {
            if (!message.StartsWith(SIDE_MESSAGE, StringComparison.Ordinal))
                return false;

            // Only the host may do this.
            if (sender != OwnerID || IsLobbyOwner)
                return true;

            var parts = message.Substring(SIDE_MESSAGE.Length).Split(':');
            if (parts.Length != 2 || parts[0] != SteamUser.GetSteamID().m_SteamID.ToString() || parts[1] != "0" && parts[1] != "1")
                return true;

            SetSide(parts[1] == "1" ? 1 : 0);
            ChatManager.instance.AppendToChatLink(ChatManager.HASH_USER_NULL, "The host moved you to the other side.");
            return true;
        }

        private void Update()
        {
            Profiler.Begin(Profiler.Section.LobbyUpdate);
            UpdateLobby();
            Profiler.End(Profiler.Section.LobbyUpdate);
        }

        private void UpdateLobby()
        {
            if (GameManager.instance != null && !GameManager.IsInLoadingScreen())
            {
                CampaignBattle.UpdatePendingStart();
                CampaignBoardSync.UpdateHost();
            }

            if (GameManager.instance == null || GameManager.IsIngame(out _) || GameManager.IsInLoadingScreen())
                return;

            UpdateInvite();

            if (MainMenu.instance != null && InLobby && MenuPage < MainMenu.PAGE_INSTANT_ACTION)
            {
                // The host may choose between Instant Action and the campaigns. The settings we share come from the
                // Instant Action page though, which only exists after it was opened once.
                if (!IsLobbyOwner || InstantActionConfigMenu.instance == null)
                    MainMenu.instance.OpenPageIndex(MainMenu.PAGE_INSTANT_ACTION);
                else if (MenuPage != MainMenu.PAGE_PLAY)
                    MainMenu.instance.OpenPageIndex(MainMenu.PAGE_PLAY);
            }

            if (LoadedServerMods && RequestModReload)
            {
                LoadedServerMods = false;
                RequestModReload = false;
                ModManager.instance.ReloadModContent();
            }

            if (!LobbyDataReady)
                return;

            if (InLobby && !IsLobbyOwner && !isChatOnlyLobby && CampaignBattle.UpdateClient())
                return;

            // TODO: Ok. This is really bad. We should either:
            // A) Update the menu items only when they are changed, or,
            // B) Sidestep the menu entirely, and send the game information
            //     when the host starts.
            // The latter option is the cleanest and most efficient way, but
            // the former at least has visual input for the non-host clients,
            // which is also important.
            // InstantActionMaps.instance.gameModeDropdown.value = 0;
            // TODO: do not use index to select vehicle
            var instantActionConfigMenu = Traverse.Create(InstantActionConfigMenu.instance);
            var mapEntryData = instantActionConfigMenu.Field("selectedMap").GetValue<MapEntryData>();
            var playerTeamDD = instantActionConfigMenu.Field("playerTeamDD").GetValue<TMP_Dropdown>();
            var nightToggle = instantActionConfigMenu.Field("nightToggle").GetValue<Toggle>();
            if (isChatOnlyLobby)
            {
                SetLobbyMemberDataDedup("team", HASH_LOBBYDATAM_TEAM_GUEST);
                return;
            }

            // The page sets the side of the last match when it starts, which is also when it gets its map.
            if (requestedSide != -1 && mapEntryData != null)
            {
                playerTeamDD.value = requestedSide;
                requestedSide = -1;
            }

            // The host always is on the blue side of Conquest.
            if (IsLobbyOwner && BoardGame.Current != null)
            {
                SetLobbyMemberDataDedup("team", HASH_LOBBYDATAM_TEAM_E);
            }
            // Don't allow spectator.
            else if (playerTeamDD.value == 0)
            {
                SetLobbyMemberDataDedup("team", "E");
            }
            else if (playerTeamDD.value == 1)
            {
                SetLobbyMemberDataDedup("team", "R");
            }
            else if (playerTeamDD.value == 2)
            {
                SetLobbyMemberDataDedup("team", "I");
            }

            if (IsLobbyOwner)
            {
                SetLobbyDataDedup("gameMode", BuiltInGameModeDict[currentGameMode]);
                SetLobbyDataDedup("nightMode", nightToggle.isOn.ToString());
                SetLobbyDataDedup("botAmountEagle", instantActionConfigMenu.Field("botAmountEagleIF").GetValue<TMP_InputField>().text);
                SetLobbyDataDedup("botAmountRaven", instantActionConfigMenu.Field("botAmountRavenIF").GetValue<TMP_InputField>().text);
                SetLobbyDataDedup("respawnTime", instantActionConfigMenu.Field("respawnTimeIF").GetValue<TMP_InputField>().text);
                SetLobbyDataDedup("gameLength", instantActionConfigMenu.Field("gameLengthDD").GetValue<TMP_Dropdown>().value.ToString());
                SetLobbyDataDedup("map", mapEntryData.GetName());
                SetLobbyDataDedup("isOfficalMap", mapEntryData.IsOfficial().ToString());

                // For SpecOps.
                if (this.currentGameMode == BuiltInGameMode.SpecOps)
                {
                    SetLobbyDataDedup("team", playerTeamDD.value.ToString());
                }

                // Putting these together is expensive. Not every change goes through `isListChanged` though, so look at
                // them again now and then.
                bool updateLists = isListChanged || Time.unscaledTime >= nextListUpdateTime;
                if (updateLists)
                {
                    isListChanged = false;
                    nextListUpdateTime = Time.unscaledTime + 0.5f;
                }

                for (int i = 0; i < 2 && updateLists; i++)  // the `i` is team index
                {
                    var teamInfo = GameManager.instance.gameInfo.team[i];

                    var weaponList = new List<string>();
                    foreach (var tierdWeapon in teamInfo.availableWeapons.AllAsTieredWeaponEntries())
                    {
                        weaponList.Add($"{(int)tierdWeapon.tier}#{tierdWeapon.entry.nameHash}");
                    }
                    string weaponString = string.Join(",", weaponList.ToArray());
                    SetLobbyDataDedup(i + "weapons", weaponString);

                    foreach (var vehicleDict in teamInfo.vehicleSlot)
                    {
                        var vehicles = new List<string>();
                        var type = vehicleDict.Key;
                        var slotInfo = vehicleDict.Value;

                        foreach (var vehicleInfo in slotInfo.All())
                        {
                            bool isDefault = true; // Default vehicle.
                            int idx = Array.IndexOf(ActorManager.instance.defaultVehiclePrefabs, vehicleInfo.prefab);

                            if (idx == -1)
                            {
                                isDefault = false;
                                idx = sortedModdedVehicles.IndexOf(vehicleInfo.prefab);
                            }

                            // The others would not know what this is.
                            if (idx == -1)
                                continue;

                            if (slotInfo.IsAvailable(vehicleInfo, out var tier))
                                vehicles.Add($"{isDefault}#{(int)tier}#{idx}");
                        }

                        SetLobbyDataDedup(i + "vehicle_" + type, vehicles.Count == 0 ? "NULL" : string.Join(",", vehicles.ToArray()));
                    }

                    List<GameObject> moddedTurrets = null;
                    foreach (var turretPrefab in teamInfo.turretSlot)
                    {
                        var turrets = new List<string>();
                        var type = turretPrefab.Key;
                        var slotInfo = turretPrefab.Value;

                        foreach (var vInfo in slotInfo.All())
                        {
                            bool isDefault = true; // Default turret.
                            int idx = Array.IndexOf(ActorManager.instance.defaultTurretPrefabs, vInfo.prefab);

                            if (idx == -1)
                            {
                                isDefault = false;
                                moddedTurrets ??= GetSortedModdedTurrets();
                                idx = moddedTurrets.IndexOf(vInfo.prefab);
                            }

                            if (idx == -1)
                                continue;

                            if (slotInfo.IsAvailable(vInfo, out var tier))
                                turrets.Add($"{isDefault}#{(int)tier}#{idx}");
                        }

                        SetLobbyDataDedup(i + "turret_" + type, turrets.Count == 0 ? "NULL" : string.Join(",", turrets.ToArray()));
                        //Plugin.logger.LogInfo(SteamMatchmaking.GetLobbyData(ActualLobbyID, i + "turret_" + type));

                    }
                }

                for (int i = 0; i < 2; i++)
                {
                    var teamInfo = GameManager.instance.gameInfo.team[i];

                    SetLobbyDataDedup(i + "skin", teamInfo.skin == null ? "Default" : teamInfo.skin.name);
                    SetLobbyDataDedup(i + "color", ColorUtility.ToHtmlStringRGB(teamInfo.teamColor));
                    SetLobbyDataDedup(i + "name", teamInfo.teamName == null ? (i == 0 ? "EAGLE" : "RAVEN") : teamInfo.teamName);
                }

                for (int i = 0; i < GameManager.instance.gameInfo.activeMutators.Count; i++)
                {
                    var serializedMutator = new SerializedMutatorInfo(
                        GameManager.instance.gameInfo.activeMutators.ElementAt(i));
                    SetLobbyDataDedup(i + HASH_LOBBYDATAH_MUTATOR
                        , JsonUtility.ToJson(serializedMutator));
                }
                SetLobbyDataDedup(HASH_LOBBYDATA_MUTATORCOUNT
                    , GameManager.instance.gameInfo.activeMutators.Count.ToString());

                if (returnToPlayPage)
                {
                    returnToPlayPage = false;
                    MainMenu.instance.OpenPageIndex(MainMenu.PAGE_PLAY);
                }
            }
            else if (SteamMatchmaking.GetLobbyMemberData(ActualLobbyID, SteamUser.GetSteamID(), "loaded") == "yes")
            {
                var modeType = GetGameMode(SteamMatchmaking.GetLobbyData(ActualLobbyID, "gameMode"));
                if (modeType != currentGameMode)  // FIXME: the game mode should be chosen after the map is selected?
                    instantActionConfigMenu.Method("SetGameMode", GetGameModeInfo(modeType), true).GetValue();
                var isNightEnable = bool.Parse(SteamMatchmaking.GetLobbyData(ActualLobbyID, "nightMode"));
                InstantActionConfigMenu.instance.ToggleNight(isNightEnable);
                nightToggle.isOn = isNightEnable;
                instantActionConfigMenu.Field("configFlagsToggle").GetValue<Toggle>().isOn = false;
                instantActionConfigMenu.Field("botAmountEagleIF").GetValue<TMP_InputField>().text = SteamMatchmaking.GetLobbyData(ActualLobbyID, "botAmountEagle");
                instantActionConfigMenu.Field("botAmountRavenIF").GetValue<TMP_InputField>().text = SteamMatchmaking.GetLobbyData(ActualLobbyID, "botAmountRaven");
                instantActionConfigMenu.Field("respawnTimeIF").GetValue<TMP_InputField>().text = SteamMatchmaking.GetLobbyData(ActualLobbyID, "respawnTime");
                instantActionConfigMenu.Field("gameLengthDD").GetValue<TMP_Dropdown>().value = int.Parse(SteamMatchmaking.GetLobbyData(ActualLobbyID, "gameLength"));

                // For SpecOps.
                if (modeType == BuiltInGameMode.SpecOps)
                {
                    playerTeamDD.value = int.Parse(SteamMatchmaking.GetLobbyData(ActualLobbyID, "team"));
                }

                if (!ModManager.instance.contentHasFinishedLoading)
                    return;

                bool doubleCheck = false; //fix for entering into the wrong map with midgame joining, if is `true` then the check is pass
                bool isTargetOfficialMap = bool.Parse(SteamMatchmaking.GetLobbyData(ActualLobbyID, "isOfficalMap"));
                string targetMapName = SteamMatchmaking.GetLobbyData(ActualLobbyID, "map");
                if (mapEntryData.GetName() != targetMapName | isTargetOfficialMap != mapEntryData.IsOfficial())
                {
                    var mapPicker = FindObjectOfType<MapPicker>(includeInactive: true);
                    if (!mapPicker.gameObject.activeInHierarchy)
                        MainMenu.instance.OpenPageIndex(MainMenu.PAGE_MAP_PICKER);
                    isChangingList = true;
                    foreach (var entry in Traverse.Create(FindObjectOfType<MapPicker>(includeInactive: true)).Field("entryPanels").GetValue<List<PickerEntryObject>>())
                    {

                        if (entry.entryData.GetName() == targetMapName && isTargetOfficialMap == entry.entryData.IsOfficial())
                        {
                            if (doubleCheck)
                                ChatManager.instance.InteralMessageToAppend = "Duplicated map issued, ask host to check whether the map is same together!";
                            else
                            {
                                entry.Select();
                                doubleCheck = true; //just to be safe
                            }
                        }
                    }
                    isChangingList = false;
                }
                else
                    doubleCheck = true;


                for (int i = 0; i < 2; i++)
                {
                    var teamInfo = GameManager.instance.gameInfo.team[i];

                    var originalWeaponList = SteamMatchmaking.GetLobbyData(ActualLobbyID, i + "weapons");
                    if (currentWeaponList[i] == originalWeaponList)
                        goto SetupVehicles;
                    isChangingList = true;
                    teamInfo.ClearWeaponEntries();
                    string[] weaponList = originalWeaponList.Split(',');
                    foreach (string weapon_str in weaponList)
                    {
                        if (weapon_str == string.Empty)
                            continue;

                        string[] weaponInfo = weapon_str.Split('#');

                        // isNull check waow from ravenmcn
                        if (weaponInfo.Length < 2)
                        {
                            Plugin.logger.LogError($"Invaild weapon info: {weapon_str}");
                            continue;
                        }
                        int hash = int.Parse(weaponInfo[1]);
                        var weapon = NetActorController.GetWeaponEntryByHash(hash);
                        if (weapon == null)
                        {
                            Plugin.logger.LogError($"null weapon: {weapon_str}");
                            continue;
                        }
                        teamInfo.AddWeaponEntry(weapon, (RarityTier)int.Parse(weaponInfo[0]));
                    }
                    currentWeaponList[i] = SteamMatchmaking.GetLobbyData(ActualLobbyID, i + "weapons");
                    isChangingList = false;

                SetupVehicles:
                    bool changedVehicles = false;
                    foreach (var type in VehicleSpawner.ALL_VEHICLE_TYPES)
                    {
                        var vehicleList = SteamMatchmaking.GetLobbyData(ActualLobbyID, i + "vehicle_" + type);

                        if (vehicleList == currentVehicleList[i][type])
                            continue;

                        isChangingList = true;
                        teamInfo.vehicleSlot[type].ClearEntries();
                        string[] vehicleListReal = vehicleList.Split(',');
                        foreach (string vehicle_str in vehicleListReal)
                        {
                            if (vehicle_str == string.Empty)
                                continue;
                            string[] vehicleInfo = vehicle_str.Split('#');
                            if (vehicleInfo.Count() < 3)
                            {
                                Plugin.logger.LogInfo(vehicle_str);
                                continue;
                            }

                            int idx = int.Parse(vehicleInfo[2]);
                            IList<GameObject> prefabs = bool.Parse(vehicleInfo[0]) ? (IList<GameObject>)ActorManager.instance.defaultVehiclePrefabs : sortedModdedVehicles;
                            if (idx < 0 || idx >= prefabs.Count)
                            {
                                Plugin.logger.LogError($"Unknown vehicle: {vehicle_str}");
                                continue;
                            }
                            GameObject prefab = prefabs[idx];
                            teamInfo.AddVehicle(type, (RarityTier)int.Parse(vehicleInfo[1]), VehicleInfo.GetFromPrefab(prefab));

                        }
                        currentVehicleList[i][type] = vehicleList;
                        isChangingList = false;
                        changedVehicles = true;
                    }

                    bool changedTurrets = false;
                    foreach (var type in TurretSpawner.ALL_TURRET_TYPES)
                    {
                        var turretList = SteamMatchmaking.GetLobbyData(ActualLobbyID, i + "turret_" + type);

                        if (turretList == currentTurretList[i][type])
                            continue;

                        isChangingList = true;
                        teamInfo.turretSlot[type].ClearEntries();
                        string[] turretListReal = turretList.Split(',');

                        foreach (string turret_str in turretListReal)
                        {
                            if (turret_str == string.Empty)
                                continue;

                            string[] turretInfo = turret_str.Split('#');
                            if (turretInfo.Length < 3)
                            {
                                Plugin.logger.LogInfo(turret_str);
                                continue;
                            }
                            int idx = int.Parse(turretInfo[2]);
                            IList<GameObject> prefabs = bool.Parse(turretInfo[0]) ? (IList<GameObject>)ActorManager.instance.defaultTurretPrefabs : GetSortedModdedTurrets();
                            if (idx < 0 || idx >= prefabs.Count)
                            {
                                Plugin.logger.LogError($"Unknown turret: {turret_str}");
                                continue;
                            }
                            GameObject prefab = prefabs[idx];
                            teamInfo.AddTurret(type, (RarityTier)int.Parse(turretInfo[1]), VehicleInfo.GetFromPrefab(prefab));
                        }
                        currentTurretList[i][type] = turretList;
                        changedTurrets = true;
                        isChangingList = false;
                    }

                    if (changedVehicles || changedTurrets)
                        GamePreview.UpdatePreview();

                    var skin = SteamMatchmaking.GetLobbyData(ActualLobbyID, i + "skin");
                    if (skin == currentSkinList[i])
                        goto TeamConfigSetup;
                    isChangingList = true;
                    teamInfo.skin = null;
                    foreach (var actorSkin in ModManager.instance.actorSkins)
                    {
                        if (actorSkin.armSkin != null & actorSkin.name == skin)
                        {
                            try { teamInfo.skin = actorSkin; }
                            catch (Exception e) { Plugin.logger.LogError(e); }
                            break;
                        }
                    }
                    GamePreview.UpdatePreview();
                    currentSkinList[i] = skin;
                    isChangingList = false;
                TeamConfigSetup:
                    if (ColorUtility.TryParseHtmlString("#" + SteamMatchmaking.GetLobbyData(ActualLobbyID, i + "color"), out var color))
                        teamInfo.teamColor = color;
                    teamInfo.teamName = SteamMatchmaking.GetLobbyData(ActualLobbyID, i + "name");
                }
                isListChanged = false;

                var mutatorCountString = SteamMatchmaking.GetLobbyData(LobbySystem.instance.ActualLobbyID, HASH_LOBBYDATA_MUTATORCOUNT);
                if (int.TryParse(mutatorCountString, out int mutatorCount))
                {
                    for (int i = 0; i < mutatorCount; i++)
                    {
                        while (currentMutatorList.Count <= i)
                            currentMutatorList.Add(null);
                        string configStr = SteamMatchmaking.GetLobbyData(LobbySystem.instance.ActualLobbyID, i + HASH_LOBBYDATAH_MUTATOR);
                        if (configStr != currentMutatorList[i])
                            JsonUtility.FromJson<SerializedMutatorInfo>(configStr)
                                .Deserialize(GameManager.instance.gameInfo);
                        currentMutatorList[i] = configStr;
                    }
                }


                if (doubleCheck == false)
                    return;

                // manually check by player to start game is better I think
                // no 
                if (SteamMatchmaking.GetLobbyData(ActualLobbyID, "started") == "yes"
                    && !HasFinishedMatch(GetLobbyData(HASH_LOBBYDATA_MATCHID)))
                {
                    StartAsClient();
                }

            }
        }

        public static int MenuPage => (int)typeof(MainMenu).GetField("page", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(MainMenu.instance);

        /// <summary>
        /// The host started the lobby from the page with Instant Action and Campaigns, and has yet to choose one.
        /// </summary>
        public bool returnToPlayPage = false;

        public bool HasDialog => NotificationText != string.Empty || CampaignBattle.HasPendingStart || IntentionToStart;

        /// <summary>
        /// Messages and questions that are shown in front of everything else.
        /// </summary>
        private void DrawDialogs()
        {
            if (GameManager.IsInMainMenu() && NotificationText != string.Empty)
            {
                if (MenuGui.Dialog("RAVENM", NotificationText, "OK") == 0)
                    NotificationText = string.Empty;
            }
            // Cancelling is not possible here, as the campaign has already moved on to the battle.
            else if (CampaignBattle.HasPendingStart)
            {
                if (MenuGui.Dialog("WAITING FOR PLAYERS", "The battle will start when everyone has finished loading.", "START NOW") == 0)
                    HasCommittedToStart = true;
            }
            else if (GameManager.IsInMainMenu() && IntentionToStart)
            {
                int choice = MenuGui.Dialog("NOT EVERYONE IS READY", "Some players are still loading. Starting without them is experimental and may cause problems. Are you sure?", "WAIT", "START ANYWAY");
                if (choice != -1)
                    IntentionToStart = false;
                if (choice == 1)
                {
                    HasCommittedToStart = true;
                    InstantActionConfigMenu.instance.StartGame();
                }
            }
        }

        private void OnGUI()
        {
            Profiler.Begin(Profiler.Section.LobbyGui);
            DrawLobbyUI();
            Profiler.End(Profiler.Section.LobbyGui);
        }

        private void DrawLobbyUI()
        {
            if (GameManager.instance == null || GameManager.IsInLoadingScreen())
                return;

            DrawDialogs();

            // The menu has `MultiplayerScreen` for the rest.
            if (!GameManager.IsIngame(out _) || (Settings.showInLobbyMenuAtPauseMenu.Value ? (IngameMenuUi.instance != null && !IngameMenuUi.instance.canvas.enabled) : (LoadoutUi.instance != null && LoadoutUi.HasBeenClosed())))
                return;

            var lobbyStyle = new GUIStyle(GUI.skin.box);
            lobbyStyle.normal.background = LobbyBackground;

            var windowRect = new Rect(10f, 10f, 150f, 500f);
            var windowRectForHiddenInLobbyMenu = new Rect(10f, 10f, 150f, 32f);

            if (InLobby && LobbyDataReady)
            {
                GUILayout.BeginArea(shouldHideInLobbyMenu ? windowRectForHiddenInLobbyMenu : windowRect, string.Empty);
                GUILayout.BeginVertical(lobbyStyle);

                GUILayout.BeginHorizontal();
                GUILayout.FlexibleSpace();
                if (!shouldHideInLobbyMenu && GUILayout.Button(shouldShowMoreOptions ? "<" : "..."))
                    shouldShowMoreOptions = !shouldShowMoreOptions;
                if (GUILayout.Button($"{(shouldHideInLobbyMenu ? "HIDDEN - RavenM" : SteamMatchmaking.GetLobbyData(ActualLobbyID, "lobbyname"))}"))
                {
                    shouldHideInLobbyMenu = !shouldHideInLobbyMenu;
                }
                GUILayout.FlexibleSpace();
                GUILayout.EndHorizontal();
                GUILayout.Space(15f);
                if (shouldHideInLobbyMenu)
                    goto CancelShowingInLobbbyDetail;

                GUILayout.BeginHorizontal();
                GUILayout.FlexibleSpace();
                GUILayout.Label(ActualLobbyID.GetAccountID().ToString());
                if (GUILayout.Button("COPY ID"))
                {
                    GUIUtility.systemCopyBuffer = ActualLobbyID.GetAccountID().ToString();
                }
                GUILayout.FlexibleSpace();
                GUILayout.EndHorizontal();

                GUILayout.Space(3f);

                var modList = SteamMatchmaking.GetLobbyData(ActualLobbyID, "mods");
                var modCount = modList != string.Empty ? modList.Split(',').Length : 0;
                var modSize = SteamMatchmaking.GetLobbyData(ActualLobbyID, "modtotalsize");
                GUILayout.BeginHorizontal();
                GUILayout.FlexibleSpace();
                if (modCount == 0)
                    GUILayout.Label($"NO MOD");
                else
                    GUILayout.Label($"MODS: {modCount} | {modSize}");
                GUILayout.FlexibleSpace();
                GUILayout.EndHorizontal();

                var members = GetLobbyMembers();
                int len = members.Count;
                GUILayout.BeginHorizontal();
                GUILayout.FlexibleSpace();
                GUILayout.Label($"MEMBERS ({len}/{SteamMatchmaking.GetLobbyMemberLimit(ActualLobbyID)}):");
                GUILayout.FlexibleSpace();
                GUILayout.EndHorizontal();

                // more options
                guiScrollPosition = GUILayout.BeginScrollView(guiScrollPosition, GUILayout.Height(250));
                if (shouldShowMoreOptions)
                {
                    if (Settings.debugMode.Value)
                    {
                        if (GUILayout.Button("Force back"))
                            ChatManager.instance.AppendToChatLink(ChatManager.HASH_USER_NULL, "/forceback");
                        if (GUILayout.Button("Send test packet"))
                            IngameNetManager.instance.SendInteralMessagePacket("Test");
                    }
                    if (Plugin.instance.hasDetectedException && GUILayout.Button("Save error log"))
                        SaveAndOpenErrorLogFile();
                    if (GUILayout.Button("Open data directory"))
                        OpenStorageDirectory();
                    if (GUILayout.Button("Save lobby info"))
                        SaveLobbyInfo();
                    if (GUILayout.Button("Reset connection"))
                    {
                        ChatManager.instance.AppendToChatLink(ChatManager.HASH_USER_NULL, "Re-connect maunally");
                        IngameNetManager.instance.StartCoroutine(IngameNetManager.instance.RepeatTryConnect());
                    }
                    goto CancelShowInLobbyMenu;
                }
                for (int i = 0; i < len; i++)
                {
                    var memberId = members[i];

                    string team = SteamMatchmaking.GetLobbyMemberData(ActualLobbyID, memberId, "team");
                    string name = SteamFriends.GetFriendPersonaName(memberId);

                    string modsDownloaded = SteamMatchmaking.GetLobbyMemberData(ActualLobbyID, memberId, "modsDownloaded");
                    // Can't use ServerMods.Count for the lobby owner.
                    string totalMods = SteamMatchmaking.GetLobbyData(ActualLobbyID, "mods").Split(',').Length.ToString();

                    string readyColor = "";
                    if (GameManager.IsIngame(out _) && ActorManager.instance.actors != null)
                    {
                        foreach (Actor actor in ActorManager.instance.actors)
                        {
                            if (actor != null && string.Equals(actor.name, name, StringComparison.OrdinalIgnoreCase))
                                readyColor = actor.dead ? "#fbff00" : "#00FF00";
                        }
                    }

                    // Not in the match, or not yet.
                    if (readyColor == "")
                        readyColor = (GameManager.IsInMainMenu() ? SteamMatchmaking.GetLobbyMemberData(ActualLobbyID, memberId, "loaded") == "yes"
                                                                        : SteamMatchmaking.GetLobbyMemberData(ActualLobbyID, memberId, "ready") == "yes")
                                                                        ? "#00FF00" : "red";


                    if (memberId != SelectedMemberPrompt)
                    {
                        GUILayout.BeginHorizontal();
                        if (Settings.showInLobbyMenuFriendship.Value)
                        {
                            if (SteamFriends.GetFriendRelationship(memberId) == EFriendRelationship.k_EFriendRelationshipFriend)
                                GUILayout.Box("F");
                            else
                            {
                                GUILayout.Box(" ");
                            }
                        }
                        if (SteamMatchmaking.GetLobbyMemberData(ActualLobbyID, memberId, "loaded") == "yes")
                        {
                            string teamColorString;
                            if (team == "R") teamColorString = "red";
                            else if (team == "E") teamColorString = "#00FFF7";
                            else teamColorString = "white";
                            GUILayout.Box($"<color={teamColorString}>{team}</color>");
                        }
                        else
                            GUILayout.Box($"({modsDownloaded}/{totalMods})");
                        GUILayout.Space(3);
                        var previousColor = GUI.backgroundColor;
                        if (Voice.VoiceChat.instance.IsSpeaking(memberId.m_SteamID))
                            GUI.backgroundColor = MenuGui.GREEN;
                        GUILayout.Box($"<color={readyColor}>{name}</color>");
                        GUI.backgroundColor = previousColor;
                        GUILayout.FlexibleSpace();
                        GUILayout.EndHorizontal();

                        if (Event.current.type == EventType.Repaint
                            && GUILayoutUtility.GetLastRect().Contains(Event.current.mousePosition)
                            && Input.GetMouseButtonUp(1)
                            && IsLobbyOwner
                            && memberId != SteamUser.GetSteamID())
                        {
                            SelectedMemberPrompt = memberId;
                        }

                        if (memberId == SteamUser.GetSteamID() && Voice.VoiceChat.instance.Mode != Voice.VoiceMode.Off)
                        {
                            var voice = Voice.VoiceChat.instance;
                            string text = voice.IsMuted ? $"<color=red>YOU ARE MUTED</color> - UNMUTE ({voice.MuteKeyName})" : $"MUTE YOURSELF ({voice.MuteKeyName})";
                            if (GUILayout.Button(text))
                                voice.IsMuted = !voice.IsMuted;
                        }
                        if (Voice.VoiceChat.instance.HasVoice(memberId.m_SteamID))
                        {
                            float volume = Voice.VoiceChat.instance.GetVolume(memberId.m_SteamID);
                            float changed = GUILayout.HorizontalSlider(volume, 0f, Voice.VoiceVolumes.MAX);
                            if (changed != volume)
                                Voice.VoiceChat.instance.SetVolume(memberId.m_SteamID, changed);
                        }
                    }
                    else
                    {
                        if (GUILayout.Button($"COPY ID OF {name}"))
                        {
                            GUIUtility.systemCopyBuffer = memberId.ToString();
                        }

                        if (Event.current.type == EventType.Repaint
                            && !GUILayoutUtility.GetLastRect().Contains(Event.current.mousePosition)
                            && Input.GetMouseButtonDown(0) || Input.GetMouseButton(1))
                            SelectedMemberPrompt = CSteamID.Nil;
                    }
                }
            CancelShowInLobbyMenu:
                GUILayout.EndScrollView();

            CancelShowingInLobbbyDetail:
                GUILayout.EndVertical();
                GUILayout.EndArea();

            }
        }
    }
}
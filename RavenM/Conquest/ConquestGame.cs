using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using HarmonyLib;
using Ravenfield.Campaign;
using Ravenfield.Configuration;
using SimpleJSON;
using Steamworks;
using UnityEngine;

namespace RavenM.Conquest
{
    /// <summary>
    /// The option for battles without an end would keep everyone away from the board.
    /// </summary>
    [HarmonyPatch(typeof(VictoryUi), nameof(VictoryUi.EndGame))]
    public class EndBattlePatch
    {
        static void Prefix(ref bool allowContinueBattle)
        {
            if (LobbySystem.instance.InLobby && CampaignBattle.IsLobbyInCampaign)
                allowContinueBattle = false;
        }
    }

    /// <summary>
    /// The classic Conquest on the host. The board is part of the main menu, and each battle is an Instant Action match.
    /// It is shared with the lobby in the same way as the board of the game's own Conquest.
    /// </summary>
    public class ConquestGame : ICampaignBoard
    {
        private const int HOST_TEAM = 0;
        private const int ENEMY_TEAM = 1;
        private const float AI_DELAY = 1.2f;

        // The game's Battle mode only lets this part of each team into the match, by its number of units.
        private static readonly float[] ACTIVE_SOLDIERS = { 0.6f, 0.8f, 1f };

        private static string SavePath => Path.Combine(Plugin.storageDirectoryPath, "Conquest.json");

        /// <summary>
        /// The running game, or null. Only the host has it.
        /// </summary>
        public static ConquestGame Current { get; private set; }

        public static bool HasSave => File.Exists(SavePath);

        public readonly ConquestState State;
        private readonly System.Random random = new System.Random();
        private readonly ConquestAI ai;
        private float nextAIMove;

        // Tells our battle apart from any other level.
        private GameModeParameters battleParameters;

        public int HostTeam => HOST_TEAM;

        private ConquestGame(ConquestState state)
        {
            State = state;
            ai = new ConquestAI(ENEMY_TEAM, random);
        }

        /// <summary>
        /// Is the board open in the main menu?
        /// </summary>
        public static bool IsOnBoard => Current != null && GameManager.instance != null
            && GameManager.IsInMainMenu() && !GameManager.IsInLoadingScreen();

        #region Start and end

        public static void StartNew(ConquestState board)
        {
            board.Start(HOST_TEAM);
            Open(new ConquestGame(board));
            Current.Save();
        }

        /// <returns>false if there is no usable save</returns>
        public static bool Continue()
        {
            try
            {
                Open(new ConquestGame(ConquestState.FromJson(JSON.Parse(File.ReadAllText(SavePath)))));
                return true;
            }
            catch (Exception e)
            {
                Plugin.logger.LogError($"Cannot load the Conquest game: {e}");
                return false;
            }
        }

        private static void Open(ConquestGame game)
        {
            CampaignBoardSync.Close();
            Current = game;
            LobbySystem.instance.SetLobbyDataDedup("started", "false");
            LobbySystem.instance.SetLobbyDataDedup(CampaignBattle.LOBBYDATA_STATE, CampaignBattle.LOBBYDATA_STATE_BOARD);
        }

        /// <summary>
        /// Go back to the lobby. The game can be continued later.
        /// </summary>
        public static void Leave()
        {
            if (Current == null)
                return;

            Current = null;
            CampaignBoardSync.Close();
            LobbySystem.instance.SetLobbyDataDedup(CampaignBattle.LOBBYDATA_STATE, CampaignBattle.LOBBYDATA_STATE_NONE);
        }

        private void Save()
        {
            try
            {
                Directory.CreateDirectory(Plugin.storageDirectoryPath);
                if (State.Winner != -1)
                    File.Delete(SavePath);
                else
                    File.WriteAllText(SavePath, State.ToJson().ToString());
            }
            catch (Exception e)
            {
                Plugin.logger.LogError($"Cannot save the Conquest game: {e}");
            }
        }

        #endregion

        #region Board

        public void Update()
        {
            if (!State.IsWaitingForMove || State.Turn != ENEMY_TEAM || CampaignBoardSync.CurrentCommander != 0)
            {
                nextAIMove = Time.unscaledTime + AI_DELAY;
                return;
            }
            if (Time.unscaledTime < nextAIMove)
                return;

            nextAIMove = Time.unscaledTime + AI_DELAY;
            ai.MakeMove(State);
            OnMoved();
        }

        public JSONNode Capture(out int turnTeam)
        {
            turnTeam = State.IsWaitingForMove ? State.Turn : -1;
            return State.ToJson();
        }

        public string TryMove(JSONNode move) => TryMove(ENEMY_TEAM, move);

        public string TryMove(int team, JSONNode move)
        {
            string error;
            switch (move["type"].Value)
            {
                case "move": error = State.Move(team, move["from"].AsInt, move["to"].AsInt, move["count"].AsInt); break;
                case "recruit": error = State.Recruit(team, move["to"].AsInt); break;
                case "end": error = State.EndTurn(team); break;
                default: return "This move is unknown.";
            }
            if (error == null)
                OnMoved();
            return error;
        }

        public static JSONNode MoveUnits(int from, int to, int count)
        {
            var move = new JSONObject();
            move["type"] = "move";
            move["from"] = from;
            move["to"] = to;
            move["count"] = count;
            return move;
        }

        public static JSONNode Recruit(int to)
        {
            var move = new JSONObject();
            move["type"] = "recruit";
            move["to"] = to;
            return move;
        }

        public static JSONNode EndTurn()
        {
            var move = new JSONObject();
            move["type"] = "end";
            return move;
        }

        private void OnMoved()
        {
            if (State.Battle != null && State.Battle.MapId == string.Empty)
                ChooseFirstMap();
            Save();
        }

        #endregion

        #region Battle

        /// <summary>
        /// Maps in the order of the game. Leaves out those with their own game mode, as they can't be used for a battle.
        /// </summary>
        private static Dictionary<string, MapEntryData> GetMaps(bool useWorkshop)
        {
            var maps = new Dictionary<string, MapEntryData>();
            foreach (var entry in ModManager.AllBuiltInMaps())
                Add(entry.sceneName, entry);

            if (useWorkshop)
            {
                // Friends load the same mods.
                foreach (var mod in ModManager.instance.GetActiveMods().Where(x => x.workshopItemId.m_PublishedFileId != 0))
                {
                    foreach (var map in mod.mapEntries)
                    {
                        map.Value.GetOrLoadMetadata();
                        Add($"{mod.workshopItemId.m_PublishedFileId}/{map.Key}", map.Value);
                    }
                }
            }

            void Add(string id, MapEntryData entry)
            {
                // Those belong to their city.
                if (entry.sceneName != null && entry.sceneName.StartsWith(ConquestCityMaps.SCENE_PREFIX))
                    return;
                if (entry.metaData.visibleInInstantAction && !entry.metaData.hasBuiltInGameMode)
                    maps[id] = entry;
            }
            return maps;
        }

        private const string CITY_MAP = "city/";

        /// <summary>
        /// A city with its own map uses it. The host can still take another one.
        /// </summary>
        private void ChooseFirstMap()
        {
            var point = State.Points[State.Battle.To];
            if (point.City != string.Empty && ConquestCityMaps.Find(point.City) != null)
                State.SetMap(CITY_MAP + point.City, point.Name);
            else
                ChooseMap();
        }

        /// <returns>null if the map is not there any more</returns>
        private static MapEntryData FindMap(string id)
        {
            if (id.StartsWith(CITY_MAP))
                return ConquestCityMaps.Find(id.Substring(CITY_MAP.Length));
            return GetMaps(true).TryGetValue(id, out var entry) ? entry : null;
        }

        /// <summary>
        /// Take a random map that fits the number of units.
        /// </summary>
        public void ChooseMap()
        {
            var maps = GetMaps(State.Settings.UseWorkshopMaps);
            State.ChooseMap(maps.Select(x => new ConquestMapInfo
            {
                Id = x.Key,
                Name = string.IsNullOrEmpty(x.Value.GetName()) ? x.Key : x.Value.GetName(),
                Soldiers = x.Value.metaData.suggestedBots,
            }), random);
            Save();
        }

        public void AutoResolve()
        {
            if (State.Battle == null)
                return;
            State.AutoResolve(random);
            OnMoved();
        }

        public void StartBattle()
        {
            var battle = State.Battle;
            if (battle == null)
                return;

            var entry = FindMap(battle.MapId);
            if (entry == null)
            {
                // A mod may have been turned off since the game was saved.
                ChooseMap();
                entry = FindMap(battle.MapId);
            }

            var mode = GameManager.GetBuiltInGameModeByName("Battle");
            var gameInfo = GameManager.instance.gameInfo;
            var configuration = mode.configuration != null ? new ConfigurationData(mode.configuration) : new ConfigurationData();
            configuration.SetInt(ConfigurationData.ID_TEAM_COUNT_BLUE, CountSoldiers(battle.Units[0]));
            configuration.SetInt(ConfigurationData.ID_TEAM_COUNT_RED, CountSoldiers(battle.Units[1]));
            configuration.SetInt(ConfigurationData.ID_CONQUEST_ARMIES_BLUE, battle.Units[0]);
            configuration.SetInt(ConfigurationData.ID_CONQUEST_ARMIES_RED, battle.Units[1]);
            configuration.SetFloat(ConfigurationData.ID_RESPAWN_TIME, 5f);
            configuration.SetDropdown(ConfigurationData.ID_GAME_LENGTH, Mathf.Clamp(State.Settings.BattleLength, 0, ConfigurationData.MAX_GAME_LENGTH));

            battleParameters = new GameModeParameters
            {
                gameMode = mode,
                configuration = configuration,
                playerTeam = HOST_TEAM,
                // The first mutator unlocks all weapons, like in Instant Action.
                playerHasAllWeapons = gameInfo.activeMutators.Contains(ModManager.instance.builtInMutators[0]),
            };

            CampaignBattle.RememberMenuSettings();
            GameManager.StartLevel(entry, battleParameters);
        }

        /// <summary>
        /// The size of a team from which the Battle mode lets as many soldiers fight as the units have.
        /// </summary>
        private int CountSoldiers(int units)
        {
            return Mathf.CeilToInt(units * State.Settings.SoldiersPerUnit / ACTIVE_SOLDIERS[units - 1]);
        }

        /// <summary>
        /// Is this the level of our current battle?
        /// </summary>
        public static bool IsBattle(GameModeParameters parameters)
        {
            return parameters != null && Current != null && Current.battleParameters == parameters && Current.State.Battle != null;
        }

        /// <summary>
        /// Was this our battle, but is already decided? The game's own restart button would play it again.
        /// </summary>
        public static bool IsFinishedBattle(GameModeParameters parameters)
        {
            return parameters != null && Current != null && Current.battleParameters == parameters && Current.State.Battle == null;
        }

        /// <summary>
        /// The host is leaving a match.
        /// </summary>
        /// <returns>false if there is no Conquest to go back to</returns>
        public static bool OnReturnToMenu()
        {
            if (Current == null)
                return false;

            try
            {
                Current.TakeResult();
            }
            catch (Exception e)
            {
                // The battle is still open, so it can be played again or decided by chance.
                Plugin.logger.LogError($"Cannot read the result of the battle: {e}");
            }
            return true;
        }

        private void TakeResult()
        {
            var result = GameManager.gameResult;
            // Without a result, the host has left before the end.
            if (!IsBattle(GameManager.GameParameters()) || !result.hasResult || result.winningTeam < 0 || result.winningTeam > 1)
                return;

            int winner = result.winningTeam;
            string id = winner == 0 ? ConfigurationData.ID_CONQUEST_ARMIES_BLUE : ConfigurationData.ID_CONQUEST_ARMIES_RED;
            // Scripts can end a match in their own way.
            int remaining = result.resultDetails.HasInt(id) ? result.resultDetails.GetInt(id) : State.Battle.Units[winner];
            Plugin.logger.LogInfo($"Conquest battle on {State.Battle.MapName}: team {winner} won with {remaining} units left");
            State.EndBattle(winner, remaining);
            OnMoved();
        }

        #endregion
    }
}

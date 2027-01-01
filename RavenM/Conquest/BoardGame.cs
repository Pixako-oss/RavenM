using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using SimpleJSON;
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
    /// A game on a board of our own on the host. The board is part of the main menu, and each battle is an Instant Action match.
    /// It is shared with the lobby in the same way as the board of the game's own Conquest.
    /// </summary>
    public abstract class BoardGame : ICampaignBoard
    {
        protected const int HOST_TEAM = 0;
        protected const int ENEMY_TEAM = 1;
        protected const string CITY_MAP = "city/";

        /// <summary>
        /// The running game, or null. Only the host has it.
        /// </summary>
        public static BoardGame Current { get; private set; }

        /// <summary>
        /// Tells our battle apart from any other level.
        /// </summary>
        protected GameModeParameters BattleParameters;

        public int HostTeam => HOST_TEAM;
        public bool IsHostTeamShared => true;
        protected abstract bool HasBattle { get; }

        public abstract void Update();
        public abstract JSONNode Capture(out int turnTeam);
        public abstract string TryMove(int team, JSONNode move);

        /// <summary>
        /// Put the result of the match that is ending on the board.
        /// </summary>
        protected abstract void TakeResult();

        /// <summary>
        /// Is the board open in the main menu?
        /// </summary>
        public static bool IsOnBoard => Current != null && GameManager.instance != null
            && GameManager.IsInMainMenu() && !GameManager.IsInLoadingScreen();

        protected static void Open(BoardGame game)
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

            Current.OnLeave();
            Current = null;
            CampaignBoardSync.Close();
            LobbySystem.instance.SetLobbyDataDedup(CampaignBattle.LOBBYDATA_STATE, CampaignBattle.LOBBYDATA_STATE_NONE);
        }

        protected virtual void OnLeave()
        {
        }

        /// <summary>
        /// Maps in the order of the game. Leaves out those with their own game mode, as they can't be used for a battle.
        /// </summary>
        protected static Dictionary<string, MapEntryData> GetMaps(bool useWorkshop)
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

        /// <returns>null if the map is not there any more</returns>
        protected static MapEntryData FindMap(string id)
        {
            if (id.StartsWith(CITY_MAP))
                return ConquestCityMaps.Find(id.Substring(CITY_MAP.Length));
            return GetMaps(true).TryGetValue(id, out var entry) ? entry : null;
        }

        /// <summary>
        /// Start the level with the `BattleParameters`.
        /// </summary>
        protected void StartBattle(MapEntryData entry)
        {
            CampaignBattle.RememberMenuSettings();
            GameManager.StartLevel(entry, BattleParameters);
        }

        /// <summary>
        /// Is this the level of our current battle?
        /// </summary>
        public static bool IsBattle(GameModeParameters parameters)
        {
            return parameters != null && Current != null && Current.BattleParameters == parameters && Current.HasBattle;
        }

        /// <summary>
        /// Was this our battle, but is already decided? The game's own restart button would play it again.
        /// </summary>
        public static bool IsFinishedBattle(GameModeParameters parameters)
        {
            return parameters != null && Current != null && Current.BattleParameters == parameters && !Current.HasBattle;
        }

        /// <summary>
        /// The host is leaving a match.
        /// </summary>
        /// <returns>false if there is no game to go back to</returns>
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
    }
}

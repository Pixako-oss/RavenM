using System;
using System.Collections.Generic;
using System.Linq;
using Ravenfield.Configuration;
using SimpleJSON;
using UnityEngine;

namespace RavenM.Conquest
{
    /// <summary>
    /// The classic Conquest on the host.
    /// </summary>
    public class ConquestGame : BoardGame
    {
        private const float AI_DELAY = 1.2f;

        // The game's Battle mode only lets this part of each team into the match, by its number of units.
        private static readonly float[] ACTIVE_SOLDIERS = { 0.6f, 0.8f, 1f };

        private static SavedGames saves;
        public static SavedGames Saves => saves ??= new SavedGames("Conquest", "Conquest.json", Describe);

        /// <summary>
        /// The running game, or null. Only the host has it.
        /// </summary>
        public static new ConquestGame Current => BoardGame.Current as ConquestGame;

        public readonly ConquestState State;

        /// <summary>
        /// For the automatic save.
        /// </summary>
        public readonly string Id;
        private readonly System.Random random = new System.Random();
        private readonly ConquestAI ai;
        private float nextAIMove;

        protected override bool HasBattle => State.Battle != null;

        private ConquestGame(ConquestState state, string id)
        {
            State = state;
            Id = id;
            ai = new ConquestAI(ENEMY_TEAM, random);
        }

        #region Start and end

        public static void StartNew(ConquestState board)
        {
            board.Start(HOST_TEAM);
            Open(new ConquestGame(board, SavedGames.CreateGame()));
            Current.Save();
        }

        private static string Describe(JSONNode board)
        {
            var state = ConquestState.FromJson(board);
            return $"Round {state.Round}, blue has {state.Points.Count(x => x.Owner == 0)} points, red has {state.Points.Count(x => x.Owner == 1)}";
        }

        /// <summary>
        /// A game that is running is stopped, and stays as an automatic save.
        /// </summary>
        /// <returns>false if it can't be loaded</returns>
        public static bool Load(SavedGame save)
        {
            try
            {
                var state = ConquestState.FromJson(Saves.Load(save));
                Leave();
                Open(new ConquestGame(state, SavedGames.GetGame(save)));
                return true;
            }
            catch (Exception e)
            {
                Plugin.logger.LogError($"Cannot load the Conquest game: {e}");
                return false;
            }
        }

        private void Save()
        {
            if (State.Winner != -1)
                Saves.DeleteAutomatic(Id);
            else
                Saves.SaveAutomatic(Id, State.ToJson());
        }

        #endregion

        #region Board

        public override void Update()
        {
            if (!State.IsWaitingForMove || State.Turn != ENEMY_TEAM || CampaignBoardSync.GetPlayers(ENEMY_TEAM).Count > 0)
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

        public override JSONNode Capture(out int turnTeam)
        {
            turnTeam = State.IsWaitingForMove ? State.Turn : -1;
            return State.ToJson();
        }

        public override string TryMove(int team, JSONNode move)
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

            BattleParameters = new GameModeParameters
            {
                gameMode = mode,
                configuration = configuration,
                playerTeam = HOST_TEAM,
                // The first mutator unlocks all weapons, like in Instant Action.
                playerHasAllWeapons = gameInfo.activeMutators.Contains(ModManager.instance.builtInMutators[0]),
            };

            StartBattle(entry);
        }

        /// <summary>
        /// The size of a team from which the Battle mode lets as many soldiers fight as the units have.
        /// </summary>
        private int CountSoldiers(int units)
        {
            return Mathf.CeilToInt(units * State.Settings.SoldiersPerUnit / ACTIVE_SOLDIERS[units - 1]);
        }

        protected override void TakeResult()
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

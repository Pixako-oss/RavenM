using System;
using System.Collections.Generic;
using System.Linq;
using Ravenfield.Configuration;
using RavenM.Conquest;
using SimpleJSON;
using Steamworks;
using UnityEngine;

namespace RavenM.Strategy
{
    /// <summary>
    /// The real-time strategy mode on the host.
    /// </summary>
    public class StrategyGame : BoardGame
    {
        private const float SAVE_INTERVAL = 15f;
        // Everyone works out the movement on their own, so the board is only sent when something has happened, and now and
        // then to keep it exact.
        private const float SEND_INTERVAL = 1f;
        private const float REPEAT_INTERVAL = 10f;
        private const string RETREAT_MESSAGE = "strategyRetreat:";

        private static SavedGames saves;
        public static SavedGames Saves => saves ??= new SavedGames("Strategy", "Strategy.json", Describe);

        /// <summary>
        /// The running game, or null. Only the host has it.
        /// </summary>
        public static new StrategyGame Current => BoardGame.Current as StrategyGame;

        public readonly StrategyState State;

        /// <summary>
        /// For the automatic save.
        /// </summary>
        public readonly string Id;
        private readonly System.Random random = new System.Random();
        private readonly StrategyAI ai;
        private bool isAIPlaying;
        private float nextSave;

        private JSONNode sent;
        private int sentRevision = -1;
        private float sentTime;

        private StrategyBattlefield battlefield;

        protected override bool HasBattle => State.Battle != null;

        private StrategyGame(StrategyState state, string id)
        {
            State = state;
            Id = id;
            ai = new StrategyAI(ENEMY_TEAM, random);
        }

        #region Start and end

        public static void StartNew()
        {
            Open(new StrategyGame(StrategyState.Create(), SavedGames.CreateGame()));
        }

        private static string Describe(JSONNode board)
        {
            var owners = board["cities"].Children.Select(x => x["owner"].AsInt).ToList();
            int time = (int)StrategyState.ToRealTime(board["time"].AsInt / 100f);
            return $"Blue has {owners.Count(x => x == 0)} cities, red has {owners.Count(x => x == 1)}, after {time / 60}:{time % 60:00} minutes";
        }

        /// <summary>
        /// A game that is running is stopped, and stays as an automatic save.
        /// </summary>
        /// <returns>false if it can't be loaded</returns>
        public static bool Load(SavedGame save)
        {
            try
            {
                var state = StrategyState.FromJson(Saves.Load(save));
                // Give everyone time to look at it first.
                state.Speed = 0f;
                Leave();
                Open(new StrategyGame(state, SavedGames.GetGame(save)));
                return true;
            }
            catch (Exception e)
            {
                Plugin.logger.LogError($"Cannot load the strategy game: {e}");
                return false;
            }
        }

        protected override void OnLeave() => Save();

        private void Save()
        {
            nextSave = Time.unscaledTime + SAVE_INTERVAL;
            // An earlier game is worth more than one that has not started.
            if (!State.IsStarted)
                return;
            if (State.Winner != -1)
                Saves.DeleteAutomatic(Id);
            else
                Saves.SaveAutomatic(Id, State.ToJson(false));
        }

        #endregion

        #region Board

        /// <summary>
        /// Called with every frame while the host is on the board.
        /// </summary>
        public void Tick()
        {
            bool hadBattle = State.Battle != null;
            int winner = State.Winner;
            if (hadBattle && State.Battle.IsResolving)
            {
                UpdateResolving(false);
                return;
            }
            // Loading something must not make everything jump.
            State.Advance(Mathf.Min(Time.unscaledDeltaTime, 0.25f) * StrategyState.PACE, true);
            if (isAIPlaying)
                ai.Update(State);

            if (State.Battle != null && State.Battle.MapId == string.Empty)
                ChooseFirstMap();
            if (Time.unscaledTime >= nextSave && State.Speed > 0f || hadBattle != (State.Battle != null) || winner != State.Winner)
                Save();
        }

        public override void Update()
        {
            isAIPlaying = CampaignBoardSync.GetPlayers(ENEMY_TEAM).Count == 0;
        }

        public override JSONNode Capture(out int turnTeam)
        {
            turnTeam = CampaignBoardSnapshot.BOTH_TEAMS;
            float age = Time.unscaledTime - sentTime;
            if (sent == null || sentRevision != State.Revision && age >= SEND_INTERVAL || State.IsRunning && State.Speed > 0f && age >= REPEAT_INTERVAL)
            {
                sent = State.ToJson(true);
                sentRevision = State.Revision;
                sentTime = Time.unscaledTime;
            }
            return sent;
        }

        public override string TryMove(int team, JSONNode move)
        {
            string error = State.Execute(team, move, GameArsenal.Get());
            // Someone is waiting to see it.
            sentTime = -SEND_INTERVAL;
            if (State.Winner != -1)
                Save();
            return error;
        }

        private static JSONObject Order(string type, IEnumerable<int> units = null)
        {
            var order = new JSONObject();
            order["type"] = type;
            if (units != null)
            {
                var ids = new JSONArray();
                foreach (int id in units)
                    ids.Add(id);
                order["units"] = ids;
            }
            return order;
        }

        public static JSONNode Pick(int city)
        {
            var order = Order("pick");
            order["city"] = city;
            return order;
        }

        /// <param name="target">The unit to attack or to board, or -1</param>
        public static JSONNode Move(IEnumerable<int> units, BoardPoint point, int target)
        {
            var order = Order("move", units);
            order["x"] = StrategyState.ToFixed(point.X);
            order["y"] = StrategyState.ToFixed(point.Y);
            if (target != -1)
                order["target"] = target;
            return order;
        }

        /// <summary>
        /// Spread the units out along a line.
        /// </summary>
        public static JSONNode MoveToLine(IEnumerable<int> units, IEnumerable<BoardPoint> line)
        {
            var order = Order("line", units);
            var places = new JSONArray();
            foreach (var point in line)
            {
                places.Add(StrategyState.ToFixed(point.X));
                places.Add(StrategyState.ToFixed(point.Y));
            }
            order["line"] = places;
            return order;
        }

        public static JSONNode HoldFront(IEnumerable<int> units) => Order("front", units);
        public static JSONNode Conquer(IEnumerable<int> units) => Order("conquer", units);
        public static JSONNode Stop(IEnumerable<int> units) => Order("stop", units);
        public static JSONNode Repair(IEnumerable<int> units) => Order("repair", units);
        public static JSONNode Disband(IEnumerable<int> units) => Order("disband", units);
        /// <param name="isAllowed">May these planes join battles on their own?</param>
        public static JSONNode SetAirSupport(IEnumerable<int> units, bool isAllowed)
        {
            var order = Order("air", units);
            order["value"] = isAllowed;
            return order;
        }

        /// <param name="name">Empty to use the name of its design again</param>
        public static JSONNode Rename(int unit, string name)
        {
            var order = Order("name", new[] { unit });
            order["name"] = new JSONString(name);
            return order;
        }

        public static JSONNode GuardConvoys(IEnumerable<int> units) => Order("guard", units);

        public static JSONNode SetAutomatic(IEnumerable<int> units, bool isAutomatic)
        {
            var order = Order("auto", units);
            order["value"] = isAutomatic;
            return order;
        }

        public static JSONNode Surrender() => Order("surrender");

        public static JSONNode SetSpeed(float speed)
        {
            var order = Order("speed");
            order["value"] = speed;
            return order;
        }

        public static JSONNode Build(int city, DivisionDesign design)
        {
            var order = Order("build");
            order["city"] = city;
            order["design"] = design.ToJson();
            return order;
        }

        public static JSONNode CancelBuild(int city)
        {
            var order = Order("cancel");
            order["city"] = city;
            return order;
        }

        #endregion

        #region Battle

        /// <summary>
        /// Use the map that was made for this place, if there is one yet. The host can still take another one.
        /// </summary>
        private void ChooseFirstMap()
        {
            string key = State.Battle.MapKey;
            var entry = ConquestCityMaps.Find(key);
            // Some cities have no water that ships could come from.
            if (entry != null && State.Battle.HasShips && !entry.metaData.hasNavalVehicles)
            {
                var coast = ConquestCityMaps.Find(State.CoastMapKey);
                if (coast != null)
                {
                    key = State.CoastMapKey;
                    entry = coast;
                }
            }
            // Until a city has a map of its own, the land around it has to do.
            if (entry == null)
            {
                key = State.Battle.HasShips ? State.CoastMapKey : State.FieldMapKey;
                entry = ConquestCityMaps.Find(key);
            }
            if (entry != null)
                State.SetMap(CITY_MAP + key, entry.GetName());
            else
                ChooseMap();
        }

        /// <summary>
        /// Take a random map of the game.
        /// </summary>
        public void ChooseMap()
        {
            var maps = GetMaps(State.UseWorkshopMaps);
            var fitting = maps.Where(x => !State.Battle.HasShips || x.Value.metaData.hasNavalVehicles).ToList();
            if (fitting.Count == 0)
                fitting = maps.ToList();
            State.ChooseMap(fitting.Select(x => new ConquestMapInfo
            {
                Id = x.Key,
                Name = string.IsNullOrEmpty(x.Value.GetName()) ? x.Key : x.Value.GetName(),
                Soldiers = x.Value.metaData.suggestedBots,
            }), random);
        }

        /// <summary>
        /// Let the computer fight the battle, while everyone watches it.
        /// </summary>
        public void AutoResolve()
        {
            // Everyone else may already be loading it.
            if (State.Battle == null || State.Battle.IsResolving || CampaignBattle.HasPendingStart)
                return;
            State.StartResolving(random);
            // Everyone should see it at the same time.
            sentTime = -SEND_INTERVAL;
            Save();
        }

        /// <summary>
        /// Take the result of the battle that everyone is watching right away.
        /// </summary>
        public void SkipResolving()
        {
            if (State.Battle != null && State.Battle.IsResolving)
                UpdateResolving(true);
        }

        private void UpdateResolving(bool isSkipped)
        {
            string place = State.Battle.Place;
            try
            {
                if (isSkipped)
                    State.FinishResolving();
                else
                    State.UpdateResolving(Mathf.Min(Time.unscaledDeltaTime, 0.25f), true);
            }
            catch (Exception e)
            {
                Plugin.logger.LogError($"The battle at {place} can't be resolved: {e}");
                // It can still be played.
                if (State.Battle != null)
                    State.StopResolving();
            }
            if (State.Battle != null)
                return;
            Plugin.logger.LogInfo($"Strategy battle at {place} was resolved automatically");
            // Everyone is waiting for the result.
            sentTime = -SEND_INTERVAL;
            Save();
        }

        /// <param name="isSpectator">Does the host only watch? Everyone else always fights.</param>
        public void StartBattle(bool isSpectator)
        {
            if (State.Battle == null || State.Battle.IsResolving)
                return;

            var entry = FindMap(State.Battle.MapId);
            if (entry == null)
            {
                // A mod may have been turned off since the game was saved.
                ChooseMap();
                entry = FindMap(State.Battle.MapId);
            }

            // Players take the places of soldiers, so there are fewer bots.
            var soldiers = new[] { State.CountBattleSoldiers(0), State.CountBattleSoldiers(1) };
            var players = new int[2];
            var lobby = LobbySystem.instance;
            foreach (var member in lobby.GetLobbyMembers().Where(x => x != lobby.OwnerID))
            {
                string side = lobby.GetLobbyMemberData(member, "team");
                if (side == LobbySystem.HASH_LOBBYDATAM_TEAM_E)
                    players[0]++;
                else if (side == LobbySystem.HASH_LOBBYDATAM_TEAM_R)
                    players[1]++;
            }

            var mode = GameManager.GetBuiltInGameModeByName("Battle");
            var gameInfo = GameManager.instance.gameInfo;
            var configuration = mode.configuration != null ? new ConfigurationData(mode.configuration) : new ConfigurationData();
            configuration.SetInt(ConfigurationData.ID_TEAM_COUNT_BLUE, Mathf.Max(1, soldiers[0] - players[0]));
            configuration.SetInt(ConfigurationData.ID_TEAM_COUNT_RED, Mathf.Max(0, soldiers[1] - players[1]));
            configuration.SetInt(ConfigurationData.ID_CONQUEST_ARMIES_BLUE, 1);
            configuration.SetInt(ConfigurationData.ID_CONQUEST_ARMIES_RED, 1);
            configuration.SetFloat(ConfigurationData.ID_RESPAWN_TIME, 5f);
            configuration.SetDropdown(ConfigurationData.ID_GAME_LENGTH, 0);

            battlefield = new StrategyBattlefield(State, soldiers);
            BattleParameters = new GameModeParameters
            {
                gameMode = mode,
                configuration = configuration,
                nightMode = State.Battle.IsNight,
                playerTeam = isSpectator ? GameManager.SPECTATOR_TEAM : HOST_TEAM,
                // The first mutator unlocks all weapons, like in Instant Action.
                playerHasAllWeapons = gameInfo.activeMutators.Contains(ModManager.instance.builtInMutators[0]),
            };
            Plugin.logger.LogInfo($"Strategy battle at {State.Battle.Place} on {State.Battle.MapName}: {soldiers[0]} against {soldiers[1]} soldiers");
            Save();
            StartBattle(entry);
        }

        /// <summary>
        /// Our battle that is being played right now, or null. Only the host has it.
        /// </summary>
        public static StrategyBattlefield Battlefield => Current?.battlefield != null && IsBattle(GameManager.GameParameters()) ? Current.battlefield : null;

        private static CampaignBoardSnapshot countedSnapshot;
        private static int[] countedPlanes;

        /// <summary>
        /// The planes that a team brings to the current battle.
        /// </summary>
        public static int CountPlanes(int team)
        {
            if (team < 0 || team > 1)
                return 0;
            if (LobbySystem.instance.IsLobbyOwner)
                return Current?.State.CountBattlePlanes(team) ?? 0;
            if (countedSnapshot != CampaignBoardSync.Received)
            {
                countedSnapshot = CampaignBoardSync.Received;
                var state = StrategyState.FromJson(countedSnapshot.Board);
                countedPlanes = new[] { state.CountBattlePlanes(0), state.CountBattlePlanes(1) };
            }
            return countedPlanes?[team] ?? 0;
        }

        protected override void TakeResult()
        {
            var field = Battlefield;
            battlefield = null;
            // Without a result, the host has left before the end.
            if (field == null || field.Winner == -1)
                return;
            Plugin.logger.LogInfo($"Strategy battle at {State.Battle.Place}: team {field.Winner} won");
            State.EndBattle(field.Winner, field.Survivors);
            Save();
        }

        #endregion

        #region Retreat

        /// <summary>
        /// Give up the current battle to save those who are still alive.
        /// </summary>
        public static void Retreat()
        {
            if (LobbySystem.instance.IsLobbyOwner)
                Battlefield?.Retreat(HOST_TEAM);
            else
                ChatManager.instance.SendLobbyChat(RETREAT_MESSAGE);
        }

        /// <summary>
        /// Can this player call for a retreat in the match that is running?
        /// </summary>
        public static bool CanRetreat => IsFighting && (LobbySystem.instance.IsLobbyOwner || CampaignBoardSync.OwnTeam != -1);

        /// <summary>
        /// Is the match that is running one of our battles?
        /// </summary>
        public static bool IsFighting
        {
            get
            {
                var lobby = LobbySystem.instance;
                if (lobby == null || !lobby.InLobby || GameManager.gameOver || GameModeBase.activeGameMode is not BattleMode)
                    return false;
                if (lobby.IsLobbyOwner)
                    return Battlefield != null;
                var board = CampaignBoardSync.Received;
                return board != null && StrategyState.IsStrategy(board.Board)
                    && lobby.GetLobbyData(CampaignBattle.LOBBYDATA_STATE) == CampaignBattle.LOBBYDATA_STATE_BATTLE;
            }
        }

        /// <param name="sender">As reported by Steam, not by the message</param>
        /// <returns>true if this was not something to show in the chat</returns>
        public static bool OnLobbyMessage(CSteamID sender, string message)
        {
            if (!message.StartsWith(RETREAT_MESSAGE, StringComparison.Ordinal))
                return false;
            string side = LobbySystem.instance.GetLobbyMemberData(sender, "team");
            if (LobbySystem.instance.IsLobbyOwner && side == LobbySystem.HASH_LOBBYDATAM_TEAM_E)
                Battlefield?.Retreat(HOST_TEAM);
            else if (LobbySystem.instance.IsLobbyOwner && side == LobbySystem.HASH_LOBBYDATAM_TEAM_R)
                Battlefield?.Retreat(ENEMY_TEAM);
            return true;
        }

        #endregion
    }
}

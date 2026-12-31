using System;
using System.Collections.Generic;
using System.Linq;
using SimpleJSON;

namespace RavenM.Conquest
{
    /// <summary>
    /// One point on the board that can be captured.
    /// </summary>
    public class ConquestPoint
    {
        public string Name = string.Empty;

        /// <summary>
        /// The id of the city from `EarthBoard`, or empty on a random board. A city can have its own map.
        /// </summary>
        public string City = string.Empty;

        // From the top left corner of the board, which is `ConquestState.Width` wide and 1 high.
        public float X;
        public float Y;

        /// <summary>
        /// The team that holds it, or -1
        /// </summary>
        public int Owner = -1;
        public int Units;

        /// <summary>
        /// How many of the units have moved or arrived this turn, and can't move again.
        /// </summary>
        public int Tired;

        /// <summary>
        /// The team that loses the game together with this point, or -1
        /// </summary>
        public int Headquarters = -1;

        /// <summary>
        /// Camps give an extra recruit each turn, and recruits can be placed there.
        /// </summary>
        public bool IsCamp;

        /// <summary>
        /// The points that can be reached from here in one move, over land or by sea.
        /// </summary>
        public List<int> Links = new List<int>();

        /// <summary>
        /// Those of the links that go over the sea.
        /// </summary>
        public List<int> SeaLinks = new List<int>();

        public int Movable => Math.Max(0, Units - Tired);
    }

    /// <summary>
    /// An attack that has to be decided before anyone can go on.
    /// </summary>
    public class ConquestBattle
    {
        public int Attacker;
        public int From;
        public int To;
        /// <summary>
        /// The units of each team that fight.
        /// </summary>
        public int[] Units = new int[2];

        /// <summary>
        /// Identifies the map for the host.
        /// </summary>
        public string MapId = string.Empty;
        public string MapName = string.Empty;
    }

    /// <summary>
    /// Chosen by the host when a game starts.
    /// </summary>
    public class ConquestSettings
    {
        public const int MIN_SOLDIERS = 5;
        public const int MAX_SOLDIERS = 40;

        /// <summary>
        /// Play on the map of the Earth instead of random land.
        /// </summary>
        public bool IsEarth;

        /// <summary>
        /// The number of points on a random board
        /// </summary>
        public int Points = 16;
        public int SoldiersPerUnit = 12;

        /// <summary>
        /// The game's own setting, from 0 to 3
        /// </summary>
        public int BattleLength;
        public bool UseWorkshopMaps;
    }

    /// <summary>
    /// The rules of the classic Conquest: two teams move units between points, and fight where they meet.
    /// Knows nothing about the game or the network, so that it can be tested on its own.
    /// </summary>
    public class ConquestState
    {
        public const string KIND = "conquest";

        /// <summary>
        /// The game's Battle mode can't have more on each side.
        /// </summary>
        public const int MAX_UNITS = 3;
        public const int MAX_RECRUITS = 6;
        private const int POINTS_PER_RECRUIT = 5;
        private const int LOG_LENGTH = 6;
        private const int RECENT_MAPS = 3;

        /// <summary>
        /// Decides what the land between the points looks like.
        /// </summary>
        public int Seed;
        public ConquestSettings Settings = new ConquestSettings();
        public List<ConquestPoint> Points = new List<ConquestPoint>();
        public int Round = 1;
        public int Turn;
        public int[] Recruits = new int[2];
        public ConquestBattle Battle;
        /// <summary>
        /// The team that has won the game, or -1
        /// </summary>
        public int Winner = -1;
        public List<string> Log = new List<string>();
        public List<string> RecentMaps = new List<string>();

        /// <summary>
        /// How wide the board is if it is 1 high.
        /// </summary>
        public float Width => Settings.IsEarth ? EarthBoard.WIDTH : ConquestLandscape.WIDTH;

        /// <summary>
        /// Can anyone move right now?
        /// </summary>
        public bool IsWaitingForMove => Battle == null && Winner == -1;

        public ConquestPoint Get(int index)
        {
            return index >= 0 && index < Points.Count ? Points[index] : null;
        }

        /// <summary>
        /// The units that an attacker has to beat. The headquarters always have a guard.
        /// </summary>
        public int GetDefenders(int index)
        {
            var point = Points[index];
            if (point.Owner == -1)
                return 0;
            return point.Headquarters == point.Owner ? Math.Max(1, point.Units) : point.Units;
        }

        public bool CanRecruit(int team, int index)
        {
            var point = Get(index);
            return IsWaitingForMove && Turn == team && point != null
                && Recruits[team] > 0
                && point.Owner == team
                && (point.IsCamp || point.Headquarters == team)
                && point.Units < MAX_UNITS;
        }

        public bool IsAttack(int team, int to)
        {
            return Points[to].Owner != team && GetDefenders(to) > 0;
        }

        /// <returns>why the move is not legal, or null if it is</returns>
        public string CheckMove(int team, int from, int to, int count)
        {
            var source = Get(from);
            var target = Get(to);
            if (!IsWaitingForMove || Turn != team)
                return "It is not your turn.";
            if (source == null || target == null || source.Owner != team || count < 1)
                return "This move is not possible.";
            if (count > source.Movable)
                return "These units can't move any more this turn.";
            if (!source.Links.Contains(to))
                return "This is too far away.";
            if (target.Owner == team && target.Units + count > MAX_UNITS)
                return $"There is only room for {MAX_UNITS} units.";
            return null;
        }

        /// <summary>
        /// The number of recruits that a team gets at the start of each of its turns.
        /// </summary>
        public int GetIncome(int team)
        {
            int points = Points.Count(x => x.Owner == team);
            return 1 + points / POINTS_PER_RECRUIT + Points.Count(x => x.Owner == team && x.IsCamp);
        }

        public void Start(int firstTeam)
        {
            Turn = firstTeam;
            Recruits[firstTeam] = 0;
            // Makes up for moving second, which matters less if the board is small.
            Recruits[1 - firstTeam] = Points.Count < 14 ? 1 : 2;
        }

        /// <returns>why the move is not legal, or null if it was made</returns>
        public string Move(int team, int from, int to, int count)
        {
            string error = CheckMove(team, from, to, count);
            if (error != null)
                return error;

            var source = Points[from];
            var target = Points[to];
            if (IsAttack(team, to))
            {
                Battle = new ConquestBattle { Attacker = team, From = from, To = to };
                Battle.Units[team] = count;
                Battle.Units[1 - team] = GetDefenders(to);
                return null;
            }

            source.Units -= count;
            if (target.Owner != team)
            {
                target.Units = target.Tired = 0;
                Capture(team, to);
            }
            target.Units += count;
            target.Tired += count;
            return null;
        }

        /// <returns>why the move is not legal, or null if it was made</returns>
        public string Recruit(int team, int index)
        {
            if (!IsWaitingForMove || Turn != team)
                return "It is not your turn.";
            if (!CanRecruit(team, index))
                return "You can't recruit here.";

            Recruits[team]--;
            Points[index].Units++;
            Points[index].Tired++;
            return null;
        }

        /// <returns>why the move is not legal, or null if it was made</returns>
        public string EndTurn(int team)
        {
            if (!IsWaitingForMove || Turn != team)
                return "It is not your turn.";

            foreach (var point in Points)
                point.Tired = 0;
            Turn = 1 - team;
            if (Turn == 0)
                Round++;
            Recruits[Turn] = Math.Min(MAX_RECRUITS, Recruits[Turn] + GetIncome(Turn));
            return null;
        }

        /// <param name="remaining">The units that the winner has left. The other side loses all of them.</param>
        public void EndBattle(int winner, int remaining)
        {
            var battle = Battle;
            int attacker = battle.Attacker;
            var source = Points[battle.From];
            var target = Points[battle.To];
            remaining = Math.Max(1, Math.Min(battle.Units[winner], remaining));
            Battle = null;

            source.Units -= battle.Units[attacker];
            if (winner != attacker)
            {
                target.Units = remaining;
                AddLog($"{TeamMark(winner)} held {target.Name}");
                return;
            }

            target.Units = target.Tired = remaining;
            Capture(attacker, battle.To);
        }

        private void Capture(int team, int index)
        {
            var point = Points[index];
            point.Owner = team;
            AddLog($"{TeamMark(team)} took {point.Name}");
            if (point.Headquarters == 1 - team)
                Winner = team;
        }

        /// <summary>
        /// Decide the battle by chance. More units win more often, and the defender has a small advantage.
        /// </summary>
        public void AutoResolve(Random random)
        {
            int attacker = Battle.Attacker;
            var units = (int[])Battle.Units.Clone();
            while (units[0] > 0 && units[1] > 0)
            {
                double attack = units[attacker];
                double defense = units[1 - attacker] * 1.15;
                units[random.NextDouble() * (attack + defense) < attack ? 1 - attacker : attacker]--;
            }
            int winner = units[0] > 0 ? 0 : 1;
            EndBattle(winner, units[winner]);
        }

        /// <summary>
        /// Fight on the map that belongs to the city.
        /// </summary>
        public void SetMap(string id, string name)
        {
            Battle.MapId = id;
            Battle.MapName = name;
        }

        /// <summary>
        /// Choose the map for the current battle. The more units fight, the larger it is.
        /// </summary>
        /// <param name="maps">Id, name, and for how many soldiers each map was made</param>
        public void ChooseMap(IEnumerable<ConquestMapInfo> maps, Random random)
        {
            // Many maps don't say how large they are, so only their order matters. Equal ones are in a random one.
            var pool = maps.Select(x => new { Map = x, Order = random.Next() })
                .OrderBy(x => x.Map.Soldiers).ThenBy(x => x.Order).Select(x => x.Map).ToList();
            if (pool.Count == 0)
                throw new InvalidOperationException("There are no maps for this battle.");

            int size = Math.Min(pool.Count, Math.Max(4, (pool.Count + 2) / 3));
            float amount = (Battle.Units[0] + Battle.Units[1] - 2) / (2f * MAX_UNITS - 2f);
            int first = (int)Math.Round(amount * (pool.Count - size));

            var fitting = pool.GetRange(first, size);
            var fresh = fitting.Where(x => !RecentMaps.Contains(x.Id)).ToList();
            if (fresh.Count == 0)
                fresh = fitting;

            var map = fresh[random.Next(fresh.Count)];
            Battle.MapId = map.Id;
            Battle.MapName = map.Name;
            RecentMaps.Add(map.Id);
            if (RecentMaps.Count > RECENT_MAPS)
                RecentMaps.RemoveAt(0);
        }

        private void AddLog(string text)
        {
            Log.Add(text);
            if (Log.Count > LOG_LENGTH)
                Log.RemoveAt(0);
        }

        private static string TeamMark(int team) => team == 0 ? "Blue" : "Red";

        #region JSON

        public JSONNode ToJson()
        {
            var json = new JSONObject();
            json["kind"] = KIND;
            json["seed"] = Seed;
            json["earth"] = Settings.IsEarth;
            json["round"] = Round;
            json["turn"] = Turn;
            json["winner"] = Winner;
            json["recruits"] = ToJson(Recruits);
            json["soldiers"] = Settings.SoldiersPerUnit;
            json["length"] = Settings.BattleLength;
            json["workshop"] = Settings.UseWorkshopMaps;
            json["log"] = ToJson(Log);
            json["recent"] = ToJson(RecentMaps);

            var points = new JSONArray();
            foreach (var point in Points)
            {
                var item = new JSONObject();
                item["name"] = point.Name;
                if (point.City != string.Empty)
                    item["city"] = point.City;
                item["x"] = ToFixed(point.X);
                item["y"] = ToFixed(point.Y);
                item["owner"] = point.Owner;
                item["units"] = point.Units;
                item["tired"] = point.Tired;
                item["hq"] = point.Headquarters;
                item["camp"] = point.IsCamp;
                item["links"] = ToJson(point.Links);
                item["sea"] = ToJson(point.SeaLinks);
                points.Add(item);
            }
            json["points"] = points;

            if (Battle != null)
            {
                var battle = new JSONObject();
                battle["attacker"] = Battle.Attacker;
                battle["from"] = Battle.From;
                battle["to"] = Battle.To;
                battle["units"] = ToJson(Battle.Units);
                battle["map"] = Battle.MapId;
                battle["mapName"] = Battle.MapName;
                json["battle"] = battle;
            }
            return json;
        }

        public static bool IsConquest(JSONNode json)
        {
            return json != null && json["kind"].Value == KIND;
        }

        /// <summary>
        /// Throws an exception if this is not a valid board.
        /// </summary>
        public static ConquestState FromJson(JSONNode json)
        {
            if (!IsConquest(json))
                throw new FormatException("This is not a Conquest board.");

            var state = new ConquestState
            {
                Seed = json["seed"].AsInt,
                Round = json["round"].AsInt,
                Turn = json["turn"].AsInt,
                Winner = json["winner"].AsInt,
                Recruits = ToInts(json["recruits"]).ToArray(),
                Log = json["log"].Children.Select(x => x.Value).ToList(),
                RecentMaps = json["recent"].Children.Select(x => x.Value).ToList(),
            };
            state.Settings.SoldiersPerUnit = json["soldiers"].AsInt;
            state.Settings.BattleLength = json["length"].AsInt;
            state.Settings.UseWorkshopMaps = json["workshop"].AsBool;
            // Saves from before there was a choice don't have it, and are all random.
            state.Settings.IsEarth = json["earth"].AsBool;

            foreach (var item in json["points"].Children)
            {
                state.Points.Add(new ConquestPoint
                {
                    Name = item["name"].Value,
                    City = item["city"].Value,
                    X = FromFixed(item["x"].AsInt),
                    Y = FromFixed(item["y"].AsInt),
                    Owner = item["owner"].AsInt,
                    Units = item["units"].AsInt,
                    Tired = item["tired"].AsInt,
                    Headquarters = item["hq"].AsInt,
                    IsCamp = item["camp"].AsBool,
                    Links = ToInts(item["links"]),
                    SeaLinks = ToInts(item["sea"]),
                });
            }
            state.Settings.Points = state.Points.Count;

            if (json["battle"].IsObject)
            {
                var battle = json["battle"];
                state.Battle = new ConquestBattle
                {
                    Attacker = battle["attacker"].AsInt,
                    From = battle["from"].AsInt,
                    To = battle["to"].AsInt,
                    Units = ToInts(battle["units"]).ToArray(),
                    MapId = battle["map"].Value,
                    MapName = battle["mapName"].Value,
                };
            }

            bool isValid = IsTeam(state.Turn) && state.Recruits.Length == 2
                && state.Points.Count >= 2
                && state.Points.All(x => x.Links.All(link => state.Get(link) != null))
                && (state.Battle == null || state.Battle.Units.Length == 2 && IsTeam(state.Battle.Attacker)
                    && state.Battle.Units.All(x => x >= 1 && x <= MAX_UNITS)
                    && state.Get(state.Battle.From) != null && state.Get(state.Battle.To) != null);
            if (!isValid)
                throw new FormatException("This Conquest board is damaged.");
            return state;
        }

        private static bool IsTeam(int team) => team == 0 || team == 1;

        /// <summary>
        /// Everyone has to draw the same land, so there is nothing to round differently.
        /// </summary>
        public static int ToFixed(float value) => (int)Math.Round(value * 10000f);
        public static float FromFixed(int value) => value / 10000f;

        private static JSONArray ToJson(IEnumerable<int> values)
        {
            var array = new JSONArray();
            foreach (int value in values)
                array.Add(value);
            return array;
        }

        private static JSONArray ToJson(IEnumerable<string> values)
        {
            var array = new JSONArray();
            foreach (string value in values)
                array.Add(new JSONString(value));
            return array;
        }

        private static List<int> ToInts(JSONNode array) => array.Children.Select(x => x.AsInt).ToList();

        #endregion
    }

    public class ConquestMapInfo
    {
        public string Id = string.Empty;
        public string Name = string.Empty;
        public int Soldiers;
    }
}

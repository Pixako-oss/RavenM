using System.Collections.Generic;
using System.Linq;
using SimpleJSON;

namespace RavenM
{
    public class CampaignTerritory
    {
        /// <summary>
        /// Territories are numbered from 1, like in the campaign's scripts.
        /// </summary>
        public int Index;
        public string Name;
        public float X;
        public float Y;

        /// <summary>
        /// The team that holds it, or -1
        /// </summary>
        public int Owner;
        public int Units;

        /// <summary>
        /// How many of the units can still move this turn.
        /// </summary>
        public int Movable;
        public bool CanRecruit;
        public bool IsVictoryPoint;
        public bool IsAirport;
        public bool HasBonus;
        public bool HasShop;
        public List<int> Links;
        public List<int> Flights;
    }

    /// <summary>
    /// The Conquest board as sent by `CampaignBoard.lua`, for the player of the enemy team.
    /// The checks here only decide what to offer. The host has the last word.
    /// </summary>
    public class CampaignBoardMap
    {
        public const int ENEMY_TEAM = 1;
        public const int MAX_UNITS = 3;
        private const int MOVEMENT_RANGE = 2;

        public int Round;
        public int Recruits;
        public List<CampaignTerritory> Territories = new List<CampaignTerritory>();

        public CampaignBoardMap(JSONNode json)
        {
            Round = json["round"].AsInt;
            Recruits = json["recruits"].AsInt;

            foreach (var level in json["levels"].Children)
            {
                Territories.Add(new CampaignTerritory
                {
                    Index = Territories.Count + 1,
                    Name = level["name"].Value,
                    X = level["x"].AsInt / 100f,
                    Y = level["y"].AsInt / 100f,
                    Owner = level["owner"].AsInt,
                    Units = level["units"].AsInt,
                    Movable = level["movable"].AsInt,
                    CanRecruit = level["recruit"].AsBool,
                    IsVictoryPoint = level["victory"].AsBool,
                    IsAirport = level["airport"].AsBool,
                    HasBonus = level["bonus"].AsBool,
                    HasShop = level["shop"].AsBool,
                    Links = level["links"].Children.Select(x => x.AsInt).ToList(),
                    Flights = level["flights"].Children.Select(x => x.AsInt).ToList(),
                });
            }
        }

        public CampaignTerritory Get(int index)
        {
            return index >= 1 && index <= Territories.Count ? Territories[index - 1] : null;
        }

        /// <summary>
        /// The territories that units of this one can go to.
        /// </summary>
        public HashSet<int> GetReachable(int from)
        {
            var reachable = new HashSet<int>(Get(from).Flights);
            var visited = new HashSet<int> { from };
            var current = new List<int> { from };

            for (int step = 0; step < MOVEMENT_RANGE; step++)
            {
                var next = new List<int>();
                foreach (int link in current.SelectMany(x => Get(x).Links))
                {
                    if (!visited.Add(link))
                        continue;
                    reachable.Add(link);
                    // Occupied territories of the other side are in the way.
                    if (Get(link).Owner == ENEMY_TEAM || Get(link).Units == 0)
                        next.Add(link);
                }
                current = next;
            }

            reachable.Remove(from);
            return reachable;
        }

        public bool IsAttack(int target)
        {
            return Get(target).Owner != ENEMY_TEAM && Get(target).Units > 0;
        }

        /// <param name="from">One entry for each selected unit</param>
        public bool CanMove(IReadOnlyCollection<int> from, int target)
        {
            return from.Count > 0
                && from.Count <= MAX_UNITS
                && from.Distinct().All(x => GetReachable(x).Contains(target))
                && (IsAttack(target) || Get(target).Units + from.Count <= MAX_UNITS);
        }

        public static JSONNode MoveUnits(IEnumerable<int> from, int target)
        {
            var units = new JSONArray();
            foreach (int index in from)
                units.Add(index);

            var move = new JSONObject();
            move["type"] = "move";
            move["to"] = target;
            move["from"] = units;
            return move;
        }

        public static JSONNode Recruit(int target)
        {
            var move = new JSONObject();
            move["type"] = "recruit";
            move["to"] = target;
            return move;
        }

        public static JSONNode EndTurn()
        {
            var move = new JSONObject();
            move["type"] = "end";
            return move;
        }
    }
}

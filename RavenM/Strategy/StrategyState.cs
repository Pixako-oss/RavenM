using System;
using System.Collections.Generic;
using System.Linq;
using RavenM.Conquest;
using SimpleJSON;

namespace RavenM.Strategy
{
    public class StrategyBuild
    {
        public int Design;
        public float Left;

        /// <summary>
        /// The money that it gives back if it is canceled.
        /// </summary>
        public int Price;
    }

    public class StrategyCity
    {
        /// <summary>
        /// The id from `EarthBoard`
        /// </summary>
        public string Id = string.Empty;
        public string Name = string.Empty;
        public BoardPoint Position;

        /// <summary>
        /// Where its ships are, if there is a sea close by.
        /// </summary>
        public BoardPoint Harbor;
        public bool IsCoastal;

        /// <summary>
        /// The money it earns in each minute.
        /// </summary>
        public int Income;

        /// <summary>
        /// The team that holds it, or -1
        /// </summary>
        public int Owner = -1;

        // From 0 to 1, for the team that is taking it.
        public float Capture;
        public int Capturer = -1;

        /// <summary>
        /// Seconds until a city that was just taken can build.
        /// </summary>
        public float Unrest;
        public List<StrategyBuild> Builds = new List<StrategyBuild>();
    }

    /// <summary>
    /// One division on the board.
    /// </summary>
    public class StrategyUnit
    {
        public int Id;
        public int Team;
        public int Design;

        /// <summary>
        /// Given by a player, or empty to use the one of the design.
        /// </summary>
        public string Name = string.Empty;

        /// <summary>
        /// How many are left of each group of the design.
        /// </summary>
        public int[] Soldiers = new int[0];
        public int[] Vehicles = new int[0];

        public BoardPoint Position;
        public List<BoardPoint> Path = new List<BoardPoint>();

        /// <summary>
        /// The enemy to follow and attack, or -1
        /// </summary>
        public int Target = -1;

        /// <summary>
        /// The own naval division that carries it, or -1
        /// </summary>
        public int Carrier = -1;

        /// <summary>
        /// The same for all units that were sent off together, or -1. They travel at the speed of the slowest one.
        /// </summary>
        public int Group = -1;

        /// <summary>
        /// Does it stay on the front, wherever that is? Then it doesn't take land of the enemy.
        /// </summary>
        public bool HoldsFront;

        /// <summary>
        /// The own naval division that it wants to board, or -1
        /// </summary>
        public int Boarding = -1;

        /// <summary>
        /// Where it goes after it has landed.
        /// </summary>
        public BoardPoint? Goal;

        /// <summary>
        /// Where a naval division takes everyone on board once they are there.
        /// </summary>
        public BoardPoint? Landing;

        /// <summary>
        /// Stays where it is until a convoy is free to take it to its goal.
        /// </summary>
        public bool IsWaiting;

        /// <summary>
        /// A convoy that only does what the player says.
        /// </summary>
        public bool IsManual;

        /// <summary>
        /// Takes land that nobody defends, until it gets another order.
        /// </summary>
        public bool IsConquering;

        /// <summary>
        /// Stays with a convoy of its team, and takes the next one if that is gone.
        /// </summary>
        public bool IsGuard;
        public int Guarded = -1;

        /// <summary>
        /// From 0 to 1. Goes down while it is cut off from the cities and convoys of its team.
        /// </summary>
        public float Supply = 1f;

        /// <summary>
        /// Planes that don't join battles.
        /// </summary>
        public bool IsGrounded;

        /// <summary>
        /// Seconds during which it leaves a lost battle, and can't fight.
        /// </summary>
        public float Retreat;

        /// <summary>
        /// Seconds until a repair is done, or 0. It has been paid for already.
        /// </summary>
        public float Repair;
        public int RepairPrice;

        public int SoldierCount => Soldiers.Sum();
        public int VehicleCount => Vehicles.Sum();
        public bool IsAboard => Carrier != -1;
        public bool IsMoving => Path.Count > 0;
    }

    /// <summary>
    /// Everything stands still until it is decided.
    /// </summary>
    public class StrategyBattle
    {
        public int Attacker;
        public BoardPoint Position;

        /// <summary>
        /// The index of the city whose map is used, or -1
        /// </summary>
        public int City = -1;
        public string Place = string.Empty;

        /// <summary>
        /// The id of a city, or what the map has to be like, such as "coast_desert".
        /// </summary>
        public string MapKey = string.Empty;
        public bool HasShips;
        public bool IsNight;

        /// <summary>
        /// The units that fight, for each team.
        /// </summary>
        public List<int>[] Units = { new List<int>(), new List<int>() };

        /// <summary>
        /// Identifies the map for the host.
        /// </summary>
        public string MapId = string.Empty;
        public string MapName = string.Empty;
    }

    /// <summary>
    /// What is left of a unit after a battle.
    /// </summary>
    public class StrategySurvivors
    {
        public int[] Soldiers;
        public int[] Vehicles;
    }

    /// <summary>
    /// The rules of the real-time strategy mode. Two teams move divisions over the Earth, take cities, and build more divisions.
    /// Knows nothing about the game or the network, so that it can be tested on its own.
    /// </summary>
    public partial class StrategyState
    {
        public const string KIND = "strategy";

        #region Balance

        /// <summary>
        /// The soldiers of both teams in a battle. Units that don't fit stay out.
        /// </summary>
        public const int MAX_BATTLE_SOLDIERS = 180;
        public const float BATTLE_RADIUS = 0.016f;
        private const float CONTACT = 0.006f;
        /// <summary>
        /// A battle this close to a city uses its map.
        /// </summary>
        private const float CITY_BATTLE_RADIUS = 0.009f;
        private const float HARBOR_DISTANCE = 0.016f;

        private const float FOOT_SPEED = 0.0015f;
        private const float DRIVE_SPEED = 0.00275f;
        private const float SHIP_SPEED = 0.00425f;
        private const float PLANE_SPEED = 0.01f;
        /// <summary>
        /// Planes join battles that are this close to where they are based.
        /// </summary>
        public const float AIR_RANGE = 0.06f;
        /// <summary>
        /// The air divisions that each team can bring to a battle.
        /// </summary>
        public const int MAX_BATTLE_WINGS = 2;
        private const float LANDING_RADIUS = 0.015f;
        private const float RETREAT_SPEED = 2f;
        private const float RETREAT_TIME = 20f;

        private const float CAPTURE_RADIUS = 0.005f;
        private const float CAPTURE_TIME = 8f;
        private const float UNREST_TIME = 30f;

        private const float REPAIR_RADIUS = 0.011f;
        private const float REPAIR_SPEED = 20f; // money for each second
        // How much longer it takes on land with supplies, far away from any city.
        private const float FIELD_REPAIR_TIME = 4f;
        private const float BUILD_SPEED = 20f;
        private const int MAX_BUILDS = 5;
        // The part of its price that is left of a deleted division.
        private const float REFUND = 0.1f;
        /// <summary>
        /// Land divisions that fit on a naval one.
        /// </summary>
        public const int MAX_CARGO = 2;
        private const float BOARDING_DISTANCE = 0.007f;

        private const int START_MONEY = 900;
        private const float MIN_START_DISTANCE = 0.05f;
        // The part of a unit's price that it costs each minute.
        private const float UPKEEP = 0.02f;

        public static readonly float[] SPEEDS = { 0f, 1f, 2f, 4f, 8f };

        /// <summary>
        /// The seconds of the rules that pass in one real second at normal speed. Makes everything on the board slower or faster alike.
        /// </summary>
        public const float PACE = 0.5f;

        /// <summary>
        /// How long this takes for the players, at normal speed.
        /// </summary>
        public static float ToRealTime(float seconds) => seconds / PACE;

        private const float MAX_STEP = 0.1f;
        private const int LOG_LENGTH = 8;

        private static readonly HashSet<string> LARGE_CITIES = new HashSet<string> { "new_york", "london", "beijing", "tokyo", "shanghai", "delhi" };
        private static readonly HashSet<string> SMALL_CITIES = new HashSet<string>
        {
            "nairobi", "cape_town", "buenos_aires", "lagos", "sydney", "dubai", "bogota", "lima", "santiago", "stockholm", "warsaw", "kyiv",
            "athens", "casablanca", "kinshasa", "addis_ababa", "riyadh", "honolulu", "reykjavik", "panama_city", "kathmandu", "las_vegas", "auckland",
        };

        // Where the map of the city has enough deep water on both sides.
        private static readonly HashSet<string> DESTROYER_CITIES = new HashSet<string>
        {
            "athens", "auckland", "cape_town", "casablanca", "dubai", "hong_kong", "honolulu", "istanbul", "jakarta", "karachi", "lagos", "lima", "manila", "melbourne", "miami", "mumbai", "new_york", "panama_city", "reykjavik", "rio_de_janeiro", "san_francisco", "shanghai", "singapore", "sydney", "tokyo",
        };
        private const string TOO_SMALL_FOR_CRUISER = "miami";
        private static readonly HashSet<string> CARRIER_CITIES = new HashSet<string> { "cape_town", "honolulu", "new_york" };

        #endregion

        /// <summary>
        /// Seconds since the start, without pauses.
        /// </summary>
        public float Time;

        /// <summary>
        /// How fast it goes. 0 is a pause.
        /// </summary>
        public float Speed = 1f;
        public readonly List<StrategyCity> Cities = new List<StrategyCity>();
        public readonly List<StrategyUnit> Units = new List<StrategyUnit>();
        public readonly Dictionary<int, DivisionDesign> Designs = new Dictionary<int, DivisionDesign>();
        public float[] Money = { START_MONEY, START_MONEY };

        /// <summary>
        /// The index of the city where each team wants to start, or -1. Secret until both have chosen.
        /// </summary>
        public int[] Picks = { -1, -1 };
        public bool[] HasPicked = new bool[2];
        public bool IsStarted;
        public StrategyBattle Battle;

        /// <summary>
        /// The team that has won the game, or -1
        /// </summary>
        public int Winner = -1;
        public bool IsSurrender;
        public List<string> Log = new List<string>();

        /// <summary>
        /// Chosen by the host, for places that have no map of their own.
        /// </summary>
        public bool UseWorkshopMaps;
        public List<string> RecentMaps = new List<string>();

        private int nextUnit = 1;
        private int nextDesign = 1;

        /// <summary>
        /// Goes up whenever something happens that others could not work out on their own.
        /// </summary>
        public int Revision { get; private set; }

        private static EarthGrid Grid => EarthGrid.Instance;

        public bool IsRunning => IsStarted && Battle == null && Winner == -1;

        public static StrategyState Create()
        {
            var state = new StrategyState();
            foreach (var city in EarthBoard.StrategyCities)
            {
                var position = new BoardPoint(city.X, city.Y);
                if (!Grid.TryFindNearest(position, false, 0, 0.05f, out var land))
                    throw new InvalidOperationException($"{city.Name} is not on land.");
                // Its battle map has no water.
                bool isInland = city.Id == "mexico_city";
                // Nobody gets anywhere from a lake.
                bool isCoastal = Grid.TryFindNearest(land, true, Grid.Ocean, HARBOR_DISTANCE, out var harbor) && !isInland;
                state.Cities.Add(new StrategyCity
                {
                    Id = city.Id,
                    Name = city.Name,
                    Position = Round(land),
                    IsCoastal = isCoastal,
                    Harbor = Round(harbor),
                    Income = LARGE_CITIES.Contains(city.Id) ? 80 : SMALL_CITIES.Contains(city.Id) ? 45 : 60,
                });
            }
            return state;
        }

        #region Questions

        /// <returns>null if it is gone</returns>
        public StrategyUnit GetUnit(int id)
        {
            // They are always in the order in which they were built.
            int from = 0, to = Units.Count - 1;
            while (from <= to)
            {
                int middle = (from + to) / 2;
                if (Units[middle].Id == id)
                    return Units[middle];
                if (Units[middle].Id < id)
                    from = middle + 1;
                else
                    to = middle - 1;
            }
            return null;
        }

        public DivisionDesign DesignOf(StrategyUnit unit) => Designs[unit.Design];
        public string NameOf(StrategyUnit unit) => unit.Name != string.Empty ? unit.Name : DesignOf(unit).Name;
        public StrategyCity GetCity(int index) => index >= 0 && index < Cities.Count ? Cities[index] : null;

        /// <summary>
        /// The land divisions on a ship.
        /// </summary>
        public IEnumerable<StrategyUnit> CargoOf(StrategyUnit ship) => Units.Where(x => x.Carrier == ship.Id && !DesignOf(x).IsAir);

        /// <summary>
        /// The air divisions that are based on a ship.
        /// </summary>
        public IEnumerable<StrategyUnit> WingsOf(StrategyUnit ship) => Units.Where(x => x.Carrier == ship.Id && DesignOf(x).IsAir);

        public bool IsLand(StrategyUnit unit) => !DesignOf(unit).IsNaval && !DesignOf(unit).IsAir;

        /// <summary>
        /// How many planes can be based on a naval division.
        /// </summary>
        public int GetPlaneRoom(StrategyUnit ship)
        {
            return DesignOf(ship).Vehicles.Select((x, i) => (Arsenal.FindVehicle(x.Kind)?.PlaneRoom ?? 0) * ship.Vehicles[i]).Sum();
        }

        /// <summary>
        /// What it would cost to replace everything the unit has lost.
        /// </summary>
        public int GetRepairPrice(StrategyUnit unit)
        {
            var design = DesignOf(unit);
            return design.Soldiers.Select((x, i) => (x.Count - unit.Soldiers[i]) * x.Price).Sum()
                + design.Vehicles.Select((x, i) => (x.Count - unit.Vehicles[i]) * x.Price).Sum();
        }

        /// <summary>
        /// The worth of everything that is left.
        /// </summary>
        public int GetStrength(StrategyUnit unit) => DesignOf(unit).Price - GetRepairPrice(unit);

        public float GetSpeed(StrategyUnit unit)
        {
            var design = DesignOf(unit);
            float speed = design.IsAir ? PLANE_SPEED : SHIP_SPEED;
            if (IsLand(unit))
                speed = FOOT_SPEED + (DRIVE_SPEED - FOOT_SPEED) * Math.Min(1f, unit.VehicleCount * 6f / Math.Max(1, unit.SoldierCount));
            return unit.Retreat > 0f ? speed * RETREAT_SPEED : IsOnEnemyLand(unit) ? speed * ENEMY_LAND_SPEED : speed;
        }

        /// <summary>
        /// Those that this unit keeps pace with, including itself. Whoever has arrived, is on a ship, or retreats doesn't
        /// slow down the others. Planes are on their own, as they can't join a battle until they have landed.
        /// </summary>
        private IEnumerable<StrategyUnit> GroupOf(StrategyUnit unit)
        {
            if (unit.Group == -1 || !Travels(unit))
                return new[] { unit };
            bool isAir = DesignOf(unit).IsAir;
            return Units.Where(x => x.Group == unit.Group && x.Team == unit.Team && Travels(x) && DesignOf(x).IsAir == isAir);
        }

        private static bool Travels(StrategyUnit unit) => unit.IsMoving && !unit.IsAboard && unit.Retreat <= 0f;

        /// <summary>
        /// The speed of each unit, where a group is as slow as its slowest member. See `GroupOf`.
        /// </summary>
        private float[] GetSpeeds()
        {
            var speeds = new float[Units.Count];
            Dictionary<int, float> slowest = null;
            int KeyOf(StrategyUnit unit) => unit.Group * 4 + unit.Team * 2 + (DesignOf(unit).IsAir ? 1 : 0);
            for (int i = 0; i < speeds.Length; i++)
            {
                var unit = Units[i];
                if (!unit.IsMoving)
                    continue;
                speeds[i] = GetSpeed(unit);
                if (unit.Group == -1 || !Travels(unit))
                    continue;
                slowest ??= new Dictionary<int, float>();
                int key = KeyOf(unit);
                slowest[key] = slowest.TryGetValue(key, out float other) ? Math.Min(other, speeds[i]) : speeds[i];
            }
            for (int i = 0; i < speeds.Length && slowest != null; i++)
            {
                if (Units[i].Group != -1 && Travels(Units[i]))
                    speeds[i] = slowest[KeyOf(Units[i])];
            }
            return speeds;
        }

        public bool IsInGroup(StrategyUnit unit) => GroupOf(unit).Skip(1).Any();

        /// <summary>
        /// The money of a team in each minute.
        /// </summary>
        public float GetIncome(int team)
        {
            return Cities.Where(x => x.Owner == team).Sum(x => x.Income) - Units.Where(x => x.Team == team).Sum(GetUpkeep);
        }

        /// <summary>
        /// What a unit costs in each minute.
        /// </summary>
        public float GetUpkeep(StrategyUnit unit) => DesignOf(unit).Price * UPKEEP;

        public string CheckStart(int team, int city)
        {
            if (IsStarted)
                return "The game has already started.";
            return GetCity(city) == null ? "This is not a city." : null;
        }

        /// <returns>why it is not possible, or null if it is</returns>
        public string CheckBuild(int team, int index, DivisionDesign design)
        {
            var city = GetCity(index);
            if (city == null || city.Owner != team)
                return "You don't hold this city.";
            if (design.IsNaval && !city.IsCoastal)
                return $"{city.Name} is not at the sea.";
            if (city.Unrest > 0f)
                return $"{city.Name} can build in {(int)Math.Ceiling(city.Unrest)} seconds.";
            if (city.Builds.Count >= MAX_BUILDS)
                return $"{city.Name} is busy.";
            if (Money[team] < GetBuildPrice(team, design))
                return "You don't have enough money.";
            return null;
        }

        /// <summary>
        /// Is it close enough to a city of its team for quick repairs?
        /// </summary>
        public bool IsAtCity(StrategyUnit unit)
        {
            bool isNaval = DesignOf(unit).IsNaval || unit.IsAboard && DesignOf(unit).IsAir;
            return Cities.Any(x => x.Owner == unit.Team && (!isNaval || x.IsCoastal) && (isNaval ? x.Harbor : x.Position).DistanceTo(unit.Position) < REPAIR_RADIUS);
        }

        /// <returns>why it is not possible, or null if it is</returns>
        public string CheckRepair(StrategyUnit unit)
        {
            int price = GetRepairPrice(unit);
            if (price == 0)
                return "Nothing has to be repaired.";
            if (unit.Repair > 0f)
                return "It is already being repaired.";
            bool isOnCarrier = unit.IsAboard && DesignOf(unit).IsAir;
            if (unit.IsAboard && !isOnCarrier || unit.IsMoving || unit.Retreat > 0f)
                return "It has to stop first.";
            if (!IsAtCity(unit))
            {
                if (!IsLand(unit))
                    return DesignOf(unit).IsNaval || isOnCarrier ? "It has to be close to one of your cities at the sea." : "It has to be close to one of your cities.";
                if (unit.Supply < 1f || IsCutOff(unit))
                    return "It needs supplies first.";
            }
            if (Money[unit.Team] < price)
                return "You don't have enough money.";
            return null;
        }

        #endregion

        public void Changed() => Revision++;

        private void AddLog(string text)
        {
            Log.Add(text);
            if (Log.Count > LOG_LENGTH)
                Log.RemoveAt(0);
            Changed();
        }

        private static string TeamName(int team) => team == 0 ? "Blue" : "Red";

        #region Orders

        /// <returns>why the order is not possible, or null if it was carried out</returns>
        public string Execute(int team, JSONNode order, Arsenal arsenal)
        {
            string type = order["type"].Value;
            if (Winner != -1)
                return "The game is over.";
            if (type == "pick")
                return Pick(team, order["city"].AsInt);
            if (!IsStarted)
                return "Choose a city first.";

            string error;
            switch (type)
            {
                case "speed":
                    float speed = order["value"].AsFloat;
                    if (!SPEEDS.Contains(speed))
                        return "This speed is not possible.";
                    Speed = speed;
                    Changed();
                    return null;
                case "surrender":
                    Winner = 1 - team;
                    IsSurrender = true;
                    Battle = null;
                    AddLog($"{TeamName(team)} surrendered");
                    return null;
            }
            if (Battle != null)
                return "There is a battle.";

            switch (type)
            {
                case "build": error = Build(team, order["city"].AsInt, DivisionDesign.FromJson(order["design"]), arsenal); break;
                case "cancel": error = CancelBuild(team, order["city"].AsInt); break;
                case "move": error = MoveGroup(team, order); break;
                case "line": error = MoveToLine(team, order); break;
                case "front": error = ForUnits(team, order, HoldFront); break;
                case "air": error = ForUnits(team, order, x => SetGrounded(x, !order["value"].AsBool)); break;
                case "name": error = ForUnits(team, order, x => Rename(x, order["name"].Value)); break;
                case "conquer": error = ForUnits(team, order, Conquer); break;
                case "guard": error = ForUnits(team, order, x => Guard(x, null)); break;
                case "auto": error = ForUnits(team, order, x => SetAutomatic(x, order["value"].AsBool)); break;
                case "stop": error = ForUnits(team, order, Stop); break;
                case "repair": error = ForUnits(team, order, StartRepair); break;
                case "disband": error = ForUnits(team, order, Disband); break;
                default: return "This order is unknown.";
            }
            Changed();
            return error;
        }

        /// <summary>
        /// One unit that can't do it doesn't keep the others from doing it.
        /// </summary>
        private string ForUnits(int team, JSONNode order, Func<StrategyUnit, string> action)
        {
            string error = null;
            bool isDone = false;
            foreach (int id in order["units"].Children.Select(x => x.AsInt).Distinct().ToList())
            {
                var unit = GetUnit(id);
                if (unit == null || unit.Team != team)
                    continue;
                string problem = unit.Retreat > 0f ? "It is still retreating." : action(unit);
                isDone |= problem == null;
                error ??= problem;
            }
            return isDone ? null : error ?? "These divisions are gone.";
        }

        private string MoveGroup(int team, JSONNode order)
        {
            var group = new List<StrategyUnit>();
            string error = ForUnits(team, order, unit =>
            {
                string problem = Move(unit, order);
                if (problem == null)
                    group.Add(unit);
                return problem;
            });
            SetGroup(group);
            return error;
        }

        private void SetGroup(List<StrategyUnit> group)
        {
            int id = group.Count > 1 ? Units.Max(x => x.Group) + 1 : -1;
            foreach (var unit in group)
                unit.Group = id;
        }

        private string Pick(int team, int city)
        {
            string error = CheckStart(team, city);
            if (error != null)
                return error;
            Picks[team] = city;
            HasPicked[team] = true;
            Changed();
            if (!HasPicked[1 - team])
                return null;

            if (Cities[Picks[0]].Position.DistanceTo(Cities[Picks[1]].Position) < MIN_START_DISTANCE)
            {
                Picks = new[] { -1, -1 };
                HasPicked = new bool[2];
                AddLog("Both sides chose almost the same place. Choose again.");
                return null;
            }

            IsStarted = true;
            var infantry = AddDesign(DivisionDesign.CreateDefaults(new Arsenal()).First(x => !x.IsNaval && !x.IsAir));
            var ships = AddDesign(DivisionDesign.CreateDefaults(new Arsenal()).First(x => x.IsNaval && !x.IsConvoy));
            var convoy = AddDesign(DivisionDesign.CreateDefaults(new Arsenal()).First(x => x.IsConvoy));
            for (int i = 0; i < 2; i++)
            {
                var start = Cities[Picks[i]];
                start.Owner = i;
                AddUnit(i, infantry, start);
                AddUnit(i, infantry, start);
                if (start.IsCoastal)
                {
                    AddUnit(i, ships, start);
                    AddUnit(i, convoy, start);
                }
                AddLog($"{TeamName(i)} starts in {start.Name}");
            }
            StartLand();
            return null;
        }

        private int AddDesign(DivisionDesign design)
        {
            string text = design.ToJson().ToString();
            foreach (var known in Designs)
            {
                if (known.Value.ToJson().ToString() == text)
                    return known.Key;
            }
            // Forget those that nobody has any more.
            foreach (int id in Designs.Keys.Where(x => Units.All(u => u.Design != x) && Cities.All(c => c.Builds.All(b => b.Design != x))).ToList())
            {
                if (IsStarted && Units.Count > 0)
                    Designs.Remove(id);
            }
            Designs[nextDesign] = design;
            return nextDesign++;
        }

        private StrategyUnit AddUnit(int team, int designId, StrategyCity city)
        {
            var design = Designs[designId];
            var unit = new StrategyUnit
            {
                Id = nextUnit++,
                Team = team,
                Design = designId,
                Soldiers = design.Soldiers.Select(x => x.Count).ToArray(),
                Vehicles = design.Vehicles.Select(x => x.Count).ToArray(),
                Position = design.IsNaval ? city.Harbor : city.Position,
            };
            Units.Add(unit);
            return unit;
        }

        private string Build(int team, int index, DivisionDesign design, Arsenal arsenal)
        {
            string error = design.Check(arsenal);
            if (error != null)
                return error;
            // Never trust the prices of another player.
            design.UpdatePrices(arsenal);
            error = CheckBuild(team, index, design);
            if (error != null)
                return error;

            int price = GetBuildPrice(team, design);
            Money[team] -= price;
            Cities[index].Builds.Add(new StrategyBuild { Design = AddDesign(design), Left = GetBuildTime(design), Price = price });
            return null;
        }

        public static float GetBuildTime(DivisionDesign design) => Math.Max(5f, Math.Min(60f, design.Price / BUILD_SPEED));

        private string CancelBuild(int team, int index)
        {
            var city = GetCity(index);
            if (city == null || city.Owner != team || city.Builds.Count == 0)
                return "There is nothing to cancel.";
            var build = city.Builds[city.Builds.Count - 1];
            city.Builds.RemoveAt(city.Builds.Count - 1);
            Money[team] += build.Price;
            return null;
        }

        private string StartRepair(StrategyUnit unit)
        {
            string error = CheckRepair(unit);
            if (error != null)
                return error;
            unit.RepairPrice = GetRepairPrice(unit);
            Money[unit.Team] -= unit.RepairPrice;
            unit.Repair = Math.Max(3f, unit.RepairPrice / REPAIR_SPEED) * (IsAtCity(unit) ? 1f : FIELD_REPAIR_TIME);
            return null;
        }

        private void CancelRepair(StrategyUnit unit)
        {
            if (unit.Repair <= 0f)
                return;
            Money[unit.Team] += unit.RepairPrice;
            unit.Repair = 0f;
            unit.RepairPrice = 0;
        }

        private string Stop(StrategyUnit unit)
        {
            if (unit.IsAboard)
                return "It is on a ship.";
            if (DesignOf(unit).IsAir)
                return "Planes can't stop in the air.";
            ClearOrders(unit);
            unit.IsManual = IsConvoy(unit);
            return null;
        }

        /// <summary>
        /// What its owner gets for deleting this unit.
        /// </summary>
        public int GetRefund(StrategyUnit unit) => (int)(GetStrength(unit) * REFUND) + (unit.Repair > 0f ? unit.RepairPrice : 0);

        /// <returns>why it can't be deleted, or null if it can</returns>
        public string CheckDisband(StrategyUnit unit)
        {
            if (unit.Retreat > 0f)
                return "It is still retreating.";
            if (unit.IsAboard && IsLand(unit))
                return "It has to land first.";
            if (IsCutOff(unit))
                return "It is cut off, so nobody gets out.";
            if (!DesignOf(unit).IsNaval)
                return null;
            if (CargoOf(unit).Any())
                return "The troops on board have to land first.";
            // The sea has no supplies, so this is what being surrounded means for ships.
            return Units.Any(x => x.Team != unit.Team && !x.IsAboard && x.Retreat <= 0f && DesignOf(x).IsNaval && x.Position.DistanceTo(unit.Position) < BATTLE_RADIUS && CanSee(unit.Team, x))
                ? "Enemy ships are too close." : null;
        }

        private string Disband(StrategyUnit unit)
        {
            string error = CheckDisband(unit);
            if (error != null)
                return error;
            Money[unit.Team] += GetRefund(unit);
            Remove(unit);
            return null;
        }

        private static string Rename(StrategyUnit unit, string name)
        {
            // On one line, as it is shown next to other things.
            name = string.Join(" ", name.Split((char[])null, StringSplitOptions.RemoveEmptyEntries));
            unit.Name = name.Length > DivisionDesign.MAX_NAME ? name.Substring(0, DivisionDesign.MAX_NAME).Trim() : name;
            return null;
        }

        private string SetGrounded(StrategyUnit unit, bool isGrounded)
        {
            if (!DesignOf(unit).IsAir)
                return "This is only for planes.";
            unit.IsGrounded = isGrounded;
            return null;
        }

        private void ClearOrders(StrategyUnit unit)
        {
            unit.Path.Clear();
            unit.Target = -1;
            unit.Boarding = -1;
            unit.Goal = null;
            unit.Landing = null;
            unit.Group = -1;
            unit.HoldsFront = false;
            unit.IsWaiting = false;
            unit.IsConquering = false;
            unit.IsGuard = false;
            unit.Guarded = -1;
        }

        private string Move(StrategyUnit unit, JSONNode order)
        {
            if (unit.Repair > 0f)
                CancelRepair(unit);
            var goal = new BoardPoint(FromFixed(order["x"].AsInt), FromFixed(order["y"].AsInt)).Wrapped();
            if (goal.Y < 0f || goal.Y >= 1f)
                return "This is not on the map.";
            bool isNaval = DesignOf(unit).IsNaval;

            var target = order.HasKey("target") ? GetUnit(order["target"].AsInt) : null;
            if (target != null)
            {
                if (DesignOf(unit).IsAir)
                {
                    if (target.Team != unit.Team)
                        return "Planes join battles in their range on their own.";
                    // Other ships may just be next to the city where they should go.
                    return DesignOf(target).IsNaval && GetPlaneRoom(target) > 0 ? FlyToShip(unit, target) : FlyTo(unit, goal);
                }
                if (target.Team == unit.Team && isNaval && !IsConvoy(unit) && IsConvoy(target))
                    return Guard(unit, target);
                // Planes can't be attacked on the ground, but their city can be taken.
                if (target.Team == unit.Team || DesignOf(target).IsAir)
                    return !isNaval && DesignOf(target).IsNaval ? Board(unit, target, null) : MoveTo(unit, target.Position);
                if (unit.IsAboard)
                    return "It has to land first.";
                if (!CanSee(unit.Team, target))
                    return "You can't see it any more.";
                string error = MoveTo(unit, target.Position);
                if (error == null)
                    unit.Target = target.Id;
                return error;
            }
            // A convoy that carries someone is free again once they are on land.
            bool isManual = IsConvoy(unit) && (unit.IsManual || !CargoOf(unit).Any());
            string problem = MoveTo(unit, goal);
            if (problem == null)
                unit.IsManual = isManual;
            return problem;
        }

        /// <summary>
        /// Go anywhere. Land units take a convoy if they have to, and ships with units on board land them.
        /// </summary>
        public string MoveTo(StrategyUnit unit, BoardPoint goal)
        {
            if (DesignOf(unit).IsAir)
                return FlyTo(unit, goal);

            bool isNaval = DesignOf(unit).IsNaval;
            if (unit.IsAboard)
            {
                // Tell it where to go once it is on land.
                var ship = GetUnit(unit.Carrier);
                if (!Grid.TryFindNearest(goal, false, 0, 0.03f, out goal))
                    return "There is no land.";
                string problem = Land(ship, goal);
                if (problem == null)
                    unit.Goal = goal;
                return problem;
            }

            if (isNaval)
            {
                if (CargoOf(unit).Any() && !Grid.IsSea(goal))
                {
                    string problem = Land(unit, goal);
                    if (problem == null)
                    {
                        foreach (var cargo in CargoOf(unit))
                            cargo.Goal = goal;
                    }
                    return problem;
                }
                int sea = Grid.GetPart(unit.Position, true);
                if (!Grid.TryFindNearest(goal, true, sea, 0.06f, out goal))
                    return "Ships can't get there.";
                var way = FindWay(unit, unit.Position, goal);
                if (way == null)
                    return NoWay(unit.Team);
                ClearOrders(unit);
                unit.Path = way;
                return null;
            }

            if (!Grid.TryFindNearest(goal, false, 0, 0.03f, out goal))
                return "Only ships can go there.";
            var path = FindWay(unit, unit.Position, goal);
            if (path != null)
            {
                ClearOrders(unit);
                unit.Path = path;
                return null;
            }

            return TakeConvoy(unit, goal);
        }

        private bool HasRoom(StrategyUnit ship, StrategyUnit unit)
        {
            return Units.Count(x => x != unit && IsLand(x) && (x.Carrier == ship.Id || x.Boarding == ship.Id)) < MAX_CARGO;
        }

        /// <param name="goal">Where the ship should take it, or null if it only should go on board</param>
        private string Board(StrategyUnit unit, StrategyUnit ship, BoardPoint? goal)
        {
            if (unit.IsAboard)
                return "It is already on a ship.";
            if (!IsConvoy(ship))
                return "Only convoys can carry troops.";
            if (!HasRoom(ship, unit))
                return $"A convoy can carry {MAX_CARGO} others.";

            int land = Grid.GetPart(unit.Position, false), sea = Grid.GetPart(ship.Position, true);
            // Everyone who boards the same ship meets in the same place.
            var other = Units.Find(x => x.Boarding == ship.Id && x != unit && IsLand(x));
            var near = other != null ? (other.IsMoving ? other.Path[other.Path.Count - 1] : other.Position) : unit.Position;
            if (!Grid.TryFindCoast(near, land, sea, out var coast, out var pickup))
                return "The ships can't get there.";
            BoardPoint? landing = null;
            if (goal != null)
            {
                if (!Grid.TryFindCoast(goal.Value, Grid.GetPart(goal.Value, false), sea, out _, out var drop))
                    return "The ships can't get there.";
                landing = drop;
            }
            var path = FindWay(unit, unit.Position, coast);
            var way = FindWay(ship, ship.Position, pickup);
            // It must not pick up troops that it can't bring there.
            if (path == null || way == null || landing != null && !Grid.IsConnected(pickup, landing.Value, GetBlock(ship.Team)))
                return NoWay(ship.Team);

            ClearOrders(unit);
            unit.Path = path;
            unit.Boarding = ship.Id;
            unit.Goal = goal;
            ship.Target = -1;
            ship.Group = -1;
            ship.Path = way;
            ship.Landing = landing;
            CancelRepair(ship);
            return null;
        }

        /// <summary>
        /// Planes fly straight to another city and stay there.
        /// </summary>
        private string FlyTo(StrategyUnit unit, BoardPoint goal)
        {
            var city = Cities.OrderBy(x => x.Position.DistanceTo(goal)).First();
            if (city.Owner != unit.Team || city.Position.DistanceTo(goal) > LANDING_RADIUS)
                return "Planes can only land in your cities and on your aircraft carriers.";
            ClearOrders(unit);
            unit.Carrier = -1;
            if (unit.Position.DistanceTo(city.Position) > 0f)
                unit.Path.Add(city.Position);
            return null;
        }

        private string FlyToShip(StrategyUnit unit, StrategyUnit ship)
        {
            if (unit.Carrier == ship.Id)
                return null;
            if (!HasPlaneRoom(ship, unit))
                return $"There is only room for {GetPlaneRoom(ship)} planes.";
            ClearOrders(unit);
            unit.Carrier = -1;
            unit.Boarding = ship.Id;
            unit.Path.Add(ship.Position);
            return null;
        }

        private bool HasPlaneRoom(StrategyUnit ship, StrategyUnit unit)
        {
            // Lost planes can be replaced, so they keep their room.
            return Units.Where(x => x != unit && DesignOf(x).IsAir && (x.Carrier == ship.Id || x.Boarding == ship.Id)).Sum(x => DesignOf(x).VehicleCount)
                + DesignOf(unit).VehicleCount <= GetPlaneRoom(ship);
        }

        /// <summary>
        /// Take everyone on board to the coast next to a place on land.
        /// </summary>
        private string Land(StrategyUnit ship, BoardPoint goal)
        {
            if (ship.Retreat > 0f)
                return "It is still retreating.";
            int sea = Grid.GetPart(ship.Position, true);
            if (!Grid.TryFindCoast(goal, Grid.GetPart(goal, false), sea, out _, out var drop))
                return "The ships can't get there.";
            var way = FindWay(ship, ship.Position, drop);
            if (way == null)
                return NoWay(ship.Team);
            foreach (var unit in Units.Where(x => x.Boarding == ship.Id && IsLand(x)))
                ClearOrders(unit);
            CancelRepair(ship);
            ClearOrders(ship);
            ship.Path = way;
            ship.Landing = drop;
            return null;
        }

        #endregion

        #region Time

        /// <summary>
        /// Let time pass.
        /// </summary>
        /// <param name="seconds">Of the rules, see `PACE`</param>
        /// <param name="isHost">Everyone else only works out what is certain until the host sends the next state.</param>
        public void Advance(float seconds, bool isHost)
        {
            seconds *= Speed;
            while (seconds > 0f && IsRunning)
            {
                float step = Math.Min(MAX_STEP, seconds);
                seconds -= step;
                Step(step, isHost);
            }
        }

        private void Step(float time, bool isHost)
        {
            Time += time;
            for (int i = 0; i < 2; i++)
                Money[i] = Math.Max(0f, Money[i] + GetIncome(i) / 60f * time);

            foreach (var city in Cities)
            {
                city.Unrest = Math.Max(0f, city.Unrest - time);
                if (city.Builds.Count == 0)
                    continue;
                city.Builds[0].Left = Math.Max(0f, city.Builds[0].Left - time);
                if (isHost && city.Builds[0].Left <= 0f)
                {
                    AddUnit(city.Owner, city.Builds[0].Design, city);
                    city.Builds.RemoveAt(0);
                    Changed();
                }
            }

            // Before anyone moves, so that it is the same for the whole group.
            var speeds = GetSpeeds();
            for (int i = 0; i < Units.Count; i++)
            {
                var unit = Units[i];
                unit.Retreat = Math.Max(0f, unit.Retreat - time);
                // Nothing gets to those that are cut off.
                if (unit.Repair > 0f && unit.Supply >= 1f)
                {
                    unit.Repair = Math.Max(0f, unit.Repair - time);
                    if (unit.Repair <= 0f)
                    {
                        unit.Soldiers = DesignOf(unit).Soldiers.Select(x => x.Count).ToArray();
                        unit.Vehicles = DesignOf(unit).Vehicles.Select(x => x.Count).ToArray();
                        unit.RepairPrice = 0;
                    }
                }
                if (!unit.IsAboard)
                    Walk(unit, speeds[i] * time);
            }
            foreach (var unit in Units.Where(x => x.IsAboard))
                unit.Position = GetUnit(unit.Carrier).Position;
            UpdateLand(time, isHost);

            if (!isHost)
                return;
            UpdateTransport();
            UpdateConvoys(time);
            UpdateGuards(time);
            UpdatePlanes();
            UpdateTargets(time);
            UpdateFronts(time);
            UpdateConquest(time);
            UpdateCapture(time);
            if (Winner == -1)
                FindBattle();
        }

        private static void Walk(StrategyUnit unit, float distance)
        {
            while (unit.Path.Count > 0 && distance > 0f)
            {
                var next = unit.Path[0];
                float left = unit.Position.DistanceTo(next);
                if (left <= distance)
                {
                    distance -= left;
                    unit.Position = next;
                    unit.Path.RemoveAt(0);
                    continue;
                }
                float part = distance / left;
                unit.Position = new BoardPoint(unit.Position.X + BoardPoint.DeltaX(unit.Position.X, next.X) * part,
                    unit.Position.Y + (next.Y - unit.Position.Y) * part).Wrapped();
                return;
            }
        }

        private void UpdateTransport()
        {
            foreach (var unit in Units)
            {
                if (unit.Boarding == -1 || !IsLand(unit))
                    continue;
                var ship = GetUnit(unit.Boarding);
                if (ship == null)
                {
                    ClearOrders(unit);
                    Changed();
                }
                else if (!unit.IsMoving && !ship.IsMoving)
                {
                    if (unit.Position.DistanceTo(ship.Position) < BOARDING_DISTANCE)
                    {
                        unit.Carrier = ship.Id;
                        unit.Position = ship.Position;
                    }
                    // Otherwise the ship has got another order, and the next one has to come.
                    unit.Boarding = -1;
                    unit.IsWaiting = !unit.IsAboard && unit.Goal != null;
                    Changed();
                }
            }

            foreach (var ship in Units)
            {
                if (ship.Landing == null || ship.IsMoving || Units.Any(x => x.Boarding == ship.Id && IsLand(x)))
                    continue;
                var cargo = CargoOf(ship).ToList();
                if (cargo.Count > 0 && ship.Position.DistanceTo(ship.Landing.Value) > 0.001f)
                {
                    ship.Path = FindWay(ship, ship.Position, ship.Landing.Value) ?? new List<BoardPoint>();
                    if (!ship.IsMoving)
                        ship.Landing = null;
                    Changed();
                    continue;
                }
                foreach (var unit in cargo)
                    Disembark(unit, ship);
                ship.Landing = null;
                Changed();
            }
        }

        /// <summary>
        /// Planes always need a place to land.
        /// </summary>
        private void UpdatePlanes()
        {
            foreach (var unit in Units.Where(x => DesignOf(x).IsAir))
            {
                int id = unit.IsAboard ? unit.Carrier : unit.Boarding;
                var ship = GetUnit(id);
                bool isSafe;
                if (id != -1)
                {
                    isSafe = ship != null && HasPlaneRoom(ship, unit);
                    if (isSafe && !unit.IsAboard)
                    {
                        if (unit.Position.DistanceTo(ship.Position) < CONTACT * 0.3f)
                        {
                            ClearOrders(unit);
                            unit.Carrier = id;
                            unit.Position = ship.Position;
                            Changed();
                        }
                        else if (!unit.IsMoving || unit.Path[0].DistanceTo(ship.Position) > CONTACT * 0.25f)
                        {
                            unit.Path = new List<BoardPoint> { ship.Position };
                            Changed();
                        }
                    }
                }
                else
                {
                    var end = unit.IsMoving ? unit.Path[unit.Path.Count - 1] : unit.Position;
                    isSafe = Cities.Any(x => x.Owner == unit.Team && x.Position.DistanceTo(end) < 0.001f);
                }
                if (isSafe)
                    continue;

                var home = Cities.Where(x => x.Owner == unit.Team).OrderBy(x => x.Position.DistanceTo(unit.Position)).FirstOrDefault();
                if (home == null)
                    continue;
                CancelRepair(unit);
                FlyTo(unit, home.Position);
                Changed();
            }
        }

        private void Disembark(StrategyUnit unit, StrategyUnit ship)
        {
            int part = unit.Goal != null ? Grid.GetPart(unit.Goal.Value, false) : 0;
            if (!Grid.TryFindNearest(ship.Position, false, part, 0.02f, out var land)
                && !Grid.TryFindNearest(ship.Position, false, 0, 0.02f, out land))
                return;
            var goal = unit.Goal;
            int group = unit.Group;
            unit.Carrier = -1;
            unit.Position = land;
            ClearOrders(unit);
            unit.Group = group;
            if (goal != null)
                unit.Path = Grid.FindPath(land, goal.Value, false) ?? new List<BoardPoint>();
        }

        private float nextTargetUpdate;

        private void UpdateTargets(float time)
        {
            nextTargetUpdate -= time;
            if (nextTargetUpdate > 0f)
                return;
            nextTargetUpdate = 1f;
            foreach (var unit in Units.Where(x => x.Target != -1).ToList())
            {
                var target = GetUnit(unit.Target);
                if (target == null || target.IsAboard)
                {
                    ClearOrders(unit);
                    Changed();
                    continue;
                }
                if (!CanSee(unit.Team, target))
                {
                    // Look for it where it was last.
                    if (!unit.IsMoving)
                    {
                        unit.Target = -1;
                        Changed();
                    }
                    continue;
                }
                var end = unit.IsMoving ? unit.Path[unit.Path.Count - 1] : unit.Position;
                if (end.DistanceTo(target.Position) < CONTACT * 0.6f)
                    continue;
                int id = unit.Target;
                // It may have got on other land. Keep following it only if that is easy.
                bool isNaval = DesignOf(unit).IsNaval;
                if (Grid.TryFindNearest(target.Position, isNaval, Grid.GetPart(unit.Position, isNaval), 0.03f, out var goal)
                    && goal.DistanceTo(end) > 0.001f)
                {
                    unit.Path = FindWay(unit, unit.Position, goal) ?? new List<BoardPoint>();
                    unit.Target = id;
                    Changed();
                }
                else if (!unit.IsMoving)
                {
                    unit.Target = -1;
                    Changed();
                }
            }
        }

        private void UpdateCapture(float time)
        {
            foreach (var city in Cities)
            {
                var present = Units.Where(x => !x.IsAboard && x.Retreat <= 0f && IsLand(x) && x.Position.DistanceTo(city.Position) < CAPTURE_RADIUS)
                    .Select(x => x.Team).Distinct().ToList();
                int team = present.Count == 1 ? present[0] : -1;
                if (team == -1 || team == city.Owner)
                {
                    if (city.Capturer != -1 && present.Count < 2)
                    {
                        city.Capturer = -1;
                        city.Capture = 0f;
                        Changed();
                    }
                    continue;
                }
                if (city.Capturer != team)
                {
                    city.Capturer = team;
                    city.Capture = 0f;
                    Changed();
                }
                city.Capture += time / CAPTURE_TIME;
                if (city.Capture >= 1f)
                    TakeCity(city, team);
            }
        }

        private void TakeCity(StrategyCity city, int team)
        {
            int loser = city.Owner;
            city.Owner = team;
            city.Capturer = -1;
            city.Capture = 0f;
            city.Unrest = UNREST_TIME;
            city.Builds.Clear();
            AddLog($"{TeamName(team)} took {city.Name}");
            if (loser != -1 && Cities.All(x => x.Owner != loser))
            {
                Winner = team;
                AddLog($"{TeamName(loser)} has no cities left");
            }
        }

        #endregion

        #region Battle

        private bool CanFight(StrategyUnit unit) => !unit.IsAboard && unit.Retreat <= 0f && !DesignOf(unit).IsAir;

        /// <summary>
        /// Planes that would join a battle if there was one in their range.
        /// </summary>
        public bool IsReadyToFly(StrategyUnit unit)
        {
            return DesignOf(unit).IsAir && !unit.IsGrounded && !unit.IsMoving && unit.Repair <= 0f && unit.SoldierCount > 0 && unit.VehicleCount > 0;
        }

        private void FindBattle()
        {
            StrategyUnit first = null, second = null;
            float best = CONTACT;
            var reds = Units.Where(x => x.Team == 1 && CanFight(x)).ToList();
            foreach (var a in Units)
            {
                if (a.Team != 0 || !CanFight(a))
                    continue;
                float y = a.Position.Y;
                foreach (var b in reds)
                {
                    // Most of them are far away, and this is called all the time.
                    if (Math.Abs(b.Position.Y - y) >= best)
                        continue;
                    // Ships only fight with troops on land if someone wants it.
                    if (DesignOf(a).IsNaval != DesignOf(b).IsNaval && a.Target != b.Id && b.Target != a.Id)
                        continue;
                    float distance = a.Position.DistanceTo(b.Position);
                    if (distance >= best)
                        continue;
                    best = distance;
                    first = a;
                    second = b;
                }
            }
            if (first != null)
                StartBattle(first, second);
        }

        private void StartBattle(StrategyUnit blue, StrategyUnit red)
        {
            // Whoever holds the city nearby defends it. Otherwise it is whoever came.
            var position = new BoardPoint(blue.Position.X + BoardPoint.DeltaX(blue.Position.X, red.Position.X) / 2f, (blue.Position.Y + red.Position.Y) / 2f).Wrapped();
            int city = Enumerable.Range(0, Cities.Count).OrderBy(x => Cities[x].Position.DistanceTo(position)).First();
            bool isSea = DesignOf(blue).IsNaval && DesignOf(red).IsNaval;
            bool needsShips = DesignOf(blue).IsNaval || DesignOf(red).IsNaval;
            if (isSea || Cities[city].Position.DistanceTo(position) > CITY_BATTLE_RADIUS || needsShips && !Cities[city].IsCoastal)
                city = -1;

            int attacker = blue.Target == red.Id ? 0 : red.Target == blue.Id ? 1
                : city != -1 && Cities[city].Owner != -1 ? 1 - Cities[city].Owner
                : red.IsMoving && !blue.IsMoving ? 1 : 0;

            // The map of the city has no water for them, so they fight on the coast nearby.
            if (city != -1 && !(HasRoomFor(city, blue) && HasRoomFor(city, red)))
                city = -1;

            var battle = new StrategyBattle { Attacker = attacker, Position = position, City = city, IsNight = IsNight(GetHour(position.X)) };
            bool allowShips = isSea || city == -1 || Cities[city].IsCoastal;
            ChooseUnits(battle, blue, red, x => isSea ? DesignOf(x).IsNaval : (allowShips || !DesignOf(x).IsNaval) && (city == -1 || HasRoomFor(city, x)));
            battle.HasShips = battle.Units.Any(x => x.Any(id => DesignOf(GetUnit(id)).IsNaval));

            battle.MapKey = city != -1 ? Cities[city].Id : isSea ? GetSeaMap(battle) : (battle.HasShips ? "coast_" : "field_") + GetBiomeKey(position);
            var nearest = Cities.OrderBy(x => x.Position.DistanceTo(position)).First();
            battle.Place = city != -1 ? Cities[city].Name : isSea ? $"the sea near {nearest.Name}" : battle.HasShips ? $"the coast near {nearest.Name}" : $"the land near {nearest.Name}";
            Battle = battle;
            foreach (var unit in battle.Units.SelectMany(x => x).Select(GetUnit))
                CancelRepair(unit);
            AddLog($"{TeamName(attacker)} attacks at {battle.Place}");
        }

        /// <summary>More large ships than this would be in each other's way on the smaller map.</summary>
        private const int MAX_SHIPS_OF_TEAM = 3, MAX_SHIPS = 5;
        private static readonly string[] BOATS = { "Rhib", "AttackBoat", "landing_craft" };

        /// <summary>
        /// The open sea, or the larger one for large fleets. Boats don't count, as they have room everywhere.
        /// </summary>
        private string GetSeaMap(StrategyBattle battle)
        {
            var ships = battle.Units.Select(units => units.Select(GetUnit).Sum(unit =>
            {
                var design = DesignOf(unit);
                return design.IsNaval ? GetReadyVehicles(unit).Where((count, i) => !BOATS.Contains(design.Vehicles[i].Kind)).Sum() : 0;
            })).ToList();
            return ships.Any(x => x > MAX_SHIPS_OF_TEAM) || ships.Sum() > MAX_SHIPS ? "sea_ocean" : "sea_islands";
        }

        /// <summary>
        /// Can both sides have the large ships of this unit on the map of a city?
        /// </summary>
        private bool HasRoomFor(int city, StrategyUnit unit)
        {
            bool Has(string kind) => DesignOf(unit).Vehicles.Where((x, i) => x.Kind == kind && unit.Vehicles[i] > 0).Any();
            string id = Cities[city].Id;
            return (!Has("destroyer") && !Has("convoy_ship") && !Has("cruiser") || DESTROYER_CITIES.Contains(id)) && (!Has("cruiser") || id != TOO_SMALL_FOR_CRUISER)
                && (!Has("aircraft_carrier") && !Has("battleship") || CARRIER_CITIES.Contains(id));
        }

        private static string GetBiomeKey(BoardPoint position)
        {
            return Grid.GetBiome(Grid.TryFindNearest(position, false, 0, 0.03f, out var land) ? land : position).ToString().ToLowerInvariant();
        }

        /// <summary>
        /// The map with a beach that fits to the place of the battle.
        /// </summary>
        public string CoastMapKey => "coast_" + GetBiomeKey(Battle.Position);
        public string FieldMapKey => "field_" + GetBiomeKey(Battle.Position);

        /// <summary>
        /// The two that met, and then the closest ones until the battle is full. Each team can count on half of the room.
        /// </summary>
        private void ChooseUnits(StrategyBattle battle, StrategyUnit blue, StrategyUnit red, Func<StrategyUnit, bool> isAllowed)
        {
            var near = Units.Where(x => x != blue && x != red && CanFight(x) && isAllowed(x)
                // Convoys stay out of it if they can.
                && (!IsConvoy(x) || DesignOf(blue).IsNaval && DesignOf(red).IsNaval) && x.Position.DistanceTo(battle.Position) < BATTLE_RADIUS)
                .OrderBy(x => x.Position.DistanceTo(battle.Position)).ThenBy(x => x.Id).ToList();
            near.Insert(0, blue);
            near.Insert(1, red);
            var wings = Units.Where(x => IsReadyToFly(x) && x.Position.DistanceTo(battle.Position) < AIR_RANGE).OrderByDescending(GetStrength).ThenBy(x => x.Id);
            near.InsertRange(2, wings.GroupBy(x => x.Team).SelectMany(x => x.Take(MAX_BATTLE_WINGS)).ToList());

            var soldiers = new int[2];
            for (int round = 0; round < 2; round++)
            {
                foreach (var unit in near)
                {
                    int count = GetReadySoldiers(unit).Sum();
                    if (battle.Units[unit.Team].Contains(unit.Id)
                        || soldiers[0] + soldiers[1] + count > MAX_BATTLE_SOLDIERS
                        || round == 0 && soldiers[unit.Team] + count > MAX_BATTLE_SOLDIERS / 2)
                        continue;
                    battle.Units[unit.Team].Add(unit.Id);
                    soldiers[unit.Team] += count;
                }
            }
        }

        public int CountBattleSoldiers(int team) => Battle.Units[team].Sum(x => GetReadySoldiers(GetUnit(x)).Sum());

        /// <summary>
        /// Those that have a pilot.
        /// </summary>
        public int CountBattlePlanes(int team)
        {
            return Battle == null ? 0 : Battle.Units[team].Select(GetUnit).Where(x => DesignOf(x).IsAir).Sum(x => Math.Min(x.SoldierCount, x.VehicleCount));
        }

        public void SetMap(string id, string name)
        {
            Battle.MapId = id;
            Battle.MapName = name;
            Changed();
        }

        /// <param name="survivors">What is left of each unit. Those that are missing have not lost anything.</param>
        public void EndBattle(int winner, Dictionary<int, StrategySurvivors> survivors)
        {
            var battle = Battle;
            Battle = null;
            sightTime = -1f;
            foreach (var unit in battle.Units.SelectMany(x => x).Select(GetUnit).ToList())
            {
                if (survivors.TryGetValue(unit.Id, out var left))
                {
                    unit.Soldiers = unit.Soldiers.Select((x, i) => Math.Max(0, Math.Min(x, left.Soldiers[i]))).ToArray();
                    unit.Vehicles = unit.Vehicles.Select((x, i) => Math.Max(0, Math.Min(x, left.Vehicles[i]))).ToArray();
                }
                // A plane that came back can get a new pilot.
                if (!DesignOf(unit).IsAir && unit.SoldierCount == 0 || !IsLand(unit) && unit.VehicleCount == 0)
                    Destroy(unit);
                else if (unit.Team != winner && !DesignOf(unit).IsAir)
                    SendAway(unit);
            }
            AddLog($"{TeamName(winner)} won at {battle.Place}");
        }

        /// <summary>
        /// A soldier, or a vehicle with everyone in it, in a battle that nobody plays.
        /// </summary>
        private class Fighter
        {
            public StrategyUnit Unit;
            public int Group;
            public bool IsVehicle;
            public bool IsAir;

            /// <summary>What it can take, and how likely it is to be hit.</summary>
            public double Health;
            public double Power;

            /// <summary>Those who go down with it.</summary>
            public int Crew;
        }

        /// <summary>
        /// Decide the battle without playing it. The stronger side usually wins, and loses less the stronger it is.
        /// </summary>
        public void AutoResolve(Random random)
        {
            var battle = Battle;
            var survivors = battle.Units.SelectMany(x => x).Select(GetUnit).ToDictionary(x => x.Id, x => new StrategySurvivors
            {
                Soldiers = (int[])x.Soldiers.Clone(),
                Vehicles = (int[])x.Vehicles.Clone(),
            });
            // Those who have no supplies stay behind, and can't be lost.
            var sides = battle.Units.Select(x => x.Select(GetUnit).SelectMany(GetFighters).ToList()).ToArray();
            var luck = new double[2];
            var limits = new double[2];
            for (int team = 0; team < 2; team++)
            {
                luck[team] = (0.8 + random.NextDouble() * 0.45) * (team == battle.Attacker ? 1.0 : 1.1);
                // The losers run away before all of them are dead.
                limits[team] = sides[team].Sum(x => x.Power) * (0.05 + random.NextDouble() * 0.15);
            }
            // Enough to kill the weakest of them, but not so little that it takes forever.
            var all = sides.SelectMany(x => x).ToList();
            double hit = all.Count == 0 ? 1.0 : Math.Max(all.Min(x => x.Health), all.Sum(x => x.Health) / 2000.0);

            // Planes can't win on their own.
            bool IsBeaten(int team) => sides[team].All(x => x.IsAir) || sides[team].Sum(x => x.Power) <= limits[team];
            while (!IsBeaten(0) && !IsBeaten(1))
            {
                double blue = sides[0].Sum(x => x.Power) * luck[0];
                double red = sides[1].Sum(x => x.Power) * luck[1];
                var side = sides[random.NextDouble() * (blue + red) < blue ? 1 : 0];
                double place = random.NextDouble() * side.Sum(x => x.Health);
                var target = side.FirstOrDefault(x => (place -= x.Health) < 0.0) ?? side[side.Count - 1];
                if (random.NextDouble() * target.Health >= hit)
                    continue;
                side.Remove(target);
                var left = survivors[target.Unit.Id];
                (target.IsVehicle ? left.Vehicles : left.Soldiers)[target.Group]--;
                for (int i = 0; i < target.Crew && left.Soldiers.Sum() > 0; i++)
                    left.Soldiers[Array.FindIndex(left.Soldiers, x => x > 0)]--;
            }

            int winner = IsBeaten(battle.Attacker) ? 1 - battle.Attacker : battle.Attacker;
            var losses = battle.Units.Select(x => x.Select(GetUnit).Aggregate(new int[2], (sum, unit) => new[]
            {
                sum[0] + unit.SoldierCount - survivors[unit.Id].Soldiers.Sum(),
                sum[1] + unit.VehicleCount - survivors[unit.Id].Vehicles.Sum(),
            })).ToArray();
            EndBattle(winner, survivors);
            // Nobody has seen what happened.
            for (int team = 0; team < 2; team++)
                AddLog($"{TeamName(team)} lost {losses[team][0]} soldiers and {losses[team][1]} vehicles");
        }

        private IEnumerable<Fighter> GetFighters(StrategyUnit unit)
        {
            var design = DesignOf(unit);
            var soldiers = GetReadySoldiers(unit);
            var vehicles = GetReadyVehicles(unit);
            // Everyone is on board, unless the ships had to stay behind.
            bool isAboard = (design.IsNaval || design.IsAir) && vehicles.Sum() > 0;
            int crew = soldiers.Sum(), places = vehicles.Sum();
            for (int i = 0; i < vehicles.Length; i++)
            {
                var kind = Arsenal.FindVehicle(design.Vehicles[i].Kind);
                for (int j = 0; j < vehicles[i]; j++)
                {
                    double price = Math.Max(1, design.Vehicles[i].Price);
                    int share = isAboard ? (crew + places - 1) / places : 0;
                    crew -= share;
                    places--;
                    yield return new Fighter
                    {
                        Unit = unit, Group = i, IsVehicle = true, IsAir = design.IsAir, Crew = share, Health = price,
                        // These are worth a lot, but have few weapons.
                        Power = kind != null && (kind.IsConvoy || kind.PlaneRoom > 0) ? price / 4.0 : price,
                    };
                }
            }
            if (isAboard)
                yield break;
            for (int i = 0; i < soldiers.Length; i++)
            {
                double price = Math.Max(1, design.Soldiers[i].Price);
                for (int j = 0; j < soldiers[i]; j++)
                    yield return new Fighter { Unit = unit, Group = i, IsAir = design.IsAir, Health = price, Power = price };
            }
        }

        private void Destroy(StrategyUnit unit)
        {
            Remove(unit);
            AddLog($"{TeamName(unit.Team)} lost {NameOf(unit)}");
        }

        private void Remove(StrategyUnit unit)
        {
            foreach (var cargo in CargoOf(unit).ToList())
                Units.Remove(cargo);
            // They find another place to land.
            foreach (var wing in WingsOf(unit).ToList())
                wing.Carrier = -1;
            foreach (var other in Units.Where(x => x.Boarding == unit.Id))
                ClearOrders(other);
            Units.Remove(unit);
        }

        /// <summary>
        /// Those who lost go to the closest city that is still safe.
        /// </summary>
        private void SendAway(StrategyUnit unit)
        {
            bool isGuard = unit.IsGuard;
            ClearOrders(unit);
            // It goes back to its work after that.
            unit.IsGuard = isGuard;
            unit.Retreat = RETREAT_TIME;
            bool isNaval = DesignOf(unit).IsNaval;
            foreach (var city in Cities.Where(x => x.Owner == unit.Team && (!isNaval || x.IsCoastal) && x.Position.DistanceTo(unit.Position) > CITY_BATTLE_RADIUS)
                .OrderBy(x => x.Position.DistanceTo(unit.Position)))
            {
                var path = FindWay(unit, unit.Position, isNaval ? city.Harbor : city.Position);
                if (path == null)
                    continue;
                unit.Path = path;
                return;
            }
        }

        /// <summary>
        /// Choose any map that was made for ships or for land. Used while there is none for the place.
        /// </summary>
        public void ChooseMap(IEnumerable<ConquestMapInfo> maps, Random random)
        {
            var pool = maps.ToList();
            if (pool.Count == 0)
                throw new InvalidOperationException("There are no maps for this battle.");
            // Large battles don't fit on the smallest maps. Many maps don't say how large they are.
            int soldiers = CountBattleSoldiers(0) + CountBattleSoldiers(1);
            var fitting = pool.Where(x => x.Soldiers == 0 || x.Soldiers * 3 >= soldiers).ToList();
            if (fitting.Count == 0)
                fitting = pool;
            var fresh = fitting.Where(x => !RecentMaps.Contains(x.Id)).ToList();
            if (fresh.Count == 0)
                fresh = fitting;
            var map = fresh[random.Next(fresh.Count)];
            RecentMaps.Add(map.Id);
            if (RecentMaps.Count > 3)
                RecentMaps.RemoveAt(0);
            SetMap(map.Id, map.Name);
        }

        #endregion
    }
}

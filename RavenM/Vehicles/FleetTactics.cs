using System;
using System.Collections.Generic;
using System.Linq;

namespace RavenM.Vehicles
{
    public enum ShipKind
    {
        /// <summary>Anything small, such as a landing craft or an attack boat</summary>
        Boat,
        Warship,
        Carrier,
        /// <summary>Brings supplies and has only light guns</summary>
        Convoy,
    }

    /// <summary>
    /// What the captains know about a ship, and what they decided if it is led by a bot.
    /// </summary>
    public class Ship
    {
        public ShipKind Kind;
        public int Team;
        public bool IsUnarmed;
        /// <summary>How much a warship is worth in a fight, compared to a destroyer</summary>
        public float Strength = 1f;
        /// <summary>Stronger ships have guns that hit from farther away.</summary>
        public float GunRange => FleetTactics.WARSHIP_RANGE + Math.Min(170f, 75f * (Strength - 1f));
        /// <summary>The angles between its bow and an enemy, in degrees to both sides, where all main guns can shoot</summary>
        public float ArcFrom, ArcTo = 180f;
        public float HalfLength, HalfWidth, Draft;
        /// <summary>In meters per second</summary>
        public float TopSpeed;
        /// <summary>In radians per second</summary>
        public float TurnRate = 0.3f;
        /// <summary>How fast it takes on a new speed, and how fast it stops to slide to the side. Per second.</summary>
        public float Drag = 0.35f, SideDrag = 1.5f;
        /// <summary>It only brings soldiers to the coast, so the captains don't fight with it</summary>
        public bool IsTransport;

        public float X, Z, SpeedX, SpeedZ;
        /// <summary>In radians, 0 is to +Z and it grows to +X</summary>
        public float Heading;
        /// <summary>From 0 to 1</summary>
        public float Health = 1f;

        /// <summary>Does a captain of this game steer it?</summary>
        public bool IsLed;
        /// <summary>Where the game itself would steer a ship that is idle: to the right and ahead, from -1 to 1</summary>
        public float GameTurn, GameThrottle;
        /// <summary>It is on its way to a jetty, so it has to stay away from everything solid. Others with soldiers may go to the beach.</summary>
        public bool KeepsOff;
        /// <summary>A bot steers it for the game, so it can be told to avoid something</summary>
        public bool HasGameInput;

        // Decisions
        public Ship Target;
        /// <summary>There is nothing to do at sea. The ship can do what the game tells it.</summary>
        public bool IsIdle = true;
        /// <summary>To the right and ahead, from -1 to 1</summary>
        public float Turn, Throttle;

        /// <summary>It stays behind the large ships of its team until it is safer</summary>
        public bool IsWaiting;
        /// <summary>It is idle, but has to take Turn and Throttle now to not run into something</summary>
        public bool IsWarned;

        internal bool IsShelling;
        /// <summary>Where it will be in the next seconds</summary>
        internal readonly float[] PlanX = new float[FleetTactics.STEPS], PlanZ = new float[FleetTactics.STEPS], PlanHeading = new float[FleetTactics.STEPS];
        internal float PlanTime = -100f;
        internal float GoalX, GoalZ, WantedX, WantedZ, WantedSpeed;
        internal bool HasGoal, StaysAtGoal;
        internal int Side = 1;
        internal float NextPath, NextPlace, NextTarget, StuckSince = -1f, BackUntil, Phase;
        internal bool HasPlace;
        /// <summary>The ship that this one protects</summary>
        internal Ship Ward;
        internal float PlaceX, PlaceZ, CourseX, CourseZ, HomeX, HomeZ;
        internal readonly List<float> Path = new List<float>();

        public float DistanceTo(Ship other) => FleetTactics.Distance(X, Z, other.X, other.Z);
    }

    /// <summary>
    /// How bots fight with ships. Warships keep a distance that suits their guns and show their side to the enemy, so that all guns can
    /// shoot. The strongest ship of a team chooses what to attack, and weaker ones help it, chase boats, or protect others. Carriers and convoy ships stay far away from enemy warships, and some of several warships stay with them. Nobody sails into land or others.
    /// </summary>
    public partial class FleetTactics
    {
        /// <summary>Where the guns of a warship hit well</summary>
        public const float WARSHIP_RANGE = 450f;
        private const float WEAK_RANGE = 700f, HUNT_RANGE = 280f, BOAT_RANGE = 130f, BOAT_BIG_RANGE = 220f, BOAT_SIGHT = 900f, SUPPLY_DANGER = 500f;
        private const float MAX_SAFETY = 800f;
        private const float DEGREES = (float)Math.PI / 180f;

        /// <summary>A place on land that a team fights for</summary>
        public struct Coast
        {
            public float X, Z;
            public int Owner;
        }

        public readonly List<Ship> Ships = new List<Ship>();
        /// <summary>Empty ships and wrecks. Nobody fights them, but nobody should run into them either.</summary>
        public readonly List<Ship> Obstacles = new List<Ship>();
        public readonly List<Coast> Coasts = new List<Coast>();

        private readonly SeaChart chart;
        private readonly Random random;
        /// <summary>How far carriers and convoy ships stay away from enemy warships. Less on a small map.</summary>
        private readonly float safety;
        private float time, lastWave;

        public FleetTactics(SeaChart chart, int seed = 0)
        {
            this.chart = chart;
            random = new Random(seed);
            safety = Math.Min(MAX_SAFETY, Math.Max(chart.Width, chart.Length) * chart.Cell * 0.55f);
        }

        public static float Distance(float x, float z, float toX, float toZ) => (float)Math.Sqrt((toX - x) * (toX - x) + (toZ - z) * (toZ - z));

        public void Add(Ship ship)
        {
            ship.Phase = (float)random.NextDouble() * 6.28f;
            ship.Side = random.Next(2) * 2 - 1;
            ship.HomeX = ship.X;
            ship.HomeZ = ship.Z;
            Ships.Add(ship);
        }

        /// <summary>
        /// Call this a few times per second for each part of the ships, one part after the other, so that no frame has to wait for all of them.
        /// </summary>
        public void Update(float now, int part = 0, int parts = 1)
        {
            time = now;
            if (part == 0)
            {
                float step = Math.Max(0f, Math.Min(1f, now - lastWave));
                lastWave = now;
                ChooseEscorts();
                UpdateWaves(step);
            }
            for (int i = part; i < Ships.Count; i += parts)
            {
                var ship = Ships[i];
                ship.IsWarned = ship.IsShelling = false;
                if (!ship.IsLed)
                {
                    ship.IsIdle = true;
                    ship.IsWaiting = false;
                    Warn(ship);
                    continue;
                }
                ship.HasGoal = ship.StaysAtGoal = false;
                ship.WantedX = ship.WantedZ = ship.WantedSpeed = 0f;
                ChooseTarget(ship);
                ship.IsWaiting = MustWait(ship);
                if (ship.Kind == ShipKind.Boat && !ship.IsWaiting)
                    ship.HasPlace = false;
                if (ship.IsWaiting)
                    Wait(ship);
                else if (ship.IsTransport)
                    ship.IsIdle = true;
                else if (ship.Kind == ShipKind.Carrier)
                    KeepAway(ship);
                else if (ship.Kind == ShipKind.Convoy)
                    LeadConvoy(ship);
                else
                    LeadWarship(ship);
                if (ship.HasGoal)
                    Travel(ship);
                if (ship.IsIdle)
                    Warn(ship);
                else
                    Steer(ship);
            }
        }

        private SeaChart.Layer LayerOf(Ship ship) => chart.LayerFor(ship.Draft + 0.7f, ship.Kind != ShipKind.Boat);

        /// <summary>The least distance from the middle of the ship to land</summary>
        private static float SpaceOf(Ship ship) => ship.HalfWidth + (ship.Kind == ShipKind.Boat ? 3f : 10f);

        private static float ComfortOf(Ship ship) => ship.HalfLength + 20f;

        private IEnumerable<Ship> EnemiesOf(Ship ship) => Ships.Where(x => x.Team == 1 - ship.Team);

        #region Plans

        private void ChooseEscorts()
        {
            for (int team = 0; team < 2; team++)
            {
                var own = Ships.Where(x => x.Team == team).ToList();
                // One for the carriers and one for the convoy, whose ships stay close to each other
                var wards = new[] { ShipKind.Carrier, ShipKind.Convoy }.Select(kind => own.FirstOrDefault(x => x.Kind == kind)).Where(x => x != null).ToList();
                // Someone has to attack.
                int count = own.Count(x => x.Kind == ShipKind.Warship), escorts = count > 1 ? Math.Max(1, count / 2) : 0;
                wards = wards.Take(escorts).ToList();
                var free = own.Where(x => x.Kind == ShipKind.Warship && x.IsLed).ToList();
                foreach (var ship in own)
                {
                    if (!free.Contains(ship) || !wards.Remove(ship.Ward))
                        ship.Ward = null;
                }
                free.RemoveAll(x => x.Ward != null);
                foreach (var ward in wards)
                {
                    // The strongest ones are needed to attack.
                    var escort = free.OrderBy(x => x.DistanceTo(ward) + 400f * (x.Strength - 1f)).FirstOrDefault();
                    if (escort == null)
                        break;
                    escort.Ward = ward;
                    free.Remove(escort);
                }
            }
        }

        private void ChooseTarget(Ship ship)
        {
            if (ship.Target != null && !Ships.Contains(ship.Target))
                ship.Target = null;
            if (time < ship.NextTarget && ship.Target != null)
                return;
            ship.NextTarget = time + 3f;
            Ship best = null;
            float most = 0f;
            var supplies = ship.Kind == ShipKind.Warship ? Ships.Where(x => x.Kind == ShipKind.Convoy && x.Team == ship.Team).ToList() : null;
            var leader = ship.Kind != ShipKind.Warship ? null : Ships.Where(x => x.Team == ship.Team && x.Kind == ShipKind.Warship && x.Strength > 1.5f).OrderByDescending(x => x.Strength).FirstOrDefault();
            foreach (var enemy in EnemiesOf(ship))
            {
                float value = ship.Kind == ShipKind.Boat || ship.Kind == ShipKind.Convoy
                    // Small boats can't do much against a big ship.
                    ? enemy.Kind == ShipKind.Boat ? enemy.IsUnarmed ? 1.5f : 1.2f : enemy.Kind == ShipKind.Carrier ? 0.5f : enemy.Kind == ShipKind.Convoy ? 1.1f : 0.25f
                    : enemy.Kind == ShipKind.Warship ? 1.2f : enemy.Kind == ShipKind.Carrier || enemy.Kind == ShipKind.Convoy ? 1.3f : 0.6f;
                // The strong ones do the most damage.
                if (ship.Kind == ShipKind.Warship && enemy.Kind == ShipKind.Warship)
                    value *= 0.8f + 0.2f * enemy.Strength;
                // Destroyers and escorts chase the boats, the large guns are for ships.
                if (ship.Kind == ShipKind.Warship && enemy.Kind == ShipKind.Boat)
                    value /= ship.Strength;
                // All of them together against one. The strongest ship chooses, and the others help it.
                if (leader != null && leader != ship && leader.Target == enemy && ship.Ward == null)
                    value *= 1.35f;
                // An escort cares for what is close to the ship it protects.
                float distance = ship.Ward != null ? ship.Ward.DistanceTo(enemy) * 0.7f + ship.DistanceTo(enemy) * 0.3f : ship.DistanceTo(enemy);
                if (supplies != null && supplies.Any(x => x.DistanceTo(enemy) < SUPPLY_DANGER))
                    value *= 1.5f;
                value *= 1.4f - 0.4f * enemy.Health;
                value /= distance + 200f;
                if (enemy == ship.Target)
                    value *= 1.3f;
                if (value <= most)
                    continue;
                most = value;
                best = enemy;
            }
            ship.Target = best;
        }

        /// <summary>
        /// Two convoys fight each other if nobody else is there to do it, or the battle would never end.
        /// </summary>
        private void LeadConvoy(Ship ship)
        {
            if (ship.Target != null && ship.Target.Kind == ShipKind.Convoy && !Ships.Any(x => x.Kind == ShipKind.Warship || x.Kind == ShipKind.Carrier))
            {
                ship.IsIdle = false;
                Fight(ship, ship.Target);
                return;
            }
            KeepAway(ship);
        }

        /// <summary>
        /// Goes where enemy warships are far away.
        /// </summary>
        private void KeepAway(Ship ship)
        {
            ship.IsIdle = false;
            var threats = EnemiesOf(ship).Where(x => x.Kind == ShipKind.Warship).ToList();
            var friends = Ships.Where(x => x != ship && x.Team == ship.Team && (x.Kind == ShipKind.Carrier || x.Kind == ShipKind.Convoy)).ToList();
            if (threats.Count == 0 && !Ships.Any(x => x.Team == ship.Team && x.Kind == ShipKind.Warship) && Coasts.Any(x => x.Owner != ship.Team))
            {
                // Nobody else is there to take the points, and nothing keeps it from doing so.
                Bombard(ship);
                ship.IsIdle = false;
                return;
            }
            // It may have just been on its way to a point, and that lasts longer.
            ship.NextPlace = Math.Min(ship.NextPlace, time + 12f);
            float closest = threats.Count == 0 ? float.MaxValue : threats.Min(ship.DistanceTo);
            if (threats.Count > 0 && closest < safety && time >= ship.NextPlace)
            {
                ship.NextPlace = time + 12f;
                float Safety(float x, float z)
                {
                    float danger = Math.Min(safety * 1.2f, threats.Min(t => Distance(x, z, t.X, t.Z)));
                    // Rather not past the enemy
                    float way = Distance(ship.X, ship.Z, x, z), pass = threats.Min(t => ToSegment(t.X, t.Z, ship.X, ship.Z, x, z));
                    // It has the planes of its team, so it doesn't go far from where it started.
                    float crowd = friends.Sum(f => Math.Max(0f, 2f * (f.HalfLength + ship.HalfLength) - Distance(x, z, f.HasPlace ? f.PlaceX : f.X, f.HasPlace ? f.PlaceZ : f.Z)));
                    return -danger + crowd + way * 0.2f + Distance(ship.HomeX, ship.HomeZ, x, z) * 0.4f + Math.Max(0f, Math.Min(closest, 400f) - pass) * 2f;
                }
                if (chart.TryFindPlace(LayerOf(ship), ship.X, ship.Z, 900f, ComfortOf(ship), Safety, out float x, out float z)
                    && (!ship.HasPlace || Safety(x, z) < Safety(ship.PlaceX, ship.PlaceZ) - 60f))
                {
                    ship.HasPlace = true;
                    ship.PlaceX = x;
                    ship.PlaceZ = z;
                }
            }
            if (ship.HasPlace)
                SetGoal(ship, ship.PlaceX, ship.PlaceZ, true);
        }

        private void LeadWarship(Ship ship)
        {
            bool isBoat = ship.Kind == ShipKind.Boat;
            var target = ship.Target;
            if (isBoat && (target == null || ship.DistanceTo(target) > BOAT_SIGHT))
            {
                ship.IsIdle = true;
                return;
            }

            var ward = ship.Ward;
            if (ward != null)
            {
                if (target == null || ward.DistanceTo(target) > ship.GunRange + 350f)
                {
                    // Between that ship and the enemy, or in front of it
                    float dx = target == null ? (float)Math.Sin(ward.Heading) : target.X - ward.X, dz = target == null ? (float)Math.Cos(ward.Heading) : target.Z - ward.Z;
                    float length = Math.Max(1f, (float)Math.Sqrt(dx * dx + dz * dz));
                    ship.IsIdle = false;
                    SetGoal(ship, ward.X + dx / length * 230f, ward.Z + dz / length * 230f, true);
                    return;
                }
            }

            if (target != null)
            {
                ship.IsIdle = false;
                Fight(ship, target);
                return;
            }
            if (isBoat)
                return;
            Bombard(ship);
        }

        private void Fight(Ship ship, Ship target)
        {
            bool isBoat = ship.Kind == ShipKind.Boat;
            float range = isBoat || ship.Kind == ShipKind.Convoy ? target.Kind == ShipKind.Boat ? BOAT_RANGE : BOAT_BIG_RANGE
                // The guns of stronger ships are too slow for something small that is close.
                : target.Kind == ShipKind.Boat ? HUNT_RANGE * Math.Min(1.6f, 0.75f + 0.25f * ship.Strength) : ship.Health < 0.3f ? WEAK_RANGE : ship.GunRange;
            float distance = ship.DistanceTo(target);
            // Land in between: get around it first.
            if (distance > range * 1.6f || !chart.IsFree(chart.LayerFor(0.5f, false), ship.X, ship.Z, target.X, target.Z, 0.1f))
            {
                SetGoal(ship, target.X, target.Z, false);
                return;
            }

            float bearing = (float)Math.Atan2(target.X - ship.X, target.Z - ship.Z);
            // Straight ahead is fast, but only the front gun can shoot then. To the side all of them can.
            float off = Clamp01((distance - range * 0.7f) / (range * 0.6f));
            float angle = 125f - 85f * off + 10f * (float)Math.Sin(time * 0.2f + ship.Phase);
            if (!isBoat && distance < range * 1.35f)
            {
                // A few degrees more than the guns need, as the way is never that exact.
                float margin = Math.Min(8f, (ship.ArcTo - ship.ArcFrom) / 2f);
                angle = Math.Max(ship.ArcFrom + margin, Math.Min(ship.ArcTo - margin, angle));
            }
            angle *= DEGREES;
            // The side that needs less turning, as long as there is room.
            float right = Math.Abs(Difference(ship.Heading, bearing + angle)), left = Math.Abs(Difference(ship.Heading, bearing - angle));
            if (ship.Side > 0 ? left < right - 0.6f : right < left - 0.6f)
                ship.Side = -ship.Side;
            float ahead = ship.HalfLength + Math.Max(8f, ship.TopSpeed) * 14f;
            if (RoomTo(ship, bearing + ship.Side * angle, ahead) < ahead * 0.6f && RoomTo(ship, bearing - ship.Side * angle, ahead) > ahead * 0.9f)
                ship.Side = -ship.Side;
            float course = bearing + ship.Side * angle;
            ship.WantedX = (float)Math.Sin(course);
            ship.WantedZ = (float)Math.Cos(course);
            ship.WantedSpeed = 1f;
        }

        private float RoomTo(Ship ship, float course, float limit)
        {
            return chart.FreeWay(LayerOf(ship), ship.X, ship.Z, (float)Math.Sin(course), (float)Math.Cos(course), SpaceOf(ship), limit);
        }

        /// <summary>
        /// Without enemies at sea, warships support the soldiers at the coast.
        /// </summary>
        private void Bombard(Ship ship)
        {
            if (time >= ship.NextPlace)
            {
                ship.NextPlace = time + 60f;
                ship.HasPlace = false;
                var coasts = Coasts.Where(x => x.Owner != ship.Team)
                    .OrderBy(x => Distance(ship.X, ship.Z, x.X, x.Z) + (x.Owner < 0 ? 200f : 0f)
                        // Nobody gets a point while the ships of both are there.
                        + (EnemiesOf(ship).Any(e => Distance(e.X, e.Z, x.X, x.Z) < 450f) ? 800f : 0f) + (float)random.NextDouble() * 250f);
                foreach (var coast in coasts.Take(4))
                {
                    if (!chart.TryFindPlace(LayerOf(ship), coast.X, coast.Z, 450f, ComfortOf(ship) * 0.7f,
                        (x, z) => Math.Abs(Distance(x, z, coast.X, coast.Z) - 280f) + Distance(x, z, ship.X, ship.Z) * 0.3f, out float placeX, out float placeZ)
                        || !chart.TryFindPath(LayerOf(ship), ship.X, ship.Z, placeX, placeZ, SpaceOf(ship), ComfortOf(ship), ship.Path))
                        continue;
                    ship.HasPlace = true;
                    ship.PlaceX = placeX;
                    ship.PlaceZ = placeZ;
                    ship.CourseX = coast.X;
                    ship.CourseZ = coast.Z;
                    break;
                }
            }
            ship.IsIdle = !ship.HasPlace;
            if (!ship.HasPlace)
                return;
            SetGoal(ship, ship.PlaceX, ship.PlaceZ, true);
            if (Distance(ship.X, ship.Z, ship.PlaceX, ship.PlaceZ) > 50f)
                return;
            // All guns to the coast
            ship.IsShelling = true;
            ship.HasGoal = false;
            float bearing = (float)Math.Atan2(ship.CourseX - ship.X, ship.CourseZ - ship.Z), side = Difference(bearing, ship.Heading) > 0f ? 80f : -80f;
            ship.WantedX = (float)Math.Sin(bearing + side * DEGREES);
            ship.WantedZ = (float)Math.Cos(bearing + side * DEGREES);
            ship.WantedSpeed = 0f;
        }

        private void SetGoal(Ship ship, float x, float z, bool stays)
        {
            if (!ship.HasGoal && Distance(x, z, ship.GoalX, ship.GoalZ) > 120f)
                ship.NextPath = Math.Min(ship.NextPath, time + 0.5f);
            ship.HasGoal = true;
            ship.StaysAtGoal = stays;
            ship.GoalX = x;
            ship.GoalZ = z;
        }

        #endregion

        #region Steering

        /// <summary>
        /// Follows the way to the goal.
        /// </summary>
        private void Travel(Ship ship)
        {
            var layer = LayerOf(ship);
            float space = SpaceOf(ship), distance = Distance(ship.X, ship.Z, ship.GoalX, ship.GoalZ);
            float toX = ship.GoalX, toZ = ship.GoalZ;
            if (ship.StaysAtGoal && distance < ship.HalfLength * 0.7f + 15f)
                return;
            if (!chart.IsFree(layer, ship.X, ship.Z, toX, toZ, space + 5f))
            {
                if (time >= ship.NextPath)
                {
                    // Not all of them at the same time
                    ship.NextPath = time + 5f + (float)random.NextDouble() * 2f;
                    chart.TryFindPath(layer, ship.X, ship.Z, toX, toZ, space, ComfortOf(ship), ship.Path);
                }
                while (ship.Path.Count > 2 && (Distance(ship.X, ship.Z, ship.Path[0], ship.Path[1]) < ship.HalfLength * 0.5f + 20f
                    || chart.IsFree(layer, ship.X, ship.Z, ship.Path[2], ship.Path[3], Math.Max(space, ComfortOf(ship) * 0.6f))))
                    ship.Path.RemoveRange(0, 2);
                if (ship.Path.Count >= 2)
                {
                    toX = ship.Path[0];
                    toZ = ship.Path[1];
                    // The end of the path, if the goal is on land
                    if (ship.Path.Count == 2 && Distance(ship.X, ship.Z, toX, toZ) < ship.HalfLength * 0.7f + 15f)
                        return;
                }
            }
            else
            {
                ship.Path.Clear();
            }
            float dx = toX - ship.X, dz = toZ - ship.Z, length = Math.Max(0.1f, (float)Math.Sqrt(dx * dx + dz * dz));
            ship.WantedX = dx / length;
            ship.WantedZ = dz / length;
            ship.WantedSpeed = ship.StaysAtGoal ? Math.Max(0.25f, Math.Min(1f, distance / (ship.HalfLength + 60f))) : 1f;
        }

        #endregion

        /// <summary>From one angle to another, in radians between -pi and pi</summary>
        public static float Difference(float from, float to)
        {
            double turn = (to - from) % (2.0 * Math.PI);
            return (float)(turn > Math.PI ? turn - 2.0 * Math.PI : turn < -Math.PI ? turn + 2.0 * Math.PI : turn);
        }

        private static float Clamp01(float value) => Math.Max(0f, Math.Min(1f, value));

        private static float ToSegment(float x, float z, float fromX, float fromZ, float toX, float toZ)
        {
            float dx = toX - fromX, dz = toZ - fromZ, square = dx * dx + dz * dz;
            float t = square < 1f ? 0f : Clamp01(((x - fromX) * dx + (z - fromZ) * dz) / square);
            return Distance(x, z, fromX + dx * t, fromZ + dz * t);
        }
    }
}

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
        public float HalfLength, HalfWidth, Draft;
        /// <summary>In meters per second</summary>
        public float TopSpeed;

        public float X, Z, SpeedX, SpeedZ;
        /// <summary>In radians, 0 is to +Z and it grows to +X</summary>
        public float Heading;
        /// <summary>From 0 to 1</summary>
        public float Health = 1f;

        /// <summary>Does a captain of this game steer it?</summary>
        public bool IsLed;

        // Decisions
        public Ship Target;
        /// <summary>There is nothing to do at sea. The ship can do what the game tells it.</summary>
        public bool IsIdle = true;
        /// <summary>To the right and ahead, from -1 to 1</summary>
        public float Turn, Throttle;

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
    /// shoot. Carriers and convoy ships stay far away from enemy warships, and some of several warships stay with them. Nobody sails into land or others.
    /// </summary>
    public class FleetTactics
    {
        /// <summary>Where the guns of a warship hit well</summary>
        public const float WARSHIP_RANGE = 450f;
        private const float WEAK_RANGE = 700f, HUNT_RANGE = 280f, BOAT_RANGE = 130f, BOAT_BIG_RANGE = 220f, BOAT_SIGHT = 900f, SUPPLY_DANGER = 500f;
        private const float MAX_SAFETY = 800f;
        private const int COURSES = 32;
        private const float DEGREES = (float)Math.PI / 180f;

        /// <summary>A place on land that a team fights for</summary>
        public struct Coast
        {
            public float X, Z;
            public int Owner;
        }

        public readonly List<Ship> Ships = new List<Ship>();
        public readonly List<Coast> Coasts = new List<Coast>();

        private readonly SeaChart chart;
        private readonly Random random;
        /// <summary>How far carriers and convoy ships stay away from enemy warships. Less on a small map.</summary>
        private readonly float safety;
        private float time;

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
        /// Call this a few times per second.
        /// </summary>
        public void Update(float now)
        {
            time = now;
            ChooseEscorts();
            foreach (var ship in Ships)
            {
                if (!ship.IsLed)
                {
                    ship.IsIdle = true;
                    continue;
                }
                ship.HasGoal = ship.StaysAtGoal = false;
                ship.WantedX = ship.WantedZ = ship.WantedSpeed = 0f;
                ChooseTarget(ship);
                if (ship.Kind == ShipKind.Carrier)
                    KeepAway(ship);
                else if (ship.Kind == ShipKind.Convoy)
                    LeadConvoy(ship);
                else
                    LeadWarship(ship);
                if (ship.HasGoal)
                    Travel(ship);
                if (!ship.IsIdle)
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
                    var escort = free.OrderBy(x => x.DistanceTo(ward)).FirstOrDefault();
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
            foreach (var enemy in EnemiesOf(ship))
            {
                float value = ship.Kind == ShipKind.Boat || ship.Kind == ShipKind.Convoy
                    // Small boats can't do much against a big ship.
                    ? enemy.Kind == ShipKind.Boat ? enemy.IsUnarmed ? 1.5f : 1.2f : enemy.Kind == ShipKind.Carrier ? 0.5f : enemy.Kind == ShipKind.Convoy ? 1.1f : 0.25f
                    : enemy.Kind == ShipKind.Warship ? 1.2f : enemy.Kind == ShipKind.Carrier || enemy.Kind == ShipKind.Convoy ? 1.3f : 0.6f;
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
                if (target == null || ward.DistanceTo(target) > WARSHIP_RANGE + 350f)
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
                : target.Kind == ShipKind.Boat ? HUNT_RANGE : ship.Health < 0.3f ? WEAK_RANGE : WARSHIP_RANGE;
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
            float angle = (125f - 85f * off + 10f * (float)Math.Sin(time * 0.2f + ship.Phase)) * DEGREES;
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
                    .OrderBy(x => Distance(ship.X, ship.Z, x.X, x.Z) + (x.Owner < 0 ? 200f : 0f) + (float)random.NextDouble() * 250f);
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

        /// <summary>
        /// Takes the course closest to the wanted one that doesn't lead into land or another ship.
        /// </summary>
        private void Steer(Ship ship)
        {
            float forwardX = (float)Math.Sin(ship.Heading), forwardZ = (float)Math.Cos(ship.Heading);
            float speed = ship.SpeedX * forwardX + ship.SpeedZ * forwardZ;
            bool wantsTurn = ship.WantedX != 0f || ship.WantedZ != 0f;
            if (!wantsTurn)
            {
                ship.WantedX = forwardX;
                ship.WantedZ = forwardZ;
            }

            var layer = LayerOf(ship);
            float space = SpaceOf(ship);
            // It stands too close to land already, for example at a pier.
            float here = chart.SpaceAt(layer, ship.X, ship.Z);
            bool isClose = here < ship.HalfLength * 0.8f;
            space = Math.Min(space, Math.Max(ship.HalfWidth * 0.5f, here * 0.9f));
            float ahead = ship.HalfLength + Math.Max(8f, ship.TopSpeed) * 8f;
            float pace = Math.Max(ship.TopSpeed * ship.WantedSpeed, 1f);
            float best = float.MinValue, courseX = forwardX, courseZ = forwardZ, room = ahead, risk = 0f;
            for (int i = -1; i < COURSES; i++)
            {
                float angle = i * 2f * (float)Math.PI / COURSES, x = i < 0 ? ship.WantedX : (float)Math.Sin(angle), z = i < 0 ? ship.WantedZ : (float)Math.Cos(angle);
                float way = chart.FreeWay(layer, ship.X, ship.Z, x, z, space, ahead);
                float crash = ship.WantedSpeed > 0f ? RiskOf(ship, x, z, pace) : 0f;
                // Both ends of a long ship swing out when it turns.
                float wide = chart.FreeWay(layer, ship.X, ship.Z, x, z, Math.Max(space, Math.Min(ship.HalfLength * 0.8f + 5f, here * 0.9f)), ahead);
                float score = x * ship.WantedX + z * ship.WantedZ + 0.15f * (x * forwardX + z * forwardZ);
                score -= 2f * (1f - way / ahead) + (1f - wide / ahead) + (way < ship.HalfLength + 10f ? 2f : 0f) + 5f * crash;
                if (isClose)
                    score += Math.Max(-1f, Math.Min(1f, (chart.SpaceAt(layer, ship.X + x * 30f, ship.Z + z * 30f) - here) / 30f));
                if (score <= best)
                    continue;
                best = score;
                courseX = x;
                courseZ = z;
                room = way;
                risk = crash;
            }

            float error = Difference(ship.Heading, (float)Math.Atan2(courseX, courseZ));
            ship.Turn = Math.Max(-1f, Math.Min(1f, error / (18f * DEGREES)));
            float throttle = ship.WantedSpeed;
            // Slower in narrow places, and when it still looks somewhere else
            float free = chart.FreeWay(layer, ship.X, ship.Z, forwardX, forwardZ, space, ahead);
            throttle *= Math.Min(1f, Math.Max(0.15f, (free - ship.HalfLength) / (ahead - ship.HalfLength) * 1.5f));
            if (Math.Abs(error) > 60f * DEGREES)
                throttle *= 0.5f;
            if (risk > 0.5f)
                throttle *= 0.4f;
            float limit = throttle * ship.TopSpeed;
            ship.Throttle = ship.WantedSpeed <= 0f ? Math.Max(-1f, Math.Min(1f, -speed * 0.5f)) : speed > limit + 1f ? -0.6f : throttle;
            float behind = chart.FreeWay(layer, ship.X, ship.Z, -forwardX, -forwardZ, space, ship.HalfLength + 30f);
            if (free < ship.HalfLength + 10f && Math.Abs(error) > 20f * DEGREES && speed < 2f)
                ship.Throttle = behind > ship.HalfLength + 10f ? -0.6f : 0f;
            if (ship.WantedSpeed <= 0f && !wantsTurn)
                ship.Turn = 0f;

            // Nothing moves, whatever the chart says.
            bool isStill = ship.WantedSpeed > 0f && Math.Abs(speed) < 0.6f;
            if (!isStill)
                ship.StuckSince = -1f;
            else if (ship.StuckSince < 0f)
                ship.StuckSince = time;
            else if (time - ship.StuckSince > 8f)
            {
                ship.BackUntil = time + 7f;
                ship.StuckSince = -1f;
                ship.Side = -ship.Side;
            }
            if (time < ship.BackUntil)
            {
                ship.Throttle = behind > ship.HalfLength + 10f ? -1f : 0.5f;
                ship.Turn = ship.Side * 0.5f;
            }
        }

        /// <summary>
        /// How likely this course leads into another ship, from 0 to 1. Everyone is expected to go on like now.
        /// </summary>
        private float RiskOf(Ship ship, float x, float z, float speed)
        {
            float most = 0f;
            foreach (var other in Ships)
            {
                if (other == ship)
                    continue;
                // Distances are to the line from the bow to the stern of the other one, as big ships are very long.
                float sin = (float)Math.Sin(other.Heading) * other.HalfLength, cos = (float)Math.Cos(other.Heading) * other.HalfLength;
                float reach = ship.HalfWidth + other.HalfWidth + ship.HalfLength * 0.7f + 10f;
                // Small ones get out of the way of big ones.
                if (ship.Kind != ShipKind.Boat && other.Kind == ShipKind.Boat)
                    reach *= 0.5f;
                float now = ToSegment(ship.X, ship.Z, other.X - sin, other.Z - cos, other.X + sin, other.Z + cos);
                if (now > reach + 25f * (speed + 15f))
                    continue;
                for (float t = 2f; t <= 24f; t += t < 10f ? 2f : 3f)
                {
                    float otherX = other.X + other.SpeedX * t, otherZ = other.Z + other.SpeedZ * t;
                    float distance = ToSegment(ship.X + x * speed * t, ship.Z + z * speed * t, otherX - sin, otherZ - cos, otherX + sin, otherZ + cos);
                    // It is fine to get away from someone who is too close.
                    if (distance >= reach || now < reach && distance > now)
                        continue;
                    most = Math.Max(most, (1f - t / 30f) * Math.Min(1f, 0.4f + (reach - distance) / reach));
                    break;
                }
            }
            return most;
        }

        /// <summary>
        /// For boats that the game steers: should it stop now because a bigger one is in the way?
        /// </summary>
        public bool MustGiveWay(Ship ship, out float turn)
        {
            turn = 0f;
            float speed = (float)Math.Sqrt(ship.SpeedX * ship.SpeedX + ship.SpeedZ * ship.SpeedZ);
            if (speed < 1f)
                return false;
            foreach (var other in Ships)
            {
                if (other == ship || other.Kind == ShipKind.Boat)
                    continue;
                for (float t = 1f; t <= 5f; t += 1f)
                {
                    float x = ship.X + ship.SpeedX * t - other.X - other.SpeedX * t, z = ship.Z + ship.SpeedZ * t - other.Z - other.SpeedZ * t;
                    // In the space of the other ship, as these are long
                    float sin = (float)Math.Sin(other.Heading), cos = (float)Math.Cos(other.Heading), along = x * sin + z * cos, across = x * cos - z * sin;
                    if (Math.Abs(along) > other.HalfLength + ship.HalfLength + 4f || Math.Abs(across) > other.HalfWidth + ship.HalfLength + 4f)
                        continue;
                    // Away from its middle
                    float side = Difference(ship.Heading, (float)Math.Atan2(other.X - ship.X, other.Z - ship.Z));
                    turn = side > 0f ? -1f : 1f;
                    return true;
                }
            }
            return false;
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

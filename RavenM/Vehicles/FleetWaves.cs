using System;
using System.Linq;

namespace RavenM.Vehicles
{
    /// <summary>
    /// The order of an attack from the sea: first the warships deal with the enemy's warships, then speedboats go in, and
    /// landing craft follow once the warships have shelled the coast. A team without warships sends everyone at once.
    /// </summary>
    public partial class FleetTactics
    {
        private class Wave
        {
            /// <summary>The strongest the enemy's warships have been</summary>
            public float Peak;
            public float ClearFor, Shelled, Waited, OpenUntil = -1f;
            public bool MayAttack, MayLand;
        }

        /// <summary>Nobody waits longer than this, in seconds. Then everyone may go for a while.</summary>
        private const float MAX_WAIT = 180f, OPEN_TIME = 120f;
        /// <summary>After the sea is clear: to be sure that nobody else comes, for the warships to shell the coast, and if they don't get there</summary>
        private const float SURE_TIME = 8f, SHELL_TIME = 25f, MAX_SHELL_WAIT = 90f;
        private const float STRAY_RANGE = 300f, BEHIND = 200f;

        private readonly Wave[] waves = { new Wave(), new Wave() };

        /// <summary>Carriers and convoy ships have only light guns, so they are no reason to wait.</summary>
        private float StrengthOf(int team) => Ships.Where(x => x.Team == team && x.Kind == ShipKind.Warship).Sum(x => (0.2f + 0.8f * x.Health) * x.Strength);

        private void UpdateWaves(float step)
        {
            for (int team = 0; team < 2; team++)
            {
                var wave = waves[team];
                float enemy = StrengthOf(1 - team);
                wave.Peak = Math.Max(wave.Peak, enemy);
                var warships = Ships.Where(x => x.Team == team && x.Kind == ShipKind.Warship).ToList();
                if (warships.Count == 0)
                {
                    wave.MayAttack = wave.MayLand = true;
                    wave.ClearFor = wave.Shelled = wave.Waited = 0f;
                    continue;
                }

                // A few damaged ones are no reason to wait.
                bool isClear = enemy <= 0f || enemy <= wave.Peak * 0.5f && enemy <= StrengthOf(team) * 0.5f;
                wave.ClearFor = isClear ? wave.ClearFor + step : 0f;
                wave.Shelled = !isClear ? 0f : warships.Any(x => x.IsShelling) ? wave.Shelled + step : wave.Shelled;
                // They have nothing to shoot at, or can't get there.
                bool isDone = warships.All(x => x.IsLed && x.IsIdle);

                if (time >= wave.OpenUntil && Ships.Any(x => x.Team == team && x.IsWaiting))
                    wave.Waited += step;
                if (wave.Waited > MAX_WAIT)
                {
                    wave.Waited = 0f;
                    wave.OpenUntil = time + OPEN_TIME;
                }
                bool isOpen = time < wave.OpenUntil;
                wave.MayAttack = isOpen || wave.ClearFor >= SURE_TIME;
                wave.MayLand = isOpen || wave.ClearFor >= SURE_TIME && (isDone || wave.Shelled >= SHELL_TIME || wave.ClearFor >= MAX_SHELL_WAIT);
            }
        }

        private bool MustWait(Ship ship)
        {
            if (ship.Kind != ShipKind.Boat || (ship.IsTransport ? waves[ship.Team].MayLand : waves[ship.Team].MayAttack))
                return false;
            // It is on its way already. To turn back would be worse.
            if (!ship.IsWaiting && Distance(ship.X, ship.Z, ship.HomeX, ship.HomeZ) > Math.Min(STRAY_RANGE, safety * 0.5f))
                return false;
            // Speedboats fight other boats that come close.
            return ship.IsTransport || ship.Target == null || ship.Target.Kind != ShipKind.Boat || ship.DistanceTo(ship.Target) > STRAY_RANGE;
        }

        /// <summary>
        /// Stays behind the closest warship, as seen from the enemy, and away from others who wait.
        /// </summary>
        private void Wait(Ship ship)
        {
            ship.IsIdle = false;
            if (time >= ship.NextPlace)
            {
                ship.NextPlace = time + 8f + (float)random.NextDouble() * 3f;
                var leader = Ships.Where(x => x.Team == ship.Team && x.Kind == ShipKind.Warship).OrderBy(ship.DistanceTo).FirstOrDefault();
                // It was lost just now.
                if (leader == null)
                    return;
                if (!ship.HasPlace)
                {
                    ship.HasPlace = true;
                    ship.PlaceX = ship.X;
                    ship.PlaceZ = ship.Z;
                }
                float awayX = 0f, awayZ = 0f;
                var enemy = EnemiesOf(ship).Where(x => x.Kind == ShipKind.Warship || x.Kind == ShipKind.Carrier).OrderBy(leader.DistanceTo).FirstOrDefault();
                var coasts = Coasts.Where(x => x.Owner == 1 - ship.Team).OrderBy(x => Distance(leader.X, leader.Z, x.X, x.Z)).Take(1).ToList();
                if (enemy != null || coasts.Count > 0)
                {
                    awayX = leader.X - (enemy != null ? enemy.X : coasts[0].X);
                    awayZ = leader.Z - (enemy != null ? enemy.Z : coasts[0].Z);
                    float length = Math.Max(1f, (float)Math.Sqrt(awayX * awayX + awayZ * awayZ));
                    awayX /= length;
                    awayZ /= length;
                }
                var others = Ships.Where(x => x != ship && x.Team == ship.Team && (x.IsWaiting || x.Kind != ShipKind.Boat)).ToList();
                float Price(float x, float z)
                {
                    float behind = (x - leader.X) * awayX + (z - leader.Z) * awayZ;
                    float crowd = others.Sum(o => Math.Max(0f, (o.Kind == ShipKind.Boat ? 2f * (o.HalfLength + ship.HalfLength) + 15f : o.HalfLength + 60f)
                        - Distance(x, z, o.IsWaiting && o.HasPlace ? o.PlaceX : o.X, o.IsWaiting && o.HasPlace ? o.PlaceZ : o.Z)));
                    return Math.Max(0f, BEHIND - behind) + Math.Max(0f, Distance(x, z, leader.X, leader.Z) - 450f) * 0.7f + crowd * 4f + Distance(ship.X, ship.Z, x, z) * 0.3f;
                }
                if (chart.TryFindPlace(LayerOf(ship), leader.X, leader.Z, 550f, ComfortOf(ship), Price, out float bestX, out float bestZ)
                    && Price(bestX, bestZ) < Price(ship.PlaceX, ship.PlaceZ) - 50f)
                {
                    ship.PlaceX = bestX;
                    ship.PlaceZ = bestZ;
                }
            }
            if (ship.HasPlace)
                SetGoal(ship, ship.PlaceX, ship.PlaceZ, true);
        }
    }
}

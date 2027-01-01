using System;
using System.Collections.Generic;
using System.Linq;
using RavenM.Conquest;

namespace RavenM.Strategy
{
    /// <summary>
    /// What land is good for. Divisions get supplies over the land of their team from its cities, or from a convoy at the coast.
    /// Without them they bring fewer soldiers to battles, and shrink after a while.
    /// </summary>
    public partial class StrategyState
    {
        /// <summary>
        /// How far a division may be from land with supplies.
        /// </summary>
        private const float SUPPLY_REACH = 0.01f;
        /// <summary>
        /// The coast this close to a convoy has supplies.
        /// </summary>
        public const float CONVOY_RANGE = 0.03f;
        private const int SUPPLY_INTERVAL = 3;
        /// <summary>
        /// Seconds until a division has used up everything, and until it has everything again.
        /// </summary>
        public const float SUPPLY_TIME = 90f;
        private const float RESUPPLY_TIME = 15f;
        /// <summary>
        /// The part of a division that still can fight without any supplies.
        /// </summary>
        private const float UNSUPPLIED_FIGHTERS = 0.5f;
        // Without supplies, it loses a soldier each time, and a vehicle every few times, until this part is left.
        private const int ATTRITION_INTERVAL = 10;
        private const int VEHICLE_ATTRITION = 4;
        private const float ATTRITION_END = 1f / 3f;

        private const float ENEMY_LAND_SPEED = 0.6f;
        // Divisions take everything around them, so look at what is behind that.
        private const float ENEMY_LAND_DISTANCE = CLAIM_RADIUS * 1.3f;

        /// <summary>
        /// How far each team sees over the edge of its land.
        /// </summary>
        private const float BORDER_SIGHT = 0.01f;

        private const byte FROM_CITY = 1, FROM_CONVOY = 2;

        // For each cell of the grid, where the supplies of the team that controls it come from, or 0.
        private byte[] supplies;
        // For each cell, a bit for each team that sees it from its land.
        private byte[] borderSight;

        // Everything happens on one thread, and this is too large to make it again each time.
        private static int[] openCells;
        private static int[] borderSteps;

        #region Map

        private byte[] Supplies
        {
            get
            {
                if (supplies == null)
                    FindSupplies();
                return supplies;
            }
        }

        private void FindSupplies()
        {
            FindCityLand();
            supplies ??= new byte[Control.Length];
            Array.Clear(supplies, 0, supplies.Length);
            openCells ??= new int[Control.Length];

            int count = 0;
            for (int i = 0; i < Control.Length; i++)
            {
                if (cityLand[i] != -1 && Control[i] != -1 && Cities[cityLand[i]].Owner == Control[i])
                {
                    supplies[i] = FROM_CITY;
                    openCells[count++] = i;
                }
            }
            SpreadSupplies(count, FROM_CITY);

            count = 0;
            foreach (var ship in Units.Where(x => IsConvoy(x) && x.Retreat <= 0f))
            {
                foreach (int cell in Grid.LandWithin(ship.Position, CONVOY_RANGE))
                {
                    if (Control[cell] != ship.Team || supplies[cell] != 0)
                        continue;
                    supplies[cell] = FROM_CONVOY;
                    openCells[count++] = cell;
                }
            }
            SpreadSupplies(count, FROM_CONVOY);
        }

        private void SpreadSupplies(int count, byte source)
        {
            int columns = Grid.Columns;
            for (int i = 0; i < count; i++)
            {
                int cell = openCells[i], column = cell % columns, team = Control[cell];
                for (int side = 0; side < 4; side++)
                {
                    int next = side == 0 ? (column == 0 ? cell + columns - 1 : cell - 1)
                        : side == 1 ? (column == columns - 1 ? cell - columns + 1 : cell + 1)
                        : side == 2 ? cell - columns : cell + columns;
                    if (next < 0 || next >= Control.Length || supplies[next] != 0 || Control[next] != team)
                        continue;
                    supplies[next] = source;
                    openCells[count++] = next;
                }
            }
        }

        private void FindBorderSight()
        {
            if (borderSteps == null)
            {
                int reach = (int)Math.Ceiling(BORDER_SIGHT * Grid.Rows);
                float limit = BORDER_SIGHT * Grid.Rows;
                borderSteps = Enumerable.Range(-reach, reach * 2 + 1).SelectMany(y => Enumerable.Range(-reach, reach * 2 + 1)
                    .Where(x => x * x + y * y <= limit * limit).SelectMany(x => new[] { x, y })).ToArray();
            }
            borderSight ??= new byte[Control.Length];
            Array.Clear(borderSight, 0, borderSight.Length);
            for (int cell = 0; cell < Control.Length; cell++)
            {
                int team = Control[cell];
                if (team == -1)
                    continue;
                byte bit = (byte)(1 << team);
                borderSight[cell] |= bit;
                bool isBorder = false;
                for (int i = 0; i < 4 && !isBorder; i++)
                {
                    int next = Grid.Step(cell, STEPS_X[i], STEPS_Y[i]);
                    isBorder = next != -1 && Control[next] != team;
                }
                if (!isBorder)
                    continue;
                for (int i = 0; i < borderSteps.Length; i += 2)
                {
                    int next = Grid.Step(cell, borderSteps[i], borderSteps[i + 1]);
                    if (next != -1)
                        borderSight[next] |= bit;
                }
            }
        }

        /// <summary>
        /// Does the team see this cell of the grid because it controls the land there or next to it?
        /// </summary>
        public bool SeesFromLand(int team, int cell)
        {
            if (borderSight == null)
                FindBorderSight();
            return (borderSight[cell] & 1 << team) != 0;
        }

        #endregion

        #region Divisions

        private bool HasSuppliesFrom(StrategyUnit unit, byte source)
        {
            return Grid.LandWithin(unit.Position, SUPPLY_REACH).Any(x => Control[x] == unit.Team && Supplies[x] == source);
        }

        /// <summary>
        /// Only divisions on land can be cut off. Ships have everything on board.
        /// </summary>
        public bool IsCutOff(StrategyUnit unit)
        {
            return IsLand(unit) && !unit.IsAboard && !HasSuppliesFrom(unit, FROM_CITY) && !HasSuppliesFrom(unit, FROM_CONVOY);
        }

        /// <summary>
        /// The part of the unit that can take part in a battle.
        /// </summary>
        public static float GetReadiness(StrategyUnit unit) => UNSUPPLIED_FIGHTERS + (1f - UNSUPPLIED_FIGHTERS) * unit.Supply;

        private static int[] GetReady(int[] counts, float part) => counts.Select(x => (int)Math.Round(x * part, MidpointRounding.AwayFromZero)).ToArray();

        /// <summary>
        /// The soldiers of each group that fight. The others have no supplies, and stay behind.
        /// </summary>
        public int[] GetReadySoldiers(StrategyUnit unit)
        {
            var ready = GetReady(unit.Soldiers, GetReadiness(unit));
            if (ready.Sum() == 0 && unit.SoldierCount > 0)
                ready[Array.FindIndex(unit.Soldiers, x => x > 0)] = 1;
            return ready;
        }

        public int[] GetReadyVehicles(StrategyUnit unit) => GetReady(unit.Vehicles, GetReadiness(unit));

        private void UpdateSupply(int second, bool isHost)
        {
            if (second % SUPPLY_INTERVAL == 0 || supplies == null)
            {
                FindSupplies();
                FindBorderSight();
            }
            foreach (var unit in Units)
            {
                if (!IsCutOff(unit))
                {
                    unit.Supply = Math.Min(1f, unit.Supply + 1f / RESUPPLY_TIME);
                    continue;
                }
                unit.Supply = Math.Max(0f, unit.Supply - 1f / SUPPLY_TIME);
                if (isHost && unit.Supply <= 0f && second % ATTRITION_INTERVAL == 0)
                    Shrink(unit, second / ATTRITION_INTERVAL % VEHICLE_ATTRITION == 0);
            }
        }

        private void Shrink(StrategyUnit unit, bool hasVehicles)
        {
            bool Take(int[] counts, int all)
            {
                if (counts.Sum() <= Math.Max(1f, all * ATTRITION_END))
                    return false;
                counts[Array.IndexOf(counts, counts.Max())]--;
                return true;
            }
            var design = DesignOf(unit);
            bool hasLost = Take(unit.Soldiers, design.SoldierCount);
            if (hasVehicles)
                hasLost |= Take(unit.Vehicles, design.VehicleCount);
            if (hasLost)
                Changed();
        }

        /// <summary>
        /// Is the way ahead through land that the enemy controls?
        /// </summary>
        public bool IsOnEnemyLand(StrategyUnit unit)
        {
            if (!IsLand(unit) || unit.IsAboard)
                return false;
            var place = unit.Position;
            float left = ENEMY_LAND_DISTANCE;
            foreach (var next in unit.Path)
            {
                float distance = place.DistanceTo(next);
                if (distance > left)
                {
                    float part = left / distance;
                    place = new BoardPoint(place.X + BoardPoint.DeltaX(place.X, next.X) * part, place.Y + (next.Y - place.Y) * part).Wrapped();
                    break;
                }
                left -= distance;
                place = next;
            }
            return Control[Grid.CellAt(place)] == 1 - unit.Team;
        }

        #endregion
    }
}

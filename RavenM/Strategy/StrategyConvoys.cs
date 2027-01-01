using System;
using System.Collections.Generic;
using System.Linq;

namespace RavenM.Strategy
{
    /// <summary>
    /// Convoys carry troops over the sea, and bring supplies to those that are cut off. They find their work on their own.
    /// </summary>
    public partial class StrategyState
    {
        private const float CONVOY_INTERVAL = 2f;
        // Rather take a convoy from further away than one that troops depend on.
        private const float SUPPLYING_DISTANCE = 0.15f;
        // Two divisions only share a convoy if they want to go to about the same place.
        private const float SHARED_GOAL = 0.05f;
        private const float SAME_PLACE = 0.005f;
        // Troops this close to each other get their supplies from the same convoy.
        private const float POST_DISTANCE = CONVOY_RANGE * 0.7f;

        // As fast as the convoy, so it stays within the distance of a battle.
        private const float GUARD_DISTANCE = 0.004f;

        private float nextConvoyUpdate;
        private float nextGuardUpdate;
        // How many convoys each team needs, and when that was counted.
        private readonly int[] neededConvoys = new int[2];
        private readonly int[] countTime = { -1, -1 };
        private static int[] visitedCells;
        private static int visit;

        /// <summary>
        /// Any naval division that has a convoy ship left
        /// </summary>
        public bool IsConvoy(StrategyUnit unit)
        {
            var design = DesignOf(unit);
            if (!design.IsNaval)
                return false;
            for (int i = 0; i < unit.Vehicles.Length; i++)
            {
                if (unit.Vehicles[i] > 0 && Arsenal.FindVehicle(design.Vehicles[i].Kind)?.IsConvoy == true)
                    return true;
            }
            return false;
        }

        public bool IsSupplying(StrategyUnit ship)
        {
            return IsConvoy(ship) && !ship.IsMoving && Units.Any(x => x.Team == ship.Team && IsLand(x) && !x.IsAboard
                && x.Position.DistanceTo(ship.Position) < CONVOY_RANGE * 3f && !HasSuppliesFrom(x, FROM_CITY) && HasSuppliesFrom(x, FROM_CONVOY));
        }

        public int CountConvoys(int team) => Units.Count(x => x.Team == team && IsConvoy(x));

        /// <summary>
        /// One for each coast where troops depend on it, and enough for everyone who wants to get over the sea.
        /// </summary>
        public int CountNeededConvoys(int team)
        {
            int now = (int)Time;
            if (countTime[team] == now)
                return neededConvoys[team];
            countTime[team] = now;

            var posts = new List<BoardPoint>();
            foreach (var unit in Units.Where(x => x.Team == team && IsOnGround(x) && !HasSuppliesFrom(x, FROM_CITY)))
            {
                if (TryFindSupplyPost(unit, out var post) && posts.All(x => x.DistanceTo(post) >= POST_DISTANCE))
                    posts.Add(post);
            }
            int carrying = Units.Count(x => x.Team == team && DesignOf(x).IsNaval && Units.Any(u => IsLand(u) && (u.Carrier == x.Id || u.Boarding == x.Id)));
            int waiting = Units.Count(x => x.Team == team && x.IsWaiting);
            return neededConvoys[team] = posts.Count + carrying + (waiting + MAX_CARGO - 1) / MAX_CARGO;
        }

        #region Guards

        /// <param name="convoy">Null for the one that needs it the most</param>
        private string Guard(StrategyUnit unit, StrategyUnit convoy)
        {
            if (!DesignOf(unit).IsNaval || IsConvoy(unit))
                return "Only warships can guard convoys.";
            convoy ??= FindUnguarded(unit);
            if (convoy == null)
                return "You have no convoys.";
            if (CargoOf(unit).Any())
                return "Its troops have to land first.";
            ClearOrders(unit);
            CancelRepair(unit);
            unit.IsGuard = true;
            unit.Guarded = convoy.Id;
            nextGuardUpdate = 0f;
            return null;
        }

        /// <summary>
        /// The one with the fewest guards, and of those the closest one. Convoys outside of a harbor are in more danger.
        /// </summary>
        private StrategyUnit FindUnguarded(StrategyUnit unit)
        {
            return Units.Where(x => x.Team == unit.Team && IsConvoy(x)).OrderBy(x => Units.Count(u => u != unit && u.Guarded == x.Id))
                .ThenBy(x => x.Position.DistanceTo(unit.Position) + (IsAtCity(x) ? SUPPLYING_DISTANCE : 0f)).FirstOrDefault();
        }

        private void UpdateGuards(float time)
        {
            nextGuardUpdate -= time;
            if (nextGuardUpdate > 0f)
                return;
            nextGuardUpdate = 1f;
            foreach (var unit in Units.Where(x => x.IsGuard && x.Retreat <= 0f && x.Repair <= 0f))
            {
                var convoy = GetUnit(unit.Guarded);
                if (convoy == null || !IsConvoy(convoy))
                {
                    convoy = FindUnguarded(unit);
                    unit.Guarded = convoy?.Id ?? -1;
                    Changed();
                    if (convoy == null)
                        continue;
                }
                float distance = unit.Position.DistanceTo(convoy.Position);
                var end = unit.IsMoving ? unit.Path[unit.Path.Count - 1] : unit.Position;
                if (distance < GUARD_DISTANCE)
                {
                    // Next to it, they take the same way.
                    var goal = convoy.IsMoving ? convoy.Path[convoy.Path.Count - 1] : unit.Position;
                    if (end.DistanceTo(goal) < 0.0005f)
                        continue;
                    unit.Path = convoy.Path.ToList();
                    if (unit.IsMoving)
                        unit.Path.Insert(0, convoy.Position);
                }
                else
                {
                    if (end.DistanceTo(convoy.Position) < GUARD_DISTANCE)
                        continue;
                    unit.Path = FindWay(unit, unit.Position, convoy.Position) ?? new List<BoardPoint>();
                }
                Changed();
            }
        }

        #endregion

        private string SetAutomatic(StrategyUnit unit, bool isAutomatic)
        {
            if (!IsConvoy(unit))
                return "This is only for convoys.";
            unit.IsManual = !isAutomatic;
            return null;
        }

        /// <summary>
        /// Carries nobody, and nobody is on the way to it.
        /// </summary>
        public bool IsFree(StrategyUnit ship)
        {
            return !ship.IsManual && ship.Retreat <= 0f && ship.Repair <= 0f && ship.Target == -1 && ship.Landing == null
                && !Units.Any(x => IsLand(x) && (x.Carrier == ship.Id || x.Boarding == ship.Id));
        }

        /// <summary>
        /// Send the unit over the sea with the next convoy.
        /// </summary>
        private string TakeConvoy(StrategyUnit unit, BoardPoint goal)
        {
            if (!Units.Any(x => x.Team == unit.Team && IsConvoy(x)))
                return "That is across the sea. Build a convoy in one of your cities at the sea, so that it can carry your troops.";
            if (!Grid.TryFindCoast(unit.Position, Grid.GetPart(unit.Position, false), Grid.Ocean, out _, out _)
                || !Grid.TryFindCoast(goal, Grid.GetPart(goal, false), Grid.Ocean, out _, out _))
                return "No ship can get there.";

            bool CanJoin(StrategyUnit ship) => !ship.IsManual && ship.Retreat <= 0f && ship.Landing != null && !CargoOf(ship).Any() && HasRoom(ship, unit)
                && Units.Where(x => x.Boarding == ship.Id && IsLand(x)).All(x => x.Goal != null && x.Goal.Value.DistanceTo(goal) < SHARED_GOAL);
            string error = null;
            foreach (var ship in Units.Where(x => x.Team == unit.Team && IsConvoy(x) && (IsFree(x) || CanJoin(x)))
                .OrderBy(x => x.Position.DistanceTo(unit.Position) + (IsSupplying(x) ? SUPPLYING_DISTANCE : 0f)).ToList())
            {
                string problem = Board(unit, ship, goal);
                if (problem == null)
                    return null;
                error ??= problem;
            }
            if (error != null)
                return error;
            // All of them are busy.
            ClearOrders(unit);
            unit.Goal = goal;
            unit.IsWaiting = true;
            return null;
        }

        private void UpdateConvoys(float time)
        {
            nextConvoyUpdate -= time;
            if (nextConvoyUpdate > 0f)
                return;
            nextConvoyUpdate = CONVOY_INTERVAL;

            foreach (var unit in Units.Where(x => x.IsWaiting).OrderBy(x => x.Id))
            {
                if (!Units.Any(x => x.Team == unit.Team && IsConvoy(x)))
                    ClearOrders(unit);
                else if (TakeConvoy(unit, unit.Goal.Value) != null || unit.IsWaiting)
                    continue;
                Changed();
                // Finding the ways takes some time.
                break;
            }
            for (int team = 0; team < 2; team++)
                SendConvoys(Units.Where(x => x.Team == team && IsConvoy(x) && IsFree(x)).ToList(), team);
        }

        /// <summary>
        /// To the coast next to troops without a way to one of their cities, and the others back to a harbor.
        /// </summary>
        private void SendConvoys(List<StrategyUnit> free, int team)
        {
            if (free.Count == 0)
                return;
            BoardPoint End(StrategyUnit ship) => ship.IsMoving ? ship.Path[ship.Path.Count - 1] : ship.Position;
            // The player may have put one there.
            var posts = Units.Where(x => x.Team == team && IsConvoy(x) && x.IsManual && !x.IsMoving).Select(x => x.Position).ToList();
            var open = new List<BoardPoint>();
            foreach (var unit in Units.Where(x => x.Team == team && IsOnGround(x) && !HasSuppliesFrom(x, FROM_CITY)))
            {
                if (!TryFindSupplyPost(unit, out var post) || posts.Any(x => x.DistanceTo(post) < POST_DISTANCE))
                    continue;
                posts.Add(post);
                var near = free.Where(x => End(x).DistanceTo(post) < POST_DISTANCE).OrderBy(x => End(x).DistanceTo(post)).FirstOrDefault();
                if (near != null)
                    free.Remove(near);
                else
                    open.Add(post);
            }
            foreach (var post in open)
            {
                foreach (var ship in free.OrderBy(x => x.Position.DistanceTo(post)).ToList())
                {
                    if (!Send(ship, post))
                        continue;
                    free.Remove(ship);
                    break;
                }
            }
            foreach (var ship in free)
            {
                var harbors = Cities.Where(x => x.Owner == team && x.IsCoastal).Select(x => x.Harbor).ToList();
                if (harbors.Count == 0 || harbors.Any(x => x.DistanceTo(End(ship)) < SAME_PLACE))
                    continue;
                foreach (var harbor in harbors.OrderBy(x => x.DistanceTo(ship.Position)))
                {
                    if (Send(ship, harbor))
                        break;
                }
            }
        }

        private bool Send(StrategyUnit ship, BoardPoint place)
        {
            var way = FindWay(ship, ship.Position, place);
            if (way == null)
                return false;
            ClearOrders(ship);
            ship.Path = way;
            Changed();
            return true;
        }

        /// <summary>
        /// The closest place at the sea from where supplies get to the unit over land of its team.
        /// </summary>
        private bool TryFindSupplyPost(StrategyUnit unit, out BoardPoint post)
        {
            post = unit.Position;
            visitedCells ??= new int[Grid.Count];
            openCells ??= new int[Grid.Count];
            visit++;
            int count = 0;
            foreach (int cell in Grid.LandWithin(unit.Position, SUPPLY_REACH).Where(x => Control[x] == unit.Team).OrderBy(x => Grid.CenterOf(x).DistanceTo(unit.Position)).ToList())
            {
                visitedCells[cell] = visit;
                openCells[count++] = cell;
            }
            for (int i = 0; i < count; i++)
            {
                int sea = Grid.GetOceanNextTo(openCells[i]);
                if (sea != -1)
                {
                    post = Grid.CenterOf(sea);
                    return true;
                }
                for (int side = 0; side < 4; side++)
                {
                    int next = Grid.Step(openCells[i], STEPS_X[side], STEPS_Y[side]);
                    if (next == -1 || visitedCells[next] == visit || Control[next] != unit.Team)
                        continue;
                    visitedCells[next] = visit;
                    openCells[count++] = next;
                }
            }
            return false;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;

namespace RavenM.Strategy
{
    /// <summary>
    /// Plays a team that no player has taken.
    /// </summary>
    public class StrategyAI
    {
        private const float INTERVAL = 2f; // seconds on the board
        private const float HOME_RADIUS = 0.01f;
        private const float HUNT_DISTANCE = 0.12f;
        private const float ENCIRCLED_DISTANCE = 0.05f;
        private const float SPOT_DISTANCE = 0.08f;
        private const float FIELD_REPAIR_DISTANCE = 0.05f;

        private const int MAX_COMMANDS = 4;
        // It has enough divisions when it has this many, and some more for each city. Repairs and supplies suffer from more.
        private const int ENOUGH_UNITS = 12, ENOUGH_UNITS_PER_CITY = 2;

        private readonly int team;
        private readonly Random random;
        private readonly Arsenal arsenal = new Arsenal();
        private readonly List<DivisionDesign> designs;
        private float nextMove;
        // The units that get their next orders
        private readonly Queue<int> waiting = new Queue<int>();

        // What to build next, so that it can save for it.
        private DivisionDesign wanted;

        public StrategyAI(int team, Random random)
        {
            this.team = team;
            this.random = random;
            designs = DivisionDesign.CreateDefaults(arsenal);
        }

        public void Update(StrategyState state)
        {
            if (!state.IsStarted)
            {
                // A player needs time to look at the map, and can't see what we have chosen.
                if (!state.HasPicked[team] && state.HasPicked[1 - team])
                    Pick(state);
                return;
            }
            if (!state.IsRunning)
                return;
            // A large army would take too long for a single frame.
            for (int i = 0; i < MAX_COMMANDS && waiting.Count > 0; i++)
            {
                var unit = state.GetUnit(waiting.Dequeue());
                if (unit != null)
                    Command(state, unit);
            }
            if (state.Time < nextMove || waiting.Count > 0)
                return;
            nextMove = state.Time + INTERVAL;
            Build(state);
            foreach (var unit in state.Units.Where(x => x.Team == team))
                waiting.Enqueue(unit.Id);
        }

        private void Pick(StrategyState state)
        {
            int enemy = state.Picks[1 - team];
            var cities = Enumerable.Range(0, state.Cities.Count)
                .Where(x => enemy == -1 || state.Cities[x].Position.DistanceTo(state.Cities[enemy].Position) > 0.1f).ToList();
            var order = new SimpleJSON.JSONObject();
            order["type"] = "pick";
            order["city"] = cities[random.Next(cities.Count)];
            state.Execute(team, order, arsenal);
        }

        private void Build(StrategyState state)
        {
            var mine = state.Units.Where(x => x.Team == team).ToList();
            var cities = Enumerable.Range(0, state.Cities.Count).Where(x => state.Cities[x].Owner == team && state.Cities[x].Unrest <= 0f).ToList();
            if (cities.Count == 0 || state.GetIncome(team) < 30f && mine.Count > 2)
                return;

            int count = mine.Count + cities.Sum(x => state.Cities[x].Builds.Count);
            if (count >= ENOUGH_UNITS + ENOUGH_UNITS_PER_CITY * state.Cities.Count(x => x.Owner == team))
                return;

            if (wanted == null)
            {
                int Count(Func<DivisionDesign, bool> isOne) => mine.Count(x => isOne(state.DesignOf(x))) + cities.Sum(x => state.Cities[x].Builds.Count(b => isOne(state.Designs[b.Design])));
                // Nobody gets over the sea without convoys, and some of them have to stay with those who did.
                bool isCoastal = cities.Any(x => state.Cities[x].IsCoastal);
                bool needsConvoy = isCoastal && mine.Count >= 3 && Count(x => x.IsConvoy) < 1 + mine.Count / 6;
                bool needsShips = needsConvoy || isCoastal && Count(x => x.IsNaval && !x.IsConvoy) < mine.Count / 7;
                int wings = mine.Count(x => state.DesignOf(x).IsAir) + cities.Sum(x => state.Cities[x].Builds.Count(b => state.Designs[b.Design].IsAir));
                bool allowsPlanes = mine.Count >= 5 && wings < 1 + mine.Count / 8;
                var choices = designs.Where(x => x.IsNaval == needsShips && (!needsShips || x.IsConvoy == needsConvoy) && (allowsPlanes || !x.IsAir)).ToList();
                // Don't save for ages.
                choices.RemoveAll(x => state.GetBuildPrice(team, x) > Math.Max(1100f, state.GetIncome(team) * 3f) && choices.IndexOf(x) > 0);
                wanted = choices[mine.Count < 4 ? 0 : random.Next(choices.Count)];
            }

            // It sees as little as a player.
            var enemies = state.Units.Where(x => x.Team != team && state.CanSee(team, x)).Select(x => x.Position)
                .Concat(state.Cities.Where(x => x.Owner == 1 - team).Select(x => x.Position)).ToList();
            float ToEnemy(int city) => enemies.Count == 0 ? 0f : enemies.Min(x => x.DistanceTo(state.Cities[city].Position));
            foreach (int city in cities.OrderBy(x => state.Cities[x].Builds.Count).ThenBy(ToEnemy))
            {
                if (state.CheckBuild(team, city, wanted) != null)
                    continue;
                var order = new SimpleJSON.JSONObject();
                order["type"] = "build";
                order["city"] = city;
                order["design"] = wanted.ToJson();
                if (state.Execute(team, order, arsenal) == null)
                {
                    wanted = null;
                    return;
                }
            }
        }

        private void Command(StrategyState state, StrategyUnit unit)
        {
            var design = state.DesignOf(unit);
            if (unit.Retreat > 0f || unit.Repair > 0f || unit.Boarding != -1)
                return;

            if (design.IsAir)
            {
                CommandPlanes(state, unit);
                return;
            }

            // Ships wait until they have to carry someone.
            if (design.IsNaval)
            {
                // They know themselves where to go.
                if (state.IsConvoy(unit))
                {
                    if (state.GetStrength(unit) < design.Price * 0.9f && state.CheckRepair(unit) == null && !state.IsSupplying(unit) && state.IsFree(unit))
                        Repair(state, unit);
                    return;
                }
                if (state.GetStrength(unit) < design.Price * 0.7f && !unit.IsMoving && !state.CargoOf(unit).Any())
                    GoHome(state, unit);
                else if (!unit.IsGuard && state.Units.Count(x => x.Team == team && x.IsGuard) < state.CountConvoys(team))
                    state.Execute(team, Order("guard", unit), arsenal);
                else if (!unit.IsMoving && !unit.IsGuard)
                    Hunt(state, unit, x => state.DesignOf(x).IsNaval, HUNT_DISTANCE);
                return;
            }
            if (unit.IsAboard)
            {
                var ship = state.GetUnit(unit.Carrier);
                // The battle took the ship's orders away.
                if (!ship.IsMoving && ship.Landing == null && ship.Retreat <= 0f)
                    GoTo(state, unit, unit.Goal ?? NearestCity(state, unit, x => x.Owner != team)?.Position ?? unit.Position);
                return;
            }

            bool isCutOff = state.IsCutOff(unit);
            if (state.GetStrength(unit) < design.Price * 0.5f && !isCutOff)
            {
                // On the spot if the way is too long.
                var home = NearestCity(state, unit, x => x.Owner == team);
                if (home != null && home.Position.DistanceTo(unit.Position) > FIELD_REPAIR_DISTANCE && state.CheckRepair(unit) == null)
                    Repair(state, unit);
                else
                    GoHome(state, unit);
                return;
            }

            // Someone is taking one of ours.
            var threatened = NearestCity(state, unit, x => x.Owner == team && state.Units.Any(u => u.Team != team && state.IsLand(u) && !u.IsAboard
                && u.Retreat <= 0f && u.Position.DistanceTo(x.Position) < 0.025f && state.CanSee(team, u)));
            if (threatened != null && threatened.Position.DistanceTo(unit.Position) < 0.06f && Around(state, threatened.Position, team) < Around(state, threatened.Position, 1 - team) * 1.5f)
            {
                GoTo(state, unit, threatened.Position);
                return;
            }
            if (unit.IsMoving || unit.IsWaiting)
                return;

            int land = EarthGrid.Instance.GetPart(unit.Position, false);
            // Break out before it is too late. Without a city on this land, it has to take one.
            if (isCutOff && unit.Supply < 0.7f)
            {
                var home = NearestCity(state, unit, x => x.Owner == team && EarthGrid.Instance.GetPart(x.Position, false) == land);
                if (home != null && GoTo(state, unit, home.Position))
                    return;
            }
            // Finish those who are cut off themselves, as they can't fight well.
            if (!isCutOff && Hunt(state, unit, x => state.IsLand(x) && x.Supply < 0.6f && EarthGrid.Instance.GetPart(x.Position, false) == land, ENCIRCLED_DISTANCE))
                return;

            // Oil and straits on the way, if there is no city that is closer.
            var closest = NearestCity(state, unit, x => x.Owner != team);
            var spot = StrategyState.Spots.Where(x => state.OwnerOf(x) != team && EarthGrid.Instance.LandPartOf(x.Cell) == land && !IsGoal(state, unit, x.Position))
                .OrderBy(x => x.Position.DistanceTo(unit.Position)).FirstOrDefault();
            if (spot != null && spot.Position.DistanceTo(unit.Position) < Math.Min(SPOT_DISTANCE, closest?.Position.DistanceTo(unit.Position) ?? SPOT_DISTANCE)
                && Around(state, spot.Position, 1 - team) < Around(state, unit.Position, team) * 1.3f && GoTo(state, unit, EarthGrid.Instance.CenterOf(spot.Cell)))
                return;

            bool canSail = state.Units.Count(x => x.Team == team && x.IsWaiting) < 2 * state.Units.Count(x => x.Team == team && state.IsConvoy(x));
            foreach (var city in state.Cities.Where(x => x.Owner != team).OrderBy(x => x.Position.DistanceTo(unit.Position) * (x.Owner == -1 ? 1f : 1.2f)
                * (IsTaken(state, unit, x) ? 3f : 1f)))
            {
                if (!canSail && EarthGrid.Instance.GetPart(city.Position, false) != land)
                    continue;
                // Wait for others if it is well defended.
                if (Around(state, city.Position, 1 - team) > (Around(state, unit.Position, team) + 1f) * 1.3f)
                    continue;
                if (GoTo(state, unit, city.Position))
                    return;
            }
            if (!unit.HoldsFront && !unit.IsConquering)
                state.Execute(team, Order(unit.Id % 2 == 0 ? "conquer" : "front", unit), arsenal);
        }

        /// <summary>
        /// Attack the closest enemy of a kind, if it is weak enough.
        /// </summary>
        private bool Hunt(StrategyState state, StrategyUnit unit, Func<StrategyUnit, bool> isPrey, float distance)
        {
            var prey = state.Units.Where(x => x.Team != team && !x.IsAboard && x.Retreat <= 0f && x.Position.DistanceTo(unit.Position) < distance && isPrey(x) && state.CanSee(team, x))
                .OrderBy(x => x.Position.DistanceTo(unit.Position)).FirstOrDefault();
            if (prey == null || Around(state, prey.Position, 1 - team) > Around(state, unit.Position, team) * 1.2f)
                return false;
            var order = Order("move", unit);
            order["x"] = StrategyState.ToFixed(prey.Position.X);
            order["y"] = StrategyState.ToFixed(prey.Position.Y);
            order["target"] = prey.Id;
            return state.Execute(team, order, arsenal) == null;
        }

        /// <summary>
        /// Repair them, or bring them closer to the enemy.
        /// </summary>
        private void CommandPlanes(StrategyState state, StrategyUnit unit)
        {
            if (unit.IsMoving)
                return;
            if (state.GetStrength(unit) < state.DesignOf(unit).Price * 0.9f)
            {
                GoHome(state, unit);
                return;
            }
            var enemies = state.Cities.Where(x => x.Owner == 1 - team).Select(x => x.Position).ToList();
            if (enemies.Count == 0)
                return;
            float ToEnemy(BoardPoint position) => enemies.Min(x => x.DistanceTo(position));
            var best = state.Cities.Where(x => x.Owner == team).OrderBy(x => ToEnemy(x.Position)).FirstOrDefault();
            if (best != null && ToEnemy(best.Position) < ToEnemy(unit.Position) - 0.01f)
                GoTo(state, unit, best.Position);
        }

        private static bool IsTaken(StrategyState state, StrategyUnit unit, StrategyCity city)
        {
            return city.Owner == -1 && IsGoal(state, unit, city.Position);
        }

        /// <summary>
        /// Is another unit already there, or on its way?
        /// </summary>
        private static bool IsGoal(StrategyState state, StrategyUnit unit, BoardPoint place)
        {
            return state.Units.Any(x => x != unit && x.Team == unit.Team
                && (x.Goal ?? (x.IsMoving ? x.Path[x.Path.Count - 1] : x.Position)).DistanceTo(place) < 0.005f);
        }

        /// <param name="side">Of the enemy, only those that we can see count.</param>
        private float Around(StrategyState state, BoardPoint position, int side)
        {
            return state.Units.Where(x => x.Team == side && !x.IsAboard && !state.DesignOf(x).IsAir && x.Position.DistanceTo(position) < StrategyState.BATTLE_RADIUS && state.CanSee(team, x))
                .Sum(x => state.GetStrength(x) * StrategyState.GetReadiness(x));
        }

        private static StrategyCity NearestCity(StrategyState state, StrategyUnit unit, Func<StrategyCity, bool> isAllowed)
        {
            return state.Cities.Where(isAllowed).OrderBy(x => x.Position.DistanceTo(unit.Position)).FirstOrDefault();
        }

        private static bool GoTo(StrategyState state, StrategyUnit unit, BoardPoint goal)
        {
            if (unit.Position.DistanceTo(goal) < 0.002f)
                return true;
            if (state.MoveTo(unit, goal) != null)
                return false;
            state.Changed();
            return true;
        }

        private void GoHome(StrategyState state, StrategyUnit unit)
        {
            bool isNaval = state.DesignOf(unit).IsNaval;
            if (unit.IsMoving)
                return;
            var city = NearestCity(state, unit, x => x.Owner == team && (!isNaval || x.IsCoastal));
            if (city == null)
                return;
            var place = isNaval ? city.Harbor : city.Position;
            if (place.DistanceTo(unit.Position) > HOME_RADIUS)
            {
                GoTo(state, unit, place);
                return;
            }
            Repair(state, unit);
        }

        private void Repair(StrategyState state, StrategyUnit unit) => state.Execute(team, Order("repair", unit), arsenal);

        private static SimpleJSON.JSONObject Order(string type, StrategyUnit unit)
        {
            var order = new SimpleJSON.JSONObject();
            order["type"] = type;
            var units = new SimpleJSON.JSONArray();
            units.Add(unit.Id);
            order["units"] = units;
            return order;
        }
    }
}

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

        private readonly int team;
        private readonly Random random;
        private readonly Arsenal arsenal = new Arsenal();
        private readonly List<DivisionDesign> designs;
        private float nextMove;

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
            if (!state.IsRunning || state.Time < nextMove)
                return;
            nextMove = state.Time + INTERVAL;
            Build(state);
            foreach (var unit in state.Units.Where(x => x.Team == team).ToList())
                Command(state, unit);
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

            if (wanted == null)
            {
                int ships = mine.Count(x => state.DesignOf(x).IsNaval) + cities.Sum(x => state.Cities[x].Builds.Count(b => state.Designs[b.Design].IsNaval));
                bool needsShips = cities.Any(x => state.Cities[x].IsCoastal) && ships < 1 + mine.Count / 6;
                int wings = mine.Count(x => state.DesignOf(x).IsAir) + cities.Sum(x => state.Cities[x].Builds.Count(b => state.Designs[b.Design].IsAir));
                bool allowsPlanes = mine.Count >= 5 && wings < 1 + mine.Count / 8;
                var choices = designs.Where(x => x.IsNaval == needsShips && (allowsPlanes || !x.IsAir)).ToList();
                // Don't save for ages.
                choices.RemoveAll(x => x.Price > Math.Max(1100f, state.GetIncome(team) * 3f) && choices.IndexOf(x) > 0);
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
                if (state.GetStrength(unit) < design.Price * 0.7f && !unit.IsMoving && !state.CargoOf(unit).Any())
                    GoHome(state, unit);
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

            if (state.GetStrength(unit) < design.Price * 0.5f)
            {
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
            if (unit.IsMoving)
                return;

            foreach (var city in state.Cities.Where(x => x.Owner != team).OrderBy(x => x.Position.DistanceTo(unit.Position) * (x.Owner == -1 ? 1f : 1.2f)
                * (IsTaken(state, unit, x) ? 3f : 1f)))
            {
                // Wait for others if it is well defended.
                if (Around(state, city.Position, 1 - team) > (Around(state, unit.Position, team) + 1f) * 1.3f)
                    continue;
                if (GoTo(state, unit, city.Position))
                    return;
            }
            if (!unit.HoldsFront && state.HoldFront(unit) == null)
                state.Changed();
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
            return city.Owner == -1 && state.Units.Any(x => x != unit && x.Team == unit.Team
                && (x.Goal ?? (x.IsMoving ? x.Path[x.Path.Count - 1] : x.Position)).DistanceTo(city.Position) < 0.005f);
        }

        /// <param name="side">Of the enemy, only those that we can see count.</param>
        private float Around(StrategyState state, BoardPoint position, int side)
        {
            return state.Units.Where(x => x.Team == side && !x.IsAboard && !state.DesignOf(x).IsAir && x.Position.DistanceTo(position) < StrategyState.BATTLE_RADIUS && state.CanSee(team, x)).Sum(state.GetStrength);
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
            var order = new SimpleJSON.JSONObject();
            order["type"] = "repair";
            var units = new SimpleJSON.JSONArray();
            units.Add(unit.Id);
            order["units"] = units;
            state.Execute(team, order, arsenal);
        }
    }
}

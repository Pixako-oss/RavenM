using System;
using System.Collections.Generic;
using System.Linq;

namespace RavenM.Strategy
{
    /// <summary>
    /// Divisions that look for land to take on their own, without starting any battles.
    /// </summary>
    public partial class StrategyState
    {
        private const float CONQUEST_INTERVAL = 1f;
        // Seconds until it looks again if there was nothing.
        private const float CONQUEST_WAIT = 6f;
        // So that they don't all go to the same place.
        private const float CONQUEST_SPACING = 0.035f;
        // From enemies that it knows of. Further than the distance at which a battle starts.
        private const float CONQUEST_DANGER = 0.014f;
        private const float CONQUEST_CITY_DISTANCE = 0.05f;
        private const int MAX_CONQUEST_WAYS = 4;
        private const int MAX_CONQUEST_SEARCHES = 2;
        private const float CONQUEST_RETRY = 0.2f;

        private float nextConquestUpdate;
        private readonly Dictionary<int, float> nextSearch = new Dictionary<int, float>();

        public string Conquer(StrategyUnit unit)
        {
            if (!IsLand(unit))
                return "Only land divisions can take land.";
            if (unit.IsAboard)
                return "It has to land first.";
            ClearOrders(unit);
            CancelRepair(unit);
            unit.IsConquering = true;
            nextSearch.Remove(unit.Id);
            nextConquestUpdate = 0f;
            return null;
        }

        private void UpdateConquest(float time)
        {
            nextConquestUpdate -= time;
            if (nextConquestUpdate > 0f)
                return;
            nextConquestUpdate = CONQUEST_INTERVAL;
            // Not there yet if the board was just loaded.
            FindCityLand();
            var known = Enumerable.Range(0, 2).Select(team => Units.Where(x => x.Team != team && IsOnGround(x) && CanSee(team, x)).Select(x => x.Position).ToList()).ToArray();
            int searches = 0;
            // Those who have waited the longest come first, if there are too many at once.
            foreach (var unit in Units.Where(x => x.IsConquering && IsOnGround(x) && x.Repair <= 0f)
                .OrderBy(x => nextSearch.TryGetValue(x.Id, out float last) ? last : 0f).ThenBy(x => x.Id).ToList())
            {
                var enemies = known[unit.Team];
                if (unit.IsMoving)
                {
                    bool isSafe = enemies.All(x => !IsNear(x, unit.Position, unit.Path));
                    if (isSafe && IsWorthTaking(Grid.CellAt(unit.Path[unit.Path.Count - 1]), unit.Team))
                        continue;
                }
                else if (nextSearch.TryGetValue(unit.Id, out float next) && Time < next)
                    continue;

                if (++searches > MAX_CONQUEST_SEARCHES)
                {
                    nextConquestUpdate = CONQUEST_RETRY;
                    break;
                }
                var way = FindConquest(unit, enemies);
                nextSearch[unit.Id] = way != null ? Time : Time + CONQUEST_WAIT;
                if (way == null && !unit.IsMoving)
                    continue;
                unit.Path = way ?? new List<BoardPoint>();
                Changed();
            }
        }

        private bool IsWorthTaking(int cell, int team)
        {
            // The land of a city comes with the city.
            return cityLand[cell] == -1 ? Control[cell] != team : Cities[cityLand[cell]].Owner != team;
        }

        /// <summary>
        /// The way to the closest land or city that is not ours, and that no known enemy is close to.
        /// </summary>
        private List<BoardPoint> FindConquest(StrategyUnit unit, List<BoardPoint> enemies)
        {
            visitedCells ??= new int[Grid.Count];
            openCells ??= new int[Grid.Count];
            visit++;
            // Where others already go, and what turned out to be too dangerous.
            var taken = Units.Where(x => x != unit && x.Team == unit.Team && x.IsConquering && x.IsMoving).Select(x => x.Path[x.Path.Count - 1]).ToList();
            // A city nearby is worth more than the land on the way to it.
            foreach (var city in Cities.Where(x => x.Owner != unit.Team && x.Position.DistanceTo(unit.Position) < CONQUEST_CITY_DISTANCE
                && enemies.All(e => e.DistanceTo(x.Position) > CONQUEST_DANGER) && taken.All(t => t.DistanceTo(x.Position) > CAPTURE_RADIUS)).OrderBy(x => x.Position.DistanceTo(unit.Position)))
            {
                var way = FindWay(unit, unit.Position, city.Position);
                if (way != null && enemies.All(x => !IsNear(x, unit.Position, way)))
                    return way;
            }

            BoardPoint? shared = null;
            int tries = 0, count = 1;
            openCells[0] = Grid.CellAt(unit.Position);
            visitedCells[openCells[0]] = visit;
            for (int i = 0; i < count; i++)
            {
                int cell = openCells[i];
                if (IsWorthTaking(cell, unit.Team))
                {
                    var place = cityLand[cell] == -1 ? Grid.CenterOf(cell) : Cities[cityLand[cell]].Position;
                    if (!IsAnyWithin(enemies, place, CONQUEST_DANGER))
                    {
                        if (IsAnyWithin(taken, place, CONQUEST_SPACING))
                            shared ??= place;
                        else
                        {
                            var way = FindWay(unit, unit.Position, place);
                            if (way != null && enemies.All(x => !IsNear(x, unit.Position, way)))
                                return way;
                            if (++tries >= MAX_CONQUEST_WAYS)
                                return null;
                            taken.Add(place);
                        }
                    }
                }
                for (int side = 0; side < 4; side++)
                {
                    int next = Grid.Step(cell, STEPS_X[side], STEPS_Y[side]);
                    if (next == -1 || visitedCells[next] == visit || Grid.LandPartOf(next) == 0)
                        continue;
                    visitedCells[next] = visit;
                    openCells[count++] = next;
                }
            }
            // Nothing else is left, so help the others.
            var last = shared != null ? FindWay(unit, unit.Position, shared.Value) : null;
            return last != null && enemies.All(x => !IsNear(x, unit.Position, last)) ? last : null;
        }

        private static bool IsAnyWithin(List<BoardPoint> points, BoardPoint place, float distance)
        {
            foreach (var point in points)
            {
                // Most of them are far away.
                if (Math.Abs(point.Y - place.Y) <= distance && point.DistanceTo(place) <= distance)
                    return true;
            }
            return false;
        }

        /// <summary>
        /// Does the way get too close to a place? Going away from it is fine.
        /// </summary>
        private static bool IsNear(BoardPoint place, BoardPoint from, List<BoardPoint> way)
        {
            float start = from.DistanceTo(place);
            foreach (var to in way)
            {
                float x = BoardPoint.DeltaX(from.X, to.X), y = to.Y - from.Y;
                float toX = BoardPoint.DeltaX(from.X, place.X), toY = place.Y - from.Y;
                float part = Math.Max(0f, Math.Min(1f, (x * toX + y * toY) / Math.Max(1e-9f, x * x + y * y)));
                float distance = (float)Math.Sqrt((toX - x * part) * (toX - x * part) + (toY - y * part) * (toY - y * part));
                if (distance < Math.Min(CONQUEST_DANGER, start - 0.001f))
                    return true;
                from = to;
            }
            return false;
        }
    }
}

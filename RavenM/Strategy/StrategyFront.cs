using System;
using System.Collections.Generic;
using System.Linq;
using SimpleJSON;

namespace RavenM.Strategy
{
    /// <summary>
    /// Spreads divisions out, along a line of the player or along the front.
    /// </summary>
    public partial class StrategyState
    {
        public const int MAX_LINE_POINTS = 40;
        // Cells between a division and the land of the enemy. Further away than two enemies have to be for a battle.
        private const int FRONT_DEPTH = 3;
        private const float FRONT_INTERVAL = 4f;
        // Divisions on the front don't move for less.
        private const float FRONT_TOLERANCE = 0.005f;
        private const float WRONG_GROUND = 10f;

        private const int MAX_FRONT_WAYS = 8;
        private const float FRONT_RETRY = 0.2f;

        private float nextFrontUpdate;
        // The result of `FindFronts` for a team and a part of the land, at one time.
        private readonly Dictionary<int, List<List<int>>> knownFronts = new Dictionary<int, List<List<int>>>();
        private float frontsTime = -1f;

        #region Line

        /// <summary>
        /// Places with the same distance to each other, from one end of the line to the other.
        /// </summary>
        public static List<BoardPoint> SpreadOut(IList<BoardPoint> line, int count)
        {
            var places = new List<BoardPoint>();
            float length = 0f;
            for (int i = 1; i < line.Count; i++)
                length += line[i - 1].DistanceTo(line[i]);
            for (int i = 0; i < count; i++)
            {
                float left = count == 1 ? length / 2f : length * i / (count - 1);
                int next = 1;
                while (next < line.Count - 1 && left > line[next - 1].DistanceTo(line[next]))
                {
                    left -= line[next - 1].DistanceTo(line[next]);
                    next++;
                }
                if (line.Count == 1)
                {
                    places.Add(line[0]);
                    continue;
                }
                var from = line[next - 1];
                var to = line[next];
                float part = Math.Min(1f, left / Math.Max(1e-6f, from.DistanceTo(to)));
                places.Add(new BoardPoint(from.X + BoardPoint.DeltaX(from.X, to.X) * part, from.Y + (to.Y - from.Y) * part).Wrapped());
            }
            return places;
        }

        /// <summary>
        /// Give each unit one of the places, so that they don't have to go far.
        /// </summary>
        private Dictionary<StrategyUnit, BoardPoint> Assign(List<StrategyUnit> units, List<BoardPoint> places)
        {
            float Cost(StrategyUnit unit, BoardPoint place)
            {
                float distance = unit.Position.DistanceTo(place);
                return distance * distance + (Grid.IsSea(place) && !Grid.IsLand(place) == !DesignOf(unit).IsNaval ? WRONG_GROUND : 0f);
            }

            int count = units.Count;
            var costs = new float[count, count];
            for (int a = 0; a < count; a++)
            {
                for (int b = 0; b < count; b++)
                    costs[a, b] = Cost(units[a], places[b]);
            }
            var order = Enumerable.Range(0, count).ToArray();
            bool isBetter = true;
            for (int round = 0; round < 50 && isBetter; round++)
            {
                isBetter = false;
                for (int a = 0; a < order.Length; a++)
                {
                    for (int b = a + 1; b < order.Length; b++)
                    {
                        float now = costs[a, order[a]] + costs[b, order[b]];
                        if (costs[a, order[b]] + costs[b, order[a]] >= now - 1e-7f)
                            continue;
                        int other = order[a];
                        order[a] = order[b];
                        order[b] = other;
                        isBetter = true;
                    }
                }
            }
            return Enumerable.Range(0, units.Count).ToDictionary(x => units[x], x => places[order[x]]);
        }

        private string MoveToLine(int team, JSONNode order)
        {
            var line = ToPoints(order["line"]).Select(x => x.Wrapped()).ToList();
            if (line.Count == 0 || line.Count > MAX_LINE_POINTS || line.Any(x => x.Y < 0f || x.Y >= 1f))
                return "This line is not possible.";

            var units = new List<StrategyUnit>();
            string error = ForUnits(team, order, unit =>
            {
                if (DesignOf(unit).IsAir)
                    return "Planes can only land in your cities and on your aircraft carriers.";
                units.Add(unit);
                return null;
            });
            if (units.Count == 0)
                return error;

            error = null;
            var group = new List<StrategyUnit>();
            foreach (var goal in Assign(units, SpreadOut(line, units.Count)))
            {
                CancelRepair(goal.Key);
                string problem = MoveTo(goal.Key, goal.Value);
                if (problem == null)
                    group.Add(goal.Key);
                error ??= problem;
            }
            SetGroup(group);
            return group.Count > 0 ? null : error;
        }

        #endregion

        #region Front

        /// <summary>
        /// Stay on the front, and follow it wherever it moves.
        /// </summary>
        public string HoldFront(StrategyUnit unit)
        {
            if (!IsLand(unit))
                return "Only land divisions can hold the front.";
            if (unit.IsAboard)
                return "It has to land first.";
            if (FindFronts(unit.Team, Grid.GetPart(unit.Position, false)).Count == 0)
                return "You have no front line with the enemy on this land yet.";
            ClearOrders(unit);
            CancelRepair(unit);
            unit.HoldsFront = true;
            nextFrontUpdate = 0f;
            return null;
        }

        private void UpdateFronts(float time)
        {
            nextFrontUpdate -= time;
            if (nextFrontUpdate > 0f)
                return;
            nextFrontUpdate = FRONT_INTERVAL;
            int ways = 0;
            foreach (var army in Units.Where(x => x.HoldsFront && IsOnGround(x) && x.Repair <= 0f).GroupBy(x => x.Team * 100000 + Grid.GetPart(x.Position, false)).ToList())
            {
                var first = army.First();
                var fronts = FindFronts(first.Team, Grid.GetPart(first.Position, false));
                // Each of them goes to the closest one.
                foreach (var units in army.GroupBy(x => fronts.Count == 1 ? 0 : Enumerable.Range(0, fronts.Count).OrderBy(i => fronts[i].Min(c => Grid.CenterOf(c).DistanceTo(x.Position))).Cast<int?>().FirstOrDefault()))
                {
                    if (units.Key == null)
                        continue;
                    foreach (var goal in Assign(units.ToList(), SpreadOutOnFront(fronts[units.Key.Value], units.Count())))
                    {
                        var unit = goal.Key;
                        var end = unit.IsMoving ? unit.Path[unit.Path.Count - 1] : unit.Position;
                        if (end.DistanceTo(goal.Value) < FRONT_TOLERANCE)
                            continue;
                        // Finding the ways takes some time, so the others of a large army go a bit later.
                        if (++ways > MAX_FRONT_WAYS)
                        {
                            nextFrontUpdate = FRONT_RETRY;
                            return;
                        }
                        var path = Grid.FindPath(unit.Position, goal.Value, false);
                        if (path == null)
                            continue;
                        unit.Path = path;
                        Changed();
                    }
                }
            }
        }

        /// <summary>
        /// The own land a bit behind the land of the enemy, split into what is connected. Tiny ones are left out if there are others.
        /// </summary>
        private List<List<int>> FindFronts(int team, int part)
        {
            // An order to many units asks for each of them.
            if (frontsTime != Time)
            {
                knownFronts.Clear();
                frontsTime = Time;
            }
            int key = part * 2 + team;
            if (!knownFronts.TryGetValue(key, out var fronts))
                knownFronts[key] = fronts = SearchFronts(team, part);
            return fronts;
        }

        private List<List<int>> SearchFronts(int team, int part)
        {
            var depth = new int[Control.Length];
            var queue = new Queue<int>();
            for (int cell = 0; cell < Control.Length; cell++)
            {
                if (Control[cell] != 1 - team || Grid.LandPartOf(cell) != part)
                    continue;
                depth[cell] = 1;
                queue.Enqueue(cell);
            }
            var levels = Enumerable.Range(0, FRONT_DEPTH + 1).Select(x => new List<int>()).ToArray();
            while (queue.Count > 0)
            {
                int cell = queue.Dequeue();
                for (int i = 0; i < 8; i++)
                {
                    int next = Grid.Step(cell, STEPS_X[i], STEPS_Y[i]);
                    if (next == -1 || depth[next] != 0 || Control[next] != team || Grid.LandPartOf(next) != part)
                        continue;
                    depth[next] = depth[cell] + 1;
                    levels[depth[cell]].Add(next);
                    if (depth[cell] < FRONT_DEPTH)
                        queue.Enqueue(next);
                }
            }

            // Where there is less land behind the front, stand closer.
            var cells = levels.Reverse().FirstOrDefault(x => x.Count > 0);
            if (cells == null)
                return new List<List<int>>();
            var fronts = new List<List<int>>();
            var open = new HashSet<int>(cells);
            while (open.Count > 0)
                fronts.Add(Walk(open.First(), open, null));
            fronts = fronts.OrderByDescending(x => x.Count).ToList();
            return fronts.Where((x, i) => i == 0 || x.Count >= 5).ToList();
        }

        /// <summary>
        /// Everything that is connected to a cell, from the closest to the furthest. Small gaps don't matter.
        /// </summary>
        /// <param name="open">What can be reached. Loses everything that was found.</param>
        /// <param name="steps">Gets how far away each cell is, or null</param>
        private static List<int> Walk(int start, HashSet<int> open, Dictionary<int, int> steps)
        {
            var found = new List<int> { start };
            open.Remove(start);
            if (steps != null)
                steps[start] = 0;
            for (int i = 0; i < found.Count; i++)
            {
                for (int reach = 1; reach <= 2; reach++)
                {
                    for (int y = -reach; y <= reach; y++)
                    {
                        for (int x = -reach; x <= reach; x++)
                        {
                            int next = Grid.Step(found[i], x, y);
                            if (next == -1 || !open.Remove(next))
                                continue;
                            found.Add(next);
                            if (steps != null)
                                steps[next] = steps[found[i]] + 1;
                        }
                    }
                }
            }
            return found;
        }

        private static List<BoardPoint> SpreadOutOnFront(List<int> front, int count)
        {
            // Whatever is the furthest away from anywhere is an end of it.
            int end = Walk(front[0], new HashSet<int>(front), null).Last();
            var steps = new Dictionary<int, int>();
            var cells = Walk(end, new HashSet<int>(front), steps);
            int length = steps[cells.Last()];

            // Around a pocket there are two ways from there to the other side.
            var middle = new HashSet<int>(cells.Where(x => steps[x] > 1 && steps[x] < length - 1));
            var ways = new List<List<int>>();
            while (middle.Count > 0)
                ways.Add(Walk(middle.First(), middle, null));
            ways = ways.Where(x => x.Max(c => steps[c]) - x.Min(c => steps[c]) > length * 0.6f).ToList();
            bool isLoop = length >= 6 && ways.Count == 2;

            var back = new HashSet<int>(isLoop ? ways[1] : new List<int>());
            var spots = cells.Select(x => back.Contains(x) ? length * 2f - steps[x] : steps[x]).ToArray();
            return Enumerable.Range(0, count).Select(i =>
            {
                float place = isLoop ? length * 2f * i / count : count == 1 ? length / 2f : length * (i + 0.5f) / count;
                int best = 0;
                for (int j = 1; j < spots.Length; j++)
                {
                    if (Math.Abs(spots[j] - place) < Math.Abs(spots[best] - place))
                        best = j;
                }
                return Grid.CenterOf(cells[best]);
            }).ToList();
        }

        #endregion
    }
}

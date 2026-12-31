using System;
using System.Collections.Generic;
using System.Linq;

namespace RavenM.Conquest
{
    /// <summary>
    /// Creates random boards that are about equally good for both teams.
    /// </summary>
    public static class ConquestGenerator
    {
        private const int ATTEMPTS = 24;
        private const int ROWS = 100;
        private const int MIN_BORDER = 4;
        private const int START_UNITS = 3;

        private static readonly string[] NAMES =
        {
            "Old Harbor", "Pine Ridge", "Stonebridge", "Red Quarry", "Windmill Hill", "Salt Flats", "Fort Alder", "Mill Creek",
            "Black Marsh", "Cedar Falls", "Iron Gate", "Sandy Cove", "High Pass", "Radio Hill", "Foxhole", "Granite Peak",
            "Lakeside", "Dry Gulch", "North Yard", "Orchard", "Rust Yard", "Birch Hollow", "Cold Spring", "Lookout",
            "Ember Valley", "Fisher's Point", "Grey Cliffs", "Longfield", "Mudflats", "Old Mine", "Rail Junction", "Crow's Nest",
            "Shipwreck Bay", "Thornwood", "Twin Rocks", "West Farm", "Amber Fields", "Broken Dam", "Clearwater", "Dust Road",
        };

        public static ConquestState Create(ConquestSettings settings, int seed)
        {
            var random = new Random(seed);
            if (settings.IsEarth)
                return CreateEarth(settings, random);

            ConquestState best = null;
            float bestScore = float.MaxValue;

            for (int i = 0; i < ATTEMPTS && bestScore > 0.5f; i++)
            {
                var state = TryCreate(settings, random, out float score);
                if (state != null && score < bestScore)
                {
                    best = state;
                    bestScore = score;
                }
            }
            // Can't happen in practice, as every attempt gives some board.
            return best ?? throw new InvalidOperationException("Could not create a board.");
        }

        /// <param name="score">How unfair the board is. 0 is perfect.</param>
        private static ConquestState TryCreate(ConquestSettings settings, Random random, out float score)
        {
            var state = new ConquestState { Seed = random.Next(1, int.MaxValue), Settings = settings };
            var points = state.Points;
            PlacePoints(points, settings.Points, random);
            Connect(state);

            int count = points.Count;
            var distances = Enumerable.Range(0, count).Select(x => GetDistances(state, x)).ToArray();

            // The headquarters are as far apart as possible.
            int blue = 0, red = 1;
            float farthest = -1f;
            for (int a = 0; a < count; a++)
            {
                for (int b = a + 1; b < count; b++)
                {
                    float distance = distances[a][b] + Distance(points[a], points[b]);
                    if (distance > farthest)
                    {
                        farthest = distance;
                        blue = points[a].X < points[b].X ? a : b;
                        red = a + b - blue;
                    }
                }
            }

            var names = NAMES.OrderBy(_ => random.Next()).ToList();
            for (int i = 0; i < count; i++)
                points[i].Name = names[i % names.Count];
            foreach (int team in new[] { 0, 1 })
            {
                var point = points[team == 0 ? blue : red];
                point.Name = team == 0 ? "Blue HQ" : "Red HQ";
                SetHeadquarters(point, team);
            }

            score = Rate(state, blue, red, distances[blue], distances[red], random)
                + points.Sum(x => x.SeaLinks.Count) * 0.05f;
            return state;
        }

        /// <summary>
        /// Place the camps, and find out how unfair the board is. 0 is perfect.
        /// </summary>
        private static float Rate(ConquestState state, int blue, int red, int[] fromBlue, int[] fromRed, Random random)
        {
            var points = state.Points;
            bool hasCamps = PlaceCamps(points, fromBlue, fromRed, random);
            int closerToBlue = Enumerable.Range(0, points.Count).Count(x => fromBlue[x] < fromRed[x]);
            int closerToRed = Enumerable.Range(0, points.Count).Count(x => fromRed[x] < fromBlue[x]);
            return Math.Abs(closerToBlue - closerToRed)
                + 0.5f * Math.Abs(points[blue].Links.Count - points[red].Links.Count)
                + (points[blue].Links.Count < 2 || points[red].Links.Count < 2 ? 2f : 0f)
                + 3f * Math.Max(0, 4 - fromBlue[red])
                + (hasCamps ? 0f : 4f);
        }

        /// <summary>
        /// The cities are always the same, but each game has other headquarters and camps.
        /// </summary>
        private static ConquestState CreateEarth(ConquestSettings settings, Random random)
        {
            const int CHOICES = 12;
            var boards = new List<KeyValuePair<float, ConquestState>>();
            int count = EarthBoard.Cities.Length;
            for (int blue = 0; blue < count; blue++)
            {
                for (int red = 0; red < count; red++)
                {
                    if (red == blue)
                        continue;
                    var state = new ConquestState { Seed = 1, Settings = settings, Points = EarthBoard.CreatePoints() };
                    SetHeadquarters(state.Points[blue], 0);
                    SetHeadquarters(state.Points[red], 1);
                    float score = Rate(state, blue, red, GetDistances(state, blue), GetDistances(state, red), random);
                    boards.Add(new KeyValuePair<float, ConquestState>(score, state));
                }
            }

            // Any of the fairest ones.
            var fairest = boards.OrderBy(x => x.Key).Take(CHOICES).ToList();
            return fairest[random.Next(fairest.Count)].Value;
        }

        private static void SetHeadquarters(ConquestPoint point, int team)
        {
            point.Headquarters = point.Owner = team;
            point.Units = START_UNITS;
        }

        private static void PlacePoints(List<ConquestPoint> points, int count, Random random)
        {
            const float margin = 0.09f;
            for (int i = 0; i < count; i++)
            {
                ConquestPoint best = null;
                float bestDistance = -1f;
                // Of some random places, take the one with the most room.
                for (int j = 0; j < 12; j++)
                {
                    var point = new ConquestPoint
                    {
                        X = margin + (float)random.NextDouble() * (ConquestLandscape.WIDTH - margin * 2f),
                        Y = margin + (float)random.NextDouble() * (1f - margin * 2f),
                    };
                    float distance = points.Count == 0 ? 1f : points.Min(x => Distance(x, point));
                    if (distance > bestDistance)
                    {
                        best = point;
                        bestDistance = distance;
                    }
                }
                // Exactly what the other players will receive.
                best.X = ConquestState.FromFixed(ConquestState.ToFixed(best.X));
                best.Y = ConquestState.FromFixed(ConquestState.ToFixed(best.Y));
                points.Add(best);
            }
        }

        /// <summary>
        /// Points are linked if their lands touch. Islands get links by sea.
        /// </summary>
        private static void Connect(ConquestState state)
        {
            var points = state.Points;
            int count = points.Count;
            var borders = new ConquestLandscape(state.Seed, points, ROWS).MeasureBorders(count);

            for (int a = 0; a < count; a++)
            {
                for (int b = 0; b < count; b++)
                {
                    if (borders[a, b] >= MIN_BORDER)
                        points[a].Links.Add(b);
                }
            }

            while (true)
            {
                var reached = GetDistances(state, 0);
                int from = -1, to = -1;
                float shortest = float.MaxValue;
                for (int a = 0; a < count; a++)
                {
                    for (int b = 0; b < count; b++)
                    {
                        if (reached[a] == int.MaxValue || reached[b] != int.MaxValue)
                            continue;
                        float distance = Distance(points[a], points[b]);
                        if (distance < shortest)
                        {
                            shortest = distance;
                            from = a;
                            to = b;
                        }
                    }
                }
                if (from == -1)
                    return;

                points[from].Links.Add(to);
                points[from].SeaLinks.Add(to);
                points[to].Links.Add(from);
                points[to].SeaLinks.Add(from);
            }
        }

        /// <summary>
        /// Each team has the same number of camps at the same distance, and one may be in the middle.
        /// </summary>
        private static bool PlaceCamps(List<ConquestPoint> points, int[] fromBlue, int[] fromRed, Random random)
        {
            int pairs = points.Count >= 20 ? 2 : 1;
            var free = Enumerable.Range(0, points.Count).Where(x => points[x].Headquarters == -1).OrderBy(_ => random.Next()).ToList();

            for (int i = 0; i < pairs; i++)
            {
                var pair = (from a in free
                            where fromBlue[a] < fromRed[a] && fromBlue[a] >= 2
                            from b in free
                            where fromBlue[a] == fromRed[b] && fromRed[a] == fromBlue[b]
                            select new[] { a, b }).FirstOrDefault()
                    ?? (from a in free
                        where fromBlue[a] < fromRed[a]
                        from b in free
                        where fromBlue[a] == fromRed[b] && fromRed[b] < fromBlue[b]
                        select new[] { a, b }).FirstOrDefault();
                if (pair == null)
                    return false;
                foreach (int index in pair)
                {
                    points[index].IsCamp = true;
                    free.Remove(index);
                }
            }

            var middle = free.Where(x => fromBlue[x] == fromRed[x]).ToList();
            if (middle.Count > 0)
                points[middle[0]].IsCamp = true;
            return true;
        }

        private static float Distance(ConquestPoint a, ConquestPoint b)
        {
            float x = a.X - b.X, y = a.Y - b.Y;
            return (float)Math.Sqrt(x * x + y * y);
        }

        /// <summary>
        /// The number of moves from one point to each other point.
        /// </summary>
        public static int[] GetDistances(ConquestState state, int from)
        {
            return GetDistances(state, new[] { from });
        }

        public static int[] GetDistances(ConquestState state, IEnumerable<int> from)
        {
            var distances = Enumerable.Repeat(int.MaxValue, state.Points.Count).ToArray();
            var queue = new Queue<int>();
            foreach (int index in from)
            {
                distances[index] = 0;
                queue.Enqueue(index);
            }
            while (queue.Count > 0)
            {
                int current = queue.Dequeue();
                foreach (int link in state.Points[current].Links)
                {
                    if (distances[link] != int.MaxValue)
                        continue;
                    distances[link] = distances[current] + 1;
                    queue.Enqueue(link);
                }
            }
            return distances;
        }
    }
}

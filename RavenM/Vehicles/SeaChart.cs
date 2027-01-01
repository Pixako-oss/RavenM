using System;
using System.Collections.Generic;

namespace RavenM.Vehicles
{
    /// <summary>
    /// How deep the water is everywhere, and how ships of a certain size get from one place to another.
    /// </summary>
    public class SeaChart
    {
        /// <summary>
        /// For one kind of ship: the distance to the closest place where it can't be, in meters.
        /// </summary>
        public class Layer
        {
            public float[] Space;
        }

        public readonly int Width, Length;
        public readonly float Cell, MinX, MinZ;

        /// <summary>The depth in meters at each cell, negative on land. The first one is for boats that fit below bridges.</summary>
        public readonly float[] LowDepth, HighDepth;

        private readonly Dictionary<int, Layer> layers = new Dictionary<int, Layer>();

        // For the search of a path. It is reused to not create garbage.
        private readonly float[] costs;
        private readonly int[] cameFrom, visited;
        private int search;
        private readonly List<KeyValuePair<float, int>> heap = new List<KeyValuePair<float, int>>();

        private static readonly int[] STEP_X = { 1, -1, 0, 0, 1, 1, -1, -1 }, STEP_Z = { 0, 0, 1, -1, 1, -1, 1, -1 };

        public SeaChart(float minX, float minZ, float maxX, float maxZ, float cell)
        {
            Cell = cell;
            MinX = minX;
            MinZ = minZ;
            Width = Math.Max(3, (int)Math.Ceiling((maxX - minX) / cell));
            Length = Math.Max(3, (int)Math.Ceiling((maxZ - minZ) / cell));
            LowDepth = new float[Width * Length];
            HighDepth = new float[Width * Length];
            costs = new float[Width * Length];
            cameFrom = new int[Width * Length];
            visited = new int[Width * Length];
        }

        public int Count => Width * Length;

        public float CenterX(int index) => MinX + (index % Width + 0.5f) * Cell;

        public float CenterZ(int index) => MinZ + (index / Width + 0.5f) * Cell;

        private int IndexOf(float x, float z)
        {
            int column = (int)Math.Floor((x - MinX) / Cell), row = (int)Math.Floor((z - MinZ) / Cell);
            return column < 0 || row < 0 || column >= Width || row >= Length ? -1 : row * Width + column;
        }

        public Layer LayerFor(float draft, bool isTall)
        {
            int key = (int)Math.Ceiling(draft * 2f) * 2 + (isTall ? 1 : 0);
            if (!layers.TryGetValue(key, out var layer))
                layers[key] = layer = new Layer { Space = Measure(isTall ? HighDepth : LowDepth, draft) };
            return layer;
        }

        /// <summary>
        /// The distance of each cell to land, in two passes over all cells.
        /// </summary>
        private float[] Measure(float[] depth, float draft)
        {
            var space = new float[Count];
            for (int i = 0; i < Count; i++)
                space[i] = depth[i] > draft ? float.MaxValue : 0f;
            for (int pass = 0; pass < 2; pass++)
            {
                int sign = pass == 0 ? 1 : -1;
                for (int n = 0; n < Count; n++)
                {
                    int i = pass == 0 ? n : Count - 1 - n, column = i % Width, row = i / Width;
                    if (space[i] == 0f)
                        continue;
                    // The end of the map is like land.
                    float best = Math.Min(space[i], (Math.Min(Math.Min(column, Width - 1 - column), Math.Min(row, Length - 1 - row)) + 1) * Cell);
                    for (int side = 0; side < 4; side++)
                    {
                        int x = column + (side == 3 ? -1 : side - 1) * sign, z = row + (side == 3 ? 0 : -1) * sign;
                        if (x >= 0 && z >= 0 && x < Width && z < Length)
                            best = Math.Min(best, space[z * Width + x] + Cell * (side == 1 || side == 3 ? 1f : 1.414f));
                    }
                    space[i] = best;
                }
            }
            return space;
        }

        /// <summary>
        /// How far it is from here to the closest place that is too shallow. 0 outside of the chart.
        /// </summary>
        public float SpaceAt(Layer layer, float x, float z)
        {
            int index = IndexOf(x, z);
            return index < 0 ? 0f : layer.Space[index];
        }

        /// <summary>
        /// How far a ship of this width can go straight ahead, up to a limit.
        /// </summary>
        public float FreeWay(Layer layer, float x, float z, float dirX, float dirZ, float space, float limit)
        {
            float way = 0f;
            while (way < limit)
            {
                float here = SpaceAt(layer, x + dirX * way, z + dirZ * way);
                if (here < space)
                    return way;
                // Nothing can be closer than this.
                way += Math.Max(Cell * 0.5f, here - space);
            }
            return limit;
        }

        public bool IsFree(Layer layer, float x, float z, float toX, float toZ, float space)
        {
            float dx = toX - x, dz = toZ - z, distance = (float)Math.Sqrt(dx * dx + dz * dz);
            return distance < 1f || FreeWay(layer, x, z, dx / distance, dz / distance, space, distance) >= distance;
        }

        /// <summary>
        /// The best place around a point, or false if none fits. Lower ratings are better.
        /// </summary>
        public bool TryFindPlace(Layer layer, float x, float z, float radius, float space, Func<float, float, float> rate, out float bestX, out float bestZ)
        {
            bestX = bestZ = 0f;
            float best = float.MaxValue;
            // About 30 steps across are precise enough.
            int step = Math.Max(1, (int)(radius / 15f / Cell));
            for (int row = step / 2; row < Length; row += step)
            {
                for (int column = step / 2; column < Width; column += step)
                {
                    int i = row * Width + column;
                    if (layer.Space[i] < space)
                        continue;
                    float cx = CenterX(i), cz = CenterZ(i);
                    if ((cx - x) * (cx - x) + (cz - z) * (cz - z) > radius * radius)
                        continue;
                    float rating = rate(cx, cz);
                    if (rating >= best)
                        continue;
                    best = rating;
                    bestX = cx;
                    bestZ = cz;
                }
            }
            return best < float.MaxValue;
        }

        #region Path

        /// <summary>
        /// The corners of the way from one place to another, without the start. Keeps some more distance to land where there is room.
        /// </summary>
        /// <returns>false if the ship can't get there</returns>
        public bool TryFindPath(Layer layer, float x, float z, float toX, float toZ, float space, float comfort, List<float> path)
        {
            path.Clear();
            int start = IndexOf(Clamp(x, MinX, Width), IndexZ(z)), goal = Closest(layer, toX, toZ, space);
            if (start < 0 || goal < 0)
                return false;

            search++;
            heap.Clear();
            costs[start] = 0f;
            cameFrom[start] = -1;
            visited[start] = search;
            Push(Estimate(start, goal), start);
            bool isFound = false;
            while (heap.Count > 0)
            {
                var top = Pop();
                int i = top.Value;
                if (i == goal)
                {
                    isFound = true;
                    break;
                }
                if (top.Key > costs[i] + Estimate(i, goal) + 0.01f)
                    continue;
                int column = i % Width, row = i / Width;
                for (int side = 0; side < 8; side++)
                {
                    int cx = column + STEP_X[side], cz = row + STEP_Z[side];
                    if (cx < 0 || cz < 0 || cx >= Width || cz >= Length)
                        continue;
                    int next = cz * Width + cx;
                    float room = layer.Space[next];
                    // It may already be too close to land, and has to get out of there.
                    if (room < space && room <= layer.Space[i])
                        continue;
                    float cost = costs[i] + (side < 4 ? 1f : 1.414f) * (room < space ? 10f : room < comfort ? 1f + 2f * (comfort - room) / comfort : 1f);
                    if (visited[next] == search && cost >= costs[next])
                        continue;
                    visited[next] = search;
                    costs[next] = cost;
                    cameFrom[next] = i;
                    Push(cost + Estimate(next, goal), next);
                }
            }
            if (!isFound)
                return false;

            var cells = new List<int>();
            for (int i = goal; i >= 0; i = cameFrom[i])
                cells.Add(i);
            cells.Reverse();
            // Only the corners. Each straight part keeps the distance that the path had there.
            int from = 0;
            while (from < cells.Count - 1)
            {
                int to = from + 1;
                float least = layer.Space[cells[to]];
                for (int i = from + 2; i < cells.Count; i++)
                {
                    least = Math.Min(least, layer.Space[cells[i]]);
                    float keep = Math.Min(Math.Max(space, least * 0.8f), comfort);
                    if (IsFree(layer, CenterX(cells[from]), CenterZ(cells[from]), CenterX(cells[i]), CenterZ(cells[i]), keep))
                        to = i;
                    else if (i > to + 12)
                        break;
                }
                path.Add(CenterX(cells[to]));
                path.Add(CenterZ(cells[to]));
                from = to;
            }
            return path.Count > 0;
        }

        private float Clamp(float value, float min, int count) => Math.Max(min + 0.1f, Math.Min(min + count * Cell - 0.1f, value));

        private float IndexZ(float z) => Clamp(z, MinZ, Length);

        private int Closest(Layer layer, float x, float z, float space)
        {
            x = Clamp(x, MinX, Width);
            z = IndexZ(z);
            int index = IndexOf(x, z);
            if (layer.Space[index] >= space)
                return index;
            int column = index % Width, row = index / Width;
            for (int ring = 1; ring * Cell < 500f; ring++)
            {
                int best = -1, closest = int.MaxValue;
                for (int i = -ring; i <= ring; i++)
                {
                    for (int side = 0; side < 4; side++)
                    {
                        int cx = column + (side < 2 ? i : side == 2 ? ring : -ring), cz = row + (side < 2 ? side == 0 ? ring : -ring : i);
                        if (cx < 0 || cz < 0 || cx >= Width || cz >= Length || layer.Space[cz * Width + cx] < space || Math.Abs(i) >= closest)
                            continue;
                        closest = Math.Abs(i);
                        best = cz * Width + cx;
                    }
                }
                if (best >= 0)
                    return best;
            }
            return -1;
        }

        private float Estimate(int a, int b)
        {
            int dx = Math.Abs(a % Width - b % Width), dz = Math.Abs(a / Width - b / Width);
            return Math.Max(dx, dz) + 0.414f * Math.Min(dx, dz);
        }

        private void Push(float cost, int index)
        {
            heap.Add(new KeyValuePair<float, int>(cost, index));
            int i = heap.Count - 1;
            while (i > 0 && heap[(i - 1) / 2].Key > heap[i].Key)
            {
                Swap(i, (i - 1) / 2);
                i = (i - 1) / 2;
            }
        }

        private KeyValuePair<float, int> Pop()
        {
            var top = heap[0];
            heap[0] = heap[heap.Count - 1];
            heap.RemoveAt(heap.Count - 1);
            int i = 0;
            while (true)
            {
                int child = i * 2 + 1;
                if (child >= heap.Count)
                    return top;
                if (child + 1 < heap.Count && heap[child + 1].Key < heap[child].Key)
                    child++;
                if (heap[i].Key <= heap[child].Key)
                    return top;
                Swap(i, child);
                i = child;
            }
        }

        private void Swap(int a, int b)
        {
            var other = heap[a];
            heap[a] = heap[b];
            heap[b] = other;
        }

        #endregion
    }
}

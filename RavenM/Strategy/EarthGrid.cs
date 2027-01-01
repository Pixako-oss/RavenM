using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using RavenM.Conquest;

namespace RavenM.Strategy
{
    /// <summary>
    /// A place on the Earth board, which is `EarthBoard.WIDTH` wide and 1 high. The left and the right edge meet.
    /// </summary>
    public struct BoardPoint
    {
        public float X;
        public float Y;

        public BoardPoint(float x, float y)
        {
            X = x;
            Y = y;
        }

        /// <summary>
        /// The shorter way from left to right, which may go over the edge.
        /// </summary>
        public static float DeltaX(float from, float to)
        {
            float delta = (to - from) % EarthBoard.WIDTH;
            if (delta > EarthBoard.WIDTH / 2f)
                delta -= EarthBoard.WIDTH;
            else if (delta < -EarthBoard.WIDTH / 2f)
                delta += EarthBoard.WIDTH;
            return delta;
        }

        public float DistanceTo(BoardPoint other)
        {
            float x = DeltaX(X, other.X), y = other.Y - Y;
            return (float)Math.Sqrt(x * x + y * y);
        }

        public BoardPoint Wrapped()
        {
            float x = X % EarthBoard.WIDTH;
            return new BoardPoint(x < 0f ? x + EarthBoard.WIDTH : x, Y);
        }
    }

    public enum Biome
    {
        Temperate,
        Desert,
        Snow,
        Jungle,
    }

    /// <summary>
    /// Parts of the sea that some ships can't pass.
    /// </summary>
    public class SeaBlock
    {
        public bool[] IsClosed;

        /// <summary>
        /// Like the seas of the grid, but without those parts.
        /// </summary>
        public int[] Parts;
    }

    /// <summary>
    /// Where the land and the sea of the Earth board are, and how to get from one place to another.
    /// The data is made by `tools/earth-map/build_earth_grid.py`.
    /// </summary>
    public class EarthGrid
    {
        private const byte LAND = 1;
        private const byte SEA = 2;
        private const float DIAGONAL = 1.41421356f;

        private static EarthGrid instance;
        public static EarthGrid Instance => instance ??= Load();

        public readonly int Columns;
        public readonly int Rows;
        private readonly byte[] cells;

        // Which land or sea each cell belongs to, or 0. Everything with the same number is connected.
        private readonly int[] landParts;
        private readonly int[] seaParts;

        /// <summary>
        /// The largest sea. All others are lakes.
        /// </summary>
        public readonly int Ocean;

        // Land next to the sea, and for each of them one such cell of the sea.
        private readonly List<int> coast = new List<int>();
        private readonly List<int> coastSea = new List<int>();
        private readonly Dictionary<int, int> oceanNextTo = new Dictionary<int, int>();

        // Used again for each search, so that nothing has to be cleared.
        private readonly float[] cost;
        private readonly int[] previous;
        private readonly int[] visited;
        private int search;

        private EarthGrid(int columns, int rows, byte[] cells)
        {
            Columns = columns;
            Rows = rows;
            this.cells = cells;
            cost = new float[cells.Length];
            previous = new int[cells.Length];
            visited = new int[cells.Length];
            landParts = FindParts(LAND);
            seaParts = FindParts(SEA);
            Ocean = seaParts.Where(x => x != 0).GroupBy(x => x).OrderByDescending(x => x.Count()).First().Key;

            for (int i = 0; i < cells.Length; i++)
            {
                if ((cells[i] & LAND) == 0)
                    continue;
                foreach (int next in Neighbors(i, false))
                {
                    if ((cells[next] & SEA) == 0)
                        continue;
                    coast.Add(i);
                    coastSea.Add(next);
                    if (seaParts[next] == Ocean)
                        oceanNextTo[i] = next;
                }
            }
        }

        private static EarthGrid Load()
        {
            using var resource = Assembly.GetExecutingAssembly().GetManifestResourceStream("RavenM.assets.earth.grid");
            using var deflate = new DeflateStream(resource, CompressionMode.Decompress);
            using var memory = new MemoryStream();
            deflate.CopyTo(memory);
            byte[] data = memory.ToArray();
            int columns = data[0] | data[1] << 8, rows = data[2] | data[3] << 8;
            if (data.Length != 4 + columns * rows)
                throw new InvalidDataException("The grid of the Earth is damaged.");
            var cells = new byte[columns * rows];
            Array.Copy(data, 4, cells, 0, cells.Length);
            return new EarthGrid(columns, rows, cells);
        }

        #region Cells

        public int Count => cells.Length;

        public int CellAt(BoardPoint point)
        {
            point = point.Wrapped();
            int column = Math.Min(Columns - 1, (int)(point.X / EarthBoard.WIDTH * Columns));
            int row = Math.Max(0, Math.Min(Rows - 1, (int)(point.Y * Rows)));
            return row * Columns + column;
        }

        public BoardPoint CenterOf(int cell)
        {
            return new BoardPoint((cell % Columns + 0.5f) / Columns * EarthBoard.WIDTH, (cell / Columns + 0.5f) / Rows);
        }

        /// <summary>
        /// Which land a cell belongs to, or 0 if it is only sea.
        /// </summary>
        public int LandPartOf(int cell) => landParts[cell];

        /// <returns>-1 if this is off the map</returns>
        public int Step(int cell, int x, int y)
        {
            int row = cell / Columns + y;
            return row < 0 || row >= Rows ? -1 : row * Columns + (cell % Columns + x + Columns) % Columns;
        }

        public IEnumerable<int> LandWithin(BoardPoint point, float distance)
        {
            int middle = CellAt(point), reach = (int)Math.Ceiling(distance * Rows);
            for (int y = -reach; y <= reach; y++)
            {
                for (int x = -reach; x <= reach; x++)
                {
                    int cell = Step(middle, x, y);
                    if (cell != -1 && landParts[cell] != 0 && point.DistanceTo(CenterOf(cell)) <= distance)
                        yield return cell;
                }
            }
        }

        /// <returns>a cell of the ocean next to one on land, or -1</returns>
        public int GetOceanNextTo(int cell) => oceanNextTo.TryGetValue(cell, out int sea) ? sea : -1;

        /// <summary>
        /// Is there any way for a ship?
        /// </summary>
        public bool IsConnected(BoardPoint from, BoardPoint to, SeaBlock block)
        {
            var parts = block?.Parts ?? seaParts;
            int part = parts[CellAt(from)];
            return part != 0 && part == parts[CellAt(to)];
        }

        /// <summary>
        /// Close the sea around some places.
        /// </summary>
        public SeaBlock CreateBlock(IEnumerable<BoardPoint> places, float radius)
        {
            var isClosed = new bool[cells.Length];
            int reach = (int)Math.Ceiling(radius * Rows);
            foreach (var place in places)
            {
                for (int y = -reach; y <= reach; y++)
                {
                    for (int x = -reach; x <= reach; x++)
                    {
                        int cell = Step(CellAt(place), x, y);
                        if (cell != -1 && IsOpen(cell, true) && place.DistanceTo(CenterOf(cell)) <= radius)
                            isClosed[cell] = true;
                    }
                }
            }
            return new SeaBlock { IsClosed = isClosed, Parts = FindParts(SEA, isClosed) };
        }

        private bool IsOpen(int cell, bool isNaval) => (cells[cell] & (isNaval ? SEA : LAND)) != 0;

        private IEnumerable<int> Neighbors(int cell, bool diagonal)
        {
            int column = cell % Columns, row = cell / Columns;
            for (int y = Math.Max(0, row - 1); y <= Math.Min(Rows - 1, row + 1); y++)
            {
                for (int x = -1; x <= 1; x++)
                {
                    if (x == 0 && y == row || !diagonal && x != 0 && y != row)
                        continue;
                    yield return y * Columns + (column + x + Columns) % Columns;
                }
            }
        }

        private int[] FindParts(byte kind, bool[] isClosed = null)
        {
            var parts = new int[cells.Length];
            var queue = new Queue<int>();
            int count = 0;
            for (int i = 0; i < cells.Length; i++)
            {
                if (parts[i] != 0 || (cells[i] & kind) == 0 || isClosed != null && isClosed[i])
                    continue;
                parts[i] = ++count;
                queue.Enqueue(i);
                while (queue.Count > 0)
                {
                    foreach (int next in Neighbors(queue.Dequeue(), false))
                    {
                        if (parts[next] != 0 || (cells[next] & kind) == 0 || isClosed != null && isClosed[next])
                            continue;
                        parts[next] = count;
                        queue.Enqueue(next);
                    }
                }
            }
            return parts;
        }

        #endregion

        public bool IsLand(BoardPoint point) => IsOpen(CellAt(point), false);
        public bool IsSea(BoardPoint point) => IsOpen(CellAt(point), true);

        public Biome GetBiome(BoardPoint point) => (Biome)(cells[CellAt(point)] >> 2);

        /// <summary>
        /// Which land or sea this is. Two places with the same number are connected. 0 if there is none.
        /// </summary>
        public int GetPart(BoardPoint point, bool isNaval) => (isNaval ? seaParts : landParts)[CellAt(point)];

        /// <summary>
        /// The closest place on the land or the sea.
        /// </summary>
        /// <param name="part">Only on this land or sea, or 0 for any</param>
        /// <returns>false if there is none within the distance</returns>
        public bool TryFindNearest(BoardPoint point, bool isNaval, int part, float maxDistance, out BoardPoint result)
        {
            result = point;
            var parts = isNaval ? seaParts : landParts;
            int start = CellAt(point);
            if (parts[start] != 0 && (part == 0 || parts[start] == part))
                return true;

            int reach = (int)Math.Ceiling(maxDistance * Rows);
            int column = start % Columns, row = start / Columns;
            float best = maxDistance;
            bool isFound = false;
            for (int y = Math.Max(0, row - reach); y <= Math.Min(Rows - 1, row + reach); y++)
            {
                for (int x = -reach; x <= reach; x++)
                {
                    int cell = y * Columns + ((column + x) % Columns + Columns) % Columns;
                    if (parts[cell] == 0 || part != 0 && parts[cell] != part)
                        continue;
                    float distance = point.DistanceTo(CenterOf(cell));
                    if (distance >= best)
                        continue;
                    best = distance;
                    result = CenterOf(cell);
                    isFound = true;
                }
            }
            return isFound;
        }

        /// <summary>
        /// Where to go on board or on land: the closest coast on a land that touches a sea.
        /// </summary>
        public bool TryFindCoast(BoardPoint point, int landPart, int seaPart, out BoardPoint land, out BoardPoint sea)
        {
            float best = float.MaxValue;
            land = sea = point;
            for (int i = 0; i < coast.Count; i++)
            {
                if (landParts[coast[i]] != landPart || seaParts[coastSea[i]] != seaPart)
                    continue;
                float distance = point.DistanceTo(CenterOf(coast[i]));
                if (distance >= best)
                    continue;
                best = distance;
                land = CenterOf(coast[i]);
                sea = CenterOf(coastSea[i]);
            }
            return best < float.MaxValue;
        }

        /// <summary>
        /// The shortest way over land or sea.
        /// </summary>
        /// <param name="block">What the ships can't pass, or null. Those that are already there can leave.</param>
        /// <returns>The places to go through, without the start, or null if there is no way</returns>
        public List<BoardPoint> FindPath(BoardPoint from, BoardPoint to, bool isNaval, SeaBlock block = null)
        {
            int start = CellAt(from), goal = CellAt(to);
            var parts = isNaval ? seaParts : landParts;
            if (parts[start] == 0 || parts[start] != parts[goal])
                return null;
            if (block != null && block.IsClosed[start])
                block = null;
            if (block != null && block.Parts[start] != block.Parts[goal])
                return null;
            var isClosed = block?.IsClosed;
            if (start == goal)
                return new List<BoardPoint> { to };

            search++;
            var open = new Heap();
            cost[start] = 0f;
            previous[start] = -1;
            visited[start] = search;
            open.Push(0f, start);
            while (open.Count > 0)
            {
                int cell = open.Pop(out float estimate);
                if (cell == goal)
                    break;
                // There was a better way to it since.
                if (estimate > cost[cell] + Estimate(cell, goal) + 0.001f)
                    continue;

                int column = cell % Columns, row = cell / Columns;
                for (int dy = -1; dy <= 1; dy++)
                {
                    int y = row + dy;
                    if (y < 0 || y >= Rows)
                        continue;
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        if (dx == 0 && dy == 0)
                            continue;
                        int x = (column + dx + Columns) % Columns;
                        int next = y * Columns + x;
                        if (!IsOpen(next, isNaval) || isClosed != null && isClosed[next])
                            continue;
                        if (dx != 0 && dy != 0 && (!IsOpen(row * Columns + x, isNaval) || !IsOpen(y * Columns + column, isNaval)))
                            continue;
                        float total = cost[cell] + (dx != 0 && dy != 0 ? DIAGONAL : 1f);
                        if (visited[next] == search && cost[next] <= total)
                            continue;
                        visited[next] = search;
                        cost[next] = total;
                        previous[next] = cell;
                        open.Push(total + Estimate(next, goal), next);
                    }
                }
            }

            var steps = new List<BoardPoint>();
            for (int cell = goal; cell != start; cell = previous[cell])
                steps.Add(CenterOf(cell));
            steps.Reverse();
            steps[steps.Count - 1] = to;
            return Straighten(from, steps, isNaval, isClosed);
        }

        private float Estimate(int from, int to)
        {
            int x = Math.Abs(from % Columns - to % Columns), y = Math.Abs(from / Columns - to / Columns);
            x = Math.Min(x, Columns - x);
            return Math.Max(x, y) + (DIAGONAL - 1f) * Math.Min(x, y);
        }

        /// <summary>
        /// Leave out everything that can be reached on a straight line.
        /// </summary>
        private List<BoardPoint> Straighten(BoardPoint from, List<BoardPoint> steps, bool isNaval, bool[] isClosed)
        {
            var result = new List<BoardPoint>();
            int index = 0;
            while (index < steps.Count)
            {
                int last = index;
                // Seeing a place means seeing most of those before it, so look further in larger steps.
                for (int jump = 32; jump > 0; jump /= 2)
                {
                    while (last + jump < steps.Count && IsClear(from, steps[last + jump], isNaval, isClosed))
                        last += jump;
                }
                from = steps[last];
                result.Add(from);
                index = last + 1;
            }
            return result;
        }

        private bool IsClear(BoardPoint from, BoardPoint to, bool isNaval, bool[] isClosed)
        {
            float x = BoardPoint.DeltaX(from.X, to.X), y = to.Y - from.Y;
            int count = (int)Math.Ceiling(from.DistanceTo(to) * Rows * 3f);
            for (int i = 1; i <= count; i++)
            {
                int cell = CellAt(new BoardPoint(from.X + x * i / count, from.Y + y * i / count));
                if (!IsOpen(cell, isNaval) || isClosed != null && isClosed[cell])
                    return false;
            }
            return true;
        }

        private class Heap
        {
            private readonly List<KeyValuePair<float, int>> items = new List<KeyValuePair<float, int>>();

            public int Count => items.Count;

            public void Push(float key, int value)
            {
                var item = new KeyValuePair<float, int>(key, value);
                items.Add(item);
                int index = items.Count - 1;
                while (index > 0 && items[(index - 1) / 2].Key > key)
                {
                    items[index] = items[(index - 1) / 2];
                    index = (index - 1) / 2;
                }
                items[index] = item;
            }

            public int Pop(out float key)
            {
                var first = items[0];
                var last = items[items.Count - 1];
                items.RemoveAt(items.Count - 1);
                int index = 0;
                while (items.Count > 0)
                {
                    int child = index * 2 + 1;
                    if (child >= items.Count)
                        break;
                    if (child + 1 < items.Count && items[child + 1].Key < items[child].Key)
                        child++;
                    if (items[child].Key >= last.Key)
                        break;
                    items[index] = items[child];
                    index = child;
                }
                if (items.Count > 0)
                    items[index] = last;
                key = first.Key;
                return first.Value;
            }
        }
    }
}

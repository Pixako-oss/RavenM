using System;
using System.Collections.Generic;

namespace RavenM
{
    /// <summary>
    /// Finds points that are close to each other, without comparing every point with every other one.
    /// </summary>
    public class CoverGrid
    {
        private readonly float[] x, y, z;
        private readonly float size;
        private readonly Dictionary<long, List<int>> cells = new Dictionary<long, List<int>>();

        /// <param name="size">The largest distance that `Near` is used for</param>
        public CoverGrid(float[] x, float[] y, float[] z, float size)
        {
            this.x = x;
            this.y = y;
            this.z = z;
            this.size = size;
            for (int i = 0; i < x.Length; i++)
            {
                long key = Key(Cell(x[i], size), Cell(y[i], size), Cell(z[i], size));
                if (!cells.TryGetValue(key, out var cell))
                    cells[key] = cell = new List<int>();
                cell.Add(i);
            }
        }

        private static int Cell(float value, float size) => (int)Math.Floor(value / size);

        // Enough for a million cells in each direction.
        private static long Key(int x, int y, int z) => ((x & 0x1FFFFFL) << 42) | ((y & 0x1FFFFFL) << 21) | (z & 0x1FFFFFL);

        /// <summary>
        /// Adds the cells around a point to `found`. Everything that is closer than the size of a cell is in there.
        /// </summary>
        public void Near(int point, List<List<int>> found)
        {
            found.Clear();
            int a = Cell(x[point], size), b = Cell(y[point], size), c = Cell(z[point], size);
            for (int i = -1; i <= 1; i++)
            {
                for (int j = -1; j <= 1; j++)
                {
                    for (int k = -1; k <= 1; k++)
                    {
                        if (cells.TryGetValue(Key(a + i, b + j, c + k), out var cell))
                            found.Add(cell);
                    }
                }
            }
        }

        /// <summary>
        /// Picks points that are spread out evenly, so that there are at most `most` of them.
        /// </summary>
        /// <returns>The numbers of the points to keep, in order. null if all can stay.</returns>
        public static List<int> Thin(float[] x, float[] y, float[] z, int most)
        {
            if (x.Length <= most)
                return null;
            var taken = new HashSet<long>();
            var kept = new List<int>(most);
            for (float size = 1f; ; size *= 1.25f)
            {
                taken.Clear();
                kept.Clear();
                for (int i = 0; i < x.Length && kept.Count <= most; i++)
                {
                    if (taken.Add(Key(Cell(x[i], size), Cell(y[i], size), Cell(z[i], size))))
                        kept.Add(i);
                }
                if (kept.Count <= most)
                    return kept;
            }
        }
    }
}

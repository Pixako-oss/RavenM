using System;
using System.Collections.Generic;

namespace RavenM
{
    /// <summary>
    /// Finds points that are close to each other, without comparing every point with every other one.
    /// </summary>
    public class CoverGrid
    {
        private readonly float size;
        private readonly Dictionary<long, List<int>> cells = new Dictionary<long, List<int>>();

        /// <param name="size">The largest distance that `Near` is used for</param>
        public CoverGrid(float[] x, float[] y, float[] z, float size)
        {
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
        /// Adds the cells around a position to `found`. Everything that is closer than the size of a cell is in there.
        /// </summary>
        public void Near(float atX, float atY, float atZ, List<List<int>> found)
        {
            found.Clear();
            int a = Cell(atX, size), b = Cell(atY, size), c = Cell(atZ, size);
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
        /// Leaves out points that have another one next to them, on the same floor and facing the same way.
        /// </summary>
        /// <param name="angles">Where each point faces, in degrees</param>
        /// <param name="isUpper">Is the point above the ground floor? Those have more space between them.</param>
        /// <param name="most">If there are still more than this, the upper floors lose more.</param>
        /// <returns>The numbers of the points to keep, in order</returns>
        public static List<int> Thin(float[] x, float[] y, float[] z, float[] angles, bool[] isUpper, int most)
        {
            const float GROUND_SPACE = 1f, UPPER_SPACE = 2f, LARGEST_SPACE = 10f;
            // Less than a storey, so floors never share a cell.
            const float HEIGHT = 1.5f;
            var taken = new HashSet<long>();
            var kept = new List<int>();
            for (float space = UPPER_SPACE; ; space *= 1.25f)
            {
                taken.Clear();
                kept.Clear();
                for (int i = 0; i < x.Length; i++)
                {
                    float width = isUpper[i] ? space : GROUND_SPACE;
                    int side = Cell(angles[i] + 45f, 90f) & 3;
                    // The ways a point can face, and the two kinds of points, are next to each other in the key.
                    if (taken.Add(Key(Cell(x[i], width), Cell(y[i], HEIGHT) * 8 + side + (isUpper[i] ? 4 : 0), Cell(z[i], width))))
                        kept.Add(i);
                }
                if (kept.Count <= most || space > LARGEST_SPACE)
                    return kept;
            }
        }
    }
}

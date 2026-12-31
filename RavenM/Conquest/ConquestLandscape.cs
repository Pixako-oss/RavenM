using System;
using System.Collections.Generic;

namespace RavenM.Conquest
{
    /// <summary>
    /// The land around the points. Each spot belongs to the closest point, or to the sea.
    /// </summary>
    public class ConquestLandscape
    {
        public const float WIDTH = 1.6f;
        public const byte SEA = 255;

        public readonly int Columns;
        public readonly int Rows;

        /// <summary>
        /// The index of the point that each spot belongs to, or `SEA`. Starts at the top left corner.
        /// </summary>
        public readonly byte[] Regions;

        private readonly uint seed;

        public ConquestLandscape(int seed, IList<ConquestPoint> points, int rows)
        {
            this.seed = (uint)seed;
            Rows = rows;
            Columns = (int)Math.Round(rows * WIDTH);
            Regions = new byte[Columns * Rows];

            // The bends are the same for the spots as for the points, so a point is always on its own land.
            var x = new float[points.Count];
            var y = new float[points.Count];
            for (int i = 0; i < points.Count; i++)
                Bend(points[i].X, points[i].Y, out x[i], out y[i]);
            float reach = 0.72f * (float)Math.Sqrt(WIDTH / points.Count);

            for (int row = 0; row < Rows; row++)
            {
                for (int column = 0; column < Columns; column++)
                {
                    float spotX = (column + 0.5f) / Rows;
                    float spotY = (row + 0.5f) / Rows;
                    Bend(spotX, spotY, out float bentX, out float bentY);

                    int closest = 0;
                    float distance = float.MaxValue;
                    for (int i = 0; i < x.Length; i++)
                    {
                        float dx = bentX - x[i], dy = bentY - y[i];
                        float square = dx * dx + dy * dy;
                        if (square < distance)
                        {
                            distance = square;
                            closest = i;
                        }
                    }

                    float edge = Math.Min(Math.Min(spotX, WIDTH - spotX), Math.Min(spotY, 1f - spotY));
                    float limit = reach * (0.62f + 0.6f * Noise(spotX * 6f, spotY * 6f, 3)) * Math.Min(1f, 0.35f + edge * 9f);
                    Regions[row * Columns + column] = distance < limit * limit ? (byte)closest : SEA;
                }
            }
        }

        private void Bend(float x, float y, out float bentX, out float bentY)
        {
            bentX = x + (Noise(x * 5f, y * 5f, 1) - 0.5f) * 0.1f + (Noise(x * 17f, y * 17f, 4) - 0.5f) * 0.03f;
            bentY = y + (Noise(x * 5f, y * 5f, 2) - 0.5f) * 0.1f + (Noise(x * 17f, y * 17f, 5) - 0.5f) * 0.03f;
        }

        /// <summary>
        /// Smooth random values from 0 to 1.
        /// </summary>
        public float Noise(float x, float y, uint layer)
        {
            int left = (int)Math.Floor(x), top = (int)Math.Floor(y);
            float u = x - left, v = y - top;
            u = u * u * (3f - 2f * u);
            v = v * v * (3f - 2f * v);
            float upper = Hash(left, top, layer) * (1f - u) + Hash(left + 1, top, layer) * u;
            float lower = Hash(left, top + 1, layer) * (1f - u) + Hash(left + 1, top + 1, layer) * u;
            return upper * (1f - v) + lower * v;
        }

        private float Hash(int x, int y, uint layer)
        {
            unchecked
            {
                uint hash = seed * 374761393u + layer * 2246822519u + (uint)x * 668265263u + (uint)y * 3266489917u;
                hash = (hash ^ (hash >> 15)) * 2246822519u;
                hash = (hash ^ (hash >> 13)) * 3266489917u;
                return ((hash ^ (hash >> 16)) & 0xffffff) / (float)0xffffff;
            }
        }

        /// <summary>
        /// How long the border between each two points is, in spots.
        /// </summary>
        public int[,] MeasureBorders(int count)
        {
            var borders = new int[count, count];
            void Compare(int a, int b)
            {
                if (a == b || a == SEA || b == SEA)
                    return;
                borders[a, b]++;
                borders[b, a]++;
            }

            for (int row = 0; row < Rows; row++)
            {
                for (int column = 0; column < Columns; column++)
                {
                    int index = row * Columns + column;
                    if (column + 1 < Columns)
                        Compare(Regions[index], Regions[index + 1]);
                    if (row + 1 < Rows)
                        Compare(Regions[index], Regions[index + Columns]);
                }
            }
            return borders;
        }
    }
}

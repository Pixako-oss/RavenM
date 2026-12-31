using System;
using System.Collections.Generic;

namespace RavenM.Cities
{
    /// <summary>
    /// A curved line through some spots, for rivers and coasts. Places along it go from 0 to 1.
    /// </summary>
    public class CityRiver
    {
        private readonly List<V3> path = new List<V3>();
        private readonly List<float> lengths = new List<float>();

        /// <param name="spots">X and Z of each spot</param>
        /// <param name="rounds">How often its corners are cut off</param>
        public CityRiver(float[] spots, int rounds = 2)
        {
            for (int i = 0; i + 1 < spots.Length; i += 2)
                path.Add(new V3(spots[i], 0f, spots[i + 1]));
            for (int round = 0; round < rounds; round++)
            {
                var smooth = new List<V3> { path[0] };
                for (int i = 0; i + 1 < path.Count; i++)
                {
                    smooth.Add(V3.Lerp(path[i], path[i + 1], 0.25f));
                    smooth.Add(V3.Lerp(path[i], path[i + 1], 0.75f));
                }
                smooth.Add(path[path.Count - 1]);
                path = smooth;
            }
            float length = 0f;
            for (int i = 0; i < path.Count; i++)
            {
                if (i > 0)
                    length += (path[i] - path[i - 1]).Length;
                lengths.Add(length);
            }
        }

        public float Distance(float x, float z)
        {
            float best = float.MaxValue;
            for (int i = 0; i + 1 < path.Count; i++)
                best = Math.Min(best, CityMath.DistanceToLine(x, z, path[i].X, path[i].Z, path[i + 1].X, path[i + 1].Z, out _));
            return best;
        }

        /// <summary>
        /// The place along the line that is next to a spot.
        /// </summary>
        public float Closest(float x, float z)
        {
            float best = float.MaxValue, place = 0f;
            for (int i = 0; i + 1 < path.Count; i++)
            {
                float distance = CityMath.DistanceToLine(x, z, path[i].X, path[i].Z, path[i + 1].X, path[i + 1].Z, out float along);
                if (distance >= best)
                    continue;
                best = distance;
                place = CityMath.Lerp(lengths[i], lengths[i + 1], along) / lengths[lengths.Count - 1];
            }
            return place;
        }

        /// <summary>
        /// The first place with this X.
        /// </summary>
        public float ClosestX(float x)
        {
            for (int i = 0; i + 1 < path.Count; i++)
            {
                if ((path[i].X - x) * (path[i + 1].X - x) <= 0f)
                    return Closest(x, CityMath.Lerp(path[i].Z, path[i + 1].Z, (x - path[i].X) / (path[i + 1].X - path[i].X + 1e-6f)));
            }
            return 0f;
        }

        public V3 At(float place) => Beside(place, 0f);

        /// <summary>
        /// A spot next to the line. Above 0 is on the right side, looking along it.
        /// </summary>
        public V3 Beside(float place, float away)
        {
            float length = CityMath.Clamp(place, 0f, 1f) * lengths[lengths.Count - 1];
            int i = 0;
            while (i + 2 < path.Count && lengths[i + 1] < length)
                i++;
            var spot = V3.Lerp(path[i], path[i + 1], (length - lengths[i]) / Math.Max(0.001f, lengths[i + 1] - lengths[i]));
            var way = (path[Math.Min(path.Count - 1, i + 2)] - path[Math.Max(0, i - 1)]).Normalized;
            return new V3(spot.X + way.Z * away, 0f, spot.Z - way.X * away);
        }

        /// <summary>
        /// Several spots next to the line, as X and Z of each.
        /// </summary>
        public float[] Beside(float from, float to, int parts, Func<float, float> away)
        {
            var spots = new float[(parts + 1) * 2];
            for (int i = 0; i <= parts; i++)
            {
                float place = CityMath.Lerp(from, to, i / (float)parts);
                var spot = Beside(place, away(place));
                spots[i * 2] = spot.X;
                spots[i * 2 + 1] = spot.Z;
            }
            return spots;
        }
    }
}

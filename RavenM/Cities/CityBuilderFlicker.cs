using System;
using System.Collections.Generic;
using System.Linq;

namespace RavenM.Cities
{
    /// <summary>
    /// Keeps things apart that lie almost on the same spot. The screen can't tell them apart from far away, so they would flicker.
    /// </summary>
    public partial class CityBuilder
    {
        private class Side
        {
            public CityMesh Mesh;
            public int First;
            public int Surface;
            public float Size;
            public V3 Normal, Right, Up;
            public float Out, Left, End, Bottom, Top;
        }

        private readonly List<Side> walls = new List<Side>();

        /// <summary>
        /// Moves the smaller one of two upright faces away from the larger one, until there is enough space between them.
        /// </summary>
        private void Separate()
        {
            const float GAP = 0.12f, SAME = 0.04f, CELL = 8f, LARGEST = 250f;
            var near = new Dictionary<long, List<Side>>();
            // Faces that were added first stay first if they have the same size, so that everyone gets the same map.
            foreach (var wall in walls.Select((x, i) => new { x, i }).OrderByDescending(w => w.x.Size).ThenBy(w => w.i).Select(w => w.x))
            {
                var spots = wall.Mesh.Vertices;
                V3 a = spots[wall.First], b = spots[wall.First + 1], c = spots[wall.First + 2], d = spots[wall.First + 3];
                wall.Normal = wall.Mesh.Normals[wall.First];
                wall.Right = V3.Cross(new V3(0f, 1f, 0f), wall.Normal).Normalized;
                wall.Up = V3.Cross(wall.Normal, wall.Right);
                wall.Left = Math.Min(Math.Min(V3.Dot(a, wall.Right), V3.Dot(b, wall.Right)), Math.Min(V3.Dot(c, wall.Right), V3.Dot(d, wall.Right)));
                wall.End = Math.Max(Math.Max(V3.Dot(a, wall.Right), V3.Dot(b, wall.Right)), Math.Max(V3.Dot(c, wall.Right), V3.Dot(d, wall.Right)));
                wall.Bottom = Math.Min(Math.Min(V3.Dot(a, wall.Up), V3.Dot(b, wall.Up)), Math.Min(V3.Dot(c, wall.Up), V3.Dot(d, wall.Up)));
                wall.Top = Math.Max(Math.Max(V3.Dot(a, wall.Up), V3.Dot(b, wall.Up)), Math.Max(V3.Dot(c, wall.Up), V3.Dot(d, wall.Up)));
                wall.Out = V3.Dot((a + b + c + d) * 0.25f, wall.Normal);
                if (wall.End - wall.Left > LARGEST)
                    continue;

                float before = wall.Out;
                int from = Column(Math.Min(Math.Min(a.X, b.X), Math.Min(c.X, d.X))), to = Column(Math.Max(Math.Max(a.X, b.X), Math.Max(c.X, d.X)));
                int front = Column(Math.Min(Math.Min(a.Z, b.Z), Math.Min(c.Z, d.Z))), back = Column(Math.Max(Math.Max(a.Z, b.Z), Math.Max(c.Z, d.Z)));
                // What is further back has to be looked at first, because each one can move this further out.
                var others = new List<Side>();
                for (int row = front; row <= back; row++)
                {
                    for (int column = from; column <= to; column++)
                    {
                        long key = row * 100000L + column;
                        if (!near.TryGetValue(key, out var here))
                            near[key] = here = new List<Side>();
                        foreach (var other in here)
                        {
                            if (Math.Abs(other.Out - before) < 1f && V3.Dot(other.Normal, wall.Normal) > 0.9995f
                                && (wall.Surface != other.Surface || wall.Surface < PALETTE_OFFSET) && Overlap(other, wall))
                                others.Add(other);
                        }
                        here.Add(wall);
                    }
                }
                foreach (var other in others.OrderBy(x => x.Out))
                {
                    // Those that started in front of it are still in front of it.
                    float ahead = wall.Out - other.Out, gap = wall.Surface == other.Surface ? SAME : GAP;
                    if (ahead > -0.005f && ahead < gap)
                        wall.Out = other.Out + gap;
                }
                if (wall.Out == before)
                    continue;
                var move = wall.Normal * (wall.Out - before);
                for (int i = 0; i < 4; i++)
                    spots[wall.First + i] += move;
            }
            walls.Clear();

            int Column(float at) => (int)Math.Floor(at / CELL);

            bool Overlap(Side one, Side two)
            {
                float wide = Math.Min(one.End, two.End) - Math.Max(one.Left, two.Left), high = Math.Min(one.Top, two.Top) - Math.Max(one.Bottom, two.Bottom);
                return wide > 0.03f && high > 0.03f && wide * high > 0.02f;
            }
        }
    }
}

using System;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Small things that many of the city layouts need.
    /// </summary>
    internal static partial class Shared
    {
        public static float Away(float x, float z, float cx, float cz) => (float)Math.Sqrt((x - cx) * (x - cx) + (z - cz) * (z - cz));

        public static bool In(float x, float z, float cx, float cz, float halfX, float halfZ) => Math.Abs(x - cx) < halfX && Math.Abs(z - cz) < halfZ;

        /// <summary>A round hill that is flat on top</summary>
        public static float Hill(float x, float z, float cx, float cz, float flat, float reach, float high) => high * (1f - CityMath.Smooth(flat, reach, Away(x, z, cx, cz)));

        /// <summary>The spots of a road that is a closed ring</summary>
        public static float[] Circle(float cx, float cz, float radiusX, float radiusZ = 0f, int parts = 24)
        {
            var spots = new float[parts * 2 + 2];
            for (int i = 0; i <= parts; i++)
            {
                spots[i * 2] = cx + CityMath.Sin(i * 360f / parts) * radiusX;
                spots[i * 2 + 1] = cz + CityMath.Cos(i * 360f / parts) * (radiusZ > 0f ? radiusZ : radiusX);
            }
            return spots;
        }

        /// <summary>The spots of a road that winds up a hill</summary>
        public static float[] Spiral(float cx, float cz, float outer, float inner, float start, float turn, float power = 0.9f)
        {
            int parts = (int)(Math.Abs(turn) / 21f);
            var spots = new float[parts * 2 + 2];
            for (int i = 0; i <= parts; i++)
            {
                float t = i / (float)parts, angle = start + turn * t, radius = CityMath.Lerp(outer, inner, (float)Math.Pow(t, power));
                spots[i * 2] = cx + CityMath.Sin(angle) * radius;
                spots[i * 2 + 1] = cz + CityMath.Cos(angle) * radius;
            }
            return spots;
        }

        /// <summary>A passenger plane on its wheels. The nose is at the front.</summary>
        public static void Airliner(CityBuilder b, float x, float z, float yaw, int color, float size = 1f)
        {
            int white = b.Paint(0xF1F2F0), tail = b.Paint(color), glass = b.Paint(0x35424C), grey = b.Paint(0xB9BEC1), dark = b.Paint(0x2E3032);
            b.OnGround(x, z, yaw, () =>
            {
                float r = 1.9f * size, y = 3.4f * size;
                V3 At(float side, float up, float along) => new V3(side * size, up * size, along * size);
                for (int i = 0; i < 3; i++)
                    b.At(0f, y, 0f, 0f, () => b.Beam(At(0f, 0f, -13f), At(0f, 0f, 11f), r * (i == 0 ? 2f : i == 1 ? 1.5f : 1f), r * (i == 0 ? 1f : i == 1 ? 1.6f : 1.96f), white, i == 1));
                b.Beam(At(0f, 3.4f, -13f), At(0f, 3f, -16.4f), r * 1.3f, r * 1.3f, white, false);
                b.Beam(At(0f, 3.4f, 11f), At(0f, 4.4f, 17f), r * 1.1f, r * 1.1f, white, false);
                b.Box(0f, 3.9f * size, -14.6f * size, r * 1.34f, 0.6f * size, 1.4f * size, glass, -1, 0f, false);
                for (int i = 0; i < 12; i++)
                    b.Box(0f, 3.6f * size, (-10.5f + i * 1.8f) * size, r * 2.03f, 0.5f * size, 0.6f * size, glass, -1, 0f, false);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Beam(At(side * 1f, 2.6f, -1f), At(side * 14f, 3.6f, 5f), 4.2f * size, 0.4f * size, grey);
                    b.Beam(At(side * 0.4f, 4.6f, 14.6f), At(side * 5.6f, 5f, 17f), 2.2f * size, 0.25f * size, grey, false);
                    b.Beam(At(side * 5f, 1.8f, -2f), At(side * 5f, 1.8f, 2f), 1.5f * size, 1.5f * size, tail, false);
                    b.Box(side * 2.4f * size, -0.1f, 2f * size, 0.5f * size, 2.8f * size, 1.2f * size, dark, -1, 0f, false);
                }
                b.Box(0f, -0.1f, -11f * size, 0.5f * size, 2.4f * size, 0.9f * size, dark, -1, 0f, false);
                b.Beam(At(0f, 4.6f, 13.6f), At(0f, 10.4f, 17.6f), 0.4f * size, 3.4f * size, tail, false);
            });
            b.Reserve(x, z, 30f * size, 36f * size, yaw);
        }
    }
}

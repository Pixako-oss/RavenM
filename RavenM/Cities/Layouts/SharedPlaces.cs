using System;

namespace RavenM.Cities.Layouts
{
    internal static partial class Shared
    {
        /// <summary>
        /// Mountains far outside the map, from one direction to the other. With `snow` above a part of their height.
        /// </summary>
        public static void Peaks(CityBuilder b, float from, float to, float away, float height, int rock, int snow = -1, float line = 0.55f)
        {
            int count = Math.Max(2, (int)((to - from) * away / 8500f));
            for (int i = 0; i <= count; i++)
            {
                for (int row = 0; row < 2; row++)
                {
                    float angle = CityMath.Lerp(from, to, (i + (row == 0 ? 0f : 0.5f)) / count) + b.Random.Range(-2f, 2f), far = away * (row == 0 ? 1f : 0.86f);
                    float high = height * (row == 0 ? 1f : 0.55f) * b.Random.Range(0.62f, 1f) * (i == 0 || i == count ? 0.6f : 1f), wide = Math.Min(high * b.Random.Range(1.3f, 1.8f), (far - 480f) / 1.15f);
                    float x = CityMath.Sin(angle) * far, z = CityMath.Cos(angle) * far, yaw = b.Random.Range(0f, 360f);
                    b.At(x, -30f, z, yaw, () =>
                    {
                        float top = high + 30f, foot = 0f;
                        // Ridges that run down from the top
                        for (int k = 0; k < 5; k++)
                        {
                            float turn = k * 72f + b.Random.Range(-18f, 18f), less = b.Random.Range(0.4f, 0.72f);
                            b.Round(CityMath.Sin(turn) * wide * 0.42f, foot, CityMath.Cos(turn) * wide * 0.42f, 5, rock, false, wide * 0.72f, 0f, wide * 0.26f, top * less * 0.6f, 0.5f, top * less);
                        }
                        // Lower tops around the highest one
                        for (int k = 0; k < 4; k++)
                        {
                            float turn = k * 90f + b.Random.Range(-30f, 30f), aside = wide * b.Random.Range(0.14f, 0.34f), less = b.Random.Range(0.66f, 0.9f) * (1f - aside / wide);
                            b.Round(CityMath.Sin(turn) * aside, foot, CityMath.Cos(turn) * aside, 5, rock, false, wide * 0.8f, 0f, wide * 0.3f, top * less * 0.55f, 0.5f, top * less);
                            if (snow != -1 && row == 0 && less > line + 0.06f)
                                b.Round(CityMath.Sin(turn) * aside, foot, CityMath.Cos(turn) * aside, 5, snow, false, wide * 0.3f * (1f - (line - less * 0.55f) / (less * 0.45f)) + 0.8f, top * line, 0.6f, top * less + 0.8f);
                        }
                        if (snow == -1 || row == 1)
                        {
                            b.Round(0f, foot, 0f, 7, rock, false, wide, 0f, wide * 0.46f, top * 0.5f, 1f, top);
                            return;
                        }
                        float at = wide * 0.46f * (1f - (line - 0.5f) * 2f);
                        b.Round(0f, foot, 0f, 7, rock, false, wide, 0f, wide * 0.46f, top * 0.5f, at, top * line);
                        b.Round(0f, foot, 0f, 7, snow, false, at, top * line, at * 0.5f, top * (0.52f + line * 0.48f), 1f, top);
                    });
                }
            }
        }

        /// <summary>
        /// A stately house with arches along the street, and closed balconies of wood above them when `wood` is given
        /// </summary>
        public static void Arcades(CityBuilder b, float x, float z, float yaw, float width, float depth, float height, int wall, int plain, int trim, int roof, int wood = -1, bool hasClock = false)
        {
            b.Landmark(x, z, yaw, width + 1f, depth + 1f, () =>
            {
                const float WALK = 4f;
                int dark = b.Paint(0x35302C), pale = b.Paint(0xF4F0E4);
                float front = -depth / 2f;
                b.Hall(0f, -1f, WALK / 2f, width, height + 1f, depth - WALK, wall, roof);
                b.Box(0f, 5.2f, front + WALK / 2f, width, height - 5.2f, WALK, wall, roof);
                int arches = Math.Max(3, (int)(width / 4.6f) | 1);
                float step = width / arches;
                for (int i = 0; i <= arches; i++)
                    b.Box(-width / 2f + i * step + (i == 0 ? 0.45f : i == arches ? -0.45f : 0f), -0.5f, front + 0.5f, 0.9f, 5.8f, 0.9f, trim);
                for (int i = 0; i < arches; i++)
                {
                    float along = -width / 2f + (i + 0.5f) * step;
                    b.Arch(along, 3.1f, front + 0.5f, step / 2f - 0.5f, Math.Min(2f, step / 2f - 0.3f), 0.4f, 0.8f, trim, 0f, 8, false);
                    if (wood != -1 && i % 2 == 1)
                    {
                        b.Box(along, 6.2f, front - 0.7f, step * 0.8f, 3.4f, 1.5f, wood);
                        b.Box(along, 7.5f, front - 1.47f, step * 0.7f, 1.2f, 0.08f, dark, -1, 0f, false);
                        for (int k = 0; k < 4; k++)
                            b.Box(along - step * 0.35f + k * step * 0.7f / 3f, 7.4f, front - 1.5f, 0.12f, 1.4f, 0.1f, wood, -1, 0f, false);
                        b.Taper(along, 9.6f, front - 0.7f, step * 0.9f, 1.8f, 0.6f, step * 0.7f, 0.9f, wood, -1, 0f, false);
                    }
                }
                foreach (float y in new[] { 5.2f, height - 0.3f })
                    b.Box(0f, y, 0f, width + 0.8f, 0.6f, depth + 0.8f, trim, -1, 0f, false);
                for (int i = 0; i <= arches; i++)
                    b.Box(-width / 2f + i * step, height + 0.2f, front + 0.1f, 0.5f, 1.2f, 0.5f, trim, -1, 0f, false);
                b.Box(0f, height + 0.3f, front + 0.1f, width, 0.5f, 0.3f, trim, -1, 0f, false);
                if (!hasClock)
                    return;
                b.Box(0f, height - 0.2f, front + 2.4f, 5f, 6f, 4.4f, plain);
                b.Gable(0f, height + 5.8f, front + 2.4f, 5.4f, 4.8f, 1.8f, trim, plain, 90f);
                b.Disc(0f, height + 3.2f, front + 0.16f, 1.7f, dark, 18);
                b.Disc(0f, height + 3.2f, front + 0.1f, 1.5f, pale, 18);
                b.Box(0f, height + 3.1f, front + 0.04f, 0.14f, 1.2f, 0.06f, dark, -1, 0f, false);
                b.Box(0.4f, height + 3.05f, front + 0.04f, 0.9f, 0.14f, 0.06f, dark, -1, 0f, false);
            });
        }

        /// <summary>A large flag on a pole. `colors` are its bands, from the top, or from the pole when `isUpright`.</summary>
        public static void Flag(CityBuilder b, float x, float z, float yaw, float height, bool isUpright, params int[] colors)
        {
            int pole = b.Paint(0xD9DBDA);
            b.OnGround(x, z, yaw, () =>
            {
                float wide = height * 0.34f, high = height * 0.22f;
                b.Box(0f, -0.4f, 0f, 2.4f, 1f, 2.4f, b.Concrete(0xB9B6AC));
                b.Cylinder(0f, 0f, 0f, 0.1f + height * 0.006f, height, pole, 8);
                b.Dome(0f, height, 0f, 0.3f, 0.5f, b.Paint(0xD9A93A), 8, false);
                const int WAVES = 6;
                for (int i = 0; i < WAVES; i++)
                {
                    float from = (float)i / WAVES, to = (i + 1f) / WAVES;
                    float Wave(float t) => CityMath.Sin(t * 430f) * wide * 0.05f * t;
                    for (int k = 0; k < colors.Length; k++)
                    {
                        if (isUpright && (int)(from * colors.Length + 0.01f) != k)
                            continue;
                        float top = isUpright ? 0f : high * k / colors.Length, low = isUpright ? high : high * (k + 1) / colors.Length;
                        b.Beam(new V3(0.2f + from * wide, height - 0.4f - (top + low) / 2f - from * 0.4f, Wave(from)), new V3(0.2f + to * wide, height - 0.4f - (top + low) / 2f - to * 0.4f, Wave(to)), 0.07f, low - top, b.Paint(colors[k]), false);
                    }
                }
            });
            b.Reserve(x, z, 3f, 3f);
        }

        /// <summary>An articulated bus for the large avenues</summary>
        public static void LongBus(CityBuilder b, float x, float z, float yaw, int color)
        {
            int paint = b.Paint(color), glass = b.Paint(0x35424C), dark = b.Paint(0x2E3032);
            b.AlongGround(x, z, yaw, () =>
            {
                foreach (float part in new[] { -4.6f, 4.6f })
                {
                    b.Box(0f, 0.5f, part, 2.6f, 2.7f, 8.4f, paint);
                    b.Box(0f, 1.6f, part, 2.66f, 1.1f, 7.8f, glass, -1, 0f, false);
                    b.Box(0f, 3.2f, part, 1.8f, 0.3f, 3f, paint, -1, 0f, false);
                    foreach (float side in new[] { -1.1f, 1.1f })
                        foreach (float along in new[] { -2.4f, 2.6f })
                            b.Box(side, -0.05f, part + along, 0.4f, 1f, 1f, dark, -1, 0f, false);
                }
                b.Box(0f, 0.6f, 0f, 2.3f, 2.4f, 1.6f, dark, -1, 0f, false);
                b.Box(0f, 1.3f, -8.82f, 2.3f, 1.5f, 0.08f, glass, -1, 0f, false);
            });
            b.MarkProp(x, z, 3f, 19f, yaw);
        }
    }
}

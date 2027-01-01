using System;
using System.Collections.Generic;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// The three buildings of Paris that everyone looks at from close up.
    /// </summary>
    public static partial class Paris
    {
        #region Eiffel Tower

        // Heights, then how far the outer edge is from the middle, and how thick a leg is there. Measured on the real one.
        private static readonly float[] TOWER_HEIGHTS = { 0f, 6f, 12f, 18f, 23.5f, 30f, 37f, 46f };
        private static readonly float[] TOWER_EDGES = { 25f, 21.7f, 18.8f, 16.2f, 14.1f, 11.8f, 9.8f, 7.8f };
        private static readonly float[] TOWER_LEGS = { 9.6f, 8.7f, 7.8f, 7f, 6.3f, 5.6f, 5f, 4.4f };

        /// <summary>
        /// Four legs of crossed iron that become one high above the point. There is no way up.
        /// </summary>
        internal static void Tower(CityBuilder b, float x, float z, float yaw, float size = 1f)
        {
            var s = new Sized { Builder = b, Size = size };
            int light = b.Paint(0xA48560), iron = b.Paint(0x92744F), dark = b.Paint(0x75593B), stone = b.Material(CityTexture.Stone, 0xCFC4AC, 0, 2.4f);
            b.OnGround(x, z, yaw, () =>
            {
                for (int corner = 0; corner < 4; corner++)
                {
                    float sx = corner % 2 == 0 ? 1f : -1f, sz = corner < 2 ? 1f : -1f;
                    // Four blocks of stone carry each leg.
                    foreach (float px in new[] { -1f, 1f })
                    {
                        foreach (float pz in new[] { -1f, 1f })
                            s.Taper(sx * (20.2f + px * 4.8f), -1f, sz * (20.2f + pz * 4.8f), 3.6f, 3.6f, 3f, 2.4f, 2.4f, stone);
                    }
                    for (int i = 0; i + 1 < TOWER_HEIGHTS.Length; i++)
                    {
                        float y0 = TOWER_HEIGHTS[i] + 1.4f, y1 = TOWER_HEIGHTS[i + 1] + 1.4f;
                        float out0 = TOWER_EDGES[i], out1 = TOWER_EDGES[i + 1], in0 = out0 - TOWER_LEGS[i], in1 = out1 - TOWER_LEGS[i + 1];
                        // The corners of the leg, going around it
                        V3 Low(int k) => new V3(sx * (k == 0 || k == 3 ? out0 : in0), y0, sz * (k < 2 ? out0 : in0));
                        V3 High(int k) => new V3(sx * (k == 0 || k == 3 ? out1 : in1), y1, sz * (k < 2 ? out1 : in1));
                        for (int k = 0; k < 4; k++)
                        {
                            V3 a = Low(k), c = High(k), a2 = Low((k + 1) % 4), c2 = High((k + 1) % 4);
                            float thick = i < 4 ? 0.95f : 0.7f;
                            s.Beam(a, c, thick, thick, light, i == 0);
                            Lattice(s, a, a2, c, c2, i < 4 ? 0.34f : 0.26f, iron, dark);
                        }
                    }
                }

                // One tower from here on
                const int PARTS = 13;
                float Edge(float t) => CityMath.Lerp(6.4f, 1.7f, (float)Math.Sqrt(t) * 0.55f + t * 0.45f);
                for (int i = 0; i < PARTS; i++)
                {
                    float t0 = i / (float)PARTS, t1 = (i + 1f) / PARTS, y0 = 47.4f + 63f * t0, y1 = 47.4f + 63f * t1, e0 = Edge(t0), e1 = Edge(t1);
                    for (int side = 0; side < 4; side++)
                    {
                        s.At(0f, 0f, 0f, side * 90f, () =>
                        {
                            V3 a = new V3(-e0, y0, -e0), a2 = new V3(e0, y0, -e0), c = new V3(-e1, y1, -e1), c2 = new V3(e1, y1, -e1);
                            s.Beam(a, c, 0.62f, 0.62f, light, false);
                            // There are two posts in the middle up to a third of the way.
                            if (i < 5)
                            {
                                float gap0 = e0 * (0.24f - i * 0.05f), gap1 = e1 * (0.24f - (i + 1) * 0.05f);
                                V3 m = new V3(-gap0, y0, -e0), m2 = new V3(gap0, y0, -e0), n = new V3(-gap1, y1, -e1), n2 = new V3(gap1, y1, -e1);
                                s.Beam(m, n, 0.4f, 0.4f, light, false);
                                s.Beam(m2, n2, 0.4f, 0.4f, light, false);
                                Lattice(s, a, m, c, n, 0.22f, iron, dark);
                                Lattice(s, m2, a2, n2, c2, 0.22f, iron, dark);
                            }
                            else
                            {
                                Lattice(s, a, a2, c, c2, 0.24f, iron, dark);
                            }
                        });
                    }
                }

                for (int side = 0; side < 4; side++)
                {
                    s.At(0f, 0f, 0f, side * 90f, () =>
                    {
                        // The large arch between the legs, with its bars like rays
                        const int RAYS = 26;
                        V3 On(float t, float grow)
                        {
                            float angle = 180f * t, y = 5.5f + CityMath.Sin(angle) * (13.6f + grow);
                            // It leans like the legs do.
                            return new V3(-CityMath.Cos(angle) * (13.4f + grow), y, -24.4f + y * 0.46f);
                        }
                        for (int i = 0; i < RAYS; i++)
                        {
                            float t0 = i / (float)RAYS, t1 = (i + 1f) / RAYS;
                            s.Beam(On(t0, 0f), On(t1, 0f), 0.7f, 0.45f, light, false);
                            s.Beam(On(t0, 2f), On(t1, 2f), 0.5f, 0.4f, light, false);
                            s.Beam(On(t0, 0f), On(t1, 2f), 0.18f, 0.18f, dark, false);
                            s.Beam(On(t0, 2f), On(t1, 0f), 0.18f, 0.18f, dark, false);
                        }
                        // The girder below the first floor, and the names on the edge
                        s.Box(0f, 21.6f, -15.2f, 30.6f, 0.5f, 0.6f, light, -1, 0f, false);
                        s.Box(0f, 24.5f, -15.2f, 30.6f, 0.5f, 0.6f, light, -1, 0f, false);
                        for (float along = -15f; along < 14.9f; along += 2f)
                        {
                            s.Beam(new V3(along, 22f, -15.2f), new V3(along + 2f, 24.6f, -15.2f), 0.22f, 0.22f, iron, false);
                            s.Beam(new V3(along + 2f, 22f, -15.2f), new V3(along, 24.6f, -15.2f), 0.22f, 0.22f, iron, false);
                        }
                        s.Box(0f, 25f, -16.2f, 33.4f, 1.3f, 0.5f, iron, -1, 0f, false);
                        for (float along = -16f; along < 16.2f; along += 1.6f)
                        {
                            s.Box(along, 23.7f, -15.9f, 0.3f, 1.4f, 0.9f, dark, -1, 0f, false);
                            s.Box(along, 26.3f, -16.3f, 0.16f, 3f, 0.16f, light, -1, 0f, false);
                        }
                        s.Box(0f, 27.4f, -16.3f, 33f, 0.12f, 0.12f, light, -1, 0f, false);
                        s.Box(0f, 29.2f, -16f, 33.4f, 0.4f, 1.6f, iron, -1, 0f, false);
                        s.Box(0f, 26.5f, -11.4f, 17f, 2.7f, 3.4f, b.Paint(0x6E3B30), dark, 0f, false);
                        // The second floor
                        s.Box(0f, 45.6f, -8.4f, 17f, 0.5f, 0.5f, light, -1, 0f, false);
                        s.Box(0f, 47f, -9.1f, 18.8f, 1f, 0.4f, iron, -1, 0f, false);
                        for (float along = -9f; along < 9.1f; along += 1.2f)
                        {
                            s.Box(along, 45.9f, -8.8f, 0.24f, 1.2f, 0.7f, dark, -1, 0f, false);
                            s.Box(along, 48f, -9.1f, 0.12f, 1.5f, 0.12f, light, -1, 0f, false);
                        }
                        s.Box(0f, 49.4f, -9.1f, 18.6f, 0.15f, 0.15f, light, -1, 0f, false);
                    });
                }
                // The first floor is open in the middle.
                foreach (float side in new[] { -1f, 1f })
                {
                    s.Box(0f, 25.7f, side * 11.4f, 32.8f, 0.6f, 10f, dark);
                    s.Box(side * 11.4f, 25.7f, 0f, 10f, 0.6f, 12.8f, dark);
                }
                s.Box(0f, 47.2f, 0f, 18.4f, 0.6f, 18.4f, dark);
                s.Box(0f, 47.8f, 0f, 9f, 3f, 9f, iron, dark, 0f, false);
                // The top with its cabin and antennas
                s.Taper(0f, 109f, 0f, 3.4f, 3.4f, 1.6f, 6.6f, 6.6f, iron, -1, 0f, false);
                s.Box(0f, 110.6f, 0f, 6.8f, 2.4f, 6.8f, light, dark, 0f, false);
                s.Box(0f, 111.3f, 0f, 6.9f, 0.9f, 6.9f, b.Paint(0x3C4A50), -1, 0f, false);
                s.Box(0f, 113f, 0f, 4.6f, 2f, 4.6f, iron, dark, 0f, false);
                s.Dome(0f, 115f, 0f, 2f, 2.4f, light, 10, false);
                s.Round(0f, 117f, 0f, 8, iron, false, 0.9f, 0f, 0.8f, 2f, 1.3f, 2f, 1.3f, 2.6f, 0.4f, 2.6f, 0.35f, 7f, 0.16f, 7f, 0.12f, 14f);
                foreach (float side in new[] { -2.6f, 2.6f })
                    s.Box(side, 113f, side * 0.6f, 0.14f, 5f, 0.14f, iron, -1, 0f, false);
            });
            // The legs. Everyone can go below them.
            foreach (float side in new[] { -20f * size, 20f * size })
            {
                foreach (float end in new[] { -20f * size, 20f * size })
                    b.Reserve(x + side * CityMath.Cos(yaw) + end * CityMath.Sin(yaw), z - side * CityMath.Sin(yaw) + end * CityMath.Cos(yaw), 13f * size, 13f * size, yaw);
            }
        }

        /// <summary>
        /// Crossed bars between two posts, with a bar at the bottom.
        /// </summary>
        private static void Lattice(Sized s, V3 low, V3 low2, V3 high, V3 high2, float thick, int bars, int dark)
        {
            s.Beam(low, low2, thick * 1.2f, thick * 1.2f, bars, false);
            V3 middle = V3.Lerp(low, high, 0.5f), middle2 = V3.Lerp(low2, high2, 0.5f);
            s.Beam(low, high2, thick, thick, bars, false);
            s.Beam(low2, high, thick, thick, bars, false);
            s.Beam(middle, middle2, thick * 0.7f, thick * 0.7f, dark, false);
            // The smaller crosses inside of the large one
            V3 center = V3.Lerp(low, low2, 0.5f), centerUp = V3.Lerp(high, high2, 0.5f);
            s.Beam(middle, center, thick * 0.6f, thick * 0.6f, dark, false);
            s.Beam(middle2, center, thick * 0.6f, thick * 0.6f, dark, false);
            s.Beam(middle, centerUp, thick * 0.6f, thick * 0.6f, dark, false);
            s.Beam(middle2, centerUp, thick * 0.6f, thick * 0.6f, dark, false);
        }

        /// <summary>
        /// Builds the same shapes smaller or larger, for the copy of the tower in Las Vegas.
        /// </summary>
        private class Sized
        {
            public CityBuilder Builder;
            public float Size;

            public void At(float x, float y, float z, float yaw, Action build) => Builder.At(x * Size, y * Size, z * Size, yaw, build);

            public void Box(float x, float y, float z, float width, float height, float depth, int surface, int top = -1, float yaw = 0f, bool solid = true) =>
                Builder.Box(x * Size, y * Size, z * Size, width * Size, height * Size, depth * Size, surface, top, yaw, solid);

            public void Beam(V3 from, V3 to, float width, float height, int surface, bool solid = true) => Builder.Beam(from * Size, to * Size, width * Size, height * Size, surface, solid);

            public void Taper(float x, float y, float z, float width, float depth, float height, float topWidth, float topDepth, int surface, int top = -1, float yaw = 0f, bool solid = true) =>
                Builder.Taper(x * Size, y * Size, z * Size, width * Size, depth * Size, height * Size, topWidth * Size, topDepth * Size, surface, top, yaw, solid);

            public void Dome(float x, float y, float z, float radius, float height, int surface, int sides, bool solid) => Builder.Dome(x * Size, y * Size, z * Size, radius * Size, height * Size, surface, sides, solid);

            public void Round(float x, float y, float z, int sides, int surface, bool solid, params float[] profile)
            {
                var shape = new float[profile.Length];
                for (int i = 0; i < profile.Length; i++)
                    shape[i] = profile[i] * Size;
                Builder.Round(x * Size, y * Size, z * Size, sides, surface, solid, shape);
            }
        }

        #endregion

        #region Notre-Dame

        /// <summary>
        /// An arch with a tip, standing on the ground of the current spot.
        /// </summary>
        private static void Pointed(CityBuilder b, float x, float y, float z, float half, float straight, float rise, float thick, float deep, int surface)
        {
            const int PARTS = 6;
            foreach (float side in new[] { -1f, 1f })
            {
                if (straight > 0f)
                    b.Box(x + side * half, y, z, thick, straight, deep, surface, -1, 0f, false);
                for (int i = 0; i < PARTS; i++)
                    b.Beam(On(i / (float)PARTS), On((i + 1f) / PARTS), deep, thick, surface, false);

                V3 On(float t) => new V3(x + side * half * (1f - (1f - CityMath.Cos(t * 60f)) * 2f), y + straight + rise * CityMath.Sin(t * 60f) / CityMath.Sin(60f), z);
            }
        }

        /// <summary>
        /// The flat area inside such an arch.
        /// </summary>
        private static void PointedPane(CityBuilder b, float x, float y, float z, float half, float straight, float rise, int surface)
        {
            if (straight > 0f)
                b.Panel(new V3(x - half, y, z), new V3(x - half, y + straight, z), new V3(x + half, y + straight, z), new V3(x + half, y, z), surface);
            const int PARTS = 5;
            for (int i = 0; i < PARTS; i++)
            {
                float a = i / (float)PARTS, c = (i + 1f) / PARTS;
                float wa = half * (1f - (1f - CityMath.Cos(a * 60f)) * 2f), wc = half * (1f - (1f - CityMath.Cos(c * 60f)) * 2f);
                float ya = y + straight + rise * CityMath.Sin(a * 60f) / CityMath.Sin(60f), yc = y + straight + rise * CityMath.Sin(c * 60f) / CityMath.Sin(60f);
                b.Panel(new V3(x - wa, ya, z), new V3(x - wc, yc, z), new V3(x + wc, yc, z), new V3(x + wa, ya, z), surface);
            }
        }

        private static void Rose(CityBuilder b, float x, float y, float z, float radius, int stone, int glass, int warm, int spokes)
        {
            b.Disc(x, y, z, radius, glass, 24);
            b.Disc(x, y, z - 0.03f, radius * 0.36f, warm, 16);
            for (int i = 0; i < 24; i++)
            {
                V3 On(float angle, float r) => new V3(x + CityMath.Sin(angle) * r, y + CityMath.Cos(angle) * r, z - 0.12f);
                float a = i * 15f, c = a + 15f;
                b.Beam(On(a, radius), On(c, radius), 0.5f, 0.34f, stone, false);
                b.Beam(On(a, radius * 1.16f), On(c, radius * 1.16f), 0.3f, 0.2f, stone, false);
                if (i % 2 == 0)
                    b.Beam(On(a, radius * 0.36f), On(c + 15f, radius * 0.36f), 0.24f, 0.14f, stone, false);
            }
            for (int i = 0; i < spokes; i++)
            {
                float a = 360f * i / spokes;
                V3 On(float angle, float r) => new V3(x + CityMath.Sin(angle) * r, y + CityMath.Cos(angle) * r, z - 0.1f);
                b.Beam(On(a, radius * 0.1f), On(a, radius * 0.98f), 0.16f, 0.1f, stone, false);
                b.Beam(On(a, radius * 0.78f), On(a + 180f / spokes, radius * 0.95f), 0.14f, 0.09f, stone, false);
                b.Beam(On(a + 360f / spokes, radius * 0.78f), On(a + 180f / spokes, radius * 0.95f), 0.14f, 0.09f, stone, false);
            }
        }

        private static void Railing(CityBuilder b, float x, float y, float z, float length, int stone)
        {
            b.Box(x, y, z, length, 0.18f, 0.35f, stone, -1, 0f, false);
            b.Box(x, y + 0.75f, z, length, 0.16f, 0.35f, stone, -1, 0f, false);
            for (float along = -length / 2f + 0.25f; along < length / 2f; along += 0.62f)
                b.Box(x + along, y + 0.18f, z, 0.16f, 0.58f, 0.16f, stone, -1, 0f, false);
        }

        private static void Pinnacle(CityBuilder b, float x, float y, float z, float size, int stone)
        {
            b.Box(x, y, z, size, size * 1.4f, size, stone, -1, 0f, false);
            b.Taper(x, y + size * 1.4f, z, size * 1.2f, size * 1.2f, size * 2.6f, 0f, 0f, stone, -1, 0f, false);
        }

        /// <summary>
        /// The cathedral on the island. Its doors in front and at the sides are open.
        /// </summary>
        private static void Cathedral(CityBuilder b, float x, float z, int stone, int slate)
        {
            float ground = b.Plaza(x, z, 25f, 50f, ISLAND_YAW);
            int wall = b.Material(CityTexture.Stone, 0xDACDB0, 0, 2.6f), trim = b.Paint(0xD8CAAC), shade = b.Paint(0xB5A888), figure = b.Paint(0xC6B898);
            int glass = b.Paint(0x2C3650), warm = b.Paint(0x7B4B86), wood = b.Paint(0x4A2F20), black = b.Paint(0x23242A), lead = b.Paint(0x7F8B94);
            b.At(x, ground, z, ISLAND_YAW, () =>
            {
                const float F = -22.4f;
                Front(F);

                // The tall walls of the nave stand on pillars, and the lower ones are further out.
                foreach (float side in new[] { -1f, 1f })
                {
                    float s = side;
                    b.Box(s * 5.6f, 6.4f, -7.7f, 0.9f, 9f, 15.6f, wall);
                    b.Box(s * 5.6f, 6.4f, 12f, 0.9f, 9f, 9f, wall);
                    foreach (float along in new[] { -13.4f, -9.4f, -5.4f, -1.4f, 8.4f, 12.4f })
                    {
                        b.Cylinder(s * 5.6f, 0f, along, 0.55f, 6.4f, trim, 10);
                        b.Box(s * 5.6f, 5.7f, along, 1.5f, 0.7f, 1.5f, trim, -1, 0f, false);
                    }
                    b.Box(s * 9.6f, 0f, -8f, 0.8f, 7f, 15f, wall);
                    b.Box(s * 9.6f, 0f, 12.2f, 0.8f, 7f, 9f, wall);
                    foreach (float from in new[] { -15.5f, 7.6f })
                    {
                        float to = from < 0f ? -0.4f : 16.6f;
                        b.Panel(new V3(s * 10.2f, 7f, s > 0f ? from : to), new V3(s * 5.9f, 9f, s > 0f ? from : to), new V3(s * 5.9f, 9f, s > 0f ? to : from), new V3(s * 10.2f, 7f, s > 0f ? to : from), lead);
                        b.Panel(new V3(s * 5.9f, 8.9f, s > 0f ? from : to), new V3(s * 10.2f, 6.9f, s > 0f ? from : to), new V3(s * 10.2f, 6.9f, s > 0f ? to : from), new V3(s * 5.9f, 8.9f, s > 0f ? to : from), shade);
                    }
                    // Windows between the arches that hold the walls
                    foreach (float along in new[] { -11.4f, -7.4f, -3.4f, 10.4f, 14.4f })
                    {
                        b.At(0f, 0f, along, s * -90f, () =>
                        {
                            PointedPane(b, 0f, 10f, -6.1f, 0.95f, 2.6f, 1.7f, glass);
                            Pointed(b, 0f, 10f, -6.14f, 0.95f, 2.6f, 1.7f, 0.2f, 0.22f, trim);
                            b.Box(0f, 10f, -6.13f, 0.12f, 3.6f, 0.12f, trim, -1, 0f, false);
                            PointedPane(b, 0f, 1.8f, -10.04f, 0.9f, 2.4f, 1.6f, glass);
                            Pointed(b, 0f, 1.8f, -10.08f, 0.9f, 2.4f, 1.6f, 0.2f, 0.22f, trim);
                            b.Box(0f, 1.8f, -10.06f, 0.12f, 3.4f, 0.12f, trim, -1, 0f, false);
                        });
                    }
                    foreach (float along in new[] { -13.4f, -9.4f, -5.4f, -1.4f, 8.4f, 12.4f })
                    {
                        b.Box(s * 11f, -0.5f, along, 2f, 9f, 0.9f, wall);
                        Pinnacle(b, s * 11.4f, 8.5f, along, 0.8f, trim);
                        // Two parts, so that it looks curved
                        b.Beam(new V3(s * 11.2f, 8.4f, along), new V3(s * 8.6f, 11.6f, along), 0.55f, 0.6f, trim, false);
                        b.Beam(new V3(s * 8.6f, 11.6f, along), new V3(s * 5.9f, 13f, along), 0.55f, 0.6f, trim, false);
                    }
                    b.At(0f, 0f, -7.7f, s * -90f, () => Railing(b, 0f, 15.4f, -6f, 15.4f, trim));
                    b.At(0f, 0f, 12f, s * -90f, () => Railing(b, 0f, 15.4f, -6f, 9f, trim));

                    // The arms of the cross, with a door and a rose above it
                    b.At(0f, 0f, 3.6f, s * -90f, () =>
                    {
                        const float A = -11.2f;
                        foreach (float edge in new[] { -1f, 1f })
                        {
                            b.Box(edge * 3.6f, 0f, A / 2f - 2.8f, 0.8f, 15.4f, -A - 5.6f, wall);
                            b.Box(edge * 2.6f, 0f, A, 2f, 5f, 0.9f, wall);
                            b.Box(edge * 3.9f, -0.5f, A - 0.3f, 1.1f, 17f, 1.3f, wall);
                            Pinnacle(b, edge * 3.9f, 16.5f, A - 0.3f, 1f, trim);
                        }
                        b.Box(0f, 5f, A, 7.2f, 10.4f, 0.9f, wall);
                        Pointed(b, 0f, 0f, A - 0.5f, 1.9f, 3f, 2.9f, 0.4f, 0.4f, trim);
                        b.Gable(0f, 5.9f, A - 0.55f, 5.2f, 0.2f, 0f, trim, trim, 0f, false);
                        Rose(b, 0f, 10.6f, A - 0.5f, 2.4f, trim, glass, warm, 12);
                        b.Box(0f, 7.4f, A - 0.55f, 6.4f, 0.25f, 0.3f, trim, -1, 0f, false);
                        for (float along = -2.7f; along < 3f; along += 0.9f)
                            PointedPane(b, along, 6f, A - 0.47f, 0.3f, 0.7f, 0.5f, glass);
                        b.Gable(0f, 15.4f, A / 2f, -A + 0.9f, 7.8f, 6f, lead, wall, 90f, false);
                        Rose(b, 0f, 17.6f, A - 0.5f, 0.9f, trim, glass, warm, 6);
                        Pinnacle(b, 0f, 20.6f, A - 0.2f, 0.5f, trim);
                    });
                }
                b.Gable(0f, 15.4f, 0.4f, 32.6f, 12.6f, 7.4f, lead, wall, 90f, false);
                b.Box(0f, 22.6f, 0.4f, 0.3f, 0.5f, 32f, lead, -1, 0f, false);
                b.Box(0f, 15.2f, 0.4f, 11.4f, 0.4f, 32.4f, shade);

                // The round end, with a lower ring around it
                const int SIDES = 7;
                b.Box(0f, 0f, 16.6f, 12f, 15.4f, 0.8f, wall);
                foreach (float side in new[] { -1f, 1f })
                    b.Box(side * 8f, 0f, 16.6f, 4f, 7f, 0.8f, wall);
                for (int i = 0; i < SIDES; i++)
                {
                    float angle = -90f + 180f * (i + 0.5f) / SIDES;
                    b.At(0f, 0f, 16.6f, angle + 180f, () =>
                    {
                        b.Box(0f, 0f, -5.6f, 2.75f, 15.4f, 0.8f, wall);
                        PointedPane(b, 0f, 9.4f, -6.05f, 0.75f, 3f, 1.5f, glass);
                        Pointed(b, 0f, 9.4f, -6.1f, 0.75f, 3f, 1.5f, 0.18f, 0.2f, trim);
                        b.Box(0f, 0f, -8.6f, 4.3f, 7f, 0.8f, wall);
                        PointedPane(b, 0f, 1.8f, -9.05f, 0.9f, 2.4f, 1.6f, glass);
                        Pointed(b, 0f, 1.8f, -9.1f, 0.9f, 2.4f, 1.6f, 0.2f, 0.22f, trim);
                        b.Panel(new V3(-2.3f, 7f, -9.2f), new V3(-1.4f, 9f, -5.9f), new V3(1.4f, 9f, -5.9f), new V3(2.3f, 7f, -9.2f), lead);
                        b.Panel(new V3(-1.5f, 15.4f, -6.2f), new V3(0f, 22.8f, 0f), new V3(0f, 22.8f, 0f), new V3(1.5f, 15.4f, -6.2f), lead);
                    });
                    if (i == 0)
                        continue;
                    b.At(0f, 0f, 16.6f, angle + 180f - 90f / SIDES, () =>
                    {
                        b.Box(0f, -0.5f, -10f, 0.8f, 9f, 1.8f, wall);
                        Pinnacle(b, 0f, 8.5f, -10.3f, 0.7f, trim);
                        b.Beam(new V3(0f, 8.4f, -10.2f), new V3(0f, 11.8f, -8f), 0.5f, 0.55f, trim, false);
                        b.Beam(new V3(0f, 11.8f, -8f), new V3(0f, 13.2f, -6f), 0.5f, 0.55f, trim, false);
                    });
                }

                // The spire above the crossing
                b.Box(0f, 20f, 3.6f, 2.6f, 5f, 2.6f, lead, -1, 45f, false);
                foreach (float sx in new[] { -1.2f, 1.2f })
                {
                    foreach (float sz in new[] { -1.2f, 1.2f })
                        Pinnacle(b, sx, 25f, 3.6f + sz, 0.36f, lead);
                }
                b.Round(0f, 25f, 3.6f, 8, lead, false, 1.15f, 0f, 1.05f, 3.4f, 1.3f, 3.6f, 0.85f, 4f, 0.1f, 20f);
                b.Box(0f, 45f, 3.6f, 0.1f, 1.8f, 0.1f, b.Paint(0xC9A24A), -1, 0f, false);
                b.Box(0f, 46f, 3.6f, 0.8f, 0.1f, 0.1f, b.Paint(0xC9A24A), -1, 0f, false);
                // Benches inside
                for (float along = -11f; along < 0f; along += 2.2f)
                {
                    foreach (float side in new[] { -2.4f, 2.4f })
                        b.Box(side, 0f, along, 2.6f, 0.75f, 0.5f, wood);
                }
                b.Box(0f, 0f, 11f, 3f, 1.1f, 1.2f, trim);
            });
            b.Reserve(x, z, 25f, 50f, ISLAND_YAW);
            b.KeepClear(x - CityMath.Sin(ISLAND_YAW) * 13f, z - CityMath.Cos(ISLAND_YAW) * 13f, 6f, 36f, ISLAND_YAW);
            b.KeepClear(x + CityMath.Sin(ISLAND_YAW) * 3.6f, z + CityMath.Cos(ISLAND_YAW) * 3.6f, 30f, 5f, ISLAND_YAW);

            void Front(float F)
            {
                // Behind the gates: solid walls with the way in between them, and both towers on top
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Box(side * 6.5f, -1f, F + 3.9f, 9f, 24f, 7f, wall);
                    b.Box(side * 10.5f, -1f, F + 0.5f, 1.3f, 24.6f, 2.4f, wall);
                    b.Box(side * 3.7f, -1f, F + 0.2f, 1.3f, 24.6f, 1.6f, wall);
                    // The tower
                    float tx = side * 7.1f;
                    b.Box(tx, 23f, F + 3.9f, 6f, 11.4f, 6f, wall, lead);
                    foreach (float cx in new[] { -1f, 1f })
                    {
                        foreach (float cz in new[] { -1f, 1f })
                        {
                            b.Box(tx + cx * 3.1f, 23f, F + 3.9f + cz * 3.1f, 1.3f, 11.4f, 1.3f, wall, -1, 0f, false);
                            b.Box(tx + cx * 3.5f, 23f, F + 3.9f + cz * 3.5f, 0.8f, 10f, 0.8f, trim, -1, 0f, false);
                            Pinnacle(b, tx + cx * 3.2f, 35.4f, F + 3.9f + cz * 3.2f, 0.7f, trim);
                        }
                    }
                    for (int face = 0; face < 4; face++)
                    {
                        b.At(tx, 0f, F + 3.9f, face * 90f, () =>
                        {
                            foreach (float wx in new[] { -1.15f, 1.15f })
                            {
                                PointedPane(b, wx, 23.8f, -3.05f, 0.72f, 7f, 1.6f, black);
                                Pointed(b, wx, 23.8f, -3.2f, 0.78f, 7f, 1.7f, 0.22f, 0.4f, trim);
                                Pointed(b, wx, 23.8f, -3.4f, 1.02f, 7f, 2f, 0.18f, 0.3f, trim);
                                // Slats behind the openings
                                for (float y = 24.6f; y < 31f; y += 1.1f)
                                    b.Box(wx, y, -3.1f, 1.4f, 0.12f, 0.2f, shade, -1, 0f, false);
                            }
                            b.Box(0f, 33.6f, -3.3f, 7.6f, 0.5f, 0.9f, trim, -1, 0f, false);
                            b.Box(0f, 34.4f, -3.4f, 7.9f, 0.4f, 1.1f, trim, -1, 0f, false);
                            for (float along = -3.4f; along < 3.6f; along += 0.7f)
                                b.Box(along, 34f, -3.6f, 0.3f, 0.45f, 0.5f, shade, -1, 0f, false);
                            Railing(b, 0f, 34.8f, -3.6f, 7.4f, trim);
                        });
                    }
                }
                // Above the way in, up to the gallery that one can look through
                b.Box(0f, 5f, F + 3.9f, 4.2f, 14f, 7f, wall);
                b.Box(0f, 19f, F + 6.4f, 4.4f, 0.4f, 2f, trim, -1, 0f, false);

                // Three gates, each made of arches that get smaller
                foreach (float gate in new[] { -7.1f, 0f, 7.1f })
                {
                    bool isMain = gate == 0f;
                    float half = isMain ? 2.85f : 2.5f, straight = isMain ? 3.4f : 3.1f, rise = isMain ? 4.6f : 4f;
                    for (int ring = 0; ring < 4; ring++)
                        Pointed(b, gate, -0.3f, F - 0.5f + ring * 0.32f, half - ring * 0.32f, straight, rise - ring * 0.42f, 0.34f, 0.4f, ring % 2 == 0 ? trim : figure);
                    float inner = half - 1.2f, door = straight;
                    PointedPane(b, gate, door - 0.3f, F + 0.34f, inner + 0.3f, 0f, rise - 1.3f, figure);
                    b.Box(gate, door - 0.45f, F + 0.2f, inner * 2f + 0.5f, 0.3f, 0.5f, trim, -1, 0f, false);
                    // Figures above the door and beside it
                    b.Box(gate, door - 0.1f, F + 0.15f, 0.5f, 1.4f, 0.3f, trim, -1, 0f, false);
                    foreach (float side in new[] { -1f, 1f })
                    {
                        b.Box(gate + side * 0.75f, door - 0.1f, F + 0.2f, 0.32f, 0.9f, 0.25f, trim, -1, 0f, false);
                        for (int i = 0; i < 3; i++)
                            Figure(gate + side * (half - 0.25f - i * 0.36f), 1.1f, F - 0.55f + i * 0.34f, 1.5f);
                        if (!isMain)
                        {
                            b.Box(gate + side * 0.66f, -0.2f, F + 0.3f, 1.2f, door - 0.2f, 0.12f, wood, -1, 0f, false);
                            b.Box(gate + side * 0.66f, 1.2f, F + 0.22f, 1.1f, 0.12f, 0.08f, black, -1, 0f, false);
                            b.Box(gate + side * 0.66f, 2.2f, F + 0.22f, 1.1f, 0.12f, 0.08f, black, -1, 0f, false);
                        }
                    }
                }

                // The kings, with a railing above them
                b.Box(0f, 8.6f, F - 0.6f, 22.4f, 0.4f, 1.1f, trim, -1, 0f, false);
                b.Box(0f, 11.1f, F - 0.6f, 22.4f, 0.4f, 1.1f, trim, -1, 0f, false);
                b.Box(0f, 9f, F - 0.1f, 22f, 2.1f, 0.12f, shade, -1, 0f, false);
                for (int i = 0; i < 28; i++)
                {
                    float at = -10.5f + i * 21f / 27f;
                    Figure(at, 9f, F - 0.6f, 1.75f);
                    b.Box(at + 0.39f, 9f, F - 0.8f, 0.1f, 2.1f, 0.1f, trim, -1, 0f, false);
                }
                Railing(b, 0f, 11.5f, F - 0.9f, 22.2f, trim);

                // The rose, and double windows beside it
                Rose(b, 0f, 15.3f, F - 0.02f, 2.4f, trim, glass, warm, 16);
                Pointed(b, 0f, 12.2f, F - 0.2f, 2.95f, 2.4f, 4f, 0.3f, 0.35f, trim);
                foreach (float side in new[] { -7.1f, 7.1f })
                {
                    Pointed(b, side, 12.2f, F + 0.3f, 2.4f, 2.4f, 3.6f, 0.3f, 0.35f, trim);
                    foreach (float wx in new[] { -1f, 1f })
                    {
                        PointedPane(b, side + wx, 12.4f, F + 0.36f, 0.68f, 1.9f, 1.1f, black);
                        Pointed(b, side + wx, 12.4f, F + 0.26f, 0.72f, 1.9f, 1.2f, 0.2f, 0.3f, trim);
                    }
                    Rose(b, side, 16.2f, F + 0.34f, 0.72f, trim, glass, warm, 6);
                }

                // The gallery of thin columns
                b.Box(0f, 18.6f, F - 0.2f, 22.4f, 0.4f, 1.3f, trim, -1, 0f, false);
                for (float along = -9.4f; along <= 9.5f; along += 0.94f)
                {
                    if (Math.Abs(Math.Abs(along) - 3.7f) < 0.5f)
                        continue;
                    b.Box(along, 19f, F - 0.3f, 0.16f, 2.5f, 0.16f, trim, -1, 0f, false);
                    Pointed(b, along + 0.47f, 21.2f, F - 0.3f, 0.42f, 0f, 0.8f, 0.14f, 0.2f, trim);
                    if (Math.Abs(along) > 4f && Math.Abs(along + 0.47f) < 9.6f)
                        PointedPane(b, along + 0.47f, 19.2f, F + 0.36f, 0.3f, 2f, 0.6f, black);
                }
                b.Box(0f, 22.2f, F - 0.2f, 22.6f, 0.5f, 1.4f, trim, -1, 0f, false);
                Railing(b, 0f, 22.7f, F - 0.6f, 22.4f, trim);
                foreach (float edge in new[] { -10.5f, -3.7f, 3.7f, 10.5f })
                {
                    b.Taper(edge, 11.8f, F - 0.9f, 1.3f, 0.6f, 2f, 0.2f, 0.2f, trim, -1, 0f, false);
                    b.Box(edge, 2f, F - 0.75f, 0.9f, 0.2f, 0.4f, trim, -1, 0f, false);
                    Figure(edge, 2.2f, F - 0.8f, 1.7f);
                    b.Taper(edge, 4.2f, F - 0.75f, 1f, 0.5f, 0.9f, 0f, 0f, trim, -1, 0f, false);
                }
            }

            void Figure(float fx, float fy, float fz, float height)
            {
                b.Taper(fx, fy, fz, height * 0.26f, height * 0.2f, height * 0.8f, height * 0.2f, height * 0.16f, figure, -1, 0f, false);
                b.Box(fx, fy + height * 0.8f, fz, height * 0.13f, height * 0.2f, height * 0.13f, figure, -1, 0f, false);
            }
        }

        #endregion

        #region Opera

        private static void Opera(CityBuilder b, float x, float z, int stone)
        {
            int wall = b.Material(CityTexture.Stone, 0xDDD0B4, 0, 2.6f), trim = b.Paint(0xE3D8BE), gold = b.Paint(0xD9A93A), green = b.Paint(0x6FA08B), dark = b.Paint(0x2E2B2A), rose = b.Paint(0xB98C7A);
            b.Landmark(x, z, 0f, 38f, 36f, () =>
            {
                const float F = -12f;
                b.Box(0f, -1f, -1f, 36f, 1.3f, 33f, stone);
                for (int i = 0; i < 4; i++)
                    b.Box(0f, -1f, -17.6f + i * 0.6f, 30f, 1.15f + i * 0.2f, 0.8f, stone);
                b.Box(0f, 0.3f, 3f, 31f, 15f, 24f, wall);
                foreach (float side in new[] { -1f, 1f })
                {
                    // The ends of the front stick out.
                    b.Box(side * 13.6f, 0.3f, F - 0.6f, 5f, 15.6f, 6f, wall);
                    foreach (float cx in new[] { -1.7f, 1.7f })
                        b.Round(side * 13.6f + cx, 6.6f, F - 3.9f, 10, trim, false, 0.5f, 0f, 0.5f, 0.3f, 0.36f, 0.4f, 0.32f, 6f, 0.52f, 6.6f);
                    RoundTop(side * 13.6f, 0.3f, F - 3.62f, 1.4f, 3f);
                    b.Panel(new V3(side * 13.6f - 1f, 7.2f, F - 3.63f), new V3(side * 13.6f - 1f, 11.4f, F - 3.63f), new V3(side * 13.6f + 1f, 11.4f, F - 3.63f), new V3(side * 13.6f + 1f, 7.2f, F - 3.63f), dark);
                    b.Box(side * 13.6f, 6.2f, F - 3.9f, 5.4f, 0.4f, 1.6f, trim, -1, 0f, false);
                    b.Arch(side * 13.6f, 15.4f, F - 3.4f, 2.2f, 1.4f, 0.5f, 0.6f, trim, 0f, 8, false);
                    // Golden figures on the roof
                    b.At(side * 13.6f, 17.2f, F - 1.4f, 0f, () =>
                    {
                        b.Box(0f, -1.2f, 0f, 3.2f, 1.4f, 2.4f, trim, -1, 0f, false);
                        b.Taper(0f, 0.2f, 0f, 1.3f, 0.9f, 2f, 0.7f, 0.6f, gold, -1, 0f, false);
                        b.Dome(0f, 2.2f, 0f, 0.36f, 0.7f, gold, 6, false);
                        b.Beam(new V3(0.3f, 1.9f, 0f), new V3(1f, 3.8f, 0f), 0.24f, 0.24f, gold, false);
                        foreach (float wing in new[] { -1f, 1f })
                            b.Beam(new V3(wing * 0.3f, 1.4f, 0.3f), new V3(wing * 1.6f, 2.6f, 0.6f), 0.2f, 0.9f, gold, false);
                    });
                }
                // Arches below, and pairs of columns in front of the windows above
                for (int i = 0; i < 7; i++)
                {
                    float at = -9.3f + i * 3.1f;
                    RoundTop(at, 0.3f, F + 0.3f, 1.05f, 3.1f);
                    b.Panel(new V3(at - 0.85f, 7.2f, F + 0.94f), new V3(at - 0.85f, 11.6f, F + 0.94f), new V3(at + 0.85f, 11.6f, F + 0.94f), new V3(at + 0.85f, 7.2f, F + 0.94f), dark);
                    b.Box(at, 11.7f, F + 0.9f, 1.9f, 0.9f, 0.3f, rose, -1, 0f, false);
                    b.Disc(at, 12.1f, F + 0.7f, 0.36f, gold, 10);
                }
                b.Box(0f, 0.3f, F + 1.6f, 22.6f, 5.9f, 2.4f, wall);
                b.Box(0f, 6.2f, F + 0.6f, 23f, 0.4f, 3.4f, trim);
                for (int i = 0; i < 8; i++)
                {
                    foreach (float pair in new[] { -0.34f, 0.34f })
                        b.Round(-10.85f + i * 3.1f + pair, 6.6f, F - 0.4f, 10, trim, false, 0.36f, 0f, 0.36f, 0.3f, 0.27f, 0.4f, 0.24f, 6f, 0.4f, 6.5f);
                }
                b.Box(0f, 13.1f, F + 0.4f, 32.6f, 1f, 3f, trim, -1, 0f, false);
                b.Box(0f, 14.1f, F + 0.6f, 23f, 1.9f, 2.4f, wall, -1, 0f, false);
                for (int i = 0; i < 9; i++)
                    b.Disc(-10f + i * 2.5f, 15f, F - 0.63f, 0.5f, gold, 10);
                b.Box(0f, 16f, F + 0.5f, 33f, 0.5f, 3.2f, trim, -1, 0f, false);
                for (float along = -11f; along < 11.5f; along += 1.1f)
                    b.Box(along, 16.5f, F - 0.7f, 0.4f, 0.5f, 0.3f, gold, -1, 0f, false);
                // The sides
                foreach (float side in new[] { -1f, 1f })
                {
                    b.At(0f, 0f, 3f, side * 90f, () =>
                    {
                        for (float along = -10f; along <= 10.5f; along += 4f)
                        {
                            RoundTop(along, 1f, -15.56f, 0.9f, 2.6f);
                            b.Panel(new V3(along - 0.8f, 7.4f, -15.56f), new V3(along - 0.8f, 11f, -15.56f), new V3(along + 0.8f, 11f, -15.56f), new V3(along + 0.8f, 7.4f, -15.56f), dark);
                            b.Box(along + 2f, 0.3f, -15.6f, 0.7f, 13f, 0.5f, trim, -1, 0f, false);
                        }
                        b.Box(0f, 6.2f, -15.6f, 24f, 0.4f, 0.6f, trim, -1, 0f, false);
                        b.Box(0f, 14.6f, -15.6f, 24.6f, 0.7f, 1f, trim, -1, 0f, false);
                    });
                }
                b.Round(0f, 15.3f, 0f, 20, trim, true, 10f, 0f, 10f, 2.6f, 10.5f, 2.8f, 10.5f, 3.3f);
                b.Round(0f, 18.6f, 0f, 20, green, false, 9.8f, 0f, 9.2f, 1.6f, 7.4f, 3.4f, 4.6f, 4.6f, 2f, 5.2f);
                b.Round(0f, 23.6f, 0f, 10, gold, false, 1.7f, 0f, 1.7f, 1.4f, 2f, 1.5f, 1.2f, 2.4f, 0.2f, 3.4f, 0f, 4.4f);
                b.Gable(0f, 15.3f, 11f, 12f, 28f, 8f, green, wall, 90f);
                b.Taper(0f, 23f, 7f, 1.4f, 1.4f, 3.4f, 0.4f, 0.4f, gold, -1, 0f, false);
            });

            void RoundTop(float px, float py, float pz, float half, float straight)
            {
                b.Panel(new V3(px - half, py, pz), new V3(px - half, py + straight, pz), new V3(px + half, py + straight, pz), new V3(px + half, py, pz), dark);
                b.Disc(px, py + straight, pz, half, dark, 16);
                b.Arch(px, py + straight, pz - 0.1f, half + 0.15f, half + 0.15f, 0.3f, 0.4f, trim, 0f, 8, false);
                foreach (float side in new[] { -1f, 1f })
                    b.Box(px + side * (half + 0.15f), py, pz - 0.1f, 0.3f, straight, 0.4f, trim, -1, 0f, false);
            }
        }

        #endregion
    }
}

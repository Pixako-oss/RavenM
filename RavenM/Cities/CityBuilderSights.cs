using System;
using System.Collections.Generic;

namespace RavenM.Cities
{
    /// <summary>
    /// Rivers with their banks, and landmarks that several cities have in some form.
    /// </summary>
    public partial class CityBuilder
    {
        #region Water

        /// <summary>
        /// 0 in the river and 1 on the land next to it.
        /// </summary>
        public static float Bank(CityRiver river, float x, float z, float half) => CityMath.Smooth(half - 2.5f, half + 1f, river.Distance(x, z));

        /// <summary>
        /// Walls along both sides of a river. Comes after the slopes for boats.
        /// </summary>
        public void Quays(CityRiver river, float half, int stone, float from = 0.02f, float to = 0.98f, int parts = 90)
        {
            foreach (int side in new[] { -1, 1 })
                Quay(stone, 5f, river.Beside(from, to, parts, t => side * (half - 0.8f)));
        }

        /// <summary>
        /// A road along a river. The side is 1 for the right one, looking along it.
        /// </summary>
        public CityRoad RiverRoad(CityRiver river, float half, float side, float from, float to, int parts, float width, CityStyle style, int edge)
        {
            return Road(width, style, Asphalt, edge, river.Beside(from, to, parts, t => side * (half + width / 2f + 7f)));
        }

        /// <summary>
        /// A bridge from bank to bank, at the place of the river that is closest.
        /// </summary>
        public void BridgeOver(CityRiver river, float x, float z, float half, float width, float rise, int deck, int side)
        {
            float t = river.Closest(x, z);
            V3 from = river.Beside(t, half + 7f), to = river.Beside(t, -half - 7f);
            Bridge(from.X, from.Z, to.X, to.Z, width, rise, deck, side);
        }

        /// <summary>
        /// A slope into the river with a boat at its end.
        /// </summary>
        public void BoatRamp(CityRiver river, float x, float z, float half, float side, int stone, CityVehicleType boat = CityVehicleType.Dinghy)
        {
            float t = river.Closest(x, z);
            V3 top = river.Beside(t, side * (half + 6f)), low = river.Beside(t, side * (half - 11f)), spot = river.Beside(t, side * (half - 15f)), next = river.Beside(t + 0.01f, side * (half - 15f));
            Slipway(top.X, top.Z, low.X, low.Z, 8f, stone);
            VehicleAt(boat, spot.X, spot.Z, Direction(spot.X, spot.Z, next.X, next.Z));
        }

        /// <summary>
        /// The same on a straight coast. The boat is further out along the way of the slope.
        /// </summary>
        public void CoastRamp(float topX, float topZ, float lowX, float lowZ, int stone, CityVehicleType boat = CityVehicleType.Dinghy)
        {
            Slipway(topX, topZ, lowX, lowZ, 8f, stone);
            float length = (float)Math.Sqrt((lowX - topX) * (lowX - topX) + (lowZ - topZ) * (lowZ - topZ)), x = (lowX - topX) / length, z = (lowZ - topZ) / length;
            VehicleAt(boat, lowX + x * 7f, lowZ + z * 7f, Direction(topX, topZ, lowX, lowZ));
        }

        /// <summary>
        /// Towers and cables above a bridge, which has to be built on its own.
        /// </summary>
        /// <param name="at">Where the towers are, from 0 to 1</param>
        public void Cables(float ax, float az, float bx, float bz, float width, float deck, float height, float at, int tower, int cable, bool isStone = false)
        {
            float length = (float)Math.Sqrt((bx - ax) * (bx - ax) + (bz - az) * (bz - az)), yaw = Direction(ax, az, bx, bz);
            At((ax + bx) / 2f, deck, (az + bz) / 2f, yaw, () =>
            {
                float tz = length * (0.5f - at), side = width / 2f + (isStone ? 1.6f : 0.9f);
                foreach (float end in new[] { -tz, tz })
                {
                    foreach (float s in new[] { -side, side })
                        Box(s, -deck - 7f, end, isStone ? 3f : 1.4f, height + deck + 7f, isStone ? 4f : 2f, tower);
                    if (isStone)
                    {
                        Box(0f, -deck - 7f, end, width * 0.12f, height + deck + 7f, 4f, tower, -1, 0f, false);
                        Box(0f, height - 5f, end, width + 6f, 6f, 4.4f, tower, -1, 0f, false);
                        Box(0f, -3f, end, width + 3f, 1.6f, 4f, tower, -1, 0f, false);
                    }
                    else
                    {
                        foreach (float y in new[] { height * 0.45f, height * 0.7f, height * 0.96f })
                            Box(0f, y, end, width + 1.8f, 1.2f, 1.6f, tower, -1, 0f, false);
                    }
                }
                foreach (float s in new[] { -side, side })
                {
                    const int PARTS = 14;
                    float Hang(float z) => Math.Abs(z) <= tz ? 2f + (height - 2.5f) * (z / tz) * (z / tz) : CityMath.Lerp(height - 0.5f, 0.5f, (Math.Abs(z) - tz) / Math.Max(1f, length / 2f - tz));
                    for (int i = 0; i < PARTS; i++)
                    {
                        float a = -length / 2f + length * i / PARTS, b = -length / 2f + length * (i + 1) / PARTS;
                        Beam(new V3(s, Hang(a), a), new V3(s, Hang(b), b), 0.35f, 0.35f, cable, false);
                        if (Hang(b) > 1.4f && i + 1 < PARTS)
                            Box(s, 0f, b, 0.12f, Hang(b), 0.12f, cable, -1, 0f, false);
                    }
                }
            });
        }

        #endregion

        #region Landmarks

        /// <summary>
        /// A large public building with pillars in front and a dome.
        /// </summary>
        public void DomeHall(float x, float z, float yaw, float width, float depth, float height, float dome, int wall, int trim, int roof, int towers = 0)
        {
            Landmark(x, z, yaw, width, depth + 4f, () =>
            {
                Hall(0f, -1.5f, 1.5f, width - 1f, height + 1.5f, depth - 5f, wall, trim);
                Box(0f, height, 1.5f, width, 0.9f, depth - 4f, trim);
                float porch = width * 0.42f;
                int pane = Paint(0x3E4A50);
                // Tall windows between flat pillars, on all sides
                for (int side = 0; side < 4; side++)
                {
                    float length = side % 2 == 0 ? width - 1f : depth - 5f, middle = side == 0 ? -1.5f : side == 2 ? 1.5f : 0f, away = (side % 2 == 0 ? depth - 5f : width - 1f) / 2f;
                    int bays = Math.Max(2, (int)(length / 4.4f));
                    bool isFront = side == 0;
                    At(0f, 0f, 1.5f, side * 90f, () =>
                    {
                        for (int bay = 0; bay <= bays; bay++)
                        {
                            float along = -length / 2f + length * bay / bays;
                            Slab(along, 0f, -away, 0.9f, height, 0.35f, trim, true, false);
                            float at = along + length / bays / 2f;
                            if (bay == bays || isFront && Math.Abs(at) < porch / 2f + 1f)
                                continue;
                            Slab(at, height * 0.16f - 0.3f, -away, 2.6f, 0.3f, 0.4f, trim);
                            Card(at, height * 0.16f, -away - 0.05f, 2f, height * 0.52f, pane);
                            Disc(at, height * 0.68f, -away - 0.05f, 1f, pane, 12);
                            Arch(at, height * 0.68f, -away - 0.1f, 1.05f, 1.05f, 0.3f, 0.3f, trim, 0f, 8, false);
                            foreach (float bar in new[] { 0.3f, 0.5f })
                                Slab(at, height * bar, -away - 0.05f, 2f, 0.12f, 0.08f, trim, false, false);
                        }
                        Slab(0f, 0f, -away, length, 0.9f, 0.45f, trim, false);
                        Slab(0f, height - 1f, -away, length, 0.3f, 0.3f, trim, false);
                    });
                }
                Slab(0f, 0.4f, -depth / 2f + 4f, 2.6f, height * 0.5f, 0.1f, Paint(0x4A3526));
                Box(0f, -1.5f, -depth / 2f + 1.5f, porch + 1.5f, 1.9f, 6f, trim);
                Ramp(0f, -0.1f, -depth / 2f - 2.4f, porch, 0.5f, 2f, trim);
                Columns(0f, 0.4f, -depth / 2f, porch - 1f, 6, 0.6f, height * 0.82f, trim);
                Box(0f, height * 0.82f + 0.4f, -depth / 2f + 1f, porch + 1f, 1.3f, 4.6f, trim);
                Gable(0f, height * 0.82f + 1.7f, -depth / 2f + 1f, 4.6f, porch + 1f, porch * 0.16f, trim, trim, 90f);
                if (dome > 0f)
                {
                    Round(0f, height, 1.5f, 14, trim, true, dome * 1.15f, 0f, dome * 1.15f, dome * 0.5f, dome, dome * 0.5f, dome * 0.95f, dome * 1.3f);
                    for (int i = 0; i < 12; i++)
                        Cylinder(CityMath.Sin(i * 30f) * dome * 1.08f, height + dome * 0.5f, 1.5f + CityMath.Cos(i * 30f) * dome * 1.08f, dome * 0.06f, dome * 0.8f, trim, 6, false);
                    Dome(0f, height + dome * 1.3f, 1.5f, dome, dome * 1.15f, roof, 16);
                    Cylinder(0f, height + dome * 2.35f, 1.5f, dome * 0.18f, dome * 0.5f, trim, 8, false);
                    Dome(0f, height + dome * 2.85f, 1.5f, dome * 0.18f, dome * 0.4f, roof, 8, false);
                }
                for (int i = 0; i < towers; i++)
                {
                    float side = i % 2 == 0 ? -1f : 1f, end = i < 2 ? -depth / 2f + 4f : depth / 2f - 3f;
                    Box(side * (width / 2f - 3f), -1.5f, end, 5.6f, height * 1.6f, 5.6f, wall, trim);
                    Box(side * (width / 2f - 3f), height * 1.6f - 1.5f, end, 6.2f, 0.8f, 6.2f, trim);
                    Box(side * (width / 2f - 3f), height * 1.6f - 0.7f, end, 4.2f, 4f, 4.2f, wall, trim);
                    Dome(side * (width / 2f - 3f), height * 1.6f + 3.3f, end, 2.4f, 3.6f, roof, 8, false);
                }
            });
        }

        /// <summary>
        /// A mosque with one large dome, smaller ones around it, and up to 6 minarets.
        /// </summary>
        public void Mosque(float x, float z, float yaw, float size, int wall, int roof, int minarets, float height = 34f)
        {
            Landmark(x, z, yaw, size * 1.5f, size * 1.9f, () =>
            {
                float s = size / 2f, high = size * 0.36f;
                Hall(0f, -1.5f, size * 0.3f, size, high + 1.5f, size, wall);
                Box(0f, high, size * 0.3f, size * 0.72f, size * 0.13f, size * 0.72f, wall);
                Round(0f, high + size * 0.13f, size * 0.3f, 16, wall, false, size * 0.31f, 0f, size * 0.31f, size * 0.08f);
                Dome(0f, high + size * 0.21f, size * 0.3f, size * 0.31f, size * 0.27f, roof, 18);
                Cylinder(0f, high + size * 0.47f, size * 0.3f, 0.15f, size * 0.09f, Paint(0xD9A93A), 6, false);
                foreach (float side in new[] { -1f, 1f })
                {
                    Dome(side * size * 0.3f, high, size * 0.3f, size * 0.2f, size * 0.2f, roof, 12, false);
                    Dome(0f, high, size * 0.3f + side * size * 0.3f, size * 0.2f, size * 0.2f, roof, 12, false);
                    foreach (float end in new[] { -1f, 1f })
                        Dome(side * size * 0.4f, high, size * 0.3f + end * size * 0.4f, size * 0.09f, size * 0.09f, roof, 10, false);
                    // Tall windows
                    for (float along = -s + 2.5f; along < s - 1f; along += 3.4f)
                        At(0f, 0f, size * 0.3f, side * 90f, () => Slab(along, 1.6f, -s, 1.4f, high * 0.45f, 0.08f, Paint(0x3E4A50), true));
                }
                // Two rows of windows on all sides without a yard, and lines of stone
                int pane = Paint(0x3E4A50);
                foreach (float face in new[] { 90f, 180f, 270f })
                {
                    At(0f, 0f, size * 0.3f, face, () =>
                    {
                        for (float along = -s + 2.5f; along < s - 1f; along += 3.4f)
                        {
                            Slab(along, high * 0.68f, -s, 1.2f, high * 0.16f, 0.1f, pane);
                            Disc(along, high * 0.84f, -s - 0.12f, 0.6f, pane, 8);
                            if (face == 180f)
                                Slab(along, 1.6f, -s, 1.4f, high * 0.45f, 0.1f, pane);
                            Slab(along + 1.7f, 0f, -s, 0.6f, high, 0.3f, wall, true, false);
                        }
                        Slab(0f, high - 0.7f, -s, size, 0.7f, 0.5f, wall, false);
                    });
                }
                for (int i = 0; i < 16; i++)
                    At(0f, high + size * 0.13f, size * 0.3f, i * 22.5f, () => Slab(0f, size * 0.015f, -size * 0.305f, size * 0.035f, size * 0.055f, 0.1f, pane));
                // The yard in front, with a way through it
                float front = -size * 0.2f, yard = size * 0.62f;
                foreach (float side in new[] { -1f, 1f })
                {
                    Box(side * (s - 0.5f), -1f, front - yard / 2f, 1f, high * 0.55f + 1f, yard, wall);
                    Box(side * (s * 0.6f + 1.2f), -1f, front - yard, s * 0.8f - 2.4f, high * 0.55f + 1f, 1f, wall);
                    for (float along = 2.5f; along < yard; along += 3.4f)
                        Cylinder(side * (s - 3.4f), 0f, front - along, 0.3f, high * 0.5f, wall, 6);
                    Box(side * (s - 2f), high * 0.5f, front - yard / 2f, 4f, 0.5f, yard, roof);
                }
                Slab(0f, 0f, front, size * 0.16f, high * 0.55f, 0.1f, Paint(0x4A3526));
                for (int i = 0; i < minarets; i++)
                {
                    float side = i % 2 == 0 ? -1f : 1f, end = i < 2 ? size * 0.8f : i < 4 ? -size * 0.2f : -size * 0.82f;
                    Minaret(side * (s + 1.6f), 0f, end, height, wall, roof, size * 0.04f);
                }
            });
        }

        /// <summary>
        /// A dome like an onion with stripes that turn around it.
        /// </summary>
        public void Swirl(float x, float y, float z, float radius, int first, int second, int tip, float twist = 60f)
        {
            At(x, y, z, 0f, () =>
            {
                const int SIDES = 16;
                float[] shape = { 0.7f, 0f, 0.95f, 0.35f, 1f, 0.7f, 0.9f, 1.1f, 0.6f, 1.55f, 0.24f, 2f, 0.03f, 2.5f };
                for (int ring = 0; ring + 3 < shape.Length; ring += 2)
                {
                    float r0 = shape[ring] * radius, y0 = shape[ring + 1] * radius, r1 = shape[ring + 2] * radius, y1 = shape[ring + 3] * radius;
                    float a0 = twist * shape[ring + 1] / 2.5f, a1 = twist * shape[ring + 3] / 2.5f;
                    for (int i = 0; i < SIDES; i++)
                    {
                        float from = 360f * i / SIDES, to = 360f * (i + 1) / SIDES;
                        V3 P(float angle, float r, float h) => World(CityMath.Cos(angle) * r, h, CityMath.Sin(angle) * r);
                        Face(i % 4 < 2 ? first : second, P(from + a0, r0, y0), P(from + a1, r1, y1), P(to + a1, r1, y1), P(to + a0, r0, y0), false);
                    }
                }
                Round(0f, radius * 2.35f, 0f, 6, tip, false, 0.1f, 0f, 0.1f, radius * 0.6f, 0.3f, radius * 0.6f, 0f, radius * 0.85f);
                Cross(0f, radius * 3.1f, 0f, radius * 0.7f, tip);
            });
        }

        public void Cross(float x, float y, float z, float size, int surface)
        {
            Box(x, y, z, size * 0.12f, size, size * 0.12f, surface, -1, 0f, false);
            Box(x, y + size * 0.6f, z, size * 0.6f, size * 0.12f, size * 0.12f, surface, -1, 0f, false);
        }

        /// <summary>
        /// A white church with a large dome in the middle and four smaller ones.
        /// </summary>
        public void Church(float x, float z, float yaw, float size, float height, int wall, int trim, int dome, int tip)
        {
            Landmark(x, z, yaw, size * 1.2f, size * 1.2f, () =>
            {
                float s = size / 2f;
                int pane = Paint(0x3A444C);
                Box(0f, -1.5f, 0f, size * 1.12f, 2.3f, size * 1.12f, trim);
                Box(0f, 0.8f, 0f, size, height, size * 0.72f, wall);
                Box(0f, 0.8f, 0f, size * 0.72f, height, size, wall);
                for (int side = 0; side < 4; side++)
                {
                    At(0f, 0f, 0f, side * 90f, () =>
                    {
                        // Round gables above each part of the wall
                        foreach (float part in new[] { -0.24f, 0f, 0.24f })
                        {
                            float w = size * 0.12f, tall = part == 0f ? height + w * 0.4f : height;
                            Arch(part * size, tall - w * 0.4f, -s - 0.1f, w, w, 0.5f, 0.6f, trim, 0f, 8, false);
                            Disc(part * size, tall - w * 0.4f, -s - 0.05f, w, wall, 16);
                            Slab(part * size + w, 0.8f, -s, 0.5f, height - w * 0.4f, 0.4f, trim, true, false);
                            Slab(part * size - w, 0.8f, -s, 0.5f, height - w * 0.4f, 0.4f, trim, true, false);
                            Slab(part * size, height * 0.35f, -s, w * 0.6f, height * 0.4f, 0.1f, pane);
                            Disc(part * size, height * 0.75f, -s - 0.12f, w * 0.3f, pane, 10);
                        }
                        Slab(0f, 0.8f, -s, size * 0.12f, height * 0.28f, 0.2f, Paint(0x5B4030));
                    });
                }
                float up = height + 0.8f;
                void Drum(float dx, float dz, float radius, float tall)
                {
                    Round(dx, up, dz, 14, wall, false, radius * 0.86f, 0f, radius * 0.86f, tall);
                    for (int i = 0; i < 8; i++)
                        Box(dx + CityMath.Sin(i * 45f) * radius * 0.84f, up + tall * 0.2f, dz + CityMath.Cos(i * 45f) * radius * 0.84f, radius * 0.24f, tall * 0.6f, radius * 0.14f, pane, -1, i * 45f, false);
                    Onion(dx, up + tall, dz, radius * 1.05f, dome, tip);
                    Cross(dx, up + tall + radius * 3.25f, dz, radius * 0.8f, tip);
                }
                Drum(0f, 0f, size * 0.24f, size * 0.26f);
                foreach (float dx in new[] { -1f, 1f })
                {
                    foreach (float dz in new[] { -1f, 1f })
                        Drum(dx * size * 0.32f, dz * size * 0.32f, size * 0.09f, size * 0.2f);
                }
            });
        }

        /// <summary>
        /// A palace-like skyscraper with a star on its top.
        /// </summary>
        public void StarTower(float x, float z, float yaw, float size, float height, int wall, int trim)
        {
            Landmark(x, z, yaw, size * 1.8f, size, () =>
            {
                int gold = Paint(0xD9A93A);
                Hall(0f, -1.5f, 0f, size * 0.62f, height * 0.62f + 1.5f, size * 0.62f, wall, trim);
                foreach (float side in new[] { -1f, 1f })
                {
                    Hall(side * size * 0.55f, -1.5f, 0f, size * 0.55f, height * 0.36f + 1.5f, size * 0.5f, wall, trim);
                    Hall(side * size * 0.8f, -1.5f, 0f, size * 0.2f, height * 0.42f + 1.5f, size * 0.56f, wall, trim);
                    foreach (float end in new[] { -1f, 1f })
                    {
                        Taper(side * size * 0.8f, height * 0.42f, end * size * 0.2f, size * 0.12f, size * 0.12f, height * 0.09f, 0.1f, 0.1f, trim, -1, 0f, false);
                        Box(side * size * 0.25f, height * 0.62f, end * size * 0.25f, size * 0.1f, height * 0.05f, size * 0.1f, trim, -1, 0f, false);
                        Taper(side * size * 0.25f, height * 0.67f, end * size * 0.25f, size * 0.1f, size * 0.1f, height * 0.05f, 0.1f, 0.1f, trim, -1, 0f, false);
                    }
                }
                Hall(0f, height * 0.62f, 0f, size * 0.42f, height * 0.14f, size * 0.42f, wall, trim);
                Hall(0f, height * 0.76f, 0f, size * 0.28f, height * 0.08f, size * 0.28f, wall, trim);
                Taper(0f, height * 0.84f, 0f, size * 0.24f, size * 0.24f, height * 0.16f, 0.5f, 0.5f, trim, -1, 0f, false);
                for (int i = 0; i < 5; i++)
                    Beam(new V3(0f, height + 1f, 0f), new V3(CityMath.Sin(i * 72f) * 2f, height + 1f + CityMath.Cos(i * 72f) * 2f, 0f), 0.6f, 0.4f, gold, false);
                for (int side = 0; side < 4; side++)
                {
                    At(0f, 0f, 0f, side * 90f, () =>
                    {
                        for (int fin = -3; fin <= 3; fin++)
                            Slab(fin * size * 0.1f, 0f, -size * 0.31f, 0.7f, height * 0.62f + 1.4f, 0.5f, trim, true, false);
                    });
                }
                Slab(0f, 0f, -size * 0.31f, size * 0.22f, 6f, 1.4f, trim);
                Slab(0f, 0f, -size * 0.31f - 1.4f, size * 0.12f, 4.6f, 0.1f, Paint(0x35414A));
            });
        }

        /// <summary>
        /// A wheel with cabins next to the water.
        /// </summary>
        public void FerrisWheel(float x, float z, float yaw, float radius, int frame, int cabin)
        {
            Landmark(x, z, yaw, radius * 0.9f, 12f, () =>
            {
                const int SIDES = 24;
                float hub = radius + 5f;
                V3 On(float angle, float r, float side) => new V3(CityMath.Sin(angle) * r, hub + CityMath.Cos(angle) * r, side);
                for (int i = 0; i < SIDES; i++)
                {
                    float a = 360f * i / SIDES, b = 360f * (i + 1) / SIDES;
                    foreach (float side in new[] { -1f, 1f })
                        Beam(On(a, radius, side), On(b, radius, side), 0.4f, 0.4f, frame, false);
                    Beam(On(a, radius, -1f), On(a, radius, 1f), 0.25f, 0.25f, frame, false);
                    Beam(On(a, radius, 0f), On(a, 0.5f, 0f), 0.1f, 0.1f, frame, false);
                    var spot = On(a, radius + 1.7f, 0f);
                    Box(spot.X, spot.Y - 1f, 0f, 2.1f, 2f, 3.4f, cabin, -1, 0f, false);
                }
                foreach (float side in new[] { -1f, 1f })
                {
                    Beam(new V3(side * radius * 0.36f, -1f, 4.6f), new V3(0f, hub, 1.6f), 1f, 1f, frame);
                    Beam(new V3(side * radius * 0.36f, -1f, -4.6f), new V3(0f, hub, -1.6f), 1f, 1f, frame);
                }
                Beam(new V3(0f, hub, -2.4f), new V3(0f, hub, 2.4f), 2f, 2f, frame, false);
            });
        }

        /// <summary>
        /// A tower that is covered with bright signs.
        /// </summary>
        public void Screens(float x, float z, float yaw, float width, float height, params string[] words)
        {
            Skyscraper(x, z, width, width, height, Glass(0x3C4A55), Paint(0x4A4D52), 1, 0f, yaw);
            int[] colors = { 0xE2433B, 0x2F9BD9, 0xF2C230, 0xD94FA0, 0x43B871, 0xF0F0EC };
            int white = Paint(0xFFFFFF), start = Random.Range(0, 6);
            At(x, Height(x, z), z, yaw, () =>
            {
                for (int side = 0; side < 4; side++)
                {
                    int s = side;
                    At(0f, 0f, 0f, side * 90f, () =>
                    {
                        float away = -width / 2f - 0.1f;
                        string word = words[s % words.Length];
                        Slab(0f, 5.6f, away, width - 1f, 7f, 0.5f, Paint(colors[(start + s) % 5]));
                        float size = Math.Min(4.6f, (width - 3f) / word.Length);
                        Letters(word, 0f, 9.1f - size / 2f, away - 0.55f, size, white);
                        Slab(-width * 0.2f, 13.4f, away, width * 0.52f, height * 0.26f, 0.6f, Paint(colors[(start + s + 2) % 6]));
                        Disc(-width * 0.2f, 13.4f + height * 0.13f, away - 0.65f, width * 0.17f, Paint(colors[(start + s + 4) % 6]), 16);
                        Slab(width * 0.3f, 13.4f, away, width * 0.34f, height * 0.17f, 0.5f, Paint(colors[(start + s + 3) % 6]));
                        for (int row = 0; row < 4; row++)
                            Slab(width * 0.3f, 14f + height * 0.17f + row * 1.7f, away, width * 0.34f, 1.1f, 0.4f, Paint(colors[(start + s + row) % 6]));
                        Slab(0f, 15f + height * 0.27f, away, width * 0.9f, height * 0.16f, 0.5f, Paint(colors[(start + s + 1) % 6]));
                        for (int k = 0; k < 5; k++)
                            Card(-width * 0.36f + k * width * 0.18f, 16.4f + height * 0.27f, away - 0.55f, width * 0.1f, height * 0.16f - 3f, k % 2 == 0 ? white : Paint(colors[(start + s + 5) % 6]));
                    });
                }
            });
        }

        /// <summary>
        /// A red pillar for the fire department, in the colors of the city.
        /// </summary>
        public void Hydrant(float x, float z, float yaw)
        {
            OnGround(x, z, yaw, () =>
            {
                int red = Paint(0xB8352A);
                Round(0f, 0f, 0f, 8, red, false, 0.2f, 0f, 0.2f, 0.08f, 0.13f, 0.1f, 0.13f, 0.6f, 0.18f, 0.62f, 0.16f, 0.76f, 0.05f, 0.9f);
                Box(0f, 0.4f, 0f, 0.5f, 0.14f, 0.14f, red, -1, 0f, false);
                Solid(0f, 0f, 0f, 0.35f, 0.85f, 0.35f);
            });
            Mark(x, z, 0.9f, 0.9f, yaw, PROP);
        }

        /// <summary>
        /// A round pillar for letters.
        /// </summary>
        public void PostBox(float x, float z)
        {
            OnGround(x, z, 0f, () =>
            {
                Round(0f, -0.1f, 0f, 10, Paint(0xB3201C), true, 0.36f, 0f, 0.36f, 0.3f, 0.32f, 0.3f, 0.32f, 1.5f, 0.4f, 1.5f, 0.4f, 1.62f, 0f, 1.8f);
                Box(0f, 1.2f, -0.31f, 0.34f, 0.07f, 0.04f, Paint(0x1C1D1F), -1, 0f, false);
            });
            Mark(x, z, 1f, 1f, 0f, PROP);
        }

        /// <summary>
        /// A small cart that sells food below an umbrella.
        /// </summary>
        public void FoodCart(float x, float z, float yaw)
        {
            AlongGround(x, z, yaw, () =>
            {
                int steel = Paint(0xB4B8BA), cloth = Paint(Random.Pick(0xC23B30, 0x2F6B9A, 0xE0A92E, 0x3F7D4C)), white = Paint(0xEFEBE0);
                Box(0f, 0.35f, 0f, 2.1f, 0.85f, 1f, steel);
                Box(0f, 1.2f, 0.1f, 1.9f, 0.4f, 0.6f, Paint(0x9DB6BE), -1, 0f, false);
                foreach (float side in new[] { -0.8f, 0.8f })
                    Wheel(side, 0.33f, 0f, 0.33f, side > 0f ? 1f : -1f, Paint(0x232425), steel);
                Box(0f, 1.2f, 0f, 0.06f, 1.3f, 0.06f, steel);
                Solid(0f, 1.2f, 0.1f, 1.9f, 0.4f, 0.6f);
                for (int i = 0; i < 8; i++)
                {
                    V3 On(float angle) => World(CityMath.Sin(angle) * 1.5f, 2.3f, CityMath.Cos(angle) * 1.5f);
                    V3 top = World(0f, 2.8f, 0f), a = On(i * 45f), c = On(i * 45f + 45f);
                    Face(i % 2 == 0 ? cloth : white, a, top, top, c, false);
                    Face(i % 2 == 0 ? cloth : white, c, top, top, a, false);
                }
            });
            Mark(x, z, 3f, 2.4f, yaw, PROP);
        }

        /// <summary>
        /// Rows of stalls that can be walked through.
        /// </summary>
        public void Market(float x, float z, float yaw, int rows, int columns, params int[] cloths)
        {
            float sin = CityMath.Sin(yaw), cos = CityMath.Cos(yaw);
            for (int row = 0; row < rows; row++)
            {
                for (int column = 0; column < columns; column++)
                {
                    float px = (column - (columns - 1) / 2f) * 6.5f, pz = (row - (rows - 1) / 2f) * 6.5f;
                    float sx = x + px * cos + pz * sin, sz = z - px * sin + pz * cos;
                    if (IsFree(sx, sz, 4f, 3f, yaw, ROAD | BUILT | PROP))
                        Stall(sx, sz, yaw + (row % 2) * 180f, Random.Pick(cloths));
                }
            }
        }

        /// <summary>
        /// A crown of seats around a field. Open on two sides.
        /// </summary>
        public void Stadium(float x, float z, float yaw, float length, float width, int seats, int concrete, int grass)
        {
            Landmark(x, z, yaw, length, width, () =>
            {
                const int SIDES = 28;
                for (int i = 0; i < SIDES; i++)
                {
                    // Gates at both ends
                    if (i % (SIDES / 2) == 0)
                        continue;
                    float angle = 360f * i / SIDES, next = 360f / SIDES;
                    for (int row = 0; row < 3; row++)
                    {
                        float part = 1f - (2 - row) * 0.13f - 0.07f;
                        float px = CityMath.Cos(angle) * length / 2f * part, pz = CityMath.Sin(angle) * width / 2f * part;
                        float ax = CityMath.Cos(angle - next / 2f) * length / 2f * part, az = CityMath.Sin(angle - next / 2f) * width / 2f * part;
                        float bx = CityMath.Cos(angle + next / 2f) * length / 2f * part, bz = CityMath.Sin(angle + next / 2f) * width / 2f * part;
                        float wide = (float)Math.Sqrt((bx - ax) * (bx - ax) + (bz - az) * (bz - az)) + 0.6f;
                        Box(px, -1f, pz, wide, 3.5f + row * 3f, Math.Min(length, width) * 0.07f, row == 2 ? concrete : seats, seats, Direction(ax, az, bx, bz) - 90f);
                    }
                }
                foreach (float end in new[] { -1f, 1f })
                {
                    foreach (float side in new[] { -2.4f, 2.4f })
                        Box(end * length * 0.27f, 0f, side, 0.14f, 2.4f, 0.14f, Paint(0xF0F0EC));
                    Box(end * length * 0.27f, 2.4f, 0f, 0.14f, 0.14f, 4.9f, Paint(0xF0F0EC), -1, 0f, false);
                }
            }, grass);
        }

        #endregion

        /// <summary>
        /// Houses, props and obstacles in all streets. Comes after everything that has a fixed place.
        /// </summary>
        public void Life(int grass, CityTree tree, float parked, int[] cars, params Action<float, float, float>[] props)
        {
            Houses();
            var things = new List<Action<float, float, float>> { Bench, Bin, Bicycles, Planter, BusStop };
            things.AddRange(props);
            Sidewalks(24f, things.ToArray());
            TrafficLights();
            Streets(parked, cars);
            Gardens(50, grass, tree);
        }
    }
}

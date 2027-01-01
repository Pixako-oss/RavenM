using System;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Kinds of buildings that many cities have, in their own shape and colors: churches, stadiums, statues and pools.
    /// </summary>
    internal static partial class Shared
    {
        /// <summary>Where a river that flows from north to south is at this Z. The spots go down along Z.</summary>
        public static float Middle(float[] spots, float z)
        {
            for (int i = 0; i + 3 < spots.Length; i += 2)
                if (z >= spots[i + 3])
                    return CityMath.Lerp(spots[i], spots[i + 2], CityMath.Clamp((spots[i + 1] - z) / (spots[i + 1] - spots[i + 3]), 0f, 1f));
            return spots[spots.Length - 2];
        }

        /// <summary>The vehicles of a map: the two bases get the usual ones, and the points in between what is listed here.</summary>
        public static void Army(CityBuilder b, int first, int last, int[] tanks, int[] carriers, int[] jeeps, int[] quads)
        {
            foreach (int home in new[] { first, last })
                b.Vehicles(home, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            foreach (int point in tanks)
                b.Vehicles(point, CityVehicleType.Tank);
            foreach (int point in carriers)
                b.Vehicles(point, CityVehicleType.Apc);
            foreach (int point in jeeps)
                b.Vehicles(point, CityVehicleType.Jeep);
            foreach (int point in quads)
                b.Vehicles(point, CityVehicleType.Quad);
        }

        /// <summary>
        /// A church with a nave, arms to the sides, and one tower next to the front or two on both sides of it. The front is at -Z.
        /// </summary>
        /// <param name="wall">With windows, for the nave</param>
        /// <param name="stone">For towers and edges</param>
        /// <param name="isRound">Domes on the towers, and not spires</param>
        /// <param name="middle">How wide the dome above the crossing is, or 0</param>
        public static void Cathedral(CityBuilder b, float x, float z, float yaw, float width, float length, float height, int wall, int stone, int roof, int towers, float tower, float spire, int top, bool isRound = false, float middle = 0f)
        {
            int pane = b.Paint(0x2F3A48), rose = b.Paint(0x6A4A7A), door = b.Paint(0x5A3E2C), gold = b.Paint(0xD9A93A);
            b.Landmark(x, z, yaw, width + 3f, length + 4f, () =>
            {
                float nave = width * 0.6f, thick = towers == 2 ? width * 0.25f : width * 0.27f, front = -length * 0.36f;
                b.Hall(0f, -1f, length * 0.07f, nave, height + 1f, length * 0.86f, wall, roof);
                b.Hall(0f, -1f, length * 0.2f, width, height * 0.94f + 1f, width * 0.34f, wall, roof);
                b.Gable(0f, height, length * 0.07f, length * 0.86f + 0.8f, nave + 1.2f, nave * 0.5f, roof, stone, 90f);
                b.Gable(0f, height * 0.94f, length * 0.2f, width + 0.8f, width * 0.34f + 1.1f, nave * 0.46f, roof, stone);
                b.Cylinder(0f, -1f, length * 0.5f, nave * 0.4f, height * 0.8f + 1f, stone, 12);
                b.Taper(0f, height * 0.8f, length * 0.5f, nave * 0.8f, nave * 0.8f, nave * 0.3f, 0.3f, 0.3f, roof, -1, 0f, false);
                // Buttresses between the windows
                for (float along = front + 6f + (towers > 0 ? thick : 0f); along < length * 0.48f; along += 5.6f)
                    if (Math.Abs(along - length * 0.2f) > width * 0.17f + 1f)
                        foreach (float side in new[] { -1f, 1f })
                            b.Taper(side * (nave / 2f + 0.6f), -1f, along, 1.9f, 1f, height * 0.92f + 1f, 0.5f, 0.9f, stone, -1, 0f, true, side * -0.5f);
                // The front with its portal and its rose
                b.At(0f, 0f, front - 0.1f, 0f, () =>
                {
                    b.Disc(0f, height * 0.72f, -0.12f, nave * 0.2f, stone, 20);
                    b.Disc(0f, height * 0.72f, -0.4f, nave * 0.17f, rose, 20);
                    for (int i = 0; i < 6; i++)
                        b.Beam(new V3(CityMath.Sin(i * 30f) * nave * 0.17f, height * 0.72f + CityMath.Cos(i * 30f) * nave * 0.17f, -0.46f), new V3(-CityMath.Sin(i * 30f) * nave * 0.17f, height * 0.72f - CityMath.Cos(i * 30f) * nave * 0.17f, -0.46f), 0.13f, 0.1f, stone, false);
                    b.Arch(0f, 3.4f, -0.1f, 1.9f, 1.9f, 0.6f, 0.7f, stone, 0f, 8, false);
                    foreach (float side in new[] { -1.9f, 1.9f })
                        b.Box(side * 1.08f, -0.5f, -0.2f, 0.6f, 4f, 0.7f, stone, -1, 0f, false);
                    b.Slab(0f, height * 0.5f, 0f, nave, 0.5f, 0.5f, stone, false);
                    b.Slab(0f, height - 0.4f, 0f, nave, 0.6f, 0.6f, stone, false);
                    b.Box(0f, height + nave * 0.5f, 0.6f, 0.24f, 2.6f, 0.24f, gold, -1, 0f, false);
                    b.Box(0f, height + nave * 0.5f + 1.5f, 0.6f, 1.4f, 0.24f, 0.24f, gold, -1, 0f, false);
                });
                for (int i = 0; i < towers; i++)
                {
                    b.At((i == 0 ? 1f : -1f) * (nave / 2f + thick / 2f - 0.2f), 0f, front + thick / 2f - 0.8f, 0f, () =>
                    {
                        b.Box(0f, -1f, 0f, thick, tower + 1f, thick, stone);
                        for (int side = 0; side < 4; side++)
                        {
                            b.At(0f, 0f, 0f, side * 90f, () =>
                            {
                                b.Slab(0f, tower * 0.45f, -thick / 2f, thick + 0.5f, 0.5f, 0.3f, stone, false);
                                b.Slab(0f, tower - 0.5f, -thick / 2f, thick + 0.9f, 0.7f, 0.5f, stone, false);
                                foreach (float along in new[] { -0.2f, 0.2f })
                                {
                                    b.Slab(along * thick, tower * 0.68f, -thick / 2f, thick * 0.22f, tower * 0.2f, 0.1f, pane);
                                    b.Disc(along * thick, tower * 0.88f, -thick / 2f - 0.1f, thick * 0.11f, pane, 10);
                                }
                                b.Slab(0f, tower * 0.24f, -thick / 2f, thick * 0.2f, tower * 0.14f, 0.1f, pane);
                                if (side == 0)
                                    b.Disc(0f, tower * 0.56f, -thick / 2f - 0.1f, thick * 0.24f, b.Paint(0xF0EBDC), 16);
                                // Small points on the corners
                                b.Taper(-thick * 0.44f, tower, -thick * 0.44f, thick * 0.16f, thick * 0.16f, thick * 0.55f, 0.06f, 0.06f, stone, -1, 0f, false);
                            });
                        }
                        if (isRound)
                        {
                            b.Cylinder(0f, tower, 0f, thick * 0.38f, thick * 0.5f, stone, 8);
                            b.Dome(0f, tower + thick * 0.5f, 0f, thick * 0.44f, spire * 0.6f, top, 10);
                            b.Cylinder(0f, tower + thick * 0.5f + spire * 0.55f, 0f, thick * 0.1f, spire * 0.25f, stone, 8, false);
                        }
                        else
                        {
                            b.Round(0f, tower, 0f, 8, top, true, thick * 0.47f, 0f, thick * 0.26f, spire * 0.45f, 0.1f, spire);
                        }
                        b.Box(0f, tower + spire, 0f, 0.18f, 2f, 0.18f, gold, -1, 0f, false);
                        b.Box(0f, tower + spire + 1.1f, 0f, 1f, 0.18f, 0.18f, gold, -1, 0f, false);
                    });
                }
                if (middle > 0f)
                {
                    b.Round(0f, height, length * 0.2f, 14, stone, true, middle * 0.5f, 0f, middle * 0.5f, middle * 0.72f, middle * 0.55f, middle * 0.72f, middle * 0.55f, middle * 0.78f);
                    for (int i = 0; i < 14; i++)
                        b.At(0f, height, length * 0.2f, i * 360f / 14f + 90f / 7f, () => b.Box(0f, nave * 0.5f, -middle * 0.5f, 0.9f, middle * 0.24f, 0.3f, pane, -1, 0f, false));
                    b.Dome(0f, height + middle * 0.78f, length * 0.2f, middle * 0.5f, middle * 0.55f, roof, 16);
                    b.Cylinder(0f, height + middle * 1.3f, length * 0.2f, middle * 0.09f, middle * 0.24f, stone, 8, false);
                    b.Round(0f, height + middle * 1.54f, length * 0.2f, 8, roof, false, middle * 0.11f, 0f, 0f, middle * 0.16f);
                }
            });
        }

        /// <summary>
        /// A stadium or an arena: rows of seats inside a wall with openings, and a field that can be entered from four sides.
        /// </summary>
        /// <param name="cover">How far the roof comes in, or 0</param>
        /// <param name="arches">Round openings in the wall, as on the old ones</param>
        public static void Bowl(CityBuilder b, float x, float z, float yaw, float length, float width, float height, int seats, int others, int wall, int roof, int field, float cover = 0f, bool arches = false)
        {
            const int SIDES = 40;
            b.Landmark(x, z, yaw, length + 2f, width + 2f, () =>
            {
                int dark = b.Paint(0x34383C);
                V3 On(float side, float less, float y) => new V3(CityMath.Cos(side * 360f / SIDES) * (length / 2f - less), y, CityMath.Sin(side * 360f / SIDES) * (width / 2f - less));
                int rows = Math.Max(3, (int)(height / 1.5f));
                for (int i = 0; i < SIDES; i++)
                {
                    V3 from = On(i - 0.5f, 0.6f, 0f), to = On(i + 0.5f, 0.6f, 0f);
                    float turn = CityBuilder.Direction(from.X, from.Z, to.X, to.Z) - 90f, wide = (to - from).Length + 0.5f;
                    bool isGate = i % (SIDES / 4) < 2;
                    V3 at = On(i, 0.6f, 0f);
                    if (isGate)
                        b.Box(at.X, 5f, at.Z, wide, height - 3f, 1f, wall, -1, turn);
                    else
                        b.Box(at.X, -1f, at.Z, wide, height + 3f, 1f, wall, -1, turn);
                    for (int floor = 0; floor < (int)(height / 5f); floor++)
                        if (!isGate || floor > 0)
                            b.At(at.X, floor * 5f, at.Z, turn, () =>
                            {
                                foreach (float face in new[] { 0f, 180f })
                                    b.At(0f, 0f, 0f, face, () =>
                                    {
                                        b.Slab(0f, 0.8f, -0.5f, wide * 0.5f, 2.6f, 0.06f, dark);
                                        if (arches)
                                            b.Disc(0f, 3.4f, -0.57f, wide * 0.25f, dark, 12);
                                    });
                            });
                    b.Box(at.X, height + 2f, at.Z, wide + 0.2f, 0.5f, 1.6f, roof, -1, turn, false);
                    if (!isGate)
                    {
                        for (int row = 0; row < rows; row++)
                        {
                            float less = 2.2f + (rows - 1 - row) * 1.6f;
                            V3 a = On(i - 0.5f, less, 0f), c = On(i + 0.5f, less, 0f), m = On(i, less, 0f);
                            b.Box(m.X, -1f, m.Z, (c - a).Length + 0.45f, 1.8f + row * (height - 1f) / rows, 1.7f, row % 4 == 3 ? others : seats, -1, CityBuilder.Direction(a.X, a.Z, c.X, c.Z) - 90f);
                        }
                    }
                    if (cover > 0f)
                    {
                        V3 outer = On(i, -0.4f, height + 4.6f), inner = On(i, cover, height + 6.2f);
                        b.Beam(outer, inner, wide + 0.3f, 0.35f, roof, false);
                        if (i % 2 == 0)
                            b.Beam(On(i, 0.6f, height + 2f), On(i, 0.6f, height + 4.8f), 0.4f, 0.4f, dark, false);
                    }
                }
            }, field);
        }

        /// <summary>Two goals on the field of a stadium that is this long</summary>
        public static void Goals(CityBuilder b, float x, float z, float yaw, float length)
        {
            int white = b.Paint(0xF0F0EC);
            b.OnGround(x, z, yaw, () =>
            {
                foreach (float end in new[] { -1f, 1f })
                {
                    foreach (float side in new[] { -2.8f, 2.8f })
                        b.Box(end * length / 2f, 0f, side, 0.16f, 2.5f, 0.16f, white);
                    b.Box(end * length / 2f, 2.5f, 0f, 0.16f, 0.16f, 5.76f, white, -1, 0f, false);
                }
            });
        }

        /// <summary>
        /// Someone on a horse, on a tall block
        /// </summary>
        public static void Rider(CityBuilder b, float x, float z, float yaw, int stone, int bronze, float block = 4f)
        {
            b.OnGround(x, z, yaw, () =>
            {
                b.Box(0f, -0.5f, 0f, 4.4f, 1f, 7f, stone);
                b.Box(0f, 0.5f, 0f, 2.6f, block, 5f, stone);
                b.Box(0f, block + 0.5f, 0f, 3.1f, 0.35f, 5.5f, stone);
                b.At(0f, block + 0.85f, 0f, 0f, () =>
                {
                    b.Beam(new V3(0f, 2.1f, -1.3f), new V3(0f, 2f, 1.4f), 1.1f, 1.2f, bronze);
                    foreach (float side in new[] { -0.36f, 0.36f })
                    {
                        b.Beam(new V3(side, 1.8f, 1.2f), new V3(side, 0f, 1.5f), 0.34f, 0.4f, bronze, false);
                        b.Beam(new V3(side, 1.8f, -1.1f), new V3(side, side > 0f ? 0f : 1.1f, side > 0f ? -1.1f : -1.9f), 0.32f, 0.36f, bronze, false);
                    }
                    b.Beam(new V3(0f, 1f, -1.9f), new V3(-0.36f, 0.5f, -1.6f), 0.28f, 0.3f, bronze, false);
                    b.Beam(new V3(0f, 2.3f, -1.1f), new V3(0f, 3.5f, -1.9f), 0.5f, 0.8f, bronze, false);
                    b.Beam(new V3(0f, 3.6f, -1.7f), new V3(0f, 3f, -2.7f), 0.4f, 0.5f, bronze, false);
                    b.Beam(new V3(0f, 2.3f, 1.3f), new V3(0f, 0.9f, 2f), 0.3f, 0.3f, bronze, false);
                    // The rider lifts an arm.
                    b.Beam(new V3(0f, 2.5f, 0f), new V3(0f, 4f, 0.1f), 0.9f, 0.6f, bronze, false);
                    b.Round(0f, 4.05f, 0.05f, 8, bronze, false, 0.16f, 0f, 0.34f, 0.3f, 0.26f, 0.7f, 0f, 0.8f);
                    foreach (float side in new[] { -1f, 1f })
                        b.Beam(new V3(side * 0.5f, 2.5f, -0.1f), new V3(side * 0.66f, 1.1f, -0.4f), 0.3f, 0.4f, bronze, false);
                    b.Beam(new V3(0.4f, 3.8f, 0f), new V3(0.8f, 4.9f, -0.9f), 0.26f, 0.26f, bronze, false);
                    b.Beam(new V3(-0.4f, 3.7f, 0f), new V3(-0.3f, 2.9f, -1f), 0.26f, 0.26f, bronze, false);
                });
            });
            b.Reserve(x, z, 8f, 8f, yaw);
        }

        /// <summary>
        /// Water inside a low edge of stone, for fountains and gardens that lie far above the sea
        /// </summary>
        public static void Pool(CityBuilder b, float x, float z, float yaw, float width, float depth, int stone)
        {
            b.Landmark(x, z, yaw, width, depth, () =>
            {
                b.Box(0f, -0.3f, 0f, width - 0.6f, 0.55f, depth - 0.6f, b.Paint(0x3F8AB0));
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Box(side * (width / 2f - 0.3f), -0.4f, 0f, 0.6f, 0.95f, depth, stone);
                    b.Box(0f, -0.4f, side * (depth / 2f - 0.3f), width - 1.2f, 0.95f, 0.6f, stone);
                }
            });
        }

        /// <summary>
        /// A sailing ship with three masts on the water. The bow is at -Z.
        /// </summary>
        public static void TallShip(CityBuilder b, float x, float z, float yaw, float length, int hull, int band, bool hasSails)
        {
            int body = b.Paint(hull), stripe = b.Paint(band), deck = b.Planks(0xA88A62), mast = b.Paint(0x7A5A3C), sail = b.Paint(0xF1EAD8), dark = b.Paint(0x2E2A26);
            b.At(x, 0f, z, yaw, () =>
            {
                float w = length * 0.2f, half = length / 2f;
                b.Box(0f, -2f, length * 0.06f, w, 5f, length * 0.7f, body, deck);
                b.Taper(0f, -2f, -half * 0.76f, w * 0.5f, length * 0.14f, 5.8f, w, length * 0.2f, body, deck, 0f, true, 0f, -length * 0.02f);
                b.Box(0f, 3f, half * 0.68f, w, 2.6f, length * 0.2f, body, deck);
                b.Box(0f, 5.6f, half * 0.78f, w * 0.96f, 1.8f, length * 0.1f, stripe, deck);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Box(side * w * 0.5f, 1.5f, length * 0.06f, 0.16f, 0.8f, length * 0.7f, stripe, -1, 0f, false);
                    b.Box(side * (w * 0.5f - 0.1f), 3f, 0f, 0.2f, 0.9f, length * 0.56f, body);
                    for (int i = 0; i < 9; i++)
                        b.Box(side * (w * 0.5f + 0.06f), 1.6f, -length * 0.24f + i * length * 0.066f, 0.12f, 0.6f, 0.7f, dark, -1, 0f, false);
                }
                b.Beam(new V3(0f, 3.6f, -half * 0.84f), new V3(0f, 6.6f, -half * 1.3f), 0.35f, 0.35f, mast, false);
                for (int i = 0; i < 3; i++)
                {
                    float at = (-0.24f + i * 0.27f) * length, high = length * (i == 1 ? 0.86f : 0.72f);
                    b.Cylinder(0f, 2f, at, 0.3f, high, mast, 8);
                    for (int row = 0; row < 3; row++)
                    {
                        float y = 2f + high * (0.3f + row * 0.24f), wide = w * (1.9f - row * 0.42f), tall = high * 0.2f;
                        b.Box(0f, y + tall, at - 0.4f, wide, 0.24f, 0.24f, mast, -1, 0f, false);
                        if (hasSails)
                            b.Taper(0f, y, at - 0.9f, wide * 1.06f, 0.14f, tall, wide * 0.94f, 0.14f, sail, -1, 0f, false, 0f, 0.5f);
                        else
                            b.Box(0f, y + tall - 0.5f, at - 0.4f, wide * 0.9f, 0.5f, 0.5f, sail, -1, 0f, false);
                    }
                    foreach (float side in new[] { -1f, 1f })
                        foreach (float back in new[] { 1f, 3f })
                            b.Beam(new V3(side * w * 0.5f, 3.4f, at + back), new V3(0f, 2f + high * 0.72f, at), 0.08f, 0.08f, dark, false);
                }
            });
            b.Reserve(x, z, length * 0.3f, length * 1.2f, yaw);
        }

        /// <summary>A ball on the ground, flat at its foot</summary>
        public static void Ball(CityBuilder b, float x, float y, float z, float radius, int surface, int sides = 24, float cut = 0.12f)
        {
            const int ROWS = 14;
            var profile = new float[ROWS * 2 + 2];
            for (int i = 0; i <= ROWS; i++)
            {
                float up = CityMath.Lerp(cut * 180f, 180f, i / (float)ROWS);
                profile[i * 2] = CityMath.Sin(up) * radius;
                profile[i * 2 + 1] = radius * (CityMath.Cos(cut * 180f) - CityMath.Cos(up));
            }
            b.Round(x, y, z, sides, surface, true, profile);
        }
    }
}

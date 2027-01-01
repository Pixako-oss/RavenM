using System;
using System.Collections.Generic;

namespace RavenM.Cities
{
    /// <summary>
    /// Cars, and what an army leaves in the streets.
    /// </summary>
    public partial class CityBuilder
    {
        #region Cars

        /// <summary>
        /// A parked car. Stops bullets.
        /// </summary>
        public void Car(float x, float z, float yaw, int color)
        {
            AlongGround(x, z, yaw, () => CarBody(color, Random.Range(0, 3), false));
            Mark(x, z, 2.4f, 5f, yaw, PROP);
        }

        /// <summary>
        /// A burnt car that has been there for a while.
        /// </summary>
        public void Wreck(float x, float z, float yaw)
        {
            AlongGround(x, z, yaw, () =>
            {
                CarBody(Random.Pick(0x6B4633, 0x54463C, 0x7A5138, 0x3F3B39, 0x5E5A52), Random.Range(0, 3), true);
                Only(CityDetail.Near, () =>
                {
                    // Burnt ground, and what fell off
                    int soot = Paint(0x2B2A29), rust = Paint(0x7A5138);
                    Round(0.2f, 0.03f, 0f, 9, soot, false, 2.7f, 0f, 2.6f, 0.02f);
                    for (int i = 0; i < 5; i++)
                        Box(Random.Range(-2.2f, 2.2f), 0f, Random.Range(-3f, 3f), Random.Range(0.15f, 0.5f), 0.08f, Random.Range(0.15f, 0.6f), i % 2 == 0 ? rust : soot, -1, Random.Range(0f, 90f), false);
                    if (Random.Chance(0.5f))
                        At(1.7f, 0.12f, 1.8f, 30f, () => Round(0f, -0.12f, 0f, 8, soot, false, 0.34f, 0f, 0.34f, 0.2f));
                });
            });
            Mark(x, z, 3f, 5.4f, yaw, PROP);
        }

        /// <param name="kind">0 is a sedan, 1 a small car and 2 a van</param>
        private void CarBody(int color, int kind, bool isWreck)
        {
            int body = Paint(color), glass = Paint(isWreck ? 0x1E1D1C : 0x33444E), dark = Paint(0x232425), chrome = Paint(isWreck ? 0x5E5853 : 0xB4B8BA);
            float length = kind == 0 ? 4.5f : kind == 1 ? 3.7f : 4.9f, front = -length / 2f, low = isWreck ? 0.2f : 0.32f;
            float hood = kind == 2 ? 0.6f : kind == 1 ? 0.95f : 1.25f, trunk = kind == 0 ? 0.85f : 0.05f, waist = kind == 2 ? 1f : 0.88f, roof = kind == 2 ? 2.05f : 1.45f;

            // The lower half goes up a bit towards the windshield.
            Box(0f, low, 0f, 1.76f, waist - low - 0.12f, length, body, -1, 0f, false);
            Taper(0f, waist - 0.12f, 0f, 1.76f, length, 0.12f, 1.62f, length - 0.3f, body, -1, 0f, false);
            float cabin = length - hood - trunk, middle = front + hood + cabin / 2f;
            Taper(0f, waist, middle, 1.6f, cabin, roof - waist, 1.3f, Math.Max(0.8f, cabin - (kind == 0 ? 1.15f : 0.65f)), glass, body, 0f, false, 0f, kind == 0 ? 0.05f : 0.15f);
            AddBox(new CityBox { Center = World(0f, waist / 2f, 0f), Size = new V3(1.8f, waist, length), Yaw = turn });
            AddBox(new CityBox { Center = World(0f, (waist + roof) / 2f, middle), Size = new V3(1.5f, roof - waist, cabin * 0.8f), Yaw = turn });

            Only(CityDetail.Near, () =>
            {
                float wheel = 0.33f;
                foreach (float side in new[] { -1f, 1f })
                {
                    foreach (float end in new[] { front + 0.8f, -front - 0.8f })
                    {
                        // Wrecks have lost some.
                        if (isWreck && Random.Chance(0.4f))
                            continue;
                        Wheel(side * 0.8f, isWreck ? 0.24f : wheel, end, wheel, side, dark, chrome);
                    }
                    // Mirrors, handles and the posts between the windows
                    if (!isWreck)
                        Box(side * 0.95f, waist, front + hood + 0.35f, 0.2f, 0.14f, 0.1f, body, -1, 0f, false);
                    Box(side * 0.885f, waist - 0.22f, middle + 0.1f, 0.03f, 0.05f, 0.2f, chrome, -1, 0f, false);
                    Beam(new V3(side * 0.795f, waist, middle), new V3(side * 0.655f, roof, middle + 0.05f), 0.1f, 0.04f, body, false);
                    // Lamps
                    Box(side * 0.62f, waist - 0.36f, front - 0.01f, 0.36f, 0.18f, 0.05f, isWreck ? dark : Paint(0xF1ECD4), -1, 0f, false);
                    Box(side * 0.68f, waist - 0.34f, -front + 0.01f, 0.24f, 0.18f, 0.05f, isWreck ? dark : Paint(0xA82F28), -1, 0f, false);
                }
                Box(0f, low - 0.02f, front - 0.04f, 1.78f, 0.2f, 0.16f, chrome, -1, 0f, false);
                Box(0f, low - 0.02f, -front + 0.04f, 1.78f, 0.2f, 0.16f, chrome, -1, 0f, false);
                Box(0f, waist - 0.38f, front - 0.01f, 0.7f, 0.18f, 0.04f, dark, -1, 0f, false);
                if (isWreck)
                {
                    // The hood is open, and so is a door.
                    Beam(new V3(0f, waist, front + hood), new V3(0f, waist + 0.75f, front + hood - 0.75f), 1.5f, 0.05f, body, false);
                    if (kind != 2)
                        Beam(new V3(0.88f, low + 0.4f, middle - 0.5f), new V3(1.65f, low + 0.4f, middle - 0.95f), 0.06f, 0.6f, body, false);
                }
            });
        }

        private void Wheel(float x, float y, float z, float radius, float side, int tire, int rim)
        {
            const int SIDES = 8;
            float outer = x + side * 0.11f, inner = x - side * 0.11f;
            for (int i = 0; i < SIDES; i++)
            {
                float a = 360f * i / SIDES, b = 360f * (i + 1) / SIDES;
                V3 P(float across, float angle, float r) => World(across, y + CityMath.Cos(angle) * r, z + CityMath.Sin(angle) * r);
                Face(tire, P(-0.11f + x, a, radius), P(-0.11f + x, b, radius), P(0.11f + x, b, radius), P(0.11f + x, a, radius), false);
                V3 middle = World(outer, y, z);
                if (side > 0f)
                {
                    Face(tire, P(outer, a, radius), P(outer, b, radius), P(outer, b, radius * 0.6f), P(outer, a, radius * 0.6f), false);
                    Face(rim, P(outer, a, radius * 0.6f), P(outer, b, radius * 0.6f), middle, middle, false);
                }
                else
                {
                    Face(tire, P(outer, a, radius * 0.6f), P(outer, b, radius * 0.6f), P(outer, b, radius), P(outer, a, radius), false);
                    Face(rim, middle, middle, P(outer, b, radius * 0.6f), P(outer, a, radius * 0.6f), false);
                }
            }
        }

        #endregion

        #region Obstacles

        public void Solid(float x, float y, float z, float width, float height, float depth)
        {
            AddBox(new CityBox { Center = World(x, y + height / 2f, z), Size = new V3(width, height, depth), Yaw = turn });
        }

        /// <summary>
        /// Two or three tank traps: steel beams that are crossed.
        /// </summary>
        public void Hedgehogs(float x, float z, float yaw)
        {
            AlongGround(x, z, yaw, () =>
            {
                for (int i = -1; i <= 1; i++)
                {
                    At(i * 1.75f, 0f, i == 0 ? 0.5f : -0.2f, Random.Range(0f, 90f), () =>
                    {
                        int steel = Paint(Random.Pick(0x6B4F3E, 0x5F544C, 0x74553F));
                        const float R = 0.95f;
                        Beam(new V3(-R * 0.7f, -0.05f, -R * 0.6f), new V3(R * 0.7f, 1.4f, R * 0.6f), 0.17f, 0.17f, steel, false);
                        Beam(new V3(R * 0.8f, -0.05f, -R * 0.5f), new V3(-R * 0.8f, 1.4f, R * 0.5f), 0.17f, 0.17f, steel, false);
                        Beam(new V3(0f, -0.05f, R * 0.9f), new V3(0f, 1.4f, -R * 0.9f), 0.17f, 0.17f, steel, false);
                        Solid(0f, 0f, 0f, 1.1f, 1.25f, 1.1f);
                    });
                }
            });
            Mark(x, z, 5.4f, 2.4f, yaw, PROP);
        }

        /// <summary>
        /// Rolls of barbed wire between posts.
        /// </summary>
        public void Wire(float x, float z, float yaw)
        {
            const float LENGTH = 5f;
            AlongGround(x, z, yaw, () =>
            {
                int metal = Paint(0x8A8B87), wood = Paint(0x5E4A36);
                foreach (float side in new[] { -LENGTH / 2f, 0f, LENGTH / 2f })
                {
                    Beam(new V3(side, 0f, -0.55f), new V3(side, 1.25f, 0.5f), 0.1f, 0.1f, wood, false);
                    Beam(new V3(side, 0f, 0.55f), new V3(side, 1.25f, -0.5f), 0.1f, 0.1f, wood, false);
                }
                Solid(0f, 0f, 0f, LENGTH, 1f, 0.8f);
                Only(CityDetail.Near, () =>
                {
                    const int RINGS = 11, SIDES = 8;
                    const float WIRE = 0.018f;
                    for (int ring = 0; ring < RINGS; ring++)
                    {
                        float step = LENGTH / RINGS, along = -LENGTH / 2f + ring * step;
                        for (int i = 0; i < SIDES; i++)
                        {
                            float a = 360f * i / SIDES, b = 360f * (i + 1) / SIDES;
                            V3 from = new V3(along + step * i / SIDES, 0.5f + CityMath.Cos(a) * 0.48f, CityMath.Sin(a) * 0.48f);
                            V3 to = new V3(along + step * (i + 1f) / SIDES, 0.5f + CityMath.Cos(b) * 0.48f, CityMath.Sin(b) * 0.48f);
                            var w = new V3(WIRE, 0f, 0f);
                            Face(metal, World(from - w), World(to - w), World(to + w), World(from + w), false);
                            Face(metal, World(from + w), World(to + w), World(to - w), World(from - w), false);
                        }
                    }
                });
            });
            Mark(x, z, LENGTH + 0.4f, 1.6f, yaw, PROP);
        }

        /// <summary>
        /// Baskets full of earth.
        /// </summary>
        public void Hesco(float x, float z, float yaw)
        {
            AlongGround(x, z, yaw, () =>
            {
                int cloth = Paint(0xB3A078), dirt = Paint(0x8E7A57), wire = Paint(0x8A8468);
                for (int i = 0; i < 4; i++)
                {
                    float along = (i - 1.5f) * 1.12f, high = 1.35f + (i % 2) * 0.05f;
                    Taper(along, -0.1f, 0f, 1.06f, 1.06f, high, 1.12f, 1.12f, cloth, dirt, 0f, false);
                    Taper(along, high - 0.1f, 0f, 0.9f, 0.9f, 0.14f, 0.4f, 0.4f, dirt, -1, 0f, false);
                    Only(CityDetail.Near, () =>
                    {
                        for (float y = 0.2f; y < 1.2f; y += 0.33f)
                            Box(along, y, 0f, 1.13f, 0.025f, 1.13f, wire, -1, 0f, false);
                        foreach (float edge in new[] { -0.55f, 0.55f })
                            Box(along + edge, 0f, 0f, 0.04f, high - 0.05f, 1.15f, wire, -1, 0f, false);
                    });
                }
                Solid(0f, 0f, 0f, 4.5f, 1.35f, 1.1f);
            });
            Mark(x, z, 4.9f, 1.7f, yaw, PROP);
        }

        /// <summary>
        /// Pyramids of concrete against tanks.
        /// </summary>
        public void Teeth(float x, float z, float yaw)
        {
            AlongGround(x, z, yaw, () =>
            {
                int concrete = Concrete(0xB1AEA5);
                for (int i = 0; i < 5; i++)
                {
                    float along = (i % 3 - 1) * 1.9f + (i > 2 ? 0.95f : 0f), across = i > 2 ? 0.75f : -0.75f;
                    Box(along, -0.15f, across, 1.25f, 0.35f, 1.25f, concrete, -1, 0f, false);
                    Taper(along, 0.2f, across, 1f, 1f, 0.85f, 0.35f, 0.35f, concrete, -1, 0f, false);
                    Solid(along, 0f, across, 0.95f, 1f, 0.95f);
                }
            });
            Mark(x, z, 6f, 3.2f, yaw, PROP);
        }

        /// <summary>
        /// Barrels for fuel, and boxes with ammunition.
        /// </summary>
        public void Drums(float x, float z, float yaw)
        {
            AlongGround(x, z, yaw, () =>
            {
                int[] paints = { Paint(0x5A6244), Paint(0x7A3F2F), Paint(0x4A5A66) };
                float[] spots = { -0.9f, 0f, -0.25f, 0.1f, -0.6f, -0.6f };
                for (int i = 0; i < 3; i++)
                {
                    int paint = paints[(i + Random.Range(0, 3)) % 3];
                    Round(spots[i * 2], 0f, spots[i * 2 + 1], 10, paint, false, 0.3f, 0f, 0.3f, 0.3f, 0.33f, 0.31f, 0.3f, 0.34f, 0.3f, 0.6f, 0.33f, 0.61f, 0.3f, 0.64f, 0.3f, 0.92f);
                }
                Solid(-0.6f, 0f, -0.15f, 1.3f, 0.92f, 1.2f);
                int green = Paint(0x59613F), light = Paint(0x737B55);
                Box(0.95f, 0f, 0f, 1.25f, 0.5f, 0.7f, green, light);
                Box(1f, 0.5f, 0.05f, 1.15f, 0.42f, 0.62f, green, light, 8f);
                Box(0.95f, 0.18f, -0.36f, 0.5f, 0.08f, 0.04f, Paint(0xD9D2A8), -1, 0f, false);
            });
            Mark(x, z, 3.6f, 2f, yaw, PROP);
        }

        /// <summary>
        /// Sandbags around a spot, with an opening at the back.
        /// </summary>
        public void Nest(float x, float z, float yaw)
        {
            AlongGround(x, z, yaw, () =>
            {
                const int BAGS = 9;
                for (int row = 0; row < 3; row++)
                {
                    for (int i = 0; i < BAGS; i++)
                    {
                        float angle = -118f + 236f * (i + (row % 2) * 0.5f) / BAGS;
                        At(CityMath.Sin(angle) * 1.75f, row * 0.31f - 0.03f, CityMath.Cos(angle) * -1.75f, -angle, () =>
                            Bag(0f, 0f, 0f, 0.86f));
                    }
                }
                for (int i = 0; i < 5; i++)
                {
                    float angle = -94f + 47f * i;
                    At(CityMath.Sin(angle) * 1.75f, 0f, CityMath.Cos(angle) * -1.75f, -angle, () => Solid(0f, 0f, 0f, 1.55f, 0.92f, 0.45f));
                }
            });
            Mark(x, z, 4.6f, 4.6f, yaw, PROP);
        }

        private void Bag(float x, float y, float z, float length)
        {
            int cloth = Paint(Random.Pick(0xA8946A, 0x9A875F, 0xB29E74, 0x928058));
            Taper(x, y, z, length, 0.5f, 0.17f, length * 1.02f, 0.54f, cloth, -1, Random.Range(-4f, 4f), false);
            Taper(x, y + 0.17f, z, length * 1.02f, 0.54f, 0.15f, length * 0.82f, 0.34f, cloth, -1, 0f, false);
        }

        public void Sandbags(float x, float z, float yaw, float length = 4f)
        {
            AlongGround(x, z, yaw, () =>
            {
                const float BAG = 0.8f;
                for (int row = 0; row < 3; row++)
                {
                    int bags = (int)(length / BAG) - row % 2;
                    for (int i = 0; i < bags; i++)
                        Bag((i - (bags - 1) / 2f) * BAG, row * 0.31f - 0.03f, Random.Range(-0.04f, 0.04f), BAG * 0.98f);
                }
                Solid(0f, 0f, 0f, length, 0.95f, 0.5f);
            });
            Mark(x, z, length + 0.4f, 1.4f, yaw, PROP);
        }

        /// <summary>
        /// A tent with a net over it, and boxes in its shade.
        /// </summary>
        public void Camp(float x, float z, float yaw)
        {
            AlongGround(x, z, yaw, () =>
            {
                int cloth = Paint(0x66704A), dark = Paint(0x525B3C), pole = Paint(0x4A3B2E);
                Gable(0f, 1.9f, 0f, 6f, 4.6f, 1.3f, cloth, dark, 0f, false);
                Face(dark, World(-3f, 3.2f, 0f), World(-3f, 1.9f, -2.3f), World(3f, 1.9f, -2.3f), World(3f, 3.2f, 0f), false);
                Face(dark, World(3f, 3.2f, 0f), World(3f, 1.9f, 2.3f), World(-3f, 1.9f, 2.3f), World(-3f, 3.2f, 0f), false);
                foreach (float sx in new[] { -2.9f, 2.9f })
                {
                    foreach (float sz in new[] { -2.2f, 2.2f })
                        Box(sx, 0f, sz, 0.12f, 1.95f, 0.12f, pole);
                }
                Box(-1.6f, 0f, 1f, 1.6f, 0.75f, 0.8f, Planks());
                Box(1.4f, 0f, 1.3f, 1.2f, 0.9f, 0.7f, Paint(0x59613F));
                Box(1.5f, 0.9f, 1.3f, 0.9f, 0.4f, 0.6f, Paint(0x737B55));
            });
            Mark(x, z, 7f, 5.5f, yaw, PROP);
        }

        /// <summary>
        /// Roadblocks that leave half of the road free, first on one side and then on the other.
        /// </summary>
        public void Checkpoints(int most = 9)
        {
            int count = 0;
            for (int index = 0; index < Roads.Count && count < most; index++)
            {
                var road = Roads[index];
                if (road.Width < 11.5f || road.Path.Count < 16)
                    continue;
                int at = Random.Range(road.Path.Count / 3, road.Path.Count * 2 / 3);
                if (at + 4 >= road.Path.Count)
                    continue;
                bool isFree = true;
                foreach (int i in new[] { at, at + 3 })
                {
                    isFree &= !OnOtherRoad(road.Path[i], index) && road.Path[i].X * road.Path[i].X + road.Path[i].Z * road.Path[i].Z < 270f * 270f;
                    foreach (var point in Map.Points)
                        isFree &= Flat(point.Position, road.Path[i]) > 24f;
                    foreach (var vehicle in Map.Vehicles)
                        isFree &= Flat(vehicle.Position, road.Path[i]) > 14f;
                }
                if (!isFree)
                    continue;
                count++;
                Block(road, at, 1f);
                Block(road, at + 3, -1f);
            }

            void Block(CityRoad road, int i, float side)
            {
                var spot = road.Path[i];
                float yaw = Direction(spot.X, spot.Z, road.Path[i + 1].X, road.Path[i + 1].Z);
                float away = side * road.Width / 4f, x = spot.X + CityMath.Cos(yaw) * away, z = spot.Z - CityMath.Sin(yaw) * away;
                if (!IsFree(x, z, 5f, 2f, yaw, BUILT | PROP))
                    return;
                switch (Random.Range(0, 4))
                {
                    case 0:
                        Hedgehogs(x, z, yaw);
                        break;
                    case 1:
                        Barrier(x - CityMath.Cos(yaw) * 1.6f, z + CityMath.Sin(yaw) * 1.6f, yaw);
                        Barrier(x + CityMath.Cos(yaw) * 1.6f, z - CityMath.Sin(yaw) * 1.6f, yaw);
                        break;
                    case 2:
                        Wire(x, z, yaw);
                        break;
                    default:
                        Sandbags(x, z, yaw, 4.8f);
                        break;
                }
            }
        }

        /// <summary>
        /// Abandoned cars that stand across the edge of the road.
        /// </summary>
        public void Wrecks(float chance)
        {
            for (int index = 0; index < Roads.Count; index++)
            {
                var road = Roads[index];
                if (road.Width < 9f)
                    continue;
                for (int i = 3; i + 3 < road.Path.Count; i += 3)
                {
                    if (!Random.Chance(chance) || OnOtherRoad(road.Path[i], index))
                        continue;
                    int side = Random.Chance(0.5f) ? 1 : -1;
                    float yaw = Direction(road.Path[i].X, road.Path[i].Z, road.Path[i + 1].X, road.Path[i + 1].Z);
                    // Leaves more than half of the road free.
                    float away = side * (road.Width / 2f - 0.6f), x = road.Path[i].X + CityMath.Cos(yaw) * away, z = road.Path[i].Z - CityMath.Sin(yaw) * away;
                    if (IsFree(x, z, 4f, 6f, yaw, RESERVED | BUILT | PROP) && IsFree(road.Path[i].X, road.Path[i].Z, road.Width, 14f, yaw, PROP))
                        Wreck(x, z, yaw + Random.Range(-28f, 28f) + (Random.Chance(0.5f) ? 180f : 0f));
                }
            }
        }

        #endregion
    }
}

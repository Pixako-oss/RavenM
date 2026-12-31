using System;
using System.Collections.Generic;

namespace RavenM.Cities
{
    public enum CityTree
    {
        Round,
        Pine,
        Palm,
        Acacia,
        Poplar,
        Blossom,
        Bush,
    }

    /// <summary>
    /// Everything smaller than a house, and what the battle needs.
    /// </summary>
    public partial class CityBuilder
    {
        #region Things

        public void Tree(CityTree kind, float x, float z, float size = 1f, int leaves = -1)
        {
            size *= Random.Range(0.85f, 1.2f);
            float yaw = Random.Range(0f, 360f);
            OnGround(x, z, yaw, () =>
            {
                int bark = Paint(0x5B4636);
                void Trunk(float radius, float height)
                {
                    Round(0f, -0.4f, 0f, 5, bark, false, radius, 0f, radius * 0.7f, height + 0.4f);
                    Map.Boxes.Add(new CityBox { Center = World(0f, height / 2f, 0f), Size = new V3(radius * 1.8f, height, radius * 1.8f), Yaw = turn });
                }

                switch (kind)
                {
                    case CityTree.Pine:
                    {
                        int green = Paint(leaves == -1 ? Random.Pick(0x2F4F36, 0x35573A, 0x2A4732) : leaves);
                        Trunk(0.28f * size, 2.4f * size);
                        for (int i = 0; i < 3; i++)
                            Round(0f, (1.6f + i * 2.1f) * size, 0f, 7, green, false, (2.5f - i * 0.65f) * size, 0f, 0f, 3.6f * size);
                        break;
                    }
                    case CityTree.Palm:
                    {
                        int green = Paint(leaves == -1 ? Random.Pick(0x5E7F3A, 0x6B8A42) : leaves);
                        float height = 7.5f * size;
                        Trunk(0.24f * size, height);
                        for (int i = 0; i < 8; i++)
                        {
                            At(0f, height, 0f, i * 45f + 10f, () =>
                            {
                                Leaf(new V3(0f, 0f, 0f), new V3(0f, 0.5f * size, 1.7f * size), 0.75f * size, green);
                                Leaf(new V3(0f, 0.5f * size, 1.7f * size), new V3(0f, -0.9f * size, 3.4f * size), 0.6f * size, green);
                            });
                        }
                        break;
                    }
                    case CityTree.Acacia:
                    {
                        int green = Paint(leaves == -1 ? Random.Pick(0x6E7B3C, 0x7A8443) : leaves);
                        Trunk(0.26f * size, 4.4f * size);
                        Round(0f, 4.1f * size, 0f, 9, green, false, 1f * size, 0f, 4f * size, 0.8f * size, 3.2f * size, 1.6f * size, 0f, 2f * size);
                        break;
                    }
                    case CityTree.Poplar:
                    {
                        int green = Paint(leaves == -1 ? Random.Pick(0x4F6B3A, 0x577440) : leaves);
                        Trunk(0.24f * size, 2f * size);
                        Round(0f, 1.4f * size, 0f, 7, green, false, 0.5f * size, 0f, 1.3f * size, 2.2f * size, 1f * size, 5.5f * size, 0f, 9f * size);
                        break;
                    }
                    case CityTree.Bush:
                    {
                        int green = Paint(leaves == -1 ? Random.Pick(0x4C6B3B, 0x55763F) : leaves);
                        Round(0f, -0.2f, 0f, 7, green, false, 1f * size, 0f, 1.2f * size, 0.6f * size, 0.7f * size, 1.3f * size, 0f, 1.6f * size);
                        break;
                    }
                    default:
                    {
                        int green = Paint(leaves != -1 ? leaves : kind == CityTree.Blossom ? Random.Pick(0xE7AEBF, 0xEFC2CE, 0xDE9BB0) : Random.Pick(0x4F7038, 0x5A7D3F, 0x486834));
                        Trunk(0.3f * size, 2.9f * size);
                        Round(0f, 2.2f * size, 0f, 8, green, false, 1f * size, 0f, 2.6f * size, 1.2f * size, 2.4f * size, 2.8f * size, 1.2f * size, 4.2f * size, 0f, 4.7f * size);
                        break;
                    }
                }
            });
            Mark(x, z, 1.4f, 1.4f, 0f, PROP);
        }

        /// <summary>
        /// A flat leaf that can be seen from both sides.
        /// </summary>
        private void Leaf(V3 from, V3 to, float width, int surface)
        {
            V3 a = World(from.X - width / 2f, from.Y, from.Z), b = World(to.X - width / 2f, to.Y, to.Z);
            V3 c = World(to.X + width / 2f, to.Y, to.Z), d = World(from.X + width / 2f, from.Y, from.Z);
            Face(surface, a, b, c, d, false);
            Face(surface, d, c, b, a, false);
        }

        /// <summary>
        /// Trees on both sides of a road.
        /// </summary>
        public void Avenue(CityRoad road, CityTree kind, float spacing, float offset, float size = 1f)
        {
            float since = spacing / 2f;
            for (int i = 1; i < road.Path.Count; i++)
            {
                since += Flat(road.Path[i - 1], road.Path[i]);
                if (since < spacing)
                    continue;
                since = 0f;
                float yaw = Direction(road.Path[i - 1].X, road.Path[i - 1].Z, road.Path[i].X, road.Path[i].Z);
                foreach (int side in new[] { -1, 1 })
                {
                    float away = side * (road.Width / 2f + offset);
                    float x = road.Path[i].X + CityMath.Cos(yaw) * away, z = road.Path[i].Z - CityMath.Sin(yaw) * away;
                    if (IsFree(x, z, 2f, 2f, 0f))
                        Tree(kind, x, z, size);
                }
            }
        }

        /// <summary>
        /// Tries to place something at random spots inside a circle.
        /// </summary>
        public void Scatter(int count, float x, float z, float radius, float space, Action<float, float> place, Func<float, float, bool> where = null)
        {
            for (int i = 0; i < count; i++)
            {
                float px = x + Random.Range(-radius, radius), pz = z + Random.Range(-radius, radius);
                if ((px - x) * (px - x) + (pz - z) * (pz - z) <= radius * radius && (where == null || where(px, pz)) && IsFree(px, pz, space, space, 0f))
                    place(px, pz);
            }
        }

        /// <summary>
        /// Small gardens wherever there is still some space.
        /// </summary>
        public void Gardens(int count, int grass, CityTree kind, float reach = 270f, float size = 0.9f)
        {
            Scatter(count, 0f, 0f, reach, 15f, (x, z) =>
            {
                float radius = Random.Range(5f, 9f);
                CoverNear(x, z, radius, grass, (px, pz) => (px - x) * (px - x) + (pz - z) * (pz - z) < radius * radius);
                int trees = Random.Range(1, 4);
                for (int i = 0; i < trees; i++)
                    Tree(kind, x + CityMath.Sin(i * 130f) * radius * 0.6f, z + CityMath.Cos(i * 130f) * radius * 0.6f, size);
                if (Random.Chance(0.5f))
                    Tree(CityTree.Bush, x + 1.5f, z - radius * 0.5f);
            });
        }

        public void Lamp(float x, float z)
        {
            OnGround(x, z, Random.Range(0, 4) * 90f, () =>
            {
                int metal = Paint(0x3C4144);
                Round(0f, 0f, 0f, 6, metal, true, 0.12f, 0f, 0.08f, 6f);
                Box(0f, 5.9f, -0.7f, 0.2f, 0.15f, 1.6f, metal, -1, 0f, false);
                Box(0f, 5.75f, -1.3f, 0.35f, 0.15f, 0.6f, Paint(0xF4EBC8), -1, 0f, false);
            });
            Mark(x, z, 1f, 1f, 0f, PROP);
        }

        /// <summary>
        /// A parked car. Stops bullets.
        /// </summary>
        public void Car(float x, float z, float yaw, int color)
        {
            OnGround(x, z, yaw, () =>
            {
                int body = Paint(color), glass = Paint(0x2B3942), tire = Paint(0x1E1F20);
                Box(0f, 0.35f, 0f, 1.8f, 0.65f, 4.3f, body);
                Taper(0f, 1f, 0.2f, 1.7f, 2.5f, 0.55f, 1.4f, 1.7f, glass, body);
                foreach (float side in new[] { -0.8f, 0.8f })
                {
                    foreach (float end in new[] { -1.35f, 1.35f })
                        Box(side, 0f, end, 0.3f, 0.65f, 0.65f, tire, -1, 0f, false);
                }
                Box(0f, 0.65f, -2.16f, 1.5f, 0.15f, 0.05f, Paint(0xE9E4CF), -1, 0f, false);
                Box(0f, 0.65f, 2.16f, 1.5f, 0.15f, 0.05f, Paint(0x9E2F2A), -1, 0f, false);
            });
            Mark(x, z, 2.4f, 5f, yaw, PROP);
        }

        public void Bus(float x, float z, float yaw, int color, bool tall = false)
        {
            OnGround(x, z, yaw, () =>
            {
                int body = Paint(color), glass = Paint(0x2B3942);
                float height = tall ? 4f : 2.7f;
                Box(0f, 0.4f, 0f, 2.5f, height, 10f, body);
                Box(0f, 1.5f, 0f, 2.56f, 0.9f, 9.2f, glass, -1, 0f, false);
                if (tall)
                    Box(0f, 3.1f, 0f, 2.56f, 0.9f, 9.6f, glass, -1, 0f, false);
                foreach (float end in new[] { -3f, 3f })
                    Box(0f, 0f, end, 2.45f, 0.9f, 1f, Paint(0x1E1F20));
            });
            Mark(x, z, 3f, 10.5f, yaw, PROP);
        }

        public void Barrier(float x, float z, float yaw)
        {
            OnGround(x, z, yaw, () =>
            {
                int gray = Paint(0xB4B2A9);
                Box(0f, -0.2f, 0f, 3f, 0.45f, 0.8f, gray);
                Taper(0f, 0.25f, 0f, 3f, 0.6f, 0.85f, 3f, 0.3f, gray);
            });
            Mark(x, z, 3.4f, 1.2f, yaw, PROP);
        }

        public void Sandbags(float x, float z, float yaw, float length = 4f)
        {
            OnGround(x, z, yaw, () =>
            {
                for (int row = 0; row < 3; row++)
                    Box(0f, row * 0.36f - 0.05f, 0f, length - row * 0.35f, 0.36f, 0.95f - row * 0.14f, Paint(row % 2 == 0 ? 0xA8946A : 0x9A875F));
            });
            Mark(x, z, length + 0.4f, 1.4f, yaw, PROP);
        }

        public void Crates(float x, float z, float yaw)
        {
            OnGround(x, z, yaw, () =>
            {
                int wood = Planks(0x94713F);
                Box(0f, -0.1f, 0f, 1.5f, 1.5f, 1.5f, wood);
                Box(1.55f, -0.1f, 0.2f, 1.3f, 1.2f, 1.3f, wood, -1, 12f);
                if (Random.Chance(0.5f))
                    Box(0.1f, 1.4f, 0f, 1.1f, 1.1f, 1.1f, wood, -1, 20f);
            });
            Mark(x, z, 4f, 2.4f, yaw, PROP);
        }

        public void Container(float x, float z, float yaw, int color, int stacked = 1)
        {
            OnGround(x, z, yaw, () =>
            {
                for (int i = 0; i < stacked; i++)
                    Box(0f, i * 2.6f - 0.05f, 0f, 2.5f, 2.6f, 6.2f, Corrugated(i == 0 ? color : Random.Pick(0xA33D2E, 0x2F5E86, 0x3E7350, 0xC08A2E)), -1, Random.Range(-1.5f, 1.5f));
            });
            Mark(x, z, 3f, 6.8f, yaw, PROP);
        }

        public void Stall(float x, float z, float yaw, int cloth)
        {
            OnGround(x, z, yaw, () =>
            {
                Box(0f, -0.1f, 0f, 3f, 1.15f, 1.1f, Planks());
                foreach (float side in new[] { -1.5f, 1.5f })
                {
                    Box(side, 0f, -0.9f, 0.1f, 2.3f, 0.1f, Paint(0x5B4636), -1, 0f, false);
                    Box(side, 0f, 0.9f, 0.1f, 2.6f, 0.1f, Paint(0x5B4636), -1, 0f, false);
                }
                Beam(new V3(0f, 2.3f, -1.3f), new V3(0f, 2.75f, 1.2f), 3.5f, 0.08f, Paint(cloth), false);
                Box(-0.7f, 1.05f, 0f, 1f, 0.3f, 0.7f, Paint(0xC7702D), -1, 0f, false);
                Box(0.6f, 1.05f, 0f, 1f, 0.3f, 0.7f, Paint(0x7F9B3A), -1, 0f, false);
            });
            Mark(x, z, 4f, 3f, yaw, PROP);
        }

        public void Bench(float x, float z, float yaw)
        {
            OnGround(x, z, yaw, () =>
            {
                Box(0f, 0f, 0f, 2.2f, 0.5f, 0.5f, Planks());
                Box(0f, 0.5f, 0.25f, 2.2f, 0.5f, 0.1f, Planks());
            });
            Mark(x, z, 2.6f, 1f, yaw, PROP);
        }

        public void Fountain(float x, float z, float radius, int stone)
        {
            OnGround(x, z, 0f, () =>
            {
                Round(0f, -0.3f, 0f, 16, stone, true, radius, 0f, radius, 1.1f, radius - 0.5f, 1.1f, radius - 0.5f, 0.6f);
                Round(0f, 0.75f, 0f, 16, Paint(0x5E8FA6), false, radius - 0.4f, 0f, radius - 0.4f, 0.02f);
                Round(0f, 0f, 0f, 10, stone, true, 0.8f, 0f, 0.5f, 2.2f, radius * 0.45f, 2.6f, radius * 0.45f, 2.9f, 0.3f, 3f, 0.3f, 4.4f, 0f, 4.8f);
            });
            Mark(x, z, radius * 2f, radius * 2f, 0f, PROP);
        }

        /// <summary>
        /// A person of stone or bronze on a block.
        /// </summary>
        public void Statue(float x, float z, float yaw, float height, int stone, int figure)
        {
            OnGround(x, z, yaw, () =>
            {
                float s = height / 6f;
                Box(0f, -0.3f, 0f, 3.2f * s, 0.8f, 3.2f * s, stone);
                Taper(0f, 0.4f, 0f, 2.4f * s, 2.4f * s, 2.6f * s, 1.9f * s, 1.9f * s, stone);
                At(0f, 0.4f + 2.6f * s, 0f, 0f, () =>
                {
                    Taper(0f, 0f, 0f, 1f * s, 0.9f * s, 1.5f * s, 0.7f * s, 0.5f * s, figure);
                    Taper(0f, 1.5f * s, 0f, 0.7f * s, 0.5f * s, 1f * s, 1f * s, 0.5f * s, figure);
                    Dome(0f, 2.55f * s, 0f, 0.3f * s, 0.6f * s, figure, 8, false);
                    Beam(new V3(0.45f * s, 2.3f * s, 0f), new V3(0.9f * s, 3f * s, -0.3f * s), 0.2f * s, 0.2f * s, figure, false);
                });
            });
            Mark(x, z, height * 0.6f, height * 0.6f, yaw, PROP);
        }

        private static readonly Dictionary<char, string> LETTERS = new Dictionary<char, string>
        {
            // 5 rows of 4, from the top.
            { 'A', ".XX.X..XXXXXX..XX..X" }, { 'B', "XXX.X..XXXX.X..XXXX." }, { 'C', ".XXXX...X...X....XXX" }, { 'D', "XXX.X..XX..XX..XXXX." },
            { 'E', "XXXXX...XXX.X...XXXX" }, { 'F', "XXXXX...XXX.X...X..." }, { 'G', ".XXXX...X.XXX..X.XXX" }, { 'H', "X..XX..XXXXXX..XX..X" },
            { 'I', "XXX..X...X...X..XXX." }, { 'K', "X..XX.X.XX..X.X.X..X" }, { 'L', "X...X...X...X...XXXX" }, { 'M', "X..XXXXXXXXXX..XX..X" },
            { 'N', "X..XXX.XX.XXX..XX..X" }, { 'O', ".XX.X..XX..XX..X.XX." }, { 'P', "XXX.X..XXXX.X...X..." }, { 'R', "XXX.X..XXXX.X.X.X..X" },
            { 'S', ".XXXX....XX....XXXX." }, { 'T', "XXX..X...X...X...X.." }, { 'U', "X..XX..XX..XX..X.XX." }, { 'V', "X..XX..XX..XX..X.XX." },
            { 'W', "X..XX..XXXXXXXXXX..X" }, { 'Y', "X..XX..X.XX..X...X.." }, { ' ', "...................." },
        };

        /// <summary>
        /// Letters that stand upright, and are read from the front.
        /// </summary>
        public void Sign(string text, float x, float y, float z, float yaw, float size, int surface, float depth = 0.3f)
        {
            At(x, y, z, yaw, () =>
            {
                float pixel = size / 5f, left = -(text.Length * 5 - 1) * pixel / 2f;
                for (int i = 0; i < text.Length; i++)
                {
                    string letter = LETTERS[text[i]];
                    for (int row = 0; row < 5; row++)
                    {
                        // One box for all neighbors in a row.
                        for (int column = 0; column < 4; column++)
                        {
                            int end = column;
                            while (end < 4 && letter[row * 4 + end] == 'X')
                                end++;
                            if (end == column)
                                continue;
                            Box(left + (i * 5 + (column + end) / 2f) * pixel, (4 - row) * pixel, 0f, (end - column) * pixel, pixel, depth, surface, -1, 0f, false);
                            column = end;
                        }
                    }
                }
            });
        }

        /// <summary>
        /// A thick wall between two spots that follows the ground.
        /// </summary>
        public void LongWall(float ax, float az, float bx, float bz, float height, float thickness, int surface, bool battlements)
        {
            float length = (float)Math.Sqrt((bx - ax) * (bx - ax) + (bz - az) * (bz - az)), yaw = Direction(ax, az, bx, bz) - 90f;
            int parts = Math.Max(1, (int)(length / 14f));
            for (int i = 0; i < parts; i++)
            {
                float t = (i + 0.5f) / parts, x = CityMath.Lerp(ax, bx, t), z = CityMath.Lerp(az, bz, t), part = length / parts;
                GroundUnder(x, z, part, thickness, yaw, out float lowest, out float highest);
                At(x, lowest - 1f, z, yaw, () =>
                {
                    float top = highest - lowest + 1f + height;
                    Box(0f, 0f, 0f, part + 0.05f, top, thickness, surface);
                    if (!battlements)
                        return;
                    for (float along = -part / 2f + 0.8f; along < part / 2f; along += 2.6f)
                    {
                        Box(along, top, -thickness / 2f + 0.25f, 1.4f, 1.1f, 0.5f, surface, -1, 0f, false);
                        Box(along, top, thickness / 2f - 0.25f, 1.4f, 1.1f, 0.5f, surface, -1, 0f, false);
                    }
                });
                Mark(x, z, part, thickness + 1f, yaw, BUILT);
            }
        }

        /// <summary>
        /// Cars at the side of the roads, mostly with some space between them.
        /// </summary>
        public void ParkedCars(float chance, params int[] colors)
        {
            foreach (var road in Roads)
            {
                if (road.Width < 9f)
                    continue;
                for (int i = 2; i + 2 < road.Path.Count; i += 2)
                {
                    if (!Random.Chance(chance))
                        continue;
                    int side = Random.Chance(0.5f) ? 1 : -1;
                    float yaw = Direction(road.Path[i].X, road.Path[i].Z, road.Path[i + 1].X, road.Path[i + 1].Z);
                    float away = side * (road.Width / 2f + 1.6f);
                    float x = road.Path[i].X + CityMath.Cos(yaw) * away, z = road.Path[i].Z - CityMath.Sin(yaw) * away;
                    if (IsFree(x, z, 1.8f, 5f, yaw))
                        Car(x, z, yaw + (side > 0 ? 0f : 180f) + Random.Range(-4f, 4f), Random.Pick(colors));
                }
            }
        }

        public void Lamps(float spacing = 34f)
        {
            foreach (var road in Roads)
            {
                float since = 0f;
                int side = 1;
                for (int i = 1; i < road.Path.Count; i++)
                {
                    since += Flat(road.Path[i - 1], road.Path[i]);
                    if (since < spacing)
                        continue;
                    since = 0f;
                    side = -side;
                    float yaw = Direction(road.Path[i - 1].X, road.Path[i - 1].Z, road.Path[i].X, road.Path[i].Z);
                    float away = side * (road.Width / 2f + 3f);
                    float x = road.Path[i].X + CityMath.Cos(yaw) * away, z = road.Path[i].Z - CityMath.Sin(yaw) * away;
                    if (IsFree(x, z, 1.2f, 1.2f, 0f))
                        Lamp(x, z);
                }
            }
        }

        #endregion

        #region Battle

        /// <summary>
        /// A place that both teams fight for. Has to come after the roads and before the houses.
        /// </summary>
        public int Point(string name, float x, float z, int owner = -1, float open = 13f, float captureRange = 18f, float protectRange = 68f)
        {
            ReserveCircle(x, z, open);
            Map.Points.Add(new CityPoint
            {
                Name = name,
                Owner = owner,
                Position = new V3(x, Height(x, z), z),
                CaptureRange = captureRange,
                ProtectRange = protectRange,
            });
            return Map.Points.Count - 1;
        }

        public void Link(params int[] pairs)
        {
            for (int i = 0; i + 1 < pairs.Length; i += 2)
                Map.Points[pairs[i]].Links.Add(pairs[i + 1]);
        }

        public void LinkByWater(params int[] pairs)
        {
            for (int i = 0; i + 1 < pairs.Length; i += 2)
                Map.Points[pairs[i]].WaterLinks.Add(pairs[i + 1]);
        }

        /// <summary>
        /// Parks vehicles next to the roads around a point, where they can drive off.
        /// </summary>
        public void Vehicles(int point, params CityVehicleType[] types)
        {
            var center = Map.Points[point].Position;
            foreach (var type in types)
            {
                bool flies = type == CityVehicleType.AttackHelicopter || type == CityVehicleType.TransportHelicopter;
                float width = flies ? 17f : type == CityVehicleType.Tank || type == CityVehicleType.Apc ? 6f : 4.5f, length = flies ? 17f : width + 4f;
                float best = float.MaxValue, bestX = 0f, bestZ = 0f, bestYaw = 0f;

                foreach (var road in Roads)
                {
                    for (int i = 1; i + 1 < road.Path.Count; i++)
                    {
                        var spot = road.Path[i];
                        float yaw = Direction(road.Path[i - 1].X, road.Path[i - 1].Z, road.Path[i + 1].X, road.Path[i + 1].Z);
                        foreach (int side in new[] { -1, 1 })
                        {
                            float away = side * (road.Width / 2f + width / 2f + 1f);
                            float x = spot.X + CityMath.Cos(yaw) * away, z = spot.Z - CityMath.Sin(yaw) * away;
                            float distance = Flat(center, new V3(x, 0f, z));
                            // Not on the flag itself.
                            if (distance < 15f + width / 2f || distance > Map.Points[point].ProtectRange - 6f || distance >= best)
                                continue;
                            if (!IsFree(x, z, width, length, yaw, ROAD | BUILT | PROP, 1.2f) || !IsFree(x, z, 0.1f, 0.1f, 0f, ROAD | BUILT | PROP, 1.2f))
                                continue;
                            GroundUnder(x, z, width, length, yaw, out float lowest, out float highest);
                            if (highest - lowest > 1.2f)
                                continue;
                            best = distance;
                            bestX = x;
                            bestZ = z;
                            bestYaw = yaw;
                        }
                    }
                }
                if (best == float.MaxValue)
                    throw new InvalidOperationException($"{Map.Name} has no space for a {type} at {Map.Points[point].Name}");
                VehicleAt(type, bestX, bestZ, bestYaw);
            }
        }

        public void VehicleAt(CityVehicleType type, float x, float z, float yaw)
        {
            bool boat = type == CityVehicleType.Dinghy || type == CityVehicleType.AttackBoat;
            bool flies = type == CityVehicleType.AttackHelicopter || type == CityVehicleType.TransportHelicopter || type == CityVehicleType.Jet || type == CityVehicleType.Bomber;
            Map.HasBoats |= boat;
            Map.HasAircraft |= flies;
            Map.Vehicles.Add(new CityVehicle
            {
                Type = type,
                Position = new V3(x, boat ? 0.4f : Height(x, z) + 1f, z),
                Yaw = yaw,
                RespawnTime = flies || type == CityVehicleType.Tank ? 50f : 25f,
            });
            float size = flies ? 16f : 6f;
            Mark(x, z, size, size + 3f, yaw, PROP | RESERVED);
        }

        public void Turret(CityTurretType type, float x, float z, float yaw)
        {
            Map.Turrets.Add(new CityTurret { Type = type, Position = new V3(x, Height(x, z) + 0.05f, z), Yaw = yaw });
            Mark(x, z, 3f, 3f, yaw, PROP);
            if (type == CityTurretType.MachineGun)
                Sandbags(x + CityMath.Sin(yaw) * 1.7f, z + CityMath.Cos(yaw) * 1.7f, yaw, 3.4f);
        }

        /// <summary>
        /// Things to hide behind around all points, and along the ways between them.
        /// </summary>
        public void Covers(int perPoint = 9, int between = 5, params Action<float, float, float>[] things)
        {
            foreach (var point in Map.Points)
            {
                float start = Random.Range(0f, 360f);
                for (int i = 0; i < perPoint; i++)
                {
                    float angle = start + 360f * i / perPoint + Random.Range(-12f, 12f), distance = Random.Range(7f, 26f);
                    Put(point.Position.X + CityMath.Sin(angle) * distance, point.Position.Z + CityMath.Cos(angle) * distance, angle);
                }
                foreach (int link in point.Links)
                {
                    var other = Map.Points[link].Position;
                    float yaw = Direction(point.Position.X, point.Position.Z, other.X, other.Z);
                    for (int i = 0; i < between; i++)
                    {
                        var spot = V3.Lerp(point.Position, other, Random.Range(0.2f, 0.8f));
                        Put(spot.X + Random.Range(-28f, 28f), spot.Z + Random.Range(-28f, 28f), yaw + Random.Range(-15f, 15f));
                    }
                }
            }

            void Put(float x, float z, float yaw)
            {
                // Vehicles still need to get through.
                if (IsFree(x, z, 5f, 4f, yaw, ROAD | BUILT | PROP, 1.2f))
                    Random.Pick(things)(x, z, yaw);
            }
        }

        /// <summary>
        /// Looks for spots where soldiers can appear, and makes sure the points are on the final ground. Has to come last.
        /// </summary>
        public CityMap Finish()
        {
            foreach (var point in Map.Points)
            {
                point.Position.Y = Height(point.Position.X, point.Position.Z);
                var boxes = Map.Boxes.FindAll(x => Flat(x.Center, point.Position) < 70f + x.Size.X + x.Size.Z);
                var corners = new List<V3>();
                foreach (var solid in Map.Solids)
                    corners.AddRange(solid.Vertices.FindAll(x => Flat(x, point.Position) < 70f));
                for (int i = 0; i < 400 && point.Spawns.Count < 14; i++)
                {
                    // Close to the point first, and then further away.
                    float angle = Random.Range(0f, 360f), distance = 9f + Random.Range(0f, 20f + i * 0.09f);
                    float x = point.Position.X + CityMath.Sin(angle) * distance, z = point.Position.Z + CityMath.Cos(angle) * distance;
                    if (!IsFree(x, z, 2.4f, 2.4f, 0f, BUILT | PROP, 0.9f))
                        continue;
                    GroundUnder(x, z, 2f, 2f, 0f, out float lowest, out float highest);
                    if (highest - lowest > 0.8f || highest - point.Position.Y > 6f || point.Position.Y - lowest > 6f)
                        continue;
                    if (IsInside(boxes, corners, new V3(x, highest, z)))
                        continue;
                    bool close = false;
                    foreach (var spawn in point.Spawns)
                        close |= Flat(spawn, new V3(x, 0f, z)) < 3f;
                    if (!close)
                        point.Spawns.Add(new V3(x, highest + 0.4f, z));
                }
            }
            Surroundings();
            Borders();
            return Map;
        }

        /// <summary>
        /// Is there something solid that a soldier would appear in or under?
        /// </summary>
        private static bool IsInside(List<CityBox> boxes, List<V3> corners, V3 spot)
        {
            foreach (var box in boxes)
            {
                float height = box.Pitch == 0f ? box.Size.Y / 2f : (box.Size.Y + box.Size.Z) / 2f;
                if (box.Center.Y + height > spot.Y + 0.1f && box.Center.Y - height < spot.Y + 2.4f
                    && OutsideOf(spot.X, spot.Z, box.Center.X, box.Center.Z, box.Size.X, box.Size.Z, box.Yaw) < 1f)
                    return true;
            }
            foreach (var corner in corners)
            {
                if (corner.Y > spot.Y + 0.3f && corner.Y < spot.Y + 8f && Flat(corner, spot) < 2f)
                    return true;
            }
            return false;
        }

        /// <summary>
        /// The horizon: land and simple houses that nobody can reach.
        /// </summary>
        private void Surroundings()
        {
            const float STEP = 64f;
            float half = CityMap.SIZE / 2f;
            int land = distantLand, distantWater = Paint(0x3F6275);
            for (int row = -24; row < 24; row++)
            {
                for (int column = -24; column < 24; column++)
                {
                    float x = column * STEP, z = row * STEP;
                    if (x >= -half && x < half && z >= -half && z < half)
                        continue;
                    V3 Corner(float cx, float cz)
                    {
                        // Joins the edge of the ground.
                        bool atEdge = Math.Abs(cx) <= half && Math.Abs(cz) <= half;
                        float height = atEdge ? Height(cx, cz) : landscape(cx, cz);
                        return new V3(cx, Math.Max(-6f, height) - (atEdge ? 0f : 0.2f), cz);
                    }
                    V3 a = Corner(x, z), b = Corner(x, z + STEP), c = Corner(x + STEP, z + STEP), d = Corner(x + STEP, z);
                    if (a.Y > -5f || b.Y > -5f || c.Y > -5f || d.Y > -5f)
                        Face(land, a, b, c, d, false);

                    float lowest = Math.Min(Math.Min(a.Y, b.Y), Math.Min(c.Y, d.Y));
                    if (lowest < 0f)
                    {
                        // The game's own water ends at the edge.
                        V3 Sea(V3 corner) => new V3(corner.X, -0.6f, corner.Z);
                        Face(distantWater, Sea(a), Sea(b), Sea(c), Sea(d), false);
                    }
                    float away = (float)Math.Sqrt(x * x + z * z);
                    if (distantStyle == null || lowest < 1.5f || away > 1250f)
                        continue;
                    int count = away < 700f ? 4 : 2;
                    for (int i = 0; i < count; i++)
                    {
                        float width = Random.Range(16f, 34f), depth = Random.Range(16f, 34f);
                        float px = x + 10f + Random.Range(0f, STEP - 20f), pz = z + 10f + Random.Range(0f, STEP - 20f);
                        float height = Random.Range(distantStyle.MinFloors, distantStyle.MaxFloors + 1) * distantStyle.FloorHeight;
                        if (distantTowers > 0f && Random.Chance(distantTowers))
                            height = Random.Range(50f, 130f);
                        Box(px, lowest - 3f, pz, width, height + 3f, depth, Random.Pick(distantStyle.Walls), Random.Pick(distantStyle.Roofs), Random.Range(0, 4) * 22.5f, false);
                    }
                }
            }
        }

        private int distantLand;
        private CityStyle distantStyle;
        private float distantTowers;

        /// <summary>
        /// Sets what is behind the edge of the map.
        /// </summary>
        public void Horizon(int land, CityStyle style, float towers = 0f)
        {
            distantLand = land;
            distantStyle = style;
            distantTowers = towers;
        }

        /// <summary>
        /// Keeps everyone on the ground of the map. Low enough to fly over.
        /// </summary>
        private void Borders()
        {
            const float EDGE = CityMap.SIZE / 2f - 6f;
            for (int i = 0; i < 4; i++)
            {
                float yaw = i * 90f, x = CityMath.Sin(yaw) * EDGE, z = CityMath.Cos(yaw) * EDGE;
                float highest = 0f;
                for (float along = -EDGE; along <= EDGE; along += 8f)
                    highest = Math.Max(highest, Height(x + CityMath.Cos(yaw) * along, z - CityMath.Sin(yaw) * along));
                float height = highest + 14f - CityMap.LOWEST;
                Map.Boxes.Add(new CityBox { Center = new V3(x, CityMap.LOWEST + height / 2f, z), Size = new V3(EDGE * 2f, height, 4f), Yaw = yaw });
            }
        }

        #endregion
    }
}

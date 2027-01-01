using System;
using System.Collections.Generic;

namespace RavenM.Cities
{
    /// <summary>
    /// Things that several cities have.
    /// </summary>
    public partial class CityBuilder
    {
        #region Ground

        public int Asphalt => Material(CityTexture.Asphalt, 0x58595C, 0, 12f);
        public int Cobbles(int color = 0x7F7B75) => Material(CityTexture.Cobbles, color, 0, 2.4f);
        public int Paving(int color = 0xBDB7AB) => Material(CityTexture.Paving, color, 0, 6f);
        public int Grass(int color = 0x6F8F45, int patches = 0x587A3A) => Material(CityTexture.Grass, color, patches, 9f);
        public int Sand(int color = 0xDCC79A, int patches = 0xCBB283) => Material(CityTexture.Sand, color, patches, 12f);
        public int Dirt(int color = 0xA88F68, int patches = 0x8E7752) => Material(CityTexture.Dirt, color, patches, 9f);

        /// <summary>
        /// Streets that cross each other everywhere.
        /// </summary>
        public void Grid(CityStyle style, int edge, float width, float west, float east, float south, float north, float[] xs, float[] zs)
        {
            foreach (float x in xs)
                Road(width, style, Asphalt, edge, x, south, x, north);
            foreach (float z in zs)
                Road(width, style, Asphalt, edge, west, z, east, z);
        }

        /// <summary>
        /// Something with its own level ground. Nothing else gets built there.
        /// </summary>
        public void Landmark(float x, float z, float yaw, float width, float depth, Action build, int ground = -1)
        {
            float height = Plaza(x, z, width + 2f, depth + 2f, yaw, ground, StreetLevel(x, z, width, depth, yaw));
            At(x, height, z, yaw, build);
            Mark(x, z, width, depth, yaw, RESERVED | BUILT);
        }

        #endregion

        #region Buildings

        /// <summary>
        /// A tall building that gets thinner towards the top.
        /// </summary>
        public void Skyscraper(float x, float z, float width, float depth, float height, int wall, int trim, int steps = 3, float spire = 0f, float yaw = 0f)
        {
            Landmark(x, z, yaw, width, depth, () =>
            {
                const float FLOOR = 3.5f, LOBBY = 5f;
                int paper = Plaster(0xD9D5CA);
                Box(0f, -1.5f, 0f, width + 0.4f, 1.63f, depth + 0.4f, trim);
                float y = 0.15f, w = width, d = depth, middle = 0f;
                for (int i = 0; i < steps; i++)
                {
                    bool isLast = i == steps - 1;
                    float bottom = i == 0 ? LOBBY : FLOOR, part = (height - LOBBY) * (i == 0 && steps > 1 ? 0.5f : steps > 1 ? 0.5f / (steps - 1) : 1f) + (i == 0 ? LOBBY : 0f);
                    int floors = Math.Max(1, (int)((part - bottom) / FLOOR + 0.5f) + 1);
                    // The stairs of each second floor are at the outside, where they lead to the terrace.
                    if (!isLast && floors % 2 == 0)
                        floors++;
                    bool toRoof = !isLast || spire <= 0f;
                    float low = y, high = bottom + (floors - 1) * FLOOR;
                    At(middle, low, 0f, 0f, () =>
                    {
                        Storeys(w, d, wall, -1, trim, trim, paper, floors, bottom, FLOOR, toRoof);
                        float hole = HoleOf(wall).Width;
                        if (wall < PALETTE_OFFSET && Map.Materials[wall].Texture == CityTexture.Windows)
                        {
                            // Lines of stone between the windows make it look taller.
                            for (int side = 0; side < 4; side++)
                            {
                                float length = side % 2 == 0 ? w : d, away = (side % 2 == 0 ? d : w) / 2f;
                                int fins = Parts(length, hole);
                                At(0f, 0f, 0f, side * 90f, () =>
                                {
                                    for (int fin = 0; fin <= fins; fin++)
                                        Slab(-length / 2f + length * fin / fins, 0f, -away, 0.7f, high + 0.4f, 0.4f, trim, true, false);
                                });
                            }
                        }
                        else
                        {
                            foreach (float sx in new[] { -1f, 1f })
                            {
                                foreach (float sz in new[] { -1f, 1f })
                                    Box(sx * (w / 2f - 0.1f), 0f, sz * (d / 2f - 0.1f), 0.5f, high, 0.5f, trim, -1, 0f, false);
                            }
                        }
                        foreach (int s in new[] { -1, 1 })
                        {
                            Box(0f, high, s * (d / 2f - 0.05f), w + 0.4f, 0.95f, 0.3f, trim);
                            Box(s * (w / 2f - 0.05f), high, 0f, 0.3f, 0.95f, d - 0.4f, trim);
                        }
                        if (toRoof)
                            return;
                        Box(0f, high, 0f, w - 0.4f, 0.1f, d - 0.4f, trim);
                    });
                    y += high;
                    if (isLast)
                        break;
                    middle -= w * 0.08f;
                    w *= 0.74f;
                    d *= 0.74f;
                }
                if (spire > 0f)
                    Round(middle, y, 0f, 8, trim, false, w * 0.3f, 0f, w * 0.2f, spire * 0.35f, 0.5f, spire * 0.4f, 0.1f, spire);
            });
        }

        /// <summary>
        /// Pillars next to each other, along X.
        /// </summary>
        public void Columns(float x, float y, float z, float length, int count, float radius, float height, int surface)
        {
            for (int i = 0; i < count; i++)
                Cylinder(x - length / 2f + length * i / (count - 1f), y, z, radius, height, surface, 8);
        }

        /// <summary>
        /// A dome like an onion, with a golden tip.
        /// </summary>
        public void Onion(float x, float y, float z, float radius, int surface, int tip)
        {
            Round(x, y, z, 12, surface, false, radius * 0.7f, 0f, radius, radius * 0.5f, radius * 0.95f, radius, radius * 0.6f, radius * 1.5f, radius * 0.2f, radius * 2f, 0f, radius * 2.5f);
            Round(x, y + radius * 2.3f, z, 6, tip, false, 0.12f, 0f, 0.12f, radius * 0.7f, 0.35f, radius * 0.7f, 0f, radius * 0.95f);
        }

        /// <summary>
        /// The thin tower of a mosque.
        /// </summary>
        public void Minaret(float x, float y, float z, float height, int wall, int roof, float radius = 1.6f)
        {
            Box(x, y - 1f, z, radius * 2.6f, 7f, radius * 2.6f, wall);
            Round(x, y + 6f, z, 10, wall, true, radius, 0f, radius * 0.85f, height * 0.55f, radius * 1.5f, height * 0.57f, radius * 1.5f, height * 0.61f, radius * 0.75f, height * 0.61f, radius * 0.7f, height * 0.85f);
            Round(x, y + 6f + height * 0.85f, z, 10, roof, false, radius * 0.9f, 0f, 0f, height * 0.24f);
        }

        /// <summary>
        /// A curved roof of a temple, with wide edges.
        /// </summary>
        public void TempleRoof(float y, float width, float depth, float height, int tiles, int trim, float ridge = 0.45f)
        {
            Box(0f, y - 0.35f, 0f, width * 0.86f, 0.4f, depth * 0.86f, trim, -1, 0f, false);
            Taper(0f, y, 0f, width, depth, height * 0.36f, width * 0.74f, depth * 0.6f, tiles);
            Taper(0f, y + height * 0.36f, 0f, width * 0.74f, depth * 0.6f, height * 0.64f, width * ridge, 0.5f, tiles);
            Box(0f, y + height * 0.96f, 0f, width * ridge + 1.6f, 0.7f, 0.8f, trim, -1, 0f, false);
        }

        /// <summary>
        /// A tower with a roof on each floor.
        /// </summary>
        public void Pagoda(float x, float z, float yaw, float width, int floors, int wood, int tiles, int wall)
        {
            Landmark(x, z, yaw, width * 1.6f, width * 1.6f, () =>
            {
                Box(0f, -1f, 0f, width * 1.5f, 2f, width * 1.5f, Stone(0xB6B0A2));
                float y = 1f, w = width;
                for (int i = 0; i < floors; i++)
                {
                    Box(0f, y, 0f, w, 4f, w, i == 0 ? wood : wall);
                    foreach (float side in new[] { -1f, 1f })
                    {
                        Box(side * w * 0.5f, y, -w * 0.5f, 0.6f, 4f, 0.6f, wood, -1, 0f, false);
                        Box(side * w * 0.5f, y, w * 0.5f, 0.6f, 4f, 0.6f, wood, -1, 0f, false);
                    }
                    Taper(0f, y + 3.7f, 0f, w * 1.6f, w * 1.6f, 2f, w * 0.8f, w * 0.8f, tiles);
                    y += 5f;
                    w *= 0.88f;
                }
                Round(0f, y, 0f, 6, Paint(0xB08A3A), false, 0.25f, 0f, 0.25f, 5f, 0.6f, 5f, 0f, 7f);
            });
        }

        /// <summary>
        /// The red gate in front of a shrine. Wide enough to drive through.
        /// </summary>
        public void Torii(float x, float z, float yaw, float size)
        {
            OnGround(x, z, yaw, () =>
            {
                int red = Paint(0xC2402B), dark = Paint(0x2E2A2A);
                foreach (float side in new[] { -1f, 1f })
                {
                    Cylinder(side * size * 0.5f, -0.5f, 0f, size * 0.05f, size * 0.95f, red, 8);
                    Cylinder(side * size * 0.5f, -0.5f, 0f, size * 0.065f, 1.1f, dark, 8);
                }
                Box(0f, size * 0.68f, 0f, size * 1.15f, size * 0.07f, size * 0.06f, red);
                Box(0f, size * 0.88f, 0f, size * 1.35f, size * 0.07f, size * 0.1f, red);
                Box(0f, size * 0.95f, 0f, size * 1.45f, size * 0.04f, size * 0.13f, dark);
            });
            foreach (float side in new[] { -1f, 1f })
                Reserve(x + CityMath.Cos(yaw) * side * size * 0.5f, z - CityMath.Sin(yaw) * side * size * 0.5f, 2f, 2f);
        }

        /// <summary>
        /// A lattice tower with four legs.
        /// </summary>
        /// <param name="shape">The height, distance from the middle and thickness of the legs, from the bottom to the top</param>
        public void LatticeTower(int[] colors, int crosses, params float[] shape)
        {
            for (int corner = 0; corner < 4; corner++)
            {
                float sx = corner % 2 == 0 ? 1f : -1f, sz = corner < 2 ? 1f : -1f;
                for (int i = 0; i + 5 < shape.Length; i += 3)
                {
                    int color = colors[i / 3 % colors.Length];
                    Beam(new V3(sx * shape[i + 1], shape[i], sz * shape[i + 1]), new V3(sx * shape[i + 4], shape[i + 3], sz * shape[i + 4]), shape[i + 2], shape[i + 2], color, i < 6);
                }
            }
            for (int side = 0; side < 4; side++)
            {
                At(0f, 0f, 0f, side * 90f, () =>
                {
                    for (int i = 0; i + 5 < shape.Length; i += 3)
                    {
                        int color = colors[i / 3 % colors.Length];
                        float thick = shape[i + 2] * 0.35f;
                        for (int step = 0; step < crosses; step++)
                        {
                            float t0 = step / (float)crosses, t1 = (step + 1) / (float)crosses;
                            // Leaves the way below it open.
                            if (i == 0 && step == 0)
                                continue;
                            float y0 = CityMath.Lerp(shape[i], shape[i + 3], t0), y1 = CityMath.Lerp(shape[i], shape[i + 3], t1);
                            float a0 = CityMath.Lerp(shape[i + 1], shape[i + 4], t0), a1 = CityMath.Lerp(shape[i + 1], shape[i + 4], t1);
                            Beam(new V3(-a0, y0, -a0), new V3(a1, y1, -a1), thick, thick, color, false);
                            Beam(new V3(a0, y0, -a0), new V3(-a1, y1, -a1), thick, thick, color, false);
                            Beam(new V3(-a0, y0, -a0), new V3(a0, y0, -a0), thick, thick, color, false);
                        }
                    }
                });
            }
        }

        /// <summary>
        /// A telephone box, a kiosk or another small house.
        /// </summary>
        public void Booth(float x, float z, float yaw, int color, float width = 1.3f, float height = 2.6f)
        {
            OnGround(x, z, yaw, () =>
            {
                Box(0f, -0.2f, 0f, width, height, width, Paint(color));
                Box(0f, 0.7f, 0f, width + 0.04f, height - 1.4f, width - 0.4f, Paint(0x5C727C), -1, 0f, false);
                Box(0f, 0.7f, 0f, width - 0.4f, height - 1.4f, width + 0.04f, Paint(0x5C727C), -1, 0f, false);
                Box(0f, height - 0.2f, 0f, width + 0.2f, 0.2f, width + 0.2f, Paint(color), -1, 0f, false);
            });
            Mark(x, z, width + 0.6f, width + 0.6f, yaw, PROP);
        }

        #endregion

        #region Harbor

        /// <summary>
        /// A large ship that lies in the water. Boats have to go around it.
        /// </summary>
        public void Ship(float x, float z, float yaw, float length, int hull, bool cargo)
        {
            At(x, 0f, z, yaw, () =>
            {
                int body = Paint(hull), white = Paint(0xE6E4DC), dark = Paint(0x3A4046);
                float w = length * 0.16f;
                Box(0f, -4f, length * 0.06f, w, 8f, length * 0.88f, body, dark);
                Taper(0f, -4f, -length * 0.44f, w, length * 0.12f, 8.6f, w, length * 0.12f, body, dark, 0f, true, 0f, -length * 0.05f);
                Box(0f, 4f, length * 0.4f, w * 0.9f, 8f, length * 0.13f, white);
                Box(0f, 12f, length * 0.4f, w * 1.1f, 2.4f, length * 0.09f, white);
                Box(0f, 12.7f, length * 0.4f - length * 0.046f, w, 1.1f, 0.1f, Paint(0x2B3942), -1, 0f, false);
                Box(0f, 14f, length * 0.43f, w * 0.25f, 4f, length * 0.04f, body);
                if (cargo)
                {
                    for (float along = -length * 0.36f; along < length * 0.3f; along += 6.6f)
                    {
                        for (float side = -w * 0.5f + 1.4f; side < w * 0.5f - 1f; side += 2.6f)
                        {
                            int stacked = Random.Range(1, 4);
                            for (int i = 0; i < stacked; i++)
                                Box(side, 4f + i * 2.6f, along, 2.5f, 2.6f, 6.2f, Corrugated(Random.Pick(0xA33D2E, 0x2F5E86, 0x3E7350, 0xC08A2E)));
                        }
                    }
                }
                else
                {
                    Box(0f, 4f, -length * 0.02f, w * 0.8f, 5f, length * 0.66f, white, dark);
                    for (float along = -length * 0.3f; along < length * 0.3f; along += 3f)
                        Box(0f, 6f, along, w * 0.82f, 1f, 1.6f, Paint(0x2B3942), -1, 0f, false);
                }
            });
            Reserve(x, z, length * 0.2f, length * 1.1f, yaw);
        }

        /// <summary>
        /// A crane that reaches over the water, towards its front.
        /// </summary>
        public void HarborCrane(float x, float z, float yaw, int color)
        {
            OnGround(x, z, yaw, () =>
            {
                int paint = Paint(color);
                foreach (float side in new[] { -6f, 6f })
                {
                    foreach (float end in new[] { -6f, 6f })
                        Box(side, -1f, end, 1.1f, 25f, 1.1f, paint);
                    Beam(new V3(side, 12f, -6f), new V3(side, 12f, 6f), 0.8f, 0.8f, paint, false);
                    Beam(new V3(side * 0.4f, 25f, -36f), new V3(side * 0.4f, 25f, 16f), 0.9f, 1.4f, paint, false);
                    Beam(new V3(side * 0.4f, 38f, -4f), new V3(side * 0.4f, 25.5f, -34f), 0.3f, 0.3f, paint, false);
                    Beam(new V3(side * 0.4f, 24f, -6f), new V3(side * 0.4f, 38f, -4f), 0.7f, 0.7f, paint, false);
                    Beam(new V3(side * 0.4f, 24f, 6f), new V3(side * 0.4f, 38f, -4f), 0.7f, 0.7f, paint, false);
                }
                Beam(new V3(-6f, 24f, -6f), new V3(6f, 24f, -6f), 1f, 1f, paint, false);
                Beam(new V3(-6f, 24f, 6f), new V3(6f, 24f, 6f), 1f, 1f, paint, false);
                Box(0f, 21f, -14f, 2.6f, 2.6f, 2.6f, Paint(0xE6E4DC), -1, 0f, false);
            });
            Reserve(x, z, 15f, 15f, yaw);
        }

        /// <summary>
        /// A wooden pier that can be walked on, from the land into the water.
        /// </summary>
        public void Pier(float ax, float az, float bx, float bz, float width)
        {
            float y = Height(ax, az) + 0.05f;
            float length = (float)Math.Sqrt((bx - ax) * (bx - ax) + (bz - az) * (bz - az)), yaw = Direction(ax, az, bx, bz);
            At((ax + bx) / 2f, 0f, (az + bz) / 2f, yaw, () =>
            {
                Box(0f, y - 0.5f, 0f, width, 0.5f, length, Planks());
                for (float along = -length / 2f + 3f; along < length / 2f; along += 7f)
                {
                    foreach (float side in new[] { -1f, 1f })
                        Cylinder(side * (width / 2f - 0.4f), -6f, along, 0.35f, y + 6.6f, Paint(0x6B5238), 6, false);
                }
            });
            Mark((ax + bx) / 2f, (az + bz) / 2f, width + 1f, length, yaw, ROAD);
        }

        /// <summary>
        /// A small boat with a sail, only for the looks.
        /// </summary>
        public void SailBoat(float x, float z, float yaw, int sail = 0xF1ECE0)
        {
            At(x, 0f, z, yaw, () =>
            {
                int hull = Planks(0x7A5638);
                Box(0f, -0.6f, 0.6f, 2.2f, 1.4f, 5.6f, hull);
                Taper(0f, -0.6f, -3f, 2.2f, 1.6f, 1.6f, 2.2f, 1.6f, hull, -1, 0f, true, 0f, -0.8f);
                Cylinder(0f, 0.5f, 0f, 0.12f, 8f, Paint(0x5B4636), 6, false);
                int cloth = Paint(sail);
                Face(cloth, World(0f, 1.6f, 0.2f), World(0f, 8.2f, 0.2f), World(0f, 8.2f, 0.2f), World(0f, 1.6f, 3.6f), false);
                Face(cloth, World(0f, 1.6f, 3.6f), World(0f, 8.2f, 0.2f), World(0f, 8.2f, 0.2f), World(0f, 1.6f, 0.2f), false);
            });
        }

        #endregion

        /// <summary>
        /// What all cities need after their houses.
        /// </summary>
        public void Streets(float parked, params int[] cars)
        {
            PaveStreets();
            RoadMarkings();
            LawnBorders();
            Lamps();
            if (parked > 0f)
                ParkedCars(parked, cars.Length > 0 ? cars : new[] { 0x2E3F5C, 0x8C2F2B, 0xD9D7CF, 0x3B3D40, 0x5E7A6B, 0xA9ABAC });
            Checkpoints();
            Wrecks(0.12f);
            Covers(12, 8, Barrier, (x, z, yaw) => Sandbags(x, z, yaw), Crates, Hedgehogs, Wire, Hesco, Teeth, Drums, (x, z, yaw) => Nest(x, z, yaw), (x, z, yaw) => Wreck(x, z, yaw + 70f));
        }

        /// <summary>
        /// A smooth way between two heights: 0 before `from`, 1 after `to`.
        /// </summary>
        public static float Coast(float value, float from, float to) => CityMath.Smooth(from, to, value);
    }
}

using System;
using System.Collections.Generic;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// The Seine splits the map. Long avenues suit vehicles, and three bridges and an island decide who crosses.
    /// </summary>
    public static class Paris
    {
        private static float River(float x) => 6f + 16f * CityMath.Sin(x * 0.55f);

        private static float HalfWidth(float x) => 27f + 25f * CityMath.Smooth(70f, 110f, x) * (1f - CityMath.Smooth(215f, 255f, x));

        public static CityMap Build()
        {
            var b = new CityBuilder("paris", "Paris", 75);
            int cream = 0xE2D5B8, slate = b.Paint(0x59616B), stone = b.Stone(0xD8CDB4), pale = b.Paint(0xE6DCC5);
            int asphalt = b.Material(CityTexture.Asphalt, 0x55565A, 0, 6f), paving = b.Material(CityTexture.Paving, 0xC4B9A3, 0, 6f);
            int gravel = b.Material(CityTexture.Dirt, 0xCDBD9A, 0xBBAA86, 9f), grass = b.Material(CityTexture.Grass, 0x6F8F45, 0x587A3A, 9f);
            int bed = b.Material(CityTexture.Dirt, 0x6D6A55, 0x57563F, 9f);

            float Land(float x, float z) => 5.5f + 1.2f * CityMath.Fractal(x / 90f, z / 90f, 3, 2);
            // The island lies in the widest part of the river.
            float Island(float x, float z)
            {
                float dx = (x - 162f) / 58f, dz = (z - River(162f)) / 23f;
                return (float)Math.Sqrt(dx * dx + dz * dz);
            }
            b.Landscape((x, z) =>
            {
                float bank = CityMath.Smooth(HalfWidth(x) - 2.5f, HalfWidth(x) + 1f, Math.Abs(z - River(x)));
                bank = Math.Max(bank, 1f - CityMath.Smooth(0.97f, 1.09f, Island(x, z)));
                return CityMath.Lerp(-5f, Land(x, z), bank);
            }, paving);
            b.Cover(bed, (x, z, h) => h < 1f);
            b.Cover(stone, (x, z, h) => h >= -1.5f && h < 4.9f);

            var houses = new CityStyle
            {
                Walls = new[] { b.Haussmann(cream), b.Haussmann(0xDCCCAB), b.Haussmann(0xE8DDC6) },
                Shops = new[] { b.Shops(0x4A2C2A, 0xA33B32), b.Shops(0x23402F, 0x2F6B4A), b.Shops(0x2A3850, 0x3E5F96), b.Shops(0x5A4A30, 0xC79A3C) },
                Roof = CityRoof.Mansard,
                Roofs = new[] { slate, b.Paint(0x666E77) },
                Trim = pale,
                Inside = b.Plaster(0xDDD0B2),
                MinFloors = 4,
                MaxFloors = 6,
                MinWidth = 14f,
                MaxWidth = 21f,
                Open = 0.2f,
                Sidewalk = 5f,
                Behind = 0.95f,
            };
            b.Horizon(paving, houses);

            // The star around the arch, the avenue to the square, and the streets on both banks.
            const float ARCH_X = -130f, ARCH_Z = 178f, SQUARE_X = 40f, SQUARE_Z = 92f;
            var champs = b.Road(20f, houses, asphalt, paving, ARCH_X, ARCH_Z, SQUARE_X, SQUARE_Z);
            var north = b.Road(12f, houses, asphalt, paving, ARCH_X, ARCH_Z, 0f, 215f, 130f, 205f, 262f, 180f);
            b.Road(12f, houses, asphalt, paving, ARCH_X, ARCH_Z, -200f, 262f);
            b.Road(12f, houses, asphalt, paving, ARCH_X, ARCH_Z, -262f, 170f);
            var tower = b.Road(12f, houses, asphalt, paving, ARCH_X, ARCH_Z, -150f, 100f, -150f, 42f);
            b.Road(12f, null, asphalt, paving, -270f, 52f, -150f, 45f, -40f, 48f, SQUARE_X, 60f, 100f, 84f, 170f, 88f, 270f, 62f);
            b.Road(13f, houses, asphalt, paving, SQUARE_X, SQUARE_Z, 60f, 150f, 60f, 212f);
            b.Road(12f, houses, asphalt, paving, 160f, 88f, 172f, 150f, 175f, 200f);
            b.Road(13f, null, asphalt, paving, SQUARE_X, SQUARE_Z, SQUARE_X, 50f);

            b.Road(12f, null, asphalt, paving, -270f, -42f, -150f, -46f, -40f, -48f, SQUARE_X, -36f, 100f, -56f, 170f, -62f, 270f, -44f);
            b.Road(14f, houses, asphalt, paving, SQUARE_X, -36f, 44f, -110f, 30f, -190f, 40f, -262f);
            b.Road(12f, houses, asphalt, paving, -90f, -52f, -84f, -130f, -90f, -225f);
            b.Road(12f, houses, asphalt, paving, -240f, -46f, -232f, -130f, -215f, -225f);
            var boulevard = b.Road(16f, houses, asphalt, paving, -262f, -228f, -90f, -225f, 30f, -190f, 150f, -165f, 262f, -170f);
            b.Road(12f, houses, asphalt, paving, 158f, -62f, 150f, -165f, 160f, -262f);
            b.Road(10f, houses, asphalt, paving, 42f, -110f, 100f, -116f, 154f, -110f, 262f, -112f);

            // The large round and square places
            b.RoundPlaza(ARCH_X, ARCH_Z, 33f, asphalt);
            b.RoundPlaza(ARCH_X, ARCH_Z, 17f, paving);
            b.Plaza(SQUARE_X, SQUARE_Z, 62f, 48f, 0f, paving);
            b.Reserve(SQUARE_X, SQUARE_Z, 64f, 50f);

            // The bridges. The first one leads right under the tower.
            int deck = b.Concrete(0xB9B2A2);
            b.Bridge(-150f, 45f, -150f, -47f, 15f, 1.6f, deck, stone);
            b.Bridge(SQUARE_X, 58f, SQUARE_X, -38f, 18f, 1.6f, deck, stone);
            b.Bridge(150f, 86f, 150f, River(150f) + 16f, 12f, 0.7f, deck, stone, 1f, false);
            b.Bridge(150f, -58f, 150f, River(150f) - 16f, 12f, 0.7f, deck, stone, 1f, false);
            foreach (float z in new[] { 48f, -32f })
            {
                foreach (float x in new[] { SQUARE_X - 11f, SQUARE_X + 11f })
                    GoldenColumn(b, x, z, stone);
            }

            // Boats are at two slopes, so that swimmers can get out too.
            b.Slipway(-120f, 46f, -120f, 20f, 9f, stone);
            b.Slipway(72f, 62f, 72f, 32f, 9f, stone);
            b.Slipway(-108f, -46f, -108f, -22f, 9f, stone);
            b.Slipway(96f, -54f, 96f, -20f, 9f, stone);
            foreach (int side in new[] { -1, 1 })
            {
                var edge = new List<float>();
                for (float x = -384f; x <= 384f; x += 12f)
                    edge.AddRange(new[] { x, River(x) + side * (HalfWidth(x) - 0.8f) });
                b.Quay(stone, 5f, edge.ToArray());
            }
            var shore = new List<float>();
            for (float angle = 0f; angle <= 360f; angle += 12f)
                shore.AddRange(new[] { 162f + CityMath.Cos(angle) * 60f, River(162f) + CityMath.Sin(angle) * 23.8f });
            b.Quay(stone, 4.4f, shore.ToArray());

            // The lawns in front of the tower
            b.Plaza(-160f, -165f, 60f, 104f, 0f, gravel);
            b.Plaza(-160f, -165f, 34f, 100f, 0f, grass);
            b.Plaza(-160f, -96f, 66f, 60f, 0f, gravel);
            b.Reserve(-160f, -140f, 62f, 166f);

            int arch = b.Point("Arc de Triomphe", ARCH_X + 25f, ARCH_Z - 5f, 0, 10f);
            int concorde = b.Point("Place de la Concorde", SQUARE_X, SQUARE_Z);
            int eiffel = b.Point("Eiffel Tower", -160f, -88f);
            int island = b.Point("Notre-Dame", 137f, River(162f) - 2f, -1, 12f, 16f, 48f);
            int opera = b.Point("Boulevard Haussmann", 178f, 180f);
            int invalides = b.Point("Les Invalides", 58f, -150f);
            int latin = b.Point("Latin Quarter", 180f, -150f, 1, 10f);
            b.Link(arch, concorde, arch, eiffel, arch, opera, concorde, opera, concorde, island, concorde, invalides, eiffel, invalides,
                eiffel, concorde, island, latin, invalides, latin, opera, island);
            b.LinkByWater(eiffel, concorde, concorde, island);

            Arch(b, ARCH_X, ARCH_Z, CityBuilder.Direction(SQUARE_X, SQUARE_Z, ARCH_X, ARCH_Z), stone);
            Tower(b, -160f, -88f);
            Cathedral(b, 178f, River(162f), stone, slate);
            Obelisk(b, SQUARE_X, SQUARE_Z + 10f, stone);
            b.Fountain(SQUARE_X - 21f, SQUARE_Z, 5f, stone);
            b.Fountain(SQUARE_X + 21f, SQUARE_Z, 5f, stone);
            DomeChurch(b, 86f, -178f, stone);
            GlassPyramid(b, 100f, 118f, stone);

            b.Vehicles(arch, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(latin, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(concorde, CityVehicleType.ArmedJeep);
            b.Vehicles(eiffel, CityVehicleType.Apc, CityVehicleType.Jeep);
            b.Vehicles(opera, CityVehicleType.Apc, CityVehicleType.Jeep);
            b.Vehicles(invalides, CityVehicleType.Quad);
            b.VehicleAt(CityVehicleType.Dinghy, -108f, -14f, 90f);
            b.VehicleAt(CityVehicleType.Dinghy, 72f, 27f, -90f);

            b.Turret(CityTurretType.MachineGun, SQUARE_X - 10f, SQUARE_Z - 17f, 180f);
            b.Turret(CityTurretType.MachineGun, -146f, -58f, 0f);
            b.Turret(CityTurretType.AntiTank, ARCH_X + 34f, ARCH_Z - 24f, 120f);
            b.Turret(CityTurretType.AntiTank, 150f, -147f, 300f);
            b.Turret(CityTurretType.MachineGun, 124f, River(162f) - 8f, 180f);

            b.Houses();
            b.RoadMarkings();
            b.Avenue(champs, CityTree.Round, 11f, 3f, 1f);
            b.Avenue(boulevard, CityTree.Round, 14f, 3f, 0.9f);
            b.Avenue(north, CityTree.Round, 16f, 3f, 0.8f);
            b.Avenue(tower, CityTree.Round, 14f, 3f, 0.8f);
            foreach (float x in new[] { -186f, -134f })
            {
                for (float z = -212f; z < -122f; z += 10f)
                    b.Tree(CityTree.Round, x, z, 0.9f);
            }
            b.Lamps();
            b.ParkedCars(0.16f, 0x2E3F5C, 0x8C2F2B, 0xD9D7CF, 0x3B3D40, 0x5E7A6B);
            b.Covers(10, 6, b.Barrier, (x, z, yaw) => b.Sandbags(x, z, yaw), b.Crates, (x, z, yaw) => b.Car(x, z, yaw + 90f, 0x3B3D40));
            b.Scatter(60, -160f, -165f, 60f, 3f, (x, z) => b.Bench(x, z, x < -160f ? 90f : -90f), (x, z) => Math.Abs(Math.Abs(x + 160f) - 22f) < 2f);
            b.Scatter(50, 100f, 118f, 60f, 4f, (x, z) => b.Tree(CityTree.Round, x, z, 0.9f));

            b.Gardens(60, grass, CityTree.Round);

            b.Map.Sky = new CitySky { Sun = 0xFFEBCB, SunPitch = 42f, SunYaw = 215f, Fog = 0xCAD3DA, FogDensity = 0.0013f, Grading = 1 };
            b.Map.Eye = new V3(-40f, 62f, 75f);
            b.Map.Target = new V3(-160f, 34f, -88f);
            return b.Finish();
        }

        private static void GoldenColumn(CityBuilder b, float x, float z, int stone)
        {
            b.OnGround(x, z, 0f, () =>
            {
                b.Box(0f, -4f, 0f, 3f, 14f, 3f, stone);
                b.Box(0f, 10f, 0f, 3.8f, 0.6f, 3.8f, stone, -1, 0f, false);
                b.Dome(0f, 10.6f, 0f, 1.3f, 2.8f, b.Paint(0xD9A93A), 8, false);
            });
        }

        private static void Arch(CityBuilder b, float x, float z, float yaw, int stone)
        {
            b.OnGround(x, z, yaw, () =>
            {
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Box(side * 9f, -1f, 0f, 9f, 21f, 14f, stone);
                    b.Box(side * 9f, 0f, 0f, 9.8f, 1.6f, 14.8f, stone);
                    b.Box(side * 9f, 3f, -7.4f, 4f, 8f, 0.9f, stone, -1, 0f, false);
                    b.Box(side * 9f, 3f, 7.4f, 4f, 8f, 0.9f, stone, -1, 0f, false);
                }
                b.Arch(0f, 13f, 0f, 5.2f, 5.2f, 1.6f, 14f, stone);
                b.Box(0f, 19f, 0f, 9f, 1.2f, 14f, stone);
                b.Box(0f, 20f, 0f, 27.6f, 1f, 14.8f, stone);
                b.Box(0f, 21f, 0f, 27f, 5.5f, 14f, stone);
                b.Box(0f, 26.5f, 0f, 28f, 1f, 15f, stone);
            });
            b.Reserve(x, z, 30f, 17f, yaw);
        }

        /// <summary>
        /// Four curved legs that meet high above the point. Both platforms are real, but there is no way up.
        /// </summary>
        private static void Tower(CityBuilder b, float x, float z)
        {
            int iron = b.Paint(0x7D6248), dark = b.Paint(0x69513B), stone = b.Stone(0xCFC4AC);
            // How far the legs are from the middle at some heights
            float[] heights = { 0f, 14f, 29f, 45f, 62f, 85f, 112f }, away = { 25f, 19f, 14f, 9f, 5.4f, 3f, 1.4f }, thick = { 5.4f, 4.6f, 3.8f, 2.8f, 2f, 1.4f, 1f };
            b.OnGround(x, z, 0f, () =>
            {
                for (int corner = 0; corner < 4; corner++)
                {
                    float sx = corner % 2 == 0 ? 1f : -1f, sz = corner < 2 ? 1f : -1f;
                    b.Box(sx * 25f, -1f, sz * 25f, 8f, 2.6f, 8f, stone);
                    for (int i = 0; i + 1 < heights.Length; i++)
                    {
                        float half = thick[i] / 2f, next = thick[i + 1] / 2f;
                        for (int post = 0; post < 4; post++)
                        {
                            float px = post % 2 == 0 ? 1f : -1f, pz = post < 2 ? 1f : -1f;
                            b.Beam(new V3(sx * away[i] + px * half, heights[i] + 1f, sz * away[i] + pz * half),
                                new V3(sx * away[i + 1] + px * next, heights[i + 1] + 1f, sz * away[i + 1] + pz * next), 0.7f, 0.7f, iron, i == 0);
                        }
                        // Crossed bars between the posts
                        const int CROSSES = 3;
                        for (int step = 0; step < CROSSES; step++)
                        {
                            float t0 = step / (float)CROSSES, t1 = (step + 1) / (float)CROSSES;
                            float h0 = CityMath.Lerp(heights[i], heights[i + 1], t0) + 1f, h1 = CityMath.Lerp(heights[i], heights[i + 1], t1) + 1f;
                            float a0 = CityMath.Lerp(away[i], away[i + 1], t0), a1 = CityMath.Lerp(away[i], away[i + 1], t1);
                            float w0 = CityMath.Lerp(half, next, t0), w1 = CityMath.Lerp(half, next, t1);
                            foreach (float s in new[] { -1f, 1f })
                            {
                                b.Beam(new V3(sx * a0 - w0, h0, sz * a0 + s * w0), new V3(sx * a1 + w1, h1, sz * a1 + s * w1), 0.3f, 0.3f, dark, false);
                                b.Beam(new V3(sx * a0 + w0, h0, sz * a0 + s * w0), new V3(sx * a1 - w1, h1, sz * a1 + s * w1), 0.3f, 0.3f, dark, false);
                                b.Beam(new V3(sx * a0 + s * w0, h0, sz * a0 - w0), new V3(sx * a1 + s * w1, h1, sz * a1 + w1), 0.3f, 0.3f, dark, false);
                                b.Beam(new V3(sx * a0 + s * w0, h0, sz * a0 + w0), new V3(sx * a1 + s * w1, h1, sz * a1 - w1), 0.3f, 0.3f, dark, false);
                            }
                        }
                    }
                }
                for (int side = 0; side < 4; side++)
                {
                    b.At(0f, 0f, 0f, side * 90f, () =>
                    {
                        b.Arch(0f, 9f, -20.5f, 17.5f, 15f, 0.8f, 0.8f, iron, 0f, 14, false);
                        b.Box(0f, 27.5f, -15.4f, 34f, 3f, 1f, iron);
                        b.Box(0f, 58f, -6.6f, 15f, 2f, 0.8f, iron);
                    });
                }
                b.Box(0f, 30f, 0f, 35f, 0.8f, 35f, dark);
                b.Box(0f, 60f, 0f, 16f, 0.8f, 16f, dark);
                b.Box(0f, 112f, 0f, 6f, 3f, 6f, dark);
                b.Dome(0f, 115f, 0f, 2.4f, 3f, iron, 8, false);
                b.Box(0f, 118f, 0f, 0.5f, 12f, 0.5f, iron, -1, 0f, false);
            });
            foreach (float sx in new[] { -25f, 25f })
            {
                foreach (float sz in new[] { -25f, 25f })
                    b.Reserve(x + sx, z + sz, 10f, 10f);
            }
        }

        private static void Obelisk(CityBuilder b, float x, float z, int stone)
        {
            b.OnGround(x, z, 0f, () =>
            {
                b.Box(0f, -0.5f, 0f, 5f, 1.3f, 5f, stone);
                b.Box(0f, 0.8f, 0f, 2.8f, 2.6f, 2.8f, stone);
                b.Taper(0f, 3.4f, 0f, 1.9f, 1.9f, 15f, 1.2f, 1.2f, b.Paint(0xC99F78));
                b.Taper(0f, 18.4f, 0f, 1.2f, 1.2f, 1.6f, 0f, 0f, b.Paint(0xD9A93A));
            });
            b.Reserve(x, z, 6f, 6f);
        }

        /// <summary>
        /// Its nave is open, with doors at the front and at both sides.
        /// </summary>
        private static void Cathedral(CityBuilder b, float x, float z, int stone, int slate)
        {
            float ground = b.Plaza(x, z, 60f, 24f, 0f);
            int glass = b.Paint(0x35436B), rose = b.Paint(0x7B4B86);
            b.At(x, ground, z, 90f, () =>
            {
                // Two towers with a gate between them
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Box(side * 7f, -1f, -20f, 7f, 33f, 7f, stone);
                    b.Box(side * 7f, 32f, -20f, 7.8f, 0.8f, 7.8f, stone);
                    b.Box(side * 7f, 19f, -23.55f, 1.4f, 9f, 0.1f, glass, -1, 0f, false);
                    b.Box(side * 9f, 19f, -23.55f, 1f, 9f, 0.1f, glass, -1, 0f, false);
                    b.Box(side * 5f, 19f, -23.55f, 1f, 9f, 0.1f, glass, -1, 0f, false);
                    // The walls of the nave have a door on each side.
                    b.Box(side * 7f, 0f, -9f, 1.2f, 14f, 15f, stone);
                    b.Box(side * 7f, 0f, 10.5f, 1.2f, 14f, 18f, stone);
                    b.Box(side * 7f, 4f, 0f, 1.2f, 10f, 3f, stone);
                    for (float along = -13f; along <= 16f; along += 5.8f)
                    {
                        b.Box(side * 7.65f, 5f, along, 0.1f, 6f, 1.6f, glass, -1, 0f, false);
                        if (Math.Abs(along + 1.4f) > 2f)
                            b.Beam(new V3(side * 10f, 0f, along + 2.9f), new V3(side * 7.4f, 11f, along + 2.9f), 0.8f, 0.8f, stone, false);
                    }
                    for (float along = -11f; along <= 14f; along += 5f)
                        b.Cylinder(side * 3.6f, 0f, along, 0.5f, 13f, stone, 8);
                }
                b.Box(0f, 5f, -20f, 7f, 19f, 5f, stone);
                b.Round(0f, 0f, 0f, 3, stone, false, 0f, 0f, 0f, 0f);
                b.At(0f, 15f, -22.6f, 0f, () => b.Beam(new V3(0f, 0f, 0f), new V3(0f, 0f, -0.25f), 4.6f, 4.6f, rose, false));
                b.Box(0f, 0f, 19.5f, 14f, 14f, 1.2f, stone);
                b.Gable(0f, 14f, 1.4f, 37.5f, 16f, 7.5f, slate, stone, 90f);
                b.Taper(0f, 19f, 3f, 2.4f, 2.4f, 20f, 0f, 0f, slate, -1, 0f, false);
            });
            b.Reserve(x, z, 54f, 24f);
        }

        private static void DomeChurch(CityBuilder b, float x, float z, int stone)
        {
            float ground = b.Plaza(x, z, 40f, 34f, 0f);
            int gold = b.Paint(0xD9A93A);
            b.At(x, ground, z, 180f, () =>
            {
                b.Box(0f, -1f, 0f, 34f, 1.6f, 28f, stone);
                b.Box(0f, 0.6f, 0f, 28f, 14f, 22f, stone);
                for (float px = -8f; px <= 8f; px += 4f)
                    b.Cylinder(px, 0.6f, -12.4f, 0.7f, 11f, stone, 8);
                b.Box(0f, 11.6f, -12.2f, 20f, 1.4f, 3.2f, stone);
                b.Gable(0f, 13f, -12.2f, 20f, 3.2f, 3f, stone, stone);
                b.Round(0f, 14.6f, 0f, 16, stone, true, 9.5f, 0f, 9.5f, 9f, 10f, 9f, 10f, 10f);
                b.Dome(0f, 24.6f, 0f, 9f, 12f, gold, 16);
                b.Cylinder(0f, 36f, 0f, 1.6f, 4f, gold, 8, false);
                b.Taper(0f, 40f, 0f, 1.4f, 1.4f, 8f, 0f, 0f, gold, -1, 0f, false);
            });
            b.Reserve(x, z, 38f, 34f);
        }

        private static void GlassPyramid(CityBuilder b, float x, float z, int stone)
        {
            float ground = b.Plaza(x, z, 44f, 36f, 0f);
            b.At(x, ground, z, 0f, () =>
            {
                b.Box(0f, -0.5f, 0f, 21f, 0.9f, 21f, stone);
                b.Taper(0f, 0.4f, 0f, 18f, 18f, 12f, 0f, 0f, b.Glass(0x86A9B8, 0xD8DEE0));
                foreach (float side in new[] { -1f, 1f })
                    b.Taper(side * 15f, 0f, 8f, 4f, 4f, 2.6f, 0f, 0f, b.Glass(0x86A9B8, 0xD8DEE0));
            });
            b.Reserve(x, z, 44f, 36f);
        }
    }
}

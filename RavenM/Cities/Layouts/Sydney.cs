using System;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Sydney around its harbor: the opera house on its point, the large bridge to the north, and the city behind them.
    /// </summary>
    public static class Sydney
    {
        private const float BRIDGE = -62f;

        public static CityMap Build()
        {
            var b = new CityBuilder("sydney", "Sydney", 1788);
            b.Grows(CityTree.Round, CityTree.Eucalyptus, CityTree.Banyan, CityTree.Eucalyptus, CityTree.Round);
            b.Grows(CityTree.Palm, CityTree.Palm, CityTree.FanPalm);
            b.Meadow = new CityMeadow { Plants = new[] { CityTree.Fern, CityTree.Bush, CityTree.Agave }, Planted = 0.4f };
            int stone = b.Stone(0xD3BE94), paving = b.Paving(0xC2BBAC), grass = b.Grass(0x6F9A48, 0x5B8240), asphalt = b.Asphalt, bed = b.Dirt(0x8A7F62, 0x776C52), white = b.Paint(0xEFEDE4), pale = b.Paint(0xE3D9C2);
            float To(float x, float z, float ax, float az, float cx, float cz) => CityMath.DistanceToLine(x, z, ax, az, cx, cz, out _);
            // How far a spot is from the water: positive on land
            float Shore(float x, float z)
            {
                float land = 52f - z;
                land = Math.Max(land, 28f - To(x, z, 72f, 20f, 74f, 100f));
                land = Math.Max(land, 32f - To(x, z, BRIDGE, 20f, BRIDGE, 82f));
                land = Math.Max(land, 24f - To(x, z, 178f, 20f, 184f, 92f));
                land = Math.Max(land, 34f - To(x, z, 284f, 20f, 288f, 90f));
                // Darling Harbour and the bay in the east go deep into the city.
                land = Math.Min(land, To(x, z, -152f, 130f, -136f, -64f) - 24f);
                land = Math.Min(land, To(x, z, 232f, 120f, 226f, 12f) - 21f);
                float north = Math.Max(z - 190f, 26f - To(x, z, BRIDGE, 220f, BRIDGE, 184f));
                north = Math.Max(north, 26f - To(x, z, 88f, 220f, 92f, 178f));
                return Math.Max(land, north);
            }
            b.Landscape((x, z) =>
            {
                float shore = Shore(x, z), land = 5f + CityMath.Smooth(20f, 90f, shore) * (3f * CityMath.Fractal(x / 80f, z / 80f, 9, 2) + (z > 150f ? 6f : 0f) + 5f * CityMath.Smooth(180f, 300f, x));
                return CityMath.Lerp(-6f, land, CityMath.Smooth(-2f, 1.5f, shore));
            }, paving);
            bool InGarden(float x, float z) => x > 78f && x < 208f && z > -62f && Shore(x, z) > 6f && z < 100f || x > 66f && x < 124f && z > -156f && z < -112f;
            b.Cover(bed, (x, z, h) => h < 1f);
            b.Cover(grass, (x, z, h) => InGarden(x, z) && h > 3f);
            b.NoHouses = (x, z) => InGarden(x, z) || z > 60f && z < 150f && x > 30f && x < 120f || Shore(x, z) < 10f;

            string[] signs = { "PUB", "SURF", "CAFE", "HOTEL", "PIES", "BOOKS", "OPAL", "FISH", "BAR", "ROCKS", "MILK BAR", "THEATRE" };
            int[] shops = { b.Shops(0x3A4A44, 0xE4DDCB), b.Shops(0x5A3A2E, 0x2F6B8C), b.Shops(0x2A3850, 0xD9A93A), b.Shops(0xD6CDB8, 0x3F7D4C) };
            int[] roofs = { b.Paint(0x8A8E90), b.Paint(0x7A5A4C), b.Concrete(0xA9A69C) };
            var terrace = new CityStyle
            {
                Walls = new[] { b.Stone(0xD6BE90), b.Brick(0xA8583E), b.Plaster(0xEDE3CC), b.Brick(0x8F4F3C), b.Plaster(0xB9CBD0) }, Shops = shops, Signs = signs, Roof = CityRoof.Hip, Roofs = roofs, Trim = white,
                Accents = new[] { b.Paint(0x3A4A44), b.Paint(0xEFEDE4), b.Paint(0x5F2F2A) }, Inside = b.Plaster(0xE9E2D0), Window = CityWindow.French, MinFloors = 3, MaxFloors = 5, MinWidth = 11f, MaxWidth = 17f, Sidewalk = 4.5f, Behind = 0.75f, Tables = 0.4f,
            };
            var glass = new CityStyle
            {
                Walls = new[] { b.Glass(0x5B8494), b.Glass(0x86A9B4), b.Glass(0x47606C), b.Windows(0xCFC4AC) }, Signs = signs, Roofs = roofs, Trim = b.Paint(0xC9CCCB), Inside = b.Plaster(0xE3E0D8), Window = CityWindow.Lines, MinFloors = 9, MaxFloors = 20, MinWidth = 15f, MaxWidth = 21f,
            };
            terrace.Others = new[] { glass };
            terrace.Mix = 0.3f;
            var center = new CityStyle
            {
                Walls = terrace.Walls, Shops = shops, Signs = signs, Roof = CityRoof.Hip, Roofs = roofs, Trim = white, Accents = terrace.Accents, Inside = terrace.Inside, Window = CityWindow.Sills, MinFloors = 4, MaxFloors = 6, Sidewalk = 4.5f, Behind = 0.75f, Others = new[] { glass }, Mix = 0.6f, Tables = 0.25f,
            };
            b.Horizon(b.Grass(0x7C9A58, 0x68874A), terrace, 0.03f);

            CityRoad Way(float width, CityStyle style, params float[] spots) => b.Road(width, style, asphalt, paving, spots);
            var george = Way(14f, center, BRIDGE, 66f, -52f, 22f, -38f, -50f, -32f, -160f, -24f, -250f, -20f, -310f);
            Way(13f, center, 10f, 20f, 12f, -50f, 14f, -162f, 10f, -244f);
            var macquarie = Way(13f, center, 58f, 40f, 56f, -50f, 54f, -100f, 54f, -164f, 50f, -240f, 48f, -310f);
            var quay = Way(12f, center, -52f, 22f, 10f, 20f, 58f, 24f);
            Way(12f, center, -38f, -50f, 12f, -50f, 56f, -50f);
            Way(13f, center, -106f, -18f, -44f, -18f);
            Way(13f, center, -94f, -18f, -98f, 24f, -72f, 40f);
            var william = Way(14f, terrace, -34f, -104f, 14f, -102f, 54f, -100f, 160f, -92f, 262f, -78f, 330f, -82f);
            Way(13f, terrace, -34f, -104f, -98f, -106f, -94f, -18f);
            Way(13f, terrace, 262f, -78f, 276f, 10f, 284f, 80f);
            Way(13f, terrace, -172f, -18f, -250f, -30f, -330f, -40f);
            Way(13f, terrace, -196f, -22f, -200f, 34f);
            Way(12f, terrace, -250f, -30f, -254f, 36f, -200f, 34f);
            Way(13f, terrace, -196f, -22f, -190f, -126f, -98f, -162f, -32f, -160f, 54f, -164f, 160f, -158f, 214f, -166f, 320f, -204f);
            Way(12f, terrace, 262f, -78f, 214f, -166f, 196f, -262f, 194f, -310f);
            Way(12f, terrace, 160f, -92f, 160f, -158f, 120f, -248f);
            Way(13f, terrace, -190f, -126f, -204f, -236f, -112f, -246f, -24f, -250f, 50f, -240f, 120f, -248f, 196f, -262f, 300f, -270f);
            Way(12f, terrace, -98f, -162f, -112f, -246f, -110f, -310f);
            Way(12f, terrace, -204f, -236f, -310f, -230f);
            Way(12f, terrace, -190f, -126f, -310f, -134f);
            // The north shore
            Way(14f, terrace, BRIDGE, 196f, -60f, 240f, -58f, 320f);
            Way(13f, terrace, -320f, 226f, -180f, 236f, -60f, 240f, 60f, 238f, 180f, 232f, 320f, 226f);
            Way(12f, terrace, 92f, 190f, 90f, 236f, 96f, 316f);
            Way(12f, terrace, -180f, 236f, -176f, 316f);

            int deck = b.Concrete(0xB9B2A2);
            HarborBridge(b, stone);
            b.Bridge(-100f, -18f, -176f, -18f, 12f, 1.4f, deck, b.Planks(0x7A5638));
            b.CoastRamp(26f, 40f, 26f, 60f, stone);
            b.CoastRamp(-106f, -50f, -124f, -50f, stone);
            b.CoastRamp(196f, 40f, 218f, 40f, stone);
            b.CoastRamp(0f, 202f, 0f, 183f, stone, CityVehicleType.AttackBoat);
            void Follow(params float[] corners)
            {
                b.Quay(stone, 4f, corners);
            }
            // Walls where the shore is straight or bends slowly
            Follow(-1f, 53f, 45f, 53f);
            Follow(-30f, 53f, -1f, 53f);
            Follow(-384f, 53f, -178f, 53f);
            Follow(-107f, -62f, -118f, 52f);
            Follow(-165f, -62f, -172f, 40f);
            Follow(-384f, 188.5f, -92f, 188.5f);
            Follow(-34f, 188.5f, 60f, 188.5f);
            Follow(122f, 188.5f, 384f, 188.5f);

            int pyrmont = b.Point("Pyrmont", -222f, -34f, 0, 13f);
            int darling = b.Point("Darling Harbour", -130f, -112f, -1, 13f, 18f, 80f);
            int rocks = b.Point("The Rocks", -50f, 44f, -1, 11f);
            int opera = b.Point("Opera House", 70f, 44f, -1, 12f, 18f, 80f);
            int hyde = b.Point("Hyde Park", 94f, -134f, -1, 13f);
            int garden = b.Point("Botanic Garden", 140f, -14f, -1, 13f, 18f, 100f);
            int central = b.Point("Central Station", -24f, -236f, -1, 12f);
            int luna = b.Point("Luna Park", -24f, 218f, -1, 13f, 18f, 80f);
            int cross = b.Point("Kings Cross", 262f, -78f, 1, 14f);
            b.Link(pyrmont, darling, pyrmont, rocks, darling, central, darling, rocks, rocks, opera, rocks, luna, opera, garden, darling, hyde, central, hyde, hyde, cross, garden, cross, hyde, garden);
            b.LinkByWater(opera, luna, darling, luna, garden, luna);

            OperaHouse(b, 73f, 88f, white);
            // The tower with the golden top
            b.Landmark(34f, -78f, 0f, 20f, 20f, () =>
            {
                int gold = b.Paint(0xD6A63E), cable = b.Paint(0xC9C4B4), pane = b.Paint(0x4C5C60);
                b.Hall(0f, -1f, 0f, 19f, 22f, 19f, b.Windows(0xD6CBB2), white);
                b.Cylinder(0f, 20f, 0f, 2.4f, 82f, cable, 12);
                for (int i = 0; i < 12; i++)
                    b.Beam(new V3(CityMath.Sin(i * 30f) * 7f, 21f, CityMath.Cos(i * 30f) * 7f), new V3(CityMath.Sin(i * 30f + 120f) * 6f, 98f, CityMath.Cos(i * 30f + 120f) * 6f), 0.2f, 0.2f, cable, false);
                b.Round(0f, 98f, 0f, 18, gold, false, 2.6f, 0f, 7.4f, 5f, 7.4f, 7f, 7f, 7f);
                b.Round(0f, 105f, 0f, 18, pane, false, 7.2f, 0f, 7.6f, 2.4f);
                b.Round(0f, 107.4f, 0f, 18, gold, false, 7.9f, 0f, 7.9f, 1f, 5f, 3f, 5f, 5.4f, 2f, 6.4f, 0.4f, 8f, 0.2f, 24f);
            });
            Arcade(b, -66f, -76f, stone);
            b.DomeHall(24f, -272f, 0f, 48f, 24f, 11f, 0f, b.Stone(0xD6BE90), pale, b.Paint(0x7A5A4C));
            b.Landmark(-12f, -278f, 0f, 8f, 8f, () =>
            {
                b.Hall(0f, -1f, 0f, 7f, 36f, 7f, b.Stone(0xD6BE90), pale);
                for (int side = 0; side < 4; side++)
                    b.At(0f, 0f, 0f, side * 90f, () => { b.Disc(0f, 29f, -3.55f, 2.5f, white, 20); b.Beam(new V3(0f, 29f, -3.6f), new V3(0f, 31f, -3.6f), 0.25f, 0.05f, b.Paint(0x2B2E31), false); b.Beam(new V3(0f, 29f, -3.6f), new V3(1.3f, 29.4f, -3.6f), 0.3f, 0.05f, b.Paint(0x2B2E31), false); });
                b.Taper(0f, 35f, 0f, 7.4f, 7.4f, 7f, 1f, 1f, b.Paint(0x6F9A86));
            });
            LunaPark(b, white);
            b.Fountain(94f, -118f, 4f, stone);
            b.Ship(18f, 104f, 88f, 60f, 0xE8E4DA, false);
            b.Screens(284f, -104f, 0f, 15f, 24f, "COLA", "CROSS", "BAR", "OPEN");
            b.Skyscraper(-20f, -8f, 19f, 19f, 104f, b.Glass(0x47606C), white, 1);
            b.Skyscraper(34f, -8f, 17f, 17f, 92f, b.Glass(0x86A9B4), white, 2, 16f);
            foreach (var spot in new[] { new V3(130f, 0f, 90f), new V3(0f, 0f, 140f), new V3(150f, 0f, 140f), new V3(-140f, 0f, 60f), new V3(-134f, 0f, 20f), new V3(-220f, 0f, 120f), new V3(232f, 0f, 90f), new V3(260f, 0f, 150f) })
                b.SailBoat(spot.X, spot.Z, spot.X * 3f);

            b.Vehicles(pyrmont, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(cross, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.VehicleAt(CityVehicleType.TransportHelicopter, -226f, 8f, 90f);
            b.VehicleAt(CityVehicleType.TransportHelicopter, 230f, -52f, 270f);
            b.Vehicles(rocks, CityVehicleType.Jeep);
            b.Vehicles(central, CityVehicleType.Apc);
            b.Vehicles(luna, CityVehicleType.Apc, CityVehicleType.Jeep);
            b.VehicleAt(CityVehicleType.ArmedJeep, 116f, -22f, 270f);
            b.Turret(CityTurretType.AntiAir, 150f, 4f, 0f);
            b.Turret(CityTurretType.MachineGun, -54f, 208f, 180f);
            b.Turret(CityTurretType.MachineGun, 84f, 52f, 160f);
            b.Turret(CityTurretType.AntiTank, -206f, -44f, 90f);
            b.Turret(CityTurretType.AntiTank, 246f, -92f, 270f);

            b.Avenue(george, CityTree.Round, 20f, 2.4f, 0.7f);
            b.Avenue(macquarie, CityTree.Palm, 18f, 2.4f, 0.9f);
            b.Avenue(quay, CityTree.Palm, 14f, 2.4f, 0.9f);
            b.Avenue(william, CityTree.Round, 18f, 2.4f, 0.8f);
            b.Life(grass, CityTree.Round, 0.15f, new[] { 0xEFEDE4, 0xE0B22C, 0x2F5E86, 0x26282B, 0x8C2F2B, 0x9DA6A8 }, b.FoodCart, b.Hydrant, b.Kiosk);
            b.Scatter(130, 140f, 0f, 90f, 6f, (x, z) => b.Tree(b.Random.Chance(0.3f) ? CityTree.Palm : CityTree.Round, x, z, 1.1f), InGarden);
            b.Scatter(40, 94f, -134f, 34f, 6f, (x, z) => b.Tree(CityTree.Round, x, z, 1f), InGarden);

            b.Map.Radius = 310f;
            b.Map.Sky = new CitySky { Sun = 0xFFF3DC, SunPitch = 50f, SunYaw = 20f, Sky = 0x8FB4D6, Fog = 0xC6DAE6, FogDensity = 0.0011f };
            b.Map.Eye = new V3(150f, 34f, 122f);
            b.Map.Target = new V3(20f, 18f, 96f);
            return b.Finish();
        }

        /// <summary>
        /// The arch over the harbor, with the road hanging below it
        /// </summary>
        private static void HarborBridge(CityBuilder b, int stone)
        {
            const float SOUTH = 78f, NORTH = 198f;
            int steel = b.Paint(0x5F6A6E), dark = b.Paint(0x4A5458);
            b.Bridge(BRIDGE, SOUTH, BRIDGE, NORTH, 16f, 7f, b.Concrete(0xA9A59A), steel);
            b.At(BRIDGE, 0f, (SOUTH + NORTH) / 2f, 0f, () =>
            {
                const int PARTS = 18;
                const float LENGTH = 92f;
                float Top(float t) => 22f + 34f * (1f - (2f * t - 1f) * (2f * t - 1f));
                float Low(float t) => 5f + 42f * (1f - (2f * t - 1f) * (2f * t - 1f));
                foreach (float side in new[] { -9.4f, 9.4f })
                {
                    for (int i = 0; i < PARTS; i++)
                    {
                        float t0 = i / (float)PARTS, t1 = (i + 1) / (float)PARTS, z0 = (t0 - 0.5f) * LENGTH, z1 = (t1 - 0.5f) * LENGTH;
                        b.Beam(new V3(side, Top(t0), z0), new V3(side, Top(t1), z1), 1.1f, 1.1f, steel, false);
                        b.Beam(new V3(side, Low(t0), z0), new V3(side, Low(t1), z1), 1.3f, 1.3f, steel, false);
                        b.Beam(new V3(side, Low(t0), z0), new V3(side, Top(t0), z0), 0.6f, 0.6f, steel, false);
                        b.Beam(new V3(side, i < PARTS / 2 ? Top(t0) : Low(t0), z0), new V3(side, i < PARTS / 2 ? Low(t1) : Top(t1), z1), 0.5f, 0.5f, dark, false);
                        if (Low(t0) > 14f)
                            b.Beam(new V3(side, 11.6f, z0), new V3(side, Low(t0), z0), 0.35f, 0.35f, dark, false);
                    }
                }
                for (int i = 0; i <= PARTS; i++)
                {
                    float t = i / (float)PARTS, z = (t - 0.5f) * LENGTH;
                    b.Beam(new V3(-9.4f, Top(t), z), new V3(9.4f, Top(t), z), 0.7f, 0.7f, dark, false);
                    if (Low(t) > 19f)
                        b.Beam(new V3(-9.4f, Low(t), z), new V3(9.4f, Low(t), z), 0.7f, 0.7f, dark, false);
                }
                foreach (float end in new[] { -1f, 1f })
                {
                    foreach (float side in new[] { -1f, 1f })
                    {
                        b.Taper(side * 12.4f, -6f, end * 50f, 6.4f, 8f, 40f, 5f, 6.4f, stone);
                        b.Box(side * 12.4f, 34f, end * 50f, 5.8f, 1f, 7.2f, stone, -1, 0f, false);
                        b.Slab(side * 12.4f, 24f, end * 50f, 1.4f, 5f, 3.7f, b.Paint(0x4A4438));
                    }
                }
                // Two flags at the top
                foreach (float side in new[] { -5f, 5f })
                {
                    b.Cylinder(side, 56f, 0f, 0.15f, 8f, dark, 5, false);
                    b.Slab(side, 61f, 0f, 0.1f, 2.4f, 4f, b.Paint(side < 0f ? 0x23356B : 0xB8382A));
                }
            });
        }

        private static void OperaHouse(CityBuilder b, float x, float z, int white)
        {
            int base1 = b.Stone(0xC9A98C), tiles = b.Paint(0xF6F3EA), under = b.Paint(0xC9BFAE), pane = b.Paint(0x5B4A3A);
            void Shell(float sx, float y, float sz, float yaw, float width, float height, float length)
            {
                b.At(sx, y, sz, yaw, () =>
                {
                    const int ALONG = 7, UP = 5;
                    V3 P(float u, float v, float side)
                    {
                        float s = CityMath.Sin(v * 90f), c = CityMath.Cos(v * 90f);
                        float wide = width / 2f * CityMath.Sin(20f + u * 70f), high = height * (0.12f + 0.88f * CityMath.Sin(u * 90f));
                        return new V3(side * wide * c, high * s, CityMath.Lerp(length * (0.42f - u * 0.5f), length * (0.5f - u), s));
                    }
                    for (int i = 0; i < ALONG; i++)
                    {
                        for (int j = 0; j < UP; j++)
                        {
                            float u0 = i / (float)ALONG, u1 = (i + 1) / (float)ALONG, v0 = j / (float)UP, v1 = (j + 1) / (float)UP;
                            foreach (float side in new[] { -1f, 1f })
                            {
                                V3 a = P(u0, v0, side), d = P(u0, v1, side), e = P(u1, v1, side), f = P(u1, v0, side);
                                b.Panel(a, d, e, f, side > 0f ? tiles : under);
                                b.Panel(f, e, d, a, side > 0f ? under : tiles);
                            }
                        }
                    }
                    for (int j = 0; j < UP; j++)
                    {
                        // Glass below the edge, behind bars
                        V3 l0 = P(0.86f, j / (float)UP, -1f), l1 = P(0.86f, (j + 1) / (float)UP, -1f), r0 = P(0.86f, j / (float)UP, 1f), r1 = P(0.86f, (j + 1) / (float)UP, 1f);
                        b.Panel(l0, l1, r1, r0, pane);
                        foreach (float side in new[] { -1f, 1f })
                            b.Beam(P(1f, j / (float)UP, side), P(1f, (j + 1) / (float)UP, side), 0.5f, 0.5f, tiles, false);
                    }
                    // For bullets
                    b.Map.Boxes.Add(new CityBox { Center = b.WorldSpot(0f, height * 0.3f, length * 0.08f), Size = new V3(width * 0.7f, height * 0.6f, length * 0.5f), Yaw = b.Turn });
                });
            }
            b.Landmark(x, z, 180f, 44f, 60f, () =>
            {
                b.Box(0f, -2f, -3f, 42f, 6.4f, 50f, base1);
                b.Box(0f, 4.4f, -3f, 38f, 1.6f, 44f, base1);
                // The wide stairs on the side of the city
                for (int i = 0; i < 8; i++)
                    b.Box(0f, -1f, 29f - i * 1f, 34f, 1.5f + i * 0.55f, 1.05f, base1);
                foreach (float hall in new[] { -1f, 1f })
                {
                    float size = hall < 0f ? 1f : 0.86f, turn = hall * 5f;
                    Shell(hall * 9.6f, 6f, -14f, turn, 17f * size, 20f * size, 20f * size);
                    Shell(hall * 9f, 6f, -3f, turn, 18f * size, 25f * size, 21f * size);
                    Shell(hall * 8.6f, 6f, 6f, turn, 15f * size, 17f * size, 17f * size);
                    Shell(hall * 8.6f, 6f, 13f, 180f + turn, 12f * size, 12f * size, 14f * size);
                }
                Shell(-14f, 4.4f, 20f, 150f, 9f, 7f, 9f);
                Shell(-17f, 4.4f, 16f, -20f, 8f, 6f, 8f);
                for (float along = -24f; along <= 18f; along += 3f)
                {
                    foreach (float side in new[] { -1f, 1f })
                        b.At(0f, 0f, along, side * 90f, () => b.Slab(0f, 1f, -21f, 1.6f, 2f, 0.1f, pane));
                }
            });
        }

        /// <summary>
        /// The long market building with its green domes
        /// </summary>
        private static void Arcade(CityBuilder b, float x, float z, int stone)
        {
            int copper = b.Paint(0x6F9A86), pane = b.Paint(0x3D4A50), pale = b.Paint(0xE3D9C2);
            b.Landmark(x, z, 90f, 46f, 18f, () =>
            {
                b.Hall(0f, -1f, 0f, 44f, 14f, 16f, stone);
                foreach (float part in new[] { -19f, 0f, 19f })
                {
                    float r = part == 0f ? 6f : 2.4f;
                    b.Round(part, 13f, 0f, 14, stone, false, r, 0f, r, r * 0.6f);
                    b.Dome(part, 13f + r * 0.6f, 0f, r * 1.06f, r * 1.1f, copper, 14, false);
                    b.Round(part, 13f + r * 1.66f, 0f, 8, copper, false, r * 0.2f, 0f, r * 0.2f, r * 0.3f, 0f, r * 0.8f);
                    if (part != 0f)
                        foreach (float side in new[] { -6f, 6f })
                            b.Dome(part, 13f, side, 1.6f, 2.4f, copper, 10, false);
                }
                foreach (float face in new[] { 0f, 180f })
                {
                    b.At(0f, 0f, 0f, face, () =>
                    {
                        for (float along = -20f; along <= 20f; along += 4f)
                        {
                            b.Slab(along, 0.4f, -8f, 2.8f, 3.6f, 0.1f, pane);
                            b.Slab(along, 5.4f, -8f, 2.2f, 3.4f, 0.1f, pane);
                            b.Disc(along, 8.8f, -8.12f, 1.1f, pane, 12);
                            b.Arch(along, 8.8f, -8.15f, 1.3f, 1.3f, 0.4f, 0.4f, pale, 0f, 8, false);
                            b.Slab(along + 2f, 0f, -8f, 0.7f, 12f, 0.5f, pale, true, false);
                        }
                        b.Slab(0f, 4.4f, -8f, 44f, 0.4f, 1.6f, pale);
                        b.Slab(0f, 12f, -8f, 44.6f, 1f, 0.7f, pale, false);
                    });
                }
            });
        }

        /// <summary>
        /// The amusement park below the bridge. Its entrance is a laughing face.
        /// </summary>
        private static void LunaPark(CityBuilder b, int white)
        {
            int yellow = b.Paint(0xF2CB4A), red = b.Paint(0xC8352B), blue = b.Paint(0x2F6FB0), black = b.Paint(0x26282B), pink = b.Paint(0xF0B49C);
            b.OnGround(-44f, 216f, 90f, () =>
            {
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Box(side * 8.6f, -1f, 0f, 4f, 18f, 4f, blue);
                    b.Taper(side * 8.6f, 17f, 0f, 4.4f, 4.4f, 8f, 0.3f, 0.3f, yellow, -1, 0f, false);
                    for (float y = 1f; y < 16f; y += 3f)
                        b.Box(side * 8.6f, y, 0f, 4.1f, 0.8f, 4.1f, y % 2f < 1f ? red : yellow, -1, 0f, false);
                }
                foreach (float face in new[] { 0f, 180f })
                {
                    b.At(0f, 0f, 0f, face, () =>
                    {
                        b.Disc(0f, 11f, -1f, 6.2f, pink, 24);
                        foreach (float side in new[] { -1f, 1f })
                        {
                            b.Disc(side * 2.4f, 12.8f, -1.1f, 1.5f, white, 16);
                            b.Disc(side * 2.4f, 12.6f, -1.15f, 0.8f, blue, 14);
                            b.Disc(side * 2.4f, 12.6f, -1.2f, 0.4f, black, 10);
                            b.Disc(side * 4.2f, 9.8f, -1.1f, 1f, red, 12);
                            b.Arch(side * 2.4f, 14.2f, -1.2f, 1.6f, 0.9f, 0.3f, 0.2f, black, 0f, 8, false);
                        }
                        b.Disc(0f, 11f, -1.15f, 0.8f, pink, 12);
                        b.Arch(0f, 9.4f, -1.1f, 4f, -3f, 1f, 0.6f, red, 0f, 12, false);
                        for (int i = -3; i <= 3; i++)
                            b.Slab(i * 1.1f, 6.8f + Math.Abs(i) * 0.45f, -1f, 0.95f, 1.1f, 0.2f, white);
                        for (int i = 0; i < 14; i++)
                            b.Beam(new V3(CityMath.Sin(i * 14f - 91f) * 6.2f, 11f + CityMath.Cos(i * 14f - 91f) * 6.2f, -0.6f), new V3(CityMath.Sin(i * 14f - 91f) * 8.4f, 11f + CityMath.Cos(i * 14f - 91f) * 8.4f, -0.6f), 0.7f, 0.4f, yellow, false);
                    });
                }
                b.Box(0f, 5.6f, 0f, 12f, 10.4f, 1.6f, pink);
            });
            b.KeepClear(-44f, 216f, 12f, 16f);
            b.FerrisWheel(20f, 214f, 0f, 17f, white, red);
            // A carousel
            b.Landmark(-2f, 220f, 0f, 14f, 14f, () =>
            {
                b.Round(0f, -0.5f, 0f, 16, b.Planks(), true, 6f, 0f, 6f, 0.8f);
                b.Cylinder(0f, 0.3f, 0f, 1f, 4f, yellow, 12);
                for (int i = 0; i < 16; i++)
                {
                    float a = i * 22.5f, c = a + 22.5f;
                    b.Panel(new V3(CityMath.Sin(a) * 6.6f, 4f, CityMath.Cos(a) * 6.6f), new V3(0f, 6.6f, 0f), new V3(0f, 6.6f, 0f), new V3(CityMath.Sin(c) * 6.6f, 4f, CityMath.Cos(c) * 6.6f), i % 2 == 0 ? red : white);
                    b.Panel(new V3(CityMath.Sin(c) * 6.6f, 4f, CityMath.Cos(c) * 6.6f), new V3(0f, 6.6f, 0f), new V3(0f, 6.6f, 0f), new V3(CityMath.Sin(a) * 6.6f, 4f, CityMath.Cos(a) * 6.6f), i % 2 == 0 ? red : white);
                    if (i % 2 == 0)
                    {
                        b.At(CityMath.Sin(a) * 4.6f, 0.3f, CityMath.Cos(a) * 4.6f, a + 90f, () =>
                        {
                            b.Cylinder(0f, 0f, 0f, 0.06f, 4f, yellow, 5);
                            b.Box(0f, 1f, 0f, 0.5f, 0.6f, 1.4f, i % 4 == 0 ? white : b.Paint(0x5B4030), -1, 0f, false);
                            b.Beam(new V3(0f, 1.4f, -0.6f), new V3(0f, 2.1f, -1f), 0.3f, 0.4f, i % 4 == 0 ? white : b.Paint(0x5B4030), false);
                        });
                    }
                }
            });
        }
    }
}

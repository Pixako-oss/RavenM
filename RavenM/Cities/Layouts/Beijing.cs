using System;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Beijing along its old axis: from the square in the south through the Forbidden City to the hill behind it.
    /// </summary>
    public static class Beijing
    {
        private const float PALACE_Z = 50f, HILL_Z = 200f, LAKE_X = -150f, LAKE_Z = 106f, TEMPLE_X = 128f, TEMPLE_Z = -268f;

        public static CityMap Build()
        {
            var b = new CityBuilder("beijing", "Beijing", 1420);
            b.Grows(CityTree.Round, CityTree.Round, CityTree.Round, CityTree.Ginkgo);
            b.Grows(CityTree.Pine, CityTree.CloudPine, CityTree.Cypress, CityTree.Pine);
            int paving = b.Paving(0xB7B2A8), gray = b.Stone(0x9A978F), grass = b.Grass(0x77954E, 0x607F42), asphalt = b.Asphalt, bed = b.Dirt(0x6A6658, 0x565347), marble = b.Stone(0xE3E0D6), white = b.Paint(0xEDEAE0), brick = b.Material(CityTexture.Paving, 0xA39A8A, 0, 8f);
            float Moat(float x, float z) => Math.Max(Math.Abs(x) / 66f, Math.Abs(z - PALACE_Z) / 89f);
            float Lake(float x, float z) => (float)Math.Sqrt((x - LAKE_X) * (x - LAKE_X) / 1444f + (z - LAKE_Z) * (z - LAKE_Z) / 4356f);
            float Round(float x, float z, float cx, float cz) => (float)Math.Sqrt((x - cx) * (x - cx) + (z - cz) * (z - cz));
            bool InTemple(float x, float z) => x > 46f && x < 212f && z < -224f && z > -312f;
            b.Landscape((x, z) =>
            {
                float land = 5f;
                land += 20f * (1f - CityMath.Smooth(5f, 38f, Round(x, z, 0f, HILL_Z)));
                // Mountains in the north, with the wall on them
                land += CityMath.Smooth(312f, 372f, z) * (24f + 20f * CityMath.Fractal(x / 60f, 0f, 3, 3));
                float moat = Moat(x, z), ring = moat > 0.85f && moat < 1f ? Math.Min(CityMath.Smooth(0.85f, 0.87f, moat), 1f - CityMath.Smooth(0.98f, 1f, moat)) : 0f;
                float lake = 1f - CityMath.Smooth(0.94f, 1.02f, Lake(x, z));
                lake = Math.Min(lake, CityMath.Smooth(13f, 17f, Round(x, z, LAKE_X, 88f)));
                return CityMath.Lerp(land, -3f, Math.Max(ring, lake));
            }, paving);
            b.Cover(bed, (x, z, h) => h < 1f);
            b.Cover(brick, (x, z, h) => Moat(x, z) < 0.85f);
            b.Cover(gray, (x, z, h) => h > 0.4f && h < 4.8f);
            b.Cover(grass, (x, z, h) => h > 5.6f || z > 318f || InTemple(x, z) || h > 4f && Lake(x, z) < 1.2f);
            b.NoHouses = (x, z) => Moat(x, z) < 1.05f || Lake(x, z) < 1.25f || InTemple(x, z) || Round(x, z, 0f, HILL_Z) < 42f || Math.Abs(x) < 46f && z > -206f && z < -40f || z > 312f;

            string[] signs = { "NOODLES", "TEA", "DUMPLINGS", "SILK", "HOTEL", "HOTPOT", "JADE", "DUCK", "BOOKS", "MARKET", "BAR", "HUTONG" };
            int[] shops = { b.Shops(0x7A2A22, 0xD9A93A), b.Shops(0x3F5A4C, 0xB8382A), b.Shops(0x5A5852, 0x8C2F2B) };
            int tile = b.RoofTiles(0x6E7374);
            var hutong = new CityStyle
            {
                Walls = new[] { b.Brick(0x8C8D8A, 0xB5B4AE), b.Brick(0x7F807E, 0xA9A8A2), b.Plaster(0xB9B4A6) }, Shops = shops, Signs = signs, Roof = CityRoof.Gable, Roofs = new[] { tile, b.RoofTiles(0x5F6466) }, Trim = b.Paint(0x8F8E88),
                Accents = new[] { b.Paint(0x9C2F24), b.Paint(0x2F6B4A) }, Inside = b.Plaster(0xE0D8C4), Window = CityWindow.Shutters, MinFloors = 1, MaxFloors = 3, MinWidth = 11f, MaxWidth = 17f, Sidewalk = 4f, Behind = 0.95f, Banners = 0.2f, Tables = 0.3f, Alleys = 0.4f,
            };
            var block = new CityStyle
            {
                Walls = new[] { b.Windows(0xC9C2B2), b.Windows(0xB08A70), b.Plaster(0xD6CDB8), b.Glass(0x5F7F8C) }, Shops = shops, Signs = signs, Roofs = new[] { b.Concrete(0xA19E96), b.Paint(0x7A7C7C) }, Trim = b.Paint(0xD0CCC0),
                Accents = new[] { b.Paint(0xC9C6BC), b.Paint(0xA9554A) }, Inside = b.Plaster(0xE0DCCF), Window = CityWindow.Balconies, MinFloors = 5, MaxFloors = 10, MinWidth = 15f, MaxWidth = 21f, Coolers = 0.45f, Banners = 0.25f, Behind = 0.75f, Sidewalk = 5f,
            };
            hutong.Others = new[] { block };
            hutong.Mix = 0.2f;
            block.Others = new[] { hutong };
            block.Mix = 0.25f;
            b.Horizon(paving, block, 0.08f);
            b.NoDistantHouses = (x, z) => z > 330f;

            CityRoad Way(float width, CityStyle style, params float[] spots) => b.Road(width, style, asphalt, paving, spots);
            var avenue = Way(24f, block, -384f, -78f, 384f, -78f);
            var ring = Way(13f, hutong, -82f, -78f, -84f, 152f, 84f, 152f, 82f, -78f);
            Way(12f, hutong, -84f, 152f, -86f, 248f);
            Way(12f, hutong, 84f, 152f, 84f, 248f);
            Way(13f, hutong, -320f, 240f, -210f, 246f, -86f, 248f, 84f, 248f, 134f, 246f, 238f, 242f, 320f, 238f);
            Way(13f, block, -54f, -78f, -54f, -214f, 54f, -214f, 54f, -78f);
            Way(14f, hutong, 0f, -214f, 0f, -310f);
            Way(13f, block, -54f, -214f, -140f, -208f, -212f, -208f, -330f, -202f);
            Way(13f, block, 54f, -214f, 150f, -206f, 240f, -200f, 330f, -198f);
            var wang = b.Road(13f, block, b.Cobbles(0x8F8B84), paving, 134f, -78f, 134f, 60f, 134f, 246f);
            Way(13f, block, 134f, 60f, 240f, 62f, 330f, 60f);
            Way(14f, block, 240f, -78f, 240f, 62f, 238f, 242f, 236f, 310f);
            Way(14f, block, 240f, -78f, 240f, -200f, 238f, -310f);
            Way(14f, hutong, -212f, -78f, -214f, 40f, -212f, 150f, -210f, 246f);
            Way(13f, block, -212f, -78f, -212f, -208f, -210f, -310f);
            Way(12f, hutong, -212f, 10f, -84f, 12f);
            Way(12f, hutong, -214f, 40f, -330f, 44f);
            Way(12f, hutong, -212f, 150f, -320f, 154f);
            Way(12f, block, -140f, -78f, -140f, -208f, -136f, -310f);
            Way(12f, block, 150f, -78f, 150f, -206f);
            b.Plaza(0f, -146f, 88f, 112f, 0f, brick);

            // The ways over the moat, and to the island in the lake
            b.Bridge(0f, -42f, 0f, -20f, 13f, 0.6f, marble, marble, 1f, false);
            b.Bridge(0f, 142f, 0f, 120f, 12f, 0.6f, marble, marble, 1f, false);
            b.Bridge(70f, 40f, 50f, 40f, 10f, 0.6f, marble, marble, 1f, false);
            b.Bridge(-150f, 34f, -150f, 76f, 7f, 1.2f, marble, marble, 1f, false);
            b.CoastRamp(-130f, 40f, -138f, 58f, gray);

            int temple = b.Point("Temple of Heaven", 74f, -262f, 0, 14f);
            int square = b.Point("Tiananmen Square", 0f, -108f, -1, 14f);
            int palace = b.Point("Forbidden City", 0f, 4f, -1, 13f);
            int lake = b.Point("Beihai", -150f, 22f, -1, 11f);
            int hill = b.Point("Jingshan", 0f, 167f, -1, 9f, 15f);
            int wangfu = b.Point("Wangfujing", 134f, 60f, -1, 12f);
            int nest = b.Point("Bird's Nest", 186f, 160f, -1, 11f, 18f, 80f);
            int center = b.Point("Business District", 240f, -78f, -1, 13f);
            int drum = b.Point("Drum Tower", -148f, 236f, 1, 13f);
            b.Link(temple, square, temple, center, square, palace, square, lake, square, center, palace, hill, palace, wangfu, lake, hill, lake, drum, hill, drum, hill, nest, wangfu, nest, wangfu, center, nest, drum, palace, lake);

            int red = b.Plaster(0xA8392B), gold = b.RoofTiles(0xD9A23A), wood = b.Paint(0xA3302A), green = b.Paint(0x2F6B5C);
            Palace(b, red, gold, wood, green, marble);
            // The gate at the avenue, on its red base with five doors
            b.Landmark(0f, -56f, 0f, 46f, 14f, () =>
            {
                b.Taper(0f, -1f, 0f, 46f, 13f, 9f, 44f, 11.4f, red);
                b.Box(0f, 8f, 0f, 45f, 0.8f, 12.4f, marble);
                foreach (float face in new[] { 0f, 180f })
                {
                    b.At(0f, 0f, 0f, face, () =>
                    {
                        foreach (float door in new[] { -13f, -6.5f, 0f, 6.5f, 13f })
                        {
                            float w = door == 0f ? 3.4f : 2.6f;
                            b.Slab(door, 0f, -6.2f, w, 3.2f, 0.3f, b.Paint(0x35241F));
                            b.Disc(door, 3.2f, -6.55f, w / 2f, b.Paint(0x35241F), 12);
                            b.Arch(door, 3.2f, -6.6f, w / 2f + 0.2f, w / 2f + 0.2f, 0.4f, 0.3f, marble, 0f, 8, false);
                        }
                    });
                }
                Pavilion(b, 8.8f, 34f, 9f, 6f, 9, wood, gold, green, true);
            });
            b.Landmark(0f, -132f, 0f, 11f, 11f, () =>
            {
                b.Box(0f, -0.5f, 0f, 11f, 1.3f, 11f, marble);
                b.Box(0f, 0.8f, 0f, 7f, 1.2f, 7f, marble);
                b.Box(0f, 2f, 0f, 3.6f, 3f, 3.6f, marble);
                b.Taper(0f, 5f, 0f, 2.4f, 2.4f, 21f, 1.9f, 1.9f, marble);
                b.Box(0f, 26f, 0f, 2.7f, 0.7f, 2.7f, marble);
                b.Taper(0f, 26.7f, 0f, 2.3f, 2.3f, 1.8f, 0.6f, 0.6f, marble);
            });
            // The two halls at the sides of the square, and the one in the south
            Hall(b, -80f, -146f, 270f, 78f, 26f, 15f, marble, gold);
            Hall(b, 80f, -146f, 90f, 78f, 26f, 14f, marble, gold);
            Hall(b, 0f, -178f, 0f, 40f, 24f, 12f, marble, gold);
            b.Landmark(0f, -238f, 0f, 30f, 13f, () =>
            {
                foreach (float side in new[] { -1f, 1f })
                    b.Taper(side * 9.4f, -1f, 0f, 11.2f, 12f, 11f, 10.4f, 11f, b.Brick(0x7F807E, 0xA9A8A2));
                b.Box(0f, 5.4f, 0f, 9f, 4.6f, 11f, b.Brick(0x7F807E, 0xA9A8A2));
                Pavilion(b, 10f, 24f, 8f, 5f, 7, wood, b.RoofTiles(0x5F7F6C), green, true);
            });
            b.KeepClear(0f, -238f, 8f, 26f);
            RoundTemple(b, TEMPLE_X, TEMPLE_Z, marble, wood, green);
            Wuting(b, 0f, HILL_Z, wood, gold, green, marble);
            Dagoba(b, LAKE_X, 90f, white);
            Drums(b, -148f, 268f, red, wood, green);
            Television(b, 278f, -30f);
            b.Skyscraper(284f, -128f, 24f, 24f, 128f, b.Glass(0x6F8C96), b.Paint(0x9AA6A9), 1);
            b.Skyscraper(206f, -120f, 18f, 18f, 84f, b.Glass(0x47606C), b.Paint(0x9AA6A9), 2);
            Nest(b, 186f, 200f, grass);

            b.Vehicles(temple, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(drum, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(square, CityVehicleType.Tank);
            b.Vehicles(center, CityVehicleType.Apc, CityVehicleType.Jeep);
            b.Vehicles(lake, CityVehicleType.Apc);
            b.Vehicles(wangfu, CityVehicleType.ArmedJeep);
            b.VehicleAt(CityVehicleType.Quad, -20f, 8f, 90f);
            b.Turret(CityTurretType.MachineGun, 10f, 164f, 180f);
            b.Turret(CityTurretType.MachineGun, 14f, -6f, 180f);
            b.Turret(CityTurretType.AntiTank, 14f, -100f, 180f);
            b.Turret(CityTurretType.AntiTank, 224f, -96f, 270f);
            b.Turret(CityTurretType.AntiAir, -20f, -96f, 180f);

            // The great wall on the mountains
            for (int i = 0; i < 16; i++)
            {
                float Way2(float x) => 350f + 10f * CityMath.Sin(x * 1.7f);
                float ax = -380f + i * 47f, cx = ax + 47f;
                b.LongWall(ax, Way2(ax), cx, Way2(cx), 5f, 4f, gray, true);
                b.OnGround(ax, Way2(ax), 0f, () => b.Box(0f, -4f, 0f, 8f, 15f, 8f, gray));
            }

            b.Avenue(avenue, CityTree.Poplar, 20f, 3f, 0.8f);
            b.Avenue(ring, CityTree.Round, 16f, 3f, 0.8f);
            b.Avenue(wang, CityTree.Round, 20f, 2.4f, 0.7f);
            b.Life(grass, CityTree.Round, 0.15f, new[] { 0xC9B26A, 0x2F5E86, 0x26282B, 0xEDEAE0, 0x8C2F2B, 0x5F7F6C }, b.Bicycles, b.Bicycles, Lantern, b.FoodCart);
            b.Scatter(90, 0f, HILL_Z, 40f, 5f, (x, z) => b.Tree(CityTree.Pine, x, z, 0.8f), (x, z) => b.Height(x, z) > 6f && Math.Abs(x) > 5f);
            b.Scatter(110, TEMPLE_X, TEMPLE_Z, 90f, 6f, (x, z) => b.Tree(CityTree.Pine, x, z, 1f), InTemple);
            b.Scatter(70, LAKE_X, LAKE_Z, 80f, 5f, (x, z) => b.Tree(CityTree.Willow, x, z, 1f), (x, z) => Lake(x, z) < 1.22f);
            b.Scatter(160, 0f, 350f, 380f, 6f, (x, z) => b.Tree(CityTree.Pine, x, z, 1.1f), (x, z) => z > 322f);

            void Lantern(float x, float z, float yaw)
            {
                b.OnGround(x, z, yaw, () =>
                {
                    int lantern = b.Paint(0xC8322A), tip = b.Paint(0xD9A93A);
                    b.Cylinder(0f, 0f, 0f, 0.08f, 3.6f, b.Paint(0x4A2F28), 6);
                    b.Box(0f, 3.4f, 0f, 1.9f, 0.1f, 0.1f, b.Paint(0x4A2F28), -1, 0f, false);
                    foreach (float side in new[] { -0.8f, 0.8f })
                    {
                        b.Round(side, 2.4f, 0f, 10, lantern, false, 0.2f, 0f, 0.42f, 0.2f, 0.42f, 0.6f, 0.2f, 0.8f);
                        b.Box(side, 2.1f, 0f, 0.1f, 0.3f, 0.1f, tip, -1, 0f, false);
                    }
                });
                b.MarkProp(x, z, 2.2f, 1f, yaw);
            }

            b.Map.Radius = 312f;
            b.Map.Sky = new CitySky { Sun = 0xFFE8CC, SunPitch = 42f, SunYaw = 215f, Sky = 0xA3AEB8, Fog = 0xD2CEC4, FogDensity = 0.0018f };
            b.Map.Eye = new V3(-40f, 34f, -50f);
            b.Map.Target = new V3(4f, 6f, 30f);
            return b.Finish();
        }

        /// <summary>
        /// A hall of red pillars with a wide roof, or with two of them
        /// </summary>
        private static void Pavilion(CityBuilder b, float y, float width, float depth, float height, int pillars, int wood, int tiles, int green, bool isDouble)
        {
            int pane = b.Paint(0x5B241E), gold = b.Paint(0xD9A93A);
            b.Box(0f, y, 0f, width * 0.84f, height, depth * 0.7f, wood);
            foreach (float face in new[] { 0f, 180f })
            {
                b.At(0f, y, 0f, face, () =>
                {
                    for (int i = 0; i < pillars; i++)
                    {
                        float along = -width * 0.46f + width * 0.92f * i / (pillars - 1f);
                        b.Cylinder(along, 0f, -depth * 0.46f, 0.32f, height, wood, 8);
                        if (i + 1 < pillars)
                            b.Slab(along + width * 0.46f / (pillars - 1f), 0.3f, -depth * 0.35f, width * 0.6f / (pillars - 1f), height * 0.62f, 0.1f, pane);
                    }
                    b.Slab(0f, height - 0.9f, -depth * 0.46f, width * 0.94f, 0.9f, 0.3f, green);
                    b.Slab(0f, height - 0.5f, -depth * 0.46f - 0.3f, width * 0.94f, 0.16f, 0.05f, gold);
                });
            }
            b.At(0f, y + height, 0f, 0f, () =>
            {
                if (!isDouble)
                {
                    b.TempleRoof(0f, width * 1.12f, depth * 1.4f, height * 1.05f, tiles, gold, 0.6f);
                    return;
                }
                b.Taper(0f, 0f, 0f, width * 1.12f, depth * 1.4f, height * 0.4f, width * 0.84f, depth * 0.84f, tiles);
                b.Box(0f, height * 0.36f, 0f, width * 0.8f, height * 0.36f, depth * 0.76f, green, -1, 0f, false);
                b.TempleRoof(height * 0.7f, width * 0.98f, depth * 1.16f, height * 0.95f, tiles, gold, 0.6f);
            });
        }

        private static void Palace(CityBuilder b, int red, int gold, int wood, int green, int marble)
        {
            const float W = 53f, S = PALACE_Z - 73f, N = PALACE_Z + 73f;
            void Wall(float ax, float az, float cx, float cz)
            {
                b.LongWall(ax, az, cx, cz, 6f, 2.4f, red, false);
                float yaw = CityBuilder.Direction(ax, az, cx, cz) - 90f, length = (float)Math.Sqrt((cx - ax) * (cx - ax) + (cz - az) * (cz - az));
                b.OnGround((ax + cx) / 2f, (az + cz) / 2f, yaw, () => b.Gable(0f, 6f, 0f, length, 3.4f, 1.1f, gold, gold, 0f, false));
            }
            // Leaves the moat below as it is
            void OnWall(float x, float z, float width, float depth, Action build)
            {
                b.At(x, 5f, z, 0f, build);
                b.Reserve(x, z, width, depth);
            }
            foreach (float side in new[] { -1f, 1f })
            {
                Wall(side * 7f, S, side * W, S);
                Wall(side * 7f, N, side * W, N);
                if (side < 0f)
                    Wall(side * W, S, side * W, N);
                else
                {
                    Wall(W, S, W, 33f);
                    Wall(W, 47f, W, N);
                }
                // The towers in the corners
                foreach (float end in new[] { S, N })
                    OnWall(side * W, end, 9f, 9f, () =>
                    {
                        b.Box(0f, -1f, 0f, 8f, 8f, 8f, red);
                        Pavilion(b, 7f, 9f, 9f, 3f, 4, wood, gold, green, true);
                    });
            }
            // The large gate has three wings that can be walked under.
            OnWall(0f, S, 34f, 12f, () =>
            {
                foreach (float side in new[] { -1f, 1f })
                    b.Box(side * 10.4f, -1f, 0f, 12.8f, 9f, 11f, red);
                b.Box(0f, 4.6f, 0f, 8.4f, 3.4f, 11f, red);
                b.Box(0f, 8f, 0f, 34.4f, 0.7f, 11.8f, marble);
                Pavilion(b, 8.6f, 24f, 8f, 5f, 7, wood, gold, green, true);
                foreach (float side in new[] { -14f, 14f })
                    b.At(side, 0f, 0f, 0f, () => Pavilion(b, 8.6f, 6f, 6f, 3.6f, 3, wood, gold, green, false));
            });
            b.KeepClear(0f, S, 8f, 40f);
            OnWall(0f, N, 26f, 9f, () =>
            {
                foreach (float side in new[] { -1f, 1f })
                    b.Box(side * 8.4f, -1f, 0f, 8.8f, 8f, 8f, red);
                b.Box(0f, 4.6f, 0f, 8.4f, 2.4f, 8f, red);
                Pavilion(b, 7f, 20f, 7f, 4f, 6, wood, gold, green, true);
            });
            b.KeepClear(0f, N, 8f, 34f);
            b.KeepClear(W, 40f, 26f, 10f);

            // The halls stand one behind the other on terraces of marble.
            void Terrace(float z, float width, float depth, float height, float hall, int pillars, bool isDouble)
            {
                b.Landmark(0f, z, 0f, width, depth, () =>
                {
                    for (int step = 0; step < 3; step++)
                    {
                        float w = width - step * 3f, d = depth - 5f - step * 3f, y = step * height / 3f;
                        b.Box(0f, y - (step == 0 ? 1f : 0f), 0f, w, height / 3f + (step == 0 ? 1f : 0f), d, marble);
                        foreach (float side in new[] { -1f, 1f })
                        {
                            for (float along = 4.4f; along < w / 2f; along += 1.6f)
                            {
                                b.Box(side * along, y + height / 3f, -d / 2f + 0.2f, 0.25f, 0.9f, 0.25f, marble, -1, 0f, false);
                                b.Box(side * along, y + height / 3f, d / 2f - 0.2f, 0.25f, 0.9f, 0.25f, marble, -1, 0f, false);
                            }
                            foreach (float end in new[] { -1f, 1f })
                                b.Box(side * (w / 2f + 4.4f) / 2f, y + height / 3f + 0.5f, end * (d / 2f - 0.2f), w / 2f - 4.4f, 0.2f, 0.12f, marble, -1, 0f, false);
                        }
                    }
                    b.Ramp(0f, 0f, -depth / 2f + 4.6f, 7.6f, height, 9.4f, marble);
                    b.Ramp(0f, 0f, depth / 2f - 4.6f, 7.6f, height, 9.4f, marble, 180f);
                    Pavilion(b, height, width * 0.72f, depth * 0.42f, hall, pillars, wood, gold, green, isDouble);
                });
            }
            Terrace(38f, 50f, 36f, 3.6f, 7.5f, 10, true);
            Terrace(72f, 26f, 24f, 2.4f, 5f, 5, false);
            Terrace(100f, 38f, 26f, 2.4f, 5.5f, 8, true);
            // Low houses along the walls
            foreach (float side in new[] { -1f, 1f })
            {
                foreach (float z in new[] { 2f, 66f, 92f })
                    b.Landmark(side * 42f, z, side * 90f, 20f, 9f, () => { b.Box(0f, -0.6f, 0f, 20f, 1f, 9f, marble); Pavilion(b, 0.4f, 18f, 7f, 3.6f, 6, wood, gold, green, false); });
                // Bronze lions in front of the largest hall
                b.OnGround(side * 9f, 16f, 0f, () =>
                {
                    int bronze = b.Paint(0xB08A3A);
                    b.Box(0f, 0f, 0f, 1.8f, 1.3f, 2.4f, marble);
                    b.Taper(0f, 1.3f, 0.2f, 1.2f, 1.7f, 1.4f, 0.8f, 0.8f, bronze);
                    b.Dome(0f, 2.4f, -0.4f, 0.75f, 1.2f, bronze, 8);
                    b.Box(0f, 2.6f, -1.05f, 0.6f, 0.5f, 0.4f, bronze, -1, 0f, false);
                });
            }
        }

        private static void Hall(CityBuilder b, float x, float z, float yaw, float width, float depth, float height, int marble, int gold)
        {
            int pane = b.Paint(0x3A444C), trim = b.Paint(0xEDE6D2);
            b.Landmark(x, z, yaw, width, depth, () =>
            {
                b.Box(0f, -1f, 0f, width, 2f, depth, marble);
                b.Hall(0f, 1f, 1f, width - 4f, height, depth - 6f, b.Stone(0xDDD2B8));
                b.Hall(0f, 1f, 0f, width * 0.36f, height + 2f, depth - 3.4f, b.Stone(0xDDD2B8));
                b.Box(0f, height + 1f, 1f, width - 2.6f, 0.9f, depth - 4.6f, gold);
                b.Box(0f, height + 3f, 0f, width * 0.36f + 1.2f, 1f, depth - 2.2f, gold);
                foreach (float face in new[] { 0f, 180f })
                {
                    b.At(0f, 1f, 0f, face, () =>
                    {
                        float away = face == 0f ? depth / 2f - 4f : depth / 2f - 2f;
                        for (float along = -width / 2f + 4f; along <= width / 2f - 3.9f; along += 3.2f)
                        {
                            bool isMiddle = Math.Abs(along) < width * 0.17f;
                            float front = isMiddle ? depth / 2f - 1.7f : away;
                            b.Slab(along, 1f, -front, 1.6f, height * 0.42f, 0.1f, pane);
                            b.Slab(along, height * 0.56f, -front, 1.6f, height * 0.26f, 0.1f, pane);
                            b.Cylinder(along + 1.6f, 0f, -front - 0.7f, 0.4f, height, trim, 8, isMiddle);
                        }
                        b.Slab(0f, height - 0.7f, -away - 1f, width - 4f, 0.7f, 0.4f, trim);
                    });
                }
                b.Ramp(0f, 0f, -depth / 2f - 1.4f, width * 0.3f, 1f, 3f, marble);
            });
        }

        /// <summary>
        /// The round hall with three blue roofs on three round terraces
        /// </summary>
        private static void RoundTemple(CityBuilder b, float x, float z, int marble, int wood, int green)
        {
            int blue = b.Paint(0x2F4F9A), edge = b.Paint(0x3F6FB8), gold = b.Paint(0xE0B23C), pane = b.Paint(0x5B241E);
            b.Landmark(x, z, 0f, 42f, 42f, () =>
            {
                for (int step = 0; step < 3; step++)
                {
                    float r = 20f - step * 3.2f;
                    b.Round(0f, step == 0 ? -1f : step * 1.3f, 0f, 28, marble, true, r, 0f, r, step == 0 ? 2.3f : 1.3f);
                    for (int i = 0; i < 40; i++)
                    {
                        if (i % 10 != 0)
                            b.Box(CityMath.Sin(i * 9f) * (r - 0.3f), step * 1.3f + 1.3f, CityMath.Cos(i * 9f) * (r - 0.3f), 0.3f, 0.9f, 0.3f, marble, -1, i * 9f, false);
                    }
                }
                foreach (float side in new[] { 0f, 180f })
                    b.At(0f, 0f, 0f, side, () => b.Ramp(0f, 0f, -17.4f, 5f, 3.9f, 8f, marble));
                float y = 3.9f, radius = 9f;
                for (int floor = 0; floor < 3; floor++)
                {
                    float tall = floor == 0 ? 6f : 3f;
                    b.Round(0f, y, 0f, 20, floor == 0 ? wood : green, true, radius * 0.86f, 0f, radius * 0.86f, tall);
                    for (int i = 0; i < 12; i++)
                    {
                        b.Cylinder(CityMath.Sin(i * 30f) * radius, y, CityMath.Cos(i * 30f) * radius, 0.35f, tall, wood, 8);
                        if (floor == 0)
                            b.At(0f, y, 0f, i * 30f + 15f, () => b.Slab(0f, 0.3f, -radius * 0.85f, 2.6f, 4f, 0.12f, pane));
                    }
                    y += tall;
                    b.Round(0f, y - 0.5f, 0f, 24, gold, false, radius * 1.02f, 0f, radius * 1.34f, 0.3f);
                    b.Round(0f, y - 0.2f, 0f, 24, floor == 2 ? edge : blue, false, radius * 1.36f, 0f, radius * 1.05f, 0.9f, radius * 0.72f, floor == 2 ? 3.4f : 2.2f, floor == 2 ? 1f : radius * 0.7f, floor == 2 ? 7f : 2.4f);
                    y += 1.6f;
                    radius *= 0.8f;
                }
                b.Round(0f, y + 5f, 0f, 10, gold, false, 1.1f, 0f, 1.3f, 0.5f, 0.7f, 1f, 1f, 1.8f, 0f, 2.8f);
            });
        }

        private static void Wuting(CityBuilder b, float x, float z, int wood, int gold, int green, int marble)
        {
            b.Landmark(x, z, 0f, 12f, 12f, () =>
            {
                b.Box(0f, -2f, 0f, 12f, 2.6f, 12f, marble);
                foreach (float side in new[] { -4.4f, 4.4f })
                    foreach (float end in new[] { -4.4f, 4.4f })
                        b.Cylinder(side, 0.6f, end, 0.4f, 5f, wood, 8);
                foreach (float roof in new[] { 0f, 2.6f, 5.2f })
                {
                    float w = 13.6f - roof * 1.3f;
                    b.Box(0f, 5f + roof, 0f, w * 0.74f, 0.8f, w * 0.74f, green, -1, 0f, false);
                    b.Taper(0f, 5.6f + roof, 0f, w, w, roof > 5f ? 4f : 1.9f, roof > 5f ? 0.6f : w * 0.62f, roof > 5f ? 0.6f : w * 0.62f, gold);
                }
                b.Round(0f, 14.6f, 0f, 8, b.Paint(0xE0B23C), false, 0.5f, 0f, 0.7f, 0.5f, 0f, 1.8f);
            });
        }

        private static void Dagoba(CityBuilder b, float x, float z, int white)
        {
            b.Landmark(x, z, 0f, 16f, 16f, () =>
            {
                int gold = b.Paint(0xE0B23C);
                b.Box(0f, -1f, 0f, 15f, 4f, 15f, b.Stone(0xB9B4A6));
                b.Box(0f, 3f, 0f, 11f, 1.6f, 11f, white);
                b.Round(0f, 4.6f, 0f, 18, white, true, 4.6f, 0f, 5.6f, 3f, 5.4f, 5f, 3.6f, 7.4f, 1.8f, 8.4f);
                b.Round(0f, 13f, 0f, 14, white, false, 1.7f, 0f, 0.8f, 6f);
                b.Round(0f, 19f, 0f, 12, gold, false, 2f, 0f, 2f, 0.4f, 0.5f, 0.8f, 0.4f, 2.4f, 0f, 3f);
                b.Slab(0f, 6.6f, -5.5f, 2f, 2.6f, 0.2f, b.Paint(0xB8382A));
            });
        }

        private static void Drums(CityBuilder b, float x, float z, int red, int wood, int green)
        {
            b.Landmark(x, z, 0f, 36f, 20f, () =>
            {
                b.Taper(0f, -1f, 0f, 34f, 18f, 14f, 32f, 16f, red);
                b.Box(0f, 13f, 0f, 33f, 0.8f, 17f, b.Stone(0x9A978F));
                foreach (float face in new[] { 0f, 180f })
                {
                    b.At(0f, 0f, 0f, face, () =>
                    {
                        foreach (float door in new[] { -9f, 0f, 9f })
                        {
                            b.Slab(door, 0f, -8.7f, 3.4f, 4f, 0.3f, b.Paint(0x2E211D));
                            b.Disc(door, 4f, -9.05f, 1.7f, b.Paint(0x2E211D), 12);
                        }
                    });
                }
                Pavilion(b, 13.8f, 28f, 12f, 7f, 8, wood, b.RoofTiles(0x6E7374), green, true);
            });
        }

        /// <summary>
        /// The tower of two leaning legs that meet at the top
        /// </summary>
        private static void Television(CityBuilder b, float x, float z)
        {
            int glass = b.Glass(0x5F7078, 0x3F484C);
            b.Landmark(x, z, 0f, 48f, 48f, () =>
            {
                b.Hall(-10.5f, -1f, 10.5f, 17f, 63f, 17f, glass);
                b.Hall(10.5f, -1f, -10.5f, 17f, 63f, 17f, glass);
                b.Hall(-10.5f, -1f, -9f, 19f, 12f, 24f, glass);
                b.Hall(0.5f, -1f, -11f, 6f, 12f, 19f, glass);
                b.Hall(-10.5f, 62f, 0f, 17.4f, 14f, 38.4f, glass);
                b.Hall(1.5f, 62f, -10.5f, 35.4f, 14f, 17.4f, glass);
            });
        }

        /// <summary>
        /// The stadium inside a web of steel. Soldiers can go in.
        /// </summary>
        private static void Nest(CityBuilder b, float x, float z, int grass)
        {
            int steel = b.Paint(0xB9BDBE), dark = b.Paint(0x8F9698);
            b.Stadium(x, z, 0f, 74f, 60f, b.Paint(0xB8382A), b.Paint(0xC9C6BC), grass);
            b.OnGround(x, z, 0f, () =>
            {
                const int SIDES = 28;
                V3 On(float angle, float t) => new V3(CityMath.Sin(angle) * (36f + 4f * CityMath.Sin(t * 180f) - 8f * Math.Max(0f, t - 0.8f) * 5f), t * 19f, CityMath.Cos(angle) * (43f + 4f * CityMath.Sin(t * 180f) - 8f * Math.Max(0f, t - 0.8f) * 5f));
                for (int i = 0; i < SIDES; i++)
                {
                    float a = 360f * i / SIDES;
                    foreach (float lean in new[] { -26f, 19f, 38f })
                    {
                        for (int part = 0; part < 4; part++)
                        {
                            // Leaves the ways in open
                            if (part == 0 && lean > 30f)
                                continue;
                            b.Beam(On(a + lean * part / 4f, 0.2f + part * 0.2f), On(a + lean * (part + 1) / 4f, 0.4f + part * 0.2f), 0.9f, 0.9f, lean > 0f ? steel : dark, false);
                        }
                    }
                    b.Beam(On(a, 1f), On(a + 360f / SIDES, 1f), 1.2f, 1.2f, steel, false);
                    if (i % 2 == 0)
                        b.Beam(On(a, 0f), On(a, 0.22f), 0.8f, 0.8f, dark, false);
                }
            });
        }
    }
}

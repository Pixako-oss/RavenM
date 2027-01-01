using System;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Tokyo around the palace with its moat, from Shibuya in the southwest to Asakusa at the river in the northeast.
    /// </summary>
    public static class Tokyo
    {
        private static readonly float[] SUMIDA =
        {
            380f, 470f, 330f, 384f, 288f, 225f, 215f, 60f, 156f, -90f, 128f, -200f, 118f, -384f, 118f, -470f,
        };

        private const float HALF = 18f, CASTLE_X = 0f, CASTLE_Z = 20f;

        public static CityMap Build()
        {
            var b = new CityBuilder("tokyo", "Tokyo", 1457) { LampKind = 1 };
            b.Grows(CityTree.Pine, CityTree.CloudPine, CityTree.CloudPine, CityTree.Pine);
            b.Grows(CityTree.Round, CityTree.Ginkgo, CityTree.Round);
            b.Meadow = new CityMeadow { Plants = new[] { CityTree.Bush, CityTree.Fern }, Planted = 0.3f };
            int stone = b.Stone(0xA9A79C), dark = b.Stone(0x77766E), trim = b.Paint(0xD9D6CC), paving = b.Paving(0xB2AEA6), grass = b.Grass(0x6F9548, 0x5A8240), asphalt = b.Asphalt, bed = b.Dirt(0x6A6658, 0x565347), gravel = b.Dirt(0xC9C2B0, 0xB6AE9A);
            var river = new CityRiver(SUMIDA, 3);
            // How far a spot is from the middle of the palace, 1 at the outer edge of the moat
            float Castle(float x, float z) => Math.Max(Math.Abs(x - CASTLE_X) / 62f, Math.Abs(z - CASTLE_Z) / 66f);
            float Shrine(float x, float z) => (float)Math.Sqrt((x + 284f) * (x + 284f) + (z + 40f) * (z + 40f));
            b.Landscape((x, z) =>
            {
                float land = 5f + 3f * CityMath.Smooth(-120f, -280f, x) * CityMath.Fractal(x / 80f, z / 80f, 8, 2);
                float castle = Castle(x, z);
                land = CityMath.Lerp(9f, land, CityMath.Smooth(0.71f, 0.75f, castle));
                bool isMoat = castle > 0.7f && castle < 1f;
                if (isMoat)
                    land = Math.Min(land, CityMath.Lerp(-3f, 9f, Math.Max(CityMath.Smooth(0.78f, 0.73f, castle), CityMath.Smooth(0.96f, 1f, castle) * 0.45f)));
                float sea = CityBuilder.Coast(x, 14f, 18f) * (1f - CityBuilder.Coast(z, -254f, -250f));
                return CityMath.Lerp(-6f, land, Math.Min(CityBuilder.Bank(river, x, z, HALF), 1f - sea));
            }, paving);
            b.Cover(bed, (x, z, h) => h < 1f);
            b.Cover(dark, (x, z, h) => Castle(x, z) > 0.72f && Castle(x, z) < 1f && h > 0.2f);
            b.Cover(grass, (x, z, h) => Castle(x, z) < 0.72f || Shrine(x, z) < 42f);
            b.NoHouses = (x, z) => Castle(x, z) < 1.05f || Shrine(x, z) < 44f;

            string[] signs = { "RAMEN", "SUSHI", "MANGA", "ARCADE", "SAKE", "TOKYO", "KARAOKE", "UDON", "HOTEL", "GAMES", "TEA", "MANSION" };
            int[] shops = { b.Shops(0x3A3D42, 0xC23B30), b.Shops(0x6A4A34, 0x2C4870), b.Shops(0xD0CCC0, 0x3E7350), b.Shops(0x4A2C2A, 0xE0DACB) };
            int[] roofs = { b.Concrete(0x8E8D88), b.Paint(0x6F7274) };
            var block = new CityStyle
            {
                Walls = new[] { b.Plaster(0xD9D5CA), b.Windows(0xC9C3B6), b.Windows(0xA9A39A), b.Plaster(0xB9BFC2), b.Brick(0xB08468, 0xC9B7A2) }, Shops = shops, Signs = signs, Roofs = roofs, Trim = trim,
                Accents = new[] { b.Paint(0xC9C6BC), b.Paint(0x8A9296) }, Inside = b.Plaster(0xE4E0D4), Window = CityWindow.Balconies, MinFloors = 4, MaxFloors = 9, MinWidth = 10f, MaxWidth = 15f, MinDepth = 10f, MaxDepth = 14f,
                Sidewalk = 4f, Behind = 0.85f, Coolers = 0.35f, Tanks = 0.25f, Banners = 0.4f, Alleys = 0.25f,
            };
            var glass = new CityStyle
            {
                Walls = new[] { b.Glass(0x5B7B88), b.Glass(0x7FA0AA), b.Glass(0x47565E) }, Shops = null, Roofs = roofs, Trim = b.Paint(0xAEB4B6), Inside = b.Plaster(0xDDDCD6), MinFloors = 8, MaxFloors = 17, Window = CityWindow.Lines, Signs = signs,
            };
            var wood = new CityStyle
            {
                Walls = new[] { b.Planks(0x6B4C35), b.Plaster(0xE8E2D2), b.Planks(0x84644A) }, Shops = new[] { b.Shops(0x5A4130, 0x2C4870), b.Shops(0x4B382C, 0x8C2F2B) }, Signs = signs, Roof = CityRoof.Gable, Roofs = new[] { b.RoofTiles(0x4C555E), b.RoofTiles(0x5B6066) },
                Trim = b.Paint(0x4B382C), Accents = new[] { b.Paint(0x5A4130) }, Inside = b.Planks(0xB09468), MinFloors = 2, MaxFloors = 3, MinWidth = 10f, MaxWidth = 14f,
            };
            block.Others = new[] { glass, wood };
            block.Mix = 0.35f;
            b.Horizon(paving, block, 0.12f);

            CityRoad Way(float width, params float[] spots) => b.Road(width, block, asphalt, paving, spots);
            var ring = Way(13f, -82f, -66f, 82f, -66f, 82f, 106f, -82f, 106f, -82f, -66f);
            // From Shibuya to all sides
            var aoyama = Way(14f, -225f, -150f, -160f, -106f, -82f, -66f);
            var meiji = Way(14f, -225f, -150f, -218f, -40f, -220f, 50f, -226f, 150f, -222f, 300f);
            var roppongi = Way(13f, -225f, -150f, -150f, -196f, -70f, -204f, 0f, -200f);
            Way(13f, -225f, -150f, -330f, -166f);
            Way(13f, -225f, -150f, -244f, -240f, -230f, -300f);
            Way(13f, -330f, 58f, -220f, 50f, -150f, 40f, -82f, 36f);
            Way(13f, -226f, 150f, -140f, 118f, -82f, 106f);
            Way(12f, -330f, 160f, -226f, 150f);
            Way(12f, -160f, -106f, -150f, 40f, -140f, 118f, -146f, 210f, -150f, 300f);
            Way(13f, -14f, -66f, 0f, -200f, -10f, -300f);
            Way(12f, -150f, -196f, -156f, -300f);
            Way(12f, -244f, -240f, -150f, -262f, -6f, -256f);
            // Ginza, the station and Akihabara
            var ginza = Way(15f, 0f, -200f, 66f, -192f, 100f, -75f, 132f, 20f, 130f, 113f, 126f, 300f);
            Way(13f, 82f, -66f, 100f, -75f, 128f, -84f);
            Way(13f, 82f, 24f, 132f, 20f, 168f, 14f);
            Way(13f, 82f, 106f, 130f, 113f, 205f, 100f);
            Way(13f, 130f, 113f, 184f, 170f, 226f, 212f, 246f, 300f);
            Way(12f, -224f, 226f, -146f, 210f, 10f, 206f, 128f, 206f, 184f, 170f);
            Way(12f, 0f, 106f, 10f, 206f, 12f, 300f);
            Way(12f, 226f, 212f, 128f, 262f, 12f, 260f, -150f, 266f);
            // On the other side of the river
            Way(12f, 250f, 88f, 220f, 0f, 184f, -100f, 176f, -240f);
            Way(12f, 250f, 88f, 330f, 76f);
            Way(12f, 220f, 0f, 320f, -30f);
            Way(12f, 184f, -100f, 310f, -130f);

            int deck = b.Concrete(0xB9B6AE);
            b.BridgeOver(river, 144f, -90f, HALF, 13f, 1.4f, deck, b.Paint(0x5E8FA6));
            b.BridgeOver(river, 194f, 7f, HALF, 14f, 1.4f, deck, b.Paint(0x3F6FA0));
            b.BridgeOver(river, 228f, 94f, HALF, 14f, 1.4f, deck, b.Paint(0xC23B30));
            b.Quays(river, HALF, stone);
            b.BoatRamp(river, 270f, 190f, HALF, 1f, stone);
            b.BoatRamp(river, 134f, -164f, HALF, 1f, stone);
            b.Quay(stone, 5f, 15.5f, -384f, 15.5f, -251.5f, 104f, -251.5f);
            // Two bridges over the moat, on the sides of the city
            b.Bridge(76f, 20f, 32f, 20f, 9f, 1.2f, b.Planks(0x7A5638), dark, 1f, false);
            b.Bridge(-20f, -58f, -20f, -14f, 9f, 1.2f, b.Planks(0x7A5638), dark, 1f, false);
            b.Bridge(0f, 98f, 0f, 54f, 9f, 1.2f, b.Planks(0x7A5638), dark, 1f, false);

            int shibuya = b.Point("Shibuya", -225f, -150f, 0, 15f);
            int shrine = b.Point("Meiji Shrine", -262f, -40f, -1, 11f);
            int shinjuku = b.Point("Shinjuku", -220f, 50f, -1, 13f);
            int tower = b.Point("Tokyo Tower", -44f, -148f, -1, 12f);
            int palace = b.Point("Imperial Palace", 8f, -4f, -1, 12f);
            int crossing = b.Point("Ginza", 100f, -75f, -1, 12f, 18f, 105f);
            int akihabara = b.Point("Akihabara", 130f, 113f, -1, 12f);
            int asakusa = b.Point("Asakusa", 214f, 224f, 1, 13f, 18f, 80f);
            b.Link(shibuya, shrine, shibuya, tower, shrine, shinjuku, shinjuku, palace, tower, palace, tower, crossing, crossing, palace, crossing, akihabara, palace, akihabara, akihabara, asakusa, shinjuku, akihabara, shibuya, palace);

            // Shibuya: screens all around the crossing
            b.Screens(-256f, -122f, 40f, 17f, 34f, "SHIBUYA", "GAMES", "COLA", "NEWS");
            b.Screens(-196f, -178f, 220f, 16f, 40f, "MANGA", "TOKYO", "LIVE", "SUSHI");
            b.Screens(-258f, -182f, 130f, 16f, 28f, "KARAOKE", "TEA", "MUSIC", "OPEN");
            b.Screens(-194f, -106f, 315f, 14f, 30f, "FASHION", "RAMEN", "ANIME", "SALE");
            b.Statue(-207f, -141f, 250f, 3f, stone, b.Paint(0x5B4A38));
            // Shinjuku: the towers, and the red gate of the bars
            foreach (float side in new[] { -1f, 1f })
                b.Skyscraper(-287f + side * 11f, 92f, 12f, 16f, 104f, b.Windows(0xB7B4AA), trim, 2);
            b.Skyscraper(-272f, 14f, 18f, 18f, 84f, b.Glass(0x5B7B88), trim, 1);
            b.Skyscraper(-184f, 78f, 16f, 16f, 66f, b.Glass(0x8FA9B0), trim, 1);
            Gate(b, -223f, 76f, 0f);
            Sanctuary(b, -296f, -40f, grass);
            TokyoTower(b, -44f, -174f);
            Keep(b, CASTLE_X - 14f, CASTLE_Z + 20f, dark);
            Station(b, 107f, 48f);
            b.Screens(152f, 88f, 0f, 14f, 30f, "GAMES", "ANIME", "ROBOT", "ARCADE");
            b.Screens(108f, 134f, 180f, 14f, 34f, "ARCADE", "MANGA", "PIXEL", "FIGURES");
            Temple(b, 196f, 252f, grass);
            SkyTree(b, 306f, 142f);
            b.Skyscraper(62f, -100f, 16f, 16f, 60f, b.Glass(0x47565E), trim, 1);
            b.Skyscraper(-100f, -150f, 20f, 20f, 112f, b.Glass(0x7FA0AA), trim, 1);
            b.Ship(66f, -318f, 80f, 62f, 0xD8D4CA, false);

            b.Vehicles(shibuya, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(asakusa, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(shinjuku, CityVehicleType.Apc);
            b.Vehicles(akihabara, CityVehicleType.Apc);
            b.Vehicles(crossing, CityVehicleType.ArmedJeep);
            b.Vehicles(tower, CityVehicleType.Jeep);
            b.VehicleAt(CityVehicleType.Quad, 22f, 12f, 90f);
            b.Turret(CityTurretType.MachineGun, 24f, 2f, 90f);
            b.Turret(CityTurretType.MachineGun, -8f, -2f, 180f);
            b.Turret(CityTurretType.AntiTank, -210f, -128f, 45f);
            b.Turret(CityTurretType.AntiTank, 202f, 204f, 225f);
            b.Metro(84f, -90f, 180f);
            b.Metro(150f, 132f, 220f);
            b.Metro(-204f, 32f, 90f);
            b.Metro(-70f, -84f, 0f);

            b.Avenue(ring, CityTree.Blossom, 13f, 3f, 0.8f);
            b.Avenue(aoyama, CityTree.Round, 14f, 2.4f, 0.8f);
            b.Avenue(ginza, CityTree.Round, 18f, 2.4f, 0.7f);
            b.Avenue(meiji, CityTree.Blossom, 19f, 2.4f, 0.75f);
            b.Avenue(roppongi, CityTree.Blossom, 18f, 2.4f, 0.75f);
            b.Life(grass, CityTree.Blossom, 0.14f, new[] { 0xE4E3DE, 0xE4E3DE, 0x26282B, 0x2F5E86, 0xE0A92E, 0x3F7D4C }, Vending, Vending, b.FoodCart, b.Hydrant);
            b.Scatter(130, CASTLE_X, CASTLE_Z, 56f, 5f, (x, z) => b.Tree(b.Random.Chance(0.4f) ? CityTree.Blossom : CityTree.Pine, x, z, b.Random.Range(0.8f, 1.1f)), (x, z) => Castle(x, z) < 0.68f && b.Height(x, z) > 7f);
            b.Scatter(200, -284f, -40f, 42f, 5f, (x, z) => b.Tree(b.Random.Chance(0.5f) ? CityTree.Round : CityTree.Pine, x, z, b.Random.Range(1f, 1.4f)));

            void Vending(float x, float z, float yaw)
            {
                b.OnGround(x, z, yaw, () =>
                {
                    int color = b.Paint(b.Random.Pick(0xC23B30, 0x2F6FB0, 0xEDEDE8)), light = b.Paint(0xF4F2E8);
                    b.Box(0f, 0f, 0f, 1.1f, 1.9f, 0.8f, color);
                    b.Slab(0f, 0.9f, -0.4f, 0.9f, 0.85f, 0.03f, light);
                    for (int i = 0; i < 6; i++)
                        b.Card(-0.35f + i * 0.14f, 1f + i % 2 * 0.38f, -0.45f, 0.09f, 0.28f, b.Paint(b.Random.Pick(0xC23B30, 0x2F6B9A, 0xE0A92E, 0x3F7D4C)));
                    b.Slab(0f, 0.25f, -0.4f, 0.7f, 0.25f, 0.03f, b.Paint(0x26282B));
                });
                b.MarkProp(x, z, 1.6f, 1.6f, yaw);
            }

            b.Map.Radius = 305f;
            b.Map.Sky = new CitySky { Sun = 0xFFE9D2, SunPitch = 36f, SunYaw = 250f, Sky = 0x98A8C8, Fog = 0xCFCBD6, FogDensity = 0.0014f };
            b.Map.Eye = new V3(56f, 46f, 96f);
            b.Map.Target = new V3(-34f, 26f, -60f);
            return b.Finish();
        }

        private static void Gate(CityBuilder b, float x, float z, float yaw)
        {
            b.OnGround(x, z, yaw, () =>
            {
                int red = b.Paint(0xC8352B), white = b.Paint(0xF6F4EC);
                foreach (float side in new[] { -1f, 1f })
                    b.Box(side * 9.4f, -0.5f, 0f, 1f, 9.5f, 1f, red);
                b.Box(0f, 6f, 0f, 19.6f, 3.6f, 1f, red);
                foreach (float face in new[] { 0f, 180f })
                    b.Sign("KABUKI", 0f, 6.5f, face == 0f ? -0.6f : 0.6f, face, 2.6f, white, 0.2f);
                for (float along = -9f; along <= 9f; along += 1.2f)
                    b.Box(along, 9.6f, 0f, 0.4f, 0.4f, 0.4f, b.Paint(0xF2C230), -1, 0f, false);
            });
        }

        private static void Sanctuary(CityBuilder b, float x, float z, int grass)
        {
            int wood = b.Planks(0x6B4C35), copper = b.Paint(0x6F9A86), white = b.Plaster(0xEAE4D4), stone = b.Stone(0xB6B0A2);
            b.Torii(-240f, -40f, 90f, 11f);
            b.Landmark(x, z, 270f, 28f, 20f, () =>
            {
                b.Box(0f, -1.5f, 1f, 26f, 2.1f, 16f, stone);
                b.Ramp(0f, 0f, -7.8f, 7f, 0.6f, 2f, stone);
                b.Hall(0f, 0.6f, 4f, 20f, 5f, 8f, white);
                for (int i = 0; i < 6; i++)
                    b.Cylinder(-10f + i * 4f, 0.6f, -4.6f, 0.35f, 5f, wood, 8);
                foreach (float side in new[] { -1f, 1f })
                    b.Slab(side * 4f, 0.6f, 0f, 3f, 3.4f, 0.12f, wood);
                b.Slab(0f, 0.6f, 0f, 3f, 3.8f, 0.14f, wood);
                b.TempleRoof(5.6f, 27f, 18f, 6.4f, copper, wood);
            }, grass);
        }

        private static void TokyoTower(CityBuilder b, float x, float z)
        {
            int red = b.Paint(0xE0502B), white = b.Paint(0xF0EDE6), pane = b.Paint(0x4C626C);
            b.Landmark(x, z, 0f, 32f, 32f, () =>
            {
                b.LatticeTower(new[] { red, red, white, red, white, red }, 4, 0f, 14.5f, 2.4f, 18f, 9.4f, 1.9f, 42f, 5.2f, 1.4f, 60f, 3.2f, 1f, 76f, 2f, 0.8f, 92f, 1f, 0.6f, 104f, 0.6f, 0.5f);
                b.Box(0f, 41f, 0f, 14f, 5.4f, 14f, white);
                b.Box(0f, 42.4f, 0f, 14.2f, 2.4f, 14.2f, pane, -1, 0f, false);
                b.Box(0f, 76f, 0f, 6f, 3f, 6f, white, -1, 0f, false);
                b.Box(0f, 77f, 0f, 6.1f, 1.2f, 6.1f, pane, -1, 0f, false);
                b.Round(0f, 104f, 0f, 6, red, false, 0.7f, 0f, 0.4f, 16f, 0f, 22f);
                // The low house between its legs
                b.Hall(0f, -1f, 0f, 17f, 7f, 15f, b.Windows(0xD9D6CC), b.Paint(0x8E8D88));
                foreach (float side in new[] { -1f, 1f })
                {
                    foreach (float end in new[] { -1f, 1f })
                        b.Box(side * 14.5f, -1f, end * 14.5f, 4.4f, 2.2f, 4.4f, b.Concrete());
                }
            });
        }

        /// <summary>
        /// The white castle on its stone base
        /// </summary>
        private static void Keep(CityBuilder b, float x, float z, int stone)
        {
            int white = b.Plaster(0xF0EDE4), tiles = b.RoofTiles(0x59696A), wood = b.Paint(0x4B382C), gold = b.Paint(0xD9A93A);
            b.Landmark(x, z, 180f, 34f, 30f, () =>
            {
                b.Taper(0f, -1.5f, 0f, 32f, 28f, 8f, 25f, 21f, stone);
                float y = 6.5f, w = 23f, d = 19f;
                for (int i = 0; i < 4; i++)
                {
                    b.Box(0f, y, 0f, w, 5.2f, d, white);
                    foreach (float face in new[] { 0f, 90f, 180f, 270f })
                    {
                        bool isSide = face == 90f || face == 270f;
                        float width = isSide ? d : w, depth = isSide ? w : d, low = y;
                        b.At(0f, 0f, 0f, face, () =>
                        {
                            for (float along = -width / 2f + 1.6f; along < width / 2f - 1f; along += 2.4f)
                                b.Slab(along, low + 1.8f, -depth / 2f, 1.1f, 1.7f, 0.08f, wood);
                            b.Slab(0f, low + 0.4f, -depth / 2f, width, 0.3f, 0.12f, wood, false);
                        });
                    }
                    float up = y + 4.9f, nw = w * 0.76f, nd = d * 0.76f;
                    if (i < 3)
                    {
                        b.Taper(0f, up, 0f, w * 1.24f, d * 1.28f, 2.2f, nw, nd, tiles);
                        b.Gable(0f, up + 0.6f, -d * 0.5f, 5f, w * 0.4f, 2.8f, tiles, white, 90f, false);
                        b.Gable(0f, up + 0.6f, d * 0.5f, 5f, w * 0.4f, 2.8f, tiles, white, 90f, false);
                    }
                    else
                    {
                        b.TempleRoof(up, w * 1.4f, d * 1.5f, 5f, tiles, wood);
                        foreach (float side in new[] { -1f, 1f })
                            b.Taper(side * w * 0.34f, up + 4.8f, 0f, 0.8f, 0.6f, 1.8f, 0.2f, 0.3f, gold, -1, 0f, false);
                    }
                    y += 6.6f;
                    w = nw;
                    d = nd;
                }
            });
        }

        /// <summary>
        /// The long station of red bricks with a dome at each end
        /// </summary>
        private static void Station(CityBuilder b, float x, float z)
        {
            int brick = b.Brick(0xA3523C, 0xC9B7A2), white = b.Paint(0xE8E1D2), slate = b.Paint(0x4A535A), pane = b.Paint(0x35414A);
            b.Landmark(x, z, 90f, 62f, 17f, () =>
            {
                b.Hall(0f, -1f, 1f, 60f, 12f, 12f, brick);
                b.Taper(0f, 11f, 1f, 60.6f, 12.6f, 3.4f, 57f, 8f, slate);
                foreach (float part in new[] { -22f, 0f, 22f })
                {
                    b.Hall(part, -1f, 0.4f, part == 0f ? 10f : 13f, 14f, 14f, brick);
                    b.Box(part, 13f, 0.4f, part == 0f ? 10.6f : 13.6f, 0.7f, 14.6f, white);
                    if (part == 0f)
                        b.Gable(part, 13.7f, 0.4f, 14f, 10f, 4f, slate, brick, 90f);
                    else
                    {
                        b.Round(part, 13.7f, 0.4f, 8, white, false, 6f, 0f, 6f, 2.4f);
                        b.Round(part, 16.1f, 0.4f, 8, slate, false, 6.6f, 0f, 5.6f, 3.4f, 2.6f, 6.4f, 0.9f, 7f, 0.9f, 9f, 0f, 10f);
                    }
                }
                foreach (float face in new[] { 0f, 180f })
                {
                    b.At(0f, 0f, 1f, face, () =>
                    {
                        for (float along = -29f; along <= 29f; along += 2.4f)
                        {
                            float away = face == 0f ? -7.6f : -6.4f;
                            foreach (float row in new[] { 1f, 5f, 8.6f })
                            {
                                b.Slab(along, row, away, 1.2f, 2.2f, 0.06f, pane, false, false);
                                b.Slab(along, row - 0.3f, away, 1.6f, 0.25f, 0.16f, white, false, false);
                            }
                        }
                        foreach (float row in new[] { 0f, 4f, 7.8f, 10.8f })
                            b.Slab(0f, row, face == 0f ? -6f : -6f, 60f, 0.4f, 0.25f, white, false);
                    });
                }
            });
        }

        private static void Temple(CityBuilder b, float x, float z, int grass)
        {
            int red = b.Paint(0xB8382A), tiles = b.RoofTiles(0x5E666B), white = b.Plaster(0xEFE8D8), dark = b.Paint(0x2E2A2A), gold = b.Paint(0xD9A93A), stone = b.Stone(0xB6B0A2);
            b.Landmark(x, z, 154f, 30f, 24f, () =>
            {
                b.Box(0f, -1.5f, 1f, 28f, 3f, 19f, stone);
                b.Ramp(0f, 0f, -10.4f, 9f, 1.5f, 4f, stone);
                b.Hall(0f, 1.5f, 3f, 22f, 6f, 12f, red);
                for (float along = -9.4f; along <= 9.5f; along += 3.1f)
                {
                    b.Cylinder(along, 1.5f, -6f, 0.4f, 6f, red, 8);
                    b.Slab(along, 2f, -3f, 1.9f, 4.4f, 0.1f, white);
                }
                b.Round(0f, 3.8f, -5.6f, 12, b.Paint(0xD0392B), false, 0.7f, 0f, 1.1f, 0.4f, 1.1f, 2f, 0.7f, 2.4f);
                b.TempleRoof(7.5f, 31f, 23f, 8f, tiles, dark);
            });
            // The gate with the large lantern, on the way from the crossing
            b.Landmark(204f, 234f, 154f, 15f, 6f, () =>
            {
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Box(side * 5.2f, -1f, 0f, 3.4f, 7f, 4f, red);
                    b.Slab(side * 5.2f, 0.6f, -2f, 2.4f, 4f, 0.1f, dark);
                    b.Box(side * 5.2f, 5f, 0f, 3.8f, 0.4f, 4.4f, gold, -1, 0f, false);
                }
                b.Box(0f, 5.4f, 0f, 14f, 1f, 4f, red);
                b.Round(0f, 2.6f, 0f, 14, b.Paint(0xD0392B), false, 0.8f, 0f, 1.3f, 0.4f, 1.3f, 2.4f, 0.8f, 2.8f);
                b.Round(0f, 2.5f, 0f, 14, dark, false, 0.85f, 0f, 0.95f, 0.3f);
                b.TempleRoof(6.4f, 17f, 8f, 4.4f, tiles, dark);
            });
            b.KeepClear(207f, 240f, 7f, 30f, 154f);
            b.Pagoda(162f, 236f, 0f, 8f, 5, red, tiles, white);
        }

        private static void SkyTree(CityBuilder b, float x, float z)
        {
            int steel = b.Paint(0xD5DDE2), deck = b.Paint(0x9FB0BA), pane = b.Paint(0x5B7B88);
            b.Landmark(x, z, 0f, 26f, 26f, () =>
            {
                b.Round(0f, 0f, 0f, 14, steel, true, 5f, 0f, 4.4f, 60f, 3.8f, 110f, 3f, 150f);
                for (int i = 0; i < 10; i++)
                {
                    for (int level = 0; level < 6; level++)
                    {
                        float a = i * 36f + level * 18f, r0 = CityMath.Lerp(11f, 5f, level / 6f), r1 = CityMath.Lerp(11f, 5f, (level + 1) / 6f), y0 = level * 19f, y1 = y0 + 19f;
                        foreach (float side in new[] { -18f, 18f })
                            b.Beam(new V3(CityMath.Sin(a) * r0, y0, CityMath.Cos(a) * r0), new V3(CityMath.Sin(a + side) * r1, y1, CityMath.Cos(a + side) * r1), 0.7f, 0.7f, steel, false);
                    }
                }
                b.Round(0f, 112f, 0f, 16, deck, false, 5f, 0f, 9f, 6f, 9f, 9f, 7f, 11f);
                b.Round(0f, 118.4f, 0f, 16, pane, false, 9.1f, 0f, 9.1f, 2f);
                b.Round(0f, 140f, 0f, 16, deck, false, 3f, 0f, 6.6f, 4f, 6.6f, 6.5f, 3f, 8.5f);
                b.Round(0f, 148f, 0f, 8, steel, false, 1.6f, 0f, 1.2f, 20f, 0.7f, 20f, 0.5f, 38f, 0f, 40f);
            });
        }
    }
}

using System;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Mexico City from the castle in the southwest along the Reforma to the old center around the great square.
    /// </summary>
    public static class MexicoCity
    {
        private const float CASTLE_X = -264f, CASTLE_Z = -164f;

        public static CityMap Build()
        {
            var b = new CityBuilder("mexico_city", "Mexico City", 1325);
            int stone = b.Stone(0xBFAE94), dark = b.Stone(0x8A7264), pale = b.Paint(0xEADFC8), paving = b.Paving(0xBDB09C), square = b.Paving(0xA8A095), grass = b.Grass(0x6F954A, 0x5A7F3E), asphalt = b.Asphalt, gold = b.Paint(0xE0B23C), white = b.Paint(0xF1EBDD), gravel = b.Dirt(0xC4AE88, 0xB09A74);
            float Round(float x, float z, float cx, float cz) => (float)Math.Sqrt((x - cx) * (x - cx) + (z - cz) * (z - cz));
            bool InForest(float x, float z) => Round(x, z, CASTLE_X, CASTLE_Z) < 84f && z < -108f && x < -196f;
            bool InAlameda(float x, float z) => x > -44f && x < 56f && z > 10f && z < 84f;
            float Lake(float x, float z) => (float)Math.Sqrt((x + 226f) * (x + 226f) / 2f + (z + 236f) * (z + 236f));
            b.Landscape((x, z) =>
            {
                float land = 5f + 21f * (1f - CityMath.Smooth(17f, 58f, Round(x, z, CASTLE_X, CASTLE_Z)));
                return CityMath.Lerp(-2.5f, land, CityMath.Smooth(15f, 21f, Lake(x, z)));
            }, paving);
            b.Cover(grass, (x, z, h) => InForest(x, z) || InAlameda(x, z) || Lake(x, z) < 30f);
            b.NoHouses = (x, z) => InForest(x, z) || InAlameda(x, z) || Lake(x, z) < 34f || x > 110f && x < 194f && z > -48f && z < 78f || x > -44f && x < 48f && z > -44f && z < 10f;

            string[] signs = { "TACOS", "TORTAS", "CHURROS", "HOTEL", "FARMACIA", "MEZCAL", "PANADERIA", "CAFE", "LIBROS", "MOLE", "FONDA", "CINE" };
            int[] shops = { b.Shops(0xB5583A, 0x2F6B8C), b.Shops(0x3F6B5C, 0xE0A92E), b.Shops(0x7A3A5C, 0xE4DDCB), b.Shops(0x5A6A8C, 0xC23B30) };
            int[] roofs = { b.Plaster(0xB5715A), b.Concrete(0xB9AE9C) };
            var colonial = new CityStyle
            {
                Walls = new[] { b.Plaster(0xE0884E), b.Plaster(0xD9604A), b.Plaster(0xE9B84E), b.Plaster(0x5F9AA6), b.Plaster(0xC95F8A), b.Stone(0xA88070), b.Plaster(0xEFE0C0) }, Shops = shops, Signs = signs, Roofs = roofs, Trim = pale,
                Accents = new[] { b.Paint(0x3F6B5C), b.Paint(0x5B3A2E), b.Paint(0x2F5E86) }, Inside = b.Plaster(0xEFE0C0), Window = CityWindow.French, MinFloors = 2, MaxFloors = 4, MinWidth = 12f, MaxWidth = 18f, Sidewalk = 4f, Behind = 0.85f, Tanks = 0.35f, Tables = 0.4f, Banners = 0.12f,
            };
            var modern = new CityStyle
            {
                Walls = new[] { b.Glass(0x6F949C), b.Windows(0xD6C4A0), b.Glass(0x8FAAA6), b.Windows(0xB58A6C) }, Shops = null, Signs = signs, Roofs = roofs, Trim = b.Paint(0xC9C2B2), Inside = b.Plaster(0xE3DCCB), Window = CityWindow.Lines, MinFloors = 7, MaxFloors = 16, Open = 0.75f, MinWidth = 15f, MaxWidth = 20f,
            };
            colonial.Others = new[] { modern };
            colonial.Mix = 0.12f;
            var reformaStyle = new CityStyle
            {
                Walls = modern.Walls, Signs = signs, Roofs = roofs, Trim = modern.Trim, Inside = modern.Inside, Window = CityWindow.Lines, MinFloors = 8, MaxFloors = 18, Open = 0.75f, MinWidth = 15f, MaxWidth = 21f, Sidewalk = 7f, Others = new[] { colonial }, Mix = 0.35f, Behind = 0.6f,
            };
            var far = new CityStyle { Walls = new[] { b.Windows(0xCDBFA8), b.Windows(0xB9A08C), b.Windows(0xD9CDB8), b.Windows(0xA9A49C) }, Signs = signs, Roofs = roofs, Trim = pale, Inside = colonial.Inside };
            b.Horizon(paving, far, 0.04f);

            CityRoad Way(float width, params float[] spots) => b.Road(width, colonial, asphalt, paving, spots);
            var reforma = b.Road(22f, reformaStyle, asphalt, paving, -214f, -104f, -130f, -44f, -50f, 14f, 30f, 88f, 62f, 154f, 104f, 300f);
            Way(13f, -50f, 14f, 60f, 2f, 104f, 0f);
            Way(13f, 60f, 2f, 62f, 80f, 62f, 154f);
            Way(13f, 60f, 2f, 56f, -90f, 50f, -190f, 48f, -300f);
            Way(13f, 104f, 60f, 104f, -56f);
            Way(13f, 62f, 74f, 104f, 60f, 200f, 60f, 310f, 66f);
            Way(13f, 200f, 60f, 200f, -56f);
            Way(13f, 56f, -58f, 104f, -56f, 200f, -56f, 310f, -50f);
            Way(12f, 104f, 60f, 112f, 150f, 118f, 226f);
            Way(12f, 200f, 60f, 206f, 146f, 214f, 226f, 220f, 300f);
            Way(13f, 62f, 154f, 112f, 150f, 206f, 146f, 310f, 142f);
            Way(13f, 84f, 226f, 118f, 226f, 214f, 226f, 300f, 222f);
            Way(12f, 104f, -56f, 112f, -150f, 116f, -230f, 118f, -300f);
            Way(12f, 200f, -56f, 206f, -146f, 212f, -230f);
            Way(13f, 52f, -150f, 112f, -150f, 206f, -146f, 300f, -140f);
            Way(12f, 48f, -240f, 116f, -230f, 212f, -230f, 280f, -220f);
            // West of the center
            Way(13f, -50f, 14f, -64f, 90f, -70f, 160f, -76f, 300f);
            Way(13f, -64f, 90f, 30f, 88f);
            Way(12f, -130f, -44f, -146f, 40f, -160f, 120f, -166f, 300f);
            Way(12f, -64f, 90f, -154f, 86f, -300f, 92f);
            Way(12f, -70f, 160f, -160f, 160f, -270f, 166f);
            Way(12f, 62f, 154f, -70f, 160f);
            Way(12f, -72f, 230f, -162f, 230f, -230f, 226f);
            Way(12f, -72f, 230f, 84f, 226f);
            Way(12f, -214f, -104f, -220f, -10f, -230f, 90f);
            Way(12f, -220f, -10f, -138f, 0f);
            Way(12f, -220f, -10f, -320f, -16f);
            // Roma and Condesa
            Way(13f, -130f, -44f, -120f, -140f, -110f, -230f, -106f, -300f);
            Way(13f, -50f, 14f, -44f, -80f, -34f, -160f, -28f, -236f, -24f, -300f);
            Way(12f, 56f, -90f, -44f, -80f, -126f, -84f);
            Way(12f, 50f, -160f, -34f, -160f, -118f, -160f, -172f, -168f);
            Way(12f, 48f, -240f, -28f, -236f, -110f, -230f, -160f, -238f);
            b.Road(9f, null, gravel, grass, -214f, -104f, -218f, -140f, -240f, -158f);

            b.Plaza(152f, 2f, 82f, 104f, 0f, square);
            b.Plaza(CASTLE_X, CASTLE_Z, 30f, 26f, 0f, stone);
            foreach (var spot in new[] { new V3(-130f, 0f, -44f), new V3(-50f, 0f, 14f) })
                b.ReserveCircle(spot.X, spot.Z, 14f);

            int castle = b.Point("Chapultepec", -206f, -128f, 0, 13f, 18f, 80f);
            int angel = b.Point("Angel", -122f, -24f, -1, 9f);
            int revolution = b.Point("Revolution Monument", -104f, 112f, -1, 12f);
            int arts = b.Point("Bellas Artes", 42f, 26f, -1, 9f);
            int zocalo = b.Point("Zocalo", 152f, 0f, -1, 15f);
            int roma = b.Point("Roma", -36f, -160f, -1, 12f);
            int merced = b.Point("La Merced", 160f, -168f, -1, 12f);
            int garibaldi = b.Point("Garibaldi", 86f, 178f, -1, 12f);
            int tlatelolco = b.Point("Tlatelolco", 244f, 192f, 1, 14f, 18f, 80f);
            b.Link(castle, angel, castle, roma, angel, revolution, angel, arts, roma, merced, roma, arts, arts, zocalo, arts, garibaldi, revolution, garibaldi, zocalo, merced, zocalo, tlatelolco, garibaldi, tlatelolco, merced, tlatelolco, angel, roma);

            Castle(b, CASTLE_X, CASTLE_Z, stone, white);
            Angel(b, -130f, -44f, stone, gold);
            Palace(b, 4f, -26f, white, gold);
            Cathedral(b, 152f, 88f, stone);
            GovernmentPalace(b, 222f, 0f);
            Monument(b, -104f, 128f, stone);
            b.Fountain(24f, 46f, 4f, stone);
            // The tower of the insurance company next to the park
            b.Landmark(80f, -22f, 0f, 20f, 20f, () =>
            {
                int glass = b.Glass(0x5F8A96), trim = b.Paint(0xBFC6C6);
                b.Box(0f, -1f, 0f, 19f, 42f, 19f, glass, trim);
                b.Box(0f, 41f, 0f, 13f, 50f, 13f, glass, trim);
                b.Box(0f, 91f, 0f, 9f, 9f, 9f, glass, trim);
                b.Sign("LATINO", 0f, 85f, -6.8f, 0f, 2.2f, white, 0.2f);
                b.LatticeTower(new[] { trim }, 3, 100f, 2.4f, 0.4f, 112f, 1f, 0.3f, 126f, 0.2f, 0.2f);
            });
            Temple(b, 258f, 104f, 34f, 13f, dark, b.Paint(0xA8392B));
            Temple(b, 262f, 262f, 74f, 30f, stone, stone);
            b.Church(-196f, 124f, 180f, 20f, 11f, b.Plaster(0xE9B84E), pale, b.Paint(0xD9604A), gold);
            b.Market(166f, -188f, 0f, 3, 5, 0xE0884E, 0xC95F8A, 0xE0A92E, 0x2F8FB0, 0x3F9A5C);
            b.Market(86f, 196f, 0f, 1, 4, 0xC95F8A, 0xE0A92E, 0x3F9A5C);
            b.Skyscraper(-168f, -36f, 20f, 20f, 112f, b.Glass(0x8FAAA6), b.Paint(0xC9C2B2), 1);
            b.Skyscraper(-176f, -112f, 20f, 18f, 126f, b.Glass(0x4F6F7A), b.Paint(0xC9C2B2), 2, 18f);
            // The volcano far away, with snow on its top
            b.At(760f, 0f, -620f, 0f, () =>
            {
                b.Round(0f, -10f, 0f, 18, b.Paint(0x6F7A74), false, 420f, 0f, 300f, 60f, 170f, 150f, 90f, 230f);
                b.Round(0f, 220f, 0f, 18, b.Paint(0xE9EDEE), false, 92f, 0f, 40f, 62f, 26f, 58f);
            });

            b.Vehicles(castle, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(tlatelolco, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(angel, CityVehicleType.Apc);
            b.Vehicles(zocalo, CityVehicleType.Tank);
            b.Vehicles(garibaldi, CityVehicleType.Apc);
            b.Vehicles(roma, CityVehicleType.ArmedJeep);
            b.Vehicles(revolution, CityVehicleType.Jeep);
            b.Vehicles(merced, CityVehicleType.Jeep);
            b.Turret(CityTurretType.MachineGun, -252f, -152f, 50f);
            b.Turret(CityTurretType.AntiTank, -196f, -110f, 50f);
            b.Turret(CityTurretType.MachineGun, 140f, 16f, 270f);
            b.Turret(CityTurretType.MachineGun, 164f, -16f, 120f);
            b.Turret(CityTurretType.AntiTank, 230f, 178f, 225f);
            b.Metro(72f, 50f, 0f, "METRO");
            b.Metro(-62f, -14f, 90f, "METRO");
            b.Metro(120f, -70f, 0f, "METRO");

            b.Avenue(reforma, CityTree.Round, 11f, 3f, 1f);
            b.Life(grass, CityTree.Round, 0.18f, new[] { 0xD9608A, 0xF1EBDD, 0xF1EBDD, 0x2F6B8C, 0x26282B, 0xC23B30 }, b.FoodCart, b.FoodCart, b.Kiosk, Cactus);
            b.Scatter(170, CASTLE_X + 20f, CASTLE_Z, 90f, 6f, (x, z) => b.Tree(CityTree.Round, x, z, 1.25f), (x, z) => InForest(x, z) || Lake(x, z) < 32f);
            b.Scatter(60, 5f, 44f, 46f, 6f, (x, z) => b.Tree(CityTree.Blossom, x, z, 0.9f, 0xA88ACB), InAlameda);

            void Cactus(float x, float z, float yaw)
            {
                b.OnGround(x, z, yaw, () =>
                {
                    int green = b.Paint(0x4F7A4A);
                    b.Box(0f, 0f, 0f, 2.4f, 0.6f, 1f, b.Paint(0xB5583A));
                    b.Round(-0.5f, 0.5f, 0f, 7, green, false, 0.22f, 0f, 0.26f, 1.4f, 0.18f, 2f, 0f, 2.2f);
                    b.Round(0.5f, 0.5f, 0f, 7, green, false, 0.18f, 0f, 0.2f, 0.9f, 0f, 1.3f);
                    b.Beam(new V3(-0.5f, 1.4f, 0f), new V3(-0.95f, 1.5f, 0f), 0.2f, 0.2f, green, false);
                    b.Beam(new V3(-0.95f, 1.4f, 0f), new V3(-0.95f, 2.1f, 0f), 0.2f, 0.2f, green, false);
                });
                b.MarkProp(x, z, 2.6f, 1.2f, yaw);
            }

            b.Map.Radius = 310f;
            b.Map.Sky = new CitySky { Sun = 0xFFEAC8, SunPitch = 52f, SunYaw = 225f, Sky = 0x93AFCB, Fog = 0xD3CFC6, FogDensity = 0.0013f };
            b.Map.Eye = new V3(118f, 26f, -40f);
            b.Map.Target = new V3(158f, 12f, 60f);
            return b.Finish();
        }

        private static void Castle(CityBuilder b, float x, float z, int stone, int white)
        {
            int pane = b.Paint(0x3A444C), wall = b.Stone(0xD3C6AC);
            b.Landmark(x - 2f, z - 2f, 45f, 26f, 18f, () =>
            {
                b.Box(0f, -2f, 0f, 25f, 10f, 16f, wall);
                b.Box(0f, 8f, 3f, 14f, 6f, 9f, wall);
                b.Round(0f, 14f, 3f, 12, white, true, 3f, 0f, 3f, 7f, 3.4f, 7f, 3.4f, 8f);
                b.Slab(0f, 0f, -8f, 3f, 4.4f, 0.1f, pane);
                for (int side = 0; side < 4; side++)
                {
                    float length = side % 2 == 0 ? 25f : 16f, away = side % 2 == 0 ? 8f : 12.5f;
                    b.At(0f, 0f, 0f, side * 90f, () =>
                    {
                        for (float along = -length / 2f + 2f; along < length / 2f - 1f; along += 3f)
                        {
                            if (Math.Abs(along) > 2.4f)
                                b.Slab(along, 2f, -away, 1.4f, 4f, 0.1f, pane);
                            b.Slab(along + 1.5f, 8f, -away, 1.4f, 1.2f, 0.4f, wall);
                        }
                    });
                }
                b.Cylinder(0f, 22f, 3f, 0.1f, 8f, white, 5, false);
                b.Slab(1.5f, 28f, 3f, 2.8f, 1.8f, 0.05f, b.Paint(0x2F7A4A));
            });
        }

        private static void Angel(CityBuilder b, float x, float z, int stone, int gold)
        {
            b.Landmark(x, z, 0f, 15f, 15f, () =>
            {
                b.Round(0f, -0.5f, 0f, 20, stone, true, 7f, 0f, 7f, 0.9f, 5.6f, 0.9f, 5.6f, 1.4f, 4f, 1.4f, 4f, 2f);
                b.Box(0f, 1.4f, 0f, 4.6f, 5f, 4.6f, stone);
                b.Round(0f, 6.4f, 0f, 14, stone, true, 1.5f, 0f, 1.25f, 24f, 2.1f, 25.4f, 2.1f, 26.6f, 1f, 26.6f, 1f, 28f);
                b.Taper(0f, 34.4f, 0f, 1.3f, 1.1f, 3f, 0.7f, 0.6f, gold, -1, 0f, false);
                b.Dome(0f, 37.4f, 0f, 0.5f, 0.9f, gold, 8, false);
                b.Beam(new V3(0.4f, 37f, 0f), new V3(1.2f, 39f, -0.3f), 0.3f, 0.3f, gold, false);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Panel(new V3(side * 0.2f, 35.4f, 0.3f), new V3(side * 0.4f, 37.4f, 0.4f), new V3(side * 3f, 39.4f, 0.8f), new V3(side * 2f, 36f, 0.6f), gold);
                    b.Panel(new V3(side * 2f, 36f, 0.6f), new V3(side * 3f, 39.4f, 0.8f), new V3(side * 0.4f, 37.4f, 0.4f), new V3(side * 0.2f, 35.4f, 0.3f), gold);
                    foreach (float end in new[] { -1f, 1f })
                        b.Box(side * 3.4f, 1.4f, end * 3.4f, 1f, 2.4f, 1f, b.Paint(0x4E5A50));
                }
            });
        }

        /// <summary>
        /// The white palace of the arts with its domes in orange and yellow
        /// </summary>
        private static void Palace(CityBuilder b, float x, float z, int white, int gold)
        {
            int marble = b.Stone(0xEFE9DC), pane = b.Paint(0x4A5A60), orange = b.Paint(0xD98A2E), yellow = b.Paint(0xE9C24A);
            b.Landmark(x, z, 180f, 42f, 28f, () =>
            {
                b.Box(0f, -1f, 0f, 40f, 11f, 24f, marble, white);
                b.Box(0f, -1f, -10f, 16f, 14f, 8f, marble, white);
                b.Arch(0f, 6f, -14.2f, 5f, 5.4f, 1f, 0.8f, white, 0f, 12, false);
                b.Disc(0f, 6f, -14.1f, 4.6f, pane, 18);
                b.Slab(0f, 0f, -14f, 9f, 6f, 0.1f, pane);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Columns(side * 13.4f, 0f, -13f, 8f, 4, 0.55f, 9.4f, white);
                    b.Box(side * 13.4f, 9.4f, -12.4f, 10f, 1f, 2.6f, white);
                    b.Dome(side * 13f, 10f, -5f, 4f, 3.8f, orange, 14);
                }
                b.Round(0f, 10f, 1f, 16, marble, true, 7.6f, 0f, 7.6f, 5f);
                for (int i = 0; i < 16; i++)
                    b.At(0f, 11f, 1f, i * 22.5f, () => b.Slab(0f, 0f, -7.5f, 1.4f, 3f, 0.1f, pane));
                b.Round(0f, 15f, 1f, 16, orange, false, 8f, 0f, 7.2f, 2.6f);
                b.Round(0f, 17.6f, 1f, 16, yellow, false, 7.2f, 0f, 5.4f, 2.6f);
                b.Round(0f, 20.2f, 1f, 16, orange, false, 5.4f, 0f, 2.4f, 1.8f);
                b.Round(0f, 22f, 1f, 10, white, false, 1.6f, 0f, 1.6f, 2f, 0f, 3.4f);
                b.Taper(0f, 25f, 1f, 1f, 0.6f, 2.4f, 1.6f, 0.3f, b.Paint(0x4E5A50), -1, 0f, false);
                for (int side = 1; side < 4; side++)
                {
                    float length = side == 2 ? 38f : 22f, away = side == 2 ? 12f : 20f;
                    b.At(0f, 0f, 0f, side * 90f, () =>
                    {
                        for (float along = -length / 2f + 1.5f; along < length / 2f - 1f; along += 3.4f)
                        {
                            b.Slab(along, 1.4f, -away, 1.6f, 5.4f, 0.1f, pane);
                            b.Slab(along + 1.7f, 0f, -away, 0.6f, 9.6f, 0.3f, white, true, false);
                        }
                    });
                }
            });
        }

        private static void Cathedral(CityBuilder b, float x, float z, int stone)
        {
            int trim = b.Paint(0xE0D3B8), dark = b.Paint(0x4A3526), red = b.Stone(0x9C6A58), pane = b.Paint(0x35302C);
            b.Landmark(x, z, 0f, 48f, 38f, () =>
            {
                b.Box(-4f, -1f, 3f, 30f, 14f, 30f, stone);
                b.Round(-4f, 13f, 6f, 8, stone, true, 5.4f, 0f, 5.4f, 5f);
                b.Dome(-4f, 18f, 6f, 5.6f, 5.4f, b.Paint(0xC9A23C), 12);
                b.Round(-4f, 23f, 6f, 8, trim, false, 1.2f, 0f, 1.2f, 3f, 0f, 5f);
                foreach (float side in new[] { -1f, 1f })
                {
                    float at = -4f + side * 14f;
                    b.Box(at, -1f, -12f, 9f, 18f, 9f, stone);
                    b.Box(at, 17f, -12f, 7.6f, 7f, 7.6f, stone);
                    b.Box(at, 24f, -12f, 6f, 4f, 6f, stone);
                    b.Round(at, 28f, -12f, 10, trim, false, 2.6f, 0f, 3f, 1.4f, 2.4f, 3f, 0.5f, 4.4f);
                    b.Cross(at, 32f, -12f, 1.8f, dark);
                    for (int face = 0; face < 4; face++)
                        b.At(at, 0f, -12f, face * 90f, () => { b.Slab(-1.6f, 18.4f, -3.8f, 1.6f, 4f, 0.1f, pane); b.Slab(1.6f, 18.4f, -3.8f, 1.6f, 4f, 0.1f, pane); b.Slab(0f, 16.6f, -4.5f, 9f, 0.6f, 0.6f, trim, false); });
                }
                for (int door = -1; door <= 1; door++)
                {
                    float w = door == 0 ? 3.4f : 2.4f;
                    b.Slab(-4f + door * 6f, 0f, -12f, w, w * 1.7f, 0.1f, dark);
                    b.Slab(-4f + door * 6f, w * 1.8f, -12f, w + 1f, 4f, 0.3f, trim);
                    foreach (float side in new[] { -1f, 1f })
                        b.Cylinder(-4f + door * 6f + side * (w / 2f + 0.5f), 0f, -12.4f, 0.3f, 11f, trim, 8, false);
                }
                b.Box(-4f, 13f, -11f, 10f, 4f, 2f, stone);
                b.Disc(-4f, 15f, -12.1f, 1.4f, trim, 16);
                // The chapel of red stone next to it
                b.Box(18f, -1f, -4f, 11f, 11f, 14f, red);
                b.Box(18f, 9f, -10.6f, 7f, 6f, 1.4f, trim);
                b.Slab(18f, 0f, -11f, 5f, 9f, 0.4f, trim);
                b.Slab(18f, 0f, -11.4f, 2f, 3.6f, 0.1f, dark);
                b.Dome(18f, 10f, -3f, 3f, 3.4f, trim, 10);
            });
        }

        private static void GovernmentPalace(CityBuilder b, float x, float z)
        {
            int wall = b.Stone(0x9C6E5C), trim = b.Paint(0xE0D3B8), pane = b.Paint(0x3A3430), awning = b.Paint(0x7A3A3A);
            b.Landmark(x, z, 90f, 92f, 18f, () =>
            {
                b.Box(0f, -1f, 0f, 90f, 13f, 15f, wall);
                foreach (float part in new[] { -42f, 0f, 42f })
                    b.Box(part, -1f, -0.4f, 8f, 16f, 15.8f, wall);
                b.Box(0f, 15f, -4f, 4f, 3.4f, 2f, wall);
                b.Round(0f, 18.4f, -4f, 10, b.Paint(0xC9A23C), false, 0.8f, 0f, 0.9f, 0.6f, 0f, 1.6f);
                foreach (float face in new[] { 0f, 180f })
                {
                    b.At(0f, 0f, 0f, face, () =>
                    {
                        for (float along = -36f; along <= 36f; along += 4f)
                        {
                            if (Math.Abs(along) < 5f)
                                continue;
                            b.Slab(along, 1.4f, -7.5f, 1.6f, 2.4f, 0.1f, pane);
                            b.Slab(along, 5.4f, -7.5f, 1.6f, 3.2f, 0.1f, pane);
                            b.Slab(along, 8.8f, -7.5f, 2f, 0.4f, 0.9f, awning);
                            b.Slab(along, 5f, -7.5f, 2.4f, 0.3f, 0.8f, trim);
                        }
                        b.Slab(0f, 0f, -8.3f, 3.6f, 5f, 0.1f, pane);
                        b.Slab(0f, 11.4f, -7.5f, 90f, 0.7f, 0.5f, trim, false);
                        for (float along = -44f; along <= 44f; along += 2f)
                            b.Slab(along, 12f, -7.2f, 1f, 1.1f, 0.4f, wall);
                    });
                }
            });
        }

        /// <summary>
        /// A dome of copper on four huge arches. The street goes through below.
        /// </summary>
        private static void Monument(CityBuilder b, float x, float z, int stone)
        {
            int copper = b.Paint(0xA0623E), dark = b.Stone(0x6F6258);
            b.Landmark(x, z, 0f, 28f, 28f, () =>
            {
                foreach (float side in new[] { -1f, 1f })
                {
                    foreach (float end in new[] { -1f, 1f })
                    {
                        b.Box(side * 9.6f, -1f, end * 9.6f, 7f, 25f, 7f, stone);
                        b.Box(side * 9.6f, -1f, end * 9.6f, 7.8f, 3f, 7.8f, dark);
                        b.Taper(side * 9.6f, 24f, end * 9.6f, 3f, 3f, 5f, 2f, 2f, dark);
                    }
                }
                for (int side = 0; side < 4; side++)
                {
                    b.At(0f, 0f, 0f, side * 90f, () =>
                    {
                        b.Arch(0f, 14f, -9.6f, 6.4f, 7f, 1.4f, 6f, stone, 0f, 12);
                        b.Box(0f, 21.6f, -9.6f, 13f, 2.4f, 7f, stone);
                    });
                }
                b.Box(0f, 24f, 0f, 27f, 1.4f, 27f, stone);
                b.Round(0f, 25.4f, 0f, 20, dark, true, 9.6f, 0f, 9.6f, 3f);
                b.Dome(0f, 28.4f, 0f, 10f, 10f, copper, 20);
                b.Round(0f, 38f, 0f, 10, copper, false, 2f, 0f, 2f, 3f, 0f, 5f);
            });
            b.KeepClear(x, z, 8f, 30f);
        }

        /// <summary>
        /// A pyramid with steps and a stairway up to the top, where soldiers can stand
        /// </summary>
        private static void Temple(CityBuilder b, float x, float z, float width, float height, int stone, int top)
        {
            b.Landmark(x, z, 0f, width, width + 8f, () =>
            {
                int steps = (int)(height / 3.2f);
                float part = height / steps;
                for (int i = 0; i < steps; i++)
                {
                    float w = width * (1f - 0.72f * i / steps);
                    b.Taper(0f, i == 0 ? -2f : i * part, 4f, w, w, i == 0 ? part + 2f : part, w - part * 0.5f, w - part * 0.5f, stone);
                }
                // The front is flat enough to climb.
                float back = width / 2f * 0.3f, reach = width / 2f - back + 4f;
                b.Ramp(0f, 0f, 4f - back - reach / 2f, width * 0.2f, height, reach, stone);
                foreach (float side in new[] { -1f, 1f })
                    b.Beam(new V3(side * width * 0.115f, 0.6f, 4f - back - reach), new V3(side * width * 0.115f, height + 0.6f, 4f - back), width * 0.03f, 1.2f, stone, false);
                foreach (float side in new[] { -1f, 1f })
                    b.Box(side * width * 0.08f, height, 4f + width * 0.04f, width * 0.1f, width * 0.1f, width * 0.1f, top);
            });
        }
    }
}

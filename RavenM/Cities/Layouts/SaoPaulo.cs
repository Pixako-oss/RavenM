using System;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Sao Paulo around its avenue on the ridge, with the old center in the northeast, the park in the south and a favela on its hill in the west.
    /// </summary>
    public static class SaoPaulo
    {
        private static readonly float[] PINHEIROS = { -470f, 120f, -384f, 40f, -290f, -60f, -214f, -160f, -178f, -260f, -160f, -384f, -156f, -470f };

        private const float HALF = 17f, HILL_X = -226f, HILL_Z = 206f;

        public static CityMap Build()
        {
            var b = new CityBuilder("sao_paulo", "São Paulo", 1554);
            b.Grows(CityTree.Round, CityTree.Round, CityTree.Banyan, CityTree.Flame);
            b.Meadow = new CityMeadow { Height = 0.42f, Plants = new[] { CityTree.Fern, CityTree.Banana, CityTree.Bush, CityTree.Fern }, Planted = 1.1f, Flowers = new[] { 0xE0567A, 0xF0EBDF, 0xE9A02E } };
            int stone = b.Stone(0xB9B2A4), paving = b.Paving(0xB7B2A8), grass = b.Grass(0x5F8F42, 0x4C7836), asphalt = b.Asphalt, dirt = b.Dirt(0xA8623E, 0x8C5236), white = b.Paint(0xEEEBE3), pale = b.Paint(0xD6D0C2), bed = b.Dirt(0x6A6250, 0x565040);
            var river = new CityRiver(PINHEIROS, 3);
            float Round(float x, float z, float cx, float cz) => (float)Math.Sqrt((x - cx) * (x - cx) + (z - cz) * (z - cz));
            float Ridge(float x, float z) => CityMath.DistanceToLine(x, z, -120f, 96f, 124f, -104f, out _);
            bool InPark(float x, float z) => x > -84f && x < 96f && z < -178f && z > -304f;
            float Lake(float x, float z) => (float)Math.Sqrt((x + 34f) * (x + 34f) / 2.4f + (z + 252f) * (z + 252f));
            b.Landscape((x, z) =>
            {
                float land = 5f + 9f * (1f - CityMath.Smooth(24f, 120f, Ridge(x, z))) + 27f * (1f - CityMath.Smooth(8f, 124f, Round(x, z, HILL_X - 20f, HILL_Z + 20f)));
                land = CityMath.Lerp(-5f, land, CityBuilder.Bank(river, x, z, HALF));
                return CityMath.Lerp(-2.5f, land, CityMath.Smooth(15f, 21f, Lake(x, z)));
            }, paving);
            b.Cover(bed, (x, z, h) => h < 1f);
            bool InFavela(float x, float z) => Round(x, z, HILL_X, HILL_Z) < 98f;
            b.Cover(dirt, (x, z, h) => InFavela(x, z));
            b.Cover(grass, (x, z, h) => InPark(x, z) && h > 0.4f || river.Distance(x, z) < HALF + 12f && h > 1f);
            b.NoHouses = (x, z) => InPark(x, z) || river.Distance(x, z) < HALF + 14f;

            string[] signs = { "PADARIA", "LANCHES", "CAFE", "PASTEL", "SAMBA", "HOTEL", "BAR", "SUCOS", "FARMACIA", "LIVRARIA", "MODA", "FUTEBOL" };
            int[] shops = { b.Shops(0x4A5054, 0xE0A92E), b.Shops(0x6B4A3A, 0x3F7D4C), b.Shops(0xB9B2A4, 0x2F6B9A), b.Shops(0x3F5A66, 0xC23B30) };
            int[] roofs = { b.Concrete(0xA8A498), b.Concrete(0x8E8B84) };
            var block = new CityStyle
            {
                Walls = new[] { b.Plaster(0xD9D3C4), b.Windows(0xC4BDAE), b.Windows(0xB59C84), b.Plaster(0xC9A884), b.Windows(0xA9B0AE) }, Shops = shops, Signs = signs, Roofs = roofs, Trim = pale,
                Accents = new[] { b.Paint(0xD6D0C2), b.Paint(0x9C6A4C), b.Paint(0x6F8A8C) }, Inside = b.Plaster(0xE3DDCF), Window = CityWindow.Balconies, MinFloors = 5, MaxFloors = 12, MinWidth = 13f, MaxWidth = 19f, Sidewalk = 4.5f, Behind = 0.75f, Coolers = 0.3f, Tanks = 0.3f, Tables = 0.3f, Banners = 0.12f,
            };
            var low = new CityStyle
            {
                Walls = new[] { b.Plaster(0xE9C46A), b.Plaster(0xD98C6A), b.Plaster(0x8FB5A8), b.Plaster(0xEDE3CE) }, Shops = shops, Signs = signs, Roof = CityRoof.Hip, Roofs = new[] { b.RoofTiles(0xB5663F), b.RoofTiles(0xA2583A) }, Trim = white,
                Accents = new[] { b.Paint(0x3F6B5C), b.Paint(0x5B4030) }, Inside = b.Plaster(0xE3DDCF), Window = CityWindow.Shutters, MinFloors = 2, MaxFloors = 4, MinWidth = 11f, MaxWidth = 16f, Tables = 0.4f,
            };
            var tower = new CityStyle
            {
                Walls = new[] { b.Glass(0x5F8490), b.Glass(0x4A6068), b.Glass(0x86A3A8), b.Windows(0xC4BDAE) }, Signs = signs, Roofs = roofs, Trim = pale, Inside = b.Plaster(0xE0DDD4), Window = CityWindow.Lines, MinFloors = 12, MaxFloors = 24, MinWidth = 16f, MaxWidth = 21f, Sidewalk = 7f, Behind = 0.5f,
            };
            block.Others = new[] { low, low, tower };
            block.Mix = 0.35f;
            tower.Others = new[] { block };
            tower.Mix = 0.3f;
            // Small houses of bare bricks and bright colors, close to each other
            var favela = new CityStyle
            {
                Walls = new[] { b.Brick(0xC4683F, 0xB9A890), b.Brick(0xB55F3C, 0xA8987F), b.Plaster(0x5FA6B0), b.Plaster(0xE9B84E), b.Plaster(0xD9707A), b.Plaster(0x7FB56A), b.Brick(0xC4683F, 0xB9A890) }, Signs = signs, Roofs = new[] { b.Corrugated(0x9A9C9A), b.Concrete(0xA8A498) }, Trim = b.Paint(0xC4B49C),
                Accents = new[] { b.Paint(0x8C5236), b.Paint(0x4A7A8C) }, Inside = b.Brick(0xC4683F, 0xB9A890), MinFloors = 1, MaxFloors = 4, FloorHeight = 3.3f, MinWidth = 10f, MaxWidth = 13f, MinDepth = 10f, MaxDepth = 12f, Sidewalk = 2.4f, Behind = 1f, Alleys = 0.1f, Tanks = 0.8f, Coolers = 0.1f,
            };
            b.Horizon(paving, block, 0.35f);

            CityRoad Way(float width, CityStyle style, params float[] spots) => b.Road(width, style, asphalt, paving, spots);
            var paulista = Way(20f, tower, -120f, 96f, 124f, -104f);
            Way(14f, block, -120f, 96f, -60f, 160f, 20f, 200f, 100f, 226f);
            Way(13f, block, -120f, 96f, -150f, 20f, -190f, -44f);
            Way(14f, block, 0f, -2f, 60f, 60f, 100f, 120f, 100f, 226f, 96f, 306f);
            Way(13f, block, 60f, -52f, 118f, 10f, 172f, 60f, 176f, 140f, 180f, 230f, 184f, 300f);
            Way(13f, block, -60f, 48f, 0f, 110f, 20f, 200f, 22f, 306f);
            Way(13f, block, 0f, 110f, 100f, 120f, 176f, 140f, 300f, 136f);
            Way(13f, block, 100f, 226f, 180f, 230f, 280f, 226f);
            Way(13f, block, 172f, 60f, 240f, 40f, 316f, 30f);
            Way(13f, block, 124f, -104f, 190f, -60f, 240f, 40f, 246f, 136f, 240f, 228f);
            Way(13f, block, 118f, 10f, 190f, -60f, 300f, -90f);
            Way(13f, block, 124f, -104f, 130f, -190f, 136f, -300f);
            Way(13f, block, 130f, -190f, 220f, -196f, 290f, -200f);
            Way(12f, block, 190f, -60f, 214f, -130f, 220f, -196f, 222f, -290f);
            // Down to the park and the river
            Way(14f, block, 0f, -2f, -20f, -90f, -10f, -160f);
            Way(13f, block, 60f, -52f, 44f, -110f, 50f, -160f);
            Way(13f, block, -152f, -160f, -84f, -164f, -10f, -160f, 50f, -160f, 128f, -164f);
            Way(13f, block, -60f, 48f, -96f, -30f, -104f, -100f, -100f, -164f, -104f, -300f);
            Way(12f, block, -20f, -90f, -104f, -100f, -170f, -104f);
            b.RiverRoad(river, HALF, -1f, 0.24f, 0.78f, 12, 14f, block, paving);
            b.RiverRoad(river, HALF, 1f, 0.24f, 0.72f, 12, 13f, block, paving);
            Way(12f, block, 128f, -310f, 20f, -314f, -104f, -300f);
            // The way through the favela
            b.Road(9f, favela, asphalt, dirt, -120f, 96f, -156f, 130f, -170f, 180f, -214f, 160f, -256f, 170f);
            b.Road(8f, favela, asphalt, dirt, -170f, 180f, -176f, 236f, -210f, 270f);
            b.Road(8f, favela, asphalt, dirt, -156f, 130f, -220f, 112f, -290f, 120f);
            b.Road(8f, favela, dirt, -1, -214f, 160f, -222f, 204f, -176f, 236f);
            b.Road(8f, favela, asphalt, dirt, -256f, 170f, -274f, 214f, -256f, 256f, -210f, 270f);
            b.Road(8f, favela, dirt, -1, -222f, 204f, -274f, 214f);
            b.Road(8f, favela, dirt, -1, -290f, 120f, -302f, 170f, -274f, 214f);
            Way(13f, block, -190f, -44f, -224f, -80f);

            float t = river.Closest(-232f, -134f);
            V3 west = river.Beside(t, HALF + 28f), east = river.Beside(t, -HALF - 28f);
            CableBridge(b, west, east, white);
            b.BridgeOver(river, -180f, -252f, HALF, 13f, 1.6f, b.Concrete(), stone);
            b.BridgeOver(river, -304f, -46f, HALF, 13f, 1.6f, b.Concrete(), stone);
            b.BoatRamp(river, -204f, -190f, HALF, -1f, stone);
            b.BoatRamp(river, -262f, -92f, HALF, -1f, stone);
            b.Quays(river, HALF, stone);

            int favelaPoint = b.Point("Favela", -164f, 158f, 0, 11f, 18f, 80f);
            int bridge = b.Point("Cable Bridge", -178f, -112f, -1, 13f, 18f, 95f);
            int madalena = b.Point("Vila Madalena", -98f, -30f, -1, 12f);
            int museum = b.Point("Paulista", -4f, 34f, -1, 12f);
            int park = b.Point("Ibirapuera", 44f, -204f, -1, 13f);
            int liberdade = b.Point("Liberdade", 190f, -56f, -1, 12f);
            int copan = b.Point("Republica", 74f, 148f, -1, 12f);
            int cathedral = b.Point("Cathedral", 206f, 96f, -1, 12f);
            int luz = b.Point("Luz Station", 208f, 218f, 1, 13f);
            b.Link(favelaPoint, museum, favelaPoint, madalena, madalena, bridge, madalena, museum, bridge, park, park, liberdade, museum, park, museum, copan, museum, liberdade, copan, luz, copan, cathedral, cathedral, luz, liberdade, cathedral, favelaPoint, copan);

            Museum(b, 4f, 6f);
            Wave(b, 48f, 176f);
            Sao(b, 206f, 116f, stone);
            Luz(b, 214f, 254f);
            BankTower(b, 140f, 176f, white);
            Obelisk(b, 66f, -232f, white);
            b.Landmark(-6f, -204f, 0f, 44f, 14f, () =>
            {
                // The low white hall of the park, open on both sides
                b.Box(0f, 5f, 0f, 44f, 1f, 14f, white);
                for (float along = -20f; along <= 20f; along += 5f)
                    foreach (float side in new[] { -5f, 5f })
                        b.Taper(along, -0.5f, side, 0.4f, 0.8f, 5.6f, 1.4f, 0.8f, white);
                b.Box(-8f, 0f, 0f, 10f, 5f, 6f, b.Glass(0x86A3A8));
            });
            b.Landmark(72f, -272f, 0f, 24f, 24f, () => { b.Dome(0f, -1f, 0f, 12f, 8f, white, 22); b.Slab(0f, 0f, -11f, 2.4f, 2.6f, 1.6f, b.Paint(0x3A444C)); });
            b.Stadium(270f, -146f, 0f, 78f, 50f, b.Paint(0x2F7A4A), b.Paint(0xD6D0C2), grass);
            b.Torii(209f, -48f, 60f, 12f);
            b.Market(232f, 164f, 0f, 2, 4, 0xE0A92E, 0x3F7D4C, 0xC23B30, 0x2F6B9A);

            b.Vehicles(favelaPoint, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(luz, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(museum, CityVehicleType.Tank);
            b.Vehicles(bridge, CityVehicleType.Apc);
            b.Vehicles(liberdade, CityVehicleType.Apc);
            b.Vehicles(copan, CityVehicleType.ArmedJeep);
            b.Vehicles(madalena, CityVehicleType.Jeep);
            b.VehicleAt(CityVehicleType.Quad, 60f, -196f, 0f);
            b.Turret(CityTurretType.MachineGun, -152f, 144f, 130f);
            b.Turret(CityTurretType.MachineGun, 8f, 28f, 130f);
            b.Turret(CityTurretType.AntiTank, -146f, 168f, 120f);
            b.Turret(CityTurretType.AntiTank, 192f, 208f, 225f);
            b.Turret(CityTurretType.MachineGun, 34f, -190f, 0f);

            b.Avenue(paulista, CityTree.Round, 16f, 3f, 0.8f);
            b.Life(grass, CityTree.Round, 0.18f, new[] { 0xEEEBE3, 0xEEEBE3, 0x26282B, 0xC23B30, 0x8E9496, 0x2F5E86 }, b.FoodCart, b.Kiosk, b.Planter);
            b.Scatter(260, 6f, -242f, 100f, 6f, (x, z) => b.Tree(b.Random.Chance(0.25f) ? CityTree.Palm : CityTree.Round, x, z, b.Random.Range(0.9f, 1.3f)), (x, z) => InPark(x, z) && b.Height(x, z) > 3f);
            b.Scatter(40, HILL_X, HILL_Z, 96f, 5f, (x, z) => b.Tree(b.Random.Chance(0.5f) ? CityTree.Palm : CityTree.Bush, x, z, 0.9f));

            b.Map.Radius = 312f;
            b.Map.Sky = new CitySky { Sun = 0xFFF0D6, SunPitch = 54f, SunYaw = 330f, Sky = 0x93AABF, Fog = 0xCBD0D0, FogDensity = 0.0015f };
            b.Map.Eye = new V3(-48f, 26f, 38f);
            b.Map.Target = new V3(20f, 19f, 4f);
            return b.Finish();
        }

        /// <summary>
        /// The museum that hangs on two red beams. There is a wide open place below it.
        /// </summary>
        private static void Museum(CityBuilder b, float x, float z)
        {
            int red = b.Paint(0xC23329), glass = b.Glass(0x6F8A94, 0x3F474A), dark = b.Paint(0x3A3F42);
            float yaw = CityBuilder.Direction(-120f, 96f, 124f, -104f) - 90f, sin = CityMath.Sin(yaw), cos = CityMath.Cos(yaw);
            // Next to the avenue
            float px = -4f + sin * 30f, pz = -4f + cos * 30f;
            b.Landmark(px, pz, yaw, 56f, 24f, () =>
            {
                foreach (float side in new[] { -1f, 1f })
                {
                    foreach (float end in new[] { -8f, 8f })
                        b.Box(side * 25f, -2f, end, 3.4f, 24f, 2.4f, red);
                    b.Box(0f, 19f, side * 8f, 53.4f, 3.2f, 2.4f, red);
                }
                b.Hall(0f, 7f, 0f, 46f, 11f, 21f, glass, dark);
                b.Box(0f, 6.4f, 0f, 47f, 0.6f, 22f, dark);
                b.Box(0f, 18f, 0f, 47f, 0.5f, 22f, dark);
                b.Box(12f, 0f, 0f, 5f, 6.6f, 5f, dark);
            }, b.Paving(0xA8A39A));
            b.KeepClear(px, pz, 40f, 22f, yaw);
        }

        /// <summary>
        /// The long house that is curved like a wave
        /// </summary>
        private static void Wave(CityBuilder b, float x, float z)
        {
            int wall = b.Paint(0x8A8F8C), line = b.Paint(0xD9D3C4), pane = b.Paint(0x4A565A);
            b.Landmark(x, z, 20f, 62f, 26f, () =>
            {
                // The tower with the stairs for all of them
                b.Hall(15f, -1f, 2.5f, 9f, 49f, 10f, line);
                const int PARTS = 12;
                float At(float t) => 6.5f * CityMath.Sin(t * 360f);
                for (int i = 0; i < PARTS; i++)
                {
                    float t0 = i / (float)PARTS, t1 = (i + 1) / (float)PARTS, x0 = (t0 - 0.5f) * 60f, x1 = (t1 - 0.5f) * 60f, z0 = At(t0), z1 = At(t1);
                    float yaw = CityBuilder.Direction(x0, z0, x1, z1) - 90f, length = (float)Math.Sqrt((x1 - x0) * (x1 - x0) + (z1 - z0) * (z1 - z0)) + 0.3f;
                    b.At((x0 + x1) / 2f, 0f, (z0 + z1) / 2f, yaw, () =>
                    {
                        b.Hall(0f, -1f, 0f, length + 0.8f, 49f, 10f, pane, wall);
                        for (float y = 4f; y < 48f; y += 1.75f)
                            b.Box(0f, y, 0f, length + 0.2f, 0.35f, 12f, line, -1, 0f, false);
                    });
                }
            });
        }

        private static void Sao(CityBuilder b, float x, float z, int stone)
        {
            int wall = b.Stone(0xBDB8AC), copper = b.Paint(0x6F9A8A), pane = b.Paint(0x3A4048), trim = b.Paint(0xD9D4C8);
            b.Landmark(x, z, 0f, 26f, 44f, () =>
            {
                b.Hall(0f, -1f, 3f, 20f, 15f, 36f, wall);
                b.Gable(0f, 14f, 3f, 36f, 20f, 7f, b.Paint(0x5F6668), wall, 90f);
                b.Round(0f, 14f, 12f, 8, wall, true, 7f, 0f, 7f, 9f);
                b.Round(0f, 23f, 12f, 8, copper, false, 7.6f, 0f, 6.4f, 5f, 3.4f, 9f, 0.6f, 12f, 0f, 17f);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Hall(side * 9f, -1f, -15f, 7f, 27f, 7f, wall);
                    b.Taper(side * 9f, 26f, -15f, 6f, 6f, 9f, 5f, 5f, wall);
                    b.Taper(side * 9f, 35f, -15f, 5.6f, 5.6f, 18f, 0.2f, 0.2f, trim);
                    foreach (float corner in new[] { -1f, 1f })
                        foreach (float end in new[] { -1f, 1f })
                            b.Taper(side * 9f + corner * 3f, 26f, -15f + end * 3f, 1.1f, 1.1f, 6f, 0.05f, 0.05f, trim, -1, 0f, false);
                    for (float row = 6f; row < 24f; row += 6f)
                        b.Slab(side * 9f, row, -18.5f, 1.8f, 4f, 0.1f, pane);
                    for (float along = -9f; along < 20f; along += 4.4f)
                    {
                        b.At(0f, 0f, along, side * 90f, () =>
                        {
                            b.Slab(0f, 3f, -10f, 1.8f, 7f, 0.1f, pane);
                            b.Disc(0f, 10f, -10.12f, 0.9f, pane, 10);
                            b.Slab(2.2f, 0f, -10f, 0.9f, 13f, 1.2f, trim, true, false);
                        });
                    }
                }
                b.Slab(0f, 0f, -15f, 4.4f, 5.4f, 0.1f, b.Paint(0x4A3526));
                b.Arch(0f, 5.4f, -15.3f, 2.8f, 3.4f, 0.8f, 0.8f, trim, 0f, 8, false);
                b.Disc(0f, 13f, -15.2f, 3f, pane, 18);
                b.Arch(0f, 13f, -15.3f, 3.2f, 3.2f, 0.5f, 0.4f, trim, 0f, 12, false);
            });
        }

        private static void Luz(CityBuilder b, float x, float z)
        {
            int brick = b.Brick(0xB5714E, 0xD9CBB0), trim = b.Paint(0xEBDFC4), slate = b.Paint(0x5F6668), pane = b.Paint(0x35414A);
            b.Landmark(x, z, 0f, 62f, 20f, () =>
            {
                b.Hall(0f, -1f, 0f, 60f, 10f, 14f, brick);
                b.Taper(0f, 9f, 0f, 60.6f, 14.6f, 4f, 54f, 6f, slate);
                foreach (float part in new[] { -26f, 26f })
                {
                    b.Hall(part, -1f, -0.6f, 9f, 13f, 15.6f, brick);
                    b.Round(part, 12f, -3f, 8, slate, false, 4.4f, 0f, 3.6f, 3f, 0.4f, 5f);
                }
                b.Hall(6f, -1f, -5f, 7f, 31f, 7f, brick);
                b.Box(6f, 30f, -5f, 8f, 1f, 8f, trim);
                b.Box(6f, 31f, -5f, 5f, 5f, 5f, trim);
                b.Taper(6f, 36f, -5f, 5.6f, 5.6f, 6f, 0.3f, 0.3f, slate, -1, 0f, false);
                for (int side = 0; side < 4; side++)
                    b.At(6f, 0f, -5f, side * 90f, () => { b.Disc(0f, 26f, -3.55f, 2.2f, trim, 18); b.Beam(new V3(0f, 26f, -3.6f), new V3(0f, 27.7f, -3.6f), 0.2f, 0.05f, pane, false); b.Beam(new V3(0f, 26f, -3.6f), new V3(1.1f, 25.6f, -3.6f), 0.25f, 0.05f, pane, false); b.Slab(0f, 14f, -3.5f, 1.8f, 6f, 0.1f, pane); });
                for (float along = -28f; along <= 28f; along += 3.4f)
                {
                    if (Math.Abs(along - 6f) < 5f)
                        continue;
                    float away = Math.Abs(along) > 21.4f ? -8.4f : -7f;
                    b.Slab(along, 0.8f, away, 1.8f, 3.4f, 0.1f, pane);
                    b.Arch(along, 4.2f, away - 0.1f, 1.1f, 1.1f, 0.35f, 0.3f, trim, 0f, 8, false);
                    b.Slab(along, 5.8f, away, 1.5f, 2.2f, 0.1f, pane);
                }
                b.Slab(0f, 5f, -7f, 60f, 0.4f, 0.3f, trim, false);
                b.Slab(0f, 8.4f, -7f, 60f, 0.6f, 0.5f, trim, false);
                // The hall of iron over the tracks
                for (int i = 0; i < 9; i++)
                    b.Arch(-24f + i * 6f, 6f, 12f, 6f, 6f, 0.4f, 0.4f, slate, 90f, 10, false);
            });
        }

        private static void BankTower(CityBuilder b, float x, float z, int white)
        {
            int wall = b.Windows(0xE6E0D0);
            b.Skyscraper(x, z, 26f, 24f, 86f, wall, white, 4);
            b.OnGround(x, z, 0f, () =>
            {
                b.Box(0f, 86f, 0f, 7f, 12f, 7f, wall, white);
                b.Round(0f, 98f, 0f, 8, white, false, 3f, 0f, 2.4f, 6f, 1f, 7f, 0.3f, 20f);
                foreach (float side in new[] { 0f, 180f })
                    b.At(0f, 0f, 0f, side, () => { b.Slab(0f, 112f, -0.2f, 6f, 3.6f, 0.1f, b.Paint(0x26282B)); for (int i = 0; i < 4; i++) b.Slab(0f, 112.4f + i * 0.9f, -0.3f, 6f, 0.4f, 0.06f, white); b.Slab(-2f, 114f, -0.36f, 2f, 1.6f, 0.06f, b.Paint(0xC23329)); });
            });
        }

        private static void Obelisk(CityBuilder b, float x, float z, int white)
        {
            b.Landmark(x, z, 0f, 12f, 12f, () =>
            {
                b.Box(0f, -0.5f, 0f, 11f, 1.3f, 11f, white);
                b.Taper(0f, 0.8f, 0f, 4.4f, 4.4f, 40f, 2.6f, 2.6f, white);
                b.Taper(0f, 40.8f, 0f, 2.6f, 2.6f, 3f, 0.1f, 0.1f, white, -1, 0f, false);
                for (int side = 0; side < 4; side++)
                    b.At(0f, 0f, 0f, side * 90f, () => b.Slab(0f, 4f, -2.1f, 1.8f, 7f, 0.2f, b.Paint(0xC4B49C)));
            });
        }

        /// <summary>
        /// The bridge with a tower like an X, and yellow cables on both sides
        /// </summary>
        private static void CableBridge(CityBuilder b, V3 west, V3 east, int white)
        {
            b.Bridge(west.X, west.Z, east.X, east.Z, 15f, 3f, b.Concrete(0xC4C0B6), white, 1f, false);
            float yaw = CityBuilder.Direction(west.X, west.Z, east.X, east.Z), length = (east - west).Length;
            int yellow = b.Paint(0xE9C23C), concrete = b.Paint(0xCFCBC0);
            b.At((west.X + east.X) / 2f, 5f, (west.Z + east.Z) / 2f, yaw, () =>
            {
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Beam(new V3(side * 13f, -10f, 0f), new V3(-side * 1f, 28f, 0f), 2.4f, 2.4f, concrete);
                    b.Beam(new V3(side * 1f, 28f, 0f), new V3(side * 9f, 62f, 0f), 2.2f, 2.2f, concrete, false);
                    for (int i = 1; i <= 7; i++)
                    {
                        foreach (float end in new[] { -1f, 1f })
                            b.Beam(new V3(side * CityMath.Lerp(3f, 8.6f, i / 7f), 32f + i * 4f, 0f), new V3(side * 7.2f, 3f, end * length * 0.065f * i), 0.22f, 0.22f, yellow, false);
                    }
                }
                b.Box(0f, 27f, 0f, 5f, 3f, 2.6f, concrete, -1, 0f, false);
            });
        }
    }
}

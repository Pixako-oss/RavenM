using System;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Shanghai on both sides of the Huangpu: the stone banks of the Bund, the old city and the French Concession in the west,
    /// and the towers of Pudong in the bend of the river. Ships can sail past the whole city.
    /// </summary>
    public static class Shanghai
    {
        private static readonly float[] HUANGPU = { 60f, -470f, 44f, -384f, 16f, -280f, 0f, -180f, -2f, -80f, 2f, 20f, 24f, 110f, 80f, 180f, 170f, 224f, 280f, 244f, 384f, 250f, 470f, 252f };
        private static readonly float[] CREEK = { -470f, 150f, -384f, 142f, -260f, 156f, -150f, 134f, -70f, 112f, 20f, 92f };

        private const float WIDE = 42f, HALF = 13f;
        private const float POND_X = -116f, POND_Z = -118f, RING_X = 150f, RING_Z = 34f, RING = 24f, RING_UP = 5.8f;

        private static float Away(float x, float z, float cx, float cz) => (float)Math.Sqrt((x - cx) * (x - cx) + (z - cz) * (z - cz));

        private static bool InGarden(float x, float z) => x > -141f && x < -76f && z > -165f && z < -73f;

        private static bool InPark(float x, float z) => x > -322f && x < -222f && z > 32f && z < 100f;

        public static CityMap Build()
        {
            var b = new CityBuilder("shanghai", "Shanghai", 1843);
            b.Grows(CityTree.Round, CityTree.Plane, CityTree.Round);
            int stone = b.Stone(0xC9C0AC), paving = b.Paving(0xB9B4AA), asphalt = b.Asphalt, grass = b.Grass(0x6F9448, 0x5A7F3C), bed = b.Dirt(0x6D6A55, 0x57563F), trim = b.Paint(0xDCD4C0), slabs = b.Paving(0xB5AFA4);
            var river = new CityRiver(HUANGPU, 3);
            var creek = new CityRiver(CREEK, 3);
            b.Landscape((x, z) =>
            {
                float land = 5f + CityMath.Fractal(x / 90f, z / 90f, 3, 2) * 0.4f;
                land = CityMath.Lerp(3.2f, land, CityMath.Smooth(14f, 17f, Away(x, z, POND_X, POND_Z)));
                land = CityMath.Lerp(-3.5f, land, CityBuilder.Bank(creek, x, z, HALF));
                return CityMath.Lerp(-8f, land, CityBuilder.Bank(river, x, z, WIDE));
            }, paving);
            b.Cover(bed, (x, z, h) => h < 1f);
            b.Cover(grass, (x, z, h) => InPark(x, z) && creek.Distance(x, z) > HALF + 5f);
            b.Cover(grass, (x, z, h) => h > 1f && x - z * 0.6f > 0f && river.Distance(x, z) > WIDE + 3f && river.Distance(x, z) < WIDE + 11f && z < 196f);
            b.Cover(slabs, (x, z, h) => InGarden(x, z));
            b.NoHouses = (x, z) => InGarden(x, z) || InPark(x, z) || river.Distance(x, z) < WIDE + 15f || creek.Distance(x, z) < HALF + 5f || x > -306f && x < -222f && z > -52f && z < 15f || Away(x, z, RING_X, RING_Z) < RING + 17f;

            string[] signs = { "NOODLES", "TEA", "SILK", "HOTEL", "DUMPLING", "JADE", "BANK", "CINEMA", "KTV", "PEARLS", "TAILOR", "CAFE" };
            int[] shops = { b.Shops(0x5B2A26, 0xC8372C), b.Shops(0x3A3F48, 0xE9B52E), b.Shops(0x4A4038, 0x3F8A74), b.Shops(0x6B5E52, 0xC8372C) };
            int[] flat = { b.Concrete(0xA3A098), b.Paint(0x8C867C) }, tiles = { b.RoofTiles(0x6B6460), b.RoofTiles(0xA4553C), b.RoofTiles(0x7A706A) };
            var bund = new CityStyle
            {
                Walls = new[] { b.Plaster(0xCFC4AC), b.Plaster(0xC2B59A), b.Plaster(0xB8AE9C), b.Brick(0xA0624A, 0xD0C0A8) }, Shops = new[] { b.Shops(0x4A4038, 0x2F4A3E), b.Shops(0x3A3F48, 0x7A2E2A) }, Signs = new[] { "BANK", "HOTEL", "CLUB", "JAZZ", "TEA" }, Roofs = flat, Trim = trim,
                Accents = new[] { b.Paint(0x4A4A46) }, Inside = b.Plaster(0xE6DCC6), Window = CityWindow.French, MinFloors = 4, MaxFloors = 7, MinWidth = 15f, MaxWidth = 22f, Sidewalk = 4.5f, Behind = 0.8f,
            };
            var lane = new CityStyle
            {
                Walls = new[] { b.Brick(0xA0523C, 0xCDBBA4), b.Brick(0x8A8580, 0xC4BEB2), b.Brick(0xB0654A, 0xD6C6AE), b.Plaster(0xE0CFA6) }, Shops = shops, Signs = signs, Roof = CityRoof.Gable, Roofs = tiles, Trim = trim,
                Accents = new[] { b.Paint(0x6B3A2C), b.Paint(0x3F6A58), b.Paint(0x4A4038) }, Inside = b.Plaster(0xE9E0CC), Window = CityWindow.Shutters, MinFloors = 2, MaxFloors = 4, MinWidth = 10f, MaxWidth = 15f, Sidewalk = 4f, Behind = 0.95f, Alleys = 0.4f, Tables = 0.4f, Banners = 0.15f,
            };
            var block = new CityStyle
            {
                Walls = new[] { b.Plaster(0xDCD2BE), b.Windows(0xC9C4B8), b.Brick(0xB0735A, 0xD6C6AE), b.Plaster(0xC9B49A), b.Glass(0x6A8C9A) }, Shops = shops, Signs = signs, Roofs = flat, Trim = b.Paint(0xD6D3CA), Accents = new[] { b.Paint(0xC9C6BC), b.Paint(0x6A7C84) },
                Inside = b.Plaster(0xE6E2D6), Window = CityWindow.Balconies, MinFloors = 4, MaxFloors = 8, MinWidth = 12f, MaxWidth = 19f, Sidewalk = 4.5f, Behind = 0.8f, Coolers = 0.45f, Banners = 0.5f, Tables = 0.25f,
            };
            var tower = new CityStyle
            {
                Walls = new[] { b.Glass(0x5F8796), b.Glass(0x86AAB6), b.Windows(0xD0CCC2), b.Glass(0x4A626E), b.Glass(0xA68F62) }, Shops = shops, Signs = signs, Roofs = flat, Trim = b.Paint(0xC9CDCE), Inside = b.Plaster(0xE0DED6), Window = CityWindow.Lines,
                MinFloors = 9, MaxFloors = 21, MinWidth = 17f, MaxWidth = 23f, Sidewalk = 5f, Behind = 0.4f, Others = new[] { block }, Mix = 0.25f,
            };
            lane.Others = new[] { block };
            lane.Mix = 0.18f;
            block.Others = new[] { tower, lane };
            block.Mix = 0.2f;
            b.Horizon(paving, tower, 0.3f);

            CityRoad Way(float width, CityStyle style, params float[] spots) => b.Road(width, style, asphalt, paving, spots);
            // The Bund, and the streets behind it
            var zhongshan = Way(16f, bund, -26f, -384f, -32f, -326f, -46f, -268f, -62f, -178f, -64f, -62f, -62f, 24f, -60f, 76f, -58f, 92f);
            var nanjing = b.Road(16f, block, b.Paving(0xA8968C), paving, -62f, 24f, -114f, 27f, -150f, 30f, -214f, 24f);
            Way(13f, block, -214f, 24f, -328f, 22f);
            Way(13f, block, -340f, 108f, -250f, 116f, -214f, 108f, -150f, 94f, -116f, 88f, -60f, 76f);
            Way(17f, block, -340f, -66f, -240f, -60f, -148f, -62f, -64f, -62f);
            Way(13f, lane, -340f, -168f, -284f, -164f, -226f, -162f, -160f, -174f, -62f, -178f);
            Way(14f, block, -340f, -250f, -286f, -252f, -240f, -252f, -150f, -262f, -100f, -266f, -46f, -268f);
            Way(13f, block, -340f, -322f, -236f, -322f, -150f, -324f, -32f, -326f);
            Way(13f, block, -116f, 88f, -114f, 27f, -114f, -62f);
            Way(14f, block, -150f, 94f, -150f, 30f, -148f, -62f, -160f, -174f, -150f, -262f, -150f, -324f);
            Way(14f, block, -214f, 108f, -214f, 24f, -214f, -61f, -226f, -162f, -240f, -252f, -236f, -322f);
            Way(13f, block, -328f, 109f, -330f, -66f, -326f, -167f, -330f, -250f);
            var concession = Way(12f, lane, -282f, -64f, -284f, -164f, -286f, -252f, -284f, -322f);
            Way(11f, lane, -328f, -112f, -283f, -113f, -220f, -112f);
            Way(11f, lane, -192f, -168f, -196f, -257f, -194f, -323f);
            Way(12f, block, -104f, -176f, -100f, -266f, -96f, -325f);
            // North of Suzhou Creek
            Way(13f, block, -340f, 184f, -250f, 194f, -150f, 172f, -56f, 154f);
            Way(13f, block, -340f, 244f, -250f, 246f, -150f, 238f, -46f, 228f, 46f, 256f, 130f, 284f, 230f, 308f, 340f, 314f);
            Way(13f, block, -340f, 306f, -250f, 306f, -150f, 302f, -40f, 294f, 56f, 328f);
            Way(13f, block, -58f, 132f, -56f, 154f, -46f, 228f, -40f, 294f, -40f, 340f);
            Way(13f, block, -150f, 153f, -150f, 172f, -150f, 238f, -150f, 302f, -150f, 340f);
            Way(13f, block, -250f, 175f, -250f, 194f, -250f, 246f, -250f, 306f, -250f, 340f);
            Way(12f, block, 46f, 256f, 56f, 328f, 58f, 344f);
            Way(12f, block, 130f, 284f, 136f, 344f);
            // Pudong
            var riverside = Way(14f, tower, 98f, -330f, 78f, -268f, 64f, -190f, 62f, -80f, 66f, 10f, 80f, 64f, 112f, 120f, 184f, 162f, 230f, 174f, 290f, 180f, 340f, 184f);
            var century = Way(22f, tower, RING_X, RING_Z, 230f, -36f, 300f, -120f);
            Way(14f, tower, RING_X, RING_Z, 66f, 10f);
            Way(14f, tower, RING_X, RING_Z, 184f, 162f);
            Way(14f, tower, RING_X, RING_Z, 200f, 52f, 250f, 60f, 340f, 56f);
            Way(14f, tower, RING_X, RING_Z, 126f, -50f, 130f, -140f, 136f, -204f, 160f, -262f, 164f, -330f);
            Way(14f, tower, 230f, -36f, 250f, 60f, 230f, 174f);
            Way(14f, tower, 63f, -140f, 130f, -140f, 220f, -138f, 300f, -120f, 340f, -116f);
            Way(13f, tower, 64f, -196f, 136f, -204f, 240f, -200f, 316f, -190f);
            Way(14f, tower, 78f, -268f, 160f, -262f, 250f, -252f, 322f, -254f);
            Way(13f, tower, 220f, -138f, 240f, -200f, 250f, -252f, 254f, -330f);
            Way(13f, tower, 300f, -120f, 316f, -190f, 322f, -254f, 322f, -330f);
            Way(13f, tower, 300f, -120f, 310f, -30f, 306f, 58f, 300f, 181f);

            int deck = b.Concrete(0xBFBCB2), pale = b.Paint(0xC9CDCE);
            // Nanpu and Yangpu, high enough for the ships
            b.BridgeOver(river, 13f, -268f, WIDE, 16f, 7f, deck, pale, CityBridge.Hanging);
            b.BridgeOver(river, 230f, 236f, WIDE, 16f, 7f, deck, pale, CityBridge.Hanging);
            b.BridgeOver(creek, -58f, 110f, HALF, 15f, 1f, deck, b.Paint(0x5E6C74));
            b.BridgeOver(creek, -150f, 134f, HALF, 14f, 1.4f, deck, stone);
            b.BridgeOver(creek, -250f, 155f, HALF, 14f, 1.4f, deck, stone);
            Way(14f, null, -250f, 116f, -250f, 136f);
            Way(14f, null, -150f, 94f, -150f, 115f);
            Way(14f, null, 230f, 174f, 234f, 187f);
            IronBridge(b, creek, -58f, 110f);
            b.Quays(creek, HALF, stone, 0.02f, 0.872f);
            b.Quays(river, WIDE, stone);
            b.BoatRamp(river, -2f, -116f, WIDE, -1f, stone, CityVehicleType.AttackBoat);
            b.BoatRamp(river, 0f, -46f, WIDE, 1f, stone, CityVehicleType.AttackBoat);
            b.BoatRamp(river, 110f, 196f, WIDE, -1f, stone);
            b.BoatRamp(river, 1f, -160f, WIDE, 1f, stone);

            int people = b.Point("People's Square", -236f, -2f, 0, 12f);
            int shopping = b.Point("Nanjing Road", -150f, 30f, -1, 11f);
            int banks = b.Point("The Bund", -62f, -14f, -1, 10f, 18f, 80f);
            int garden = b.Point("Yu Garden", -86f, -118f, -1, 8f, 20f);
            int french = b.Point("French Concession", -284f, -164f, -1, 11f);
            int nanpu = b.Point("Nanpu", -100f, -266f, -1, 11f);
            int hongkou = b.Point("Hongkou", -150f, 238f, -1, 11f);
            int north = b.Point("North Bund", 46f, 258f, -1, 11f);
            int pearl = b.Point("Lujiazui", RING_X, RING_Z, -1, 15f, 24f, 90f);
            int shore = b.Point("Riverside", 64f, -140f, -1, 10f);
            int docks = b.Point("Shipyard", 160f, -262f, -1, 11f);
            int avenue = b.Point("Century Avenue", 300f, -120f, 1, 13f, 18f, 80f);
            b.Link(people, shopping, people, french, shopping, banks, shopping, garden, shopping, hongkou, banks, garden, banks, north, french, garden, french, nanpu, garden, nanpu, hongkou, north, north, pearl, nanpu, docks, docks, shore, docks, avenue, shore, pearl, pearl, avenue, shore, avenue);
            b.LinkByWater(banks, shore, banks, pearl, north, shore);

            // The banks along the river
            Bank(b, -88f, 42f, 16f, 19f, 24f, 2);
            Bank(b, -88f, 59f, 14f, 19f, 20f, 3);
            Bank(b, -88f, 1f, 18f, 19f, 20f, 1);
            Bank(b, -88f, -27f, 32f, 20f, 16f, 0);
            Bank(b, -88f, -88f, 20f, 18f, 16f, 4);
            Heroes(b, -42f, 66f, stone);
            b.Statue(-50f, 24f, 270f, 6f, stone, b.Paint(0x5B4A38));
            Museum(b, -276f, -20f, stone);
            Theatre(b, -272f, 66f);
            YuGarden(b, stone);
            Cathedral(b, -256f, -208f);
            b.Pagoda(-172f, -293f, 90f, 10f, 6, b.Paint(0x9C3A2C), b.RoofTiles(0x5A5652), b.Plaster(0xE0B45C));
            b.Screens(-130f, 48f, 180f, 14f, 30f, "SHANGHAI", "TEA", "CINEMA", "JADE");
            b.Screens(-190f, 48f, 180f, 15f, 34f, "WELCOME", "NOODLES", "SILK", "MUSIC");

            PearlTower(b, 106f, 74f);
            TwistedTower(b, 168f, -92f);
            BottleOpener(b, 214f, -94f);
            b.Skyscraper(180f, -36f, 25f, 25f, 104f, b.Windows(0xB9C0C2, 0x4A626E), b.Paint(0x98A4AA), 4, 18f);
            b.Skyscraper(94f, -36f, 18f, 24f, 74f, b.Glass(0xC9A04A, 0xE0C27A), b.Paint(0xD9B060), 1);
            b.Skyscraper(214f, 110f, 22f, 22f, 86f, b.Glass(0x7FA3AE), b.Paint(0xB9C3C6), 2);
            b.Skyscraper(276f, 110f, 20f, 26f, 98f, b.Glass(0x54717F), b.Paint(0x8E9AA0), 1);
            b.Skyscraper(278f, -14f, 20f, 20f, 76f, b.Glass(0x9FBFCB, 0xD3DDE0), b.Paint(0xDDE3E5), 2);
            Ring(b, stone);
            b.HarborCrane(106f, -296f, 250f, 0xC8502E);
            b.Ship(128f, 250f, 65f, 46f, 0xE8E4DA, false);
            b.SailBoat(18f, -214f, 20f, 0xA8432F);
            b.SailBoat(-14f, 50f, 200f, 0xA8432F);
            b.Market(-136f, -66f - 84f, 90f, 1, 1, 0xC8372C, 0xE9B52E);

            b.Vehicles(people, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(avenue, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(french, CityVehicleType.Jeep);
            b.Vehicles(shopping, CityVehicleType.Apc);
            b.Vehicles(banks, CityVehicleType.ArmedJeep);
            b.Vehicles(nanpu, CityVehicleType.Tank);
            b.Vehicles(hongkou, CityVehicleType.Quad);
            b.Vehicles(north, CityVehicleType.Apc);
            b.Vehicles(shore, CityVehicleType.ArmedJeep);
            b.Vehicles(docks, CityVehicleType.Tank);
            b.VehicleAt(CityVehicleType.TransportHelicopter, -306f, 50f, 90f);
            b.VehicleAt(CityVehicleType.TransportHelicopter, 272f, -160f, 0f);
            b.Turret(CityTurretType.MachineGun, -48f, -40f, 90f);
            b.Turret(CityTurretType.AntiTank, -46f, 6f, 90f);
            b.Turret(CityTurretType.MachineGun, 54f, -96f, 270f);
            b.Turret(CityTurretType.AntiAir, -240f, 50f, 90f);
            b.Turret(CityTurretType.AntiAir, 280f, -138f, 300f);
            b.Turret(CityTurretType.AntiTank, 246f, -70f, 310f);
            b.Metro(-196f, 40f, 90f, "METRO");
            b.Metro(-234f, -44f, 0f, "METRO");
            b.Metro(181f, -17f, 130f, "METRO");

            b.Avenue(concession, CityTree.Plane, 12f, 2.6f, 1f);
            b.Avenue(century, CityTree.Round, 14f, 3f, 1f);
            b.Avenue(riverside, CityTree.Round, 20f, 3f, 0.8f);
            b.Avenue(nanjing, CityTree.Round, 22f, 2.6f, 0.7f);
            b.Bus(-180f, -58f, 90f, 0xC8372C);
            b.Bus(260f, -74f, 140f, 0x2F6FB5);
            b.Life(grass, CityTree.Round, 0.22f, new[] { 0x2F7FB5, 0xE4E6E6, 0x26282B, 0xB9BEC2, 0x3F8A74, 0x8C2F2B, 0xE9B52E }, b.Kiosk, b.FoodCart, b.Planter, b.Bicycles);
            b.Scatter(150, -272f, 66f, 60f, 6f, (x, z) => b.Tree(b.Random.Chance(0.3f) ? CityTree.Blossom : CityTree.Round, x, z, 1f), (x, z) => InPark(x, z) && creek.Distance(x, z) > HALF + 6f);
            b.Scatter(40, -108f, -118f, 46f, 7f, (x, z) => b.Tree(b.Random.Chance(0.5f) ? CityTree.Blossom : CityTree.Pine, x, z, 0.8f), (x, z) => InGarden(x, z) && Away(x, z, POND_X, POND_Z) > 19f);

            b.Map.Radius = 326f;
            b.Map.Sky = new CitySky { Sun = 0xFFE8C4, SunPitch = 36f, SunYaw = 60f, Sky = 0x8FB6D4, Fog = 0xD0D6DA, FogDensity = 0.0013f };
            b.Map.Eye = new V3(-74f, 40f, -84f);
            b.Map.Target = new V3(120f, 48f, 50f);
            return b.Finish();
        }

        /// <summary>
        /// The two curved trusses of the Waibaidu bridge
        /// </summary>
        private static void IronBridge(CityBuilder b, CityRiver creek, float x, float z)
        {
            int steel = b.Paint(0x5E6C74);
            float t = creek.Closest(x, z);
            V3 from = creek.Beside(t, HALF + 5f), to = creek.Beside(t, -HALF - 5f);
            float yaw = CityBuilder.Direction(from.X, from.Z, to.X, to.Z), length = (to - from).Length;
            b.At((from.X + to.X) / 2f, 5f, (from.Z + to.Z) / 2f, yaw, () =>
            {
                const int PARTS = 8;
                V3 Low(int i, float side) => new V3(side, 0.6f + 0.8f * CityMath.Sin(180f * i / PARTS), -length / 2f + length * i / PARTS);
                V3 High(int i, float side) => Low(i, side) + new V3(0f, 1.4f + 4.6f * CityMath.Sin(180f * i / PARTS), 0f);
                foreach (float side in new[] { -8f, 8f })
                {
                    for (int i = 0; i < PARTS; i++)
                    {
                        b.Beam(High(i, side), High(i + 1, side), 0.5f, 0.5f, steel);
                        b.Beam(Low(i, side), Low(i + 1, side), 0.5f, 0.5f, steel, false);
                        b.Beam(i % 2 == 0 ? Low(i, side) : High(i, side), i % 2 == 0 ? High(i + 1, side) : Low(i + 1, side), 0.25f, 0.25f, steel, false);
                        if (i > 0)
                            b.Beam(Low(i, side), High(i, side), 0.35f, 0.35f, steel);
                    }
                }
                for (int i = 3; i <= 5; i++)
                    b.Beam(High(i, -8f), High(i, 8f), 0.35f, 0.35f, steel, false);
            });
        }

        /// <summary>
        /// A bank or hotel of the Bund that looks at the river
        /// </summary>
        /// <param name="kind">0 with a dome, 1 with a clock tower, 2 with a green pyramid, 3 with a Chinese roof, 4 with two small towers</param>
        private static void Bank(CityBuilder b, float x, float z, float width, float depth, float height, int kind)
        {
            int color = kind == 3 ? 0xC4B598 : kind == 2 ? 0xB9AD98 : 0xCDC2AA, windows = b.Windows(color, 0x3E4A50);
            int wall = kind == 3 ? b.Stone(0xC4B598) : kind == 2 ? b.Stone(0xB9AD98) : b.Stone(0xCDC2AA), trim = b.Paint(0xDCD4C0), pane = b.Paint(0x35424A), copper = b.Paint(0x5F9482), gold = b.Paint(0xD9A93A), dark = b.Paint(0x4A4540);
            b.Landmark(x, z, 270f, width, depth, () =>
            {
                b.Hall(0f, -1f, 0f, width, height + 1f, depth, windows, trim);
                float front = -depth / 2f;
                foreach (float level in new[] { 4.6f, height - 1.2f })
                    b.Slab(0f, level, front, width + 0.6f, 0.7f, 0.7f, trim, false);
                // A row of columns above the ground floor
                int count = (int)(width / 3.6f);
                for (int i = 0; i <= count; i++)
                    b.Cylinder(-width / 2f + 0.8f + (width - 1.6f) * i / count, 5.3f, front - 0.35f, 0.42f, height - 6.5f, trim, 8, false);
                foreach (float side in new[] { -1f, 1f })
                    b.Box(side * (width / 2f - 1.4f), height, front + 1.4f, 2.2f, 1.6f, 2.2f, wall, trim);
                switch (kind)
                {
                    case 0:
                        b.Cylinder(0f, height, 0f, 6.4f, 4.6f, wall, 16);
                        for (int i = 0; i < 12; i++)
                            b.Cylinder(CityMath.Sin(i * 30f) * 6.6f, height, CityMath.Cos(i * 30f) * 6.6f, 0.35f, 4.4f, trim, 6, false);
                        b.Cylinder(0f, height + 4.4f, 0f, 7.1f, 0.7f, trim, 16, false);
                        b.Dome(0f, height + 5f, 0f, 6.3f, 6.2f, wall, 18);
                        b.Cylinder(0f, height + 11f, 0f, 0.9f, 1.8f, trim, 8, false);
                        b.Taper(0f, height + 12.8f, 0f, 1.6f, 1.6f, 2.4f, 0.1f, 0.1f, gold, -1, 0f, false);
                        b.Gable(0f, height, front + 1.2f, 11f, 2.4f, 2.4f, trim, trim, 0f, false);
                        break;
                    case 1:
                        b.Box(0f, height, 0f, 9f, 11f, 9f, wall, trim);
                        for (int face = 0; face < 4; face++)
                            b.At(0f, height, 0f, face * 90f, () =>
                            {
                                b.Disc(0f, 6.8f, -4.55f, 2.9f, dark, 20);
                                b.Disc(0f, 6.8f, -4.6f, 2.5f, trim, 20);
                                b.Slab(0f, 6.8f, -4.62f, 0.2f, 2f, 0.05f, dark);
                                b.Slab(0.6f, 6.7f, -4.62f, 1.3f, 0.2f, 0.05f, dark);
                            });
                        b.Box(0f, height + 11f, 0f, 7f, 5f, 7f, wall, trim);
                        b.Box(0f, height + 16f, 0f, 4.8f, 3f, 4.8f, wall, trim);
                        b.Taper(0f, height + 19f, 0f, 4f, 4f, 3.4f, 0.2f, 0.2f, copper, -1, 0f, false);
                        break;
                    case 2:
                        b.Box(0f, height, -1f, 12f, 3f, 12f, wall, trim);
                        b.Taper(0f, height + 3f, -1f, 12f, 12f, 14f, 1.2f, 1.2f, copper);
                        b.Cylinder(0f, height + 17f, -1f, 0.3f, 3f, gold, 6, false);
                        break;
                    case 3:
                        b.Box(0f, height, 0f, 11f, 5f, 12f, wall, trim);
                        b.At(0f, height + 5f, 0f, 90f, () => b.TempleRoof(0f, 15f, 14f, 5f, b.RoofTiles(0x3F7F8C), trim));
                        break;
                    default:
                        foreach (float side in new[] { -1f, 1f })
                        {
                            b.Cylinder(side * (width / 2f - 3f), height, front + 3.4f, 2f, 4f, trim, 10);
                            b.Dome(side * (width / 2f - 3f), height + 4f, front + 3.4f, 2.3f, 2.4f, copper, 10, false);
                        }
                        break;
                }
                // Flags and the large door
                b.Slab(0f, 0f, front, 4.4f, 4.4f, 0.3f, dark, true, false);
                if (kind != 4)
                    foreach (float side in new[] { -3.4f, 3.4f })
                        b.Slab(side, 1f, front, 1.5f, 2.8f, 0.12f, pane);
            });
        }

        private static void Heroes(CityBuilder b, float x, float z, int stone)
        {
            int granite = b.Stone(0xC4BEB2);
            b.Landmark(x, z, 0f, 9f, 9f, () =>
            {
                b.Box(0f, -1f, 0f, 9f, 1.5f, 9f, stone);
                for (int i = 0; i < 3; i++)
                {
                    float a = i * 120f;
                    b.Beam(new V3(CityMath.Sin(a) * 2.6f, 0.3f, CityMath.Cos(a) * 2.6f), new V3(CityMath.Sin(a) * 0.8f, 21f, CityMath.Cos(a) * 0.8f), 1.3f, 1.3f, granite);
                }
            });
        }

        /// <summary>
        /// The museum like an old bronze pot: square below, round above, with four handles
        /// </summary>
        private static void Museum(CityBuilder b, float x, float z, int stone)
        {
            int wall = b.Stone(0xCDB58C), trim = b.Paint(0xDAC69E);
            b.Landmark(x, z, 90f, 32f, 34f, () =>
            {
                b.Hall(0f, -1f, 0f, 30f, 11f, 30f, wall);
                b.Slab(0f, 8.8f, -15f, 30.6f, 1f, 0.4f, trim, false);
                b.Round(0f, 10f, 0f, 28, wall, true, 12.4f, 0f, 14.4f, 4.4f);
                b.Round(0f, 14.4f, 0f, 28, trim, false, 14.8f, 0f, 14.8f, 1f, 11f, 2f, 0f, 3.2f);
                for (int i = 0; i < 4; i++)
                    b.At(0f, 11f, 0f, i * 90f, () => b.Arch(0f, 3f, -13.4f, 4.2f, 5.4f, 1f, 1.6f, wall, 0f, 12, false));
            });
        }

        /// <summary>
        /// The theater made of glass, below a roof that curves up
        /// </summary>
        private static void Theatre(CityBuilder b, float x, float z)
        {
            int glass = b.Glass(0x8FB0BC), white = b.Paint(0xEDEFEE), under = b.Paint(0xC9CDCE);
            b.Landmark(x, z, 180f, 38f, 26f, () =>
            {
                b.Hall(0f, -1f, 0f, 32f, 12f, 20f, glass, white);
                const int PARTS = 14;
                V3 On(int i, float end, float up)
                {
                    float s = i / (float)PARTS * 2f - 1f;
                    return new V3(s * 22f, 12.4f + 6.5f * s * s + up, end * (12f + 2f * s * s));
                }
                for (int i = 0; i < PARTS; i++)
                {
                    b.Panel(On(i, -1f, 1.2f), On(i, 1f, 1.2f), On(i + 1, 1f, 1.2f), On(i + 1, -1f, 1.2f), white);
                    b.Panel(On(i, -1f, 0f), On(i + 1, -1f, 0f), On(i + 1, 1f, 0f), On(i, 1f, 0f), under);
                    b.Panel(On(i, -1f, 0f), On(i, -1f, 1.2f), On(i + 1, -1f, 1.2f), On(i + 1, -1f, 0f), white);
                    b.Panel(On(i + 1, 1f, 0f), On(i + 1, 1f, 1.2f), On(i, 1f, 1.2f), On(i, 1f, 0f), white);
                }
                b.Panel(On(0, 1f, 0f), On(0, 1f, 1.2f), On(0, -1f, 1.2f), On(0, -1f, 0f), white);
                b.Panel(On(PARTS, -1f, 0f), On(PARTS, -1f, 1.2f), On(PARTS, 1f, 1.2f), On(PARTS, 1f, 0f), white);
                foreach (float side in new[] { -1f, 1f })
                    foreach (float end in new[] { -8f, 8f })
                        b.Cylinder(side * 18.4f, -1f, end, 0.4f, 17.6f, white, 8);
            });
        }

        /// <summary>
        /// Gray roofs with corners that point up, red wood, a round pond and the bridge with nine turns
        /// </summary>
        private static void YuGarden(CityBuilder b, int stone)
        {
            int red = b.Paint(0x9C3428), white = b.Plaster(0xEDE6D6), tiles = b.RoofTiles(0x55524E), ridge = b.Paint(0x3E3C3A), water = b.Paint(0x5F8F86), gold = b.Paint(0xD9A93A), planks = b.Planks(0x8A5A3C), rock = b.Stone(0xA8A296);
            float ground = 5f;
            b.Cylinder(POND_X, 3f, POND_Z, 16.6f, 1.1f, water, 28, false);
            b.Reserve(POND_X, POND_Z, 34f, 34f);
            for (int i = 0; i < 28; i++)
            {
                float a = i * 360f / 28f;
                if (Math.Abs(CityMath.Cos(a)) < 0.2f)
                    continue;
                b.At(POND_X + CityMath.Sin(a) * 17f, ground, POND_Z + CityMath.Cos(a) * 17f, a, () => b.Box(0f, -2f, 0f, 3.9f, 2.5f, 1f, stone));
            }
            // The tea house in the middle
            b.At(POND_X, ground, POND_Z, 0f, () =>
            {
                b.Box(0f, -2f, 0f, 12.4f, 2.4f, 11f, stone);
                TeaHouse(b, 0.4f, 9f, 8f, 4f, 2, red, white, tiles, ridge, gold);
            });
            // Nine turns against bad spirits, which only go straight on
            foreach (float side in new[] { -1f, 1f })
            {
                V3 last = new V3(POND_X + side * 18.4f, ground + 0.1f, POND_Z);
                for (int i = 1; i <= 4; i++)
                {
                    V3 next = new V3(POND_X + side * (18.4f - i * 3.2f), ground + 0.35f, POND_Z + (i == 4 ? 0f : i % 2 == 0 ? -2.2f : 2.2f));
                    b.Beam(last, next, 2.6f, 0.5f, planks, true, true);
                    b.Cylinder(next.X, 2.4f, next.Z, 1.3f, ground + 0.34f - 2.4f, planks, 8);
                    last = next;
                }
            }
            // Halls with shops around it
            foreach (var hall in new[] { new V3(-116f, 32f, -87f), new V3(-116f, 32f, -151f) })
                b.Landmark(hall.X, hall.Z, hall.Z > POND_Z ? 0f : 180f, hall.Y + 2f, 15f, () =>
                {
                    b.Hall(0f, -1f, 0f, hall.Y, 9f, 11f, white);
                    for (float along = -hall.Y / 2f + 0.5f; along <= hall.Y / 2f; along += 4.4f)
                        b.Box(along, 0f, -6.6f, 0.45f, 4.2f, 0.45f, red);
                    b.Slab(0f, 3.5f, -5.5f, hall.Y, 0.7f, 0.2f, red, false);
                    for (int i = -3; i <= 3; i++)
                    {
                        b.Slab(i * 4.4f + 0.4f, 4.8f, -5.5f, 3f, 2.4f, 0.15f, red);
                        b.Cylinder(i * 4.4f + 2.2f, 2.9f, -6.6f, 0.35f, 0.8f, gold, 8, false);
                    }
                    b.Taper(0f, 4.2f, -6.5f, hall.Y + 1.6f, 2.8f, 0.9f, hall.Y + 0.6f, 1.2f, tiles, -1, 0f, false, 0f, 0.8f);
                    Roof(b, 8f, hall.Y, 11f, 4.6f, tiles, ridge);
                });
            // The gate to the street in the east
            b.At(-79f, b.Height(-79f, -140f), -140f, 90f, () =>
            {
                foreach (float side in new[] { -4.6f, 4.6f })
                {
                    b.Box(side, -0.5f, 0f, 1f, 7.5f, 1f, red);
                    b.Box(side, -0.5f, 0f, 1.8f, 1.4f, 2.4f, stone);
                }
                b.Box(0f, 5f, 0f, 10.4f, 1.2f, 0.7f, red);
                b.At(0f, 7f, 0f, 0f, () => b.TempleRoof(0f, 12.4f, 4f, 2.4f, tiles, ridge, 0.6f));
                b.Sign("YU GARDEN", 0f, 5.3f, -0.38f, 0f, 0.75f, gold, 0.06f);
            });
            b.KeepClear(-79f, -140f, 12f, 9f);
            // Strange rocks
            foreach (var spot in new[] { new V3(-98f, 1.7f, -133f), new V3(-134f, 2f, -104f), new V3(-135f, 1.5f, -132f) })
            {
                b.Boulder(spot.X, spot.Z, spot.Y, rock);
                b.Boulder(spot.X + 1.4f, spot.Z + 1f, spot.Y * 0.7f, rock);
            }
        }

        private static void TeaHouse(CityBuilder b, float y, float width, float depth, float height, int floors, int red, int white, int tiles, int ridge, int gold)
        {
            b.Hall(0f, y, 0f, width, height * floors, depth, white);
            for (int floor = 0; floor < floors; floor++)
            {
                for (int face = 0; face < 4; face++)
                {
                    float length = face % 2 == 0 ? width : depth, away = (face % 2 == 0 ? depth : width) / 2f;
                    b.At(0f, y + floor * height, 0f, face * 90f, () =>
                    {
                        b.Slab(0f, height - 0.9f, -away, length, 0.7f, 0.25f, red, false);
                        foreach (float side in new[] { -1f, 1f })
                            b.Slab(side * (length / 2f - 0.2f), 0f, -away, 0.45f, height, 0.25f, red);
                        for (float along = -length / 2f + 1.5f; along < length / 2f - 1f; along += 1.5f)
                            if (floor > 0 || Math.Abs(along) > 1.6f)
                                b.Slab(along, 1f, -away, 1f, 1.9f, 0.12f, red);
                        if (floor == 0)
                            b.Taper(0f, height - 0.5f, -away - 0.7f, length + 2.6f, 1.8f, 0.8f, length, 0.3f, tiles, -1, 0f, false, 0f, 0.7f);
                    });
                }
            }
            Roof(b, y + height * floors, width, depth, 4f, tiles, ridge);
            b.Round(0f, y + height * floors + 4f, 0f, 8, gold, false, 0.4f, 0f, 0.6f, 0.6f, 0.1f, 1.6f);
        }

        private static void Roof(CityBuilder b, float y, float width, float depth, float height, int tiles, int ridge)
        {
            b.At(0f, y, 0f, 0f, () => b.TempleRoof(0.3f, width + 3.4f, depth + 3.4f, height, tiles, ridge, 0.6f));
            foreach (float side in new[] { -1f, 1f })
                foreach (float end in new[] { -1f, 1f })
                    b.Beam(new V3(side * (width / 2f - 0.5f), y + 1.5f, end * (depth / 2f - 0.4f)), new V3(side * (width / 2f + 2.4f), y + 0.9f, end * (depth / 2f + 2.4f)), 0.4f, 0.35f, ridge, false);
        }

        /// <summary>
        /// The red cathedral with its two sharp towers
        /// </summary>
        private static void Cathedral(CityBuilder b, float x, float z)
        {
            int brick = b.Brick(0xA04E3A, 0xD0BEA6), trim = b.Paint(0xDCD4C0), slate = b.Paint(0x59646A), pane = b.Paint(0x35505E), gold = b.Paint(0xD9A93A);
            b.Landmark(x, z, 0f, 28f, 40f, () =>
            {
                b.Hall(0f, -1f, 3f, 13f, 13f, 30f, brick);
                b.Gable(0f, 12f, 3f, 14f, 30.6f, 6.5f, slate, brick, 90f);
                foreach (float side in new[] { -1f, 1f })
                {
                    float at = side * 9.8f;
                    b.Box(at, -1f, -11f, 6.2f, 23f, 6.2f, brick, trim);
                    b.Taper(at, 22f, -11f, 6.4f, 6.4f, 15f, 0.15f, 0.15f, slate);
                    b.Cross(at, 37f, -11f, 2.2f, gold);
                    b.Box(side * 8.8f, -1f, 6f, 4.4f, 7f, 20f, brick);
                    b.Taper(side * 8.8f, 6f, 6f, 5f, 20.6f, 2f, 1f, 20f, slate, -1, 0f, true, -side * 2f);
                    foreach (float level in new[] { 7f, 14f })
                    {
                        b.Slab(at, level, -14.1f, 1.3f, 4f, 0.1f, pane);
                        b.Slab(at, level - 1f, -14.1f, 6.6f, 0.4f, 0.4f, trim, false);
                    }
                    for (int i = 0; i < 4; i++)
                        b.Taper(at + (i % 2 == 0 ? -2.7f : 2.7f), 22f, -11f + (i < 2 ? -2.7f : 2.7f), 0.9f, 0.9f, 4f, 0.1f, 0.1f, trim, -1, 0f, false);
                }
                b.Disc(0f, 9.2f, -12.1f, 2.5f, trim, 20);
                b.Disc(0f, 9.2f, -12.16f, 2.1f, pane, 20);
                b.Arch(0f, 3.4f, -12.1f, 1.9f, 2.4f, 0.5f, 0.4f, trim, 0f, 10, false);
            });
        }

        /// <summary>
        /// The Oriental Pearl: balls on three columns
        /// </summary>
        private static void PearlTower(CityBuilder b, float x, float z)
        {
            int concrete = b.Concrete(0xD6D2CC), ball = b.Paint(0xB04868), light = b.Paint(0xCF7A94), steel = b.Paint(0xC9CDCE), glass = b.Glass(0x7FA3AE), red = b.Paint(0xC0392B);
            void Ball(float y, float radius)
            {
                var profile = new float[26];
                for (int i = 0; i < 13; i++)
                {
                    profile[i * 2] = radius * CityMath.Sin(i * 15f);
                    profile[i * 2 + 1] = radius - radius * CityMath.Cos(i * 15f);
                }
                b.Round(0f, y - radius, 0f, 24, ball, true, profile);
                foreach (float band in new[] { -0.3f, 0f, 0.3f })
                {
                    float at = radius * (float)Math.Sqrt(1f - band * band) + 0.08f;
                    b.Round(0f, y + radius * band - radius * 0.05f, 0f, 24, band == 0f ? steel : light, false, at, 0f, at, radius * 0.1f);
                }
            }
            b.Landmark(x, z, 0f, 27f, 27f, () =>
            {
                b.Cylinder(0f, -1f, 0f, 11f, 5.4f, glass, 24);
                b.Cylinder(0f, 4.4f, 0f, 12f, 0.8f, steel, 24);
                for (int i = 0; i < 3; i++)
                {
                    float a = 30f + i * 120f, c = a + 60f;
                    b.Cylinder(CityMath.Sin(a) * 4.6f, 4f, CityMath.Cos(a) * 4.6f, 1.9f, 104f, concrete, 12);
                    b.Beam(new V3(CityMath.Sin(c) * 15f, -1f, CityMath.Cos(c) * 15f), new V3(CityMath.Sin(c) * 5f, 34f, CityMath.Cos(c) * 5f), 2f, 2f, concrete);
                }
                Ball(40f, 11.5f);
                foreach (float level in new[] { 58f, 68f, 78f, 88f })
                    b.Round(0f, level, 0f, 14, light, false, 1.2f, 0f, 2.6f, 1.4f, 2.6f, 2.8f, 1.2f, 4.2f);
                Ball(104f, 9f);
                b.Cylinder(0f, 112f, 0f, 2.2f, 16f, concrete, 12);
                Ball(129f, 3.6f);
                b.Cylinder(0f, 132f, 0f, 0.9f, 14f, steel, 8, false);
                b.Cylinder(0f, 146f, 0f, 0.5f, 14f, red, 8, false);
                b.Cylinder(0f, 160f, 0f, 0.25f, 10f, steel, 6, false);
            });
        }

        /// <summary>
        /// The Shanghai Tower turns while it gets thinner
        /// </summary>
        private static void TwistedTower(CityBuilder b, float x, float z)
        {
            int glass = b.Glass(0x9FBFCB, 0xD3DDE0), dark = b.Glass(0x54717F), steel = b.Paint(0xC9CDCE);
            b.Landmark(x, z, 0f, 36f, 40f, () =>
            {
                const int SIDES = 24, LEVELS = 30;
                const float HEIGHT = 152f;
                V3 On(int side, int level)
                {
                    float t = level / (float)LEVELS, a = 360f * side / SIDES, notch = side % SIDES == 0 ? 0.84f : 1f;
                    float r = 15f * (1f - 0.46f * t) * (1f + 0.08f * CityMath.Cos(a * 3f)) * notch, turn = a + 120f * t;
                    float y = HEIGHT * t + (level == LEVELS ? 9f * side / SIDES : 0f);
                    return new V3(CityMath.Sin(turn) * r, y, CityMath.Cos(turn) * r);
                }
                for (int level = 0; level < LEVELS; level++)
                    for (int side = 0; side < SIDES; side++)
                        b.Panel(On(side + 1, level), On(side + 1, level + 1), On(side, level + 1), On(side, level), side == 0 || side == SIDES - 1 || level % 6 == 5 ? dark : glass);
                for (int side = 0; side < SIDES; side++)
                    b.Panel(On(side, LEVELS), On(side + 1, LEVELS), new V3(0f, HEIGHT - 5f, 0f), new V3(0f, HEIGHT - 5f, 0f), steel);
                for (int part = 0; part < 10; part++)
                {
                    float t = (part + 0.5f) / 10f, size = 15f * (1f - 0.46f * t);
                    foreach (float turn in new[] { 0f, 45f })
                        b.At(0f, HEIGHT * part / 10f, 0f, 120f * t + turn, () => b.Solid(0f, 0f, 0f, size * 1.45f, HEIGHT / 10f, size * 1.45f));
                }
                // The entrance hall in front of it
                b.Hall(0f, -1f, 18f, 30f, 9f, 9f, dark, steel);
            });
        }

        /// <summary>
        /// The World Financial Center with the opening at its top
        /// </summary>
        private static void BottleOpener(CityBuilder b, float x, float z)
        {
            int glass = b.Glass(0x6F94A6), steel = b.Paint(0xB9C3C6);
            b.Landmark(x, z, 45f, 28f, 28f, () =>
            {
                b.Hall(0f, -1f, 0f, 25f, 64f, 25f, glass);
                b.Taper(0f, 63f, 0f, 25f, 25f, 45f, 25f, 11f, glass);
                foreach (float side in new[] { -1f, 1f })
                    b.Taper(side * 9.6f, 108f, 0f, 5.8f, 11f, 15f, 3f, 8f, glass, -1, 0f, true, side * 1.4f);
                b.Taper(0f, 123f, 0f, 25f, 8f, 6f, 25f, 6.4f, glass, steel);
                b.Box(0f, 122.6f, 0f, 19f, 0.5f, 7.6f, steel, -1, 0f, false);
                b.Box(0f, 108f, 0f, 14f, 0.4f, 10f, steel, -1, 0f, false);
            });
        }

        /// <summary>
        /// The round walkway above the crossing
        /// </summary>
        private static void Ring(CityBuilder b, int stone)
        {
            int white = b.Paint(0xDDE3E5), glass = b.Paint(0x8FB0BC), concrete = b.Concrete(0xBFBCB2);
            const int PARTS = 36;
            float ground = b.Height(RING_X, RING_Z);
            b.At(RING_X, ground, RING_Z, 0f, () =>
            {
                V3 On(float angle, float radius, float y) => new V3(CityMath.Sin(angle) * radius, y, CityMath.Cos(angle) * radius);
                foreach (int part in new[] { 4, 10, 16, 22, 29, 33 })
                {
                    V3 spot = On(part * 10f + 2f, RING, 0f);
                    b.Cylinder(spot.X, -1f, spot.Z, 0.8f, RING_UP + 0.6f, concrete, 10);
                    b.KeepClear(RING_X + spot.X, RING_Z + spot.Z, 1f, 1f);
                }
                for (int i = 0; i < PARTS; i++)
                {
                    float a = i * 10f, c = a + 10f;
                    b.Beam(On(a, RING, RING_UP), On(c, RING, RING_UP), 5f, 0.6f, concrete, true, true);
                    foreach (float side in new[] { -2.4f, 2.4f })
                    {
                        // The stairs come in from outside
                        if (side > 0f && (i == 34 || i == 16))
                            continue;
                        b.Beam(On(a, RING + side, RING_UP + 1f), On(c, RING + side, RING_UP + 1f), 0.14f, 0.14f, white, false);
                        b.Beam(On(a, RING + side, RING_UP + 0.45f), On(c, RING + side, RING_UP + 0.45f), 0.08f, 0.8f, glass);
                    }
                }
                foreach (float angle in new[] { 345f, 165f })
                {
                    V3 top = On(angle, RING + 1.6f, RING_UP), foot = On(angle, RING + 16f, 0f);
                    b.Beam(top, foot, 3.6f, 0.5f, concrete, true, true);
                    b.KeepClear(RING_X + (top.X + foot.X) / 2f, RING_Z + (top.Z + foot.Z) / 2f, 4.6f, 20f, angle);
                }
            });
        }
    }
}

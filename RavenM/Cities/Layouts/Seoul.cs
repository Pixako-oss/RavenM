using System;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Seoul from the palace below the mountain in the north to the towers behind the Han River in the south. The hill with the tower lies in the middle.
    /// </summary>
    public static class Seoul
    {
        private static readonly float[] HAN = { -470f, -160f, -300f, -190f, -150f, -212f, 0f, -216f, 150f, -208f, 300f, -214f, 470f, -226f };
        private static readonly float[] STREAM = { -44f, 46f, 40f, 50f, 130f, 52f, 220f, 54f, 340f, 48f, 470f, 48f };

        private const float HALF = 28f, NARROW = 7.5f, BED = 1.7f;
        private const float HILL_X = 42f, HILL_Z = -76f, PALACE_X = -60f, PALACE_Z = 232f, GATE_X = -104f, GATE_Z = -34f;

        public static CityMap Build()
        {
            var b = new CityBuilder("seoul", "Seoul", 1394);
            b.Grows(CityTree.Round, CityTree.Ginkgo, CityTree.Round, CityTree.Round);
            b.Grows(CityTree.Pine, CityTree.CloudPine, CityTree.CloudPine, CityTree.Pine);
            b.Meadow = new CityMeadow { Height = 0.3f, Flowers = new[] { 0xE58FB0, 0xF2EFE2 }, Blooming = 0.06f };
            int stone = b.Stone(0xBDB8AC), granite = b.Stone(0xD3CEC2), paving = b.Paving(0xB2AFA7), grass = b.Grass(0x6F9450, 0x587D40), asphalt = b.Asphalt, bed = b.Dirt(0x6A6455, 0x565144), white = b.Paint(0xEDEBE4), court = b.Dirt(0xCDBE9E, 0xBCAC8A), rock = b.Material(CityTexture.Rock, 0xA39C90, 0x857F74, 6f);
            var han = new CityRiver(HAN, 3);
            var stream = new CityRiver(STREAM, 3);
            float Away(float x, float z, float cx, float cz) => (float)Math.Sqrt((x - cx) * (x - cx) + (z - cz) * (z - cz));
            float Hill(float x, float z) => 1f - CityMath.Smooth(16f, 86f, Away(x, z, HILL_X, HILL_Z) + 8f * (CityMath.Fractal(x / 40f, z / 40f, 12, 2) - 0.5f));
            float Mountain(float x, float z) => CityMath.Smooth(300f, 384f, z + 14f * CityMath.Sin(x * 0.9f));
            bool InPalace(float x, float z) => Math.Abs(x - PALACE_X) < 56f && Math.Abs(z - PALACE_Z) < 62f;
            float Pond(float x, float z) => Math.Max(Math.Abs(x + 94f) - 13f, Math.Abs(z - 264f) - 14f);
            b.Landscape((x, z) =>
            {
                float land = 5f + CityMath.Fractal(x / 90f, z / 90f, 3, 2) * 0.5f + 32f * Hill(x, z);
                land += Mountain(x, z) * (26f + 34f * CityMath.Fractal(x / 70f, z / 70f, 8, 3)) + 6f * CityMath.Smooth(180f, 300f, z) * CityMath.Smooth(0f, 90f, x);
                land = CityMath.Lerp(-6f, land, CityBuilder.Bank(han, x, z, HALF));
                land = CityMath.Lerp(BED, land, CityBuilder.Bank(stream, x, z, NARROW));
                return CityMath.Lerp(-1.4f, land, CityMath.Smooth(-1f, 0.6f, Pond(x, z)));
            }, paving);
            b.Cover(bed, (x, z, h) => h < 1f);
            b.Cover(grass, (x, z, h) => Hill(x, z) > 0.03f || Mountain(x, z) > 0.03f);
            b.Cover(rock, (x, z, h) => Mountain(x, z) > 0.3f && CityMath.Fractal(x / 24f, z / 24f, 17, 3) > 0.5f);
            b.Cover(court, (x, z, h) => InPalace(x, z) && h > 0.5f);
            b.Cover(grass, (x, z, h) => Away(x, z, -84f, 36f) < 12f);
            // A strip of grass along the river
            b.Cover(grass, (x, z, h) => h > 1f && han.Distance(x, z) < HALF + 7f && han.Distance(x, z) > HALF + 2f);
            b.NoHouses = (x, z) => InPalace(x, z) || Hill(x, z) > 0.015f || Mountain(x, z) > 0.02f || han.Distance(x, z) < HALF + 8f || stream.Distance(x, z) < NARROW + 5f || Away(x, z, GATE_X, GATE_Z) < 20f
                || x > -140f && x < -74f && z > 12f && z < 60f || x > 196f && x < 300f && z > -58f && z < 12f || Away(x, z, 190f, 90f) < 20f;

            string[] signs = { "BBQ", "SOJU", "CAFE", "CHICKEN", "PC BANG", "HOTEL", "COSMETICS", "RAMYEON", "KARAOKE", "MART", "BANK", "TEA" };
            int[] shops = { b.Shops(0x3A3F48, 0xD0483A), b.Shops(0x4A4038, 0xE9B52E), b.Shops(0x2F4A52, 0x3F9A8C), b.Shops(0x6B5E52, 0x3E5F96) };
            var hanok = new CityStyle
            {
                Walls = new[] { b.Plaster(0xEFE9DA), b.Plaster(0xE6DCC6), b.Brick(0xB3A898, 0xDAD3C4) }, Shops = new[] { b.Shops(0x6B4A32, 0x8C6A48), b.Shops(0x5A4030, 0xB59A6E) }, Signs = new[] { "TEA", "HANOK", "SILK", "CERAMICS", "MAKGEOLLI" }, Roof = CityRoof.Hip, Roofs = new[] { b.RoofTiles(0x4E5458), b.RoofTiles(0x5A6064) },
                Trim = b.Paint(0x6B4A34), Accents = new[] { b.Paint(0x6B4A34), b.Paint(0x8A6244) }, Inside = b.Planks(0xC9A878), Window = CityWindow.Shutters, MinFloors = 1, MaxFloors = 2, MinWidth = 11f, MaxWidth = 16f, Sidewalk = 3.5f, Behind = 0.95f, Alleys = 0.45f, Tables = 0.25f,
            };
            var block = new CityStyle
            {
                Walls = new[] { b.Windows(0xC9C4B8), b.Brick(0xA0624A), b.Plaster(0xDAD3C4), b.Glass(0x6A8C9A), b.Windows(0xB8AFA2), b.Plaster(0xC9B8A4) }, Shops = shops, Signs = signs, Roofs = new[] { b.Concrete(0xA3A098), b.Paint(0x5F8A74) }, Trim = b.Paint(0xD6D3CA), Accents = new[] { b.Paint(0xC9C6BC), b.Paint(0x7A8C94) }, Inside = b.Plaster(0xE6E2D6),
                Window = CityWindow.Balconies, MinFloors = 4, MaxFloors = 8, MinWidth = 12f, MaxWidth = 19f, Sidewalk = 4.5f, Behind = 0.8f, Coolers = 0.5f, Banners = 0.6f, Tanks = 0.25f, Tables = 0.3f,
            };
            var tower = new CityStyle
            {
                Walls = new[] { b.Glass(0x5F8796), b.Glass(0x7FA3AE), b.Windows(0xD0CCC2), b.Glass(0x4A626E) }, Shops = shops, Signs = signs, Roofs = new[] { b.Concrete(0xA3A098) }, Trim = b.Paint(0xC9CDCE), Inside = b.Plaster(0xE0DED6), Window = CityWindow.Lines, MinFloors = 9, MaxFloors = 19, MinWidth = 16f, MaxWidth = 22f, Sidewalk = 5f, Behind = 0.5f, Others = new[] { block }, Mix = 0.4f,
            };
            block.Others = new[] { tower };
            block.Mix = 0.16f;
            b.Horizon(b.Grass(0x7B965E, 0x66824C), tower, 0.25f);
            b.NoDistantHouses = (x, z) => z > 300f;

            CityRoad Way(float width, CityStyle style, params float[] spots) => b.Road(width, style, asphalt, paving, spots);
            var sejong = Way(25f, tower, -60f, 164f, -60f, 76f);
            Way(20f, block, -60f, 76f, -62f, 16f, -82f, -6f);
            var yulgok = Way(15f, block, -340f, 148f, -200f, 156f, -116f, 160f, -60f, 160f, 22f, 158f, 110f, 152f, 190f, 142f, 340f, 150f);
            var jongno = Way(16f, block, -340f, 62f, -198f, 74f, -60f, 78f, 26f, 82f, 100f, 86f, 166f, 88f, 214f, 92f, 340f, 92f);
            Way(13f, block, -62f, 16f, 24f, 20f, 98f, 22f, 170f, 20f, 236f, 24f, 340f, 18f);
            Way(13f, block, 24f, 158f, 26f, 82f, 25f, 66f);
            Way(13f, block, 25f, 33f, 24f, 20f);
            Way(13f, block, 110f, 152f, 100f, 86f, 99f, 68f);
            Way(13f, block, 99f, 35f, 98f, 22f);
            Way(14f, block, 190f, 142f, 188f, 92f);
            Way(14f, block, 168f, 88f, 169f, 70f);
            Way(14f, block, 169f, 36f, 170f, 20f, 152f, -60f, 150f, -168f);
            Way(13f, block, 264f, 146f, 258f, 92f, 260f, 69f);
            Way(13f, block, 260f, 36f, 262f, 22f);
            Way(13f, block, 170f, 20f, 184f, -62f, 262f, -66f, 306f, -60f, 340f, -60f);
            Way(13f, block, 306f, 92f, 311f, 67f);
            Way(13f, block, 311f, 34f, 312f, 20f, 306f, -60f, 300f, -170f);
            Way(13f, block, 236f, -66f, 230f, -168f);
            Way(12f, block, 152f, -116f, 232f, -118f, 303f, -116f);
            // The old houses next to the palace
            Way(10f, hanok, 20f, 158f, 22f, 226f, 30f, 288f);
            Way(10f, hanok, 110f, 152f, 104f, 224f, 96f, 288f);
            Way(10f, hanok, 64f, 156f, 64f, 224f, 62f, 288f);
            Way(10f, hanok, 22f, 192f, 64f, 190f, 106f, 188f);
            Way(10f, hanok, 22f, 226f, 64f, 224f, 104f, 224f, 190f, 220f, 340f, 226f);
            Way(10f, hanok, 29f, 262f, 62f, 262f, 99f, 262f);
            Way(13f, block, 190f, 142f, 190f, 220f, 184f, 296f);
            Way(12f, block, 268f, 146f, 268f, 224f, 264f, 296f);
            // West
            Way(14f, block, -200f, 156f, -198f, 74f, -192f, -10f, -144f, -98f, -150f, -166f);
            Way(13f, block, -124f, 160f, -128f, 232f, -124f, 296f);
            Way(13f, block, -200f, 156f, -204f, 236f, -196f, 296f);
            Way(12f, block, -340f, 232f, -204f, 236f, -128f, 232f);
            Way(13f, block, -272f, 152f, -268f, 68f, -264f, -22f, -262f, -114f, -262f, -152f);
            Way(13f, block, -340f, -30f, -264f, -22f, -192f, -10f, -126f, -8f, -82f, -6f);
            Way(13f, block, -340f, -106f, -262f, -114f, -144f, -98f);
            // Around the old gate
            Way(13f, block, -82f, -6f, -80f, -36f, -90f, -62f, -144f, -98f);
            Way(12f, block, -126f, -8f, -130f, -38f, -120f, -60f, -104f, -72f);
            // Along the river
            Way(14f, block, -340f, -142f, -262f, -152f, -150f, -168f, -60f, -172f, 22f, -174f, 150f, -166f, 230f, -168f, 300f, -170f, 340f, -174f);
            var south = Way(16f, tower, -340f, -232f, -296f, -236f, -150f, -256f, 22f, -260f, 150f, -253f, 300f, -258f, 340f, -262f);
            var teheran = Way(18f, tower, -340f, -306f, -150f, -314f, 22f, -318f, 150f, -314f, 340f, -316f);
            foreach (float x in new[] { -296f, -150f, -64f, 22f, 90f, 150f, 218f, 300f })
                Way(13f, tower, x, b.Height(x, -250f) > 0f ? -256f : -250f, x, -314f);
            // Up to the tower on the hill
            var spiral = new float[36];
            for (int i = 0; i < 18; i++)
            {
                float t = i / 17f, angle = 20f + 400f * t, radius = CityMath.Lerp(92f, 17f, t);
                spiral[i * 2] = HILL_X + CityMath.Sin(angle) * radius;
                spiral[i * 2 + 1] = HILL_Z + CityMath.Cos(angle) * radius;
            }
            b.Road(9f, null, asphalt, -1, spiral);
            b.RoundPlaza(HILL_X, HILL_Z, 19f, paving);

            int deck = b.Concrete(0xBFBCB2), steel = b.Paint(0x5F8A74);
            b.BridgeOver(han, -296f, -190f, HALF, 14f, 2.4f, deck, steel);
            b.BridgeOver(han, -150f, -212f, HALF, 15f, 2.4f, deck, b.Paint(0xC9CDCE), CityBridge.Arches);
            b.BridgeOver(han, 22f, -215f, HALF, 15f, 2.2f, deck, b.Paint(0x6FA3BE));
            b.BridgeOver(han, 150f, -208f, HALF, 15f, 2.6f, deck, b.Paint(0xB5452F), CityBridge.Hanging);
            b.BridgeOver(han, 300f, -214f, HALF, 14f, 2.4f, deck, steel);
            Fountains(b, han);
            foreach (float x in new[] { 25f, 99f, 169f, 260f, 311f })
                b.BridgeOver(stream, x, 50f, NARROW, 13f, 0.5f, deck, stone);
            b.Quays(stream, NARROW, stone, 0f, 0.96f);
            Stream(b, stream, stone);
            b.BoatRamp(han, -230f, -200f, HALF, -1f, stone, CityVehicleType.AttackBoat);
            b.BoatRamp(han, 90f, -210f, HALF, -1f, stone);
            b.BoatRamp(han, -80f, -214f, HALF, 1f, stone);
            b.BoatRamp(han, 226f, -210f, HALF, 1f, stone, CityVehicleType.AttackBoat);
            b.Quays(han, HALF, stone);

            int palace = b.Point("Gyeongbokgung", PALACE_X, 190f, 0, 11f, 18f, 80f);
            int square = b.Point("Gwanghwamun", -60f, 104f, -1, 11f);
            int bukchon = b.Point("Bukchon", 64f, 224f, -1, 10f);
            int city = b.Point("City Hall", -86f, 30f, -1, 11f);
            int gate = b.Point("Dongdaemun", 206f, 78f, -1, 11f);
            int plaza = b.Point("Design Plaza", 212f, -30f, -1, 10f);
            int station = b.Point("Seoul Station", -166f, -62f, -1, 12f);
            int top = b.Point("Namsan Tower", HILL_X + 15f, HILL_Z - 5f, -1, 7f, 20f);
            int park = b.Point("Han River Park", 92f, -178f, -1, 11f);
            int gangnam = b.Point("Gangnam", 22f, -288f, 1, 13f, 18f, 90f);
            int lotte = b.Point("Jamsil", 218f, -286f, -1, 12f);
            int island = b.Point("Yeouido", -224f, -286f, -1, 12f);
            b.Link(palace, square, palace, bukchon, square, city, bukchon, gate, bukchon, square, city, station, city, top, gate, plaza, gate, city, plaza, top, plaza, park, station, top, top, park, station, island, park, gangnam, park, lotte, gangnam, lotte, gangnam, island, station, park);
            b.LinkByWater(park, island, park, gangnam);

            Palace(b, granite, white);
            b.Statue(-60f, 122f, 0f, 8f, granite, b.Paint(0xB08A3A));
            Admiral(b, -60f, 90f, granite);
            CityHall(b, -112f, 36f, grass);
            Gate(b, GATE_X, GATE_Z, 0f, granite, 1f);
            Gate(b, 190f, 90f, 90f, granite, 0.9f);
            Station(b, -178f, -30f);
            NamsanTower(b, HILL_X - 2f, HILL_Z);
            CableCar(b);
            DesignPlaza(b, 250f, -24f);
            b.Skyscraper(262f, -288f, 30f, 30f, 142f, b.Glass(0x9FBFCB, 0xD3DDE0), b.Paint(0xDDE3E5), 3);
            b.At(262f, b.Height(262f, -288f) + 141f, -288f, 0f, () =>
            {
                // The open crown
                foreach (float side in new[] { -1f, 1f })
                    b.Taper(side * 4.4f, 0f, 0f, 3.4f, 9f, 22f, 0.8f, 4f, b.Glass(0x9FBFCB, 0xD3DDE0), -1, 0f, false, -side * 1.6f);
            });
            b.Skyscraper(-262f, -272f, 26f, 18f, 98f, b.Glass(0xC9A04A, 0xE0C27A), b.Paint(0xD9B060), 1);
            Assembly(b, -188f, -282f, granite);
            b.Skyscraper(56f, -286f, 20f, 20f, 88f, b.Glass(0x4F7484), b.Paint(0xB9C3C6), 2);
            b.Skyscraper(-30f, -288f, 18f, 24f, 76f, b.Glass(0x7FA3AE), b.Paint(0xB9C3C6), 1);
            b.Screens(4f, -298f, 180f, 14f, 30f, "K POP", "GANGNAM", "LIVE", "SEOUL");
            b.Screens(2f, 112f, 0f, 14f, 34f, "SEOUL", "NEWS", "COLA", "BEAUTY");
            b.Market(132f, 70f, 0f, 1, 4, 0xD0483A, 0xE9B52E, 0x3F9A5C, 0x2F7FB5);
            b.Market(60f, 120f, 90f, 1, 3, 0xD0483A, 0xE9B52E, 0x2F7FB5);

            b.Vehicles(palace, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(gangnam, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(city, CityVehicleType.Tank);
            b.Vehicles(gate, CityVehicleType.Apc);
            b.Vehicles(station, CityVehicleType.Apc);
            b.Vehicles(lotte, CityVehicleType.Tank);
            b.Vehicles(park, CityVehicleType.Jeep);
            b.Vehicles(island, CityVehicleType.ArmedJeep);
            b.Vehicles(bukchon, CityVehicleType.Quad);
            b.VehicleAt(CityVehicleType.Quad, HILL_X + 15f, HILL_Z + 6f, 180f);
            b.Turret(CityTurretType.MachineGun, HILL_X - 2f, HILL_Z - 16f, 180f);
            b.Turret(CityTurretType.MachineGun, HILL_X + 4f, HILL_Z + 16f, 0f);
            b.Turret(CityTurretType.AntiAir, HILL_X + 11f, HILL_Z - 15f, 0f);
            b.Turret(CityTurretType.AntiTank, -44f, 150f, 180f);
            b.Turret(CityTurretType.AntiTank, 36f, -246f, 0f);
            b.Turret(CityTurretType.MachineGun, 76f, -184f, 180f);
            b.Metro(-36f, 62f, 90f, "METRO");
            b.Metro(42f, 66f, 90f, "METRO");
            b.Metro(-176f, -84f, 0f, "METRO");
            b.Metro(36f, -302f, 90f, "METRO");

            b.Avenue(sejong, CityTree.Round, 14f, 3f, 1f);
            b.Avenue(jongno, CityTree.Round, 24f, 3f, 0.8f);
            b.Avenue(yulgok, CityTree.Round, 20f, 3f, 0.8f);
            b.Avenue(south, CityTree.Blossom, 15f, 3f, 0.9f);
            b.Avenue(teheran, CityTree.Round, 18f, 3f, 0.9f);
            b.Bus(-100f, 79f, 92f, 0x2F6FB5);
            b.Bus(60f, 85f, 88f, 0x3F9A5C);
            b.Bus(-60f, -316f, 90f, 0x2F6FB5);
            b.Life(grass, CityTree.Round, 0.24f, new[] { 0xE08A3A, 0xE4E6E6, 0x26282B, 0xB9BEC2, 0xE4E6E6, 0x3E5F96, 0x8C2F2B }, b.Kiosk, b.FoodCart, b.Planter, b.Bicycles);
            b.Scatter(560, HILL_X, HILL_Z, 90f, 4.6f, (x, z) => b.Tree(b.Random.Chance(0.35f) ? CityTree.Pine : CityTree.Round, x, z, 1f), (x, z) => Hill(x, z) > 0.06f && Away(x, z, HILL_X, HILL_Z) > 22f);
            b.Scatter(260, 0f, 340f, 340f, 6f, (x, z) => b.Tree(CityTree.Pine, x, z, 1.1f), (x, z) => Mountain(x, z) > 0.1f && z < 378f);
            b.Scatter(50, PALACE_X, PALACE_Z, 70f, 7f, (x, z) => b.Tree(b.Random.Chance(0.4f) ? CityTree.Blossom : CityTree.Pine, x, z, 0.9f), (x, z) => InPalace(x, z) && b.Height(x, z) > 3f && (Math.Abs(x - PALACE_X) > 34f || z > 272f));

            b.Map.Radius = 326f;
            b.Map.Sky = new CitySky { Sun = 0xFFEED2, SunPitch = 42f, SunYaw = 150f, Sky = 0x86B4DC, Fog = 0xCBD6DE, FogDensity = 0.0012f };
            b.Map.Eye = new V3(-58f, 24f, 68f);
            b.Map.Target = new V3(-60f, 20f, 180f);
            return b.Finish();
        }

        /// <summary>
        /// A hall with red pillars, painted beams and a wide roof of dark tiles with a white ridge
        /// </summary>
        /// <param name="floors">1 or 2 roofs</param>
        private static void Pavilion(CityBuilder b, float y, float width, float depth, float height, int pillars, int floors, bool isOpen = false)
        {
            int red = b.Paint(0xA3402F), green = b.Paint(0x3F7A68), blue = b.Paint(0x3E5F96), orange = b.Paint(0xD07A3A), tiles = b.RoofTiles(0x4E5458), ridge = b.Paint(0xE6E2D6), paper = b.Paint(0xE3D6B8), wood = b.Paint(0x7A3B2C);
            for (int floor = 0; floor < floors; floor++)
            {
                float w = floor == 0 ? width : width * 0.78f, d = floor == 0 ? depth : depth * 0.72f, h = floor == 0 ? height : height * 0.7f;
                if (!isOpen || floor > 0)
                    b.Box(0f, y, 0f, w * 0.88f, h, d * 0.76f, wood);
                for (int face = 0; face < 4; face++)
                {
                    float length = face % 2 == 0 ? w : d, away = (face % 2 == 0 ? d : w) * 0.46f, wall = (face % 2 == 0 ? d * 0.38f : w * 0.44f);
                    int count = face % 2 == 0 ? pillars : Math.Max(2, (int)(pillars * d / w + 0.5f));
                    b.At(0f, y, 0f, face * 90f, () =>
                    {
                        for (int i = 0; i < count; i++)
                        {
                            float along = -length * 0.46f + length * 0.92f * i / (count - 1f);
                            if (floor == 0 && i + 1 < count)
                                b.Cylinder(along, 0f, -away, 0.34f, h, red, 8);
                            if (i + 1 < count && (!isOpen || floor > 0))
                                b.Slab(along + length * 0.46f / (count - 1f), h * 0.12f, -wall, length * 0.66f / (count - 1f), h * 0.58f, 0.1f, paper);
                        }
                        b.Slab(0f, h - 1.1f, -away, length * 0.94f, 0.5f, 0.3f, green);
                        b.Slab(0f, h - 0.6f, -away - 0.1f, length * 0.96f, 0.6f, 0.3f, blue);
                        for (float along = -length * 0.44f; along <= length * 0.45f; along += 1.5f)
                            b.Slab(along, h - 0.55f, -away - 0.4f, 0.5f, 0.5f, 0.06f, orange, false, false);
                    });
                }
                y += h;
                if (floor + 1 < floors)
                {
                    b.Taper(0f, y, 0f, w * 1.2f, d * 1.34f, h * 0.42f, w * 0.8f, d * 0.8f, tiles);
                    y += h * 0.34f;
                    continue;
                }
                float top = y;
                b.At(0f, top, 0f, 0f, () => b.TempleRoof(0f, w * 1.2f, d * 1.44f, height * 0.95f, tiles, ridge, 0.55f));
                // Corners that point up
                foreach (float side in new[] { -1f, 1f })
                    foreach (float end in new[] { -1f, 1f })
                        b.Beam(new V3(side * w * 0.44f, top + height * 0.35f, end * d * 0.44f), new V3(side * w * 0.61f, top + 0.35f, end * d * 0.73f), 0.4f, 0.35f, ridge, false);
            }
        }

        private static void Palace(CityBuilder b, int granite, int white)
        {
            const float W = 54f;
            float south = PALACE_Z - 60f, north = PALACE_Z + 58f;
            int wall = b.Stone(0xC9B79C), tiles = b.RoofTiles(0x4E5458);
            void Wall(float ax, float az, float cx, float cz)
            {
                b.LongWall(ax, az, cx, cz, 4.4f, 1.6f, wall, false);
                float yaw = CityBuilder.Direction(ax, az, cx, cz) - 90f, length = (float)Math.Sqrt((cx - ax) * (cx - ax) + (cz - az) * (cz - az));
                b.OnGround((ax + cx) / 2f, (az + cz) / 2f, yaw, () => b.Gable(0f, 4.4f, 0f, length, 2.6f, 0.9f, tiles, tiles, 0f, false));
            }
            foreach (float side in new[] { -1f, 1f })
            {
                Wall(PALACE_X + side * 10f, south, PALACE_X + side * W, south);
                Wall(PALACE_X + side * 6f, north, PALACE_X + side * W, north);
                Wall(PALACE_X + side * W, south, PALACE_X + side * W, 224f);
                Wall(PALACE_X + side * W, 236f, PALACE_X + side * W, north);
                b.KeepClear(PALACE_X + side * W, 230f, 20f, 9f);
                b.OnGround(PALACE_X + side * W, south, 0f, () => { b.Box(0f, -1f, 0f, 6f, 6.5f, 6f, granite); Pavilion(b, 5.5f, 6f, 6f, 2.8f, 3, 1); });
            }
            // The gate at the avenue, with three ways through its base
            b.At(PALACE_X, b.Height(PALACE_X, south), south, 0f, () =>
            {
                foreach (float along in new[] { -9.4f, 9.4f })
                    b.Box(along, -1f, 0f, 9.6f, 9f, 10f, granite);
                b.Box(0f, 5f, 0f, 9.2f, 3f, 10f, granite);
                foreach (float face in new[] { 0f, 180f })
                    b.At(0f, 0f, 0f, face, () => b.Arch(0f, 3f, -5.1f, 4.5f, 2.4f, 0.6f, 0.4f, white, 0f, 12, false));
                b.Box(0f, 8f, 0f, 29f, 0.6f, 10.6f, white);
                Pavilion(b, 8.6f, 23f, 7.6f, 4.6f, 7, 2);
            });
            b.Reserve(PALACE_X, south, 30f, 11f);
            b.KeepClear(PALACE_X, south, 8f, 30f);
            b.KeepClear(PALACE_X, north, 9f, 10f);
            // The hall with the throne on two terraces of granite
            b.Landmark(PALACE_X, 226f, 0f, 46f, 36f, () =>
            {
                for (int step = 0; step < 2; step++)
                {
                    float w = 42f - step * 5f, d = 30f - step * 5f, y = step * 1.3f;
                    b.Box(0f, y - (step == 0 ? 1f : 0f), 0f, w, 1.3f + (step == 0 ? 1f : 0f), d, granite);
                    for (int face = 0; face < 4; face++)
                    {
                        float length = face % 2 == 0 ? w : d, away = (face % 2 == 0 ? d : w) / 2f - 0.2f;
                        b.At(0f, y + 1.3f, 0f, face * 90f, () =>
                        {
                            for (float along = -length / 2f + 0.3f; along <= length / 2f; along += 2.2f)
                                if (Math.Abs(along) > 3.6f)
                                    b.Box(along, 0f, -away, 0.3f, 0.9f, 0.3f, white, -1, 0f, false);
                            foreach (float side in new[] { -1f, 1f })
                                b.Box(side * (length / 2f + 3.6f) / 2f, 0.55f, -away, length / 2f - 3.6f, 0.18f, 0.14f, white, -1, 0f, false);
                        });
                    }
                }
                b.Ramp(0f, 0f, -16f, 6.6f, 2.6f, 7.4f, granite);
                b.Ramp(0f, 0f, 16f, 6.6f, 2.6f, 7.4f, granite, 180f);
                Pavilion(b, 2.6f, 27f, 17f, 6.4f, 6, 2);
            });
            // Stones in two rows for the officials, with the way of the king between them
            foreach (float side in new[] { -1f, 1f })
                for (int i = 0; i < 4; i++)
                    b.OnGround(PALACE_X + side * 5.5f, 180f + i * 6f, 0f, () => b.Box(0f, -0.2f, 0f, 0.8f, 1.2f, 0.4f, granite));
            b.Landmark(PALACE_X, 262f, 0f, 26f, 15f, () => { b.Box(0f, -0.8f, 0f, 25f, 1.6f, 14f, granite); b.Ramp(0f, 0f, -8f, 5f, 0.8f, 2.4f, granite); Pavilion(b, 0.8f, 21f, 10f, 4.6f, 6, 1); });
            foreach (float side in new[] { -1f, 1f })
                b.Landmark(PALACE_X + side * 42f, 200f, side * 90f, 26f, 10f, () => { b.Box(0f, -0.8f, 0f, 25f, 1.3f, 9f, granite); Pavilion(b, 0.5f, 22f, 7f, 3.6f, 7, 1); });
            b.Landmark(PALACE_X + 40f, 264f, 90f, 24f, 11f, () => { b.Box(0f, -0.8f, 0f, 23f, 1.3f, 10f, granite); Pavilion(b, 0.5f, 20f, 8f, 3.8f, 6, 1); });
            // The open hall on pillars of stone in the pond, behind a small bridge
            b.At(-94f, 0f, 264f, 0f, () =>
            {
                b.Box(0f, -2f, 0f, 19f, 7.2f, 20f, granite);
                for (int i = 0; i < 5; i++)
                    for (int k = 0; k < 5; k++)
                        if (i % 4 == 0 || k % 4 == 0)
                            b.Box(-7f + i * 3.5f, 5.2f, -7.4f + k * 3.7f, 0.8f, 3.6f, 0.8f, white);
                b.Box(0f, 8.8f, 0f, 18f, 0.6f, 18.6f, b.Planks(0x8A5A3C));
                Pavilion(b, 9.4f, 16f, 17f, 3.8f, 5, 1, true);
            });
            b.Reserve(-94f, 264f, 30f, 32f);
            b.Bridge(-76f, 256f, -87f, 256f, 4f, 0.3f, granite, white, 1f, false);
        }

        private static void Admiral(CityBuilder b, float x, float z, int granite)
        {
            int bronze = b.Paint(0x4E5A4C);
            b.OnGround(x, z, 0f, () =>
            {
                b.Box(0f, -0.4f, 0f, 9f, 1.2f, 11f, granite);
                b.Taper(0f, 0.8f, 0f, 4.4f, 4.4f, 9f, 3.4f, 3.4f, granite);
                b.Taper(0f, 9.8f, 0f, 2f, 1.5f, 3.4f, 1.6f, 1.1f, bronze, -1, 0f, false);
                b.Box(0f, 13.2f, 0f, 2.3f, 2f, 1.2f, bronze, -1, 0f, false);
                b.Dome(0f, 15.2f, 0f, 0.6f, 1.3f, bronze, 8, false);
                b.Cylinder(1.3f, 9.8f, -0.5f, 0.14f, 5f, bronze, 6, false);
                // The ship with the turtle shell, in front of it
                b.Box(0f, 0.8f, -4f, 1.4f, 0.9f, 2.6f, bronze);
                b.Round(0f, 1.6f, -4f, 8, bronze, false, 0.9f, 0f, 0.6f, 0.5f, 0f, 0.7f);
            });
            b.Reserve(x, z, 10f, 12f);
        }

        /// <summary>
        /// The new city hall, a wave of glass behind the old house of stone. The round lawn is in front.
        /// </summary>
        private static void CityHall(CityBuilder b, float x, float z, int grass)
        {
            int glass = b.Glass(0x7FA8B4), old = b.Stone(0xCDBFA4), trim = b.Paint(0xE0D6BE), pane = b.Paint(0x3E4A50);
            b.Landmark(x, z, 270f, 42f, 40f, () =>
            {
                b.Hall(0f, -1f, 12f, 38f, 20f, 13f, glass);
                // The wave leans over the old house.
                const int PARTS = 7;
                for (int i = 0; i < PARTS; i++)
                {
                    V3 On(int k, float side) => new V3(side, 19f + 7f * CityMath.Sin(k * 130f / PARTS + 20f) - 2.4f, 18.5f - k * 24f / PARTS);
                    b.Panel(On(i, -20f), On(i + 1, -20f), On(i + 1, 20f), On(i, 20f), glass);
                    b.Panel(On(i, 20f), On(i + 1, 20f), On(i + 1, -20f), On(i, -20f), glass);
                    foreach (float side in new[] { -20f, -10f, 0f, 10f, 20f })
                        b.Beam(On(i, side), On(i + 1, side), 0.3f, 0.3f, trim, false);
                }
                b.Hall(0f, -1f, -4f, 34f, 12f, 11f, old);
                b.Box(0f, 11f, -6f, 7f, 6f, 7f, old, trim);
                b.Dome(0f, 17f, -6f, 2.6f, 2.4f, b.Paint(0x6F8C7E), 12, false);
                b.Disc(0f, 14f, -9.56f, 1.3f, trim, 16);
                for (float along = -15f; along <= 15f; along += 3f)
                    foreach (float row in new[] { 1f, 4.6f, 8f })
                        if (row > 1f || Math.Abs(along) > 2f)
                            b.Slab(along, row, -9.5f, 1.3f, 2.2f, 0.08f, pane);
                b.Slab(0f, 10.4f, -9.5f, 34.6f, 0.7f, 0.5f, trim, false);
            });
        }

        /// <summary>
        /// One of the old gates of the city: a base of stone with a tower of wood
        /// </summary>
        private static void Gate(CityBuilder b, float x, float z, float yaw, int granite, float size)
        {
            b.OnGround(x, z, yaw, () =>
            {
                {
                    foreach (float side in new[] { -1f, 1f })
                        b.Taper(side * 7.9f * size, -1f, 0f, 9.8f * size, 12f * size, 8f * size + 1f, 9.8f * size, 10f * size, granite);
                    b.Box(0f, 5f * size, 0f, 6.2f * size, 3f * size, 10f * size, granite);
                    foreach (float face in new[] { 0f, 180f })
                        b.At(0f, 0f, 0f, face, () => b.Arch(0f, 3.4f * size, -5.4f * size, 3f * size, 1.9f * size, 0.5f, 0.8f, b.Paint(0xE3DFD3), 0f, 10, false));
                    b.Box(0f, 8f * size, 0f, 26f * size, 0.9f, 10.6f * size, granite);
                    Pavilion(b, 8f * size + 0.9f, 20f * size, 7.4f * size, 4f * size, 6, 2);
                }
            });
            b.Reserve(x, z, 27f * size, 13f * size, yaw);
            b.KeepClear(x, z, 5f, 22f, yaw);
        }

        /// <summary>
        /// The old station of red brick with its green dome, and the hall of glass behind it
        /// </summary>
        private static void Station(CityBuilder b, float x, float z)
        {
            int brick = b.Brick(0x9C4A36, 0xC9A890), trim = b.Paint(0xE0D6BE), copper = b.Paint(0x5F8F82), pane = b.Paint(0x35302C), glass = b.Glass(0x7FA3AE);
            b.Landmark(x - 42f, -62f, 270f, 50f, 40f, () =>
            {
                foreach (float side in new[] { -1f, 1f })
                    b.Hall(side * 14.8f, -1f, -8f, 16.4f, 12f, 14f, brick);
                b.Hall(0f, -1f, -9f, 13f, 17f, 14f, brick, trim);
                b.Cylinder(0f, 16f, -9f, 5.4f, 2.4f, trim, 16, false);
                b.Dome(0f, 18.4f, -9f, 5.4f, 5f, copper, 16);
                b.Cylinder(0f, 23f, -9f, 0.5f, 2.4f, copper, 8, false);
                b.Disc(0f, 10.6f, -16.06f, 3.2f, trim, 20);
                b.Disc(0f, 10.6f, -16.12f, 2.7f, pane, 20);
                b.Slab(0f, 0f, -16f, 5f, 5f, 0.1f, pane);
                for (float along = -21f; along <= 21f; along += 3.4f)
                {
                    if (Math.Abs(along) < 8f)
                        continue;
                    foreach (float row in new[] { 1f, 6f })
                    {
                        b.Slab(along, row, -15f, 1.5f, 3f, 0.08f, pane);
                        b.Slab(along, row + 3f, -15f, 2f, 0.4f, 0.3f, trim);
                    }
                }
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Slab(side * 15f, 10.4f, -15f, 16.6f, 0.8f, 0.5f, trim, false);
                    foreach (float end in new[] { 8f, 21f })
                        b.Dome(side * end, 11f, -13f, 1.3f, 2f, copper, 8, false);
                }
                b.Hall(0f, -1f, 9f, 48f, 15f, 17f, glass);
            });
        }

        private static void NamsanTower(CityBuilder b, float x, float z)
        {
            int shaft = b.Concrete(0xD6D4CC), glass = b.Glass(0x8FB0BC), white = b.Paint(0xECEAE2), red = b.Paint(0xC0392B), pane = b.Paint(0x36424A);
            b.OnGround(x - 4f, z + 1f, 0f, () =>
            {
                b.Cylinder(0f, -1f, 0f, 7.6f, 5.6f, glass, 20);
                b.Cylinder(0f, 4.6f, 0f, 8.4f, 0.8f, white, 20);
                b.Round(0f, 5f, 0f, 18, shaft, true, 3.4f, 0f, 2.7f, 8f, 2.4f, 32f);
                b.Round(0f, 34f, 0f, 20, white, true, 2.4f, 0f, 6f, 2.4f, 6f, 4f, 7f, 4.4f, 7f, 8f, 5.6f, 8.6f, 5.6f, 12f, 4.2f, 13f, 4.2f, 15f, 1.6f, 16f);
                foreach (float band in new[] { 5f, 9f })
                    b.Round(0f, 34f + band, 0f, 20, pane, false, band < 6f ? 7.06f : 5.66f, 0f, band < 6f ? 7.06f : 5.66f, 2.2f);
                for (int part = 0; part < 6; part++)
                    b.Cylinder(0f, 50f + part * 4f, 0f, 1f - part * 0.14f, 4f, part % 2 == 0 ? red : white, 8, false);
            });
            b.Reserve(x - 4f, z + 1f, 17f, 17f);
            // Little pavilion for the view
            b.OnGround(x + 9f, z + 12f, 45f, () => { b.Box(0f, -0.6f, 0f, 6.4f, 1f, 6.4f, b.Stone(0xD3CEC2)); Pavilion(b, 0.4f, 6f, 6f, 3f, 3, 1, true); });
            b.Reserve(x + 9f, z + 12f, 7f, 7f, 45f);
        }

        private static void CableCar(CityBuilder b)
        {
            int steel = b.Paint(0x8E9AA0), red = b.Paint(0xC0392B), pane = b.Paint(0x36424A);
            V3 low = new V3(-38f, b.Height(-38f, -96f) + 9f, -96f), high = new V3(24f, b.Height(HILL_X, HILL_Z) + 7f, -80f);
            b.OnGround(low.X, low.Z, 75f, () => { b.Box(0f, -1f, 0f, 8f, 6f, 8f, b.Concrete(0xC9C6BC)); b.Box(0f, 5f, 0f, 9f, 0.6f, 9f, steel); b.Box(0f, 5.6f, 0f, 1f, 4f, 1f, steel); });
            b.Reserve(low.X, low.Z, 10f, 10f);
            V3 middle = V3.Lerp(low, high, 0.5f);
            float ground = b.Height(middle.X, middle.Z), top = middle.Y + 8f;
            b.Box(middle.X, ground - 1f, middle.Z, 1.2f, top - ground + 1f, 1.2f, steel);
            b.Box(high.X, high.Y - 8f, high.Z, 1f, 8f, 1f, steel);
            foreach (float side in new[] { -1.8f, 1.8f })
            {
                var off = new V3(-side * 0.25f, 0f, side);
                b.Beam(low + off, new V3(middle.X, top, middle.Z) + off, 0.1f, 0.1f, pane, false);
                b.Beam(new V3(middle.X, top, middle.Z) + off, high + off, 0.1f, 0.1f, pane, false);
                V3 car = V3.Lerp(side < 0f ? low : high, new V3(middle.X, top, middle.Z), 0.55f) + off;
                b.At(car.X, car.Y - 4.4f, car.Z, 75f, () =>
                {
                    b.Box(0f, 0f, 0f, 2.2f, 2.6f, 3.6f, red);
                    b.Box(0f, 1f, 0f, 2.26f, 1.1f, 3.66f, pane, -1, 0f, false);
                    b.Box(0f, 2.6f, 0f, 0.2f, 1.9f, 0.2f, steel, -1, 0f, false);
                });
            }
        }

        /// <summary>
        /// The plaza of silver curves. People can walk under it and up on its roof.
        /// </summary>
        private static void DesignPlaza(CityBuilder b, float x, float z)
        {
            int silver = b.Material(CityTexture.Panels, 0xBFC6CA, 0xA3ABB0, 5f), dark = b.Paint(0x3E464C), grass = b.Grass(0x6F9450, 0x587D40);
            b.Landmark(x, z, 0f, 76f, 54f, () =>
            {
                // Two long bodies next to a lane, joined by a bridge
                void Body(float cx, float cz, float yaw, float length, float width, float height)
                {
                    b.At(cx, 0f, cz, yaw, () =>
                    {
                        const int SIDES = 20;
                        float[] profile = { 0.8f, 0f, 0.96f, 0.3f, 1f, 0.55f, 0.93f, 0.82f, 0.74f, 1f };
                        V3 On(int side, int k)
                        {
                            float a = 360f * side / SIDES, swell = 1f + 0.08f * CityMath.Sin(a * 3f);
                            return new V3(CityMath.Sin(a) * length / 2f * profile[k] * swell, profile[k + 1] * height * (1f + 0.16f * CityMath.Sin(a + 40f)), CityMath.Cos(a) * width / 2f * profile[k] * swell);
                        }
                        for (int i = 0; i < SIDES; i++)
                        {
                            for (int k = 0; k + 3 < profile.Length; k += 2)
                                b.Panel(On(i, k), On(i + 1, k), On(i + 1, k + 2), On(i, k + 2), silver);
                            b.Panel(On(i, 8), On(i + 1, 8), new V3(0f, height * 1.06f, 0f), new V3(0f, height * 1.06f, 0f), i % 5 < 3 ? grass : silver);
                            b.Beam(On(i, 4) + new V3(0f, 0.2f, 0f), On(i + 1, 4) + new V3(0f, 0.2f, 0f), 0.3f, 0.3f, dark, false);
                        }
                        b.Solid(0f, -1f, 0f, length * 0.86f, height + 0.6f, width * 0.6f);
                        b.Solid(0f, -1f, 0f, length * 0.6f, height + 0.6f, width * 0.86f);
                    });
                }
                Body(-12f, 12f, 8f, 50f, 22f, 12f);
                Body(14f, -14f, 8f, 46f, 19f, 10f);
                b.Box(2f, 8f, -1f, 9f, 1.4f, 12f, silver, grass);
                b.Beam(new V3(36f, 0f, 2f), new V3(16f, 10f, -10f), 4f, 0.6f, silver, true, true);
                b.Beam(new V3(-36f, 0f, -6f), new V3(-20f, 12f, 9f), 4f, 0.6f, silver, true, true);
            });
        }

        private static void Assembly(CityBuilder b, float x, float z, int granite)
        {
            int dome = b.Paint(0x6FA090), pane = b.Paint(0x3E4A50), trim = b.Paint(0xE3DFD3);
            b.Landmark(x, z, 0f, 48f, 32f, () =>
            {
                b.Hall(0f, -1f, 0f, 38f, 15f, 22f, granite);
                b.Box(0f, 14f, 0f, 46f, 1.8f, 30f, trim);
                for (int face = 0; face < 4; face++)
                {
                    float length = face % 2 == 0 ? 44f : 28f, away = face % 2 == 0 ? 14f : 22f;
                    int count = face % 2 == 0 ? 8 : 4;
                    b.At(0f, 0f, 0f, face * 90f, () =>
                    {
                        for (int i = 0; i < count; i++)
                            b.Box(-length / 2f + length * i / count, -1f, -away, 1.3f, 15f, 1.3f, trim);
                        for (float along = -length / 2f + 6f; along < length / 2f - 4f; along += 4f)
                            b.Slab(along, 6f, face % 2 == 0 ? -11f : -19f, 1.8f, 6f, 0.08f, pane);
                    });
                }
                b.Box(0f, -1f, -16.5f, 20f, 1.4f, 3f, trim);
                b.Cylinder(0f, 15.8f, 0f, 11.4f, 2f, trim, 24);
                b.Dome(0f, 17.8f, 0f, 11f, 7.6f, dome, 24);
            });
        }

        /// <summary>
        /// Water in many colors falls from both sides of the bridge.
        /// </summary>
        private static void Fountains(CityBuilder b, CityRiver han)
        {
            float t = han.Closest(22f, -215f);
            V3 from = han.Beside(t, HALF + 2f), to = han.Beside(t, -HALF - 2f);
            int[] colors = { b.Paint(0xE06A5A), b.Paint(0xE9A84A), b.Paint(0xE9D86A), b.Paint(0x7AC98A), b.Paint(0x6AB3E0), b.Paint(0x8A7AD0), b.Paint(0xC98AD0) };
            V3 along = (to - from) * (1f / (to - from).Length), side = new V3(along.Z, 0f, -along.X);
            const int JETS = 21;
            for (int i = 1; i < JETS; i++)
            {
                V3 foot = V3.Lerp(from, to, i / (float)JETS);
                foreach (float way in new[] { -1f, 1f })
                {
                    V3 On(float away, float y) => new V3(foot.X + side.X * way * (7.8f + away), y, foot.Z + side.Z * way * (7.8f + away));
                    b.Beam(On(0f, 6.4f), On(2.4f, 7f), 0.3f, 0.3f, colors[i % 7], false);
                    b.Beam(On(2.4f, 7f), On(5f, 5f), 0.35f, 0.3f, colors[i % 7], false);
                    b.Beam(On(5f, 5f), On(6.6f, -0.2f), 0.4f, 0.3f, colors[i % 7], false);
                }
            }
        }

        /// <summary>
        /// The shallow water of the stream, stones to cross it, and the ways down.
        /// </summary>
        private static void Stream(CityBuilder b, CityRiver stream, int stone)
        {
            int water = b.Paint(0x6FA9BE), pale = b.Stone(0xCFCABD);
            const int PARTS = 70;
            for (int i = 0; i < PARTS; i++)
            {
                float a = i / (float)PARTS * 0.94f, c = (i + 1f) / PARTS * 0.94f;
                V3 al = stream.Beside(a, -3.8f), ar = stream.Beside(a, 3.8f), cl = stream.Beside(c, -3.8f), cr = stream.Beside(c, 3.8f);
                V3 Up(V3 spot) => new V3(spot.X, BED + 0.55f, spot.Z);
                b.Panel(Up(al), Up(cl), Up(cr), Up(ar), water);
                b.Panel(Up(ar), Up(cr), Up(cl), Up(al), water);
                if (i % 9 == 4)
                    for (int step = -2; step <= 2; step++)
                    {
                        V3 spot = stream.Beside(a, step * 1.2f);
                        b.Box(spot.X, BED - 0.4f, spot.Z, 0.8f, 1.15f, 0.8f, pale);
                    }
            }
            foreach (float x in new[] { -12f, 62f, 136f, 232f })
            {
                float t = stream.Closest(x, 50f);
                V3 top = stream.Beside(t, NARROW + 1.5f), foot = stream.Beside(t + 0.022f, NARROW - 1.8f);
                float high = b.Height(stream.Beside(t, NARROW + 4f).X, stream.Beside(t, NARROW + 4f).Z);
                V3 way = new V3(foot.X - top.X, 0f, foot.Z - top.Z);
                // Goes down along the wall
                V3 start = stream.Beside(t, NARROW - 1.4f);
                b.Box(start.X, BED - 1f, start.Z, 3.4f, high - BED + 1f, 3.4f, stone);
                b.Beam(new V3(start.X + 1.4f, high, start.Z), new V3(start.X + 9f, BED, start.Z + way.Z * 0.05f), 2.4f, 0.4f, stone, true, true);
                b.KeepClear(start.X, start.Z + 3f, 6f, 8f);
            }
            // The shell at the spring
            b.At(-54f, b.Height(-54f, 46f), 46f, 0f, () =>
            {
                int red = b.Paint(0xC0392B), blue = b.Paint(0x2F6FB5);
                for (int i = 0; i < 22; i++)
                {
                    float a = i * 50f, r = 2.4f * (1f - i / 23f), c = (i + 1) * 50f, q = 2.4f * (1f - (i + 1) / 23f);
                    b.Beam(new V3(CityMath.Sin(a) * r, 0.4f + i * 0.5f, CityMath.Cos(a) * r), new V3(CityMath.Sin(c) * q, 0.9f + i * 0.5f, CityMath.Cos(c) * q), 0.9f * (1f - i / 26f), 0.6f, i % 2 == 0 ? red : blue, i < 6);
                }
            });
            b.Reserve(-54f, 46f, 7f, 7f);
        }
    }
}

using System;
using static RavenM.Cities.Layouts.Shared;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Bangkok at the bend of the river: the Grand Palace with its golden roofs, the Temple of Dawn on the other side, the signs of
    /// Chinatown, and the towers in the east with the train above the street.
    /// </summary>
    public static class Bangkok
    {
        private static readonly float[] CHAO = { -196f, 470f, -190f, 300f, -206f, 180f, -222f, 60f, -198f, -60f, -128f, -160f, -84f, -260f, -94f, -380f, -90f, -470f };
        private const float HALF = 25f, PALACE_X = -122f, PALACE_Z = 92f, ARUN_X = -276f, ARUN_Z = 36f, PHO_X = -112f, PHO_Z = -6f, PARK_X = 92f, PARK_Z = -236f, TRAIN = 24f, MARKET_X = -262f, MARKET_Z = -196f;

        private static float Pond(float x, float z) => (float)Math.Sqrt((x - PARK_X) * (x - PARK_X) / (34f * 34f) + (z - PARK_Z) * (z - PARK_Z) / (22f * 22f));

        private static float Canal(float x, float z) => Math.Max(Math.Abs(z - MARKET_Z) - 9f, Math.Max(x + 190f, -322f - x));

        public static CityMap Build()
        {
            var b = new CityBuilder("bangkok", "Bangkok", 1782);
            b.Grows(CityTree.Round, CityTree.Palm, CityTree.Banyan, CityTree.Flame);
            b.Grows(CityTree.Palm, CityTree.Palm, CityTree.Banana);
            b.Grows(CityTree.Bush, CityTree.Fern, CityTree.Banana, CityTree.Bush);
            b.Meadow = new CityMeadow { Height = 0.4f, Plants = new[] { CityTree.Fern, CityTree.Banana }, Planted = 0.3f, Flowers = new[] { 0xC96AC4, 0xF2D24B, 0xF6F0E4 }, Blooming = 0.08f };
            int stone = b.Stone(0xC6BEAC), paving = b.Paving(0xBDB5A5), asphalt = b.Asphalt, grass = b.Grass(0x66A044, 0x528838), bed = b.Dirt(0x7A6A4A, 0x66583C), court = b.Paving(0xE0D8C6), deck = b.Concrete(0xC4BFB2), white = b.Paint(0xF8F4EA), gold = b.Paint(0xE6B02E);
            var river = new CityRiver(CHAO, 3);
            b.Landscape((x, z) =>
            {
                float land = CityMath.Lerp(-6f, 5f + CityMath.Fractal(x / 90f, z / 90f, 5, 2) * 0.4f, CityBuilder.Bank(river, x, z, HALF));
                land = CityMath.Lerp(-1.6f, land, CityMath.Smooth(0.94f, 1.04f, Pond(x, z)));
                return CityMath.Lerp(-1.4f, land, CityMath.Smooth(-1f, 0.6f, Canal(x, z)));
            }, paving);
            bool InPalace(float x, float z) => In(x, z, PALACE_X, PALACE_Z, 52f, 56f);
            bool InPark(float x, float z) => In(x, z, PARK_X, PARK_Z, 62f, 44f);
            b.Cover(grass, (x, z, h) => InPark(x, z) || In(x, z, -110f, 200f, 44f, 30f) || In(x, z, -282f, -120f, 40f, 40f));
            b.Cover(court, (x, z, h) => InPalace(x, z) || In(x, z, PHO_X, PHO_Z, 42f, 32f) || Away(x, z, ARUN_X, ARUN_Z) < 34f);
            b.Cover(bed, (x, z, h) => h < 1f);
            b.NoHouses = (x, z) => river.Distance(x, z) < HALF + 9f || InPalace(x, z) || In(x, z, PHO_X, PHO_Z, 44f, 34f) || Away(x, z, ARUN_X, ARUN_Z) < 42f || InPark(x, z) || In(x, z, -110f, 200f, 46f, 32f) || Canal(x, z) < 20f || Away(x, z, 10f, 216f) < 24f || Away(x, z, 90f, 216f) < 24f || Away(x, z, -36f, 60f) < 19f;

            string[] signs = { "PAD THAI", "MASSAGE", "GOLD", "NOODLES", "HOTEL", "MUAY THAI", "SILK", "MANGO", "BAR", "TAILOR", "SEVEN", "DURIAN" };
            int[] shops = { b.Shops(0x4A4A4A, 0xE0484A), b.Shops(0x6A4A3A, 0xF2C23A), b.Shops(0x3A5A5A, 0x3FA98A), b.Shops(0x5A3A4A, 0xF0745A) };
            int[] flat = { b.Concrete(0xB5AEA0), b.Corrugated(0x8A9A94), b.Paint(0x9A9284) };
            var old = new CityStyle
            {
                Walls = new[] { b.Plaster(0xEADCBE), b.Plaster(0xD9C8A4), b.Plaster(0xE9B58A), b.Plaster(0xA9C4B4), b.Plaster(0xE3D0D0), b.Concrete(0xC4BDAE) }, Shops = shops, Signs = signs, Roofs = flat, Trim = b.Paint(0xE6DCC6), Accents = new[] { b.Paint(0x3F7A6A), b.Paint(0xB5483A), b.Paint(0x5A7A94) }, Inside = b.Plaster(0xEAE0CC),
                Window = CityWindow.Balconies, MinFloors = 2, MaxFloors = 5, MinWidth = 9f, MaxWidth = 15f, Sidewalk = 3.5f, Behind = 0.9f, Alleys = 0.16f, Coolers = 0.7f, Banners = 0.8f, Tanks = 0.25f, Tables = 0.4f,
            };
            var china = new CityStyle
            {
                Walls = old.Walls, Shops = new[] { b.Shops(0x7A2E2A, 0xE6B02E), b.Shops(0x8A3A2E, 0xE0484A) }, Signs = new[] { "GOLD", "SHARK FIN", "DIM SUM", "HUA SENG", "TEA", "NOODLES", "LUCKY" }, Roofs = flat, Trim = old.Trim, Accents = new[] { b.Paint(0xC9302E), gold }, Inside = old.Inside,
                Window = CityWindow.Balconies, MinFloors = 3, MaxFloors = 6, MinWidth = 9f, MaxWidth = 14f, Sidewalk = 4f, Behind = 0.9f, Alleys = 0.1f, Coolers = 0.7f, Banners = 1f, Tables = 0.6f,
            };
            var tower = new CityStyle
            {
                Walls = new[] { b.Glass(0x5F8A9A), b.Windows(0xDDD5C4), b.Glass(0x88AEB4), b.Glass(0x3F5A6A), b.Windows(0xC9BFAC) }, Shops = shops, Signs = signs, Roofs = flat, Trim = b.Paint(0xD6D2C6), Inside = b.Plaster(0xE6E0D2), Window = CityWindow.Lines, MinFloors = 9, MaxFloors = 22, MinWidth = 17f, MaxWidth = 23f, Sidewalk = 6f, Behind = 0.5f, Others = new[] { old }, Mix = 0.34f,
            };
            var wood = new CityStyle
            {
                Walls = new[] { b.Planks(0x9A7452), b.Planks(0xB08A60), b.Planks(0x7FA09A), b.Plaster(0xE0D0B0) }, Shops = new[] { b.Shops(0x7A5A40, 0x3FA98A) }, Signs = new[] { "FRUIT", "FISH", "BOATS", "CURRY" }, Roof = CityRoof.Gable, Roofs = new[] { b.Corrugated(0xB5603F), b.Corrugated(0x8A9A94), b.RoofTiles(0xB0603A) }, Trim = b.Paint(0xE6DCC6), Accents = new[] { b.Paint(0x3F7A6A), white }, Inside = b.Planks(0xC9A878),
                Window = CityWindow.Shutters, MinFloors = 1, MaxFloors = 2, MinWidth = 9f, MaxWidth = 13f, Sidewalk = 4f, Behind = 0.9f, Alleys = 0.4f, Tables = 0.3f,
            };
            b.Horizon(b.Grass(0x7FA458, 0x6A8E48), old, 0.045f);

            CityRoad Way(float width, CityStyle style, params float[] spots) => b.Road(width, style, asphalt, paving, spots);
            // The old city
            var na = Way(15f, old, -156f, 340f, -156f, 236f, -156f, 164f, -62f, 158f, -62f, 24f, -62f, -46f);
            var middle = Way(18f, old, -62f, 216f, 10f, 216f, 90f, 216f, 340f, 222f);
            Way(13f, old, -156f, 236f, -62f, 236f, -62f, 158f);
            Way(13f, old, -62f, 236f, -62f, 340f);
            Way(13f, old, -156f, 290f, 60f, 290f, 340f, 290f);
            Way(13f, old, 10f, 340f, 10f, 158f, 10f, 24f);
            Way(13f, old, -62f, 158f, 10f, 158f, 90f, 154f, 166f, 152f);
            Way(13f, old, 90f, 340f, 90f, 216f, 90f, 154f, 92f, 24f);
            Way(13f, old, -62f, 92f, 10f, 92f, 92f, 90f, 166f, 90f);
            // Chinatown
            Way(14f, china, -62f, -46f, 10f, -62f, 94f, -96f, 166f, -120f);
            Way(11f, china, -52f, -92f, 10f, -112f, 82f, -146f, 84f, -180f);
            Way(10f, china, -52f, -92f, -62f, -46f);
            foreach (float x in new[] { -20f, 34f, 70f })
                Way(9f, china, x, x < 0f ? -56f : x < 40f ? -72f : -86f, x, x < 0f ? -102f : x < 40f ? -123f : -140f);
            Way(13f, old, -62f, 24f, 10f, 24f);
            Way(13f, old, 10f, 24f, 10f, -62f);
            Way(13f, old, 92f, 24f, 94f, -96f);
            // The street with the train above it
            var sukhumvit = Way(22f, tower, 10f, TRAIN, 340f, TRAIN);
            var silom = Way(18f, tower, 166f, 340f, 166f, -180f, 166f, -340f);
            Way(14f, tower, 236f, 340f, 236f, -340f);
            Way(14f, tower, 302f, 340f, 302f, -340f);
            foreach (float z in new[] { 154f, 90f, -44f, -120f })
                Way(13f, tower, 166f, z, 340f, z);
            Way(14f, tower, -40f, -180f, 84f, -180f, 166f, -180f, 340f, -180f);
            Way(13f, tower, -40f, -180f, -42f, -340f);
            Way(13f, tower, 20f, -180f, 20f, -340f);
            Way(14f, tower, -42f, -292f, 340f, -292f);
            // The other side of the river
            var thon = Way(13f, wood, -340f, 250f, -262f, 246f, -266f, 150f, -316f, 92f, -316f, -30f, -282f, -70f, -240f, -96f, -226f, -152f);
            Way(13f, wood, -262f, 246f, -258f, 340f);
            Way(12f, wood, -340f, 150f, -266f, 150f);
            Way(12f, wood, -340f, -74f, -282f, -70f);
            Way(12f, wood, -340f, -152f, -226f, -152f, -184f, -154f);
            Way(12f, wood, -340f, -240f, -180f, -240f, -144f, -246f);
            Way(12f, wood, -150f, -246f, -152f, -340f);
            Way(12f, wood, -236f, -240f, -236f, -340f);
            Way(12f, wood, -180f, -240f, -176f, -206f);

            b.Quays(river, HALF, stone, 0.03f, 0.97f, 80);
            b.BridgeOver(river, -198f, 240f, HALF, 15f, 3f, deck, stone);
            b.BridgeOver(river, -206f, -42f, HALF, 15f, 3f, deck, b.Paint(0x5F8A74));
            b.BridgeOver(river, -88f, -240f, HALF, 15f, 3f, deck, white, CityBridge.Hanging);
            Way(14f, old, -166f, 236f, -156f, 236f);
            Way(14f, old, -174f, -34f, -150f, -44f, -62f, -46f);
            Way(14f, null, -238f, -50f, -282f, -70f);
            Way(14f, tower, -56f, -234f, -42f, -232f);
            Way(14f, wood, -120f, -247f, -144f, -246f);
            Way(12f, wood, -176f, -154f, -182f, -152f);
            foreach (float x in new[] { -300f, -236f })
                b.Bridge(x, MARKET_Z - 14f, x, MARKET_Z + 14f, 8f, 1.6f, b.Planks(0x8A6A48), b.Planks(0x7A5A40), 1f, false);
            foreach (float x in new[] { -300f, -236f })
                Way(8f, null, x, MARKET_Z + 16f, x, -152f);
            foreach (float x in new[] { -300f, -236f })
                Way(8f, null, x, MARKET_Z - 16f, x, -240f);
            b.BoatRamp(river, -214f, 110f, HALF, 1f, stone);
            b.BoatRamp(river, -214f, 130f, HALF, -1f, stone);
            b.BoatRamp(river, -186f, -84f, HALF, 1f, stone);
            b.BoatRamp(river, -214f, 24f, HALF, -1f, stone);
            b.BoatRamp(river, -194f, 258f, HALF, 1f, stone);

            int arun = b.Point("Temple of Dawn", ARUN_X + 2f, ARUN_Z + 54f, 0, 12f, 18f, 90f);
            int thonburi = b.Point("Thonburi", -262f, 200f, -1, 10f);
            int floating = b.Point("Floating Market", -268f, MARKET_Z + 24f, -1, 9f);
            int palace = b.Point("Grand Palace", PALACE_X + 10f, PALACE_Z - 30f, -1, 10f);
            int field = b.Point("Royal Field", -110f, 200f, -1, 11f);
            int pho = b.Point("Reclining Buddha", PHO_X + 2f, PHO_Z - 24f, -1, 9f);
            int democracy = b.Point("Democracy Monument", 10f, 192f, -1, 9f);
            int yaowarat = b.Point("Chinatown", 32f, -72f, -1, 9f);
            int siam = b.Point("Siam", 166f, 58f, -1, 9f);
            int gold2 = b.Point("Golden Mount", 90f, 170f, -1, 9f);
            int lumphini = b.Point("Lumphini Park", PARK_X, PARK_Z + 34f, -1, 10f);
            int silom2 = b.Point("Silom", 166f, -292f, -1, 10f);
            int sukhum = b.Point("Sukhumvit", 302f, -12f, 1, 12f, 18f, 90f);
            b.Link(arun, thonburi, arun, floating, arun, pho, thonburi, field, floating, lumphini, field, palace, field, democracy, palace, pho, palace, yaowarat, pho, yaowarat, democracy, gold2, gold2, siam, yaowarat, siam, yaowarat, lumphini, lumphini, silom2, siam, sukhum, silom2, sukhum);
            b.LinkByWater(arun, palace);

            Palace(b, white, gold);
            Arun(b, white);
            Pho(b, gold);
            Democracy(b, white, gold);
            Swing(b, white);
            Mount(b, white, gold);
            Train(b);
            Pixels(b);
            b.Skyscraper(262f, 54f, 24f, 24f, 108f, b.Windows(0xE0D6C0), white, 3, 12f);
            b.Skyscraper(196f, -18f, 24f, 24f, 82f, b.Glass(0x88AEB4), white, 2);
            b.Screens(142f, 58f, 0f, 17f, 30f, "SIAM", "BEAUTY", "BANGKOK", "MUSIC");
            Floating(b);
            b.Market(-94f, 222f, 0f, 1, 5, 0xE0484A, 0xF2C23A, 0x3FA98A, 0x4F7AC4);
            b.Market(34f, 180f, 0f, 1, 4, 0xE0484A, 0xF2C23A, 0x3FA98A, 0x4F7AC4);
            b.Market(-20f, -84f, 90f, 1, 2, 0xE0484A, 0xF2C23A);
            Gate(b, -44f, -50f, gold);
            foreach (var spot in new[] { new V3(-196f, 210f, 10f), new V3(-214f, 20f, 190f), new V3(-170f, -96f, 150f), new V3(-92f, -290f, 180f), new V3(-208f, 160f, 0f) })
                LongBoat(b, spot.X, spot.Y, spot.Z);

            b.Vehicles(arun, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(sukhum, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(field, CityVehicleType.Tank);
            b.Vehicles(silom2, CityVehicleType.Tank);
            b.Vehicles(democracy, CityVehicleType.Apc);
            b.Vehicles(floating, CityVehicleType.Quad);
            b.Vehicles(thonburi, CityVehicleType.Apc);
            b.Vehicles(yaowarat, CityVehicleType.Quad);
            b.Vehicles(pho, CityVehicleType.Jeep);
            b.Vehicles(siam, CityVehicleType.Apc);
            b.Vehicles(lumphini, CityVehicleType.Jeep);
            b.Vehicles(gold2, CityVehicleType.Quad);
            b.VehicleAt(CityVehicleType.TransportHelicopter, -290f, -106f, 90f);
            b.VehicleAt(CityVehicleType.TransportHelicopter, 268f, 60f, 270f);
            b.Turret(CityTurretType.AntiAir, -126f, 212f, 270f);
            b.Turret(CityTurretType.AntiAir, 130f, -218f, 0f);
            b.Turret(CityTurretType.MachineGun, PALACE_X + 30f, PALACE_Z - 44f, 180f);
            b.Turret(CityTurretType.MachineGun, -258f, 74f, 90f);
            b.Turret(CityTurretType.AntiTank, 28f, 200f, 200f);
            b.Turret(CityTurretType.AntiTank, 150f, 40f, 270f);
            b.Turret(CityTurretType.AntiTank, 184f, -276f, 0f);
            b.Turret(CityTurretType.MachineGun, -170f, -28f, 270f);
            b.Metro(148f, -8f, 0f, "MRT");
            b.Metro(108f, 200f, 90f, "MRT");

            b.Avenue(middle, CityTree.Round, 18f, 3f, 0.9f);
            b.Avenue(silom, CityTree.Round, 22f, 3f, 0.9f);
            b.Avenue(na, CityTree.Round, 22f, 3f, 0.9f);
            b.Avenue(thon, CityTree.Palm, 20f, 3f, 1f);
            b.Bus(60f, 218f, 90f, 0xE0484A);
            b.Bus(168f, 120f, 0f, 0x4F7AC4);
            b.Life(grass, CityTree.Round, 0.28f, new[] { 0xF06AA8, 0xE9C84B, 0x3FA98A, 0xF0EDE4, 0xB9BEC2, 0x26282B, 0xE0742E }, b.FoodCart, b.FoodCart, b.Planter, b.Kiosk);
            b.Scatter(34, 30f, 20f, 290f, 24f, (x, z) => Mumbai.Rickshaw(b, x, z, b.Random.Range(0f, 360f)), (x, z) => !InPalace(x, z) && !InPark(x, z) && river.Distance(x, z) > HALF + 9f && Canal(x, z) > 12f);
            b.Scatter(60, PARK_X, PARK_Z, 74f, 7f, (x, z) => b.Tree(b.Random.Pick(CityTree.Round, CityTree.Palm, CityTree.Banyan), x, z, 1f), (x, z) => InPark(x, z) && Pond(x, z) > 1.12f);
            b.Scatter(40, -282f, -120f, 54f, 6f, (x, z) => b.Tree(b.Random.Pick(CityTree.Palm, CityTree.Banana), x, z, 1f), (x, z) => In(x, z, -282f, -120f, 40f, 30f));

            b.Map.Radius = 326f;
            b.Map.Sky = new CitySky { Sun = 0xFFE8C4, SunPitch = 42f, SunYaw = 235f, Sky = 0x7FB8D8, Fog = 0xD9DCD4, FogDensity = 0.0014f };
            b.Map.Eye = new V3(-200f, 40f, 30f);
            b.Map.Target = new V3(-112f, 12f, 104f);
            return b.Finish();
        }

        /// <summary>
        /// A spire that gets thinner in rings, as on every temple here
        /// </summary>
        private static void Chedi(CityBuilder b, float x, float y, float z, float size, int surface, int tip)
        {
            b.Box(x, y - 1f, z, size * 2.6f, size * 0.5f + 1f, size * 2.6f, surface);
            b.Box(x, y + size * 0.5f, z, size * 2.2f, size * 0.35f, size * 2.2f, surface);
            b.Round(x, y + size * 0.85f, z, 14, surface, true, size, 0f, size * 1.02f, size * 0.3f, size * 0.86f, size * 0.9f, size * 0.5f, size * 1.4f, size * 0.42f, size * 1.5f);
            b.Box(x, y + size * 2.3f, z, size * 0.8f, size * 0.3f, size * 0.8f, surface, -1, 0f, false);
            b.Round(x, y + size * 2.6f, z, 10, tip, false, size * 0.42f, 0f, size * 0.34f, size * 0.5f, size * 0.36f, size * 0.52f, size * 0.24f, size * 1.1f, size * 0.26f, size * 1.12f, size * 0.1f, size * 2f, 0f, size * 3.2f);
        }

        /// <summary>
        /// A temple hall with three steep roofs over each other
        /// </summary>
        private static void Wat(CityBuilder b, float x, float z, float yaw, float width, float depth, float height, int first, int second, int white, int gold)
        {
            b.Landmark(x, z, yaw, width + 6f, depth + 8f, () =>
            {
                b.Box(0f, -1f, 0f, width + 4f, 1.6f, depth + 6f, white);
                foreach (float end in new[] { 0f, 180f })
                    b.At(0f, 0f, 0f, end, () => b.Ramp(0f, -0.2f, -depth / 2f - 4.2f, 4f, 0.8f, 2.6f, white));
                b.Hall(0f, 0.6f, 0f, width - 3f, height, depth - 3f, b.Windows(0xF8F2E4, 0x8A6A2E), white);
                int count = (int)(depth / 3.2f);
                for (int i = 0; i < count; i++)
                    foreach (float side in new[] { -1f, 1f })
                        b.Box(side * (width / 2f + 0.6f), 0.6f, -depth / 2f + 1f + i * (depth - 2f) / (count - 1f), 0.7f, height, 0.7f, gold);
                for (int i = 0; i < 4; i++)
                    foreach (float end in new[] { -1f, 1f })
                        b.Box(-width / 2f + 1f + i * (width - 2f) / 3f, 0.6f, end * (depth / 2f + 1.6f), 0.7f, height, 0.7f, gold);
                for (int tier = 0; tier < 3; tier++)
                {
                    float wide = width + 3.4f - tier * width * 0.22f, deep = depth + 5f - tier * depth * 0.2f, y = height + 0.6f + tier * width * 0.17f, rise = wide * (0.42f + tier * 0.16f);
                    b.Gable(0f, y, 0f, deep, wide, rise, first, tier == 2 ? gold : white, 90f);
                    b.Gable(0f, y + rise * 0.3f + 0.1f, 0f, deep * 0.94f, wide * 0.7f, rise * 0.7f, second, gold, 90f);
                    foreach (float end in new[] { -1f, 1f })
                    {
                        foreach (float side in new[] { -1f, 1f })
                            b.Beam(new V3(side * wide / 2f, y, end * deep / 2f), new V3(0f, y + rise, end * deep / 2f), 0.35f, 0.4f, gold, false);
                        b.Beam(new V3(0f, y + rise, end * deep / 2f), new V3(0f, y + rise + 2.2f, end * (deep / 2f + 1f)), 0.3f, 0.3f, gold, false);
                    }
                }
            });
        }

        private static void Palace(CityBuilder b, int white, int gold)
        {
            int orange = b.RoofTiles(0xD97A2E), green = b.RoofTiles(0x2F8A5A), blue = b.RoofTiles(0x3F5FA8), wall = b.Plaster(0xF8F4EA);
            float west = PALACE_X - 48f, east = PALACE_X + 50f, south = PALACE_Z - 52f, north = PALACE_Z + 52f;
            b.LongWall(west, north, east, north, 4.4f, 1.4f, wall, true);
            b.LongWall(east, north, east, PALACE_Z + 6f, 4.4f, 1.4f, wall, true);
            b.LongWall(east, PALACE_Z - 6f, east, south, 4.4f, 1.4f, wall, true);
            b.LongWall(east, south, PALACE_X + 7f, south, 4.4f, 1.4f, wall, true);
            b.LongWall(PALACE_X - 7f, south, west, south, 4.4f, 1.4f, wall, true);
            b.LongWall(west, south, west, PALACE_Z - 6f, 4.4f, 1.4f, wall, true);
            b.LongWall(west, PALACE_Z + 6f, west, north, 4.4f, 1.4f, wall, true);
            foreach (float x in new[] { west, east })
                foreach (float z in new[] { south, north })
                {
                    b.OnGround(x, z, 0f, () => { b.Box(0f, -1f, 0f, 4f, 7.4f, 4f, wall); b.Round(0f, 6.4f, 0f, 8, white, false, 2.4f, 0f, 1.4f, 1.4f, 1f, 2.4f, 0f, 5f); });
                    b.Reserve(x, z, 4f, 4f);
                }
            // The temple of the emerald Buddha, a golden chedi, the library and the pantheon
            Wat(b, PALACE_X + 22f, PALACE_Z + 24f, 90f, 15f, 32f, 9f, orange, green, white, gold);
            b.OnGround(PALACE_X - 30f, PALACE_Z + 34f, 0f, () => { b.Cylinder(0f, -1f, 0f, 9f, 1.8f, white, 20); Chedi(b, 0f, 0.8f, 0f, 6f, gold, gold); });
            b.Reserve(PALACE_X - 30f, PALACE_Z + 34f, 19f, 19f);
            b.Landmark(PALACE_X - 30f, PALACE_Z + 11f, 0f, 14f, 14f, () =>
            {
                b.Box(0f, -1f, 0f, 13f, 2f, 13f, white);
                b.Ramp(0f, -0.1f, -7.6f, 3f, 1.1f, 2.6f, white);
                b.Hall(0f, 1f, 0f, 8f, 6.6f, 8f, b.Plaster(0xE0C060), green);
                for (int side = 0; side < 4; side++)
                    b.At(0f, 1f, 0f, side * 90f, () => { for (int i = 0; i < 4; i++) b.Box(-5.1f + i * 3.4f, 0f, -5.1f, 0.5f, 6.6f, 0.5f, blue); });
                for (int i = 0; i < 6; i++)
                    b.Taper(0f, 7.6f + i * 1.5f, 0f, 12.6f - i * 2f, 12.6f - i * 2f, 1.5f, 9.6f - i * 1.7f, 9.6f - i * 1.7f, i % 2 == 0 ? green : orange);
                b.Round(0f, 16.4f, 0f, 8, gold, false, 1.2f, 0f, 0.8f, 1.6f, 0.3f, 4f, 0f, 9f);
            });
            // The palace with its western walls and Thai roofs
            int windows = b.Windows(0xF4E6C4, 0x5A6A6A);
            b.Landmark(PALACE_X - 8f, PALACE_Z - 14f, 0f, 74f, 20f, () =>
            {
                b.Hall(0f, -1f, 0f, 70f, 11.5f, 14f, windows, white);
                foreach (float side in new[] { -27f, 0f, 27f })
                {
                    b.Box(side, -1f, -7.8f, 9f, 11.5f, 2.6f, b.Plaster(0xF8EED4));
                    for (int tier = 0; tier < 3; tier++)
                        b.Gable(side, 10.5f + tier * 2f, 0f, 19f - tier * 2f, 15f - tier * 3.4f, 7f - tier * 1.2f, tier == 1 ? green : orange, gold, 90f);
                    b.Round(side, 18f, 0f, 8, gold, false, 1.9f, 0f, 1.3f, 2f, 0.9f, 3f, 0.3f, 7f, 0f, side == 0f ? 14f : 11f);
                }
                b.Gable(0f, 10.5f, 0f, 70f, 15f, 5.4f, orange, white);
                b.Gable(0f, 12.8f, 0f, 66f, 8.6f, 3.3f, green, white);
            });
            // Guards of stone at the gate
            foreach (float side in new[] { -1f, 1f })
            {
                b.OnGround(PALACE_X + 42f, PALACE_Z + side * 9f, 90f, () =>
                {
                    b.Box(0f, -0.5f, 0f, 2.4f, 1.6f, 2.4f, white);
                    int skin = b.Paint(side < 0f ? 0x3F8A5A : 0xB5483A);
                    b.Round(0f, 1.1f, 0f, 10, skin, true, 0.9f, 0f, 0.8f, 1.6f, 1.1f, 2.6f, 1f, 3.4f, 0.4f, 3.8f);
                    b.Round(0f, 4.8f, 0f, 10, skin, false, 0.4f, 0f, 0.65f, 0.4f, 0.5f, 1.1f);
                    b.Round(0f, 5.8f, 0f, 10, gold, false, 0.7f, 0f, 0.4f, 0.7f, 0f, 2f);
                    b.Box(0f, 1f, -1.1f, 0.3f, 3.4f, 0.3f, gold, -1, 0f, false);
                });
                b.Reserve(PALACE_X + 42f, PALACE_Z + side * 9f, 3f, 3f);
            }
        }

        /// <summary>
        /// Wat Arun, the steep white tower at the river with four small ones around it
        /// </summary>
        private static void Arun(CityBuilder b, int white)
        {
            int pale = b.Stone(0xE6DECC), green = b.Paint(0x7FA08A), rose = b.Paint(0xC9A08A), gold = b.Paint(0xD9B04A);
            void Prang(float x, float y, float z, float size)
            {
                for (int i = 0; i < 3; i++)
                {
                    b.Box(x, y + i * size * 0.5f, z, size * (2.1f - i * 0.36f), size * 0.5f, size * (2.1f - i * 0.36f), pale);
                    b.Box(x, y + i * size * 0.5f + size * 0.38f, z, size * (2.18f - i * 0.36f), size * 0.1f, size * (2.18f - i * 0.36f), i % 2 == 0 ? green : rose, -1, 0f, false);
                }
                b.Round(x, y + size * 1.5f, z, 12, pale, true, size * 0.62f, 0f, size * 0.52f, size * 0.9f, size * 0.56f, size * 1f, size * 0.5f, size * 2.2f, size * 0.32f, size * 3.1f, 0f, size * 3.6f);
                for (int i = 0; i < 8; i++)
                    b.Box(x + CityMath.Sin(i * 45f) * size * 0.52f, y + size * 2.5f, z + CityMath.Cos(i * 45f) * size * 0.52f, size * 0.14f, size * 1.3f, size * 0.14f, i % 2 == 0 ? white : green, -1, i * 45f, false);
                b.Cylinder(x, y + size * 5f, z, size * 0.05f, size * 0.7f, gold, 6, false);
            }
            b.Landmark(ARUN_X, ARUN_Z, 90f, 56f, 56f, () =>
            {
                b.Box(0f, -1f, 0f, 46f, 1.6f, 46f, pale);
                for (int i = 0; i < 3; i++)
                    b.Box(0f, 0.6f + i * 3.2f, 0f, 28f - i * 6f, 3.2f, 28f - i * 6f, i % 2 == 0 ? white : pale);
                for (int side = 0; side < 4; side++)
                    b.At(0f, 0f, 0f, side * 90f, () =>
                    {
                        b.Ramp(0f, -0.1f, -24f, 5f, 0.7f, 2.4f, pale);
                        b.Ramp(0f, 0.6f, -16.4f, 4f, 6.4f, 11f, pale);
                        foreach (float half in new[] { -2.3f, 2.3f })
                            b.Beam(new V3(half, 1f, -21.8f), new V3(half, 7.6f, -11.4f), 0.4f, 1.2f, white);
                        for (int i = -4; i <= 4; i++)
                            if (Math.Abs(i) > 0)
                                b.Box(i * 2.9f, 2.9f, -14.06f, 1.6f, 0.7f, 0.14f, i % 2 == 0 ? green : rose, -1, 0f, false);
                        b.At(0f, 0f, 0f, 45f, () => Prang(0f, 0.6f, -25.6f, 2.5f));
                    });
                Prang(0f, 10.2f, 0f, 7.6f);
            });
        }

        private static void Pho(CityBuilder b, int gold)
        {
            int white = b.Paint(0xF8F4EA), orange = b.RoofTiles(0xC9662E), green = b.RoofTiles(0x2F7A5A), tile = b.Paint(0x3F7A8A), black = b.Paint(0x2A2624);
            Wat(b, PHO_X - 17f, PHO_Z + 9f, 90f, 13f, 26f, 8f, orange, green, white, gold);
            // The Buddha lies under an open roof
            b.Landmark(PHO_X + 21f, PHO_Z + 8f, 90f, 34f, 17f, () =>
            {
                b.Box(0f, -1f, 0f, 33f, 1.5f, 16f, white);
                for (int i = 0; i < 7; i++)
                    foreach (float row in new[] { -7f, 7f })
                        b.Box(-15f + i * 5f, 0.5f, row, 0.8f, 9f, 0.8f, white);
                b.Gable(0f, 9.5f, 0f, 35f, 18f, 6.4f, orange, gold);
                b.Gable(0f, 11.7f, 0f, 32f, 12f, 4.3f, green, gold);
                b.Box(0f, 0.5f, 1f, 27f, 1f, 5f, tile);
                b.Beam(new V3(-7f, 3.2f, 1f), new V3(12.4f, 2.4f, 1f), 3f, 2.8f, gold);
                b.Beam(new V3(-9f, 3.9f, 1f), new V3(0f, 3.4f, 1f), 3.2f, 3.6f, gold);
                b.Box(12.6f, 1.5f, 1f, 1.2f, 3.2f, 2.8f, gold);
                // The head rests on a hand and looks out of the hall
                b.Round(-11.4f, 3.4f, 0.6f, 14, gold, true, 1f, 0f, 1.7f, 0.9f, 1.95f, 2f, 1.8f, 3f, 1.2f, 3.8f, 0.7f, 4.2f, 0.6f, 4.8f, 0f, 6f);
                foreach (float eye in new[] { -0.75f, 0.75f })
                {
                    b.Box(-11.4f + eye, 5.5f, -1.34f, 0.8f, 0.16f, 0.14f, black, -1, 0f, false);
                    b.Box(-11.4f + eye, 5.95f, -1.3f, 0.9f, 0.12f, 0.14f, tile, -1, 0f, false);
                    b.Box(-11.4f + eye * 2.55f, 4.7f, 0.5f, 0.3f, 1.9f, 0.6f, gold, -1, 0f, false);
                }
                b.Box(-11.4f, 4.9f, -1.4f, 0.36f, 0.8f, 0.3f, gold, -1, 0f, false);
                b.Box(-11.4f, 4.45f, -1.25f, 0.9f, 0.2f, 0.16f, b.Paint(0xB5483A), -1, 0f, false);
                b.Beam(new V3(-8.6f, 2f, -1.4f), new V3(-12.6f, 2.2f, -1.6f), 0.9f, 0.9f, gold, false);
                b.Beam(new V3(-12.6f, 2.2f, -1.6f), new V3(-13.2f, 4.6f, -0.4f), 0.9f, 0.8f, gold, false);
                b.Beam(new V3(-7.6f, 4.6f, -0.9f), new V3(3.6f, 4.2f, -0.8f), 0.9f, 0.9f, gold, false);
                for (int fold = 0; fold < 6; fold++)
                    b.Beam(new V3(-6f + fold * 3f, 4.6f - fold * 0.14f, -0.56f), new V3(-5f + fold * 3f, 1.6f, -0.56f), 0.14f, 0.14f, b.Paint(0xB58420), false);
                b.Box(-11.2f, 1.5f, 1f, 2.6f, 1.6f, 2.6f, tile);
                b.Box(13.24f, 2f, 1f, 0.06f, 2f, 2f, black, -1, 0f, false);
            });
            int[] colors = { b.Paint(0x3F8A6A), white, b.Paint(0xE0B03A), b.Paint(0x3F5FA8) };
            for (int i = 0; i < 4; i++)
            {
                float x = PHO_X - 27f + i * 9f;
                int number = i;
                b.OnGround(x, PHO_Z - 14f, 0f, () => Chedi(b, 0f, 0f, 0f, 2.6f, colors[number], gold));
                b.Reserve(x, PHO_Z - 14f, 8f, 8f);
            }
        }

        private static void Democracy(CityBuilder b, int white, int gold)
        {
            int cream = b.Concrete(0xE6DCC4);
            b.RoundPlaza(10f, 216f, 15f, b.Paving(0xD6CDB8));
            b.OnGround(10f, 216f, 0f, () =>
            {
                b.Cylinder(0f, -0.5f, 0f, 5f, 1.3f, cream, 20);
                b.Cylinder(0f, 0.8f, 0f, 2f, 4f, cream, 8);
                b.Box(0f, 4.8f, 0f, 2.6f, 1f, 1.6f, gold);
                for (int i = 0; i < 4; i++)
                    b.At(0f, 0f, 0f, 45f + i * 90f, () =>
                    {
                        b.Taper(0f, -0.5f, -9f, 1.4f, 4.6f, 20f, 0.7f, 2f, cream, -1, 0f, true, 0f, 1f);
                        b.Box(0f, 2f, -11.3f, 1.5f, 3f, 0.3f, white, -1, 0f, false);
                    });
            });
            b.Reserve(10f, 216f, 24f, 24f);
        }

        private static void Swing(CityBuilder b, int white)
        {
            int red = b.Paint(0xC9382E);
            b.OnGround(-36f, 60f, 0f, () =>
            {
                b.Box(0f, -0.5f, 0f, 12f, 1f, 7f, white);
                foreach (float side in new[] { -3.2f, 3.2f })
                {
                    b.Taper(side, 0.5f, 0f, 0.9f, 0.9f, 20f, 0.6f, 0.6f, red, -1, 0f, true, -side * 0.2f);
                    foreach (float lean in new[] { -2.4f, 2.4f })
                        b.Beam(new V3(side * 1.1f, 0.5f, lean), new V3(side * 0.86f, 13f, 0f), 0.5f, 0.5f, red);
                }
                b.Box(0f, 18.4f, 0f, 7.6f, 0.7f, 0.8f, red, -1, 0f, false);
                b.Box(0f, 20.2f, 0f, 9f, 0.9f, 1f, red, -1, 0f, false);
                b.Taper(0f, 21.1f, 0f, 6f, 0.7f, 2f, 1f, 0.3f, red, -1, 0f, false);
            });
            b.Reserve(-36f, 60f, 13f, 9f);
        }

        /// <summary>
        /// The golden mount, a white hill of stone with a way around it and a chedi on top
        /// </summary>
        private static void Mount(CityBuilder b, int white, int gold)
        {
            int rock = b.Stone(0xC9BFA8), green = b.Paint(0x5F8A48);
            b.Landmark(50f, 250f, 0f, 36f, 36f, () =>
            {
                b.Round(0f, -1f, 0f, 16, rock, true, 16f, 0f, 14.6f, 5f, 11.4f, 9f, 9f, 11f);
                b.Cylinder(0f, 9.6f, 0f, 9.6f, 0.6f, white, 16);
                b.Box(0f, 10.2f, 0f, 11f, 5f, 11f, white);
                for (int i = 0; i < 16; i++)
                    b.Round(CityMath.Sin(i * 22.5f + 8f) * 13.4f, 3f + i % 3 * 1.6f, CityMath.Cos(i * 22.5f + 8f) * 13.4f, 7, green, false, 0.6f, 0f, 1.5f, 0.7f, 0.9f, 1.8f, 0f, 2.2f);
                Chedi(b, 0f, 15f, 0f, 3.8f, gold, gold);
                b.Ramp(0f, -0.5f, -18f, 3f, 5f, 9f, white);
            });
        }

        private static void Train(CityBuilder b)
        {
            int concrete = b.Concrete(0xBDB8AC), grey = b.Paint(0xE6E4DC), blue = b.Paint(0x2F5FA8), glass = b.Paint(0x3A4A56), red = b.Paint(0xC9382E), roof = b.Paint(0xD0D4D2);
            const float HIGH = 11f;
            for (float x = 44f; x < 372f; x += 24f)
            {
                if (Math.Abs(x - 92f) < 9f || Math.Abs(x - 166f) < 11f || Math.Abs(x - 236f) < 9f || Math.Abs(x - 302f) < 9f)
                    continue;
                b.OnGround(x, TRAIN, 0f, () => { b.Box(0f, -0.5f, 0f, 1.7f, HIGH - 0.5f, 1.7f, concrete); b.Taper(0f, HIGH - 2.4f, 0f, 1.7f, 1.8f, 1.8f, 2f, 8f, concrete); });
                b.Reserve(x, TRAIN, 2.6f, 2.6f);
            }
            float ground = b.Height(200f, TRAIN);
            b.At(0f, ground, TRAIN, 0f, () =>
            {
                b.Box(208f, HIGH - 0.6f, 0f, 352f, 1f, 8.6f, concrete);
                foreach (float side in new[] { -4.2f, 4.2f })
                    b.Box(208f, HIGH + 0.4f, side, 352f, 1f, 0.3f, concrete);
                foreach (float side in new[] { -2.8f, -1.3f, 1.3f, 2.8f })
                    b.Box(208f, HIGH + 0.4f, side, 352f, 0.16f, 0.12f, glass, -1, 0f, false);
                foreach (var spot in new[] { new V3(84f, -2f, 0f), new V3(252f, 2f, 0f) })
                    for (int i = 0; i < 3; i++)
                    {
                        b.Box(spot.X + i * 15.4f, HIGH + 0.7f, spot.Y, 15f, 3.2f, 2.8f, grey);
                        b.Box(spot.X + i * 15.4f, HIGH + 2f, spot.Y, 14.4f, 1.1f, 2.86f, glass, -1, 0f, false);
                        b.Box(spot.X + i * 15.4f, HIGH + 1f, spot.Y, 15.04f, 0.4f, 2.88f, i % 2 == 0 ? blue : red, -1, 0f, false);
                    }
                // Two stations
                foreach (float x in new[] { 130f, 270f })
                {
                    foreach (float side in new[] { -6.4f, 6.4f })
                    {
                        b.Box(x, HIGH - 0.6f, side, 40f, 1.8f, 4f, concrete);
                        for (int i = 0; i < 6; i++)
                            b.Box(x - 17.5f + i * 7f, HIGH + 1.2f, side * 1.2f, 0.4f, 4.4f, 0.4f, grey);
                    }
                    b.Gable(x, HIGH + 5.6f, 0f, 42f, 19f, 2.4f, roof, roof);
                }
            });
            foreach (float x in new[] { 118f, 284f })
                foreach (float side in new[] { -1f, 1f })
                {
                    // Stairs up to the platform
                    float z = TRAIN + side * 13.4f;
                    b.OnGround(x, z, side > 0f ? 270f : 270f, () => { b.Ramp(0f, -0.2f, 0f, 3f, HIGH + 1.4f, 20f, concrete); });
                    b.Reserve(x, z, 21f, 4f);
                    b.At(x - 12f, b.Height(x, z), z, 0f, () => { b.Box(0f, HIGH - 0.6f, 0f, 5f, 1.8f, 3.6f, concrete); b.Box(0f, HIGH - 0.6f, -side * 3f, 5f, 1.8f, 4f, concrete); });
                }
        }

        /// <summary>
        /// The tower that looks as if parts of it had fallen out
        /// </summary>
        private static void Pixels(CityBuilder b)
        {
            int glass = b.Glass(0x5F7F90), dark = b.Glass(0x3A4A56), white = b.Paint(0xD9DCDA);
            b.Landmark(206f, -236f, 0f, 30f, 30f, () =>
            {
                b.Hall(0f, -1f, 0f, 26f, 30f, 26f, glass, white);
                b.Box(0f, 29f, 0f, 20f, 92f, 20f, dark);
                const float CELL = 3.25f;
                for (int face = 0; face < 4; face++)
                    b.At(0f, 29f, 0f, face * 90f, () =>
                    {
                        for (int row = 0; row < 28; row++)
                            for (int i = 0; i < 8; i++)
                            {
                                // A band of holes goes around the tower
                                float band = (row - 4f) / 3f - (i + face * 8f) * 0.28f;
                                band -= (float)Math.Floor(band / 9f) * 9f;
                                if (band < 2.2f && CityMath.Fractal(i * 0.9f + face * 8f, row * 0.9f, 7, 1) > 0.3f)
                                    continue;
                                b.Box(-11.37f + i * CELL, row * CELL, -11.5f, CELL, CELL, 3f, glass, -1, 0f, false);
                            }
                    });
                b.Solid(0f, 29f, 0f, 26f, 91f, 26f);
                b.Box(0f, 120f, 0f, 24f, 1f, 24f, white);
            });
        }

        private static void Gate(CityBuilder b, float x, float z, int gold)
        {
            int red = b.Paint(0xC9302E), green = b.RoofTiles(0x2F7A5A);
            b.OnGround(x, z, 102f, () =>
            {
                foreach (float side in new[] { -9.4f, 9.4f })
                    b.Cylinder(side, -0.5f, 0f, 0.8f, 10f, red, 12);
                b.Box(0f, 8.4f, 0f, 20f, 1.6f, 1.2f, red, -1, 0f, false);
                b.Sign("CHINATOWN", 0f, 8.6f, -0.7f, 0f, 1.2f, gold);
                b.Gable(0f, 10f, 0f, 22f, 4f, 1.8f, green, red);
                b.Gable(0f, 12f, 0f, 9f, 3.4f, 1.8f, green, red);
            });
            foreach (float side in new[] { -9.4f, 9.4f })
                b.Reserve(x - side * 0.2f, z + side, 2f, 2f);
        }

        private static void Floating(CityBuilder b)
        {
            int wood = b.Planks(0x8A6A48), post = b.Paint(0x6A4E38);
            int[] cloths = { b.Paint(0xE0484A), b.Paint(0xF2C23A), b.Paint(0x3FA98A), b.Paint(0x4F7AC4) };
            foreach (float side in new[] { -1f, 1f })
                for (int i = 0; i < 4; i++)
                {
                    float x = -288f + i * 22f;
                    if (Math.Abs(x + 236f) < 8f || Math.Abs(x + 300f) < 8f)
                        continue;
                    b.At(x, 4.6f, MARKET_Z + side * 12f, side > 0f ? 0f : 180f, () =>
                    {
                        b.Box(0f, 0.1f, 0f, 14f, 0.35f, 7f, wood);
                        foreach (float sx in new[] { -6f, 0f, 6f })
                            foreach (float sz in new[] { -3f, 3f })
                                b.Box(sx, -6f, sz, 0.3f, 9.4f, 0.3f, post);
                        b.Gable(0f, 3.4f, 0f, 9f, 15f, 1.6f, cloths[i], post, 90f);
                    });
                }
            for (int i = 0; i < 7; i++)
                LongBoat(b, -312f + i * 18f, MARKET_Z + (i % 2 == 0 ? 3f : -3f), 90f);
        }

        private static void LongBoat(CityBuilder b, float x, float z, float yaw)
        {
            int wood = b.Paint(b.Random.Pick(0x7A5234, 0x8A5E3A, 0x5E4530));
            int[] goods = { b.Paint(0xE9A23A), b.Paint(0xE0484A), b.Paint(0x6FA848), b.Paint(0xF2D24B) };
            b.At(x, 0f, z, yaw, () =>
            {
                b.Box(0f, -0.4f, 0f, 1.5f, 0.9f, 8f, wood);
                b.Beam(new V3(0f, 0.2f, -4f), new V3(0f, 1.3f, -7f), 0.9f, 0.5f, wood, false);
                b.Beam(new V3(0f, 0.2f, 4f), new V3(0f, 0.8f, 6f), 1f, 0.5f, wood, false);
                for (int i = 0; i < 4; i++)
                    b.Box(0f, 0.45f, -2.6f + i * 1.5f, 1.1f, 0.4f, 1.1f, goods[i], -1, 0f, false);
                b.Gable(0f, 2f, 1f, 2f, 4f, 0.5f, goods[b.Random.Range(0, 4)], wood, 0f, false);
                foreach (float end in new[] { -0.8f, 2.8f })
                    foreach (float side in new[] { -0.7f, 0.7f })
                        b.Box(side, 0.4f, end, 0.08f, 1.7f, 0.08f, wood, -1, 0f, false);
            });
        }
    }
}

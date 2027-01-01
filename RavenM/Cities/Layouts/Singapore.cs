using System;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Singapore around its bay: the towers and Chinatown in the west, the three hotels with a ship on top and the giant trees of the gardens in the east.
    /// </summary>
    public static class Singapore
    {
        private static readonly float[] RIVER = { -30f, 50f, -96f, 62f, -160f, 84f, -230f, 74f, -300f, 96f, -384f, 88f, -470f, 90f };

        private const float HALF = 13f, SOUTH = -262f;

        public static CityMap Build()
        {
            var b = new CityBuilder("singapore", "Singapore", 1819);
            b.Grows(CityTree.Round, CityTree.Banyan, CityTree.Flame, CityTree.Round);
            b.Meadow = new CityMeadow { Height = 0.42f, Plants = new[] { CityTree.Fern, CityTree.Banana, CityTree.Bush, CityTree.Fern }, Planted = 1.1f, Flowers = new[] { 0xE0567A, 0xF0EBDF, 0xE9A02E } };
            int stone = b.Stone(0xCFC8B8), paving = b.Paving(0xC4BFB2), grass = b.Grass(0x5F9A44, 0x4C8238), lawn = b.Grass(0x74A850, 0x5F923F), asphalt = b.Asphalt, white = b.Paint(0xF2F0EA), pale = b.Paint(0xE0DCD0), bed = b.Dirt(0x6F6A58, 0x5C584A), concrete = b.Concrete(0xC4C0B6), steel = b.Paint(0xC9CFD2);
            var river = new CityRiver(RIVER, 3);
            float To(float x, float z, float ax, float az, float cx, float cz) => CityMath.DistanceToLine(x, z, ax, az, cx, cz, out _);
            // The bay, and the channels from it to the sea in the south and to the basin in the east. Positive on land.
            float Shore(float x, float z)
            {
                float bay = ((float)Math.Sqrt((x - 16f) * (x - 16f) / (72f * 72f) + (z + 6f) * (z + 6f) / (86f * 86f)) - 1f) * 74f;
                float land = Math.Min(bay, To(x, z, 40f, -60f, 66f, -150f) - 21f);
                land = Math.Min(land, To(x, z, 66f, -150f, 60f, -320f) - 21f);
                land = Math.Min(land, To(x, z, 50f, 50f, 130f, 84f) - 17f);
                land = Math.Min(land, To(x, z, 130f, 84f, 400f, 96f) - 17f);
                land = Math.Min(land, river.Distance(x, z) - HALF);
                return Math.Min(land, z - SOUTH);
            }
            bool InGardens(float x, float z) => x > 152f && z < 40f && z > -222f;
            bool InPadang(float x, float z) => x > -104f && x < -8f && z > 118f && z < 176f;
            bool InFort(float x, float z) => x < -196f && x > -296f && z > 140f && z < 250f;
            float Hill(float x, float z) => 15f * (1f - CityMath.Smooth(12f, 58f, (float)Math.Sqrt((x + 246f) * (x + 246f) + (z - 196f) * (z - 196f))));
            b.Landscape((x, z) => CityMath.Lerp(-5.5f, 5f + Hill(x, z), CityMath.Smooth(-2f, 1.5f, Shore(x, z))), paving);
            b.Cover(bed, (x, z, h) => h < 1f);
            b.Cover(grass, (x, z, h) => h > 1f && (InGardens(x, z) || Hill(x, z) > 1f));
            b.Cover(lawn, (x, z, h) => InPadang(x, z));
            b.NoHouses = (x, z) => Shore(x, z) < 12f || InGardens(x, z) || InPadang(x, z) || InFort(x, z) || x > 92f && x < 156f && z > -96f && z < 64f || x > -70f && x < 40f && z > 76f && z < 120f || x > 96f && z > 108f && z < 162f && x < 200f || x > -214f && x < -90f && z < -214f;

            string[] signs = { "KOPI", "HAWKER", "LAKSA", "HOTEL", "SATAY", "CHILLI CRAB", "TEA", "TAILOR", "GOLD", "DURIAN", "ROTI", "BOOKS" };
            int[] shops = { b.Shops(0xE9E0C9, 0xB5322B), b.Shops(0x3F7A6C, 0xF0EBDF), b.Shops(0x8A3F2E, 0xE9C23C), b.Shops(0x3F5A7A, 0xE0A06C) };
            // Small old shophouses in soft colors
            var shophouse = new CityStyle
            {
                Walls = new[] { b.Plaster(0xF0C9A4), b.Plaster(0x9CD0C4), b.Plaster(0xF0DC94), b.Plaster(0xE9A0A0), b.Plaster(0xA8C4E0), b.Plaster(0xF2EBDA), b.Plaster(0xC4D99C) }, Shops = shops, Signs = signs, Roof = CityRoof.Hip, Roofs = new[] { b.RoofTiles(0xB5603E), b.RoofTiles(0xA25238) }, Trim = white,
                Accents = new[] { b.Paint(0x3F7A6C), b.Paint(0xB5483A), b.Paint(0x3F5A7A), b.Paint(0xE0A03C) }, Inside = b.Plaster(0xF2EBDA), Window = CityWindow.Shutters, MinFloors = 2, MaxFloors = 3, MinWidth = 11f, MaxWidth = 14f, Alleys = 0.06f, Sidewalk = 4f, Behind = 0.9f, Banners = 0.5f, Tables = 0.55f, Coolers = 0.3f,
            };
            var tower = new CityStyle
            {
                Walls = new[] { b.Glass(0x6A9CAA), b.Glass(0x8FB4BC), b.Glass(0x4F7280), b.Windows(0xDDD8CA), b.Glass(0xA8BEC0) }, Signs = signs, Roofs = new[] { b.Concrete(0xB9B6AC), grass }, Trim = pale, Inside = b.Plaster(0xECE9E0), Window = CityWindow.Lines, MinFloors = 14, MaxFloors = 30, MinWidth = 16f, MaxWidth = 21f, Behind = 0.55f, Sidewalk = 5f, Others = new[] { shophouse }, Mix = 0.2f,
            };
            var flats = new CityStyle
            {
                Walls = new[] { b.Plaster(0xF0EBDF), b.Plaster(0xF0D9C0), b.Windows(0xDDD8CA), b.Plaster(0xC9DCE0) }, Shops = shops, Signs = signs, Roofs = new[] { b.Concrete(0xB9B6AC) }, Trim = white,
                Accents = new[] { b.Paint(0xE0805C), b.Paint(0x5FA0B0), b.Paint(0x8FB05C) }, Inside = b.Plaster(0xECE9E0), Window = CityWindow.Balconies, MinFloors = 6, MaxFloors = 13, MinWidth = 15f, MaxWidth = 21f, Coolers = 0.5f, Behind = 0.6f, Others = new[] { shophouse }, Mix = 0.5f, Tables = 0.3f,
            };
            shophouse.Others = new[] { flats };
            shophouse.Mix = 0.1f;
            b.Horizon(grass, flats, 0.35f);
            b.NoDistantHouses = (x, z) => z < SOUTH || x > 200f && z < 110f;

            CityRoad Way(float width, CityStyle style, params float[] spots) => b.Road(width, style, asphalt, paving, spots);
            // The business district
            var raffles = Way(15f, tower, -84f, 32f, -86f, -30f, -74f, -96f, -40f, -150f, -14f, -210f);
            Way(13f, tower, -134f, 36f, -138f, -36f, -130f, -110f, -112f, -190f);
            Way(13f, tower, -190f, 42f, -192f, -40f, -188f, -118f, -182f, -196f);
            Way(13f, tower, -84f, 32f, -134f, 36f, -190f, 42f, -260f, 40f, -330f, 46f);
            var cross = Way(14f, tower, -86f, -30f, -138f, -36f, -192f, -40f, -262f, -44f, -330f, -40f);
            Way(13f, tower, -74f, -96f, -130f, -110f, -188f, -118f, -262f, -122f, -330f, -118f);
            Way(13f, shophouse, -14f, -210f, -60f, -200f, -112f, -190f, -182f, -196f, -262f, -200f, -330f, -196f);
            Way(13f, tower, -40f, -150f, 20f, -158f);
            Way(13f, shophouse, -260f, 40f, -262f, -44f, -262f, -122f, -262f, -200f);
            Way(10f, shophouse, -192f, -80f, -262f, -82f);
            Way(10f, shophouse, -226f, -42f, -226f, -82f, -226f, -120f);
            Way(10f, shophouse, -185f, -158f, -262f, -160f, -320f, -158f);
            // North of the river
            var beach = Way(15f, flats, -78f, 108f, 20f, 112f, 92f, 126f, 180f, 134f, 320f, 136f);
            Way(13f, flats, -330f, 126f, -270f, 130f, -200f, 126f, -140f, 122f, -78f, 108f);
            Way(13f, flats, -140f, 122f, -130f, 186f, -126f, 250f, -124f, 320f);
            Way(13f, flats, -130f, 186f, 0f, 186f, 88f, 188f, 176f, 190f, 310f, 192f);
            Way(13f, shophouse, -320f, 262f, -230f, 264f, -126f, 250f, -40f, 250f, 4f, 250f, 90f, 250f, 180f, 252f, 290f, 250f);
            Way(13f, flats, 20f, 112f, 0f, 186f, 4f, 250f, 6f, 320f);
            Way(13f, flats, 92f, 126f, 88f, 188f, 90f, 250f, 92f, 320f);
            Way(13f, flats, 180f, 134f, 176f, 190f, 180f, 252f, 182f, 310f);
            Way(10f, shophouse, -84f, 186f, -82f, 250f);
            // Marina South
            var bayfront = Way(14f, null, 92f, -158f, 150f, -160f, 156f, -96f, 156f, 0f, 150f, 50f);
            Way(12f, null, 104f, 50f, 150f, 50f, 230f, 50f, 300f, 46f);
            Way(12f, null, 156f, -96f, 220f, -112f, 300f, -104f);
            Way(12f, null, 150f, -160f, 156f, -226f, 240f, -232f, 310f, -228f);
            b.Road(7f, null, paving, -1, 156f, -40f, 200f, -38f, 236f, -60f, 220f, -112f);
            b.Road(7f, null, paving, -1, 200f, -38f, 228f, 6f, 230f, 50f);
            b.Road(7f, null, paving, -1, 236f, -60f, 290f, -50f, 300f, 46f);

            foreach (float x in new[] { -134f, -260f })
                b.BridgeOver(river, x, x < -200f ? 84f : 74f, HALF, 13f, 1.4f, concrete, white);
            // At the mouth of the river, over the channel and over the basin in the north
            b.Bridge(-82f, 32f, -78f, 108f, 15f, 1.8f, concrete, white, 1f, false);
            b.Bridge(20f, -158f, 92f, -158f, 14f, 2.4f, concrete, white);
            b.Bridge(150f, 50f, 150f, 130f, 14f, 2.4f, concrete, white);
            Helix(b, 100f, 46f, 72f, 108f, steel);
            b.CoastRamp(-70f, -20f, -42f, -20f, stone);
            b.CoastRamp(102f, -30f, 74f, -30f, stone);
            b.CoastRamp(190f, 68f, 190f, 96f - 4f, stone);
            b.CoastRamp(-150f, -246f, -150f, -276f, stone, CityVehicleType.AttackBoat);
            b.CoastRamp(280f, -246f, 280f, -276f, stone, CityVehicleType.AttackBoat);
            b.Quays(river, HALF, stone, 0.1f, 0.98f);
            b.Quay(stone, 4f, -384f, SOUTH - 1f, 38f, SOUTH - 1f);
            b.Quay(stone, 4f, 84f, SOUTH - 1f, 384f, SOUTH - 1f);

            int china = b.Point("Chinatown", -244f, -100f, 0, 10f, 18f, 80f);
            int port = b.Point("Tanjong Pagar", -152f, -226f, -1, 12f, 18f, 80f);
            int merlion = b.Point("Merlion Park", -72f, 2f, -1, 9f, 18f, 80f);
            int clarke = b.Point("Fort Canning", -246f, 196f, -1, 11f, 18f, 80f);
            int padang = b.Point("Padang", -52f, 144f, -1, 14f);
            int bugis = b.Point("Bugis", 48f, 220f, -1, 12f);
            int flyer = b.Point("Singapore Flyer", 148f, 156f, -1, 11f, 18f, 80f);
            int sands = b.Point("Marina Bay", 102f, -58f, -1, 11f, 18f, 80f);
            int gardens = b.Point("Gardens by the Bay", 262f, -84f, 1, 12f, 18f, 90f);
            int pier = b.Point("Marina South Pier", 232f, -210f, -1, 11f, 18f, 92f);
            b.Link(gardens, pier, sands, pier, china, port, china, merlion, china, clarke, port, sands, merlion, padang, clarke, padang, padang, bugis, padang, sands, bugis, flyer, flyer, sands, flyer, gardens, sands, gardens, port, merlion);
            b.LinkByWater(merlion, sands, sands, padang, port, pier);

            Hotels(b, 124f, -14f, white);
            Merlion(b, -58f, 4f, white);
            Esplanade(b, 4f, 92f, steel);
            Lotus(b, 96f, 14f, white);
            b.FerrisWheel(128f, 142f, 20f, 27f, white, b.Paint(0x8FB0BC));
            b.DomeHall(-56f, 206f, 0f, 60f, 20f, 13f, 7f, b.Plaster(0xECE6D6), white, b.Paint(0x6FA090));
            b.Mosque(56f, 278f, 180f, 24f, b.Plaster(0xF4EEDC), b.Paint(0xE0B23C), 4, 24f);
            Tooth(b, -288f, -100f);
            foreach (var spot in new[] { new V3(212f, 34f, -76f), new V3(196f, 26f, -84f), new V3(206f, 28f, -58f), new V3(226f, 24f, -88f), new V3(182f, 30f, -66f), new V3(250f, 26f, -24f), new V3(268f, 32f, -18f), new V3(262f, 24f, 4f), new V3(244f, 22f, 12f), new V3(196f, 24f, -180f), new V3(214f, 30f, -190f) })
                Supertree(b, spot.X, spot.Z, spot.Y);
            b.Beam(new V3(182f, 21f, -66f), new V3(206f, 21f, -58f), 1.6f, 0.4f, b.Paint(0xE9C23C), false);
            b.Beam(new V3(206f, 21f, -58f), new V3(212f, 21f, -76f), 1.6f, 0.4f, b.Paint(0xE9C23C), false);
            Shell(b, 196f, 18f, 20f, white);
            Shell(b, 186f, -14f, 16f, white);
            b.Skyscraper(-110f, -4f, 20f, 20f, 138f, b.Windows(0xDDD8CA), white, 2);
            b.Skyscraper(-106f, -62f, 20f, 20f, 128f, b.Glass(0x8FB4BC), white, 1);
            b.Skyscraper(-164f, -76f, 22f, 20f, 118f, b.Glass(0x6A9CAA), white, 2);
            b.Skyscraper(-66f, -152f, 20f, 20f, 108f, b.Glass(0x4F7280), white, 1);
            b.Market(-244f, -66f, 0f, 1, 3, 0xB5322B, 0xE9C23C, 0xB5322B);
            b.Market(48f, 232f, 0f, 1, 4, 0xE9A02E, 0xC93F6B, 0x3F8A5C, 0x2F6B9A);
            // The port at the sea
            int[] boxes = { 0xB5422E, 0x2F6B9A, 0x3F7D4C, 0xE0A02E, 0xD9D6CC };
            foreach (float x in new[] { -200f, -112f })
                b.HarborCrane(x, -248f, 0f, 0x2F6B9A);
            foreach (float z in new[] { -222f, -226f, -236f })
                for (float x = -210f; x < -92f; x += 7.4f)
                    if (Math.Abs(x + 152f) > 18f && b.Random.Chance(0.7f))
                        b.Container(x, z, 90f, b.Random.Pick(boxes), b.Random.Range(1, 4));
            b.Ship(-210f, -290f, 90f, 90f, 0x2F4F6A, true);
            b.Ship(160f, -304f, 90f, 100f, 0xB5422E, true);
            foreach (var spot in new[] { new V3(10f, 30f, 40f), new V3(30f, -20f, 150f), new V3(-10f, -40f, 250f) })
            {
                // Bumboats carry visitors over the bay.
                b.At(spot.X, 0f, spot.Y, spot.Z, () =>
                {
                    int hull = b.Paint(0x8A3F2E);
                    b.Box(0f, -0.7f, 0f, 3.2f, 1.9f, 10f, hull);
                    b.Taper(0f, -0.7f, -5.8f, 3.2f, 1.6f, 2.3f, 1.6f, 1.6f, hull, -1, 0f, true, 0f, -0.9f);
                    b.Box(0f, 3.2f, 0.6f, 3f, 0.2f, 7f, b.Paint(0x3F7A6C));
                    foreach (float side in new[] { -1.3f, 1.3f })
                        foreach (float end in new[] { -2.6f, 0.6f, 3.8f })
                            b.Box(side, 1.2f, end, 0.12f, 2f, 0.12f, white, -1, 0f, false);
                });
            }

            b.Vehicles(china, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(gardens, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.VehicleAt(CityVehicleType.AttackHelicopter, -290f, -142f, 60f);
            b.VehicleAt(CityVehicleType.AttackHelicopter, 290f, -76f, 270f);
            b.Vehicles(padang, CityVehicleType.Tank);
            b.Vehicles(port, CityVehicleType.Apc);
            b.Vehicles(flyer, CityVehicleType.Apc);
            b.Vehicles(merlion, CityVehicleType.ArmedJeep);
            b.Vehicles(bugis, CityVehicleType.Jeep);
            b.Vehicles(sands, CityVehicleType.Quad);
            b.Turret(CityTurretType.MachineGun, -236f, 190f, 140f);
            b.Turret(CityTurretType.AntiAir, -256f, 206f, 140f);
            b.Turret(CityTurretType.AntiAir, 118f, -84f, 270f);
            b.Turret(CityTurretType.MachineGun, -60f, -12f, 90f);
            b.Turret(CityTurretType.AntiTank, -228f, -100f, 90f);
            b.Turret(CityTurretType.AntiTank, 244f, -100f, 270f);
            b.Metro(-98f, -42f, 0f, "MRT");
            b.Metro(40f, 196f, 90f, "MRT");

            b.Avenue(raffles, CityTree.Palm, 16f, 3f, 1.1f);
            b.Avenue(cross, CityTree.Round, 16f, 3f, 1f);
            b.Avenue(beach, CityTree.Round, 14f, 3f, 1.2f);
            b.Avenue(bayfront, CityTree.Palm, 13f, 3f, 1.1f);
            b.Life(grass, CityTree.Palm, 0.15f, new[] { 0xF2F0EA, 0x2F6B9A, 0xE9C23C, 0x26282B, 0xB5322B, 0x8E9496 }, b.FoodCart, b.Planter, b.Planter, b.Hydrant);
            b.Scatter(210, 250f, -90f, 150f, 6f, (x, z) => b.Tree(b.Random.Chance(0.45f) ? CityTree.Palm : CityTree.Round, x, z, b.Random.Range(0.9f, 1.4f)), (x, z) => InGardens(x, z) && Shore(x, z) > 4f);
            b.Scatter(90, -246f, 196f, 64f, 6f, (x, z) => b.Tree(CityTree.Round, x, z, 1.3f), (x, z) => Hill(x, z) > 1f);

            b.Map.Radius = 318f;
            b.Map.Sky = new CitySky { Sun = 0xFFF2DC, SunPitch = 50f, SunYaw = 70f, Sky = 0x8CB6D6, Fog = 0xCFDDE0, FogDensity = 0.0012f };
            b.Map.Eye = new V3(-46f, 20f, 64f);
            b.Map.Target = new V3(122f, 32f, -30f);
            return b.Finish();
        }

        /// <summary>
        /// Three towers that carry a long ship with a garden
        /// </summary>
        private static void Hotels(CityBuilder b, float x, float z, int white)
        {
            int glass = b.Glass(0x86AAB8), green = b.Grass(0x5F9A44, 0x4C8238), pool = b.Paint(0x4FB0C4), frame = b.Paint(0xD9DCDA);
            b.Landmark(x, z, 90f, 128f, 24f, () =>
            {
                foreach (float tower in new[] { -42f, 0f, 42f })
                {
                    b.Hall(tower, -1f, 0f, 41.9f, 8f, 20f, b.Glass(0x6A9CAA), white);
                    // Two slabs lean against each other.
                    for (int floor = 0; floor < 12; floor++)
                    {
                        float y = 7f + floor * 5f, t0 = 1f - floor / 12f, t1 = 1f - (floor + 1) / 12f;
                        float a = 4.4f + 6.4f * t0 * t0, c = 4.4f + 6.4f * t1 * t1;
                        foreach (float side in new[] { -1f, 1f })
                        {
                            // The curve at the foot of both sides is only between the windows.
                            for (int fin = 0; fin < 5; fin++)
                                b.Taper(tower - 12.2f + fin * 6.1f, y, side * (6f + a * 0.3f), 0.5f, a * 0.6f, 5f, 0.5f, c * 0.6f, white, -1, 0f, false, 0f, side * (c - a) * 0.3f);
                        }
                    }
                    b.Hall(tower, 7f, 0f, 24f, 60f, 12.6f, glass, white);
                    b.Box(tower, 67f, 0f, 22f, 3f, 11f, frame);
                }
                const int PARTS = 16;
                for (int i = 0; i < PARTS; i++)
                {
                    float t0 = i / (float)PARTS, t1 = (i + 1) / (float)PARTS, x0 = -62f + 140f * t0, x1 = -62f + 140f * t1;
                    float Half(float t) => 9f * (float)Math.Sqrt(Math.Max(0.02f, 1f - Math.Pow(Math.Abs(t * 2f - 0.9f) / 1.12f, 3.0)));
                    float w0 = Half(t0), w1 = Half(t1);
                    V3 T(float px, float w, float side) => new V3(px, 74.6f, side * w);
                    V3 U(float px, float w, float side) => new V3(px, 70f, side * w * 0.55f);
                    b.Panel(T(x0, w0, -1f), T(x0, w0, 1f), T(x1, w1, 1f), T(x1, w1, -1f), i % 5 == 2 ? pool : green);
                    b.Panel(U(x1, w1, -1f), U(x1, w1, 1f), U(x0, w0, 1f), U(x0, w0, -1f), white);
                    b.Panel(U(x0, w0, -1f), T(x0, w0, -1f), T(x1, w1, -1f), U(x1, w1, -1f), white);
                    b.Panel(U(x1, w1, 1f), T(x1, w1, 1f), T(x0, w0, 1f), U(x0, w0, 1f), white);
                    if (i % 2 == 0)
                    {
                        b.Cylinder(x0 + 3f, 74.6f, w0 * 0.3f, 0.2f, 3f, b.Paint(0x7A6048), 5, false);
                        b.Dome(x0 + 3f, 77f, w0 * 0.3f, 1.9f, 1.4f, b.Paint(0x4F8A3C), 7, false);
                    }
                }
                b.Box(-10f, 74.6f, -2f, 14f, 3f, 5f, glass, white, 0f, false);
            });
        }

        private static void Merlion(CityBuilder b, float x, float z, int white)
        {
            int water = b.Paint(0xA8D9E6), dark = b.Paint(0x4A5256), stone = b.Stone(0xCFC8B8);
            b.OnGround(x, z, 270f, () =>
            {
                b.Round(0f, -6f, 0f, 14, stone, true, 4.4f, 0f, 4.4f, 6.8f);
                for (int i = 0; i < 9; i++)
                    b.Round(0f, 0.8f + i * 0.35f, 0f, 10, i % 2 == 0 ? white : water, false, 3.8f - i * 0.2f, 0f, 3.3f - i * 0.2f, 0.5f);
                // The body of a fish with scales, a mane and the face of a lion
                b.Round(0f, 1.4f, 0f, 12, white, true, 2.1f, 0f, 2.3f, 1.6f, 1.9f, 4f, 1.6f, 6f);
                for (int row = 0; row < 7; row++)
                    for (int i = 0; i < 10; i++)
                        b.At(0f, 1.6f + row * 0.75f, 0f, i * 36f + row % 2 * 18f, () => b.Taper(0f, 0f, -2.12f + Math.Abs(row - 2) * 0.06f, 0.95f, 0.16f, 0.7f, 0.3f, 0.3f, white, -1, 0f, false));
                b.Beam(new V3(0f, 1.4f, 2f), new V3(0f, 3.4f, 4f), 1.2f, 0.9f, white, false);
                b.Box(0f, 3f, 4f, 3f, 1.4f, 0.5f, white, -1, 0f, false);
                b.Round(0f, 6.8f, 0.5f, 10, white, true, 1.9f, 0f, 2.6f, 0.9f, 2.7f, 2.2f, 1.8f, 3.5f, 0f, 4f);
                b.Box(0f, 7.6f, -1.9f, 2.3f, 2.3f, 1.8f, white, -1, 0f, false);
                b.Box(0f, 7.5f, -2.9f, 1.5f, 1f, 1f, white, -1, 0f, false);
                b.Box(0f, 7.7f, -3.44f, 0.9f, 0.45f, 0.06f, dark, -1, 0f, false);
                b.Box(0f, 8.4f, -3.1f, 0.7f, 0.35f, 0.7f, dark, -1, 0f, false);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Box(side * 0.65f, 9f, -2.84f, 0.45f, 0.35f, 0.08f, dark, -1, 0f, false);
                    b.Box(side * 1.3f, 10.2f, -0.9f, 0.7f, 0.9f, 0.4f, white, -1, 0f, false);
                }
                // The water shoots into the bay.
                V3 last = new V3(0f, 7.9f, -3.4f);
                for (int i = 1; i <= 8; i++)
                {
                    var next = new V3(0f, 7.9f + i * 0.35f - i * i * 0.2f, -3.4f - i * 1.5f);
                    b.Beam(last, next, 0.5f + i * 0.08f, 0.5f, water, false);
                    last = next;
                }
            });
            b.Reserve(x, z, 9f, 9f);
        }

        /// <summary>
        /// The two halls with a skin of spikes, which people call the durian
        /// </summary>
        private static void Esplanade(CityBuilder b, float x, float z, int steel)
        {
            int glass = b.Glass(0x86A4A8), spike = b.Paint(0xC9C4A8), lit = b.Paint(0xA8A48C);
            foreach (float side in new[] { -1f, 1f })
            {
                float yaw = side * 14f;
                b.Landmark(x + side * 21f - 4f, z, yaw, 34f, 24f, () =>
                {
                    const int AROUND = 22, UP = 6;
                    V3 On(float i, float j)
                    {
                        float a = 360f * i / AROUND, e = 88f * j / UP;
                        return new V3(CityMath.Sin(a) * CityMath.Cos(e) * 16f, CityMath.Sin(e) * 12f, CityMath.Cos(a) * CityMath.Cos(e) * 11f);
                    }
                    b.Round(0f, -2f, 0f, 14, glass, true, 10.6f, 0f, 10.6f, 7f, 7f, 11f, 0f, 13f);
                    for (int j = 0; j < UP; j++)
                    {
                        for (int i = 0; i < AROUND; i++)
                        {
                            V3 A = On(i, j), B = On(i + 1, j), C = On(i + 1, j + 1), D = On(i, j + 1), middle = On(i + 0.5f, j + 0.5f);
                            V3 tip = new V3(middle.X * 1.1f, middle.Y * 1.08f + 0.9f, middle.Z * 1.13f);
                            b.Panel(B, A, tip, tip, lit);
                            b.Panel(A, D, tip, tip, spike);
                            b.Panel(D, C, tip, tip, spike);
                            b.Panel(C, B, tip, tip, lit);
                        }
                    }
                });
            }
        }

        private static void Lotus(CityBuilder b, float x, float z, int white)
        {
            b.Landmark(x, z, 0f, 18f, 18f, () =>
            {
                b.Cylinder(0f, -1f, 0f, 4f, 5f, b.Glass(0x86A4A8), 14);
                for (int i = 0; i < 10; i++)
                {
                    b.At(0f, 2f, 0f, i * 36f, () =>
                    {
                        float high = 9f + 4f * CityMath.Sin(i * 36f);
                        V3 A = new V3(-1f, 0f, -2.6f), B = new V3(1f, 0f, -2.6f), C = new V3(2.4f, high * 0.55f, -7f), D = new V3(-2.4f, high * 0.55f, -7f), E = new V3(0f, high, -8.6f);
                        b.Panel(A, B, C, D, white);
                        b.Panel(D, C, B, A, white);
                        b.Panel(D, C, E, E, white);
                        b.Panel(C, D, E, E, white);
                    });
                }
            });
        }

        private static void Helix(CityBuilder b, float ax, float az, float cx, float cz, int steel)
        {
            b.Bridge(ax, az, cx, cz, 7f, 1.2f, b.Planks(0xA89478), steel, 1f, false);
            float length = (float)Math.Sqrt((cx - ax) * (cx - ax) + (cz - az) * (cz - az));
            b.At((ax + cx) / 2f, 5f, (az + cz) / 2f, CityBuilder.Direction(ax, az, cx, cz), () =>
            {
                const int PARTS = 48;
                for (int kind = 0; kind < 2; kind++)
                {
                    V3 On(int i)
                    {
                        float a = i * 30f * (kind == 0 ? 1f : -1f) + kind * 90f;
                        return new V3(CityMath.Sin(a) * 4.8f, 3.4f + CityMath.Cos(a) * 4.6f, (i / (float)PARTS - 0.5f) * (length - 8f));
                    }
                    for (int i = 0; i < PARTS; i++)
                        b.Beam(On(i), On(i + 1), 0.28f, 0.28f, steel, false);
                }
            });
        }

        /// <summary>
        /// A tower that looks like a tree, with plants on its trunk and branches of steel
        /// </summary>
        private static void Supertree(CityBuilder b, float x, float z, float height)
        {
            int plants = b.Grass(0x4F8A3C, 0x7A4A7F), branch = b.Paint(0x9C4F8A), crown = b.Paint(0xC98AB8);
            b.OnGround(x, z, height * 13f, () =>
            {
                float r = height * 0.06f;
                b.Round(0f, -1f, 0f, 10, plants, true, r * 1.7f, 0f, r * 1.1f, height * 0.25f, r, height * 0.7f, r * 1.3f, height * 0.84f);
                for (int i = 0; i < 16; i++)
                {
                    float a = i * 22.5f, next = a + 22.5f, reach = height * 0.3f;
                    V3 On(float angle, float away, float y) => new V3(CityMath.Sin(angle) * away, y, CityMath.Cos(angle) * away);
                    V3 low = On(a, r * 1.1f, height * 0.7f), mid = On(a + 6f, reach * 0.55f, height * 0.9f), tip = On(a, reach, height);
                    b.Beam(low, mid, 0.24f, 0.24f, branch, false);
                    b.Beam(mid, tip, 0.2f, 0.2f, branch, false);
                    b.Beam(mid, On(next, reach, height), 0.16f, 0.16f, crown, false);
                    b.Beam(tip, On(next, reach, height), 0.2f, 0.2f, crown, false);
                    b.Beam(mid, On(next + 6f, reach * 0.55f, height * 0.9f), 0.14f, 0.14f, crown, false);
                }
            });
            b.Reserve(x, z, height * 0.24f, height * 0.24f);
        }

        /// <summary>
        /// A glass house between high ribs
        /// </summary>
        private static void Shell(CityBuilder b, float x, float z, float size, int white)
        {
            int glass = b.Glass(0xA8C4C4);
            b.Landmark(x, z, 30f, size * 1.5f, size, () =>
            {
                const int PARTS = 9;
                for (int i = 0; i < PARTS; i++)
                {
                    float t = (i + 0.5f) / PARTS, along = (t - 0.5f) * size * 1.4f, high = size * 0.72f * CityMath.Sin(180f * CityMath.Lerp(0.12f, 0.9f, t)), half = size * 0.48f * CityMath.Sin(180f * CityMath.Lerp(0.1f, 0.92f, t));
                    b.Arch(along, 0f, 0f, Math.Max(1.6f, half), Math.Max(1.8f, high), 0.3f, size * 1.4f / PARTS + 0.1f, glass, 90f, 12);
                    b.Arch(along, 0f, 0f, Math.Max(2f, half + 0.5f), Math.Max(2.4f, high + 0.8f), 0.5f, 0.5f, white, 90f, 12, false);
                }
            });
        }

        /// <summary>
        /// The red temple in Chinatown
        /// </summary>
        private static void Tooth(CityBuilder b, float x, float z)
        {
            int red = b.Paint(0xA8322A), cream = b.Plaster(0xE9D9B4), tiles = b.RoofTiles(0x6F4A38), gold = b.Paint(0xD9A93A), dark = b.Paint(0x3A2A26);
            b.Landmark(x, z, 270f, 34f, 24f, () =>
            {
                b.Box(0f, -1f, 0f, 32f, 1.8f, 22f, b.Stone(0xCFC8B8));
                for (int floor = 0; floor < 3; floor++)
                {
                    float w = 27f - floor * 6f, d = 17f - floor * 3.6f, y = 0.8f + floor * 6.4f;
                    b.Box(0f, y, 0f, w, 4.6f, d, floor % 2 == 0 ? red : cream);
                    foreach (float face in new[] { 0f, 180f })
                        b.At(0f, y, 0f, face, () =>
                        {
                            for (float along = -w / 2f + 1.6f; along < w / 2f - 1f; along += 3f)
                                b.Slab(along, 0.6f, -d / 2f, 1.7f, 3f, 0.1f, floor == 0 && Math.Abs(along) < 1.6f ? dark : gold);
                        });
                    b.At(0f, y + 4.4f, 0f, 0f, () => b.TempleRoof(0f, w + 6f, d + 6f, floor == 2 ? 5f : 2.6f, tiles, gold, floor == 2 ? 0.45f : 0.8f));
                }
            });
        }
    }
}

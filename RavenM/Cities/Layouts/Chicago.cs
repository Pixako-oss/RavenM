using System;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Chicago: the Loop with its elevated railway, the river with its many bridges, and the parks along the lake.
    /// Soldiers can climb onto the railway and walk all the way around the Loop.
    /// </summary>
    public static class Chicago
    {
        private static readonly float[] MAIN = { 340f, 82f, 250f, 80f, 150f, 78f, 50f, 81f, -60f, 79f, -150f, 81f, -218f, 80f };
        private static readonly float[] BRANCHES = { -334f, 470f, -312f, 384f, -280f, 250f, -238f, 145f, -218f, 80f, -212f, 0f, -216f, -120f, -220f, -260f, -224f, -384f, -230f, -470f };

        private const float HALF = 16f, SHORE = 251f;
        private const float CANAL = -256f, WELLS = -130f, LASALLE = -80f, DEARBORN = -34f, STATE = 24f, WABASH = 72f, MICHIGAN = 124f, SHEFFIELD = 184f, LAKE = 232f;
        private const float WACKER = 48f, RANDOLPH = 4f, MADISON = -50f, ADAMS = -104f, JACKSON = -156f, CONGRESS = -206f, ROOSEVELT = -256f;
        private const float RAILS = 7f;
        private const int STEEL = 0x6E5F52;

        private static float Away(float x, float z, float cx, float cz) => (float)Math.Sqrt((x - cx) * (x - cx) + (z - cz) * (z - cz));

        private static bool InPark(float x, float z) => x > MICHIGAN + 12f && x < LAKE - 11f && z < RANDOLPH - 9f;

        public static CityMap Build()
        {
            var b = new CityBuilder("chicago", "Chicago", 1837);
            b.Grows(CityTree.Round, CityTree.Round, CityTree.Plane);
            int stone = b.Stone(0xC6BBA6), paving = b.Paving(0xB2AEA6), asphalt = b.Asphalt, grass = b.Grass(0x6B9148, 0x567A3B), bed = b.Dirt(0x6D6A55, 0x57563F), trim = b.Paint(0xCFC6B4), slabs = b.Paving(0xC4BDB0);
            var river = new CityRiver(MAIN, 3);
            var branches = new CityRiver(BRANCHES, 3);
            b.Landscape((x, z) =>
            {
                float land = 5f + CityMath.Fractal(x / 90f, z / 90f, 3, 2) * 0.35f;
                land = CityMath.Lerp(-4.5f, land, Math.Min(CityBuilder.Bank(river, x, z, HALF), CityBuilder.Bank(branches, x, z, HALF)));
                // Navy Pier
                float pier = Math.Min(CityMath.Smooth(119f, 122f, z), 1f - CityMath.Smooth(160f, 163f, z)) * (1f - CityMath.Smooth(362f, 365f, x));
                return CityMath.Lerp(-7f, land, Math.Max(pier, 1f - CityBuilder.Coast(x, SHORE, SHORE + 4f)));
            }, paving);
            b.Cover(bed, (x, z, h) => h < 1f);
            b.Cover(grass, (x, z, h) => InPark(x, z) && Away(x, z, 184f, CONGRESS) > 27f && !(x < 178f && z > -98f) && z > -330f);
            b.Cover(slabs, (x, z, h) => InPark(x, z) && (Away(x, z, 184f, CONGRESS) <= 27f || x < 178f && z > -98f));
            b.NoHouses = (x, z) => InPark(x, z) || x > LAKE && z < 185f || river.Distance(x, z) < HALF + 5f || branches.Distance(x, z) < HALF + 6f || Math.Abs(x + 57f) < 20f && Math.Abs(z + 130f) < 24f || z < -330f && x > 100f;

            string[] signs = { "HOT DOGS", "PIZZA", "BLUES", "HOTEL", "BAR", "DINER", "BOOKS", "JAZZ", "BANK", "POPCORN", "GRILL", "CAFE" };
            int[] shops = { b.Shops(0x4A3A34, 0xB8382A), b.Shops(0x2A3850, 0xD9A93A), b.Shops(0x3A3A3E, 0x2F6B8C), b.Shops(0x4F5F4A, 0xE0DACB) };
            int[] roofs = { b.Paint(0x6B6864), b.Paint(0x57585A) };
            var loft = new CityStyle
            {
                Walls = new[] { b.Brick(0x9A4E3A), b.Brick(0xB58A64, 0xD0C5B0), b.Brick(0x7A4234, 0x9A8A7C), b.Brick(0xC2A27E, 0xDACDB6), b.Windows(0xC6BBA4) }, Shops = shops, Signs = signs, Roofs = roofs, Trim = trim, Inside = b.Brick(0x9A4E3A),
                MinFloors = 3, MaxFloors = 6, MinWidth = 13f, MaxWidth = 20f, Sidewalk = 4.5f, Behind = 0.8f, FireEscapes = 0.5f, Tanks = 0.5f, Coolers = 0.15f, Alleys = 0.25f, Tables = 0.15f,
            };
            var office = new CityStyle
            {
                Walls = new[] { b.Windows(0xC9BEA6), b.Windows(0xA8987E), b.Windows(0x9C5B44), b.Windows(0xD6CFBE), b.Windows(0x8A8078) }, Shops = shops, Signs = signs, Roofs = roofs, Trim = trim, Inside = b.Plaster(0xD6CDB8),
                MinFloors = 7, MaxFloors = 17, MinWidth = 16f, MaxWidth = 23f, MinDepth = 13f, MaxDepth = 16f, Sidewalk = 4.5f, Behind = 0.5f, Tanks = 0.35f,
            };
            var glass = new CityStyle
            {
                Walls = new[] { b.Glass(0x2F383E, 0x24292D), b.Glass(0x54717F), b.Glass(0x7C98A6), b.Glass(0x3E4E54, 0x5A4A3C) }, Shops = shops, Signs = signs, Roofs = roofs, Trim = b.Paint(0x8E979C), Inside = b.Plaster(0xD5D5D0),
                MinFloors = 12, MaxFloors = 24, MinWidth = 17f, MaxWidth = 23f, MinDepth = 13f, MaxDepth = 16f, Window = CityWindow.Lines, Sidewalk = 4.5f,
            };
            office.Others = new[] { glass, loft };
            office.Mix = 0.4f;
            loft.Others = new[] { office };
            loft.Mix = 0.22f;
            b.Horizon(paving, office, 0.3f);
            b.NoDistantHouses = (x, z) => x > SHORE;

            CityRoad Way(float width, CityStyle style, params float[] spots) => b.Road(width, style, asphalt, paving, spots);
            // The Loop
            Way(14f, office, -178f, -340f, -178f, WACKER, LAKE, WACKER);
            foreach (float x in new[] { WELLS, DEARBORN, STATE, WABASH })
                Way(x == STATE ? 16f : 14f, x == WELLS ? loft : office, x, -340f, x, 58f);
            Way(14f, office, LASALLE, JACKSON, LASALLE, 58f);
            var michigan = Way(20f, office, MICHIGAN, -340f, MICHIGAN, 58f);
            foreach (float street in new[] { RANDOLPH, MADISON, ADAMS, JACKSON, CONGRESS, ROOSEVELT })
            {
                bool isCrossing = street == RANDOLPH || street == ADAMS || street == CONGRESS;
                Way(14f, office, isCrossing ? -188f : -178f, street, street == MADISON || street == ADAMS ? MICHIGAN : LAKE, street);
            }
            Way(12f, loft, -178f, -306f, MICHIGAN, -306f);
            var drive = Way(16f, null, LAKE, -340f, LAKE, 58f);
            // West of the river
            Way(14f, loft, CANAL, -340f, CANAL, 60f, -268f, 112f, -300f, 200f, -330f, 300f);
            Way(13f, loft, -314f, -340f, -314f, 112f);
            foreach (float street in new[] { RANDOLPH, ADAMS, CONGRESS })
                Way(14f, loft, -344f, street, -236f, street);
            Way(13f, loft, -344f, -50f, CANAL, -50f);
            Way(13f, loft, -344f, -156f, CANAL, -156f);
            Way(13f, loft, -344f, ROOSEVELT, CANAL, ROOSEVELT);
            Way(13f, loft, -344f, 60f, CANAL, 60f);
            Way(13f, loft, -344f, 112f, -268f, 112f);
            Way(13f, loft, -344f, 150f, -260f, 150f);
            Way(13f, loft, -344f, 216f, -288f, 216f);
            // North of the river
            Way(14f, loft, -216f, 150f, 246f, 150f);
            Way(13f, loft, -245f, 216f, LAKE, 216f);
            Way(13f, loft, -262f, 284f, LAKE, 284f);
            Way(13f, loft, -196f, 150f, -200f, 344f);
            foreach (float x in new[] { WELLS, LASALLE, DEARBORN, STATE, WABASH })
                Way(x == STATE ? 16f : 13f, loft, x, 103f, x, 344f);
            var mile = Way(20f, office, MICHIGAN, 103f, MICHIGAN, 344f);
            Way(13f, office, SHEFFIELD, 150f, SHEFFIELD, 344f);
            Way(16f, null, LAKE, 103f, LAKE, 344f);
            b.Road(9f, null, slabs, -1, 246f, 130f, 350f, 130f);

            // Bridges that can be opened, with little towers for the men who do it
            int deck = b.Concrete(0xB5B0A4), iron = b.Paint(0x7A3F34), house = b.Stone(0xC9BDA4), slate = b.Paint(0x4E6A62);
            foreach (float x in new[] { WELLS, LASALLE, DEARBORN, STATE, WABASH, MICHIGAN, LAKE })
            {
                b.BridgeOver(river, x, 80f, HALF, x == MICHIGAN ? 20f : 14f, 1.4f, deck, iron);
                if (x == DEARBORN || x == LAKE || x == LASALLE)
                    continue;
                float half = x == MICHIGAN ? 12.4f : 9.4f;
                foreach (float side in new[] { -1f, 1f })
                    Lookout(b, x + side * half, 80f - side * (HALF + 3.6f), house, slate);
            }
            foreach (float street in new[] { RANDOLPH, ADAMS, CONGRESS })
                b.BridgeOver(branches, -214f, street, HALF, 14f, 1.4f, deck, iron);
            b.BridgeOver(branches, -240f, 150f, HALF, 14f, 1.4f, deck, iron);
            b.BridgeOver(branches, -267f, 216f, HALF, 13f, 1.4f, deck, iron);
            b.BridgeOver(branches, -290f, 284f, HALF, 13f, 1.4f, deck, iron);
            Way(13f, loft, -312f, 284f, -344f, 284f);
            b.Quays(river, HALF, stone, 0.16f, 0.94f);
            b.Quays(branches, HALF, stone, 0.02f, 0.43f);
            b.Quays(branches, HALF, stone, 0.49f, 0.98f);
            b.Quay(stone, 5f, SHORE + 1f, -384f, SHORE + 1f, 62f);
            b.Quay(stone, 5f, SHORE + 1f, 98f, SHORE + 1f, 121f, 363f, 121f, 363f, 161f, SHORE + 1f, 161f, SHORE + 1f, 384f);
            b.BoatRamp(river, -8f, 80f, HALF, -1f, stone);
            b.BoatRamp(river, 180f, 80f, HALF, 1f, stone);
            b.BoatRamp(branches, -215f, -50f, HALF, -1f, stone);
            b.CoastRamp(243f, -228f, 262f, -228f, stone, CityVehicleType.AttackBoat);
            b.CoastRamp(243f, 176f, 262f, 176f, stone, CityVehicleType.AttackBoat);

            int union = b.Point("Union Station", CANAL - 8f, -104f, 0, 12f, 18f, 90f);
            int market = b.Point("Fulton Market", -268f, 112f, -1, 11f);
            int willis = b.Point("Willis Tower", WELLS, ADAMS, -1, 11f);
            int trade = b.Point("Board of Trade", LASALLE, JACKSON + 2f, -1, 11f);
            int state = b.Point("State Street", STATE, MADISON, -1, 11f);
            int millennium = b.Point("Millennium Park", 148f, -56f, -1, 9f);
            int fountain = b.Point("Buckingham Fountain", 206f, -233f, -1, 10f);
            int south = b.Point("South Loop", STATE, ROOSEVELT, -1, 11f);
            int mart = b.Point("Merchandise Mart", WELLS, 150f, -1, 11f);
            int north = b.Point("River North", STATE, 150f, -1, 11f);
            int shopping = b.Point("Magnificent Mile", MICHIGAN, 216f, -1, 12f);
            int pier = b.Point("Navy Pier", 246f, 142f, 1, 12f, 18f, 90f);
            b.Link(union, market, union, willis, market, mart, willis, trade, willis, mart, trade, south, trade, state, state, millennium, state, north, millennium, fountain, fountain, south, mart, north, north, shopping, shopping, pier, millennium, pier, state, willis);
            b.LinkByWater(pier, fountain, pier, millennium, union, mart);

            Railway(b);
            // Some start on the railway
            b.SpawnOn(willis, WELLS + 2f, Deck(b) + 0.2f, -72f);
            b.SpawnOn(mart, WELLS + 2f, Deck(b) + 0.2f, 190f);

            // Towers
            Willis(b, -154f, -128f);
            b.Skyscraper(-80f, -184f, 30f, 20f, 72f, b.Windows(0xC9BEA6), trim, 3, 0.5f);
            b.At(-80f, b.Height(-80f, -184f) + 72f, -184f, 0f, () =>
            {
                b.Taper(0f, 0f, 0f, 15f, 10f, 9f, 2f, 1.4f, b.Paint(0x5F8F82));
                b.Round(0f, 9f, 0f, 8, b.Paint(0xC9CDCE), false, 0.9f, 0f, 0.6f, 2f, 0.9f, 3f, 0.3f, 4f, 0.5f, 4.6f, 0f, 5.2f);
            });
            MarinaCity(b, -16f, 120f);
            MarinaCity(b, 6f, 120f);
            b.Skyscraper(-163f, 122f, 40f, 26f, 44f, b.Windows(0xCDBFA2), trim, 2, 0.5f);
            b.Skyscraper(48f, 122f, 24f, 22f, 118f, b.Glass(0x9FB9C4, 0xC9D3D6), b.Paint(0xC9D3D6), 3, 26f);
            Wrigley(b, 98f, 122f);
            Tribune(b, 153f, 122f);
            Hancock(b, 154f, 250f);
            b.Skyscraper(158f, 26f, 23f, 22f, 112f, b.Windows(0xE0DCD2), b.Paint(0xE6E2D8), 1);
            b.Skyscraper(202f, 26f, 22f, 20f, 84f, b.Glass(0x8FB9C6, 0xE0E6E6), b.Paint(0xE6EAEA), 1);
            b.Skyscraper(98f, -78f, 20f, 24f, 66f, b.Windows(0x9C5B44), trim, 2, 0.5f);
            WaterTower(b, 102f, 250f);

            // The theater on State Street
            Theater(b, 47f, -24f);
            Flamingo(b, -57f, -130f);
            Temple(b, -286f, -128f, 270f, 40f, 24f, 14f, stone);
            Temple(b, 152f, -128f, 90f, 42f, 22f, 12f, stone);
            foreach (float side in new[] { -1f, 1f })
                Lion(b, 137f, -128f + side * 8f);
            Temple(b, 166f, -300f, 0f, 46f, 26f, 14f, stone);

            // Millennium Park
            Bean(b, 158f, -26f);
            Pavilion(b, 202f, -24f);
            foreach (float at in new[] { -76f, -90f })
                Face(b, 146f, at);
            b.Plaza(162f, -83f, 20f, 24f, 0f, slabs);
            Fountain(b, 184f, CONGRESS, stone);

            // Navy Pier
            b.FerrisWheel(292f, 150f, 0f, 21f, b.Paint(0xE9ECEC), b.Paint(0x2F6FB5));
            b.Landmark(340f, 147f, 90f, 24f, 26f, () =>
            {
                int brick = b.Brick(0xA4553C, 0xD0BEA6);
                b.Hall(0f, -1f, 0f, 20f, 11f, 22f, brick, trim);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Box(side * 8f, 10f, -9f, 4f, 7f, 4f, brick, trim);
                    b.Taper(side * 8f, 17f, -9f, 4.6f, 4.6f, 4f, 0.2f, 0.2f, slate, -1, 0f, false);
                }
                b.Dome(0f, 10f, 2f, 8f, 5f, slate, 16);
            });
            b.Stall(266f, 152f, 180f, 0xB8382A);
            b.Stall(274f, 152f, 180f, 0x2F6FB5);
            b.Stall(314f, 142f, 180f, 0xD9A93A);
            foreach (var spot in new[] { new V3(286f, 20f, -20f), new V3(300f, 70f, -120f), new V3(282f, 200f, -190f), new V3(310f, 140f, 40f), new V3(330f, 30f, 210f) })
                b.SailBoat(spot.X, spot.Z, spot.Y, b.Random.Pick(0xF1ECE0, 0xC6D6E0, 0xE0C9A8));
            b.At(330f, -1f, 74f, 0f, () =>
            {
                b.Cylinder(0f, -7f, 0f, 6f, 10f, stone, 14);
                b.Cylinder(0f, 3f, 0f, 2.4f, 9f, b.Paint(0xEDEFEE), 12);
                b.Cylinder(0f, 12f, 0f, 1.6f, 2f, b.Paint(0x36424A), 10, false);
                b.Dome(0f, 14f, 0f, 1.9f, 1.4f, b.Paint(0xB8382A), 10, false);
            });

            b.Vehicles(union, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(pier, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(market, CityVehicleType.Jeep);
            b.Vehicles(mart, CityVehicleType.Apc);
            b.Vehicles(trade, CityVehicleType.ArmedJeep);
            b.Vehicles(south, CityVehicleType.Tank);
            b.Vehicles(shopping, CityVehicleType.Tank);
            b.Vehicles(fountain, CityVehicleType.Apc);
            b.Vehicles(north, CityVehicleType.Quad);
            b.VehicleAt(CityVehicleType.TransportHelicopter, 206f, -72f, 0f);
            b.VehicleAt(CityVehicleType.TransportHelicopter, -290f, 30f, 90f);
            b.Turret(CityTurretType.MachineGun, 148f, -4f - 8f, 0f);
            b.Turret(CityTurretType.AntiTank, 206f, -188f, 300f);
            b.Turret(CityTurretType.AntiAir, 170f, -238f, 0f);
            b.Turret(CityTurretType.AntiAir, 262f, 158f, 90f);
            b.Turret(CityTurretType.MachineGun, -244f, -88f, 90f);
            b.Turret(CityTurretType.AntiTank, 222f, 166f, 270f);
            b.Metro(4f, -34f, 0f, "SUBWAY");
            b.Metro(-56f, -93f, 90f, "SUBWAY");

            b.Avenue(michigan, CityTree.Round, 16f, 3f, 0.9f);
            b.Avenue(mile, CityTree.Round, 16f, 3f, 0.9f);
            b.Avenue(drive, CityTree.Round, 18f, 3.4f, 1f);
            b.Bus(STATE + 3f, -130f, 0f, 0xE4E6E6);
            b.Bus(MICHIGAN - 4f, 180f, 180f, 0xE4E6E6);
            b.Life(grass, CityTree.Round, 0.24f, new[] { 0xE8B52C, 0xE4E6E6, 0x26282B, 0xB9BEC2, 0x3E5F96, 0x8C2F2B, 0x5A6064 }, b.Hydrant, b.FoodCart, b.Planter, b.Kiosk);
            b.Scatter(260, 184f, -170f, 170f, 7f, (x, z) => b.Tree(CityTree.Round, x, z, 1.1f), (x, z) => InPark(x, z) && Away(x, z, 184f, CONGRESS) > 29f && (x > 178f || z < -98f) && z < -52f && z > -328f);

            b.Map.Radius = 326f;
            b.Map.Sky = new CitySky { Sun = 0xFFF0DA, SunPitch = 40f, SunYaw = 110f, Sky = 0x7FB0DC, Fog = 0xC6D2DC, FogDensity = 0.0012f };
            b.Map.Eye = new V3(214f, 34f, 92f);
            b.Map.Target = new V3(20f, 42f, 74f);
            return b.Finish();
        }

        /// <summary>
        /// The house of a bridge keeper
        /// </summary>
        private static void Lookout(CityBuilder b, float x, float z, int wall, int roof)
        {
            int pane = b.Paint(0x35424A);
            b.OnGround(x, z, 0f, () =>
            {
                b.Box(0f, -4f, 0f, 3.2f, 9.4f, 3.2f, wall);
                b.Box(0f, 5.4f, 0f, 3.8f, 0.4f, 3.8f, wall);
                b.Taper(0f, 5.8f, 0f, 3.6f, 3.6f, 2.6f, 0.4f, 0.4f, roof, -1, 0f, false);
                for (int face = 0; face < 4; face++)
                    b.At(0f, 0f, 0f, face * 90f, () => b.Slab(0f, 2.6f, -1.6f, 1.5f, 2f, 0.1f, pane));
            });
            b.Reserve(x, z, 4f, 4f);
        }

        /// <summary>
        /// The elevated railway around the Loop, and its line to the north
        /// </summary>
        private static void Railway(CityBuilder b)
        {
            float[] corners = { WELLS, RANDOLPH, WABASH, RANDOLPH, WABASH, JACKSON, WELLS, JACKSON, WELLS, RANDOLPH };
            for (int i = 0; i + 3 < corners.Length; i += 2)
                Track(b, corners[i], corners[i + 1], corners[i + 2], corners[i + 3]);
            Track(b, WELLS, RANDOLPH, WELLS, 322f);
            Stop(b, WELLS, -72f, 1f);
            Stop(b, WABASH, -72f, 1f);
            Stop(b, -60f, RANDOLPH, 1f, 90f);
            Stop(b, -6f, JACKSON, -1f, 90f);
            Stop(b, WELLS, 190f, -1f);
            Train(b, WELLS, -30f, 0f, 3);
            Train(b, WABASH, -118f, 0f, 3);
            Train(b, 20f, RANDOLPH, 90f, 2);
            Train(b, WELLS, 240f, 0f, 3);
        }

        private static readonly float[] STREETS = { RANDOLPH, MADISON, ADAMS, JACKSON, CONGRESS, WACKER, 150f, 216f, 284f };
        private static readonly float[] AVENUES = { WELLS, LASALLE, DEARBORN, STATE, WABASH };

        private static float Deck(CityBuilder b) => 5.2f + RAILS;

        private static void Track(CityBuilder b, float ax, float az, float cx, float cz)
        {
            int steel = b.Paint(STEEL), planks = b.Planks(0x6E5A48), rail = b.Paint(0x9AA0A2), dark = b.Paint(0x4F4640);
            bool isNorth = Math.Abs(cx - ax) < 1f;
            float length = isNorth ? cz - az : cx - ax, way = Math.Sign(length), up = Deck(b);
            length = Math.Abs(length);
            V3 On(float along, float side, float y) => isNorth ? new V3(ax + side, y, az + along * way) : new V3(ax + along * way, y, az + side);
            int parts = (int)(length / 9f + 0.5f);
            float step = length / parts;
            for (int i = 0; i < parts; i++)
            {
                float from = i * step - (i == 0 ? 4f : 0f), to = (i + 1) * step + (i == parts - 1 ? 4f : 0f);
                b.Beam(On(from, 0f, up), On(to, 0f, up), 8f, 0.4f, planks, true, true);
                foreach (float side in new[] { -3.6f, 3.6f })
                    b.Beam(On(from, side, up - 0.4f), On(to, side, up - 0.4f), 0.4f, 0.9f, steel, false, true);
                foreach (float side in new[] { -2.7f, -1.3f, 1.3f, 2.7f })
                    b.Beam(On(from, side, up + 0.16f), On(to, side, up + 0.16f), 0.14f, 0.16f, rail, false, true);
            }
            for (int i = 0; i <= parts; i++)
            {
                float along = i * step;
                V3 spot = On(along, 0f, 0f);
                float at = isNorth ? spot.Z : spot.X;
                bool isFree = true;
                foreach (float crossing in isNorth ? STREETS : AVENUES)
                    isFree &= Math.Abs(crossing - at) > 9.4f;
                if (isNorth && Math.Abs(at - 80f) < 27f || !isFree)
                    continue;
                foreach (float side in new[] { -7.6f, 7.6f })
                {
                    V3 foot = On(along, side, 0f);
                    if (!b.IsClear(foot.X, foot.Z, 0.5f, 0.5f, 0f))
                        continue;
                    b.Box(foot.X, 4f, foot.Z, 0.5f, up - 5.3f, 0.5f, steel);
                    b.Box(foot.X, 4f, foot.Z, 0.9f, 1.6f, 0.9f, dark);
                    b.MarkProp(foot.X, foot.Z, 1f, 1f);
                }
                b.Beam(On(along, -7.9f, up - 0.8f), On(along, 7.9f, up - 0.8f), 0.5f, 0.7f, steel, true, true);
            }
        }

        /// <summary>
        /// A platform with a roof next to the track, and the stairs to the street
        /// </summary>
        private static void Stop(CityBuilder b, float x, float z, float side, float yaw = 0f)
        {
            int steel = b.Paint(STEEL), planks = b.Planks(0x8A7358), green = b.Paint(0x4E7A68), sign = b.Paint(0x2F6FB5), white = b.Paint(0xEDEFEE);
            float up = Deck(b), ground = b.Height(x, z);
            b.At(x, 0f, z, yaw, () =>
            {
                b.Box(side * 6.9f, up - 0.4f, 0f, 5.8f, 0.8f, 20f, planks);
                foreach (float end in new[] { -9f, 0f, 9f })
                {
                    b.Box(side * 9.2f, 4f, end, 0.45f, up - 4.3f, 0.45f, steel);
                    b.Box(side * 8.8f, up + 0.4f, end, 0.25f, 3f, 0.25f, steel);
                }
                b.Box(side * 7.4f, up + 3.4f, 0f, 4.6f, 0.25f, 19f, green);
                b.Box(side * 9.7f, up + 0.4f, 0f, 0.12f, 1.1f, 20f, steel);
                b.Box(side * 9.6f, up + 1.8f, 0f, 0.15f, 0.9f, 7f, sign, -1, 0f, false);
                b.At(side * 9.5f, up + 1.95f, 0f, side > 0f ? 90f : 270f, () => b.Sign("LOOP", 0f, 0f, 0f, 0f, 0.6f, white, 0.05f));
                // The stairs go along the street
                b.Beam(new V3(side * 8.5f, up + 0.4f, 9.9f), new V3(side * 8.5f, ground + 0.05f, 24f), 2.2f, 0.5f, planks, true, true);
                foreach (float rail in new[] { 7.35f, 9.65f })
                    b.Beam(new V3(side * rail, up + 1.4f, 10f), new V3(side * rail, ground + 1f, 24f), 0.1f, 0.12f, steel, false, true);
            });
            b.At(x, 0f, z, yaw, () =>
            {
                V3 middle = b.WorldSpot(side * 8.5f, 0f, 18f);
                b.KeepClear(middle.X, middle.Z, yaw == 0f ? 2.8f : 20f, yaw == 0f ? 20f : 2.8f);
            });
        }

        private static void Train(CityBuilder b, float x, float z, float yaw, int cars)
        {
            int silver = b.Paint(0xC4CACC), pane = b.Paint(0x2E363A), red = b.Paint(0xB8382A), blue = b.Paint(0x2F6FB5), dark = b.Paint(0x3A3A3A);
            b.At(x, Deck(b) + 0.2f, z, yaw, () =>
            {
                for (int i = 0; i < cars; i++)
                {
                    float at = (i - (cars - 1) / 2f) * 12.4f;
                    b.Box(-2f, 0.5f, at, 2.7f, 2.9f, 11.8f, silver);
                    b.Box(-2f, 3.4f, at, 2.2f, 0.3f, 11.4f, silver, -1, 0f, false);
                    b.Box(-2f, 0.1f, at, 2f, 0.4f, 10.6f, dark, -1, 0f, false);
                    foreach (float side in new[] { -1f, 1f })
                    {
                        b.Box(-2f + side * 1.36f, 0.9f, at, 0.04f, 0.25f, 11.7f, side > 0f ? red : blue, -1, 0f, false);
                        for (int window = -3; window <= 3; window++)
                            b.Box(-2f + side * 1.36f, window % 2 == 0 ? 1.5f : 1.1f, at + window * 1.6f, 0.05f, window % 2 == 0 ? 1.1f : 1.9f, 1.1f, pane, -1, 0f, false);
                    }
                }
                foreach (float end in new[] { -1f, 1f })
                    b.Box(-2f, 1.5f, end * (cars * 6.2f - 0.28f), 2.2f, 1.2f, 0.06f, pane, -1, 0f, false);
            });
        }

        /// <summary>
        /// Nine black tubes next to each other, and only two of them reach the top
        /// </summary>
        private static void Willis(CityBuilder b, float x, float z)
        {
            int black = b.Glass(0x2A3136, 0x1E2326), trim = b.Paint(0x24292C), white = b.Paint(0xE9ECEC), band = b.Paint(0x33393D);
            b.Landmark(x, z, 90f, 29f, 29f, () =>
            {
                b.Hall(0f, -1f, 0f, 27f, 65f, 27f, black, trim);
                // One corner pair ends here, the next one higher
                b.Box(-4.5f, 63f, 4.5f, 18f, 18f, 18f, black, trim);
                b.Box(9f, 63f, -4.5f, 9f, 18f, 18f, black, trim);
                b.Box(-4.5f, 63f, -9f, 18f, 18f, 9f, black, trim);
                b.Box(0f, 81f, 0f, 9f, 22f, 27f, black, trim);
                b.Box(-9f, 81f, 0f, 9f, 22f, 9f, black, trim);
                b.Box(9f, 81f, 0f, 9f, 22f, 9f, black, trim);
                b.Box(-4.5f, 103f, 0f, 18f, 30f, 9f, black, trim);
                foreach (float level in new[] { 61f, 79f, 101f, 127f })
                    for (int face = 0; face < 4; face++)
                    {
                        float length = level < 100f ? 27f : level < 110f ? 9f : face % 2 == 0 ? 18f : 9f, away = level < 100f ? 13.5f : level < 110f ? (face % 2 == 0 ? 13.5f : 13.5f) : face % 2 == 0 ? 4.5f : 9f;
                        float shift = level < 110f ? 0f : -4.5f;
                        b.At(shift, 0f, 0f, face * 90f, () => b.Slab(0f, level, -away, level == 79f ? 9f : length, 2f, 0.12f, band));
                    }
                foreach (float side in new[] { -9f, 0f })
                {
                    b.Cylinder(side, 133f, 0f, 1f, 6f, white, 8, false);
                    b.Cylinder(side, 139f, 0f, 0.5f, 20f, white, 6, false);
                }
                // The entrance below its glass arch
                b.Arch(0f, 2.5f, -14.6f, 5f, 4f, 0.5f, 2.4f, white, 0f, 12, false);
            });
        }

        /// <summary>
        /// One of the two towers like corn, with cars in the lower third
        /// </summary>
        private static void MarinaCity(CityBuilder b, float x, float z)
        {
            int concrete = b.Concrete(0xCFC9BC), glass = b.Paint(0x4A5A62), dark = b.Paint(0x3A3A38);
            b.Landmark(x, z, 0f, 20f, 20f, () =>
            {
                const int FLOORS = 22;
                const float HIGH = 3.1f;
                b.Cylinder(0f, -1f, 0f, 7.4f, FLOORS * HIGH + 1.4f, dark, 16);
                for (int floor = 1; floor <= FLOORS; floor++)
                {
                    float y = floor * HIGH;
                    bool isParking = floor <= 7;
                    if (!isParking)
                        b.Round(0f, y - HIGH + 0.5f, 0f, 16, floor % 2 == 0 ? glass : dark, false, 7.5f, 0f, 7.5f, HIGH - 0.5f);
                    b.Cylinder(0f, y, 0f, isParking ? 10f : 8.4f, 0.4f, concrete, 24);
                    if (isParking)
                    {
                        b.Round(0f, y + 0.4f, 0f, 24, concrete, false, 10f, 0f, 10f, 0.7f);
                        for (int car = 0; car < 9; car++)
                            if ((car * 7 + floor * 5) % 4 != 0 && floor < 7)
                                b.Box(CityMath.Sin(car * 40f) * 8.6f, y + 0.5f, CityMath.Cos(car * 40f) * 8.6f, 1.6f, 1.2f, 2.4f, b.Paint(new[] { 0xB8382A, 0xE4E6E6, 0x3E5F96, 0xB9BEC2 }[(car + floor) % 4]), -1, car * 40f, false);
                        continue;
                    }
                    for (int petal = 0; petal < 16; petal++)
                    {
                        float a = petal * 22.5f;
                        b.Cylinder(CityMath.Sin(a) * 8.5f, y, CityMath.Cos(a) * 8.5f, 1.7f, 1.2f, concrete, 7, false);
                    }
                }
                b.Cylinder(0f, FLOORS * HIGH + 0.4f, 0f, 4f, 7f, concrete, 14);
                for (int i = 0; i < 8; i++)
                    b.At(0f, 0f, 0f, i * 45f, () => b.Box(0f, -1f, -9f, 0.7f, HIGH * 7f, 0.9f, concrete));
            });
        }

        private static void Wrigley(CityBuilder b, float x, float z)
        {
            int white = b.Windows(0xEDEADF, 0x59666C), trim = b.Paint(0xF1EEE4), dark = b.Paint(0x3A3A38), face = b.Paint(0xF6F3EA);
            b.Landmark(x, z, 180f, 25f, 24f, () =>
            {
                b.Hall(0f, -1f, 0f, 24f, 46f, 22f, white, trim);
                foreach (float level in new[] { 8f, 30f, 43.6f })
                    b.Slab(0f, level, -11f, 24.6f, 0.8f, 0.6f, trim, false);
                b.Box(0f, 45f, -3f, 11f, 15f, 11f, white, trim);
                for (int side = 0; side < 4; side++)
                    b.At(0f, 0f, -3f, side * 90f, () =>
                    {
                        b.Disc(0f, 54.5f, -5.6f, 2.8f, dark, 20);
                        b.Disc(0f, 54.5f, -5.66f, 2.5f, face, 20);
                        b.Slab(0f, 54.5f, -5.68f, 0.2f, 1.9f, 0.05f, dark);
                        b.Slab(0.6f, 54.4f, -5.68f, 1.3f, 0.2f, 0.05f, dark);
                    });
                b.Box(0f, 60f, -3f, 8f, 6f, 8f, trim);
                b.Cylinder(0f, 66f, -3f, 2.6f, 5f, trim, 10);
                b.Dome(0f, 71f, -3f, 2.6f, 3f, trim, 10, false);
                b.Cylinder(0f, 74f, -3f, 0.25f, 5f, dark, 6, false);
            });
        }

        /// <summary>
        /// The tower of the newspaper, with a crown like a cathedral
        /// </summary>
        private static void Tribune(CityBuilder b, float x, float z)
        {
            int wall = b.Windows(0xC2B69C), trim = b.Stone(0xCBC0A8);
            b.Landmark(x, z, 90f, 24f, 24f, () =>
            {
                b.Hall(0f, -1f, 0f, 22f, 66f, 22f, wall, trim);
                for (int i = 0; i < 4; i++)
                    b.At(0f, 0f, 0f, i * 90f, () =>
                    {
                        foreach (float side in new[] { -10.4f, 10.4f })
                            b.Slab(side, 5f, -11f, 1f, 62f, 0.5f, trim);
                        foreach (float side in new[] { -5f, 0f, 5f })
                            b.Slab(side, 5f, -11f, 0.6f, 62f, 0.4f, trim);
                    });
                b.Round(0f, 65f, 0f, 8, trim, true, 6f, 0f, 6f, 16f, 5f, 17f);
                for (int i = 0; i < 8; i++)
                {
                    float a = 22.5f + i * 45f;
                    V3 On(float r, float y) => new V3(CityMath.Sin(a) * r, y, CityMath.Cos(a) * r);
                    V3 foot = On(9.6f, 65f);
                    b.Box(foot.X, 65f, foot.Z, 1.3f, 9f, 1.3f, trim, -1, a);
                    b.Taper(foot.X, 74f, foot.Z, 1.3f, 1.3f, 4f, 0.1f, 0.1f, trim, -1, a, false);
                    b.Beam(On(9.4f, 72f), On(5.8f, 78f), 0.7f, 0.9f, trim, false);
                    V3 top = On(5.2f, 82f);
                    b.Taper(top.X, 81f, top.Z, 1f, 1f, 4f, 0.1f, 0.1f, trim, -1, a, false);
                }
            });
        }

        /// <summary>
        /// The black tower with the large crosses on its sides
        /// </summary>
        private static void Hancock(CityBuilder b, float x, float z)
        {
            int black = b.Glass(0x2F383E, 0x24292D), steel = b.Paint(0x23282B), white = b.Paint(0xE9ECEC);
            b.Landmark(x, z, 90f, 34f, 30f, () =>
            {
                const float W = 29f, D = 23f, TOP = 0.62f, HEIGHT = 122f, FOOT = 9f;
                b.Hall(0f, -1f, 0f, W, FOOT + 1f, D, black, steel);
                b.Taper(0f, FOOT, 0f, W, D, HEIGHT - FOOT, W * TOP, D * TOP, black, steel);
                V3 On(int face, float side, float t)
                {
                    float shrink = 1f - (1f - TOP) * t, half = (face % 2 == 0 ? W : D) / 2f * shrink, away = (face % 2 == 0 ? D : W) / 2f * shrink + 0.1f;
                    return new V3(side * half, FOOT + (HEIGHT - FOOT) * t, -away);
                }
                for (int face = 0; face < 4; face++)
                    b.At(0f, 0f, 0f, face * 90f, () =>
                    {
                        const int CROSSES = 5;
                        float low = 0f, part = 0.245f;
                        for (int i = 0; i < CROSSES; i++)
                        {
                            float high = low + part;
                            b.Beam(On(face, -1f, low), On(face, 1f, high), 0.9f, 0.3f, steel, false);
                            b.Beam(On(face, 1f, low), On(face, -1f, high), 0.9f, 0.3f, steel, false);
                            b.Beam(On(face, -1f, low), On(face, 1f, low), 0.9f, 0.3f, steel, false);
                            low = high;
                            part *= 0.9f;
                        }
                        b.Beam(On(face, -1f, 0f), On(face, -1f, 1f), 0.9f, 0.5f, steel, false);
                    });
                b.Box(0f, HEIGHT, 0f, W * TOP * 0.9f, 3f, D * TOP * 0.8f, steel);
                foreach (float side in new[] { -6f, 6f })
                {
                    b.Cylinder(side, HEIGHT + 3f, 0f, 0.9f, 6f, white, 8, false);
                    b.Cylinder(side, HEIGHT + 9f, 0f, 0.4f, 17f, white, 6, false);
                }
            });
        }

        /// <summary>
        /// The little castle that was left after the great fire
        /// </summary>
        private static void WaterTower(CityBuilder b, float x, float z)
        {
            int wall = b.Stone(0xDACDAA), copper = b.Paint(0x5F8F82), pane = b.Paint(0x35424A);
            b.Landmark(x, z, 90f, 17f, 17f, () =>
            {
                for (int step = 0; step < 2; step++)
                {
                    float w = 13f - step * 4f, y = step * 5f;
                    b.Box(0f, y - 1f, 0f, w, 6f, w, wall);
                    for (int i = 0; i < 4; i++)
                    {
                        float a = 45f + i * 90f, r = w * 0.7071f;
                        b.Cylinder(CityMath.Sin(a) * r, y - 1f, CityMath.Cos(a) * r, 0.9f, 8f, wall, 8);
                        b.Round(CityMath.Sin(a) * r, y + 7f, CityMath.Cos(a) * r, 8, wall, false, 1.1f, 0f, 1.1f, 0.6f, 0f, 2f);
                        b.At(0f, y, 0f, i * 90f, () =>
                        {
                            b.Slab(0f, 0.6f, -w / 2f, 1.4f, 3f, 0.1f, pane);
                            b.Arch(0f, 3.6f, -w / 2f - 0.05f, 0.9f, 0.9f, 0.3f, 0.2f, wall, 0f, 8, false);
                        });
                    }
                }
                b.Round(0f, 10f, 0f, 8, wall, true, 2.6f, 0f, 2.2f, 1f, 2f, 14f, 2.8f, 15f, 2.8f, 16f);
                b.Round(0f, 26f, 0f, 8, copper, false, 2.2f, 0f, 2.2f, 2f, 2.6f, 2.2f, 1.6f, 4f, 0.2f, 6.4f);
            });
        }

        private static void Theater(CityBuilder b, float x, float z)
        {
            int wall = b.Stone(0xD6C8A8), trim = b.Paint(0xE6DCC2), red = b.Paint(0xB3281F), gold = b.Paint(0xE9B93A), white = b.Paint(0xF4F0E4), dark = b.Paint(0x2E2A28);
            b.Landmark(x, z, 90f, 24f, 21f, () =>
            {
                b.Hall(0f, -1f, 1f, 23f, 17f, 18f, wall, trim);
                b.Arch(0f, 8f, -8.1f, 5f, 5f, 0.9f, 0.5f, trim, 0f, 16, false);
                b.Disc(0f, 8.2f, -8.06f, 4.4f, dark, 20);
                b.Slab(0f, 15.2f, -8f, 23.6f, 0.9f, 0.7f, trim, false);
                // The roof with the names of the shows, and the sign that everyone knows
                b.Box(0f, 4.4f, -10f, 13f, 1.9f, 4.4f, red);
                b.Box(0f, 4.3f, -10f, 13.3f, 0.2f, 4.7f, gold, -1, 0f, false);
                b.Box(0f, 6.2f, -10f, 13.3f, 0.2f, 4.7f, gold, -1, 0f, false);
                b.Box(0f, 4.7f, -12.24f, 11f, 1.3f, 0.06f, white, -1, 0f, false);
                b.Sign("TONIGHT BLUES", 0f, 4.95f, -12.3f, 0f, 0.8f, dark, 0.05f);
                b.Box(-9.4f, 6.8f, -9.6f, 0.9f, 17f, 3f, red);
                b.Box(-9.4f, 6.6f, -9.6f, 1.1f, 0.3f, 3.2f, gold, -1, 0f, false);
                b.Box(-9.4f, 23.8f, -9.6f, 1.1f, 0.3f, 3.2f, gold, -1, 0f, false);
                const string NAME = "CHICAGO";
                for (int i = 0; i < NAME.Length; i++)
                    foreach (float side in new[] { -1f, 1f })
                        b.Sign(NAME[i].ToString(), -9.4f + side * 0.48f, 21.4f - i * 2.3f, -9.6f, side < 0f ? 90f : 270f, 1.8f, white, 0.06f);
            });
        }

        /// <summary>
        /// The large red steel bird on its square
        /// </summary>
        private static void Flamingo(CityBuilder b, float x, float z)
        {
            int red = b.Paint(0xC9362A);
            b.OnGround(x, z, 20f, () =>
            {
                void Leg(float fx, float fz, float tx, float tz, float high)
                {
                    V3 last = new V3(fx, -0.5f, fz);
                    for (int i = 1; i <= 6; i++)
                    {
                        float t = i / 6f;
                        var next = new V3(CityMath.Lerp(fx, tx, t * t), high * CityMath.Sin(t * 90f), CityMath.Lerp(fz, tz, t * t));
                        b.Beam(last, next, 1.3f - t * 0.5f, 0.5f, red);
                        last = next;
                    }
                }
                Leg(-6.5f, -3f, 0f, 0f, 9f);
                Leg(-5f, 4f, 0f, 0f, 9f);
                Leg(7.5f, 4f, 0f, 0f, 9f);
                Leg(6f, -4f, 1f, 0f, 11f);
                b.Beam(new V3(0f, 9f, 0f), new V3(3f, 11f, -1f), 1f, 0.6f, red);
                b.Beam(new V3(3f, 11f, -1f), new V3(8.5f, 9.2f, -2.4f), 1f, 0.5f, red);
            });
            b.Reserve(x, z, 17f, 11f);
        }

        /// <summary>
        /// A large hall with a row of columns at its front
        /// </summary>
        private static void Temple(CityBuilder b, float x, float z, float yaw, float width, float depth, float height, int stone)
        {
            int wall = b.Material(CityTexture.Stone, 0xD2C7B0, 0, 2.6f), trim = b.Paint(0xE0D8C6), glass = b.Paint(0x6F8C98), pane = b.Paint(0x3E4C54);
            b.Landmark(x, z, yaw, width + 2f, depth + 8f, () =>
            {
                b.Hall(0f, -1f, 3f, width, height + 1f, depth, wall, trim);
                float front = 3f - depth / 2f, half = width * 0.27f;
                b.Box(0f, -1f, front - 2.4f, half * 2f + 3f, 1.35f, 4.8f, stone);
                for (int i = 0; i < 6; i++)
                    b.Cylinder(-half + half * 2f * i / 5f, 0.3f, front - 3.8f, 0.72f, height - 2.3f, trim, 12);
                b.Box(0f, height - 2f, front - 2.2f, half * 2f + 3f, 1.8f, 4.4f, trim);
                b.Gable(0f, height - 0.2f, front - 2.2f, half * 2f + 3.4f, 4.8f, 3.4f, trim, wall, 0f, false);
                for (int face = 0; face < 4; face++)
                {
                    float length = face % 2 == 0 ? width : depth, away = (face % 2 == 0 ? depth : width) / 2f;
                    b.At(0f, 0f, 3f, face * 90f, () =>
                    {
                        b.Slab(0f, height - 1.4f, -away, length + 0.6f, 0.9f, 0.5f, trim, false);
                        for (float along = -length / 2f + 2.4f; along < length / 2f - 1f; along += 3.8f)
                        {
                            if (face == 0 && Math.Abs(along) < half + 1f)
                                continue;
                            b.Slab(along, 4.4f, -away, 1.7f, height - 7f, 0.1f, pane);
                            b.Slab(along + 1.9f, 0f, -away, 0.7f, height - 1.4f, 0.35f, trim);
                        }
                    });
                }
                b.Taper(0f, height, 4f, width * 0.5f, depth * 0.5f, 3f, width * 0.42f, depth * 0.2f, glass);
            });
        }

        private static void Lion(CityBuilder b, float x, float z)
        {
            int green = b.Paint(0x5F8F7C), stone = b.Stone(0xC6BBA6);
            b.OnGround(x, z, 90f, () =>
            {
                b.Box(0f, -0.5f, 0f, 1.6f, 1.9f, 3.4f, stone);
                b.Box(0f, 2.1f, 0.2f, 0.8f, 0.8f, 2f, green, -1, 0f, false);
                b.Box(0f, 2.3f, -1f, 1f, 1.2f, 0.8f, green);
                b.Box(0f, 2.9f, -1.5f, 0.6f, 0.6f, 0.6f, green, -1, 0f, false);
                foreach (float side in new[] { -0.28f, 0.28f })
                    foreach (float end in new[] { -0.7f, 1f })
                        b.Box(side, 1.4f, end, 0.24f, 0.9f, 0.3f, green, -1, 0f, false);
                b.Beam(new V3(0f, 2.7f, 1.2f), new V3(0f, 2.1f, 2f), 0.15f, 0.15f, green, false);
            });
            b.Reserve(x, z, 4f, 3f);
        }

        /// <summary>
        /// Cloud Gate, which everyone calls the Bean
        /// </summary>
        private static void Bean(CityBuilder b, float x, float z)
        {
            int mirror = b.Material(CityTexture.Plaster, 0xC3D6E2, 0, 30f, 0f, 0.95f), dark = b.Material(CityTexture.Plaster, 0x8FA6B4, 0, 30f, 0f, 0.9f);
            b.Landmark(x, z, 90f, 24f, 16f, () =>
            {
                const int LONG = 24, ROUND = 20;
                V3 On(int i, int k)
                {
                    float a = 180f * i / LONG, c = 360f * k / ROUND, along = -CityMath.Cos(a), size = (float)Math.Pow(CityMath.Sin(a), 0.72);
                    float y = CityMath.Cos(c) * size, side = CityMath.Sin(c) * size;
                    float up = 5.2f + y * 5.1f;
                    // The arch below it
                    if (y < 0f)
                        up = CityMath.Lerp(up, up + 4f, CityMath.Smooth(0.72f, 0.1f, Math.Abs(along)) * -y);
                    return new V3(along * 10.5f, up, side * 6.3f);
                }
                for (int i = 0; i < LONG; i++)
                    for (int k = 0; k < ROUND; k++)
                        b.Panel(On(i, k), On(i, k + 1), On(i + 1, k + 1), On(i + 1, k), k >= ROUND / 4 && k < ROUND * 3 / 4 ? dark : mirror);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Solid(side * 7.6f, 0f, 0f, 3.4f, 7.4f, 7f);
                    b.Solid(side * 9.4f, 2.4f, 0f, 1.4f, 5.4f, 5f);
                    b.Solid(side * 4.6f, 3.6f, 0f, 3.4f, 5.4f, 9f);
                }
                b.Solid(0f, 5f, 0f, 6.4f, 4.8f, 9f);
            });
            b.KeepClear(x, z, 30f, 26f);
        }

        /// <summary>
        /// The stage with waves of steel around it
        /// </summary>
        private static void Pavilion(CityBuilder b, float x, float z)
        {
            int steel = b.Material(CityTexture.Plaster, 0xC4CCD0, 0, 30f, 0f, 0.85f), wood = b.Planks(0xB58A5C), dark = b.Paint(0x5A4A3E), pipe = b.Paint(0xA9B1B4);
            b.Landmark(x, z, 0f, 36f, 20f, () =>
            {
                b.Box(0f, -1f, 2f, 20f, 2.1f, 12f, wood);
                b.Ramp(0f, 0f, -6.4f, 8f, 1.1f, 5f, wood);
                b.Box(0f, 1f, 8.4f, 22f, 11f, 1f, wood);
                foreach (float side in new[] { -1f, 1f })
                    b.Box(side * 11f, -1f, 3f, 1f, 12f, 11f, wood);
                b.Box(0f, 11f, 3.4f, 23f, 0.8f, 11f, dark);
                // Ribbons of steel that roll away from the stage
                for (int ribbon = 0; ribbon < 11; ribbon++)
                {
                    float a = -80f + ribbon * 16f, wide = 5.2f + 1.6f * CityMath.Sin(ribbon * 97f), turn = 26f * CityMath.Sin(ribbon * 131f);
                    V3 last = default, lastSide = default;
                    for (int i = 0; i <= 7; i++)
                    {
                        float t = i / 7f, r = 10.5f + 9f * t, curl = 7f * t * t, high = 1f;
                        var spot = new V3(CityMath.Sin(a) * r * 1.05f, 2.6f + CityMath.Cos(a) * r * 0.82f * high, -3f - 5f * CityMath.Sin(t * 110f) + curl * 0.9f);
                        var across = new V3(CityMath.Cos(a + turn * t) * wide / 2f, -CityMath.Sin(a + turn * t) * wide / 2f, (ribbon % 2 == 0 ? 1f : -1f) * t * 1.4f);
                        if (i > 0)
                        {
                            b.Panel(last - lastSide, spot - across, spot + across, last + lastSide, steel);
                            b.Panel(last + lastSide, spot + across, spot - across, last - lastSide, steel);
                        }
                        last = spot;
                        lastSide = across;
                    }
                }
            });
            // Pipes above the lawn
            float ground = b.Height(x, z - 34f);
            b.At(x, ground, z - 38f, 0f, () =>
            {
                V3 On(float side, float along) => new V3(side * 15f, 2f + 9f * (1f - side * side * 0.9f), along);
                foreach (float along in new[] { -18f, -6f, 6f, 18f })
                {
                    for (int i = -4; i < 4; i++)
                        b.Beam(On(i / 4f, along), On((i + 1) / 4f, along), 0.5f, 0.5f, pipe, false);
                    foreach (float side in new[] { -15f, 15f })
                        b.Cylinder(side, -1f, along, 0.4f, 4f, pipe, 8);
                }
                for (int i = -3; i <= 3; i++)
                    b.Beam(On(i / 4f, -18f), On(i / 4f, 18f), 0.35f, 0.35f, pipe, false);
            });
        }

        /// <summary>
        /// One of the two glass blocks that show faces
        /// </summary>
        private static void Face(CityBuilder b, float x, float z)
        {
            int block = b.Glass(0x5A7480, 0x6E8690), skin = b.Paint(0xD9A583), hair = b.Paint(0x4A3428), eye = b.Paint(0x2A2A2C), lips = b.Paint(0xB3584C);
            bool isFirst = z > -80f;
            b.Landmark(x, z, isFirst ? 0f : 180f, 7f, 4f, () =>
            {
                b.Box(0f, -0.5f, 0f, 6f, 13.5f, 2f, block);
                b.Slab(0f, 1.4f, -1f, 5.2f, 10.8f, 0.08f, hair);
                b.Slab(0f, 1.8f, -1f, 4.3f, 9f, 0.14f, skin);
                foreach (float side in new[] { -1.1f, 1.1f })
                {
                    b.Slab(side, 7.6f, -1f, 0.9f, 0.5f, 0.2f, eye);
                    b.Slab(side, 8.5f, -1f, 1.2f, 0.25f, 0.2f, hair);
                }
                b.Slab(0f, 5.4f, -1f, 0.6f, 1.6f, 0.24f, skin);
                b.Slab(0f, 3.6f, -1f, 1.9f, 0.6f, 0.2f, lips);
            });
        }

        /// <summary>
        /// Buckingham Fountain with its three bowls
        /// </summary>
        private static void Fountain(CityBuilder b, float x, float z, int stone)
        {
            int pink = b.Stone(0xD9B8A0), water = b.Paint(0x6FA9BE), jet = b.Paint(0xE4EFF4), copper = b.Paint(0x5F8F82);
            b.Landmark(x, z, 0f, 36f, 36f, () =>
            {
                b.Cylinder(0f, -0.5f, 0f, 16f, 1f, pink, 32);
                b.Round(0f, 0.5f, 0f, 32, pink, true, 16f, 0f, 16f, 0.5f);
                b.Cylinder(0f, 1f, 0f, 15.2f, 0.04f, water, 32, false);
                float y = 1f;
                foreach (float radius in new[] { 7.6f, 4.8f, 2.6f })
                {
                    b.Round(0f, y, 0f, 24, pink, true, radius * 0.45f, 0f, radius * 0.5f, 1.2f, radius, 2f, radius, 2.5f);
                    b.Cylinder(0f, y + 2.5f, 0f, radius * 0.94f, 0.04f, water, 24, false);
                    y += 2.5f;
                }
                b.Taper(0f, y, 0f, 0.7f, 0.7f, 9f, 0.15f, 0.15f, jet, -1, 0f, false);
                for (int i = 0; i < 12; i++)
                {
                    float a = i * 30f;
                    b.Beam(new V3(CityMath.Sin(a) * 14f, 1f, CityMath.Cos(a) * 14f), new V3(CityMath.Sin(a) * 9.6f, 4.6f, CityMath.Cos(a) * 9.6f), 0.14f, 0.14f, jet, false);
                    b.Beam(new V3(CityMath.Sin(a) * 9.6f, 4.6f, CityMath.Cos(a) * 9.6f), new V3(CityMath.Sin(a) * 6.8f, 3.6f, CityMath.Cos(a) * 6.8f), 0.12f, 0.12f, jet, false);
                }
                for (int i = 0; i < 4; i++)
                {
                    float a = 45f + i * 90f;
                    b.At(CityMath.Sin(a) * 11.4f, 1f, CityMath.Cos(a) * 11.4f, a + 180f, () =>
                    {
                        b.Beam(new V3(0f, 0f, 1.4f), new V3(0f, 1.2f, -0.6f), 0.7f, 0.6f, copper, false);
                        b.Beam(new V3(0f, 1f, -0.6f), new V3(0f, 2.1f, -1.1f), 0.5f, 0.5f, copper, false);
                        b.Box(0f, 1.9f, -1.5f, 0.4f, 0.4f, 0.9f, copper, -1, 0f, false);
                    });
                }
            });
        }
    }
}

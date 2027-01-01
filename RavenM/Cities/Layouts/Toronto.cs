using System;
using static RavenM.Cities.Layouts.Shared;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Toronto at the lake: the CN Tower and the stadium with its dome, the curved city hall, the brick houses of the
    /// Distillery, a castle in the north, and the islands with their small airport.
    /// </summary>
    public static class Toronto
    {
        private const float SHORE = -192f, TOWER_X = -24f, TOWER_Z = -112f, DOME_X = -112f, DOME_Z = -112f, HALL_X = 20f, HALL_Z = 134f, CASTLE_X = -222f, CASTLE_Z = 262f, MUSEUM_X = -84f, MUSEUM_Z = 268f;

        private static float Shore(float x, float z)
        {
            float land = z - SHORE - (x > 150f ? 9f * CityMath.Sin((x - 150f) * 1.4f) : 0f);
            foreach (float slip in new[] { -62f, 66f })
                land = Math.Min(land, Math.Max(Math.Abs(x - slip) - 13f, z + 168f));
            float island = 24f * (1f - (float)Math.Sqrt((x + 110f) * (x + 110f) / (250f * 250f) + (z + 302f) * (z + 302f) / (34f * 34f)));
            return Math.Max(land, island);
        }

        public static CityMap Build()
        {
            var b = new CityBuilder("toronto", "Toronto", 1834);
            b.Grows(CityTree.Round, CityTree.Oak, CityTree.Round, CityTree.Birch);
            b.Grows(CityTree.Pine, CityTree.Fir, CityTree.Pine);
            b.Meadow = new CityMeadow { Height = 0.35f, Flowers = new[] { 0xF2EFE2, 0xE9C84B, 0xC96A9A }, Blooming = 0.06f };
            int stone = b.Stone(0xB9B4A8), paving = b.Paving(0xB6B2A8), asphalt = b.Asphalt, grass = b.Grass(0x6F9C48, 0x5A853C), bed = b.Dirt(0x6C6853, 0x59563F), sand = b.Sand(0xDCCFA8, 0xCDBE94), runway = b.Concrete(0x8C8B88), white = b.Paint(0xF0EEE8), red = b.Paint(0xC9302E);
            b.Landscape((x, z) =>
            {
                float shore = Shore(x, z), land = 5f + CityMath.Fractal(x / 90f, z / 90f, 5, 2) * 0.6f + Hill(x, z, CASTLE_X, CASTLE_Z, 34f, 100f, 9f);
                if (z < -240f)
                    land = 3.6f * CityMath.Smooth(-2f, 9f, shore);
                return CityMath.Lerp(-7f, land, CityMath.Smooth(-3f, 1.5f, shore));
            }, paving);
            bool InPark(float x, float z) => In(x, z, -84f, 196f, 42f, 20f) || In(x, z, 214f, 160f, 40f, 34f);
            b.Cover(bed, (x, z, h) => h < 0.6f);
            b.Cover(grass, (x, z, h) => z < -240f && h > 2f || InPark(x, z) || Away(x, z, CASTLE_X, CASTLE_Z) < 56f || In(x, z, TOWER_X + 40f, -118f, 16f, 30f));
            b.Cover(sand, (x, z, h) => z < -240f && h > 0.4f && h < 2.1f);
            b.Cover(runway, (x, z, h) => z < -240f && x < -146f && z > -290f && h > 2.9f);
            b.NoHouses = (x, z) => Shore(x, z) < 14f || z < -150f && x < 150f || InPark(x, z) || Away(x, z, CASTLE_X, CASTLE_Z) < 58f || x > -176f && x < 62f && z < -62f || In(x, z, HALL_X, HALL_Z, 50f, 42f) || In(x, z, MUSEUM_X, MUSEUM_Z, 32f, 32f) || In(x, z, 20f, -34f, 46f, 16f);

            string[] signs = { "DONUTS", "POUTINE", "HOCKEY", "BAGELS", "DIM SUM", "BOOKS", "COFFEE", "RECORDS", "MAPLE", "PHARMACY", "BANK", "PUB" };
            int[] shops = { b.Shops(0x3A4048, 0xC9302E), b.Shops(0x5A4438, 0xE9B93A), b.Shops(0x2F4A52, 0xF0EBDF), b.Shops(0x4A4A44, 0x3F8A6C) };
            int[] flat = { b.Concrete(0xA9A69C), b.Paint(0x7A7871) };
            var house = new CityStyle
            {
                Walls = new[] { b.Brick(0xA04A38, 0xC9B8A4), b.Brick(0xB0684A, 0xCDBDA4), b.Brick(0x8A4436, 0xB9A894), b.Plaster(0xDCD3C0), b.Brick(0xC0A070, 0xDACDB4) }, Shops = shops, Signs = signs, Roof = CityRoof.Gable, Roofs = new[] { b.RoofTiles(0x55524E), b.RoofTiles(0x6A5A50), b.RoofTiles(0x4A5458) }, Trim = white, Accents = new[] { white, b.Paint(0x3F5A4A), b.Paint(0x8A3A34) }, Inside = b.Plaster(0xEAE2D2),
                Window = CityWindow.Sills, MinFloors = 2, MaxFloors = 3, MinWidth = 9f, MaxWidth = 14f, Sidewalk = 5f, Behind = 0.6f, Alleys = 0.35f, FireEscapes = 0.15f, Tables = 0.25f,
            };
            var brick = new CityStyle
            {
                Walls = new[] { b.Brick(0x9A4836, 0xBFAE98), b.Brick(0xA85A42, 0xC9B8A0), b.Brick(0x84402F, 0xB09E88) }, Shops = shops, Signs = new[] { "DISTILLERY", "BREWERY", "ART", "CHOCOLATE", "THEATRE", "OYSTERS" }, Roofs = flat, Trim = b.Stone(0xC9BDA4), Accents = new[] { b.Paint(0x3F5A4A), b.Paint(0x35383A) }, Inside = b.Brick(0xB0705A),
                Window = CityWindow.Sills, MinFloors = 2, MaxFloors = 5, MinWidth = 14f, MaxWidth = 21f, Sidewalk = 4f, Behind = 0.7f, FireEscapes = 0.5f, Tanks = 0.3f, Tables = 0.5f,
            };
            var tower = new CityStyle
            {
                Walls = new[] { b.Glass(0x3A4650), b.Glass(0x6F93A4), b.Glass(0x8FAEBA), b.Windows(0xC9C2B2), b.Glass(0xA88A4C) }, Shops = shops, Signs = signs, Roofs = flat, Trim = b.Paint(0xC9CCCB), Inside = b.Plaster(0xE0DDD4), Window = CityWindow.Lines, MinFloors = 10, MaxFloors = 24, MinWidth = 17f, MaxWidth = 23f, Sidewalk = 5f, Behind = 0.5f, Others = new[] { brick }, Mix = 0.24f,
            };
            b.Horizon(b.Grass(0x7F9C5C, 0x6A864A), house, 0.08f);
            b.NoDistantHouses = (x, z) => z < -190f;

            CityRoad Way(float width, CityStyle style, params float[] spots) => b.Road(width, style, asphalt, paving, spots);
            var lake = Way(17f, tower, -340f, -150f, 340f, -150f);
            var front = Way(16f, tower, -340f, -62f, 340f, -62f);
            Way(14f, tower, -340f, -4f, 340f, -4f);
            var queen = Way(15f, tower, -340f, 84f, 340f, 84f);
            Way(13f, tower, -340f, 40f, 340f, 40f);
            Way(13f, house, -340f, 168f, -36f, 168f);
            Way(13f, tower, -36f, 168f, 76f, 186f);
            Way(13f, tower, 76f, 186f, 168f, 184f);
            Way(13f, house, 168f, 120f, 340f, 120f);
            Way(14f, house, -340f, 226f, 340f, 226f);
            Way(13f, house, -160f, 300f, 340f, 300f);
            foreach (float x in new[] { -288f, -226f })
                Way(13f, house, x, -150f, x, 170f);
            Way(13f, house, -288f, 168f, -288f, 340f);
            Way(14f, tower, -166f, -150f, -166f, 340f);
            Way(14f, tower, -36f, -62f, -36f, 340f);
            var yonge = Way(15f, tower, 76f, -150f, 76f, 340f);
            Way(13f, tower, 128f, -62f, 128f, 340f);
            Way(13f, house, 182f, -150f, 182f, 120f, 168f, 120f, 168f, 340f);
            Way(13f, house, 264f, 226f, 264f, 340f);
            Way(13f, brick, 262f, -150f, 262f, 226f);
            b.Road(9f, brick, b.Cobbles(0x8A6A5A), paving, 182f, -106f, 222f, -108f, 262f, -106f);
            b.Road(9f, brick, b.Cobbles(0x8A6A5A), paving, 222f, -62f, 222f, -108f, 222f, -150f);
            b.Road(22f, null, runway, -1, -330f, -306f, -140f, -306f);
            Way(9f, null, -140f, -300f, -60f, -296f, 20f, -298f, 90f, -302f);

            Way(13f, null, -166f, -150f, -166f, -186f);
            b.Bridge(-166f, -188f, -166f, -278f, 13f, 4f, b.Concrete(0xB9B6AC), stone);
            b.Quay(stone, 5f, -384f, SHORE, -75f, SHORE, -75f, -168f, -49f, -168f, -49f, SHORE, 53f, SHORE, 53f, -168f, 79f, -168f, 79f, SHORE, 150f, SHORE);
            var east = new float[20];
            for (int i = 0; i < 10; i++)
            {
                east[i * 2] = 150f + i * 26f;
                east[i * 2 + 1] = SHORE + 9f * CityMath.Sin(i * 26f * 1.4f);
            }
            b.Quay(stone, 5f, east);
            b.CoastRamp(-130f, -182f, -130f, -204f, stone, CityVehicleType.AttackBoat);
            b.CoastRamp(20f, -182f, 20f, -204f, stone);
            b.CoastRamp(98f, -182f, 98f, -204f, stone, CityVehicleType.AttackBoat);
            b.CoastRamp(-96f, -284f, -96f, -262f, stone);
            b.CoastRamp(24f, -290f, 24f, -265f, stone);
            b.Pier(-100f, -190f, -100f, -222f, 6f);
            b.Pier(42f, -190f, 42f, -220f, 6f);

            int castle = b.Point("Castle", CASTLE_X, CASTLE_Z - 36f, 0, 12f, 18f, 90f);
            int museum = b.Point("Museum", MUSEUM_X + 10f, MUSEUM_Z - 40f, -1, 9f);
            int kensington = b.Point("Kensington", -226f, 84f, -1, 10f);
            int chinatown = b.Point("Chinatown", -166f, 84f, -1, 10f);
            int hall = b.Point("City Hall", HALL_X, HALL_Z - 30f, -1, 10f);
            int dundas = b.Point("Dundas Square", 92f, 184f, -1, 9f);
            int cabbage = b.Point("Riverdale", 214f, 160f, -1, 10f);
            int bay = b.Point("Bay Street", 76f, -4f, -1, 10f);
            int cn = b.Point("CN Tower", TOWER_X + 22f, TOWER_Z + 8f, -1, 9f);
            int fort = b.Point("Liberty Village", -257f, -62f, -1, 10f);
            int harbor = b.Point("Harbourfront", 4f, -170f, -1, 9f);
            int airport = b.Point("Island Airport", -180f, -286f, -1, 10f);
            int distillery = b.Point("Distillery", 222f, -106f, 1, 12f, 18f, 90f);
            b.Link(castle, museum, castle, kensington, kensington, chinatown, museum, hall, chinatown, hall, chinatown, cn, kensington, fort, fort, cn, hall, dundas, dundas, cabbage, hall, bay, bay, cn, bay, distillery, cabbage, distillery, cn, harbor, harbor, distillery);
            b.LinkByWater(harbor, airport, airport, fort, airport, distillery);

            Tower(b, red);
            Dome(b, white);
            CityHall(b, stone);
            OldHall(b);
            Union(b, stone);
            Castle(b);
            Museum(b);
            b.Skyscraper(104f, 18f, 24f, 22f, 98f, b.Glass(0xA88A4C), b.Paint(0xC9A85A), 1);
            b.Skyscraper(50f, 18f, 22f, 22f, 112f, b.Glass(0x2E3238), b.Paint(0x3A3E42), 1);
            b.Skyscraper(104f, -34f, 22f, 24f, 90f, b.Windows(0xE6E3DA), white, 1);
            b.Skyscraper(-62f, 18f, 22f, 20f, 84f, b.Glass(0x6F93A4), white, 3);
            b.Screens(104f, 204f, 0f, 15f, 34f, "DUNDAS", "HOCKEY", "TORONTO", "MAPLE");
            Letters(b, red);
            Airport(b, white, red);
            b.Market(-206f, 106f, 90f, 1, 4, 0xC9302E, 0xE9B93A, 0x3F8A6C, 0xF0EBDF);
            b.Market(-196f, 62f, 0f, 1, 3, 0xC9302E, 0xE9B93A, 0x3F8A6C, 0xF0EBDF);
            b.Ship(-18f, -208f, 90f, 50f, 0xF0EDE4, false);
            b.Ship(190f, -236f, 78f, 90f, 0x6A2F2A, true);
            b.FerrisWheel(-36f, -298f, 0f, 15f, white, red);
            foreach (var spot in new[] { new V3(-150f, -232f, 60f), new V3(-20f, -246f, 100f), new V3(70f, -232f, 40f), new V3(140f, -270f, 90f), new V3(250f, -270f, 120f), new V3(66f, -182f, 0f) })
                b.SailBoat(spot.X, spot.Y, spot.Z, b.Random.Pick(0xF1ECE0, 0xC9302E, 0x2F5F8A));
            foreach (float x in new[] { -120f, 30f, 200f })
                Streetcar(b, x, 87f, 90f, red);
            Streetcar(b, 73f, 120f, 0f, red);

            b.Vehicles(castle, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(distillery, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(hall, CityVehicleType.Tank);
            b.Vehicles(fort, CityVehicleType.Tank);
            b.Vehicles(bay, CityVehicleType.Apc);
            b.Vehicles(chinatown, CityVehicleType.Quad);
            b.Vehicles(kensington, CityVehicleType.Jeep);
            b.Vehicles(cabbage, CityVehicleType.Apc);
            b.Vehicles(cn, CityVehicleType.Quad);
            b.Vehicles(museum, CityVehicleType.Quad);
            b.Vehicles(airport, CityVehicleType.Jeep);
            b.Vehicles(harbor, CityVehicleType.Quad);
            b.VehicleAt(CityVehicleType.TransportHelicopter, -236f, -284f, 90f);
            b.VehicleAt(CityVehicleType.AttackHelicopter, -262f, -288f, 90f);
            b.VehicleAt(CityVehicleType.TransportHelicopter, 196f, -182f, 0f);
            b.VehicleAt(CityVehicleType.TransportHelicopter, CASTLE_X + 42f, CASTLE_Z - 8f, 180f);
            b.Turret(CityTurretType.AntiAir, -40f, -176f, 180f);
            b.Turret(CityTurretType.AntiTank, 100f, -172f, 300f);
            b.Turret(CityTurretType.AntiTank, -8f, 98f, 180f);
            b.Turret(CityTurretType.MachineGun, 40f, 98f, 180f);
            b.Turret(CityTurretType.MachineGun, -206f, 226f, 180f);
            b.Turret(CityTurretType.AntiAir, 200f, 150f, 200f);
            b.Turret(CityTurretType.MachineGun, -152f, -284f, 30f);
            b.Metro(-48f, 72f, 90f, "SUBWAY");
            b.Metro(92f, 96f, 0f, "SUBWAY");

            b.Avenue(lake, CityTree.Round, 20f, 3f, 0.9f);
            b.Avenue(front, CityTree.Round, 24f, 3f, 0.85f);
            b.Bus(-210f, -64f, 90f, 0xC9302E);
            b.Bus(130f, 250f, 0f, 0xC9302E);
            b.Life(grass, CityTree.Round, 0.26f, new[] { 0xF0EDE4, 0xB9BEC2, 0x26282B, 0xC9302E, 0x3E6FC4, 0xE9823A }, b.FoodCart, b.Planter, b.Bicycles, b.Kiosk);
            b.Scatter(120, 0f, -300f, 240f, 7f, (x, z) => b.Tree(b.Random.Pick(CityTree.Round, CityTree.Willow, CityTree.Pine), x, z, 1f), (x, z) => z < -262f && x > -130f && b.Height(x, z) > 2.2f);
            b.Scatter(60, CASTLE_X, CASTLE_Z, 56f, 6f, (x, z) => b.Tree(b.Random.Pick(CityTree.Round, CityTree.Pine, CityTree.Oak), x, z, 1f), (x, z) => Away(x, z, CASTLE_X, CASTLE_Z) > 32f && z > CASTLE_Z - 26f);
            b.Scatter(60, 214f, 160f, 50f, 7f, (x, z) => b.Tree(CityTree.Oak, x, z, 0.9f), InPark);
            b.Scatter(40, -84f, 196f, 50f, 7f, (x, z) => b.Tree(CityTree.Round, x, z, 1f), InPark);

            b.Map.Radius = 326f;
            b.Map.Sky = new CitySky { Sun = 0xFFF0DA, SunPitch = 40f, SunYaw = 200f, Sky = 0x78AEDC, Fog = 0xCFDDE6, FogDensity = 0.0011f };
            b.Map.Eye = new V3(70f, 60f, -262f);
            b.Map.Target = new V3(-20f, 44f, -80f);
            return b.Finish();
        }

        private static void Tower(CityBuilder b, int red)
        {
            int concrete = b.Concrete(0xCFCBC0), dark = b.Paint(0x35393E), white = b.Paint(0xE9E7E0);
            b.Landmark(TOWER_X, TOWER_Z, 0f, 32f, 32f, () =>
            {
                b.Cylinder(0f, -1f, 0f, 14f, 1.3f, concrete, 24);
                b.Hall(0f, 0.3f, 0f, 18f, 5f, 18f, b.Glass(0x6F93A4), concrete);
                for (int i = 0; i < 3; i++)
                    b.At(0f, 0f, 0f, i * 120f, () =>
                    {
                        b.Taper(0f, 5f, -4.6f, 2.4f, 8.6f, 52f, 1.8f, 3.4f, concrete, -1, 0f, true, 0f, 2.6f);
                        b.Taper(0f, 57f, -2f, 1.8f, 3.4f, 40f, 1.5f, 1.6f, concrete, -1, 0f, true, 0f, 0.8f);
                    });
                b.Cylinder(0f, 5f, 0f, 2.8f, 92f, concrete, 6);
                b.Round(0f, 92f, 0f, 24, white, true, 2.6f, 0f, 7f, 3.4f, 9.4f, 4f, 9.6f, 6.4f);
                b.Cylinder(0f, 98.4f, 0f, 9f, 3f, dark, 24);
                b.Cylinder(0f, 101.4f, 0f, 9.4f, 0.8f, red, 24);
                b.Round(0f, 102.2f, 0f, 24, white, false, 8.6f, 0f, 7f, 1.6f, 3f, 2.4f);
                b.Cylinder(0f, 104f, 0f, 1.7f, 24f, concrete, 6);
                b.Cylinder(0f, 128f, 0f, 3f, 2.4f, dark, 16);
                b.Cylinder(0f, 130.4f, 0f, 0.9f, 14f, white, 8, false);
                b.Cylinder(0f, 144f, 0f, 0.45f, 14f, red, 6, false);
            });
        }

        private static void Dome(CityBuilder b, int white)
        {
            int wall = b.Concrete(0xC9C6BC), glass = b.Paint(0x5A7480), blue = b.Paint(0x2F5FA8), field = b.Grass(0x5FA048, 0x4F8C3C), clay = b.Dirt(0xB5744C, 0xA0623E);
            b.KeepClear(DOME_X, DOME_Z, 88f, 72f);
            b.At(DOME_X, b.Height(DOME_X, DOME_Z), DOME_Z, 0f, () =>
            {
                const int SIDES = 32;
                const float R = 34f;
                for (int i = 0; i < SIDES; i++)
                {
                    float a = i * 360f / SIDES;
                    // Four ways in
                    if (i % 8 == 0)
                        continue;
                    b.At(0f, 0f, 0f, a, () =>
                    {
                        for (int row = 0; row < 7; row++)
                            b.Box(0f, -1f, -R + 11.6f - row * 1.8f, 5f + row * 0.24f, 1.8f + row * 1.1f, 1.85f, row % 2 == 0 ? blue : wall);
                        b.Box(0f, -1f, -R, 6.9f, 15f, 1.4f, wall);
                        b.Box(0f, 4f, -R - 0.75f, 5.4f, 5f, 0.14f, glass, -1, 0f, false);
                    });
                }
                for (int i = 0; i < SIDES; i++)
                    b.At(0f, 0f, 0f, i * 360f / SIDES, () => b.Box(0f, 9.4f, -R, 6.9f, 4.8f, 1.6f, wall));
                // The roof is half open
                const int UP = 6;
                V3 On(int i, int k, float more)
                {
                    float up = k * 90f / UP, turn = i * 360f / SIDES;
                    return new V3(CityMath.Sin(turn) * CityMath.Cos(up) * (R + more), 14f + CityMath.Sin(up) * 15f + more, CityMath.Cos(turn) * CityMath.Cos(up) * (R + more));
                }
                for (int i = 4; i < 20; i++)
                    for (int k = 0; k < UP; k++)
                    {
                        b.Panel(On(i + 1, k, 0f), On(i, k, 0f), On(i, k + 1, 0f), On(i + 1, k + 1, 0f), white);
                        b.Panel(On(i, k, 0f), On(i + 1, k, 0f), On(i + 1, k + 1, 0f), On(i, k + 1, 0f), glass);
                        b.Beam(On(i, k, 0.3f), On(i, k + 1, 0.3f), 0.4f, 0.4f, wall, false);
                    }
                b.Box(12f, -0.3f, 12f, 1f, 0.36f, 1f, white, -1, 45f, false);
            });
            b.Cover(field, (x, z, h) => Away(x, z, DOME_X, DOME_Z) < 22f);
            b.Cover(clay, (x, z, h) => Away(x, z, DOME_X + 9f, DOME_Z + 9f) < 9f && Away(x, z, DOME_X, DOME_Z) < 22f);
        }

        private static void CityHall(CityBuilder b, int stone)
        {
            int wall = b.Concrete(0xCFCBC0), glass = b.Glass(0x54727E), white = b.Paint(0xE6E4DC), water = b.Paint(0x5F9FB0);
            b.Landmark(HALL_X, HALL_Z + 8f, 0f, 62f, 44f, () =>
            {
                b.Cylinder(0f, -1f, 0f, 16f, 1.3f, stone, 32);
                b.Hall(0f, 0.3f, 0f, 20f, 7f, 20f, glass, white);
                b.Round(0f, 7f, 0f, 32, white, true, 9f, 0f, 17f, 3f, 17.6f, 5f);
                b.Round(0f, 12f, 0f, 32, white, false, 17.6f, 0f, 14f, 2.4f, 0f, 3.4f);
                // Two bent towers look at each other
                foreach (float side in new[] { -1f, 1f })
                    for (int i = -3; i <= 3; i++)
                    {
                        float a = side * 90f + i * 15f, high = side < 0f ? 72f : 58f;
                        b.At(CityMath.Sin(a) * 26f, 0f, CityMath.Cos(a) * 26f, a, () =>
                        {
                            b.Box(0f, -1f, 0f, 7f, high, 6.4f, glass, white);
                            b.Box(0f, -1f, 3.6f, 7.4f, high + 1.4f, 1f, wall);
                            for (int rib = -1; rib <= 1; rib++)
                                b.Box(rib * 2.4f, 0f, 4.2f, 0.3f, high, 0.3f, white, -1, 0f, false);
                        });
                    }
            });
            b.Landmark(HALL_X + 22f, HALL_Z - 32f, 0f, 26f, 12f, () =>
            {
                b.Box(0f, -0.5f, 0f, 25f, 0.9f, 11f, stone);
                b.Box(0f, 0.2f, 0f, 24f, 0.3f, 10f, water, -1, 0f, false);
                foreach (float along in new[] { -8f, 0f, 8f })
                    b.Arch(along, 0.4f, 0f, 5.2f, 5.6f, 0.6f, 1f, white, 90f, 12, false);
            });
        }

        private static void Letters(CityBuilder b, int red)
        {
            int[] colors = { red, b.Paint(0x2F6FC4), b.Paint(0xE9B93A), b.Paint(0x3F9A6C) };
            b.OnGround(HALL_X - 22f, HALL_Z - 36f, 0f, () =>
            {
                b.Box(0f, -0.5f, 0f, 24f, 0.9f, 2f, b.Concrete(0xC9C6BC));
                for (int i = 0; i < 7; i++)
                    b.Sign("TORONTO".Substring(i, 1), -9.6f + i * 3.2f, 0.4f, 0f, 0f, 3f, colors[i % 4], 0.9f);
            });
            b.Reserve(HALL_X - 22f, HALL_Z - 36f, 25f, 4f);
        }

        private static void OldHall(CityBuilder b)
        {
            int wall = b.Windows(0xB08A68, 0x4A4A48), stone = b.Stone(0xA9805E), green = b.Paint(0x6FA08A), white = b.Paint(0xF0EDE4), dark = b.Paint(0x35302C);
            b.Landmark(102f, 128f, 0f, 36f, 34f, () =>
            {
                b.Hall(0f, -1f, 4f, 34f, 17f, 22f, wall, green);
                b.Taper(0f, 16f, 4f, 35f, 23f, 6f, 26f, 8f, green);
                b.Box(-6f, -1f, -9f, 8f, 41f, 8f, stone);
                for (int side = 0; side < 4; side++)
                    b.At(-6f, 0f, -9f, side * 90f, () => { b.Disc(0f, 33f, -4.1f, 2.6f, white, 18); b.Box(0f, 33f, -4.2f, 0.3f, 2f, 0.1f, dark, -1, 0f, false); b.Box(0.6f, 32.9f, -4.2f, 1.4f, 0.3f, 0.1f, dark, -1, 0f, false); });
                b.Box(-6f, 40f, -9f, 9f, 1f, 9f, stone);
                b.Taper(-6f, 41f, -9f, 8f, 8f, 13f, 0.4f, 0.4f, green);
                b.Arch(5f, 2f, -7.3f, 2.6f, 2.6f, 0.8f, 0.8f, stone, 0f, 10, false);
            });
        }

        private static void Union(CityBuilder b, int stone)
        {
            int wall = b.Windows(0xCDBF9F, 0x5A625E), roof = b.Concrete(0xA9A08A), trim = b.Paint(0xF0E8D4);
            b.Landmark(20f, -36f, 180f, 84f, 26f, () =>
            {
                b.Hall(0f, -1f, 3f, 30f, 17f, 18f, wall, roof);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Hall(side * 27f, -1f, 4f, 23f, 12f, 16f, wall, roof);
                    b.Slab(side * 27f, 10f, -4f, 23.4f, 0.8f, 0.6f, trim, false);
                }
                for (int i = 0; i < 12; i++)
                    b.Cylinder(-14.3f + i * 2.6f, -0.5f, -9.4f, 0.62f, 11.5f, trim, 12);
                b.Box(0f, 11f, -8f, 31f, 2.4f, 4.4f, trim);
                b.Sign("UNION", 0f, 11.5f, -10.3f, 0f, 1.5f, b.Paint(0x5A5244));
            });
        }

        /// <summary>
        /// Casa Loma on its hill
        /// </summary>
        private static void Castle(CityBuilder b)
        {
            int wall = b.Windows(0xC9B694, 0x4A4E4C), stone = b.Stone(0xBFAE8E), roof = b.RoofTiles(0xA8553C), dark = b.Paint(0x3A3A38);
            b.Landmark(CASTLE_X, CASTLE_Z, 0f, 54f, 32f, () =>
            {
                b.Hall(0f, -1f, 3f, 28f, 13f, 18f, wall, stone);
                b.Gable(0f, 12f, 3f, 29f, 19f, 6f, roof, wall);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Hall(side * 18f, -1f, 2f, 9f, 16.5f, 14f, wall, stone);
                    for (int i = 0; i < 4; i++)
                        b.Box(side * 18f - 3.6f + i * 2.4f, 15.5f, -4.7f, 1.3f, 1.2f, 0.5f, stone);
                }
                b.Cylinder(-24f, -1f, -4f, 3.4f, 25f, stone, 12);
                b.Cylinder(-24f, 24f, -4f, 4f, 1.4f, stone, 12);
                b.Round(-24f, 25.4f, -4f, 12, roof, false, 4f, 0f, 0f, 9f);
                b.Cylinder(24f, -1f, -4f, 3.8f, 31f, stone, 12);
                b.Cylinder(24f, 30f, -4f, 4.5f, 1.4f, stone, 12);
                for (int i = 0; i < 8; i++)
                    b.Box(24f + CityMath.Sin(i * 45f) * 4f, 31.4f, -4f + CityMath.Cos(i * 45f) * 4f, 1.3f, 1.3f, 1.3f, stone, -1, i * 45f, false);
                foreach (float y in new[] { 6f, 13f, 20f })
                    foreach (float side in new[] { -24f, 24f })
                        b.Box(side, y, -4f - (side < 0f ? 3.4f : 3.8f), 0.8f, 2.2f, 0.3f, dark, -1, 0f, false);
                b.Box(0f, -1f, -9f, 10f, 7.4f, 5f, stone);
                b.Arch(0f, 2f, -11.6f, 2f, 2f, 0.7f, 0.4f, b.Stone(0xD9CDB0), 0f, 10, false);
            });
        }

        /// <summary>
        /// The old museum with crystals of glass that break out of its front
        /// </summary>
        private static void Museum(CityBuilder b)
        {
            int wall = b.Windows(0xC4AE86, 0x55544C), metal = b.Paint(0xD6DBDD), window = b.Paint(0x35505E), edge = b.Paint(0x8F989C), roof = b.Concrete(0x9C9484);
            b.Landmark(MUSEUM_X, MUSEUM_Z, 0f, 52f, 40f, () =>
            {
                b.Hall(0f, -1f, 9f, 50f, 15f, 18f, wall, roof);
                // Five shards of metal and glass that lean out over the street
                void Shard(float x, float y, float z, float wide, float high, float deep, float yaw, float lean, float forward) => b.At(x, y, z, yaw, () =>
                {
                    V3 Low(int k) => new V3((k == 0 || k == 3 ? -0.5f : 0.5f) * wide * (k < 2 ? 1f : 0.7f), k == 1 ? 2.4f : 0f, k < 2 ? -deep * 0.5f : deep * 0.5f);
                    V3 High(int k) => new V3((k == 0 || k == 3 ? -0.5f : 0.5f) * wide * (k < 2 ? 0.46f : 0.3f) + lean, high * (k == 0 ? 1f : k == 1 ? 0.72f : 0.86f), (k < 2 ? -deep * 0.5f : deep * 0.4f) - forward);
                    b.Solid(lean * 0.4f, 0f, -forward * 0.3f, wide * 0.6f, high * 0.8f, deep * 0.8f);
                    for (int k = 0; k < 4; k++)
                    {
                        int n = (k + 1) % 4;
                        // Glass in slanted bands across the metal
                        float[] along = { 0f, 0.1f, 0.5f, 0.54f, 0.9f, 1f }, up = { 0f, 0.14f, 0.42f, 0.56f, 0.8f, 1f };
                        V3 On(int i, int row)
                        {
                            float a = along[i], h = up[row] + (row == 0 || row == 5 ? 0f : (a - 0.5f) * 0.16f);
                            return V3.Lerp(V3.Lerp(Low(k), Low(n), a), V3.Lerp(High(k), High(n), a), h);
                        }
                        for (int i = 0; i < 5; i++)
                            for (int row = 0; row < 5; row++)
                                b.Panel(On(i, row), On(i, row + 1), On(i + 1, row + 1), On(i + 1, row), row % 2 == 1 && i % 2 == 1 && k != 2 ? window : metal);
                        b.Beam(Low(k), High(k), 0.35f, 0.35f, edge, false);
                        b.Beam(High(k), High(n), 0.35f, 0.35f, edge, false);
                    }
                    b.Panel(High(0), High(3), High(2), High(1), metal);
                });
                Shard(-15f, 2.6f, -6f, 13f, 17f, 13f, 12f, -5f, 3f);
                Shard(-4f, 2.6f, -8f, 13f, 25f, 12f, -8f, 3f, 5f);
                Shard(8f, 2.6f, -6f, 12f, 19f, 13f, 10f, 6f, 4f);
                Shard(18f, 2.6f, -4f, 11f, 14f, 13f, -14f, 5f, 3f);
                Shard(3f, 13f, 6f, 20f, 16f, 15f, 24f, -6f, 1f);
                foreach (float side in new[] { -16f, -5f, 7f, 17f })
                    b.Box(side, -1f, -6f, 1.2f, 4f, 1.2f, metal);
            });
        }

        private static void Airport(CityBuilder b, int white, int red)
        {
            int line = b.Paint(0xF0EBDD);
            b.Landmark(-206f, -283f, 180f, 28f, 14f, () => { b.Hall(0f, -1f, 0f, 26f, 8f, 12f, b.Glass(0x6F93A4), white); b.Box(8f, 7f, 0f, 5f, 9f, 5f, white); b.Cylinder(8f, 16f, 0f, 3.4f, 3f, b.Glass(0x3A4A56), 8); b.Cylinder(8f, 19f, 0f, 3.8f, 0.5f, red, 8); });
            Airliner(b, -290f, -306f, 90f, 0x2F4A8A, 0.7f);
            for (int i = 0; i < 9; i++)
                b.OnGround(-318f + i * 20f, -306f, 90f, () => b.Box(0f, -0.2f, 0f, 0.7f, 0.24f, 9f, line, -1, 0f, false));
        }

        private static void Streetcar(CityBuilder b, float x, float z, float yaw, int red)
        {
            int glass = b.Paint(0x35424A), white = b.Paint(0xF0EEE8), dark = b.Paint(0x2E3032);
            b.OnGround(x, z, yaw, () =>
            {
                for (int i = -1; i <= 1; i++)
                {
                    b.Box(0f, 0.35f, i * 6.6f, 2.5f, 1.2f, 6.3f, red);
                    b.Box(0f, 1.5f, i * 6.6f, 2.42f, 1.1f, 6.3f, glass);
                    b.Box(0f, 2.6f, i * 6.6f, 2.5f, 0.7f, 6.3f, white);
                    b.Box(0f, 0f, i * 6.6f, 2f, 0.5f, 3f, dark, -1, 0f, false);
                    if (i < 1)
                        b.Box(0f, 0.5f, i * 6.6f + 3.3f, 2.2f, 2.6f, 0.5f, dark, -1, 0f, false);
                }
                b.Beam(new V3(0f, 3.3f, 0f), new V3(0f, 4.6f, 1.4f), 0.1f, 0.1f, dark, false);
            });
            b.Reserve(x, z, 3f, 21f, yaw);
        }
    }
}

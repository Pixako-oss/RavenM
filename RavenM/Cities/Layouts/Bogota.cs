using System;
using static RavenM.Cities.Layouts.Shared;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Bogota below its green mountains: the white church of Monserrate at the top of the cable railway, the colored lanes of La
    /// Candelaria, the large Plaza de Bolivar, red brick towers around the bull ring, and red buses in the middle of the avenues.
    /// </summary>
    public static class Bogota
    {
        private const float PLAZA_X = 24f, PLAZA_Z = -150f, TOP_X = 268f, TOP_Z = 40f, RING_X = 78f, RING_Z = 118f, PARK_X = -222f, PARK_Z = 164f, FIELD_X = -240f, FIELD_Z = -14f;

        private static float Lake(float x, float z) => Math.Min(Away(x * 0.7f, z, (PARK_X - 8f) * 0.7f, PARK_Z + 8f) / 20f, Away(x, z * 0.8f, PARK_X + 22f, (PARK_Z + 26f) * 0.8f) / 15f);

        public static CityMap Build()
        {
            var b = new CityBuilder("bogota", "Bogota", 1538);
            b.Grows(CityTree.Round, CityTree.Oak, CityTree.Round, CityTree.Eucalyptus);
            b.Grows(CityTree.Pine, CityTree.Eucalyptus, CityTree.Pine);
            b.Grows(CityTree.Bush, CityTree.Fern, CityTree.Bush);
            b.Meadow = new CityMeadow { Height = 0.4f, Plants = new[] { CityTree.Fern, CityTree.Bush }, Planted = 0.3f, Flowers = new[] { 0xF2D24B, 0xC45A9A, 0xF2EFE2 }, Blooming = 0.12f };
            int stone = b.Stone(0xC9BC9E), paving = b.Paving(0xB9AFA0), asphalt = b.Asphalt, grass = b.Grass(0x619A44, 0x4E8238), forest = b.Grass(0x45803A, 0x386C32), square = b.Paving(0xC4B290), cobbles = b.Cobbles(0x8F8578), bed = b.Dirt(0x6C6853, 0x59563F), rock = b.Dirt(0x8A7F70, 0x6E665A), white = b.Paint(0xF6F3EA), brick = b.Brick(0xB0583C, 0xC99A80), tiles = b.RoofTiles(0xA8583C);
            float Mountain(float x, float z)
            {
                float edge = 176f + 12f * CityMath.Sin(z * 2.1f);
                float side = CityMath.Smooth(edge, edge + 128f, x), high = 64f + 16f * CityMath.Fractal(x / 70f, z / 70f, 9, 2);
                return side * high + CityMath.Smooth(edge, edge + 40f, x) * 6f * CityMath.Fractal(x / 24f, z / 24f, 15, 2);
            }
            b.Landscape((x, z) =>
            {
                float land = 6f + CityMath.Fractal(x / 90f, z / 90f, 5, 2) * 0.7f + 9f * CityMath.Smooth(40f, 180f, x);
                land += Mountain(x, z);
                // The top with the church is flat.
                land = CityMath.Lerp(74f, land, CityMath.Smooth(24f, 62f, Away(x, z * 0.8f, TOP_X, TOP_Z * 0.8f)));
                return CityMath.Lerp(-1.4f, land, CityMath.Smooth(0.9f, 1.3f, Lake(x, z)));
            }, paving);
            bool InForest(float x, float z) => Mountain(x, z) > 2.5f;
            bool InPark(float x, float z) => In(x, z, PARK_X, PARK_Z, 58f, 48f);
            bool InIndependence(float x, float z) => In(x, z, 84f, 76f, 46f, 15f);
            b.Cover(grass, (x, z, h) => InPark(x, z) || InIndependence(x, z) || In(x, z, 86f, 20f, 18f, 18f));
            b.Cover(forest, (x, z, h) => InForest(x, z) && Away(x, z, TOP_X, TOP_Z) > 25f);
            b.Cover(rock, (x, z, h) => h > 40f && CityMath.Fractal(x / 15f, z / 15f, 9, 3) > 0.6f && Away(x, z, TOP_X, TOP_Z) > 30f);
            b.Cover(square, (x, z, h) => In(x, z, PLAZA_X, PLAZA_Z, 34f, 34f));
            b.Cover(bed, (x, z, h) => h < 1f);
            b.Wild = (x, z) => InForest(x, z) && Away(x, z, TOP_X, TOP_Z) > 30f;
            b.NoHouses = (x, z) => Mountain(x, z) > 7f || InPark(x, z) || InIndependence(x, z) || In(x, z, PLAZA_X, PLAZA_Z, 76f, 74f) && !(z > PLAZA_Z + 76f) || Away(x, z, RING_X, RING_Z) < 34f || In(x, z, 138f, 122f, 22f, 44f) || In(x, z, 20f, 76f, 16f, 16f) || In(x, z, -14f, 132f, 18f, 18f) || In(x, z, -14f, 82f, 17f, 17f) || In(x, z, 86f, 20f, 22f, 20f) || In(x, z, 156f, -46f, 20f, 18f) || In(x, z, FIELD_X, FIELD_Z, 54f, 42f) || In(x, z, 152f, 10f, 20f, 20f) || In(x, z, -62f, -230f, 20f, 20f) || In(x, z, 110f, -222f, 20f, 15f);

            string[] signs = { "CAFE", "AREPAS", "HOTEL", "AJIACO", "CHOCOLATE", "LIBROS", "ORO", "ESMERALDAS", "TAMALES", "DROGUERIA", "FLORES", "SALSA" };
            int[] shops = { b.Shops(0x3A4450, 0xE9B93A), b.Shops(0x5A4438, 0xC9302E), b.Shops(0x2F5A4A, 0xF0EBDF), b.Shops(0x35506A, 0x3E7FC4) };
            int[] old = { tiles, b.RoofTiles(0x96503A), b.RoofTiles(0xB5684A) };
            int[] flat = { b.Concrete(0xB0A89A), b.Concrete(0x9C968C) };
            var lanes = new CityStyle
            {
                Walls = new[] { b.Plaster(0x4F8FC0), b.Plaster(0xE9B04A), b.Plaster(0xC94A44), b.Plaster(0xF4EEDF), b.Plaster(0x5FA880), b.Plaster(0xE8824A), b.Plaster(0xB06AA0) }, Shops = shops, Signs = signs, Roof = CityRoof.Gable, Roofs = old, Trim = b.Paint(0xF0E8D4), Accents = new[] { b.Paint(0x3F7A5A), b.Paint(0x8A3A30), b.Paint(0x2F4F7A) }, Inside = b.Plaster(0xF0E6D0),
                Window = CityWindow.Shutters, MinFloors = 1, MaxFloors = 2, MinWidth = 10f, MaxWidth = 15f, MinDepth = 9f, MaxDepth = 12f, Sidewalk = 2.4f, Behind = 0.8f, Alleys = 0.05f, Tables = 0.3f,
            };
            var center = new CityStyle
            {
                Walls = new[] { brick, b.Brick(0xC06A48, 0xD9B49A), b.Windows(0xDCD3C0), b.Windows(0xC4B49A), b.Glass(0x7F9CA8) }, Shops = shops, Signs = signs, Roofs = flat, Trim = b.Paint(0xE3DCCB), Accents = new[] { b.Paint(0x4A4640) }, Inside = b.Plaster(0xEDE5D4),
                Window = CityWindow.Lines, MinFloors = 5, MaxFloors = 12, MinWidth = 15f, MaxWidth = 21f, Sidewalk = 5.5f, Behind = 0.6f, Alleys = 0.14f, Banners = 0.3f, Tables = 0.2f,
            };
            var bricks = new CityStyle
            {
                Walls = new[] { brick, b.Brick(0xC06A48, 0xD9B49A), b.Brick(0x9C4E38, 0xBF9078), b.Brick(0xC98A64, 0xE0C0A4) }, Shops = shops, Signs = signs, Roof = CityRoof.Gable, Roofs = old, Trim = b.Paint(0xF0E8D4), Accents = new[] { white, b.Paint(0x3F5A4A) }, Inside = b.Plaster(0xEDE5D4),
                Window = CityWindow.Sills, MinFloors = 2, MaxFloors = 5, MinWidth = 12f, MaxWidth = 18f, Sidewalk = 5f, Behind = 0.6f, Alleys = 0.2f, Tables = 0.3f, Others = new[] { center }, Mix = 0.2f,
            };
            b.Horizon(b.Grass(0x6A9450, 0x587E42), bricks, 0.03f);
            b.NoDistantHouses = (x, z) => x > 190f;
            Peaks(b, 20f, 160f, 620f, 190f, b.Dirt(0x4F7A44, 0x406838));

            CityRoad Way(float width, CityStyle style, params float[] spots) => b.Road(width, style, asphalt, paving, spots);
            CityRoad Lane(float width, CityStyle style, params float[] spots) => b.Road(width, style, cobbles, paving, spots);
            var caracas = Way(24f, center, -62f, 384f, -62f, 200f, -60f, 60f, -62f, -60f, -62f, -384f);
            var seventh = Way(16f, center, 46f, 384f, 42f, 200f, 46f, 104f, 46f, 48f, 48f, -40f, 86f, -104f);
            Way(15f, lanes, 86f, -104f, 86f, -188f, 86f, -384f);
            var east = Way(15f, center, 128f, 384f, 122f, 200f, 116f, 170f, 114f, 104f, 138f, 48f, 138f, -40f, 146f, -104f);
            Way(14f, lanes, 146f, -104f, 148f, -188f, 150f, -300f, 150f, -384f);
            Way(14f, center, -10f, 384f, -10f, 200f, 4f, 104f, 4f, 48f, -4f, -40f, -32f, -104f, -32f, -188f, -32f, -384f);
            Way(14f, bricks, -150f, 384f, -150f, 200f, -148f, 48f, -150f, -60f, -150f, -384f);
            Way(13f, bricks, -296f, 384f, -296f, 220f, -298f, 48f, -300f, -76f, -300f, -384f);
            Way(13f, bricks, -224f, -76f, -224f, -384f);
            // From the plain to the mountains
            var twentysixth = Way(18f, center, -384f, 48f, -298f, 48f, -148f, 48f, -60f, 48f, 46f, 48f, 138f, 48f);
            Way(14f, center, -148f, 104f, -60f, 104f, 4f, 104f, 46f, 104f);
            Way(14f, center, -384f, 220f, -296f, 220f, -150f, 220f, -62f, 200f, 42f, 200f, 122f, 200f);
            Way(13f, bricks, -296f, 292f, -150f, 290f, -62f, 290f, -10f, 290f, 44f, 290f, 125f, 290f);
            Way(13f, center, -60f, 152f, 0f, 152f, 44f, 152f);
            Way(14f, center, -62f, -40f, -4f, -40f, 48f, -40f, 138f, -40f);
            Way(13f, bricks, -384f, -76f, -300f, -76f, -224f, -76f, -150f, -76f, -62f, -80f);
            Way(13f, lanes, -62f, -104f, -24f, -104f, 86f, -104f, 146f, -104f);
            Way(13f, lanes, -62f, -194f, -24f, -194f, 86f, -194f, 148f, -194f);
            Way(13f, bricks, -300f, -150f, -224f, -150f, -150f, -150f, -62f, -150f);
            Way(13f, bricks, -300f, -224f, -150f, -224f, -62f, -226f);
            Way(13f, bricks, -300f, -300f, -150f, -300f, -62f, -300f, -24f, -300f, 86f, -300f, 150f, -300f);
            Lane(8f, lanes, 114f, -104f, 116f, -194f, 116f, -300f);
            Lane(8f, lanes, 86f, -148f, 147f, -148f);
            Lane(8f, lanes, -24f, -248f, 30f, -248f, 86f, -248f, 149f, -248f);
            Lane(8f, lanes, 30f, -194f, 30f, -300f);
            Lane(8f, lanes, 146f, -150f, 176f, -150f);
            Lane(8f, lanes, 148f, -220f, 178f, -222f);
            Lane(8f, lanes, 110f, -72f, 110f, -104f);
            Lane(7f, lanes, 74f, -72f, 142f, -72f);
            // Up the mountain in long bends
            Way(11f, null, 138f, 48f, 172f, 46f, 186f, 70f, 198f, 130f, 212f, 170f, 224f, 160f, 226f, 116f, 228f, 84f, 242f, 80f, 262f, 68f);

            b.RoundPlaza(TOP_X, TOP_Z, 22f, b.Paving(0xC9BFAC));

            int chapinero = b.Point("Chapinero", -10f, 286f, 0, 12f, 18f, 90f);
            int park = b.Point("Parque Simon Bolivar", PARK_X + 6f, PARK_Z - 26f, -1, 9f);
            int field = b.Point("El Campin", FIELD_X, FIELD_Z, -1, 9f);
            int towers = b.Point("Parque Towers", 120f, 158f, -1, 8f);
            int international = b.Point("Centro Internacional", 0f, 120f, -1, 9f);
            int independence = b.Point("Independence Park", 96f, 76f, -1, 8f);
            int gold = b.Point("Gold Museum", 68f, 14f, -1, 8f);
            int monserrate = b.Point("Monserrate", TOP_X - 4f, TOP_Z + 12f, -1, 9f);
            int journalists = b.Point("Plaza de los Periodistas", 128f, -46f, -1, 8f);
            int candelaria = b.Point("La Candelaria", 116f, -148f, -1, 8f);
            int plaza = b.Point("Plaza de Bolivar", PLAZA_X, PLAZA_Z + 16f, -1, 11f);
            int martyrs = b.Point("Plaza de los Martires", -84f, -172f, -1, 9f);
            int kennedy = b.Point("Kennedy", -224f, -190f, -1, 9f);
            int south = b.Point("Las Cruces", 30f, -290f, 1, 12f, 18f, 90f);
            b.Link(chapinero, park, chapinero, international, chapinero, towers, park, field, international, independence, towers, independence, international, gold, independence, gold, independence, monserrate, gold, monserrate, gold, journalists, journalists, candelaria, journalists, plaza, candelaria, plaza, plaza, martyrs, field, martyrs, field, kennedy, martyrs, kennedy, kennedy, south, plaza, south, candelaria, south, park, international);

            Bolivar(b, stone, white, tiles);
            Monserrate(b, white, tiles);
            Cable(b);
            BullRing(b, brick);
            ParkTowers(b);
            // The tall towers
            b.Skyscraper(-14f, 132f, 28f, 24f, 152f, b.Windows(0xD9D3C4, 0x35424C), white, 1);
            b.Skyscraper(20f, 76f, 22f, 22f, 128f, b.Glass(0x6F98AA), white, 2);
            b.Skyscraper(-16f, 82f, 24f, 22f, 92f, brick, b.Paint(0xE3DCCB), 1);
            Gold(b, white);
            Planetarium(b, white);
            Avianca(b);
            b.Landmark(110f, -222f, 180f, 34f, 22f, () =>
            {
                // The theatre with its front of stone
                int wall = b.Haussmann(0xEFE3C4), trim = b.Stone(0xE0D3B4);
                b.Hall(0f, -1f, 2f, 30f, 14f, 16f, wall, tiles);
                b.Columns(0f, 0f, -8f, 16f, 6, 0.6f, 10f, trim);
                b.Box(0f, 10f, -8f, 19f, 1.2f, 3f, trim);
                b.Gable(0f, 11.2f, -7.6f, 3.4f, 19f, 3.2f, trim, trim, 90f);
            });
            b.Statue(-96f, -184f, 180f, 12f, stone, b.Paint(0x5A6A5C));
            Bowl(b, FIELD_X, FIELD_Z, 0f, 96f, 74f, 15f, b.Paint(0x3E7FC4), b.Paint(0xC9302E), b.Concrete(0xC9C2B4), white, b.Grass(0x5FA048, 0x4F8C3C), 12f);
            Goals(b, FIELD_X, FIELD_Z, 0f, 48f);
            b.Market(150f, 10f, 90f, 2, 3, 0xF2C93A, 0x3E6FC4, 0xC9302E);
            b.Market(-88f, -262f, 90f, 2, 3, 0xF2C93A, 0x3E6FC4, 0xC9302E, 0xF0EBDF);
            b.Church(-112f, -184f, 270f, 14f, 22f, b.Brick(0xC9A074, 0xE3D0B0), white, tiles, b.Paint(0xD9A93A));

            Army(b, chapinero, south, new[] { field, martyrs }, new[] { plaza, international, park }, new[] { kennedy, independence }, new[] { towers, gold, journalists, candelaria });
            b.VehicleAt(CityVehicleType.Quad, TOP_X + 2f, TOP_Z + 18f, 200f);
            b.VehicleAt(CityVehicleType.TransportHelicopter, -36f, 262f, 180f);
            b.VehicleAt(CityVehicleType.TransportHelicopter, 2f, -274f, 0f);
            b.Turret(CityTurretType.AntiAir, TOP_X - 14f, TOP_Z + 2f, 270f);
            b.Turret(CityTurretType.MachineGun, TOP_X - 15f, TOP_Z + 12f, 280f);
            b.Turret(CityTurretType.AntiTank, TOP_X - 12f, TOP_Z - 10f, 250f);
            b.Turret(CityTurretType.AntiTank, PLAZA_X - 20f, PLAZA_Z + 24f, 0f);
            b.Turret(CityTurretType.MachineGun, PLAZA_X + 20f, PLAZA_Z + 24f, 0f);
            b.Turret(CityTurretType.AntiTank, -80f, 70f, 90f);
            b.Turret(CityTurretType.MachineGun, 96f, 62f, 180f);
            b.Turret(CityTurretType.AntiAir, PARK_X + 34f, PARK_Z - 30f, 90f);

            b.Avenue(seventh, CityTree.Round, 18f, 3f, 0.9f);
            b.Avenue(twentysixth, CityTree.Round, 17f, 3f, 1f);
            b.Avenue(east, CityTree.Eucalyptus, 22f, 3f, 0.8f);
            // The red buses have their own stations in the middle of the avenue.
            foreach (float z in new[] { 250f, 10f, -128f, -270f })
                Station(b, -62f + (z > 48f && z < 200f ? 1f : 0f), z, white);
            LongBus(b, -69f, 30f, 180f, 0xC9202E);
            LongBus(b, -55f, 150f, 0f, 0xC9202E);
            LongBus(b, -69f, -104f, 180f, 0xC9202E);
            LongBus(b, -55f, -236f, 0f, 0xC9202E);
            b.Life(grass, CityTree.Round, 0.28f, new[] { 0xF2D21E, 0xF0EDE4, 0xB9BEC2, 0xF2D21E, 0xC9302E, 0x3E6FC4 }, b.Planter, b.FoodCart, b.Kiosk, b.Planter);
            b.Scatter(950, 286f, 0f, 390f, 6.5f, (x, z) => b.Tree(b.Random.Pick(CityTree.Pine, CityTree.Eucalyptus, CityTree.Oak, CityTree.Round, CityTree.Bush), x, z, b.Random.Range(0.8f, 1.25f)), (x, z) => InForest(x, z) && Away(x, z, TOP_X, TOP_Z) > 27f);
            b.Scatter(90, PARK_X, PARK_Z, 76f, 7f, (x, z) => b.Tree(b.Random.Pick(CityTree.Round, CityTree.Willow, CityTree.Eucalyptus, CityTree.Oak), x, z, 1f), (x, z) => InPark(x, z) && Lake(x, z) > 1.35f && Away(x, z, PARK_X + 6f, PARK_Z - 26f) > 14f);
            b.Scatter(20, 84f, 76f, 60f, 7f, (x, z) => b.Tree(CityTree.Round, x, z, 1f), (x, z) => InIndependence(x, z) && Away(x, z, 96f, 76f) > 12f);

            b.Map.Radius = 326f;
            b.Map.Sky = new CitySky { Sun = 0xFFF2DC, SunPitch = 50f, SunYaw = 60f, Sky = 0x78A6D0, Fog = 0xD3DADC, FogDensity = 0.0012f };
            b.Map.Eye = new V3(-4f, 44f, -214f);
            b.Map.Target = new V3(90f, 26f, -110f);
            return b.Finish();
        }

        /// <summary>
        /// The square with the cathedral in the east, the capitol in the south, the courts in the north and the town hall in the west
        /// </summary>
        private static void Bolivar(CityBuilder b, int stone, int white, int tiles)
        {
            int pale = b.Haussmann(0xE3D3AC), plain = b.Stone(0xE0D0A8), flat = b.Concrete(0xC4B59A), sand = b.Windows(0xDCC796, 0x4A4640), dark = b.Paint(0x35302C);
            Cathedral(b, PLAZA_X + 33f + 24f - 16f, PLAZA_Z + 14f, 90f, 24f, 24f, 13f, sand, plain, tiles, 2, 23f, 9f, b.Paint(0x8A8478), true);
            // The capitol: two wings and an open row of columns between them
            b.Landmark(PLAZA_X - 2f, PLAZA_Z - 29f, 180f, 78f, 20f, () =>
            {
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Hall(side * 27f, -1f, 1f, 24f, 14f, 15f, pale, flat);
                    for (int i = 0; i < 4; i++)
                        b.Box(side * 27f - 9f + i * 6f, -0.5f, -7f, 1f, 13f, 0.9f, plain);
                    b.Box(side * 27f, 12.6f, 1f, 25f, 1f, 16f, plain);
                }
                foreach (float z in new[] { -6.5f, -2f, 2.5f })
                    b.Columns(0f, 0f, z, 24f, 6, 0.75f, 11f, plain);
                b.Box(0f, 11f, -2f, 32f, 2f, 11f, plain, flat);
                b.Box(0f, 13f, -2f, 20f, 2f, 8f, plain, flat);
                for (int i = 0; i < 4; i++)
                    b.Box(0f, -0.5f, -8.6f - i * 0.5f, 30f, 1.3f - i * 0.3f, 0.6f, plain);
            });
            b.Landmark(PLAZA_X - 2f, PLAZA_Z + 62f - 28f, 0f, 70f, 18f, () =>
            {
                // The courts: bare stone with deep windows
                int wall = b.Windows(0xDCC9A0, 0x35302C);
                b.Hall(0f, -1f, 1f, 66f, 15f, 14f, wall, flat);
                for (int i = 0; i <= 12; i++)
                    b.Box(-33f + i * 5.5f, -0.5f, -6.6f, 1.2f, 14.6f, 1.4f, plain);
                b.Box(0f, 13.6f, -0.4f, 68f, 1.6f, 17f, plain, flat);
            });
            Arcades(b, PLAZA_X - 40f, PLAZA_Z, 270f, 42f, 15f, 15f, pale, plain, stone, b.Corrugated(0x6A7478));
            b.Statue(PLAZA_X - 4f, PLAZA_Z, 0f, 6.5f, stone, dark);
            int pigeon = b.Paint(0x8A9096);
            b.Scatter(50, PLAZA_X - 2f, PLAZA_Z - 6f, 24f, 1f, (x, z) => b.OnGround(x, z, b.Random.Range(0f, 360f), () =>
            {
                b.Box(0f, 0.04f, 0f, 0.2f, 0.2f, 0.36f, pigeon, -1, 0f, false);
                b.Box(0f, 0.22f, -0.2f, 0.12f, 0.16f, 0.14f, pigeon, -1, 0f, false);
            }));
            Flag(b, PLAZA_X - 20f, PLAZA_Z - 14f, 90f, 15f, false, 0xF2C91E, 0xF2C91E, 0x2F4FA0, 0xC9202E);
        }

        /// <summary>
        /// The white church on the mountain
        /// </summary>
        private static void Monserrate(CityBuilder b, int white, int tiles)
        {
            int wall = b.Windows(0xF6F2E6, 0x4A545C), stone = b.Stone(0xC9BC9E), door = b.Paint(0x5A3E2C), pane = b.Paint(0x35302C), gold = b.Paint(0xD9A93A);
            b.Landmark(TOP_X + 8f, TOP_Z - 4f, 90f, 24f, 34f, () =>
            {
                b.Hall(0f, -1f, 3f, 14f, 11f, 26f, wall, tiles);
                b.Gable(0f, 10f, 3f, 27f, 15.4f, 5f, tiles, white, 90f);
                b.Hall(0f, -1f, 9f, 23f, 9f, 9f, wall, tiles);
                b.Gable(0f, 8f, 9f, 24f, 10f, 3.6f, tiles, white);
                b.Box(0f, -1f, -11f, 15f, 15f, 2.4f, white);
                b.Gable(0f, 14f, -11f, 2.4f, 15f, 4f, white, white, 90f);
                b.Arch(0f, 4f, -12.4f, 2.2f, 2.4f, 0.7f, 0.6f, stone, 0f, 10, false);
                b.Slab(0f, 0f, -12.2f, 4f, 4f, 0.1f, door);
                b.Disc(0f, 4f, -12.26f, 2f, door, 16);
                b.Disc(0f, 10f, -12.3f, 1.6f, pane, 16);
                b.Arch(0f, 10f, -12.4f, 1.7f, 1.7f, 0.4f, 0.4f, stone, 0f, 10, false);
                // One tower at the side with bells
                b.Box(-9.6f, -1f, -9f, 5.6f, 20f, 5.6f, white);
                for (int side = 0; side < 4; side++)
                    b.At(-9.6f, 0f, -9f, side * 90f, () =>
                    {
                        foreach (float along in new[] { -1.2f, 1.2f })
                            b.Slab(along, 13f, -2.8f, 1.2f, 4f, 0.1f, pane);
                        b.Slab(0f, 11.6f, -2.8f, 6.2f, 0.5f, 0.3f, stone, false);
                        b.Slab(0f, 18.4f, -2.8f, 6.4f, 0.6f, 0.4f, stone, false);
                    });
                b.Taper(-9.6f, 19f, -9f, 6.4f, 6.4f, 4f, 0.4f, 0.4f, tiles);
                b.Cross(0f, 18f, -11f, 3f, gold);
            });
            // A garden wall along the edge, with a view over the city
            for (int i = 0; i < 9; i++)
            {
                float angle = 200f + i * 16f;
                if (i == 7)
                    continue;
                b.OnGround(TOP_X + CityMath.Sin(angle) * 21f, TOP_Z + CityMath.Cos(angle) * 21f, angle, () => b.Box(0f, -0.6f, 0f, 5.6f, 1.6f, 0.5f, white));
            }
        }

        // The cable railway from the city to the top
        private static void Cable(CityBuilder b)
        {
            int cable = b.Paint(0x3A3E42), red = b.Paint(0xC9302E), glass = b.Paint(0x35424C), steel = b.Paint(0x9AA4A8), white = b.Paint(0xF1EEE4);
            float lowX = 158f, lowZ = -46f, highX = TOP_X - 4f, highZ = TOP_Z - 20f;
            float low = b.Height(lowX, lowZ) + 9f, high = b.Height(highX, highZ) + 8f;
            b.Landmark(lowX, lowZ, 270f, 16f, 18f, () =>
            {
                b.Hall(0f, -1f, 0f, 14f, 9f, 15f, b.Glass(0x8FB4BC, 0xE9E6DC), red);
                b.Taper(0f, 8f, 0f, 15f, 16f, 2.4f, 15f, 5f, red);
                b.Sign("MONSERRATE", 0f, 5.6f, -7.9f, 0f, 1.1f, white);
            });
            b.OnGround(highX, highZ, CityBuilder.Direction(highX, highZ, lowX, lowZ), () =>
            {
                b.Box(0f, -6f, 0f, 9f, 6.4f, 9f, b.Concrete(0xB9B2A4));
                foreach (float x in new[] { -4f, 4f })
                    foreach (float z in new[] { -4f, 4f })
                        b.Box(x, 0f, z, 0.6f, 8f, 0.6f, white);
                b.Box(0f, 7.6f, 0f, 10f, 0.8f, 10f, red);
            });
            b.Reserve(highX, highZ, 11f, 11f);
            V3 a = new V3(lowX, low, lowZ), c = new V3(highX, high, highZ);
            V3 side = new V3((c.Z - a.Z) / 124f, 0f, -(c.X - a.X) / 124f);
            V3 On(float t, float way) => V3.Lerp(a, c, t) + side * (way * 2.6f) + new V3(0f, -CityMath.Sin(t * 180f) * 5f, 0f);
            foreach (float way in new[] { -1f, 1f })
            {
                for (int i = 0; i < 14; i++)
                    b.Beam(On(i / 14f, way), On((i + 1) / 14f, way), 0.14f, 0.14f, cable, false, true);
                V3 car = On(way < 0f ? 0.3f : 0.7f, way);
                b.At(car.X, car.Y, car.Z, CityBuilder.Direction(a.X, a.Z, c.X, c.Z), () =>
                {
                    b.Box(0f, -1.6f, 0f, 0.2f, 1.6f, 0.2f, steel, -1, 0f, false);
                    b.Box(0f, -4.6f, 0f, 2.8f, 3f, 4.4f, red);
                    b.Box(0f, -3.3f, 0f, 2.86f, 1.2f, 4.46f, glass, -1, 0f, false);
                });
            }
        }

        // The red ring in the style of the Moors
        private static void BullRing(CityBuilder b, int brick)
        {
            Bowl(b, RING_X, RING_Z, 0f, 58f, 58f, 12f, b.Paint(0xD9C49A), b.Paint(0xB0583C), brick, b.RoofTiles(0xA8583C), b.Sand(0xE0C088, 0xD0AE76), 4f, true);
        }

        /// <summary>
        /// Three towers of red brick that step down in curves around the bull ring
        /// </summary>
        private static void ParkTowers(CityBuilder b)
        {
            int brick = b.Windows(0xB5603F, 0x3E4A50), plain = b.Brick(0xA8553A, 0xC99A80);
            void Tower(float x, float z, float yaw, float high)
            {
                b.Landmark(x, z, yaw, 30f, 18f, () =>
                {
                    for (int i = 0; i < 5; i++)
                    {
                        float height = high - i * (high * 0.16f);
                        b.Hall(-11f + i * 5.6f, -1f, i * i * 0.34f - 2f, 5.7f, height + 1f, 13f - i * 0.5f, brick, plain);
                        b.Box(-11f + i * 5.6f, height, i * i * 0.34f - 2f, 5.9f, 1f, 13.4f - i * 0.5f, plain);
                        b.Box(-13.7f + i * 5.6f, -1f, i * i * 0.34f - 8.5f, 0.7f, height + 1.4f, 1.2f, plain);
                    }
                });
            }
            Tower(140f, 142f, 90f, 62f);
            Tower(141f, 106f, 90f, 50f);
        }

        private static void Gold(CityBuilder b, int white)
        {
            int stone = b.Stone(0xE9E2D0), dark = b.Paint(0x35302C), gold = b.Paint(0xE0AE2E);
            b.Landmark(90f, 14f, 90f, 32f, 24f, () =>
            {
                // A white block that floats above a floor of glass
                b.Hall(0f, -1f, 1f, 25f, 6f, 17f, b.Glass(0x54656E), stone);
                b.Box(0f, 5f, 1f, 30f, 11f, 22f, stone);
                foreach (float x in new[] { -13f, 13f })
                    foreach (float z in new[] { -8.5f, 10.5f })
                        b.Box(x, -1f, z, 1.4f, 6f, 1.4f, stone);
                b.Sign("MUSEO DEL ORO", 0f, 12.8f, -10.2f, 0f, 1.6f, dark);
                // The golden raft
                b.Disc(0f, 9f, -10.1f, 2.6f, gold, 24);
                b.Arch(0f, 9f, -10.4f, 2f, 2f, 0.3f, 0.3f, dark, 0f, 12, false);
                for (int i = -2; i <= 2; i++)
                    b.Box(i * 0.8f, 8f, -10.4f, 0.3f, i == 0 ? 2f : 1.2f, 0.2f, dark, -1, 0f, false);
            });
        }

        private static void Planetarium(CityBuilder b, int white)
        {
            b.Landmark(58f, 76f, 0f, 22f, 22f, () =>
            {
                b.Hall(0f, -1f, 0f, 20f, 6f, 20f, b.Glass(0x7F9CA8), b.Concrete(0xC9C2B4));
                b.Cylinder(0f, 5f, 0f, 9f, 1.4f, white, 24);
                b.Dome(0f, 6.4f, 0f, 8.6f, 8f, b.Paint(0xE3E6E6), 24);
            });
        }

        // The dark tower that was once the tallest of the continent
        private static void Avianca(CityBuilder b) => b.Skyscraper(108f, 24f, 20f, 24f, 118f, b.Glass(0x3A4650, 0x1E2428), b.Paint(0x2A2E32), 1);

        private static void Station(CityBuilder b, float x, float z, int white)
        {
            int glass = b.Paint(0x8FB4C4), red = b.Paint(0xC9202E), steel = b.Paint(0xB9C0C4);
            b.AlongGround(x, z, 0f, () =>
            {
                b.Box(0f, -0.3f, 0f, 3.4f, 1.1f, 22f, b.Concrete(0xB9B6AC));
                b.Box(0f, 3.9f, 0f, 4.6f, 0.3f, 24f, steel);
                b.Box(0f, 4.2f, 0f, 3.6f, 0.3f, 23f, red, -1, 0f, false);
                for (int i = 0; i < 7; i++)
                    foreach (float side in new[] { -1.6f, 1.6f })
                    {
                        b.Box(side, 0.8f, -10.5f + i * 3.5f, 0.2f, 3.2f, 0.2f, steel, -1, 0f, false);
                        if (i % 2 == 0 && i < 6)
                            b.Box(side, 0.8f, -8.75f + i * 3.5f, 0.1f, 2.2f, 3.2f, glass);
                    }
            });
            b.MarkProp(x, z, 5f, 25f, 0f);
        }
    }
}

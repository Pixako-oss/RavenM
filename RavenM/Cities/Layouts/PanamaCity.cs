using System;
using static RavenM.Cities.Layouts.Shared;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Panama City between the ocean and the canal: the old town on its point, the coast road, the glass towers with the green
    /// screw, the locks with a ship in them, and the long arch of the Bridge of the Americas.
    /// </summary>
    public static class PanamaCity
    {
        private const float CANAL_X = -262f, CANAL_HALF = 30f, OLD_X = -84f, OLD_Z = -176f, ANCON_X = -138f, ANCON_Z = 128f, SCREW_X = 196f, SCREW_Z = 84f, BIO_X = -176f, BIO_Z = -262f, RUIN_X = 300f, RUIN_Z = 226f, LOCK_Z = 168f;

        // Positive on land. The ocean is in the south, the canal in the west.
        private static float Shore(float x, float z)
        {
            float land = z + 78f + 10f * CityMath.Sin(x * 1.3f) - 46f * CityMath.Smooth(150f, 330f, x);
            // The point with the old town, and the causeway with the museum
            land = Math.Max(land, Math.Min(Math.Min(x + 142f, -26f - x), z + 246f) - 7f * (1f - CityMath.Smooth(-246f, -216f, z)) * CityMath.Smooth(20f, 60f, Math.Abs(x - OLD_X)));
            land = Math.Max(land, 34f - Away(x, z * 0.8f, BIO_X, BIO_Z * 0.8f));
            land = Math.Max(land, Math.Min(13f - Math.Abs(x + 196f), Math.Min(-60f - z, z + 262f)));
            return Math.Min(land, Math.Abs(x - CANAL_X) - CANAL_HALF);
        }

        public static CityMap Build()
        {
            var b = new CityBuilder("panama_city", "Panama City", 1519);
            b.Grows(CityTree.Round, CityTree.Round, CityTree.Banyan, CityTree.Flame);
            b.Grows(CityTree.Bush, CityTree.Fern, CityTree.Banana, CityTree.Bush);
            b.Meadow = new CityMeadow { Height = 0.45f, Plants = new[] { CityTree.Fern, CityTree.Banana, CityTree.Bush }, Planted = 0.5f, Flowers = new[] { 0xE85A78, 0xF2C84B, 0xF2EFE2 }, Blooming = 0.12f };
            int stone = b.Stone(0xB5A994), paving = b.Paving(0xC0B8A9), asphalt = b.Asphalt, grass = b.Grass(0x5F9E44, 0x4C8438), jungle = b.Grass(0x43803A, 0x346A2F), bricks = b.Cobbles(0xB0785C), bed = b.Dirt(0x6A6654, 0x565340), concrete = b.Concrete(0xBDB9AE), white = b.Paint(0xF4F2EA), deck = b.Concrete(0xB9B6AC), steel = b.Paint(0xA9B4B8), yellow = b.Paint(0xE9B62E);
            b.Landscape((x, z) =>
            {
                float shore = Shore(x, z), land = 5f + CityMath.Fractal(x / 90f, z / 90f, 5, 2) * 0.5f;
                land += Hill(x, z, ANCON_X, ANCON_Z, 13f, 74f, 42f);
                float low = CityMath.Lerp(-8f, -10f, CityMath.Smooth(0f, -60f, shore));
                return CityMath.Lerp(low, land, CityMath.Smooth(-3f, 1.5f, shore));
            }, paving);
            bool OnHill(float x, float z) => Away(x, z, ANCON_X, ANCON_Z) < 76f;
            bool InBelt(float x, float z) => x > -40f && Shore(x, z) > 2f && Shore(x, z) < 34f && z > -100f;
            bool InPark(float x, float z) => In(x, z, 46f, 196f, 52f, 34f);
            bool InRuins(float x, float z) => In(x, z, RUIN_X, RUIN_Z, 42f, 46f);
            bool InLocks(float x, float z) => Math.Abs(x - CANAL_X) < 64f && z > 76f;
            b.Cover(grass, (x, z, h) => InBelt(x, z) || InPark(x, z) || InRuins(x, z) || Away(x, z, BIO_X, BIO_Z) < 36f || InLocks(x, z) && Math.Abs(x - CANAL_X) > 42f || x < CANAL_X - 40f);
            b.Cover(jungle, (x, z, h) => OnHill(x, z) && Away(x, z, ANCON_X, ANCON_Z) > 15f || x < CANAL_X - 62f);
            b.Cover(concrete, (x, z, h) => InLocks(x, z) && Math.Abs(x - CANAL_X) < 43f && z < 300f);
            b.Cover(bed, (x, z, h) => h < 0.6f);
            b.Wild = (x, z) => OnHill(x, z) && Away(x, z, ANCON_X, ANCON_Z) > 20f || x < CANAL_X - 64f;
            b.NoHouses = (x, z) => Shore(x, z) < (x < -20f && z < -96f ? 11f : 52f) && x > -150f || Shore(x, z) < 20f || OnHill(x, z) || InPark(x, z) || InRuins(x, z) || InLocks(x, z) || x < -204f || z < -84f && x < -146f || In(x, z, OLD_X, OLD_Z, 19f, 19f) || In(x, z, OLD_X - 40f, OLD_Z + 2f, 15f, 20f) || In(x, z, SCREW_X - 6f, SCREW_Z - 14f, 26f, 34f) || In(x, z, 128f, 0f, 24f, 36f) || In(x, z, 262f, 62f, 20f, 18f) || In(x, z, -48f, -224f, 16f, 15f) || In(x, z, 0f, 24f, 26f, 15f) || In(x, z, 128f, 92f, 16f, 16f);

            string[] signs = { "CEVICHE", "CAFE", "HOTEL", "SOMBREROS", "SANCOCHO", "BANCO", "CASINO", "RON", "FARMACIA", "GEISHA", "MOLAS", "SALSA" };
            int[] shops = { b.Shops(0x3A4450, 0x3F8A6C), b.Shops(0x5A4438, 0xC9302E), b.Shops(0x2F5A4A, 0xF0EBDF), b.Shops(0x35506A, 0xE9B93A) };
            int[] flat = { b.Concrete(0xC0BAAC), b.Concrete(0xA9A498) };
            var old = new CityStyle
            {
                Walls = new[] { b.Plaster(0xF2EDE0), b.Plaster(0xE9BE6A), b.Plaster(0xD98A72), b.Plaster(0x8FC0B8), b.Plaster(0xA9C4DC), b.Plaster(0xE3D3B0), b.Brick(0xB0755A, 0xCDB49A) }, Shops = shops, Signs = signs, Roof = CityRoof.Hip, Roofs = new[] { b.RoofTiles(0xA8583C), b.Corrugated(0x8A4A3E), b.RoofTiles(0xB5684A) }, Trim = white, Accents = new[] { b.Paint(0x3F6A58), white, b.Paint(0x4A5A6A) }, Inside = b.Plaster(0xF0E6D0),
                Window = CityWindow.French, MinFloors = 2, MaxFloors = 4, MinWidth = 10f, MaxWidth = 15f, MinDepth = 9f, MaxDepth = 12f, Sidewalk = 2.6f, Behind = 0.6f, Alleys = 0.04f, Tables = 0.6f,
            };
            var town = new CityStyle
            {
                Walls = new[] { b.Plaster(0xE9DCC0), b.Plaster(0xC9DCD3), b.Windows(0xE3DCCB), b.Plaster(0xF0C48A), b.Plaster(0xD9A08A) }, Shops = shops, Signs = signs, Roofs = flat, Trim = white, Accents = new[] { white, b.Paint(0x4A6A74) }, Inside = b.Plaster(0xF0E6D0),
                Window = CityWindow.Balconies, MinFloors = 3, MaxFloors = 7, MinWidth = 14f, MaxWidth = 20f, Sidewalk = 5f, Behind = 0.6f, Alleys = 0.2f, Coolers = 0.3f, Tables = 0.3f,
            };
            var glass = new CityStyle
            {
                Walls = new[] { b.Glass(0x6FA4B8, 0xE6E6E0), b.Glass(0x4F8A9C, 0xD9E3E3), b.Windows(0xEDE8DC), b.Glass(0x9CC4CC, 0xF0F0EA), b.Glass(0x3F6A7C) }, Shops = shops, Signs = signs, Roofs = flat, Trim = white, Accents = new[] { b.Paint(0x6A8A94) }, Inside = b.Plaster(0xEFE9DA),
                Window = CityWindow.Balconies, MinFloors = 7, MaxFloors = 15, MinWidth = 16f, MaxWidth = 22f, Sidewalk = 6f, Behind = 0.4f, Alleys = 0.35f,
            };
            b.Horizon(jungle, glass, 0.03f);
            b.NoDistantHouses = (x, z) => z < 60f || x < -200f || x < 60f && z > 500f;
            Peaks(b, -50f, 60f, 1150f, 150f, b.Dirt(0x4F8048, 0x3F6A3A));

            CityRoad Way(float width, CityStyle style, params float[] spots) => b.Road(width, style, asphalt, paving, spots);
            CityRoad Lane(float width, CityStyle style, params float[] spots) => b.Road(width, style, bricks, paving, spots);
            // The coast road
            var belt = new float[22];
            for (int i = 0; i <= 10; i++)
            {
                float x = -30f + i * 41.4f;
                belt[i * 2] = x;
                belt[i * 2 + 1] = -78f - 10f * CityMath.Sin(x * 1.3f) + 46f * CityMath.Smooth(150f, 330f, x) + 44f;
            }
            float Belt(float x) => -34f - 10f * CityMath.Sin(x * 1.3f) + 46f * CityMath.Smooth(150f, 330f, x);
            var coast = Way(20f, glass, belt);
            Way(18f, town, -30f, Belt(-30f), -84f, -46f, -140f, -38f, -196f, -40f);
            var espana = Way(18f, glass, -26f, 50f, 62f, 50f, 160f, 48f, 240f, 104f, 384f, 112f);
            Way(14f, town, -30f, Belt(-30f), -26f, 50f, -34f, 120f, -36f, 240f, -38f, 384f);
            foreach (float x in new[] { 62f, 160f })
                Way(14f, glass, x, Belt(x), x, 50f, x, 152f);
            Way(14f, glass, 240f, Belt(240f), 240f, 104f, 240f, 190f, 242f, 384f);
            Way(14f, glass, 320f, Belt(320f), 322f, 110f, 324f, 168f);
            Way(14f, glass, 62f, 108f, 160f, 108f, 240f, 106f);
            Way(14f, town, -34f, 152f, 62f, 152f, 160f, 152f, 240f, 160f, 384f, 168f);
            Way(13f, town, -36f, 242f, 110f, 242f, 242f, 242f);
            Way(13f, town, 110f, 152f, 110f, 242f, 112f, 384f);
            Way(13f, town, 176f, 153f, 176f, 242f, 178f, 384f);
            Way(13f, town, -38f, 312f, 112f, 312f, 242f, 312f);
            Way(13f, town, 36f, 242f, 36f, 384f);
            Way(13f, town, 242f, 286f, 384f, 286f);
            // Below the hill, to the canal
            Way(14f, town, -34f, 46f, -96f, 38f, -160f, 32f, -196f, 30f);
            var zone = Way(14f, town, -196f, -40f, -196f, 30f, -196f, 90f, -184f, 210f, -160f, 226f, -36f, 226f);
            Way(13f, town, -180f, 224f, -184f, 384f);
            Way(13f, town, -184f, 300f, -38f, 300f);
            Way(13f, town, -110f, 226f, -110f, 300f, -110f, 384f);
            b.Road(8f, null, asphalt, -1, Spiral(ANCON_X, ANCON_Z, 74f, 12f, 150f, 540f));
            Way(11f, null, -96f, 38f, -101f, 64f);
            // To the causeway and the museum
            Way(12f, null, -196f, -40f, -196f, -150f, -190f, -236f);
            // The old town
            Way(13f, null, -84f, -46f, -84f, -102f);
            Lane(8f, old, -84f, -102f, -84f, -154f);
            Lane(8f, old, -126f, -102f, -84f, -102f, -42f, -102f);
            Lane(8f, old, OLD_X - 22f, OLD_Z + 22f, OLD_X + 22f, OLD_Z + 22f, OLD_X + 22f, OLD_Z - 22f, OLD_X - 22f, OLD_Z - 22f, OLD_X - 22f, OLD_Z + 22f);
            Lane(8f, old, -126f, -102f, -128f, -154f, OLD_X - 22f, -154f);
            Lane(8f, old, -42f, -102f, -41f, -154f, OLD_X + 22f, -154f);
            Lane(8f, old, -41f, -154f, -41f, -198f, OLD_X + 22f, -198f);
            Lane(8f, old, -126f, -128f, -84f, -128f, -42f, -128f);
            Lane(8f, old, -106f, -198f, -106f, -228f, -62f, -228f, -62f, -198f);
            // West of the canal
            Way(14f, null, -318f, 384f, -318f, 150f, -322f, 30f, -318f, -62f);
            Way(14f, null, -318f, -20f, -384f, -20f);

            // Walls along the water
            var edge = new float[40];
            for (int i = 0; i < 20; i++)
            {
                float x = -26f + i * 21.6f;
                edge[i * 2] = x;
                edge[i * 2 + 1] = -78f - 10f * CityMath.Sin(x * 1.3f) + 46f * CityMath.Smooth(150f, 330f, x) + 0.6f;
            }
            b.Quay(stone, 5f, edge);
            b.Quay(stone, 5f, -26.6f, -74f, -26.6f, -216f, -33f, -245f, -135f, -245f, -141.4f, -216f, -141.4f, -74f);
            foreach (float side in new[] { -1f, 1f })
                b.Quay(concrete, 5f, CANAL_X + side * (CANAL_HALF + 0.6f), 384f, CANAL_X + side * (CANAL_HALF + 0.6f), -60f);

            // The great bridge at the mouth of the canal
            b.Bridge(-196f, -40f, -318f, -40f, 15f, 15f, deck, steel);
            b.CoastRamp(36f, Belt(36f) - 26f, 36f, Belt(36f) - 66f, stone);
            b.CoastRamp(206f, Belt(206f) - 26f, 206f, Belt(206f) - 66f, stone, CityVehicleType.AttackBoat);
            b.CoastRamp(-176f, -236f, -150f, -224f, stone);
            b.CoastRamp(-212f, 20f, -250f, 20f, concrete, CityVehicleType.AttackBoat);

            int ruins = b.Point("Panama Viejo", RUIN_X - 24f, RUIN_Z - 34f, 0, 12f, 18f, 90f);
            int financial = b.Point("Financial District", 240f, 62f, -1, 9f);
            int omar = b.Point("Parque Omar", 46f, 186f, -1, 9f);
            int espana_ = b.Point("Via Espana", 62f, 78f, -1, 9f);
            int screw = b.Point("The Screw", 178f, 74f, -1, 8f);
            int cinta = b.Point("Cinta Costera", 110f, Belt(110f) - 22f, -1, 9f);
            int balboa = b.Point("Balboa Monument", 6f, Belt(6f) - 20f, -1, 8f);
            int station = b.Point("Calidonia", -28f, 70f, -1, 9f);
            int casco = b.Point("Casco Viejo", OLD_X, OLD_Z + 12f, -1, 8f);
            int ancon = b.Point("Ancon Hill", ANCON_X, ANCON_Z, -1, 7f, 15f);
            int bio = b.Point("Biomuseo", -192f, -224f, -1, 8f);
            int locks = b.Point("Canal Locks", -204f, LOCK_Z - 20f, -1, 9f);
            int balboa_ = b.Point("Balboa", -150f, 262f, -1, 9f);
            int west = b.Point("Howard", -322f, -30f, 1, 12f, 18f, 90f);
            b.Link(ruins, financial, ruins, omar, financial, screw, screw, espana_, omar, espana_, screw, cinta, financial, cinta, cinta, balboa, espana_, station, station, balboa, balboa, casco, station, ancon, omar, balboa_, balboa_, ancon, balboa_, locks, ancon, locks, casco, bio, bio, west, locks, west, casco, station);
            b.LinkByWater(cinta, bio, bio, locks);

            Casco(b, white, stone);
            Screw(b);
            Sail(b, white);
            Arch(b, steel);
            Locks(b, white, concrete, yellow);
            Bio(b);
            Ancon(b);
            Ruins(b);
            Balboa(b, white);
            Church(b, white);
            b.Skyscraper(262f, 62f, 24f, 22f, 158f, b.Glass(0x4F8A9C, 0xD9E3E3), white, 3, 16f);
            b.Skyscraper(128f, 92f, 22f, 22f, 142f, b.Windows(0xEDE8DC, 0x3E5A6A), white, 2);
            b.Market(-72f, 88f, 0f, 1, 3, 0x3E6FC4, 0xC9302E, 0xF0EBDF);
            b.Ship(CANAL_X, -210f, 4f, 92f, 0x7A2E2A, true);
            b.Ship(40f, -290f, 80f, 88f, 0x2F4A62, true);
            foreach (var spot in new[] { new V3(20f, -150f, 30f), new V3(90f, -170f, 340f), new V3(160f, -130f, 60f), new V3(250f, -160f, 100f) })
                b.SailBoat(spot.X, spot.Y, spot.Z, b.Random.Pick(0xF1ECE0, 0xC9302E, 0x3E7FC4));

            Army(b, ruins, west, new[] { screw, balboa_ }, new[] { cinta, station, locks }, new[] { omar, balboa }, new[] { financial, espana_, casco, bio });
            b.VehicleAt(CityVehicleType.TransportHelicopter, RUIN_X - 20f, RUIN_Z + 2f, 270f);
            b.VehicleAt(CityVehicleType.TransportHelicopter, -344f, -52f, 90f);
            b.Turret(CityTurretType.AntiAir, ANCON_X - 7f, ANCON_Z - 8f, 220f);
            b.Turret(CityTurretType.MachineGun, ANCON_X + 9f, ANCON_Z - 6f, 120f);
            b.Turret(CityTurretType.AntiTank, 130f, Belt(130f) - 26f, 180f);
            b.Turret(CityTurretType.AntiAir, 76f, 206f, 0f);
            b.Turret(CityTurretType.AntiTank, -206f, LOCK_Z + 12f, 270f);
            b.Turret(CityTurretType.MachineGun, OLD_X + 12f, OLD_Z + 14f, 0f);
            b.Turret(CityTurretType.MachineGun, -182f, -246f, 180f);
            b.Turret(CityTurretType.AntiTank, 252f, 92f, 270f);

            b.Avenue(coast, CityTree.Palm, 15f, 3f, 1.1f);
            b.Avenue(espana, CityTree.Round, 18f, 3f, 1f);
            b.Avenue(zone, CityTree.Palm, 18f, 3f, 1.2f);
            b.Bus(20f, 53f, 90f, 0xE9553A);
            b.Bus(-60f, 229f, 90f, 0x3F8AC4);
            b.Bus(150f, 155f, 90f, 0xE9553A);
            b.Life(grass, CityTree.Round, 0.28f, new[] { 0xF2D21E, 0xF0EDE4, 0xB9BEC2, 0x26282B, 0xC9302E, 0x3E6FC4 }, b.Planter, b.FoodCart, b.Kiosk, b.Planter);
            b.Scatter(260, ANCON_X, ANCON_Z, 76f, 5.5f, (x, z) => b.Tree(b.Random.Pick(CityTree.Round, CityTree.Banyan, CityTree.FanPalm, CityTree.Banana, CityTree.Bush), x, z, b.Random.Range(0.8f, 1.2f)), (x, z) => OnHill(x, z) && Away(x, z, ANCON_X, ANCON_Z) > 16f);
            b.Scatter(240, -350f, 40f, 400f, 7f, (x, z) => b.Tree(b.Random.Pick(CityTree.Round, CityTree.Banyan, CityTree.FanPalm, CityTree.Giant), x, z, 1f), (x, z) => x < CANAL_X - 42f && Shore(x, z) > 8f && Away(x, z, -334f, -42f) > 26f);
            b.Scatter(70, 150f, -40f, 210f, 8f, (x, z) => b.Tree(b.Random.Pick(CityTree.Palm, CityTree.Palm, CityTree.Flame, CityTree.Round), x, z, 1f), (x, z) => InBelt(x, z) && Shore(x, z) > 7f && Shore(x, z) < 30f && Away(x, z, 6f, Belt(6f) - 20f) > 18f);
            b.Scatter(60, 46f, 196f, 62f, 7f, (x, z) => b.Tree(b.Random.Pick(CityTree.Round, CityTree.Flame, CityTree.Banyan, CityTree.Palm), x, z, 1f), (x, z) => InPark(x, z) && Away(x, z, 46f, 186f) > 13f);
            b.Scatter(24, RUIN_X, RUIN_Z, 60f, 9f, (x, z) => b.Tree(b.Random.Pick(CityTree.Round, CityTree.Palm, CityTree.Flame), x, z, 1f), (x, z) => InRuins(x, z) && Away(x, z, RUIN_X - 22f, RUIN_Z - 16f) > 30f);

            b.Map.Radius = 326f;
            b.Map.Sky = new CitySky { Sun = 0xFFF0D2, SunPitch = 52f, SunYaw = 40f, Sky = 0x5FA4D8, Fog = 0xD3E0E4, FogDensity = 0.0011f };
            b.Map.Eye = new V3(246f, 58f, -128f);
            b.Map.Target = new V3(172f, 60f, 60f);
            return b.Finish();
        }

        /// <summary>
        /// The square of the old town with the cathedral and its towers of shell, the town hall, and the arch that never fell
        /// </summary>
        private static void Casco(CityBuilder b, int white, int stone)
        {
            int sand = b.Stone(0xC4A884), pale = b.Haussmann(0xF0E9D8), plain = b.Plaster(0xF0E9D8), trim = b.Stone(0xE6DCC4), red = b.RoofTiles(0xA8583C), brick = b.Brick(0xB0785C, 0xCDB49A);
            Cathedral(b, OLD_X - 40f, OLD_Z + 2f, 270f, 24f, 30f, 12f, b.Windows(0xC4A884, 0x4A4640), sand, red, 2, 24f, 10f, white);
            // The bandstand
            b.OnGround(OLD_X, OLD_Z, 0f, () =>
            {
                b.Cylinder(0f, -0.5f, 0f, 3.8f, 1.4f, trim, 8);
                for (int i = 0; i < 8; i++)
                    b.Cylinder(CityMath.Sin(i * 45f) * 3.3f, 0.9f, CityMath.Cos(i * 45f) * 3.3f, 0.12f, 3f, white, 6);
                b.Round(0f, 3.9f, 0f, 8, b.RoofTiles(0x4F8A6A), false, 4.4f, 0f, 1.2f, 1.6f, 0.1f, 3f);
            });
            b.Reserve(OLD_X, OLD_Z, 8f, 8f);
            foreach (float x in new[] { -12f, 12f })
                foreach (float z in new[] { -11f, 4f })
                    b.Tree(CityTree.Round, OLD_X + x, OLD_Z + z, 0.9f);
            // The flat arch of Santo Domingo in its ruin
            b.Landmark(-48f, -222f, 90f, 26f, 22f, () =>
            {
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Box(side * 11f, -1f, 0f, 1.4f, 9f, 20f, brick);
                    b.Box(side * 8.6f, -1f, 2f, 1.6f, 8f, 1.6f, brick);
                }
                b.Arch(0f, 6.4f, 2f, 7.8f, 1.7f, 1f, 1.6f, brick, 0f, 14, false);
                foreach (float x in new[] { -7f, 7f })
                    b.Box(x, -1f, -9.4f, 8f, 10f, 1.3f, brick);
                b.Box(0f, 6.6f, -9.4f, 7f, 5f, 1.3f, brick);
                b.Arch(0f, 4.2f, -9.5f, 2.6f, 2.4f, 0.6f, 1.5f, sand, 0f, 10, false);
            });
            // The obelisk of the French at the end of the point
            b.OnGround(OLD_X, -236f, 0f, () =>
            {
                b.Box(0f, -0.5f, 0f, 5f, 1.6f, 5f, trim);
                b.Taper(0f, 1.1f, 0f, 2f, 2f, 14f, 1.2f, 1.2f, trim);
                b.Taper(0f, 15.1f, 0f, 1.2f, 1.2f, 1.2f, 0.05f, 0.05f, trim, -1, 0f, false);
                b.Box(0f, 16f, 0f, 1f, 1.2f, 0.4f, b.Paint(0xC9A23A), -1, 0f, false);
            });
            b.Reserve(OLD_X, -236f, 6f, 6f);
        }

        /// <summary>
        /// The green tower in which each floor is turned a little more than the one below
        /// </summary>
        private static void Screw(CityBuilder b)
        {
            int green = b.Glass(0x3F8F7A, 0x8FD0B8), edge = b.Paint(0x4FA88C), flat = b.Concrete(0xB5BDB4);
            b.Landmark(SCREW_X, SCREW_Z, 270f, 32f, 32f, () =>
            {
                b.Hall(0f, -1f, 0f, 28f, 15f, 28f, green, flat);
                b.Box(0f, 14f, 0f, 29f, 0.8f, 29f, edge);
                const int FLOORS = 38;
                for (int i = 0; i < FLOORS; i++)
                {
                    float t = i / (FLOORS - 1f), turn = Math.Max(0f, t - 0.06f) * 330f, wide = 21.5f - 2f * t;
                    b.At(0f, 14.8f + i * 3.6f, 0f, turn, () =>
                    {
                        b.Box(0f, 0f, 0f, wide, 3.1f, wide, green, flat);
                        b.Box(0f, 3.1f, 0f, wide + 1f, 0.5f, wide + 1f, edge);
                    });
                }
                float top = 14.8f + FLOORS * 3.6f;
                b.At(0f, top, 0f, 310f, () =>
                {
                    b.Taper(0f, 0f, 0f, 18f, 18f, 14f, 1f, 1f, green, -1, 0f, true, 5f, 5f);
                    b.Cylinder(5f, 13.6f, 5f, 0.2f, 8f, edge, 6, false);
                });
            });
        }

        /// <summary>
        /// The tower at the water in the shape of a sail
        /// </summary>
        private static void Sail(CityBuilder b, int white)
        {
            int glass = b.Glass(0x8FB8C4, 0xF0F0EA), windows = b.Windows(0xF0ECE2, 0x4A6A7A), flat = b.Concrete(0xC4C4BE);
            b.Landmark(128f, 14f, 180f, 42f, 30f, () =>
            {
                b.Hall(0f, -1f, 2f, 40f, 15f, 24f, glass, flat);
                const int PARTS = 26;
                for (int i = 0; i < PARTS; i++)
                {
                    // Full in the middle, and pointed at the top
                    float t = i / (float)PARTS, half = 17f * (float)Math.Sqrt(Math.Max(0.02f, 1f - t * t)), y = 14f + i * 5f, deep = 15f - 9f * t;
                    b.Box(0f, y, 2f, half * 2f, 5f, deep * 0.62f, windows, flat);
                    b.Box(0f, y, 2f - deep * 0.4f, half * 1.2f, 5f, deep * 0.5f, glass, flat);
                    foreach (float side in new[] { -1f, 1f })
                        b.Box(side * (half + 0.2f), y, 2f, 1.1f, 5f, deep * 0.72f, white, -1, 0f, i < 3);
                }
                b.Cylinder(0f, 14f + PARTS * 5f - 2f, 2f, 0.6f, 22f, white, 8, false);
            });
        }

        // The steel arch over the bridge at the canal
        private static void Arch(CityBuilder b, int steel)
        {
            const float FROM = -224f, TO = -300f, PARTS = 14;
            float y = 15f;
            V3 On(float t, float side, float less) => new V3(CityMath.Lerp(FROM, TO, t), y + 1f - 9f * (1f - CityMath.Sin(CityMath.Clamp(t * 180f, 0f, 180f))) + CityMath.Sin(CityMath.Clamp(t * 180f, 0f, 180f)) * (27f - less), -40f + side * 8.6f);
            foreach (float side in new[] { -1f, 1f })
            {
                for (int i = 0; i < PARTS; i++)
                {
                    float from = i / PARTS, to = (i + 1f) / PARTS;
                    b.Beam(On(from, side, 0f), On(to, side, 0f), 0.9f, 0.9f, steel, false, true);
                    b.Beam(On(from, side, 6f), On(to, side, 6f), 0.9f, 0.9f, steel, false, true);
                    b.Beam(On(from, side, i % 2 == 0 ? 0f : 6f), On(to, side, i % 2 == 0 ? 6f : 0f), 0.4f, 0.4f, steel, false, true);
                    V3 low = On(from, side, 6f);
                    if (low.Y > 21f)
                        b.Beam(new V3(low.X, 19f, low.Z), low, 0.22f, 0.22f, steel, false, true);
                }
            }
            for (int i = 3; i <= PARTS - 3; i++)
                b.Beam(On(i / PARTS, -1f, 0f), On(i / PARTS, 1f, 0f), 0.5f, 0.5f, steel, false, true);
        }

        /// <summary>
        /// The locks with their gates, the small locomotives beside the ship, and the control house with its red roof
        /// </summary>
        private static void Locks(CityBuilder b, int white, int concrete, int yellow)
        {
            int dark = b.Paint(0x3A4248), steel = b.Paint(0x8A949A), red = b.RoofTiles(0xB5502E), wall = b.Windows(0xF0EBDD, 0x4A6A74);
            // The wall in the middle
            b.At(CANAL_X, 0f, LOCK_Z, 0f, () =>
            {
                b.Box(0f, -11f, 0f, 9f, 16.4f, 150f, concrete);
                foreach (float side in new[] { -1f, 1f })
                {
                    // Gates that close in a point
                    foreach (float z in new[] { -64f, 62f })
                        foreach (float half in new[] { -1f, 1f })
                            b.Beam(new V3(side * 17.2f + half * 12.9f, -2.6f, z), new V3(side * 17.2f, -2.6f, z + (z < 0f ? 4f : 4f)), 1.6f, 14f, dark);
                    for (int i = 0; i < 3; i++)
                        b.At(side * 3f, 5.4f, -44f + i * 40f, 0f, () =>
                        {
                            b.Box(0f, 0.3f, 0f, 2f, 1.4f, 5.4f, steel);
                            foreach (float end in new[] { -1.7f, 1.7f })
                                b.Box(0f, 1.7f, end, 2f, 1.2f, 1.6f, white);
                        });
                    b.Box(side * 3f, 5.4f, 0f, 0.3f, 0.12f, 148f, dark, -1, 0f, false);
                }
                for (int i = 0; i < 7; i++)
                {
                    b.Cylinder(0f, 5.4f, -66f + i * 22f + (i == 3 ? 9f : 0f), 0.16f, 9f, steel, 6);
                    b.Box(0f, 14.2f, -66f + i * 22f + (i == 3 ? 9f : 0f), 2.6f, 0.3f, 0.6f, white, -1, 0f, false);
                }
                // The control house
                b.Hall(0f, 5.4f, -14f, 8f, 4.6f, 20f, wall, red);
                b.Hall(0f, 10f, -14f, 6f, 4f, 9f, wall, red);
                b.Taper(0f, 9.9f, -14f, 9.6f, 21.6f, 1.6f, 6f, 15f, red);
                b.Taper(0f, 14f, -14f, 8f, 11f, 2.4f, 0.6f, 4f, red);
                b.Sign("PANAMA CANAL", 4.2f, 9.9f, -14f, 90f, 0.9f, b.Paint(0x2F4F7A));
            });
            b.Ship(CANAL_X + 17.2f, LOCK_Z + 2f, 180f, 82f, 0x2F5A6A, true);
            // Foot bridges over the gates
            foreach (float side in new[] { -1f, 1f })
                b.At(CANAL_X + side * 17.2f, 5f, LOCK_Z - 70f, 0f, () =>
                {
                    b.Box(0f, 0.1f, 0f, 27f, 0.4f, 2.6f, steel);
                    foreach (float z in new[] { -1.2f, 1.2f })
                    {
                        b.Box(0f, 1.4f, z, 27f, 0.1f, 0.1f, yellow, -1, 0f, false);
                        for (int i = 0; i <= 9; i++)
                            b.Box(-13f + i * 2.9f, 0.5f, z, 0.1f, 1f, 0.1f, yellow, -1, 0f, false);
                    }
                });
            // The visitor center with its terraces
            b.Landmark(-212f, LOCK_Z + 46f, 90f, 40f, 16f, () =>
            {
                b.Hall(0f, -1f, 1f, 38f, 11f, 13f, b.Glass(0x8FB4BC, 0xF0EDE2), concrete);
                for (int i = 0; i < 3; i++)
                    b.Box(0f, 3f + i * 3.4f, -6.6f, 39f, 0.4f, 3.4f, white);
                for (int i = 0; i <= 8; i++)
                    b.Box(-19f + i * 4.75f, -0.5f, -8f, 0.3f, 10.6f, 0.3f, white, -1, 0f, false);
            });
        }

        /// <summary>
        /// The museum under bent roofs of red, yellow, blue and green
        /// </summary>
        private static void Bio(CityBuilder b)
        {
            int[] colors = { b.Paint(0xD9382E), b.Paint(0xF2B92E), b.Paint(0x2F6FC4), b.Paint(0x3F9A54), b.Paint(0xE8742E), b.Paint(0x7FB83A) };
            int concrete = b.Concrete(0xC9C2B4), glass = b.Glass(0x7FA4AC, 0xC9C2B4);
            b.Landmark(BIO_X, BIO_Z + 2f, 0f, 44f, 34f, () =>
            {
                foreach (float x in new[] { -13f, 13f })
                    b.Hall(x, -1f, 2f, 14f, 8f, 18f, glass, concrete);
                b.Box(0f, 6.4f, 2f, 42f, 0.7f, 22f, concrete);
                foreach (float x in new[] { -19f, -6f, 6f, 19f })
                    foreach (float z in new[] { -8f, 12f })
                        b.Cylinder(x, -0.5f, z, 0.6f, 11f, concrete, 8);
                // Plates that lie across each other at every angle
                var random = new float[,] { { -14f, 12f, -5f, 20f, 15f, 14f, -16f }, { -3f, 15f, 4f, 30f, 17f, -18f, 10f }, { 10f, 13f, -6f, -15f, 16f, 10f, 20f }, { 16f, 16f, 7f, 40f, 15f, -14f, -18f }, { -13f, 17f, 9f, -30f, 15f, 20f, 8f }, { 2f, 19f, -2f, 10f, 14f, -8f, -22f }, { -20f, 9f, 3f, 70f, 12f, 24f, 6f }, { 20f, 10f, -2f, 100f, 12f, 22f, -8f } };
                for (int i = 0; i < 8; i++)
                {
                    float wide = random[i, 4];
                    b.At(random[i, 0], random[i, 1], random[i, 2], random[i, 3], () =>
                    {
                        float a = random[i, 5] * 0.16f, c = random[i, 6] * 0.16f;
                        // A fold in the middle of each plate
                        b.Beam(new V3(-wide / 2f, -a, -c), new V3(0f, a * 0.6f, 0f), 11f, 0.4f, colors[i % 6], false);
                        b.Beam(new V3(0f, a * 0.6f, 0f), new V3(wide / 2f, a, c), 11f, 0.4f, colors[(i + 1) % 6], false);
                    });
                }
            });
        }

        // The large flag on the hill
        private static void Ancon(CityBuilder b)
        {
            b.RoundPlaza(ANCON_X, ANCON_Z, 13f, b.Paving(0xC4BBA8));
            float x = ANCON_X + 6f, z = ANCON_Z + 7f;
            b.OnGround(x, z, 180f, () =>
            {
                const float HIGH = 32f, WIDE = 14f, TALL = 9f;
                b.Cylinder(0f, -0.5f, 0f, 1.6f, 1.2f, b.Concrete(0xB9B6AC), 12);
                b.Cylinder(0f, 0f, 0f, 0.28f, HIGH, b.Paint(0xD9DBDA), 8);
                int red = b.Paint(0xC9202E), blue = b.Paint(0x1F4F9A), white = b.Paint(0xF4F2EA);
                const int PARTS = 8;
                for (int i = 0; i < PARTS; i++)
                {
                    float from = (float)i / PARTS, to = (i + 1f) / PARTS;
                    float Wave(float t) => CityMath.Sin(t * 400f) * 0.8f * t;
                    for (int k = 0; k < 2; k++)
                    {
                        // Four fields: white with a star, red, blue, and white with a star
                        int color = k == 0 ? (i < PARTS / 2 ? white : red) : i < PARTS / 2 ? blue : white;
                        float up = HIGH - 0.4f - TALL * (k + 0.5f) / 2f;
                        b.Beam(new V3(0.3f + from * WIDE, up, Wave(from)), new V3(0.3f + to * WIDE, up, Wave(to)), 0.08f, TALL / 2f, color, false);
                    }
                }
                foreach (int k in new[] { 0, 1 })
                    for (int turn = 0; turn < 3; turn++)
                    {
                        float t = k == 0 ? 0.26f : 0.74f, up = HIGH - 0.4f - TALL * (k + 0.5f) / 2f, a = turn * 60f;
                        V3 middle = new V3(0.3f + t * WIDE, up, CityMath.Sin(t * 400f) * 0.8f * t), arm = new V3(CityMath.Cos(a) * 1.2f, CityMath.Sin(a) * 1.2f, 0f);
                        b.Beam(middle - arm, middle + arm, 0.3f, 0.5f, k == 0 ? blue : red, false);
                    }
            });
            b.Reserve(x, z, 4f, 4f);
        }

        /// <summary>
        /// What is left of the first city: the tower of the cathedral and walls without roofs
        /// </summary>
        private static void Ruins(CityBuilder b)
        {
            int stone = b.Stone(0x9C8E7C), dark = b.Paint(0x35302C);
            b.Landmark(RUIN_X + 8f, RUIN_Z + 8f, 270f, 16f, 50f, () =>
            {
                b.Hall(0f, -1f, -18f, 9f, 27f, 9f, stone, stone, 0f, true);
                for (int side = 0; side < 4; side++)
                    b.At(0f, 0f, -18f, side * 90f, () =>
                    {
                        foreach (float y in new[] { 10f, 18f })
                        {
                            b.Slab(0f, y, -4.5f, 2.2f, 4f, 0.1f, dark);
                            b.Arch(0f, y + 4f, -4.6f, 1.2f, 1.3f, 0.4f, 0.3f, stone, 0f, 8, false);
                        }
                        b.Slab(0f, 15.4f, -4.5f, 9.6f, 0.5f, 0.3f, stone, false);
                    });
                // The broken walls of the nave
                foreach (float side in new[] { -1f, 1f })
                    for (int i = 0; i < 6; i++)
                        if (i != 2)
                            b.Box(side * 7f, -1f, -10f + i * 6f, 1.3f, b.Random.Range(3f, 9f), 5f, stone);
                b.Box(-4f, -1f, 23f, 6f, 7f, 1.3f, stone);
            });
            for (int i = 0; i < 5; i++)
                b.OnGround(RUIN_X - 22f + i * 11f, RUIN_Z + 36f, 0f, () =>
                {
                    b.Box(0f, -0.6f, 0f, 7f, b.Random.Range(2f, 5f), 1.1f, stone);
                    b.Box(-3f, -0.6f, -3.4f, 1.1f, b.Random.Range(1.6f, 4f), 6f, stone);
                });
        }

        // The explorer who stands on the globe and looks at the ocean
        private static void Balboa(CityBuilder b, int white)
        {
            float x = 6f, z = -34f - 10f * CityMath.Sin(6f * 1.3f) - 34f;
            int bronze = b.Paint(0x5A6A5C), steel = b.Paint(0xE3E0D6);
            b.OnGround(x, z, 180f, () =>
            {
                b.Cylinder(0f, -0.5f, 0f, 4.6f, 1.4f, white, 20);
                b.Cylinder(0f, 0.9f, 0f, 2.4f, 3f, white, 14);
                Ball(b, 0f, 3.7f, 0f, 1.8f, steel, 16, 0f);
                b.At(0f, 7.2f, 0f, 0f, () =>
                {
                    b.Taper(0f, 0f, 0f, 1f, 0.9f, 1.8f, 0.8f, 0.6f, bronze);
                    b.Taper(0f, 1.8f, 0f, 0.9f, 0.6f, 1.4f, 1.3f, 0.6f, bronze);
                    b.Dome(0f, 3.2f, 0f, 0.36f, 0.8f, bronze, 8, false);
                    b.Beam(new V3(0.5f, 2.9f, 0f), new V3(1.2f, 4.2f, -0.4f), 0.26f, 0.26f, bronze, false);
                    b.Box(1.2f, 3.2f, -0.4f, 0.12f, 3.6f, 0.12f, steel, -1, 0f, false);
                    b.Box(-0.9f, 0.6f, -0.5f, 0.12f, 5.4f, 0.12f, bronze, -1, 0f, false);
                    b.Box(-1.8f, 4.4f, -0.5f, 1.8f, 1.3f, 0.1f, b.Paint(0xC9302E), -1, 0f, false);
                });
            });
            b.Reserve(x, z, 10f, 10f);
        }

        // The church of El Carmen: white and grey in the Gothic way
        private static void Church(CityBuilder b, int white)
        {
            Cathedral(b, 5f, 24f, 270f, 20f, 30f, 13f, b.Windows(0xF0EEE6, 0x4A5A6A), b.Plaster(0xF0EEE6), b.Corrugated(0x8A949A), 2, 27f, 12f, b.Plaster(0xE0DED4));
        }
    }
}

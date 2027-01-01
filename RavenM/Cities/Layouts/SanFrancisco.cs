using System;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// San Francisco: a grid of steep streets over many hills, with the bay in the north and the east.
    /// The Golden Gate Bridge can be crossed, and Alcatraz can be reached by boat.
    /// </summary>
    public static class SanFrancisco
    {
        private const float GATE_X = -262f, NORTH = 198f, EAST = 246f, ROCK_X = 70f, ROCK_Z = 304f, PALACE_X = -176f, PALACE_Z = 146f;

        private static float Away(float x, float z, float cx, float cz) => (float)Math.Sqrt((x - cx) * (x - cx) + (z - cz) * (z - cz));

        private static float Hill(float x, float z, float cx, float cz, float radius, float height) => height * (1f - CityMath.Smooth(6f, radius, Away(x, z, cx, cz)));

        private static float Peaks(float x, float z) => Math.Max(Hill(x, z, -182f, -206f, 96f, 34f), Hill(x, z, -236f, -266f, 98f, 40f));

        private static float Hills(float x, float z)
        {
            float hills = Hill(x, z, 158f, 128f, 56f, 17f) + Hill(x, z, 4f, 104f, 96f, 14f) + Hill(x, z, 54f, 12f, 92f, 9f) + Hill(x, z, -116f, 40f, 120f, 11f) + Hill(x, z, -72f, -92f, 70f, 5f) + Hill(x, z, 178f, -322f, 90f, 12f);
            // The plateau at the bridge, and the other side of the strait
            return hills + Peaks(x, z) + 14f * (1f - CityMath.Smooth(48f, 96f, Away(x, (z - 168f) * 0.9f + 168f, GATE_X, 176f))) + Marin(x, z);
        }

        // The hills in the north. The road from the bridge goes between them to a tunnel.
        private static float Marin(float x, float z)
        {
            float away = Math.Abs(x - GATE_X);
            float high = 14.2f + CityMath.Smooth(13f, 62f, away) * CityMath.Smooth(326f, 372f, z) * (12f + 34f * CityMath.Fractal(x / 46f, z / 46f, 23, 3)) + 30f * CityMath.Smooth(357f, 376f, z) * (1f - CityMath.Smooth(20f, 70f, away));
            return high * CityMath.Smooth(316f, 334f, z) * CityMath.Smooth(-130f, -196f, x);
        }

        // Positive on land
        private static float Shore(float x, float z)
        {
            float west = Math.Min(EAST - x, NORTH - z);
            float corner = x > EAST - 44f && z > NORTH - 44f ? 44f - Away(x, z, EAST - 44f, NORTH - 44f) : west;
            float marin = Math.Min(z - 324f - 22f * (CityMath.Fractal(x / 34f, 3f, 27, 3) - 0.5f) * CityMath.Smooth(8f, 30f, Math.Abs(x - GATE_X)), -150f + 90f * CityMath.Smooth(338f, 384f, z) - x + 10f * CityMath.Sin(z * 9f));
            float rock = 1f - (float)Math.Sqrt((x - ROCK_X) * (x - ROCK_X) / (52f * 52f) + (z - ROCK_Z) * (z - ROCK_Z) / (26f * 26f));
            float island = Math.Min(x - 352f, 44f - Math.Abs(z + 75f));
            return Math.Max(Math.Max(Math.Min(west, corner), marin), Math.Max(rock * 26f, island));
        }

        public static CityMap Build()
        {
            var b = new CityBuilder("san_francisco", "San Francisco", 1849);
            b.Grows(CityTree.Round, CityTree.Round, CityTree.Plane);
            b.Grows(CityTree.Pine, CityTree.StonePine, CityTree.Cypress, CityTree.Pine);
            b.Meadow = new CityMeadow { Height = 0.4f, Plants = new[] { CityTree.Bush, CityTree.Fern }, Planted = 0.3f, Flowers = new[] { 0xEE8A2C, 0xF2C84B, 0xB59AD0 }, Blooming = 0.14f };
            int stone = b.Stone(0xC3BAA8), paving = b.Paving(0xB9B5AC), asphalt = b.Asphalt, grass = b.Grass(0x74984A, 0x5E8240), dry = b.Grass(0xA99D5E, 0x8F864E), rock = b.Dirt(0x8A7C68, 0x70634F), bed = b.Dirt(0x6D6A55, 0x57563F), white = b.Paint(0xF0EDE4), orange = b.Paint(0xC2482F), planks = b.Planks(0x8A7358);
            b.Landscape((x, z) =>
            {
                float shore = Shore(x, z), land = 5f + Hills(x, z);
                if (Away(x, z, ROCK_X, ROCK_Z) < 60f)
                    land = 5f + 9f * CityMath.Smooth(2f, 11f, shore);
                if (x > 350f)
                    land = 24f;
                // The pond of the palace
                land = CityMath.Lerp(3.4f, land, CityMath.Smooth(11f, 14f, Away(x * 0.7f, z, (PALACE_X + 30f) * 0.7f, PALACE_Z)));
                return CityMath.Lerp(-10f, land, CityMath.Smooth(-3f, 2f, shore));
            }, paving);
            bool InPark(float x, float z) => x < -208f && z > -78f && z < 6f;
            bool InAlamo(float x, float z) => x > -95f && x < -51f && z > -84f && z < -41f;
            bool AtPalace(float x, float z) => x > -208f && x < -122f && z > 112f && z < 176f;
            b.Cover(bed, (x, z, h) => h < 1f);
            b.Cover(grass, (x, z, h) => h > 1f && (InPark(x, z) || InAlamo(x, z) || AtPalace(x, z) || Away(x, z, 158f, 128f) < 46f && x < 200f || x < -214f && z > 84f && z < 190f));
            b.Cover(dry, (x, z, h) => h > 3f && (Peaks(x, z) > 9f || z > 300f && x < -40f || x > 352f));
            b.Cover(rock, (x, z, h) => h > 0.6f && (Peaks(x, z) > 24f && CityMath.Fractal(x / 20f, z / 20f, 9, 3) > 0.58f || Away(x, z, ROCK_X, ROCK_Z) < 60f && h < 13.4f || z > 300f && x < -40f && Shore(x, z) < 5f + 7f * CityMath.Fractal(x / 12f, z / 12f, 6, 2) || x < -206f && z > 150f && z < 240f && Shore(x, z) < 5f));
            b.Wild = (x, z) => Peaks(x, z) > 9f || z > 300f && x < -40f;
            b.NoHouses = (x, z) => Shore(x, z) < 20f || InPark(x, z) || InAlamo(x, z) || AtPalace(x, z) || Peaks(x, z) > 9f || x < -210f && z > 76f || Away(x, z, 158f, 128f) < 31f || x > 12f && x < 56f && Math.Abs(z - 100f) < 15f || Away(x, z, 150f, -262f) < 58f || x > 205f && z > -90f && z < -60f;

            string[] signs = { "SOURDOUGH", "COFFEE", "DIM SUM", "BOOKS", "TACOS", "HOTEL", "CRAB", "RECORDS", "JAZZ", "BAKERY", "BAR", "CHOCOLATE" };
            int[] shops = { b.Shops(0x4A3A34, 0xC2482F), b.Shops(0x2F4A5A, 0xF0EBDF), b.Shops(0x5A6A54, 0xE9B93A), b.Shops(0x6B4A5A, 0x2FA3A0) };
            int[] flat = { b.Concrete(0xB0ABA0), b.Paint(0x77736C) };
            var victorian = new CityStyle
            {
                Walls = new[] { b.Planks(0xE3C9D0), b.Planks(0xBFD3DE), b.Planks(0xE9DDB0), b.Planks(0xC4D6B8), b.Planks(0xE0B59C), b.Planks(0xD2C4E0), b.Planks(0xEDE7DA), b.Planks(0x8FAFB8) }, Shops = shops, Signs = signs, Roof = CityRoof.Gable, Roofs = new[] { b.RoofTiles(0x6B6460), b.RoofTiles(0x57585A), b.RoofTiles(0x7A5A4A) }, Trim = white,
                Accents = new[] { white, b.Paint(0x3E5F7A), b.Paint(0x8A3A34) }, Inside = b.Plaster(0xEFE6D4), Window = CityWindow.Sills, MinFloors = 2, MaxFloors = 4, MinWidth = 9f, MaxWidth = 13f, Sidewalk = 4f, Behind = 0.75f, Alleys = 0.08f, Tables = 0.2f,
            };
            var town = new CityStyle
            {
                Walls = new[] { b.Plaster(0xE6DAC2), b.Brick(0xA8644A, 0xD6C6AE), b.Plaster(0xCFC9BC), b.Plaster(0xE9CFAE), b.Windows(0xCFC6B2) }, Shops = shops, Signs = signs, Roofs = flat, Trim = white, Accents = new[] { b.Paint(0x4A4A46) }, Inside = b.Plaster(0xEFE6D4),
                Window = CityWindow.Sills, MinFloors = 3, MaxFloors = 6, MinWidth = 12f, MaxWidth = 18f, Sidewalk = 4.5f, Behind = 0.7f, FireEscapes = 0.5f, Alleys = 0.15f, Tables = 0.25f, Others = new[] { victorian }, Mix = 0.3f,
            };
            var tower = new CityStyle
            {
                Walls = new[] { b.Glass(0x54717F), b.Windows(0xC9C0AE), b.Glass(0x8AA8B2), b.Windows(0xA89A84), b.Glass(0x41545E) }, Shops = shops, Signs = signs, Roofs = flat, Trim = b.Paint(0xC9C6BC), Inside = b.Plaster(0xD9D5CA), Window = CityWindow.Lines,
                MinFloors = 8, MaxFloors = 19, MinWidth = 16f, MaxWidth = 22f, Sidewalk = 4.5f, Behind = 0.4f, Others = new[] { town }, Mix = 0.35f,
            };
            b.Horizon(dry, town, 0.05f);
            b.NoDistantHouses = (x, z) => z > NORTH - 20f || x > EAST - 20f;

            CityRoad Way(float width, CityStyle style, params float[] spots) => b.Road(width, style, asphalt, paving, spots);
            var embarcadero = Way(16f, null, -210f, 184f, -100f, 184f, 60f, 184f, 180f, 184f, 206f, 174f, 222f, 152f, 226f, 110f, 222f, 60f, 228f, -30f, 228f, -120f, 226f, -230f, 226f, -340f);
            // Streets from west to east
            Way(13f, victorian, -210f, 100f, -100f, 100f, -45f, 100f, 10f, 100f);
            Way(13f, town, 60f, 100f, 110f, 100f);
            Way(13f, town, -45f, 142f, 10f, 142f, 60f, 142f, 110f, 142f);
            Way(13f, victorian, -210f, 56f, -100f, 56f, 10f, 56f);
            var broadway = Way(14f, town, 10f, 56f, 110f, 56f, 168f, 62f, 224f, 82f);
            var california = Way(14f, town, -210f, 12f, -100f, 12f, 10f, 12f);
            Way(14f, tower, 10f, 12f, 110f, 12f, 166f, 12f);
            Way(13f, victorian, -210f, -34f, -45f, -34f);
            Way(13f, tower, -45f, -34f, 10f, -34f, 101f, -34f);
            Way(13f, victorian, -210f, -90f, -100f, -90f, -45f, -90f);
            Way(13f, town, -45f, -90f, 30f, -90f);
            Way(13f, victorian, -146f, -142f, -100f, -142f, -38f, -142f);
            // Streets from south to north
            foreach (float x in new[] { -210f, -155f, -100f })
                Way(13f, victorian, x, x < -200f ? -90f : x < -150f ? -120f : -192f, x, 184f);
            Way(13f, victorian, -45f, -147f, -45f, 184f);
            Way(13f, town, 10f, -106f, 10f, 12f);
            Way(13f, victorian, 10f, 12f, 10f, 184f);
            Way(13f, town, 60f, -68f, 60f, 184f);
            var grant = Way(13f, town, 110f, -28f, 110f, 142f, 112f, 184f);
            Way(13f, tower, 166f, 17f, 168f, 62f, 166f, 84f);
            // Market Street and the streets south of it
            var market = Way(18f, tower, 222f, 60f, 166f, 17f, 101f, -34f, 30f, -90f, -38f, -142f, -100f, -192f, -124f, -212f);
            Way(14f, tower, 228f, -30f, 150f, -92f, 78f, -146f);
            Way(14f, town, 78f, -146f, 8f, -198f, -60f, -250f, -128f, -302f);
            Way(13f, town, 228f, -120f, 190f, -150f, 124f, -202f, 56f, -254f, -14f, -308f);
            Way(13f, tower, 166f, 17f, 190f, 0f);
            Way(13f, tower, 101f, -34f, 150f, -92f, 190f, -150f);
            Way(13f, town, 30f, -90f, 78f, -146f, 124f, -202f);
            Way(13f, town, -38f, -142f, 8f, -198f, 56f, -254f);
            Way(13f, town, -100f, -192f, -60f, -250f, -14f, -308f);
            Way(13f, town, 56f, -254f, 60f, -330f);
            Way(13f, town, 124f, -202f, 226f, -204f);
            // Golden Gate Park, the bridge, and the way up to the two peaks
            Way(11f, null, -340f, -36f, -270f, -40f, -210f, -34f);
            Way(13f, victorian, -340f, 14f, -210f, 12f);
            Way(13f, victorian, -340f, -90f, -210f, -90f);
            Way(13f, victorian, -284f, 14f, -284f, 56f, -210f, 56f);
            Way(14f, null, -210f, 100f, -240f, 104f, -258f, 122f, GATE_X, 150f, GATE_X, 188f);
            b.Road(9f, null, asphalt, -1, -100f, -192f, -134f, -184f, -160f, -168f, -196f, -160f, -236f, -184f, -262f, -214f, -244f, -240f, -212f, -236f);
            b.RoundPlaza(-212f, -238f, 13f, paving);

            // Around Telegraph Hill to the tower
            var spiral = new float[26];
            for (int i = 0; i < 13; i++)
            {
                float t = i / 12f, angle = 208f + 318f * t, radius = CityMath.Lerp(50f, 12f, t);
                spiral[i * 2] = 158f + CityMath.Sin(angle) * radius;
                spiral[i * 2 + 1] = 128f + CityMath.Cos(angle) * radius;
            }
            b.Road(7f, null, asphalt, -1, spiral);
            b.RoundPlaza(158f, 128f, 15f, paving);
            // The great red bridge
            Way(14f, null, GATE_X, 336f, GATE_X, 362f);
            b.Bridge(GATE_X, 190f, GATE_X, 334f, 15f, 1.6f, orange, orange);
            GoldenGate(b, orange);
            Tunnel(b);
            b.Bridge(234f, -75f, 358f, -75f, 14f, 6f, b.Concrete(0xBFBCB2), b.Paint(0xB9C0C2));
            b.Cables(252f, -75f, 352f, -75f, 14f, 18f, 30f, 0.3f, b.Paint(0xB9C0C2), b.Paint(0x8E979C));
            b.Quay(stone, 5f, -214f, NORTH + 1f, EAST - 46f, NORTH + 1f);
            b.Quay(stone, 5f, EAST + 1f, NORTH - 46f, EAST + 1f, -384f);
            b.CoastRamp(-60f, 191f, -60f, 211f, stone);
            b.CoastRamp(150f, 191f, 150f, 211f, stone, CityVehicleType.AttackBoat);
            b.CoastRamp(239f, 30f, 259f, 30f, stone);
            b.CoastRamp(239f, -250f, 259f, -250f, stone, CityVehicleType.AttackBoat);

            int gate = b.Point("Golden Gate", GATE_X, 138f, 0, 13f, 18f, 90f);
            int palace = b.Point("Palace of Fine Arts", -155f, 184f, -1, 11f);
            int wharf = b.Point("Fisherman's Wharf", 60f, 184f, -1, 11f);
            int russian = b.Point("Russian Hill", 10f, 100f, -1, 10f);
            int coit = b.Point("Telegraph Hill", 158f, 117f, -1, 8f, 18f);
            int china = b.Point("Chinatown", 110f, 56f, -1, 11f);
            int union = b.Point("Union Square", 10f, -34f, -1, 11f);
            int ferry = b.Point("Ferry Building", 222f, 54f, -1, 12f);
            int park = b.Point("Golden Gate Park", -240f, -38f, -1, 11f);
            int alamo = b.Point("Alamo Square", -72f, -90f, -1, 10f);
            int peaks = b.Point("Twin Peaks", -212f, -238f, -1, 11f);
            int mission = b.Point("Mission", 8f, -198f, -1, 11f);
            int ball = b.Point("Ballpark", 214f, -216f, 1, 13f, 18f, 90f);
            b.Link(gate, palace, gate, park, palace, wharf, palace, russian, wharf, russian, wharf, coit, russian, china, coit, china, coit, ferry, china, union, china, ferry, union, alamo, union, mission, park, alamo, park, peaks, alamo, peaks, alamo, mission, peaks, mission, mission, ball, ferry, ball, russian, park);
            b.LinkByWater(palace, wharf, wharf, ferry, ferry, ball);

            PalaceOfArts(b, PALACE_X, PALACE_Z);
            CoitTower(b, 158f, 135f);
            Lombard(b);
            Pyramid(b, 139f, 36f);
            FerryBuilding(b, 240f, 62f);
            Ladies(b);
            ChinaGate(b, 110f, -14f);
            b.DomeHall(-17f, -62f, 90f, 32f, 20f, 13f, 12f, b.Stone(0xD3CBB8), white, b.Paint(0xC9A24A));
            b.Skyscraper(176f, -44f, 24f, 24f, 124f, b.Glass(0x86A3AE, 0xC9D3D6), b.Paint(0xD0D6D8), 1);
            b.Skyscraper(84f, -14f, 20f, 18f, 78f, b.Windows(0x6B4A3C, 0x35424A), b.Paint(0x5A4034), 1);
            SutroTower(b, -236f, -268f);
            Ballpark(b, 152f, -262f);
            Alcatraz(b);
            Conservatory(b, -262f, -64f, white);
            b.Pagoda(-318f, -62f, 0f, 8f, 5, b.Paint(0xB0402F), b.RoofTiles(0x57605C), white);
            // The pier with the shops and the sea lions
            b.Pier(84f, 196f, 84f, 240f, 16f);
            b.Pier(112f, 196f, 112f, 236f, 7f);
            SeaLions(b, 98f, 222f, planks);
            foreach (float z in new[] { 206f, 219f, 232f })
                b.Stall(z > 215f && z < 222f ? 79f : 89f, z, z > 215f && z < 222f ? 90f : 270f, b.Random.Pick(0xC2482F, 0xE9B93A, 0x2FA3A0));
            Crab(b, 42f, 192f);
            CableCar(b, 10f, 76f, 0f);
            CableCar(b, -30f, 12f, 90f);
            CableCar(b, 62f, 12f, 90f);
            b.Statue(-36f, -50f, 0f, 9f, stone, b.Paint(0x5F8F82));
            b.Market(224f, 26f, 90f, 1, 1, 0xC2482F, 0xE9B93A);
            b.Ship(-20f, 232f, 90f, 60f, 0xE8E4DA, false);
            b.Ship(300f, -170f, 10f, 90f, 0x2F4F6A, true);
            foreach (var spot in new[] { new V3(-140f, 240f, 40f), new V3(-90f, 290f, 200f), new V3(190f, 250f, 80f), new V3(290f, 100f, 300f), new V3(290f, 10f, 160f), new V3(-170f, 300f, 120f) })
                b.SailBoat(spot.X, spot.Y, spot.Z);

            b.Vehicles(gate, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(ball, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(palace, CityVehicleType.Jeep);
            b.Vehicles(wharf, CityVehicleType.Apc);
            b.Vehicles(ferry, CityVehicleType.Tank);
            b.Vehicles(union, CityVehicleType.ArmedJeep);
            b.Vehicles(park, CityVehicleType.Tank);
            b.Vehicles(mission, CityVehicleType.Apc);
            b.Vehicles(china, CityVehicleType.Quad);
            b.Vehicles(alamo, CityVehicleType.Jeep);
            b.VehicleAt(CityVehicleType.Quad, -206f, -232f, 90f);
            b.VehicleAt(CityVehicleType.TransportHelicopter, -236f, 158f, 180f);
            b.VehicleAt(CityVehicleType.TransportHelicopter, 205f, -262f, 0f);
            b.Turret(CityTurretType.AntiAir, -220f, -244f, 0f);
            b.Turret(CityTurretType.MachineGun, -203f, -240f, 90f);
            b.Turret(CityTurretType.MachineGun, 145f, 126f, 270f);
            b.Turret(CityTurretType.AntiTank, -248f, 152f, 120f);
            b.Turret(CityTurretType.AntiTank, 214f, -196f, 0f);
            b.Turret(CityTurretType.MachineGun, 232f, 84f, 30f);
            b.Turret(CityTurretType.AntiAir, 214f, -244f, 0f);
            b.Metro(36f, -52f, 90f, "MUNI");
            b.Metro(122f, -4f, 0f, "MUNI");

            b.Avenue(embarcadero, CityTree.Palm, 14f, 3.4f, 1f);
            b.Avenue(market, CityTree.Plane, 18f, 3f, 0.8f);
            b.Bus(-20f, -126f + 2f, 52f, 0xD9DDE0);
            b.Bus(130f, 186f, 90f, 0xC2482F);
            b.Life(grass, CityTree.Round, 0.26f, new[] { 0xE4E6E6, 0x26282B, 0xB9BEC2, 0x3E5F96, 0x8C2F2B, 0x5F8F82, 0xE9B93A }, b.Hydrant, b.FoodCart, b.Planter, b.Bicycles);
            b.Scatter(90, -290f, -36f, 90f, 8f, (x, z) => b.Tree(CityTree.Pine, x, z, 1.1f), (x, z) => InPark(x, z) && z < 0f);
            b.Scatter(20, -73f, -62f, 30f, 7f, (x, z) => b.Tree(CityTree.Round, x, z, 1f), InAlamo);
            b.Scatter(34, PALACE_X + 10f, PALACE_Z, 50f, 7f, (x, z) => b.Tree(b.Random.Chance(0.5f) ? CityTree.Pine : CityTree.Round, x, z, 1f), AtPalace);
            b.Scatter(40, 158f, 128f, 32f, 5f, (x, z) => b.Tree(CityTree.Pine, x, z, 0.9f), (x, z) => Away(x, z, 158f, 128f) > 21f);
            b.Scatter(70, GATE_X + 16f, 134f, 70f, 7f, (x, z) => b.Tree(CityTree.Pine, x, z, 1.1f), (x, z) => x < -216f && z > 84f && z < 180f && Shore(x, z) > 8f);
            b.Scatter(150, -210f, -240f, 110f, 7f, (x, z) => b.Tree(b.Random.Chance(0.6f) ? CityTree.Bush : CityTree.Pine, x, z, 1f), (x, z) => Peaks(x, z) > 9f && Peaks(x, z) < 38f);
            b.Scatter(60, -280f, 366f, 110f, 8f, (x, z) => b.Tree(CityTree.Bush, x, z, 1f), (x, z) => Shore(x, z) > 8f && z > 350f && z < 378f);

            b.Map.Radius = 326f;
            b.Map.Sky = new CitySky { Sun = 0xFFEFD8, SunPitch = 38f, SunYaw = 235f, Sky = 0x84B6DE, Fog = 0xD3DDE3, FogDensity = 0.0012f };
            b.Map.Eye = new V3(-196f, 46f, 216f);
            b.Map.Target = new V3(-262f, 34f, 290f);
            return b.Finish();
        }

        /// <summary>
        /// The two towers with their steps, and the cables
        /// </summary>
        private static void GoldenGate(CityBuilder b, int orange)
        {
            int dark = b.Paint(0xA83C26), pier = b.Concrete(0xC4BBAA);
            float deck = b.Height(GATE_X, 190f) + 1.6f;
            const float LOW = 218f, HIGH = 299f, TOP = 50f, SIDE = 9.4f;
            b.At(GATE_X, 0f, 0f, 0f, () =>
            {
                foreach (float end in new[] { LOW, HIGH })
                {
                    b.Box(0f, -12f, end, 27f, 15f, 11f, pier);
                    foreach (float side in new[] { -1f, 1f })
                    {
                        float y = 3f, wide = 4f;
                        foreach (float part in new[] { deck + 12f, deck + 25f, deck + 38f, deck + TOP })
                        {
                            b.Box(side * SIDE, y, end, wide * 0.8f, part - y, wide + 1.4f, orange);
                            b.Box(side * SIDE, y, end, wide * 0.8f + 0.5f, part - y - 0.8f, wide * 0.55f, dark, -1, 0f, false);
                            y = part;
                            wide -= 0.55f;
                        }
                    }
                    foreach (float level in new[] { 12f, 25f, 38f, 48f })
                    {
                        b.Box(0f, deck + level - 3.4f, end, SIDE * 2f, 3.4f, 2.4f, orange);
                        for (int i = -3; i <= 3; i++)
                            b.Box(i * 2f, deck + level - 3f, end, 0.7f, 2.6f, 2.7f, dark, -1, 0f, false);
                    }
                    // Crosses below the street
                    b.Beam(new V3(-SIDE, 4f, end), new V3(SIDE, deck - 5.4f, end), 1f, 1f, orange);
                    b.Beam(new V3(SIDE, 4f, end), new V3(-SIDE, deck - 5.4f, end), 1f, 1f, orange);
                }
                // Both ends rest on blocks of concrete that hold the cables
                int concrete = b.Concrete(0xCFC6B4), joint = b.Paint(0xA89E8C);
                foreach (float end in new[] { 197f, 327f })
                {
                    float side = end < 250f ? 1f : -1f;
                    b.Box(0f, -6f, end, 16.4f, deck + 4.1f, 13f, concrete);
                    foreach (float along in new[] { -1f, 1f })
                    {
                        b.Box(along * 10.6f, -6f, end - side * 2f, 5f, deck + 9.4f, 17f, concrete);
                        b.Box(along * 10.6f, deck + 3.4f, end - side * 2f, 5.6f, 0.6f, 17.6f, concrete);
                        b.Box(along * 10.6f, -6f, end + side * 5.4f, 5.8f, deck + 14f, 4f, concrete);
                        b.Box(along * 10.6f, deck + 8f, end + side * 5.4f, 4.6f, 1.2f, 3f, concrete);
                        for (int i = 0; i < 3; i++)
                            b.Box(along * 10.6f, deck - 3f, end + side * 7.42f, 0.5f, 10f, 0.1f, joint, -1, 0f, false);
                    }
                }
                float Hang(float z)
                {
                    if (z < LOW)
                        return CityMath.Lerp(1f, TOP, (z - 192f) / (LOW - 192f));
                    if (z > HIGH)
                        return CityMath.Lerp(TOP, 1f, (z - HIGH) / (332f - HIGH));
                    float s = (z - LOW) / (HIGH - LOW) * 2f - 1f;
                    return 3f + (TOP - 3f) * s * s;
                }
                foreach (float side in new[] { -SIDE, SIDE })
                {
                    for (float z = 192f; z < 331f; z += 140f / 42f)
                    {
                        float next = Math.Min(332f, z + 140f / 42f);
                        b.Beam(new V3(side, deck + Hang(z), z), new V3(side, deck + Hang(next), next), 0.55f, 0.55f, orange, false);
                        if (Hang(next) > 2f)
                            b.Box(side, deck - 0.5f, next, 0.12f, Hang(next) + 0.5f, 0.12f, orange, -1, 0f, false);
                    }
                }
            });
        }

        /// <summary>
        /// The tunnel behind the bridge, with a rainbow around it
        /// </summary>
        private static void Tunnel(CityBuilder b)
        {
            int concrete = b.Concrete(0xC9C0AE), black = b.Paint(0x1C1D20);
            int[] colors = { b.Paint(0xC9383A), b.Paint(0xE9862E), b.Paint(0xE9C23A), b.Paint(0x4F9A4A), b.Paint(0x3F6FB5) };
            b.At(GATE_X, b.Height(GATE_X, 358f), 361f, 0f, () =>
            {
                b.Box(0f, -2f, 4f, 15.4f, 15f, 7f, black);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Box(side * 13.2f, -2f, 2f, 11f, 18f, 5f, concrete);
                    b.Beam(new V3(side * 17f, 6f, 0f), new V3(side * 22f, 3f, -15f), 1.4f, 14f, concrete);
                }
                b.Box(0f, 9.4f, 2f, 17f, 7.6f, 5f, concrete);
                for (int i = 0; i < 5; i++)
                    b.Arch(0f, 2f, -0.6f - i * 0.05f, 11.6f - i * 0.8f, 11.6f - i * 0.8f, 0.8f, 0.5f, colors[i], 0f, 20, false);
                b.Arch(0f, 1.6f, -0.5f, 6.6f, 7.2f, 1.2f, 0.9f, concrete, 0f, 18, false);
            });
        }

        /// <summary>
        /// The round temple at the pond, between two rows of columns
        /// </summary>
        private static void PalaceOfArts(CityBuilder b, float x, float z)
        {
            int rose = b.Stone(0xD3A88A), trim = b.Paint(0xE3C4A4), dome = b.Paint(0xC98A62), water = b.Paint(0x6F9FAA), stone = b.Stone(0xC3BAA8);
            b.OnGround(x + 30f, z, 0f, () => b.At(0f, 4.3f - b.Height(x + 30f, z), 0f, 0f, () => b.Cylinder(0f, -0.1f, 0f, 1f, 0.1f, water, 6, false)));
            b.At(x + 30f, 0f, z, 0f, () =>
            {
                // The water is an oval
                const int SIDES = 24;
                V3 On(int i) => new V3(CityMath.Sin(i * 360f / SIDES) * 19f, 4.4f, CityMath.Cos(i * 360f / SIDES) * 13.4f);
                for (int i = 0; i < SIDES; i++)
                {
                    b.Panel(new V3(0f, 4.4f, 0f), On(i), On(i + 1), new V3(0f, 4.4f, 0f), water);
                    V3 middle = V3.Lerp(On(i), On(i + 1), 0.5f);
                    b.Box(middle.X, 3.4f, middle.Z, 4.8f, 2.1f, 0.9f, stone, -1, CityBuilder.Direction(On(i).X, On(i).Z, On(i + 1).X, On(i + 1).Z) + 90f);
                }
            });
            b.Reserve(x + 30f, z, 42f, 30f);
            b.Landmark(x, z, 90f, 26f, 26f, () =>
            {
                b.Cylinder(0f, -1f, 0f, 12.6f, 1.3f, rose, 24);
                for (int i = 0; i < 8; i++)
                {
                    float a = i * 45f + 22.5f;
                    b.At(0f, 0f, 0f, a, () =>
                    {
                        b.Box(0f, 0.3f, -9.6f, 3.4f, 13f, 2.8f, rose);
                        foreach (float side in new[] { -1.4f, 1.4f })
                            b.Cylinder(side, 0.3f, -11.5f, 0.55f, 11f, trim, 10);
                        b.Box(0f, 11.3f, -11.4f, 4.6f, 1f, 1.8f, trim, -1, 0f, false);
                    });
                    b.At(0f, 0f, 0f, i * 45f, () => b.Arch(0f, 8f, -9.4f, 2.7f, 2.9f, 0.8f, 2f, trim, 0f, 10, false));
                }
                b.Round(0f, 13f, 0f, 16, rose, true, 11.4f, 0f, 11.4f, 4f, 10.2f, 4.4f);
                b.Round(0f, 13f, 0f, 16, trim, false, 11.9f, 2.9f, 11.9f, 3.7f);
                b.Round(0f, 17f, 0f, 20, dome, true, 9.8f, 0f, 9.2f, 2.8f, 7.2f, 5.4f, 4.2f, 7.2f, 0f, 8f);
            });
            foreach (float side in new[] { -1f, 1f })
                for (int i = 0; i < 5; i++)
                {
                    float a = -90f + side * (52f + i * 11f), r = 27f;
                    float cx = x + 8f + CityMath.Sin(a) * r, cz = z + CityMath.Cos(a) * r;
                    b.OnGround(cx, cz, a, () =>
                    {
                        foreach (float row in new[] { -1.7f, 1.7f })
                            foreach (float along in new[] { -1.7f, 1.7f })
                                b.Cylinder(along, -0.5f, row, 0.5f, 9f, trim, 10);
                        b.Box(0f, 8.5f, 0f, 5.6f, 1.6f, 5f, rose, trim);
                    });
                    b.Reserve(cx, cz, 5f, 5f, a);
                }
        }

        private static void CoitTower(CityBuilder b, float x, float z)
        {
            int white = b.Concrete(0xE6E0D0), dark = b.Paint(0x4A4A46);
            b.Landmark(x, z, 180f, 15f, 15f, () =>
            {
                b.Box(0f, -1f, 0f, 13f, 6f, 13f, white);
                b.Cylinder(0f, 5f, 0f, 4.6f, 34f, white, 20);
                for (int i = 0; i < 20; i++)
                    b.Box(CityMath.Sin(i * 18f) * 4.6f, 5f, CityMath.Cos(i * 18f) * 4.6f, 0.5f, 33f, 0.5f, white, -1, i * 18f, false);
                for (int i = 0; i < 10; i++)
                    b.At(0f, 0f, 0f, i * 36f, () =>
                    {
                        b.Box(0f, 39f, -4f, 1f, 5f, 1f, white);
                        b.Arch(0f, 42.4f, -4.1f, 1.1f, 1.1f, 0.5f, 0.8f, white, 0f, 8, false);
                    });
                b.Cylinder(0f, 39f, 0f, 3.2f, 5f, dark, 16);
                b.Cylinder(0f, 44f, 0f, 4.8f, 1.4f, white, 20);
                b.Cylinder(0f, 45.4f, 0f, 3.6f, 3f, white, 16);
                b.Slab(0f, 0f, -6.5f, 2.4f, 3.4f, 0.1f, dark);
            });
        }

        /// <summary>
        /// The street with eight sharp turns between its flowers
        /// </summary>
        private static void Lombard(CityBuilder b)
        {
            int brick = b.Brick(0xA65A42, 0xC4A890), hedge = b.Paint(0x4F8040), stone = b.Stone(0xCFC7B6);
            var spots = new float[34];
            for (int i = 0; i < 17; i++)
            {
                spots[i * 2] = 18f + i * 2.25f;
                spots[i * 2 + 1] = 100f + 8.5f * CityMath.Sin(i * 90f);
            }
            b.Road(5.6f, null, brick, -1, spots);
            int[] flowers = { b.Paint(0xD9688A), b.Paint(0xE0A0C0), b.Paint(0xF0C84B), b.Paint(0xB56FC0), b.Paint(0xE8553F) };
            // Flowers in each of the turns
            for (int i = 0; i < 8; i++)
            {
                float x = 20.25f + i * 4.5f, side = i % 2 == 0 ? -1f : 1f;
                for (int row = 0; row < 5; row++)
                {
                    float z = 100f + side * (9.6f - row * 1.9f), wide = 4f - row * 0.62f;
                    b.OnGround(x, z, 0f, () =>
                    {
                        b.Box(0f, -0.8f, 0f, wide, 1.35f, 1.9f, hedge);
                        foreach (float along in new[] { -0.32f, 0f, 0.32f })
                            b.Box(along * wide, 0.5f, 0.3f * side, wide * 0.24f, 0.3f, 1.2f, b.Random.Pick(flowers), -1, 0f, false);
                    });
                }
            }
            foreach (float side in new[] { -13f, 13f })
                for (int i = 0; i < 9; i++)
                    b.OnGround(20f + i * 4f, 100f + side, 0f, () =>
                    {
                        b.Box(0f, -2.6f, 0f, 4.1f, 2.9f, 1.8f, stone);
                        b.Box(0f, 0.3f, side * 0.06f, 4f, 0.9f, 0.7f, hedge);
                    });
        }

        /// <summary>
        /// The Transamerica Pyramid with its two wings
        /// </summary>
        private static void Pyramid(CityBuilder b, float x, float z)
        {
            int wall = b.Windows(0xE9E5DA, 0x4A5A62), white = b.Paint(0xEDEAE0), dark = b.Paint(0x35424A);
            b.Landmark(x, z, 0f, 27f, 27f, () =>
            {
                b.Hall(0f, -1f, 0f, 24f, 9f, 24f, wall, white);
                b.Taper(0f, 8f, 0f, 24f, 24f, 92f, 4.6f, 4.6f, wall, white);
                b.Taper(0f, 100f, 0f, 4.6f, 4.6f, 26f, 0.3f, 0.3f, white, -1, 0f, false);
                foreach (float side in new[] { -1f, 1f })
                    b.Taper(side * 6.6f, 58f, 0f, 3f, 5f, 44f, 2.2f, 2.6f, white, -1, 0f, true, -side * 4.2f);
                for (int face = 0; face < 4; face++)
                    b.At(0f, 0f, 0f, face * 90f, () =>
                    {
                        for (float y = 11f; y < 97f; y += 3.6f)
                        {
                            float half = CityMath.Lerp(12f, 2.3f, (y - 8f) / 92f);
                            b.Slab(0f, y, -half, half * 1.8f, 1.5f, 0.14f, dark, false, false);
                        }
                    });
            });
        }

        private static void FerryBuilding(CityBuilder b, float x, float z)
        {
            int wall = b.Stone(0xCFC6B2), trim = b.Paint(0xE3DCCB), dark = b.Paint(0x3A3A38), roof = b.Paint(0x77736C);
            b.Landmark(x, z, 90f, 66f, 15f, () =>
            {
                b.Hall(0f, -1f, 1f, 64f, 10f, 12f, wall, roof);
                for (int i = -10; i <= 10; i++)
                    if (i != 0)
                    {
                        b.Arch(i * 3f, 3.6f, -5.1f, 1.2f, 1.2f, 0.35f, 0.3f, trim, 0f, 8, false);
                        b.Slab(i * 3f + 1.5f, 0f, -5f, 0.5f, 8f, 0.25f, trim);
                    }
                b.Slab(0f, 7.6f, -5f, 64.4f, 0.9f, 0.6f, trim, false);
                b.Box(0f, 9f, 0f, 8f, 22f, 8f, wall, trim);
                for (int face = 0; face < 4; face++)
                    b.At(0f, 0f, 0f, face * 90f, () =>
                    {
                        b.Disc(0f, 26f, -4.06f, 3f, dark, 24);
                        b.Disc(0f, 26f, -4.12f, 2.7f, trim, 24);
                        b.Slab(0f, 26f, -4.14f, 0.24f, 2.1f, 0.05f, dark);
                        b.Slab(0.7f, 25.9f, -4.14f, 1.5f, 0.24f, 0.05f, dark);
                        b.Slab(0f, 12f, -4f, 1.4f, 9f, 0.1f, dark);
                    });
                float y = 31f;
                foreach (float size in new[] { 6.4f, 4.8f, 3.4f })
                {
                    b.Box(0f, y, 0f, size, 4.4f, size, trim);
                    b.Box(0f, y + 4f, 0f, size + 0.8f, 0.5f, size + 0.8f, wall, -1, 0f, false);
                    y += 4.4f;
                }
                b.Dome(0f, y, 0f, 1.7f, 2f, trim, 10, false);
                b.Cylinder(0f, y + 1.8f, 0f, 0.12f, 6f, dark, 6, false);
                b.Sign("PORT OF SAN FRANCISCO", 0f, 9.8f, -4.6f, 0f, 1.5f, b.Paint(0xC2482F), 0.12f);
            });
        }

        /// <summary>
        /// Seven wooden houses in a row, each in its own color
        /// </summary>
        private static void Ladies(CityBuilder b)
        {
            int white = b.Paint(0xF0EDE4), dark = b.Paint(0x3A4046), gold = b.Paint(0xD9A93A), roof = b.RoofTiles(0x59585A);
            int[] colors = { 0xA9C4D6, 0xE6D9A8, 0xD9A9A0, 0xB5CCA6, 0xEDE3D0, 0xC6B4D8, 0xE3B58C };
            for (int i = 0; i < 6; i++)
            {
                float x = -87f + i * 6.9f * 1.2f;
                int wall = b.Planks(colors[i]), accent = b.Paint(new[] { 0x3E5F7A, 0x8A5A34, 0x7A3A44, 0x3F6A4A, 0xB5654A, 0x5A4A7A }[i]);
                b.Landmark(x, -112f, 180f, 8f, 17f, () =>
                {
                    b.Hall(0f, -1f, 1f, 7.9f, 11f, 13f, wall, roof);
                    b.Gable(0f, 10f, 1f, 8.3f, 13.4f, 4.6f, roof, wall);
                    // The bay window goes over two floors
                    b.Taper(-1.7f, 0f, -6.2f, 3.6f, 1.8f, 8.6f, 3.6f, 1.8f, wall);
                    foreach (float y in new[] { 1.4f, 5f })
                    {
                        foreach (float side in new[] { -1f, 1f })
                            b.Slab(-1.7f + side * 0.8f, y, -7.1f, 1.1f, 2.2f, 0.08f, dark);
                        b.Slab(-1.7f, y + 2.4f, -7.1f, 3.9f, 0.3f, 0.3f, white);
                        b.Slab(-1.7f, y - 0.5f, -7.1f, 3.9f, 0.25f, 0.25f, accent);
                    }
                    b.Taper(-1.7f, 8.6f, -6.2f, 4.1f, 2.2f, 0.8f, 3f, 1f, white, -1, 0f, false);
                    b.Slab(2f, 5f, -5.5f, 1.1f, 2f, 0.1f, dark);
                    b.Slab(0f, 9.8f, -5.5f, 8.2f, 0.4f, 0.3f, accent, false);
                    b.Disc(0f, 11.8f, -5.76f, 0.9f, gold, 12);
                    b.Disc(0f, 11.8f, -5.8f, 0.7f, dark, 12);
                    foreach (float side in new[] { -1f, 1f })
                    {
                        b.Beam(new V3(side * 4.3f, 10f, -5.9f), new V3(0f, 14.8f, -5.9f), 0.35f, 0.3f, white, false);
                        b.Box(2f + side * 1f, 0f, -6.7f, 0.2f, 3.2f, 0.2f, white, -1, 0f, false);
                    }
                    b.Box(2f, 3.2f, -6.2f, 2.8f, 0.3f, 1.8f, white, -1, 0f, false);
                });
            }
        }

        private static void ChinaGate(CityBuilder b, float x, float z)
        {
            int green = b.RoofTiles(0x3F8068), red = b.Paint(0xB3281F), gold = b.Paint(0xE0AE3A), stone = b.Stone(0xCFC7B6);
            b.OnGround(x, z, 0f, () =>
            {
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Box(side * 8.4f, -1f, 0f, 2f, 8f, 2.4f, stone);
                    b.Box(side * 12f, -1f, 0f, 1.4f, 5.4f, 2f, stone);
                    b.At(side * 10.6f, 4.6f, 0f, 0f, () => b.TempleRoof(0f, 6f, 4f, 2f, green, gold, 0.6f));
                }
                b.Box(0f, 5.6f, 0f, 18f, 1.5f, 1f, red);
                b.At(0f, 7.6f, 0f, 0f, () => b.TempleRoof(0f, 21f, 5f, 3.2f, green, gold, 0.62f));
                foreach (float face in new[] { 0f, 180f })
                    b.At(0f, 0f, 0f, face, () => b.Sign("CHINATOWN", 0f, 5.9f, -0.54f, 0f, 0.9f, gold, 0.06f));
            });
            foreach (float side in new[] { -1f, 1f })
                b.Reserve(x + side * 10.4f, z, 5f, 4f);
        }

        private static void SutroTower(CityBuilder b, float x, float z)
        {
            int red = b.Paint(0xC2482F), white = b.Paint(0xEDEAE0);
            b.OnGround(x, z, 0f, () =>
            {
                float Reach(float t) => t < 0.55f ? CityMath.Lerp(10f, 4f, t / 0.55f) : CityMath.Lerp(4f, 5f, (t - 0.55f) / 0.45f);
                V3 On(int leg, float t) => new V3(CityMath.Sin(leg * 120f) * Reach(t), -1f + t * 78f, CityMath.Cos(leg * 120f) * Reach(t));
                for (int leg = 0; leg < 3; leg++)
                {
                    for (int i = 0; i < 8; i++)
                        b.Beam(On(leg, i / 8f), On(leg, (i + 1) / 8f), 1.5f - i * 0.08f, 1.5f - i * 0.08f, i % 2 == 0 ? red : white, i < 5);
                    foreach (float t in new[] { 0.2f, 0.4f, 0.55f, 0.75f, 1f })
                        b.Beam(On(leg, t), On((leg + 1) % 3, t), 1f, 1.4f, red, false);
                    V3 top = On(leg, 1f);
                    b.Cylinder(top.X, top.Y, top.Z, 0.35f, 15f, white, 6, false);
                }
            });
            b.Reserve(x, z, 24f, 24f);
        }

        private static void Ballpark(CityBuilder b, float x, float z)
        {
            int concrete = b.Concrete(0xC9C2B4), brick = b.Brick(0xA65A42, 0xD0BEA6), green = b.Paint(0x2F5A4A), grass = b.Grass(0x5F9440, 0x4F8436), dirt = b.Dirt(0xA9744E, 0x97653F);
            b.Stadium(x, z, 45f, 90f, 74f, green, brick, grass);
            b.RoundPlaza(x, z, 11f, dirt);
            b.OnGround(x + 36f, z + 36f, 45f, () =>
            {
                b.Box(-9f, -1f, 0f, 1f, 16f, 1f, concrete);
                b.Box(9f, -1f, 0f, 1f, 16f, 1f, concrete);
                b.Box(0f, 7f, 0f, 20f, 9f, 1.2f, green);
                b.Sign("GIANTS", 0f, 11.6f, -0.66f, 0f, 2.6f, b.Paint(0xE87A2C), 0.08f);
                b.Sign("PLAY BALL", 0f, 8.4f, -0.66f, 0f, 1.4f, b.Paint(0xF0EDE4), 0.08f);
            });
            b.Reserve(x + 36f, z + 36f, 22f, 5f, 45f);
        }

        /// <summary>
        /// The prison on its island
        /// </summary>
        private static void Alcatraz(CityBuilder b)
        {
            int wall = b.Concrete(0xCFC6B0), dark = b.Paint(0x3A3A38), white = b.Paint(0xEDEAE0), rust = b.Paint(0x8A5A44);
            b.Landmark(ROCK_X + 2f, ROCK_Z, 0f, 48f, 17f, () =>
            {
                b.Hall(0f, -1f, 0f, 46f, 12f, 15f, wall);
                foreach (float face in new[] { 0f, 180f })
                    b.At(0f, 0f, 0f, face, () =>
                    {
                        for (float along = -20.6f; along < 21f; along += 2.9f)
                            for (int bar = 0; bar < 2; bar++)
                                b.Slab(along + bar * 0.9f, 4.2f, -7.5f, 0.5f, 5f, 0.08f, dark);
                        b.Slab(0f, 9.8f, -7.5f, 46.4f, 0.7f, 0.4f, white, false);
                    });
            });
            b.OnGround(ROCK_X - 31f, ROCK_Z - 2f, 0f, () =>
            {
                b.Taper(0f, -1f, 0f, 4f, 4f, 18f, 2.4f, 2.4f, white);
                b.Cylinder(0f, 17f, 0f, 1.5f, 0.3f, dark, 10, false);
                b.Cylinder(0f, 17.3f, 0f, 0.9f, 1.8f, b.Paint(0xE9D9A0), 8, false);
                b.Dome(0f, 19.1f, 0f, 1.1f, 0.9f, dark, 8, false);
            });
            b.OnGround(ROCK_X + 34f, ROCK_Z + 4f, 0f, () =>
            {
                foreach (float side in new[] { -2f, 2f })
                    foreach (float end in new[] { -2f, 2f })
                        b.Beam(new V3(side * 1.3f, -1f, end * 1.3f), new V3(side, 12f, end), 0.4f, 0.4f, rust);
                b.Cylinder(0f, 12f, 0f, 3.2f, 5f, wall, 14);
                b.Round(0f, 17f, 0f, 14, rust, false, 3.4f, 0f, 0f, 1.6f);
            });
            b.Reserve(ROCK_X + 34f, ROCK_Z + 4f, 7f, 7f);
            b.Slipway(ROCK_X + 10f, ROCK_Z - 15f, ROCK_X + 10f, ROCK_Z - 34f, 7f, b.Stone(0xC3BAA8));
        }

        private static void Conservatory(CityBuilder b, float x, float z, int white)
        {
            int glass = b.Glass(0xDDE8E8, 0xF2F4F2), floor = b.Stone(0xC3BAA8);
            b.Landmark(x, z, 180f, 48f, 15f, () =>
            {
                b.Box(0f, -1f, 0f, 47f, 1.3f, 13f, floor);
                b.Hall(0f, -1f, 0f, 14f, 8f, 12f, glass, white);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Hall(side * 15.2f, -1f, 0f, 16f, 5.6f, 8f, glass, white);
                    b.Gable(side * 15.2f, 4.6f, 0f, 16.4f, 8.6f, 2.4f, glass, white, 0f);
                    b.Dome(side * 22f, 4.6f, 0f, 3.6f, 3.6f, glass, 14, false);
                }
                b.Cylinder(0f, 7f, 0f, 6f, 1.6f, white, 16);
                b.Dome(0f, 8.6f, 0f, 6.2f, 6f, glass, 18);
                b.Cylinder(0f, 14.4f, 0f, 0.5f, 1.6f, white, 8, false);
            });
        }

        private static void SeaLions(CityBuilder b, float x, float z, int planks)
        {
            int fur = b.Paint(0x5A4638), pale = b.Paint(0x7A604A);
            for (int raft = 0; raft < 4; raft++)
            {
                float rx = x + (raft % 2 == 0 ? -3.4f : 3.4f), rz = z + (raft < 2 ? -6f : 4f);
                b.At(rx, 0f, rz, 0f, () =>
                {
                    b.Box(0f, -0.4f, 0f, 5.4f, 0.8f, 7f, planks);
                    for (int i = 0; i < 4; i++)
                        b.At(-1.4f + i % 2 * 2.6f, 0.4f, -2f + i / 2 * 3.4f, b.Random.Range(0f, 360f), () =>
                        {
                            b.Beam(new V3(0f, 0.2f, 1.1f), new V3(0f, 0.35f, -0.4f), 0.7f, 0.5f, i % 2 == 0 ? fur : pale, false);
                            b.Beam(new V3(0f, 0.3f, -0.3f), new V3(0f, 1.1f, -0.8f), 0.5f, 0.45f, i % 2 == 0 ? fur : pale, false);
                            b.Box(0f, 1f, -1f, 0.34f, 0.3f, 0.6f, fur, -1, 0f, false);
                        });
                });
            }
        }

        /// <summary>
        /// The sign of the wharf with its crab
        /// </summary>
        private static void Crab(CityBuilder b, float x, float z)
        {
            int red = b.Paint(0xD8402F), blue = b.Paint(0x2F5E8A), white = b.Paint(0xF0EDE4), wood = b.Planks(0x6B5238);
            b.OnGround(x, z, 0f, () =>
            {
                b.Cylinder(0f, -0.5f, 0f, 0.35f, 6f, wood, 8);
                b.Cylinder(0f, 4.4f, -0.2f, 0f, 0f, white, 6, false);
                b.Disc(0f, 7.6f, -0.4f, 3f, blue, 24);
                b.Disc(0f, 7.6f, -0.45f, 2.6f, white, 24);
                b.At(0f, 0f, 0f, 180f, () => b.Disc(0f, 7.6f, 0.35f, 3f, blue, 24));
                b.Box(0f, 7.2f, -0.55f, 2f, 1.1f, 0.1f, red, -1, 0f, false);
                foreach (float side in new[] { -1f, 1f })
                {
                    for (int leg = 0; leg < 3; leg++)
                        b.Beam(new V3(side * 0.8f, 7.5f, -0.55f), new V3(side * (1.9f - leg * 0.15f), 6.4f + leg * 0.5f, -0.55f), 0.14f, 0.1f, red, false);
                    b.Beam(new V3(side * 0.9f, 8f, -0.55f), new V3(side * 1.6f, 9f, -0.55f), 0.24f, 0.1f, red, false);
                    b.Box(side * 1.5f, 8.9f, -0.55f, 0.6f, 0.5f, 0.1f, red, -1, 0f, false);
                }
                b.Sign("WHARF", 0f, 3.6f, -0.45f, 0f, 1f, red, 0.1f);
            });
            b.Reserve(x, z, 4f, 4f);
        }

        private static void CableCar(CityBuilder b, float x, float z, float yaw)
        {
            int red = b.Paint(0x8A2A24), cream = b.Paint(0xE9DDBE), wood = b.Planks(0x8A5A34), dark = b.Paint(0x35302C), pane = b.Paint(0x59707A), rail = b.Paint(0x7E8688);
            b.AlongGround(x, z, yaw, () =>
            {
                b.Box(0f, 0.35f, 0f, 2.3f, 0.35f, 8.4f, dark);
                b.Box(0f, 0.7f, 1.8f, 2.3f, 0.9f, 4.4f, red);
                b.Box(0f, 1.6f, 1.8f, 2.2f, 1.1f, 4.3f, pane);
                b.Box(0f, 0.7f, -2f, 0.9f, 0.9f, 3f, wood);
                foreach (float side in new[] { -1f, 1f })
                {
                    foreach (float end in new[] { -4f, -2.2f, -0.4f, 1f, 2.4f, 3.9f })
                        b.Box(side * 1.08f, 0.7f, end, 0.12f, 2.1f, 0.12f, cream, -1, 0f, false);
                    b.Box(side * 0.72f, 0f, 0f, 0.1f, 0.06f, 26f, rail, -1, 0f, false);
                }
                b.Box(0f, 2.8f, 0f, 2.5f, 0.25f, 8.6f, cream);
                b.Box(0f, 3.05f, 0f, 1.4f, 0.35f, 7.4f, red, -1, 0f, false);
                foreach (float end in new[] { -4.1f, 4.1f })
                    b.Box(0f, 0.7f, end, 2.2f, 0.9f, 0.14f, red);
            });
            b.Reserve(x, z, 3f, 10f, yaw);
        }
    }
}

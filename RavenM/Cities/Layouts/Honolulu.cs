using System;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Honolulu between green mountains and the sea: Pearl Harbor and the old town in the west, the beach of Waikiki behind its
    /// canal, and the crater of Diamond Head in the east, which has one way in and a path up to its edge.
    /// </summary>
    public static class Honolulu
    {
        private static readonly float[] CANAL = { -136f, -260f, -122f, -150f, -116f, -50f, -94f, -4f, -40f, 10f, 80f, 20f, 200f, 26f, 212f, 26f };

        private const float HALF = 11f, HEAD_X = 268f, HEAD_Z = -152f, BOWL_X = 10f, BOWL_Z = 222f, PEARL = -248f;

        private static float Away(float x, float z, float cx, float cz) => (float)Math.Sqrt((x - cx) * (x - cx) + (z - cz) * (z - cz));

        // The sea is south of this line, and west of Pearl Harbor's quay.
        private static float Shore(float x) => -165f + 42f * CityMath.Smooth(-136f, -152f, x) - 100f * CityMath.Smooth(165f, 250f, x) + 4f * CityMath.Sin(x * 3f) * CityMath.Smooth(-100f, -60f, x);

        private static float Beach(float x) => CityMath.Smooth(-112f, -98f, x);

        private static float Head(float x, float z)
        {
            float r = Away(x, z, HEAD_X, HEAD_Z), wall = r < 57f ? CityMath.Smooth(34f, 57f, r) : 1f - CityMath.Smooth(57f, 92f, r);
            float gap = CityMath.DistanceToLine(x, z, HEAD_X, HEAD_Z, 196f, -80f, out _);
            // The floor of the crater is a little higher than the town
            float floor = 4f * (1f - CityMath.Smooth(57f, 92f, r));
            return CityMath.Lerp(floor, Math.Max(floor, 36f * wall * (1f + 0.14f * CityMath.Sin(x * 2f))), CityMath.Smooth(7f, 22f, gap));
        }

        private static float Bowl(float x, float z)
        {
            float r = Away(x, z, BOWL_X, BOWL_Z), gap = CityMath.DistanceToLine(x, z, BOWL_X, BOWL_Z, BOWL_X, 110f, out float t);
            float hill = r < 42f ? 17f + 7f * CityMath.Smooth(32f, 42f, r) : 24f * (1f - CityMath.Smooth(42f, 76f, r));
            return CityMath.Lerp(Math.Min(hill, 17f * (1f - CityMath.Smooth(34f, 92f, r))), hill, CityMath.Smooth(7f, 16f, gap));
        }

        private static float Mountain(float x, float z) => CityMath.Smooth(262f, 384f, z + 12f * CityMath.Sin(x * 2.2f)) * (1f - 0.5f * CityMath.Smooth(-200f, -300f, x));

        public static CityMap Build()
        {
            var b = new CityBuilder("honolulu", "Honolulu", 1959);
            b.Grows(CityTree.Palm, CityTree.Palm, CityTree.FanPalm);
            b.Grows(CityTree.Round, CityTree.Round, CityTree.Flame, CityTree.Banyan);
            b.Grows(CityTree.Bush, CityTree.Bush, CityTree.Fern, CityTree.Banana);
            b.Meadow = new CityMeadow { Height = 0.4f, Plants = new[] { CityTree.Fern, CityTree.Bush, CityTree.Agave }, Planted = 0.4f, Flowers = new[] { 0xE85A78, 0xF2C84B, 0xF7F2E6 }, Blooming = 0.2f };
            int stone = b.Stone(0xB9AF9C), paving = b.Paving(0xC4BBA9), asphalt = b.Asphalt, grass = b.Grass(0x6FA046, 0x578737), jungle = b.Grass(0x4F8A3C, 0x3F7434), dry = b.Grass(0xA39A5A, 0x8A8048), cliff = b.Dirt(0x8C7355, 0x715C44), sand = b.Sand(0xEAD9AE, 0xDCC796), bed = b.Sand(0xC9B88C, 0xB0A27C);
            int white = b.Paint(0xF2EFE6), pink = b.Plaster(0xE9A0A4), coral = b.Stone(0xDCCDAA);
            var canal = new CityRiver(CANAL, 3);
            b.Landscape((x, z) =>
            {
                float shore = z - Shore(x), beach = Beach(x);
                float slope = shore < 0f ? CityMath.Lerp(0f, -9f, CityMath.Smooth(0f, -62f, shore)) : CityMath.Lerp(0f, 5f, CityMath.Clamp(shore / 40f, 0f, 1f));
                float wall = CityMath.Lerp(-9f, 5f, CityMath.Smooth(-2f, 1.5f, shore));
                float land = CityMath.Lerp(wall, slope, beach);
                land = CityMath.Lerp(land, Math.Max(land, 5f), 1f - CityMath.Smooth(70f, 92f, Away(x, z, HEAD_X, HEAD_Z)));
                land += Head(x, z) * CityMath.Smooth(-6f, 22f, shore) + Bowl(x, z);
                land += Mountain(x, z) * (30f + 62f * CityMath.Fractal(x / 60f, z / 110f, 7, 4));
                // Pearl Harbor
                land = CityMath.Lerp(-9f, land, Math.Max(CityMath.Smooth(PEARL - 3f, PEARL, x), CityMath.Smooth(92f, 110f, z)));
                return CityMath.Lerp(Math.Min(land, -3f), land, CityBuilder.Bank(canal, x, z, HALF));
            }, paving);
            bool InPark(float x, float z) => x > 196f && z > -76f && z < 8f && x < 300f;
            bool OnLawn(float x, float z) => x > -226f && x < -140f && z > 2f && z < 42f;
            b.Cover(sand, (x, z, h) => Beach(x) > 0.5f && z - Shore(x) < 38f && Head(x, z) < 2f);
            b.Cover(bed, (x, z, h) => h < 0.2f);
            b.Cover(grass, (x, z, h) => InPark(x, z) || OnLawn(x, z) || Bowl(x, z) > 2f || Away(x, z, HEAD_X, HEAD_Z) < 45f);
            b.Cover(grass, (x, z, h) => h > 1f && (z > 242f || x < -238f && z > 96f || x > 300f && z < 54f && z > -80f));
            b.Cover(dry, (x, z, h) => h > 4.4f && x > 192f && z < -76f);
            b.Cover(dry, (x, z, h) => Away(x, z, HEAD_X, HEAD_Z) > 33f && Head(x, z) > 3f);
            b.Cover(cliff, (x, z, h) => Head(x, z) > 20f && CityMath.Fractal(x / 14f, z / 14f, 9, 3) > 0.52f);
            b.Cover(jungle, (x, z, h) => Mountain(x, z) > 0.03f);
            b.Cover(cliff, (x, z, h) => Mountain(x, z) > 0.5f && CityMath.Fractal(x / 20f, z / 20f, 5, 3) > 0.62f);
            b.Wild = (x, z) => Mountain(x, z) > 0.06f || Head(x, z) > 6f;
            b.NoHouses = (x, z) => z - Shore(x) < 46f || x < PEARL + 12f || Head(x, z) > 2f || Away(x, z, HEAD_X, HEAD_Z) < 92f || Bowl(x, z) > 1f || Mountain(x, z) > 0.05f || canal.Distance(x, z) < HALF + 5f || InPark(x, z) || OnLawn(x, z) || x < -214f && z < 46f && z > -60f;

            string[] signs = { "ALOHA", "SURF", "POKE", "SHAVE ICE", "HOTEL", "TIKI BAR", "LEI", "UKULELE", "DINER", "HULA", "SUSHI", "COFFEE" };
            int[] shops = { b.Shops(0x4A3A34, 0xE8604A), b.Shops(0xD9CDB4, 0x2FA3A0), b.Shops(0x3A5A66, 0xF2C84B), b.Shops(0x6B4A34, 0x4FA05A) };
            int[] roofs = { b.Concrete(0xC4BEB0), b.Paint(0xB9B2A4) };
            var home = new CityStyle
            {
                Walls = new[] { b.Planks(0xCFE0DC), b.Planks(0xE9DDB8), b.Planks(0xB5D0B0), b.Plaster(0xF0E6D2), b.Planks(0xE3B7A0) }, Shops = shops, Signs = signs, Roof = CityRoof.Hip, Roofs = new[] { b.RoofTiles(0x6B5F55), b.RoofTiles(0x4F6A5C), b.RoofTiles(0x9C5A40) }, Trim = white,
                Accents = new[] { white, b.Paint(0x3F7A74) }, Inside = b.Plaster(0xF0E8D6), Window = CityWindow.Shutters, MinFloors = 1, MaxFloors = 3, MinWidth = 11f, MaxWidth = 16f, Sidewalk = 4f, Behind = 0.7f, Alleys = 0.45f, Tables = 0.3f,
            };
            var hotel = new CityStyle
            {
                Walls = new[] { b.Plaster(0xF2ECDE), b.Plaster(0xE9D6BC), b.Windows(0xEFE9DA), b.Plaster(0xDCE4DE), b.Glass(0x7FB4BE, 0xE6EAE6) }, Shops = shops, Signs = signs, Roofs = roofs, Trim = white, Accents = new[] { white, b.Paint(0x6FA8A4) },
                Inside = b.Plaster(0xF0E8D6), Window = CityWindow.Balconies, MinFloors = 7, MaxFloors = 16, MinWidth = 15f, MaxWidth = 22f, Sidewalk = 5f, Behind = 0.4f, Others = new[] { home }, Mix = 0.15f, Coolers = 0.2f,
            };
            var town = new CityStyle
            {
                Walls = new[] { b.Plaster(0xEFE6D2), b.Plaster(0xD9CDB4), b.Brick(0xB5806A, 0xE0D2BC), b.Plaster(0xCFDAD2), b.Plaster(0xE9C9A4) }, Shops = shops, Signs = signs, Roofs = roofs, Trim = white, Accents = new[] { white, b.Paint(0x4F7A74) },
                Inside = b.Plaster(0xF0E8D6), Window = CityWindow.Balconies, MinFloors = 2, MaxFloors = 6, MinWidth = 12f, MaxWidth = 19f, Sidewalk = 4.5f, Behind = 0.7f, Coolers = 0.35f, Tables = 0.3f, Others = new[] { hotel, home }, Mix = 0.25f,
            };
            b.Horizon(jungle, home, 0.02f);
            b.NoDistantHouses = (x, z) => z < 100f || z > 250f;

            CityRoad Way(float width, CityStyle style, params float[] spots) => b.Road(width, style, asphalt, paving, spots);
            // Waikiki, between the canal and the beach
            var kalakaua = Way(16f, hotel, -96f, -62f, -78f, -92f, -40f, -96f, 120f, -96f, 184f, -92f);
            Way(14f, hotel, -96f, -62f, -40f, -58f, 120f, -54f, 190f, -50f);
            Way(13f, hotel, -82f, -38f, -38f, -18f, 80f, -6f, 190f, 0f);
            foreach (float x in new[] { -40f, 12f, 66f, 120f })
                Way(13f, hotel, x, -96f, x, x < 0f ? -18f : x < 50f ? -12f : x < 100f ? -7f : -4f);
            Way(14f, hotel, 184f, -92f, 190f, -50f, 190f, 0f);
            Way(13f, null, 190f, 0f, 236f, 14f, 240f, 60f);
            // The town north of the canal
            Way(15f, town, -228f, 50f, -75f, 50f, 110f, 54f, 240f, 60f, 340f, 62f);
            Way(13f, town, -228f, 110f, -75f, 110f, 175f, 112f, 242f, 118f, 340f, 118f);
            Way(13f, town, -228f, 172f, -80f, 172f);
            Way(13f, town, 100f, 172f, 175f, 174f, 242f, 176f, 340f, 176f);
            Way(13f, home, -228f, 232f, -80f, 232f);
            Way(13f, home, 104f, 232f, 242f, 234f, 340f, 234f);
            foreach (float x in new[] { -228f, -180f, -130f })
                Way(13f, town, x, x < -200f ? 50f : -16f, x, 238f);
            Way(13f, town, -75f, 50f, -75f, 110f, -80f, 172f, -80f, 232f);
            Way(13f, town, -10f, 51f, -10f, 111f);
            Way(13f, town, 50f, 53f, 50f, 111f);
            Way(13f, town, 110f, 54f, 108f, 112f, 102f, 172f, 104f, 232f);
            Way(13f, town, 175f, 57f, 175f, 174f, 172f, 233f);
            Way(13f, town, 240f, 60f, 242f, 234f);
            // Downtown
            Way(16f, town, -218f, -66f, -180f, -66f, -140f, -64f);
            Way(13f, town, -218f, -16f, -180f, -16f, -130f, -14f);
            Way(13f, null, -228f, 50f, -218f, -16f, -218f, -66f);
            Way(13f, town, -180f, -16f, -180f, -66f);
            Way(13f, town, -130f, -14f, -140f, -64f);
            b.Road(11f, null, asphalt, paving, 10f, 110f, 10f, 196f);
            b.RoundPlaza(BOWL_X, BOWL_Z, 15f, coral);
            // Into the crater, and the path to its edge
            b.Road(10f, null, asphalt, paving, 190f, -72f, 220f, -106f, 246f, -131f, 258f, -142f);
            b.RoundPlaza(HEAD_X, HEAD_Z, 17f, b.Dirt(0xB59C74, 0x9E8660));
            var path = new float[36];
            for (int i = 0; i < 18; i++)
            {
                float t = i / 17f, angle = -18f + 285f * t, radius = CityMath.Lerp(32f, 56f, t);
                path[i * 2] = HEAD_X + CityMath.Sin(angle) * radius;
                path[i * 2 + 1] = HEAD_Z + CityMath.Cos(angle) * radius;
            }
            b.Road(5f, null, b.Dirt(0xB59C74, 0x9E8660), -1, path);

            int deck = b.Concrete(0xC4BDAE);
            b.BridgeOver(canal, -118f, -62f, HALF, 15f, 1f, deck, stone);
            b.BridgeOver(canal, -10f, 14f, HALF, 13f, 1f, deck, stone);
            b.BridgeOver(canal, 115f, 22f, HALF, 13f, 1f, deck, stone);
            Way(13f, null, -38f, -18f, -14f, -14f, -9f, -4f);
            Way(13f, null, -11f, 33f, -10f, 51f);
            Way(13f, null, 120f, -4f, 116f, 3f);
            Way(13f, null, 114f, 41f, 110f, 54f);
            b.Quays(canal, HALF, stone, 0.22f, 0.975f);
            b.Quay(stone, 5f, PEARL - 1.5f, 96f, PEARL - 1.5f, -121f, -139f, -121f);
            b.BoatRamp(canal, 64f, 18f, HALF, 1f, stone);
            b.CoastRamp(-196f, -113f, -196f, -134f, stone, CityVehicleType.AttackBoat);
            b.CoastRamp(54f, -152f, 54f, -178f, stone);
            b.CoastRamp(132f, -152f, 132f, -178f, stone, CityVehicleType.AttackBoat);
            b.CoastRamp(PEARL + 8f, 62f, PEARL - 12f, 62f, stone);

            int pearl = b.Point("Pearl Harbor", -222f, 30f, 0, 12f, 18f, 85f);
            int aloha = b.Point("Aloha Tower", -180f, -66f, -1, 11f);
            int chinatown = b.Point("Chinatown", -130f, 110f, -1, 11f);
            int punch = b.Point("Punchbowl", BOWL_X, BOWL_Z - 6f, -1, 12f);
            int ala = b.Point("Ala Moana", -75f, 50f, -1, 11f);
            int fort = b.Point("Fort DeRussy", -40f, -58f, -1, 11f);
            int beach_ = b.Point("Waikiki Beach", 66f, -98f, -1, 12f, 20f, 80f);
            int campus = b.Point("University", 110f, 110f, -1, 11f);
            int kaimuki = b.Point("Kaimuki", 241f, 116f, -1, 11f);
            int park = b.Point("Kapiolani Park", 222f, -34f, -1, 12f);
            int head = b.Point("Diamond Head", HEAD_X, HEAD_Z, 1, 15f, 20f, 85f);
            b.Link(pearl, aloha, pearl, chinatown, aloha, fort, aloha, ala, chinatown, ala, chinatown, punch, ala, punch, ala, fort, fort, beach_, punch, campus, ala, campus, campus, beach_, campus, kaimuki, beach_, park, kaimuki, park, park, head, beach_, head);
            b.LinkByWater(pearl, beach_, aloha, beach_);

            Palace(b, -184f, 21f, coral, white);
            AlohaTower(b, -160f, -98f, white);
            Battleship(b, PEARL - 15f, -30f);
            Memorial(b, PEARL - 40f, 70f, white);
            b.Pier(PEARL, 70f, PEARL - 21f, 70f, 4f);
            PinkPalace(b, 14f, -126f, pink, white);
            Surfrider(b, 94f, -126f, white);
            RainbowTower(b, -62f, -124f, white);
            b.Skyscraper(147f, -122f, 26f, 18f, 76f, b.Glass(0x8FC0C8, 0xEFEFE8), white, 1);
            b.Skyscraper(-104f, 20f + 60f, 20f, 20f, 84f, b.Glass(0x6FA0AC, 0xDCE0DC), white, 2);
            Duke(b, 58f, -116f, stone);
            Columns(b, BOWL_X, BOWL_Z + 24f, white, coral);
            Bandstand(b, 250f, -20f, white);
            b.Screens(150f, -74f, 180f, 14f, 24f, "ALOHA", "SURF", "LUAU", "HULA");
            b.Market(-152f, 126f, 90f, 1, 3, 0xE8604A, 0xF2C84B, 0x2FA3A0);
            b.Market(30f, -74f, 0f, 1, 4, 0xE8604A, 0xF2C84B, 0x2FA3A0, 0x4FA05A);
            b.Ship(-212f, -146f, 90f, 56f, 0xEFEDE6, false);
            foreach (var spot in new[] { new V3(-60f, -232f, 30f), new V3(40f, -250f, 200f), new V3(150f, -240f, 80f), new V3(-120f, -270f, 300f), new V3(-170f, -215f, 120f) })
                b.SailBoat(spot.X, spot.Y, spot.Z, b.Random.Pick(0xF1ECE0, 0xE8604A, 0x2FA3A0, 0xF2C84B));
            BeachThings(b, white);

            b.Vehicles(pearl, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(head, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(aloha, CityVehicleType.Apc);
            b.Vehicles(fort, CityVehicleType.Tank);
            b.Vehicles(campus, CityVehicleType.ArmedJeep);
            b.Vehicles(kaimuki, CityVehicleType.Apc);
            b.Vehicles(park, CityVehicleType.Tank);
            b.Vehicles(beach_, CityVehicleType.Quad);
            b.Vehicles(chinatown, CityVehicleType.Jeep);
            b.Vehicles(punch, CityVehicleType.Quad);
            b.VehicleAt(CityVehicleType.TransportHelicopter, -232f, -4f, 90f);
            b.VehicleAt(CityVehicleType.TransportHelicopter, 272f, -50f, 300f);
            b.Turret(CityTurretType.AntiAir, -234f, -44f, 200f);
            b.Turret(CityTurretType.AntiAir, HEAD_X + 24f, HEAD_Z + 14f, 220f);
            b.Turret(CityTurretType.MachineGun, BOWL_X - 9f, BOWL_Z - 28f, 180f);
            b.Turret(CityTurretType.MachineGun, 40f, -128f, 180f);
            b.Turret(CityTurretType.AntiTank, -60f, -76f, 270f);
            b.Turret(CityTurretType.AntiTank, 204f, -60f, 270f);
            V3 edge = new V3(HEAD_X - CityMath.Sin(87f) * 56f, 0f, HEAD_Z + CityMath.Cos(267f) * 56f);
            b.Turret(CityTurretType.MachineGun, edge.X, edge.Z, 270f);

            b.Avenue(kalakaua, CityTree.Palm, 12f, 3f, 1.1f);
            b.Bus(-20f, -98f, 90f, 0xE8604A);
            b.Bus(140f, 57f, 90f, 0xF2EFE6);
            b.Life(grass, CityTree.Palm, 0.22f, new[] { 0xF2EFE6, 0xE8604A, 0x2FA3A0, 0xF2C84B, 0xB9BEC2, 0x26282B, 0x3E5F96 }, b.FoodCart, b.Hydrant, b.Planter, b.Bicycles);
            b.Scatter(60, 66f, -134f, 170f, 9f, (x, z) => b.Tree(CityTree.Palm, x, z, b.Random.Range(0.9f, 1.2f)), (x, z) => z - Shore(x) > 20f && z - Shore(x) < 42f && x > -96f && x < 180f);
            b.Scatter(70, 246f, -34f, 60f, 8f, (x, z) => b.Tree(CityTree.Round, x, z, 1.1f), InPark);
            b.Scatter(14, -184f, 22f, 46f, 9f, (x, z) => b.Tree(CityTree.Round, x, z, 1.1f), OnLawn);
            b.Scatter(60, BOWL_X, BOWL_Z, 74f, 7f, (x, z) => b.Tree(CityTree.Round, x, z, 0.9f), (x, z) => Away(x, z, BOWL_X, BOWL_Z) > 36f && Bowl(x, z) > 1f);
            b.Scatter(420, 0f, 320f, 380f, 6f, (x, z) => b.Tree(b.Random.Chance(0.3f) ? CityTree.Palm : CityTree.Round, x, z, 1.1f), (x, z) => Mountain(x, z) > 0.05f && z < 374f);
            b.Scatter(60, HEAD_X, HEAD_Z, 92f, 8f, (x, z) => b.Tree(CityTree.Bush, x, z, 1f), (x, z) => Head(x, z) > 5f && b.Height(x, z) > 3f);

            b.Map.Radius = 326f;
            b.Map.Sky = new CitySky { Sun = 0xFFF3DC, SunPitch = 48f, SunYaw = 210f, Sky = 0x66B2E8, Fog = 0xCFE2EA, FogDensity = 0.0009f };
            b.Map.Eye = new V3(-70f, 34f, -206f);
            b.Map.Target = new V3(190f, 14f, -128f);
            return b.Finish();
        }

        /// <summary>
        /// The palace of the last queen, with verandas on two floors and a tower at each corner
        /// </summary>
        private static void Palace(CityBuilder b, float x, float z, int wall, int white)
        {
            int roof = b.Paint(0x6B7274), trim = b.Paint(0xE6DCC6);
            b.Landmark(x, z, 0f, 44f, 30f, () =>
            {
                b.Box(0f, -1f, 0f, 42f, 1.25f, 28f, wall);
                b.Hall(0f, -1f, 0f, 33f, 11.4f, 19f, wall, roof);
                for (int floor = 0; floor < 2; floor++)
                {
                    float y = 0.25f + floor * 5.1f;
                    for (int face = 0; face < 4; face++)
                    {
                        float length = face % 2 == 0 ? 40f : 26f, away = face % 2 == 0 ? 13f : 20f;
                        b.At(0f, y, 0f, face * 90f, () =>
                        {
                            int count = (int)(length / 3.3f);
                            for (int i = 0; i <= count; i++)
                            {
                                float along = -length / 2f + length * i / count;
                                b.Cylinder(along, 0f, -away, 0.26f, 4.4f, trim, 8, floor == 0);
                                if (i < count)
                                    b.Arch(along + length / count / 2f, 3.6f, -away, length / count / 2f, 0.8f, 0.3f, 0.3f, trim, 0f, 6, false);
                            }
                            b.Box(0f, 4.4f, -away + (away - (face % 2 == 0 ? 9.5f : 16.5f)) / 2f, length + 0.8f, 0.45f, away - (face % 2 == 0 ? 9.5f : 16.5f) + 0.8f, trim);
                            if (floor == 1)
                                b.Box(0f, 0.5f, -away, length, 0.16f, 0.16f, trim, -1, 0f, false);
                        });
                    }
                }
                foreach (float side in new[] { -1f, 1f })
                    foreach (float end in new[] { -1f, 1f })
                    {
                        b.Box(side * 17.6f, -1f, end * 10.6f, 5f, 14.6f, 5f, wall, trim);
                        b.Taper(side * 17.6f, 13.6f, end * 10.6f, 5.4f, 5.4f, 3.4f, 2.6f, 2.6f, roof, trim, 0f, false);
                    }
                b.Box(0f, 10.4f, -6.6f, 7f, 6f, 6f, wall, trim);
                b.Taper(0f, 16.4f, -6.6f, 7.4f, 6.4f, 4.4f, 3.6f, 3f, roof, trim, 0f, false);
                b.Cylinder(0f, 20.6f, -6.6f, 0.1f, 6f, white, 6, false);
                b.Box(1.2f, 24.6f, -6.6f, 2.4f, 1.5f, 0.06f, b.Paint(0xC9362A), -1, 0f, false);
            });
        }

        private static void AlohaTower(CityBuilder b, float x, float z, int white)
        {
            int wall = b.Windows(0xF0EBDC, 0x59767C), dark = b.Paint(0x3A3A38), green = b.Paint(0x5F8F82);
            b.Landmark(x, z, 0f, 13f, 13f, () =>
            {
                b.Hall(0f, -1f, 0f, 12f, 34f, 12f, wall, white);
                for (int face = 0; face < 4; face++)
                    b.At(0f, 0f, 0f, face * 90f, () =>
                    {
                        foreach (float side in new[] { -5.4f, 5.4f })
                            b.Slab(side, 0f, -6f, 1.2f, 33f, 0.3f, white);
                        b.Slab(0f, 31.6f, -6f, 12.8f, 1f, 0.6f, white, false);
                        b.Sign("ALOHA", 0f, 34f, -4.6f, 0f, 1.7f, dark, 0.1f);
                        b.Disc(0f, 39.4f, -4.56f, 2.6f, dark, 20);
                        b.Disc(0f, 39.4f, -4.62f, 2.3f, white, 20);
                        b.Slab(0f, 39.4f, -4.64f, 0.2f, 1.8f, 0.04f, dark);
                        b.Slab(0.6f, 39.3f, -4.64f, 1.2f, 0.2f, 0.04f, dark);
                    });
                b.Box(0f, 33f, 0f, 9f, 10f, 9f, white);
                b.Cylinder(0f, 43f, 0f, 3.2f, 3f, white, 12);
                b.Dome(0f, 46f, 0f, 3.2f, 3.4f, green, 12, false);
                b.Cylinder(0f, 49f, 0f, 0.16f, 10f, white, 6, false);
            });
        }

        /// <summary>
        /// A battleship next to the quay. Soldiers can walk on its deck.
        /// </summary>
        private static void Battleship(CityBuilder b, float x, float z)
        {
            int hull = b.Paint(0x7C888E), dark = b.Paint(0x4E585E), deck = b.Planks(0xA98C66), red = b.Paint(0x7A2E2A), white = b.Paint(0xEDEFEE);
            b.At(x, 0f, z, 0f, () =>
            {
                const float HALF_LENGTH = 62f, UP = 4.6f;
                // The hull gets thinner at both ends
                const int PARTS = 16;
                float Wide(float along) => 8.6f * (float)Math.Pow(Math.Max(0f, 1f - Math.Pow(Math.Abs(along) / HALF_LENGTH, along > 0f ? 2.2 : 5.0)), 0.7);
                for (int i = 0; i < PARTS; i++)
                {
                    float a = -HALF_LENGTH + 2f * HALF_LENGTH * i / PARTS, c = a + 2f * HALF_LENGTH / PARTS, w = Wide(a), v = Wide(c);
                    foreach (float side in new[] { -1f, 1f })
                    {
                        V3 la = new V3(side * w * 0.8f, -4f, a), lc = new V3(side * v * 0.8f, -4f, c), ua = new V3(side * w, UP, a), uc = new V3(side * v, UP, c);
                        if (side < 0f)
                            b.Panel(lc, uc, ua, la, hull);
                        else
                            b.Panel(la, ua, uc, lc, hull);
                    }
                    b.Panel(new V3(-w, UP, a), new V3(-v, UP, c), new V3(v, UP, c), new V3(w, UP, a), deck);
                    float thin = Math.Max(0.6f, Math.Min(w, v));
                    b.Solid(0f, -5f, (a + c) / 2f, thin * 2f, UP + 5f, c - a);
                    foreach (float side in new[] { -1f, 1f })
                        if (i > 0 && !(side > 0f && i >= 6 && i <= 7))
                            b.Beam(new V3(side * (w - 0.2f), UP + 1f, a), new V3(side * (v - 0.2f), UP + 1f, c), 0.1f, 0.1f, white, false);
                }
                // Three turrets with three guns each
                foreach (var spot in new[] { new V3(0f, UP, 34f), new V3(0f, UP + 2.4f, 21f), new V3(0f, UP, -34f) })
                {
                    float way = spot.Z > 0f ? 0f : 180f;
                    b.Cylinder(spot.X, UP, spot.Z, 4.2f, spot.Y - UP + 0.8f, hull, 16);
                    b.At(spot.X, spot.Y + 0.8f, spot.Z, way, () =>
                    {
                        b.Taper(0f, 0f, -0.6f, 8.4f, 9.4f, 2.6f, 7.4f, 7.6f, hull);
                        foreach (float gun in new[] { -2f, 0f, 2f })
                        {
                            b.Beam(new V3(gun, 1.3f, 3.6f), new V3(gun, 3.2f, 15f), 0.62f, 0.62f, dark);
                            b.Beam(new V3(gun, 1.3f, 3.4f), new V3(gun, 1.9f, 6.6f), 1f, 1f, hull, false);
                        }
                    });
                }
                // The bridge, the chimneys and the masts
                b.Box(0f, UP, 0f, 10f, 3.2f, 30f, hull);
                b.Box(0f, UP + 3.2f, 2f, 8f, 3f, 20f, hull);
                b.Box(0f, UP + 6.2f, 8f, 5.4f, 9f, 5.4f, hull);
                b.Box(0f, UP + 10.2f, 8f, 7f, 1.6f, 6.6f, dark);
                b.Box(0f, UP + 15.2f, 8f, 8f, 1.4f, 2f, hull);
                foreach (float end in new[] { 0f, -8f })
                {
                    b.Cylinder(0f, UP + 6f, end, 2f, 7f, hull, 12);
                    b.Cylinder(0f, UP + 13f, end, 2.1f, 1.2f, dark, 12, false);
                }
                b.Cylinder(0f, UP + 15f, 8f, 0.3f, 12f, hull, 6, false);
                b.Box(0f, UP + 23f, 8f, 7f, 0.2f, 0.2f, hull, -1, 0f, false);
                b.Cylinder(0f, UP + 3f, -12f, 0.3f, 16f, hull, 6, false);
                foreach (float side in new[] { -1f, 1f })
                    foreach (float end in new[] { -10f, -3f, 4f, 11f })
                    {
                        b.Box(side * 6.4f, UP, end, 2.4f, 2f, 3f, hull);
                        b.Beam(new V3(side * 7.4f, UP + 1.4f, end), new V3(side * 10f, UP + 2.2f, end), 0.24f, 0.24f, dark, false);
                    }
                b.Cylinder(0f, UP, -58f, 0.1f, 6f, white, 6, false);
                b.Box(0f, UP + 4.4f, -59.4f, 0.06f, 1.6f, 2.8f, red, -1, 0f, false);
                // The way on board
                b.Beam(new V3(7.4f, UP + 0.05f, -8f), new V3(18f, 5f, -8f), 3f, 0.35f, deck, true, true);
                foreach (float side in new[] { -9.4f, -6.6f })
                    b.Beam(new V3(8f, UP + 1f, side), new V3(18f, 6f, side), 0.1f, 0.1f, white, false);
            });
            b.Reserve(x + 3f, z, 22f, 130f);
        }

        /// <summary>
        /// The white memorial above the sunken ship, low in the middle
        /// </summary>
        private static void Memorial(CityBuilder b, float x, float z, int white)
        {
            int dark = b.Paint(0x6B5A4E), floor = b.Concrete(0xD6D2C8);
            b.At(x, 0f, z, 90f, () =>
            {
                const int PARTS = 12;
                float Up(int i) { float s = i / (float)PARTS * 2f - 1f; return 9.4f + 3.4f * s * s; }
                float At(int i) => -19f + 38f * i / PARTS;
                b.Box(0f, 4.3f, 0f, 9f, 0.7f, 38f, floor);
                foreach (float end in new[] { -14f, 0f, 14f })
                    b.Box(0f, -8f, end, 7f, 12.4f, 3f, floor);
                for (int i = 0; i < PARTS; i++)
                {
                    V3 L(int k, float side, float lift) => new V3(side * 4.9f, Up(k) + lift, At(k));
                    b.Panel(L(i, -1f, 0.7f), L(i + 1, -1f, 0.7f), L(i + 1, 1f, 0.7f), L(i, 1f, 0.7f), white);
                    b.Panel(L(i, 1f, 0f), L(i + 1, 1f, 0f), L(i + 1, -1f, 0f), L(i, -1f, 0f), white);
                    b.Panel(L(i + 1, -1f, 0f), L(i + 1, -1f, 0.7f), L(i, -1f, 0.7f), L(i, -1f, 0f), white);
                    b.Panel(L(i, 1f, 0f), L(i, 1f, 0.7f), L(i + 1, 1f, 0.7f), L(i + 1, 1f, 0f), white);
                    b.Solid(0f, (Up(i) + Up(i + 1)) / 2f, (At(i) + At(i + 1)) / 2f, 9.8f, 0.6f, 38f / PARTS);
                    foreach (float side in new[] { -4.5f, 4.5f })
                    {
                        b.Box(side, 5f, At(i), 0.5f, Up(i) - 4.9f, 0.9f, white);
                        b.Box(side, 5f, (At(i) + At(i + 1)) / 2f, 0.3f, 1f, 2.4f, white);
                    }
                }
                foreach (float side in new[] { -4.5f, 4.5f })
                    b.Box(side, 5f, 19f, 0.5f, 7.8f, 0.9f, white);
                // What is left of the ship
                b.Box(-16f, -2f, -4f, 13f, 2.5f, 9f, dark);
                b.Cylinder(15f, -4f, 3f, 3.6f, 5.4f, dark, 14);
                b.Cylinder(15f, 1.4f, 3f, 3f, 0.1f, b.Paint(0x2E2A28), 14, false);
            });
            b.Reserve(x, z, 40f, 12f);
        }

        private static void PinkPalace(CityBuilder b, float x, float z, int pink, int white)
        {
            int trim = b.Paint(0xF4D4CC), dark = b.Paint(0x6B4A4E), roof = b.RoofTiles(0xC47A6A);
            b.Landmark(x, z, 0f, 62f, 20f, () =>
            {
                b.Hall(0f, -1f, 0f, 22f, 23f, 17f, pink, trim);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Hall(side * 20.5f, -1f, 0f, 19f, 18f, 15f, pink, trim);
                    b.Box(side * 8.6f, 22f, -6f, 4f, 4f, 4f, pink, trim);
                    b.Taper(side * 8.6f, 26f, -6f, 4.6f, 4.6f, 2.4f, 0.4f, 0.4f, roof, -1, 0f, false);
                    b.Box(side * 27.6f, 17f, -5f, 3.6f, 3f, 3.6f, pink, trim);
                    b.Dome(side * 27.6f, 20f, -5f, 1.9f, 1.8f, trim, 10, false);
                }
                b.Box(0f, 22f, 0f, 7f, 5f, 7f, pink, trim);
                b.Taper(0f, 27f, 0f, 7.8f, 7.8f, 3f, 0.4f, 0.4f, roof, -1, 0f, false);
                b.Cylinder(0f, 29.6f, 0f, 0.1f, 5f, white, 6, false);
                foreach (float face in new[] { 0f, 180f })
                    b.At(0f, 0f, 0f, face, () =>
                    {
                        for (int i = -7; i <= 7; i++)
                        {
                            float along = i * 4f, front = Math.Abs(along) < 11f ? -8.5f : -7.5f;
                            b.Arch(along, 2.8f, front - 0.1f, 1.3f, 1.2f, 0.4f, 0.25f, trim, 0f, 8, false);
                            for (float y = 5.6f; y < (Math.Abs(along) < 11f ? 20f : 15f); y += 3.3f)
                            {
                                b.Slab(along, y, front, 1.3f, 1.9f, 0.08f, dark);
                                if (i % 2 == 0)
                                    b.Slab(along, y - 0.3f, front, 2.2f, 0.9f, 1f, trim);
                            }
                        }
                        b.Slab(0f, 21f, -8.5f, 22.6f, 0.8f, 0.5f, trim, false);
                    });
            });
        }

        private static void Surfrider(CityBuilder b, float x, float z, int white)
        {
            int wall = b.Windows(0xF2EFE6, 0x6F8F98), roof = b.RoofTiles(0x7A6F66), trim = b.Paint(0xE6E2D6);
            b.Landmark(x, z, 180f, 46f, 24f, () =>
            {
                b.Hall(0f, -1f, 2f, 15f, 21f, 17f, wall, trim);
                foreach (float side in new[] { -1f, 1f })
                    b.Hall(side * 14.9f, -1f, 2f, 14.6f, 17f, 15f, wall, trim);
                b.Taper(0f, 20f, 2f, 16f, 18f, 3.4f, 7f, 8f, roof);
                foreach (float side in new[] { -1f, 1f })
                    b.Taper(side * 15f, 16f, 2f, 16f, 16.4f, 2.8f, 8f, 7f, roof);
                // The porch with its tall columns
                foreach (float along in new[] { -6f, -2.2f, 2.2f, 6f })
                    b.Cylinder(along, -0.5f, -11f, 0.5f, 10f, white, 10);
                b.Box(0f, 9.5f, -9f, 14f, 1f, 5.4f, white);
                b.Box(0f, 10.9f, -11.4f, 14f, 0.16f, 0.16f, white, -1, 0f, false);
                b.Sign("MOANA", 0f, 9.7f, -11.76f, 0f, 0.7f, b.Paint(0x3F7A74), 0.06f);
            });
        }

        /// <summary>
        /// The hotel with a rainbow of tiles over its whole height
        /// </summary>
        private static void RainbowTower(CityBuilder b, float x, float z, int white)
        {
            int[] colors = { b.Paint(0x3E6FC4), b.Paint(0x2FA3A0), b.Paint(0x5FB04A), b.Paint(0xF2C84B), b.Paint(0xEE8A3C), b.Paint(0xDA4A40) };
            b.Landmark(x, z, 0f, 32f, 19f, () =>
            {
                b.Hall(0f, -1f, 0f, 30f, 81f, 17f, b.Windows(0xEFEBDE, 0x6F9AA4), white);
                foreach (float face in new[] { 90f, 270f })
                    b.At(0f, 0f, 0f, face, () =>
                    {
                        b.Slab(0f, 5f, -15f, 15f, 75f, 0.3f, white);
                        for (int i = 0; i < colors.Length; i++)
                        {
                            // Bands that rise and bend to one side
                            V3 last = default;
                            for (int part = 0; part <= 12; part++)
                            {
                                float t = part / 12f, along = -6.2f + i * 1.7f + 3.6f * t * t;
                                var next = new V3(along, 7f + 70f * t - i * 2.4f * t * t, -15.4f);
                                if (part > 0)
                                    b.Panel(last, next, next + new V3(1.7f, 0f, 0f), last + new V3(1.7f, 0f, 0f), colors[i]);
                                last = next;
                            }
                        }
                    });
                b.Box(0f, 80f, 0f, 12f, 3f, 8f, white);
            });
        }

        private static void Duke(CityBuilder b, float x, float z, int stone)
        {
            int bronze = b.Paint(0x5B4636), board = b.Paint(0x8A5A34);
            b.OnGround(x, z, 180f, () =>
            {
                b.Box(0f, -0.5f, 0f, 4f, 1.6f, 3f, stone);
                foreach (float side in new[] { -0.3f, 0.3f })
                    b.Box(side, 1.1f, -0.2f, 0.36f, 1.5f, 0.4f, bronze);
                b.Taper(0f, 2.6f, -0.2f, 0.9f, 0.5f, 1.4f, 1.3f, 0.6f, bronze, -1, 0f, false);
                b.Dome(0f, 4.1f, -0.2f, 0.34f, 0.6f, bronze, 8, false);
                foreach (float side in new[] { -1f, 1f })
                    b.Beam(new V3(side * 0.6f, 3.8f, -0.2f), new V3(side * 1.7f, 3.3f, -0.6f), 0.26f, 0.26f, bronze, false);
                b.Box(0f, 1.1f, 0.8f, 1.2f, 4.6f, 0.2f, board);
                b.Cylinder(0f, 5.2f, 0.8f, 0.1f, 0.1f, board, 6, false);
            });
            b.Reserve(x, z, 5f, 4f);
        }

        /// <summary>
        /// The memorial of the cemetery in the crater, and rows of white stones
        /// </summary>
        private static void Columns(CityBuilder b, float x, float z, int white, int stone)
        {
            b.At(x, b.Height(x, z), z, 0f, () =>
            {
                b.Box(0f, -2f, 2f, 22f, 2.6f, 7f, stone);
                b.Ramp(0f, 0f, -3.4f, 9f, 0.6f, 3.8f, stone);
                b.Box(0f, 0.6f, 4f, 7f, 11f, 1f, white);
                b.Taper(0f, 2.6f, 2.9f, 1.8f, 0.9f, 6f, 1f, 0.6f, stone, -1, 0f, false);
                foreach (float side in new[] { -1f, 1f })
                    b.Box(side * 7f, 0.6f, 4f, 6f, 4f, 1f, white);
            });
            b.Reserve(x, z, 26f, 14f);
            foreach (float side in new[] { -1f, 1f })
                for (int row = 0; row < 5; row++)
                    for (int i = 0; i < 4; i++)
                    {
                        float sx = x + side * (18f + i * 3.2f), sz = z - 34f + row * 5f;
                        b.OnGround(sx, sz, 0f, () => b.Box(0f, -0.3f, 0f, 0.6f, 0.9f, 0.16f, white, -1, 0f, false));
                    }
        }

        private static void Bandstand(CityBuilder b, float x, float z, int white)
        {
            int roof = b.RoofTiles(0x4F6A5C), floor = b.Concrete(0xC9C2B2);
            b.Landmark(x, z, 0f, 15f, 15f, () =>
            {
                b.Cylinder(0f, -1f, 0f, 7f, 1.5f, floor, 12);
                for (int i = 0; i < 8; i++)
                    b.Cylinder(CityMath.Sin(i * 45f + 22.5f) * 6f, 0.5f, CityMath.Cos(i * 45f + 22.5f) * 6f, 0.24f, 4.2f, white, 8);
                b.Round(0f, 4.6f, 0f, 12, roof, true, 7.6f, 0f, 3f, 2f, 2.6f, 3f, 0.2f, 4.6f);
            });
        }

        /// <summary>
        /// Umbrellas, surfboards and the chairs of the lifeguards
        /// </summary>
        private static void BeachThings(CityBuilder b, int white)
        {
            int[] cloths = { b.Paint(0xE8604A), b.Paint(0xF2C84B), b.Paint(0x2FA3A0), b.Paint(0xE985A8), b.Paint(0x3E6FC4) };
            int wood = b.Planks(0xB58A5C), red = b.Paint(0xD8402F);
            b.Scatter(70, 60f, -136f, 160f, 7f, (x, z) => b.OnGround(x, z, b.Random.Range(0f, 360f), () =>
            {
                int cloth = b.Random.Pick(cloths);
                b.Cylinder(0f, -0.2f, 0f, 0.06f, 2.5f, white, 6, false);
                b.Round(0f, 2f, 0f, 8, cloth, false, 1.7f, 0f, 1.1f, 0.4f, 0f, 0.65f);
                b.Box(1.2f, 0f, 0f, 0.8f, 0.1f, 1.9f, b.Random.Pick(cloths), -1, 0f, false);
            }), (x, z) => b.Height(x, z) > 0.8f && b.Height(x, z) < 3.6f && x > -90f && x < 176f);
            foreach (float x in new[] { -30f, 34f, 118f })
            {
                float z = Shore(x) + 20f;
                b.OnGround(x, z, 180f, () =>
                {
                    b.Box(0f, 2f, 0f, 2.6f, 0.2f, 2.6f, white);
                    foreach (float side in new[] { -1.1f, 1.1f })
                        foreach (float end in new[] { -1.1f, 1.1f })
                            b.Box(side, -0.5f, end, 0.2f, 5f, 0.2f, white);
                    b.Box(0f, 4.5f, 0f, 3.2f, 0.2f, 3.2f, red);
                    b.Ramp(0f, 0f, 3.1f, 1.4f, 2.2f, 3.8f, white, 180f);
                });
                b.Reserve(x, z, 5f, 10f);
                float along = x + 12f, back = Shore(along) + 26f;
                b.OnGround(along, back, 0f, () =>
                {
                    b.Box(0f, 0f, 0f, 7f, 0.2f, 0.2f, wood);
                    for (int i = 0; i < 8; i++)
                    {
                        float at = -3.1f + i * 0.88f;
                        b.Beam(new V3(at, 0f, -0.3f), new V3(at, 2.7f, 0.3f), 0.55f, 0.1f, b.Random.Pick(cloths), i % 2 == 0);
                    }
                    b.Box(0f, 1.5f, 0.24f, 7.2f, 0.16f, 0.16f, wood, -1, 0f, false);
                });
                b.Reserve(along, back, 8f, 2f);
            }
        }
    }
}

using System;
using static RavenM.Cities.Layouts.Shared;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Kolkata on the Hooghly: the steel of the Howrah Bridge, the station on the other bank, the red offices around the old tank, the wide
    /// green Maidan, and the marble of the Victoria Memorial.
    /// </summary>
    public static class Kolkata
    {
        private static readonly float[] HOOGHLY = { -186f, 470f, -194f, 300f, -204f, 150f, -200f, 0f, -206f, -150f, -212f, -240f, -220f, -470f };
        private const float HALF = 44f, BRIDGE_Z = 150f, CABLE_Z = -236f, VICTORIA_X = -36f, VICTORIA_Z = -222f, TANK_X = -40f, TANK_Z = 148f, EDEN_X = -82f, EDEN_Z = 22f, TEMPLE_X = -92f, TEMPLE_Z = 268f, SOUTH = -286f, NORTH = 72f, MIDDLE = -158f;

        private static float Flow(float z)
        {
            for (int i = 2; i < HOOGHLY.Length; i += 2)
                if (z > HOOGHLY[i + 1])
                    return CityMath.Lerp(HOOGHLY[i - 2], HOOGHLY[i], (HOOGHLY[i - 1] - z) / (HOOGHLY[i - 1] - HOOGHLY[i + 1]));
            return HOOGHLY[HOOGHLY.Length - 2];
        }

        public static CityMap Build()
        {
            var b = new CityBuilder("kolkata", "Kolkata", 1690);
            b.Grows(CityTree.Banyan, CityTree.Round, CityTree.Round, CityTree.Palm);
            b.Grows(CityTree.Bush, CityTree.Banana, CityTree.Fern, CityTree.Bush);
            b.Meadow = new CityMeadow { Height = 0.4f, Plants = new[] { CityTree.Fern, CityTree.Banana }, Planted = 0.25f, Flowers = new[] { 0xF2A83B, 0xE85A78, 0xF2EFE2 }, Blooming = 0.14f };
            int stone = b.Stone(0xB3A283), paving = b.Paving(0xB3A896), asphalt = b.Asphalt, grass = b.Grass(0x6C9A48, 0x58833A), bed = b.Dirt(0x7A6E54, 0x625842), red = b.Paving(0xB07A60), cobbles = b.Cobbles(0x8A7F72), white = b.Paint(0xF4F0E6), deck = b.Concrete(0xA9A59A), green = b.Paint(0x3F6A4A);
            var river = new CityRiver(HOOGHLY, 3);
            b.Landscape((x, z) =>
            {
                float land = 5f + CityMath.Fractal(x / 90f, z / 90f, 5, 2) * 0.5f;
                return CityMath.Lerp(-7f, land, CityBuilder.Bank(river, x, z, HALF));
            }, paving);
            bool InMaidan(float x, float z) => x > -142f && x < 42f && z > SOUTH + 14f && z < NORTH - 10f;
            b.Cover(grass, (x, z, h) => InMaidan(x, z) || In(x, z, 128f, -232f, 30f, 30f));
            b.Cover(red, (x, z, h) => InMaidan(x, z) && (z < MIDDLE && (Math.Abs(x - VICTORIA_X) < 9f || Math.Abs(z - VICTORIA_Z) < 7f) || z > MIDDLE && Math.Abs(x + (z - MIDDLE) * 0.18f) < 3.5f) || In(x, z, TANK_X, TANK_Z, 32f, 24f) || In(x, z, TEMPLE_X, TEMPLE_Z, 34f, 36f));
            b.Cover(bed, (x, z, h) => h < 0.4f);
            b.NoHouses = (x, z) => river.Distance(x, z) < HALF + 11f || InMaidan(x, z) || In(x, z, TANK_X, TANK_Z, 34f, 26f) || In(x, z, TANK_X - 4f, TANK_Z + 52f, 48f, 16f) || In(x, z, -112f, 126f, 14f, 24f) || In(x, z, TEMPLE_X, TEMPLE_Z, 37f, 40f) || In(x, z, 128f, -232f, 32f, 34f) || In(x, z, -306f, 96f, 30f, 42f) || In(x, z, 92f, 30f, 24f, 18f) || In(x, z, 168f, 190f, 26f, 18f) || In(x, z, 172f, -20f, 17f, 17f) || Math.Abs(z - BRIDGE_Z) < 18f && river.Distance(x, z) < 96f;

            string[] signs = { "MISHTI DOI", "SWEETS", "CHAI", "BOOKS", "SAREES", "KATHI ROLL", "TAILOR", "HOTEL", "PHARMACY", "RADIO", "BIRYANI", "PRESS" };
            int[] shops = { b.Shops(0x3A4450, 0xC9302E), b.Shops(0x5A4438, 0xE9B93A), b.Shops(0x2F5A4A, 0xF0EBDF), b.Shops(0x35506A, 0xE98A3A) };
            int[] flat = { b.Concrete(0xB5A994), b.Concrete(0xA39A88), b.Concrete(0xC4B8A0) };
            var old = new CityStyle
            {
                Walls = new[] { b.Haussmann(0xE9C88A), b.Haussmann(0xD9A06A), b.Plaster(0xC9705A), b.Haussmann(0xEFE3C6), b.Plaster(0xA9C0A4), b.Brick(0xB0604A, 0xCDB49A), b.Plaster(0xE3B59A) }, Shops = shops, Signs = signs, Roofs = flat, Trim = white, Accents = new[] { green, green, b.Paint(0x3F5A7A) }, Inside = b.Plaster(0xE9E0C9),
                Window = CityWindow.Shutters, MinFloors = 2, MaxFloors = 5, MinWidth = 12f, MaxWidth = 18f, Sidewalk = 4f, Behind = 0.75f, Alleys = 0.08f, Coolers = 0.25f, Banners = 0.5f, Tanks = 0.25f, Tables = 0.25f,
            };
            var office = new CityStyle
            {
                Walls = new[] { b.Brick(0xA84E3C, 0xD9C0A0), b.Haussmann(0xE3D3B0), b.Windows(0xD9CDB4), b.Haussmann(0xD9B58A) }, Shops = shops, Signs = signs, Roofs = flat, Trim = b.Stone(0xDDCFAE), Accents = new[] { green }, Inside = b.Plaster(0xE9E0C9),
                Window = CityWindow.French, MinFloors = 4, MaxFloors = 7, MinWidth = 15f, MaxWidth = 22f, Sidewalk = 5f, Behind = 0.6f, Alleys = 0.1f, Coolers = 0.3f, Tables = 0.15f, Others = new[] { old }, Mix = 0.3f,
            };
            b.Horizon(b.Grass(0x77994E, 0x628240), old, 0.02f);

            CityRoad Way(float width, CityStyle style, params float[] spots) => b.Road(width, style, asphalt, paving, spots);
            CityRoad Lane(float width, CityStyle style, params float[] spots) => b.Road(width, style, cobbles, paving, spots);
            float[] Along(float side, float from, float to, int count)
            {
                var spots = new float[count * 2];
                for (int i = 0; i < count; i++)
                {
                    spots[i * 2 + 1] = CityMath.Lerp(from, to, i / (count - 1f));
                    spots[i * 2] = Flow(spots[i * 2 + 1]) + side * (HALF + 14f);
                }
                return spots;
            }
            float East(float z) => Flow(z) + HALF + 14f;
            float West(float z) => Flow(z) - HALF - 14f;
            Way(14f, old, Along(1f, 384f, NORTH, 9));
            var strand = Way(14f, null, Along(1f, NORTH, CABLE_Z, 9));
            Way(14f, old, Along(1f, CABLE_Z, -384f, 5));
            Way(14f, old, Along(-1f, 384f, -384f, 19));
            // Chowringhee at the side of the park
            var chowringhee = Way(22f, old, 56f, 384f, 56f, 230f, 56f, BRIDGE_Z + 1f, 56f, NORTH, 58f, -70f, 56f, MIDDLE, 56f, SOUTH, 54f, -384f);
            // Across
            var esplanade = Way(18f, null, East(NORTH), NORTH, -40f, NORTH, 56f, NORTH);
            Way(14f, old, 56f, NORTH, 130f, 74f, 205f, 72f, 290f, 70f, 384f, 70f);
            var central = Way(18f, office, East(BRIDGE_Z), BRIDGE_Z, -92f, BRIDGE_Z + 32f, TANK_X - 42f, BRIDGE_Z + 32f);
            Way(14f, office, TANK_X - 42f, BRIDGE_Z + 32f, TANK_X + 42f, BRIDGE_Z + 32f, 56f, BRIDGE_Z + 32f);
            Way(14f, office, TANK_X - 42f, BRIDGE_Z + 32f, TANK_X - 42f, TANK_Z - 34f, TANK_X - 42f, NORTH);
            Way(14f, office, TANK_X - 42f, TANK_Z - 34f, TANK_X + 42f, TANK_Z - 34f, 56f, TANK_Z - 34f);
            Way(14f, office, TANK_X + 42f, TANK_Z - 34f, TANK_X + 42f, BRIDGE_Z + 32f);
            Way(13f, office, -4f, TANK_Z - 34f, -4f, NORTH);
            Way(14f, old, 56f, 150f, 130f, 150f, 205f, 150f, 290f, 148f, 384f, 148f);
            Way(13f, old, East(230f), 230f, -40f, 232f, 56f, 230f, 130f, 230f, 205f, 230f, 384f, 226f);
            Way(13f, old, East(308f), 308f, -40f, 308f, 56f, 308f, 205f, 308f, 384f, 306f);
            Way(13f, old, -40f, 232f, -40f, 308f, -40f, 384f);
            Way(14f, old, 57f, 0f, 130f, 0f, 205f, 0f, 290f, 0f, 384f, 0f);
            Way(15f, office, 58f, -70f, 130f, -70f, 205f, -72f, 290f, -74f, 384f, -74f);
            var queensway = Way(15f, null, East(MIDDLE), MIDDLE, -40f, MIDDLE, 56f, MIDDLE);
            Way(14f, old, 56f, MIDDLE, 130f, MIDDLE, 205f, MIDDLE, 290f, MIDDLE, 384f, MIDDLE);
            Way(15f, null, East(CABLE_Z), CABLE_Z, -142f, -262f, -128f, SOUTH, -36f, SOUTH, 56f, SOUTH);
            Way(14f, old, 56f, SOUTH, 130f, SOUTH, 205f, SOUTH, 384f, SOUTH);
            Way(13f, old, -36f, SOUTH, -36f, -384f);
            foreach (float x in new[] { 130f, 205f, 290f })
                Way(13f, old, x, 384f, x, 230f, x, NORTH, x, 0f, x, MIDDLE);
            foreach (float x in new[] { 205f, 290f })
                Way(13f, old, x, MIDDLE, x, SOUTH, x, -384f);
            Lane(9f, old, 92f, 150f, 92f, 230f);
            Lane(9f, old, 92f, -70f, 92f, MIDDLE);
            Lane(9f, old, 168f, 74f, 168f, 150f);
            Lane(9f, old, 248f, 0f, 248f, 70f);
            // Howrah
            foreach (float z in new[] { 230f, 20f, -70f, -150f })
                Way(13f, old, West(z), z, -384f, z);
            Way(14f, old, West(CABLE_Z), CABLE_Z, -384f, CABLE_Z);
            Way(13f, old, -326f, 230f, -326f, 384f);
            Way(13f, old, -326f, 20f, -326f, -70f, -326f, CABLE_Z);

            b.Quay(stone, 5f, river.Beside(0.02f, 0.98f, 70, t => HALF - 0.8f));
            b.Quay(stone, 5f, river.Beside(0.02f, 0.98f, 70, t => 0.8f - HALF));
            Howrah(b, (width, style, spots) => Way(width, style, spots));
            Setu(b, (width, style, spots) => Way(width, style, spots), white);
            b.BoatRamp(river, Flow(60f) + HALF, 60f, HALF, -1, stone);
            b.BoatRamp(river, Flow(-90f) + HALF, -90f, HALF, -1, stone, CityVehicleType.AttackBoat);
            b.BoatRamp(river, Flow(50f) - HALF, 50f, HALF, 1, stone, CityVehicleType.AttackBoat);
            b.BoatRamp(river, Flow(-160f) - HALF, -160f, HALF, 1, stone);

            int bhawani = b.Point("Kalighat", 130f, -250f, 0, 12f, 18f, 90f);
            int victoria = b.Point("Victoria Memorial", VICTORIA_X, VICTORIA_Z + 46f, -1, 10f);
            int setu = b.Point("Shibpur", West(CABLE_Z) - 26f, CABLE_Z + 42f, -1, 8f);
            int ghat = b.Point("Prinsep Ghat", East(-90f) + 22f, -84f, -1, 9f);
            int park = b.Point("Park Street", 130f, -70f, -1, 9f);
            int ballygunge = b.Point("Ballygunge", 290f, MIDDLE, -1, 9f);
            int maidan = b.Point("Maidan", 8f, -50f, -1, 11f);
            int eden = b.Point("Eden Gardens", -118f, NORTH - 2f, -1, 8f);
            int market = b.Point("New Market", 92f, 4f, -1, 8f);
            int sealdah = b.Point("Sealdah", 290f, 70f, -1, 9f);
            int tank = b.Point("BBD Bagh", TANK_X, TANK_Z - 20f, -1, 7f);
            int college = b.Point("College Street", 168f, 228f, -1, 8f);
            int station = b.Point("Howrah Station", West(96f) + 1f, 96f, -1, 9f);
            int temple = b.Point("Dakshineswar", TEMPLE_X + 4f, TEMPLE_Z - 26f, 1, 9f, 18f, 90f);
            b.Link(bhawani, victoria, bhawani, ballygunge, bhawani, park, victoria, ghat, victoria, setu, victoria, maidan, ghat, maidan, ghat, eden, setu, station, park, maidan, park, market, park, ballygunge, ballygunge, sealdah, maidan, market, maidan, eden, market, sealdah, market, tank, eden, tank, eden, station, sealdah, college, college, tank, college, temple, tank, temple, station, temple);
            b.LinkByWater(ghat, station);

            Victoria(b);
            Writers(b);
            Post(b);
            Station(b);
            Temple(b);
            Minar(b, white);
            Bowl(b, EDEN_X, EDEN_Z, 0f, 104f, 82f, 14f, b.Paint(0x3E7FC4), b.Paint(0xE9B93A), b.Concrete(0xC9C0AE), b.Paint(0xE3DCCB), b.Grass(0x5FA048, 0x4F8C3C), 9f);
            foreach (float side in new[] { -2f, 2f })
                for (int i = 0; i < 2; i++)
                    Lamp(b, EDEN_X + side * 30f, EDEN_Z + (i == 0 ? -1f : 1f) * 38f);
            Cathedral(b, 16f, -222f, 180f, 20f, 44f, 12f, b.Windows(0xEFE9DA, 0x4A4640), b.Stone(0xEFE9DA), b.Corrugated(0x8A8A82), 0, 20f, 0f, white, false);
            Steeple(b, 16f, -226f, white);
            Kali(b);
            b.DomeHall(168f, 190f, 0f, 46f, 26f, 12f, 0f, b.Plaster(0xE9C88A), b.Stone(0xEFE3C6), flat[0]);
            b.DomeHall(92f, 31f, 180f, 42f, 24f, 9f, 0f, b.Brick(0xA8483A, 0xD9C0A0), b.Plaster(0xC9604A), flat[0], 1);
            b.Skyscraper(172f, -20f, 24f, 24f, 112f, b.Windows(0xE3DCCB, 0x4A5A60), white, 1);
            b.Fountain(TANK_X + 24f, TANK_Z - 20f, 2.6f, stone);
            Pool(b, TANK_X, TANK_Z + 5f, 0f, 46f, 24f, stone);
            b.Market(256f, 104f, 90f, 2, 4, 0xC9302E, 0xE98A3A, 0xE9B93A, 0x3F8A5A);
            b.Market(100f, 116f, 0f, 1, 4, 0xE98A3A, 0xE9B93A, 0xC9302E, 0x3E7FC4);

            Army(b, bhawani, temple, new[] { maidan, sealdah }, new[] { victoria, station, college }, new[] { park, tank, setu }, new[] { market, eden, ballygunge, ghat });
            b.VehicleAt(CityVehicleType.TransportHelicopter, 112f, -216f, 0f);
            b.VehicleAt(CityVehicleType.TransportHelicopter, TEMPLE_X - 20f, TEMPLE_Z + 28f, 180f);
            b.Turret(CityTurretType.AntiAir, -10f, -76f, 0f);
            b.Turret(CityTurretType.AntiTank, 20f, -20f, 180f);
            b.Turret(CityTurretType.MachineGun, VICTORIA_X - 18f, VICTORIA_Z + 50f, 0f);
            b.Turret(CityTurretType.AntiTank, East(-90f) + 12f, -62f, 270f);
            b.Turret(CityTurretType.MachineGun, TANK_X - 26f, TANK_Z - 20f, 180f);
            b.Turret(CityTurretType.AntiAir, TEMPLE_X - 28f, TEMPLE_Z - 28f, 180f);
            b.Turret(CityTurretType.MachineGun, West(120f) + 9f, 124f, 90f);

            b.Avenue(chowringhee, CityTree.Round, 20f, 3f, 1f);
            b.Avenue(strand, CityTree.Banyan, 24f, 3f, 0.9f);
            b.Avenue(queensway, CityTree.Round, 18f, 3f, 1f);
            b.Avenue(esplanade, CityTree.Round, 22f, 3f, 0.9f);
            b.Avenue(central, CityTree.Round, 24f, 3f, 0.8f);
            foreach (var spot in new[] { new V3(53f, 30f, 0f), new V3(60f, 190f, 0f), new V3(-20f, NORTH + 2f, 90f), new V3(54f, -120f, 0f), new V3(160f, 152f, 90f), new V3(240f, -70f, 91f) })
                Tram(b, spot.X, spot.Y, spot.Z);
            for (int i = 0; i < 16; i++)
            {
                float x = b.Random.Pick(127.5f, 202.5f, 292f), z = b.Random.Range(-140f, 300f);
                if (b.IsClear(x, z, 3f, 6f, 0f))
                    Mumbai.Rickshaw(b, x, z, 0f);
            }
            b.Life(grass, CityTree.Round, 0.26f, new[] { 0xF2B92E, 0xF2B92E, 0xF2B92E, 0xF0EDE4, 0xB9BEC2, 0xF2B92E }, b.Planter, b.FoodCart, b.FoodCart, b.Kiosk);
            b.Scatter(150, -40f, -100f, 200f, 8f, (x, z) => b.Tree(b.Random.Pick(CityTree.Banyan, CityTree.Round, CityTree.Flame, CityTree.Palm), x, z, 1f), (x, z) => InMaidan(x, z) && (x < -116f || x > 30f || z < -236f || Math.Abs(z + 100f) < 16f) && Math.Abs(x - VICTORIA_X) > 14f);
            b.Scatter(24, TEMPLE_X, TEMPLE_Z, 50f, 7f, (x, z) => b.Tree(b.Random.Pick(CityTree.Palm, CityTree.Banyan), x, z, 1f), (x, z) => In(x, z, TEMPLE_X, TEMPLE_Z, 34f, 37f) && Away(x, z, TEMPLE_X + 4f, TEMPLE_Z - 26f) > 12f && Away(x, z, TEMPLE_X - 20f, TEMPLE_Z + 28f) > 13f);

            b.Map.Radius = 326f;
            b.Map.Sky = new CitySky { Sun = 0xFFE6BE, SunPitch = 42f, SunYaw = 40f, Sky = 0x82B0CE, Fog = 0xE0DECE, FogDensity = 0.0013f };
            b.Map.Eye = new V3(-146f, 27f, 62f);
            b.Map.Target = new V3(-212f, 21f, 150f);
            return b.Finish();
        }

        /// <summary>
        /// The great bridge of steel: two tall frames at the banks that carry arms to both sides, and a lighter piece in the middle
        /// </summary>
        private static void Howrah(CityBuilder b, Func<float, CityStyle, float[], CityRoad> way)
        {
            float middle = Flow(BRIDGE_Z);
            int steel = b.Paint(0x9AA3A6), dark = b.Paint(0x7C8689), deck = b.Concrete(0xA9A59A);
            way(18f, null, new[] { middle + HALF + 14f, BRIDGE_Z, middle + HALF + 6f, BRIDGE_Z });
            b.Bridge(middle + HALF + 7f, BRIDGE_Z, middle - HALF - 7f, BRIDGE_Z, 18f, 1.6f, deck, steel, 1f, false);
            way(18f, null, new[] { middle - HALF - 6f, BRIDGE_Z, middle - HALF - 14f, BRIDGE_Z });
            const float TOWER = 47f, END = 84f;
            float Top(float u)
            {
                if (u < TOWER)
                    return 16.5f + 31f * (float)Math.Pow(u / TOWER, 1.7);
                return 47.5f - 35f * (float)Math.Pow((u - TOWER) / (END - TOWER), 0.8);
            }
            float Low(float u) => u < TOWER ? 6.4f + 1.4f * (1f - u / TOWER) : 6.2f;
            b.At(middle, 0f, BRIDGE_Z, 0f, () =>
            {
                float[] spots = new float[13];
                for (int i = 0; i < 13; i++)
                    spots[i] = i <= 7 ? TOWER * i / 7f : TOWER + (END - TOWER) * (i - 7) / 5f;
                foreach (float side in new[] { -1f, 1f })
                    foreach (float face in new[] { -11.4f, 11.4f })
                    {
                        for (int i = 0; i < 12; i++)
                        {
                            float a = spots[i], c = spots[i + 1];
                            V3 up = new V3(side * a, Top(a), face), next = new V3(side * c, Top(c), face), low = new V3(side * a, Low(a), face), after = new V3(side * c, Low(c), face);
                            b.Beam(up, next, 1f, 1f, steel, false);
                            b.Beam(low, after, 0.9f, 0.9f, steel, false);
                            if (i > 0)
                                b.Beam(low, up, 0.7f, 0.7f, steel, false);
                            bool isOdd = i % 2 == 0;
                            b.Beam(isOdd ? low : up, isOdd ? next : after, 0.5f, 0.5f, dark, false);
                            if (Top(a) > 26f || Top(c) > 26f)
                            {
                                float half = (up.Y + low.Y) / 2f, other = (next.Y + after.Y) / 2f;
                                b.Beam(new V3(side * a, half, face), new V3(side * c, other, face), 0.4f, 0.4f, dark, false);
                                b.Beam(isOdd ? up : low, new V3(side * c, other, face), 0.35f, 0.35f, dark, false);
                            }
                        }
                        // The foot of the tower stands on a pier.
                        b.Box(side * TOWER, -9f, face, 5f, 14.4f, 4f, deck);
                        b.Box(side * TOWER, 5f, face, 1.8f, 42f, 1.8f, steel);
                        b.Box(side * END, 2f, face, 2.6f, 11f, 2.6f, deck);
                    }
                // What holds both sides together, high over the road
                foreach (float side in new[] { -1f, 1f })
                    for (int i = 1; i < 12; i++)
                    {
                        float u = spots[i], high = Top(u);
                        b.Box(side * u, high - 0.5f, 0f, 0.7f, 0.8f, 22.8f, steel, -1, 0f, false);
                        float next = spots[i + 1];
                        b.Beam(new V3(side * u, high, -11.4f), new V3(side * next, Top(next), 11.4f), 0.4f, 0.4f, dark, false);
                    }
                foreach (float side in new[] { -TOWER, TOWER })
                    for (int i = 0; i < 4; i++)
                    {
                        float y = 16f + i * 8f;
                        b.Box(side, y, 0f, 1f, 1f, 22.8f, steel, -1, 0f, false);
                        b.Beam(new V3(side, y, -11.4f), new V3(side, Math.Min(47f, y + 8f), 11.4f), 0.5f, 0.5f, dark, false);
                        b.Beam(new V3(side, y, 11.4f), new V3(side, Math.Min(47f, y + 8f), -11.4f), 0.5f, 0.5f, dark, false);
                    }
            });
            foreach (float side in new[] { -1f, 1f })
                foreach (float face in new[] { -11.4f, 11.4f })
                {
                    b.Reserve(middle + side * TOWER, BRIDGE_Z + face, 5f, 4f);
                    b.Reserve(middle + side * END, BRIDGE_Z + face, 3f, 3f);
                }
        }

        // The newer bridge: two gates, and cables like a fan
        private static void Setu(CityBuilder b, Func<float, CityStyle, float[], CityRoad> way, int white)
        {
            float middle = Flow(CABLE_Z);
            int cable = b.Paint(0xD9D2C0), tower = b.Paint(0xE3D9C2), deck = b.Concrete(0xB5AFA2);
            way(15f, null, new[] { middle + HALF + 14f, CABLE_Z, middle + HALF + 6f, CABLE_Z });
            b.Bridge(middle + HALF + 7f, CABLE_Z, middle - HALF - 7f, CABLE_Z, 15f, 2.4f, deck, white, 1f, false);
            way(15f, null, new[] { middle - HALF - 6f, CABLE_Z, middle - HALF - 14f, CABLE_Z });
            b.At(middle, 0f, CABLE_Z, 0f, () =>
            {
                foreach (float at in new[] { -27f, 27f })
                {
                    foreach (float face in new[] { -1f, 1f })
                    {
                        b.Box(at, -9f, face * 9.4f, 4f, 14f, 3f, deck);
                        b.Beam(new V3(at, 4f, face * 9.4f), new V3(at, 42f, face * 7.4f), 2f, 1.8f, tower);
                        for (int i = 1; i <= 7; i++)
                            foreach (float to in new[] { -1f, 1f })
                                b.Beam(new V3(at, 41f - i * 1.5f, face * 7.5f), new V3(at + to * i * 3.6f, 6.6f, face * 7.7f), 0.14f, 0.14f, cable, false);
                    }
                    foreach (float y in new[] { 18f, 33f, 40f })
                        b.Box(at, y, 0f, 1.6f, 1.8f, 16.4f, tower, -1, 0f, false);
                }
            });
        }

        /// <summary>
        /// The memorial of white marble: a large dome with a dark angel, four towers with small domes, and wings with columns
        /// </summary>
        private static void Victoria(CityBuilder b)
        {
            int marble = b.Stone(0xF4F0E6), wall = b.Haussmann(0xF4F0E6), pale = b.Paint(0xF6F3EA), dark = b.Paint(0x4A4E52), bronze = b.Paint(0x3A3F3A), roof = b.Concrete(0xE0DACB);
            void Turret(float x, float y, float z, float size, float high)
            {
                b.Box(x, y, z, size, high, size, marble);
                b.Box(x, y + high, z, size + 1f, 0.8f, size + 1f, pale);
                for (int i = 0; i < 8; i++)
                    b.Cylinder(x + CityMath.Sin(i * 45f + 22f) * size * 0.36f, y + high + 0.8f, z + CityMath.Cos(i * 45f + 22f) * size * 0.36f, 0.3f, 3.4f, pale, 6, false);
                b.Cylinder(x, y + high + 0.8f, z, size * 0.24f, 3.4f, dark, 8, false);
                b.Cylinder(x, y + high + 4.2f, z, size * 0.46f, 0.6f, pale, 12, false);
                b.Dome(x, y + high + 4.8f, z, size * 0.42f, size * 0.46f, marble, 12, false);
                b.Cylinder(x, y + high + 4.6f + size * 0.46f, z, 0.14f, 1.6f, dark, 6, false);
            }
            b.Landmark(VICTORIA_X, VICTORIA_Z, 180f, 72f, 50f, () =>
            {
                b.Box(0f, -1f, 0f, 70f, 2f, 46f, marble);
                foreach (float turn in new[] { 0f, 180f })
                    b.At(0f, 0f, 0f, turn, () => b.Ramp(0f, -0.1f, -24.4f, 16f, 1.1f, 3f, marble));
                b.Hall(0f, 1f, 0f, 44f, 13f, 30f, wall, roof);
                foreach (float side in new[] { -1f, 1f })
                {
                    // The wings with open galleries
                    b.Box(side * 27f, 1f, 0f, 9f, 8.6f, 20f, marble, roof);
                    foreach (float face in new[] { -12f, 12f })
                    {
                        b.Box(side * 27f, 8.4f, face, 12f, 1.2f, 4.4f, marble);
                        for (int i = 0; i < 4; i++)
                            b.Cylinder(side * (22f + i * 3.4f), 1f, face * 1.12f, 0.45f, 7.6f, pale, 10);
                    }
                    for (int i = 0; i < 7; i++)
                        b.Cylinder(side * 33f, 1f, -9f + i * 3f, 0.45f, 7.6f, pale, 10);
                    b.Box(side * 32f, 8.4f, 0f, 3f, 1.2f, 20f, marble);
                    foreach (float end in new[] { -1f, 1f })
                        Turret(side * 20f, 1f, end * 14f, 8f, 17f);
                }
                foreach (float turn in new[] { 0f, 180f })
                    b.At(0f, 0f, 0f, turn, () =>
                    {
                        // The gate: a deep round arch in a block that stands out
                        foreach (float x in new[] { -6.6f, 6.6f })
                            b.Box(x, 1f, -16.6f, 5f, 16f, 5f, marble);
                        b.Box(0f, 13f, -16.6f, 9f, 4f, 5f, marble);
                        b.Arch(0f, 8.4f, -19f, 4f, 4f, 0.8f, 0.8f, pale, 0f, 14, false);
                        b.Box(0f, 17f, -16.6f, 19f, 0.9f, 6f, pale);
                        b.Gable(0f, 17.9f, -16.6f, 5f, 11f, 2f, pale, marble, 90f);
                        b.Slab(0f, 1f, -15f, 4f, 6.4f, 0.1f, dark);
                        foreach (float x in new[] { -1f, 1f })
                            b.Dome(x * 7.6f, 17.9f, -16.6f, 1.6f, 1.9f, marble, 10, false);
                        for (int i = 0; i < 2; i++)
                            foreach (float x in new[] { -1f, 1f })
                            {
                                b.Slab(x * 6.6f, 3f + i * 7f, -19.1f, 1.8f, 4f, 0.12f, dark);
                                b.Arch(x * 6.6f, 7f + i * 7f, -19.2f, 1f, 1f, 0.3f, 0.2f, pale, 0f, 8, false);
                            }
                    });
                // The drum with its columns, and the dome
                b.Box(0f, 14f, 0f, 24f, 4f, 24f, marble);
                b.Cylinder(0f, 18f, 0f, 9.6f, 1f, pale, 24);
                b.Cylinder(0f, 19f, 0f, 7.6f, 6.4f, marble, 24);
                for (int i = 0; i < 16; i++)
                {
                    b.Cylinder(CityMath.Sin(i * 22.5f) * 8.9f, 19f, CityMath.Cos(i * 22.5f) * 8.9f, 0.4f, 5.6f, pale, 8, false);
                    b.At(0f, 19f, 0f, i * 22.5f + 11f, () => b.Slab(0f, 1f, -7.55f, 1.2f, 3.4f, 0.12f, dark));
                }
                b.Cylinder(0f, 24.6f, 0f, 9.6f, 1f, pale, 24);
                b.Cylinder(0f, 25.6f, 0f, 8.4f, 1.4f, marble, 24);
                b.Dome(0f, 27f, 0f, 8.2f, 8.8f, marble, 24);
                b.Cylinder(0f, 35.4f, 0f, 1.5f, 2.4f, pale, 10, false);
                b.Dome(0f, 37.8f, 0f, 1.6f, 1.3f, marble, 10, false);
                // The angel with her trumpet
                b.Taper(0f, 39f, 0f, 1.2f, 1.2f, 2.8f, 0.6f, 0.5f, bronze, -1, 0f, false);
                b.Dome(0f, 41.8f, 0f, 0.32f, 0.7f, bronze, 8, false);
                foreach (float side in new[] { -1f, 1f })
                    b.Beam(new V3(0f, 41.2f, 0.2f), new V3(side * 1.7f, 42.6f, 1f), 0.8f, 0.14f, bronze, false);
                b.Beam(new V3(0f, 41.4f, 0f), new V3(0.3f, 42.3f, -1.5f), 0.14f, 0.14f, bronze, false);
            });
            foreach (float side in new[] { -1f, 1f })
                Pool(b, VICTORIA_X + side * 28f, VICTORIA_Z + 42f, 0f, 24f, 18f, marble);
        }

        // The red offices with white figures on the roof
        private static void Writers(CityBuilder b)
        {
            int wall = b.Brick(0xA8402E, 0xC9785A), plain = b.Plaster(0xB04A34), trim = b.Stone(0xE3D3B0), dark = b.Paint(0x3A3F42), green = b.Paint(0x3F6A4A), figure = b.Paint(0xF4F0E6);
            b.Landmark(TANK_X - 4f, TANK_Z + 54f, 0f, 84f, 20f, () =>
            {
                b.Hall(0f, -1f, 2f, 82f, 15f, 14f, wall, b.Concrete(0xB5A994));
                foreach (float x in new[] { -38f, 0f, 38f })
                {
                    float wide = x == 0f ? 18f : 9f;
                    b.Box(x, -1f, -5.6f, wide, 16f, 3.4f, plain);
                    for (int i = 0; i < 4; i++)
                        b.Cylinder(x + (i - 1.5f) * wide / 4.4f, 4.6f, -7.6f, 0.5f, 8f, trim, 10, false);
                    b.Box(x, 4f, -7.4f, wide, 0.6f, 1.4f, trim);
                    b.Box(x, 12.6f, -7.2f, wide + 0.8f, 1f, 2f, trim);
                    b.Gable(x, 15f, -5.8f, 4f, wide + 0.6f, x == 0f ? 3.6f : 2.2f, trim, plain, 90f);
                    b.Slab(x, 0f, -7.3f, 2.2f, 3.4f, 0.1f, dark);
                }
                b.Taper(0f, 18.4f, -6f, 1.1f, 1f, 2f, 0.7f, 0.5f, figure, -1, 0f, false);
                b.Dome(0f, 20.4f, -6f, 0.3f, 0.6f, figure, 8, false);
                foreach (float side in new[] { -1f, 1f })
                    for (int i = 0; i < 8; i++)
                    {
                        float x = side * (11f + i * 3.1f);
                        for (int floor = 0; floor < 3; floor++)
                        {
                            b.Slab(x, 1f + floor * 4.6f, -5f, 1.5f, 2.9f, 0.14f, green);
                            b.Arch(x, 3.9f + floor * 4.6f, -5.1f, 0.85f, 0.7f, 0.24f, 0.2f, trim, 0f, 8, false);
                        }
                        b.Cylinder(x + 1.55f, 13.9f, -4.8f, 0.3f, 1.5f, trim, 6, false);
                    }
                b.Box(0f, 13.8f, -5.2f, 82.6f, 0.6f, 0.8f, trim, -1, 0f, false);
            });
        }

        // The post office with its tall columns and high white dome
        private static void Post(CityBuilder b)
        {
            b.DomeHall(-112f, 126f, 0f, 24f, 32f, 13f, 6.4f, b.Plaster(0xF4F0E6), b.Stone(0xF0EBDC), b.Plaster(0xF0EBDC));
        }

        /// <summary>
        /// The station of red brick with its eight square towers
        /// </summary>
        private static void Station(CityBuilder b)
        {
            int wall = b.Brick(0xA84A38, 0xD9C0A0), plain = b.Plaster(0xB0523C), trim = b.Stone(0xE3D3B0), roof = b.Corrugated(0x7A7F82), dark = b.Paint(0x3A3F42), cap = b.RoofTiles(0x8A3A2E), face = b.Paint(0xF4F0E2);
            b.Landmark(-300f, 94f, 270f, 72f, 34f, () =>
            {
                b.Hall(0f, -1f, 4f, 70f, 11f, 22f, wall, roof);
                foreach (float x in new[] { -32f, -12f, 12f, 32f })
                {
                    b.Box(x, -1f, -8f, 7f, 21f, 7f, plain);
                    b.Box(x, 20f, -8f, 8f, 0.9f, 8f, trim);
                    b.Taper(x, 20.9f, -8f, 8f, 8f, 4f, 0.4f, 0.4f, cap);
                    foreach (float level in new[] { 11f, 15.4f })
                        for (int side = 0; side < 4; side++)
                            b.At(x, level, -8f, side * 90f, () =>
                            {
                                foreach (float at in new[] { -1.5f, 1.5f })
                                {
                                    b.Slab(at, 0f, -3.5f, 1.1f, 2.4f, 0.1f, dark);
                                    b.Arch(at, 2.4f, -3.56f, 0.65f, 0.6f, 0.24f, 0.2f, trim, 0f, 8, false);
                                }
                            });
                    b.Box(x, 9.4f, -8f, 7.6f, 0.7f, 7.6f, trim);
                }
                // The gate with the clock between the towers in the middle
                b.Box(0f, 7f, -8f, 17f, 7f, 5f, plain);
                b.Gable(0f, 14f, -8f, 5f, 17f, 3.4f, cap, plain, 90f);
                b.Arch(0f, 4f, -10.6f, 5f, 3.4f, 0.7f, 0.5f, trim, 0f, 14, false);
                b.Disc(0f, 11.4f, -10.56f, 1.8f, dark, 18);
                b.Disc(0f, 11.4f, -10.64f, 1.55f, face, 18);
                b.Box(0f, 11.3f, -10.74f, 0.2f, 1.3f, 0.08f, dark, -1, 0f, false);
                b.Box(0.4f, 11.3f, -10.74f, 0.9f, 0.2f, 0.08f, dark, -1, 0f, false);
                b.Sign("HOWRAH", 0f, 8.2f, -10.6f, 0f, 1.2f, face);
                foreach (float side in new[] { -22f, 22f })
                {
                    b.Box(side, 5f, -7.4f, 13f, 0.5f, 6f, trim);
                    for (int i = 0; i < 4; i++)
                        b.Box(side - 5f + i * 3.4f, -0.5f, -10f, 0.5f, 5.6f, 0.5f, trim);
                }
            });
        }

        // One of the small towers of the temple: a ribbed body with a high curved cap
        private static void Spire(CityBuilder b, float x, float y, float z, float size, int wall, int roof, int gold)
        {
            b.Box(x, y, z, size, size * 0.9f, size, wall);
            for (int side = 0; side < 4; side++)
                b.At(x, y, z, side * 90f, () => b.Arch(0f, size * 0.3f, -size / 2f - 0.05f, size * 0.26f, size * 0.3f, 0.2f, 0.2f, roof, 0f, 8, false));
            b.Box(x, y + size * 0.9f, z, size * 1.16f, 0.3f, size * 1.16f, roof, -1, 0f, false);
            float s = size / 2f;
            b.Round(x, y + size * 0.9f + 0.3f, z, 12, wall, false, s * 1f, 0f, s * 1.02f, s * 0.7f, s * 0.86f, s * 1.5f, s * 0.5f, s * 2.2f, s * 0.2f, s * 2.6f, s * 0.28f, s * 2.8f, 0.04f, s * 3.2f);
            for (int i = 0; i < 6; i++)
                b.At(x, y + size * 0.9f + 0.3f, z, i * 60f, () => b.Beam(new V3(0f, 0f, -s * 1.03f), new V3(0f, s * 1.5f, -s * 0.9f), 0.24f, 0.24f, roof, false));
            b.Cylinder(x, y + size * 0.9f + 0.3f + s * 3.1f, z, 0.08f, 1.1f, gold, 6, false);
        }

        /// <summary>
        /// The temple with nine spires on three floors, on a high platform at the river
        /// </summary>
        private static void Temple(CityBuilder b)
        {
            int wall = b.Plaster(0xF4EAD2), red = b.Paint(0xB0392E), gold = b.Paint(0xE0AE2E), dark = b.Paint(0x5A3A2A), stone = b.Stone(0xD9CDB4);
            b.Landmark(TEMPLE_X + 2f, TEMPLE_Z + 4f, 180f, 30f, 32f, () =>
            {
                b.Box(0f, -1f, 0f, 28f, 3f, 28f, stone);
                b.Ramp(0f, -0.1f, -16f, 9f, 2.1f, 4.4f, stone);
                void Floor(float y, float size, float high, float turret)
                {
                    b.Box(0f, y, 0f, size, high, size, wall);
                    for (int side = 0; side < 4; side++)
                        b.At(0f, y, 0f, side * 90f, () =>
                        {
                            int count = size > 15f ? 5 : 3;
                            for (int i = 0; i < count; i++)
                            {
                                float at = (i - (count - 1) / 2f) * size / (count + 0.4f);
                                b.Slab(at, 0f, -size / 2f, size / count * 0.42f, high * 0.5f, 0.12f, dark);
                                b.Arch(at, high * 0.5f, -size / 2f - 0.1f, size / count * 0.24f, high * 0.18f, 0.24f, 0.24f, red, 0f, 8, false);
                            }
                            // The eaves bend down at both ends.
                            for (int i = 0; i < 10; i++)
                            {
                                float from = (i / 10f - 0.5f) * 2f, to = ((i + 1) / 10f - 0.5f) * 2f, half = size / 2f + 0.5f;
                                b.Beam(new V3(from * half, high + 0.9f - from * from * 1f, -half + 0.3f), new V3(to * half, high + 0.9f - to * to * 1f, -half + 0.3f), 1f, 0.45f, red, false);
                            }
                        });
                    if (turret > 0f)
                        foreach (float x in new[] { -1f, 1f })
                            foreach (float z in new[] { -1f, 1f })
                                Spire(b, x * (size / 2f - turret * 0.6f), y + high, z * (size / 2f - turret * 0.6f), turret, wall, red, gold);
                }
                Floor(2f, 19f, 7.4f, 3.4f);
                Floor(9.4f, 12.6f, 5.6f, 2.9f);
                Spire(b, 0f, 15f, 0f, 6.4f, wall, red, gold);
            });
            // The row of small temples along the river
            for (int i = 0; i < 5; i++)
            {
                float z = TEMPLE_Z - 24f + i * 12f;
                b.OnGround(TEMPLE_X - 29f, z, 90f, () =>
                {
                    b.Box(0f, -0.6f, 0f, 6f, 1.2f, 6f, stone);
                    Spire(b, 0f, 0.6f, 0f, 4.4f, wall, red, gold);
                });
                b.Reserve(TEMPLE_X - 29f, z, 6.4f, 6.4f);
            }
        }

        // The round white tower at the edge of the park
        private static void Minar(CityBuilder b, int white)
        {
            int dark = b.Paint(0x3A3F42), trim = b.Paint(0xD9D0BC);
            b.OnGround(18f, 36f, 0f, () =>
            {
                b.Box(0f, -0.6f, 0f, 8f, 1.6f, 8f, trim);
                b.Box(0f, 1f, 0f, 6f, 5f, 6f, white);
                b.Box(0f, 6f, 0f, 6.8f, 0.6f, 6.8f, trim);
                b.Round(0f, 6.6f, 0f, 16, white, true, 2.3f, 0f, 1.7f, 30f);
                foreach (float y in new[] { 27f, 36f })
                {
                    b.Round(0f, y, 0f, 16, trim, false, 1.9f, 0f, 2.9f, 0.9f, 2.9f, 1.9f, 2.7f, 1.9f);
                    b.Cylinder(0f, y + 0.7f, 0f, 2.7f, 0.3f, trim, 16, false);
                }
                b.Cylinder(0f, 36.6f, 0f, 1.4f, 4f, white, 14, false);
                b.Dome(0f, 40.6f, 0f, 1.7f, 2f, trim, 14, false);
                for (int side = 0; side < 4; side++)
                    b.At(0f, 1f, 0f, side * 90f, () => b.Slab(0f, 0f, -3f, 1.6f, 3.2f, 0.1f, dark));
            });
            b.Reserve(18f, 36f, 8.4f, 8.4f);
        }

        // The tall square tower over the white cathedral
        private static void Steeple(CityBuilder b, float x, float z, int white)
        {
            int wall = b.Stone(0xF4EFE2), dark = b.Paint(0x4A4640);
            b.OnGround(x, z, 0f, () =>
            {
                b.Box(0f, 12f, 0f, 8f, 24f, 8f, wall);
                for (int side = 0; side < 4; side++)
                    b.At(0f, 0f, 0f, side * 90f, () =>
                    {
                        foreach (float at in new[] { -2.1f, 0f, 2.1f })
                            b.Slab(at, 26f, -4f, 1f, 7f, 0.12f, dark);
                        b.Slab(0f, 24f, -4f, 8.4f, 0.6f, 0.4f, white, false);
                    });
                foreach (float a in new[] { -3.7f, 3.7f })
                    foreach (float c in new[] { -3.7f, 3.7f })
                    {
                        b.Box(a, 12f, c, 1.5f, 25.6f, 1.5f, white, -1, 0f, false);
                        b.Taper(a, 37.6f, c, 1.5f, 1.5f, 4.4f, 0.05f, 0.05f, white, -1, 0f, false);
                    }
            });
        }

        // The temple of Kali: a hut with a round roof on top of another one
        private static void Kali(CityBuilder b)
        {
            int wall = b.Plaster(0xF0E8D4), roof = b.Paint(0xC9CFD0), red = b.Paint(0xB0392E), gold = b.Paint(0xE0AE2E), dark = b.Paint(0x5A3A2A), stone = b.Stone(0xD9CDB4), green = b.Paint(0x3F8A5A);
            b.Landmark(150f, -232f, 270f, 20f, 20f, () =>
            {
                b.Box(0f, -1f, 0f, 18f, 1.8f, 18f, stone);
                void Hut(float y, float size, float high)
                {
                    b.Box(0f, y, 0f, size, high, size, wall);
                    // Each side of the roof swells outward.
                    float from = size / 2f + 0.7f;
                    b.Box(0f, y + high, 0f, from * 2f, 0.4f, from * 2f, red);
                    float[] sizes = { 0.94f, 0.82f, 0.62f, 0.34f }, heights = { 0.14f, 0.13f, 0.1f, 0.06f };
                    float at = y + high + 0.4f, old = from;
                    for (int i = 0; i < 4; i++)
                    {
                        float next = from * sizes[i];
                        b.Taper(0f, at, 0f, old * 2f, old * 2f, heights[i] * size, next * 2f, next * 2f, i == 0 ? green : roof);
                        at += heights[i] * size;
                        old = next;
                    }
                }
                Hut(0.8f, 12f, 6f);
                Hut(10.4f, 7f, 3f);
                foreach (float x in new[] { -1f, 0f, 1f })
                    b.Cylinder(x, 15.6f, 0f, 0.14f, x == 0f ? 3f : 2.2f, gold, 6, false);
                for (int side = 0; side < 4; side++)
                    b.At(0f, 0.8f, 0f, side * 90f, () =>
                    {
                        foreach (float x in new[] { -3.6f, 0f, 3.6f })
                        {
                            b.Slab(x, 0f, -6f, 1.7f, 3.2f, 0.12f, dark);
                            b.Arch(x, 3.2f, -6.1f, 1f, 1f, 0.3f, 0.24f, red, 0f, 8, false);
                        }
                    });
            });
        }

        // A mast with many lights at the stadium
        private static void Lamp(CityBuilder b, float x, float z)
        {
            int steel = b.Paint(0xA9B0B4), light = b.Paint(0xF6F4E0);
            b.OnGround(x, z, CityBuilder.Direction(x, z, EDEN_X, EDEN_Z), () =>
            {
                b.Cylinder(0f, -0.5f, 0f, 0.6f, 42f, steel, 8);
                b.Box(0f, 38f, 0f, 8f, 6f, 0.5f, steel, -1, 0f, false);
                for (int i = 0; i < 12; i++)
                    b.Box(-3f + i % 4 * 2f, 38.6f + i / 4 * 1.9f, 0f, 1.2f, 1.2f, 0.9f, light, -1, 0f, false);
            });
            b.Reserve(x, z, 2f, 2f);
        }

        // An old tram of two cars
        private static void Tram(CityBuilder b, float x, float z, float yaw)
        {
            int body = b.Paint(b.Random.Pick(0x2F6FA8, 0xB0402E, 0x3F7A4A)), cream = b.Paint(0xF0E3C0), glass = b.Paint(0x35424C), dark = b.Paint(0x3A3C3E);
            b.OnGround(x, z, yaw, () =>
            {
                foreach (float at in new[] { -4.6f, 4.6f })
                {
                    b.Box(0f, 0.6f, at, 2.3f, 1f, 8.4f, body);
                    b.Box(0f, 1.6f, at, 2.3f, 1.3f, 8.4f, cream);
                    b.Box(0f, 1.75f, at, 2.36f, 0.85f, 7.6f, glass, -1, 0f, false);
                    for (int i = 0; i < 6; i++)
                        b.Box(0f, 1.7f, at - 3.5f + i * 1.4f, 2.4f, 1f, 0.16f, cream, -1, 0f, false);
                    b.Taper(0f, 2.9f, at, 2.5f, 8.6f, 0.45f, 1.5f, 7.8f, cream, -1, 0f, false);
                    b.Box(0f, 0.15f, at, 1.9f, 0.5f, 5f, dark, -1, 0f, false);
                    foreach (float end in new[] { -2.2f, 2.2f })
                        b.Box(0f, -0.05f, at + end, 1.7f, 0.6f, 0.8f, dark, -1, 0f, false);
                }
                b.Box(0f, 0.5f, 0f, 0.3f, 0.3f, 1.6f, dark, -1, 0f, false);
                b.Beam(new V3(0f, 3.3f, -4f), new V3(0f, 4.9f, -1.6f), 0.1f, 0.1f, dark, false);
            });
            b.MarkProp(x, z, 2.8f, 18.4f, yaw);
        }
    }
}

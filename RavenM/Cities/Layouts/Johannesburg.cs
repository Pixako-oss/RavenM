using System;
using static RavenM.Cities.Layouts.Shared;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Johannesburg on the gold: the tower of Hillbrow, the round Ponte, the bridge of Nelson Mandela over the rail yard, the painted
    /// cooling towers and small houses of Soweto, the stadium like a calabash, and the yellow hills of sand from the mines.
    /// </summary>
    public static class Johannesburg
    {
        private const float HILLBROW_X = -24f, HILLBROW_Z = 196f, PONTE_X = 128f, PONTE_Z = 186f, MANDELA_X = -124f, YARD_Z = -12f, YARD = 26f, FIELD_X = -208f, FIELD_Z = -226f, COOL_X = -268f, COOL_Z = -104f, CARLTON_X = 62f, CARLTON_Z = -142f, MINE_X = 226f, MINE_Z = -232f, SANDTON_X = 246f, SANDTON_Z = 116f, COURT_X = 42f, COURT_Z = 92f, STATION_X = 104f;

        // How deep the yard lies. Both of its ends go up to the streets.
        private static float Yard(float x, float z) => CityMath.Smooth(YARD + 1f, YARD - 1f, Math.Abs(z - YARD_Z)) * CityMath.Smooth(62f, 6f, x) * CityMath.Smooth(-336f, -290f, x);

        private static float Dump(float x, float z) => CityMath.Smooth(64f, 42f, Math.Max(Math.Abs(x - MINE_X - 34f) * 0.9f + CityMath.Sin(z * 4f) * 3f, Math.Abs(z - MINE_Z + 8f) * 1.15f + CityMath.Sin(x * 5f) * 3f));

        public static CityMap Build()
        {
            var b = new CityBuilder("johannesburg", "Johannesburg", 1987);
            // The jacarandas are purple.
            b.Blossoms = new[] { 0x9A7AD0, 0xA98ADC, 0x8A6AC4 };
            b.Grows(CityTree.Round, CityTree.Blossom, CityTree.Acacia, CityTree.Blossom);
            b.Grows(CityTree.Bush, CityTree.Bush, CityTree.Bush);
            b.Meadow = new CityMeadow { Height = 0.5f, Plants = new[] { CityTree.Bush }, Planted = 0.14f, Flowers = new[] { 0xF2C84B, 0xF2EFE2, 0xE98A3A }, Blooming = 0.14f };
            int paving = b.Paving(0xB5AA98), asphalt = b.Asphalt, grass = b.Grass(0x8C9F50, 0x748840), dry = b.Grass(0xB5A562, 0x9C8C4E), dump = b.Sand(0xDCC07A, 0xCBAE66), earth = b.Dirt(0xA8704A, 0x945E3C), gravel = b.Dirt(0x8A8078, 0x746A62), tiles = b.Paving(0xCDBFA4), white = b.Paint(0xF2EFE6), stone = b.Stone(0xA8947A), deck = b.Concrete(0xB5AFA4);
            b.Landscape((x, z) => 5f + CityMath.Fractal(x / 90f, z / 90f, 5, 2) * 0.7f + CityMath.Smooth(60f, 190f, z) * 7f - Yard(x, z) * 4.3f + Dump(x, z) * 13f, paving);
            bool InCourt(float x, float z) => In(x, z, COURT_X, COURT_Z, 44f, 32f);
            b.Cover(dry, (x, z, h) => x < -140f && z < -40f && CityMath.Fractal(x / 40f, z / 40f, 9, 2) > 0.5f || x > 140f && z < -160f);
            b.Cover(grass, (x, z, h) => InCourt(x, z) || In(x, z, FIELD_X, FIELD_Z, 66f, 58f) || In(x, z, COOL_X, COOL_Z, 42f, 34f) || Away(x, z, HILLBROW_X, HILLBROW_Z) < 30f);
            b.Cover(dump, (x, z, h) => Dump(x, z) > 0.02f);
            b.Cover(gravel, (x, z, h) => Math.Abs(z - YARD_Z) < YARD && x < 62f && x > -340f);
            b.Cover(earth, (x, z, h) => In(x, z, 166f, -232f, 24f, 40f));
            b.Cover(tiles, (x, z, h) => In(x, z, SANDTON_X, SANDTON_Z, 34f, 30f) || In(x, z, -70f, -96f, 30f, 24f) || InCourt(x, z) && Math.Abs(x - COURT_X) < 8f);
            b.NoHouses = (x, z) => Math.Abs(z - YARD_Z) < YARD + 8f && x < 150f || InCourt(x, z) || In(x, z, FIELD_X, FIELD_Z, 68f, 60f) || In(x, z, COOL_X, COOL_Z, 44f, 36f) || Away(x, z, HILLBROW_X, HILLBROW_Z) < 32f || Away(x, z, PONTE_X, PONTE_Z) < 30f || In(x, z, CARLTON_X, CARLTON_Z, 24f, 24f) || In(x, z, SANDTON_X, SANDTON_Z, 36f, 46f) || In(x, z, -70f, -96f, 32f, 26f) || Dump(x, z) > 0f || In(x, z, 166f, -232f, 30f, 44f) || In(x, z, -66f, -148f, 17f, 15f) || In(x, z, 10f, -96f, 15f, 15f);

            string[] signs = { "BRAAI", "BILTONG", "SPAZA", "VETKOEK", "TAXI", "HOTEL", "CASH STORE", "MUTI", "TAVERN", "JAZZ", "BUTCHERY", "AIRTIME" };
            int[] shops = { b.Shops(0x3A4450, 0xE9B93A), b.Shops(0x5A4438, 0xC9302E), b.Shops(0x2F5A4A, 0xF0EBDF), b.Shops(0x35506A, 0x2F8A5A) };
            int[] sheets = { b.Corrugated(0x9A5A40), b.Corrugated(0x8A8F90), b.Corrugated(0x5A7A6A), b.Corrugated(0xB08A6A) };
            int[] flat = { b.Concrete(0xB0A898), b.Concrete(0x9C9486) };
            var soweto = new CityStyle
            {
                Walls = new[] { b.Brick(0xB5694A, 0xD3B594), b.Plaster(0xE9CFA0), b.Plaster(0xA9C0C4), b.Plaster(0xD99A70), b.Plaster(0xEFE2C8), b.Plaster(0xB5C48A) }, Shops = shops, Signs = signs, Roof = CityRoof.Gable, Roofs = sheets, Trim = white, Accents = new[] { b.Paint(0x3F6F8A), b.Paint(0x8A3A30), b.Paint(0x3F7A5A) }, Inside = b.Plaster(0xEAE0C8),
                Window = CityWindow.Sills, MinFloors = 1, MaxFloors = 1, MinWidth = 9f, MaxWidth = 12f, MinDepth = 8f, MaxDepth = 10f, Sidewalk = 4f, Behind = 1f, Alleys = 0.3f, Tables = 0.2f,
            };
            var town = new CityStyle
            {
                Walls = new[] { b.Brick(0xB06A4C, 0xD9C0A0), b.Concrete(0xC4BBAA), b.Windows(0xDDD3BE), b.Plaster(0xE9DCC0), b.Haussmann(0xD9C6A0), b.Brick(0x9A5A44, 0xCDB49A) }, Shops = shops, Signs = signs, Roofs = flat, Trim = b.Paint(0xE6DECC), Accents = new[] { b.Paint(0x4A5A6A), b.Paint(0x6A4A3A) }, Inside = b.Plaster(0xEFE6D0),
                Window = CityWindow.Balconies, MinFloors = 4, MaxFloors = 9, MinWidth = 14f, MaxWidth = 21f, Sidewalk = 5f, Behind = 0.6f, Alleys = 0.14f, Coolers = 0.4f, Banners = 0.35f, Tanks = 0.15f, Tables = 0.2f,
            };
            var glass = new CityStyle
            {
                Walls = new[] { b.Glass(0x6F98A8, 0xDDD9CF), b.Glass(0x4F7888, 0xCDD0CA), b.Windows(0xE3DCCB), b.Glass(0xA08A5A, 0xE3D6B4) }, Shops = shops, Signs = signs, Roofs = flat, Trim = white, Accents = new[] { b.Paint(0x6A7A84) }, Inside = b.Plaster(0xEFE9DA),
                Window = CityWindow.Lines, MinFloors = 7, MaxFloors = 16, MinWidth = 17f, MaxWidth = 23f, Sidewalk = 7f, Behind = 0.5f, Alleys = 0.3f, Others = new[] { town }, Mix = 0.35f,
            };
            b.Horizon(b.Grass(0xA89C5E, 0x90844C), soweto, 0.04f);

            CityRoad Way(float width, CityStyle style, params float[] spots) => b.Road(width, style, asphalt, paving, spots);
            const float NORTH = YARD_Z + YARD + 14f, SOUTH = YARD_Z - YARD - 14f;
            // Along the yard
            var smit = Way(15f, town, -384f, 20f, -330f, NORTH, -230f, NORTH, MANDELA_X, NORTH, -30f, NORTH, 72f, NORTH, 160f, NORTH, 290f, NORTH, 384f, NORTH);
            Way(15f, town, -384f, -46f, -330f, SOUTH, -230f, SOUTH, MANDELA_X, SOUTH, -30f, SOUTH, 72f, SOUTH, 160f, SOUTH, 290f, SOUTH, 384f, SOUTH);
            Way(13f, null, 72f, NORTH, 72f, SOUTH);
            // North
            Way(14f, town, -230f, NORTH, -230f, 142f, -232f, 244f, -232f, 384f);
            Way(15f, town, MANDELA_X, NORTH, MANDELA_X, 142f, -126f, 244f, -126f, 384f);
            var rissik = Way(15f, town, -30f, NORTH, -30f, 142f);
            Way(15f, null, -30f, 142f, 10f, 150f);
            Way(14f, null, -30f, 142f, -64f, 166f, -66f, 220f, -52f, 244f);
            Way(14f, null, 10f, 150f, 20f, 190f, 18f, 244f);
            Way(14f, town, -384f, 142f, -230f, 142f, MANDELA_X, 142f, -30f, 142f);
            Way(14f, town, 10f, 150f, 92f, 142f, 160f, 142f, 200f, 142f);
            Way(14f, town, -384f, 246f, -232f, 244f, -126f, 244f, -52f, 244f, 18f, 244f, 92f, 246f, 166f, 244f, 290f, 242f, 384f, 242f);
            Way(14f, town, 92f, NORTH, 92f, 142f, 92f, 246f, 92f, 384f);
            Way(14f, town, 160f, NORTH, 160f, 142f, 166f, 244f, 166f, 384f);
            Way(14f, town, -20f, 244f, -20f, 384f);
            Way(13f, town, -230f, 86f, MANDELA_X, 86f, -30f, 84f);
            // Sandton
            Way(15f, glass, 290f, SOUTH, 290f, NORTH, 290f, 142f, 290f, 242f, 290f, 384f);
            Way(14f, glass, 200f, NORTH, 200f, 142f, 202f, 190f, 290f, 190f);
            // The center
            Way(15f, glass, -30f, SOUTH, -30f, -124f, -30f, -186f, -28f, -290f, -28f, -384f);
            Way(14f, glass, 28f, SOUTH, 28f, -124f, 28f, -186f);
            var commissioner = Way(16f, glass, -110f, -124f, -30f, -124f, 28f, -124f);
            Way(15f, glass, 28f, -186f, 96f, -186f, 130f, -180f);
            Way(15f, glass, 28f, -104f, 96f, -104f, 160f, -106f, 290f, -106f, 384f, -106f);
            Way(14f, glass, 96f, SOUTH, 96f, -104f, 96f, -186f, 96f, -290f, 96f, -384f);
            Way(14f, town, 160f, SOUTH, 160f, -106f, 160f, -172f, 290f, -172f);
            Way(14f, town, 290f, SOUTH, 290f, -106f, 290f, -172f, 340f, -190f, 384f, -190f);
            Way(14f, town, -110f, -186f, -30f, -186f, 28f, -186f);
            Way(14f, null, 130f, -180f, 160f, -172f);
            Way(14f, town, MANDELA_X, SOUTH, -116f, -76f, -110f, -124f, -110f, -186f, -116f, -296f, -116f, -384f);
            Way(15f, town, -384f, -296f, -290f, -298f, -116f, -296f, -28f, -290f, 96f, -290f, 190f, -300f, 384f, -302f);
            // Soweto
            Way(13f, soweto, -230f, SOUTH, -214f, -76f, -212f, -152f);
            Way(13f, soweto, -330f, SOUTH, -326f, -150f, -294f, -158f, -290f, -298f, -290f, -384f);
            Way(13f, soweto, -384f, -152f, -326f, -150f, -212f, -152f, -110f, -150f);
            Way(11f, soweto, -160f, SOUTH, -160f, -151f);
            Way(11f, soweto, -214f, -96f, -113f, -100f);
            Way(11f, soweto, -384f, -226f, -292f, -226f);
            Way(11f, soweto, -336f, -152f, -338f, -298f);

            b.Quay(stone, 5f, -296f, YARD_Z + YARD, 10f, YARD_Z + YARD);
            b.Quay(stone, 5f, 10f, YARD_Z - YARD, -296f, YARD_Z - YARD);
            void Over(float x, float width, CityBridge kind)
            {
                Way(width, null, x, NORTH, x, YARD_Z + YARD + 1f);
                b.Bridge(x, YARD_Z + YARD + 2f, x, YARD_Z - YARD - 2f, width, x == MANDELA_X ? 2.6f : 1.6f, deck, white, 1f, x != MANDELA_X, kind);
                Way(width, null, x, YARD_Z - YARD - 1f, x, SOUTH);
            }
            Over(-230f, 13f, CityBridge.Plain);
            Over(MANDELA_X, 15f, CityBridge.Plain);
            Over(-30f, 15f, CityBridge.Plain);
            Mandela(b, white);
            Trains(b);

            int soccer = b.Point("Soccer City", FIELD_X + 62f, FIELD_Z + 48f, -1, 7f);
            int orlando = b.Point("Orlando Towers", COOL_X + 2f, COOL_Z - 26f, 0, 9f, 18f, 90f);
            int reef = b.Point("Gold Reef City", 160f, -206f, -1, 9f);
            int market = b.Point("Newtown", -70f, -92f, -1, 9f);
            int carlton = b.Point("Carlton Centre", 62f, -106f, -1, 9f);
            int maboneng = b.Point("Maboneng", 200f, -106f, -1, 9f);
            int turffontein = b.Point("Turffontein", 34f, -290f, -1, 9f);
            int bridge = b.Point("Braamfontein", -100f, NORTH, -1, 9f);
            int auckland = b.Point("Auckland Park", -231f, 142f, -1, 9f);
            int park = b.Point("Park Station", 72f, NORTH + 4f, -1, 8f);
            int court = b.Point("Constitution Hill", COURT_X - 4f, COURT_Z + 24f, -1, 7f);
            int parktown = b.Point("Parktown", -126f, 244f, -1, 9f);
            int hillbrow = b.Point("Hillbrow", 54f, 200f, -1, 9f);
            int sandton = b.Point("Sandton", SANDTON_X, SANDTON_Z - 4f, 1, 11f, 18f, 90f);
            b.Link(orlando, soccer, orlando, market, orlando, bridge, soccer, turffontein, soccer, market, turffontein, reef, turffontein, carlton, reef, maboneng, reef, carlton, market, carlton, market, bridge, carlton, park, carlton, maboneng, maboneng, sandton, maboneng, park, bridge, park, bridge, auckland, bridge, court, auckland, parktown, parktown, hillbrow, park, court, court, hillbrow, court, sandton, hillbrow, sandton);

            Hillbrow(b);
            Ponte(b);
            Calabash(b);
            Cooling(b);
            Mine(b);
            Sandton(b, white);
            Court(b);
            b.Skyscraper(CARLTON_X, CARLTON_Z, 34f, 34f, 152f, b.Windows(0xCDC3AE, 0x4A5052), deck, 1);
            b.Skyscraper(10f, -96f, 22f, 22f, 92f, b.Glass(0x4F7888, 0xCDD0CA), white, 2);
            b.DomeHall(-66f, -148f, 0f, 32f, 24f, 9f, 0f, b.Brick(0xB06A4C, 0xD9C0A0), b.Plaster(0xE6DCC4), sheets[0]);
            Arcades(b, STATION_X + 8f, YARD_Z + 2f, 0f, 54f, 26f, 10f, b.Brick(0xB06A4C, 0xD9C0A0), b.Plaster(0xC98A66), b.Paint(0xE6DECC), sheets[0], -1, true);
            b.Market(-88f, -74f, 90f, 1, 3, 0xC9302E, 0xE9B93A, 0x2F8A5A);
            b.Market(226f, -74f, 0f, 1, 4, 0xC9302E, 0xE9B93A, 0x2F8A5A, 0x3E7FC4);

            Army(b, orlando, sandton, new[] { carlton, hillbrow }, new[] { market, court, maboneng }, new[] { bridge, turffontein, park }, new[] { soccer, reef, auckland, parktown });
            b.VehicleAt(CityVehicleType.TransportHelicopter, COOL_X + 30f, COOL_Z - 26f, 0f);
            b.VehicleAt(CityVehicleType.TransportHelicopter, SANDTON_X + 24f, SANDTON_Z + 20f, 180f);
            b.Turret(CityTurretType.AntiAir, MINE_X + 30f, MINE_Z - 4f, 300f);
            b.Turret(CityTurretType.MachineGun, MINE_X + 6f, MINE_Z + 6f, 300f);
            b.Turret(CityTurretType.AntiTank, -50f, -80f, 0f);
            b.Turret(CityTurretType.AntiAir, COURT_X + 34f, COURT_Z + 24f, 0f);
            b.Turret(CityTurretType.AntiTank, FIELD_X + 58f, FIELD_Z - 40f, 90f);
            b.Turret(CityTurretType.MachineGun, HILLBROW_X + 22f, HILLBROW_Z - 14f, 180f);
            b.Turret(CityTurretType.AntiTank, SANDTON_X - 28f, SANDTON_Z - 22f, 220f);

            b.Avenue(smit, CityTree.Round, 22f, 3f, 0.9f);
            b.Avenue(rissik, CityTree.Blossom, 15f, 3f, 1f);
            b.Avenue(commissioner, CityTree.Round, 16f, 3f, 0.9f);
            b.Life(grass, CityTree.Round, 0.24f, new[] { 0xF4F2EC, 0xF4F2EC, 0xB9BEC2, 0xC9302E, 0x26282B, 0x2F62A0 }, b.Planter, b.FoodCart, b.FoodCart, b.Kiosk);
            b.Scatter(30, COURT_X, COURT_Z, 52f, 7f, (x, z) => b.Tree(b.Random.Pick(CityTree.Blossom, CityTree.Round, CityTree.Acacia), x, z, 1f), (x, z) => InCourt(x, z) && Away(x, z, COURT_X - 4f, COURT_Z + 24f) > 11f);
            b.Scatter(30, FIELD_X, FIELD_Z, 84f, 7f, (x, z) => b.Tree(b.Random.Pick(CityTree.Acacia, CityTree.Round), x, z, 1f), (x, z) => In(x, z, FIELD_X, FIELD_Z, 64f, 56f) && Away(x, z, FIELD_X + 62f, FIELD_Z + 48f) > 12f);
            b.Scatter(26, -320f, -100f, 90f, 9f, (x, z) => b.Tree(CityTree.Acacia, x, z, 1f), (x, z) => x < -232f && z < -60f);

            b.Map.Radius = 326f;
            b.Map.Sky = new CitySky { Sun = 0xFFEAC8, SunPitch = 46f, SunYaw = 40f, Sky = 0x62A4DC, Fog = 0xE0DECF, FogDensity = 0.001f };
            b.Map.Eye = new V3(-180f, 44f, -66f);
            b.Map.Target = new V3(-84f, 42f, 60f);
            return b.Finish();
        }

        /// <summary>
        /// The bridge over the yard, which hangs on white masts of different height
        /// </summary>
        private static void Mandela(CityBuilder b, int white)
        {
            int cable = b.Paint(0xE9E6DC), foot = b.Concrete(0xB5AFA4), red = b.Paint(0xC9302E), blue = b.Paint(0x2F62A0);
            b.At(MANDELA_X, 0f, YARD_Z, 0f, () =>
            {
                for (int i = 0; i < 2; i++)
                {
                    float at = i == 0 ? -14f : 14f, high = i == 0 ? 36f : 46f;
                    foreach (float side in new[] { -1f, 1f })
                    {
                        b.Box(side * 9.6f, -0.5f, at, 2.6f, 5f, 2.6f, foot);
                        b.Beam(new V3(side * 9.6f, 4f, at), new V3(side * 7.6f, high, at), 1.2f, 1.2f, white);
                        for (int k = 1; k <= 6; k++)
                            foreach (float way in new[] { -1f, 1f })
                            {
                                float z = at + way * k * 3.9f;
                                if (Math.Abs(z) < 29f)
                                    b.Beam(new V3(side * 7.7f, high - 0.8f - k * 1.5f, at), new V3(side * 7.9f, 7.4f, z), 0.14f, 0.14f, k % 2 == 0 ? cable : i == 0 ? red : blue, false);
                            }
                    }
                    foreach (float y in new[] { high - 1f, high * 0.55f })
                        b.Box(0f, y, at, 15.6f, 0.9f, 0.9f, white, -1, 0f, false);
                }
            });
            foreach (float z in new[] { -14f, 14f })
                foreach (float side in new[] { -9.6f, 9.6f })
                    b.Reserve(MANDELA_X + side, YARD_Z + z, 3f, 3f);
        }

        // The tracks of the yard with yellow trains and freight cars
        private static void Trains(CityBuilder b)
        {
            int steel = b.Paint(0x7A7672), sleeper = b.Paint(0x5A4A3E), yellow = b.Paint(0xE9B42E), grey = b.Paint(0xA9AEB0), glass = b.Paint(0x35424C), dark = b.Paint(0x2E3032), rust = b.Paint(0x8A4A34), pole = b.Paint(0x6A7478);
            for (int track = 0; track < 6; track++)
            {
                float z = YARD_Z - 18f + track * 7.2f;
                for (int i = 0; i < 26; i++)
                {
                    float x = -290f + i * 11f, y = (b.Height(x - 5.5f, z) + b.Height(x + 5.5f, z)) / 2f, pitch = b.Height(x + 5.5f, z) - b.Height(x - 5.5f, z);
                    foreach (float side in new[] { -0.75f, 0.75f })
                        b.Beam(new V3(x - 5.5f, y - pitch / 2f + 0.16f, z + side), new V3(x + 5.5f, y + pitch / 2f + 0.16f, z + side), 0.12f, 0.2f, steel, false);
                    for (int k = 0; k < 6; k++)
                        b.Box(x - 4.6f + k * 1.84f, b.Height(x - 4.6f + k * 1.84f, z) - 0.06f, z, 0.34f, 0.14f, 2.4f, sleeper, -1, 0f, false);
                }
            }
            void Car(float x, float z, int kind)
            {
                b.OnGround(x, z, 90f, () =>
                {
                    b.Box(0f, 0.2f, 0f, 2f, 0.7f, 11f, dark);
                    foreach (float wheel in new[] { -5f, -3.2f, 3.2f, 5f })
                        b.Box(0f, 0.06f, wheel, 1.7f, 0.8f, 0.8f, dark, -1, 0f, false);
                    if (kind == 0)
                    {
                        b.Box(0f, 0.9f, 0f, 2.7f, 1.2f, 13.6f, yellow);
                        b.Box(0f, 2.1f, 0f, 2.7f, 1.5f, 13.6f, grey);
                        b.Box(0f, 2.2f, 0f, 2.76f, 0.9f, 12.4f, glass, -1, 0f, false);
                        b.Taper(0f, 3.6f, 0f, 2.7f, 13.6f, 0.4f, 1.8f, 13f, grey, -1, 0f, false);
                    }
                    else
                        b.Box(0f, 0.9f, 0f, 2.7f, kind == 1 ? 1.7f : 2.6f, 13f, kind == 1 ? rust : grey, dark);
                });
                b.Reserve(x, z, 14f, 3.4f);
            }
            for (int i = 0; i < 5; i++)
                Car(-108f + i * 14.2f, YARD_Z - 10.8f, 0);
            for (int i = 0; i < 6; i++)
                Car(-280f + i * 13.6f, YARD_Z + 10.8f, 1 + i % 2);
            for (int i = 0; i < 4; i++)
                Car(-210f + i * 13.6f, YARD_Z - 18f, 1);
            for (int i = 0; i < 9; i++)
            {
                float x = -276f + i * 34f;
                if (Math.Abs(x - MANDELA_X) < 14f || Math.Abs(x + 230f) < 12f || Math.Abs(x + 30f) < 13f)
                    x += 17f;
                float y = b.Height(x, YARD_Z);
                foreach (float side in new[] { -14.4f, 14.4f })
                    b.Box(x, y - 0.4f, YARD_Z + side, 0.3f, 7.4f, 0.3f, pole);
                b.Box(x, y + 6.6f, YARD_Z, 0.3f, 0.5f, 29f, pole, -1, 0f, false);
            }
        }

        // The tower for radio: a thin shaft with a round head of six floors
        private static void Hillbrow(CityBuilder b)
        {
            int concrete = b.Concrete(0xC9C0AE), glass = b.Paint(0x3F4E58), ring = b.Paint(0xE3DDCF), steel = b.Paint(0xB0B6BA), red = b.Paint(0xC9302E), hall = b.Windows(0xD3C6AA, 0x4A5052);
            b.Landmark(HILLBROW_X, HILLBROW_Z, 0f, 32f, 32f, () =>
            {
                b.Hall(0f, -1f, 0f, 28f, 8f, 28f, hall, concrete);
                b.Box(0f, 6.8f, 0f, 29f, 0.8f, 29f, ring, concrete);
                b.Round(0f, 6f, 0f, 20, concrete, true, 6f, 0f, 4.6f, 12f, 4f, 108f);
                for (int i = 0; i < 12; i++)
                    b.Cylinder(0f, 20f + i * 7f, 0f, 4.75f - i * 0.04f, 0.5f, ring, 20, false);
                b.Round(0f, 104f, 0f, 24, ring, false, 4f, 0f, 10f, 4f);
                for (int i = 0; i < 6; i++)
                {
                    float radius = i < 2 ? 10.6f : i < 4 ? 9.4f : 7.6f;
                    b.Cylinder(0f, 108f + i * 3.4f, 0f, radius - 0.6f, 2.4f, glass, 24, i % 2 == 0);
                    b.Cylinder(0f, 110.4f + i * 3.4f, 0f, radius, 1f, ring, 24, false);
                }
                b.Cylinder(0f, 128.4f, 0f, 4f, 4f, ring, 16, false);
                for (int i = 0; i < 6; i++)
                    b.Box(0f, 132.4f + i * 5f, 0f, 1.5f - i * 0.2f, 5f, 1.5f - i * 0.2f, i % 2 == 0 ? red : steel, -1, 0f, false);
            });

        }

        /// <summary>
        /// Ponte: a house like a tube with fifty-four floors, and a bright sign around its top
        /// </summary>
        private static void Ponte(CityBuilder b)
        {
            int concrete = b.Concrete(0xBDB3A2), pane = b.Paint(0x3F4A52), pale = b.Paint(0xD3CAB8), red = b.Paint(0xD0281E), white = b.Paint(0xF6F4EE), roof = b.Concrete(0xA89F8E), rock = b.Stone(0x8A7A66);
            const int SIDES = 32, FLOORS = 34;
            const float RADIUS = 17f, HIGH = 120f;
            b.Landmark(PONTE_X, PONTE_Z, 0f, 44f, 44f, () =>
            {
                b.Cylinder(0f, -1f, 0f, 20.6f, 3f, concrete, SIDES);
                foreach (float turn in new[] { 0f, 180f })
                    b.At(0f, 0f, 0f, turn, () => b.Ramp(0f, -0.1f, -22f, 7f, 2.1f, 4f, concrete));
                for (int i = 0; i < SIDES; i++)
                    b.At(0f, 2f, 0f, i * 360f / SIDES, () =>
                    {
                        float wide = 2f * RADIUS * CityMath.Sin(180f / SIDES) + 0.05f;
                        bool isGate = i % 16 == 0;
                        // The wall, with a yard of rock in the middle that is open to the sky
                        b.Box(0f, isGate ? 5f : 0f, -RADIUS + 2.6f, wide, HIGH - (isGate ? 5f : 0f), 5f, concrete, roof);
                        b.Box(0f, 6f, -RADIUS - 0.02f, wide * 0.62f, HIGH - 14f, 0.2f, pane, -1, 0f, false);
                        for (int k = 0; k < FLOORS; k++)
                            b.Box(0f, 5.4f + k * (HIGH - 13f) / FLOORS, -RADIUS - 0.1f, wide, 1.2f, 0.4f, pale, -1, 0f, false);
                        b.Box(wide / 2f, 0f, -RADIUS - 0.16f, 0.4f, HIGH, 0.5f, concrete, -1, 0f, false);
                        // The sign
                        b.Box(0f, HIGH - 1f, -RADIUS - 0.5f, wide * 1.04f, 9f, 0.5f, red);
                        b.Box(0f, HIGH - 1.4f, -RADIUS - 0.6f, wide * 1.05f, 0.5f, 0.7f, white, -1, 0f, false);
                        b.Box(0f, HIGH + 7.8f, -RADIUS - 0.6f, wide * 1.05f, 0.5f, 0.7f, white, -1, 0f, false);
                    });
                string word = "VODACITY";
                for (int part = 0; part < 2; part++)
                    for (int i = 0; i < word.Length; i++)
                        b.At(0f, 0f, 0f, part * 180f - 52f + (word.Length - 1 - i) * 15f, () => b.Sign(word[i].ToString(), 0f, HIGH + 3.2f, -RADIUS - 0.9f, 0f, 4.4f, white));
                b.Taper(0f, 2f, 0f, 12f, 10f, 1.6f, 5f, 4f, rock);
            });
        }

        /// <summary>
        /// The large stadium with walls like a pot of clay: round, in many colors of earth, with a ring of light
        /// </summary>
        private static void Calabash(CityBuilder b)
        {
            Bowl(b, FIELD_X, FIELD_Z, 0f, 116f, 98f, 15f, b.Paint(0xE98A2E), b.Paint(0x3A3632), b.Concrete(0xB5A488), b.Paint(0xD9CBB0), b.Grass(0x5FA048, 0x4F8C3C), 17f);
            Goals(b, FIELD_X, FIELD_Z, 0f, 60f);
            int[] colors = { b.Paint(0xA8582E), b.Paint(0x8A4426), b.Paint(0xC4783A), b.Paint(0xB5682F), b.Paint(0x6A3A26), b.Paint(0xD3964E) };
            int dark = b.Paint(0x3A2E28), light = b.Paint(0xF2C25A);
            float ground = b.Height(FIELD_X, FIELD_Z);
            b.At(FIELD_X, ground, FIELD_Z, 0f, () =>
            {
                const int SIDES = 60;
                float[] bulge = { 1.6f, 4.4f, 6.2f, 6.8f, 6.2f, 4.2f }, at = { 5.4f, 8.2f, 11.2f, 14.4f, 17.6f, 20.6f };
                V3 On(int side, int row) => new V3(CityMath.Cos(side * 360f / SIDES) * (58f + bulge[row]), at[row], CityMath.Sin(side * 360f / SIDES) * (49f + bulge[row]));
                for (int i = 0; i < SIDES; i++)
                {
                    for (int row = 0; row < 5; row++)
                    {
                        int hash = (i * 7 + row * 13 + i * row * 3) % 11;
                        int color = hash == 0 ? light : hash == 1 ? dark : colors[hash % 6];
                        b.Panel(On(i, row), On(i, row + 1), On(i + 1, row + 1), On(i + 1, row), color);
                        b.Panel(On(i + 1, row), On(i + 1, row + 1), On(i, row + 1), On(i, row), color);
                    }
                    b.Beam(On(i, 5), On(i + 1, 5), 1.2f, 0.7f, colors[5], false);
                    b.Beam(On(i, 0), On(i + 1, 0), 0.8f, 0.5f, light, false);
                    if (i % 3 == 0)
                        b.Beam(new V3(On(i, 0).X, 0f, On(i, 0).Z), On(i, 0), 0.7f, 0.7f, dark);
                }
            });
        }

        /// <summary>
        /// The two cooling towers with their pictures, and the bridge between their tops for those who jump
        /// </summary>
        private static void Cooling(CityBuilder b)
        {
            int concrete = b.Concrete(0xC9BFA8), dark = b.Paint(0x3A3632), steel = b.Paint(0x8A9094);
            int[][] paint =
            {
                new[] { b.Paint(0xE9A22E), b.Paint(0xC9302E), b.Paint(0x2F62B0), b.Paint(0x3F8A5A), b.Paint(0xF2D24E) },
                new[] { b.Paint(0x2F7FC4), b.Paint(0xF4F0E4), b.Paint(0xE9702E), b.Paint(0x8A3A7A), b.Paint(0x4FAF7A) },
            };
            float[] radius = { 15f, 13.4f, 11.8f, 10.5f, 9.7f, 9.4f, 9.6f, 10.2f }, at = { 4f, 11f, 19f, 27f, 35f, 43f, 50f, 56f };
            float ground = b.Height(COOL_X, COOL_Z + 8f);
            for (int tower = 0; tower < 2; tower++)
            {
                float x = COOL_X + (tower == 0 ? -19f : 19f);
                b.At(x, ground, COOL_Z + 8f, 0f, () =>
                {
                    const int SIDES = 28;
                    V3 On(int side, int row) => new V3(CityMath.Sin(side * 360f / SIDES) * radius[row], at[row], CityMath.Cos(side * 360f / SIDES) * radius[row]);
                    for (int i = 0; i < SIDES; i++)
                    {
                        for (int row = 0; row < 7; row++)
                        {
                            // Waves of color in the lower part, with a band of triangles
                            int wave = (int)(row * 1.6f + 1.4f * CityMath.Sin(i * 360f / SIDES * 2f + row * 50f) + 20f);
                            int color = row == 6 ? concrete : row == 3 ? (i % 2 == 0 ? paint[tower][4] : paint[tower][1]) : paint[tower][wave % 5];
                            b.Panel(On(i + 1, row), On(i + 1, row + 1), On(i, row + 1), On(i, row), color);
                            b.Panel(On(i, row), On(i, row + 1), On(i + 1, row + 1), On(i + 1, row), concrete);
                        }
                        b.Beam(On(i, 7), On(i + 1, 7), 0.8f, 0.8f, concrete, false);
                        // It stands on a row of thin legs.
                        b.Beam(new V3(On(i, 0).X * 1.06f, -0.4f, On(i, 0).Z * 1.06f), On(i + 1, 0), 0.5f, 0.5f, concrete, i % 2 == 0);
                        b.Beam(new V3(On(i + 1, 0).X * 1.06f, -0.4f, On(i + 1, 0).Z * 1.06f), On(i, 0), 0.5f, 0.5f, concrete, false);
                    }
                    // So that no bullet goes through
                    for (int i = 0; i < 14; i++)
                        for (int row = 0; row < 7; row++)
                        {
                            float r = Math.Min(radius[row], radius[row + 1]) - 0.9f, turn = (i + 0.5f) * 360f / 14f;
                            b.Box(CityMath.Sin(turn) * r, at[row], CityMath.Cos(turn) * r, 2f * r * CityMath.Sin(180f / 14f) + 0.3f, at[row + 1] - at[row], 0.5f, concrete, -1, turn);
                        }
                });
                b.ReserveCircle(x, COOL_Z + 8f, 16.4f);
            }
            b.At(COOL_X, ground + 56f, COOL_Z + 8f, 0f, () =>
            {
                b.Box(0f, 0f, 0f, 44f, 0.4f, 2.4f, steel);
                foreach (float side in new[] { -1.1f, 1.1f })
                {
                    b.Box(0f, 1.4f, side, 44f, 0.12f, 0.12f, steel, -1, 0f, false);
                    for (int i = 0; i < 12; i++)
                        b.Box(-22f + i * 4f, 0.4f, side, 0.12f, 1.1f, 0.12f, steel, -1, 0f, false);
                }
                b.Box(0f, -2.6f, 0f, 3f, 2.6f, 2.4f, dark, -1, 0f, false);
                foreach (float x in new[] { -9.6f, 9.6f })
                    b.Beam(new V3(x, -3f, 0f), new V3(0f, -0.2f, 0f), 0.3f, 0.3f, steel, false);
            });
        }

        // The old gold mine: a frame with two wheels over the shaft, sheds, and a fair with a wheel
        private static void Mine(CityBuilder b)
        {
            int steel = b.Paint(0x8A3A30), dark = b.Paint(0x2E3032), shed = b.Corrugated(0xA0603E), sheet = b.Corrugated(0x8A8F90), brick = b.Brick(0xB06A4C, 0xD9C0A0);
            b.Landmark(178f, -228f, 0f, 24f, 46f, () =>
            {
                b.Box(0f, -0.6f, 8f, 9f, 2f, 9f, brick);
                foreach (float x in new[] { -3.6f, 3.6f })
                {
                    foreach (float z in new[] { 5f, 11f })
                        b.Beam(new V3(x, 1f, z), new V3(x * 0.6f, 29f, z == 5f ? 6.4f : 9.6f), 0.7f, 0.7f, steel);
                    b.Beam(new V3(x * 1.3f, -0.4f, -17f), new V3(x * 0.6f, 29f, 6f), 0.9f, 0.9f, steel);
                    for (int i = 0; i < 6; i++)
                    {
                        float t = i / 6f, next = (i + 1) / 6f;
                        b.Beam(new V3(x * (1f - 0.4f * t), 1f + 28f * t, 5f + 1.4f * t), new V3(x * (1f - 0.4f * next), 1f + 28f * next, 11f - 1.4f * next), 0.34f, 0.34f, steel, false);
                    }
                    // A wheel with its spokes and the cable to the engine
                    b.Arch(x * 0.4f, 31.6f, 8f, 3.2f, 3.2f, 0.4f, 0.4f, dark, 90f, 14, false);
                    b.At(x * 0.4f, 31.6f, 8f, 90f, () =>
                    {
                        b.Arch(0f, 0f, 0f, 3.2f, -3.2f, 0.4f, 0.4f, dark, 0f, 14, false);
                        for (int i = 0; i < 4; i++)
                            b.Beam(new V3(-CityMath.Cos(i * 45f) * 3.1f, -CityMath.Sin(i * 45f) * 3.1f, 0f), new V3(CityMath.Cos(i * 45f) * 3.1f, CityMath.Sin(i * 45f) * 3.1f, 0f), 0.18f, 0.18f, dark, false);
                    });
                    b.Beam(new V3(x * 0.4f, 34.6f, 7f), new V3(x * 0.3f, 4f, -19f), 0.12f, 0.12f, dark, false);
                }
                b.Box(0f, 28.6f, 8f, 6f, 0.5f, 6f, steel);
                b.Hall(0f, -1f, -18f, 14f, 7f, 8f, brick, sheet);
                b.Gable(0f, 6f, -18f, 15f, 9f, 2.6f, shed, brick);
                b.Hall(5f, -1f, 18f, 12f, 6f, 9f, brick, sheet);
                b.Gable(5f, 5f, 18f, 13f, 10f, 2.4f, shed, brick);
            });
            b.FerrisWheel(146f, -258f, 90f, 14f, b.Paint(0xF2EFE6), b.Paint(0xE9A22E));
            for (int i = 0; i < 3; i++)
                b.Stall(146f, -236f + i * 8f, 90f, new[] { 0xC9302E, 0xE9B93A, 0x2F8A5A }[i]);
        }

        // The square with the large statue of Mandela, who seems to dance, between towers of glass
        private static void Sandton(CityBuilder b, int white)
        {
            int bronze = b.Paint(0x5A4A34), light = b.Paint(0x7A6444), stone = b.Stone(0xCDBFA4);
            b.OnGround(SANDTON_X, SANDTON_Z + 24f, 0f, () =>
            {
                b.Box(0f, -0.5f, 0f, 5f, 1.1f, 4f, stone);
                foreach (float x in new[] { -1f, 1f })
                {
                    b.Beam(new V3(x * 0.8f, 0.6f, x * 0.3f), new V3(x * 0.6f, 4.4f, 0f), 0.95f, 1f, bronze);
                    b.Box(x * 0.85f, 0.6f, x * 0.3f - 0.3f, 0.8f, 0.4f, 1.6f, bronze, -1, 0f, false);
                    // Both arms are bent at the elbow.
                    b.Beam(new V3(x * 1.3f, 7.6f, 0f), new V3(x * 1.9f, 5.9f, -0.2f), 0.66f, 0.66f, light, false);
                    b.Beam(new V3(x * 1.9f, 5.9f, -0.2f), new V3(x * 1.5f, 6.1f, -1.5f), 0.54f, 0.54f, light, false);
                }
                b.Taper(0f, 4.2f, 0f, 2.1f, 1.3f, 3.7f, 2.7f, 1.4f, light);
                b.Box(0f, 7.9f, 0f, 0.7f, 0.4f, 0.7f, bronze, -1, 0f, false);
                b.Round(0f, 8.2f, 0f, 12, bronze, false, 0.5f, 0f, 0.72f, 0.5f, 0.74f, 1f, 0.5f, 1.5f, 0.1f, 1.65f);
            });
            b.Reserve(SANDTON_X, SANDTON_Z + 24f, 5f, 4f);
            b.Fountain(SANDTON_X - 20f, SANDTON_Z + 8f, 3f, stone);
            b.Skyscraper(SANDTON_X - 24f, SANDTON_Z - 44f, 20f, 18f, 86f, b.Glass(0x6F98A8, 0xDDD9CF), white, 2);
            b.Skyscraper(SANDTON_X + 20f, SANDTON_Z - 44f, 22f, 18f, 118f, b.Glass(0x4F7888, 0xCDD0CA), white, 1);
        }

        // The highest court, with a tower of glass, beside the walls of the old fort that was a prison
        private static void Court(CityBuilder b)
        {
            int brick = b.Brick(0xA8583C, 0xCDAA88), plain = b.Stone(0xA8785A), concrete = b.Concrete(0xC4BBAA), pane = b.Paint(0x5A8A9A), wood = b.Planks(0x8A5A38), steel = b.Paint(0xC9CED0), stone = b.Stone(0xB5A284);
            b.Landmark(COURT_X + 18f, COURT_Z - 8f, 180f, 40f, 30f, () =>
            {
                b.Hall(0f, -1f, 2f, 36f, 9f, 20f, b.Windows(0xC9BFA8, 0x4A5A5E), concrete);
                b.Box(0f, 8f, 1f, 38f, 0.8f, 23f, steel, concrete);
                for (int i = 0; i < 9; i++)
                    b.Beam(new V3(-16f + i * 4f, -0.4f, -11f), new V3(-15f + i * 4f + i % 2 * 1.4f, 8f, -9.6f), 0.5f, 0.5f, wood);
                b.Box(-12f, 8f, 4f, 7f, 15f, 7f, pane, concrete);
                foreach (float x in new[] { -3.6f, 3.6f })
                    foreach (float z in new[] { -3.6f, 3.6f })
                        b.Box(-12f + x, 8f, 4f + z, 0.5f, 17f, 0.5f, steel, -1, 0f, false);
                b.Slab(4f, 0f, -8f, 5f, 6f, 0.16f, wood);
            });
            b.Landmark(COURT_X - 24f, COURT_Z - 8f, 180f, 32f, 34f, () =>
            {
                foreach (float x in new[] { -1f, 1f })
                {
                    b.Box(x * 14f, -1f, 0f, 2.4f, 7.4f, 30f, stone);
                    b.Box(x * 9f, -1f, -14f, 10f, 7.4f, 2.4f, stone);
                    b.Box(x * 3.6f, -1f, -15f, 1.8f, 9f, 3f, plain);
                    b.Cylinder(x * 14f, -1f, -14f, 2.6f, 10f, plain, 12);
                }
                b.Box(0f, 5.6f, -15f, 5.6f, 2.4f, 3f, plain);
                b.Hall(0f, -1f, 10f, 24f, 8f, 9f, brick, concrete);
            });
        }
    }
}

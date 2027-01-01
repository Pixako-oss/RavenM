using System;
using static RavenM.Cities.Layouts.Shared;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Las Vegas: the Strip with its casinos that look like other places, the airport next to it, and Fremont Street under its roof
    /// of lights. The desert is all around.
    /// </summary>
    public static class LasVegas
    {
        private const float LUXOR_X = -92f, LUXOR_Z = -200f, LAKE_X = -62f, LAKE_Z = 8f, BALL_X = 236f, BALL_Z = 108f, FREMONT = 286f, TOWER_X = 62f, TOWER_Z = 292f, RUNWAY = 268f;

        private static float Lake(float x, float z) => (float)Math.Sqrt((x - LAKE_X) * (x - LAKE_X) / (35f * 35f) + (z - LAKE_Z) * (z - LAKE_Z) / (36f * 36f));

        public static CityMap Build()
        {
            var b = new CityBuilder("las_vegas", "Las Vegas", 1905);
            b.Grows(CityTree.Round, CityTree.FanPalm, CityTree.Palm, CityTree.FanPalm);
            b.Grows(CityTree.Bush, CityTree.Cactus, CityTree.Agave, CityTree.Bush);
            b.Meadow = new CityMeadow { Height = 0.25f, Flowers = new[] { 0xE9C24A }, Blooming = 0.03f };
            int stone = b.Stone(0xD9CBB0), paving = b.Paving(0xCDBDA0), asphalt = b.Asphalt, grass = b.Grass(0x6FA048, 0x5B8A3C), desert = b.Dirt(0xCFAF80, 0xB9956A), red = b.Dirt(0xB9704E, 0x9A5840), runway = b.Concrete(0x8C8A86), bed = b.Plaster(0x5FB0C6), white = b.Paint(0xF6F1E6), gold = b.Paint(0xE0B03A);
            b.Landscape((x, z) =>
            {
                float land = 5f + CityMath.Fractal(x / 90f, z / 90f, 5, 2) * 0.5f;
                float far = Math.Max(CityMath.Smooth(-300f, -380f, x), CityMath.Smooth(318f, 384f, x));
                land += far * (18f + 62f * CityMath.Fractal(x / 60f, z / 80f, 8, 3)) + 2.2f * CityMath.Smooth(-190f, -250f, x) * CityMath.Fractal(x / 26f, z / 26f, 12, 2);
                return CityMath.Lerp(-1.3f, land, CityMath.Smooth(0.95f, 1.03f, Lake(x, z)));
            }, paving);
            bool InField(float x, float z) => x > 178f && x < 322f && z < 6f;
            // Gardens in front of the casinos
            float[] gardens = { -52f, -236f, 26f, 11f, 52f, -238f, 26f, 9f, 92f, -60f, 26f, 6f, -34f, -72f, 12f, 12f, 40f, -22f, 15f, 9f, -52f, 82f, 24f, 9f, -52f, 142f, 26f, 8f, 40f, 78f, 17f, 7f, 88f, 148f, 34f, 4f, -50f, 176f, 24f, 6f, -46f, 232f, 24f, 6f, 30f, 200f, 9f, 24f, 126f, -236f, 22f, 11f, 136f, -180f, 20f, 12f, -146f, -240f, 18f, 10f, -150f, 226f, 16f, 8f };
            bool InGarden(float x, float z)
            {
                for (int i = 0; i < gardens.Length; i += 4)
                    if (In(x, z, gardens[i], gardens[i + 1], gardens[i + 2], gardens[i + 3]))
                        return true;
                return false;
            }
            b.Cover(desert, (x, z, h) => x < -196f || InField(x, z) || x > 312f);
            b.Cover(red, (x, z, h) => (x < -300f || x > 330f) && CityMath.Sin(h * 26f) > -0.1f);
            b.Cover(runway, (x, z, h) => x > 178f && x < 232f && z < -8f && z > -250f || Math.Abs(x - 246f) < 20f && (Math.Abs(z + 40f) < 7f || Math.Abs(z + 220f) < 7f));
            b.Cover(grass, (x, z, h) => Lake(x, z) < 1.14f && x < -70f || In(x, z, -248f, 20f, 40f, 62f) && CityMath.Fractal(x / 30f, z / 30f, 41, 2) > 0.42f);
            b.Cover(grass, (x, z, h) => InGarden(x, z));
            b.Cover(bed, (x, z, h) => h < 0.5f);
            b.Wild = (x, z) => x < -200f && (z > 90f || z < -50f) || x > 312f;
            b.NoHouses = (x, z) => x > -176f && x < 168f && z > -266f && z < 250f || InField(x, z) || Away(x, z, BALL_X, BALL_Z) < 50f || Math.Abs(z - FREMONT) < 11f && x < 0f && x > -168f || Away(x, z, TOWER_X, TOWER_Z) < 34f || x < -292f || x > 312f || In(x, z, -248f, 20f, 42f, 64f);

            string[] signs = { "CASINO", "SLOTS", "POKER", "BUFFET", "MOTEL", "WEDDINGS", "PAWN", "DINER", "JACKPOT", "SHOWS", "STEAKS", "BAR" };
            int[] shops = { b.Shops(0x4A3A4A, 0xE0484A), b.Shops(0x3A4A5A, 0xF2C23A), b.Shops(0x6A4A3A, 0x3FA9B5), b.Shops(0x4A3A34, 0xD94A9A) };
            var old = new CityStyle
            {
                Walls = new[] { b.Plaster(0xE9CFA4), b.Plaster(0xE3A684), b.Windows(0xD9C4A0), b.Plaster(0x9FC4C0), b.Plaster(0xF0E0C0), b.Brick(0xB5704E) }, Shops = shops, Signs = signs, Roofs = new[] { b.Concrete(0xC9BCA4) }, Trim = white, Accents = new[] { b.Paint(0xD94A4A), b.Paint(0x3F8A9A), gold }, Inside = b.Plaster(0xEADCC4),
                Window = CityWindow.Lines, MinFloors = 2, MaxFloors = 6, MinWidth = 14f, MaxWidth = 22f, Sidewalk = 5f, Behind = 0.5f, Coolers = 0.7f, Banners = 0.8f, Tables = 0.1f,
            };
            var home = new CityStyle
            {
                Walls = new[] { b.Plaster(0xE9D3AC), b.Plaster(0xDDBE94), b.Plaster(0xEADFC8), b.Plaster(0xD9A984) }, Shops = new[] { b.WithWindows(b.Plaster(0xE3CCA4), 3.5f) }, Signs = new[] { "HOME" }, Roof = CityRoof.Hip, Roofs = new[] { b.RoofTiles(0xB56A48), b.RoofTiles(0xA65A40) }, Trim = white, Accents = new[] { white, b.Paint(0x6A4A3A) }, Inside = b.Plaster(0xEFE4CE),
                Window = CityWindow.Sills, MinFloors = 1, MaxFloors = 2, MinWidth = 13f, MaxWidth = 18f, Sidewalk = 7f, Alleys = 0.9f, Behind = 0.3f, Coolers = 0.6f, Tables = 0f,
            };
            b.Horizon(b.Dirt(0xC4A478, 0xAE8C62), home, 0f);
            b.NoDistantHouses = (x, z) => Math.Abs(x) > 290f;

            CityRoad Way(float width, CityStyle style, params float[] spots) => b.Road(width, style, asphalt, paving, spots);
            Way(18f, old, 0f, -340f, 0f, -260f);
            var strip = Way(25f, null, 0f, -260f, 0f, 250f);
            Way(18f, old, 0f, 250f, 0f, 340f);
            foreach (float z in new[] { -260f, -148f, -44f, 60f, 160f })
                Way(15f, null, -176f, z, 166f, z);
            Way(15f, old, -290f, 246f, 250f, 246f);
            Way(14f, null, -176f, -340f, -176f, 246f);
            Way(13f, old, -176f, 246f, -176f, 340f);
            Way(14f, null, 166f, -340f, 166f, 246f);
            Way(13f, old, 118f, 246f, 118f, 340f);
            Way(13f, old, 194f, 246f, 194f, 340f);
            Way(14f, null, 166f, 60f, 246f, 56f, 290f, 76f, 300f, 130f, 290f, 200f, 250f, 246f);
            Way(13f, old, -340f, 322f, 340f, 322f);
            // Where people live
            foreach (float z in new[] { -260f, -148f, 96f, 172f })
                Way(11f, home, -290f, z, -176f, z);
            Way(11f, home, -290f, -340f, -290f, -40f, -294f, 96f, -290f, 246f, -290f, 340f);
            Way(11f, home, -234f, -260f, -234f, -148f);
            Way(11f, home, -234f, 96f, -234f, 246f);
            b.Road(24f, null, runway, -1, RUNWAY, -330f, RUNWAY, -6f);

            int luxor = b.Point("Pyramid", -34f, LUXOR_Z, 0, 13f, 18f, 90f);
            int sign = b.Point("Welcome Sign", 26f, -292f, -1, 10f);
            int york = b.Point("New York", 34f, -60f, -1, 9f);
            int castle = b.Point("Castle", -32f, -92f, -1, 10f);
            int lake = b.Point("Fountains", -18f, LAKE_Z, -1, 9f);
            int paris = b.Point("Little Paris", 62f, LAKE_Z, -1, 9f);
            int rome = b.Point("Forum", -40f, 110f, -1, 10f);
            int venice = b.Point("Little Venice", 50f, 92f, -1, 10f);
            int golf = b.Point("Golf Club", -234f, 20f, -1, 11f);
            int ball = b.Point("Sphere", BALL_X - 40f, BALL_Z, -1, 10f);
            int airport = b.Point("Airport", 206f, -130f, -1, 13f);
            int circus = b.Point("Circus", -40f, 205f, -1, 10f);
            int fremont = b.Point("Fremont Street", -86f, FREMONT, -1, 9f);
            int tower = b.Point("Sky Tower", TOWER_X + 2f, TOWER_Z - 38f, 1, 12f, 18f, 90f);
            b.Link(luxor, sign, luxor, castle, sign, airport, sign, york, castle, york, castle, lake, castle, golf, york, paris, york, airport, lake, paris, lake, rome, golf, rome, paris, venice, paris, airport, airport, ball, venice, ball, venice, rome, rome, circus, venice, circus, ball, tower, circus, fremont, circus, tower, fremont, tower);

            Pyramid(b, gold);
            Sign(b, gold, white);
            Castle(b, white);
            NewYork(b);
            Bellagio(b, white);
            Paris(b, gold);
            Caesars(b, white);
            Venice(b, white, gold);
            Circus(b, white);
            Ball(b);
            Fremont(b, gold);
            Tower(b, white);
            Airport(b, white);
            b.FerrisWheel(128f, 204f, 90f, 31f, white, b.Paint(0xC9485A));
            Gold(b, 74f, -204f, 0xD9AE4A, "GOLD PALACE");
            Gold(b, 60f, 206f, 0xB5765A, "WYNNER");
            b.Skyscraper(124f, -116f, 24f, 24f, 84f, b.Glass(0x3F7A64), white, 1);
            b.Skyscraper(132f, -210f, 22f, 26f, 70f, b.Glass(0x5F8CA0), white, 1);
            b.Skyscraper(134f, 20f, 22f, 28f, 78f, b.Glass(0x4A5C78), gold, 1);
            b.Skyscraper(-152f, 200f, 24f, 24f, 74f, b.Glass(0xA04A5A), gold, 1);
            b.Skyscraper(-150f, -100f, 22f, 24f, 66f, b.Windows(0xE0CDA8), white, 1);

            b.Vehicles(luxor, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(tower, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(lake, CityVehicleType.Tank);
            b.Vehicles(airport, CityVehicleType.Apc);
            b.Vehicles(castle, CityVehicleType.Quad);
            b.Vehicles(york, CityVehicleType.Jeep);
            b.Vehicles(paris, CityVehicleType.Quad);
            b.Vehicles(rome, CityVehicleType.Apc);
            b.Vehicles(ball, CityVehicleType.Tank);
            b.Vehicles(golf, CityVehicleType.ArmedJeep);
            b.Vehicles(fremont, CityVehicleType.Quad);
            b.Vehicles(circus, CityVehicleType.Jeep);
            b.VehicleAt(CityVehicleType.TransportHelicopter, 214f, -60f, 0f);
            b.VehicleAt(CityVehicleType.AttackHelicopter, 214f, -96f, 0f);
            b.VehicleAt(CityVehicleType.TransportHelicopter, -132f, -262f, 0f);
            b.VehicleAt(CityVehicleType.TransportHelicopter, 96f, 276f, 180f);
            b.Turret(CityTurretType.AntiAir, 190f, -176f, 270f);
            b.Turret(CityTurretType.AntiTank, -22f, -36f, 180f);
            b.Turret(CityTurretType.AntiTank, 22f, 76f, 0f);
            b.Turret(CityTurretType.MachineGun, 26f, -18f, 250f);
            b.Turret(CityTurretType.MachineGun, -48f, 272f, 200f);
            b.Turret(CityTurretType.AntiAir, -212f, 36f, 60f);
            b.Turret(CityTurretType.MachineGun, -24f, 122f, 90f);
            b.Turret(CityTurretType.AntiAir, 30f, -272f, 0f);

            b.Avenue(strip, CityTree.Palm, 13f, 3f, 1.15f);
            b.Bus(6f, -160f, 0f, 0xE0B03A, true);
            b.Bus(-6f, 140f, 180f, 0xC9485A, true);
            b.Life(grass, CityTree.FanPalm, 0.24f, new[] { 0xF0EDE4, 0xF0EDE4, 0xB9BEC2, 0x26282B, 0xC23B30, 0xE0B03A, 0x3E6FC4 }, b.Planter, b.FoodCart, b.Kiosk, b.Planter);
            b.Scatter(40, LAKE_X, LAKE_Z, 50f, 8f, (x, z) => b.Tree(CityTree.Palm, x, z, 1f), (x, z) => Lake(x, z) > 1.05f && Lake(x, z) < 1.25f);
            b.Scatter(50, -248f, 20f, 70f, 9f, (x, z) => b.Tree(b.Random.Chance(0.5f) ? CityTree.Palm : CityTree.Round, x, z, 1f), (x, z) => In(x, z, -248f, 20f, 40f, 62f));
            b.Scatter(90, -250f, 0f, 330f, 9f, (x, z) => b.Tree(b.Random.Pick(CityTree.Cactus, CityTree.Agave, CityTree.Cactus), x, z, 1f), (x, z) => x < -200f && !In(x, z, -248f, 20f, 44f, 66f));
            b.Scatter(50, RUNWAY + 30f, -150f, 200f, 9f, (x, z) => b.Tree(b.Random.Pick(CityTree.Cactus, CityTree.Agave), x, z, 1f), (x, z) => x > RUNWAY + 18f && x < 326f && z < 0f);

            for (int i = 0; i < gardens.Length; i += 4)
                b.Scatter(9, gardens[i], gardens[i + 1], Math.Max(gardens[i + 2], gardens[i + 3]), 5f, (x, z) => b.Tree(b.Random.Pick(CityTree.Palm, CityTree.FanPalm, CityTree.Round, CityTree.Bush), x, z, 1f), InGarden);
            b.Map.Radius = 326f;
            b.Map.Sky = new CitySky { Sun = 0xFFD9A0, SunPitch = 27f, SunYaw = 245f, Sky = 0x7FA6D8, Equator = 0xC9A48C, Fog = 0xE6CDB0, FogDensity = 0.001f };
            b.Map.Eye = new V3(-12f, 46f, -96f);
            b.Map.Target = new V3(36f, 20f, 20f);
            return b.Finish();
        }

        /// <summary>
        /// A pyramid of black glass with a lion of stone in front
        /// </summary>
        private static void Pyramid(CityBuilder b, int gold)
        {
            int glass = b.Glass(0x2B3038, 0x4A4E54), sand = b.Stone(0xDDBB80), blue = b.Paint(0x2F6FA8);
            b.Landmark(LUXOR_X - 12f, LUXOR_Z, 270f, 68f, 68f, () =>
            {
                b.Hall(0f, -1f, 0f, 62f, 6.5f, 62f, glass, glass);
                b.Taper(0f, 5.5f, 0f, 62f, 62f, 39f, 0.6f, 0.6f, glass);
                foreach (float sx in new[] { -1f, 1f })
                    foreach (float sz in new[] { -1f, 1f })
                        b.Beam(new V3(sx * 31f, 5.5f, sz * 31f), new V3(0f, 44.6f, 0f), 0.5f, 0.5f, gold, false);
                b.Taper(0f, 41f, 0f, 5.6f, 5.6f, 4f, 0.2f, 0.2f, gold, -1, 0f, false);
            });
            b.Landmark(-48f, LUXOR_Z, 270f, 16f, 30f, () =>
            {
                int skin = b.Paint(0xC98F5A), line = b.Paint(0x2E2A28);
                b.Taper(0f, -0.5f, 5f, 9f, 17f, 6f, 6.4f, 15f, sand);
                b.Taper(0f, -0.5f, -3.6f, 7.4f, 5f, 8.4f, 5.4f, 3.6f, sand);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Box(side * 3f, -0.5f, -9f, 2.3f, 2.6f, 11f, sand);
                    b.Box(side * 3f, -0.5f, -14.6f, 2.7f, 1.9f, 1.6f, sand);
                    for (int toe = -1; toe <= 1; toe++)
                        b.Box(side * 3f + toe * 0.7f, 0.2f, -15.46f, 0.12f, 1.1f, 0.12f, line, -1, 0f, false);
                    b.Round(side * 4.2f, -0.5f, 9.6f, 10, sand, true, 2.6f, 0f, 2.7f, 2f, 1.9f, 4.4f, 0f, 5.4f);
                    // The striped cloth falls on the shoulders.
                    for (int i = 0; i < 9; i++)
                        b.Box(side * (2.3f + 0.16f * (8 - i)), 6.4f + i * 0.8f, -5f, 1.5f, 0.8f, 3.4f - i * 0.1f, i % 2 == 0 ? gold : blue);
                    b.Box(side * 1.9f, 6.2f, -7.1f, 1f, 2.6f, 0.6f, gold, -1, 0f, false);
                    b.Box(side * 0.85f, 11.2f, -7.56f, 0.9f, 0.34f, 0.1f, line, -1, 0f, false);
                    b.Box(side * 0.85f, 11.75f, -7.56f, 1.1f, 0.18f, 0.1f, line, -1, 0f, false);
                    b.Box(side * 1.8f, 10.5f, -6.6f, 0.3f, 1f, 0.5f, skin, -1, 0f, false);
                }
                b.Round(0f, 7.6f, -5.6f, 12, skin, true, 1.1f, 0f, 1.2f, 1f, 1.7f, 2.2f, 2.05f, 3.8f, 1.9f, 5.6f);
                b.Box(0f, 10.4f, -7.7f, 0.46f, 1.1f, 0.5f, skin, -1, 0f, false);
                b.Box(0f, 9.7f, -7.36f, 1.1f, 0.24f, 0.14f, b.Paint(0x8A4A34), -1, 0f, false);
                b.Box(0f, 7.1f, -7f, 0.7f, 1.8f, 0.7f, blue, -1, 0f, false);
                for (int i = 0; i < 5; i++)
                    b.Box(0f, 12.6f + i * 0.5f, -4.9f, 5.2f - i * 0.5f, 0.5f, 5f - i * 0.5f, i % 2 == 0 ? gold : blue);
                b.Taper(0f, 12.9f, -7.5f, 0.5f, 0.5f, 1.5f, 0.3f, 0.2f, gold, -1, 0f, false);
                b.Beam(new V3(3.4f, 1f, 13.4f), new V3(5.6f, 0.6f, 6f), 0.8f, 0.8f, sand, false);
            });
            b.OnGround(-28f, LUXOR_Z - 22f, 0f, () => { b.Taper(0f, -0.5f, 0f, 2.6f, 2.6f, 17f, 1.6f, 1.6f, sand); b.Taper(0f, 16.5f, 0f, 1.6f, 1.6f, 1.8f, 0.1f, 0.1f, gold); });
            b.Reserve(-28f, LUXOR_Z - 22f, 4f, 4f);
        }

        private static void Sign(CityBuilder b, int gold, int white)
        {
            int blue = b.Paint(0x2F5FA8), red = b.Paint(0xD9383A);
            b.OnGround(20f, -310f, 0f, () =>
            {
                foreach (float side in new[] { -2.6f, 2.6f })
                    b.Box(side, -0.5f, 0f, 0.5f, 13f, 0.5f, blue);
                // A flat diamond with lights around it
                b.Taper(0f, 3.4f, 0f, 9f, 0.5f, 2.4f, 12f, 0.5f, white);
                b.Taper(0f, 5.8f, 0f, 12f, 0.5f, 3.4f, 9f, 0.5f, white);
                for (int i = 0; i < 22; i++)
                {
                    float a = i * 360f / 22f;
                    b.Box(CityMath.Sin(a) * 5.9f, 6.2f + CityMath.Cos(a) * 3f, -0.1f, 0.4f, 0.4f, 0.7f, gold, -1, 0f, false);
                }
                foreach (float face in new[] { 0f, 180f })
                    b.At(0f, 0f, 0f, face, () =>
                    {
                        b.Sign("FABULOUS", 0f, 7.5f, -0.3f, 0f, 1f, blue, 0.15f);
                        b.Sign("LAS VEGAS", 0f, 5.5f, -0.3f, 0f, 1.5f, red, 0.15f);
                        b.Sign("NEVADA", 0f, 4.1f, -0.3f, 0f, 0.8f, blue, 0.15f);
                        b.Sign("WELCOME", 0f, 9.8f, -0.3f, 0f, 1f, red, 0.3f);
                    });
                for (int i = 0; i < 8; i++)
                    b.Beam(new V3(0f, 13f, 0f), new V3(CityMath.Sin(i * 45f) * 1.6f, 13f + CityMath.Cos(i * 45f) * 1.6f, 0f), 0.25f, 0.25f, i % 2 == 0 ? gold : red, false);
            });
            b.Reserve(20f, -310f, 9f, 5f);
        }

        private static void Castle(CityBuilder b, int white)
        {
            int wall = b.Windows(0xF0EADC, 0x5A6A7A), stone = b.Stone(0xE9E2D2), roof = b.Concrete(0xD0C8B8);
            int[] cones = { b.Paint(0xD0383A), b.Paint(0x2F6FC4), b.Paint(0xE9B93A), b.Paint(0x3F9A5C) };
            void Spire(float x, float z, float radius, float height, int color, float foot = -1f)
            {
                b.Cylinder(x, foot, z, radius, height - foot, stone, 12);
                b.Cylinder(x, height, z, radius * 1.25f, 1.6f, white, 12);
                b.Round(x, height + 1.6f, z, 12, cones[color % 4], false, radius * 1.3f, 0f, 0f, radius * 3.4f);
                b.Cylinder(x, height + 1f + radius * 3.3f, z, 0.1f, 2.6f, white, 6, false);
                for (int i = 0; i < 3; i++)
                    b.Box(x, height * (0.3f + i * 0.22f), z - radius, 0.8f, 1.6f, 0.2f, b.Paint(0x4A5A6A), -1, 0f, false);
            }
            b.Landmark(-88f, -97f, 270f, 84f, 62f, () =>
            {
                // Two houses for the guests, and the castle between them
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Hall(side * 30f, -1f, 12f, 20f, 50f, 24f, wall, roof);
                    for (int i = 0; i < 6; i++)
                        b.Box(side * 30f - 8.5f + i * 3.4f, 49f, 0.3f, 1.8f, 1.6f, 0.6f, white);
                    Spire(side * 30f, 12f, 3.4f, 56f, side < 0f ? 0 : 1, 48.9f);
                }
                b.Hall(0f, -1f, 4f, 34f, 15f, 24f, b.Windows(0xF0EADC, 0x5A6A7A), roof);
                for (int i = 0; i < 9; i++)
                    b.Box(-15.2f + i * 3.8f, 14f, -7.7f, 2f, 1.5f, 0.6f, white);
                float[] spots = { -17f, -9f, 15f, 20f, -9f, 24f, 9f, -9f, 24f, 17f, -9f, 15f, -11f, 8f, 30f, 0f, 10f, 37f, 11f, 8f, 30f, -20f, -18f, 11f, 20f, -18f, 11f };
                for (int i = 0; i < spots.Length / 3; i++)
                {
                    float z = spots[i * 3 + 1];
                    Spire(spots[i * 3], z, i == 5 ? 3.2f : 2.3f, i == 0 ? 20f : i == 1 ? 24f : spots[i * 3 + 2], i);
                }
                // The wall with the gate and its bridge
                foreach (float side in new[] { -1f, 1f })
                    b.Box(side * 12f, -1f, -19f, 14f, 8f, 1.6f, stone);
                b.Box(0f, 5f, -19f, 10f, 2.4f, 1.6f, stone);
                b.Sign("EXCALIBUR", 0f, 8f, -19.5f, 0f, 1.6f, cones[0]);
            });
        }

        /// <summary>
        /// The towers of New York, and a statue and a roller coaster in front of them
        /// </summary>
        private static void NewYork(CityBuilder b)
        {
            int green = b.Paint(0x7FB09A), stone = b.Stone(0xC9BDA4), red = b.Paint(0xC9383A), yellow = b.Paint(0xE9B93A);
            b.Skyscraper(62f, -98f, 20f, 20f, 62f, b.Windows(0xC9B694), b.Paint(0xD9CBB0), 3, 14f);
            b.Skyscraper(88f, -112f, 16f, 18f, 52f, b.Windows(0x9AA0A0), b.Paint(0xC9CDCC), 3, 18f);
            b.Skyscraper(86f, -84f, 18f, 18f, 42f, b.Brick(0xA8624A), b.Paint(0xD9CBB0), 2);
            b.Skyscraper(64f, -124f, 16f, 14f, 36f, b.Windows(0xB98A6A), b.Paint(0xD9CBB0), 2);
            b.OnGround(28f, -74f, 90f, () =>
            {
                b.Box(0f, -1f, 0f, 7f, 5f, 7f, stone);
                b.Taper(0f, 4f, 0f, 5f, 5f, 5f, 3.6f, 3.6f, stone);
                b.Round(0f, 9f, 0f, 10, green, true, 1.7f, 0f, 1.3f, 4f, 1.1f, 7f, 1.3f, 8f, 0.5f, 9f);
                b.Round(0f, 18f, 0f, 10, green, false, 0.3f, 0f, 0.7f, 0.6f, 0.6f, 1.3f, 0f, 1.7f);
                for (int i = 0; i < 7; i++)
                    b.Beam(new V3(0f, 19.3f, 0f), new V3(CityMath.Sin(-60f + i * 20f) * 1.6f, 19.3f + CityMath.Cos(-60f + i * 20f) * 1.5f, -0.3f), 0.14f, 0.14f, green, false);
                b.Beam(new V3(1.1f, 16.8f, 0f), new V3(1.9f, 21f, -0.4f), 0.6f, 0.6f, green, false);
                b.Round(1.9f, 21f, -0.4f, 8, yellow, false, 0.3f, 0f, 0.5f, 0.5f, 0f, 1.5f);
                b.Box(-1.3f, 14f, -0.8f, 0.9f, 1.4f, 0.3f, green, -1, 25f, false);
            });
            b.Reserve(28f, -74f, 8f, 8f);
            // The roller coaster goes around the towers
            const int PARTS = 46;
            V3 Rail(int i)
            {
                float a = i * 360f / PARTS;
                return new V3(75f + CityMath.Sin(a) * 41f, b.Height(75f, -98f) + 15f + 9f * CityMath.Sin(a * 3f + 40f) + 4f * CityMath.Cos(a * 5f), -98f + CityMath.Cos(a) * 42f);
            }
            for (int i = 0; i < PARTS; i++)
            {
                V3 from = Rail(i), to = Rail((i + 1) % PARTS);
                float yaw = CityBuilder.Direction(from.X, from.Z, to.X, to.Z), sx = CityMath.Cos(yaw) * 0.7f, sz = -CityMath.Sin(yaw) * 0.7f;
                foreach (float side in new[] { -1f, 1f })
                    b.Beam(from + new V3(sx * side, 0f, sz * side), to + new V3(sx * side, 0f, sz * side), 0.22f, 0.22f, red, false);
                b.Beam(from + new V3(sx, 0f, sz), from - new V3(sx, 0f, sz), 0.2f, 0.16f, yellow, false);
                if (i % 2 == 0 && b.IsFree(from.X, from.Z, 1.6f, 1.6f, 0f))
                {
                    float foot = b.Height(from.X, from.Z);
                    b.Cylinder(from.X, foot - 0.5f, from.Z, 0.22f, from.Y - foot + 0.5f, yellow, 8);
                    b.MarkProp(from.X, from.Z, 1f, 1f);
                }
                if (i >= 5 && i < 9)
                    b.Beam(from + new V3(0f, 0.3f, 0f), V3.Lerp(from, to, 0.85f) + new V3(0f, 0.3f, 0f), 1.5f, 1.1f, yellow, false);
            }
        }

        private static void Bellagio(CityBuilder b, int white)
        {
            int wall = b.Windows(0xEAD3A8, 0x6A7A84), roof = b.Concrete(0xC9B894), spray = b.Paint(0xE6F3F6), green = b.Paint(0x5F8A7A);
            b.Landmark(-134f, LAKE_Z, 270f, 84f, 42f, () =>
            {
                b.Hall(0f, -1f, 4f, 24f, 58f, 20f, wall, roof);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Hall(side * 22f, -1f, 2f, 20f, 48f, 18f, wall, roof);
                    b.Hall(side * 36f, -1f, -4f, 10f, 9f, 22f, wall, roof);
                    b.Slab(side * 22f, 45f, -7f, 20.6f, 1f, 0.8f, white, false);
                }
                b.Slab(0f, 55f, -6f, 24.6f, 1f, 0.8f, white, false);
                b.Cylinder(0f, 57f, 4f, 6f, 3f, white, 16);
                b.Dome(0f, 60f, 4f, 5.6f, 4.6f, green, 16);
                b.Box(0f, 6.4f, -10f, 20f, 0.8f, 8f, white);
                foreach (float side in new[] { -9f, -3f, 3f, 9f })
                    b.Cylinder(side, -0.5f, -13.4f, 0.5f, 6.9f, white, 10);
                b.Sign("BELLAGIO", 0f, 50f, -6.5f, 0f, 2.6f, b.Paint(0x8A4A34));
            });
            // The fountains dance
            for (int i = 0; i < 30; i++)
            {
                float a = i * 12f, high = 9f + 6f * Math.Abs(CityMath.Sin(a * 2f + 20f));
                // Each jet bends to the middle and becomes wider where it falls.
                V3 On(float t) => new V3(LAKE_X + CityMath.Sin(a) * (23f - t * 13f), -0.2f + high * 4f * t * (1f - t), LAKE_Z + CityMath.Cos(a) * (25f - t * 13f));
                for (int part = 0; part < 9; part++)
                    b.Beam(On(part / 9f), On((part + 1f) / 9f), 0.16f + part * 0.07f, 0.16f + part * 0.07f, spray, false);
                b.Round(On(0f).X, -0.05f, On(0f).Z, 8, spray, false, 0.9f, 0f, 0.5f, 0.3f, 0f, 0.5f);
                b.Round(On(1f).X, -0.05f, On(1f).Z, 8, spray, false, 1.3f, 0f, 0.8f, 0.5f, 0f, 0.8f);
            }
            for (int i = 0; i < 7; i++)
                b.Round(LAKE_X, -0.2f, LAKE_Z - 15f + i * 5f, 6, spray, false, 0.9f, 0f, 0.25f, 13f, 0.55f, 22f - Math.Abs(i - 3) * 2f, 0f, 25f - Math.Abs(i - 3) * 2f);
        }

        private static void Paris(CityBuilder b, int gold)
        {
            int blue = b.Paint(0x2F6FC4), stone = b.Stone(0xE0D2B4);
            Layouts.Paris.Tower(b, 62f, LAKE_Z, 0f, 0.64f);
            // A balloon with the name
            b.OnGround(27f, LAKE_Z + 26f, 90f, () =>
            {
                b.Cylinder(0f, -0.5f, 0f, 1.3f, 8f, stone, 12);
                b.Box(0f, 7.5f, 0f, 2f, 1.6f, 2f, gold);
                b.Round(0f, 9.6f, 0f, 16, blue, false, 1f, 0f, 3.6f, 3.4f, 4.4f, 6.4f, 3.6f, 9f, 1.6f, 10.8f, 0f, 11.2f);
                b.Cylinder(0f, 15.2f, 0f, 4.55f, 1f, gold, 16, false);
                b.Sign("PARIS", 0f, 13.2f, -4.4f, 0f, 1.05f, gold);
            });
            b.Reserve(27f, LAKE_Z + 26f, 4f, 4f);
            int wall = b.Haussmann(0xE3D3B0), slate = b.Concrete(0x5A6670);
            b.Landmark(102f, LAKE_Z, 90f, 66f, 26f, () =>
            {
                b.Hall(0f, -1f, 0f, 62f, 24f, 20f, wall, slate);
                b.Taper(0f, 23f, 0f, 62f, 20f, 5f, 57f, 15f, slate);
                foreach (float side in new[] { -22f, 0f, 22f })
                    b.Box(side, 23f, -9.6f, 6f, 4f, 2f, stone);
            });
        }

        private static void Caesars(CityBuilder b, int white)
        {
            int marble = b.Stone(0xEFE8DA), wall = b.Windows(0xEDE4D2, 0x6A7C8A), tiles = b.RoofTiles(0xB9663F), water = b.Paint(0x4FA9C4);
            Athens.Temple(b, -74f, 110f, 270f, 6, 8, 2.8f, 9f, marble, tiles, 0);
            b.Landmark(-134f, 110f, 270f, 80f, 44f, () =>
            {
                b.Hall(0f, -1f, 6f, 30f, 44f, 20f, wall, marble);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Hall(side * 28f, -1f, 8f, 20f, 34f, 18f, wall, marble);
                    for (int i = 0; i < 4; i++)
                        b.Slab(side * 28f - 8f + i * 5.33f, 4f, -1f, 0.9f, 28f, 0.7f, white);
                    b.Gable(side * 28f, 33f, 8f, 21f, 19f, 3.4f, tiles, marble);
                }
                b.Gable(0f, 43f, 6f, 31f, 21f, 4.4f, tiles, marble);
                b.Sign("CAESARS", 0f, 37f, -4.5f, 0f, 3f, b.Paint(0x8A2E34));
            });
            b.Landmark(-48f, 132f, 270f, 22f, 10f, () => { b.Box(0f, -0.5f, 0f, 21f, 1f, 9f, marble); b.Box(0f, 0.3f, 0f, 20f, 0.25f, 8f, water, -1, 0f, false); });
            foreach (float z in new[] { 84f, 96f, 124f })
                b.Statue(-32f, z, 270f, 6f, marble, white);
        }

        private static void Venice(CityBuilder b, int white, int gold)
        {
            int pink = b.Windows(0xE9C4AE, 0x6A5A58), brick = b.Brick(0xB5694E), water = b.Paint(0x3FA0B0), green = b.Paint(0x4F8A74), wood = b.Paint(0x2A2826);
            b.Landmark(104f, 110f, 90f, 72f, 30f, () =>
            {
                b.Hall(0f, -1f, 4f, 66f, 13f, 18f, pink, b.Concrete(0xD0B8A4));
                for (int i = 0; i < 17; i++)
                {
                    b.Cylinder(-32f + i * 4f, -0.5f, -8f, 0.35f, 5f, white, 8);
                    if (i < 16)
                        b.Arch(-30f + i * 4f, 4.2f, -8f, 1.6f, 1.6f, 0.4f, 0.6f, white, 0f, 8, false);
                }
                b.Box(0f, 6f, -6.6f, 66f, 0.7f, 3.8f, white);
                for (int i = 0; i < 22; i++)
                    b.Box(-31.5f + i * 3f, 12f, -4.6f, 1.2f, 1.4f, 0.4f, white, -1, 0f, false);
                b.Hall(0f, 12f, 8f, 50f, 38f, 12f, b.Windows(0xEAD9C0, 0x6A7A84), white);
            });
            // The bell tower
            b.Landmark(40f, 126f, 90f, 10f, 10f, () =>
            {
                b.Box(0f, -1f, 0f, 7f, 33f, 7f, brick);
                b.Box(0f, 32f, 0f, 7.8f, 0.8f, 7.8f, white);
                foreach (float sx in new[] { -2.8f, 2.8f })
                    foreach (float sz in new[] { -2.8f, 2.8f })
                        b.Box(sx, 32.8f, sz, 1.1f, 4.6f, 1.1f, white);
                b.Box(0f, 37.4f, 0f, 7.4f, 2.6f, 7.4f, brick);
                b.Taper(0f, 40f, 0f, 7f, 7f, 10f, 0.2f, 0.2f, green);
                b.Cylinder(0f, 49.8f, 0f, 0.3f, 1.8f, gold, 6, false);
            });
            // A canal with a bridge and boats
            b.Landmark(68f, 110f, 90f, 64f, 12f, () =>
            {
                foreach (float side in new[] { -4.4f, 4.4f })
                    b.Box(0f, -0.5f, side, 62f, 1f, 0.5f, white);
                foreach (float end in new[] { -31f, 31f })
                    b.Box(end, -0.5f, 0f, 0.5f, 1f, 9f, white);
                b.Box(0f, -0.3f, 0f, 61.6f, 0.5f, 8.6f, water, -1, 0f, false);
                b.Ramp(0f, 0f, -5f, 5f, 1.8f, 5f, white);
                b.Ramp(0f, 0f, 5f, 5f, 1.8f, 5f, white, 180f);
                b.Box(0f, 1.3f, 0f, 5f, 0.5f, 5.1f, white);
                foreach (float side in new[] { -2.5f, 2.5f })
                    b.Box(side, 1.8f, 0f, 0.3f, 0.9f, 5f, white);
                foreach (float x in new[] { -20f, 14f, 24f })
                {
                    b.Box(x, 0.1f, 1f, 7f, 0.6f, 1.3f, wood);
                    foreach (float end in new[] { -1f, 1f })
                        b.Beam(new V3(x + end * 3.4f, 0.4f, 1f), new V3(x + end * 4.8f, 1.6f, 1f), 0.4f, 0.4f, wood, false);
                    b.Box(x, 0.6f, 1f, 1.2f, 0.5f, 1f, b.Paint(0xB5303A), -1, 0f, false);
                }
            });
        }

        private static void Circus(CityBuilder b, int white)
        {
            int pink = b.Paint(0xE0507A), wall = b.Windows(0xF0E0D0, 0x6A5A68);
            b.Landmark(-86f, 205f, 270f, 46f, 46f, () =>
            {
                b.Hall(0f, -1f, 0f, 30f, 8f, 30f, wall, white);
                // A tent with stripes over it
                const int SIDES = 24;
                for (int i = 0; i < SIDES; i++)
                    b.At(0f, 7f, 0f, i * 15f, () =>
                    {
                        float half = 23f * 0.1317f;
                        b.Panel(new V3(-half, 0f, -23f), new V3(-half * 0.1f, 15f, -2.3f), new V3(half * 0.1f, 15f, -2.3f), new V3(half, 0f, -23f), i % 2 == 0 ? pink : white);
                        b.Panel(new V3(half, 0f, -23f), new V3(half * 0.1f, 15f, -2.3f), new V3(-half * 0.1f, 15f, -2.3f), new V3(-half, 0f, -23f), i % 2 == 0 ? pink : white);
                        b.Box(0f, -1.6f, -22.9f, half * 2f, 1.7f, 0.15f, i % 2 == 0 ? white : pink, -1, 0f, false);
                        if (i % 3 == 0)
                            b.Cylinder(0f, -8f, -22.4f, 0.25f, 8f, white, 8);
                    });
                b.Round(0f, 21.6f, 0f, 12, pink, false, 2.6f, 0f, 1f, 3f, 0f, 5f);
                b.Cylinder(0f, 26f, 0f, 0.1f, 5f, white, 6, false);
                b.Box(1.4f, 29.4f, 0f, 2.6f, 1.4f, 0.06f, pink, -1, 0f, false);
            });
        }

        /// <summary>
        /// A giant ball that is covered with screens
        /// </summary>
        private static void Ball(CityBuilder b)
        {
            int[] colors = { b.Paint(0x2F3FA8), b.Paint(0x6A3FC4), b.Paint(0xC93F9A), b.Paint(0xF2743A), b.Paint(0xF2C23A), b.Paint(0x2FA9B5) };
            int dark = b.Paint(0x24262E);
            b.Landmark(BALL_X, BALL_Z, 90f, 64f, 64f, () =>
            {
                b.Cylinder(0f, -1f, 0f, 29f, 2f, b.Concrete(0xC9C4BA), 32);
                b.Hall(0f, 0f, 0f, 30f, 7f, 30f, b.Glass(0x35424E), dark);
                const int UP = 30, AROUND = 64;
                const float SIZE = 27f;
                // The whole ball is a screen, and it shows a smile to the Strip.
                int yellow = b.Paint(0xF7CF2E), shade = b.Paint(0xEDB024), cheek = b.Paint(0xF08A4A);
                int Show(float side, float up)
                {
                    float eye = (Math.Abs(side) - 24f) / 8f, high = (up - 20f) / 14f, mouth = (float)Math.Sqrt(side * side + (up - 2f) * (up - 2f) * 1.3f);
                    if (eye * eye + high * high < 1f)
                        return dark;
                    if (up < -6f && mouth > 30f && mouth < 41f && Math.Abs(side) < 42f)
                        return dark;
                    if ((Math.Abs(side) - 46f) * (Math.Abs(side) - 46f) + (up + 2f) * (up + 2f) * 1.4f < 70f)
                        return cheek;
                    if (Math.Abs(side) < 96f)
                        return up < -36f || up > 62f ? shade : yellow;
                    return colors[(int)((CityMath.Fractal(side / 30f, up / 20f, 6, 2) + up / 260f + 0.4f) * 6.5f) % 6];
                }
                for (int k = 4; k < UP; k++)
                    for (int i = 0; i < AROUND; i++)
                    {
                        V3 On(int a, int c)
                        {
                            float up = c * 180f / UP, turn = a * 360f / AROUND, r = CityMath.Sin(up) * SIZE;
                            return new V3(CityMath.Sin(turn) * r, 23f - CityMath.Cos(up) * SIZE, CityMath.Cos(turn) * r);
                        }
                        float middle = (i + 0.5f) * 360f / AROUND - 180f, height = (k + 0.5f) * 180f / UP - 90f;
                        b.Panel(On(i + 1, k), On(i, k), On(i, k + 1), On(i + 1, k + 1), dark);
                        b.Panel(On(i, k), On(i + 1, k), On(i + 1, k + 1), On(i, k + 1), Show(middle, height));
                    }
                b.Cylinder(0f, 7f, 0f, 19f, 34f, dark, 20);
            });
        }

        /// <summary>
        /// The old street under a round roof with lights
        /// </summary>
        private static void Fremont(CityBuilder b, int gold)
        {
            int steel = b.Paint(0xE0E0DA);
            int[] lights = { b.Paint(0xE0407A), b.Paint(0x3F7AE0), b.Paint(0xF2C23A), b.Paint(0x3FC48A), b.Paint(0x9A4FE0) };
            b.KeepClear(-86f, FREMONT, 148f, 14f);
            b.At(-86f, b.Height(-86f, FREMONT), FREMONT, 0f, () =>
            {
                for (int i = 0; i < 18; i++)
                {
                    float x = -72f + i * 8f;
                    const int PARTS = 10;
                    for (int k = 0; k < PARTS; k++)
                    {
                        V3 On(float along, int part) => new V3(along, 11f + 6f * CityMath.Sin(part * 180f / PARTS), -8.6f * CityMath.Cos(part * 180f / PARTS));
                        int color = lights[(int)(CityMath.Fractal(i / 2.4f, k / 3f, 9, 2) * 6f) % 5];
                        b.Panel(On(x, k), On(x, k + 1), On(x + 8f, k + 1), On(x + 8f, k), steel);
                        b.Panel(On(x, k), On(x + 8f, k), On(x + 8f, k + 1), On(x, k + 1), color);
                    }
                    if (i % 2 == 0)
                        foreach (float side in new[] { -8.6f, 8.6f })
                            b.Box(x, -0.5f, side, 0.6f, 11.6f, 0.6f, steel);
                }
            });
            foreach (float x in new[] { -158f, -126f, -94f, -62f, -30f })
                foreach (float side in new[] { -1f, 1f })
                {
                    string[] names = { "GOLDEN", "NUGGET", "FOUR QUEENS", "PIONEER", "BINION", "LUCKY", "PLAZA", "SLOTS", "MINT", "HORSESHOE" };
                    int number = (int)((x + 158f) / 32f) * 2 + (side > 0f ? 1 : 0);
                    b.Landmark(x, FREMONT + side * 20f, side > 0f ? 0f : 180f, 29f, 20f, () =>
                    {
                        b.Hall(0f, -1f, 1f, 27f, 14f + number * 3 % 4 * 3.5f, 14f, b.Windows(0xE0C8A0, 0x5A5A68), b.Concrete(0xC9BCA4));
                        b.Box(0f, 4.4f, -7.4f, 27f, 1.6f, 2.6f, lights[number % 5]);
                        b.Box(0f, 4.2f, -7.4f, 27.3f, 0.3f, 2.9f, gold, -1, 0f, false);
                        b.Sign(names[number], 0f, 7f, -6.3f, 0f, 2.2f, lights[(number + 2) % 5]);
                    });
                }
        }

        /// <summary>
        /// The tall tower at the north end
        /// </summary>
        private static void Tower(CityBuilder b, int white)
        {
            int red = b.Paint(0xC9383A), glass = b.Glass(0x3A4A5A), concrete = b.Concrete(0xE0D9CC);
            b.Landmark(TOWER_X, TOWER_Z, 0f, 48f, 44f, () =>
            {
                b.Hall(0f, -1f, -6f, 40f, 12f, 22f, b.Windows(0xE6DAC0, 0x5A6A7A), concrete);
                for (int i = 0; i < 3; i++)
                    b.At(0f, 0f, 10f, 60f + i * 120f, () => b.Beam(new V3(0f, -1f, -9f), new V3(0f, 84f, -2.6f), 3f, 3.6f, concrete));
                b.Cylinder(0f, -1f, 10f, 3.4f, 102f, concrete, 12);
                b.Round(0f, 92f, 10f, 20, glass, false, 4f, 0f, 9.4f, 8f, 10f, 9f, 10f, 14f);
                b.Cylinder(0f, 106f, 10f, 10.6f, 1.2f, red, 20);
                b.Cylinder(0f, 107.2f, 10f, 7f, 3f, white, 16);
                b.Cylinder(0f, 110.2f, 10f, 1f, 8f, white, 10);
                b.Cylinder(0f, 118f, 10f, 0.4f, 18f, red, 8, false);
                b.Sign("STRATOS", 0f, 12f, -16f, 0f, 2.6f, red);
            });
        }

        private static void Airport(CityBuilder b, int white)
        {
            int glass = b.Glass(0x5F8796), line = b.Paint(0xF0EBDD), steel = b.Paint(0xC4C8CA), yellow = b.Paint(0xE9B93A);
            b.Landmark(190f, -218f, 90f, 54f, 18f, () =>
            {
                b.Hall(0f, -1f, 0f, 52f, 9f, 15f, glass, white);
                for (int i = 0; i < 6; i++)
                    b.Gable(-21.6f + i * 8.6f, 8f, 0f, 8.4f, 17f, 2f, white, steel);
                b.Sign("HARRY REID", 0f, 8.6f, -8.6f, 0f, 1.5f, b.Paint(0x2F4A8A));
            });
            b.Landmark(188f, -24f, 90f, 30f, 20f, () => { b.Hall(0f, -1f, 0f, 28f, 9f, 18f, b.Corrugated(0xC4CCD0), steel); b.Gable(0f, 8f, 0f, 19f, 29f, 3f, steel, steel, 90f); });
            b.Landmark(186f, -168f, 90f, 10f, 10f, () =>
            {
                b.Taper(0f, -1f, 0f, 6f, 6f, 25f, 4f, 4f, white);
                b.Round(0f, 24f, 0f, 8, glass, true, 3f, 0f, 5f, 2f, 5.4f, 5f);
                b.Cylinder(0f, 29f, 0f, 5.8f, 0.6f, white, 8);
                b.Cylinder(0f, 29.6f, 0f, 0.15f, 5f, b.Paint(0xC9383A), 6, false);
            });
            Airliner(b, 218f, -196f, 180f, 0x2F5FC4);
            Airliner(b, 220f, -152f, 180f, 0xC9383A);
            Airliner(b, 222f, -26f, 240f, 0xE0742E, 0.8f);
            for (int i = 0; i < 13; i++)
                b.OnGround(RUNWAY, -318f + i * 24f, 0f, () => b.Box(0f, -0.2f, 0f, 0.8f, 0.24f, 11f, line, -1, 0f, false));
            foreach (float z in new[] { -326f, -14f })
                for (int i = 0; i < 8; i++)
                    b.OnGround(RUNWAY - 9.1f + i * 2.6f, z, 0f, () => b.Box(0f, -0.2f, 0f, 1.2f, 0.24f, 7f, line, -1, 0f, false));
            b.OnGround(292f, -290f, 0f, () => { b.Cylinder(0f, -0.5f, 0f, 0.1f, 6f, white, 6); b.Beam(new V3(0f, 5.2f, 0f), new V3(2.6f, 4.8f, 0.6f), 0.7f, 0.7f, yellow, false); });
        }

        private static void Gold(CityBuilder b, float x, float z, int color, string name)
        {
            int glass = b.Glass(color, 0xE0D6C0), white = b.Paint(0xF6F1E6);
            b.Landmark(x, z, 90f, 74f, 46f, () =>
            {
                // The tower is a little bent
                for (int i = -2; i <= 2; i++)
                    b.Hall(i * 13.2f, -1f, 6f - i * i * 1.9f, 13.4f, i == 0 ? 61f : 58f, 16f, glass, white, i * -15f);
                b.Box(0f, 5.2f, -12f, 30f, 0.9f, 15f, white);
                foreach (float side in new[] { -13f, -4.5f, 4.5f, 13f })
                    b.Cylinder(side, -0.5f, -18.4f, 0.6f, 5.8f, white, 10);
                b.Sign(name, 0f, 52f, -2.6f, 0f, 2.4f, white);
            });
        }
    }
}

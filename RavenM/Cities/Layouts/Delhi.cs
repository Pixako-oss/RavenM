using System;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// New Delhi with its wide avenue from the palace to India Gate and the white rings of Connaught Place, and Old Delhi with
    /// its alleys, the Red Fort and the great mosque.
    /// </summary>
    public static class Delhi
    {
        private static readonly float[] YAMUNA = { 292f, -470f, 286f, -300f, 292f, -150f, 284f, 0f, 292f, 150f, 286f, 300f, 294f, 470f };
        private const float HALF = 24f, AXIS = -60f, GATE = 150f, RING_X = -20f, RING_Z = 70f, FORT_X = 182f, FORT_Z = 246f, MOSQUE_X = 42f, MOSQUE_Z = 200f, TOMB_X = 152f, TOMB_Z = -226f, MINAR_X = -206f, MINAR_Z = -232f, LOTUS_X = 26f, LOTUS_Z = -230f;

        private static float Away(float x, float z, float cx, float cz) => (float)Math.Sqrt((x - cx) * (x - cx) + (z - cz) * (z - cz));

        private static bool In(float x, float z, float cx, float cz, float halfX, float halfZ) => Math.Abs(x - cx) < halfX && Math.Abs(z - cz) < halfZ;

        public static CityMap Build()
        {
            var b = new CityBuilder("delhi", "Delhi", 1911);
            b.Grows(CityTree.Round, CityTree.Banyan, CityTree.Round, CityTree.Flame);
            b.Grows(CityTree.Palm, CityTree.FanPalm, CityTree.Palm);
            b.Grows(CityTree.Bush, CityTree.Bush, CityTree.Banana, CityTree.Bush);
            b.Meadow = new CityMeadow { Height = 0.3f, Flowers = new[] { 0xF2A030, 0xE85A3A, 0xF2D24B }, Blooming = 0.08f };
            int red = b.Stone(0xB5654A), paving = b.Paving(0xC0AE94), asphalt = b.Asphalt, grass = b.Grass(0x7E9A4C, 0x67823C), bed = b.Dirt(0x8C7C5E, 0x75684E), bank = b.Dirt(0xB59E74, 0x9C8A60), sandstone = b.Paving(0xB9765A), white = b.Paint(0xF3EEE2), marble = b.Stone(0xEFE9DC), cream = b.Stone(0xDDC59A), steel = b.Paint(0x77706A);
            var yamuna = new CityRiver(YAMUNA, 3);
            b.Landscape((x, z) =>
            {
                float land = 5f + CityMath.Fractal(x / 90f, z / 90f, 5, 2) * 0.6f;
                land += 2.6f * (1f - CityMath.Smooth(44f, 66f, Away(x, z * 0.7f, -236f, AXIS * 0.7f)));
                return CityMath.Lerp(-5f, land, CityMath.Smooth(HALF - 2.5f, HALF + 4f, yamuna.Distance(x, z)));
            }, paving);
            bool InLawn(float x, float z) => x > -128f && x < 106f && Math.Abs(z - AXIS) > 12f && Math.Abs(z - AXIS) < 33f;
            bool InGarden(float x, float z) => In(x, z, TOMB_X, TOMB_Z, 68f, 60f) || In(x, z, MINAR_X, MINAR_Z, 62f, 60f) || In(x, z, LOTUS_X, LOTUS_Z, 32f, 62f);
            b.Cover(bank, (x, z, h) => yamuna.Distance(x, z) < HALF + 17f);
            b.Cover(bed, (x, z, h) => h < 0.6f);
            b.Cover(grass, (x, z, h) => InLawn(x, z) || InGarden(x, z) || Away(x, z, RING_X, RING_Z) < 27f || Away(x, z, GATE, AXIS) > 46f && Away(x, z, GATE, AXIS) < 66f && x < 224f);
            b.Cover(sandstone, (x, z, h) => In(x, z, FORT_X, FORT_Z, 42f, 48f) || In(x, z, -222f, AXIS, 46f, 28f));
            b.Cover(grass, (x, z, h) => In(x, z, FORT_X - 8f, FORT_Z, 26f, 27f) && Math.Abs(z - FORT_Z) > 7f && Math.Abs(x - FORT_X + 8f) > 3f || In(x, z, -204f, 10f, 46f, 26f) && Away(x, z, -204f, 10f) > 26f);
            // Paths through the garden of the tomb
            b.Cover(sandstone, (x, z, h) => In(x, z, TOMB_X, TOMB_Z, 68f, 60f) && (Math.Abs(x - TOMB_X) < 3.5f || Math.Abs(z - TOMB_Z) < 3.5f) || In(x, z, TOMB_X, TOMB_Z, 31f, 31f) || Away(x, z, LOTUS_X, LOTUS_Z) < 27f || In(x, z, LOTUS_X, -174f, 4f, 30f) || In(x, z, MINAR_X, MINAR_Z, 26f, 26f));
            b.NoHouses = (x, z) => Math.Abs(z - AXIS) < 35f && x > -290f && x < 240f || Away(x, z, GATE, AXIS) < 66f || InGarden(x, z) || Away(x, z, RING_X, RING_Z) < 66f || In(x, z, FORT_X, FORT_Z, 48f, 54f) || In(x, z, MOSQUE_X, MOSQUE_Z, 30f, 29f) || In(x, z, -204f, 10f, 48f, 32f) || yamuna.Distance(x, z) < HALF + 15f || x > 290f;

            string[] signs = { "CHAI", "SAREES", "SWEETS", "HOTEL", "LASSI", "CURRY", "BOOKS", "JEWELLERS", "TAILOR", "MOBILE", "PARATHA", "SPICES" };
            int[] shops = { b.Shops(0x6B4A3A, 0xE9982E), b.Shops(0x4A5A4A, 0xD0483A), b.Shops(0x7A6A54, 0x3F8A6C), b.Shops(0x4A4A5A, 0xE9C84B) };
            int[] flat = { b.Concrete(0xC2B69E), b.Paint(0xB5A68C) };
            var old = new CityStyle
            {
                Walls = new[] { b.Plaster(0xE9C88C), b.Plaster(0xD98A6A), b.Brick(0xB5694A, 0xCDBB9C), b.Plaster(0x8FB8B0), b.Plaster(0xF0DDB4), b.Plaster(0xE3A64E), b.Plaster(0xC9A0A8) }, Shops = shops, Signs = signs, Roofs = flat, Trim = b.Paint(0xE6D8BA), Accents = new[] { b.Paint(0x3F7A6C), b.Paint(0x7A4A34), b.Paint(0x3E6E9A) }, Inside = b.Plaster(0xE9DCC0),
                Window = CityWindow.Balconies, MinFloors = 2, MaxFloors = 4, MinWidth = 8f, MaxWidth = 13f, Sidewalk = 3f, Behind = 0.95f, Alleys = 0.25f, Banners = 0.7f, Tanks = 0.45f, Coolers = 0.5f, Tables = 0.15f,
            };
            var modern = new CityStyle
            {
                Walls = new[] { b.Windows(0xD9CDB4), b.Glass(0x6F8C96), b.Plaster(0xE3D6BC), b.Brick(0xB0684C), b.Windows(0xC9A98A) }, Shops = shops, Signs = signs, Roofs = flat, Trim = b.Paint(0xDCD2BE), Inside = b.Plaster(0xEAE0CC), Window = CityWindow.Lines, MinFloors = 5, MaxFloors = 11, MinWidth = 14f, MaxWidth = 21f, Sidewalk = 5f, Behind = 0.5f, Coolers = 0.4f,
            };
            var town = new CityStyle
            {
                Walls = new[] { b.Plaster(0xF0E6CE), b.Brick(0xB0684C, 0xD0C2A8), b.Plaster(0xE6CFA4), b.Plaster(0xDDE0D2), b.Plaster(0xE9B890) }, Shops = shops, Signs = signs, Roofs = flat, Trim = b.Paint(0xF0E8D6), Accents = new[] { b.Paint(0x6B4A34), b.Paint(0x4A6A5A) }, Inside = b.Plaster(0xEFE6D2),
                Window = CityWindow.Sills, MinFloors = 2, MaxFloors = 5, MinWidth = 11f, MaxWidth = 18f, Sidewalk = 5f, Behind = 0.7f, Alleys = 0.3f, Tanks = 0.4f, Coolers = 0.3f, Banners = 0.25f, Others = new[] { modern }, Mix = 0.14f,
            };
            b.Horizon(b.Grass(0x93A35C, 0x7C8C4C), town, 0.035f);

            CityRoad Way(float width, CityStyle style, params float[] spots) => b.Road(width, style, asphalt, paving, spots);
            float[] Circle(float cx, float cz, float radius)
            {
                var spots = new float[50];
                for (int i = 0; i <= 24; i++)
                {
                    spots[i * 2] = cx + CityMath.Sin(i * 15f) * radius;
                    spots[i * 2 + 1] = cz + CityMath.Cos(i * 15f) * radius;
                }
                return spots;
            }
            var kartavya = Way(18f, null, -182f, AXIS, 116f, AXIS);
            Way(14f, null, Circle(GATE, AXIS, 37f));
            Way(14f, null, 186f, AXIS, 236f, AXIS);
            Way(13f, null, Circle(RING_X, RING_Z, 35f));
            Way(14f, town, Circle(RING_X, RING_Z, 74f));
            // The streets that meet at Connaught Place
            Way(13f, modern, -94f, RING_Z, -290f, RING_Z);
            Way(13f, modern, 54f, RING_Z, 236f, RING_Z);
            Way(13f, town, RING_X, 144f, RING_X, 242f);
            var janpath = Way(13f, town, RING_X, -4f, RING_X, -340f);
            Way(13f, modern, 32f, 18f, 70f, -22f, 70f, AXIS);
            // North and south
            Way(13f, town, -290f, -340f, -290f, 340f);
            Way(13f, town, -136f, -340f, -136f, 340f);
            Way(13f, town, 70f, AXIS, 74f, -150f, 74f, -340f);
            Way(13f, town, 104f, 70f, 104f, 166f, 124f, 190f, 124f, 340f);
            var ring = Way(15f, town, 236f, -340f, 234f, -150f, 236f, AXIS, 232f, 70f, 238f, 166f, 237f, 340f);
            // East and west
            Way(13f, town, -290f, -108f, 236f, -108f);
            Way(13f, town, -340f, -158f, 234f, -158f);
            Way(13f, town, -340f, -302f, 236f, -302f);
            Way(12f, town, -290f, -12f, -136f, -12f, -99f, -12f, -72f, 14f);
            Way(13f, town, -340f, 166f, 238f, 166f);
            // Old Delhi
            Way(14f, old, -340f, 242f, 124f, 242f);
            Way(10f, old, -290f, 292f, 124f, 292f);
            Way(10f, old, -290f, 204f, RING_X, 204f);
            foreach (float x in new[] { -248f, -192f, -78f })
                Way(9f, old, x, 166f, x + 4f, 340f);
            foreach (float x in new[] { -20f, 52f })
                Way(9f, old, x, 242f, x, 340f);
            Way(13f, town, -60f, -108f, -60f, -302f);
            Way(13f, town, -210f, -108f, -210f, -158f);
            Way(13f, town, 124f, 318f, 237f, 318f);
            b.Plaza(FORT_X, FORT_Z, 92f, 100f, 0f, sandstone);
            b.Plaza(MOSQUE_X, MOSQUE_Z + 2f, 38f, 42f, 0f, sandstone, 7.9f, 9f);
            b.RoundPlaza(GATE, AXIS, 26f, paving);

            Way(13f, null, 319f, 70f, 384f, 70f);
            b.Quays(yamuna, HALF, red, 0.2f, 0.8f, 60);
            b.BridgeOver(yamuna, 288f, 70f, HALF, 11f, 2.6f, asphalt, steel);
            b.BoatRamp(yamuna, 288f, 20f, HALF, -1f, red);
            b.BoatRamp(yamuna, 288f, 116f, HALF, -1f, red);
            b.BoatRamp(yamuna, 288f, 206f, HALF, -1f, red);

            int palace = b.Point("President House", -204f, AXIS, 0, 13f, 18f, 90f);
            int parliament = b.Point("Parliament", -165f, 10f, -1, 9f);
            int bagh = b.Point("Karol Bagh", -210f, 166f, -1, 10f);
            int minar = b.Point("Qutub Minar", MINAR_X + 24f, MINAR_Z + 2f, -1, 10f);
            int lotus = b.Point("Lotus Temple", LOTUS_X, LOTUS_Z + 34f, -1, 10f);
            int park = b.Point("Janpath", RING_X, -108f, -1, 10f);
            int connaught = b.Point("Connaught Place", RING_X, RING_Z, -1, 14f);
            int chowk = b.Point("Chandni Chowk", -106f, 242f, -1, 10f);
            int mosque = b.Point("Great Mosque", MOSQUE_X, MOSQUE_Z - 4f, -1, 10f);
            int gate = b.Point("India Gate", GATE - 20f, AXIS, -1, 11f);
            int tomb = b.Point("Humayuns Tomb", TOMB_X, TOMB_Z + 42f, -1, 10f);
            int ghat = b.Point("Yamuna Bank", 232f, 74f, -1, 11f);
            int fort = b.Point("Red Fort", FORT_X + 2f, FORT_Z, 1, 13f, 18f, 90f);
            b.Link(palace, parliament, palace, minar, palace, park, parliament, bagh, parliament, connaught, bagh, chowk, bagh, connaught, minar, lotus, lotus, park, lotus, tomb, park, connaught, park, gate, connaught, mosque, connaught, gate, chowk, mosque, mosque, fort, gate, tomb, gate, ghat, tomb, ghat, ghat, fort);

            PresidentHouse(b, -252f, AXIS, cream, red);
            Parliament(b, -204f, 10f, cream, red);
            IndiaGate(b, cream, red);
            Connaught(b, white);
            RedFort(b, red, white, marble);
            GreatMosque(b, red, marble, white);
            Tomb(b, red, marble, white);
            Lotus(b, marble);
            Minar(b, red, cream, steel);
            Flag(b, RING_X, RING_Z + 13f);
            // Water next to the avenue
            int water = b.Paint(0x6F9A9E);
            foreach (float side in new[] { -24f, 24f })
                foreach (float x in new[] { -98f, 24f, 88f })
                    b.OnGround(x, AXIS + side, 0f, () => { b.Box(0f, -0.5f, 0f, 36f, 0.75f, 6f, cream); b.Box(0f, 0f, 0f, 35f, 0.3f, 5f, water, -1, 0f, false); });
            b.Skyscraper(-116f, 110f, 22f, 20f, 64f, b.Windows(0xE0D2B4), cream, 1);
            b.Skyscraper(84f, 104f, 22f, 20f, 76f, b.Glass(0x6F8C96), cream, 2);
            b.Skyscraper(-162f, 96f, 20f, 20f, 58f, b.Windows(0xC9A98A), cream, 1);
            b.Market(-166f, 226f, 0f, 1, 5, 0xE9982E, 0xD0483A, 0x3F8A6C, 0xE9C84B);
            b.Market(-50f, 258f, 0f, 1, 4, 0xE9982E, 0xD0483A, 0x3F8A6C, 0xE9C84B);
            b.Market(-106f, 186f, 0f, 1, 4, 0xE9982E, 0xD0483A, 0x3F8A6C, 0xE9C84B);

            b.Vehicles(palace, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(fort, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(connaught, CityVehicleType.Tank);
            b.Vehicles(gate, CityVehicleType.Tank);
            b.Vehicles(parliament, CityVehicleType.Jeep);
            b.Vehicles(bagh, CityVehicleType.Apc);
            b.Vehicles(minar, CityVehicleType.Quad);
            b.Vehicles(lotus, CityVehicleType.ArmedJeep);
            b.Vehicles(park, CityVehicleType.Quad);
            b.Vehicles(chowk, CityVehicleType.Quad);
            b.Vehicles(mosque, CityVehicleType.ArmedJeep);
            b.Vehicles(tomb, CityVehicleType.Apc);
            b.Vehicles(ghat, CityVehicleType.Jeep);
            b.VehicleAt(CityVehicleType.TransportHelicopter, -190f, -36f, 270f);
            b.VehicleAt(CityVehicleType.TransportHelicopter, FORT_X + 20f, FORT_Z + 24f, 90f);
            b.Turret(CityTurretType.AntiAir, -214f, -84f, 90f);
            b.Turret(CityTurretType.AntiAir, FORT_X - 20f, FORT_Z + 30f, 270f);
            b.Turret(CityTurretType.AntiTank, GATE - 22f, AXIS + 14f, 270f);
            b.Turret(CityTurretType.AntiTank, RING_X + 12f, RING_Z - 10f, 200f);
            b.Turret(CityTurretType.MachineGun, MOSQUE_X - 12f, MOSQUE_Z - 12f, 200f);
            b.Turret(CityTurretType.MachineGun, LOTUS_X + 14f, LOTUS_Z + 30f, 20f);
            b.Turret(CityTurretType.MachineGun, MINAR_X + 22f, MINAR_Z + 18f, 40f);
            b.Turret(CityTurretType.AntiTank, TOMB_X + 34f, TOMB_Z + 36f, 20f);
            b.Metro(RING_X - 15f, RING_Z - 12f, 0f, "METRO");
            b.Metro(-124f, 228f, 90f, "METRO");

            b.Avenue(kartavya, CityTree.Round, 17f, 27f, 1f);
            b.Avenue(janpath, CityTree.Round, 19f, 3f, 0.9f);
            b.Avenue(ring, CityTree.Round, 22f, 3f, 0.9f);
            b.Bus(-60f, 168f, 90f, 0x3F8A4C);
            b.Bus(150f, 68f, 90f, 0xD0483A);
            b.Bus(-138f, -210f, 0f, 0x3F8A4C);
            b.Life(grass, CityTree.Round, 0.2f, new[] { 0xF0EDE4, 0xF0EDE4, 0xB9BEC2, 0x26282B, 0xC23B30, 0x3E6FC4, 0xE9C84B }, b.FoodCart, b.Kiosk, b.Planter, b.Bicycles);
            b.Scatter(34, 0f, 60f, 280f, 26f, (x, z) => Mumbai.Rickshaw(b, x, z, b.Random.Range(0f, 360f)), (x, z) => !InLawn(x, z) && !InGarden(x, z) && yamuna.Distance(x, z) > HALF + 16f && !In(x, z, FORT_X, FORT_Z, 46f, 50f));
            b.Scatter(22, -40f, 200f, 270f, 24f, (x, z) => Cow(b, x, z), (x, z) => yamuna.Distance(x, z) > HALF + 6f && !In(x, z, FORT_X, FORT_Z, 46f, 50f) && !In(x, z, MOSQUE_X, MOSQUE_Z, 30f, 30f));
            b.Scatter(130, TOMB_X, TOMB_Z, 90f, 9f, (x, z) => b.Tree(b.Random.Chance(0.3f) ? CityTree.Palm : CityTree.Round, x, z, 0.95f), (x, z) => In(x, z, TOMB_X, TOMB_Z, 66f, 58f) && !In(x, z, TOMB_X, TOMB_Z, 34f, 34f) && Math.Abs(x - TOMB_X) > 6f && Math.Abs(z - TOMB_Z) > 6f);
            b.Scatter(80, MINAR_X, MINAR_Z, 84f, 9f, (x, z) => b.Tree(CityTree.Round, x, z, 0.95f), (x, z) => In(x, z, MINAR_X, MINAR_Z, 60f, 58f) && !In(x, z, MINAR_X, MINAR_Z, 32f, 32f));
            b.Scatter(40, LOTUS_X, LOTUS_Z, 70f, 8f, (x, z) => b.Tree(CityTree.Round, x, z, 0.8f), (x, z) => In(x, z, LOTUS_X, LOTUS_Z, 31f, 60f) && Away(x, z, LOTUS_X, LOTUS_Z) > 32f && Math.Abs(x - LOTUS_X) > 8f);

            b.Map.Radius = 326f;
            b.Map.Sky = new CitySky { Sun = 0xFFE2B4, SunPitch = 38f, SunYaw = 235f, Sky = 0x8CB4D2, Fog = 0xE0D6C2, FogDensity = 0.0015f };
            b.Map.Eye = new V3(62f, 42f, -92f);
            b.Map.Target = new V3(164f, 14f, -58f);
            return b.Finish();
        }

        /// <summary>
        /// The palace of the president with its dark dome. It looks along the avenue.
        /// </summary>
        private static void PresidentHouse(CityBuilder b, float x, float z, int cream, int red)
        {
            int wall = b.Windows(0xE0C89C, 0x6A5A48), copper = b.Paint(0x4E5650), roof = b.Concrete(0xC9B48E);
            b.Landmark(x, z, 270f, 62f, 32f, () =>
            {
                b.Hall(0f, -1f, 2f, 26f, 15f, 22f, wall, roof);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Hall(side * 21.5f, -1f, 3f, 17f, 12f, 20f, wall, roof);
                    b.Slab(side * 21.5f, 9.8f, -7f, 17.8f, 0.8f, 0.9f, red, false);
                    b.Box(side * 27f, 11f, -4f, 4f, 2.4f, 4f, cream);
                    b.Dome(side * 27f, 13.4f, -4f, 2.1f, 1.7f, cream, 12);
                }
                // A row of columns in front
                b.Box(0f, -1f, -11.4f, 27f, 1.5f, 5f, red);
                b.Ramp(0f, -0.2f, -15.6f, 20f, 0.7f, 3.6f, red);
                for (int i = 0; i < 10; i++)
                    if (i != 4 && i != 5)
                        b.Cylinder(-12f + i * 2.667f, 0.5f, -12.6f, 0.6f, 10.5f, cream, 12);
                b.Box(0f, 11f, -11.4f, 27f, 1.6f, 4.6f, cream);
                b.Box(0f, 12.6f, -11.4f, 28f, 0.5f, 5.4f, red);
                // The dome stands on a drum with a fence of stone
                b.Cylinder(0f, 14f, 2f, 9f, 3f, cream, 24);
                b.Cylinder(0f, 17f, 2f, 7.6f, 5f, red, 24);
                for (int i = 0; i < 16; i++)
                    b.Cylinder(CityMath.Sin(i * 22.5f) * 8.2f, 17f, 2f + CityMath.Cos(i * 22.5f) * 8.2f, 0.35f, 4.6f, cream, 8, false);
                b.Cylinder(0f, 21.6f, 2f, 8.7f, 0.7f, cream, 24);
                b.Dome(0f, 22.3f, 2f, 7.9f, 7.4f, copper, 24);
                b.Cylinder(0f, 29.4f, 2f, 0.12f, 7f, cream, 6, false);
            });
            // A tall column on the forecourt
            b.OnGround(x + 38f, z + 17f, 0f, () =>
            {
                b.Box(0f, -1f, 0f, 3.4f, 4f, 3.4f, red);
                b.Round(0f, 3f, 0f, 12, cream, true, 1f, 0f, 0.8f, 15f, 1.4f, 15.6f, 1.4f, 16.2f);
                b.Onion(0f, 16.2f, 0f, 0.8f, cream, copper);
            });
            b.Reserve(x + 38f, z + 17f, 5f, 5f);
        }

        /// <summary>
        /// The round house of parliament, with columns all around
        /// </summary>
        private static void Parliament(CityBuilder b, float x, float z, int cream, int red)
        {
            int wall = b.Windows(0xE0C89C, 0x6A5A48), roof = b.Concrete(0xC9B48E);
            b.Landmark(x, z, 90f, 50f, 50f, () =>
            {
                b.Cylinder(0f, -1f, 0f, 22.5f, 1.3f, red, 36);
                for (int i = 0; i < 36; i++)
                {
                    float a = i * 10f + 5f;
                    b.Cylinder(CityMath.Sin(a) * 21f, 0.3f, CityMath.Cos(a) * 21f, 0.5f, 7.7f, cream, 10);
                }
                for (int i = 0; i < 36; i++)
                    b.At(0f, 8f, 0f, i * 10f, () =>
                    {
                        b.Box(0f, 0f, -19.6f, 3.9f, 1.4f, 4.4f, cream);
                        b.Box(0f, 1.4f, -19.6f, 4f, 0.4f, 5f, red);
                    });
                b.Hall(0f, 0.3f, 0f, 24f, 10f, 24f, wall, roof);
                b.Cylinder(0f, 10.3f, 0f, 7.4f, 2.4f, cream, 24);
                b.Dome(0f, 12.7f, 0f, 7f, 4f, red, 24);
            });
        }

        private static void IndiaGate(CityBuilder b, int cream, int red)
        {
            int dark = b.Stone(0xC9AC7C);
            b.KeepClear(GATE, AXIS, 14f, 26f);
            b.OnGround(GATE, AXIS, 90f, () =>
            {
                b.Box(0f, -1f, 0f, 30f, 1.15f, 20f, red);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Box(side * 7.6f, -1f, 0f, 6.4f, 22f, 8.4f, cream);
                    b.Box(side * 7.6f, 0f, 0f, 7.2f, 2.4f, 9.2f, dark);
                    b.Box(side * 7.6f, 13.4f, 0f, 7f, 0.8f, 9f, dark, -1, 0f, false);
                    // Blind arches
                    foreach (float face in new[] { -4.25f, 4.25f })
                    {
                        b.Box(side * 7.6f, 3.4f, face, 2.8f, 8f, 0.2f, dark, -1, 0f, false);
                        b.Box(side * 7.6f, 16f, face, 3f, 3f, 0.2f, dark, -1, 0f, false);
                    }
                }
                b.Arch(0f, 13.4f, 0f, 4.4f, 4.4f, 1.2f, 8.4f, cream, 0f, 20);
                b.Box(0f, 18.4f, 0f, 9f, 2.6f, 8.4f, cream);
                b.Box(0f, 21f, 0f, 22.6f, 1f, 9.6f, dark);
                b.Box(0f, 22f, 0f, 21f, 4.4f, 8f, cream);
                foreach (float face in new[] { -4f, 4f })
                    b.Sign("INDIA", 0f, 23f, face * 1.02f, face < 0f ? 0f : 180f, 2.4f, dark);
                b.Box(0f, 26.4f, 0f, 22f, 0.7f, 9f, dark);
                b.Box(0f, 27.1f, 0f, 16f, 1.4f, 6.6f, cream);
                b.Box(0f, 28.5f, 0f, 11f, 1.2f, 5f, cream);
                b.Cylinder(0f, 29.7f, 0f, 1.8f, 0.8f, dark, 16);
            });
            // The canopy behind it
            b.OnGround(GATE + 20f, AXIS, 90f, () =>
            {
                b.Box(0f, -1f, 0f, 7f, 1.5f, 7f, red);
                foreach (float side in new[] { -2.3f, 2.3f })
                    foreach (float row in new[] { -2.3f, 2.3f })
                        b.Cylinder(side, 0.5f, row, 0.4f, 6f, cream, 10);
                b.Box(0f, 6.5f, 0f, 6.6f, 0.8f, 6.6f, cream);
                b.Taper(0f, 7.3f, 0f, 5f, 5f, 1.8f, 3f, 3f, cream);
                b.Dome(0f, 9.1f, 0f, 1.8f, 1.8f, cream, 12);
                b.Box(0f, 0.5f, 0f, 1.6f, 1.6f, 1.6f, dark);
                b.Box(0f, 2.1f, 0f, 0.8f, 2.4f, 0.6f, b.Paint(0x2F302E));
            });
            b.Reserve(GATE + 20f, AXIS, 8f, 8f);
        }

        /// <summary>
        /// Two floors of white columns, bent around the park
        /// </summary>
        private static void Connaught(CityBuilder b, int white)
        {
            int wall = b.Windows(0xF3EEE2, 0x5A6468), trim = b.Paint(0xFFFBF0), roof = b.Concrete(0xCFC8B8);
            int[] awnings = { b.Paint(0xD0483A), b.Paint(0xE9982E), b.Paint(0x3F8A6C), b.Paint(0x3E6E9A) };
            string[] names = { "REGAL", "PLAZA", "BOOKS", "COFFEE", "BATA", "ODEON", "TAILOR", "SWEETS" };
            for (int i = 0; i < 20; i++)
            {
                // Openings where the streets come in
                if (i % 5 == 0)
                    continue;
                float a = i * 18f, x = RING_X + CityMath.Sin(a) * 55f, z = RING_Z + CityMath.Cos(a) * 55f;
                int number = i;
                b.Landmark(x, z, a, 17f, 13f, () =>
                {
                    b.Hall(0f, -1f, 1.6f, 15.4f, 9.6f, 8.6f, wall, roof);
                    for (int c = 0; c < 6; c++)
                        b.Cylinder(-6.6f + c * 2.64f, -0.5f, -5f, 0.36f, 8.3f, trim, 10);
                    b.Box(0f, 7.8f, -4f, 15.2f, 0.9f, 2.8f, trim);
                    b.Box(0f, 8.7f, -5.1f, 15.2f, 0.9f, 0.3f, trim);
                    b.Sign(names[number % 8], 0f, 5.2f, -2.9f, 0f, 1f, awnings[number % 4]);
                });
            }
        }

        private static void RedFort(CityBuilder b, int red, int white, int marble)
        {
            int dark = b.Stone(0x9A5440), roof = b.Concrete(0xC4A07C);
            float west = FORT_X - 44f, east = FORT_X + 44f, south = FORT_Z - 48f, north = FORT_Z + 48f;
            // Walls with a gate in the west and one in the south
            b.LongWall(west, FORT_Z + 11f, west, north, 9f, 3f, red, true);
            b.LongWall(west, south, west, FORT_Z - 11f, 9f, 3f, red, true);
            b.LongWall(west, north, east, north, 9f, 3f, red, true);
            b.LongWall(east, north, east, south, 9f, 3f, red, true);
            b.LongWall(east, south, FORT_X + 7f, south, 9f, 3f, red, true);
            b.LongWall(FORT_X - 7f, south, west, south, 9f, 3f, red, true);
            void Tower(float x, float z, float height, float radius)
            {
                b.OnGround(x, z, 0f, () =>
                {
                    b.Cylinder(0f, -1f, 0f, radius, height + 1f, red, 8);
                    b.Cylinder(0f, height, 0f, radius + 0.5f, 0.7f, dark, 8);
                    for (int i = 0; i < 8; i++)
                        b.Cylinder(CityMath.Sin(i * 45f) * radius * 0.72f, height + 0.7f, CityMath.Cos(i * 45f) * radius * 0.72f, 0.22f, 2.4f, red, 6, false);
                    b.Cylinder(0f, height + 3.1f, 0f, radius, 0.4f, dark, 8, false);
                    b.Onion(0f, height + 3.5f, 0f, radius * 0.72f, white, dark);
                });
                b.Reserve(x, z, radius * 2f, radius * 2f);
            }
            foreach (float x in new[] { west, east })
                foreach (float z in new[] { south, north })
                    Tower(x, z, 12f, 3.6f);
            foreach (float side in new[] { -8f, 8f })
                Tower(FORT_X + side, south, 11f, 2f);
            // The Lahori Gate
            b.KeepClear(west, FORT_Z, 14f, 11f);
            foreach (float side in new[] { -9.4f, 9.4f })
                Tower(west, FORT_Z + side, 17f, 3.8f);
            b.OnGround(west, FORT_Z, 90f, () =>
            {
                foreach (float side in new[] { -1f, 1f })
                    b.Box(side * 5f, -1f, 0f, 3f, 16f, 7f, red);
                b.Arch(0f, 5.4f, 0f, 3.5f, 3.6f, 1f, 7f, dark, 0f, 14);
                b.Box(0f, 10f, 0f, 7f, 5f, 7f, red);
                b.Box(0f, 15f, 0f, 14f, 0.7f, 8f, dark);
                for (int i = 0; i < 7; i++)
                {
                    float along = -4.8f + i * 1.6f;
                    b.Box(along, 15.7f, 0f, 0.3f, 1.6f, 1.6f, red, -1, 0f, false);
                    if (i < 6)
                        b.Dome(along + 0.8f, 17.6f, 0f, 0.7f, 0.8f, white, 8, false);
                }
                b.Box(0f, 17.3f, 0f, 10.6f, 0.3f, 2f, white, -1, 0f, false);
                b.Cylinder(0f, 17f, 0f, 0.1f, 9f, white, 6, false);
                b.Box(1.7f, 24.6f, 0f, 3.2f, 0.66f, 0.05f, b.Paint(0xF29A3A), -1, 0f, false);
                b.Box(1.7f, 23.94f, 0f, 3.2f, 0.66f, 0.05f, white, -1, 0f, false);
                b.Box(1.7f, 23.28f, 0f, 3.2f, 0.66f, 0.05f, b.Paint(0x2F8A4A), -1, 0f, false);
            });
            // The hall with many columns
            b.Landmark(FORT_X + 30f, FORT_Z, 90f, 34f, 17f, () =>
            {
                b.Box(0f, -1f, 0f, 33f, 1.5f, 16f, red);
                b.Ramp(0f, -0.1f, -9f, 31f, 0.6f, 2.2f, red);
                for (int i = 0; i < 10; i++)
                    for (int row = 0; row < 4; row++)
                        b.Box(-14.4f + i * 3.2f, 0.5f, -6.6f + row * 4.4f, 0.7f, 5.5f, 0.7f, red);
                b.Box(0f, 6f, 0f, 33f, 1f, 16f, red, roof);
                b.Box(0f, 5.6f, -8.3f, 34f, 0.3f, 1.8f, dark, -1, 0f, false);
                foreach (float side in new[] { -15f, 15f })
                    b.Onion(side, 7f, -6.6f, 0.9f, white, dark);
                b.Box(0f, 0.5f, 6f, 5f, 2f, 2.4f, marble);
                foreach (float side in new[] { -2f, 2f })
                    b.Cylinder(side, 2.5f, 6f, 0.15f, 2.2f, marble, 6, false);
                b.Box(0f, 4.7f, 6f, 5f, 0.3f, 2.4f, marble);
            });
            // A little mosque of white marble, and two barracks
            b.Landmark(FORT_X + 28f, FORT_Z - 32f, 90f, 15f, 12f, () =>
            {
                b.Hall(0f, -1f, 0f, 13f, 6.5f, 9f, marble, marble);
                foreach (float side in new[] { -4f, 0f, 4f })
                    b.Onion(side, 5.5f, 0f, side == 0f ? 2f : 1.5f, white, dark);
            });
            int wall = b.Windows(0xC07A5A, 0x4A4038);
            b.Landmark(FORT_X - 14f, FORT_Z + 36f, 0f, 38f, 12f, () => { b.Hall(0f, -1f, 0f, 36f, 9.6f, 10f, wall, roof); b.Slab(0f, 4.2f, -5f, 36.4f, 0.4f, 0.5f, dark, false); });
            b.Landmark(FORT_X - 26f, FORT_Z - 35f, 180f, 28f, 12f, () => { b.Hall(0f, -1f, 0f, 26f, 9.6f, 10f, wall, roof); b.Slab(0f, 4.2f, -5f, 26.4f, 0.4f, 0.5f, dark, false); });
        }

        /// <summary>
        /// The great mosque on its square above the street. Three domes, two tall towers, and galleries around the yard.
        /// </summary>
        private static void GreatMosque(CityBuilder b, int red, int marble, int white)
        {
            int black = b.Paint(0x4A4440), water = b.Paint(0x6F9A9E);
            // The mosque stands in the north and looks south over the yard
            b.Landmark(MOSQUE_X, MOSQUE_Z + 15f, 0f, 36f, 13f, () =>
            {
                b.Hall(0f, -1f, 1f, 30f, 10.5f, 10f, red, red);
                // The high front in the middle
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Box(side * 4.4f, -1f, -4.8f, 2f, 15f, 2f, red);
                    b.Box(side * 4.4f, 1f, -5.85f, 0.9f, 11f, 0.12f, marble, -1, 0f, false);
                    for (int i = 0; i < 3; i++)
                        b.Arch(side * (7.4f + i * 3.2f), 4.2f, -4.3f, 1.2f, 1.5f, 0.35f, 0.3f, marble, 0f, 10, false);
                    b.Slab(side * 10.4f, 7.6f, -4.1f, 10f, 0.8f, 0.5f, marble, false);
                }
                b.Arch(0f, 7.4f, -4.8f, 3.2f, 3.6f, 0.8f, 1.9f, marble, 0f, 14);
                b.Box(0f, 11.7f, -4.8f, 7f, 2.3f, 1.9f, red);
                b.Box(0f, 14f, -4.8f, 11.4f, 0.5f, 2.4f, marble);
                // Domes with dark stripes
                foreach (float side in new[] { -9.6f, 0f, 9.6f })
                {
                    float size = side == 0f ? 4.2f : 3.4f;
                    b.Cylinder(side, 9.5f, 1.6f, size * 0.74f, 1.6f, red, 16);
                    b.Onion(side, 11f, 1.6f, size, white, b.Paint(0xD9A93A));
                    for (int i = 0; i < 12; i++)
                    {
                        float sin = CityMath.Sin(i * 30f), cos = CityMath.Cos(i * 30f);
                        V3 On(float r, float y) => new V3(side + sin * r * size, 11f + y * size, 1.6f + cos * r * size);
                        b.Beam(On(0.72f, 0f), On(1.01f, 0.5f), 0.2f, 0.12f, black, false);
                        b.Beam(On(1.01f, 0.5f), On(0.96f, 1f), 0.2f, 0.12f, black, false);
                        b.Beam(On(0.96f, 1f), On(0.61f, 1.5f), 0.2f, 0.12f, black, false);
                    }
                }
                foreach (float side in new[] { -17f, 17f })
                {
                    b.Cylinder(side, -1f, -2.6f, 1.5f, 24f, red, 10);
                    for (int i = 0; i < 5; i++)
                        b.At(side, 0f, -2.6f, i * 72f, () => b.Box(0f, 1f, -1.44f, 0.4f, 21f, 0.2f, marble, -1, 0f, false));
                    foreach (float y in new[] { 8f, 15.5f, 22.6f })
                        b.Cylinder(side, y, -2.6f, 2.1f, 0.6f, marble, 10, false);
                    for (int i = 0; i < 6; i++)
                        b.Cylinder(side + CityMath.Sin(i * 60f) * 1.2f, 23.2f, -2.6f + CityMath.Cos(i * 60f) * 1.2f, 0.16f, 2f, marble, 6, false);
                    b.Onion(side, 25.2f, -2.6f, 1.2f, white, black);
                }
            });
            // Galleries left and right, and the gate above the stairs
            foreach (float side in new[] { -1f, 1f })
                for (int part = 0; part < 2; part++)
                {
                    float z = MOSQUE_Z - 12f + part * 15f;
                    if (part == 0 && side < 0f)
                        z = MOSQUE_Z - 13f;
                    b.Landmark(MOSQUE_X + side * 17f, z, side > 0f ? 90f : 270f, 11f, 4f, () =>
                    {
                        b.Box(0f, -0.5f, 1.4f, 11f, 5f, 0.5f, red);
                        for (int i = 0; i < 5; i++)
                            b.Box(-5.2f + i * 2.6f, -0.5f, -1.4f, 0.5f, 5f, 0.5f, red);
                        b.Box(0f, 4.5f, 0f, 11.4f, 0.6f, 4f, red);
                        b.Box(0f, 5.1f, 0f, 11.4f, 0.25f, 4.2f, marble, -1, 0f, false);
                    });
                }
            b.Landmark(MOSQUE_X, MOSQUE_Z - 18f, 0f, 14f, 6f, () =>
            {
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Box(side * 4.4f, -1f, 0f, 3.6f, 10f, 5f, red);
                    b.Box(side * 4.4f, 2f, -2.55f, 1.8f, 5f, 0.14f, marble, -1, 0f, false);
                    b.Onion(side * 5.4f, 11f, 0f, 0.8f, white, black);
                }
                b.Arch(0f, 4.6f, 0f, 2.5f, 2.8f, 0.8f, 5f, marble, 0f, 12);
                b.Box(0f, 8.2f, 0f, 5.2f, 0.8f, 5f, red);
                b.Box(0f, 9f, 0f, 13f, 2f, 5.4f, red);
                for (int i = -3; i <= 3; i++)
                    b.Dome(i * 1.1f, 11f, 0f, 0.5f, 0.7f, white, 8, false);
            });
            b.OnGround(MOSQUE_X, MOSQUE_Z + 1f, 0f, () => { b.Box(0f, -0.5f, 0f, 7f, 1f, 7f, marble); b.Box(0f, 0.3f, 0f, 6f, 0.25f, 6f, water, -1, 0f, false); });
            b.Reserve(MOSQUE_X, MOSQUE_Z + 1f, 8f, 8f);
        }

        /// <summary>
        /// The tomb of Humayun in its garden
        /// </summary>
        private static void Tomb(CityBuilder b, int red, int marble, int white)
        {
            int dark = b.Paint(0x6E4034), gold = b.Paint(0xD9A93A);
            b.Landmark(TOMB_X, TOMB_Z, 180f, 62f, 62f, () =>
            {
                const float HIGH = 3f;
                b.Box(0f, -1f, 0f, 46f, HIGH + 1f, 46f, red);
                for (int side = 0; side < 4; side++)
                    b.At(0f, 0f, 0f, side * 90f, () =>
                    {
                        b.Ramp(0f, -0.1f, -26.4f, 6f, HIGH + 0.1f, 7.2f, marble);
                        for (int i = 0; i < 12; i++)
                        {
                            float along = -20.9f + i * 3.8f;
                            if (Math.Abs(along) < 4f)
                                continue;
                            b.Box(along, 0f, -23.02f, 2f, 1.7f, 0.1f, dark, -1, 0f, false);
                            b.Arch(along, 1.7f, -23.06f, 1f, 0.8f, 0.3f, 0.2f, marble, 0f, 8, false);
                        }
                        foreach (float half in new[] { -13.2f, 13.2f })
                            b.Box(half, HIGH, -22.8f, 19.4f, 0.8f, 0.3f, red);
                    });
                b.At(0f, HIGH, 0f, 0f, () =>
                {
                    b.Hall(0f, 0f, 0f, 20f, 11f, 20f, red, red);
                    for (int side = 0; side < 4; side++)
                        b.At(0f, 0f, 0f, side * 90f, () =>
                        {
                            // A high arch on each side
                            foreach (float half in new[] { -1f, 1f })
                            {
                                b.Box(half * 4.6f, 0f, -10.9f, 2f, 14f, 1.8f, red);
                                b.Box(half * 4.6f, 1f, -11.85f, 0.8f, 11f, 0.1f, marble, -1, 0f, false);
                                b.Box(half * 8f, 1.2f, -10.05f, 2.4f, 3f, 0.14f, marble, -1, 0f, false);
                                b.Box(half * 8f, 5.8f, -10.05f, 2.4f, 3f, 0.14f, marble, -1, 0f, false);
                                b.Box(half * 8f, 1.5f, -10.12f, 1.6f, 2.5f, 0.1f, dark, -1, 0f, false);
                                b.Box(half * 8f, 6.1f, -10.12f, 1.6f, 2.5f, 0.1f, dark, -1, 0f, false);
                            }
                            b.Arch(0f, 7.6f, -10.9f, 3.5f, 3.4f, 0.7f, 1.7f, marble, 0f, 14);
                            b.Box(0f, 11.7f, -10.9f, 7.4f, 2.3f, 1.8f, red);
                            b.Box(0f, 14f, -10.9f, 11.6f, 0.4f, 2.2f, marble);
                            b.At(8f, 11f, -8f, 0f, () =>
                            {
                                foreach (float cx in new[] { -1f, 1f })
                                    foreach (float cz in new[] { -1f, 1f })
                                        b.Box(cx, 0f, cz, 0.3f, 2.2f, 0.3f, red);
                                b.Box(0f, 2.2f, 0f, 3.2f, 0.3f, 3.2f, marble);
                                b.Dome(0f, 2.5f, 0f, 1.3f, 1.4f, white, 10);
                            });
                        });
                    b.Cylinder(0f, 11f, 0f, 6.2f, 4.6f, red, 24);
                    b.Cylinder(0f, 15.6f, 0f, 6.6f, 0.6f, marble, 24);
                    b.Onion(0f, 16.2f, 0f, 6.6f, white, gold);
                });
            });
        }

        /// <summary>
        /// The temple like a flower of white marble. Nine petals in each ring.
        /// </summary>
        private static void Lotus(CityBuilder b, int marble)
        {
            int inside = b.Plaster(0xF6F1E6), water = b.Paint(0x6FA9B0), bench = b.Planks(0x8A6A48);
            b.Landmark(LOTUS_X, LOTUS_Z, 180f, 50f, 50f, () =>
            {
                // Each petal is a bent sheet with a point
                void Petal(float angle, float foot, float half, float high, float bulge, float lean, float hollow)
                {
                    const int UP = 7, WIDE = 4;
                    b.At(0f, 0f, 0f, angle, () =>
                    {
                        V3 On(int i, int k)
                        {
                            float v = k / (float)UP, u = i * 2f / WIDE - 1f;
                            float wide = half * (float)Math.Pow(Math.Max(0f, 1f - v * v), 0.6) * (0.86f + 0.34f * v);
                            return new V3(u * wide, 0.2f + high * v, -(foot + bulge * CityMath.Sin(v * 115f) - lean * v * v - hollow * u * u * (1f - v * 0.6f)));
                        }
                        for (int i = 0; i < WIDE; i++)
                            for (int k = 0; k < UP; k++)
                            {
                                b.Panel(On(i, k), On(i + 1, k), On(i + 1, k + 1), On(i, k + 1), marble);
                                b.Panel(On(i, k), On(i, k + 1), On(i + 1, k + 1), On(i + 1, k), marble);
                            }
                    });
                }
                for (int i = 0; i < 9; i++)
                {
                    float a = i * 40f;
                    Petal(a + 20f, 17f, 5f, 8.6f, 4.6f, -1f, 3f);
                    Petal(a, 13.4f, 5.4f, 16f, 3.4f, 4f, 2.2f);
                    Petal(a + 20f, 10.4f, 4.6f, 21f, 2.6f, 7.6f, 1.6f);
                    b.At(0f, 0f, 0f, a, () =>
                    {
                        // Walls between the nine doors
                        b.Box(0f, -0.5f, -12f, 5.2f, 7.5f, 0.5f, inside);
                        b.Box(0f, 7f, -7f, 9f, 0.4f, 10.6f, inside);
                        foreach (float row in new[] { -5.5f, -8f })
                            b.Box(0f, 0f, row, 2.8f, 0.6f, 0.6f, bench);
                        b.Box(0f, -0.6f, -23.6f, 8f, 0.9f, 4f, marble);
                        b.Box(0f, 0f, -23.6f, 7.4f, 0.36f, 3.4f, water, -1, 0f, false);
                    });
                }
                b.Cylinder(0f, -0.5f, 0f, 2.4f, 0.9f, marble, 18);
            });
        }

        /// <summary>
        /// The tower of Qutb with its ruins and the iron pillar
        /// </summary>
        private static void Minar(CityBuilder b, int red, int cream, int iron)
        {
            int pale = b.Stone(0xC98A64), grey = b.Stone(0xA39480);
            b.OnGround(MINAR_X, MINAR_Z, 0f, () =>
            {
                b.Cylinder(0f, -1f, 0f, 6f, 1.6f, red, 24);
                float y = 0.6f, radius = 4.7f;
                float[] floors = { 15f, 10f, 8f, 5f, 5f };
                for (int floor = 0; floor < 5; floor++)
                {
                    float top = radius * (floor < 3 ? 0.78f : 0.84f);
                    b.Round(0f, y, 0f, 24, floor < 3 ? red : cream, true, radius * 0.94f, 0f, top * 0.94f, floors[floor]);
                    // Round ribs, as on the real one
                    for (int i = 0; i < 24 && floor < 3; i++)
                    {
                        float sin = CityMath.Sin(i * 15f), cos = CityMath.Cos(i * 15f), wide = radius * 0.17f;
                        b.Beam(new V3(sin * radius * 0.95f, y, cos * radius * 0.95f), new V3(sin * top * 0.95f, y + floors[floor], cos * top * 0.95f), wide, wide, i % 2 == 0 ? red : pale, false);
                    }
                    for (int band = 1; band < 4 && floor < 3; band++)
                    {
                        float t = band / 4f;
                        b.Cylinder(0f, y + floors[floor] * t, 0f, CityMath.Lerp(radius, top, t) * 1.05f, 0.5f, cream, 24, false);
                    }
                    y += floors[floor];
                    b.Round(0f, y - 1f, 0f, 24, pale, false, top, 0f, top + 1f, 0.9f, top + 1f, 1.2f);
                    b.Round(0f, y + 0.2f, 0f, 24, red, false, top + 1f, 0f, top + 1f, 0.8f, top + 0.8f, 0.8f, top + 0.8f, 0f);
                    radius = top;
                }
                b.Dome(0f, y, 0f, radius * 0.9f, 1.4f, cream, 12);
                b.Box(0f, 0.6f, -4.5f, 1.8f, 2.6f, 0.8f, b.Paint(0x3A2C24), -1, 0f, false);
            });
            b.Reserve(MINAR_X, MINAR_Z, 13f, 13f);
            // The screen of arches, half of it broken
            b.Landmark(MINAR_X + 2f, MINAR_Z + 22f, 0f, 42f, 4f, () =>
            {
                float[] spots = { -19f, -11.5f, -5f, 5f, 11.5f, 19f };
                for (int i = 0; i < spots.Length; i++)
                {
                    float high = i == 2 || i == 3 ? 15f : i == 0 ? 5f : 10f;
                    b.Box(spots[i], -1f, 0f, 2.2f, high + 1f, 2f, red);
                    b.Box(spots[i], 1f, -1.06f, 1f, high - 2f, 0.12f, pale, -1, 0f, false);
                    if (i == 0 || i == 5)
                        continue;
                    float half = (spots[i + 1 > 5 ? 5 : i + 1] - spots[i]) / 2f - 1.1f;
                    if (i == 4)
                        continue;
                    b.Arch((spots[i] + spots[i + 1]) / 2f, i == 2 ? 8f : 5f, 0f, half, half * 1.25f, 0.9f, 1.8f, red, 0f, 12);
                }
                b.Box(0f, 14f, 0f, 12.2f, 1.6f, 2f, red);
                b.Box(8.25f, 9f, 0f, 8.6f, 1.4f, 2f, red);
                b.Box(-8.25f, 9f, 0f, 8.6f, 1.4f, 2f, red);
            });
            // Rows of old columns
            foreach (float side in new[] { -19f, 21f })
                b.Landmark(MINAR_X + side, MINAR_Z - 3f, 90f, 30f, 5f, () =>
                {
                    for (int i = 0; i < 8; i++)
                        foreach (float row in new[] { -1.6f, 1.6f })
                            b.Box(-13.3f + i * 3.8f, -0.5f, row, 0.6f, 4.5f, 0.6f, grey);
                    b.Box(-3.8f, 4f, 0f, 20f, 0.5f, 4.4f, grey);
                });
            b.OnGround(MINAR_X + 2f, MINAR_Z + 14f, 0f, () => { b.Box(0f, -0.5f, 0f, 1.6f, 0.9f, 1.6f, grey); b.Round(0f, 0.4f, 0f, 10, iron, true, 0.22f, 0f, 0.17f, 6f, 0.3f, 6.2f, 0.3f, 6.6f); });
            b.Reserve(MINAR_X + 2f, MINAR_Z + 14f, 3f, 3f);
        }

        private static void Flag(CityBuilder b, float x, float z)
        {
            int pole = b.Paint(0xD6D6D2), white = b.Paint(0xF6F4EC), blue = b.Paint(0x2A3F8A);
            int[] stripes = { b.Paint(0x2F8A4A), white, b.Paint(0xF29A3A) };
            b.OnGround(x, z, 0f, () =>
            {
                b.Cylinder(0f, -0.5f, 0f, 1.6f, 1.2f, b.Stone(0xC9B48E), 12);
                b.Round(0f, 0.5f, 0f, 8, pole, true, 0.3f, 0f, 0.14f, 36f);
                for (int i = 0; i < 6; i++)
                    for (int row = 0; row < 3; row++)
                        b.At(0.9f + i * 1.45f, 27.2f + row * 2.3f - i * 0.12f, CityMath.Sin(i * 62f) * 0.5f, CityMath.Cos(i * 62f) * 20f, () => b.Box(0f, 0f, 0f, 1.6f, 2.3f, 0.07f, stripes[row], -1, 0f, false));
                for (int i = 0; i < 12; i++)
                    b.At(4.5f, 30.4f, CityMath.Sin(2.5f * 62f) * 0.5f, 0f, () => b.Beam(new V3(0f, 0f, 0f), new V3(CityMath.Sin(i * 30f) * 0.95f, CityMath.Cos(i * 30f) * 0.95f, 0f), 0.08f, 0.5f, blue, false));
            });
            b.Reserve(x, z, 4f, 4f);
        }

        /// <summary>
        /// Cows rest anywhere they like
        /// </summary>
        private static void Cow(CityBuilder b, float x, float z)
        {
            int coat = b.Random.Pick(b.Paint(0xE9E2D2), b.Paint(0x8A6244), b.Paint(0xC9B08A)), dark = b.Paint(0x3A302A), horn = b.Paint(0xD9CDB0);
            b.OnGround(x, z, b.Random.Range(0f, 360f), () =>
            {
                b.Box(0f, 0.62f, 0f, 0.66f, 0.75f, 1.7f, coat);
                b.Box(0f, 1.3f, -0.5f, 0.3f, 0.2f, 0.5f, coat, -1, 0f, false);
                foreach (float side in new[] { -0.22f, 0.22f })
                {
                    foreach (float row in new[] { -0.66f, 0.66f })
                    {
                        b.Box(side, -0.2f, row, 0.17f, 0.9f, 0.19f, coat, -1, 0f, false);
                        b.Box(side, -0.2f, row, 0.19f, 0.28f, 0.21f, dark, -1, 0f, false);
                    }
                    b.Beam(new V3(side * 0.7f, 1.62f, -1.2f), new V3(side * 1.5f, 1.95f, -1.15f), 0.07f, 0.07f, horn, false);
                    b.Box(side * 1.25f, 1.48f, -1.15f, 0.24f, 0.1f, 0.08f, coat, -1, 0f, false);
                }
                b.Beam(new V3(0f, 1.15f, -0.75f), new V3(0f, 1.5f, -1.2f), 0.34f, 0.42f, coat, false);
                b.Beam(new V3(0f, 1.5f, -1.15f), new V3(0f, 1.2f, -1.62f), 0.26f, 0.3f, coat, false);
                b.Box(0f, 1.1f, -1.66f, 0.22f, 0.2f, 0.12f, dark, -1, 0f, false);
                b.Beam(new V3(0f, 1.3f, 0.85f), new V3(0f, 0.5f, 1f), 0.06f, 0.06f, coat, false);
            });
            b.MarkProp(x, z, 1.6f, 3f);
        }
    }
}

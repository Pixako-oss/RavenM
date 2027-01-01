using System;
using static RavenM.Cities.Layouts.Shared;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Riyadh in the desert: the tower with the opening in its top and the one with the golden ball on both ends of a wide road, the old
    /// fort of clay with the big mosque, the mud palaces of Diriyah among date palms, and a stadium of white tents.
    /// </summary>
    public static class Riyadh
    {
        private const float KINGDOM_X = 62f, KINGDOM_Z = 178f, BALL_X = 60f, BALL_Z = -22f, FORT_X = 66f, FORT_Z = -206f, MOSQUE_X = 158f, MOSQUE_Z = -206f, FIELD_X = 236f, FIELD_Z = 112f, STATE_X = -86f, STATE_Z = 70f, WATER_X = -92f, WATER_Z = -226f, DIRIYAH_X = -258f, DIRIYAH_Z = -90f, BANK_X = -196f, BANK_Z = 214f;

        // The dry valley in the west with its palms
        private static float Wadi(float x, float z) => Math.Abs(x + 334f - 10f * CityMath.Sin(z * 1.1f));

        public static CityMap Build()
        {
            var b = new CityBuilder("riyadh", "Riyadh", 1446);
            b.Grows(CityTree.DatePalm, CityTree.DatePalm, CityTree.Acacia, CityTree.DatePalm);
            b.Grows(CityTree.Bush, CityTree.Bush, CityTree.Bush);
            b.Meadow = new CityMeadow { Height = 0.26f, Plants = new[] { CityTree.Bush }, Planted = 0.1f, Flowers = new[] { 0xE85A78, 0xF2EFE2 }, Blooming = 0.1f };
            int paving = b.Paving(0xD3C3A0), asphalt = b.Asphalt, grass = b.Grass(0x7F9F4C, 0x6A883C), sand = b.Sand(0xD9B98A, 0xC9A676), pale = b.Sand(0xDCC498, 0xCDB284), tiles = b.Paving(0xE6DAC0), clay = b.Dirt(0xC9A06E, 0xB88E5E), cobbles = b.Cobbles(0xC4AE88), white = b.Paint(0xF4F1E8);
            b.Landscape((x, z) => 5f + CityMath.Fractal(x / 90f, z / 90f, 5, 2) * 0.7f - CityMath.Smooth(34f, 12f, Wadi(x, z)) * 3.4f + CityMath.Smooth(54f, 30f, Math.Max(Math.Abs(x - DIRIYAH_X) * 0.9f, Math.Abs(z - DIRIYAH_Z) * 0.7f)) * 4f, paving);
            bool InDiriyah(float x, float z) => In(x, z, DIRIYAH_X, DIRIYAH_Z, 54f, 72f);
            bool InMuseum(float x, float z) => In(x, z, WATER_X, WATER_Z, 56f, 42f);
            b.Cover(pale, (x, z, h) => CityMath.Fractal(x / 70f, z / 70f, 9, 2) > 0.3f);
            b.Cover(sand, (x, z, h) => x < -300f || Math.Abs(x) > 360f || Math.Abs(z) > 352f);
            b.Cover(clay, (x, z, h) => InDiriyah(x, z) || Wadi(x, z) < 20f);
            b.Cover(grass, (x, z, h) => InMuseum(x, z) || In(x, z, KINGDOM_X, KINGDOM_Z, 42f, 40f) || In(x, z, BALL_X, BALL_Z, 42f, 42f) || In(x, z, FIELD_X, FIELD_Z, 70f, 62f) || In(x, z, STATE_X, STATE_Z, 44f, 44f));
            b.Cover(tiles, (x, z, h) => InMuseum(x, z) && (Math.Abs(x - WATER_X) < 5f || Math.Abs(z - WATER_Z) < 5f || Away(x, z, WATER_X, WATER_Z) < 17f) || In(x, z, KINGDOM_X, KINGDOM_Z - 26f, 42f, 10f) || In(x, z, BALL_X, BALL_Z, 24f, 24f) || In(x, z, 112f, -206f, 92f, 46f) || Away(x, z, STATE_X, STATE_Z) < 32f);
            b.NoHouses = (x, z) => InDiriyah(x, z) || InMuseum(x, z) || Wadi(x, z) < 30f || In(x, z, KINGDOM_X, KINGDOM_Z, 46f, 44f) || In(x, z, BALL_X, BALL_Z, 46f, 46f) || In(x, z, 112f, -206f, 94f, 48f) || In(x, z, FIELD_X, FIELD_Z, 72f, 64f) || In(x, z, STATE_X, STATE_Z, 46f, 46f) || In(x, z, BANK_X, BANK_Z, 52f, 50f);

            string[] signs = { "KABSA", "DATES", "COFFEE", "OUD", "SHAWARMA", "HOTEL", "GOLD", "PHARMACY", "PERFUME", "TAMIS", "TEA", "ABAYA" };
            int[] shops = { b.Shops(0x3A4450, 0x2F7A4A), b.Shops(0x5A4438, 0xE9B93A), b.Shops(0x4A3A30, 0xF0EBDF), b.Shops(0x35506A, 0xC9302E) };
            int[] flat = { b.Concrete(0xD3C09A), b.Concrete(0xC4B08A), b.Concrete(0xE0D0AC) };
            var old = new CityStyle
            {
                Walls = new[] { b.Plaster(0xD3AE7C), b.Plaster(0xC9A06E), b.Plaster(0xDDBE90), b.Plaster(0xE6CFA4) }, Shops = shops, Signs = signs, Roofs = new[] { b.Plaster(0xC4A070) }, Trim = b.Paint(0xE9DCC0), Accents = new[] { b.Paint(0x6A4A30), b.Paint(0x8A5A34) }, Inside = b.Plaster(0xEAD9B4),
                Window = CityWindow.Shutters, MinFloors = 2, MaxFloors = 3, MinWidth = 11f, MaxWidth = 16f, Sidewalk = 3.4f, Behind = 0.8f, Alleys = 0.1f, Coolers = 0.3f, Tables = 0.2f,
            };
            var town = new CityStyle
            {
                Walls = new[] { b.Stone(0xE3CFA6), b.Plaster(0xEFE2C6), b.Windows(0xE6D6B4), b.Plaster(0xDCC49A), b.Concrete(0xD3C3A0), b.Haussmann(0xE9D8B4) }, Shops = shops, Signs = signs, Roofs = flat, Trim = b.Paint(0xF0E6CE), Accents = new[] { b.Paint(0x8A6A44), b.Paint(0x4A6A74) }, Inside = b.Plaster(0xEFE4CC),
                Window = CityWindow.Sills, MinFloors = 3, MaxFloors = 5, MinWidth = 14f, MaxWidth = 20f, Sidewalk = 5f, Behind = 0.6f, Alleys = 0.14f, Coolers = 0.6f, Tanks = 0.12f, Tables = 0.2f,
            };
            var tower = new CityStyle
            {
                Walls = new[] { b.Glass(0x6F9CAC, 0xE6DEC8), b.Glass(0x5A8494, 0xDCD0B4), b.Windows(0xEADCC0), b.Glass(0x8FB0B4, 0xF0E8D4) }, Shops = shops, Signs = signs, Roofs = flat, Trim = white, Accents = new[] { b.Paint(0xA8926A) }, Inside = b.Plaster(0xEFE9DA),
                Window = CityWindow.Lines, MinFloors = 5, MaxFloors = 12, MinWidth = 17f, MaxWidth = 23f, Sidewalk = 7f, Behind = 0.4f, Alleys = 0.35f, Others = new[] { town }, Mix = 0.4f,
            };
            b.Horizon(sand, town, 0.03f);

            CityRoad Way(float width, CityStyle style, params float[] spots) => b.Road(width, style, asphalt, paving, spots);
            CityRoad Lane(float width, CityStyle style, params float[] spots) => b.Road(width, style, cobbles, paving, spots);
            // King Fahd Road and Olaya Street
            var fahd = Way(28f, tower, 0f, 384f, 0f, 236f, 0f, 122f, 0f, 28f, 0f, -78f, 0f, -148f, 0f, -270f, 0f, -384f);
            var olaya = Way(16f, tower, 120f, 384f, 120f, 236f, 120f, 122f, 120f, 28f, 120f, -78f, 120f, -148f);
            foreach (float z in new[] { 236f, 122f, 28f, -78f, -148f, -270f })
                Way(z == -78f || z == 122f ? 18f : 14f, z > -100f ? tower : town, -146f, z, 0f, z, 120f, z);
            foreach (float z in new[] { 236f, 28f, -78f, -148f, -270f })
                Way(14f, town, 120f, z, 210f, z, 300f, z, 384f, z);
            Way(18f, town, 120f, 122f, 150f, 122f);
            Way(14f, null, 150f, 122f, 150f, 192f, 322f, 192f, 322f, 32f);
            Way(14f, null, 150f, 122f, 150f, 28f);
            Way(14f, town, 210f, 384f, 210f, 236f, 210f, 192f);
            Way(13f, town, 300f, 384f, 300f, 236f, 300f, 192f);
            Way(14f, town, 210f, 28f, 210f, -78f, 210f, -148f, 212f, -270f, 212f, -384f);
            Way(13f, town, 300f, 28f, 300f, -78f, 300f, -148f, 300f, -270f, 300f, -384f);
            Way(13f, town, 120f, -270f, 120f, -384f);
            Way(15f, town, -146f, 384f, -146f, 236f, -146f, 122f, -146f, 28f, -146f, -78f, -160f, -148f, -160f, -270f, -160f, -384f);
            Way(14f, town, -146f, 122f, -260f, 120f, -300f, 90f, -384f, 86f);
            Way(14f, town, -146f, 28f, -240f, 28f, -290f, 40f, -300f, 90f);
            Way(14f, town, -160f, -148f, -198f, -152f, -218f, -190f, -230f, -236f, -232f, -384f);
            Way(13f, town, -160f, -270f, -230f, -268f);
            Way(14f, tower, -146f, 276f, -250f, 276f, -254f, 200f, -252f, 120f);
            Way(13f, tower, -146f, 160f, -200f, 160f, -253f, 160f);
            // Around the old town
            Lane(8f, old, 20f, -270f, 20f, -322f, 120f, -322f);
            Lane(8f, old, 66f, -270f, 66f, -322f);
            Lane(8f, old, 160f, -270f, 160f, -322f);
            Lane(7f, null, DIRIYAH_X + 58f, DIRIYAH_Z - 50f, DIRIYAH_X + 20f, DIRIYAH_Z - 40f, DIRIYAH_X - 4f, DIRIYAH_Z - 8f, DIRIYAH_X - 6f, DIRIYAH_Z + 40f, DIRIYAH_X + 24f, 28f);

            int diriyah = b.Point("Diriyah", DIRIYAH_X - 2f, DIRIYAH_Z - 2f, -1, 8f);
            int deira = b.Point("Deira Square", 112f, -226f, -1, 9f);
            int batha = b.Point("Al Batha", 212f, -262f, 0, 12f, 18f, 90f);
            int museum = b.Point("National Museum", WATER_X + 30f, WATER_Z + 18f, -1, 9f);
            int malaz = b.Point("Al Malaz", 300f, -78f, -1, 9f);
            int murabba = b.Point("Al Murabba", -40f, -148f, -1, 9f);
            int faisaliah = b.Point("Al Faisaliah", BALL_X - 26f, BALL_Z - 30f, -1, 8f);
            int olayaPoint = b.Point("Olaya Street", 120f, 46f, -1, 9f);
            int ministry = b.Point("Ministry", STATE_X + 30f, STATE_Z - 30f, -1, 7f);
            int irqah = b.Point("Irqah", -240f, 46f, -1, 9f);
            int stadium = b.Point("King Fahd Stadium", 168f, 166f, -1, 8f);
            int kingdom = b.Point("Kingdom Centre", KINGDOM_X - 20f, KINGDOM_Z - 30f, -1, 8f);
            int sahafa = b.Point("As Sahafah", 60f, 272f, -1, 9f);
            int finance = b.Point("Financial District", BANK_X + 2f, BANK_Z - 8f, 1, 11f, 18f, 90f);
            b.Link(batha, deira, batha, malaz, deira, museum, deira, murabba, museum, murabba, museum, diriyah, malaz, faisaliah, malaz, stadium, murabba, faisaliah, murabba, ministry, diriyah, irqah, diriyah, murabba, faisaliah, olayaPoint, faisaliah, ministry, olayaPoint, stadium, olayaPoint, kingdom, ministry, irqah, ministry, kingdom, irqah, finance, stadium, kingdom, stadium, sahafa, kingdom, sahafa, kingdom, finance, sahafa, finance);

            Kingdom(b, white);
            Ball(b, white);
            Fort(b);
            Mosque(b);
            Ministry(b);
            Water(b, white);
            Tents(b, white);
            Diriyah(b);
            Finance(b, white);
            b.DomeHall(WATER_X - 34f, WATER_Z - 20f, 90f, 34f, 26f, 9f, 0f, b.Plaster(0xDDBE90), b.Stone(0xE6D3AC), flat[0]);
            b.Market(250f, -210f, 0f, 2, 5, 0xC9302E, 0xE9B93A, 0x2F7A4A, 0x3E7FC4);
            b.Market(-62f, -302f, 90f, 2, 4, 0xC9302E, 0xE9B93A, 0x2F7A4A, 0x3E7FC4);

            Army(b, batha, finance, new[] { murabba, kingdom }, new[] { malaz, ministry, museum }, new[] { olayaPoint, irqah, sahafa }, new[] { deira, faisaliah, stadium, diriyah });
            b.VehicleAt(CityVehicleType.TransportHelicopter, 186f, -236f, 0f);
            b.VehicleAt(CityVehicleType.TransportHelicopter, BANK_X + 2f, BANK_Z + 34f, 180f);
            b.Turret(CityTurretType.AntiAir, KINGDOM_X + 32f, KINGDOM_Z - 30f, 180f);
            b.Turret(CityTurretType.AntiTank, BALL_X - 36f, BALL_Z + 30f, 0f);
            b.Turret(CityTurretType.MachineGun, 100f, -176f, 0f);
            b.Turret(CityTurretType.AntiTank, 84f, -240f, 180f);
            b.Turret(CityTurretType.MachineGun, DIRIYAH_X + 34f, DIRIYAH_Z - 30f, 90f);
            b.Turret(CityTurretType.AntiAir, WATER_X + 40f, WATER_Z - 20f, 180f);
            b.Turret(CityTurretType.AntiTank, STATE_X - 34f, STATE_Z + 30f, 300f);
            b.Turret(CityTurretType.MachineGun, 176f, 62f, 180f);

            b.Avenue(fahd, CityTree.DatePalm, 15f, 3f, 1.15f);
            b.Avenue(olaya, CityTree.DatePalm, 18f, 3f, 1f);
            b.Life(grass, CityTree.DatePalm, 0.2f, new[] { 0xF4F2EC, 0xF4F2EC, 0xF0EDE4, 0xB9BEC2, 0x26282B, 0xC4B08A }, b.Planter, b.FoodCart, b.Kiosk, b.Planter);
            for (int i = 0; i < 5; i++)
                b.Scatter(20, -330f, -240f + i * 120f, 66f, 6f, (x, z) => b.Tree(b.Random.Pick(CityTree.DatePalm, CityTree.DatePalm, CityTree.Acacia), x, z, 1.1f), (x, z) => Wadi(x, z) < 26f);
            b.Scatter(46, WATER_X, WATER_Z, 64f, 7f, (x, z) => b.Tree(CityTree.DatePalm, x, z, 1f), (x, z) => InMuseum(x, z) && Away(x, z, WATER_X, WATER_Z) > 20f && Math.Abs(x - WATER_X) > 8f && Math.Abs(z - WATER_Z) > 8f && Away(x, z, WATER_X + 30f, WATER_Z + 18f) > 12f);
            b.Scatter(9, -344f, -200f, 110f, 8f, (x, z) => Cairo.Camel(b, x, z, b.Random.Range(0f, 360f)), (x, z) => x < -318f && Math.Abs(z + 200f) < 90f);

            b.Map.Radius = 326f;
            b.Map.Sky = new CitySky { Sun = 0xFFE4B8, SunPitch = 46f, SunYaw = 40f, Sky = 0x7FB0D4, Fog = 0xEADCC0, FogDensity = 0.0012f };
            b.Map.Eye = new V3(150f, 62f, -150f);
            b.Map.Target = new V3(66f, 70f, 0f);
            return b.Finish();
        }

        /// <summary>
        /// The tower whose top is cut out like an arch that stands on its head, with a bridge across it
        /// </summary>
        private static void Kingdom(CityBuilder b, int white)
        {
            const float HIGH = 146f, CUT = 98f, HALF = 15f;
            int glass = b.Glass(0x5F92A8, 0xC9D9DC), steel = b.Paint(0xD3DADB), hall = b.Glass(0x6F9CAC, 0xE6DEC8), roof = b.Concrete(0xD9CFB8), edge = b.Paint(0xE9EDEC);
            // How deep the lens is at a spot, and how wide the opening is at a height
            float Deep(float x) => 15f * (float)Math.Sqrt(Math.Max(0.05f, 1f - x * x / (HALF * HALF * 1.06f)));
            float Open(float y) => 10.4f * (float)Math.Pow(Math.Max(0f, Math.Min(1f, (y - CUT) / (HIGH - 5f - CUT))), 0.5);
            b.Landmark(KINGDOM_X, KINGDOM_Z, 0f, 74f, 44f, () =>
            {
                foreach (float x in new[] { -1f, 1f })
                {
                    b.Hall(x * 25f, -1f, 2f, 22f, 15f, 30f, hall, roof);
                    b.Box(x * 25f, 13.4f, 2f, 23f, 1f, 31f, white);
                }
                b.Hall(0f, -1f, 2f, 28f, 13f, 26f, hall, roof);
                b.Arch(0f, 6f, -11.6f, 8f, 7f, 1f, 1.6f, steel, 0f, 16, false);
                float[] edges = { 0f, 4f, 7.5f, 10.4f, 12.6f, 14.2f, 15f };
                for (int i = 0; i < 6; i++)
                    foreach (float x in new[] { -1f, 1f })
                    {
                        float from = edges[i], to = edges[i + 1], deep = Deep((from + to) / 2f);
                        float top = i < 3 ? CUT + 2f : HIGH;
                        b.Box(x * (from + to) / 2f, 11f, 2f, to - from, top - 11f, deep, glass, roof, 0f, i < 3);
                        if (i >= 3)
                            continue;
                        // Above it only what the opening leaves
                        const int PARTS = 16;
                        for (int k = 0; k < PARTS; k++)
                        {
                            float y = CUT + 2f + (HIGH - CUT - 2f) * k / PARTS, high = (HIGH - CUT - 2f) / PARTS, open = Math.Max(from, Open(y + high * 0.5f));
                            if (open < to - 0.05f)
                                b.Box(x * (open + to) / 2f, y, 2f, to - open, high + 0.02f, deep, glass, -1, 0f, false);
                        }
                    }
                // The bright edge of the opening, and the bridge
                V3 old = new V3(0f, 0f, 0f);
                for (int i = 0; i <= 24; i++)
                {
                    float x = -10.4f + i * 20.8f / 24f, y = CUT + 1.6f + (HIGH - 5f - CUT) * (x / 10.4f) * (x / 10.4f);
                    V3 at = new V3(x, y, 2f);
                    if (i > 0)
                        b.Beam(old, at, 14.6f, 0.9f, edge, false, true);
                    old = at;
                }
                b.Box(0f, HIGH - 4.6f, 2f, 24f, 4.6f, 7f, hall, roof, 0f, false);
                b.Box(0f, HIGH - 0.3f, 2f, 24.6f, 0.7f, 7.6f, steel, -1, 0f, false);
                foreach (float x in new[] { -1f, 1f })
                    foreach (float face in new[] { -1f, 1f })
                        b.Box(x * 10.6f, 11f, 2f + face * Deep(10.4f) * 0.52f, 0.9f, HIGH - 10.4f, 0.9f, edge, -1, 0f, false);
            });
        }

        /// <summary>
        /// The thin pyramid with a golden ball of glass between its four beams
        /// </summary>
        private static void Ball(CityBuilder b, int white)
        {
            int glass = b.Glass(0x54808E, 0xD3D6CE), silver = b.Paint(0xD6DAD8), gold = b.Paint(0xE0AE3A), line = b.Paint(0xB0842A), roof = b.Concrete(0xD9CFB8), hall = b.Glass(0x6F9CAC, 0xE6DEC8), red = b.Paint(0xC9302E);
            b.Landmark(BALL_X, BALL_Z, 0f, 46f, 46f, () =>
            {
                b.Hall(0f, -1f, 0f, 42f, 9f, 42f, hall, roof);
                b.Box(0f, 7.6f, 0f, 43f, 0.9f, 43f, white, roof);
                float[] half = { 14.6f, 14f, 13f, 11.6f, 9.8f, 7.6f, 5.4f }, at = { 8f, 24f, 42f, 60f, 76f, 90f, 101f };
                for (int i = 0; i + 1 < half.Length; i++)
                {
                    b.Taper(0f, at[i], 0f, half[i] * 2f - 1.2f, half[i] * 2f - 1.2f, at[i + 1] - at[i], half[i + 1] * 2f - 1.2f, half[i + 1] * 2f - 1.2f, glass, roof);
                    if (i > 0 && i % 2 == 0)
                        b.Box(0f, at[i] - 0.8f, 0f, half[i] * 2f + 0.8f, 1.6f, half[i] * 2f + 0.8f, silver, -1, 0f, false);
                    foreach (float x in new[] { -1f, 1f })
                        foreach (float z in new[] { -1f, 1f })
                        {
                            b.Beam(new V3(x * half[i], at[i], z * half[i]), new V3(x * half[i + 1], at[i + 1], z * half[i + 1]), 1.7f, 1.7f, silver, false);
                            // The crosses in the walls
                            if (x == z && i < 5)
                                for (int side = 0; side < 4; side++)
                                    b.At(0f, 0f, 0f, side * 90f, () => b.Beam(new V3(-x * half[i], at[i], -half[i] + 0.3f), new V3(x * half[i + 1], at[i + 1], -half[i + 1] + 0.3f), 0.5f, 0.5f, silver, false));
                        }
                }
                // The ball with its lines, and the tip
                Shared.Ball(b, 0f, 102f, 0f, 6.4f, gold);
                b.Cylinder(0f, 100.6f, 0f, 4.6f, 1.8f, silver, 16, false);
                for (int i = 0; i < 12; i++)
                    for (int k = 1; k < 9; k++)
                    {
                        V3 On(int part) => new V3(CityMath.Sin(i * 30f) * CityMath.Sin(part * 18f) * 6.46f, 108.4f - CityMath.Cos(part * 18f) * 6.46f, CityMath.Cos(i * 30f) * CityMath.Sin(part * 18f) * 6.46f);
                        b.Beam(On(k), On(k + 1), 0.16f, 0.16f, line, false);
                    }
                foreach (float x in new[] { -1f, 1f })
                    foreach (float z in new[] { -1f, 1f })
                    {
                        b.Beam(new V3(x * 5.4f, 101f, z * 5.4f), new V3(x * 5f, 112f, z * 5f), 1.5f, 1.5f, silver, false);
                        b.Beam(new V3(x * 5f, 112f, z * 5f), new V3(x * 0.5f, 132f, z * 0.5f), 1.3f, 1.3f, silver, false);
                    }
                b.Taper(0f, 126f, 0f, 2.4f, 2.4f, 9f, 1f, 1f, silver, -1, 0f, false);
                b.Cylinder(0f, 135f, 0f, 0.3f, 12f, red, 8, false);
            });
        }

        // A round tower of clay that gets thinner, with teeth on top and rows of small holes
        private static void Clay(CityBuilder b, float x, float z, float radius, float height, int clay, int dark)
        {
            b.Round(x, -1f, z, 16, clay, true, radius, 0f, radius * 0.72f, height + 1f);
            for (int i = 0; i < 12; i++)
                b.At(x, height, z, i * 30f, () =>
                {
                    b.Box(0f, 0f, -radius * 0.66f, radius * 0.26f, 0.5f, 0.5f, clay, -1, 0f, false);
                    b.Taper(0f, 0.5f, -radius * 0.66f, radius * 0.24f, 0.5f, 0.9f, 0.05f, 0.3f, clay, -1, 0f, false);
                });
            for (int i = 0; i < 10; i++)
                b.At(x, 0f, z, i * 36f, () => b.Taper(0f, height * 0.74f, -radius * 0.79f, 0.6f, 0.24f, 0.7f, 0.06f, 0.24f, dark, -1, 0f, false));
        }

        /// <summary>
        /// The fort of clay with four round towers, and a yard that can be entered through the old gate of palm wood
        /// </summary>
        private static void Fort(CityBuilder b)
        {
            int clay = b.Plaster(0xC99E6A), dark = b.Paint(0x4A3424), wood = b.Planks(0x6A4A30), pale = b.Paint(0xE6D3AC), floor = b.Dirt(0xC9A676, 0xB89464);
            b.Landmark(FORT_X, FORT_Z, 90f, 54f, 54f, () =>
            {
                b.Box(0f, -0.9f, 0f, 46f, 1.1f, 46f, clay, floor);
                for (int side = 0; side < 4; side++)
                    b.At(0f, 0f, 0f, side * 90f, () =>
                    {
                        if (side == 0)
                            foreach (float x in new[] { -1f, 1f })
                                b.Box(x * 12.8f, -1f, -22f, 20.4f, 11f, 1.8f, clay);
                        else
                            b.Box(0f, -1f, -22f, 46f, 11f, 1.8f, clay);
                        for (int i = 0; i < 15; i++)
                            if (side != 0 || Math.Abs(i - 7) > 1)
                            {
                                b.Taper(-19.6f + i * 2.8f, 10f, -22f, 1.9f, 1f, 1.3f, 0.06f, 0.8f, clay, -1, 0f, false);
                                b.Taper(-19.6f + i * 2.8f, 7.6f, -22.94f, 0.6f, 0.1f, 0.7f, 0.06f, 0.1f, dark, -1, 0f, false);
                            }
                    });
                foreach (float x in new[] { -1f, 1f })
                    foreach (float z in new[] { -1f, 1f })
                        Clay(b, x * 22f, z * 22f, 5f, 15f, clay, dark);
                // The gate: a door with a very small door in it, half open
                foreach (float x in new[] { -1f, 1f })
                {
                    b.Box(x * 3.1f, -1f, -22.6f, 1.6f, 11.8f, 3.4f, clay);
                    b.Box(x * 2.9f, 0.2f, -21f, 0.24f, 5.2f, 2.6f, wood);
                }
                b.Box(0f, 5.6f, -22.6f, 5f, 5.2f, 3.2f, clay);
                b.Box(0f, 5.4f, -24.3f, 6f, 0.4f, 0.3f, wood, -1, 0f, false);
                // The rooms at the back, the mosque with its rows of pillars, and the high watch tower
                b.Hall(0f, 0f, 13f, 40f, 8f, 15f, clay, clay);
                b.Box(-14f, 5.4f, -8f, 14f, 0.7f, 22f, clay);
                foreach (float z in new[] { -16f, -10f, -4f, 1f })
                    b.Cylinder(-8f, 0.2f, z, 0.5f, 5.2f, clay, 10);
                b.Taper(13f, -1f, -11f, 9f, 9f, 20f, 7f, 7f, clay);
                for (int side = 0; side < 4; side++)
                    b.At(13f, 0f, -11f, side * 90f, () =>
                    {
                        for (int i = 0; i < 5; i++)
                            b.Taper(-2.8f + i * 1.4f, 19f, -3.2f, 1.1f, 0.6f, 1.2f, 0.06f, 0.5f, clay, -1, 0f, false);
                        for (int row = 0; row < 3; row++)
                            for (int i = 0; i < 4; i++)
                                b.Taper(-2.1f + i * 1.4f, 9f + row * 3f, -4.02f + row * 0.15f, 0.6f, 0.14f, 0.8f, 0.06f, 0.14f, dark, -1, 0f, false);
                    });
                b.Cylinder(4f, 0.2f, -4f, 1.4f, 1f, pale, 12);
                b.Cylinder(4f, 0.9f, -4f, 1.1f, 0.32f, dark, 12, false);
            });
        }

        // The great mosque of sand colored stone with two square minarets and narrow windows
        private static void Mosque(CityBuilder b)
        {
            int stone = b.Stone(0xDDC396), plain = b.Plaster(0xE0C9A0), dark = b.Paint(0x3A3630), roof = b.Concrete(0xD3BE96), wood = b.Paint(0x6A4A30);
            b.Landmark(MOSQUE_X, MOSQUE_Z, 90f, 66f, 54f, () =>
            {
                b.Hall(0f, -1f, 8f, 60f, 13f, 34f, stone, roof);
                for (int side = 0; side < 4; side++)
                    b.At(0f, 0f, 8f, side * 90f, () =>
                    {
                        float half = side % 2 == 0 ? 30f : 17f, away = side % 2 == 0 ? 17f : 30f;
                        int count = (int)(half * 2f / 3.4f);
                        for (int i = 0; i <= count; i++)
                        {
                            float x = -half + i * half * 2f / count;
                            b.Box(x, 11.9f, -away + 0.5f, 1.6f, 1.5f, 1f, plain, -1, 0f, false);
                            if (i == count)
                                continue;
                            b.Slab(x + half / count, 2f, -away, 0.9f, 4.4f, 0.14f, dark);
                            b.Taper(x + half / count, 8f, -away - 0.06f, 1f, 0.16f, 1.2f, 0.06f, 0.16f, dark, -1, 0f, false);
                        }
                    });
                // The gallery in front
                b.Box(0f, 7f, -14f, 56f, 1.2f, 10f, plain, roof);
                for (int i = 0; i < 12; i++)
                    foreach (float z in new[] { -11f, -18f })
                        b.Box(-26.4f + i * 4.8f, -0.5f, z, 1f, 7.6f, 1f, stone);
                foreach (float x in new[] { -1f, 1f })
                {
                    b.Taper(x * 24f, -1f, -6f, 7.4f, 7.4f, 47f, 6f, 6f, stone);
                    for (int side = 0; side < 4; side++)
                        b.At(x * 24f, 0f, -6f, side * 90f, () =>
                        {
                            for (int i = 0; i < 6; i++)
                                b.Slab(0f, 14f + i * 4.6f, -3.5f + i * 0.08f, 0.9f, 2.6f, 0.2f, dark);
                            b.Slab(0f, 42.4f, -3f, 4.4f, 2.6f, 0.24f, wood);
                            foreach (float at in new[] { -2.4f, 0f, 2.4f })
                                b.Taper(at, 46f, -2.6f, 1.4f, 0.7f, 1.4f, 0.06f, 0.5f, plain, -1, 0f, false);
                        });
                }
            });
        }

        // The ministry: an upside down pyramid with eight sides and a dome in the middle
        private static void Ministry(CityBuilder b)
        {
            int stone = b.Stone(0xE0CDA4), glass = b.Paint(0x4A6470), pale = b.Paint(0xEFE2C6), blue = b.Paint(0x3E7FA0), hall = b.Glass(0x6F9CAC, 0xE6DEC8);
            b.Landmark(STATE_X, STATE_Z, 0f, 56f, 56f, () =>
            {
                b.Box(0f, -1f, 0f, 30f, 1.6f, 30f, stone);
                b.Hall(0f, -0.9f, 0f, 20f, 9f, 20f, hall, stone);
                for (int i = 0; i < 6; i++)
                {
                    float radius = 15f + i * 2.5f, y = 8f + i * 4f;
                    b.Round(0f, y, 0f, 8, glass, i == 0, radius - 1f, 0f, radius - 0.2f, 2.6f);
                    b.Round(0f, y + 2.6f, 0f, 8, stone, i % 2 == 0, radius + 1f, 0f, radius + 1.5f, 1.4f);
                    for (int k = 0; k < 8; k++)
                        b.At(0f, y, 0f, k * 45f, () =>
                        {
                            for (int j = 0; j < 7; j++)
                                b.Box((j - 3) * radius * 0.11f, 0f, -radius * 0.93f, 0.5f, 2.7f, 0.5f, pale, -1, 0f, false);
                        });
                }
                for (int k = 0; k < 8; k++)
                    b.At(0f, 0f, 0f, k * 45f + 22.5f, () => b.Beam(new V3(0f, 0f, -14f), new V3(0f, 9f, -15f), 1.4f, 1.4f, stone));
                b.Cylinder(0f, 32f, 0f, 9f, 2.6f, pale, 24);
                b.Dome(0f, 34.6f, 0f, 8.6f, 6.4f, blue, 24);
            });
        }

        // The water tower of the seventies: a stem that opens like a flower, in stripes
        private static void Water(CityBuilder b, int white)
        {
            int blue = b.Paint(0x2F7FB0), stone = b.Stone(0xE0CDA4);
            b.OnGround(WATER_X, WATER_Z, 0f, () =>
            {
                b.Cylinder(0f, -0.6f, 0f, 9f, 1.2f, stone, 24);
                b.Round(0f, 0.6f, 0f, 24, white, true, 4f, 0f, 3.2f, 6f, 3.2f, 30f, 4.4f, 37f, 8.6f, 46f, 11.4f, 52f, 11.4f, 54f, 9f, 56f);
                float[] radius = { 4f, 3.2f, 3.2f, 4.4f, 8.6f, 11.4f, 11.4f }, at = { 0f, 6f, 30f, 37f, 46f, 52f, 54f };
                for (int i = 0; i < 12; i++)
                    b.At(0f, 0.6f, 0f, i * 30f, () =>
                    {
                        for (int k = 0; k + 1 < at.Length; k++)
                            b.Beam(new V3(0f, at[k], -radius[k] + 0.1f), new V3(0f, at[k + 1], -radius[k + 1] + 0.1f), radius[k] * 0.28f, 0.5f, blue, false);
                    });
                b.Cylinder(0f, 56.6f, 0f, 3f, 2f, blue, 16, false);
            });
            b.ReserveCircle(WATER_X, WATER_Z, 9.4f);
        }

        /// <summary>
        /// The stadium under a ring of white tents on tall masts
        /// </summary>
        private static void Tents(CityBuilder b, int white)
        {
            Bowl(b, FIELD_X, FIELD_Z, 0f, 112f, 92f, 12f, b.Paint(0x2F8A5A), b.Paint(0xEFE6D0), b.Stone(0xE0CDA4), white, b.Grass(0x5FA048, 0x4F8C3C));
            Goals(b, FIELD_X, FIELD_Z, 0f, 62f);
            int steel = b.Paint(0xC9CED0), cloth = b.Paint(0xF6F4EE), shade = b.Paint(0xE3DFD3);
            float ground = b.Height(FIELD_X, FIELD_Z);
            const int COUNT = 24;
            b.At(FIELD_X, ground, FIELD_Z, 0f, () =>
            {
                V3 On(float turn, float more, float y) => new V3(CityMath.Cos(turn) * (56f + more), y, CityMath.Sin(turn) * (46f + more));
                for (int i = 0; i < COUNT; i++)
                {
                    float turn = (i + 0.5f) * 360f / COUNT, step = 360f / COUNT;
                    V3 top = On(turn, -5f, 34f), left = On(turn - step / 2f, 6f, 15f), right = On(turn + step / 2f, 6f, 15f), inLeft = On(turn - step / 2f, -23f, 19f), inRight = On(turn + step / 2f, -23f, 19f), outer = On(turn, 7f, 19f), inner = On(turn, -24f, 23f);
                    V3[] ring = { left, outer, right, inRight, inner, inLeft };
                    for (int k = 0; k < 6; k++)
                    {
                        V3 a = ring[k], c = ring[(k + 1) % 6];
                        // Each side sinks in the middle, as cloth does.
                        V3 midA = new V3((a.X + top.X) / 2f, (a.Y + top.Y) / 2f - 3.4f, (a.Z + top.Z) / 2f), midC = new V3((c.X + top.X) / 2f, (c.Y + top.Y) / 2f - 3.4f, (c.Z + top.Z) / 2f);
                        int color = k % 2 == 0 ? cloth : shade;
                        b.Panel(a, midA, midC, c, color);
                        b.Panel(c, midC, midA, a, color);
                        b.Panel(midA, top, top, midC, color);
                        b.Panel(midC, top, top, midA, color);
                    }
                    b.Beam(On(turn, -5f, 13f), new V3(top.X, 37f, top.Z), 0.7f, 0.7f, steel, false);
                    b.Beam(left, On(turn - step / 2f, 10f, 0f), 0.2f, 0.2f, steel, false);
                    b.Beam(On(turn, 1.4f, 0f), On(turn, 1.4f, 19f), 0.6f, 0.6f, steel, false);
                }
            });
        }

        /// <summary>
        /// The old capital of clay: high broken palaces with rows of holes like triangles, walls and lanes
        /// </summary>
        private static void Diriyah(CityBuilder b)
        {
            int clay = b.Plaster(0xC4935E), light = b.Plaster(0xD3A774), dark = b.Paint(0x4A3020), wood = b.Planks(0x6A4A30);
            void Holes(float width, float y, float away)
            {
                int count = (int)(width / 1.5f);
                for (int i = 0; i < count; i++)
                    b.Taper((i - (count - 1) / 2f) * 1.4f, y, -away, 0.7f, 0.14f, 0.9f, 0.06f, 0.14f, dark, -1, 0f, false);
            }
            void House(float x, float z, float yaw, float width, float depth, float height, bool isOpen)
            {
                b.Landmark(DIRIYAH_X + x, DIRIYAH_Z + z, yaw, width + 1f, depth + 1f, () =>
                {
                    int wall = b.Random.Chance(0.5f) ? clay : light;
                    if (isOpen)
                    {
                        // Only the walls are left, and they are not as high everywhere.
                        b.Box(0f, -1f, depth / 2f - 0.5f, width, height + 1f, 1f, wall);
                        b.Box(-width / 2f + 0.5f, -1f, 0f, 1f, height * 0.8f + 1f, depth, wall);
                        b.Box(width / 2f - 0.5f, -1f, depth * 0.2f, 1f, height * 0.6f + 1f, depth * 0.6f, wall);
                        b.Box(-width * 0.3f, -1f, -depth / 2f + 0.5f, width * 0.4f, height * 0.5f + 1f, 1f, wall);
                        b.Box(width * 0.36f, -1f, -depth / 2f + 0.5f, width * 0.28f, height * 0.35f + 1f, 1f, wall);
                    }
                    else
                    {
                        b.Hall(0f, -1f, 0f, width, height + 1f, depth, wall, light);
                        b.Box(-width * 0.25f, height, depth * 0.2f, width * 0.5f, 3.4f, depth * 0.6f, wall);
                        for (int side = 0; side < 4; side++)
                            b.At(0f, 0f, 0f, side * 90f, () =>
                            {
                                float wide = side % 2 == 0 ? width : depth, away = (side % 2 == 0 ? depth : width) / 2f;
                                Holes(wide - 2f, height * 0.72f, away + 0.02f);
                                if (height > 9f)
                                    Holes(wide - 2f, height * 0.5f, away + 0.02f);
                                foreach (float end in new[] { -1f, 1f })
                                {
                                    b.Box(end * (wide / 2f - 0.5f), height, -away + 0.5f, 1f, 0.7f, 1f, wall, -1, 0f, false);
                                    b.Box(end * (wide / 2f - 0.4f), height + 0.7f, -away + 0.4f, 0.6f, 0.7f, 0.6f, wall, -1, 0f, false);
                                }
                            });
                        b.Slab(0f, 0f, -depth / 2f, 1.9f, 2.8f, 0.14f, wood);
                    }
                });
            }
            House(-34f, 34f, 90f, 30f, 17f, 14f, false);
            House(-36f, -4f, 90f, 22f, 15f, 11f, false);
            House(-32f, -38f, 90f, 20f, 16f, 8f, true);
            House(-28f, -60f, 0f, 26f, 11f, 7f, false);
            House(6f, -58f, 180f, 20f, 11f, 9f, true);
            House(26f, -8f, 270f, 24f, 15f, 12f, false);
            House(26f, 20f, 270f, 18f, 15f, 8f, true);
            House(-2f, 60f, 0f, 28f, 12f, 9f, false);
            // The round towers of the wall
            foreach (var spot in new[] { new V3(-48f, -66f, 0f), new V3(-48f, 62f, 0f), new V3(44f, 46f, 0f), new V3(44f, -24f, 0f) })
            {
                b.OnGround(DIRIYAH_X + spot.X, DIRIYAH_Z + spot.Y, 0f, () => Clay(b, 0f, 0f, 3.8f, 10f, clay, dark));
                b.ReserveCircle(DIRIYAH_X + spot.X, DIRIYAH_Z + spot.Y, 4f);
            }
            b.Scatter(14, DIRIYAH_X, DIRIYAH_Z, 70f, 6f, (x, z) => b.Tree(CityTree.DatePalm, x, z, 1f), (x, z) => In(x, z, DIRIYAH_X, DIRIYAH_Z, 50f, 68f) && Away(x, z, DIRIYAH_X - 2f, DIRIYAH_Z - 2f) > 12f);
        }

        // The new towers for the banks. The tallest one has walls that are folded like a crystal.
        private static void Finance(CityBuilder b, int white)
        {
            int dark = b.Glass(0x4F7888, 0xB9C9CC), bright = b.Glass(0x8FB0B8, 0xE9EDE9), roof = b.Concrete(0xD3C6A8), steel = b.Paint(0xC9D0D0);
            b.Landmark(BANK_X + 2f, BANK_Z - 36f, 180f, 30f, 24f, () =>
            {
                b.Hall(0f, -1f, 0f, 28f, 9f, 22f, bright, roof);
                float[] wide = { 22f, 25f, 21f, 24f, 18f, 12f }, deep = { 18f, 15f, 19f, 15f, 14f, 8f }, at = { 8f, 44f, 78f, 110f, 140f, 164f };
                for (int i = 0; i + 1 < wide.Length; i++)
                {
                    b.Taper(0f, at[i], 0f, wide[i], deep[i], at[i + 1] - at[i], wide[i + 1], deep[i + 1], i % 2 == 0 ? dark : bright, roof, 0f, i == 0);
                    foreach (float x in new[] { -1f, 1f })
                        foreach (float z in new[] { -1f, 1f })
                            b.Beam(new V3(x * wide[i] / 2f, at[i], z * deep[i] / 2f), new V3(x * wide[i + 1] / 2f, at[i + 1], z * deep[i + 1] / 2f), 0.6f, 0.6f, steel, false);
                }
                b.Cylinder(0f, 164f, 0f, 0.4f, 16f, steel, 8, false);
            });
            b.Skyscraper(BANK_X - 36f, BANK_Z + 6f, 22f, 22f, 112f, dark, white, 1);
            b.Skyscraper(BANK_X - 34f, BANK_Z + 38f, 20f, 20f, 88f, b.Windows(0xEADCC0, 0x4A6470), white, 2);
            b.Skyscraper(BANK_X + 36f, BANK_Z + 36f, 20f, 20f, 98f, bright, white, 3);
            b.Skyscraper(BANK_X + 36f, BANK_Z - 12f, 20f, 20f, 76f, dark, white, 1);
        }
    }
}

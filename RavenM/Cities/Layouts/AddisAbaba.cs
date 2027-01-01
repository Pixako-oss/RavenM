using System;
using static RavenM.Cities.Layouts.Shared;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Addis Ababa on its high plain: the steps of Meskel Square, Churchill Avenue from the old station with the lion to the city hall, the
    /// round hall of the African Union, the market of Merkato, and the eucalyptus woods of Entoto in the north.
    /// </summary>
    public static class AddisAbaba
    {
        private const float CHURCHILL_X = -64f, SQUARE_X = 96f, SQUARE_Z = -92f, TRINITY_X = 148f, TRINITY_Z = 104f, UNION_X = -222f, UNION_Z = -214f, GEORGE_X = 26f, GEORGE_Z = 174f, MARKET_X = -236f, MARKET_Z = 72f, RED_X = -120f, RED_Z = -32f, ENTOTO_X = 62f, ENTOTO_Z = 292f, RAIL_Z = -152f, LION_Z = -212f;

        public static CityMap Build()
        {
            var b = new CityBuilder("addis_ababa", "Addis Ababa", 1886);
            b.Grows(CityTree.Eucalyptus, CityTree.Eucalyptus, CityTree.Acacia, CityTree.Round);
            b.Grows(CityTree.Bush, CityTree.Bush, CityTree.Fern);
            b.Meadow = new CityMeadow { Height = 0.4f, Plants = new[] { CityTree.Fern, CityTree.Bush }, Planted = 0.2f, Flowers = new[] { 0xF2C92E, 0xF2C92E, 0xF2EFE2 }, Blooming = 0.3f };
            int paving = b.Paving(0xB3A894), asphalt = b.Asphalt, grass = b.Grass(0x789C48, 0x62843A), earth = b.Dirt(0xA8744E, 0x925F3E), tiles = b.Paving(0xC9BEA8), wood = b.Grass(0x627F42, 0x4F6A34), cobbles = b.Cobbles(0x8F8474), white = b.Paint(0xF4F0E4), stone = b.Stone(0xC9B99A);
            b.Landscape((x, z) => 5f + CityMath.Fractal(x / 90f, z / 90f, 5, 2) * 0.9f + CityMath.Smooth(216f, 350f, z + 14f * CityMath.Sin(x * 1.3f)) * 17f + CityMath.Smooth(-20f, 190f, z) * 3f, paving);
            bool InSquare(float x, float z) => In(x, z, SQUARE_X, SQUARE_Z + 2f, 62f, 50f);
            bool InTrinity(float x, float z) => In(x, z, TRINITY_X, TRINITY_Z, 42f, 40f);
            bool InUnion(float x, float z) => In(x, z, UNION_X, UNION_Z, 74f, 48f);
            bool InRed(float x, float z) => In(x, z, RED_X, RED_Z, 36f, 34f);
            bool InHills(float x, float z) => z > 232f - 10f * CityMath.Sin(x * 1.3f);
            b.Cover(grass, (x, z, h) => InTrinity(x, z) || InUnion(x, z) || InRed(x, z) || Away(x, z, GEORGE_X, GEORGE_Z) < 36f);
            b.Cover(wood, (x, z, h) => InHills(x, z));
            b.Cover(earth, (x, z, h) => InHills(x, z) && CityMath.Fractal(x / 26f, z / 26f, 9, 2) > 0.64f || In(x, z, MARKET_X, MARKET_Z, 62f, 48f) || In(x, z, 262f, -20f, 74f, 60f) && CityMath.Fractal(x / 30f, z / 30f, 3, 2) > 0.58f);
            b.Cover(tiles, (x, z, h) => InSquare(x, z) && z < SQUARE_Z + 4f || InRed(x, z) && (Math.Abs(x - RED_X) < 5f || Math.Abs(z - RED_Z) < 5f || Away(x, z, RED_X, RED_Z) < 15f) || InUnion(x, z) && Math.Abs(x - UNION_X - 10f) < 6f || InTrinity(x, z) && Math.Abs(x - TRINITY_X) < 5f || In(x, z, CHURCHILL_X, LION_Z - 20f, 40f, 24f));
            b.NoHouses = (x, z) => InSquare(x, z) || InTrinity(x, z) || InUnion(x, z) || InRed(x, z) || InHills(x, z) || Away(x, z, GEORGE_X, GEORGE_Z) < 38f || In(x, z, MARKET_X, MARKET_Z, 64f, 50f) || In(x, z, CHURCHILL_X, LION_Z - 14f, 44f, 34f) || In(x, z, CHURCHILL_X - 4f, 192f, 40f, 20f) || In(x, z, -18f, -46f, 24f, 24f) || In(x, z, 40f, 52f, 38f, 20f) || In(x, z, -108f, 74f, 22f, 15f);

            string[] signs = { "BUNNA", "INJERA", "COFFEE", "TIBS", "HOTEL", "BUTCHER", "SPICES", "MUSIC", "JUICE", "TAILOR", "HONEY", "CAFE" };
            int[] shops = { b.Shops(0x3A4450, 0x2F8A4A), b.Shops(0x5A4438, 0xE9B93A), b.Shops(0x2F5A4A, 0xF0EBDF), b.Shops(0x6A3A30, 0xC9302E) };
            int[] sheets = { b.Corrugated(0x8A8F90), b.Corrugated(0xA0603E), b.Corrugated(0x5A7A6A), b.Corrugated(0xB08A6A) };
            int[] flat = { b.Concrete(0xB5AD9C), b.Concrete(0xA59C8A) };
            var old = new CityStyle
            {
                Walls = new[] { b.Plaster(0xE3CFA0), b.Plaster(0x8FB0A0), b.Plaster(0xD9A070), b.Plaster(0xC9C4A8), b.Plaster(0x8FA9C0), b.Plaster(0xC98A6A) }, Shops = shops, Signs = signs, Roof = CityRoof.Hip, Roofs = sheets, Trim = b.Paint(0xE3DBC6), Accents = new[] { b.Paint(0x3F7A5A), b.Paint(0x6A4630) }, Inside = b.Plaster(0xEAE0C8),
                Window = CityWindow.Shutters, MinFloors = 1, MaxFloors = 2, MinWidth = 9f, MaxWidth = 15f, MinDepth = 8f, MaxDepth = 11f, Sidewalk = 3.4f, Behind = 0.9f, Alleys = 0.14f, Tables = 0.3f,
            };
            var town = new CityStyle
            {
                Walls = new[] { b.Plaster(0xE6DCC4), b.Windows(0xDDD2B8), b.Plaster(0xD3B58C), b.Concrete(0xBFB6A2), b.Haussmann(0xE3D0A4), b.Glass(0x6F98A0, 0xDDD9CB) }, Shops = shops, Signs = signs, Roofs = flat, Trim = white, Accents = new[] { b.Paint(0x4A7A6A), b.Paint(0x8A6A4A) }, Inside = b.Plaster(0xEFE6D0),
                Window = CityWindow.Balconies, MinFloors = 3, MaxFloors = 7, MinWidth = 14f, MaxWidth = 20f, Sidewalk = 5f, Behind = 0.6f, Alleys = 0.14f, Banners = 0.3f, Tanks = 0.1f, Tables = 0.35f, Others = new[] { old }, Mix = 0.25f,
            };
            b.Horizon(b.Grass(0x829A54, 0x6A8244), old, 0.05f);
            b.NoDistantHouses = (x, z) => z > 320f;
            Peaks(b, 300f, 420f, 1200f, 210f, b.Dirt(0x6F7F58, 0x5C6C48));

            CityRoad Way(float width, CityStyle style, params float[] spots) => b.Road(width, style, asphalt, paving, spots);
            CityRoad Lane(float width, CityStyle style, params float[] spots) => b.Road(width, style, cobbles, paving, spots);
            var churchill = Way(22f, town, CHURCHILL_X, LION_Z + 14f, CHURCHILL_X, RAIL_Z, CHURCHILL_X, -76f, CHURCHILL_X, 18f, CHURCHILL_X, 104f, CHURCHILL_X, 160f);
            Way(15f, null, Circle(CHURCHILL_X, LION_Z, 15f));
            Way(14f, town, CHURCHILL_X - 15f, LION_Z, -148f, LION_Z);
            Way(14f, town, CHURCHILL_X + 15f, LION_Z, 20f, LION_Z - 4f, 100f, -216f, 200f, -218f, 384f, -220f);
            // Under the rails
            var rail = Way(28f, town, -384f, RAIL_Z, -148f, RAIL_Z, CHURCHILL_X, RAIL_Z, 20f, RAIL_Z, 100f, RAIL_Z, 200f, RAIL_Z, 384f, RAIL_Z);
            Way(24f, town, 384f, -270f, 300f, -222f, 200f, RAIL_Z);
            Way(18f, null, 20f, RAIL_Z, 24f, -70f, 30f, -36f, 100f, -32f, 172f, -36f, 196f, -72f, 200f, RAIL_Z);
            Way(15f, town, CHURCHILL_X, -76f, 24f, -76f);
            Way(15f, town, 172f, -36f, 262f, -20f, 384f, -18f);
            Way(15f, town, 196f, -84f, 290f, -86f, 384f, -86f);
            Way(15f, town, -384f, 18f, -236f, 16f, -150f, 18f, CHURCHILL_X, 18f, 30f, 16f, 100f, 26f, 200f, 40f, 290f, 46f, 384f, 48f);
            Way(14f, town, 30f, -36f, 30f, 16f);
            Way(14f, town, 100f, -32f, 100f, 26f, 94f, 104f);
            Way(14f, town, -384f, 126f, -236f, 128f, -150f, 108f, CHURCHILL_X, 104f, 20f, 106f, 94f, 104f);
            Way(14f, null, 94f, 104f, 92f, 152f, 148f, 158f, 200f, 152f, 202f, 104f, 200f, 40f);
            Way(14f, old, 202f, 104f, 290f, 110f, 384f, 110f);
            Way(14f, old, 290f, 200f, 290f, 110f, 290f, 46f, 262f, -20f, 290f, -86f, 300f, RAIL_Z);
            Way(14f, null, CHURCHILL_X, 160f, -24f, 160f, -18f, 214f, 26f, 222f, 72f, 212f, 92f, 152f);
            Way(14f, old, CHURCHILL_X, 160f, -106f, 162f, -150f, 176f, -236f, 200f, -384f, 204f);
            Way(14f, old, 148f, 158f, 152f, 208f, 290f, 200f, 384f, 204f);
            // To the woods
            Way(13f, null, 72f, 212f, 110f, 236f, 128f, 268f, 100f, 300f, 90f, 340f, 90f, 384f);
            Way(13f, null, -106f, 162f, -112f, 236f, -60f, 268f, 20f, 274f, 62f, 262f, 110f, 240f);
            // The market and the south
            Way(14f, old, -150f, 176f, -150f, 108f, -150f, 18f, -152f, -76f, -148f, RAIL_Z, -148f, LION_Z, -146f, -276f, -146f, -384f);
            Way(14f, old, -308f, 200f, -308f, 128f, -308f, 18f, -310f, -80f, -310f, RAIL_Z, -306f, -276f, -306f, -384f);
            Way(13f, old, -236f, 16f, -232f, -78f, -232f, RAIL_Z);
            Way(13f, old, -310f, -80f, -232f, -78f, -152f, -76f, CHURCHILL_X, -76f);
            Way(14f, town, -384f, -276f, -306f, -276f, -146f, -276f, -20f, -280f, 100f, -284f, 384f, -290f);
            Way(13f, town, 20f, RAIL_Z, 20f, LION_Z - 4f, 20f, -282f, 20f, -384f);
            Way(13f, town, 100f, RAIL_Z, 100f, -216f, 100f, -284f, 100f, -384f);
            Lane(8f, old, -236f, 128f, -236f, 200f);
            Lane(8f, old, -190f, -77f, -190f, 17f);
            Lane(8f, old, 244f, 44f, 244f, 107f);

            int union = b.Point("African Union", UNION_X + 10f, UNION_Z + 34f, 0, 11f, 18f, 90f);
            int lideta = b.Point("Lideta", -232f, -78f, -1, 9f);
            int station = b.Point("La Gare", CHURCHILL_X - 30f, LION_Z - 22f, -1, 8f);
            int kirkos = b.Point("Kirkos", 100f, -250f, -1, 9f);
            int meskel = b.Point("Meskel Square", SQUARE_X, SQUARE_Z + 30f, -1, 11f);
            int red = b.Point("Tiglachin", RED_X + 16f, RED_Z - 22f, -1, 8f);
            int bole = b.Point("Bole", 290f, -96f, -1, 9f);
            int merkato = b.Point("Merkato", MARKET_X, MARKET_Z - 6f, -1, 6f);
            int piazza = b.Point("Piazza", CHURCHILL_X + 2f, 106f, -1, 9f);
            int kazanchis = b.Point("Kazanchis", 100f, 26f, -1, 9f);
            int megenagna = b.Point("Megenagna", 290f, 78f, -1, 9f);
            int trinity = b.Point("Holy Trinity", TRINITY_X - 4f, TRINITY_Z - 32f, -1, 7f);
            int george = b.Point("St George", GEORGE_X - 24f, GEORGE_Z - 24f, -1, 7f);
            int gulele = b.Point("Gulele", -150f, 176f, -1, 9f);
            int entoto = b.Point("Entoto", ENTOTO_X - 30f, ENTOTO_Z + 2f, 1, 11f, 18f, 90f);
            b.Link(union, lideta, union, station, station, kirkos, station, red, lideta, red, lideta, merkato, kirkos, meskel, kirkos, bole, meskel, red, meskel, kazanchis, meskel, bole, red, piazza, red, merkato, merkato, piazza, merkato, gulele, piazza, george, piazza, gulele, piazza, kazanchis, kazanchis, trinity, kazanchis, megenagna, bole, megenagna, megenagna, trinity, trinity, george, george, entoto, gulele, entoto, trinity, entoto);

            Square(b, stone);
            Station(b, stone);
            Union(b, white);
            Trinity(b);
            George(b);
            Star(b, white);
            Hall(b, white);
            Rails(b);
            Entoto(b);
            Market(b, sheets);
            Bank(b, white);
            Africa(b, white);
            b.DomeHall(-108f, 76f, 180f, 38f, 24f, 11f, 0f, b.Plaster(0xE3CFA0), b.Stone(0xD9C9A4), flat[0]);

            Army(b, union, entoto, new[] { meskel, piazza }, new[] { lideta, kazanchis, gulele }, new[] { kirkos, megenagna }, new[] { station, merkato, bole, trinity });
            b.VehicleAt(CityVehicleType.TransportHelicopter, UNION_X + 52f, UNION_Z + 32f, 0f);
            b.VehicleAt(CityVehicleType.TransportHelicopter, 0f, 296f, 180f);
            b.Turret(CityTurretType.AntiAir, SQUARE_X - 40f, SQUARE_Z + 28f, 0f);
            b.Turret(CityTurretType.AntiTank, SQUARE_X + 40f, SQUARE_Z + 30f, 60f);
            b.Turret(CityTurretType.MachineGun, RED_X - 20f, RED_Z + 20f, 300f);
            b.Turret(CityTurretType.MachineGun, TRINITY_X + 20f, TRINITY_Z - 32f, 180f);
            b.Turret(CityTurretType.AntiTank, GEORGE_X + 26f, GEORGE_Z - 22f, 180f);
            b.Turret(CityTurretType.AntiAir, MARKET_X + 50f, MARKET_Z + 40f, 0f);
            b.Turret(CityTurretType.AntiTank, 46f, 248f, 180f);
            b.Turret(CityTurretType.MachineGun, UNION_X - 20f, UNION_Z + 36f, 0f);

            b.Avenue(churchill, CityTree.Round, 16f, 3f, 0.9f);
            for (int i = 0; i < 24; i++)
            {
                float x = b.Random.Pick(CHURCHILL_X + 4f, -147f, 292f, 103f), z = b.Random.Range(-140f, 150f);
                if (b.IsClear(x, z, 2.6f, 5f, 0f))
                    Van(b, x, z, b.Random.Chance(0.5f) ? 0f : 180f);
            }
            b.Life(grass, CityTree.Eucalyptus, 0.24f, new[] { 0x2F6FB0, 0x2F6FB0, 0xF0EDE4, 0xF2C92E, 0xB9BEC2, 0x3F8A5A }, b.Planter, b.FoodCart, b.FoodCart, b.Kiosk);
            for (int i = 0; i < 7; i++)
                b.Scatter(46, -240f + i * 80f, 290f, 62f, 6f, (x, z) => b.Tree(b.Random.Pick(CityTree.Eucalyptus, CityTree.Eucalyptus, CityTree.Eucalyptus, CityTree.Pine), x, z, b.Random.Range(1f, 1.35f)), (x, z) => InHills(x, z) && Away(x, z, ENTOTO_X, ENTOTO_Z) > 26f && Away(x, z, ENTOTO_X - 30f, ENTOTO_Z + 2f) > 15f && Away(x, z, 0f, 296f) > 15f);
            b.Scatter(40, TRINITY_X, TRINITY_Z, 56f, 7f, (x, z) => b.Tree(b.Random.Pick(CityTree.Cypress, CityTree.Round, CityTree.Eucalyptus), x, z, 0.9f), (x, z) => InTrinity(x, z) && Math.Abs(x - TRINITY_X) > 21f);
            b.Scatter(40, UNION_X, UNION_Z, 84f, 8f, (x, z) => b.Tree(b.Random.Pick(CityTree.Acacia, CityTree.Round, CityTree.Palm), x, z, 0.9f), (x, z) => InUnion(x, z) && z > UNION_Z + 20f && Away(x, z, UNION_X + 10f, UNION_Z + 34f) > 14f && Away(x, z, UNION_X + 52f, UNION_Z + 32f) > 14f);

            b.Map.Radius = 326f;
            b.Map.Sky = new CitySky { Sun = 0xFFEACA, SunPitch = 50f, SunYaw = 40f, Sky = 0x6FAAD8, Fog = 0xDCE0DA, FogDensity = 0.001f };
            b.Map.Eye = new V3(-172f, 36f, -116f);
            b.Map.Target = new V3(-218f, 46f, -222f);
            return b.Finish();
        }

        /// <summary>
        /// The large square: a half circle of steps with flags on top, which look at the open middle
        /// </summary>
        private static void Square(CityBuilder b, int stone)
        {
            int[] colors = { b.Paint(0x2F8A4A), b.Paint(0xF2C92E), b.Paint(0xC9302E) };
            int step = b.Concrete(0xC9BBA0), pole = b.Paint(0xC9CED0);
            b.OnGround(SQUARE_X, SQUARE_Z - 4f, 0f, () =>
            {
                const int SIDES = 22, ROWS = 9;
                for (int row = 0; row < ROWS; row++)
                {
                    float radius = 20f + row * 2.5f;
                    for (int i = 0; i < SIDES; i++)
                    {
                        float turn = 90f + (i + 0.5f) * 180f / SIDES;
                        // Gaps for the ways up
                        if (i % 7 == 3)
                            continue;
                        float wide = 2f * radius * CityMath.Sin(90f / SIDES) + 0.3f;
                        b.Box(CityMath.Sin(turn) * radius, -1f, CityMath.Cos(turn) * radius, wide, 1.5f + row * 0.55f, 2.55f, step, -1, turn);
                    }
                }
                foreach (int i in new[] { 3, 10, 17 })
                {
                    float turn = 90f + (i + 0.5f) * 180f / SIDES;
                    b.At(0f, 0f, 0f, turn, () => b.Ramp(0f, -0.1f, 31f, 5.6f, 5f, 24f, stone));
                }
                for (int i = 0; i < 12; i++)
                {
                    float turn = 90f + (i + 0.5f) * 180f / 12f;
                    b.At(CityMath.Sin(turn) * 43.4f, 0f, CityMath.Cos(turn) * 43.4f, turn, () =>
                    {
                        b.Cylinder(0f, -0.4f, 0f, 0.12f, 12f, pole, 6);
                        b.Box(1.3f, 9.8f, 0f, 2.4f, 1.5f, 0.06f, colors[i % 3], -1, 0f, false);
                    });
                }
            });
            for (int i = 0; i < 11; i++)
            {
                float turn = 90f + (i + 0.5f) * 180f / 11f;
                b.Reserve(SQUARE_X + CityMath.Sin(turn) * 31f, SQUARE_Z - 4f + CityMath.Cos(turn) * 31f, 13f, 27f, turn);
            }
        }

        // The old station with the golden lion on its block in front
        private static void Station(CityBuilder b, int stone)
        {
            int wall = b.Windows(0xE6CFA0, 0x4A4640), plain = b.Plaster(0xE0C590), trim = b.Paint(0xF4EAD2), red = b.RoofTiles(0xA8563C), dark = b.Paint(0x3A3632), face = b.Paint(0xF4F0E2), gold = b.Paint(0xC9992E), block = b.Stone(0x4F4A44);
            b.Landmark(CHURCHILL_X + 4f, LION_Z - 38f, 180f, 60f, 16f, () =>
            {
                b.Hall(0f, -1f, 0f, 56f, 9f, 13f, wall, red);
                b.Gable(0f, 8f, 0f, 58f, 15f, 4f, red, plain);
                b.Box(0f, -1f, -1.2f, 14f, 14f, 14.6f, plain);
                b.Taper(0f, 13f, -1f, 15f, 16f, 5f, 6f, 6f, red);
                foreach (float x in new[] { -3.6f, 0f, 3.6f })
                {
                    b.Slab(x, 0f, -8.5f, 2f, 3.6f, 0.12f, dark);
                    b.Arch(x, 3.6f, -8.6f, 1.2f, 1.2f, 0.4f, 0.3f, trim, 0f, 8, false);
                }
                b.Disc(0f, 9.4f, -8.56f, 1.7f, dark, 18);
                b.Disc(0f, 9.4f, -8.64f, 1.45f, face, 18);
                b.Box(0f, 9.3f, -8.74f, 0.18f, 1.2f, 0.08f, dark, -1, 0f, false);
                b.Box(0.4f, 9.2f, -8.74f, 0.9f, 0.18f, 0.08f, dark, -1, 0f, false);
                b.Box(0f, 12.6f, -1f, 15f, 0.7f, 16f, trim, -1, 0f, false);
                foreach (float side in new[] { -18f, 18f })
                {
                    b.Box(side, 4.2f, -7.8f, 19f, 0.4f, 3.4f, red);
                    for (int i = 0; i < 5; i++)
                        b.Cylinder(side - 8.6f + i * 4.3f, -0.4f, -9.2f, 0.2f, 4.7f, trim, 8);
                }
            });
            b.OnGround(CHURCHILL_X, LION_Z, 0f, () =>
            {
                b.Cylinder(0f, -0.5f, 0f, 6.4f, 1f, stone, 24);
                b.Box(0f, 0.5f, 0f, 3.6f, 1f, 5.6f, block);
                b.Taper(0f, 1.5f, 0f, 3f, 5f, 4.4f, 2.4f, 4.4f, block);
                b.Box(0f, 5.9f, 0f, 2.8f, 0.4f, 4.8f, block);
                // The lion carries a flag on his shoulder and wears a crown.
                foreach (float x in new[] { -0.5f, 0.5f })
                    foreach (float z in new[] { -1.3f, 1.4f })
                        b.Box(x, 6.3f, z, 0.42f, 1.5f, 0.5f, gold, -1, 0f, false);
                b.Taper(0f, 7.6f, 0.1f, 1.3f, 3.6f, 1.3f, 1.1f, 3.2f, gold, -1, 0f, false);
                b.Round(0f, 7.7f, -1.5f, 10, gold, false, 0.7f, 0f, 1.15f, 0.7f, 1.1f, 1.6f, 0.6f, 2.3f, 0.1f, 2.5f);
                b.Box(0f, 8.5f, -2.5f, 0.8f, 0.8f, 0.9f, gold, -1, 0f, false);
                b.Cylinder(0f, 10f, -1.5f, 0.5f, 0.5f, gold, 8, false);
                b.Beam(new V3(0f, 8.6f, 1.9f), new V3(0f, 9.6f, 3f), 0.2f, 0.2f, gold, false);
                b.Beam(new V3(0.8f, 6.6f, -1.2f), new V3(0.8f, 12.4f, 0.8f), 0.14f, 0.14f, gold, false);
                b.Box(0.8f, 11.2f, 1.5f, 0.1f, 1.2f, 1.9f, gold, -1, 0f, false);
            });
            b.ReserveCircle(CHURCHILL_X, LION_Z, 6.6f);
        }

        /// <summary>
        /// The seat of the African Union: a tall tower with a round head, and a hall like a large shell in the arms of two curved wings
        /// </summary>
        private static void Union(CityBuilder b, int white)
        {
            int glass = b.Glass(0x6F9CAC, 0xE9E3D3), stone = b.Stone(0xE3D3B0), steel = b.Paint(0xCDD4D4), pane = b.Paint(0x4A6A78), roof = b.Concrete(0xD3C9B4), gold = b.Paint(0xC9A24A);
            b.Landmark(UNION_X - 4f, UNION_Z - 14f, 180f, 130f, 62f, () =>
            {
                b.Box(0f, -1f, 0f, 70f, 1.6f, 58f, roof);
                for (int side = 0; side < 4; side++)
                    b.At(0f, 0f, 0f, side * 90f, () => b.Ramp(0f, -0.1f, -(side % 2 == 0 ? 29f : 35f) - 1f, 20f, 0.7f, 2f, roof));
                // The shell: a dome on glass, cut by bright ribs
                b.Cylinder(0f, 0.6f, -4f, 20f, 8f, pane, 36);
                for (int i = 0; i < 36; i++)
                    b.At(0f, 0.6f, -4f, i * 10f, () => b.Box(0f, 0f, -20.3f, 0.5f, 8f, 0.8f, white, -1, 0f, i % 2 == 0));
                b.Cylinder(0f, 8.4f, -4f, 21.6f, 1.2f, white, 36);
                b.Dome(0f, 9.6f, -4f, 20.4f, 12.6f, steel, 36);
                for (int i = 0; i < 9; i++)
                    for (int k = 0; k < 5; k++)
                    {
                        V3 On(int part) => new V3(CityMath.Sin(i * 40f) * CityMath.Cos(part * 18f) * 20.6f, 9.6f + CityMath.Sin(part * 18f) * 12.8f, -4f + CityMath.Cos(i * 40f) * CityMath.Cos(part * 18f) * 20.6f);
                        b.Beam(On(k), On(k + 1), 0.9f, 0.4f, white, false);
                    }
                b.Cylinder(0f, 22f, -4f, 2.4f, 0.8f, gold, 16, false);
                // The wings bend around it.
                for (int i = 0; i < 9; i++)
                {
                    float turn = -64f + i * 16f;
                    if (i == 4)
                        continue;
                    b.At(0f, 0f, -4f, turn, () =>
                    {
                        b.Box(0f, 0.6f, 29.4f, 8.7f, 13f - Math.Abs(i - 4) * 1.4f, 7f, glass, roof);
                        b.Box(0f, 13.6f - Math.Abs(i - 4) * 1.4f, 29.4f, 9.2f, 0.8f, 7.8f, white, -1, 0f, false);
                    });
                }
                // The tower
                b.Hall(48f, -1f, 10f, 26f, 11f, 26f, glass, roof);
                b.Box(48f, 10f, 10f, 17f, 82f, 15f, glass, roof);
                foreach (float x in new[] { -1f, 1f })
                    b.Box(48f + x * 9f, 10f, 10f, 2.4f, 88f, 12f, stone, -1, 0f, false);
                b.Box(48f, 92f, 10f, 19f, 3f, 15.4f, stone);
                b.Cylinder(48f, 95f, 10f, 6f, 3f, pane, 20, false);
                b.Cylinder(48f, 98f, 10f, 7f, 0.8f, white, 20, false);
                b.Cylinder(48f, 98.8f, 10f, 0.3f, 9f, steel, 8, false);
                b.Box(27f, 4f, 2f, 16f, 1f, 6f, white);
            });
            int[] flags = { 0x2F8A4A, 0xF2C92E, 0xC9302E, 0x2F5FA8, 0xF4F2EA, 0xE98A2E };
            for (int i = 0; i < 14; i++)
            {
                float x = UNION_X - 50f + i * 7.6f;
                if (Math.Abs(x - UNION_X - 10f) < 8f)
                    continue;
                b.OnGround(x, UNION_Z + 21f, 0f, () =>
                {
                    b.Cylinder(0f, -0.3f, 0f, 0.1f, 9f, steel, 6);
                    for (int k = 0; k < 3; k++)
                        b.Box(1f, 7f + k * 0.5f, 0f, 1.9f, 0.5f, 0.06f, b.Paint(flags[(i * 2 + k) % 6]), -1, 0f, false);
                });
            }
        }

        // The cathedral with its green domes and small towers
        private static void Trinity(CityBuilder b)
        {
            int wall = b.Windows(0xD9C6A0, 0x4A4640), stone = b.Stone(0xD3BE94), trim = b.Paint(0xEFE2C4), green = b.Paint(0x5F8F7A), gold = b.Paint(0xE0AE2E), dark = b.Paint(0x3A3632), roof = b.Concrete(0xBFB398);
            b.Landmark(TRINITY_X, TRINITY_Z + 8f, 0f, 36f, 50f, () =>
            {
                b.Hall(0f, -1f, 3f, 24f, 13f, 38f, wall, roof);
                b.Hall(0f, -1f, 10f, 34f, 13f, 14f, wall, roof);
                b.Box(0f, 12f, 3f, 25f, 0.8f, 39f, trim, roof);
                b.Box(0f, 12f, 10f, 35f, 0.8f, 15f, trim, roof);
                void Dome(float x, float z, float y, float radius)
                {
                    b.Cylinder(x, y, z, radius, radius * 0.9f, stone, 18);
                    for (int i = 0; i < 8; i++)
                        b.At(x, y, z, i * 45f, () => b.Slab(0f, radius * 0.16f, -radius * 0.985f, radius * 0.26f, radius * 0.56f, 0.14f, dark));
                    b.Cylinder(x, y + radius * 0.9f, z, radius * 1.1f, 0.4f, trim, 18, false);
                    b.Dome(x, y + radius * 0.9f + 0.4f, z, radius, radius * 1.05f, green, 18);
                    b.Box(x, y + radius * 1.95f + 0.3f, z, 0.24f, 2.4f, 0.24f, gold, -1, 0f, false);
                    b.Box(x, y + radius * 1.95f + 1.5f, z, 1.3f, 0.24f, 0.24f, gold, -1, 0f, false);
                }
                Dome(0f, 10f, 12.8f, 6.4f);
                Dome(-13f, 10f, 12.8f, 2.6f);
                Dome(13f, 10f, 12.8f, 2.6f);
                // The front with a gable, a round window and two bell towers
                foreach (float x in new[] { -1f, 1f })
                {
                    b.Box(x * 10f, -1f, -16.4f, 6.6f, 21f, 6.6f, stone);
                    b.Box(x * 10f, 20f, -16.4f, 7.4f, 0.8f, 7.4f, trim);
                    for (int side = 0; side < 4; side++)
                        b.At(x * 10f, 0f, -16.4f, side * 90f, () =>
                        {
                            foreach (float at in new[] { -1.2f, 1.2f })
                            {
                                b.Slab(at, 14f, -3.3f, 1.2f, 3.6f, 0.12f, dark);
                                b.Arch(at, 17.6f, -3.4f, 0.75f, 0.8f, 0.3f, 0.24f, trim, 0f, 8, false);
                            }
                        });
                    Dome(x * 10f, -16.4f, 20.8f, 2.7f);
                }
                b.Box(0f, -1f, -16.8f, 13.6f, 15f, 3f, stone);
                b.Gable(0f, 14f, -16.8f, 3.4f, 14f, 4f, trim, stone, 90f);
                b.Disc(0f, 10f, -18.36f, 2.1f, dark, 18);
                b.Arch(0f, 10f, -18.4f, 2.2f, 2.2f, 0.4f, 0.3f, trim, 0f, 12, false);
                b.Arch(0f, 10f, -18.4f, 2.2f, 2.2f, 0.4f, 0.3f, trim, 180f, 12, false);
                foreach (float x in new[] { -4f, 0f, 4f })
                {
                    b.Slab(x, 0f, -18.3f, 2f, 4f, 0.12f, dark);
                    b.Arch(x, 4f, -18.4f, 1.2f, 1.2f, 0.4f, 0.3f, trim, 0f, 10, false);
                }
            });
        }

        // The church with eight sides
        private static void George(CityBuilder b)
        {
            int stone = b.Stone(0xB5A68C), trim = b.Stone(0xD9CBAA), dark = b.Paint(0x3A3632), roof = b.Corrugated(0x6F8A7A), red = b.Paint(0xB0392E), gold = b.Paint(0xE0AE2E), pale = b.Paint(0xE6DCC4);
            b.Landmark(GEORGE_X, GEORGE_Z, 180f, 42f, 42f, () =>
            {
                b.Round(0f, -1f, 0f, 8, trim, true, 20f, 0f, 20f, 1.7f);
                foreach (float turn in new[] { 0f, 90f, 180f, 270f })
                    b.At(0f, 0f, 0f, turn, () => b.Ramp(0f, -0.1f, -19.6f, 7f, 0.8f, 2.6f, trim));
                b.Round(0f, 0.7f, 0f, 8, stone, true, 15f, 0f, 15f, 9f);
                for (int i = 0; i < 8; i++)
                {
                    b.At(0f, 0.7f, 0f, i * 45f, () =>
                    {
                        // On each side a porch with arches
                        foreach (float x in new[] { -3.6f, 3.6f })
                        {
                            b.Slab(x, 1f, -13.86f, 1.7f, 4f, 0.14f, dark);
                            b.Arch(x, 5f, -13.96f, 1f, 1.1f, 0.34f, 0.3f, trim, 0f, 8, false);
                        }
                        b.Slab(0f, 0f, -13.86f, 2.4f, 4.6f, 0.14f, red);
                        b.Arch(0f, 4.6f, -13.96f, 1.4f, 1.5f, 0.4f, 0.3f, trim, 0f, 10, false);
                    });
                    b.At(0f, 0.7f, 0f, i * 45f + 22.5f, () => b.Cylinder(0f, 0f, -17.6f, 0.5f, 7f, pale, 10));
                }
                b.Round(0f, 7.6f, 0f, 8, pale, false, 18.6f, 0f, 18.6f, 0.8f);
                b.Round(0f, 8.4f, 0f, 8, roof, true, 18.8f, 0f, 11f, 4.4f);
                b.Round(0f, 12f, 0f, 8, stone, true, 9.4f, 0f, 9.4f, 4f);
                for (int i = 0; i < 8; i++)
                    b.At(0f, 12f, 0f, i * 45f, () =>
                    {
                        foreach (float x in new[] { -2f, 2f })
                            b.Slab(x, 1f, -8.68f, 1.1f, 2.4f, 0.14f, dark);
                    });
                b.Round(0f, 16f, 0f, 8, roof, true, 10.4f, 0f, 3f, 4.4f);
                b.Round(0f, 20f, 0f, 8, pale, false, 2.6f, 0f, 2.6f, 2.6f);
                b.Dome(0f, 22.6f, 0f, 2.9f, 2.8f, gold, 12, false);
                b.Box(0f, 25.2f, 0f, 0.26f, 2.4f, 0.26f, gold, -1, 0f, false);
                b.Box(0f, 26.4f, 0f, 1.4f, 0.26f, 0.26f, gold, -1, 0f, false);
            });
            // The king on his horse on the crossing in front
            Rider(b, GEORGE_X - 2f, GEORGE_Z - 32f, 180f, b.Stone(0xC9BBA0), b.Paint(0x4A4A3E), 4.6f);
        }

        /// <summary>
        /// The tall white needle with the red star, between two walls with soldiers of bronze
        /// </summary>
        private static void Star(CityBuilder b, int white)
        {
            int stone = b.Stone(0xE0D9C6), red = b.Paint(0xC9302E), bronze = b.Paint(0x5A4A34), gold = b.Paint(0xC9A24A);
            b.Landmark(RED_X, RED_Z, 90f, 34f, 22f, () =>
            {
                for (int i = 0; i < 3; i++)
                    b.Box(0f, i == 0 ? -1f : i * 0.5f, 0f, 18f - i * 3f, i == 0 ? 1.5f : 0.5f, 18f - i * 3f, stone);
                b.Box(0f, 1.5f, 0f, 7f, 3f, 7f, stone);
                b.Taper(0f, 4.5f, 0f, 4.4f, 4.4f, 42f, 2.6f, 2.6f, white);
                for (int side = 0; side < 4; side++)
                    b.At(0f, 0f, 0f, side * 90f, () =>
                    {
                        b.Beam(new V3(0f, 6f, -2.24f), new V3(0f, 44f, -1.4f), 0.7f, 0.2f, gold, false);
                        b.Slab(0f, 2.1f, -3.5f, 4.6f, 1.8f, 0.2f, bronze);
                    });
                // The star has five points.
                for (int face = 0; face < 2; face++)
                    for (int i = 0; i < 5; i++)
                    {
                        float a = i * 72f;
                        V3 At(float turn, float radius) => new V3(CityMath.Sin(turn) * radius, 50f + CityMath.Cos(turn) * radius, face == 0 ? -0.5f : 0.5f);
                        V3 middle = new V3(0f, 50f, face == 0 ? -0.9f : 0.9f);
                        if (face == 0)
                            b.Panel(middle, At(a - 36f, 1.7f), At(a, 4.2f), At(a + 36f, 1.7f), red);
                        else
                            b.Panel(middle, At(a + 36f, 1.7f), At(a, 4.2f), At(a - 36f, 1.7f), red);
                    }
                b.Box(0f, 46.5f, 0f, 1f, 1.4f, 0.9f, gold, -1, 0f, false);
                foreach (float x in new[] { -1f, 1f })
                {
                    b.Box(x * 13.6f, -0.6f, 1f, 6f, 5f, 1.4f, stone);
                    b.Box(x * 13.6f, 0.9f, 0.2f, 5f, 2.6f, 0.2f, bronze, -1, 0f, false);
                    for (int i = 0; i < 3; i++)
                    {
                        float at = x * 13.6f - 1.6f + i * 1.6f;
                        b.Taper(at, 1f, -0.1f, 0.7f, 0.4f, 1.7f, 0.5f, 0.4f, bronze, -1, 0f, false);
                        b.Dome(at, 2.7f, -0.1f, 0.22f, 0.46f, bronze, 8, false);
                        b.Beam(new V3(at + 0.2f, 1.8f, -0.4f), new V3(at + 0.5f, 3.4f, -0.5f), 0.1f, 0.1f, bronze, false);
                    }
                }
            });
        }

        // The city hall at the top of the avenue, with its tall clock tower
        private static void Hall(CityBuilder b, int white)
        {
            int wall = b.Windows(0xE6DCC4, 0x4A5A5E), stone = b.Stone(0xD9CBAA), roof = b.Concrete(0xBFB6A2), dark = b.Paint(0x3A3632), face = b.Paint(0xF4F0E2), pane = b.Paint(0x4A6A78);
            b.Landmark(CHURCHILL_X - 4f, 192f, 0f, 74f, 30f, () =>
            {
                b.Hall(0f, -1f, 4f, 70f, 17f, 16f, wall, roof);
                b.Box(0f, 16f, 4f, 71f, 0.9f, 17f, white, roof);
                foreach (float x in new[] { -1f, 1f })
                    b.Box(x * 32f, -1f, -4f, 7f, 15f, 12f, stone);
                // The porch rests on thin pillars.
                b.Box(0f, 5.4f, -8f, 30f, 0.7f, 8f, white);
                for (int i = 0; i < 6; i++)
                    b.Box(-13.5f + i * 5.4f, -0.5f, -11f, 0.6f, 6f, 0.6f, stone);
                b.Box(0f, 15f, 2f, 9f, 27f, 9f, stone);
                for (int side = 0; side < 4; side++)
                    b.At(0f, 0f, 2f, side * 90f, () =>
                    {
                        foreach (float x in new[] { -2.4f, 0f, 2.4f })
                            b.Slab(x, 18f, -4.5f, 1.1f, 13f, 0.14f, pane);
                        b.Disc(0f, 36.4f, -4.6f, 2.7f, dark, 20);
                        b.Disc(0f, 36.4f, -4.68f, 2.4f, face, 20);
                        b.Box(0f, 36.3f, -4.76f, 0.22f, 1.9f, 0.08f, dark, -1, 0f, false);
                        b.Box(0.7f, 36.2f, -4.76f, 1.4f, 0.22f, 0.08f, dark, -1, 0f, false);
                    });
                b.Box(0f, 42f, 2f, 10f, 1f, 10f, white);
                b.Box(0f, 43f, 2f, 5f, 3f, 5f, stone);
                b.Cylinder(0f, 46f, 2f, 0.2f, 8f, dark, 6, false);
            });
        }

        /// <summary>
        /// The light railway on its pillars, with a train in green and white
        /// </summary>
        private static void Rails(CityBuilder b)
        {
            int concrete = b.Concrete(0xBDB5A4), steel = b.Paint(0x8A9094), green = b.Paint(0x2F9A5A), white = b.Paint(0xF4F2EA), glass = b.Paint(0x35424C), pole = b.Paint(0x6A7478);
            float top = b.Height(CHURCHILL_X, RAIL_Z) + 8.6f;
            for (float x = -336f; x <= 340f; x += 28f)
            {
                // Not in the middle of a crossing
                bool isCrossing = false;
                foreach (float cross in new[] { -310f, -232f, -148f, CHURCHILL_X, 20f, 100f, 200f, 300f })
                    isCrossing |= Math.Abs(x - cross) < 11f;
                float at = isCrossing ? x + 14f : x, ground = b.Height(at, RAIL_Z);
                b.Box(at, ground - 1f, RAIL_Z, 1.8f, top - ground - 0.6f, 2f, concrete);
                b.Taper(at, top - 2.6f, RAIL_Z, 1.8f, 2f, 1.3f, 1.8f, 7.6f, concrete, -1, 0f, false);
                b.Reserve(at, RAIL_Z, 2.4f, 2.6f);
                b.Box(at, top + 0.2f, RAIL_Z, 0.2f, 5f, 0.2f, pole, -1, 0f, false);
                b.Box(at, top + 4.8f, RAIL_Z, 0.16f, 0.16f, 5f, pole, -1, 0f, false);
            }
            for (int i = 0; i < 25; i++)
            {
                float x = -336f + i * 28f;
                b.Box(x, top - 1.3f, RAIL_Z, 28.02f, 1.3f, 8f, concrete);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Box(x, top, RAIL_Z + side * 3.9f, 28.02f, 0.9f, 0.24f, concrete);
                    foreach (float track in new[] { 1.2f, 2.5f })
                        b.Box(x, top, RAIL_Z + side * track, 28.02f, 0.14f, 0.12f, steel, -1, 0f, false);
                }
            }
            b.At(150f, top, RAIL_Z + 1.9f, 90f, () =>
            {
                for (int i = -1; i <= 1; i++)
                {
                    b.Box(0f, 0.4f, i * 9.6f, 2.4f, 1.1f, 9.3f, green);
                    b.Box(0f, 1.5f, i * 9.6f, 2.4f, 1.9f, 9.3f, white);
                    b.Box(0f, 1.7f, i * 9.6f, 2.46f, 1f, 8.5f, glass, -1, 0f, false);
                    b.Box(0f, 0.1f, i * 9.6f, 2f, 0.4f, 7f, glass, -1, 0f, false);
                }
                foreach (float end in new[] { -1f, 1f })
                    b.Taper(0f, 0.4f, end * 14.9f, 2.4f, 1.2f, 2.9f, 2f, 0.3f, green, -1, 0f, true, 0f, end * -0.4f);
            });
            // A station over the avenue
            b.Box(44f, top, RAIL_Z, 30f, 0.9f, 2f, concrete);
            for (int i = 0; i < 4; i++)
                b.Box(33f + i * 7.4f, top + 0.9f, RAIL_Z, 0.3f, 3.6f, 0.3f, pole);
            foreach (float side in new[] { -1f, 1f })
                b.Beam(new V3(29f, top + 5f, RAIL_Z + side * 2f), new V3(59f, top + 5f, RAIL_Z + side * 2f), 4.6f, 0.3f, green, false);
        }

        // The old church in the woods, round huts with roofs of grass, and a view over the city
        private static void Entoto(CityBuilder b)
        {
            int pale = b.Plaster(0xEFE0BC), red = b.Paint(0xB0392E), green = b.Paint(0x3F8A5A), yellow = b.Paint(0xE9B93A), roof = b.Corrugated(0x8A9A90), straw = b.Plaster(0xB5985E), clay = b.Plaster(0xB58A5E), dark = b.Paint(0x4A3424), gold = b.Paint(0xE0AE2E), stone = b.Stone(0xB5A68C);
            b.Landmark(ENTOTO_X, ENTOTO_Z + 4f, 180f, 30f, 30f, () =>
            {
                b.Round(0f, -2f, 0f, 8, stone, true, 14f, 0f, 14f, 2.6f);
                b.Ramp(0f, -0.4f, -13.9f, 6f, 1f, 3f, stone);
                b.Round(0f, 0.6f, 0f, 8, pale, true, 9f, 0f, 9f, 6f);
                for (int i = 0; i < 8; i++)
                {
                    b.At(0f, 0.6f, 0f, i * 45f, () =>
                    {
                        b.Slab(0f, 0f, -8.3f, 1.8f, 3.4f, 0.16f, i % 2 == 0 ? red : green);
                        b.Slab(0f, 4.4f, -8.3f, 6.6f, 0.6f, 0.14f, yellow);
                        b.Slab(0f, 5f, -8.3f, 6.6f, 0.5f, 0.14f, green);
                    });
                    b.At(0f, 0.6f, 0f, i * 45f + 22.5f, () => b.Box(0f, 0f, -12.4f, 0.5f, 5f, 0.5f, i % 2 == 0 ? yellow : red));
                }
                b.Round(0f, 5.6f, 0f, 8, roof, true, 13.8f, 0f, 7.4f, 3.6f);
                b.Round(0f, 8.6f, 0f, 8, pale, false, 6f, 0f, 6f, 2.6f);
                b.Round(0f, 11.2f, 0f, 8, roof, true, 7.4f, 0f, 0.6f, 4f);
                b.Box(0f, 15f, 0f, 0.24f, 2.6f, 0.24f, gold, -1, 0f, false);
                b.Box(0f, 16.2f, 0f, 1.5f, 0.24f, 0.24f, gold, -1, 0f, false);
            });
            foreach (var spot in new[] { new V3(-62f, 14f, 130f), new V3(-50f, 30f, 170f), new V3(-72f, 32f, 110f), new V3(32f, 34f, 200f), new V3(46f, 18f, 240f) })
            {
                float x = ENTOTO_X + spot.X, z = ENTOTO_Z + spot.Y;
                if (!b.IsClear(x, z, 9f, 9f, 0f))
                    continue;
                b.OnGround(x, z, spot.Z, () =>
                {
                    b.Round(0f, -1f, 0f, 14, clay, true, 3.4f, 0f, 3.4f, 3.4f);
                    b.Slab(0f, 0f, -3.34f, 1.2f, 2f, 0.16f, dark);
                    b.Round(0f, 2.2f, 0f, 14, straw, true, 4.6f, 0f, 2.6f, 1.9f, 0.2f, 3.6f);
                    b.Cylinder(0f, 5.6f, 0f, 0.24f, 0.7f, dark, 6, false);
                });
                b.Reserve(x, z, 9f, 9f);
            }
        }

        // The market: rows of small shops of colored sheets, and piles of goods
        private static void Market(CityBuilder b, int[] sheets)
        {
            int[] walls = { b.Corrugated(0x3E7FA8), b.Corrugated(0x3F8A5A), b.Corrugated(0xC9A03E), b.Corrugated(0xB0503E) };
            for (int row = 0; row < 4; row++)
                for (int i = 0; i < 6; i++)
                {
                    float x = MARKET_X - 47f + i * 18.6f, z = MARKET_Z - 34f + row * 22.6f;
                    if (Away(x, z, MARKET_X, MARKET_Z - 6f) < 17f || !b.IsClear(x, z, 12f, 9f, 0f))
                        continue;
                    int wall = walls[(row + i * 3) % 4], top = sheets[(row * 2 + i) % sheets.Length];
                    b.OnGround(x, z, row % 2 == 0 ? 0f : 180f, () =>
                    {
                        // Open in front
                        b.Box(0f, -0.6f, 3f, 11f, 3.8f, 0.3f, wall);
                        foreach (float side in new[] { -5.4f, 0f, 5.4f })
                            b.Box(side, -0.6f, 0.4f, 0.3f, 3.8f, 5.4f, wall);
                        b.Taper(0f, 3.2f, 0f, 12f, 8f, 0.9f, 11.4f, 2f, top, -1, 0f, true, 0f, 1.6f);
                        b.Box(0f, -0.3f, -2.2f, 10f, 1.1f, 0.8f, wall);
                        for (int k = 0; k < 5; k++)
                            b.Box(-4.2f + k * 2.1f, 0.8f, -2.2f, 1.5f, 0.4f, 0.7f, b.Paint(new[] { 0xC9302E, 0xE9A22E, 0x3F8A4A, 0xF2D22E, 0x8A4A2E }[(k + i) % 5]), -1, 0f, false);
                    });
                    b.Reserve(x, z, 12f, 8f);
                }
            for (int i = 0; i < 6; i++)
                b.Stall(MARKET_X - 48f + i * 19f, MARKET_Z - 22.6f, 0f, new[] { 0xC9302E, 0xE9B93A, 0x3F8A5A, 0x3E7FC4, 0xE98A3A, 0xC9302E }[i]);
        }

        // The bank: the highest tower of the country, which bends like a drop
        private static void Bank(CityBuilder b, int white)
        {
            int glass = b.Glass(0x5F8FA0, 0xD9DED6), roof = b.Concrete(0xC9C0AC), gold = b.Paint(0xC9A24A), hall = b.Glass(0x8FB0B4, 0xF0E8D4);
            b.Landmark(-18f, -46f, 90f, 40f, 34f, () =>
            {
                b.Hall(0f, -1f, 0f, 38f, 9f, 30f, hall, roof);
                b.Box(0f, 7.6f, 0f, 39f, 0.9f, 31f, white, roof);
                float[] wide = { 22f, 25f, 26f, 25f, 22f, 17f, 9f }, at = { 8f, 32f, 58f, 84f, 108f, 130f, 148f };
                for (int i = 0; i + 1 < wide.Length; i++)
                {
                    b.Taper(0f, at[i], 0f, wide[i], 15f, at[i + 1] - at[i], wide[i + 1], 15f, glass, roof);
                    foreach (float x in new[] { -1f, 1f })
                        foreach (float z in new[] { -7.5f, 7.5f })
                            b.Beam(new V3(x * wide[i] / 2f, at[i], z), new V3(x * wide[i + 1] / 2f, at[i + 1], z), 0.9f, 0.9f, gold, false);
                }
                b.Box(0f, 148f, 0f, 9f, 2f, 15f, white, -1, 0f, false);
                b.Cylinder(0f, 150f, 0f, 0.3f, 12f, white, 8, false);
            });
        }

        // The hall where the union began, with a curved front of glass
        private static void Africa(CityBuilder b, int white)
        {
            int wall = b.Windows(0xE6DCC4, 0x4A6A78), stone = b.Stone(0xD9C9A4), roof = b.Concrete(0xBFB6A2), pane = b.Paint(0x4A6A78), red = b.Paint(0xC9302E), yellow = b.Paint(0xE9B93A), green = b.Paint(0x3F8A5A);
            b.Landmark(40f, 54f, 0f, 70f, 34f, () =>
            {
                b.Hall(0f, -1f, 6f, 66f, 13f, 16f, wall, roof);
                b.Box(0f, 12f, 6f, 67f, 0.8f, 17f, white, roof);
                // The round hall in front with the large window of colored glass
                b.Cylinder(-10f, -1f, -4f, 11f, 12f, stone, 28);
                b.Cylinder(-10f, 11f, -4f, 12f, 1f, white, 28);
                for (int i = 0; i < 13; i++)
                    b.At(-10f, 0f, -4f, -66f + i * 11f, () =>
                    {
                        for (int k = 0; k < 6; k++)
                            b.Slab(0f, 1f + k * 1.5f, -10.94f, 1.7f, 1.3f, 0.14f, new[] { pane, red, pane, yellow, green, pane }[(i + k * 2) % 6]);
                    });
                b.Box(18f, 4.6f, -5f, 20f, 0.6f, 7f, white);
                for (int i = 0; i < 4; i++)
                    b.Box(10f + i * 5.4f, -0.5f, -8f, 0.5f, 5.2f, 0.5f, stone);
            });
        }

        // The small buses in blue and white that go everywhere
        private static void Van(CityBuilder b, float x, float z, float yaw)
        {
            int blue = b.Paint(0x2F62B0), white = b.Paint(0xF2F0E8), glass = b.Paint(0x35424C), dark = b.Paint(0x26282B), light = b.Paint(0xF6F0D0);
            b.AlongGround(x, z, yaw, () =>
            {
                b.Box(0f, 0.35f, 0.1f, 1.8f, 0.85f, 4.5f, blue);
                b.Box(0f, 1.2f, 0.3f, 1.76f, 0.75f, 4f, white);
                b.Box(0f, 1.25f, 0.4f, 1.82f, 0.55f, 3.4f, glass, -1, 0f, false);
                b.Box(0f, 1.25f, -1.72f, 1.5f, 0.6f, 0.08f, glass, -1, 0f, false);
                b.Box(0f, 1.95f, 0.3f, 1.5f, 0.14f, 3f, dark, -1, 0f, false);
                foreach (float side in new[] { -1f, 1f })
                {
                    foreach (float end in new[] { -1.5f, 1.6f })
                        b.Box(side * 0.82f, -0.05f, end, 0.26f, 0.7f, 0.7f, dark, -1, 0f, false);
                    b.Box(side * 0.6f, 0.7f, -2.18f, 0.34f, 0.24f, 0.1f, light, -1, 0f, false);
                }
            });
            b.MarkProp(x, z, 2.2f, 5f, yaw);
        }
    }
}

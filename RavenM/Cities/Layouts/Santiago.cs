using System;
using static RavenM.Cities.Layouts.Shared;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Santiago in front of the white wall of the Andes: the Mapocho through the middle, the tallest tower of the continent beside
    /// it, the hill with the white statue, the old center around La Moneda, and the rocks of Santa Lucia.
    /// </summary>
    public static class Santiago
    {
        // From west to east. The river runs along the z axis in the other maps, here it crosses the map.
        private static readonly float[] MAPOCHO = { -470f, 118f, -300f, 112f, -150f, 96f, 0f, 88f, 110f, 72f, 220f, 44f, 330f, 34f, 470f, 20f };
        private const float HALF = 26f, MONEDA_X = -118f, MONEDA_Z = -86f, ARMAS_X = -26f, ARMAS_Z = 4f, LUCIA_X = 96f, LUCIA_Z = -72f, VIRGIN_X = 92f, VIRGIN_Z = 232f, TOWER_X = 262f, TOWER_Z = -34f, FIELD_X = 236f, FIELD_Z = -236f, TEMPLE_X = -244f, TEMPLE_Z = 232f;

        private static float Middle_(float x)
        {
            for (int i = 2; i < MAPOCHO.Length; i += 2)
                if (x < MAPOCHO[i])
                    return CityMath.Lerp(MAPOCHO[i - 1], MAPOCHO[i + 1], (x - MAPOCHO[i - 2]) / (MAPOCHO[i] - MAPOCHO[i - 2]));
            return MAPOCHO[MAPOCHO.Length - 1];
        }

        public static CityMap Build()
        {
            var b = new CityBuilder("santiago", "Santiago", 1541);
            b.Grows(CityTree.Round, CityTree.Plane, CityTree.Round, CityTree.Poplar);
            b.Grows(CityTree.Pine, CityTree.Cypress, CityTree.StonePine, CityTree.Eucalyptus);
            b.Grows(CityTree.Bush, CityTree.Bush, CityTree.Agave);
            b.Meadow = new CityMeadow { Height = 0.35f, Flowers = new[] { 0xC9302E, 0xF2D24B, 0xF2EFE2 }, Blooming = 0.1f };
            int stone = b.Stone(0xB5AB9A), paving = b.Paving(0xBCB4A6), asphalt = b.Asphalt, grass = b.Grass(0x6FA048, 0x5A863A), dry = b.Grass(0x8A9A52, 0x748444), bed = b.Dirt(0x7A6E58, 0x645A48), rock = b.Dirt(0x93877A, 0x786E62), plaza = b.Paving(0xD3CAB6), white = b.Paint(0xF4F2EA), deck = b.Concrete(0xB9B6AC), steel = b.Paint(0xB9C0C4);
            var river = new CityRiver(MAPOCHO, 3);
            b.Landscape((x, z) =>
            {
                float land = 5f + CityMath.Fractal(x / 90f, z / 90f, 5, 2) * 0.6f;
                land = CityMath.Lerp(-5f, land, CityBuilder.Bank(river, x, z, HALF));
                float crags = 5f * CityMath.Fractal(x / 16f, z / 16f, 9, 2);
                land += Hill(x, z, LUCIA_X, LUCIA_Z, 12f, 42f, 17f + crags * 0.6f);
                return land + Hill(x, z, VIRGIN_X, VIRGIN_Z, 22f, 104f, 50f);
            }, paving);
            bool OnHill(float x, float z) => Away(x, z, VIRGIN_X, VIRGIN_Z) < 104f && z > 146f;
            bool InForest(float x, float z) => river.Distance(x, z) > HALF + 21f && river.Distance(x, z) < HALF + 44f && z < Middle_(x) && x > 60f && x < 210f;
            bool InTemple(float x, float z) => Away(x, z, TEMPLE_X, TEMPLE_Z) < 52f;
            b.Cover(grass, (x, z, h) => InForest(x, z) || InTemple(x, z) || Away(x, z, LUCIA_X, LUCIA_Z) < 45f || In(x, z, TOWER_X, TOWER_Z - 62f, 44f, 18f) || river.Distance(x, z) < HALF + 5f && z > Middle_(x));
            b.Cover(dry, (x, z, h) => OnHill(x, z));
            b.Cover(rock, (x, z, h) => (Away(x, z, LUCIA_X, LUCIA_Z) < 38f && h > 9f || OnHill(x, z) && h > 16f) && CityMath.Fractal(x / 13f, z / 13f, 9, 3) > 0.6f);
            b.Cover(plaza, (x, z, h) => In(x, z, ARMAS_X, ARMAS_Z, 27f, 27f) || In(x, z, MONEDA_X, MONEDA_Z - 48f, 30f, 17f) || In(x, z, MONEDA_X, MONEDA_Z + 42f, 30f, 14f));
            b.Cover(bed, (x, z, h) => h < 1f);
            b.Wild = (x, z) => OnHill(x, z) && Away(x, z, VIRGIN_X, VIRGIN_Z) > 24f;
            b.NoHouses = (x, z) => river.Distance(x, z) < HALF + 11f || InForest(x, z) || InTemple(x, z) || OnHill(x, z) || Away(x, z, LUCIA_X, LUCIA_Z) < 46f || In(x, z, ARMAS_X, ARMAS_Z, 30f, 30f) || In(x, z, ARMAS_X - 44f, ARMAS_Z + 8f, 14f, 26f) || In(x, z, 20f, 14f, 30f, 40f) || In(x, z, MONEDA_X, MONEDA_Z - 4f, 44f, 64f) || In(x, z, TOWER_X, TOWER_Z - 10f, 52f, 72f) && z < 20f || In(x, z, FIELD_X, FIELD_Z, 54f, 44f) || In(x, z, -184f, 42f, 42f, 20f) || In(x, z, -76f, -156f, 14f, 14f) || In(x, z, 172f, -12f, 16f, 20f) || In(x, z, -228f, -150f, 18f, 18f) || In(x, z, 28f, 30f, 26f, 18f);

            string[] signs = { "EMPANADAS", "CAFE", "VINO", "HOTEL", "COMPLETOS", "LIBROS", "COBRE", "FARMACIA", "TEATRO", "PISCO", "MODA", "BAR" };
            int[] shops = { b.Shops(0x3A4450, 0xC9303A), b.Shops(0x5A4438, 0xF0EBDF), b.Shops(0x2F5A4A, 0xE9B93A), b.Shops(0x35506A, 0x3E7FC4) };
            int[] flat = { b.Concrete(0xB5AEA0), b.Concrete(0x9F998E) };
            int[] tiles = { b.RoofTiles(0xA8583C), b.Corrugated(0x8A4A3E), b.Corrugated(0x6A7478) };
            var center = new CityStyle
            {
                Walls = new[] { b.Haussmann(0xE3D9C2), b.Windows(0xDCD3C0), b.Haussmann(0xD3C4A4), b.Windows(0xC9C2B4), b.Glass(0x7F9CA8) }, Shops = shops, Signs = signs, Roofs = flat, Trim = b.Paint(0xEDE5D4), Accents = new[] { b.Paint(0x4A4640) }, Inside = b.Plaster(0xEDE5D4),
                Window = CityWindow.French, MinFloors = 5, MaxFloors = 10, MinWidth = 15f, MaxWidth = 22f, Sidewalk = 5.5f, Behind = 0.6f, Alleys = 0.1f, Banners = 0.3f, Tables = 0.3f,
            };
            var bella = new CityStyle
            {
                Walls = new[] { b.Plaster(0xE8604A), b.Plaster(0x4FA0B8), b.Plaster(0xF0C04A), b.Plaster(0xF0E6D2), b.Plaster(0x8A6AB0), b.Plaster(0x6FB07A), b.Brick(0xB0694E, 0xCDB49A) }, Shops = shops, Signs = signs, Roof = CityRoof.Gable, Roofs = tiles, Trim = white, Accents = new[] { white, b.Paint(0x3F4A50) }, Inside = b.Plaster(0xEFE4CC),
                Window = CityWindow.Shutters, MinFloors = 2, MaxFloors = 3, MinWidth = 10f, MaxWidth = 16f, Sidewalk = 4f, Behind = 0.7f, Alleys = 0.1f, Tables = 0.5f,
            };
            var glass = new CityStyle
            {
                Walls = new[] { b.Glass(0x7FA4B8, 0xE6E6E0), b.Glass(0x5F8A9C), b.Windows(0xE6E0D2), b.Glass(0x9CBCC8, 0xF0F0EA), b.Glass(0x4A6A7C) }, Shops = shops, Signs = signs, Roofs = flat, Trim = white, Accents = new[] { b.Paint(0x6A8A94) }, Inside = b.Plaster(0xEFE9DA),
                Window = CityWindow.Lines, MinFloors = 8, MaxFloors = 18, MinWidth = 17f, MaxWidth = 23f, Sidewalk = 6.5f, Behind = 0.5f, Alleys = 0.3f,
            };
            b.Horizon(b.Grass(0x8A9A5A, 0x748448), center, 0.03f);
            b.NoDistantHouses = (x, z) => x > 560f;
            Peaks(b, 25f, 155f, 1450f, 480f, b.Dirt(0x8A8894, 0x74727E), b.Paint(0xF2F5F8), 0.42f);

            CityRoad Way(float width, CityStyle style, params float[] spots) => b.Road(width, style, asphalt, paving, spots);
            var south = new float[34];
            var north = new float[34];
            for (int i = 0; i <= 16; i++)
            {
                float t = CityMath.Lerp(0.08f, 0.92f, i / 16f);
                V3 low = river.Beside(t, HALF + 13f), high = river.Beside(t, -HALF - 13f);
                if (low.Z > high.Z)
                {
                    V3 other = low;
                    low = high;
                    high = other;
                }
                south[i * 2] = low.X;
                south[i * 2 + 1] = low.Z;
                north[i * 2] = high.X;
                north[i * 2 + 1] = high.Z;
            }
            var quay = Way(14f, null, south);
            Way(14f, bella, north);
            // The large avenue from the station to the mountains
            var alameda = Way(26f, center, -384f, -160f, -228f, -124f, -118f, -120f, 20f, -118f, 110f, -128f, 200f, -112f, 384f, -124f);
            float Bank(float x) => Middle_(x) - HALF - 13f;
            float Other(float x) => Middle_(x) + HALF + 13f;
            foreach (float x in new[] { -300f, -230f })
                Way(13f, center, x, Bank(x), x, x < -260f ? -141f : -125f);
            Way(13f, center, -168f, Bank(-168f), -168f, -122f);
            Way(13f, center, -68f, Bank(-68f), -68f, -119f);
            Way(13f, center, 18f, -36f, 20f, -118f);
            Way(13f, center, 56f, Bank(56f), 52f, -50f, 48f, -119f);
            Way(13f, center, 140f, Bank(140f), 144f, -50f, 146f, -122f);
            Way(14f, glass, 206f, Bank(206f), 204f, -112f);
            Way(14f, glass, 322f, Bank(322f), 324f, -119f);
            Way(13f, center, -300f, 42f, -230f, 40f);
            Way(13f, center, -340f, -38f, -230f, -38f, -168f, -38f, -68f, -36f, 18f, -36f, 52f, -36f);
            Way(13f, center, -300f, -86f, -168f, -86f);
            Way(13f, center, 144f, -20f, 206f, -20f);
            // South of the avenue
            foreach (float x in new[] { -290f, -200f, -118f, -34f, 48f })
                Way(13f, center, x, x < -260f ? -138f : x < -150f ? -124f : -120f, x, -384f);
            Way(13f, center, 146f, -122f, 150f, -384f);
            Way(13f, center, 318f, -119f, 322f, -384f);
            Way(13f, center, -340f, -196f, -290f, -196f, 48f, -192f, 148f, -184f, 320f, -182f);
            Way(13f, bella, -340f, -262f, 150f, -260f);
            Way(13f, bella, -340f, -326f, 150f, -326f, 322f, -300f);
            // North of the river
            foreach (float x in new[] { -300f, -176f, -92f, -18f })
                Way(13f, bella, x, Other(x), x, 384f);
            Way(13f, bella, -384f, 196f, -300f, 196f);
            Way(13f, bella, -176f, 196f, -92f, 196f, -18f, 196f);
            Way(13f, bella, -176f, 262f, -18f, 262f);
            Way(13f, bella, -300f, 318f, -176f, 318f, -18f, 322f);
            Way(14f, glass, 226f, Other(226f), 226f, 150f, 218f, 384f);
            Way(14f, glass, 306f, Other(306f), 306f, 384f);
            Way(13f, glass, 226f, 150f, 384f, 148f);
            Way(13f, glass, 224f, 222f, 384f, 220f);
            Way(13f, glass, 222f, 292f, 384f, 290f);
            // Up to the white statue
            Way(10f, null, 88f, Other(88f), 84f, 128f);
            b.Road(9f, null, asphalt, -1, Spiral(VIRGIN_X, VIRGIN_Z, 104f, 20f, 184f, 560f));

            b.Quay(stone, 5f, river.Beside(0.02f, 0.98f, 80, t => HALF - 0.8f));
            b.Quay(stone, 5f, river.Beside(0.02f, 0.98f, 80, t => 0.8f - HALF));
            void Over(float x, float width, CityBridge kind)
            {
                float z = Middle_(x);
                b.Bridge(x, z + HALF + 7f, x, z - HALF - 7f, width, 1.8f, deck, steel, 1f, true, kind);
            }
            Over(-230f, 13f, CityBridge.Plain);
            Way(13f, bella, -230f, Other(-230f), -230f, Other(-230f) + 14f);
            Over(-92f, 14f, CityBridge.Arches);
            Way(14f, null, -92f, Bank(-92f) + 4f, -68f, 30f);
            Over(56f, 14f, CityBridge.Plain);
            Way(14f, null, 56f, Other(56f), 88f, Other(88f));
            Over(140f, 13f, CityBridge.Hanging);
            Over(226f, 15f, CityBridge.Plain);
            Way(14f, null, 226f, Bank(226f), 206f, Bank(206f));
            b.CoastRamp(-130f, Middle_(-130f) + HALF + 6f, -130f, Middle_(-130f) + HALF - 14f, stone);
            b.CoastRamp(-36f, Middle_(-36f) - HALF - 6f, -36f, Middle_(-36f) - HALF + 14f, stone, CityVehicleType.AttackBoat);
            b.CoastRamp(22f, Middle_(22f) - HALF - 6f, 22f, Middle_(22f) - HALF + 14f, stone);
            b.CoastRamp(286f, Middle_(286f) - HALF - 6f, 286f, Middle_(286f) - HALF + 14f, stone, CityVehicleType.AttackBoat);

            int west = b.Point("Estacion Central", -228f, -124f, 0, 12f, 18f, 90f);
            int temple = b.Point("House of Worship", TEMPLE_X + 12f, TEMPLE_Z - 34f, -1, 9f);
            int mapocho = b.Point("Mapocho Station", -186f, 66f, -1, 9f);
            int moneda = b.Point("La Moneda", MONEDA_X, MONEDA_Z + 42f, -1, 9f);
            int armas = b.Point("Plaza de Armas", ARMAS_X, ARMAS_Z - 6f, -1, 9f);
            int market = b.Point("Fine Arts Museum", 28f, 2f, -1, 9f);
            int vega = b.Point("Bellavista", -18f, 196f, -1, 10f);
            int virgin = b.Point("San Cristobal", VIRGIN_X, VIRGIN_Z - 11f, -1, 7f);
            int lucia = b.Point("Santa Lucia", LUCIA_X - 2f, LUCIA_Z - 2f, -1, 7f, 15f);
            int italia = b.Point("Plaza Italia", 172f, -44f, -1, 8f);
            int paris = b.Point("Paris Quarter", -34f, -212f, -1, 9f);
            int stadium = b.Point("Estadio Nacional", FIELD_X, FIELD_Z, -1, 9f);
            int golf = b.Point("El Golf", 262f, 150f, -1, 10f);
            int costanera = b.Point("Costanera Center", 318f, -60f, 1, 12f, 18f, 90f);
            b.Link(west, mapocho, west, moneda, west, paris, mapocho, temple, temple, vega, mapocho, market, moneda, armas, armas, market, market, vega, vega, virgin, armas, lucia, moneda, paris, paris, lucia, lucia, italia, paris, stadium, italia, stadium, virgin, golf, italia, costanera, stadium, costanera, golf, costanera, virgin, italia);

            Moneda(b, white);
            Armas(b, white, plaza);
            Virgin(b, white);
            Lucia(b, stone);
            GranTorre(b, white);
            Temple(b, white);
            Station(b, white);
            Entel(b, white);
            Phone(b);
            b.DomeHall(28f, 30f, 180f, 44f, 26f, 12f, 8f, b.Haussmann(0xE3D9C2), b.Stone(0xD9CCB0), b.Glass(0x8FB0B8, 0x5A6A64));
            Bowl(b, FIELD_X, FIELD_Z, 0f, 100f, 78f, 14f, b.Paint(0xC9303A), white, b.Concrete(0xC9C2B4), white, b.Grass(0x5FA048, 0x4F8C3C), 9f);
            Goals(b, FIELD_X, FIELD_Z, 0f, 48f);
            b.Market(-48f, 224f, 0f, 2, 4, 0xC9303A, 0xF0EBDF, 0xE9B93A, 0x3E7FC4);

            Army(b, west, costanera, new[] { armas, golf }, new[] { moneda, vega, paris }, new[] { italia }, new[] { mapocho, temple, market, virgin });
            b.VehicleAt(CityVehicleType.TransportHelicopter, -262f, -60f, 90f);
            b.VehicleAt(CityVehicleType.TransportHelicopter, 268f, -98f, 270f);
            b.Turret(CityTurretType.AntiAir, VIRGIN_X - 12f, VIRGIN_Z - 12f, 200f);
            b.Turret(CityTurretType.AntiTank, VIRGIN_X + 12f, VIRGIN_Z - 13f, 170f);
            b.Turret(CityTurretType.MachineGun, LUCIA_X - 6f, LUCIA_Z + 5f, 300f);
            b.Turret(CityTurretType.AntiTank, MONEDA_X + 22f, MONEDA_Z - 46f, 180f);
            b.Turret(CityTurretType.MachineGun, ARMAS_X + 18f, ARMAS_Z - 20f, 180f);
            b.Turret(CityTurretType.AntiAir, 224f, -86f, 270f);
            b.Turret(CityTurretType.AntiTank, -206f, 74f, 20f);
            b.Turret(CityTurretType.MachineGun, TEMPLE_X + 20f, TEMPLE_Z - 36f, 180f);
            b.Metro(-150f, -106f, 90f, "METRO");
            b.Metro(122f, -110f, 90f, "METRO");

            b.Avenue(alameda, CityTree.Plane, 17f, 3f, 1f);
            b.Avenue(quay, CityTree.Plane, 17f, 3f, 1f);
            LongBus(b, -60f, -127f, 90f, 0xC9302E);
            LongBus(b, 90f, -119f, 275f, 0xE9E6DC);
            b.Bus(-165f, 10f, 0f, 0x3F8A5A);
            b.Life(grass, CityTree.Plane, 0.28f, new[] { 0x26282B, 0xE9C23A, 0xF0EDE4, 0xB9BEC2, 0xC9302E, 0x3E6FC4 }, b.Planter, b.Kiosk, b.FoodCart, b.Planter);
            b.Scatter(420, VIRGIN_X, VIRGIN_Z, 104f, 6f, (x, z) => b.Tree(b.Random.Pick(CityTree.Pine, CityTree.Cypress, CityTree.StonePine, CityTree.Bush, CityTree.Bush, CityTree.Agave), x, z, b.Random.Range(0.7f, 1.1f)), (x, z) => OnHill(x, z) && Away(x, z, VIRGIN_X, VIRGIN_Z) > 25f);
            b.Scatter(50, LUCIA_X, LUCIA_Z, 44f, 5.5f, (x, z) => b.Tree(b.Random.Pick(CityTree.Round, CityTree.Palm, CityTree.Cypress), x, z, 0.9f), (x, z) => Away(x, z, LUCIA_X, LUCIA_Z) > 18f);
            b.Scatter(110, 60f, 30f, 170f, 7f, (x, z) => b.Tree(b.Random.Pick(CityTree.Plane, CityTree.Round, CityTree.Palm), x, z, 1f), InForest);
            b.Scatter(46, TEMPLE_X, TEMPLE_Z, 51f, 7f, (x, z) => b.Tree(b.Random.Pick(CityTree.Olive, CityTree.Poplar, CityTree.Round), x, z, 1f), (x, z) => Away(x, z, TEMPLE_X, TEMPLE_Z) > 27f && Away(x, z, TEMPLE_X + 12f, TEMPLE_Z - 34f) > 13f);

            b.Map.Radius = 326f;
            b.Map.Sky = new CitySky { Sun = 0xFFEACA, SunPitch = 38f, SunYaw = 130f, Sky = 0x6AA4D8, Fog = 0xCFDCE6, FogDensity = 0.0008f };
            b.Map.Eye = new V3(112f, 56f, 122f);
            b.Map.Target = new V3(238f, 84f, -34f);
            return b.Finish();
        }

        /// <summary>
        /// The long low palace of the presidents, with the flags in front
        /// </summary>
        private static void Moneda(CityBuilder b, int white)
        {
            int wall = b.Haussmann(0xEDE6D6), stone = b.Stone(0xE6DCC8), flat = b.Concrete(0xC4BBA8);
            b.Landmark(MONEDA_X, MONEDA_Z, 0f, 68f, 46f, () =>
            {
                b.Hall(0f, -1f, -15f, 66f, 11f, 14f, wall, flat);
                b.Hall(0f, -1f, 15f, 66f, 11f, 14f, wall, flat);
                foreach (float side in new[] { -1f, 1f })
                    b.Hall(side * 26f, -1f, 0f, 14f, 11f, 16f, wall, flat);
                foreach (float face in new[] { -1f, 1f })
                {
                    for (int i = 0; i <= 12; i++)
                        b.Box(-32.6f + i * 5.43f, -0.5f, face * 22.3f, 1f, 10.8f, 0.8f, stone);
                    b.Box(0f, 10f, face * 22f, 67f, 1f, 1.6f, stone);
                    for (int i = 0; i <= 33; i++)
                        b.Box(-33f + i * 2f, 11f, face * 22.2f, 0.4f, 1f, 0.4f, stone, -1, 0f, false);
                    b.Box(0f, 11.9f, face * 22.2f, 67f, 0.3f, 0.6f, stone, -1, 0f, false);
                    b.Box(0f, 10f, face * 20f, 20f, 4.6f, 5f, wall, flat);
                    b.Gable(0f, 14.6f, face * 20f, 5.4f, 21f, 3.4f, stone, stone, 90f);
                    for (int i = 0; i < 4; i++)
                        b.Cylinder(-7.5f + i * 5f, 0f, face * 23.2f, 0.7f, 10f, stone, 10);
                }
            });
            foreach (float x in new[] { -24f, 0f, 24f })
                Chile(b, MONEDA_X + x, MONEDA_Z + 34f, 14f);
            Chile(b, MONEDA_X, MONEDA_Z - 52f, 30f);
            b.Fountain(MONEDA_X - 18f, MONEDA_Z + 46f, 3f, stone);
            b.Fountain(MONEDA_X + 18f, MONEDA_Z + 46f, 3f, stone);
        }

        private static void Chile(CityBuilder b, float x, float z, float height)
        {
            Flag(b, x, z, 90f, height, false, 0xF4F2EA, 0xC9202E);
            b.OnGround(x, z, 90f, () =>
            {
                int blue = b.Paint(0x2F4FA0), white = b.Paint(0xF6F6F2);
                float wide = height * 0.34f, high = height * 0.22f;
                b.Box(0.2f + wide * 0.17f, height - 0.45f - high * 0.5f, 0f, wide * 0.33f, high * 0.5f, 0.3f, blue, -1, 0f, false);
                b.Box(0.2f + wide * 0.17f, height - 0.45f - high * 0.34f, 0f, high * 0.16f, high * 0.16f, 0.36f, white, -1, 45f, false);
            });
        }

        // The oldest square: the cathedral, the post office and palms
        private static void Armas(CityBuilder b, int white, int plaza)
        {
            int stone = b.Stone(0xCFC0A2), trim = b.Stone(0xE6DCC8), pale = b.Haussmann(0xE9C9A8), plain = b.Plaster(0xE9C9A8);
            Cathedral(b, ARMAS_X - 46f, ARMAS_Z + 8f, 270f, 27f, 40f, 14f, b.Windows(0xCFC0A2, 0x4A4640), stone, b.Corrugated(0x6A7478), 2, 26f, 10f, b.Paint(0x8A8478), true);
            Arcades(b, ARMAS_X - 2f, ARMAS_Z + 31f, 0f, 50f, 15f, 16f, pale, plain, trim, b.Corrugated(0x6A7478), -1, true);
            b.Fountain(ARMAS_X + 4f, ARMAS_Z + 8f, 4f, trim);
            Rider(b, ARMAS_X + 18f, ARMAS_Z + 18f, 180f, trim, b.Paint(0x4A4E44), 4f);
            for (int i = 0; i < 12; i++)
            {
                float angle = i * 30f + 15f;
                b.Tree(i % 2 == 0 ? CityTree.Palm : CityTree.Round, ARMAS_X + CityMath.Sin(angle) * 21f, ARMAS_Z + CityMath.Cos(angle) * 21f, i % 2 == 0 ? 1.3f : 0.9f);
            }
        }

        /// <summary>
        /// Mary on top of the hill, white and as tall as a house, with open arms
        /// </summary>
        private static void Virgin(CityBuilder b, int white)
        {
            b.RoundPlaza(VIRGIN_X, VIRGIN_Z, 21f, b.Paving(0xC9BFAC));
            int stone = b.Stone(0xC9BFAC), halo = b.Paint(0xE9D9A0);
            b.OnGround(VIRGIN_X + 2f, VIRGIN_Z + 8f, 180f, () =>
            {
                b.Taper(0f, -1f, 0f, 9f, 9f, 8f, 6f, 6f, stone);
                b.Box(0f, 7f, 0f, 6.8f, 0.8f, 6.8f, stone);
                b.Round(0f, 7.8f, 0f, 14, white, true, 2.7f, 0f, 2.3f, 1.2f, 1.9f, 5f, 1.5f, 8.2f, 1.9f, 10.4f, 1.1f, 11.6f, 0.6f, 12f);
                // The cloak and the arms
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Beam(new V3(side * 1.3f, 18.4f, -0.1f), new V3(side * 2.7f, 15.4f, -1f), 0.9f, 1f, white, false);
                    b.Beam(new V3(side * 2.7f, 15.5f, -1f), new V3(side * 3.2f, 15.2f, -2.6f), 0.6f, 0.6f, white, false);
                    b.Beam(new V3(side * 1.5f, 18f, 0.5f), new V3(side * 2.4f, 8f, 0.6f), 1.2f, 1.6f, white, false);
                }
                b.Dome(0f, 19.6f, 0f, 0.95f, 2.2f, white, 12, false);
                b.Box(0f, 20.1f, -0.85f, 0.9f, 1f, 0.3f, stone, -1, 0f, false);
                b.Arch(0f, 20.8f, 0.5f, 1.7f, 1.7f, 0.16f, 0.16f, halo, 0f, 12, false);
            }, 5f);
            b.Reserve(VIRGIN_X + 2f, VIRGIN_Z + 8f, 9f, 9f);
            // The upper station of the funicular
            b.Landmark(VIRGIN_X - 15f, VIRGIN_Z + 2f, 90f, 10f, 9f, () =>
            {
                b.Hall(0f, -1f, 0f, 9f, 5f, 8f, b.Brick(0xB0694E, 0xCDB49A), b.RoofTiles(0xA8583C));
                b.Gable(0f, 4f, 0f, 10f, 9f, 3f, b.RoofTiles(0xA8583C), b.Brick(0xB0694E, 0xCDB49A));
            });
        }

        /// <summary>
        /// The rocks in the middle of the city, with walls, stairs and a small castle
        /// </summary>
        private static void Lucia(CityBuilder b, int stone)
        {
            int wall = b.Stone(0xC9A884), dark = b.Paint(0x35302C), yellow = b.Plaster(0xE3BE6A), white = b.Paint(0xF4F0E4);
            b.RoundPlaza(LUCIA_X, LUCIA_Z, 12f, b.Paving(0xC4B8A2));
            // A round path to the top
            b.Road(5f, null, b.Cobbles(0x9C9282), -1, Spiral(LUCIA_X, LUCIA_Z, 44f, 11f, 180f, 500f));
            b.OnGround(LUCIA_X + 5f, LUCIA_Z + 5f, 225f, () =>
            {
                b.Cylinder(0f, -2f, 0f, 3.6f, 10f, wall, 12);
                for (int i = 0; i < 8; i++)
                    b.Box(CityMath.Sin(i * 45f) * 3.3f, 8f, CityMath.Cos(i * 45f) * 3.3f, 1.1f, 1.3f, 1.1f, wall, -1, i * 45f, false);
                foreach (float turn in new[] { -40f, 0f, 40f })
                    b.At(0f, 0f, 0f, turn, () => b.Box(0f, 3f, -3.5f, 0.9f, 2.2f, 0.4f, dark, -1, 0f, false));
            }, 3f);
            b.Reserve(LUCIA_X + 5f, LUCIA_Z + 5f, 7f, 7f);
            // The terrace of Neptune at the avenue
            b.Landmark(LUCIA_X - 4f, LUCIA_Z - 39f, 0f, 34f, 10f, () =>
            {
                b.Box(0f, -1f, 1f, 32f, 6f, 6f, yellow, b.Paving(0xC4B8A2));
                for (int i = 0; i < 5; i++)
                {
                    b.Arch(-12f + i * 6f, 2.4f, -2.2f, 2f, 1.9f, 0.5f, 0.5f, white, 0f, 10, false);
                    b.Slab(-12f + i * 6f, 0f, -2f, 3.6f, 2.5f, 0.1f, dark);
                }
                for (int i = 0; i <= 16; i++)
                    b.Box(-16f + i * 2f, 5f, -1.6f, 0.4f, 1f, 0.4f, white, -1, 0f, false);
                b.Box(0f, 5.9f, -1.6f, 32.6f, 0.2f, 0.6f, white, -1, 0f, false);
                b.Box(0f, 5f, 1f, 8f, 5f, 3f, yellow);
                b.Gable(0f, 10f, 1f, 3.4f, 9f, 2.4f, white, yellow, 90f);
                b.Arch(0f, 7f, -0.7f, 2f, 2f, 0.5f, 0.4f, white, 0f, 10, false);
            });
        }

        /// <summary>
        /// Gran Torre: three hundred meters of glass that lean in toward the top, with an open crown
        /// </summary>
        private static void GranTorre(CityBuilder b, int white)
        {
            int glass = b.Glass(0x7FB0C4, 0xC9D9DC), mall = b.Glass(0x9CBCC8, 0xF0F0EA), steel = b.Paint(0xD9E3E6), flat = b.Concrete(0xC4C4BE), dark = b.Paint(0x3A4A54);
            b.Landmark(TOWER_X, TOWER_Z, 180f, 92f, 62f, () =>
            {
                // The mall below the towers
                b.Hall(0f, -1f, 0f, 88f, 17f, 54f, mall, flat);
                b.Box(0f, 15.6f, 0f, 90f, 1.2f, 56f, white, flat);
                b.Sign("COSTANERA CENTER", 0f, 11f, -28.4f, 0f, 2.6f, b.Paint(0xC9302E));
                // The tower in parts, each a little narrower
                float y = 16f;
                for (int i = 0; i < 6; i++)
                {
                    float high = 27f, wide = 32f - i * 1.5f;
                    b.Box(-14f, y, 4f, wide, high, wide, glass, flat);
                    foreach (float sx in new[] { -1f, 1f })
                        foreach (float sz in new[] { -1f, 1f })
                            b.Box(-14f + sx * wide / 2f, y, 4f + sz * wide / 2f, 1.9f, high, 1.9f, steel);
                    b.Box(-14f, y + high - 0.7f, 4f, wide + 0.5f, 0.7f, wide + 0.5f, steel, -1, 0f, false);
                    y += high;
                }
                // The crown: a cage of steel that closes toward the top
                for (int side = 0; side < 4; side++)
                    b.At(-14f, y, 4f, side * 90f, () =>
                    {
                        for (int i = 0; i <= 8; i++)
                            b.Beam(new V3(-11.6f + i * 2.9f, 0f, -11.8f), new V3((-11.6f + i * 2.9f) * 0.8f, 20f - Math.Abs(i - 4) * 0.6f, -9.4f), 0.5f, 0.5f, steel, false);
                        foreach (float up in new[] { 5f, 10f, 15f })
                            b.Box(0f, up, -11.8f + up * 0.12f, 23.4f - up * 0.24f, 0.4f, 0.4f, steel, -1, 0f, false);
                    });
                b.Box(-14f, y, 4f, 16f, 9f, 16f, dark);
                // The smaller towers
                b.Box(24f, 16f, 8f, 20f, 72f, 20f, mall, flat);
                b.Box(24f, 88f, 8f, 21f, 1f, 21f, white);
                b.Box(34f, 16f, -14f, 15f, 46f, 14f, b.Glass(0x5F8A9C), flat);
            });
        }

        /// <summary>
        /// The temple on the edge of the mountains: nine petals of pale glass that turn around each other
        /// </summary>
        private static void Temple(CityBuilder b, int white)
        {
            int petal = b.Paint(0xF2EFE4), inner = b.Paint(0xE3E0D0), stone = b.Paving(0xCFC8BA);
            b.RoundPlaza(TEMPLE_X, TEMPLE_Z, 25f, stone);
            b.OnGround(TEMPLE_X, TEMPLE_Z, 0f, () =>
            {
                b.Cylinder(0f, -0.5f, 0f, 16f, 1f, b.Paint(0xC9C2B2), 27);
                const int UP = 9, WIDE = 4;
                for (int i = 0; i < 9; i++)
                {
                    V3 On(float up, float side)
                    {
                        // Each petal leans over the next one.
                        float t = up / UP, round = (float)Math.Sin(Math.Pow(t, 0.75) * Math.PI * 0.94 + 0.16), radius = 3f + 12.4f * round * (1f - t * 0.36f);
                        float turn = i * 40f + t * 62f + side * 33f * (1f - t * 0.55f) / WIDE;
                        float low = Math.Abs(side - WIDE / 2f) / (WIDE / 2f);
                        return new V3(CityMath.Sin(turn) * (radius + side * 0.62f), 0.5f + t * 23f + (1f - t) * (1f - low) * 4.2f, CityMath.Cos(turn) * (radius + side * 0.62f));
                    }
                    for (int k = 0; k < UP; k++)
                        for (int s = 0; s < WIDE; s++)
                        {
                            b.Panel(On(k, s), On(k + 1, s), On(k + 1, s + 1), On(k, s + 1), petal);
                            b.Panel(On(k, s + 1), On(k + 1, s + 1), On(k + 1, s), On(k, s), inner);
                        }
                    // A rib along the edge
                    for (int k = 0; k < UP; k++)
                        b.Beam(On(k, WIDE), On(k + 1, WIDE), 0.4f, 0.4f, white, k < 3);
                }
                b.Cylinder(0f, 23f, 0f, 3.4f, 0.8f, white, 12, false);
            });
            b.Reserve(TEMPLE_X, TEMPLE_Z, 28f, 28f);
        }

        // The old railway station beside the river, now a hall for the arts
        private static void Station(CityBuilder b, int white)
        {
            int wall = b.Haussmann(0xE9DDC2), trim = b.Stone(0xDCCFB2), roof = b.Corrugated(0x8A9AA0), dark = b.Paint(0x35302C);
            b.Landmark(-188f, 38f, 180f, 62f, 30f, () =>
            {
                b.Hall(0f, -1f, 2f, 58f, 14f, 24f, wall, roof);
                b.Gable(0f, 13f, 4f, 20f, 58f, 7f, roof, trim, 90f);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Hall(side * 25f, -1f, -9f, 11f, 17f, 9f, wall, trim);
                    b.Dome(side * 25f, 16f, -9f, 4.6f, 5f, b.Paint(0x6A7A7E), 12);
                    b.Cylinder(side * 25f, 20.6f, -9f, 0.5f, 3f, trim, 8, false);
                }
                b.Box(0f, -1f, -11.4f, 24f, 20f, 2.4f, trim);
                b.Arch(0f, 8f, -12.8f, 7.4f, 7.4f, 1.4f, 0.8f, white, 0f, 16, false);
                b.Disc(0f, 8f, -12.72f, 7.2f, b.Glass(0x54656E), 28);
                for (int i = -2; i <= 2; i++)
                    b.Box(i * 2.6f, 8f, -12.9f, 0.3f, 6.4f - Math.Abs(i) * 0.9f, 0.2f, white, -1, 0f, false);
                foreach (float x in new[] { -6f, 0f, 6f })
                    b.Slab(x, 0f, -12.6f, 3.6f, 5f, 0.1f, dark);
                b.Sign("ESTACION MAPOCHO", 0f, 16.6f, -12.9f, 0f, 1.3f, dark);
            });
        }

        // The tall concrete tower with its dishes
        private static void Entel(CityBuilder b, int white)
        {
            int concrete = b.Concrete(0xC4BFB2), dish = b.Paint(0xE6E6E0), dark = b.Paint(0x3A4650), red = b.Paint(0xC9302E);
            b.Landmark(-76f, -156f, 0f, 16f, 16f, () =>
            {
                b.Hall(0f, -1f, 0f, 15f, 6f, 15f, b.Glass(0x54656E), concrete);
                b.Round(0f, 5f, 0f, 8, concrete, true, 4.2f, 0f, 3.4f, 68f);
                for (int i = 0; i < 4; i++)
                {
                    b.Cylinder(0f, 73f + i * 7f, 0f, 8.4f, 3.4f, i == 3 ? dark : concrete, 16);
                    b.Cylinder(0f, 76.4f + i * 7f, 0f, 3.6f, 3.6f, concrete, 8);
                    for (int k = 0; k < 6; k++)
                        if ((k + i) % 2 == 0 && i < 3)
                            b.At(0f, 75f + i * 7f, 0f, k * 60f + i * 20f, () => b.Cylinder(0f, 1.4f, -8f, 1.8f, 1f, dish, 12, false));
                }
                b.Cylinder(0f, 101f, 0f, 0.8f, 12f, red, 6, false);
                b.Cylinder(0f, 113f, 0f, 0.4f, 12f, white, 6, false);
            });
        }

        // The office tower that looks like a mobile phone from the nineties
        private static void Phone(CityBuilder b)
        {
            int glass = b.Glass(0x4F7A94, 0xC9D3D6), pale = b.Paint(0xE3E3DA), dark = b.Paint(0x2E3A42), flat = b.Concrete(0xC4C4BE);
            b.Landmark(174f, -12f, 180f, 24f, 20f, () =>
            {
                b.Hall(0f, -1f, 0f, 20f, 104f, 15f, glass, flat);
                foreach (float side in new[] { -1f, 1f })
                    b.Box(side * 10.4f, -1f, 0f, 2f, 108f, 16.4f, pale);
                b.Box(0f, 103f, 0f, 22f, 6f, 16.4f, pale);
                b.Box(0f, 78f, -7.8f, 16f, 20f, 0.8f, dark);
                b.Box(7f, 109f, 3f, 3.4f, 26f, 3.4f, pale);
            });
        }
    }
}

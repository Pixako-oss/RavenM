using System;
using static RavenM.Cities.Layouts.Shared;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Casablanca at the ocean: the great mosque that stands in the waves, the old medina behind its walls, the port, white houses from
    /// the time of cinemas and round balconies, and the arcades of Habous.
    /// </summary>
    public static class Casablanca
    {
        private const float MOSQUE_X = -196f, MOSQUE_Z = 196f, SQUARE_X = 12f, SQUARE_Z = -76f, HABOUS_X = 200f, HABOUS_Z = -216f, MEDINA_X = 4f, MEDINA_Z = 92f, LIGHT_X = -318f, LIGHT_Z = 152f;

        private static float Shore(float x, float z)
        {
            float coast = 140f + 7f * CityMath.Sin(x * 1.1f) + 22f * CityMath.Smooth(-262f, -310f, x) - z;
            // The platform of the mosque, and the walls of the port
            coast = Math.Max(coast, Math.Min(62f - Math.Abs(x - MOSQUE_X), 246f - z));
            coast = Math.Max(coast, Math.Min(Math.Min(x - 118f, 300f - x), 176f - z));
            coast = Math.Max(coast, Math.Min(Math.Min(x - 126f, 340f - x), 9f - Math.Abs(z - 246f)));
            return Math.Max(coast, Math.Min(16f - Math.Abs(x - 324f), 250f - z));
        }

        public static CityMap Build()
        {
            var b = new CityBuilder("casablanca", "Casablanca", 1942);
            b.Grows(CityTree.Round, CityTree.Palm, CityTree.Olive, CityTree.DatePalm);
            b.Grows(CityTree.Cypress, CityTree.DatePalm, CityTree.StonePine);
            b.Meadow = new CityMeadow { Height = 0.3f, Flowers = new[] { 0xD0479A, 0xF2D24B, 0xF6F0E4 }, Blooming = 0.08f };
            int stone = b.Stone(0xCFC3A8), paving = b.Paving(0xCFC4AE), asphalt = b.Asphalt, grass = b.Grass(0x76A04C, 0x62883E), sand = b.Sand(0xE3CFA0, 0xD3BD8C), bed = b.Dirt(0x6A6654, 0x565340), marble = b.Paving(0xE6DECC), rock = b.Stone(0x857C70), dock = b.Concrete(0xB5AE9F), white = b.Paint(0xF6F2E8), green = b.RoofTiles(0x2F8A66), cobbles = b.Cobbles(0xB0A48E), gold = b.Paint(0xD9A93A);
            b.Landscape((x, z) =>
            {
                float shore = Shore(x, z), land = 5f + CityMath.Fractal(x / 90f, z / 90f, 5, 2) * 0.6f + 5f * CityMath.Smooth(-40f, -260f, z);
                if (x < -84f && Math.Abs(x - MOSQUE_X) > 64f && z > 60f)
                    return CityMath.Lerp(-8f, land, CityMath.Smooth(-46f, 26f, shore));
                return CityMath.Lerp(-8f, land, CityMath.Smooth(-3f, 1.5f, shore));
            }, paving);
            bool InPark(float x, float z) => In(x, z, -104f, -196f, 46f, 52f);
            bool InPalace(float x, float z) => In(x, z, 278f, -120f, 44f, 42f);
            b.Cover(sand, (x, z, h) => z > 84f && x < -84f && Math.Abs(x - MOSQUE_X) > 64f && Shore(x, z) < 24f);
            b.Cover(rock, (x, z, h) => h < 3f && h > -3f && CityMath.Fractal(x / 9f, z / 9f, 21, 2) > 0.58f && x < -84f || Away(x, z, LIGHT_X, LIGHT_Z) < 30f && h < 7f);
            b.Cover(grass, (x, z, h) => InPark(x, z) || InPalace(x, z) || In(x, z, SQUARE_X, SQUARE_Z + 2f, 20f, 18f));
            b.Cover(marble, (x, z, h) => In(x, z, MOSQUE_X, MOSQUE_Z, 62f, 52f));
            b.Cover(dock, (x, z, h) => x > 112f && z > 106f);
            b.Cover(bed, (x, z, h) => h < -1.5f);
            b.NoHouses = (x, z) => Shore(x, z) < 12f || x < -84f && Shore(x, z) < 32f || z > 146f || x > 112f && z > 104f || InPark(x, z) || InPalace(x, z) || In(x, z, SQUARE_X, SQUARE_Z, 52f, 44f) || In(x, z, -116f, -96f, 30f, 32f) || In(x, z, -62f, 8f, 26f, 26f) || In(x, z, HABOUS_X, HABOUS_Z, 46f, 44f) || In(x, z, 92f, 118f, 20f, 22f) || Away(x, z, LIGHT_X, LIGHT_Z) < 28f || Away(x, z, 24f, 16f) < 19f
                || Math.Abs(Math.Abs(x - MEDINA_X) - 52f) < 5f && Math.Abs(z - MEDINA_Z) < 42f || Math.Abs(Math.Abs(z - MEDINA_Z) - 38f) < 5f && Math.Abs(x - MEDINA_X) < 56f || Away(x, z, MEDINA_X - 14f, MEDINA_Z + 2f) < 11f;

            string[] signs = { "CAFE", "CINEMA", "TAPIS", "HOTEL", "THE", "RIALTO", "TAJINE", "CUIR", "TABAC", "EPICES", "PHARMACIE", "MAROC" };
            int[] shops = { b.Shops(0x3A5A50, 0xF0EBDF), b.Shops(0x5A4438, 0xC9483E), b.Shops(0x2F4A62, 0xE9B93A), b.Shops(0x6A5A4A, 0x3F8A6C) };
            int[] flat = { b.Concrete(0xDDD6C6), b.Plaster(0xE9E2D0) };
            var art = new CityStyle
            {
                Walls = new[] { b.Plaster(0xF6F1E4), b.Plaster(0xEFE8D8), b.Plaster(0xF2E6CE), b.Plaster(0xE9E4DA), b.Haussmann(0xF2ECDC) }, Shops = shops, Signs = signs, Roofs = flat, Trim = b.Paint(0xE3DAC4), Accents = new[] { b.Paint(0x3F7A66), b.Paint(0x4A6A84), b.Paint(0x8A6A4A) }, Inside = b.Plaster(0xF0E9DA),
                Window = CityWindow.Balconies, MinFloors = 4, MaxFloors = 7, MinWidth = 14f, MaxWidth = 21f, Sidewalk = 5f, Behind = 0.7f, Alleys = 0.14f, Coolers = 0.3f, Banners = 0.4f, Tables = 0.5f,
            };
            var medina = new CityStyle
            {
                Walls = new[] { b.Plaster(0xF4EFE2), b.Plaster(0xEADFC8), b.Plaster(0xF0E6D2), b.Plaster(0xE3CDA8) }, Shops = shops, Signs = new[] { "TAPIS", "EPICES", "THE", "CUIR", "OLIVES" }, Roofs = flat, Trim = b.Paint(0xE9DFCA), Accents = new[] { b.Paint(0x3F7FA8), b.Paint(0x3F8A6C), b.Paint(0x8A5A3A) }, Inside = b.Plaster(0xEFE4CE),
                Window = CityWindow.Shutters, MinFloors = 2, MaxFloors = 3, MinWidth = 8f, MaxWidth = 12f, MinDepth = 8f, MaxDepth = 11f, Sidewalk = 1.4f, Behind = 0.9f, Alleys = 0.06f, Tables = 0.3f,
            };
            var modern = new CityStyle
            {
                Walls = new[] { b.Glass(0x6F98A4), b.Windows(0xF0EBDD), b.Glass(0x8FB4BC), b.Windows(0xE3D9C4) }, Shops = shops, Signs = signs, Roofs = flat, Trim = white, Accents = new[] { b.Paint(0x4A6A84) }, Inside = b.Plaster(0xF0E9DA),
                Window = CityWindow.Lines, MinFloors = 7, MaxFloors = 14, MinWidth = 17f, MaxWidth = 23f, Sidewalk = 6f, Behind = 0.5f, Others = new[] { art }, Mix = 0.55f,
            };
            var villa = new CityStyle
            {
                Walls = medina.Walls, Shops = shops, Signs = signs, Roofs = flat, Trim = white, Accents = medina.Accents, Inside = medina.Inside,
                Window = CityWindow.Shutters, MinFloors = 2, MaxFloors = 3, MinWidth = 11f, MaxWidth = 17f, Sidewalk = 6f, Behind = 0.6f, Alleys = 0.5f, Tables = 0.2f, Others = new[] { art }, Mix = 0.3f,
            };
            b.Horizon(b.Dirt(0xC4B084, 0xB09C70), villa, 0.02f);
            b.NoDistantHouses = (x, z) => z > 110f;

            CityRoad Way(float width, CityStyle style, params float[] spots) => b.Road(width, style, asphalt, paving, spots);
            CityRoad Lane(float width, CityStyle style, params float[] spots) => b.Road(width, style, cobbles, -1, spots);
            // Along the ocean
            var coast = Way(16f, villa, -384f, 92f, -310f, 100f, -262f, 104f, -196f, 102f, -130f, 96f, -72f, 120f, -60f, 140f);
            Way(14f, null, -60f, 140f, 0f, 142f, 72f, 140f, 124f, 128f);
            var port = Way(16f, null, 124f, 128f, 200f, 128f, 322f, 128f, 384f, 126f);
            b.Road(13f, null, dock, -1, 324f, 128f, 324f, 246f, 134f, 246f);
            Way(13f, null, LIGHT_X + 8f, 100f, LIGHT_X + 8f, 134f);
            // The white city
            var main = Way(20f, modern, -384f, 40f, -262f, 40f, -130f, 36f, -28f, 28f, 62f, 24f, 130f, 30f, 340f, 34f);
            Way(18f, modern, 24f, 28f, 20f, -24f);
            var south = Way(18f, art, 78f, 26f, 84f, -60f, 88f, -140f, 84f, -260f, 84f, -340f);
            Way(15f, art, 62f, 24f, 62f, 84f, 72f, 140f);
            Way(14f, art, 130f, 30f, 126f, 126f);
            Way(14f, art, -84f, 34f, -66f, 84f, -64f, 126f);
            Way(14f, villa, -130f, 36f, -130f, 96f);
            Way(14f, villa, -196f, 38f, -196f, 102f);
            Way(13f, villa, -262f, 40f, -262f, 104f);
            Way(14f, art, -40f, 28f, -48f, -30f, -50f, -130f, -50f, -260f, -48f, -340f);
            Way(15f, art, -340f, -36f, -160f, -34f, -50f, -36f);
            Way(15f, art, -50f, -130f, 88f, -132f, 340f, -60f);
            Way(13f, art, -48f, -28f, 82f, -24f);
            Way(13f, art, 84f, -60f, 200f, -16f, 340f, -10f);
            Way(14f, art, 160f, 30f, 156f, -36f, 152f, -112f);
            Way(13f, art, 232f, 32f, 232f, -14f, 226f, -92f);
            Way(13f, villa, 300f, 33f, 300f, -11f);
            Way(13f, art, 186f, 32f, 186f, 128f);
            Way(13f, art, 252f, 32f, 252f, 128f);
            Way(13f, art, 128f, 80f, 340f, 80f);
            Way(14f, art, -160f, -34f, -158f, -130f, -160f, -260f, -160f, -340f);
            Way(13f, villa, -230f, 38f, -228f, -36f, -230f, -260f, -230f, -340f);
            Way(13f, villa, -302f, 40f, -302f, -340f);
            Way(13f, art, -340f, -130f, -158f, -130f, -50f, -130f);
            Way(13f, villa, -340f, -196f, -160f, -196f);
            Way(14f, villa, -340f, -262f, -50f, -260f, 84f, -260f, 130f, -266f);
            Way(13f, villa, -340f, -320f, 84f, -320f, 340f, -316f);
            Way(13f, villa, 18f, -132f, 18f, -260f, 18f, -320f);
            Way(13f, villa, -50f, -196f, 18f, -196f, 86f, -196f);
            // Habous
            Way(13f, villa, 88f, -160f, 146f, -164f, 226f, -164f, 340f, -172f);
            Way(13f, villa, 130f, -266f, 260f, -268f, 340f, -264f);
            Way(13f, villa, 146f, -164f, 146f, -266f);
            Way(13f, villa, 256f, -166f, 258f, -268f);
            Way(12f, null, 152f, -112f, 150f, -164f);
            // The narrow streets of the medina
            Lane(6f, medina, MEDINA_X, 58f, MEDINA_X + 2f, 92f, MEDINA_X - 2f, 126f);
            Lane(5f, medina, -40f, 92f, -14f, 94f, 46f, 92f);
            Lane(5f, medina, -26f, 62f, -28f, 124f);
            Lane(5f, medina, 30f, 62f, 32f, 124f);
            Lane(5f, medina, -40f, 114f, 46f, 112f);
            Lane(5f, medina, -40f, 72f, 46f, 72f);
            Way(8f, null, MEDINA_X, 28f, MEDINA_X, 56f);
            Way(8f, null, 46f, 92f, 62f, 90f);
            Way(8f, null, -40f, 92f, -66f, 92f);

            b.Quay(stone, 5f, MOSQUE_X - 61.5f, 100f, MOSQUE_X - 61.5f, 245.5f, MOSQUE_X + 61.5f, 245.5f, MOSQUE_X + 61.5f, 100f);
            b.Quay(dock, 5f, 118.5f, 140f, 118.5f, 175.5f, 299.5f, 175.5f);
            b.Quay(dock, 5f, 308.5f, 176f, 308.5f, 237.5f, 126.5f, 237.5f, 126.5f, 254.5f, 339.5f, 254.5f, 339.5f, 130f);
            var wall = new float[28];
            for (int i = 0; i < 14; i++)
            {
                float x = -76f + i * 15f;
                wall[i * 2] = x;
                wall[i * 2 + 1] = 139.4f + 7f * CityMath.Sin(x * 1.1f);
            }
            b.Quay(rock, 5f, wall);
            b.CoastRamp(54f, 142f, 54f, 166f, stone);
            b.CoastRamp(170f, 168f, 170f, 192f, dock, CityVehicleType.AttackBoat);
            b.CoastRamp(230f, 168f, 230f, 192f, dock);
            b.CoastRamp(-108f, 112f, -108f, 138f, b.Planks(0x9A7A58), CityVehicleType.AttackBoat);
            b.CoastRamp(-286f, 126f, -286f, 152f, b.Planks(0x9A7A58));

            int habous = b.Point("Habous", HABOUS_X, HABOUS_Z + 30f, 0, 12f, 18f, 90f);
            int king = b.Point("Royal Garden", 246f, -130f, -1, 9f);
            int derb = b.Point("Derb Sultan", 84f, -226f, -1, 10f);
            int park = b.Point("Park of Palms", -104f, -178f, -1, 10f);
            int cathedral = b.Point("White Cathedral", -112f, -60f, -1, 9f);
            int square = b.Point("Pigeon Square", SQUARE_X, SQUARE_Z + 2f, -1, 9f);
            int maarif = b.Point("Maarif", -230f, -130f, -1, 10f);
            int united = b.Point("United Nations Square", 46f, 24f, -1, 9f);
            int old = b.Point("Old Medina", MEDINA_X - 10f, MEDINA_Z + 2f, -1, 8f);
            int station = b.Point("Port Station", 92f, 136f, -1, 8f);
            int docks = b.Point("Port", 212f, 148f, -1, 10f);
            int east = b.Point("Art Deco Quarter", 156f, 20f, -1, 9f);
            int corniche = b.Point("Corniche", -292f, 92f, -1, 9f);
            int mosque = b.Point("Great Mosque", MOSQUE_X, 124f, 1, 12f, 18f, 90f);
            b.Link(habous, king, habous, derb, derb, park, derb, square, king, east, park, cathedral, park, maarif, maarif, cathedral, cathedral, square, square, united, square, east, east, docks, docks, station, station, old, united, old, united, station, united, mosque, cathedral, mosque, old, mosque, corniche, mosque, maarif, corniche);
            b.LinkByWater(docks, mosque);

            Mosque(b, white, gold);
            Square(b, white, green);
            Church(b, white);
            TwinTowers(b, white);
            Medina(b, white, green);
            Habous(b, white, green);
            Park(b, white, green);
            Lighthouse(b, white);
            Globe(b, white);
            // The station at the port with its slim tower
            b.Landmark(92f, 114f, 180f, 36f, 20f, () =>
            {
                int pale = b.Windows(0xF0E8D6, 0x4A5A60), plain = b.Plaster(0xF0E8D6);
                b.Hall(0f, -1f, 0f, 34f, 11f, 15f, pale, green);
                b.Box(12f, -1f, -6f, 6f, 26f, 6f, plain);
                b.Box(12f, 25f, -6f, 7f, 0.8f, 7f, green);
                b.Disc(12f, 20f, -9.2f, 1.9f, b.Paint(0x35383A), 18);
                for (int i = -2; i <= 1; i++)
                    b.Arch(i * 5f, 4.4f, -7.7f, 1.9f, 2.2f, 0.5f, 0.5f, white, 0f, 10, false);
                b.Sign("CASA PORT", -3f, 8.4f, -7.9f, 0f, 1.5f, b.Paint(0x2F5A4A));
            });
            // The port
            foreach (float x in new[] { 150f, 190f, 250f })
                b.HarborCrane(x, 168f, 180f, x < 200f ? 0xC9483E : 0x2F6FA8);
            for (int i = 0; i < 9; i++)
                for (int k = 0; k < 2; k++)
                    if (i != 4 && b.IsFree(140f + i * 17f, 150f + k * 5f, 7f, 3f, 0f))
                        b.Container(140f + i * 17f, 150f + k * 5f, 90f, b.Random.Pick(0xB53A30, 0x2F6FA8, 0xD9863A, 0x4A7A4A), b.Random.Range(1, 4));
            b.Ship(212f, 212f, 90f, 84f, 0x2F4A62, true);
            b.Ship(100f, 300f, 60f, 76f, 0x8A3A2E, true);
            foreach (var spot in new[] { new V3(24f, 186f, 30f), new V3(-60f, 196f, 340f), new V3(-310f, 250f, 60f), new V3(-90f, 260f, 100f) })
                b.SailBoat(spot.X, spot.Y, spot.Z, b.Random.Pick(0xF1ECE0, 0xC9483E));
            b.OnGround(324f, 250f, 0f, () =>
            {
                b.Round(0f, -0.5f, 0f, 10, b.Paint(0xC9302E), true, 2f, 0f, 1.3f, 9f, 1.8f, 9f, 1.8f, 10f, 0f, 12f);
                b.Cylinder(0f, 4f, 0f, 1.78f, 2f, white, 10, false);
            });
            b.Reserve(324f, 250f, 5f, 5f);

            Army(b, habous, mosque, new[] { united, maarif }, new[] { docks, cathedral, derb }, new[] { park, corniche }, new[] { old, station, square, king, east });
            b.VehicleAt(CityVehicleType.TransportHelicopter, 172f, -196f, 0f);
            b.VehicleAt(CityVehicleType.TransportHelicopter, MOSQUE_X - 40f, 128f, 180f);
            b.Turret(CityTurretType.AntiAir, 240f, 144f, 0f);
            b.Turret(CityTurretType.AntiAir, -86f, -160f, 180f);
            b.Turret(CityTurretType.AntiTank, MOSQUE_X + 36f, 118f, 130f);
            b.Turret(CityTurretType.AntiTank, 54f, 8f, 180f);
            b.Turret(CityTurretType.MachineGun, MEDINA_X + 3f, 52f, 180f);
            b.Turret(CityTurretType.MachineGun, SQUARE_X - 16f, SQUARE_Z + 14f, 90f);
            b.Turret(CityTurretType.AntiTank, 224f, -176f, 0f);
            b.Turret(CityTurretType.MachineGun, -272f, 84f, 300f);

            b.Avenue(main, CityTree.DatePalm, 18f, 3f, 1f);
            b.Avenue(south, CityTree.DatePalm, 20f, 3f, 1f);
            b.Avenue(coast, CityTree.Palm, 17f, 3f, 1f);
            Tram(b, -100f, 36f, 92f, white);
            Tram(b, 150f, 30f, 88f, white);
            b.Bus(86f, -100f, 0f, 0xC9483E);
            b.Life(grass, CityTree.Round, 0.28f, new[] { 0xF0EDE4, 0xC9302E, 0x26282B, 0xC9302E, 0xB9BEC2, 0x3E6FC4, 0xD9C49A }, b.Planter, b.FoodCart, b.Kiosk, b.Planter);
            b.Scatter(90, 278f, -120f, 60f, 6.5f, (x, z) => b.Tree(b.Random.Pick(CityTree.DatePalm, CityTree.Olive, CityTree.Cypress, CityTree.Round), x, z, 1f), (x, z) => InPalace(x, z) && !In(x, z, 284f, -118f, 28f, 20f));
            b.Scatter(26, -290f, 128f, 60f, 6f, (x, z) => b.OnGround(x, z, b.Random.Range(0f, 360f), () =>
            {
                b.Cylinder(0f, -0.2f, 0f, 0.07f, 2.7f, white, 6, false);
                b.Round(0f, 2.3f, 0f, 8, b.Paint(b.Random.Pick(0xC9483E, 0x3E7FC4, 0xF2C93A, 0x3F8A6C)), false, 1.7f, 0f, 0f, 0.7f);
                b.Box(1.6f, 0.1f, 0f, 0.7f, 0.25f, 1.9f, white, -1, 0f, false);
            }), (x, z) => b.Height(x, z) > 1f && b.Height(x, z) < 4.6f && Away(x, z, LIGHT_X, LIGHT_Z) > 32f);

            b.Map.Radius = 326f;
            b.Map.Sky = new CitySky { Sun = 0xFFEAC4, SunPitch = 40f, SunYaw = 230f, Sky = 0x66A8DC, Fog = 0xDCE2E0, FogDensity = 0.0011f };
            b.Map.Eye = new V3(-96f, 46f, 60f);
            b.Map.Target = new V3(-190f, 36f, 180f);
            return b.Finish();
        }

        /// <summary>
        /// The mosque of Hassan II with its square tower, green tiles, and the walks with arches around its court
        /// </summary>
        private static void Mosque(CityBuilder b, int white, int gold)
        {
            int wall = b.Stone(0xEFE6D2), green = b.RoofTiles(0x2F8A66), tile = b.Paint(0x3F9A84), deep = b.Paint(0x2F6A62), pale = b.Paint(0xF4EEDE), door = b.Paint(0xA8823A), dark = b.Paint(0x3A403C);
            b.Landmark(MOSQUE_X, MOSQUE_Z + 8f, 0f, 70f, 70f, () =>
            {
                b.Hall(0f, -1f, 6f, 62f, 21f, 54f, wall, green);
                b.Hall(0f, 20f, 6f, 36f, 8f, 48f, wall, green);
                b.Taper(0f, 28f, 6f, 38f, 50f, 7f, 8f, 40f, green);
                b.Box(0f, 19.4f, 6f, 64f, 1.4f, 56f, tile);
                b.Box(0f, 27.4f, 6f, 37.4f, 1f, 49.4f, tile);
                for (int side = 0; side < 4; side++)
                {
                    b.At(0f, 0f, 6f, side * 90f, () =>
                    {
                        float half = side % 2 == 0 ? 31f : 27f, away = side % 2 == 0 ? 27f : 31f;
                        int count = side % 2 == 0 ? 7 : 6;
                        for (int i = 0; i < count; i++)
                        {
                            float along = -half + (i + 0.5f) * half * 2f / count;
                            if (side == 0 && i == 3)
                                continue;
                            b.Slab(along, 8f, -away, 4.6f, 6f, 0.2f, deep);
                            b.Slab(along, 8.4f, -away - 0.24f, 3.4f, 4.6f, 0.2f, door);
                            b.Arch(along, 14f, -away - 0.3f, 2.3f, 2.6f, 0.6f, 0.5f, pale, 0f, 10, false);
                            b.Disc(along, 14f, -away - 0.3f, 2.2f, deep, 16);
                            b.Slab(along, 17.4f, -away, 5f, 1.2f, 0.2f, tile, false);
                        }
                        for (int i = 0; i <= count * 4; i++)
                            b.Box(-half + i * half / (count * 2f), 20.8f, -away - 0.3f, 1f, 1.3f, 0.7f, wall, -1, 0f, false);
                    });
                }
                // The minaret is the tallest thing in the city.
                b.Box(0f, -1f, -27f, 17f, 82f, 17f, wall);
                for (int side = 0; side < 4; side++)
                    b.At(0f, 0f, -27f, side * 90f, () =>
                    {
                        b.Slab(0f, 0f, -8.5f, 7f, 10f, 0.3f, deep);
                        b.Arch(0f, 10f, -8.8f, 3.7f, 4.2f, 0.9f, 0.6f, pale, 0f, 12, false);
                        b.Disc(0f, 10f, -8.9f, 3.5f, door, 18);
                        b.Slab(0f, 0f, -8.8f, 5.4f, 10f, 0.2f, door);
                        // Carved arches in rows, with green tiles above them
                        for (int row = 0; row < 3; row++)
                            foreach (float along in new[] { -5f, 0f, 5f })
                            {
                                b.Slab(along, 20f + row * 14f, -8.5f, 2.6f, 7f, 0.2f, row == 1 ? deep : pale);
                                b.Arch(along, 27f + row * 14f, -8.7f, 1.5f, 1.9f, 0.5f, 0.4f, pale, 0f, 8, false);
                                b.Slab(along, 21f + row * 14f, -8.7f, 1.2f, 5f, 0.1f, dark);
                            }
                        for (int i = 0; i < 9; i++)
                        {
                            b.Beam(new V3(-7.6f + i * 1.7f, 62f, -8.6f), new V3(-6.6f + i * 1.7f, 66f, -8.6f), 0.3f, 0.2f, pale, false);
                            b.Beam(new V3(-6.6f + i * 1.7f, 62f, -8.6f), new V3(-7.6f + i * 1.7f, 66f, -8.6f), 0.3f, 0.2f, pale, false);
                        }
                        b.Slab(0f, 67.6f, -8.5f, 17f, 8f, 0.2f, tile);
                        for (int i = 0; i < 6; i++)
                            b.Slab(-7f + i * 2.8f, 68.6f, -8.7f, 1.4f, 6f, 0.1f, i % 2 == 0 ? deep : pale);
                        foreach (float edge in new[] { -8.1f, 8.1f })
                            b.Slab(edge, 0f, -8.5f, 0.9f, 80f, 0.3f, pale, true, false);
                        for (int i = 0; i < 7; i++)
                            b.Box(-7.8f + i * 2.6f, 81f, -7.9f, 1.5f, 2.2f, 1.2f, wall, -1, 0f, false);
                    });
                b.Box(0f, 81f, -27f, 9.4f, 17f, 9.4f, wall);
                for (int side = 0; side < 4; side++)
                    b.At(0f, 81f, -27f, side * 90f, () =>
                    {
                        b.Slab(0f, 2f, -4.7f, 3.4f, 7f, 0.1f, dark);
                        b.Arch(0f, 9f, -4.9f, 1.9f, 2.2f, 0.5f, 0.3f, pale, 0f, 8, false);
                        b.Slab(0f, 12f, -4.7f, 9f, 3.6f, 0.1f, tile);
                        for (int i = 0; i < 5; i++)
                            b.Box(-4f + i * 2f, 17f, -4.4f, 1.1f, 1.5f, 0.8f, wall, -1, 0f, false);
                    });
                b.Taper(0f, 98f, -27f, 7f, 7f, 7f, 0.6f, 0.6f, green);
                foreach (float y in new[] { 105f, 108f, 110.4f })
                    b.Dome(0f, y, -27f, y < 106f ? 1.3f : y < 109f ? 1f : 0.7f, y < 106f ? 2.4f : 1.8f, gold, 10, false);
            });
            // Arches around the court in front
            foreach (float side in new[] { -1f, 1f })
            {
                b.Landmark(MOSQUE_X + side * 53f, 158f, side * -90f, 68f, 12f, () =>
                {
                    for (int i = 0; i <= 11; i++)
                        b.Box(-33f + i * 6f, -0.5f, -3.4f, 1.3f, 7f, 1.3f, wall);
                    for (int i = 0; i < 11; i++)
                        b.Arch(-30f + i * 6f, 4f, -3.4f, 2.4f, 2.4f, 0.5f, 1.1f, pale, 0f, 8, false);
                    b.Box(0f, -0.5f, 3.6f, 67f, 7f, 0.8f, wall);
                    b.Box(0f, 6.5f, 0f, 68f, 1f, 9f, wall);
                    b.Taper(0f, 7.5f, 0f, 68.6f, 9.6f, 1.8f, 66f, 3f, green);
                });
                b.Fountain(MOSQUE_X + side * 26f, 138f, 3.4f, wall);
            }
        }

        // The town hall with its clock tower, the court and the large fountain with pigeons
        private static void Square(CityBuilder b, int white, int green)
        {
            int wall = b.Windows(0xF0E6D0, 0x4A5A60), plain = b.Plaster(0xF0E6D0), trim = b.Stone(0xD9CBAC), dark = b.Paint(0x3A3F3E), pigeon = b.Paint(0x8A9096);
            b.Landmark(SQUARE_X - 2f, SQUARE_Z - 32f, 180f, 78f, 24f, () =>
            {
                b.Hall(0f, -1f, 2f, 74f, 13f, 16f, wall, green);
                for (int i = -5; i <= 5; i++)
                    if (Math.Abs(i) < 5)
                    {
                        b.Box(i * 5f - 2.5f, -0.5f, -9f, 0.9f, 8f, 0.9f, trim);
                        b.Arch(i * 5f, 4.6f, -9f, 2f, 2.2f, 0.5f, 0.8f, trim, 0f, 8, false);
                    }
                b.Box(0f, 7.2f, -8f, 47f, 1f, 4f, trim, green);
                b.Box(27f, -1f, -6f, 8.6f, 38f, 8.6f, plain);
                for (int side = 0; side < 4; side++)
                    b.At(27f, 0f, -6f, side * 90f, () =>
                    {
                        b.Disc(0f, 30.6f, -4.42f, 2.7f, dark, 20);
                        b.Disc(0f, 30.6f, -4.5f, 2.4f, white, 20);
                        b.Box(0f, 30.6f, -4.6f, 0.24f, 2f, 0.1f, dark, -1, 0f, false);
                        b.Box(0.6f, 30.5f, -4.6f, 1.3f, 0.24f, 0.1f, dark, -1, 0f, false);
                        foreach (float y in new[] { 14f, 20f })
                            b.Slab(0f, y, -4.3f, 1.6f, 3.6f, 0.1f, dark);
                        b.Slab(0f, 35.6f, -4.3f, 9.2f, 1f, 0.5f, trim, false);
                    });
                b.Box(27f, 37f, -6f, 5f, 6f, 5f, plain);
                b.Taper(27f, 43f, -6f, 5.8f, 5.8f, 3.4f, 0.3f, 0.3f, green);
            });
            b.Landmark(SQUARE_X - 42f, SQUARE_Z + 2f, 270f, 40f, 16f, () =>
            {
                b.Hall(0f, -1f, 1f, 38f, 12f, 12f, wall, green);
                b.Taper(0f, 11f, 1f, 39f, 13f, 3f, 30f, 5f, green);
                b.Box(0f, -1f, -5f, 9f, 14f, 3f, plain);
                b.Arch(0f, 6f, -6.6f, 3f, 3.4f, 0.8f, 0.5f, trim, 0f, 10, false);
                b.Disc(0f, 6f, -6.56f, 2.9f, b.Paint(0x2F6A62), 16);
            });
            b.Fountain(SQUARE_X + 20f, SQUARE_Z + 26f, 4f, trim);
            b.Scatter(40, SQUARE_X + 12f, SQUARE_Z + 16f, 22f, 1f, (x, z) => b.OnGround(x, z, b.Random.Range(0f, 360f), () =>
            {
                b.Box(0f, 0.04f, 0f, 0.2f, 0.2f, 0.36f, pigeon, -1, 0f, false);
                b.Box(0f, 0.22f, -0.2f, 0.12f, 0.16f, 0.14f, b.Paint(0x5F6A74), -1, 0f, false);
            }));
        }

        /// <summary>
        /// The cathedral of white concrete with two towers full of holes
        /// </summary>
        private static void Church(CityBuilder b, int white)
        {
            int wall = b.Windows(0xF4F0E4, 0x3E4E5A), plain = b.Plaster(0xF6F2E6), pane = b.Paint(0x44525E);
            b.Landmark(-112f, -98f, 180f, 46f, 62f, () =>
            {
                b.Hall(0f, -1f, 4f, 20f, 23f, 50f, wall, plain);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Hall(side * 15f, -1f, 6f, 10f, 13f, 44f, wall, plain);
                    for (int i = 0; i < 7; i++)
                    {
                        b.Box(side * 20.6f, -1f, -13f + i * 6.4f, 1.6f, 16f, 1f, plain);
                        b.Beam(new V3(side * 20.4f, 13.6f, -13f + i * 6.4f), new V3(side * 10f, 20f, -13f + i * 6.4f), 1f, 0.9f, plain, false);
                        b.Box(side * 10.4f, 20f, -13f + i * 6.4f, 1.3f, 5f, 1f, plain, -1, 0f, false);
                    }
                    b.Box(side * 9f, -1f, -24f, 9f, 42f, 9f, plain);
                    for (int face = 0; face < 4; face++)
                        b.At(side * 9f, 0f, -24f, face * 90f, () =>
                        {
                            for (int i = 0; i < 3; i++)
                            {
                                b.Slab(-2.7f + i * 2.7f, 20f, -4.5f, 1.3f, 17f, 0.1f, pane);
                                for (float y = 21f; y < 36f; y += 2f)
                                    b.Slab(-2.7f + i * 2.7f, y, -4.6f, 1.4f, 0.5f, 0.14f, white, false, false);
                                b.Slab(-2.7f + i * 2.7f, 4f, -4.5f, 0.7f, 12f, 0.1f, pane);
                            }
                            foreach (float edge in new[] { -4.2f, 4.2f })
                            {
                                b.Box(edge, -1f, -4.5f, 1f, 43f, 0.8f, white, -1, 0f, false);
                                b.Taper(edge, 42f, -4.2f, 1f, 1f, 3.6f, 0.2f, 0.2f, white, -1, 0f, false);
                            }
                            b.Slab(0f, 39.6f, -4.5f, 9.6f, 1.4f, 0.5f, white, false);
                        });
                }
                b.Box(0f, 14f, -25f, 9f, 9f, 2f, plain);
                b.Slab(0f, 15f, -26f, 5f, 6.4f, 0.1f, pane);
                for (int i = -1; i <= 1; i++)
                    b.Slab(i * 1.6f, 15f, -26.1f, 0.5f, 6.4f, 0.2f, white);
                b.Cross(0f, 23f, -25f, 6f, white);
                for (int i = 0; i < 3; i++)
                    b.Box(0f, -0.5f, -28.6f - i * 0.8f, 12f, 1.2f - i * 0.4f, 0.9f, plain);
            });
        }

        private static void TwinTowers(CityBuilder b, int white)
        {
            int glass = b.Glass(0x9FB4B8, 0xF0ECE2), stone = b.Windows(0xE9DFCC, 0x5A6A70);
            b.Landmark(-62f, 4f, 180f, 50f, 40f, () =>
            {
                b.Hall(0f, -1f, 2f, 48f, 13f, 32f, glass, white);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Hall(side * 13f, 12f, 3f, 17f, 76f, 17f, stone, white);
                    b.Box(side * 13f, 88f, 3f, 12f, 4f, 12f, glass, white);
                    foreach (float edge in new[] { -8.6f, 8.6f })
                        b.Box(side * 13f + edge, 12f, -5.6f, 1f, 79f, 1f, white);
                    b.Cylinder(side * 13f, 92f, 3f, 0.2f, 9f, white, 6, false);
                }
                b.Sign("TWIN CENTER", 0f, 9f, -14.4f, 0f, 2f, b.Paint(0x35566A));
            });
        }

        // The old walls with gates, the clock tower, and a small mosque inside
        private static void Medina(CityBuilder b, int white, int green)
        {
            int wall = b.Plaster(0xDDBE90), tile = b.Paint(0x3F8A7A), dark = b.Paint(0x3A3632);
            float west = MEDINA_X - 52f, east = MEDINA_X + 52f, low = MEDINA_Z - 38f, high = MEDINA_Z + 38f;
            void Side(float ax, float az, float bx, float bz, float gate)
            {
                float length = (float)Math.Sqrt((bx - ax) * (bx - ax) + (bz - az) * (bz - az)), from = gate - 5f / length, to = gate + 5f / length;
                b.LongWall(ax, az, CityMath.Lerp(ax, bx, from), CityMath.Lerp(az, bz, from), 6.4f, 1.8f, wall, true);
                b.LongWall(CityMath.Lerp(ax, bx, to), CityMath.Lerp(az, bz, to), bx, bz, 6.4f, 1.8f, wall, true);
                float gx = CityMath.Lerp(ax, bx, gate), gz = CityMath.Lerp(az, bz, gate), yaw = ax == bx ? 90f : 0f;
                b.OnGround(gx, gz, yaw, () =>
                {
                    foreach (float side in new[] { -4.9f, 4.9f })
                        b.Box(side, -1f, 0f, 2.6f, 10f, 3.4f, wall);
                    b.Box(0f, 6f, 0f, 12.4f, 4.4f, 3.4f, wall);
                    foreach (float face in new[] { -1.8f, 1.8f })
                    {
                        b.Arch(0f, 3.2f, face, 3.5f, 3f, 0.6f, 0.4f, white, 0f, 12, false);
                        b.Box(0f, 7.4f, face, 9f, 1.4f, 0.14f, tile, -1, 0f, false);
                    }
                    for (int i = 0; i < 6; i++)
                        b.Box(-5.5f + i * 2.2f, 10.4f, 0f, 1.2f, 1.3f, 3f, wall);
                });
                foreach (float side in new[] { -4.9f, 4.9f })
                    b.Reserve(gx + (yaw == 0f ? side : 0f), gz + (yaw == 0f ? 0f : side), 2.6f, 2.6f);
            }
            Side(west, low, east, low, 0.5f);
            Side(east, low, east, high, 0.5f);
            Side(west, low, west, high, 0.5f);
            Side(west, high, east, high, 0.48f);
            foreach (float x in new[] { west, east })
                foreach (float z in new[] { low, high })
                {
                    b.OnGround(x, z, 0f, () => { b.Box(0f, -1f, 0f, 5f, 10f, 5f, wall); for (int i = 0; i < 4; i++) b.Box(i % 2 == 0 ? -1.9f : 1.9f, 9f, i < 2 ? -1.9f : 1.9f, 1.2f, 1.3f, 1.2f, wall); });
                    b.Reserve(x, z, 5f, 5f);
                }
            // The clock tower in front of the southern gate
            b.OnGround(MEDINA_X + 20f, low - 9f, 180f, () =>
            {
                b.Box(0f, -1f, 0f, 5.4f, 21f, 5.4f, white);
                for (int side = 0; side < 4; side++)
                    b.At(0f, 0f, 0f, side * 90f, () =>
                    {
                        b.Disc(0f, 16f, -2.8f, 1.7f, dark, 18);
                        b.Disc(0f, 16f, -2.86f, 1.5f, b.Paint(0xF6F2E4), 18);
                        b.Box(0f, 16f, -2.92f, 0.16f, 1.2f, 0.06f, dark, -1, 0f, false);
                        b.Box(0.4f, 15.94f, -2.92f, 0.9f, 0.16f, 0.06f, dark, -1, 0f, false);
                        b.Slab(0f, 6f, -2.7f, 1f, 4f, 0.1f, dark);
                        b.Slab(0f, 12.4f, -2.7f, 5.4f, 1f, 0.1f, tile, false);
                        for (int i = 0; i < 3; i++)
                            b.Box(-2f + i * 2f, 20f, -2.4f, 1f, 1.2f, 0.6f, white, -1, 0f, false);
                    });
                b.Box(0f, 20f, 0f, 2.6f, 3.4f, 2.6f, white);
                b.Dome(0f, 23.4f, 0f, 1.4f, 1.6f, green, 10);
            });
            b.Reserve(MEDINA_X + 20f, low - 9f, 6f, 6f);
            b.Fountain(MEDINA_X - 18f, MEDINA_Z + 8f, 1.8f, b.Stone(0xD9CBAC));
            b.Stall(MEDINA_X - 16f, MEDINA_Z - 5f, 0f, 0xE0742E);
            b.Stall(MEDINA_X - 9f, MEDINA_Z + 9f, 180f, 0x3F8A6C);
        }

        /// <summary>
        /// Streets with round arches, a market, and the court house with its towers and green roofs
        /// </summary>
        private static void Habous(CityBuilder b, int white, int green)
        {
            int wall = b.Windows(0xEBD3A6, 0x4A4A42), plain = b.Plaster(0xEBD3A6), trim = b.Stone(0xE0D0AE), dark = b.Paint(0x3A3632), tile = b.Paint(0x3F8A7A);
            b.Landmark(HABOUS_X, HABOUS_Z - 12f, 180f, 72f, 40f, () =>
            {
                b.Hall(0f, -1f, 11f, 70f, 12f, 14f, wall, green);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Hall(side * 28.5f, -1f, -4f, 13f, 12f, 16f, wall, green);
                    b.Hall(side * 28.5f, -1f, -14f, 9f, 21f, 9f, wall, plain);
                    b.Taper(side * 28.5f, 20f, -14f, 10.4f, 10.4f, 4f, 0.3f, 0.3f, green);
                    for (int i = 0; i < 4; i++)
                        b.Box(side * 28.5f + (i % 2 == 0 ? -4f : 4f), 20f, -14f + (i < 2 ? -4f : 4f), 1f, 1.4f, 1f, plain, -1, 0f, false);
                }
                b.Taper(0f, 11f, 11f, 71f, 15f, 4f, 60f, 4f, green);
                for (int i = 0; i <= 8; i++)
                    b.Box(-20f + i * 5f, -0.5f, 2.4f, 1f, 6f, 1f, trim);
                for (int i = 0; i < 8; i++)
                    b.Arch(-17.5f + i * 5f, 3.4f, 2.4f, 2f, 2.2f, 0.5f, 0.9f, trim, 0f, 8, false);
                b.Box(0f, 5.5f, 3f, 42f, 1f, 3f, trim, green);
                // The gate in the middle
                b.Box(0f, -1f, 2.4f, 10f, 15f, 4f, plain);
                b.Slab(0f, 0f, 0.4f, 4.4f, 6f, 0.1f, dark);
                b.Arch(0f, 6f, 0.2f, 2.6f, 3f, 0.7f, 0.5f, trim, 0f, 12, false);
                b.Slab(0f, 10.6f, 0.4f, 8f, 1.6f, 0.1f, tile, false);
                b.Taper(0f, 14f, 2.4f, 11f, 5f, 2.4f, 8f, 1f, green);
            });
            for (int i = 0; i < 3; i++)
                b.Stall(HABOUS_X - 12f + i * 12f, HABOUS_Z + 16f, 180f, new[] { 0xC9483E, 0xE9B93A, 0x3F8A6C }[i]);
            for (int i = 0; i < 4; i++)
                b.Tree(CityTree.DatePalm, HABOUS_X - 27f + i * 18f, HABOUS_Z + 38f, 1f);
            // The palace with its park
            b.Landmark(284f, -118f, 90f, 46f, 26f, () =>
            {
                b.Hall(0f, -1f, 2f, 40f, 11f, 18f, wall, green);
                b.Taper(0f, 10f, 2f, 42f, 20f, 5f, 30f, 6f, green);
                foreach (float side in new[] { -18f, 18f })
                {
                    b.Box(side, -1f, -8f, 7f, 16f, 7f, plain);
                    b.Taper(side, 15f, -8f, 8.4f, 8.4f, 4.4f, 0.3f, 0.3f, green);
                }
                foreach (float side in new[] { -7f, 0f, 7f })
                {
                    b.Slab(side, 0f, -7f, 4f, 5f, 0.1f, b.Paint(0xC9A23A));
                    b.Arch(side, 5f, -7.2f, 2.3f, 2.6f, 0.6f, 0.5f, trim, 0f, 10, false);
                    b.Disc(side, 5f, -7.16f, 2.2f, b.Paint(0xC9A23A), 16);
                }
            });
            Pool(b, 254f, -104f, 0f, 8f, 20f, trim);
        }

        private static void Park(CityBuilder b, int white, int green)
        {
            int stone = b.Stone(0xD9CBAC), light = b.Paint(0xE6DCC4);
            Pool(b, -104f, -206f, 0f, 12f, 40f, stone);
            for (int i = 0; i < 7; i++)
                foreach (float side in new[] { -1f, 1f })
                {
                    float z = -236f + i * 13f;
                    if (Math.Abs(z + 178f) > 6f)
                        b.Tree(CityTree.DatePalm, -104f + side * 13f, z, 1.15f);
                    b.Tree(CityTree.DatePalm, -104f + side * 24f, z, 1f);
                    b.Tree(i % 2 == 0 ? CityTree.Olive : CityTree.Flame, -104f + side * 36f, z + 4f, 1f);
                }
            // A walk of white arches at the end
            b.Landmark(-104f, -240f, 0f, 30f, 6f, () =>
            {
                for (int i = 0; i <= 6; i++)
                    b.Box(-13.5f + i * 4.5f, -0.5f, 0f, 0.9f, 6f, 1.4f, light);
                for (int i = 0; i < 6; i++)
                    b.Arch(-11.25f + i * 4.5f, 3.4f, 0f, 1.8f, 2f, 0.5f, 1.2f, white, 0f, 8, false);
                b.Box(0f, 5.5f, 0f, 29f, 0.9f, 2.4f, light, green);
            });
        }

        private static void Lighthouse(CityBuilder b, int white)
        {
            int dark = b.Paint(0x35403C), red = b.Paint(0xC9382E);
            b.Landmark(LIGHT_X, LIGHT_Z, 180f, 16f, 18f, () =>
            {
                b.Hall(0f, -1f, 3f, 14f, 6f, 8f, b.Windows(0xF4F0E4, 0x4A5A60), red);
                b.Round(0f, -1f, -3f, 16, white, true, 3.6f, 0f, 3f, 6f, 2.2f, 34f, 3.1f, 35f, 3.1f, 36f);
                foreach (float y in new[] { 12f, 20f, 28f })
                    b.Box(0f, y, -6f + (y - 12f) * 0.03f, 0.9f, 1.8f, 0.8f, dark, -1, 0f, false);
                b.Cylinder(0f, 35f, -3f, 1.5f, 3.4f, b.Paint(0xF2DC8A), 12, false);
                for (int i = 0; i < 8; i++)
                    b.Box(CityMath.Sin(i * 45f) * 1.6f, 35f, -3f + CityMath.Cos(i * 45f) * 1.6f, 0.14f, 3.4f, 0.14f, dark, -1, 0f, false);
                b.Round(0f, 38.4f, -3f, 12, dark, false, 2f, 0f, 1.2f, 1.2f, 0.2f, 1.8f, 0.1f, 4f);
            });
        }

        // The ball of blue and white bars on the square
        private static void Globe(CityBuilder b, int white)
        {
            int blue = b.Paint(0x3F7FB5);
            b.OnGround(24f, 8f, 0f, () =>
            {
                b.Cylinder(0f, -0.5f, 0f, 8f, 1f, b.Stone(0xD9CBAC), 24);
                const float R = 7f;
                V3 On(int i, int k)
                {
                    float up = k * 18f, turn = i * 30f + k * 15f;
                    return new V3(CityMath.Sin(turn) * CityMath.Cos(up) * R, 0.8f + CityMath.Sin(up) * R * 1.05f, CityMath.Cos(turn) * CityMath.Cos(up) * R);
                }
                for (int k = 0; k < 5; k++)
                    for (int i = 0; i < 12; i++)
                    {
                        b.Beam(On(i, k), On(i + 1, k), 0.22f, 0.22f, blue, k == 0);
                        if (k == 0 && i % 3 == 0)
                            continue;
                        b.Beam(On(i, k), On(i, k + 1), 0.22f, 0.22f, white, k < 2);
                        b.Beam(On(i + 1, k), On(i, k + 1), 0.22f, 0.22f, blue, false);
                    }
            });
            b.ReserveCircle(24f, 8f, 8.5f);
        }

        private static void Tram(CityBuilder b, float x, float z, float yaw, int white)
        {
            int red = b.Paint(0xC9302E), glass = b.Paint(0x35424C), dark = b.Paint(0x4A4E50);
            b.OnGround(x, z, yaw, () =>
            {
                for (int i = -1; i <= 1; i++)
                {
                    b.Box(0f, 0.5f, i * 9.6f, 2.5f, 2.6f, 9.2f, red, white);
                    b.Box(0f, 1.5f, i * 9.6f, 2.56f, 1.1f, 8.4f, glass, -1, 0f, false);
                    b.Box(0f, 0.1f, i * 9.6f, 2.1f, 0.5f, 7f, dark, -1, 0f, false);
                    b.Box(0f, 3.1f, i * 9.6f, 1.8f, 0.4f, 6f, dark, -1, 0f, false);
                }
                b.Box(0f, 0.6f, 0f, 2.2f, 2.4f, 28f, dark, -1, 0f, false);
                foreach (float end in new[] { -1f, 1f })
                    b.Taper(0f, 0.5f, end * 14.8f, 2.5f, 1.4f, 2.6f, 2.1f, 0.4f, white, -1, 0f, true, 0f, end * -0.4f);
            });
            b.MarkProp(x, z, 3f, 31f, yaw);
        }
    }
}

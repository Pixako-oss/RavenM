using System;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Rio de Janeiro between its rocks: Christ on the Corcovado, the Sugarloaf with its cable car, the beaches of Copacabana and
    /// Ipanema, a favela on a hill, and the old center with the arches of Lapa.
    /// </summary>
    public static class RioDeJaneiro
    {
        private const float CHRIST_X = -250f, CHRIST_Z = 58f, LOAF_X = 284f, LOAF_Z = -62f, URCA_X = 234f, URCA_Z = -54f, SLOPE_X = 42f, SLOPE_Z = -28f, LAKE_X = -150f, LAKE_Z = -92f, SAMBA = -96f;

        private static float Away(float x, float z, float cx, float cz) => (float)Math.Sqrt((x - cx) * (x - cx) + (z - cz) * (z - cz));

        // The line between the ocean and the beaches
        private static float South(float x) => x > -18f ? -240f + 36f * CityMath.Sin(CityMath.Clamp((x + 18f) / 216f, 0f, 1f) * 180f) : -240f + 10f * CityMath.Sin(CityMath.Clamp((x + 300f) / 282f, 0f, 1f) * 180f);

        private static float Box(float x, float z, float ax, float az, float bx, float bz) => Math.Min(Math.Min(x - ax, bx - x), Math.Min(z - az, bz - z));

        private static float Lake(float x, float z) => (float)Math.Sqrt((x - LAKE_X) * (x - LAKE_X) / (66f * 66f) + (z - LAKE_Z) * (z - LAKE_Z) / (36f * 36f));

        // Positive on land
        private static float Shore(float x, float z)
        {
            float land = Math.Min(z - South(x), 212f - x);
            land = Math.Min(land, Away(x, z, 212f, 12f) - 44f);
            land = Math.Max(land, Box(x, z, 150f, -124f, 264f, -34f));
            land = Math.Max(land, 46f - Away(x, z, LOAF_X, LOAF_Z));
            return Math.Max(land, Box(x, z, 190f, 218f, 272f, 262f));
        }

        private static float Beach(float x) => 1f - CityMath.Smooth(186f, 200f, x);

        private static float Christ(float x, float z) => 58f * (1f - CityMath.Smooth(11f, 96f, Away(x, z, CHRIST_X, CHRIST_Z)));

        private static float Slope(float x, float z) => 22f * (1f - CityMath.Smooth(12f, 86f, Away(x, z, SLOPE_X, SLOPE_Z)));

        private static float Rocks(float x, float z)
        {
            float loaf = Away(x, z, LOAF_X, LOAF_Z), urca = Away(x * 0.8f, z, URCA_X * 0.8f, URCA_Z), leme = Away(x, z, 196f, -196f), point = Away(x, z, -18f, -236f);
            float high = loaf < 36f ? 92f * (float)Math.Pow(1f - loaf * loaf / (36f * 36f), 0.55) : 0f;
            high = Math.Max(high, urca < 25f ? 30f * (float)Math.Pow(1f - urca * urca / (25f * 25f), 0.5) : 0f);
            high = Math.Max(high, leme < 30f ? 34f * (float)Math.Pow(1f - leme * leme / 900f, 0.6) : 0f);
            return Math.Max(high, point < 18f ? 9f * (float)Math.Pow(1f - point * point / 324f, 0.6) : 0f);
        }

        public static CityMap Build()
        {
            var b = new CityBuilder("rio_de_janeiro", "Rio de Janeiro", 1565);
            b.Grows(CityTree.Palm, CityTree.Palm, CityTree.Palm, CityTree.FanPalm);
            b.Grows(CityTree.Round, CityTree.Round, CityTree.Banyan, CityTree.Flame);
            b.Grows(CityTree.Bush, CityTree.Fern, CityTree.Banana, CityTree.Bush);
            b.Meadow = new CityMeadow { Height = 0.45f, Plants = new[] { CityTree.Fern, CityTree.Banana, CityTree.Bush }, Planted = 0.6f, Flowers = new[] { 0xE85A78, 0xF2C84B, 0xB56FC0 }, Blooming = 0.12f };
            int stone = b.Stone(0xC6BCA8), paving = b.Paving(0xC2BAAC), dark = b.Paving(0x57544F), asphalt = b.Asphalt, grass = b.Grass(0x6BA046, 0x558538), jungle = b.Grass(0x44813A, 0x356B30), rock = b.Dirt(0x877C70, 0x6E645A), sand = b.Sand(0xF0E2BE, 0xE2D0A4), bed = b.Sand(0xC4B48A, 0xAB9D78), white = b.Paint(0xF2EFE6);
            b.Landscape((x, z) =>
            {
                float shore = Shore(x, z), beach = Beach(x) * CityMath.Smooth(-120f, -150f, z);
                float slope = shore < 0f ? CityMath.Lerp(0f, -9f, CityMath.Smooth(0f, -56f, shore)) : 5f * CityMath.Clamp(shore / 34f, 0f, 1f);
                float land = CityMath.Lerp(CityMath.Lerp(-9f, 5f, CityMath.Smooth(-2.5f, 1.5f, shore)), slope, beach);
                land = Math.Max(land, shore > -6f ? 2f + Rocks(x, z) : land) + Christ(x, z) + Slope(x, z);
                land += 74f * CityMath.Smooth(-318f, -384f, x) * CityMath.Smooth(-120f, -40f, z) * CityMath.Fractal(x / 60f, z / 80f, 5, 3);
                return CityMath.Lerp(-3.5f, land, CityMath.Smooth(0.97f, 1.05f, Lake(x, z)));
            }, paving);
            bool InFlamengo(float x, float z) => x > 183f && z > 62f && z < 212f && Shore(x, z) > 3f;
            b.Cover(sand, (x, z, h) => z < -140f && Beach(x) > 0.5f && Shore(x, z) < 32f && Rocks(x, z) < 1f);
            b.Cover(bed, (x, z, h) => h < 0.2f);
            b.Cover(grass, (x, z, h) => InFlamengo(x, z) || Lake(x, z) > 1f && Lake(x, z) < 1.13f);
            b.Cover(jungle, (x, z, h) => Christ(x, z) > 1.5f || x < -322f && z > -110f || Rocks(x, z) > 5f && Rocks(x, z) < 26f);
            b.Cover(rock, (x, z, h) => Rocks(x, z) > 1f && (Rocks(x, z) >= 14f || Away(x, z, -18f, -236f) < 20f) || Christ(x, z) > 20f && CityMath.Fractal(x / 15f, z / 15f, 9, 3) > 0.6f);
            // The famous black and white waves next to the beach
            b.Cover(dark, (x, z, h) => z < -130f && x > -310f && x < 180f && Shore(x, z) > 33f && Shore(x, z) < 42f && CityMath.Sin(x * 24f) * 1.7f > (Shore(x, z) - 37.5f) % 3f - 0.4f && CityMath.Sin(x * 24f) * 1.7f < (Shore(x, z) - 37.5f) % 3f + 1.4f);
            b.Wild = (x, z) => Christ(x, z) > 2f || Rocks(x, z) > 2f;
            b.NoHouses = (x, z) => z < -140f && Shore(x, z) < 52f || Shore(x, z) < 14f || Christ(x, z) > 1f || Rocks(x, z) > 0.5f || Lake(x, z) < 1.16f || x > 176f || x < -322f && z > -110f || Math.Abs(x - SAMBA) < 30f && z > 176f && z < 290f || Away(x, z, -222f, 236f) < 60f || Math.Abs(z - 96f) < 8f && x > -24f && x < 124f;

            string[] signs = { "SUCO", "ACAI", "SAMBA", "CHURRASCO", "HOTEL", "BAR", "PADARIA", "PRAIA", "CAFE", "LIVROS", "PASTEL", "FUTEBOL" };
            int[] shops = { b.Shops(0x3F5A4A, 0xF2C84B), b.Shops(0xD3C7AE, 0x2F8A5A), b.Shops(0x4A3A34, 0xE8604A), b.Shops(0x2F5E7A, 0xF0EBDF) };
            int[] flat = { b.Concrete(0xBDB6A8), b.Paint(0xA9A296) };
            var favela = new CityStyle
            {
                Walls = new[] { b.Brick(0xB0694A, 0xC9B49A), b.Plaster(0xE9A04A), b.Plaster(0x5FA8C4), b.Plaster(0xE8C95A), b.Plaster(0xD9685A), b.Plaster(0x7FB86A), b.Brick(0xA65F42, 0xC4AE94), b.Plaster(0xE3A9B8), b.Plaster(0xF0E6D2) }, Shops = shops, Signs = signs, Roofs = new[] { b.Corrugated(0x9A958A), b.Concrete(0xB0A99C), b.Corrugated(0x8A6A54) }, Trim = b.Concrete(0xBDB6A8),
                Accents = new[] { white, b.Paint(0x3F7A9A), b.Paint(0x8A4A34) }, Inside = b.Plaster(0xE9DDC4), Window = CityWindow.Sills, MinFloors = 1, MaxFloors = 4, MinWidth = 8f, MaxWidth = 11f, MinDepth = 8f, MaxDepth = 9f, Sidewalk = 3f, Behind = 0.9f, Alleys = 0.12f, Tanks = 0.4f, Coolers = 0.15f,
            };
            var beach_ = new CityStyle
            {
                Walls = new[] { b.Plaster(0xF0E8DA), b.Plaster(0xE0D2BC), b.Windows(0xE6DECC), b.Plaster(0xD3DDDC), b.Glass(0x7FA8B0, 0xE0E0DA) }, Shops = shops, Signs = signs, Roofs = flat, Trim = white, Accents = new[] { white, b.Paint(0x7FA0A4) }, Inside = b.Plaster(0xF0E8D6),
                Window = CityWindow.Balconies, MinFloors = 7, MaxFloors = 13, MinWidth = 14f, MaxWidth = 20f, Sidewalk = 5f, Behind = 0.6f, Coolers = 0.4f, Tables = 0.4f,
            };
            var town = new CityStyle
            {
                Walls = new[] { b.Plaster(0xE9D9B4), b.Plaster(0xE3B58C), b.Plaster(0xBFD0C4), b.Plaster(0xF0E6D2), b.Plaster(0xD99A86), b.Plaster(0xC9C6DA) }, Shops = shops, Signs = signs, Roof = CityRoof.Gable, Roofs = new[] { b.RoofTiles(0xB5603F), b.RoofTiles(0xA35338) }, Trim = white,
                Accents = new[] { b.Paint(0x3F6A58), b.Paint(0x8A4A34), white }, Inside = b.Plaster(0xF0E8D6), Window = CityWindow.French, MinFloors = 2, MaxFloors = 5, MinWidth = 11f, MaxWidth = 17f, Sidewalk = 4.5f, Behind = 0.8f, Alleys = 0.25f, Tables = 0.4f, Others = new[] { beach_ }, Mix = 0.3f,
            };
            var center = new CityStyle
            {
                Walls = new[] { b.Glass(0x54717F), b.Windows(0xD3CAB6), b.Glass(0x8AA8B2), b.Windows(0xB5A994), b.Glass(0x41545E) }, Shops = shops, Signs = signs, Roofs = flat, Trim = b.Paint(0xD3CEC2), Inside = b.Plaster(0xE0DCD0), Window = CityWindow.Lines,
                MinFloors = 8, MaxFloors = 18, MinWidth = 16f, MaxWidth = 22f, Sidewalk = 5f, Behind = 0.5f, Others = new[] { town }, Mix = 0.42f,
            };
            b.Horizon(jungle, town, 0.06f);
            b.NoDistantHouses = (x, z) => z < 120f || x > 180f;

            CityRoad Way(float width, CityStyle style, params float[] spots) => b.Road(width, style, asphalt, paving, spots);
            // The beaches
            var atlantica = Way(16f, beach_, -46f, -184f, -8f, -182f, 40f, -164f, 90f, -154f, 140f, -164f, 178f, -184f);
            var ipanema = Way(16f, beach_, -340f, -190f, -250f, -186f, -150f, -181f, -46f, -184f);
            Way(13f, beach_, -66f, -128f, -30f, -138f, 10f, -128f, 90f, -112f, 168f, -126f);
            foreach (float x in new[] { 40f, 90f, 134f })
                Way(13f, beach_, x, x == 90f ? -154f : x < 90f ? -164f : -163f, x, x == 90f ? -112f : x < 90f ? -122f : -119f);
            Way(13f, null, 178f, -184f, 170f, -156f, 168f, -126f);
            // Around the lake
            var ring = new float[34];
            for (int i = 0; i <= 16; i++)
            {
                ring[i * 2] = LAKE_X + CityMath.Sin(i * 22.5f) * 84f;
                ring[i * 2 + 1] = LAKE_Z + CityMath.Cos(i * 22.5f) * 52f;
            }
            Way(13f, town, ring);
            foreach (float x in new[] { -210f, -150f, -92f })
                Way(13f, beach_, x, x == -150f ? -181f : -183f, x, x == -150f ? -144f : x < -150f ? -129f : -130f);
            Way(13f, town, -234f, -92f, -290f, -104f, -300f, -188f);
            // The favela climbs in a spiral
            var climb = new float[52];
            for (int i = 0; i < 26; i++)
            {
                float t = i / 25f, angle = 20f + 640f * t, radius = CityMath.Lerp(82f, 12f, t);
                climb[i * 2] = SLOPE_X + CityMath.Sin(angle) * radius;
                climb[i * 2 + 1] = SLOPE_Z + CityMath.Cos(angle) * radius;
            }
            b.Road(6f, favela, b.Cobbles(0x8C867C), paving, climb);
            b.RoundPlaza(SLOPE_X, SLOPE_Z, 10f, paving);
            // Botafogo and the bay
            var bay = Way(16f, town, 168f, -126f, 160f, -80f, 146f, -24f, 146f, 22f, 158f, 66f, 170f, 110f, 172f, 170f, 172f, 225f, 170f, 280f, 168f, 344f);
            Way(13f, null, 160f, -80f, 210f, -92f, 236f, -98f);
            Way(13f, town, 158f, 66f, 80f, 66f, 20f, 66f, -40f, 66f);
            Way(13f, town, -150f, -40f, -124f, -6f, -84f, 34f, -40f, 66f);
            Way(13f, town, -46f, -134f, -52f, -60f, -62f, 6f, -60f, 52f);
            // The center
            foreach (float z in new[] { 125f, 170f, 225f, 280f })
                Way(14f, center, z == 125f ? -40f : -160f, z, z == 125f ? 170f : 172f, z);
            foreach (float x in new[] { -40f, 20f, 80f, 128f })
                Way(13f, center, x, x == 128f ? 125f : 66f, x, 344f);
            Way(13f, town, -40f, 66f, -90f, 84f, -160f, 140f, -162f, 170f, -162f, 225f, -160f, 280f, -158f, 344f);
            Way(13f, town, -160f, 170f, -222f, 164f, -292f, 170f, -294f, 236f, -290f, 306f, -222f, 310f, -159f, 306f);
            Way(13f, town, -340f, 172f, -292f, 170f);
            b.Road(12f, null, b.Concrete(0xC9C4B8), paving, SAMBA, 170f, SAMBA, 280f);
            // Up to Christ
            var spiral = new float[60];
            for (int i = 0; i < 30; i++)
            {
                float t = i / 29f, angle = 122f - 600f * t, radius = CityMath.Lerp(98f, 13f, (float)Math.Pow(t, 0.9));
                spiral[i * 2] = CHRIST_X + CityMath.Sin(angle) * radius;
                spiral[i * 2 + 1] = CHRIST_Z + CityMath.Cos(angle) * radius;
            }
            b.Road(8f, null, asphalt, -1, spiral);
            Way(12f, null, -124f, -6f, -148f, 0f, CHRIST_X + CityMath.Sin(122f) * 98f, CHRIST_Z + CityMath.Cos(122f) * 98f);
            b.RoundPlaza(CHRIST_X, CHRIST_Z, 16f, paving);

            b.Quay(stone, 5f, 213f, 56f, 213f, 218f);
            b.Quay(stone, 5f, 190f, 217f, 273f, 217f, 273f, 263f, 190f, 263f);
            b.Quay(stone, 5f, 213f, 263f, 213f, 384f);
            b.CoastRamp(163f, 10f, 184f, 10f, stone);
            b.CoastRamp(205f, 190f, 226f, 190f, stone, CityVehicleType.AttackBoat);
            b.CoastRamp(222f, -117f, 222f, -138f, stone, CityVehicleType.AttackBoat);
            b.CoastRamp(64f, -190f, 64f, -224f, stone);
            b.CoastRamp(-232f, -214f, -232f, -248f, stone);
            b.CoastRamp(LAKE_X + 30f, LAKE_Z + 42f, LAKE_X + 26f, LAKE_Z + 22f, stone);

            int stadium = b.Point("Maracana", -162f, 232f, 0, 13f, 18f, 90f);
            int christ = b.Point("Corcovado", CHRIST_X + 3f, CHRIST_Z, -1, 9f, 18f);
            int samba = b.Point("Sambadrome", SAMBA, 200f, -1, 9f);
            int center_ = b.Point("Centro", 80f, 225f, -1, 11f);
            int museum = b.Point("Praca Maua", 182f, 240f, -1, 11f);
            int lapa = b.Point("Lapa", 50f, 82f, -1, 9f);
            int laranjeiras = b.Point("Laranjeiras", -62f, 18f, -1, 10f);
            int slope = b.Point("Favela", SLOPE_X, SLOPE_Z, -1, 9f, 16f);
            int lake = b.Point("Lagoa", -150f, -148f, -1, 10f);
            int ipa = b.Point("Ipanema", -250f, -186f, -1, 11f);
            int copa = b.Point("Copacabana", 90f, -156f, -1, 12f);
            int botafogo = b.Point("Botafogo", 142f, 22f, -1, 8f);
            int loaf = b.Point("Sugarloaf", 196f, -90f, 1, 13f, 18f, 90f);
            b.Link(stadium, samba, stadium, christ, samba, center_, samba, laranjeiras, center_, museum, center_, lapa, museum, lapa, lapa, laranjeiras, lapa, botafogo, christ, lake, christ, laranjeiras, laranjeiras, lake, laranjeiras, slope, slope, copa, slope, botafogo, lake, ipa, lake, copa, ipa, copa, copa, loaf, botafogo, loaf);
            b.LinkByWater(museum, botafogo, museum, loaf, copa, ipa);

            Redeemer(b, CHRIST_X - 7f, CHRIST_Z);
            CableCars(b);
            Arches(b, white);
            Cathedral(b, 50f, 148f);
            Samba(b, white);
            b.Stadium(-222f, 236f, 90f, 100f, 86f, b.Paint(0xE9C23C), b.Concrete(0xCFCABE), grass);
            MuseumOfTomorrow(b, 234f, 240f);
            Palace(b, 60f, -128f, white);
            b.Church(128f + 21f, 252f, 90f, 15f, 20f, b.Stone(0xD3C9B4), white, b.Paint(0x8FA8A0), b.Paint(0xD9A93A));
            b.Skyscraper(104f, 148f, 22f, 20f, 92f, b.Glass(0x54717F), white, 2);
            b.Skyscraper(50f, 252f, 24f, 22f, 108f, b.Windows(0xD3CAB6), white, 1);
            Steps(b);
            b.Market(-128f, -158f, 90f, 1, 2, 0xF2C84B, 0x2F8A5A, 0xE8604A);
            b.Market(-10f, 50f, 0f, 1, 4, 0xF2C84B, 0x2F8A5A, 0xE8604A, 0x3E6FC4);
            BeachThings(b, white);
            b.Ship(256f, 150f, 10f, 60f, 0xF0EDE4, false);
            b.Ship(310f, 300f, 60f, 96f, 0x7A2E2A, true);
            foreach (var spot in new[] { new V3(236f, 20f, 40f), new V3(226f, -6f, 200f), new V3(250f, 40f, 80f), new V3(232f, 110f, 300f), new V3(40f, -290f, 160f), new V3(-120f, -300f, 120f), new V3(-178f, -90f, 60f) })
                b.SailBoat(spot.X, spot.Y, spot.Z, b.Random.Pick(0xF1ECE0, 0xF2C84B, 0x2F8A5A));

            b.Vehicles(stadium, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(loaf, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(center_, CityVehicleType.Tank);
            b.Vehicles(museum, CityVehicleType.Apc);
            b.Vehicles(laranjeiras, CityVehicleType.Jeep);
            b.Vehicles(lake, CityVehicleType.Apc);
            b.Vehicles(ipa, CityVehicleType.ArmedJeep);
            b.Vehicles(copa, CityVehicleType.Tank);
            b.Vehicles(botafogo, CityVehicleType.Quad);
            b.Vehicles(samba, CityVehicleType.Quad);
            b.VehicleAt(CityVehicleType.TransportHelicopter, -270f, 290f, 90f);
            b.VehicleAt(CityVehicleType.TransportHelicopter, 198f, 140f, 270f);
            b.Turret(CityTurretType.AntiAir, CHRIST_X + 10f, CHRIST_Z + 9f, 90f);
            b.Turret(CityTurretType.MachineGun, CHRIST_X + 11f, CHRIST_Z - 8f, 120f);
            b.Turret(CityTurretType.MachineGun, SLOPE_X + 7f, SLOPE_Z - 5f, 160f);
            b.Turret(CityTurretType.AntiTank, 104f, -172f, 270f);
            b.Turret(CityTurretType.AntiTank, 172f, -66f, 320f);
            b.Turret(CityTurretType.MachineGun, 190f, 258f, 90f);
            b.Turret(CityTurretType.AntiAir, 228f, -108f, 0f);
            b.Turret(CityTurretType.AntiTank, -146f, 212f, 90f);
            b.Metro(36f, 110f, 90f, "METRO");
            b.Metro(112f, -140f, 0f, "METRO");

            b.Avenue(atlantica, CityTree.Palm, 13f, 3f, 1.1f);
            b.Avenue(ipanema, CityTree.Palm, 14f, 3f, 1.1f);
            b.Avenue(bay, CityTree.Palm, 20f, 3f, 1f);
            b.Bus(-20f, 172f, 90f, 0x3E6FC4);
            b.Bus(120f, 223f, 90f, 0xE9C23C);
            b.Life(grass, CityTree.Round, 0.24f, new[] { 0xF2C84B, 0xF2C84B, 0xE4E6E6, 0xB9BEC2, 0x26282B, 0xC23B30, 0x3E6FC4 }, b.FoodCart, b.Kiosk, b.Planter, b.Bicycles);
            b.Scatter(40, 198f, 140f, 80f, 8f, (x, z) => b.Tree(b.Random.Chance(0.6f) ? CityTree.Palm : CityTree.Round, x, z, 1f), InFlamengo);
            b.Scatter(360, CHRIST_X, CHRIST_Z, 100f, 5f, (x, z) => b.Tree(CityTree.Round, x, z, 1f), (x, z) => Christ(x, z) > 2f && Christ(x, z) < 52f);
            b.Scatter(50, URCA_X, URCA_Z, 50f, 5f, (x, z) => b.Tree(CityTree.Round, x, z, 0.9f), (x, z) => Rocks(x, z) > 3f && Rocks(x, z) < 26f && x < 262f);
            b.Scatter(50, LAKE_X, LAKE_Z, 90f, 9f, (x, z) => b.Tree(CityTree.Palm, x, z, 1f), (x, z) => Lake(x, z) > 1.06f && Lake(x, z) < 1.14f);

            b.Map.Radius = 326f;
            b.Map.Sky = new CitySky { Sun = 0xFFF1D6, SunPitch = 44f, SunYaw = 200f, Sky = 0x6FB2E4, Fog = 0xD0E0E8, FogDensity = 0.001f };
            b.Map.Eye = new V3(-284f, 98f, 84f);
            b.Map.Target = new V3(-90f, 42f, -44f);
            return b.Finish();
        }

        /// <summary>
        /// Christ with his arms open, looking at the bay
        /// </summary>
        private static void Redeemer(CityBuilder b, float x, float z)
        {
            int body = b.Concrete(0xDCD8CC), fold = b.Paint(0xC6C2B6), stone = b.Stone(0x8E8A82);
            b.OnGround(x, z, 270f, () =>
            {
                b.Box(0f, -2f, 0f, 9f, 4f, 9f, stone);
                b.Taper(0f, 2f, 0f, 6.4f, 6.4f, 6f, 5f, 5f, stone);
                // The robe
                b.Taper(0f, 8f, 0f, 4.6f, 3.8f, 15f, 4f, 3f, body);
                b.Taper(0f, 23f, 0f, 4.2f, 3.1f, 5.4f, 5.2f, 2.8f, body);
                for (int i = -2; i <= 2; i++)
                    b.Beam(new V3(i * 0.85f, 8.2f, -2f), new V3(i * 0.62f, 24f, -1.6f), 0.36f, 0.3f, fold, false);
                b.Beam(new V3(-1.9f, 27.6f, -1.5f), new V3(1.6f, 17f, -1.9f), 0.5f, 0.4f, fold, false);
                foreach (float side in new[] { -1f, 1f })
                {
                    // Sleeves hang from the arms
                    b.Beam(new V3(side * 2f, 26.9f, 0f), new V3(side * 10.4f, 26.7f, -0.2f), 1.9f, 2f, body);
                    b.Panel(new V3(side * 2f, 21.5f, -0.3f), new V3(side * 2f, 26.6f, -0.3f), new V3(side * 9.8f, 26.6f, -0.3f), new V3(side * 9.4f, 24.2f, -0.3f), body);
                    b.Panel(new V3(side * 9.4f, 24.2f, -0.3f), new V3(side * 9.8f, 26.6f, -0.3f), new V3(side * 2f, 26.6f, -0.3f), new V3(side * 2f, 21.5f, -0.3f), body);
                    b.Box(side * 9.1f, 24.2f, -0.1f, 1.5f, 2.6f, 1.5f, body, -1, 0f, false);
                    b.Box(side * 11.2f, 26.4f, -0.3f, 2f, 0.6f, 1.1f, fold, -1, 0f, false);
                }
                b.Cylinder(0f, 28.2f, 0f, 0.8f, 1f, body, 10, false);
                b.Round(0f, 29f, -0.1f, 12, body, false, 0.7f, 0f, 1.25f, 0.9f, 1.3f, 2f, 0.9f, 3f, 0f, 3.4f);
                b.Box(0f, 28.6f, 0.5f, 2.3f, 2.8f, 1.2f, fold, -1, 0f, false);
                b.Box(0f, 28.9f, -1f, 1.1f, 1.2f, 0.6f, fold, -1, 0f, false);
            });
            b.Reserve(x, z, 11f, 11f);
        }

        private static void CableCars(CityBuilder b)
        {
            int steel = b.Paint(0x8E9AA0), pane = b.Paint(0x36424A), red = b.Paint(0xE0A02E), concrete = b.Concrete(0xCFC9BC), glass = b.Glass(0x8FB0BC);
            float low = b.Height(178f, -62f), middle = b.Height(URCA_X, URCA_Z), top = b.Height(LOAF_X, LOAF_Z);
            V3 first = new V3(178f, low + 8f, -62f), second = new V3(URCA_X, middle + 5f, URCA_Z), third = new V3(LOAF_X - 4f, top + 4f, LOAF_Z);
            b.Landmark(180f, -60f, 270f, 13f, 12f, () => { b.Hall(0f, -1f, 0f, 12f, 6f, 11f, glass, concrete); b.Box(0f, 5f, 0f, 1.4f, 4f, 1.4f, steel); b.Box(0f, 9f, 0f, 14f, 0.5f, 13f, concrete); });
            foreach (var spot in new[] { second, third })
                b.At(spot.X, spot.Y, spot.Z, 90f, () =>
                {
                    b.Box(0f, -10f, 0f, 11f, 9f, 9f, concrete);
                    b.Box(0f, -1f, 2f, 9f, 3.4f, 4f, glass);
                    b.Box(0f, 2.4f, 0f, 12f, 0.5f, 10f, concrete);
                    foreach (float side in new[] { -5.4f, 5.4f })
                        b.Box(side, -1f, -4.4f, 0.2f, 1.1f, 0.2f, steel, -1, 0f, false);
                    b.Box(0f, 0f, -4.4f, 11f, 0.12f, 0.12f, steel, -1, 0f, false);
                });
            void Line(V3 from, V3 to, float at)
            {
                foreach (float side in new[] { -1.6f, 1.6f })
                {
                    V3 last = from + new V3(0f, 0f, side);
                    for (int i = 1; i <= 8; i++)
                    {
                        float t = i / 8f;
                        V3 next = V3.Lerp(from, to, t) + new V3(0f, -5f * 4f * t * (1f - t), side);
                        b.Beam(last, next, 0.12f, 0.12f, pane, false);
                        last = next;
                    }
                }
                V3 car = V3.Lerp(from, to, at) + new V3(0f, -5f * 4f * at * (1f - at), 1.6f);
                b.At(car.X, car.Y - 5f, car.Z, 90f, () =>
                {
                    b.Box(0f, 0f, 0f, 2.6f, 2.8f, 4.6f, red);
                    b.Box(0f, 1f, 0f, 2.66f, 1.3f, 4.66f, pane, -1, 0f, false);
                    b.Box(0f, 2.8f, 0f, 0.25f, 2.3f, 0.25f, steel, -1, 0f, false);
                });
            }
            Line(first, second, 0.45f);
            Line(second, third, 0.5f);
        }

        /// <summary>
        /// The white aqueduct with two rows of arches. The yellow tram goes over it.
        /// </summary>
        private static void Arches(CityBuilder b, int white)
        {
            const float Z = 96f;
            int yellow = b.Paint(0xE9B93A), blue = b.Paint(0x2F5E8A), dark = b.Paint(0x35302C), wall = b.Plaster(0xF0ECE0);
            // Where the pillars stand. The wide gaps are for the streets.
            float[] pillars = { -14f, -3f, 8f, 32f, 43f, 54f, 68f, 92f, 103f, 114f };
            float low = b.Height(50f, Z);
            b.At(0f, low, Z, 0f, () =>
            {
                for (int i = 0; i < pillars.Length; i++)
                {
                    b.Box(pillars[i], -1.5f, 0f, 3f, 17f, 4.2f, wall);
                    b.Box(pillars[i], 7f, 0f, 3.5f, 0.6f, 4.8f, white, -1, 0f, false);
                    if (i + 1 == pillars.Length)
                        continue;
                    float middle = (pillars[i] + pillars[i + 1]) / 2f, half = (pillars[i + 1] - pillars[i]) / 2f - 1.5f;
                    bool isWide = half > 7f;
                    foreach (float face in new[] { -2f, 2f })
                    {
                        b.Arch(middle, 15.5f - Math.Min(half, 4.5f) - 1f, face * 0.94f, half, Math.Min(half, 4.5f), 1f, 0.5f, wall, 0f, 14, false);
                        if (!isWide)
                            b.Arch(middle, 7f - half * 0.8f, face * 0.94f, half, half * 0.8f, 0.9f, 0.5f, wall, 0f, 12, false);
                    }
                    if (!isWide)
                        b.Box(middle, 7f, 0f, half * 2f, 0.9f, 4f, wall);
                }
                b.Box(50f, 15.4f, 0f, 131f, 1.6f, 4.4f, wall);
                foreach (float side in new[] { -2.1f, 2.1f })
                    b.Box(50f, 17f, side, 131f, 0.8f, 0.3f, white);
                foreach (float side in new[] { -0.6f, 0.6f })
                    b.Box(50f, 17f, side, 131f, 0.1f, 0.1f, dark, -1, 0f, false);
                b.Box(50f, 17.4f, 0f, 9f, 1f, 2.2f, yellow);
                b.Box(50f, 17.1f, 0f, 9f, 0.35f, 2.24f, blue, -1, 0f, false);
                for (int i = -4; i <= 4; i++)
                    foreach (float side in new[] { -1f, 1f })
                        b.Box(50f + i * 1.08f, 18.4f, side, 0.12f, 1.6f, 0.12f, yellow, -1, 0f, false);
                b.Box(50f, 20f, 0f, 9.6f, 0.3f, 2.6f, yellow);
            });
            foreach (float x in pillars)
                b.Reserve(x, Z, 4f, 5f);
        }

        /// <summary>
        /// The new cathedral is a cone with four long windows
        /// </summary>
        private static void Cathedral(CityBuilder b, float x, float z)
        {
            int wall = b.Concrete(0xB5AEA0), rib = b.Concrete(0x9A9488);
            int[] glass = { b.Paint(0xC23B30), b.Paint(0x2F6BB5), b.Paint(0xE9B93A), b.Paint(0x3F9A5C) };
            b.Landmark(x, z, 0f, 35f, 31f, () =>
            {
                const int STEPS = 14, SIDES = 24;
                float Radius(float t) => CityMath.Lerp(15.4f, 6.4f, (float)Math.Pow(t, 0.85));
                for (int step = 0; step < STEPS; step++)
                {
                    float y = step * 2.8f, r = Radius(step / (float)STEPS), next = Radius((step + 1f) / STEPS);
                    for (int i = 0; i < SIDES; i++)
                    {
                        float a = i * 15f + 7.5f;
                        bool isWindow = i % 6 == 5;
                        if (isWindow && step == 0)
                            continue;
                        b.At(0f, y, 0f, a, () =>
                        {
                            float wide = r * 0.2633f + 0.05f;
                            b.Taper(0f, 0f, -r + 0.4f, wide, 0.8f, 2.8f, next * 0.2633f + 0.05f, 0.8f, isWindow ? glass[i / 6] : wall, -1, 0f, true, 0f, r - next);
                            if (!isWindow)
                                b.Box(0f, 0.5f, -r - 0.05f, wide * 0.7f, 1.5f, 0.2f, rib, -1, 0f, false);
                        });
                    }
                }
                b.Cylinder(0f, STEPS * 2.8f, 0f, 6.9f, 0.9f, rib, 24);
                b.Cross(0f, STEPS * 2.8f + 0.9f, 0f, 4f, rib);
                b.Box(0f, 0f, 6f, 5f, 0.5f, 3f, rib);
                foreach (float side in new[] { -3.4f, 3.4f })
                    foreach (float row in new[] { -6f, -3f, 0f, 3f })
                        b.Box(side, 0f, row, 4f, 0.8f, 0.7f, b.Planks(0x7A5638));
            });
        }

        /// <summary>
        /// The street for the carnival, with seats on both sides and its arch
        /// </summary>
        private static void Samba(CityBuilder b, int white)
        {
            int concrete = b.Concrete(0xD0CABC);
            int[] colors = { b.Paint(0xE9B93A), b.Paint(0x2F8A5A), b.Paint(0xD9485A), b.Paint(0x3E6FC4) };
            foreach (float side in new[] { -1f, 1f })
                for (int i = 0; i < 3; i++)
                {
                    float z = 196f + i * 28f;
                    if (i == 1)
                        z = 240f;
                    if (i == 2)
                        z = 264f;
                    float length = i == 0 ? 30f : 18f;
                    if (i == 0)
                        z = 194f;
                    b.Landmark(SAMBA + side * 17f, z, side > 0f ? 90f : 270f, length, 13f, () =>
                    {
                        for (int row = 0; row < 7; row++)
                        {
                            b.Box(0f, row == 0 ? -1f : row * 1.05f - 0.6f, -5.4f + row * 1.7f, length, row == 0 ? 1.5f : 1.1f, 1.75f, concrete);
                            b.Box(0f, row * 1.05f + 0.5f, -5f + row * 1.7f, length * 0.96f, 0.14f, 0.6f, colors[(row + i) % 4], -1, 0f, false);
                        }
                        b.Box(0f, -1f, 5.9f, length, 8.4f, 1f, concrete);
                        foreach (float end in new[] { -0.46f, 0.46f })
                            b.Beam(new V3(end * length, 7f, 6f), new V3(end * length, 12f, -3f), 0.4f, 0.5f, white, false);
                        b.Beam(new V3(0f, 7f, 6f), new V3(0f, 12f, -3f), 0.4f, 0.5f, white, false);
                    });
                }
            b.At(SAMBA, b.Height(SAMBA, 274f), 274f, 0f, () =>
            {
                foreach (float side in new[] { -1f, 1f })
                {
                    V3 last = new V3(side * 13f, -1f, 0f);
                    for (int i = 1; i <= 8; i++)
                    {
                        float t = i / 8f;
                        var next = new V3(side * (13f - 13f * t * t) * 1f, -1f + 21f * CityMath.Sin(t * 90f) - (t > 0.8f ? (t - 0.8f) * 30f : 0f), 0f);
                        b.Beam(last, next, 1.8f, 1.6f - t * 0.6f, white);
                        last = next;
                    }
                }
            });
            foreach (float side in new[] { -13f, 13f })
                b.Reserve(SAMBA + side, 274f, 3f, 3f);
        }

        /// <summary>
        /// The long white museum that reaches out over the water
        /// </summary>
        private static void MuseumOfTomorrow(CityBuilder b, float x, float z)
        {
            int white = b.Paint(0xF0F0EC), glass = b.Glass(0x8FB0BC, 0xE6EAEA), wing = b.Paint(0xD9DEE0), pool = b.Paint(0x6FA9BE);
            b.Landmark(x, z, 90f, 27f, 66f, () =>
            {
                b.Hall(0f, -1f, 2f, 15f, 8f, 46f, glass, white);
                const int PARTS = 12;
                for (int i = 0; i < PARTS; i++)
                {
                    float a = -32f + 64f * i / PARTS, c = a + 64f / PARTS;
                    float High(float at) => 8.4f + 6.4f * Math.Abs(at) / 32f;
                    float Wide(float at) => 9f - 5f * (at / 32f) * (at / 32f);
                    foreach (float side in new[] { -1f, 1f })
                    {
                        V3 A = new V3(0f, High(a) + 1.6f, a), C = new V3(0f, High(c) + 1.6f, c), D = new V3(side * Wide(c), High(c) - 1f, c), E = new V3(side * Wide(a), High(a) - 1f, a), F = new V3(0f, High(a) - 0.6f, a), G = new V3(0f, High(c) - 0.6f, c);
                        if (side > 0f) { b.Panel(A, C, D, E, white); b.Panel(F, E, D, G, wing); }
                        else { b.Panel(A, E, D, C, white); b.Panel(F, G, D, E, wing); }
                        // Spines that follow the sun
                        if (i > 0 && i < PARTS - 1)
                            b.Beam(new V3(side * 2f, High(a) + 1.4f, a), new V3(side * 10.4f, High(a) + 2.6f, a + 1.4f), 1.7f, 0.2f, wing, false);
                    }
                    b.Solid(0f, High((a + c) / 2f) - 0.6f, (a + c) / 2f, 9f, 1.8f, c - a);
                }
                foreach (float end in new[] { -26f, 28f })
                    foreach (float side in new[] { -1f, 1f })
                        b.Beam(new V3(side * 4f, -1f, end), new V3(side * 2.4f, 12f, end), 0.9f, 0.9f, white);
                foreach (float side in new[] { -11f, 11f })
                    b.Box(side, -0.3f, 2f, 4f, 0.5f, 44f, pool);
            });
        }

        /// <summary>
        /// The old white hotel of Copacabana
        /// </summary>
        private static void Palace(CityBuilder b, float x, float z, int white)
        {
            int wall = b.Windows(0xF2EDE0, 0x6F8088), trim = b.Paint(0xFAF6EA), roof = b.Concrete(0xC9C2B4);
            b.Landmark(x, z, 0f, 42f, 20f, () =>
            {
                b.Hall(0f, -1f, 1f, 20f, 29f, 16f, wall, roof);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Hall(side * 15f, -1f, 1f, 9.8f, 25f, 15f, wall, roof);
                    b.Slab(side * 15f, 22.4f, -6.5f, 10.4f, 0.9f, 0.7f, trim, false);
                }
                b.Slab(0f, 26.4f, -7f, 20.6f, 1f, 0.8f, trim, false);
                b.Slab(0f, 5f, -7f, 20.6f, 0.6f, 0.6f, trim, false);
                foreach (float along in new[] { -8f, -4f, 4f, 8f })
                    b.Slab(along, 5.6f, -7f, 0.7f, 20f, 0.5f, trim);
                b.Box(0f, 4.2f, -8.6f, 9f, 0.4f, 3.4f, trim);
                b.Box(0f, 28f, -5.4f, 7f, 2f, 0.6f, trim);
                b.Cylinder(0f, 30f, -5.4f, 0.1f, 4f, white, 6, false);
            });
        }

        /// <summary>
        /// Stairs with tiles in all colors, from Lapa towards the favela
        /// </summary>
        private static void Steps(CityBuilder b)
        {
            int[] tiles = { b.Paint(0xC9302A), b.Paint(0xE9B93A), b.Paint(0x2F8A5A), b.Paint(0x3E6FC4), b.Paint(0xC9302A) };
            b.KeepClear(50f, 50f, 9f, 18f);
            for (int i = 0; i < 15; i++)
            {
                float z = 57f - i * 1.1f;
                b.OnGround(50f, z, 0f, () =>
                {
                    for (int part = 0; part < 6; part++)
                        b.Box(-2.5f + part, -0.5f, 0f, 1f, 0.68f, 1.1f, tiles[(part * 2 + i) % 5]);
                    foreach (float side in new[] { -3.5f, 3.5f })
                        b.Box(side, -0.8f, 0f, 1f, 1.7f, 1.12f, tiles[0]);
                });
            }
        }

        private static void BeachThings(CityBuilder b, int white)
        {
            int[] cloths = { b.Paint(0xF2C84B), b.Paint(0x2F8A5A), b.Paint(0xE8604A), b.Paint(0x3E6FC4) };
            b.Scatter(90, -60f, -204f, 260f, 7f, (x, z) => b.OnGround(x, z, b.Random.Range(0f, 360f), () =>
            {
                int cloth = b.Random.Pick(cloths);
                b.Cylinder(0f, -0.2f, 0f, 0.06f, 2.5f, white, 6, false);
                b.Round(0f, 2f, 0f, 8, cloth, false, 1.7f, 0f, 1.1f, 0.4f, 0f, 0.65f);
                b.Box(1.2f, 0f, 0f, 0.8f, 0.1f, 1.9f, b.Random.Pick(cloths), -1, 0f, false);
            }), (x, z) => z < -150f && x < 180f && b.Height(x, z) > 0.8f && b.Height(x, z) < 4f && Rocks(x, z) < 0.5f);
            // Goals, and nets for volleyball
            foreach (float x in new[] { -270f, -110f, 30f, 146f })
            {
                float z = South(x) + 20f;
                b.OnGround(x, z, 0f, () =>
                {
                    foreach (float side in new[] { -4.5f, 4.5f })
                        b.Box(side, -0.5f, 0f, 0.14f, 3f, 0.14f, white);
                    b.Box(0f, 1.5f, 0f, 9f, 0.08f, 0.05f, white, -1, 0f, false);
                    b.Box(0f, 2.3f, 0f, 9f, 0.1f, 0.05f, white, -1, 0f, false);
                    for (float along = -4f; along <= 4f; along += 0.8f)
                        b.Box(along, 1.5f, 0f, 0.04f, 0.85f, 0.03f, white, -1, 0f, false);
                });
                b.Reserve(x, z, 11f, 9f);
            }
        }
    }
}

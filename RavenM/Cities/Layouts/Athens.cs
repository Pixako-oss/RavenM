using System;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Athens under the rock of the Acropolis: the old streets of Plaka at its foot, temples and theatres around it, the marble
    /// stadium, the chapel on Lycabettus, and the harbor of Piraeus.
    /// </summary>
    public static class Athens
    {
        private const float ROCK_X = -10f, ROCK_Z = 0f, TOP = 23f, LYK_X = 214f, LYK_Z = 238f, MUSE_X = -188f, MUSE_Z = -60f, PORT_X = -190f, PORT_Z = -228f, STADE_X = 214f, STADE_Z = -60f, ODEON_X = -50f, DIONYSUS_X = 28f, THEATRE_Z = -58f, ZEUS_X = 124f, ZEUS_Z = -60f;

        private static float Away(float x, float z, float cx, float cz) => (float)Math.Sqrt((x - cx) * (x - cx) + (z - cz) * (z - cz));

        private static bool In(float x, float z, float cx, float cz, float halfX, float halfZ) => Math.Abs(x - cx) < halfX && Math.Abs(z - cz) < halfZ;

        private static float Shore(float x, float z) => Math.Min(z + 246f + 7f * CityMath.Sin(x * 1.1f) * CityMath.Smooth(0f, 60f, x), (z > PORT_Z ? Away(x, z, PORT_X, PORT_Z) : Math.Abs(x - PORT_X)) - 58f);

        private static float Beach(float x) => CityMath.Smooth(0f, 14f, x) * (1f - CityMath.Smooth(138f, 150f, x));

        // 0 on top of the rock and 1 at the edge
        private static float Rock(float x, float z)
        {
            float a = (x - ROCK_X) / 62f, c = (z - ROCK_Z) / 31f, n = 0.16f * (CityMath.Fractal(x / 17f, z / 17f, 4, 2) - 0.5f);
            return (float)Math.Pow(Math.Pow(Math.Abs(a), 2.6) + Math.Pow(Math.Abs(c), 2.6), 1.0 / 2.6) + n;
        }

        private static float Hill(float x, float z, float cx, float cz, float flat, float reach, float high) => high * (1f - CityMath.Smooth(flat, reach, Away(x, z, cx, cz)));

        private static float Lyk(float x, float z) => Hill(x, z, LYK_X, LYK_Z, 11f, 78f, 44f);

        private static float Muse(float x, float z) => Hill(x, z, MUSE_X, MUSE_Z, 7f, 46f, 15f);

        public static CityMap Build()
        {
            var b = new CityBuilder("athens", "Athens", 508);
            b.Grows(CityTree.Round, CityTree.Round, CityTree.Plane, CityTree.Round);
            b.Grows(CityTree.Pine, CityTree.Cypress, CityTree.CloudPine, CityTree.Cypress);
            b.Meadow = new CityMeadow { Height = 0.35f, Flowers = new[] { 0xD9352B, 0xF2D24B, 0xF2EFE2 }, Blooming = 0.1f };
            int marble = b.Stone(0xEADFC8), paving = b.Paving(0xCFC4AE), asphalt = b.Asphalt, grass = b.Grass(0x8C9A54, 0x748444), dry = b.Grass(0xB0A468, 0x96904F), lawn = b.Grass(0x6F9448, 0x5A7D3A), earth = b.Dirt(0xCDB88E, 0xB8A276), rock = b.Material(CityTexture.Rock, 0xBDAF98, 0x978A76, 6f), sand = b.Sand(0xEADBB4, 0xDCCB9E), bed = b.Sand(0xB9AC84, 0x9E946E), stone = b.Stone(0xC9BDA6), clay = b.Dirt(0x4A4642, 0x3E3B38), white = b.Paint(0xF6F3EA), tiles = b.RoofTiles(0xB9663F);
            b.Landscape((x, z) =>
            {
                float shore = Shore(x, z), city = 5f + CityMath.Fractal(x / 90f, z / 90f, 5, 2) * 0.6f;
                float r = Rock(x, z);
                // The rock is steep, except in the west where the way goes up
                float high = (TOP - 5f) * (1f - CityMath.Smooth(1f, 1.24f, r)) + 3.5f * (1f - CityMath.Smooth(1.2f, 1.75f, r));
                float way = (TOP - 5f) * CityMath.Clamp((x + 148f) / 82f, 0f, 1f) * (1f - CityMath.Smooth(9f, 30f, Math.Abs(z))) * (x < -30f ? 1f : 0f);
                city += Math.Max(Math.Min(high, TOP - 5f), way) + Lyk(x, z) + Muse(x, z);
                city += 2.5f * (1f - CityMath.Smooth(14f, 30f, Away(x, z, -196f, 72f)));
                city += 60f * CityMath.Smooth(300f, 384f, x) * CityMath.Smooth(-130f, 20f, z) * CityMath.Fractal(x / 70f, z / 70f, 8, 3);
                float steep = CityMath.Lerp(-9f, city, CityMath.Smooth(-2.5f, 1.5f, shore)), flat = shore < 0f ? -9f * CityMath.Smooth(0f, -50f, shore) : city * CityMath.Clamp(shore / 26f, 0f, 1f);
                return CityMath.Lerp(steep, flat, Beach(x));
            }, paving);
            bool InAgora(float x, float z) => In(x, z, -160f, 62f, 66f, 40f);
            bool InZeus(float x, float z) => In(x, z, ZEUS_X, ZEUS_Z, 29f, 36f);
            bool InPark(float x, float z) => In(x, z, 142f, 42f, 48f, 38f);
            b.Cover(sand, (x, z, h) => Beach(x) > 0.5f && Shore(x, z) < 25f);
            b.Cover(bed, (x, z, h) => h < 0.2f);
            b.Cover(grass, (x, z, h) => Muse(x, z) > 0.8f || Lyk(x, z) > 1.2f || x > 316f && z > -70f);
            b.Cover(rock, (x, z, h) => Lyk(x, z) > 20f && CityMath.Fractal(x / 15f, z / 15f, 7, 3) > 0.52f || Lyk(x, z) > 40f);
            b.Cover(dry, (x, z, h) => InAgora(x, z) || InZeus(x, z) || Rock(x, z) > 1.1f && Rock(x, z) < 1.62f && z < 46f);
            b.Cover(earth, (x, z, h) => InAgora(x, z) && Math.Abs(z - 62f - 9f * CityMath.Sin(x * 3f)) < 3f || Rock(x, z) < 1f);
            b.Cover(rock, (x, z, h) => Rock(x, z) > 0.97f && Rock(x, z) < 1.27f || Rock(x, z) < 1f && CityMath.Fractal(x / 9f, z / 9f, 31, 2) > 0.6f);
            b.Cover(marble, (x, z, h) => Math.Abs(z) < 5f && x > -152f && x < -38f);
            b.Cover(lawn, (x, z, h) => InPark(x, z) && Math.Abs(x - 142f) > 2.5f && Math.Abs(z - 42f) > 2.5f || In(x, z, STADE_X, STADE_Z + 4f, 8f, 26f));
            b.Cover(clay, (x, z, h) => In(x, z, STADE_X, STADE_Z + 4f, 12.5f, 34f) && !In(x, z, STADE_X, STADE_Z + 4f, 8f, 26f));
            b.Wild = (x, z) => Muse(x, z) > 1f || Lyk(x, z) > 1.5f || InAgora(x, z);
            b.NoHouses = (x, z) => Rock(x, z) < 1.5f && z < 45f || Math.Abs(z) < 26f && x > -152f && x < -40f || InAgora(x, z) || InZeus(x, z) || InPark(x, z) || Muse(x, z) > 0.5f || Lyk(x, z) > 0.4f || Shore(x, z) < (Beach(x) > 0.5f ? 27f : 15f) || In(x, z, STADE_X, STADE_Z, 30f, 54f) || z < -38f && z > -90f && x > -76f && x < 66f
                || In(x, z, 104f, 118f, 48f, 24f) || Away(x, z, 10f, 240f) < 27f || In(x, z, -40f, 104f, 15f, 17f) || Away(x, z, PORT_X, PORT_Z) < 76f || x > 310f && z > -60f;

            string[] signs = { "GYROS", "TAVERNA", "KAFENIO", "OLIVES", "HOTEL", "BOOKS", "FETA", "OUZO", "BAKERY", "SANDALS", "MUSIC", "FISH" };
            int[] shops = { b.Shops(0xE0D6C0, 0x2F6FA8), b.Shops(0x3F5A6A, 0xF0EBDD), b.Shops(0xB59A72, 0x4A7A4A), b.Shops(0x6A4A38, 0xD9863A) };
            var plaka = new CityStyle
            {
                Walls = new[] { b.Plaster(0xF6F0E2), b.Plaster(0xEBC98C), b.Plaster(0xE0A07A), b.Plaster(0xF6F0E2), b.Plaster(0xD9B8A0), b.Plaster(0xF0DFB8) }, Shops = shops, Signs = signs, Roof = CityRoof.Hip, Roofs = new[] { tiles, b.RoofTiles(0xA85A3A), b.RoofTiles(0xC47A50) }, Trim = white, Accents = new[] { b.Paint(0x2F6FA8), b.Paint(0x4A7A5A), b.Paint(0x8A4A34) }, Inside = b.Plaster(0xF0E8D6),
                Window = CityWindow.Shutters, MinFloors = 1, MaxFloors = 3, MinWidth = 9f, MaxWidth = 14f, Sidewalk = 3f, Behind = 0.9f, Alleys = 0.3f, Tables = 0.6f,
            };
            var block = new CityStyle
            {
                Walls = new[] { b.Plaster(0xF2ECDE), b.Plaster(0xE9CFA0), b.Plaster(0xEFE0C0), b.Plaster(0xE2B99A), b.Windows(0xE8D8B8), b.Plaster(0xD6D2C4) }, Shops = shops, Signs = signs, Roofs = new[] { b.Concrete(0xC9C0AE), b.Paint(0xBDB3A0) }, Trim = white, Accents = new[] { b.Paint(0x3F7A5A), b.Paint(0xD9A03A), b.Paint(0x2F6FA8), white }, Inside = b.Plaster(0xF0E8D6),
                Window = CityWindow.Balconies, MinFloors = 4, MaxFloors = 7, MinWidth = 13f, MaxWidth = 19f, Sidewalk = 4.5f, Behind = 0.7f, Coolers = 0.5f, Tables = 0.35f, Others = new[] { plaka }, Mix = 0.14f,
            };
            b.Horizon(b.Grass(0xA39E68, 0x8C8A55), block, 0f);
            b.NoDistantHouses = (x, z) => z < -210f || x > 300f && z > -70f;

            CityRoad Way(float width, CityStyle style, params float[] spots) => b.Road(width, style, asphalt, paving, spots);
            int cobbles = b.Cobbles(0xB5A890);
            // Along the sea
            var coast = Way(15f, block, -340f, -146f, -240f, -148f, -124f, -148f, -104f, -190f, -60f, -204f, 30f, -208f, 120f, -206f, 250f, -208f, 340f, -206f);
            var south = Way(14f, block, -340f, -112f, -240f, -112f, -150f, -116f, -60f, -114f, 78f, -112f, 250f, -116f, 340f, -116f);
            foreach (float x in new[] { -60f, 0f, 60f })
                Way(13f, block, x, x == 0f ? -206f : x < 0f ? -204f : -207f, x, -113f);
            foreach (float x in new[] { 122f, 188f })
                Way(13f, block, x, -206f, x, -113f);
            Way(12f, block, -116f, -162f, -60f, -160f, 60f, -160f, 250f, -162f);
            // The walk around the rock, and the way up
            b.Road(9f, null, cobbles, paving, 78f, -84f, 30f, -88f, -50f, -88f, -116f, -76f, -146f, -40f, -152f, 0f, -148f, 20f);
            b.Road(9f, null, marble, -1, -152f, 0f, -120f, 0f, -72f, 0f, -52f, 0f);
            // East
            var amalias = Way(16f, block, 78f, -112f, 78f, -60f, 82f, 0f, 90f, 60f, 92f, 118f, 96f, 156f, 112f, 240f, 116f, 340f);
            Way(13f, block, 82f, -12f, 160f, -12f, 250f, -10f, 318f, -14f);
            Way(13f, null, 160f, -12f, 164f, -60f, 164f, -116f);
            Way(13f, block, 250f, -208f, 250f, -116f, 252f, -10f, 254f, 70f, 250f, 150f);
            Way(14f, block, 96f, 156f, 170f, 150f, 250f, 150f, 340f, 150f);
            Way(13f, block, 198f, -10f, 200f, 70f, 198f, 150f);
            Way(13f, block, 200f, 70f, 254f, 70f, 306f, 72f);
            // Plaka
            b.Road(7f, plaka, cobbles, paving, -92f, 60f, -40f, 64f, 14f, 62f, 52f, 44f, 84f, 20f);
            b.Road(7f, plaka, cobbles, paving, -60f, 90f, 10f, 90f, 91f, 86f);
            foreach (float x in new[] { -14f, 34f })
                b.Road(7f, plaka, cobbles, paving, x, x < 0f ? 63f : 54f, x, 118f);
            // North
            var ermou = Way(13f, block, -340f, 120f, -240f, 118f, -90f, 118f, 92f, 118f);
            Way(13f, block, -240f, -148f, -240f, -112f, -242f, 0f, -240f, 118f, -240f, 340f);
            Way(13f, block, -180f, 118f, -180f, 340f);
            Way(12f, block, -110f, 118f, -110f, 340f);
            Way(13f, block, -40f, 118f, -40f, 340f);
            Way(13f, block, -340f, 180f, -40f, 180f, 30f, 184f, 101f, 184f);
            Way(14f, block, -340f, 240f, -40f, 240f, 10f, 240f, 112f, 240f);
            Way(13f, block, 94f, 138f, 34f, 200f, 10f, 240f, 10f, 340f);
            Way(13f, block, -340f, 300f, 10f, 300f, 115f, 300f, 130f, 326f, 212f, 334f, 340f, 330f);
            // Up to the chapel on the hill
            var spiral = new float[56];
            for (int i = 0; i < 28; i++)
            {
                float t = i / 27f, angle = 210f + 560f * t, radius = CityMath.Lerp(83f, 12f, (float)Math.Pow(t, 0.9));
                spiral[i * 2] = LYK_X + CityMath.Sin(angle) * radius;
                spiral[i * 2 + 1] = LYK_Z + CityMath.Cos(angle) * radius;
            }
            b.Road(8f, null, asphalt, -1, spiral);
            Way(12f, null, spiral[0], spiral[1], 170f, 158f, 166f, 150f);
            b.RoundPlaza(LYK_X, LYK_Z, 15f, paving);
            b.RoundPlaza(10f, 240f, 21f, paving);

            b.Quay(stone, 5f, 2f, -246f, -131f, -246f);
            b.Quay(stone, 5f, -249f, -246f, -384f, -246f);
            var basin = new float[22];
            for (int i = 0; i <= 10; i++)
            {
                basin[i * 2] = PORT_X - CityMath.Cos(i * 18f) * 59f;
                basin[i * 2 + 1] = PORT_Z + CityMath.Sin(i * 18f) * 59f;
            }
            b.Quay(stone, 5f, -249f, -247f, -249f, PORT_Z);
            b.Quay(stone, 5f, basin);
            b.Quay(stone, 5f, -131f, PORT_Z, -131f, -247f);
            b.Quay(stone, 5f, 148f, -246f, 384f, -246f);
            b.CoastRamp(PORT_X, PORT_Z + 66f, PORT_X, PORT_Z + 45f, stone, CityVehicleType.AttackBoat);
            b.CoastRamp(-124f, -234f, -145f, -234f, stone);
            b.CoastRamp(112f, -224f, 112f, -256f, stone);
            b.CoastRamp(206f, -238f, 206f, -259f, stone);
            b.CoastRamp(168f, -238f, 168f, -259f, stone, CityVehicleType.AttackBoat);
            b.Pier(238f, -244f, 238f, -296f, 5f);
            b.Pier(188f, -244f, 188f, -290f, 5f);

            int port = b.Point("Piraeus", -160f, -150f, 0, 13f, 18f, 90f);
            int muse = b.Point("Philopappos", MUSE_X + 2f, MUSE_Z, -1, 8f);
            int agora = b.Point("Ancient Agora", -140f, 64f, -1, 11f);
            int gazi = b.Point("Kerameikos", -210f, 180f, -1, 10f);
            int flea = b.Point("Monastiraki", -40f, 106f, -1, 10f);
            int omonia = b.Point("Omonia", 10f, 240f, -1, 12f);
            int acropolis = b.Point("Acropolis", -34f, 0f, -1, 10f, 20f);
            int syntagma = b.Point("Syntagma", 72f, 118f, -1, 11f);
            int zeus = b.Point("Temple of Zeus", ZEUS_X - 14f, ZEUS_Z + 20f, -1, 9f);
            int stade = b.Point("Marble Stadium", STADE_X, STADE_Z + 8f, -1, 10f);
            int koukaki = b.Point("Koukaki", 0f, -113f, -1, 10f);
            int marina = b.Point("Marina", 188f, -226f, -1, 11f);
            int hill = b.Point("Lycabettus", LYK_X, LYK_Z - 4f, -1, 9f);
            int home = b.Point("Kolonaki", 250f, 150f, 1, 12f, 18f, 90f);
            b.Link(port, muse, port, koukaki, muse, agora, agora, gazi, agora, flea, agora, acropolis, muse, acropolis, koukaki, acropolis, koukaki, marina, koukaki, zeus, zeus, syntagma, zeus, stade, stade, marina, stade, home, syntagma, flea, syntagma, omonia, syntagma, home, omonia, gazi, omonia, flea, omonia, hill, hill, home);
            b.LinkByWater(port, marina);

            // The rock
            Temple(b, 8f, -7f, 90f, 8, 17, 2.85f, 9.4f, marble, -1, 1);
            Gateway(b, marble);
            Temple(b, -54f, -14f, 90f, 4, 4, 1.7f, 4.2f, marble, marble, 0);
            Maidens(b, marble, tiles);
            Theatre(b, ODEON_X, marble, stone, true);
            Theatre(b, DIONYSUS_X, marble, stone, false);
            Flag(b, 44f, 0f);
            // The market of the old Greeks
            Temple(b, -196f, 72f, 90f, 6, 13, 2.1f, 6.2f, marble, tiles, 0);
            Gallery(b, -102f, 62f, marble, tiles);
            Ruins(b, marble);
            WindTower(b, -72f, 78f, marble, tiles);
            Byzantine(b, -150f, 44f, 180f, tiles);
            Byzantine(b, 18f, 105f, 0f, tiles);
            Byzantine(b, 62f, 70f, 90f, tiles);
            Mosque(b, -46f, 99f, white, tiles);
            Zeus(b, marble);
            Stadium(b, marble);
            House(b, 134f, 119f, tiles);
            Chapel(b, LYK_X + 7f, LYK_Z + 6f, white, tiles);
            Tomb(b, marble);
            b.Fountain(66f, 110f, 4f, marble);
            b.Fountain(10f, 250f, 6f, marble);
            b.DomeHall(-210f, 210f, 0f, 30f, 20f, 11f, 5f, b.Windows(0xE3C48C), white, tiles);
            b.Market(-96f, 150f, 0f, 1, 4, 0x2F6FA8, 0xF0EBDD, 0xD9863A, 0x4A7A4A);
            b.Market(-22f, 150f, 0f, 1, 3, 0x2F6FA8, 0xF0EBDD, 0xD9863A, 0x4A7A4A);

            Ferry(b, -226f, -268f, 20f, 0x2F5FA0);
            Ferry(b, -152f, -290f, 335f, 0xB53A30);
            b.Ship(-60f, -310f, 80f, 70f, 0xF0EDE4, false);
            b.HarborCrane(-286f, -226f, 180f, 0xD9863A);
            b.HarborCrane(-318f, -226f, 180f, 0xD9863A);
            foreach (float x in new[] { -276f, -292f, -308f, -324f })
                b.Container(x, -186f, 0f, b.Random.Pick(0xB53A30, 0x2F6FA8, 0xD9863A, 0x4A7A4A), b.Random.Range(1, 4));
            for (int i = 0; i < 5; i++)
                foreach (float side in new[] { 181f, 195f, 231f, 245f })
                    if (b.Random.Chance(0.75f))
                        b.SailBoat(side, -262f - i * 7f, 90f);
            Umbrellas(b, white);

            b.Vehicles(port, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(home, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(koukaki, CityVehicleType.Tank);
            b.Vehicles(omonia, CityVehicleType.Tank);
            b.Vehicles(syntagma, CityVehicleType.Apc);
            b.Vehicles(gazi, CityVehicleType.Apc);
            b.Vehicles(marina, CityVehicleType.Jeep);
            b.Vehicles(agora, CityVehicleType.Quad);
            b.Vehicles(flea, CityVehicleType.Quad);
            b.Vehicles(zeus, CityVehicleType.Jeep);
            b.Vehicles(stade, CityVehicleType.ArmedJeep);
            b.VehicleAt(CityVehicleType.TransportHelicopter, -110f, -226f, 0f);
            b.VehicleAt(CityVehicleType.TransportHelicopter, 222f, 110f, 180f);
            b.Turret(CityTurretType.AntiAir, -30f, 16f, 0f);
            b.Turret(CityTurretType.MachineGun, -66f, 10f, 270f);
            b.Turret(CityTurretType.MachineGun, 34f, 18f, 20f);
            b.Turret(CityTurretType.AntiTank, 84f, 134f, 180f);
            b.Turret(CityTurretType.AntiTank, 24f, 226f, 200f);
            b.Turret(CityTurretType.AntiAir, LYK_X - 8f, LYK_Z + 8f, 270f);
            b.Turret(CityTurretType.MachineGun, LYK_X - 7f, LYK_Z - 9f, 220f);
            b.Turret(CityTurretType.AntiTank, 160f, -226f, 300f);
            b.Turret(CityTurretType.AntiAir, -200f, -158f, 180f);
            b.Metro(58f, 136f, 90f, "METRO");
            b.Metro(-26f, 226f, 0f, "METRO");

            b.Avenue(coast, CityTree.Palm, 17f, 3f, 1f);
            b.Avenue(amalias, CityTree.Round, 16f, 3f, 0.95f);
            b.Avenue(south, CityTree.Round, 24f, 3f, 0.85f);
            b.Avenue(ermou, CityTree.Round, 24f, 3f, 0.85f);
            b.Bus(118f, 152f, 90f, 0x2F6FA8);
            b.Bus(-80f, 242f, 90f, 0xE9C84B);
            b.Life(lawn, CityTree.Round, 0.24f, new[] { 0xE9C84B, 0xF0EDE4, 0xF0EDE4, 0xB9BEC2, 0x26282B, 0xC23B30, 0x3E6FC4 }, b.Kiosk, b.Kiosk, b.Planter, b.Bicycles);
            b.Scatter(100, MUSE_X, MUSE_Z, 48f, 6f, (x, z) => b.Tree(b.Random.Chance(0.6f) ? CityTree.Pine : CityTree.Cypress, x, z, 0.95f), (x, z) => Muse(x, z) > 1f && Muse(x, z) < 13f);
            b.Scatter(220, LYK_X, LYK_Z, 78f, 6f, (x, z) => b.Tree(b.Random.Chance(0.6f) ? CityTree.Pine : CityTree.Cypress, x, z, 1f), (x, z) => Lyk(x, z) > 1.5f && Lyk(x, z) < 34f);
            b.Scatter(70, 142f, 42f, 60f, 7f, (x, z) => b.Tree(b.Random.Chance(0.25f) ? CityTree.Palm : CityTree.Round, x, z, 1f), (x, z) => InPark(x, z) && Math.Abs(x - 142f) > 5f && Math.Abs(z - 42f) > 5f);
            b.Scatter(46, -160f, 62f, 76f, 8f, (x, z) => b.Tree(b.Random.Chance(0.4f) ? CityTree.Cypress : CityTree.Round, x, z, 0.85f), (x, z) => InAgora(x, z));
            b.Scatter(70, ROCK_X, ROCK_Z, 110f, 7f, (x, z) => b.Tree(b.Random.Chance(0.5f) ? CityTree.Cypress : CityTree.Pine, x, z, 0.85f), (x, z) => Rock(x, z) > 1.3f && Rock(x, z) < 1.75f && z < 46f && Math.Abs(z) > 7f);
            b.Scatter(20, STADE_X, STADE_Z, 66f, 8f, (x, z) => b.Tree(CityTree.Pine, x, z, 1f), (x, z) => Math.Abs(x - STADE_X) > 24f && Math.Abs(x - STADE_X) < 32f && z > -110f && z < -20f);

            b.Map.Radius = 326f;
            b.Map.Sky = new CitySky { Sun = 0xFFF0D2, SunPitch = 42f, SunYaw = 215f, Sky = 0x62A8E2, Fog = 0xD3E0E8, FogDensity = 0.001f };
            b.Map.Eye = new V3(-62f, 47f, -72f);
            b.Map.Target = new V3(4f, 20f, -4f);
            return b.Finish();
        }

        private static void Column(CityBuilder b, float x, float y, float z, float radius, float height, int marble)
        {
            b.Round(x, y, z, 12, marble, true, radius, 0f, radius * 0.95f, height * 0.4f, radius * 0.78f, height * 0.9f, radius * 1.25f, height * 0.96f);
            b.Box(x, y + height * 0.96f, z, radius * 2.7f, height * 0.04f, radius * 2.7f, marble);
        }

        /// <summary>
        /// A temple with columns all around. The ruined one has lost its roof and some columns.
        /// </summary>
        internal static void Temple(CityBuilder b, float x, float z, float yaw, int wide, int deep, float gap, float height, int marble, int roof, int ruined)
        {
            float width = (wide - 1) * gap, depth = (deep - 1) * gap, radius = gap * 0.27f, edge = radius * 2.6f;
            bool isRuin = ruined > 0;
            int dark = b.Stone(0xD3C6AA);
            b.Landmark(x, z, yaw, width + 5f, depth + 5f, () =>
            {
                // Three low steps
                for (int i = 0; i < 3; i++)
                    b.Box(0f, i == 0 ? -1.4f : i * 0.34f, 0f, width + edge + 2.4f - i * 0.8f, i == 0 ? 1.74f : 0.34f, depth + edge + 2.4f - i * 0.8f, marble);
                const float FLOOR = 1.02f;
                bool Gone(int i, int k) => isRuin && (i == 0 || i == wide - 1) && (k == 7 || k == 8 || k == 9 && i == 0);
                for (int i = 0; i < wide; i++)
                    for (int k = 0; k < deep; k++)
                    {
                        if (i > 0 && i < wide - 1 && k > 0 && k < deep - 1)
                            continue;
                        float cx = -width / 2f + i * gap, cz = -depth / 2f + k * gap;
                        if (Gone(i, k))
                        {
                            b.Cylinder(cx, FLOOR, cz, radius, k == 8 ? 1.2f : 2.6f, marble, 12);
                            continue;
                        }
                        Column(b, cx, FLOOR, cz, radius, height, marble);
                    }
                float top = FLOOR + height, beam = height * 0.15f;
                void Beam(float ax, float az, float bx, float bz)
                {
                    float length = Math.Max(Math.Abs(bx - ax), Math.Abs(bz - az)) + edge;
                    bool isAlong = Math.Abs(bz - az) > Math.Abs(bx - ax);
                    b.Box((ax + bx) / 2f, top, (az + bz) / 2f, isAlong ? edge : length, beam, isAlong ? length : edge, marble);
                    b.Box((ax + bx) / 2f, top + beam, (az + bz) / 2f, isAlong ? edge * 0.92f : length, beam * 0.9f, isAlong ? length : edge * 0.92f, dark);
                    for (float at = -length / 2f + 0.5f; at < length / 2f; at += gap / 2f)
                        foreach (float face in new[] { -0.5f, 0.5f })
                            b.Box((ax + bx) / 2f + (isAlong ? face * edge : at), top + beam, (az + bz) / 2f + (isAlong ? at : face * edge), isAlong ? 0.08f : gap * 0.24f, beam * 0.85f, isAlong ? gap * 0.24f : 0.08f, marble, -1, 0f, false);
                    b.Box((ax + bx) / 2f, top + beam * 1.9f, (az + bz) / 2f, isAlong ? edge * 1.5f : length + 0.5f, beam * 0.3f, isAlong ? length + 0.5f : edge * 1.5f, marble);
                }
                float west = -width / 2f, east = width / 2f, front = -depth / 2f, back = depth / 2f;
                Beam(west, front, east, front);
                Beam(west, back, east, back);
                foreach (float side in new[] { west, east })
                    if (!isRuin)
                        Beam(side, front + edge, side, back - edge);
                    else
                    {
                        Beam(side, front + edge, side, front + 6f * gap);
                        Beam(side, front + (side < 0f ? 10f : 9f) * gap, side, back - edge);
                    }
                float eaves = top + beam * 2.2f, rise = width * 0.16f;
                if (!isRuin)
                {
                    b.Gable(0f, eaves, 0f, width + edge * 1.6f, depth + edge * 1.6f, rise, roof, marble);
                    b.Box(0f, top + beam, 0f, width, 0.4f, depth, dark);
                }
                else
                    // What is left of the gables
                    foreach (float face in new[] { front, back })
                    {
                        for (int i = 0; i < 8; i++)
                        {
                            float a = -width / 2f + i * width / 8f, high = rise * (1f - Math.Abs(a + width / 16f) / (width / 2f + 1f));
                            if (face > 0f && i > 2 && i < 6 || face < 0f && i == 5)
                                high *= 0.4f;
                            b.Box(a + width / 16f, eaves, face, width / 8f, high, edge * 0.7f, i % 2 == 0 ? marble : dark);
                        }
                        foreach (float side in new[] { -1f, 1f })
                            b.Beam(new V3(side * (width / 2f + 0.9f), eaves + 0.15f, face), new V3(side * width * 0.2f, eaves + rise * 0.68f, face), edge * 1.1f, 0.35f, marble);
                    }
                // The room inside
                if (wide < 6)
                    return;
                float roomWidth = width - gap * 2.6f, roomDepth = depth - gap * 4f, wall = isRuin ? height * 0.5f : height;
                foreach (float side in new[] { -1f, 1f })
                {
                    if (!isRuin)
                    {
                        b.Box(side * roomWidth / 2f, FLOOR, 0f, 0.8f, wall, roomDepth, dark);
                        foreach (float end in new[] { -1f, 1f })
                            b.Box(side * (roomWidth / 2f + 1.5f) / 2f, FLOOR, end * roomDepth / 2f, roomWidth / 2f - 1.5f, wall, 0.8f, dark);
                        continue;
                    }
                    for (int i = 0; i < 7; i++)
                    {
                        float cz = -roomDepth / 2f + (i + 0.5f) * roomDepth / 7f;
                        if (i != 3)
                            b.Box(side * roomWidth / 2f, FLOOR, cz, 0.9f, wall * (0.35f + 0.65f * Math.Abs(i - 3) / 3f), roomDepth / 7f, dark);
                    }
                    for (int i = 0; i < 4; i++)
                        Column(b, side * roomWidth * 0.3f, FLOOR, (i < 2 ? -1f : 1f) * roomDepth * (0.46f - i % 2 * 0.1f), radius * 0.85f, height * 0.9f, marble);
                }
                // A crane and a scaffold, because the work never ends
                if (isRuin)
                {
                    int iron = b.Paint(0xB9BDBE), yellow = b.Paint(0xE0B03A);
                    b.Cylinder(0f, FLOOR, 2f, 0.3f, 17f, yellow, 8);
                    b.Beam(new V3(0f, FLOOR + 16f, 5f), new V3(0f, FLOOR + 18f, -12f), 0.4f, 0.5f, yellow, false);
                    b.Beam(new V3(0f, FLOOR + 17.8f, -11f), new V3(0f, FLOOR + 9f, -11f), 0.06f, 0.06f, iron, false);
                    for (int i = 0; i < 4; i++)
                        for (int k = 0; k < 3; k++)
                        {
                            b.Box(-3f + i * 2f, FLOOR, 6f + k * 1.6f, 0.1f, 7f, 0.1f, iron, -1, 0f, false);
                            if (i == 0 && k < 2)
                                foreach (float y in new[] { 2.4f, 4.8f, 7f })
                                    b.Box(0f, FLOOR + y, 6.8f + k * 1.6f, 6.2f, 0.1f, 1.5f, b.Planks(0xB59468), -1, 0f, false);
                        }
                }
            });
        }

        /// <summary>
        /// The Propylaea, the gate at the top of the way
        /// </summary>
        private static void Gateway(CityBuilder b, int marble)
        {
            b.KeepClear(-52f, 0f, 20f, 9f);
            b.OnGround(-52f, 0f, 90f, () =>
            {
                foreach (float face in new[] { -5f, 5f })
                {
                    foreach (float side in new[] { -7.6f, -4.9f, 4.9f, 7.6f })
                        Column(b, side, -0.5f, face, 0.72f, 8f, marble);
                    b.Box(0f, 7.5f, face, 17.4f, 1.1f, 1.7f, marble);
                    b.Box(0f, 8.6f, face, 18f, 0.9f, 1.9f, marble);
                }
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Box(side * 8.2f, -1f, 0f, 1f, 9.6f, 9f, marble);
                    b.Box(side * 5.7f, -1f, 1f, 4f, 7f, 0.9f, marble);
                    b.Gable(side * 4.6f, 9.5f, -5f, 9f, 2f, 1.4f, marble, marble);
                }
                b.Box(0f, 6f, 1f, 7.6f, 1.5f, 0.9f, marble);
            });
            foreach (float side in new[] { -6.5f, 6.5f })
                b.Reserve(-52f, side, 13f, 5f);
        }

        /// <summary>
        /// The Erechtheion, where six stone maidens carry the roof
        /// </summary>
        private static void Maidens(CityBuilder b, int marble, int tiles)
        {
            b.Landmark(-4f, 21f, 0f, 24f, 15f, () =>
            {
                b.Hall(3f, -0.5f, 1.5f, 16f, 7.5f, 9f, marble, marble);
                b.Gable(3f, 7f, 1.5f, 17f, 10f, 1.6f, tiles, marble);
                for (int i = 0; i < 4; i++)
                    Column(b, 12.6f, 0f, -2f + i * 2.4f, 0.4f, 6.4f, marble);
                b.Box(12.4f, 6.4f, 1.6f, 1.8f, 0.9f, 9.4f, marble);
                // The porch
                b.Box(-2f, -1f, -4.6f, 6f, 2.4f, 3.6f, marble);
                for (int i = 0; i < 6; i++)
                {
                    float x = i < 4 ? -4.4f + i * 1.6f : i == 4 ? -4.4f : 0.4f, z = i < 4 ? -5.9f : -4f;
                    b.Round(x, 1.4f, z, 10, marble, false, 0.36f, 0f, 0.3f, 1.2f, 0.2f, 1.45f, 0.34f, 1.9f, 0.3f, 2.1f, 0.1f, 2.15f, 0.18f, 2.3f, 0.18f, 2.5f, 0.34f, 2.7f, 0.34f, 2.85f);
                    b.Solid(x, 1.4f, z, 0.6f, 2.8f, 0.6f);
                }
                b.Box(-2f, 4.2f, -4.6f, 6.2f, 0.8f, 3.8f, marble);
            });
            b.Tree(CityTree.Round, -19f, 22f, 0.7f);
        }

        /// <summary>
        /// Half rings of seats on the slope, and the high wall behind the stage
        /// </summary>
        private static void Theatre(CityBuilder b, float x, int marble, int stone, bool isWhole)
        {
            const int ROWS = 8, PARTS = 14;
            b.Landmark(x, THEATRE_Z, 0f, 38f, 32f, () =>
            {
                b.Cylinder(0f, -1f, 0f, 6.4f, 1.15f, marble, 24);
                for (int row = 0; row < ROWS; row++)
                {
                    float r = 7.4f + row * 1.45f, wide = 2f * r * (float)Math.Tan(Math.PI / PARTS / 2f) + 0.2f;
                    for (int i = 0; i < PARTS; i++)
                    {
                        if (!isWhole && row > 4 && (i * 7 + row * 3) % 5 < 2)
                            continue;
                        bool isStair = i == 4 || i == 9;
                        b.At(0f, 0f, 0f, 90f + (i + 0.5f) * 180f / PARTS, () =>
                        {
                            b.Box(0f, -1f, -r, wide, 1.5f + row * 0.72f, 1.5f, isWhole ? marble : stone);
                            if (isStair)
                                b.Box(0f, 0.5f + row * 0.72f, -r + 0.4f, 1.2f, 0.36f, 0.75f, stone);
                        });
                    }
                }
                if (!isWhole)
                {
                    for (int i = 0; i < 6; i++)
                        b.Box(-9f + i * 3.6f, -0.5f, -9.5f, 2.4f, 1f + i * 37 % 4 * 0.5f, 1f, stone);
                    return;
                }
                // Arches in the wall
                for (int i = 0; i < 8; i++)
                    b.Box(-17.5f + i * 5f, -1f, -11f, 1.5f, i == 0 || i == 7 ? 8f : 12f, 1.6f, stone);
                for (int i = 0; i < 7; i++)
                {
                    float middle = -15f + i * 5f;
                    b.Arch(middle, 2.8f, -11f, 1.75f, 1.75f, 0.7f, 1.5f, stone, 0f, 10);
                    b.Box(middle, 5f, -11f, 3.6f, 1f, 1.6f, stone);
                    if (i == 0 || i == 6)
                        continue;
                    b.Arch(middle, 7.6f, -11f, 1.75f, 1.75f, 0.7f, 1.5f, stone, 0f, 10);
                    b.Box(middle, 9.8f, -11f, 3.6f, i % 2 == 0 ? 1.8f : 1f, 1.6f, stone);
                }
            });
        }

        private static void Flag(CityBuilder b, float x, float z)
        {
            int blue = b.Paint(0x2F6FB8), white = b.Paint(0xF6F4EC);
            b.OnGround(x, z, 0f, () =>
            {
                b.Cylinder(0f, -1f, 0f, 3.4f, 2f, b.Stone(0xC9BDA6), 12);
                b.Cylinder(0f, 1f, 0f, 0.12f, 13f, white, 8);
                for (int i = 0; i < 9; i++)
                    b.Box(2.6f, 13.4f - i * 0.36f, 0f, 5f, 0.36f, 0.06f, i % 2 == 0 ? blue : white, -1, 0f, false);
                b.Box(1f, 11.96f, 0f, 1.8f, 1.8f, 0.09f, blue, -1, 0f, false);
                b.Box(1f, 11.96f, 0f, 0.36f, 1.8f, 0.12f, white, -1, 0f, false);
                b.Box(1f, 12.68f, 0f, 1.8f, 0.36f, 0.12f, white, -1, 0f, false);
            });
            b.Reserve(x, z, 7f, 7f);
        }

        /// <summary>
        /// The long gallery of Attalos with two rows of columns
        /// </summary>
        private static void Gallery(CityBuilder b, float x, float z, int marble, int tiles)
        {
            int wall = b.Windows(0xE3D6B8, 0x6A5A48);
            b.Landmark(x, z, 90f, 52f, 15f, () =>
            {
                b.Hall(0f, -0.6f, 3f, 48f, 9.4f, 7f, wall, marble);
                b.Box(0f, -1f, -3.4f, 49f, 1.3f, 6.6f, marble);
                for (int i = 0; i < 16; i++)
                {
                    Column(b, -23.2f + i * 3.093f, 0.3f, -5.8f, 0.4f, 4f, marble);
                    Column(b, -23.2f + i * 3.093f, 4.9f, -5.8f, 0.32f, 3.4f, marble);
                }
                b.Box(0f, 4.3f, -3.5f, 48.6f, 0.6f, 6.2f, marble);
                b.Box(0f, 4.9f, -6.2f, 47f, 0.8f, 0.14f, marble, -1, 0f, false);
                b.Box(0f, 8.3f, -5.8f, 48.6f, 0.9f, 1f, marble);
                b.Gable(0f, 9.2f, 0f, 15f, 50f, 2.6f, tiles, marble, 90f);
            });
        }

        private static void Ruins(CityBuilder b, int marble)
        {
            int old = b.Stone(0xCDBFA2);
            foreach (var spot in new[] { new V3(-128f, 84f, 0f), new V3(-164f, 88f, 30f), new V3(-166f, 58f, 80f), new V3(-126f, 38f, 10f), new V3(-208f, 40f, 50f) })
            {
                b.OnGround(spot.X, spot.Y, spot.Z, () =>
                {
                    b.Box(0f, -0.6f, 0f, 11f, 1f, 7f, old);
                    for (int i = 0; i < 4; i++)
                        b.Round(-4.2f + i * 2.8f, 0.4f, -2.4f, 10, marble, true, 0.42f, 0f, 0.38f, 1f + i * 29 % 4 * 1.1f);
                    b.Box(-3f, 0.4f, 2.6f, 4f, 1.4f, 0.8f, old);
                    b.Box(3.4f, 0.4f, 2.6f, 2.6f, 0.8f, 0.8f, old);
                    b.At(1f, 0.8f, 0.4f, 64f, () => b.Beam(new V3(-1.6f, 0f, 0f), new V3(1.6f, 0f, 0f), 0.7f, 0.7f, marble));
                });
                b.Reserve(spot.X, spot.Y, 12f, 8f, spot.Z);
            }
        }

        private static void WindTower(CityBuilder b, float x, float z, int marble, int tiles)
        {
            b.Landmark(x, z, 0f, 11f, 11f, () =>
            {
                b.Cylinder(0f, -1f, 0f, 4.9f, 1.5f, marble, 8);
                b.Cylinder(0f, 0.5f, 0f, 4f, 8f, marble, 8);
                b.Cylinder(0f, 7f, 0f, 4.25f, 0.3f, marble, 8, false);
                b.Cylinder(0f, 8.5f, 0f, 4.5f, 0.5f, marble, 8);
                b.Round(0f, 9f, 0f, 8, tiles, false, 4.3f, 0f, 0f, 1.9f);
                for (int i = 0; i < 8; i++)
                    b.At(0f, 0f, 0f, 22.5f + i * 45f, () =>
                    {
                        // The winds fly around the top
                        b.Beam(new V3(-0.9f, 7.6f, -3.76f), new V3(0.8f, 8f, -3.76f), 0.3f, 0.4f, marble, false);
                        b.Beam(new V3(0.1f, 7.8f, -3.76f), new V3(-0.5f, 8.4f, -3.76f), 0.25f, 0.3f, marble, false);
                    });
                b.Box(0f, 0.5f, -3.9f, 1.5f, 2.6f, 0.6f, b.Planks(0x5A4030), -1, 22.5f, false);
            });
        }

        /// <summary>
        /// A small church of brick and stone with a dome of tiles
        /// </summary>
        private static void Byzantine(CityBuilder b, float x, float z, float yaw, int tiles)
        {
            int wall = b.Brick(0xC99A6C, 0xE0D3B8), trim = b.Stone(0xD9CDB2), dark = b.Paint(0x3A342E);
            b.Landmark(x, z, yaw, 12f, 15f, () =>
            {
                b.Hall(0f, -0.6f, 0f, 9.6f, 6f, 12f, wall, tiles);
                b.Gable(0f, 5.4f, 0f, 4.6f, 12.6f, 1.8f, tiles, wall);
                b.Gable(0f, 5.4f, 0f, 4.6f, 10.2f, 1.8f, tiles, wall, 90f);
                b.Cylinder(0f, 5.4f, 0f, 2.5f, 4f, wall, 8);
                for (int i = 0; i < 8; i++)
                    b.At(0f, 0f, 0f, 22.5f + i * 45f, () =>
                    {
                        b.Box(0f, 7f, -2.32f, 0.6f, 1.9f, 0.1f, dark, -1, 0f, false);
                        b.Arch(0f, 8.8f, -2.34f, 0.4f, 0.4f, 0.25f, 0.2f, trim, 0f, 6, false);
                    });
                b.Cylinder(0f, 9.4f, 0f, 2.8f, 0.25f, trim, 8, false);
                b.Dome(0f, 9.6f, 0f, 2.7f, 1.7f, tiles, 12);
                b.Cross(0f, 11.3f, 0f, 1.1f, trim);
                // The bell
                b.Box(-3.6f, 5.4f, -5.6f, 2f, 2f, 0.7f, wall);
                b.Gable(-3.6f, 7.4f, -5.6f, 2.3f, 1f, 0.7f, tiles, wall);
            });
        }

        /// <summary>
        /// The old mosque at the flea market
        /// </summary>
        private static void Mosque(CityBuilder b, float x, float z, int white, int tiles)
        {
            b.Landmark(x, z, 90f, 16f, 16f, () =>
            {
                b.Hall(0f, -0.6f, 1.5f, 11f, 9f, 11f, white, white);
                b.Cylinder(0f, 8.4f, 1.5f, 4.9f, 1.6f, white, 8);
                b.Dome(0f, 10f, 1.5f, 4.6f, 3.2f, tiles, 16);
                foreach (float side in new[] { -4.6f, -1.6f, 1.6f, 4.6f })
                    b.Cylinder(side, -0.5f, -6.4f, 0.28f, 4.6f, b.Stone(0xC9BDA6), 10);
                foreach (float side in new[] { -3.1f, 0f, 3.1f })
                    b.Arch(side, 4f, -6.4f, 1.3f, 1.2f, 0.3f, 0.5f, white, 0f, 10, false);
                b.Box(0f, 5.5f, -5.4f, 11f, 0.5f, 3f, white);
            });
        }

        private static void Zeus(CityBuilder b, int marble)
        {
            int old = b.Stone(0xCDBFA2);
            b.Landmark(ZEUS_X + 2f, ZEUS_Z - 8f, 90f, 30f, 48f, () =>
            {
                b.Box(0f, -1f, 0f, 27f, 1.5f, 45f, old);
                void Tall(float x, float z)
                {
                    b.Box(x, 0.5f, z, 2.3f, 0.7f, 2.3f, marble);
                    b.Round(x, 1.2f, z, 14, marble, true, 1f, 0f, 0.95f, 5f, 0.82f, 13f, 0.9f, 13.1f, 1.35f, 14.6f);
                    for (int i = 0; i < 8; i++)
                        b.Beam(new V3(x + CityMath.Sin(i * 45f) * 0.86f, 14.3f, z + CityMath.Cos(i * 45f) * 0.86f), new V3(x + CityMath.Sin(i * 45f) * 1.4f, 15.3f, z + CityMath.Cos(i * 45f) * 1.4f), 0.4f, 0.24f, marble, false);
                    b.Box(x, 15.7f, z, 2.8f, 0.5f, 2.8f, marble);
                }
                // Thirteen stand together and two stand alone
                for (int i = 0; i < 5; i++)
                    for (int row = 0; row < 3; row++)
                        if (row == 0 || i > 0 && !(row == 2 && i == 1))
                            Tall(-11f + row * 4.6f, 3f + i * 4.2f);
                for (int i = 0; i < 4; i++)
                    b.Box(-11f, 16.2f, 5.1f + i * 4.2f, 2f, 1.3f, 4.2f, marble);
                b.Box(-6.4f, 16.2f, 15.6f, 2f, 1.3f, 8.4f, marble);
                Tall(-11f, -18f);
                Tall(-6.4f, -18f);
                // One fell in a storm. Its drums lie in a row.
                for (int i = 0; i < 11; i++)
                    b.At(3f + i * 0.5f, 1.4f, -18f + i * 1.25f, 20f, () => b.Beam(new V3(0f, 0f, -0.46f), new V3(0f, 0.1f, 0.46f), 1.9f, 1.9f, marble));
                foreach (float z in new[] { -9f, -3f, 3f, 10f })
                    b.Box(10f, 0.5f, z, 1.8f, 0.8f, 1.8f, marble);
            });
            // The arch of Hadrian
            b.OnGround(98f, -30f, 90f, () =>
            {
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Box(side * 4f, -1f, 0f, 3f, 8.4f, 2.2f, marble);
                    b.Box(side * 4f, 0f, 0f, 3.4f, 0.9f, 2.6f, marble);
                    b.Box(side * 4.6f, 8.6f, 0f, 1.3f, 5f, 1.4f, marble);
                    b.Box(side * 1.9f, 8.6f, 0f, 1f, 5f, 1.4f, marble);
                }
                b.Arch(0f, 4.6f, 0f, 2.5f, 2.5f, 0.6f, 2f, marble, 0f, 14);
                b.Box(0f, 7.4f, 0f, 11.4f, 1.2f, 2.5f, marble);
                b.Box(0f, 13.6f, 0f, 11f, 0.9f, 1.8f, marble);
                b.Gable(0f, 14.5f, 0f, 5.4f, 1.8f, 1.5f, marble, marble);
            });
            foreach (float side in new[] { -4f, 4f })
                b.Reserve(98f, -30f + side, 3f, 4f);
        }

        /// <summary>
        /// The stadium of white marble in the shape of a horseshoe
        /// </summary>
        private static void Stadium(CityBuilder b, int marble)
        {
            int white = b.Stone(0xF0E9DA);
            const float INNER = 13.5f, STRAIGHT = 58f;
            const int ROWS = 8;
            b.KeepClear(STADE_X, STADE_Z + 6f, 25f, 84f);
            void Row(float x, float z, float yaw, float length, int row) => b.At(x, b.Height(STADE_X, STADE_Z), z, yaw, () =>
            {
                b.Box(0f, -1f, 0.72f, length, 1.7f + row * 0.66f, 1.46f, row % 4 == 3 ? marble : white);
            });
            for (int row = 0; row < ROWS; row++)
            {
                float r = INNER + row * 1.44f;
                foreach (float side in new[] { -1f, 1f })
                    for (int part = 0; part < 3; part++)
                        Row(STADE_X + side * r, STADE_Z + 10f + (part - 1) * (STRAIGHT / 3f), side > 0f ? 90f : 270f, STRAIGHT / 3f - 1.6f, row);
                // Stairs between the blocks
                foreach (float side in new[] { -1f, 1f })
                    foreach (float gap in new[] { -STRAIGHT / 6f, STRAIGHT / 6f })
                        b.At(STADE_X + side * r, b.Height(STADE_X, STADE_Z), STADE_Z + 10f + gap, side > 0f ? 90f : 270f, () =>
                        {
                            b.Box(0f, -1f, 0.36f, 1.7f, 1.34f + row * 0.66f, 0.74f, marble);
                            b.Box(0f, -1f, 1.08f, 1.7f, 1.67f + row * 0.66f, 0.74f, marble);
                        });
                float wide = 2f * (r + 1.4f) * (float)Math.Tan(Math.PI / 24f) + 0.06f;
                for (int i = 0; i < 12; i++)
                {
                    float a = 97.5f + i * 15f;
                    Row(STADE_X + CityMath.Sin(a) * r, STADE_Z + 10f - STRAIGHT / 2f + CityMath.Cos(a) * r, a + 180f, wide, row);
                }
            }
            b.Reserve(STADE_X - 19f, STADE_Z + 4f, 12f, 76f);
            b.Reserve(STADE_X + 19f, STADE_Z + 4f, 12f, 76f);
            b.Reserve(STADE_X, STADE_Z - 36f, 46f, 13f);
            foreach (float side in new[] { -10f, 10f })
            {
                b.OnGround(STADE_X + side, STADE_Z + 42f, 0f, () => { b.Box(0f, -0.6f, 0f, 1.5f, 2f, 1.5f, marble); b.Cylinder(0f, 1.4f, 0f, 0.1f, 9f, b.Paint(0xF6F4EC), 6); });
                b.Reserve(STADE_X + side, STADE_Z + 42f, 2f, 2f);
            }
        }

        /// <summary>
        /// The parliament above Syntagma Square
        /// </summary>
        private static void House(CityBuilder b, float x, float z, int tiles)
        {
            int wall = b.Windows(0xE9C890, 0x5F6A6C), trim = b.Stone(0xEFE6D2), roof = b.Concrete(0xC9B48E);
            b.Landmark(x, z, 90f, 48f, 38f, () =>
            {
                b.Hall(0f, -0.6f, 3f, 18f, 14.6f, 22f, wall, roof);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Hall(side * 16f, -0.6f, 3f, 13.8f, 12.6f, 20f, wall, roof);
                    b.Slab(side * 16f, 11.2f, -7f, 14.4f, 0.8f, 0.7f, trim, false);
                }
                b.Gable(0f, 14f, 3f, 19f, 23f, 3f, tiles, wall);
                b.Box(0f, -1f, -10.4f, 17f, 1.5f, 5f, trim);
                b.Ramp(0f, -0.2f, -14f, 15f, 0.7f, 2.4f, trim);
                foreach (float side in new[] { -7.6f, -4.6f, -1.7f, 1.7f, 4.6f, 7.6f })
                    Column(b, side, 0.5f, -11.8f, 0.5f, 6.4f, trim);
                b.Box(0f, 6.9f, -10.2f, 17f, 1f, 4.6f, trim);
                // The tomb of the unknown soldier
                b.Box(0f, -1f, -17.2f, 30f, 2.6f, 0.9f, trim);
                b.Box(0f, 1.2f, -17.7f, 7f, 0.3f, 0.3f, tiles, -1, 0f, false);
                foreach (float side in new[] { -5f, 5f })
                    b.Booth(side, -19f, 0f, 0x2F6FA8);
            });
        }

        private static void Chapel(CityBuilder b, float x, float z, int white, int tiles)
        {
            int blue = b.Paint(0x2F6FB8);
            b.Landmark(x, z, 45f, 9f, 12f, () =>
            {
                b.Hall(0f, -1f, 0.6f, 6.4f, 5.4f, 9f, white, white);
                b.Gable(0f, 4.4f, 0.6f, 6.9f, 9.4f, 1.5f, tiles, white);
                b.Cylinder(0f, 4.6f, 1.6f, 1.7f, 2.6f, white, 12);
                b.Dome(0f, 7.2f, 1.6f, 1.9f, 1.6f, tiles, 12);
                b.Cross(0f, 8.8f, 1.6f, 1f, blue);
                // The bell tower
                foreach (float side in new[] { -1f, 1f })
                    b.Box(3.1f + side * 0.9f, -1f, -4.6f, 0.6f, 9f, 1.6f, white);
                b.Box(3.1f, 4f, -4.6f, 1.4f, 0.6f, 1.6f, white);
                b.Box(3.1f, 8f, -4.6f, 2.8f, 0.5f, 2f, white);
                b.Dome(3.1f, 8.5f, -4.6f, 1f, 0.9f, blue, 10);
                b.Round(3.1f, 5.6f, -4.6f, 8, b.Paint(0xB58A3A), false, 0.5f, 0f, 0.3f, 0.6f, 0f, 0.9f);
            });
        }

        /// <summary>
        /// The bent monument of Philopappos
        /// </summary>
        private static void Tomb(CityBuilder b, int marble)
        {
            b.Landmark(MUSE_X - 5f, MUSE_Z + 1f, 270f, 11f, 5f, () =>
            {
                for (int i = -2; i <= 2; i++)
                    b.At(i * 1.9f, 0f, Math.Abs(i) * -0.35f, i * 11f, () =>
                    {
                        b.Box(0f, -1f, 0f, 2f, i == 2 ? 5f : 10f, 1.4f, marble);
                        if (i != 2)
                            b.Box(0f, 5f, -0.72f, 1.2f, 3f, 0.1f, b.Stone(0xB9AC90), -1, 0f, false);
                        b.Box(0f, 3.4f, -0.1f, 2.1f, 0.4f, 1.6f, marble, -1, 0f, false);
                    });
            });
        }

        /// <summary>
        /// A ferry to the islands, with the ramp at its back and a wide funnel
        /// </summary>
        internal static void Ferry(CityBuilder b, float x, float z, float yaw, int color)
        {
            int hull = b.Paint(color), white = b.Paint(0xF6F4EC), glass = b.Paint(0x3A4A56), deck = b.Paint(0x5F7A6A), orange = b.Paint(0xE0762E);
            b.At(x, 0f, z, yaw, () =>
            {
                b.Box(0f, -2.5f, 3f, 11f, 6f, 40f, hull);
                // The bow
                b.Box(0f, -2.5f, -19f, 8.4f, 6f, 5f, hull);
                b.Box(0f, -2.5f, -22.6f, 4.8f, 6.2f, 3.4f, hull);
                b.Box(0f, -2.5f, -25f, 2f, 6.4f, 2f, hull);
                b.Box(0f, 3.5f, 1f, 11f, 3f, 42f, white);
                b.Box(0f, 6.5f, 2f, 10.4f, 2.8f, 36f, white);
                b.Box(0f, 9.3f, 2f, 9.4f, 2.6f, 28f, white);
                foreach (float y in new[] { 4.5f, 7.4f, 10.1f })
                    foreach (float side in new[] { -1f, 1f })
                        for (int i = 0; i < 12; i++)
                            b.Box(side * (y < 5f ? 5.51f : y < 8f ? 5.21f : 4.71f), y, -11f + i * 2.3f, 0.06f, 1f, 1.5f, glass, -1, 0f, false);
                b.Box(0f, 11.9f, -8f, 9.8f, 2.4f, 6f, white);
                b.Box(0f, 12.6f, -11.04f, 9f, 1.1f, 0.1f, glass, -1, 0f, false);
                b.Box(0f, 11.9f, 6f, 9f, 0.15f, 18f, deck);
                b.Box(0f, 12f, 8f, 3.4f, 4.4f, 5f, hull);
                b.Box(0f, 16.4f, 8f, 3.6f, 0.8f, 5.2f, glass);
                foreach (float side in new[] { -4.4f, 4.4f })
                    for (int i = 0; i < 3; i++)
                        b.Box(side, 12f, 2f + i * 4.6f, 1.3f, 1.2f, 3.4f, orange);
                b.Cylinder(0f, 14.3f, -8f, 0.15f, 5f, white, 6, false);
                b.Box(0f, 1f, 25f, 7.4f, 0.3f, 5f, deck);
            });
        }

        private static void Umbrellas(CityBuilder b, int white)
        {
            int straw = b.Paint(0xC9AE74), wood = b.Planks(0x8A6A48), blue = b.Paint(0x2F6FB8);
            for (int i = 0; i < 9; i++)
                for (int row = 0; row < 2; row++)
                {
                    float x = 24f + i * 12f, z = -232f - row * 7f;
                    if (Math.Abs(x - 112f) < 7f || b.Height(x, z) < 0.5f)
                        continue;
                    b.OnGround(x, z, 180f, () =>
                    {
                        b.Cylinder(0f, -0.3f, 0f, 0.08f, 2.6f, wood, 6, false);
                        b.Round(0f, 2f, 0f, 10, straw, false, 1.9f, 0f, 1f, 0.5f, 0f, 0.9f);
                        foreach (float side in new[] { -1.1f, 1.1f })
                        {
                            b.Box(side, 0.2f, 0f, 0.7f, 0.12f, 1.9f, white, -1, 0f, false);
                            b.Beam(new V3(side, 0.3f, 0.8f), new V3(side, 0.9f, 1.4f), 0.7f, 0.1f, blue, false);
                        }
                    });
                }
        }
    }
}

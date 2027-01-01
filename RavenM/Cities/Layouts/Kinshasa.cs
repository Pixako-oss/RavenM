using System;
using static RavenM.Cities.Layouts.Shared;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Kinshasa at the wide Congo: the long boulevard, the palace and the tomb with the white hands near the water, the port with its
    /// barges, the market under roofs like umbrellas, the stadium, and the tall tower of Limete.
    /// </summary>
    public static class Kinshasa
    {
        private const float TOMB_X = -158f, TOMB_Z = 112f, PALACE_Z = 168f, MARKET_X = 56f, MARKET_Z = -36f, FIELD_X = -208f, FIELD_Z = -140f, PEOPLE_X = -62f, PEOPLE_Z = -164f, TOWER_X = 76f, TOWER_Z = -226f, CHURCH_X = 212f, CHURCH_Z = -142f, STATION_X = 262f, STATION_Z = 74f, BOULEVARD = 46f;

        // Positive on land. The river is in the north.
        private static float Shore(float x, float z) => 214f + 9f * CityMath.Sin(x * 1.1f + 20f) - 12f * CityMath.Smooth(-120f, -260f, x) - z;

        public static CityMap Build()
        {
            var b = new CityBuilder("kinshasa", "Kinshasa", 1881);
            b.Grows(CityTree.Round, CityTree.Round, CityTree.Palm, CityTree.Flame);
            b.Grows(CityTree.Banana, CityTree.Bush, CityTree.Fern, CityTree.Banana);
            b.Meadow = new CityMeadow { Height = 0.5f, Plants = new[] { CityTree.Fern, CityTree.Banana }, Planted = 0.36f, Flowers = new[] { 0xE85A78, 0xF2C84B }, Blooming = 0.1f };
            int paving = b.Paving(0xB8A88C), asphalt = b.Asphalt, grass = b.Grass(0x5F9A42, 0x4C8236), earth = b.Dirt(0xB87A4E, 0xA2673E), bed = b.Dirt(0x7A6248, 0x66503A), tiles = b.Paving(0xD3C6AC), white = b.Paint(0xF4F0E4), stone = b.Stone(0xB3A48C), dock = b.Concrete(0xB3AB9A), cobbles = b.Dirt(0xB08058, 0x9C6E48);
            b.Landscape((x, z) =>
            {
                float land = 5f + CityMath.Fractal(x / 90f, z / 90f, 5, 2) * 0.6f + CityMath.Smooth(-150f, -330f, z) * 2f, shore = Shore(x, z);
                float steep = CityMath.Smooth(-4f, 1.5f, shore), flat = CityMath.Smooth(-34f, 16f, shore);
                return CityMath.Lerp(-8f, land, CityMath.Lerp(steep, flat, CityMath.Smooth(-196f, -222f, x)));
            }, paving);
            bool InPalace(float x, float z) => In(x, z, TOMB_X, 138f, 66f, 66f);
            bool InPeople(float x, float z) => In(x, z, PEOPLE_X, PEOPLE_Z + 8f, 54f, 52f);
            b.Cover(earth, (x, z, h) => CityMath.Fractal(x / 50f, z / 50f, 9, 2) > 0.62f || In(x, z, MARKET_X, MARKET_Z, 54f, 52f));
            b.Cover(grass, (x, z, h) => InPalace(x, z) || InPeople(x, z) || In(x, z, FIELD_X, FIELD_Z, 66f, 56f) || In(x, z, CHURCH_X, CHURCH_Z, 30f, 42f) || Away(x, z, TOWER_X, TOWER_Z) < 46f || Shore(x, z) < 22f && x < -200f);
            b.Cover(tiles, (x, z, h) => InPalace(x, z) && (Math.Abs(x - TOMB_X) < 6f || Away(x, z, TOMB_X, TOMB_Z) < 23f) || InPeople(x, z) && z > PEOPLE_Z + 20f && Math.Abs(x - PEOPLE_X) < 26f || Away(x, z, TOWER_X, TOWER_Z) < 31f || In(x, z, STATION_X - 24f, STATION_Z, 15f, 28f));
            b.Cover(dock, (x, z, h) => x > 90f && Shore(x, z) < 38f);
            b.Cover(bed, (x, z, h) => h < 1f);
            b.NoHouses = (x, z) => Shore(x, z) < (x > 90f ? 40f : 18f) || InPalace(x, z) || InPeople(x, z) || In(x, z, MARKET_X, MARKET_Z, 56f, 54f) || In(x, z, FIELD_X, FIELD_Z, 68f, 58f) || In(x, z, CHURCH_X, CHURCH_Z, 32f, 44f) || Away(x, z, TOWER_X, TOWER_Z) < 48f || In(x, z, STATION_X, STATION_Z, 40f, 32f) || In(x, z, -52f, 82f, 18f, 17f) || In(x, z, 40f, 90f, 18f, 18f) || In(x, z, 132f, 8f, 17f, 17f) || In(x, z, TOMB_X, 70f, 20f, 18f);

            string[] signs = { "NGANDA", "CHEZ MAMA", "COIFFURE", "PHARMACIE", "HOTEL", "POISSON", "MUSIQUE", "PAGNES", "BAR", "ALIMENTATION", "BIERE", "MANIOC" };
            int[] shops = { b.Shops(0x3A4450, 0xE9B93A), b.Shops(0x2F5FA0, 0xF0EBDF), b.Shops(0x2F6A4A, 0xC9302E), b.Shops(0x8A3A30, 0xF2C92E) };
            int[] sheets = { b.Corrugated(0x9A5A40), b.Corrugated(0x8A8F90), b.Corrugated(0x4F7A8A), b.Corrugated(0xA87A5A) };
            int[] flat = { b.Concrete(0xB5AC98), b.Concrete(0xA39A86) };
            var home = new CityStyle
            {
                Walls = new[] { b.Plaster(0xE9C47A), b.Plaster(0x8FBFC9), b.Plaster(0xE39A6A), b.Plaster(0xA9C98A), b.Plaster(0xEFE2C4), b.Plaster(0xE3A0A0) }, Shops = shops, Signs = signs, Roof = CityRoof.Hip, Roofs = sheets, Trim = white, Accents = new[] { b.Paint(0x3F6FA0), b.Paint(0x3F7A5A), b.Paint(0x8A3A30) }, Inside = b.Plaster(0xEAE0C8),
                Window = CityWindow.Shutters, MinFloors = 1, MaxFloors = 2, MinWidth = 10f, MaxWidth = 15f, MinDepth = 8f, MaxDepth = 11f, Sidewalk = 3.6f, Behind = 0.8f, Alleys = 0.18f, Tables = 0.5f,
            };
            var town = new CityStyle
            {
                Walls = new[] { b.Concrete(0xCDC3AE), b.Plaster(0xEFE6D0), b.Windows(0xDDD2BA), b.Plaster(0xE3C08A), b.Plaster(0xC0CDBE), b.Glass(0x6F98A0, 0xDDD9CB) }, Shops = shops, Signs = signs, Roofs = flat, Trim = white, Accents = new[] { b.Paint(0x4A6A7A), b.Paint(0x8A6A4A) }, Inside = b.Plaster(0xEFE6D0),
                Window = CityWindow.Balconies, MinFloors = 3, MaxFloors = 8, MinWidth = 14f, MaxWidth = 21f, Sidewalk = 5.5f, Behind = 0.5f, Alleys = 0.18f, Coolers = 0.5f, Banners = 0.4f, Tables = 0.3f, Others = new[] { home }, Mix = 0.25f,
            };
            b.Horizon(b.Grass(0x62904A, 0x507A3C), home, 0.02f);
            b.NoDistantHouses = (x, z) => z > 170f;

            CityRoad Way(float width, CityStyle style, params float[] spots) => b.Road(width, style, asphalt, paving, spots);
            CityRoad Lane(float width, CityStyle style, params float[] spots) => b.Road(width, style, cobbles, earth, spots);
            var june = Way(28f, town, -384f, BOULEVARD - 6f, -232f, BOULEVARD, -84f, BOULEVARD, 0f, BOULEVARD, 84f, BOULEVARD, 170f, BOULEVARD, 222f, BOULEVARD + 6f);
            Way(16f, town, 222f, BOULEVARD + 6f, 222f, 118f, 300f, 120f, 308f, 30f, 222f, 24f, 222f, BOULEVARD + 6f);
            Way(14f, town, 308f, 30f, 384f, 28f);
            // Along the river
            var river = Way(14f, null, -232f, BOULEVARD, -232f, 128f, -88f, 128f);
            Way(14f, town, -84f, BOULEVARD, -84f, 128f, -80f, 184f, 0f, 182f, 84f, 168f, 170f, 166f, 222f, 160f, 222f, 118f);
            Way(14f, null, 222f, 160f, 300f, 158f, 384f, 156f);
            Way(13f, null, 110f, 167f, 112f, 200f);
            Way(13f, town, 0f, BOULEVARD, 0f, 120f, 0f, 182f);
            Way(13f, town, -84f, 120f, 0f, 120f, 84f, 118f, 170f, 114f, 222f, 112f);
            Way(13f, town, 84f, BOULEVARD, 84f, 168f);
            Way(13f, town, 170f, BOULEVARD, 170f, 166f);
            // South of the boulevard
            Way(14f, home, -384f, -66f, -290f, -68f, -130f, -70f, 0f, -96f, 112f, -98f, 170f, -92f, 270f, -90f, 384f, -90f);
            var liberation = Way(18f, town, -130f, BOULEVARD, -130f, -70f, -130f, -210f, -126f, -290f, -126f, -384f);
            Way(14f, town, 0f, BOULEVARD, 0f, -96f, 2f, -200f, 0f, -290f, 0f, -384f);
            Way(14f, town, 112f, BOULEVARD, 112f, -98f);
            Way(14f, home, 170f, BOULEVARD, 170f, -92f, 168f, -196f, 170f, -290f, 170f, -384f);
            Way(14f, home, 270f, 26f, 270f, -90f, 268f, -196f, 270f, -290f);
            Way(13f, home, -290f, BOULEVARD - 2f, -290f, -68f, -290f, -206f, -288f, -290f, -288f, -384f);
            Way(13f, home, -210f, BOULEVARD, -210f, -69f);
            Way(13f, home, -290f, -206f, -130f, -210f);
            Way(13f, home, 168f, -196f, 268f, -196f, 384f, -196f);
            Way(14f, null, 2f, -184f, 30f, -190f, TOWER_X - 30f, TOWER_Z + 24f);
            Way(14f, null, TOWER_X + 30f, TOWER_Z + 24f, 130f, -200f, 168f, -196f);
            Way(14f, null, Circle(TOWER_X, TOWER_Z, 40f));
            Way(15f, home, -384f, -290f, -288f, -290f, -126f, -290f, 0f, -290f, TOWER_X, -290f, 170f, -290f, 270f, -290f, 384f, -290f);
            Way(13f, null, TOWER_X, TOWER_Z - 40f, TOWER_X, -290f);
            Way(13f, home, 112f, -98f, 113f, -150f, 168f, -152f);
            // Small streets of sand
            Lane(7f, home, -250f, -290f, -250f, -207f);
            Lane(7f, home, -170f, -290f, -170f, -209f);
            Lane(7f, home, -250f, -68f, -250f, BOULEVARD);
            Lane(7f, home, -170f, -70f, -170f, BOULEVARD);
            Lane(7f, home, -290f, -10f, -210f, -10f, -130f, -10f);
            Lane(7f, home, 220f, -90f, 220f, 24f);
            Lane(7f, home, 170f, -30f, 220f, -30f, 270f, -30f);
            Lane(7f, home, -62f, -290f, -62f, -330f, 0f, -332f);

            var wall = new float[36];
            for (int i = 0; i < 18; i++)
            {
                wall[i * 2] = -192f + i * 33.8f;
                wall[i * 2 + 1] = 213.4f + 9f * CityMath.Sin(wall[i * 2] * 1.1f + 20f) - 12f * CityMath.Smooth(-120f, -260f, wall[i * 2]);
            }
            b.Quay(stone, 5f, wall);
            float Edge(float x) => 214f + 9f * CityMath.Sin(x * 1.1f + 20f) - 12f * CityMath.Smooth(-120f, -260f, x);
            b.CoastRamp(-270f, Edge(-270f) - 16f, -270f, Edge(-270f) + 18f, b.Planks(0x8A6A48));
            b.CoastRamp(-104f, Edge(-104f) - 8f, -104f, Edge(-104f) + 16f, stone, CityVehicleType.AttackBoat);
            b.CoastRamp(60f, Edge(60f) - 8f, 60f, Edge(60f) + 16f, stone);
            b.CoastRamp(146f, Edge(146f) - 8f, 146f, Edge(146f) + 16f, dock, CityVehicleType.AttackBoat);

            int limete = b.Point("Limete Tower", TOWER_X + 2f, TOWER_Z + 42f, -1, 8f);
            int lemba = b.Point("Lemba", 170f, -290f, 0, 12f, 18f, 90f);
            int kasavubu = b.Point("Kasa Vubu", 0f, -290f, -1, 9f);
            int martyrs = b.Point("Stade des Martyrs", FIELD_X + 60f, FIELD_Z + 46f, -1, 7f);
            int bandal = b.Point("Bandalungwa", -288f, -250f, -1, 9f);
            int people = b.Point("Palais du Peuple", PEOPLE_X, PEOPLE_Z + 42f, -1, 9f);
            int victory = b.Point("Matonge", 168f, -176f, -1, 8f);
            int market = b.Point("Grand Marche", MARKET_X, MARKET_Z, -1, 7f);
            int kintambo = b.Point("Kintambo", -250f, 42f, -1, 9f);
            int june30 = b.Point("Boulevard", 0f, BOULEVARD + 4f, -1, 9f);
            int station = b.Point("Gare Centrale", STATION_X - 28f, STATION_Z, -1, 8f);
            int beach = b.Point("Beach Ngobila", 110f, 184f, -1, 9f);
            int ngaliema = b.Point("Ngaliema", -270f, 156f, -1, 9f);
            int nation = b.Point("Palais de la Nation", TOMB_X + 30f, 150f, 1, 9f, 18f, 90f);
            b.Link(lemba, limete, lemba, victory, lemba, kasavubu, limete, kasavubu, limete, people, limete, victory, kasavubu, bandal, kasavubu, people, bandal, martyrs, martyrs, people, martyrs, kintambo, people, market, victory, market, victory, station, market, june30, market, station, kintambo, june30, kintambo, ngaliema, june30, nation, june30, beach, station, beach, beach, nation, ngaliema, nation);
            b.LinkByWater(ngaliema, beach);

            Tomb(b, white);
            b.DomeHall(TOMB_X, PALACE_Z + 8f, 0f, 74f, 30f, 13f, 7f, b.Plaster(0xEFE8D6), b.Stone(0xF0EBDC), b.Paint(0x8FA39A));
            People(b, white);
            Tower(b);
            Market(b, white);
            Station(b, white);
            Cathedral(b, CHURCH_X, CHURCH_Z + 2f, 0f, 24f, 54f, 15f, b.Windows(0xEFE6D2, 0x4A4640), b.Plaster(0xEFE6D2), b.Corrugated(0xA8563C), 1, 34f, 10f, b.Paint(0x8A4A36));
            Bowl(b, FIELD_X, FIELD_Z, 0f, 118f, 96f, 15f, b.Paint(0x2F7FC4), b.Paint(0xF2C92E), b.Concrete(0xCDC3AE), b.Paint(0xC9302E), b.Grass(0x5FA048, 0x4F8C3C), 13f);
            Goals(b, FIELD_X, FIELD_Z, 0f, 62f);
            // The offices at the boulevard
            b.Skyscraper(-52f, 82f, 26f, 22f, 92f, b.Windows(0xE9E0CC, 0x4A6470), white, 2);
            b.Skyscraper(40f, 90f, 24f, 24f, 76f, b.Glass(0x5F8FA0, 0xE0DACA), white, 1);
            b.Skyscraper(132f, 8f, 22f, 22f, 64f, b.Windows(0xD9C6A0, 0x4A5A5E), white, 1);
            b.Market(136f, -126f, 90f, 1, 4, 0xC9302E, 0xE9B93A, 0x2F7FC4, 0x3F8A5A);
            b.Market(-250f, 88f, 0f, 1, 3, 0xC9302E, 0xE9B93A, 0x2F7FC4);
            // The port
            foreach (float x in new[] { 176f, 250f, 300f })
                b.HarborCrane(x, Edge(x) - 12f, 0f, x == 250f ? 0xE9A22E : 0x3E6FA8);
            for (int i = 0; i < 12; i++)
                b.Container(146f + i % 6 * 27f, 178f + i / 6 * 6f, 90f, b.Random.Pick(0xC9302E, 0x3E7FC4, 0x3F8A5A, 0xE98A3A), b.Random.Range(1, 3));
            Barge(b, 292f, Edge(292f) + 17f, 90f);
            Barge(b, 10f, Edge(10f) + 18f, 90f);
            Barge(b, -60f, 292f, 82f);
            Athens.Ferry(b, 116f, Edge(116f) + 24f, 0f, 0x2F6FB0);
            b.Ship(210f, 320f, 88f, 80f, 0x7A3A2E, true);
            for (int i = 0; i < 7; i++)
                Canoe(b, -290f + i * 24f, 232f + i % 3 * 13f, 20f + i * 50f);

            Army(b, lemba, nation, new[] { people, june30 }, new[] { limete, kintambo, station }, new[] { kasavubu, beach }, new[] { bandal, victory, martyrs, ngaliema });
            b.VehicleAt(CityVehicleType.TransportHelicopter, 212f, -250f, 0f);
            b.VehicleAt(CityVehicleType.TransportHelicopter, TOMB_X - 42f, 148f, 180f);
            b.Turret(CityTurretType.AntiAir, PEOPLE_X + 34f, PEOPLE_Z + 44f, 0f);
            b.Turret(CityTurretType.AntiTank, PEOPLE_X - 34f, PEOPLE_Z + 46f, 0f);
            b.Turret(CityTurretType.MachineGun, TOMB_X + 20f, TOMB_Z - 32f, 180f);
            b.Turret(CityTurretType.AntiAir, TOMB_X + 54f, 184f, 0f);
            b.Turret(CityTurretType.AntiTank, 132f, 186f, 0f);
            b.Turret(CityTurretType.MachineGun, -284f, 172f, 0f);
            b.Turret(CityTurretType.MachineGun, TOWER_X - 24f, TOWER_Z + 20f, 300f);

            b.Avenue(june, CityTree.Palm, 17f, 3f, 1.1f);
            b.Avenue(liberation, CityTree.Round, 17f, 3f, 1f);
            b.Avenue(river, CityTree.Palm, 15f, 3f, 1.1f);
            b.Life(grass, CityTree.Round, 0.3f, new[] { 0xF2C22E, 0xF2C22E, 0xF2C22E, 0xF0EDE4, 0xB9BEC2, 0x2F62B0 }, b.FoodCart, b.FoodCart, b.Kiosk, b.Planter);
            b.Scatter(50, TOMB_X, 138f, 88f, 7f, (x, z) => b.Tree(b.Random.Pick(CityTree.Palm, CityTree.Round, CityTree.Flame), x, z, 1.1f), (x, z) => InPalace(x, z) && Math.Abs(x - TOMB_X) > 26f && Away(x, z, TOMB_X + 30f, 150f) > 13f && Away(x, z, TOMB_X - 42f, 148f) > 14f);
            b.Scatter(40, -280f, 170f, 70f, 7f, (x, z) => b.Tree(b.Random.Pick(CityTree.Palm, CityTree.Round, CityTree.Banyan), x, z, 1.1f), (x, z) => Shore(x, z) > 6f && Away(x, z, -270f, 156f) > 14f && x < -244f && z > 110f);
            b.Scatter(30, FIELD_X, FIELD_Z, 84f, 7f, (x, z) => b.Tree(CityTree.Round, x, z, 1f), (x, z) => In(x, z, FIELD_X, FIELD_Z, 64f, 54f) && Away(x, z, FIELD_X + 60f, FIELD_Z + 46f) > 12f);

            b.Map.Radius = 326f;
            b.Map.Sky = new CitySky { Sun = 0xFFE8C2, SunPitch = 48f, SunYaw = 40f, Sky = 0x78B0D4, Fog = 0xDCE0D4, FogDensity = 0.0014f };
            b.Map.Eye = new V3(-140f, 30f, 34f);
            b.Map.Target = new V3(-158f, 15f, 122f);
            return b.Finish();
        }

        /// <summary>
        /// The tomb of the president: four white arms that rise from the corners and hold a star, over the grave
        /// </summary>
        private static void Tomb(CityBuilder b, int white)
        {
            int marble = b.Stone(0xEFEBE0), gold = b.Paint(0xE0AE2E), blue = b.Paint(0x2F7FC4), glass = b.Paint(0x8FB8C4), bronze = b.Paint(0x5A4A34);
            b.Landmark(TOMB_X, TOMB_Z, 180f, 34f, 34f, () =>
            {
                for (int i = 0; i < 3; i++)
                    b.Cylinder(0f, i == 0 ? -1f : i * 0.5f, 0f, 16f - i * 2f, i == 0 ? 1.5f : 0.5f, marble, 32);
                // Each arm bends in and ends in a hand with five fingers.
                for (int i = 0; i < 4; i++)
                    b.At(0f, 1f, 0f, i * 90f + 45f, () =>
                    {
                        V3[] line = { new V3(0f, 0f, -11f), new V3(0f, 5f, -10.6f), new V3(0f, 9.4f, -9f), new V3(0f, 12.6f, -6.6f), new V3(0f, 14.6f, -4.4f) };
                        float[] wide = { 4.2f, 3.6f, 3f, 2.5f, 2.2f };
                        for (int k = 0; k + 1 < line.Length; k++)
                            b.Beam(line[k], line[k + 1], (wide[k] + wide[k + 1]) / 2f, 1.3f, white, k < 2);
                        for (int f = 0; f < 5; f++)
                        {
                            float x = (f - 2f) * 0.55f, high = f == 0 || f == 4 ? 1.4f : 2.2f;
                            b.Beam(new V3(x * 0.9f, 14.4f, -4.6f), new V3(x * 1.5f, 14.8f + high, -2.8f - f % 2 * 0.2f), 0.42f, 0.42f, white, false);
                        }
                    });
                b.Cylinder(0f, 15.6f, 0f, 4.4f, 0.5f, glass, 20, false);
                b.Cylinder(0f, 16.1f, 0f, 0.3f, 2f, gold, 8, false);
                for (int face = 0; face < 2; face++)
                    for (int i = 0; i < 5; i++)
                    {
                        float a = i * 72f, side = face == 0 ? -1f : 1f;
                        V3 At(float turn, float radius) => new V3(CityMath.Sin(turn) * radius, 20.6f + CityMath.Cos(turn) * radius, side * 0.3f);
                        b.Panel(new V3(0f, 20.6f, side * 0.7f), At(a + side * 36f, 1.2f), At(a, 3f), At(a - side * 36f, 1.2f), gold);
                    }
                b.Box(0f, 1f, 0f, 2.6f, 1.3f, 4.6f, marble);
                b.Box(0f, 2.3f, 0f, 2f, 0.2f, 4f, blue, -1, 0f, false);
            });
            // The man himself stands in front, with his hand up.
            b.OnGround(TOMB_X, TOMB_Z - 26f, 180f, () =>
            {
                b.Box(0f, -0.5f, 0f, 4f, 4.4f, 4f, marble);
                foreach (float x in new[] { -0.45f, 0.45f })
                    b.Box(x, 3.9f, 0f, 0.7f, 2.4f, 0.8f, bronze, -1, 0f, false);
                b.Taper(0f, 6.3f, 0f, 1.7f, 1f, 2.4f, 2.1f, 1.1f, bronze, -1, 0f, false);
                b.Dome(0f, 8.9f, 0f, 0.55f, 1.2f, bronze, 10, false);
                b.Beam(new V3(1f, 8.4f, 0f), new V3(1.9f, 10.6f, -0.5f), 0.45f, 0.45f, bronze, false);
                b.Beam(new V3(-1f, 8.4f, 0f), new V3(-1.3f, 6.2f, -0.2f), 0.45f, 0.45f, bronze, false);
            });
            b.Reserve(TOMB_X, TOMB_Z - 26f, 4.4f, 4.4f);
            Flag(b, TOMB_X + 14f, TOMB_Z - 24f, 90f, 18f, false, 0x3E9FE0, 0xC9302E, 0x3E9FE0);
        }

        // The parliament: a wide white hall with tall pillars all around under a flat roof
        private static void People(CityBuilder b, int white)
        {
            int wall = b.Windows(0xE9E0CC, 0x4A6470), pale = b.Plaster(0xF0EADA), roof = b.Paint(0xC9A85A), pane = b.Paint(0x4A6470), flat = b.Concrete(0xC9C0AC);
            b.Landmark(PEOPLE_X, PEOPLE_Z - 8f, 180f, 98f, 52f, () =>
            {
                b.Box(0f, -1f, 0f, 92f, 2.2f, 46f, flat);
                foreach (float turn in new[] { 0f, 180f })
                    b.At(0f, 0f, 0f, turn, () => b.Ramp(0f, -0.1f, -24.6f, 46f, 1.3f, 3.4f, flat));
                foreach (float x in new[] { -1f, 1f })
                    b.Hall(x * 31f, 1f, 2f, 26f, 11f, 32f, wall, flat);
                b.Hall(0f, 1f, 4f, 38f, 17f, 32f, wall, flat);
                foreach (float x in new[] { -1f, 1f })
                    b.Box(x * 31f, 12f, 1f, 28f, 1.4f, 37f, roof, flat);
                b.Box(0f, 18f, 2f, 42f, 2f, 40f, roof, flat);
                b.Box(0f, 20f, 4f, 24f, 4f, 20f, pale, flat);
                b.Box(0f, 24f, 4f, 26f, 0.9f, 22f, roof, flat);
                for (int i = 0; i < 9; i++)
                    b.Box(-18f + i * 4.5f, 1f, -16.4f, 1.1f, 17f, 1.3f, white);
                foreach (float x in new[] { -1f, 1f })
                    for (int i = 0; i < 7; i++)
                        b.Box(x * (21f + i * 3.8f), 1f, -16f, 0.8f, 11f, 1f, white);
                b.Slab(0f, 1f, -12f, 14f, 9f, 0.16f, pane);
            });
            Flag(b, PEOPLE_X, PEOPLE_Z + 26f, 90f, 20f, false, 0x3E9FE0, 0xC9302E, 0x3E9FE0);
        }

        /// <summary>
        /// The tower of Limete: four tall tubes of concrete around each other, with a hanging ring and a museum at the foot
        /// </summary>
        private static void Tower(CityBuilder b)
        {
            int concrete = b.Concrete(0xC4BBA8), dark = b.Paint(0x4A4E50), pale = b.Paint(0xDDD6C6), glass = b.Glass(0x6F98A0, 0xDDD9CB), steel = b.Paint(0xA9B0B4), red = b.Paint(0xC9302E);
            b.Landmark(TOWER_X, TOWER_Z, 0f, 56f, 56f, () =>
            {
                b.Cylinder(0f, -1.4f, 0f, 27f, 2.2f, concrete, 36);
                foreach (float turn in new[] { 0f, 90f, 180f, 270f })
                    b.At(0f, 0f, 0f, turn, () => b.Ramp(0f, -0.3f, -28.2f, 9f, 1.2f, 3.2f, concrete));
                float[] high = { 138f, 128f, 118f, 108f };
                for (int i = 0; i < 4; i++)
                    b.At(0f, 0.8f, 0f, i * 90f + 45f, () =>
                    {
                        // Each tube is open toward the outside.
                        b.Cylinder(0f, 0f, -6.4f, 4.6f, high[i], concrete, 18);
                        b.Box(0f, 4f, -10.9f, 2.4f, high[i] - 10f, 0.5f, dark, -1, 0f, false);
                        for (int k = 0; k < (int)(high[i] / 6f) - 1; k++)
                            b.Box(0f, 6f + k * 6f, -11f, 3.4f, 1.6f, 0.7f, pale, -1, 0f, false);
                        b.Cylinder(0f, high[i], -6.4f, 5f, 1f, pale, 18, false);
                    });
                b.Cylinder(0f, 0.8f, 0f, 5f, 146f, pale, 16);
                // The ring with the view
                b.Round(0f, 88f, 0f, 30, pale, false, 11f, 0f, 15f, 3f, 15f, 4f);
                b.Cylinder(0f, 92f, 0f, 14.4f, 3f, dark, 30, false);
                b.Cylinder(0f, 95f, 0f, 15f, 1.2f, pale, 30, false);
                for (int i = 0; i < 5; i++)
                    b.Box(0f, 146.8f + i * 5f, 0f, 1.6f - i * 0.26f, 5f, 1.6f - i * 0.26f, i % 2 == 0 ? red : steel, -1, 0f, false);
                foreach (float turn in new[] { 45f, 135f, 225f, 315f })
                    b.At(0f, 0.8f, 0f, turn, () =>
                    {
                        b.Hall(0f, -0.4f, -18.4f, 13f, 8f, 9f, glass, concrete);
                        b.Box(0f, 7.6f, -18.4f, 14f, 0.8f, 10.4f, pale, -1, 0f, false);
                    });
            });
        }

        // Roofs of concrete like umbrellas, each on one foot, with stalls below
        private static void Market(CityBuilder b, int white)
        {
            int concrete = b.Concrete(0xD3C9B2), pale = b.Paint(0xE9E0CC);
            int[] colors = { 0xC9302E, 0xE9B93A, 0x3F8A5A, 0x2F7FC4, 0xE98A3A };
            for (int row = 0; row < 5; row++)
                for (int i = 0; i < 5; i++)
                {
                    float x = MARKET_X - 38f + i * 19f, z = MARKET_Z - 36f + row * 18f;
                    if (row == 2 && i == 2)
                        continue;
                    b.OnGround(x, z, 0f, () =>
                    {
                        b.Box(0f, -0.6f, 0f, 1.1f, 6f, 1.1f, concrete);
                        b.Taper(0f, 4.6f, 0f, 1.2f, 1.2f, 2.2f, 16f, 15f, pale, concrete);
                        b.Box(0f, 6.8f, 0f, 16.4f, 0.5f, 15.4f, (row + i) % 3 == 0 ? white : pale);
                    });
                    b.Reserve(x, z, 1.6f, 1.6f);
                    b.Stall(x - 4.4f, z, 90f, colors[(row + i) % 5]);
                    if ((row + i) % 2 == 0)
                        b.Stall(x + 4.4f, z, 270f, colors[(row * 2 + i + 1) % 5]);
                }
        }

        // The station in white and yellow with its name on the roof
        private static void Station(CityBuilder b, int white)
        {
            int wall = b.Windows(0xF0E6CC, 0x4A5A5E), plain = b.Plaster(0xE9C47A), flat = b.Concrete(0xC4BBA8), dark = b.Paint(0x3A3F42), face = b.Paint(0xF4F0E2), blue = b.Paint(0x2F6FB0);
            b.Landmark(STATION_X, STATION_Z, 90f, 58f, 30f, () =>
            {
                b.Hall(0f, -1f, 3f, 56f, 11f, 18f, wall, flat);
                b.Box(0f, 10f, 3f, 57.4f, 0.9f, 19.4f, white, flat);
                b.Box(-14f, -1f, -5f, 8f, 23f, 8f, plain);
                b.Box(-14f, 22f, -5f, 9f, 0.9f, 9f, white);
                for (int side = 0; side < 4; side++)
                    b.At(-14f, 0f, -5f, side * 90f, () =>
                    {
                        b.Disc(0f, 17.6f, -4.1f, 2.4f, dark, 20);
                        b.Disc(0f, 17.6f, -4.18f, 2.1f, face, 20);
                        b.Box(0f, 17.5f, -4.26f, 0.2f, 1.7f, 0.08f, dark, -1, 0f, false);
                        b.Box(0.6f, 17.4f, -4.26f, 1.3f, 0.2f, 0.08f, dark, -1, 0f, false);
                    });
                b.Box(8f, 5.6f, -9f, 34f, 0.6f, 7f, white);
                for (int i = 0; i < 6; i++)
                    b.Box(-7.4f + i * 6.2f, -0.5f, -11.8f, 0.6f, 6.2f, 0.6f, plain);
                b.Sign("GARE CENTRALE", 9f, 11.4f, -6f, 0f, 2.2f, blue);
                b.Box(9f, 10.8f, -5.8f, 30f, 0.5f, 0.3f, white, -1, 0f, false);
            });
        }

        // A barge with people and freight under colored roofs, and its push boat
        private static void Barge(CityBuilder b, float x, float z, float yaw)
        {
            int hull = b.Paint(0x6A4A3A), deck = b.Concrete(0x8A7F70), white = b.Paint(0xF0EBDC), dark = b.Paint(0x2E3438), blue = b.Paint(0x2F62A0);
            b.At(x, 0f, z, yaw, () =>
            {
                b.Box(0f, -2f, -6f, 9f, 3.6f, 34f, hull, deck);
                b.Taper(0f, -2f, -25f, 7f, 2f, 3.6f, 9f, 6f, hull, deck, 0f, true, 0f, -1f);
                for (int i = 0; i < 5; i++)
                {
                    b.Box(i % 2 == 0 ? -1.4f : 1.2f, 1.6f, -19f + i * 6.4f, 5f, 1.8f, 3.6f, b.Paint(new[] { 0xC9302E, 0xE9A22E, 0x3F8A5A, 0x2F7FC4, 0x8A6A48 }[i]));
                    if (i % 2 == 1)
                    {
                        foreach (float side in new[] { -3.6f, 3.6f })
                            b.Cylinder(side, 1.6f, -19f + i * 6.4f, 0.1f, 3.6f, dark, 6);
                        b.Box(0f, 5.2f, -19f + i * 6.4f, 8f, 0.2f, 6f, i == 1 ? blue : white, -1, 0f, false);
                    }
                }
                b.Box(0f, -2f, 18f, 7f, 3.8f, 13f, blue, deck);
                b.Box(0f, 1.8f, 18f, 5.6f, 2.8f, 8f, white);
                b.Box(0f, 4.6f, 16.6f, 4.4f, 2.6f, 4f, white);
                b.Box(0f, 5.6f, 14.56f, 3.8f, 1.1f, 0.1f, dark, -1, 0f, false);
                b.Cylinder(0f, 4.6f, 21f, 0.6f, 3.4f, dark, 8, false);
            });
            b.Reserve(x, z, 10f, 54f, yaw);
        }

        // A long canoe made of one tree
        private static void Canoe(CityBuilder b, float x, float z, float yaw)
        {
            int wood = b.Paint(0x6A4A30), inside = b.Paint(0x4A3424);
            b.At(x, 0f, z, yaw, () =>
            {
                b.Box(0f, -0.3f, 0f, 1.1f, 0.7f, 6f, wood, inside);
                foreach (float end in new[] { -1f, 1f })
                    b.Taper(0f, -0.3f, end * 3.9f, 1.1f, 1.8f, 0.7f, 1.1f, 2.4f, wood, inside, 0f, true, 0f, end * 0.3f);
                b.Box(0f, 0.3f, -0.8f, 1.1f, 0.12f, 0.4f, wood, -1, 0f, false);
                b.Box(0f, 0.3f, 1.6f, 1.1f, 0.12f, 0.4f, wood, -1, 0f, false);
            });
            b.Reserve(x, z, 2f, 10f, yaw);
        }
    }
}

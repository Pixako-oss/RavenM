using System;
using static RavenM.Cities.Layouts.Shared;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Stockholm on its islands: the narrow streets of Gamla Stan in the middle, the City Hall at the water, the cliffs of Soder in the
    /// south, and Djurgarden with the old warship and the fair in the east.
    /// </summary>
    public static class Stockholm
    {
        private const float HALL_X = -174f, HALL_Z = 34f, GLOBE_X = 224f, GLOBE_Z = -262f, CLIFF = -170f, EAST_X = 284f, EAST_Z = 4f;

        // The part of an island with soft corners: 1 on its shore
        private static float Part(float x, float z, float cx, float cz, float rx, float rz) => (float)Math.Pow(Math.Pow(Math.Abs(x - cx) / rx, 3) + Math.Pow(Math.Abs(z - cz) / rz, 3), 1.0 / 3.0);

        private static float Island(float x, float z, float cx, float cz, float rx, float rz) => (1f - Part(x, z, cx, cz, rx, rz)) * Math.Min(rx, rz);

        private static float[] Ring(float cx, float cz, float rx, float rz)
        {
            var spots = new float[50];
            for (int i = 0; i <= 24; i++)
            {
                float sin = CityMath.Sin(i * 15f), cos = CityMath.Cos(i * 15f), r = 1f / (float)Math.Pow(Math.Pow(Math.Abs(sin), 3) + Math.Pow(Math.Abs(cos), 3), 1.0 / 3.0);
                spots[i * 2] = cx + sin * r * rx;
                spots[i * 2 + 1] = cz + cos * r * rz;
            }
            return spots;
        }

        private static float Shore(float x, float z)
        {
            float north = z - CityMath.Lerp(-6f + 6f * CityMath.Sin(x * 1.4f), 98f + 5f * CityMath.Sin(x * 1.1f + 40f), CityMath.Smooth(-146f, -116f, x));
            float south = -150f + 4f * CityMath.Sin(x * 1.3f) - z, islands = Math.Max(Island(x, z, -10f, -20f, 84f, 64f), Island(x, z, -130f, -40f, 28f, 32f));
            islands = Math.Max(islands, Math.Max(Island(x, z, 128f, -10f, 40f, 50f), Island(x, z, EAST_X + 24f, EAST_Z, 128f, 66f)));
            return Math.Max(Math.Max(north, south), islands);
        }

        // The roads from the bridges climb slowly, and everywhere else there are cliffs.
        private static float Pass(float x) => CityMath.Smooth(22f, 62f, Math.Min(Math.Abs(x - 10f), Math.Abs(x + 262f)));

        private static float Heights(float x, float z) => 14f * CityMath.Lerp(CityMath.Smooth(-176f, -296f, z), CityMath.Smooth(CLIFF, CLIFF - 15f, z), Pass(x));

        public static CityMap Build()
        {
            var b = new CityBuilder("stockholm", "Stockholm", 1252);
            b.Grows(CityTree.Round, CityTree.Birch, CityTree.Round, CityTree.Oak);
            b.Grows(CityTree.Pine, CityTree.Fir, CityTree.Pine);
            b.Meadow = new CityMeadow { Height = 0.35f, Flowers = new[] { 0x6A7AD0, 0xF2EFE2, 0xE9C84B }, Blooming = 0.1f };
            int stone = b.Stone(0xA9A59C), paving = b.Paving(0xB0ACA2), asphalt = b.Asphalt, cobbles = b.Cobbles(0x85807A), grass = b.Grass(0x6F9C4A, 0x5A853C), rock = b.Stone(0x8F8A84), bed = b.Dirt(0x5A594C, 0x4A4A40), white = b.Paint(0xF2F0E8), copper = b.Corrugated(0x6FA08A), gold = b.Paint(0xE0B03A), deck = b.Concrete(0xB5B2A8), black = b.Paint(0x2E3234);
            b.Landscape((x, z) =>
            {
                float land = 5f + CityMath.Fractal(x / 80f, z / 80f, 5, 2) * 0.5f + Heights(x, z) + Hill(x, z, 128f, -14f, 10f, 34f, 3f) + Hill(x, z, 350f, 0f, 16f, 60f, 8f);
                return CityMath.Lerp(-8f, land, CityMath.Smooth(-3f, 1.5f, Shore(x, z)));
            }, paving);
            bool InPark(float x, float z) => In(x, z, 76f, 136f, 17f, 26f) || In(x, z, 200f, 246f, 32f, 24f);
            bool InEast(float x, float z) => x > 196f && Math.Abs(z - EAST_Z) < 74f;
            b.Cover(grass, (x, z, h) => InEast(x, z) || InPark(x, z) || In(x, z, 128f, -10f, 44f, 54f) || Away(x, z, 96f, -250f) < 30f || z < -300f && Pass(x) > 0.9f);
            b.Cover(rock, (x, z, h) => z < CLIFF + 1f && z > CLIFF - 17f && Pass(x) > 0.25f);
            b.Cover(bed, (x, z, h) => h < 0.4f);
            b.Wild = (x, z) => z < CLIFF + 2f && z > CLIFF - 17f && Pass(x) > 0.3f;
            b.NoHouses = (x, z) => Shore(x, z) < 9f || z < CLIFF + 4f && z > CLIFF - 25f && Pass(x) > 0.1f || InPark(x, z) || InEast(x, z) || In(x, z, HALL_X, HALL_Z, 40f, 36f) || In(x, z, 26f, 6f, 29f, 22f) || In(x, z, -30f, -10f, 12f, 13f) || In(x, z, 4f, -50f, 13f, 20f) || x < -98f && x > -164f && z < -4f && z > -80f || In(x, z, 128f, -10f, 50f, 60f) || Away(x, z, GLOBE_X, GLOBE_Z) < 48f || Away(x, z, 96f, -250f) < 32f || Away(x, z, -10f, 190f) < 24f || In(x, z, 26f, 130f, 26f, 15f) || In(x, z, 26f, 252f, 62f, 16f) || In(x, z, 36f, -162f, 16f, 20f) || In(x, z, -92f, 138f, 26f, 18f);

            string[] signs = { "KAFFE", "BULLAR", "FISK", "BOK", "HOTELL", "GLASS", "MUSIK", "APOTEK", "VIKING", "BAGERI", "LAKRITS", "MODE" };
            int[] shops = { b.Shops(0x3A4450, 0xE9C23A), b.Shops(0x5A4438, 0xF0EBDF), b.Shops(0x2F4A42, 0x3E7FB5), b.Shops(0x4A4A44, 0xC9483E) };
            int[] tiles = { b.RoofTiles(0x8A4A38), b.RoofTiles(0x4A4A4A), b.RoofTiles(0xA05A42) };
            var old = new CityStyle
            {
                Walls = new[] { b.Plaster(0xD98A3E), b.Plaster(0xC9543A), b.Plaster(0xE3B45A), b.Plaster(0xB5483A), b.Plaster(0xE9D3A0), b.Plaster(0xC98A5A), b.Plaster(0xD9C9A8) }, Shops = shops, Signs = signs, Roof = CityRoof.Gable, Roofs = tiles, Trim = b.Paint(0xEDE4D0), Accents = new[] { b.Paint(0x3F5A4A), b.Paint(0x5A3A2E) }, Inside = b.Plaster(0xEFE4CC),
                Window = CityWindow.Sills, MinFloors = 3, MaxFloors = 5, MinWidth = 7f, MaxWidth = 11f, MinDepth = 8f, MaxDepth = 10f, Sidewalk = 1.4f, Behind = 0.9f, Alleys = 0.06f, Tables = 0.5f,
            };
            var town = new CityStyle
            {
                Walls = new[] { b.Plaster(0xE6CF9A), b.Haussmann(0xE9DCC0), b.Plaster(0xD9A878), b.Brick(0xA8583E, 0xC9B094), b.Plaster(0xCFC4B0), b.Haussmann(0xD9C49E) }, Shops = shops, Signs = signs, Roof = CityRoof.Mansard, Roofs = new[] { copper, b.Corrugated(0x4A4E52), b.RoofTiles(0x8A4A38) }, Trim = white, Accents = new[] { black }, Inside = b.Plaster(0xEDE8DA),
                Window = CityWindow.French, MinFloors = 4, MaxFloors = 6, MinWidth = 14f, MaxWidth = 21f, Sidewalk = 4f, Behind = 0.7f, Alleys = 0.12f, Tables = 0.3f, Banners = 0.2f,
            };
            var wood = new CityStyle
            {
                Walls = new[] { b.Planks(0xA83F32), b.Planks(0xA83F32), b.Planks(0xE0C070), b.Plaster(0xE0B070) }, Shops = shops, Signs = signs, Roof = CityRoof.Gable, Roofs = new[] { b.RoofTiles(0x4A4A4A), b.RoofTiles(0x9A5642) }, Trim = white, Accents = new[] { white }, Inside = b.Planks(0xD9C4A0),
                Window = CityWindow.Sills, MinFloors = 2, MaxFloors = 3, MinWidth = 9f, MaxWidth = 14f, Sidewalk = 4f, Behind = 0.7f, Alleys = 0.4f, Others = new[] { town }, Mix = 0.35f,
            };
            b.Horizon(b.Grass(0x5F8A4A, 0x4C743C), town, 0.01f);

            CityRoad Way(float width, CityStyle style, params float[] spots) => b.Road(width, style, asphalt, paving, spots);
            CityRoad Lane(float width, params float[] spots) => b.Road(width, old, cobbles, paving, spots);
            // Norrmalm and Ostermalm
            var quay = Way(15f, town, -120f, 120f, -62f, 114f, -10f, 112f, 54f, 112f, 128f, 114f, 250f, 114f, 340f, 116f);
            Way(13f, town, -340f, 164f, -10f, 164f);
            Way(13f, town, 54f, 166f, 340f, 166f);
            b.Road(12f, null, asphalt, paving, Circle(-10f, 190f, 21f));
            Way(13f, town, 11f, 190f, 54f, 190f);
            Way(13f, town, -340f, 220f, -62f, 220f, 340f, 220f);
            Way(13f, town, -340f, 280f, 340f, 280f);
            Way(13f, town, -340f, 332f, 340f, 332f);
            var main = Way(16f, town, -10f, 112f, -10f, 169f);
            Way(16f, town, -10f, 211f, -10f, 340f);
            foreach (float x in new[] { -120f, -62f })
                Way(13f, town, x, x < -100f ? 120f : 114f, x, 340f);
            foreach (float x in new[] { 54f, 108f, 166f, 250f, 310f })
                Way(13f, town, x, 113f, x, 340f);
            // Kungsholmen
            Way(13f, town, -200f, 20f, -208f, 92f, -208f, 340f);
            Way(14f, town, -262f, -4f, -262f, 340f);
            Way(13f, town, -340f, 20f, -262f, 20f, -200f, 20f);
            Way(13f, town, -340f, 92f, -208f, 92f, -150f, 92f, -120f, 120f);
            Way(13f, town, -316f, 20f, -316f, 340f);
            // Gamla Stan
            var ring = Lane(11f, Ring(-10f, -20f, 73f, 53f));
            Lane(8f, -14f, 30f, -14f, -20f, -14f, -70f);
            Lane(7f, -46f, 24f, -46f, -64f);
            Lane(7f, 22f, -22f, 22f, -68f);
            Lane(7f, -78f, -26f, -46f, -26f, -14f, -26f, 22f, -22f, 56f, -24f);
            b.Plaza(-30f, -10f, 23f, 24f, 0f, cobbles);
            // Soder
            Way(14f, wood, 10f, -158f, 10f, -240f, 12f, -340f);
            Way(13f, null, 10f, -160f, 90f, -160f, 190f, -162f, 340f, -160f);
            Way(13f, wood, -262f, -156f, -262f, -240f, -264f, -340f);
            Way(13f, null, -262f, -160f, -130f, -160f, 10f, -160f);
            Way(13f, wood, -340f, -240f, -262f, -240f, -130f, -236f, 10f, -240f, 80f, -214f, 160f, -214f, 290f, -212f);
            Way(13f, wood, -340f, -298f, -262f, -298f, 10f, -298f, 170f, -298f);
            foreach (float x in new[] { -198f, -130f, -62f })
                Way(11f, wood, x, x < -150f ? -238f : x < -100f ? -236f : -238f, x, -340f);
            Way(11f, wood, -130f, -236f, -130f, -204f, -62f, -204f, -10f, -214f);
            Way(11f, wood, 64f, -222f, 62f, -298f, 62f, -340f);
            Way(11f, wood, 130f, -214f, 130f, -298f, 130f, -340f);
            Way(12f, town, 174f, -214f, 172f, -298f, 170f, -340f);
            // The islands in the east
            Way(12f, null, 128f, 34f, 112f, 10f, 108f, -28f, 128f, -46f);
            var ride = b.Road(12f, null, asphalt, -1, 250f, 62f, 248f, 30f, 262f, 4f, 316f, 2f, 384f, 10f);
            b.Road(10f, null, cobbles, -1, 262f, 4f, 246f, -22f, 262f, -44f, 322f, -40f);

            // Walls along the water
            b.Quay(stone, 5f, Ring(-10f, -20f, 83f, 63f));
            b.Quay(stone, 5f, Ring(-130f, -40f, 27.5f, 31.5f));
            var line = new float[62];
            for (int i = 0; i < 31; i++)
            {
                float x = -112f + i * 16.5f;
                line[i * 2] = x;
                line[i * 2 + 1] = 98.6f + 5f * CityMath.Sin(x * 1.1f + 40f);
            }
            b.Quay(stone, 5f, line);
            var low = new float[92];
            for (int i = 0; i < 46; i++)
            {
                float x = -380f + i * 16.9f;
                low[i * 2] = x;
                low[i * 2 + 1] = -150.6f + 4f * CityMath.Sin(x * 1.3f);
            }
            b.Quay(stone, 5f, low);
            b.Bridge(-10f, 105f, -10f, 35f, 14f, 1.6f, deck, stone, 1f, true, CityBridge.Arches);
            b.Bridge(-62f, 106f, -52f, 30f, 12f, 1.6f, deck, stone);
            b.Bridge(-106f, -36f, -84f, -34f, 10f, 1f, deck, stone, 1f, false);
            Way(10f, null, -84f, -34f, -76f, -28f);
            b.Bridge(10f, -74f, 10f, -158f, 15f, 2.4f, deck, b.Paint(0xC9A23A));
            b.Bridge(128f, 106f, 128f, 34f, 12f, 1.6f, b.Planks(0x9A7A58), b.Paint(0x3A4A44));
            b.Bridge(250f, 106f, 250f, 62f, 13f, 1.6f, deck, b.Paint(0x3F5A6A), 1f, true, CityBridge.Arches);
            b.Bridge(-262f, -2f, -262f, -158f, 14f, 9f, deck, b.Paint(0x8AA0A0), 1f, true, CityBridge.Arches);
            b.CoastRamp(-150f, 4f, -150f, -18f, stone);
            b.CoastRamp(80f, 108f, 80f, 86f, stone, CityVehicleType.AttackBoat);
            b.CoastRamp(64f, -4f, 88f, -4f, stone);
            b.CoastRamp(44f, -156f, 44f, -134f, stone, CityVehicleType.AttackBoat);
            b.CoastRamp(212f, 50f, 190f, 58f, stone);
            b.CoastRamp(276f, -52f, 276f, -76f, stone, CityVehicleType.AttackBoat);
            b.Pier(150f, 98f, 150f, 76f, 5f);
            b.Pier(190f, 98f, 190f, 76f, 5f);

            int hall = b.Point("City Hall", HALL_X - 4f, HALL_Z + 50f, 0, 12f, 18f, 90f);
            int kungs = b.Point("Kungsholmen", -262f, 92f, -1, 10f);
            int station = b.Point("Central Station", -92f, 164f, -1, 10f);
            int sergel = b.Point("Sergels Torg", 32f, 190f, -1, 9f);
            int garden = b.Point("Kings Garden", 76f, 136f, -1, 9f);
            int oster = b.Point("Ostermalm", 200f, 220f, -1, 10f);
            int knights = b.Point("Riddarholmen", -130f, -18f, -1, 8f);
            int square = b.Point("Stortorget", -30f, -12f, -1, 8f);
            int palace = b.Point("Royal Palace", 50f, 26f, -1, 8f);
            int slussen = b.Point("Slussen", 10f, -178f, -1, 9f);
            int soder = b.Point("Soder", -130f, -240f, -1, 10f);
            int globe = b.Point("Globe", GLOBE_X - 36f, GLOBE_Z + 46f, -1, 10f);
            int ships = b.Point("Skeppsholmen", 112f, -8f, -1, 9f);
            int fair = b.Point("Djurgarden", 264f, 8f, 1, 12f, 18f, 90f);
            b.Link(hall, kungs, hall, station, kungs, soder, station, sergel, sergel, garden, sergel, oster, garden, oster, garden, ships, garden, palace, station, square, palace, square, square, knights, square, slussen, palace, slussen, slussen, soder, slussen, globe, oster, fair);
            b.LinkByWater(ships, fair, hall, knights, globe, fair, hall, soder);

            CityHall(b, copper, gold, black);
            Palace(b, white);
            Cathedral(b, 4f, -50f, 0f, 15f, 30f, 10f, b.Windows(0xA85A40, 0x3F4A50), b.Brick(0x9A4F38, 0xB9967C), copper, 1, 22f, 24f, copper);
            Cathedral(b, -130f, -44f, 0f, 17f, 36f, 12f, b.Windows(0xA8604A, 0x3F4A50), b.Brick(0xA05A44, 0xC9A88E), b.Corrugated(0x5A6A64), 1, 24f, 28f, black);
            Square(b, white);
            Sergel(b, white);
            b.DomeHall(96f, -250f, 0f, 30f, 32f, 12f, 11f, b.Plaster(0xE3BE6A), white, b.Corrugated(0x4F5A58));
            Lift(b, black);
            Globe(b, white);
            Nordic(b, copper);
            Vasa(b, copper);
            Fair(b, white, gold);
            b.DomeHall(26f, 130f, 180f, 42f, 26f, 15f, 0f, b.Haussmann(0xDCCFB2), b.Stone(0xC9BC9E), copper);
            b.Landmark(-92f, 138f, 180f, 46f, 26f, () =>
            {
                int wall = b.Windows(0xD9A25A, 0x4A5A60);
                b.Hall(0f, -1f, 0f, 44f, 13f, 20f, wall, black);
                b.Gable(0f, 12f, 0f, 44.6f, 20.6f, 4f, copper, wall);
                for (int i = -2; i <= 2; i++)
                    b.Arch(i * 7f, 4f, -10.1f, 2.4f, 2.4f, 0.6f, 0.5f, white, 0f, 10, false);
                b.Disc(0f, 11f, -10.3f, 1.5f, white, 18);
                b.Sign("CENTRAL", 0f, 7.6f, -10.3f, 0f, 1.5f, black);
            });
            // Museum ships around the island in the middle
            TallShip(b, 84f, 30f, 4f, 40f, 0xF2F0E8, 0xE9E4D4, false);
            b.Landmark(140f, -22f, 270f, 30f, 14f, () => { b.Hall(0f, -1f, 0f, 28f, 9f, 11f, b.Windows(0xE0BE78, 0x4A5A60), copper); b.Gable(0f, 8f, 0f, 29f, 12f, 3.6f, copper, white); });
            b.Landmark(138f, 12f, 270f, 22f, 12f, () => { b.Hall(0f, -1f, 0f, 20f, 8f, 10f, b.Windows(0xC9543A, 0x4A5A60), copper); b.Gable(0f, 7f, 0f, 21f, 11f, 3.4f, copper, white); });
            b.OnGround(106f, -34f, 200f, () =>
            {
                // A small round fort with a flag
                b.Cylinder(0f, -1f, 0f, 5f, 7f, b.Brick(0xA8583E, 0xC9B094), 16);
                b.Cylinder(0f, 6f, 0f, 5.5f, 0.7f, stone, 16);
                b.Cylinder(0f, 6.7f, 0f, 2.4f, 4f, b.Brick(0xA8583E, 0xC9B094), 12);
                b.Taper(0f, 10.7f, 0f, 5f, 5f, 2f, 0.4f, 0.4f, copper);
                b.Cylinder(0f, 12f, 0f, 0.1f, 6f, white, 6, false);
                b.Box(1.6f, 15.6f, 0f, 3.2f, 2f, 0.08f, b.Paint(0x2F6AA8), -1, 0f, false);
                b.Box(1.6f, 16.4f, 0f, 3.24f, 0.4f, 0.1f, b.Paint(0xF2C93A), -1, 0f, false);
                b.Box(1.1f, 15.58f, 0f, 0.4f, 2.04f, 0.1f, b.Paint(0xF2C93A), -1, 0f, false);
            });
            b.Reserve(106f, -34f, 11f, 11f);
            Athens.Ferry(b, 190f, -106f, 78f, 0xE9B93A);
            Athens.Ferry(b, -160f, -112f, 96f, 0x2F6AA8);
            foreach (var spot in new[] { new V3(44f, 82f, 20f), new V3(170f, 68f, 0f), new V3(182f, -30f, 40f), new V3(-212f, -70f, 130f), new V3(60f, -116f, 90f), new V3(330f, -110f, 70f), new V3(-310f, -50f, 20f) })
                b.SailBoat(spot.X, spot.Y, spot.Z, b.Random.Pick(0xF1ECE0, 0xF1ECE0, 0x2F6AA8));
            b.Market(76f, 148f, 0f, 1, 3, 0xE9C23A, 0x3E7FB5, 0xF0EBDF, 0xC9483E);

            Army(b, hall, fair, new[] { station, soder }, new[] { oster, slussen, kungs }, new[] { globe, garden }, new[] { square, palace, sergel });
            b.VehicleAt(CityVehicleType.TransportHelicopter, -232f, 62f, 90f);
            b.VehicleAt(CityVehicleType.TransportHelicopter, 322f, 24f, 270f);
            b.Turret(CityTurretType.AntiAir, 136f, -44f, 180f);
            b.Turret(CityTurretType.AntiAir, -154f, -240f, 0f);
            b.Turret(CityTurretType.AntiTank, 4f, 20f, 0f);
            b.Turret(CityTurretType.MachineGun, -22f, -2f, 200f);
            b.Turret(CityTurretType.AntiTank, 24f, -190f, 0f);
            b.Turret(CityTurretType.MachineGun, 236f, 52f, 340f);
            b.Turret(CityTurretType.AntiTank, 92f, 124f, 180f);
            b.Turret(CityTurretType.MachineGun, -142f, -12f, 320f);
            b.Metro(-22f, 232f, 90f, "TUNNELBANA");
            b.Metro(-116f, -252f, 90f, "TUNNELBANA");

            b.Avenue(quay, CityTree.Round, 18f, 3f, 0.9f);
            b.Avenue(main, CityTree.Round, 16f, 3f, 0.8f);
            b.Avenue(ride, CityTree.Oak, 17f, 3f, 1f);
            b.Bus(-160f, 166f, 90f, 0xC9302E);
            b.Bus(252f, 190f, 0f, 0x3E6FC4);
            b.Life(grass, CityTree.Round, 0.24f, new[] { 0xF0EDE4, 0xB9BEC2, 0x26282B, 0x8A2F2A, 0x3E6FC4, 0xE9C23A }, b.Bicycles, b.Planter, b.Bicycles, b.Kiosk);
            b.Scatter(110, EAST_X + 26f, EAST_Z, 96f, 7f, (x, z) => b.Tree(b.Random.Pick(CityTree.Oak, CityTree.Birch, CityTree.Pine), x, z, 1f), (x, z) => InEast(x, z) && Shore(x, z) > 7f && x > 300f);
            b.Scatter(30, 128f, -10f, 44f, 7f, (x, z) => b.Tree(b.Random.Pick(CityTree.Oak, CityTree.Birch), x, z, 1f), (x, z) => Shore(x, z) > 6f);
            b.Scatter(50, 120f, 190f, 150f, 7f, (x, z) => b.Tree(CityTree.Round, x, z, 0.9f), InPark);
            b.Scatter(60, 190f, -180f, 190f, 7f, (x, z) => b.Tree(b.Random.Pick(CityTree.Birch, CityTree.Pine), x, z, 0.9f), (x, z) => z < CLIFF - 15f && z > CLIFF - 27f);

            b.Map.Radius = 326f;
            b.Map.Sky = new CitySky { Sun = 0xFFEACC, SunPitch = 30f, SunYaw = 225f, Sky = 0x7CB0DC, Fog = 0xD0DCE4, FogDensity = 0.0011f };
            b.Map.Eye = new V3(-96f, 34f, -96f);
            b.Map.Target = new V3(-44f, 12f, -20f);
            return b.Finish();
        }

        /// <summary>
        /// The red City Hall around its court, with three golden crowns on the tower
        /// </summary>
        private static void CityHall(CityBuilder b, int copper, int gold, int black)
        {
            int brick = b.Brick(0x9A4A36, 0xB0806A), wall = b.Windows(0xA0503C, 0x3F484C), stone = b.Stone(0xC4B9A4);
            b.Landmark(HALL_X, HALL_Z, 0f, 70f, 62f, () =>
            {
                b.Hall(-26f, -1f, 2f, 15f, 17f, 54f, wall, copper);
                b.Hall(4f, -1f, 21f, 46f, 17f, 15f, wall, copper);
                b.Hall(25f, -1f, -4f, 14f, 15f, 34f, wall, copper);
                b.Gable(-26f, 16f, 2f, 55f, 16.4f, 5f, copper, brick, 90f);
                b.Gable(4f, 16f, 21f, 47f, 16.4f, 5f, copper, brick);
                b.Gable(25f, 14f, -4f, 35f, 15.4f, 5f, copper, brick, 90f);
                // Arches open to the water
                for (int i = 0; i < 7; i++)
                {
                    b.Box(-16f + i * 5.6f, -0.5f, -23f, 1.2f, 6f, 1.6f, brick);
                    if (i < 6)
                        b.Arch(-13.2f + i * 5.6f, 3.4f, -23f, 2.2f, 2.2f, 0.6f, 1.5f, brick, 0f, 8, false);
                }
                b.Box(0.8f, 5.6f, -23f, 35f, 1.6f, 1.8f, brick);
                b.Box(0.8f, 7.2f, -23f, 35.6f, 0.4f, 2.4f, copper);
                // The tower gets a little thinner to its top.
                b.Hall(25f, -1f, -24f, 14f, 9f, 14f, wall, brick);
                b.Taper(25f, 8f, -24f, 13.6f, 13.6f, 46f, 11.4f, 11.4f, brick);
                for (int side = 0; side < 4; side++)
                    b.At(25f, 0f, -24f, side * 90f, () =>
                    {
                        for (int row = 0; row < 6; row++)
                            foreach (float along in new[] { -2.4f, 2.4f })
                                b.Box(along, 13f + row * 6f, -6.64f + row * 0.13f, 0.9f, 2.6f, 0.3f, black, -1, 0f, false);
                        foreach (float along in new[] { -3.4f, 0f, 3.4f })
                        {
                            b.Box(along, 47f, -5.8f, 1.7f, 4.6f, 0.3f, black, -1, 0f, false);
                            b.Disc(along, 51.6f, -5.96f, 0.85f, black, 10);
                        }
                        b.Box(0f, 53.4f, -5.9f, 13f, 1f, 1.2f, brick, -1, 0f, false);
                        foreach (float along in new[] { -3.4f, 3.4f })
                            b.Box(along, 54f, -3.6f, 0.7f, 6.5f, 0.7f, copper, -1, 0f, false);
                        b.Arch(0f, 58.4f, -3.6f, 3f, 2f, 0.5f, 0.6f, copper, 0f, 8, false);
                    });
                b.Box(25f, 60.4f, -24f, 8.4f, 0.8f, 8.4f, copper);
                b.Taper(25f, 61.2f, -24f, 7.6f, 7.6f, 4f, 2f, 2f, copper);
                b.Cylinder(25f, 65.2f, -24f, 0.9f, 3f, copper, 8);
                b.Cylinder(25f, 68f, -24f, 0.14f, 5f, gold, 6, false);
                for (int i = 0; i < 3; i++)
                    b.At(25f + CityMath.Sin(i * 120f) * 1.3f, 71f, -24f + CityMath.Cos(i * 120f) * 1.3f, i * 120f, () =>
                    {
                        b.Cylinder(0f, 0f, 0f, 0.8f, 0.5f, gold, 8, false);
                        for (int k = 0; k < 5; k++)
                            b.Taper(CityMath.Sin(k * 72f) * 0.7f, 0.5f, CityMath.Cos(k * 72f) * 0.7f, 0.5f, 0.3f, 0.9f, 0.06f, 0.06f, gold, -1, 0f, false);
                    });
                foreach (float side in new[] { -26f, 20f })
                {
                    b.Cylinder(side, 19f, 20f, 1.8f, 4f, copper, 8);
                    b.Onion(side, 23f, 20f, 2f, copper, gold);
                }
                b.Box(-18f, -0.5f, -27f, 1.4f, 3.4f, 1.4f, stone);
                b.Box(18f, -0.5f, -27f, 1.4f, 3.4f, 1.4f, stone);
            });
        }

        private static void Palace(CityBuilder b, int white)
        {
            int wall = b.Haussmann(0xC9A07A), stone = b.Stone(0xC4B094), roof = b.Concrete(0x8A8A84);
            b.Landmark(26f, 6f, 180f, 50f, 34f, () =>
            {
                b.Hall(0f, -1f, -11f, 48f, 17f, 11f, wall, roof);
                b.Hall(0f, -1f, 11f, 48f, 17f, 11f, wall, roof);
                foreach (float side in new[] { -18.5f, 18.5f })
                    b.Hall(side, -1f, 0f, 11f, 17f, 11.4f, wall, roof);
                for (int side = 0; side < 4; side++)
                    b.At(0f, 0f, 0f, side * 90f, () =>
                    {
                        float half = side % 2 == 0 ? 24f : 16.5f, away = side % 2 == 0 ? 16.5f : 24f;
                        b.Slab(0f, 15f, -away, half * 2f + 1f, 0.9f, 0.8f, stone, false);
                        b.Slab(0f, 4.6f, -away, half * 2f, 0.5f, 0.4f, stone, false);
                        for (float along = -half + 1f; along <= half; along += 2f)
                            b.Box(along, 16f, -away + 0.2f, 0.4f, 1f, 0.4f, stone, -1, 0f, false);
                        b.Box(0f, 17f, -away + 0.2f, half * 2f, 0.3f, 0.6f, stone, -1, 0f, false);
                        for (int i = -2; i <= 2; i++)
                            b.Slab(i * 2.6f, 5f, -away, 0.7f, 10f, 0.5f, stone);
                    });
                b.Cylinder(0f, 16f, -11f, 0.16f, 11f, white, 6, false);
                b.Box(2.6f, 23.6f, -11f, 5f, 3.2f, 0.08f, b.Paint(0x2F6AA8), -1, 0f, false);
                b.Box(2.6f, 24.9f, -11f, 5.04f, 0.6f, 0.1f, b.Paint(0xF2C93A), -1, 0f, false);
                b.Box(1.8f, 23.58f, -11f, 0.6f, 3.24f, 0.1f, b.Paint(0xF2C93A), -1, 0f, false);
            });
        }

        // The well in the middle of the old square, and the museum behind it
        private static void Square(CityBuilder b, int white)
        {
            int stone = b.Stone(0xA9A294);
            b.OnGround(-36f, -4f, 0f, () =>
            {
                b.Cylinder(0f, -0.5f, 0f, 1.9f, 1.3f, stone, 8);
                b.Box(0f, 0.8f, 0f, 1.8f, 3f, 1.8f, stone);
                b.Box(0f, 3.8f, 0f, 2.3f, 0.3f, 2.3f, stone);
                b.Round(0f, 4.1f, 0f, 8, stone, false, 0.9f, 0f, 0.5f, 0.8f, 0.9f, 1.3f, 0.6f, 2f, 0f, 2.6f);
            });
            b.Reserve(-36f, -4f, 4f, 4f);
            for (int i = 0; i < 3; i++)
            {
                float x = -38f + i * 7f;
                b.OnGround(x, -18f, 0f, () =>
                {
                    b.Cylinder(0f, -0.2f, 0f, 0.08f, 3f, white, 6);
                    b.Round(0f, 2.5f, 0f, 8, b.Paint(0xF0EBDF), false, 1.9f, 0f, 0f, 0.8f);
                    b.Cylinder(0f, 0f, 0f, 0.6f, 0.85f, b.Planks(0x8A6A48), 8);
                });
                b.MarkProp(x, -18f, 3f, 3f);
            }
        }

        // The pillar of glass in its roundabout, and the five tall houses in a row
        private static void Sergel(CityBuilder b, int white)
        {
            int glass = b.Paint(0xBFE0E6), steel = b.Paint(0x8F9EA4), stone = b.Stone(0xB5B0A4), pale = b.Glass(0xA9C4CC), dark = b.Paint(0x3A4046);
            b.OnGround(-10f, 190f, 0f, () =>
            {
                b.Cylinder(0f, -0.5f, 0f, 11f, 1.1f, stone, 28);
                b.Cylinder(0f, 0.6f, 0f, 10.2f, 0.08f, b.Paint(0x3F8AB0), 28, false);
                for (int i = 0; i < 18; i++)
                {
                    b.Cylinder(0f, 0.5f + i * 1.7f, 0f, 1.7f, 1.45f, i % 2 == 0 ? glass : white, 6, i == 0);
                    b.Cylinder(0f, 1.95f + i * 1.7f, 0f, 1.95f, 0.25f, steel, 6, false);
                }
            });
            b.ReserveCircle(-10f, 190f, 12f);
            for (int i = 0; i < 5; i++)
                b.Landmark(-24f + 12f + i * 21f, 252f, 90f, 30f, 13f, () =>
                {
                    b.Hall(0f, -1f, 0f, 28f, 54f, 12f, pale, dark);
                    foreach (float side in new[] { -14.2f, 14.2f })
                        b.Box(side, -1f, 0f, 0.5f, 56f, 12.4f, white);
                    b.Box(0f, 53f, 0f, 20f, 3f, 7f, dark);
                });
        }

        // The old lift up to the cliff
        private static void Lift(CityBuilder b, int black)
        {
            int deck = b.Planks(0x8A7458);
            float foot = b.Height(38f, -172f), top = b.Height(84f, -196f);
            b.At(38f, foot, -172f, 0f, () =>
            {
                float high = Math.Max(16f, top - foot + 6f);
                foreach (float sx in new[] { -2.4f, 2.4f })
                    foreach (float sz in new[] { -2.4f, 2.4f })
                        b.Box(sx, -1f, sz, 0.5f, high + 1f, 0.5f, black);
                for (float y = 0f; y < high - 3f; y += 4f)
                    for (int side = 0; side < 4; side++)
                        b.At(0f, y, 0f, side * 90f, () =>
                        {
                            b.Beam(new V3(-2.4f, 0f, -2.4f), new V3(2.4f, 4f, -2.4f), 0.16f, 0.16f, black, false);
                            b.Beam(new V3(2.4f, 0f, -2.4f), new V3(-2.4f, 4f, -2.4f), 0.16f, 0.16f, black, false);
                        });
                b.Box(0f, high, 0f, 7f, 0.5f, 7f, deck);
                b.Box(0f, high + 0.5f, 0f, 5f, 3.4f, 5f, b.Glass(0x8FAEB4), black);
                b.Sign("SLUSSEN", 0f, high + 4f, 3f, 180f, 1.8f, b.Paint(0xE9C23A));
            });
            b.Reserve(38f, -172f, 7f, 7f);
        }

        private static void Globe(CityBuilder b, int white)
        {
            int shell = b.Plaster(0xF0F2F2), line = b.Paint(0xC4CCD0), glass = b.Glass(0x54707E), grey = b.Concrete(0xB5B8B8);
            b.Landmark(GLOBE_X, GLOBE_Z, 0f, 74f, 74f, () =>
            {
                b.Cylinder(0f, -1f, 0f, 34f, 1.5f, grey, 32);
                b.Hall(0f, 0f, 0f, 40f, 6.5f, 40f, glass, grey);
                Ball(b, 0f, 0.5f, 0f, 31f, shell, 32, 0.25f);
                for (int i = 0; i < 16; i++)
                    for (int k = 0; k < 9; k++)
                    {
                        V3 On(int part)
                        {
                            float up = 45f + part * 15f, turn = i * 22.5f;
                            return new V3(CityMath.Sin(turn) * CityMath.Sin(up) * 31.1f, 0.5f + 31f * 0.7071f - CityMath.Cos(up) * 31.1f, CityMath.Cos(turn) * CityMath.Sin(up) * 31.1f);
                        }
                        b.Beam(On(k), On(k + 1), 0.3f, 0.2f, line, false);
                    }
            });
        }

        // The long museum of the north, like a castle with a tower in the middle
        private static void Nordic(CityBuilder b, int copper)
        {
            int wall = b.Windows(0xC9AE94, 0x4A5458), stone = b.Stone(0xC4AA90);
            b.Landmark(226f, 20f, 270f, 54f, 24f, () =>
            {
                b.Hall(0f, -1f, 0f, 48f, 16f, 15f, wall, copper);
                b.Gable(0f, 15f, 0f, 49f, 16f, 7f, copper, stone);
                b.Hall(0f, -1f, -3f, 15f, 21f, 20f, wall, copper);
                b.Gable(0f, 20f, -3f, 21f, 15.4f, 9f, copper, stone, 90f);
                b.Box(0f, 26f, 2f, 5f, 8f, 5f, stone);
                b.Round(0f, 34f, 2f, 8, copper, false, 3.2f, 0f, 2.4f, 3f, 1.3f, 5f, 1.4f, 7f, 0f, 16f);
                foreach (float side in new[] { -24f, 24f })
                    foreach (float end in new[] { -7f, 7f })
                    {
                        b.Cylinder(side, -1f, end, 2.6f, 21f, stone, 10);
                        b.Round(side, 20f, end, 10, copper, false, 3f, 0f, 2f, 3f, 0.3f, 8f);
                    }
                b.Arch(0f, 4f, -13.2f, 2.6f, 2.6f, 0.9f, 0.6f, stone, 0f, 10, false);
                b.Disc(0f, 15f, -13.2f, 2f, b.Paint(0x4A5458), 16);
            });
        }

        // The warship that sank on its first day, outside for everyone to see, and the museum with masts on its roof
        private static void Vasa(CityBuilder b, int copper)
        {
            int wall = b.Planks(0x6A3A2E), black = b.Paint(0x3A3632), mast = b.Paint(0xC9A23A), glass = b.Glass(0x54707E);
            b.Landmark(292f, 40f, 180f, 44f, 26f, () =>
            {
                b.Hall(0f, -1f, 0f, 40f, 10f, 22f, wall, copper);
                b.Hall(-6f, -1f, 2f, 22f, 15f, 16f, glass, copper);
                b.Taper(6f, 9f, 0f, 28f, 23f, 8f, 20f, 4f, copper, -1, 0f, true, -8f);
                for (int i = 0; i < 3; i++)
                {
                    float x = -14f + i * 12f;
                    b.Cylinder(x, 9f, 2f, 0.4f, 27f, mast, 8);
                    foreach (float y in new[] { 22f, 29f })
                        b.Box(x, y, 2f, 8f - (y - 22f) * 0.4f, 0.3f, 0.3f, black, -1, 0f, false);
                }
                b.Sign("VASA", 10f, 5f, -11.3f, 0f, 2.4f, mast);
            });
            TallShip(b, 306f, 88f, 92f, 46f, 0x6A4630, 0xD9A23A, true);
        }

        /// <summary>
        /// Grona Lund: a wheel, a tower to fall from, a roller coaster and a carousel next to the water
        /// </summary>
        private static void Fair(CityBuilder b, int white, int gold)
        {
            int red = b.Paint(0xD9383A), blue = b.Paint(0x3E7FC4), yellow = b.Paint(0xF2C93A), green = b.Paint(0x3FA96A), steel = b.Paint(0x8F9EA4);
            b.FerrisWheel(238f, -36f, 90f, 13f, white, red);
            b.OnGround(296f, -24f, 0f, () =>
            {
                b.Box(0f, -0.5f, 0f, 8f, 1f, 8f, steel);
                for (int side = 0; side < 4; side++)
                    b.At(0f, 0f, 0f, side * 90f, () =>
                    {
                        b.Box(-1.6f, 0.5f, -1.6f, 0.4f, 62f, 0.4f, blue, -1, 0f, side == 0);
                        for (int i = 0; i < 15; i++)
                            b.Beam(new V3(-1.6f, 0.5f + i * 4f, -1.6f), new V3(1.6f, 4.5f + i * 4f, -1.6f), 0.2f, 0.2f, i % 2 == 0 ? yellow : blue, false);
                        b.Box(0f, 24f, -3f, 5f, 0.5f, 1.4f, red, -1, 0f, false);
                        b.Box(0f, 24.5f, -2.5f, 5f, 2f, 0.4f, yellow, -1, 0f, false);
                    });
                b.Round(0f, 62.5f, 0f, 8, red, false, 3.4f, 0f, 3.4f, 1.4f, 0f, 6f);
            });
            b.Reserve(296f, -24f, 9f, 9f);
            b.OnGround(276f, -22f, 0f, () =>
            {
                b.Cylinder(0f, -0.5f, 0f, 6.5f, 1f, white, 20);
                b.Cylinder(0f, 0.5f, 0f, 1.2f, 4.6f, gold, 12);
                for (int i = 0; i < 10; i++)
                {
                    float a = i * 36f;
                    b.Cylinder(CityMath.Sin(a) * 5f, 0.5f, CityMath.Cos(a) * 5f, 0.07f, 4.4f, gold, 6, false);
                    b.At(CityMath.Sin(a) * 5f, 1.2f + (i % 2) * 0.5f, CityMath.Cos(a) * 5f, a + 90f, () => { b.Box(0f, 0.4f, 0f, 0.5f, 0.7f, 1.4f, i % 2 == 0 ? white : red, -1, 0f, false); b.Beam(new V3(0f, 0.8f, -0.6f), new V3(0f, 1.6f, -1f), 0.3f, 0.4f, i % 2 == 0 ? white : red, false); });
                }
                for (int i = 0; i < 20; i++)
                {
                    V3 On(int k, float r, float y) => new V3(CityMath.Sin(k * 18f) * r, y, CityMath.Cos(k * 18f) * r);
                    b.Panel(On(i + 1, 7f, 5f), On(i + 1, 0.2f, 8f), On(i, 0.2f, 8f), On(i, 7f, 5f), i % 2 == 0 ? red : white);
                    b.Panel(On(i, 7f, 4.9f), On(i, 0.2f, 7.9f), On(i + 1, 0.2f, 7.9f), On(i + 1, 7f, 4.9f), white);
                }
            });
            b.ReserveCircle(276f, -22f, 7f);
            // The track goes up and down around the fair.
            const int PARTS = 60;
            V3 Track(int i)
            {
                float t = i * 360f / PARTS;
                return new V3(282f + CityMath.Sin(t) * 46f, 11f + 5f * CityMath.Sin(t * 3f) + 3f * CityMath.Cos(t * 5f), -30f + CityMath.Cos(t) * 16f);
            }
            for (int i = 0; i < PARTS; i++)
            {
                V3 a = Track(i), c = Track(i + 1), along = c - a;
                float length = (float)Math.Sqrt(along.X * along.X + along.Z * along.Z), sx = along.Z / length, sz = -along.X / length;
                foreach (float side in new[] { -0.6f, 0.6f })
                    b.Beam(a + new V3(sx * side, 0f, sz * side), c + new V3(sx * side, 0f, sz * side), 0.2f, 0.2f, red, false);
                b.Beam(a + new V3(sx, 0f, sz), a - new V3(sx, 0f, sz), 0.2f, 0.16f, yellow, false);
                if (i % 3 == 0 && b.IsFree(a.X, a.Z, 1.4f, 1.4f, 0f))
                {
                    float foot = b.Height(a.X, a.Z);
                    b.Cylinder(a.X, foot - 0.5f, a.Z, 0.22f, a.Y - foot + 0.5f, white, 8);
                    b.MarkProp(a.X, a.Z, 1f, 1f);
                }
                if (i >= 20 && i < 25)
                    b.Beam(a + new V3(0f, 0.3f, 0f), V3.Lerp(a, c, 0.85f) + new V3(0f, 0.3f, 0f), 1.5f, 1.1f, green, false);
            }
            b.Booth(252f, -34f, 30f, 0xD9383A, 3f, 2.8f);
            b.Booth(312f, -18f, 300f, 0x3E7FC4, 3f, 2.8f);
            b.Booth(262f, -12f, 180f, 0xF2C93A, 3f, 2.8f);
        }
    }
}

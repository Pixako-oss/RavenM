using System;
using static RavenM.Cities.Layouts.Shared;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Manila on its bay: the walls and churches of Intramuros, Fort Santiago at the mouth of the Pasig, Rizal Park, the old shops of
    /// Binondo, the wheel at the water, the towers of Makati, and jeepneys everywhere.
    /// </summary>
    public static class Manila
    {
        private static readonly float[] PASIG = { -470f, 150f, -280f, 150f, -170f, 148f, -60f, 138f, 40f, 112f, 130f, 92f, 210f, 102f, 300f, 84f, 470f, 70f };
        private const float HALF = 24f, WALL_WEST = -196f, WALL_EAST = -54f, WALL_SOUTH = -14f, WALL_NORTH = 96f, RIZAL_X = -128f, RIZAL_Z = -84f, CHURCH_X = -126f, CHURCH_Z = 64f, FORT_X = -178f, FORT_Z = 72f, WHEEL_X = -196f, WHEEL_Z = -276f, MAKATI_X = 210f, MAKATI_Z = -210f;

        private static float Flow(float x)
        {
            for (int i = 2; i < PASIG.Length; i += 2)
                if (x < PASIG[i])
                    return CityMath.Lerp(PASIG[i - 1], PASIG[i + 1], (x - PASIG[i - 2]) / (PASIG[i] - PASIG[i - 2]));
            return PASIG[PASIG.Length - 1];
        }

        // Positive on land. The bay is in the west.
        private static float Shore(float x, float z)
        {
            float coast = x + 222f + 7f * CityMath.Sin(z * 1.3f) - 26f * CityMath.Smooth(-64f, -104f, z) * CityMath.Smooth(-220f, -190f, z);
            return Math.Max(coast, Math.Min(62f - Math.Abs(z + 272f), x + 262f));
        }

        public static CityMap Build()
        {
            var b = new CityBuilder("manila", "Manila", 1571);
            b.Grows(CityTree.Round, CityTree.Round, CityTree.Banyan, CityTree.Flame);
            b.Grows(CityTree.Bush, CityTree.Banana, CityTree.Fern, CityTree.Bush);
            b.Meadow = new CityMeadow { Height = 0.4f, Plants = new[] { CityTree.Fern, CityTree.Banana }, Planted = 0.3f, Flowers = new[] { 0xE85A78, 0xF2C84B, 0xF2EFE2 }, Blooming = 0.12f };
            int stone = b.Stone(0xA89C88), paving = b.Paving(0xB9B1A2), asphalt = b.Asphalt, grass = b.Grass(0x639E46, 0x50863A), bed = b.Dirt(0x6A6654, 0x565340), tiles = b.Paving(0xC9B49A), cobbles = b.Cobbles(0x8C8276), white = b.Paint(0xF4F2EA), deck = b.Concrete(0xB9B5AA), wood = b.Paint(0x5A3A26);
            var river = new CityRiver(PASIG, 3);
            b.Landscape((x, z) =>
            {
                float land = 5f + CityMath.Fractal(x / 90f, z / 90f, 5, 2) * 0.5f;
                land = CityMath.Lerp(-6f, land, CityBuilder.Bank(river, x, z, HALF));
                return CityMath.Lerp(-9f, land, CityMath.Smooth(-4f, 1.5f, Shore(x, z)));
            }, paving);
            bool InWalls(float x, float z) => x > WALL_WEST && x < WALL_EAST && z > WALL_SOUTH && z < WALL_NORTH;
            bool NearWalls(float x, float z) => x > WALL_WEST - 18f && x < WALL_EAST + 14f && z > WALL_SOUTH - 14f && z < WALL_NORTH + 6f;
            bool InRizal(float x, float z) => In(x, z, -112f, RIZAL_Z, 74f, 38f);
            bool InAyala(float x, float z) => In(x, z, MAKATI_X, MAKATI_Z, 30f, 26f);
            b.Cover(grass, (x, z, h) => InRizal(x, z) || NearWalls(x, z) && !InWalls(x, z) || InAyala(x, z) || In(x, z, FORT_X + 4f, FORT_Z, 15f, 20f) || Shore(x, z) < 14f && z < -130f && x < -180f);
            b.Cover(tiles, (x, z, h) => InRizal(x, z) && (Math.Abs(z - RIZAL_Z) < 5f || Math.Abs(x + 112f) < 3f) || In(x, z, CHURCH_X + 1f, CHURCH_Z - 34f, 18f, 13f));
            b.Cover(bed, (x, z, h) => h < 0.4f);
            b.NoHouses = (x, z) => river.Distance(x, z) < HALF + 11f || Shore(x, z) < 16f || NearWalls(x, z) && !In(x, z, (WALL_WEST + WALL_EAST) / 2f, (WALL_SOUTH + WALL_NORTH) / 2f, 63f, 47f) || InRizal(x, z) || InAyala(x, z) || In(x, z, CHURCH_X, CHURCH_Z - 10f, 20f, 40f) || In(x, z, FORT_X, FORT_Z, 20f, 24f) || In(x, z, -84f, 14f, 17f, 20f) || x < -142f && z < -208f && z > -336f || In(x, z, 58f, 176f, 20f, 30f) || In(x, z, -7f, -6f, 23f, 18f) || In(x, z, -2f, -92f, 23f, 27f) || In(x, z, 160f, 54f, 30f, 16f) || In(x, z, 160f, -252f, 18f, 18f) || In(x, z, 252f, -168f, 18f, 18f) || In(x, z, 256f, -254f, 18f, 18f);

            string[] signs = { "SARI SARI", "LECHON", "KAPE", "HALO HALO", "HOTEL", "ADOBO", "PANSIT", "BOTIKA", "SIOPAO", "KARAOKE", "TURO TURO", "MANGGA" };
            int[] shops = { b.Shops(0x3A4450, 0xC9302E), b.Shops(0x5A4438, 0xE9B93A), b.Shops(0x2F5A4A, 0xF0EBDF), b.Shops(0x35506A, 0x3E7FC4) };
            int[] roofs = { b.RoofTiles(0xA8583C), b.Corrugated(0x8A4A3E), b.Corrugated(0x6A7A74) };
            int[] flat = { b.Concrete(0xB5AEA0), b.Concrete(0xA39C90) };
            var old = new CityStyle
            {
                Walls = new[] { b.Stone(0xC9B99A), b.Plaster(0xE9D8B0), b.Plaster(0xD9A08A), b.Plaster(0xF0E8D6), b.Plaster(0xA9BFB0) }, Shops = shops, Signs = signs, Roof = CityRoof.Hip, Roofs = roofs, Trim = b.Paint(0x6A4630), Accents = new[] { wood, b.Paint(0x3F6A58) }, Inside = b.Plaster(0xEFE4CC),
                Window = CityWindow.Shutters, MinFloors = 2, MaxFloors = 3, MinWidth = 11f, MaxWidth = 16f, MinDepth = 9f, MaxDepth = 12f, Sidewalk = 2.6f, Behind = 0.6f, Alleys = 0.06f, Tables = 0.4f,
            };
            var town = new CityStyle
            {
                Walls = new[] { b.Plaster(0xE9DCC0), b.Plaster(0xC9DCD3), b.Windows(0xE3DCCB), b.Plaster(0xF0C48A), b.Plaster(0xE3A99A), b.Concrete(0xC4BEB2) }, Shops = shops, Signs = signs, Roofs = flat, Trim = white, Accents = new[] { white, b.Paint(0x4A6A74) }, Inside = b.Plaster(0xF0E6D0),
                Window = CityWindow.Balconies, MinFloors = 3, MaxFloors = 7, MinWidth = 13f, MaxWidth = 19f, Sidewalk = 4.5f, Behind = 0.7f, Alleys = 0.14f, Coolers = 0.5f, Banners = 0.4f, Tanks = 0.15f, Tables = 0.3f, Others = new[] { old }, Mix = 0.15f,
            };
            var glass = new CityStyle
            {
                Walls = new[] { b.Glass(0x6FA0B4, 0xE6E6E0), b.Glass(0x4F8498, 0xD9E3E3), b.Windows(0xEDE8DC), b.Glass(0x9CC0CC, 0xF0F0EA) }, Shops = shops, Signs = signs, Roofs = flat, Trim = white, Accents = new[] { b.Paint(0x6A8A94) }, Inside = b.Plaster(0xEFE9DA),
                Window = CityWindow.Lines, MinFloors = 9, MaxFloors = 21, MinWidth = 17f, MaxWidth = 23f, Sidewalk = 7f, Behind = 0.5f, Alleys = 0.3f,
            };
            b.Horizon(b.Grass(0x6F9A50, 0x5C843F), town, 0.05f);
            b.NoDistantHouses = (x, z) => x < -200f;
            Peaks(b, 20f, 130f, 1250f, 150f, b.Dirt(0x5A8050, 0x4A6E44));

            CityRoad Way(float width, CityStyle style, params float[] spots) => b.Road(width, style, asphalt, paving, spots);
            CityRoad Lane(float width, CityStyle style, params float[] spots) => b.Road(width, style, cobbles, paving, spots);
            // The boulevard along the bay
            var roxas = Way(22f, town, -40f, -14f, -44f, -40f);
            var bay = Way(20f, null, -196f, -34f, -192f, -60f, -178f, -96f, -174f, -160f, -168f, -200f, -140f, -232f, -130f, -290f, -130f, -384f);
            Way(18f, null, -196f, -34f, -120f, -34f, -36f, -34f);
            var taft = Way(18f, town, -30f, 140f - HALF - 13f, -30f, 40f, -36f, -34f, -28f, -136f, -24f, -230f, -24f, -384f);
            Way(15f, town, -175f, -136f, -100f, -134f, -28f, -136f, 60f, -138f, 128f, -140f);
            Way(13f, town, -100f, -134f, -98f, -230f, -96f, -384f);
            Way(14f, town, -140f, -232f, -98f, -230f, -24f, -230f, 60f, -230f, 128f, -226f);
            Way(13f, town, -130f, -306f, -24f, -306f, 60f, -306f, 128f, -306f);
            Way(13f, town, -30f, 36f, 44f, 30f, 128f, 24f, 216f, 26f, 384f, 24f);
            Way(13f, town, -36f, -34f, 50f, -52f, 128f, -58f, 216f, -60f, 384f, -62f);
            Way(13f, town, 44f, Flow(44f) - 37f, 46f, 30f, 50f, -52f, 60f, -138f, 60f, -230f, 60f, -384f);
            Way(15f, town, 128f, Flow(128f) - 37f, 128f, 24f, 128f, -140f);
            Way(13f, town, 216f, Flow(216f) - 37f, 216f, 26f, 216f, -60f, 214f, -138f);
            Way(13f, town, 300f, Flow(300f) - 37f, 300f, -60f, 300f, -138f);
            // Makati
            Way(18f, glass, 128f, -140f, 214f, -138f, 300f, -138f, 384f, -138f);
            Way(16f, glass, 128f, -140f, 128f, -226f, 128f, -384f);
            Way(15f, glass, 300f, -138f, 300f, -384f);
            Way(14f, null, MAKATI_X - 38f, MAKATI_Z + 34f, MAKATI_X + 38f, MAKATI_Z + 34f, MAKATI_X + 38f, MAKATI_Z - 34f, MAKATI_X - 38f, MAKATI_Z - 34f, MAKATI_X - 38f, MAKATI_Z + 34f);
            Way(14f, null, MAKATI_X, -138f, MAKATI_X, MAKATI_Z + 34f);
            Way(14f, null, 128f, MAKATI_Z, MAKATI_X - 38f, MAKATI_Z);
            Way(14f, null, MAKATI_X + 38f, MAKATI_Z, 300f, MAKATI_Z);
            Way(14f, glass, 128f, -290f, 300f, -290f);
            Way(13f, null, MAKATI_X, MAKATI_Z - 34f, MAKATI_X, -290f);
            // Along the river
            var south = new float[10];
            var south2 = new float[10];
            var north = new float[30];
            for (int i = 0; i < 5; i++)
            {
                south[i * 2] = -40f + i * 42f;
                south[i * 2 + 1] = Flow(south[i * 2]) - HALF - 13f;
                south2[i * 2] = 216f + i * 42f;
                south2[i * 2 + 1] = Flow(south2[i * 2]) - HALF - 13f;
            }
            for (int i = 0; i < 15; i++)
            {
                north[i * 2] = -204f + i * 41f;
                north[i * 2 + 1] = Flow(north[i * 2]) + HALF + 13f;
            }
            Way(13f, town, south);
            Way(13f, town, south2);
            var embankment = Way(14f, town, north);
            // Binondo and Quiapo
            foreach (float x in new[] { -150f, -80f, -14f })
                Way(12f, town, x, Flow(x) + HALF + 13f, x + 4f, 232f, x + 4f, 384f);
            Way(13f, town, 92f, Flow(92f) + HALF + 13f, 94f, 232f, 94f, 384f);
            Way(13f, town, 170f, Flow(170f) + HALF + 13f, 170f, 232f, 170f, 384f);
            Way(13f, town, 262f, Flow(262f) + HALF + 13f, 262f, 384f);
            Way(13f, town, -200f, 232f, -76f, 232f, 94f, 232f, 262f, 226f, 384f, 226f);
            Way(13f, town, -200f, 300f, 94f, 300f, 384f, 296f);
            // Inside the walls
            Lane(8f, old, -176f, 2f, -70f, 2f);
            Lane(8f, old, -152f, -4f, -152f, 46f, -152f, 84f);
            Lane(8f, old, -102f, 2f, -102f, 46f, -102f, 84f);
            Lane(8f, old, -176f, 44f, -152f, 46f);
            Lane(8f, old, -102f, 46f, -70f, 46f);
            Lane(7f, old, -152f, 24f, -102f, 24f);
            Lane(8f, old, -72f, 2f, -72f, 84f);
            Way(10f, null, -152f, -34f, -152f, -4f);
            Way(10f, null, -72f, 42f, -30f, 42f);
            // The round road at the wheel
            Way(13f, null, -134f, -256f, -176f, -252f, -214f, -254f, -214f, -292f, -176f, -296f, -130f, -296f);

            var edge = new float[28];
            for (int i = 0; i < 14; i++)
            {
                float z = 116f - i * 26f;
                edge[i * 2] = -222f - 7f * CityMath.Sin(z * 1.3f) + 26f * CityMath.Smooth(-64f, -104f, z) * CityMath.Smooth(-220f, -190f, z) + 0.6f;
                edge[i * 2 + 1] = z;
            }
            b.Quay(stone, 5f, edge);
            b.Quay(stone, 5f, -222f, -210.6f, -261.4f, -210.6f, -261.4f, -333.4f, -222f, -333.4f);
            b.Quay(stone, 5f, river.Beside(0.28f, 0.98f, 70, t => HALF - 0.8f));
            b.Quay(stone, 5f, river.Beside(0.28f, 0.98f, 70, t => 0.8f - HALF));
            void Over(float x, float width, CityBridge kind)
            {
                float z = Flow(x);
                Way(width, null, x, z + HALF + 14f, x, z + HALF + 6f);
                b.Bridge(x, z + HALF + 7f, x, z - HALF - 7f, width, 1.8f, deck, b.Paint(0x8A949A), 1f, true, kind);
                Way(width, null, x, z - HALF - 6f, x, z - HALF - 14f);
            }
            Over(-30f, 15f, CityBridge.Arches);
            Over(44f, 13f, CityBridge.Plain);
            Over(128f, 15f, CityBridge.Arches);
            Over(262f, 13f, CityBridge.Plain);
            b.CoastRamp(-214f, 60f, -242f, 60f, stone);
            b.CoastRamp(-236f, -218f, -236f, -190f, stone, CityVehicleType.AttackBoat);
            b.CoastRamp(-252f, -240f, -276f, -240f, stone, CityVehicleType.AttackBoat);
            b.CoastRamp(6f, Flow(6f) + HALF + 6f, 6f, Flow(6f) + HALF - 13f, stone);
            b.CoastRamp(180f, Flow(180f) - HALF - 6f, 180f, Flow(180f) - HALF + 13f, stone);

            int quiapo = b.Point("Quiapo", 94f, 216f, 0, 12f, 18f, 90f);
            int binondo = b.Point("Binondo", -14f, 214f, -1, 9f);
            int tondo = b.Point("Tondo", -150f, 218f, -1, 9f);
            int fort = b.Point("Fort Santiago", FORT_X + 2f, FORT_Z - 6f, -1, 8f);
            int cathedral = b.Point("Manila Cathedral", CHURCH_X + 2f, CHURCH_Z - 34f, -1, 8f);
            int hall = b.Point("City Hall", -36f, 12f, -1, 8f);
            int palace = b.Point("Malacanang", 196f, 30f, -1, 9f);
            int rizal = b.Point("Rizal Park", -106f, RIZAL_Z, -1, 10f);
            int ermita = b.Point("Ermita", -98f, -176f, -1, 9f);
            int paco = b.Point("Paco", 50f, -66f, -1, 9f);
            int mesa = b.Point("Santa Mesa", 300f, -60f, -1, 9f);
            int ayala = b.Point("Ayala Triangle", MAKATI_X, MAKATI_Z, -1, 10f);
            int pasay = b.Point("Pasay", 0f, -294f, -1, 9f);
            int wheel = b.Point("Mall of Asia", -200f, -240f, 1, 12f, 18f, 90f);
            b.Link(quiapo, binondo, quiapo, palace, quiapo, hall, binondo, tondo, binondo, hall, tondo, fort, fort, cathedral, cathedral, hall, cathedral, rizal, hall, rizal, hall, paco, palace, paco, palace, mesa, rizal, ermita, paco, ermita, paco, ayala, mesa, ayala, ermita, pasay, ayala, pasay, pasay, wheel, ermita, wheel);
            b.LinkByWater(fort, wheel);

            Walls(b, stone, grass);
            Fort(b, wood);
            Cathedral(b, CHURCH_X, CHURCH_Z, 0f, 28f, 46f, 14f, b.Windows(0xCDBB98, 0x4A4640), b.Stone(0xD3C4A4), roofs[1], 1, 27f, 8f, b.Paint(0x6A8A7A), true, 11f);
            Cathedral(b, -84f, 18f, 180f, 21f, 30f, 12f, b.Windows(0xC4A888, 0x4A4640), b.Stone(0xCDB496), roofs[1], 1, 21f, 7f, b.Paint(0x8A7A64), true);
            Rizal(b, white);
            Hall(b, white);
            Quiapo(b, white);
            Gate(b, -14f, 200f);
            Pier(b, white);
            Makati(b, white);
            b.DomeHall(160f, 56f, 180f, 54f, 24f, 11f, 0f, b.Plaster(0xF4F0E6), b.Stone(0xEFEBE0), roofs[1]);
            Pilipinas(b, 196f, 44f, 18f);
            b.Market(122f, 262f, 90f, 2, 4, 0xC9302E, 0xE9B93A, 0x3E7FC4, 0x3F8A5A);
            b.Market(-116f, 262f, 0f, 1, 4, 0xC9302E, 0xE9B93A, 0x3E7FC4, 0x3F8A5A);
            b.Ship(-310f, 60f, 10f, 92f, 0x2F4A62, true);
            b.Ship(-236f, 176f, 92f, 40f, 0xF0EDE4, false);
            foreach (var spot in new[] { new V3(-250f, -60f, 30f), new V3(-280f, -130f, 340f), new V3(-250f, -176f, 60f), new V3(-310f, -60f, 100f) })
                b.SailBoat(spot.X, spot.Y, spot.Z, b.Random.Pick(0xF1ECE0, 0xC9302E, 0x3E7FC4, 0xE9B93A));

            Army(b, quiapo, wheel, new[] { rizal, mesa }, new[] { cathedral, ayala, tondo }, new[] { paco, pasay }, new[] { binondo, fort, hall, ermita });
            b.VehicleAt(CityVehicleType.TransportHelicopter, 130f, 206f, 0f);
            b.VehicleAt(CityVehicleType.TransportHelicopter, -238f, -262f, 90f);
            b.Turret(CityTurretType.AntiAir, -60f, RIZAL_Z + 18f, 0f);
            b.Turret(CityTurretType.AntiTank, -152f, RIZAL_Z - 22f, 180f);
            b.Turret(CityTurretType.MachineGun, FORT_X + 12f, FORT_Z - 14f, 180f);
            b.Turret(CityTurretType.MachineGun, -136f, -20f, 180f);
            b.Turret(CityTurretType.AntiTank, 148f, 36f, 180f);
            b.Turret(CityTurretType.AntiAir, MAKATI_X + 14f, MAKATI_Z + 12f, 0f);
            b.Turret(CityTurretType.AntiTank, -242f, -300f, 240f);
            b.Turret(CityTurretType.MachineGun, 12f, 190f, 180f);

            b.Avenue(bay, CityTree.Palm, 15f, 3f, 1.2f);
            b.Avenue(taft, CityTree.Round, 19f, 3f, 0.9f);
            b.Avenue(embankment, CityTree.Round, 20f, 3f, 0.9f);
            b.Avenue(roxas, CityTree.Palm, 15f, 3f, 1.1f);
            foreach (var spot in new[] { new V3(97f, 268f, 0f), new V3(40f, 229f, 90f), new V3(-40f, 302f, 90f), new V3(-27f, 62f, 0f), new V3(20f, 30f, 98f), new V3(-60f, -133f, 90f), new V3(63f, -180f, 0f), new V3(-60f, -227f, 90f), new V3(170f, -56f, 90f), new V3(131f, -20f, 0f), new V3(219f, -96f, 0f), new V3(-95f, -270f, 0f), new V3(173f, 268f, 0f) })
                Jeepney(b, spot.X, spot.Y, spot.Z);
            b.Life(grass, CityTree.Round, 0.26f, new[] { 0xF0EDE4, 0xB9BEC2, 0x26282B, 0xC9302E, 0x3E6FC4, 0xF0EDE4 }, b.Planter, b.FoodCart, b.FoodCart, b.Kiosk);
            b.Scatter(100, -112f, RIZAL_Z, 84f, 7f, (x, z) => b.Tree(b.Random.Pick(CityTree.Round, CityTree.Palm, CityTree.Flame, CityTree.Banyan), x, z, 1f), (x, z) => InRizal(x, z) && Math.Abs(z - RIZAL_Z) > 11f);
            b.Scatter(50, -125f, 40f, 110f, 9f, (x, z) => b.Tree(b.Random.Pick(CityTree.Round, CityTree.Palm), x, z, 1f), (x, z) => NearWalls(x, z) && !In(x, z, -125f, 41f, 78f, 62f) && Shore(x, z) > 6f);
            b.Scatter(24, MAKATI_X, MAKATI_Z, 40f, 7f, (x, z) => b.Tree(b.Random.Pick(CityTree.Round, CityTree.Flame), x, z, 1f), (x, z) => InAyala(x, z) && Away(x, z, MAKATI_X, MAKATI_Z) > 15f);

            b.Map.Radius = 326f;
            b.Map.Sky = new CitySky { Sun = 0xFFE6BE, SunPitch = 38f, SunYaw = 30f, Sky = 0x74AED8, Fog = 0xDDE0DA, FogDensity = 0.0012f };
            b.Map.Eye = new V3(-150f, 44f, -28f);
            b.Map.Target = new V3(-120f, 14f, 60f);
            return b.Finish();
        }

        /// <summary>
        /// The thick walls of the old city. A way leads up, and men can walk along the top.
        /// </summary>
        private static void Walls(CityBuilder b, int stone, int grass)
        {
            int top = b.Paving(0xA89E8C), dark = b.Stone(0x8C8272);
            void Side(float ax, float az, float bx, float bz, float gate)
            {
                bool isLong = ax != bx;
                float length = Math.Abs(bx - ax) + Math.Abs(bz - az), yaw = isLong ? 0f : 90f;
                void Part(float from, float to)
                {
                    float middle = (from + to) / 2f, x = isLong ? ax + middle : ax, z = isLong ? az : az + middle;
                    b.OnGround(x, z, yaw, () =>
                    {
                        b.Box(0f, -1.5f, 0f, to - from, 7f, 5f, stone, top);
                        foreach (float face in new[] { -2.2f, 2.2f })
                            b.Box(0f, 5.5f, face, to - from, 1f, 0.6f, dark);
                    }, 3f);
                    b.Reserve(x, z, to - from, 5.4f, yaw);
                }
                if (gate <= 0f)
                {
                    Part(0f, length);
                    return;
                }
                Part(0f, gate - 7f);
                Part(gate + 7f, length);
                float gx = isLong ? ax + gate : ax, gz = isLong ? az : az + gate;
                b.OnGround(gx, gz, yaw, () =>
                {
                    foreach (float side in new[] { -6.2f, 6.2f })
                        b.Box(side, -1f, 0f, 2f, 8.6f, 6f, dark);
                    b.Box(0f, 6f, 0f, 14.4f, 2f, 6f, dark, top);
                    foreach (float face in new[] { -3.1f, 3.1f })
                    {
                        b.Arch(0f, 3.4f, face, 5f, 2.6f, 0.7f, 0.5f, stone, 0f, 12, false);
                        b.Gable(0f, 8f, face * 0.9f, 1f, 9f, 2.4f, dark, dark, 90f);
                    }
                });
                foreach (float side in new[] { -6.2f, 6.2f })
                    b.Reserve(gx + (isLong ? side : 0f), gz + (isLong ? 0f : side), 2.4f, 2.4f);
            }
            Side(WALL_WEST, WALL_SOUTH, WALL_EAST, WALL_SOUTH, -152f - WALL_WEST);
            Side(WALL_EAST, WALL_SOUTH, WALL_EAST, WALL_NORTH, 42f - WALL_SOUTH);
            Side(WALL_WEST, WALL_SOUTH, WALL_WEST, WALL_NORTH, 0f);
            Side(WALL_WEST, WALL_NORTH, WALL_EAST, WALL_NORTH, 0f);
            // Pointed bastions at the corners, and a way up in the south
            foreach (float x in new[] { WALL_WEST, WALL_EAST })
                foreach (float z in new[] { WALL_SOUTH, WALL_NORTH })
                {
                    b.OnGround(x, z, 45f, () => b.Box(0f, -1.5f, 0f, 15f, 7f, 15f, stone, top), 3f);
                    b.Reserve(x, z, 15f, 15f, 45f);
                }
            b.OnGround(-112f, WALL_SOUTH + 4.6f, 90f, () => b.Ramp(0f, -0.1f, 0f, 3.6f, 5.6f, 17f, stone));
            b.Reserve(-112f, WALL_SOUTH + 4.6f, 18f, 4f);
        }

        // The gate of the fort, with the saint carved above the door
        private static void Fort(CityBuilder b, int wood)
        {
            int stone = b.Stone(0xB5A68C), relief = b.Stone(0xCDBFA4), dark = b.Paint(0x35302C);
            b.OnGround(FORT_X + 2f, FORT_Z - 24f, 0f, () =>
            {
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Box(side * 7f, -1f, 0f, 8f, 10f, 4f, stone);
                    b.Box(side * 4f, -0.5f, -2.2f, 1.1f, 8.6f, 0.9f, relief);
                    b.Box(side * 9.8f, -0.5f, -2.2f, 1.1f, 8.6f, 0.9f, relief);
                    b.Cylinder(side * 10f, 9f, 0f, 1.4f, 3f, stone, 8);
                    b.Dome(side * 10f, 12f, 0f, 1.6f, 1.6f, stone, 8);
                }
                b.Box(0f, 5f, 0f, 6.4f, 4f, 4f, stone);
                b.Box(0f, 9f, 0f, 20f, 0.9f, 4.8f, relief);
                b.Box(0f, 9.9f, 0f, 9f, 3.4f, 3.4f, stone);
                b.Gable(0f, 13.3f, 0f, 3.6f, 10f, 2.6f, relief, stone, 90f);
                b.Box(0f, 10.4f, -1.8f, 4f, 2.4f, 0.3f, wood, -1, 0f, false);
                b.Arch(0f, 2.6f, -2.2f, 3f, 2.6f, 0.7f, 0.6f, relief, 0f, 12, false);
            });
            foreach (float side in new[] { -7f, 7f })
                b.Reserve(FORT_X + 2f + side, FORT_Z - 24f, 8f, 4.4f);
            // What is left of the barracks
            b.OnGround(FORT_X + 2f, FORT_Z + 15f, 0f, () =>
            {
                b.Box(0f, -0.6f, 0f, 22f, 4.6f, 1f, stone);
                for (int i = 0; i < 4; i++)
                    b.Slab(-8f + i * 5.3f, 0.6f, -0.5f, 2f, 2.4f, 0.1f, dark);
                foreach (float side in new[] { -11f, 11f })
                    b.Box(side, -0.6f, -3f, 1f, 3.4f, 6f, stone);
            });
            b.Reserve(FORT_X + 2f, FORT_Z + 13f, 24f, 7f);
        }

        /// <summary>
        /// The obelisk of the national hero with the tallest flag of the country in front, and a long pool
        /// </summary>
        private static void Rizal(CityBuilder b, int white)
        {
            int granite = b.Stone(0xC4BEB2), bronze = b.Paint(0x4A4A3E), steel = b.Paint(0xC9CED0), gold = b.Paint(0xE0AE2E);
            b.Landmark(-154f, RIZAL_Z, 270f, 14f, 14f, () =>
            {
                for (int i = 0; i < 3; i++)
                    b.Box(0f, i == 0 ? -1f : i * 0.5f, 0f, 13f - i * 2.6f, i == 0 ? 1.5f : 0.5f, 13f - i * 2.6f, granite);
                b.Box(0f, 1.5f, 0f, 3.6f, 3.2f, 3.6f, granite);
                b.Taper(0f, 4.7f, 0f, 2.2f, 2.2f, 9f, 1.5f, 1.5f, granite);
                b.Taper(0f, 13.7f, 0f, 1.5f, 1.5f, 1.3f, 0.05f, 0.05f, granite, -1, 0f, false);
                // The man in his long coat with a book
                b.Taper(0f, 4.7f, -1.7f, 1.3f, 0.9f, 1.9f, 0.9f, 0.6f, bronze);
                b.Taper(0f, 6.6f, -1.7f, 0.8f, 0.6f, 1.1f, 1f, 0.6f, bronze);
                b.Dome(0f, 7.8f, -1.7f, 0.3f, 0.7f, bronze, 8, false);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Taper(side * 1.7f, 2f, 0.2f, 1f, 1f, 2.2f, 0.7f, 0.6f, bronze, -1, 0f, false);
                    b.Dome(side * 1.7f, 4.1f, 0.2f, 0.3f, 0.6f, bronze, 8, false);
                }
                for (int i = 0; i < 3; i++)
                    b.Box(0f, 11f + i * 0.9f, -0.95f, 0.5f, 0.5f, 0.16f, gold, -1, 45f, false);
                foreach (float x in new[] { -6.2f, 6.2f })
                    foreach (float z in new[] { -6.2f, 0f, 6.2f })
                        b.Cylinder(x, 0f, z, 0.1f, 1.2f, steel, 6);
            });
            Pilipinas(b, -138f, RIZAL_Z, 38f);
            Pool(b, -80f, RIZAL_Z, 0f, 30f, 10f, granite);
            b.Fountain(-54f, RIZAL_Z, 3.4f, granite);
            // The museum at the end of the park
            b.DomeHall(0f, -92f, 270f, 46f, 30f, 14f, 0f, b.Plaster(0xE9E0C9), b.Stone(0xE0D6BC), b.Concrete(0xC4BBA8));
        }

        // Blue over red, and a white triangle with the sun
        private static void Pilipinas(CityBuilder b, float x, float z, float height)
        {
            Flag(b, x, z, 90f, height, false, 0x1F4FA8, 0xC9202E);
            int white = b.Paint(0xF6F6F2), sun = b.Paint(0xF2C92E);
            b.OnGround(x, z, 90f, () =>
            {
                float high = height * 0.22f, wide = high * 0.8f;
                for (int i = 0; i < 7; i++)
                {
                    float t = (i + 0.5f) / 7f, part = high * (1f - t);
                    b.Box(0.2f + wide * t, height - 0.42f - high / 2f - part / 2f, 0f, wide / 7f + 0.02f, part, 0.26f, white, -1, 0f, false);
                }
                b.Box(0.2f + wide * 0.3f, height - 0.42f - high * 0.58f, 0f, high * 0.16f, high * 0.16f, 0.32f, sun, -1, 0f, false);
            });
        }

        // The city hall with the large clock tower at its end
        private static void Hall(CityBuilder b, int white)
        {
            int wall = b.Haussmann(0xE3D6BC), plain = b.Plaster(0xE3D6BC), trim = b.Stone(0xD3C4A4), dark = b.Paint(0x35302C), face = b.Paint(0xF6F2E0), red = b.RoofTiles(0xA8583C);
            b.Landmark(-8f, -6f, 270f, 32f, 24f, () =>
            {
                b.Hall(-3f, -1f, 1f, 24f, 16f, 18f, wall, b.Concrete(0xC4BBA8));
                b.Box(11f, -1f, -3f, 8f, 30f, 8f, plain);
                for (int side = 0; side < 4; side++)
                    b.At(11f, 0f, -3f, side * 90f, () =>
                    {
                        b.Disc(0f, 25f, -4.1f, 2.9f, dark, 20);
                        b.Disc(0f, 25f, -4.18f, 2.6f, face, 20);
                        b.Box(0f, 24.9f, -4.26f, 0.24f, 2.1f, 0.08f, dark, -1, 0f, false);
                        b.Box(0.7f, 24.8f, -4.26f, 1.5f, 0.24f, 0.08f, dark, -1, 0f, false);
                        foreach (float x in new[] { -2f, 0f, 2f })
                            b.Slab(x, 6f, -4f, 0.9f, 13f, 0.1f, dark);
                        b.Slab(0f, 28.4f, -4f, 9f, 0.9f, 0.5f, trim, false);
                    });
                b.Box(11f, 29f, -3f, 5f, 4f, 5f, plain);
                b.Taper(11f, 33f, -3f, 6f, 6f, 4f, 0.3f, 0.3f, red);
            });
        }

        // The cream church of the Black Nazarene with its green dome and busy square
        private static void Quiapo(CityBuilder b, int white)
        {
            Cathedral(b, 58f, 182f, 0f, 26f, 40f, 14f, b.Windows(0xF0DFB4, 0x4A5A50), b.Plaster(0xF0DFB4), b.Concrete(0xC9BFA8), 2, 23f, 8f, b.Paint(0x4F8A6A), true, 12f);
        }

        // The arch at the entrance of the oldest Chinatown of the world
        private static void Gate(CityBuilder b, float x, float z)
        {
            int red = b.Paint(0xC9302E), gold = b.Paint(0xE0AE2E), green = b.RoofTiles(0x2F7A5A), blue = b.Paint(0x2F5FA8);
            b.OnGround(x + 2f, z, 0f, () =>
            {
                foreach (float side in new[] { -7.4f, 7.4f })
                {
                    b.Box(side, -0.5f, 0f, 1.5f, 11f, 1.5f, red);
                    b.Box(side, -0.5f, 0f, 2.2f, 1.6f, 2.2f, gold);
                }
                b.Box(0f, 7.6f, 0f, 17f, 2f, 1.2f, blue, -1, 0f, false);
                b.Box(0f, 9.6f, 0f, 17f, 0.7f, 1.6f, gold, -1, 0f, false);
                b.Sign("BINONDO", 0f, 8f, -0.75f, 0f, 1.2f, gold);
                b.Taper(0f, 10.3f, 0f, 20f, 4.4f, 1.9f, 14f, 0.8f, green, -1, 0f, false);
                b.Box(0f, 12f, 0f, 7f, 1.6f, 1f, red, -1, 0f, false);
                b.Taper(0f, 13.6f, 0f, 10f, 3.6f, 1.7f, 6f, 0.6f, green, -1, 0f, false);
            });
            foreach (float side in new[] { -7.4f, 7.4f })
                b.Reserve(x + 2f + side, z, 2.2f, 2.2f);
        }

        // The mall with its globe, and the large wheel at the water
        private static void Pier(CityBuilder b, int white)
        {
            int steel = b.Paint(0xB9C4C9), blue = b.Paint(0x3E8FC4);
            b.FerrisWheel(-242f, -284f, 90f, 24f, white, b.Paint(0xC9302E));
            b.Landmark(-194f, -274f, 90f, 30f, 24f, () =>
            {
                b.Hall(0f, -1f, 2f, 28f, 13f, 18f, b.Glass(0x8FB8C4, 0xF0F0EA), b.Concrete(0xC9C4B8));
                b.Box(0f, 12f, 2f, 30f, 1f, 20f, white);
                b.Sign("MALL OF ASIA", 0f, 9f, -7.6f, 0f, 1.5f, b.Paint(0x2F4F9A));
                b.Cylinder(0f, 13f, 2f, 1.2f, 2f, steel, 10);
                for (int i = 0; i < 8; i++)
                    for (int k = 0; k < 8; k++)
                    {
                        V3 On(int part) => new V3(CityMath.Sin(i * 45f) * CityMath.Sin(part * 22.5f) * 5f, 20f - CityMath.Cos(part * 22.5f) * 5f, 2f + CityMath.Cos(i * 45f) * CityMath.Sin(part * 22.5f) * 5f);
                        b.Beam(On(k), On(k + 1), 0.18f, 0.18f, steel, false);
                    }
                foreach (float y in new[] { 17f, 20f, 23f })
                    b.Cylinder(0f, y - 0.1f, 2f, y == 20f ? 5f : 4f, 0.2f, blue, 20, false);
            });
        }

        private static void Makati(CityBuilder b, int white)
        {
            b.Skyscraper(160f, -256f, 26f, 24f, 166f, b.Glass(0x6FA0B4, 0xE6E6E0), white, 3, 18f);
            b.Skyscraper(272f, -172f, 22f, 24f, 142f, b.Windows(0xEDE8DC, 0x3E5A6A), white, 2);
            b.Skyscraper(272f, -254f, 24f, 24f, 128f, b.Glass(0x9CC0CC, 0xF0F0EA), white, 1);
            // The curved tower of the stock exchange: three rounded blades
            int glass = b.Glass(0x4F8498, 0xD9E3E3), flat = b.Concrete(0xC4C4BE);
            b.Landmark(152f, -174f, 90f, 22f, 26f, () =>
            {
                b.Hall(0f, -1f, 0f, 21f, 8f, 24f, glass, flat);
                for (int i = 0; i < 3; i++)
                    b.Cylinder(-5f + i * 5f, 7f, i % 2 == 0 ? 3f : -3f, 7.4f, 96f + i * 12f, i == 1 ? b.Windows(0xEDE8DC, 0x3E5A6A) : glass, 18);
            });
        }

        /// <summary>
        /// A jeepney: a stretched army jeep of chrome, painted in all colors
        /// </summary>
        private static void Jeepney(CityBuilder b, float x, float z, float yaw)
        {
            if (!b.IsClear(x, z, 3f, 8f, yaw))
                return;
            int chrome = b.Paint(0xC9D0D4), first = b.Paint(b.Random.Pick(0xC9302E, 0x2F6FC4, 0xE9A22E, 0x3F9A5A, 0x8A3A9A)), second = b.Paint(b.Random.Pick(0xF2D22E, 0xF4F2EA, 0x4FC0D8)), dark = b.Paint(0x26282B), glass = b.Paint(0x4A5A66), light = b.Paint(0xF6F0D0);
            b.AlongGround(x, z, yaw, () =>
            {
                b.Box(0f, 0.5f, 0.9f, 2f, 1f, 5f, first);
                b.Box(0f, 2.3f, 0.7f, 2.2f, 0.3f, 5.4f, second);
                b.Box(0f, 2.6f, 0.7f, 1.8f, 0.14f, 4.6f, first, -1, 0f, false);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Box(side * 1.02f, 0.9f, 0.9f, 0.06f, 0.3f, 5f, second, -1, 0f, false);
                    b.Box(side * 1.03f, 0.6f, 1.2f, 0.06f, 0.2f, 3.6f, chrome, -1, 0f, false);
                    for (int i = 0; i < 5; i++)
                        b.Box(side * 0.98f, 1.5f, -1.3f + i * 1.1f, 0.1f, 0.85f, 0.1f, chrome, -1, 0f, false);
                    foreach (float end in new[] { -2.5f, 2.2f })
                        b.Box(side * 0.95f, -0.05f, end, 0.34f, 0.9f, 0.9f, dark, -1, 0f, false);
                    b.Box(side * 0.9f, 0.75f, -2.5f, 0.5f, 0.5f, 1.5f, first, -1, 0f, false);
                    b.Dome(side * 0.5f, 0.9f, -3.3f, 0.2f, 0.2f, light, 8, false);
                }
                b.Box(0f, 0.5f, -2.5f, 1.4f, 0.95f, 1.7f, chrome);
                b.Box(0f, 0.45f, -3.4f, 2f, 0.3f, 0.2f, chrome, -1, 0f, false);
                b.Box(0f, 1.45f, -1.6f, 1.8f, 0.85f, 0.08f, glass, -1, 0f, false);
                b.Box(0f, 2.35f, -2.1f, 1.8f, 0.4f, 0.12f, second, -1, 0f, false);
                foreach (float side in new[] { -0.35f, 0.35f })
                {
                    b.Box(side, 1.45f, -2.9f, 0.1f, 0.4f, 0.4f, chrome, -1, 0f, false);
                    b.Box(side, 1.75f, -3.1f, 0.12f, 0.16f, 0.3f, chrome, -1, 0f, false);
                }
            });
            b.MarkProp(x, z, 2.4f, 7f, yaw);
        }
    }
}

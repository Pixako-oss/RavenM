using System;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Cape Town between the flat mountain in the south and its harbor in the north.
    /// </summary>
    public static class CapeTown
    {
        private const float SHORE = 148f, FORT_X = 196f, FORT_Z = -62f;

        public static CityMap Build()
        {
            var b = new CityBuilder("cape_town", "Cape Town", 1652);
            b.Grows(CityTree.Palm, CityTree.FanPalm, CityTree.DatePalm);
            b.Grows(CityTree.Round, CityTree.Round, CityTree.Eucalyptus);
            b.Grows(CityTree.Pine, CityTree.StonePine);
            b.Grows(CityTree.Bush, CityTree.Bush, CityTree.Bush, CityTree.Agave);
            b.Meadow = new CityMeadow { Height = 0.38f, Plants = new[] { CityTree.Bush, CityTree.Agave, CityTree.Bush }, Planted = 0.5f, Flowers = new[] { 0xE08A9C, 0xE9B04F, 0xF2EFE2 }, Blooming = 0.15f };
            int stone = b.Stone(0xC9BDA6), paving = b.Paving(0xBDB4A4), grass = b.Grass(0x73984C, 0x5E813F), heath = b.Grass(0x7F8F58, 0x69774A), cliff = b.Dirt(0x8E877A, 0x6F6A60), asphalt = b.Asphalt, white = b.Paint(0xF2EEE4), pale = b.Paint(0xE3DACA), bed = b.Dirt(0x6F6A56, 0x5C5846), ocher = b.Stone(0xC9A45C);
            float Box(float x, float z, float cx, float cz, float w, float d) => Math.Max(Math.Abs(x - cx) - w / 2f, Math.Abs(z - cz) - d / 2f);
            // Two basins of the old harbor and one of the new docks go into the land. Positive on land.
            float Shore(float x, float z)
            {
                float land = SHORE - z;
                land = Math.Min(land, Box(x, z, -46f, 118f, 76f, 84f));
                land = Math.Min(land, Box(x, z, 118f, 132f, 84f, 56f));
                land = Math.Max(land, -Box(x, z, 22f, 176f, 34f, 70f));
                return Math.Max(land, -Box(x, z, -150f, 168f, 96f, 60f));
            }
            // Steep walls with a flat top, and the head of a lion in the west
            float Mountain(float x, float z)
            {
                float edge = -218f + 10f * CityMath.Sin(x * 2.1f) + 5f * CityMath.Sin(x * 7f) - 60f * CityMath.Smooth(190f, 380f, Math.Abs(x + 10f));
                float foot = 22f * CityMath.Smooth(edge + 78f, edge, z), wall = 74f * CityMath.Smooth(edge, edge - 34f, z);
                return foot + wall + 3f * CityMath.Smooth(edge + 40f, edge, z) * CityMath.Fractal(x / 26f, z / 26f, 8, 3);
            }
            float Lion(float x, float z)
            {
                float d = CityMath.DistanceToLine(x, z, -300f, 30f, -318f, -110f, out float t);
                return (30f + 34f * CityMath.Smooth(0.45f, 1f, t)) * (1f - CityMath.Smooth(4f, 88f, d));
            }
            float Hill(float x, float z) => Math.Max(Mountain(x, z), Lion(x, z));
            b.Landscape((x, z) => CityMath.Lerp(-6f, 5f + Hill(x, z), CityMath.Smooth(-2f, 1.5f, Shore(x, z))), paving);
            bool InGarden(float x, float z) => x > 22f && x < 78f && z > -146f && z < -52f;
            b.Cover(bed, (x, z, h) => h < 1f);
            b.Cover(heath, (x, z, h) => Hill(x, z) > 5f);
            b.Cover(cliff, (x, z, h) => Mountain(x, z) > 27f && Mountain(x, z) < 90f);
            b.Cover(grass, (x, z, h) => InGarden(x, z) || Box(x, z, FORT_X, FORT_Z, 96f, 88f) < 0f);
            b.Wild = (x, z) => Hill(x, z) > 9f;
            b.NoHouses = (x, z) => Shore(x, z) < 10f || Mountain(x, z) > 9f || Lion(x, z) > 20f || InGarden(x, z) || Box(x, z, FORT_X, FORT_Z, 100f, 92f) < 0f || Box(x, z, 110f, 4f, 72f, 44f) < 0f || x > 62f && z > 92f || z > 136f || Box(x, z, -228f, 104f, 112f, 76f) < 0f;

            string[] signs = { "BRAAI", "BILTONG", "SURF", "ROOIBOS", "HOTEL", "BOOKS", "CAFE", "GATSBY", "JAZZ", "CURIOS", "FISH", "WINE" };
            int[] shops = { b.Shops(0x3A4A52, 0xF0EBDF), b.Shops(0x6B3F2E, 0xE9C23C), b.Shops(0xD3C7AE, 0x3F7D4C), b.Shops(0x2F5E7A, 0xC23B30) };
            var town = new CityStyle
            {
                Walls = new[] { b.Plaster(0xF0E8D6), b.Plaster(0xD9CDB4), b.Plaster(0xC9D3D0), b.Brick(0xB5735A), b.Plaster(0xE6D0A8), b.Windows(0xC9C2B0) }, Shops = shops, Signs = signs, Roofs = new[] { b.Concrete(0xB9B2A4), b.Corrugated(0x7F8A8A) }, Trim = white,
                Accents = new[] { b.Paint(0xF2EEE4), b.Paint(0x3F5A52) }, Inside = b.Plaster(0xEFE8D8), Window = CityWindow.French, MinFloors = 2, MaxFloors = 6, MinWidth = 12f, MaxWidth = 18f, Sidewalk = 4.5f, Behind = 0.7f, Tables = 0.45f,
            };
            var tower = new CityStyle
            {
                Walls = new[] { b.Glass(0x6A93A4), b.Windows(0xD3CBB8), b.Glass(0x8AA8B0), b.Glass(0x506C7A) }, Signs = signs, Roofs = new[] { b.Concrete(0xB9B2A4) }, Trim = pale, Inside = b.Plaster(0xE8E4DA), Window = CityWindow.Lines, MinFloors = 8, MaxFloors = 17, MinWidth = 15f, MaxWidth = 20f,
            };
            town.Others = new[] { tower };
            town.Mix = 0.25f;
            // The bright houses at the foot of Signal Hill
            var bokaap = new CityStyle
            {
                Walls = new[] { b.Plaster(0xE9608A), b.Plaster(0x4FB0A0), b.Plaster(0xF0C040), b.Plaster(0x6FB04F), b.Plaster(0xE87A3A), b.Plaster(0x4F8AC9), b.Plaster(0x9C6FC0), b.Plaster(0xE0503C) }, Signs = signs, Shops = null, Roofs = new[] { b.Plaster(0xD9CDB4) }, Trim = white,
                Accents = new[] { white, b.Paint(0x3F5A52) }, Inside = b.Plaster(0xEFE8D8), Window = CityWindow.Sills, MinFloors = 1, MaxFloors = 2, MinWidth = 10f, MaxWidth = 13f, MinDepth = 10f, MaxDepth = 12f, Alleys = 0.05f, Behind = 0.9f, Sidewalk = 3.5f,
            };
            b.Horizon(b.Grass(0x8F9A62, 0x7A8554), town, 0.02f);
            b.NoDistantHouses = (x, z) => z < 0f || x < -200f;

            CityRoad Way(float width, CityStyle style, params float[] spots) => b.Road(width, style, asphalt, paving, spots);
            var strand = Way(15f, town, -150f, 62f, -60f, 58f, 66f, 54f, 160f, 50f, 330f, 46f);
            Way(13f, town, -128f, 0f, -60f, -2f, 8f, -6f, 74f, -8f);
            Way(13f, town, -126f, -70f, -58f, -72f, 12f, -76f);
            var darling = Way(13f, town, 74f, -36f, 148f, -40f);
            Way(13f, town, -120f, -140f, -54f, -146f, 16f, -152f, 84f, -152f, 158f, -146f, 250f, -134f, 320f, -122f);
            var longStreet = Way(13f, town, -60f, 58f, -60f, -2f, -58f, -72f, -54f, -146f);
            Way(13f, town, 8f, 56f, 8f, -6f, 12f, -76f, 16f, -152f);
            var adderley = Way(16f, town, 66f, 54f, 74f, -8f, 78f, -36f, 84f, -152f);
            Way(13f, town, 148f, 51f, 146f, -8f, 148f, -40f, 158f, -146f);
            Way(13f, town, 256f, 48f, 256f, -40f, 250f, -134f);
            Way(13f, town, 74f, -8f, 84f, 24f);
            // Bo-Kaap climbs the hill.
            Way(12f, bokaap, -150f, 62f, -128f, 0f, -126f, -70f, -120f, -140f);
            Way(10f, bokaap, -128f, 0f, -176f, 2f, -214f, 6f);
            Way(10f, bokaap, -126f, -70f, -178f, -66f, -216f, -60f);
            Way(10f, bokaap, -126f, -36f, -176f, -32f, -214f, -28f);
            Way(10f, bokaap, -176f, 2f, -176f, -32f, -178f, -66f, -170f, -112f, -120f, -140f);
            // The waterfront and the stadium
            Way(13f, town, -150f, 62f, -152f, 120f, -158f, 172f);
            Way(13f, town, -152f, 62f, -230f, 54f, -320f, 62f);
            Way(13f, town, -155f, 142f, -230f, 142f, -320f, 138f);
            Way(12f, null, 22f, 55f, 22f, 110f, 22f, 190f);
            Way(13f, null, 66f, 54f, 66f, 86f, 180f, 84f, 190f, 140f, 320f, 140f);
            Way(13f, null, 256f, 48f, 256f, 140f);
            // Up to the station of the cable car
            b.Road(11f, null, asphalt, heath, 84f, -152f, 110f, -172f, 60f, -182f, 0f, -184f);
            b.Road(11f, null, asphalt, heath, -54f, -146f, -76f, -172f, -40f, -182f, 0f, -184f);

            b.CoastRamp(-96f, 96f, -74f, 96f, stone);
            b.CoastRamp(118f, 92f, 118f, 116f, stone);
            b.CoastRamp(-250f, 136f, -250f, 162f, stone);
            b.CoastRamp(304f, 134f, 304f, 162f, stone, CityVehicleType.AttackBoat);
            b.Quay(stone, 4f, -384f, 149f, -198f, 149f);
            b.Quay(stone, 4f, -102f, 198f, -102f, 149f, -84f, 149f, -84f, 76f, -8f, 76f, -8f, 149f, 5f, 149f, 5f, 211f, 39f, 211f, 39f, 149f, 76f, 149f, 76f, 104f, 160f, 104f, 160f, 149f, 384f, 149f);
            b.Quay(stone, 4f, -198f, 149f, -198f, 198f, -102f, 198f);

            int green = b.Point("Green Point", -170f, 104f, 0, 12f, 18f, 90f);
            int bo = b.Point("Bo-Kaap", -142f, -36f, -1, 9f);
            int water = b.Point("Waterfront", 22f, 128f, -1, 9f);
            int market = b.Point("Greenmarket Square", -26f, -38f, -1, 12f);
            int parade = b.Point("Grand Parade", 110f, 6f, -1, 13f);
            int garden = b.Point("Company's Garden", 50f, -96f, -1, 12f);
            int cable = b.Point("Cable Car", 18f, -172f, -1, 11f, 18f, 80f);
            int castle = b.Point("Castle", FORT_X, FORT_Z, -1, 13f);
            int docks = b.Point("Harbour Docks", 288f, 92f, 1, 13f, 18f, 90f);
            b.Link(green, bo, green, water, bo, market, bo, cable, water, market, water, parade, market, garden, market, parade, garden, cable, garden, castle, parade, castle, parade, docks, castle, docks, cable, castle);
            b.LinkByWater(green, water, water, docks);

            Fort(b, FORT_X, FORT_Z, ocher, white);
            StadiumBowl(b, -232f, 102f, white, grass);
            CityHall(b, 112f, -62f, white);
            CableCar(b, white);
            ClockTower(b, 22f, 196f, white);
            b.FerrisWheel(-30f, 66f, 180f, 15f, white, b.Paint(0x7FA0B0));
            b.Skyscraper(114f, -96f, 22f, 22f, 92f, b.Windows(0xD3CBB8), white, 1);
            b.Skyscraper(-92f, 28f, 22f, 22f, 78f, b.Glass(0x6A93A4), white, 2);
            b.Market(-26f, -52f, 0f, 1, 4, 0xE9608A, 0xF0C040, 0x4F8AC9, 0x6FB04F);
            b.Market(104f, 18f, 0f, 1, 5, 0xE9608A, 0xF0C040, 0x4F8AC9, 0x6FB04F);
            b.Mosque(-196f, -14f, 90f, 15f, b.Plaster(0xBFE0D0), b.Paint(0x4FA08A), 1, 20f);
            b.Statue(50f, -120f, 0f, 5f, stone, b.Paint(0x4E5A50));
            // The new harbor
            foreach (float x in new[] { 200f, 236f })
                b.HarborCrane(x, 124f, 180f, x < 210f ? 0x2F6B9A : 0xC23B30);
            b.Ship(222f, 174f, 90f, 104f, 0x8A2F2B, true);
            b.Ship(104f, 138f, 90f, 46f, 0x2F4F6A, false);
            int[] boxes = { 0xB5422E, 0x2F6B9A, 0x3F7D4C, 0xE0A02E, 0xD9D6CC };
            foreach (float z in new[] { 66f, 70f, 110f, 114f, 118f })
                for (float x = 206f; x < 340f; x += 7.4f)
                    if (b.Random.Chance(0.7f) && Math.Abs(x - 256f) > 11f && Math.Abs(x - 288f) > 16f)
                        b.Container(x, z, 90f, b.Random.Pick(boxes), b.Random.Range(1, 4));
            b.Pier(-38f, 78f, -38f, 104f, 5f);
            b.Pier(-10f, 126f, -34f, 126f, 5f);
            foreach (var spot in new[] { new V3(-32f, 94f, 20f), new V3(-45f, 98f, 190f), new V3(-26f, 120f, 80f), new V3(-28f, 133f, 95f), new V3(-60f, 210f, 130f), new V3(90f, 220f, 60f), new V3(-260f, 220f, 250f) })
                b.SailBoat(spot.X, spot.Y, spot.Z);

            b.Vehicles(green, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(docks, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(parade, CityVehicleType.Tank);
            b.Vehicles(market, CityVehicleType.Apc);
            b.Vehicles(cable, CityVehicleType.Apc);
            b.Vehicles(garden, CityVehicleType.ArmedJeep);
            b.Vehicles(bo, CityVehicleType.Jeep);
            b.Vehicles(water, CityVehicleType.Quad);
            b.Vehicles(castle, CityVehicleType.Jeep);
            b.Turret(CityTurretType.MachineGun, 6f, -166f, 0f);
            b.Turret(CityTurretType.MachineGun, 196f, -38f, 0f);
            b.Turret(CityTurretType.AntiTank, -140f, 92f, 120f);
            b.Turret(CityTurretType.AntiTank, 270f, 76f, 240f);
            b.Turret(CityTurretType.MachineGun, 22f, 146f, 180f);

            b.Avenue(adderley, CityTree.Palm, 14f, 3f, 1.1f);
            b.Avenue(strand, CityTree.Palm, 20f, 3f, 1.1f);
            b.Avenue(longStreet, CityTree.Round, 26f, 3f, 0.8f);
            b.Life(grass, CityTree.Round, 0.2f, new[] { 0xF2EEE4, 0xF2EEE4, 0x2F5E7A, 0xC23B30, 0x6F7F86, 0xE0B040 }, b.FoodCart, b.Kiosk, b.Hydrant);
            b.Scatter(46, 50f, -98f, 54f, 7f, (x, z) => b.Tree(CityTree.Round, x, z, 1.35f), InGarden);
            b.Scatter(180, 0f, -190f, 330f, 6f, (x, z) => b.Tree(b.Random.Chance(0.55f) ? CityTree.Bush : CityTree.Pine, x, z, b.Random.Range(0.7f, 1.3f)), (x, z) => Hill(x, z) > 6f && Mountain(x, z) < 30f);

            b.Map.Radius = 312f;
            b.Map.Sky = new CitySky { Sun = 0xFFF2DA, SunPitch = 42f, SunYaw = 205f, Sky = 0x7FB0E0, Fog = 0xCFDDE8, FogDensity = 0.001f };
            b.Map.Eye = new V3(-96f, 38f, 214f);
            b.Map.Target = new V3(6f, 36f, -120f);
            return b.Finish();
        }

        /// <summary>
        /// The old fort has the shape of a star. Gates in the north and the south lead to its yard.
        /// </summary>
        private static void Fort(CityBuilder b, float x, float z, int wall, int white)
        {
            b.Plaza(x, z, 76f, 74f, 0f, b.Dirt(0xC9B084, 0xB59C70));
            V3 Corner(float a, float r) => new V3(x + CityMath.Sin(a) * r, 0f, z + CityMath.Cos(a) * r);
            for (int i = 0; i < 5; i++)
            {
                float a = 36f + i * 72f, next = a + 72f;
                V3 left = Corner(a + 15f, 33f), right = Corner(next - 15f, 33f), tip = Corner(a, 45f), other = Corner(a - 15f, 33f), middle = Corner(a + 36f, 30f);
                // Each bastion is a point of the star.
                b.LongWall(other.X, other.Z, tip.X, tip.Z, 5.6f, 1.6f, wall, true);
                b.LongWall(tip.X, tip.Z, left.X, left.Z, 5.6f, 1.6f, wall, true);
                bool isGate = i == 4 || i == 2 || i == 1;
                if (!isGate)
                {
                    b.LongWall(left.X, left.Z, right.X, right.Z, 5.6f, 1.6f, wall, true);
                    continue;
                }
                V3 A = CityBuilderMix(left, right, 0.32f), B = CityBuilderMix(left, right, 0.68f);
                b.LongWall(left.X, left.Z, A.X, A.Z, 5.6f, 1.6f, wall, true);
                b.LongWall(B.X, B.Z, right.X, right.Z, 5.6f, 1.6f, wall, true);
                b.OnGround(middle.X + (A.X + B.X - 2f * middle.X) / 2f, middle.Z + (A.Z + B.Z - 2f * middle.Z) / 2f, CityBuilder.Direction(A.X, A.Z, B.X, B.Z) + 90f, () =>
                {
                    float w = (B - A).Length / 2f;
                    foreach (float side in new[] { -1f, 1f })
                        b.Box(side * (w + 0.4f), -1f, 0f, 1.8f, 8f, 2.4f, white);
                    b.Box(0f, 5.4f, 0f, w * 2f + 2.6f, 1.6f, 2.4f, white);
                    b.Gable(0f, 7f, 0f, w * 2f + 3f, 2.8f, 1.6f, white, white);
                });
            }
            // Houses of the yard
            foreach (float side in new[] { -1f, 1f })
            {
                float hx = x + side * 21f;
                b.OnGround(hx, z - 4f, 90f, () =>
                {
                    b.Box(0f, -1f, 0f, 20f, 6f, 6f, b.Plaster(0xE9C97A), white);
                    b.Gable(0f, 5f, 0f, 21f, 7f, 2.2f, b.Paint(0x6F665C), b.Plaster(0xE9C97A));
                    foreach (float face in new[] { 0f, 180f })
                        b.At(0f, 0f, 0f, face, () =>
                        {
                            for (float along = -8f; along <= 8f; along += 3.2f)
                                b.Slab(along, along == 0f ? 0f : 1.2f, -3f, 1.2f, 2.2f, 0.1f, b.Paint(0x3F5A52));
                        });
                });
                b.Reserve(hx, z - 4f, 7f, 21f);
            }
        }

        private static V3 CityBuilderMix(V3 a, V3 b, float t) => new V3(a.X + (b.X - a.X) * t, 0f, a.Z + (b.Z - a.Z) * t);

        private static void StadiumBowl(CityBuilder b, float x, float z, int white, int grass)
        {
            b.Stadium(x, z, 90f, 64f, 84f, b.Paint(0x8FA0A8), b.Paint(0xD9DDDD), grass);
            // The white skin floats around the seats.
            const int SIDES = 36;
            int skin = b.Paint(0xE6EAEA);
            b.OnGround(x, z, 0f, () =>
            {
                V3 On(int i, float r, float y)
                {
                    float a = 360f * i / SIDES;
                    return new V3(CityMath.Sin(a) * 48f * r, y + 2f * CityMath.Cos(a * 2f) * (y > 8f ? 1f : 0.3f), CityMath.Cos(a) * 38f * r);
                }
                for (int i = 0; i < SIDES; i++)
                {
                    b.Panel(On(i + 1, 1f, 6.5f), On(i, 1f, 6.5f), On(i, 1.05f, 22f), On(i + 1, 1.05f, 22f), skin);
                    b.Panel(On(i, 1f, 6.5f), On(i + 1, 1f, 6.5f), On(i + 1, 1.05f, 22f), On(i, 1.05f, 22f), skin);
                    b.Panel(On(i + 1, 1.05f, 22f), On(i, 1.05f, 22f), On(i, 0.7f, 20f), On(i + 1, 0.7f, 20f), white);
                    b.Panel(On(i + 1, 0.7f, 20f), On(i, 0.7f, 20f), On(i, 1.05f, 22f), On(i + 1, 1.05f, 22f), white);
                    if (i % 3 == 0)
                        b.Beam(On(i, 1f, -1f), On(i, 1.02f, 8f), 0.8f, 0.8f, white);
                }
            });
        }

        private static void CityHall(CityBuilder b, float x, float z, int white)
        {
            int wall = b.Stone(0xD9BE8C), pane = b.Paint(0x3F4A4C), slate = b.Paint(0x6F7A7C);
            b.Landmark(x, z, 180f, 50f, 20f, () =>
            {
                b.Hall(0f, -1f, 0f, 48f, 15f, 16f, wall, white);
                foreach (float side in new[] { -20f, 20f })
                {
                    b.Hall(side, -1f, -0.6f, 8f, 18f, 17f, wall, white);
                    b.Round(side, 17f, -4f, 8, slate, false, 3.4f, 0f, 2.8f, 2f, 0.3f, 4f);
                }
                b.Hall(0f, -1f, -3f, 8f, 34f, 8f, wall);
                b.Box(0f, 33f, -3f, 9f, 1f, 9f, white);
                b.Box(0f, 34f, -3f, 6f, 6f, 6f, wall);
                b.Dome(0f, 40f, -3f, 3.2f, 3.6f, slate, 12, false);
                b.Cylinder(0f, 43f, -3f, 0.12f, 4f, white, 5, false);
                for (int side = 0; side < 4; side++)
                    b.At(0f, 0f, -3f, side * 90f, () => { b.Disc(0f, 28f, -4.06f, 2f, white, 18); b.Beam(new V3(0f, 28f, -4.1f), new V3(0f, 29.5f, -4.1f), 0.2f, 0.05f, pane, false); b.Beam(new V3(0f, 28f, -4.1f), new V3(1f, 28f, -4.1f), 0.2f, 0.05f, pane, false); b.Slab(0f, 16f, -4f, 1.8f, 7f, 0.1f, pane); });
                b.Slab(0f, 0f, -7f, 3.4f, 5f, 0.1f, pane);
                for (float along = -22.4f; along <= 22.5f; along += 3.2f)
                {
                    if (Math.Abs(along) < 5f)
                        continue;
                    float away = Math.Abs(along) > 16f ? -9.1f : -8f;
                    b.Slab(along, 1.2f, away, 1.5f, 3.4f, 0.1f, pane);
                    b.Slab(along, 6.6f, away, 1.5f, 4.4f, 0.1f, pane);
                    b.Arch(along, 11f, away - 0.1f, 0.95f, 0.9f, 0.3f, 0.3f, white, 0f, 6, false);
                    b.Cylinder(along + 1.6f, 6f, away - 0.2f, 0.25f, 6.6f, white, 6, false);
                }
                b.Slab(0f, 5.6f, -8f, 48f, 0.5f, 0.5f, white, false);
            });
        }

        private static void CableCar(CityBuilder b, int white)
        {
            int glass = b.Glass(0x86A4AE), cable = b.Paint(0x3A3E40), red = b.Paint(0xC23B30), stone = b.Stone(0xA89E8C);
            const float X = 44f, LOW = -198f, TOP = -276f;
            b.Landmark(X, LOW, 180f, 22f, 14f, () =>
            {
                b.Hall(0f, -1f, 0f, 20f, 7f, 12f, stone, white);
                b.Hall(0f, 6f, 2f, 12f, 5f, 8f, glass, white);
                foreach (float side in new[] { -7f, 7f })
                    b.Slab(side, 0.6f, -6f, 4f, 4f, 0.1f, glass);
                b.Slab(0f, 0f, -6f, 3.4f, 3.6f, 0.1f, cable);
            });
            float low = b.Height(X, LOW) + 9f, top = b.Height(X, TOP) + 7f;
            b.Landmark(X, TOP, 0f, 18f, 12f, () => { b.Hall(0f, -2f, 0f, 16f, 7f, 10f, stone, white); b.Hall(0f, 5f, 2f, 8f, 4f, 6f, glass, white); });
            foreach (float side in new[] { -3f, 3f })
            {
                b.Beam(new V3(X + side, low, LOW - 3f), new V3(X + side, top, TOP + 2f), 0.14f, 0.14f, cable, false);
                float t = side < 0f ? 0.34f : 0.7f;
                float y = CityMath.Lerp(low, top, t), z = CityMath.Lerp(LOW - 3f, TOP + 2f, t);
                b.Box(X + side, y - 1.6f, z, 0.16f, 1.6f, 0.16f, cable, -1, 0f, false);
                b.Round(X + side, y - 4.6f, z, 12, red, false, 1.3f, 0f, 1.7f, 0.6f, 1.7f, 1.2f);
                b.Round(X + side, y - 3.4f, z, 12, glass, false, 1.7f, 0f, 1.7f, 1.2f);
                b.Round(X + side, y - 2.2f, z, 12, white, false, 1.7f, 0f, 1.3f, 0.6f, 0f, 0.7f);
            }
        }

        private static void ClockTower(CityBuilder b, float x, float z, int white)
        {
            int red = b.Paint(0xB5342B), pane = b.Paint(0x35302C);
            b.Landmark(x, z, 180f, 7f, 7f, () =>
            {
                b.Round(0f, -1f, 0f, 8, red, true, 2.9f, 0f, 2.7f, 12f);
                b.Round(0f, 11f, 0f, 8, white, false, 3.3f, 0f, 3.3f, 0.6f, 2.5f, 0.6f, 2.5f, 3.6f, 3.2f, 3.6f, 3.2f, 4.1f);
                b.Round(0f, 15f, 0f, 8, b.Paint(0x5F666A), false, 3f, 0f, 0.2f, 5f);
                for (int i = 0; i < 4; i++)
                    b.At(0f, 0f, 0f, i * 90f, () => { b.Slab(0f, 4f, -2.55f, 1f, 2f, 0.2f, white); b.Disc(0f, 13f, -2.5f, 1f, white, 14); b.Box(0f, 13f, -2.6f, 0.14f, 0.8f, 0.05f, pane, -1, 0f, false); });
            });
        }
    }
}

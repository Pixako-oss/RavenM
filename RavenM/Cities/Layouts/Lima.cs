using System;
using static RavenM.Cities.Layouts.Shared;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Lima on top of its cliffs above the Pacific: the coast road and the pier below, Miraflores and Barranco at the edge, the old
    /// pyramid of mud bricks, and the yellow palaces with wooden balconies around the Plaza Mayor.
    /// </summary>
    public static class Lima
    {
        private const float NORTH = 60f, SOUTH = -190f, MAYOR_X = 155f, MAYOR_Z = 145f, MARTIN_X = 155f, MARTIN_Z = 22f, CROSS_X = 228f, CROSS_Z = 240f, HUACA_X = -18f, HUACA_Z = -190f, WATER_X = 155f, WATER_Z = -76f, FIELD_X = 244f, FIELD_Z = -196f;

        private static float Shore(float x, float z) => x + 232f + 9f * CityMath.Sin(z * 1.3f);

        // The roads from the top of the cliffs to the beach lie in a cut.
        private static float Cut(float x) => CityMath.Lerp(4.8f, 22f, CityMath.Clamp((x + 184f) / 84f, 0f, 1f));

        private static bool InCut(float x, float z, float half) => x < -94f && (Math.Abs(z - NORTH) < half || Math.Abs(z - SOUTH) < half);

        public static CityMap Build()
        {
            var b = new CityBuilder("lima", "Lima", 1535);
            b.Grows(CityTree.Round, CityTree.Palm, CityTree.Olive, CityTree.Flame);
            b.Grows(CityTree.Bush, CityTree.Agave, CityTree.Bush);
            b.Meadow = new CityMeadow { Height = 0.3f, Flowers = new[] { 0xD0479A, 0xF2D24B, 0xE8604A }, Blooming = 0.14f };
            int stone = b.Stone(0xBDB2A0), paving = b.Paving(0xC4BBAB), asphalt = b.Asphalt, grass = b.Grass(0x6FA048, 0x5C883C), pebbles = b.Dirt(0x8F887C, 0x7A746A), cliff = b.Dirt(0xA8977C, 0x8C7C64), bed = b.Dirt(0x6A6658, 0x565346), plaza = b.Paving(0xD6CCB8), dust = b.Dirt(0xC4AC84, 0xB09870), white = b.Paint(0xF4F0E6), wood = b.Paint(0x5A3A26), trim = b.Stone(0xEDE4CE);
            b.Landscape((x, z) =>
            {
                float shore = Shore(x, z), beach = shore < 0f ? CityMath.Lerp(0f, -9f, CityMath.Smooth(0f, -52f, shore)) : 4.8f * CityMath.Clamp(shore / 26f, 0f, 1f);
                float top = 22f + CityMath.Fractal(x / 90f, z / 90f, 5, 2) * 0.6f, high = top + 1.5f * CityMath.Fractal(x / 13f, z / 13f, 9, 2) * CityMath.Smooth(-150f, -168f, x);
                float land = CityMath.Lerp(beach, high, CityMath.Smooth(50f, 65f, shore));
                float cut = CityMath.Smooth(8f, 17f, Math.Min(Math.Abs(z - NORTH), Math.Abs(z - SOUTH)));
                land = Math.Min(land, CityMath.Lerp(Math.Min(land, Cut(x)), land, cut));
                return land + Hill(x, z, CROSS_X, CROSS_Z, 12f, 64f, 31f);
            }, paving);
            bool InKennedy(float x, float z) => In(x, z, -54f, -80f, 26f, 42f);
            bool InHuaca(float x, float z) => In(x, z, HUACA_X, HUACA_Z, 58f, 50f);
            bool InWater(float x, float z) => In(x, z, WATER_X, WATER_Z, 27f, 48f);
            bool InLove(float x, float z) => x > -168f && x < -156f && z > 84f && z < 300f || x > -168f && x < -156f && z > -160f && z < 20f || x > -166f && x < -120f && z > 88f && z < 132f;
            b.Cover(pebbles, (x, z, h) => Shore(x, z) < 27f);
            b.Cover(cliff, (x, z, h) => Shore(x, z) > 48f && h > 6f && h < 21.2f && x < -100f || Away(x, z, CROSS_X, CROSS_Z) < 62f && h > 24f);
            b.Cover(grass, (x, z, h) => InKennedy(x, z) || InWater(x, z) || InLove(x, z) && h > 21f || In(x, z, MAYOR_X, MAYOR_Z, 14f, 14f) || In(x, z, MARTIN_X, MARTIN_Z, 20f, 20f));
            b.Cover(plaza, (x, z, h) => In(x, z, MAYOR_X, MAYOR_Z, 14f, 3f) || In(x, z, MAYOR_X, MAYOR_Z, 3f, 14f) || In(x, z, MARTIN_X, MARTIN_Z, 20f, 3f) || In(x, z, MARTIN_X, MARTIN_Z, 3f, 20f) || InKennedy(x, z) && (Math.Abs(x + 54f) < 2.5f || Math.Abs(z + 78f) < 2.5f));
            b.Cover(dust, (x, z, h) => InHuaca(x, z));
            b.Cover(bed, (x, z, h) => h < -0.6f);
            b.Wild = (x, z) => Away(x, z, CROSS_X, CROSS_Z) < 60f && Away(x, z, CROSS_X, CROSS_Z) > 16f;
            b.NoHouses = (x, z) => Shore(x, z) < 76f || InCut(x, z, 21f) || InKennedy(x, z) || InHuaca(x, z) || InWater(x, z) || InLove(x, z) || In(x, z, MAYOR_X, MAYOR_Z, 82f, 82f) && !(x < 84f || z < 104f) || In(x, z, 216f, 145f, 24f, 30f) || In(x, z, MARTIN_X, MARTIN_Z, 28f, 30f) || In(x, z, 103f, MARTIN_Z, 13f, 26f) || In(x, z, FIELD_X, FIELD_Z, 52f, 42f) || Away(x, z, CROSS_X, CROSS_Z) < 15f || In(x, z, -140f, -54f, 24f, 46f) || In(x, z, -128f, -128f, 16f, 16f) || In(x, z, -14f, 72f, 18f, 18f) || In(x, z, -128f, 110f, 30f, 24f) || In(x, z, 262f, 102f, 18f, 30f);

            string[] signs = { "CEVICHE", "PISCO", "CAFE", "HOTEL", "CHIFA", "POLLO", "LIBROS", "ALPACA", "ANTICUCHO", "FARMACIA", "PLATA", "CINE" };
            int[] shops = { b.Shops(0x4A3A2E, 0xC9303A), b.Shops(0x2F5A4A, 0xF0EBDF), b.Shops(0x35506A, 0xE9B93A), b.Shops(0x6A4A34, 0xD0479A) };
            int[] flat = { b.Concrete(0xC4B9A4), b.Plaster(0xCFC0A2) };
            var old = new CityStyle
            {
                Walls = new[] { b.Plaster(0xE9BE58), b.Plaster(0xD98A62), b.Plaster(0xF0E4CA), b.Plaster(0xA9C4C9), b.Plaster(0xC9605A), b.Plaster(0xE3CFA0), b.Plaster(0x9CBF98) }, Shops = shops, Signs = signs, Roofs = flat, Trim = b.Paint(0xF4EBD6), Accents = new[] { wood, b.Paint(0x3F6A58) }, Inside = b.Plaster(0xEFE4CC),
                Window = CityWindow.French, MinFloors = 2, MaxFloors = 3, MinWidth = 11f, MaxWidth = 18f, Sidewalk = 4f, Behind = 0.8f, Alleys = 0.08f, Tables = 0.4f, Banners = 0.15f,
            };
            var barranco = new CityStyle
            {
                Walls = new[] { b.Plaster(0x4F9FC0), b.Plaster(0xE8604A), b.Plaster(0xF0C04A), b.Plaster(0xC45A8A), b.Plaster(0xF0E6D2), b.Plaster(0x6FB08A) }, Shops = shops, Signs = signs, Roofs = flat, Trim = white, Accents = new[] { white, wood }, Inside = b.Plaster(0xEFE4CC),
                Window = CityWindow.Shutters, MinFloors = 1, MaxFloors = 3, MinWidth = 10f, MaxWidth = 15f, Sidewalk = 4f, Behind = 0.7f, Alleys = 0.2f, Tables = 0.5f,
            };
            var towers = new CityStyle
            {
                Walls = new[] { b.Glass(0x7FA4B0, 0xE6E6E0), b.Windows(0xEFE9DC), b.Glass(0x9CBCC0, 0xF0F0EA), b.Plaster(0xE9E2D4), b.Windows(0xDCCBB0) }, Shops = shops, Signs = signs, Roofs = flat, Trim = white, Accents = new[] { b.Paint(0x6A8A94) }, Inside = b.Plaster(0xEFE9DA),
                Window = CityWindow.Balconies, MinFloors = 6, MaxFloors = 14, MinWidth = 15f, MaxWidth = 21f, Sidewalk = 5.5f, Behind = 0.5f, Alleys = 0.3f, Tables = 0.3f, Others = new[] { barranco }, Mix = 0.2f,
            };
            var hill = new CityStyle
            {
                Walls = new[] { b.Brick(0xB5704E, 0xC9B49A), b.Plaster(0xF0B04A), b.Plaster(0x4FA8C4), b.Plaster(0xE8709A), b.Plaster(0x7FC46A), b.Plaster(0xF0E6D2) }, Shops = shops, Signs = signs, Roofs = new[] { b.Corrugated(0x9A958A), b.Concrete(0xB0A99C) }, Trim = b.Concrete(0xBDB6A8), Accents = new[] { white }, Inside = b.Plaster(0xE9DDC4),
                Window = CityWindow.Sills, MinFloors = 1, MaxFloors = 3, MinWidth = 8f, MaxWidth = 11f, MinDepth = 8f, MaxDepth = 9f, Sidewalk = 3f, Behind = 0.9f, Alleys = 0.1f, Tanks = 0.5f,
            };
            b.Horizon(dust, towers, 0.01f);
            b.NoDistantHouses = (x, z) => x < -150f;
            Peaks(b, 15f, 165f, 1150f, 260f, b.Dirt(0xA0907A, 0x8A7A66));

            CityRoad Way(float width, CityStyle style, params float[] spots) => b.Road(width, style, asphalt, paving, spots);
            // The coast road below the cliffs, and the ways up
            var spots = new float[42];
            for (int i = 0; i <= 20; i++)
            {
                float z = -384f + i * 38.4f;
                spots[i * 2] = -193f - 9f * CityMath.Sin(z * 1.3f);
                spots[i * 2 + 1] = z;
            }
            var coast = Way(16f, null, spots);
            foreach (float z in new[] { NORTH, SOUTH })
                Way(14f, null, -193f - 9f * CityMath.Sin(z * 1.3f), z, -176f, z, -120f, z, -88f, z);
            // Along the edge
            Way(12f, towers, -146f, 340f, -146f, 260f, -148f, 190f, -146f, 140f, -88f, 138f);
            Way(12f, towers, -88f, 20f, -112f, 14f, -112f, -130f, -88f, -136f);
            Way(12f, barranco, -88f, -236f, -140f, -238f, -142f, -340f);
            var avenue = Way(18f, towers, -88f, -340f, -88f, -190f, -88f, -30f, -88f, 138f, -88f, 340f);
            Way(14f, towers, -20f, -130f, -20f, 20f, -18f, 110f, -20f, 180f, -20f, 340f);
            Way(13f, old, 50f, -340f, 50f, -130f, 50f, 20f, 50f, 180f, 50f, 340f);
            var center = Way(16f, old, 120f, -340f, 120f, -130f, 120f, -15f, 120f, 60f, 120f, 110f);
            Way(13f, old, 190f, -340f, 190f, -130f, 190f, 60f, 190f, 110f, 190f, 180f);
            Way(13f, old, 120f, 110f, 120f, 180f);
            Way(13f, old, 84f, 180f, 84f, 340f);
            Way(13f, old, 300f, -340f, 300f, -130f, 296f, 60f, 296f, 168f);
            Way(13f, towers, -88f, -30f, -20f, -30f, 50f, -32f, 120f, -15f);
            var wide = Way(18f, towers, -88f, -130f, -20f, -130f, 50f, -130f, 120f, -130f, 190f, -130f, 300f, -130f, 384f, -130f);
            Way(13f, towers, -88f, NORTH, -19f, 34f, 50f, 26f);
            Way(13f, old, 120f, -15f, 190f, -15f, 298f, -20f, 384f, -20f);
            Way(13f, old, 50f, 60f, 120f, 60f, 190f, 60f, 296f, 60f, 384f, 58f);
            Way(13f, old, 50f, 110f, 120f, 110f, 190f, 110f, 236f, 112f);
            Way(13f, old, -88f, 180f, -20f, 180f, 50f, 180f, 84f, 180f, 120f, 180f, 192f, 181f);
            Way(13f, towers, -146f, 250f, -88f, 250f, -20f, 250f, 50f, 250f, 84f, 250f, 160f, 248f);
            Way(13f, towers, -146f, 312f, -88f, 312f, 84f, 312f, 196f, 312f);
            Way(13f, barranco, -88f, -250f, -20f, -252f, 50f, -250f, 120f, -250f, 190f, -250f, 300f, -250f);
            Way(13f, barranco, -140f, -306f, -88f, -306f, 50f, -306f, 190f, -306f, 300f, -306f);
            b.Road(7f, hill, b.Cobbles(0x9C948A), paving, Spiral(CROSS_X, CROSS_Z, 66f, 10f, 213f, 560f));
            Way(12f, old, 296f, 168f, 284f, 200f);

            b.CoastRamp(-196f, 20f, -234f, 20f, stone);
            b.CoastRamp(-196f, -40f, -234f, -40f, stone, CityVehicleType.AttackBoat);
            b.CoastRamp(-198f, 150f, -240f, 150f, stone, CityVehicleType.AttackBoat);
            b.CoastRamp(-203f, -76f, -241f, -76f, stone);

            int barrios = b.Point("Barrios Altos", 262f, 62f, 0, 12f, 18f, 90f);
            int cross = b.Point("San Cristobal", CROSS_X - 3f, CROSS_Z - 3f, -1, 6f, 15f);
            int mayor = b.Point("Plaza Mayor", MAYOR_X, MAYOR_Z - 14f, -1, 9f);
            int martin = b.Point("Plaza San Martin", MARTIN_X, MARTIN_Z - 13f, -1, 9f);
            int water = b.Point("Water Park", WATER_X + 14f, WATER_Z, -1, 8f);
            int stadium = b.Point("Estadio Nacional", FIELD_X, FIELD_Z, -1, 9f);
            int huaca = b.Point("Huaca Pucllana", HUACA_X + 40f, HUACA_Z + 30f, -1, 9f);
            int kennedy = b.Point("Parque Kennedy", -54f, -66f, -1, 9f);
            int isidro = b.Point("San Isidro", -20f, 34f, -1, 9f);
            int larco = b.Point("Larcomar", -134f, -54f, -1, 9f);
            int love = b.Point("Parque del Amor", -134f, 104f, -1, 9f);
            int verde = b.Point("Costa Verde", -196f, 106f, -1, 9f);
            int pier = b.Point("The Pier", -192f, -12f, -1, 9f);
            int south = b.Point("Barranco", -88f, -262f, 1, 12f, 18f, 90f);
            b.Link(barrios, cross, barrios, mayor, barrios, martin, cross, mayor, mayor, martin, martin, water, water, stadium, barrios, stadium, martin, isidro, water, kennedy, isidro, kennedy, isidro, love, love, verde, verde, pier, kennedy, larco, larco, pier, kennedy, huaca, huaca, stadium, huaca, south, pier, south, larco, south, mayor, isidro);
            b.LinkByWater(verde, pier, pier, south);

            PlazaMayor(b, white, trim, wood);
            Martin(b, white, trim);
            Huaca(b);
            Fountains(b);
            Bowl(b, FIELD_X, FIELD_Z, 0f, 94f, 74f, 15f, b.Paint(0xC9303A), white, b.Concrete(0xC9C2B4), b.Paint(0xC9303A), b.Grass(0x5FA048, 0x4F8C3C), 12f);
            Goals(b, FIELD_X, FIELD_Z, 0f, 48f);
            Cross(b, white);
            Cathedral(b, -54f, -106f, 180f, 17f, 26f, 12f, b.Windows(0xF0E6D0, 0x4A545C), trim, b.RoofTiles(0xA8583C), 2, 20f, 7f, trim, true);
            Larcomar(b, white);
            Love(b);
            Lighthouse(b, white);
            Pier(b, white);
            Sighs(b);
            b.Skyscraper(-14f, 72f, 26f, 24f, 116f, b.Glass(0x8FB0B8, 0xE9E9E4), white, 2);
            b.Market(262f, 102f, 90f, 2, 4, 0xC9303A, 0xF0EBDF, 0xE9B93A, 0xD0479A);
            foreach (var spot in new[] { new V3(-270f, 60f, 30f), new V3(-300f, -90f, 340f), new V3(-286f, 160f, 60f), new V3(-310f, -200f, 100f) })
                b.SailBoat(spot.X, spot.Y, spot.Z, b.Random.Pick(0xF1ECE0, 0xC9303A));

            Army(b, barrios, south, new[] { isidro, huaca }, new[] { mayor, pier, kennedy }, new[] { stadium, verde }, new[] { martin, water, larco, love });
            b.VehicleAt(CityVehicleType.TransportHelicopter, 268f, 20f, 270f);
            b.VehicleAt(CityVehicleType.TransportHelicopter, -62f, -284f, 90f);
            b.Turret(CityTurretType.AntiAir, CROSS_X - 8f, CROSS_Z - 7f, 230f);
            b.Turret(CityTurretType.MachineGun, CROSS_X + 2f, CROSS_Z - 10f, 200f);
            b.Turret(CityTurretType.AntiTank, -150f, -24f, 270f);
            b.Turret(CityTurretType.AntiAir, -126f, 126f, 270f);
            b.Turret(CityTurretType.MachineGun, MAYOR_X + 16f, MAYOR_Z + 16f, 200f);
            b.Turret(CityTurretType.AntiTank, 58f, -116f, 90f);
            b.Turret(CityTurretType.MachineGun, HUACA_X - 30f, HUACA_Z - 38f, 180f);
            b.Turret(CityTurretType.AntiTank, 276f, 46f, 270f);

            b.Avenue(avenue, CityTree.Palm, 18f, 3f, 1f);
            b.Avenue(wide, CityTree.Round, 17f, 3f, 1f);
            b.Avenue(center, CityTree.Flame, 18f, 3f, 0.9f);
            b.Avenue(coast, CityTree.Palm, 26f, 3f, 1f);
            LongBus(b, 84f, -127f, 90f, 0x9AA4AA);
            LongBus(b, -84f, 210f, 0f, 0x9AA4AA);
            b.Bus(53f, -80f, 0f, 0x3E7FC4);
            b.Life(grass, CityTree.Round, 0.28f, new[] { 0xF0EDE4, 0xB9BEC2, 0x26282B, 0xC9302E, 0x3E6FC4, 0xE9C23A }, b.Planter, b.FoodCart, b.Kiosk, b.Planter);
            b.Scatter(40, -54f, -80f, 52f, 7f, (x, z) => b.Tree(b.Random.Pick(CityTree.Round, CityTree.Flame, CityTree.Palm, CityTree.Olive), x, z, 1f), (x, z) => InKennedy(x, z) && z > -88f);
            b.Scatter(44, WATER_X, WATER_Z, 60f, 7f, (x, z) => b.Tree(b.Random.Pick(CityTree.Round, CityTree.Palm, CityTree.Flame), x, z, 1f), (x, z) => InWater(x, z) && Math.Abs(x - WATER_X - 6f) > 15f);
            b.Scatter(60, -150f, 60f, 260f, 9f, (x, z) => b.Tree(b.Random.Pick(CityTree.Palm, CityTree.Olive, CityTree.Bush), x, z, 1f), (x, z) => InLove(x, z) && b.Height(x, z) > 21f && !In(x, z, -140f, 110f, 22f, 20f));

            b.Map.Radius = 326f;
            b.Map.Sky = new CitySky { Sun = 0xFFF0D6, SunPitch = 46f, SunYaw = 40f, Sky = 0x8FB4CC, Fog = 0xDADCD8, FogDensity = 0.0012f };
            b.Map.Eye = new V3(112f, 46f, 92f);
            b.Map.Target = new V3(190f, 24f, 190f);
            return b.Finish();
        }

        /// <summary>
        /// The square where the city began: the cathedral, the palace of the president, and the yellow houses with their balconies
        /// </summary>
        private static void PlazaMayor(CityBuilder b, int white, int trim, int wood)
        {
            int yellow = b.Haussmann(0xE9BA4E), plain = b.Plaster(0xE9BA4E), pale = b.Haussmann(0xE6DCC6), flat = b.Concrete(0xC4B9A4), stone = b.Stone(0xDCCBA6), iron = b.Paint(0x35302C);
            Cathedral(b, 218f, MAYOR_Z, 270f - 180f, 34f, 46f, 15f, b.Windows(0xDCCBA6, 0x4A4640), stone, b.Concrete(0xC4B59A), 2, 27f, 10f, b.Paint(0x4A4A48), true);
            Arcades(b, 100f, MAYOR_Z, 270f, 54f, 24f, 15f, yellow, plain, trim, flat, wood, true);
            // The palace behind its fence
            b.Landmark(142f, 216f, 180f - 180f, 52f, 34f, () =>
            {
                b.Hall(0f, -1f, 6f, 50f, 14f, 20f, pale, flat);
                b.Hall(0f, -1f, -5.5f, 18f, 17f, 5f, pale, flat);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Hall(side * 21.5f, -1f, -6f, 7f, 15f, 6f, pale, flat);
                    b.Columns(side * 5.5f, 0f, -9f, 5f, 3, 0.6f, 13f, trim);
                }
                b.Box(0f, 13f, -9f, 19f, 1.4f, 2.4f, trim);
                b.Gable(0f, 14.4f, -8.4f, 3f, 17f, 3.4f, trim, trim, 90f);
                for (int i = 0; i <= 25; i++)
                    if (Math.Abs(i - 12.5f) > 2f)
                        b.Box(-25f + i * 2f, -0.3f, -15.5f, 0.16f, 3.2f, 0.16f, iron, -1, 0f, false);
                foreach (float side in new[] { -1f, 1f })
                    b.Box(side * 15f, 0.1f, -15.5f, 20f, 0.3f, 0.3f, iron);
                for (int i = 0; i < 4; i++)
                    b.Box((i % 2 == 0 ? -1f : 1f) * (i < 2 ? 5f : 25f), -0.5f, -15.5f, 1f, 4f, 1f, trim);
            });
            Flag(b, 142f, 195f, 90f, 22f, true, 0xC9202E, 0xF4F0E6, 0xC9202E);
            // The bronze fountain in the middle
            b.OnGround(MAYOR_X, MAYOR_Z, 0f, () =>
            {
                int bronze = b.Paint(0x5A5A48), water = b.Paint(0x6FB0C9);
                b.Round(0f, -0.5f, 0f, 24, trim, true, 6f, 0f, 6f, 1.2f, 5.4f, 1.2f, 5.4f, 0.6f);
                b.Cylinder(0f, 0f, 0f, 5.4f, 0.5f, water, 24, false);
                b.Round(0f, 0f, 0f, 12, bronze, true, 1f, 0f, 0.5f, 1.6f, 0.4f, 2.6f, 2.5f, 3.2f, 2.6f, 3.4f, 0.4f, 3.3f, 0.3f, 4.8f, 1.4f, 5.2f, 1.4f, 5.4f, 0.3f, 5.3f, 0.3f, 6.4f, 0.05f, 7.6f);
                for (int i = 0; i < 8; i++)
                    b.Beam(new V3(CityMath.Sin(i * 45f) * 2.4f, 3.2f, CityMath.Cos(i * 45f) * 2.4f), new V3(CityMath.Sin(i * 45f) * 3.8f, 0.5f, CityMath.Cos(i * 45f) * 3.8f), 0.09f, 0.09f, white, false);
            });
            b.ReserveCircle(MAYOR_X, MAYOR_Z, 6.5f);
            foreach (float x in new[] { -10f, 10f })
                foreach (float z in new[] { -10f, 10f })
                    b.Tree(CityTree.Palm, MAYOR_X + x, MAYOR_Z + z, 1.3f);
        }

        // The white square with the liberator on his horse
        private static void Martin(CityBuilder b, int white, int trim)
        {
            int pale = b.Haussmann(0xF0ECE0), plain = b.Plaster(0xF0ECE0), flat = b.Concrete(0xC4B9A4);
            Arcades(b, 100f, MARTIN_Z, 270f, 48f, 20f, 21f, pale, plain, trim, flat);
            Rider(b, MARTIN_X, MARTIN_Z + 3f, 180f, b.Stone(0xD9D2C2), b.Paint(0x4A5A4C), 7f);
            for (int i = 0; i < 4; i++)
                b.Fountain(MARTIN_X + (i % 2 == 0 ? -13f : 13f), MARTIN_Z + (i < 2 ? -13f : 13f), 2.6f, trim);
        }

        /// <summary>
        /// The great platform of mud bricks that stand like books on a shelf
        /// </summary>
        private static void Huaca(CityBuilder b)
        {
            int mud = b.Brick(0xC9A87A, 0xA88A60), top = b.Dirt(0xC4A676, 0xB09262), wood = b.Planks(0x8A6A44);
            b.Landmark(HUACA_X - 8f, HUACA_Z - 4f, 0f, 76f, 66f, () =>
            {
                const float STEP = 3f;
                for (int i = 0; i < 5; i++)
                {
                    float less = i * 6.4f;
                    b.Taper(less * 0.2f, i == 0 ? -1f : i * STEP, less * 0.25f, 72f - less * 2f, 60f - less * 1.9f, i == 0 ? STEP + 1f : STEP, 71f - less * 2f, 59f - less * 1.9f, mud, top);
                }
                // A way up the front that people can walk
                b.Ramp(-20f, -0.2f, -40f + 9.4f - 7f, 5f, 15.2f, 27f, top, 0f);
                for (int i = 0; i < 26; i++)
                {
                    float x = b.Random.Range(-15f, 18f), z = b.Random.Range(-6f, 15f);
                    if (i < 9)
                        b.Box(x, 15f, z, b.Random.Range(2f, 6f), b.Random.Range(0.8f, 1.7f), 0.7f, mud, top, b.Random.Pick(0f, 90f));
                    else
                        b.Cylinder(CityMath.Lerp(-10f, 14f, (i - 9) % 9 / 8f), 14.8f, i < 18 ? 12f : 15f, 0.14f, 2.6f, wood, 5, false);
                }
            });
            for (int i = 0; i < 6; i++)
                b.OnGround(HUACA_X + 36f + i % 2 * 8f, HUACA_Z - 34f + i * 8f, b.Random.Range(0f, 30f), () =>
                {
                    b.Box(0f, -0.5f, 0f, 6f, b.Random.Range(1.4f, 2.4f), 0.9f, mud, top);
                    b.Box(-2.6f, -0.5f, 2.4f, 0.9f, 1.8f, 5f, mud, top);
                });
        }

        // The park with the fountains that shine at night
        private static void Fountains(CityBuilder b)
        {
            int stone = b.Stone(0xC9C0AE), jet = b.Paint(0xDDF0F6);
            b.Fountain(WATER_X - 10f, WATER_Z + 32f, 5f, stone);
            b.Fountain(WATER_X - 10f, WATER_Z - 34f, 5f, stone);
            Pool(b, WATER_X - 12f, WATER_Z, 0f, 12f, 38f, stone);
            b.OnGround(WATER_X - 12f, WATER_Z, 0f, () =>
            {
                // A tunnel of water, and a tall fan in the middle
                for (int i = 0; i < 9; i++)
                    b.Arch(0f, 0.5f, -16f + i * 4f, 4.6f, 4.4f, 0.14f, 0.14f, jet, 0f, 12, false);
                for (int i = -3; i <= 3; i++)
                    b.Beam(new V3(0f, 0.5f, 0f), new V3(0f, 13f - Math.Abs(i), i * 1.9f), 0.2f, 0.2f, jet, false);
            });
        }

        // The cross and the chapel on the hill
        private static void Cross(CityBuilder b, int white)
        {
            b.RoundPlaza(CROSS_X, CROSS_Z, 12f, b.Paving(0xC4BBAB));
            b.OnGround(CROSS_X + 9f, CROSS_Z + 7f, 225f, () =>
            {
                b.Taper(0f, -1f, 0f, 7f, 7f, 4f, 5f, 5f, b.Stone(0xC9BBA0));
                b.Box(0f, 3f, 0f, 1.5f, 20f, 1.5f, white);
                b.Box(0f, 15f, 0f, 11f, 1.5f, 1.5f, white, -1, 0f, false);
            });
            b.Reserve(CROSS_X + 9f, CROSS_Z + 7f, 8f, 8f, 45f);
        }

        /// <summary>
        /// The mall in the edge of the cliff, with terraces above the ocean
        /// </summary>
        private static void Larcomar(CityBuilder b, int white)
        {
            int glass = b.Glass(0x8FB4BC, 0xE9E6DC), stone = b.Stone(0xD9CDB4), deck = b.Planks(0xB08A5A), rail = b.Paint(0x9AA4A8);
            b.Landmark(-144f, -54f, 90f, 74f, 22f, () =>
            {
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Hall(side * 24f, -1f, 2f, 24f, 9f, 16f, glass, deck);
                    b.Box(side * 24f, 8f, 2f, 25f, 0.6f, 17f, stone);
                    b.Hall(side * 29f, 8.6f, 4f, 12f, 5f, 9f, glass, white);
                    for (int i = 0; i < 3; i++)
                        b.Box(side * 24f - 8f + i * 8f, -0.5f, -7.4f, 1f, 9f, 1f, stone);
                }
                b.Box(0f, 7.4f, 7f, 24f, 0.7f, 6f, deck);
                b.Sign("LARCOMAR", 0f, 8.2f, 5.5f, 0f, 1.9f, b.Paint(0xC9302E));
                b.Box(0f, 8.1f, 6f, 20f, 2.6f, 0.5f, white);
                b.Sign("LARCOMAR", 0f, 8.2f, 6.5f, 180f, 1.9f, b.Paint(0xC9302E));
                for (int i = 0; i <= 18; i++)
                    b.Box(-36f + i * 4f, -0.2f, 10.6f, 0.14f, 1.3f, 0.14f, rail, -1, 0f, false);
                b.Box(0f, 0.95f, 10.6f, 72f, 0.12f, 0.14f, rail, -1, 0f, false);
            });
        }

        /// <summary>
        /// The two lovers, and the wall of broken tiles that waves around them
        /// </summary>
        private static void Love(CityBuilder b)
        {
            int clay = b.Paint(0xA8553A), stone = b.Paint(0xD9CDB4);
            int[] tiles = { b.Paint(0xE8604A), b.Paint(0xF2C84B), b.Paint(0x3E7FC4), b.Paint(0x4FA86A), b.Paint(0xF4F0E6), b.Paint(0xD0479A) };
            b.OnGround(-144f, 112f, 90f, () =>
            {
                b.Cylinder(0f, -0.5f, 0f, 6.5f, 1.3f, stone, 20);
                b.Box(0f, 0.6f, 0.4f, 9.4f, 1.1f, 4f, stone);
                V3 At(float x, float y, float z) => new V3(x, y, z);
                // One leans over the other. Both sit on the ground with their legs apart.
                b.Beam(At(-3.9f, 2f, 0.3f), At(-0.6f, 2.3f, -0.6f), 1.2f, 1.2f, clay);
                b.Beam(At(-3.6f, 2f, 1.3f), At(0f, 2f, 1.5f), 1.2f, 1.2f, clay);
                b.Beam(At(-0.6f, 2.3f, -0.6f), At(-1.5f, 1.7f, -1.9f), 0.9f, 0.9f, clay, false);
                b.Beam(At(-2.9f, 1.9f, 0.8f), At(-1.9f, 4.9f, 0.5f), 2.4f, 1.7f, clay);
                b.Beam(At(-1.9f, 4.9f, 0.5f), At(-1.1f, 5.7f, 0.3f), 0.9f, 0.9f, clay, false);
                b.Beam(At(3.7f, 2f, 0.5f), At(0.8f, 2.6f, -0.5f), 1.3f, 1.3f, clay);
                b.Beam(At(2.9f, 1.9f, 0.9f), At(2f, 5.2f, 0.6f), 2.6f, 1.9f, clay);
                b.Beam(At(2f, 5.2f, 0.6f), At(1f, 6.1f, 0.3f), 1f, 1f, clay, false);
                Ball(b, -0.66f, 4.9f, 0.2f, 0.82f, clay, 12, 0f);
                Ball(b, 0.76f, 5.2f, 0.2f, 0.86f, clay, 12, 0f);
                b.Beam(At(2.6f, 4.7f, -0.5f), At(-2.2f, 3.6f, -0.7f), 0.7f, 0.7f, clay, false);
                b.Beam(At(-2.4f, 4.5f, -0.4f), At(2.2f, 4.1f, -1f), 0.6f, 0.6f, clay, false);
            });
            b.ReserveCircle(-144f, 112f, 7f);
            V3 On(float t) => new V3(-154f + CityMath.Sin(t * 900f) * 2.4f, 0f, 92f + t * 38f);
            for (int i = 0; i < 30; i++)
            {
                V3 from = On(i / 30f), to = On((i + 1) / 30f);
                float yaw = CityBuilder.Direction(from.X, from.Z, to.X, to.Z) - 90f, high = 1.5f + CityMath.Sin(i * 50f) * 0.5f;
                b.OnGround((from.X + to.X) / 2f, (from.Z + to.Z) / 2f, yaw, () =>
                {
                    b.Box(0f, -0.4f, 0f, 1.9f, high + 0.4f, 0.8f, stone);
                    for (int k = 0; k < 4; k++)
                        b.Box(-0.7f + k * 0.45f, 0.2f + b.Random.Range(0f, high - 0.7f), 0f, 0.4f, 0.4f, 0.9f, b.Random.Pick(tiles), -1, 0f, false);
                });
            }
        }

        private static void Lighthouse(CityBuilder b, int white)
        {
            int blue = b.Paint(0x2F4F7A), dark = b.Paint(0x35403C);
            b.Landmark(-130f, -122f, 90f, 10f, 10f, () =>
            {
                b.Cylinder(0f, -1f, 0f, 4.4f, 2f, b.Stone(0xBDB2A0), 16);
                for (int i = 0; i < 6; i++)
                    b.Round(0f, 1f + i * 3f, 0f, 14, i % 2 == 0 ? blue : white, true, 2.5f - i * 0.13f, 0f, 2.5f - (i + 1) * 0.13f, 3f);
                b.Cylinder(0f, 19f, 0f, 2.6f, 0.4f, dark, 14);
                b.Cylinder(0f, 19.4f, 0f, 1.3f, 2.4f, b.Paint(0xF2DC8A), 10, false);
                b.Round(0f, 21.8f, 0f, 10, blue, false, 1.8f, 0f, 1f, 1f, 0.1f, 2f);
            });
        }

        // The restaurant on the long pier
        private static void Pier(CityBuilder b, int white)
        {
            b.Pier(-206f, -4f, -286f, -4f, 6f);
            int wall = b.Windows(0xF2EEE2, 0x4A6A74), green = b.RoofTiles(0x4F8A78), deck = b.Planks(0x9A7A58), post = b.Paint(0x6A543C);
            b.At(-296f, 0f, -4f, 270f, () =>
            {
                b.Box(0f, 1.6f, 0f, 30f, 0.7f, 24f, deck);
                for (int i = 0; i < 12; i++)
                    b.Cylinder(-12f + i % 4 * 8f, -10f, -9f + i / 4 * 9f, 0.5f, 11.8f, post, 6);
                b.Hall(0f, 2.3f, 1f, 18f, 4.6f, 13f, wall, green);
                b.Taper(0f, 6.9f, 1f, 20f, 15f, 3.4f, 7f, 3f, green);
                b.Hall(0f, 10f, 1f, 5f, 3f, 5f, wall, green);
                b.Taper(0f, 13f, 1f, 6.4f, 6.4f, 4f, 0.2f, 0.2f, green);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Cylinder(side * 10.6f, 2.3f, 1f, 3.2f, 4.6f, wall, 8);
                    b.Round(side * 10.6f, 6.9f, 1f, 8, green, false, 3.9f, 0f, 0.1f, 4.2f);
                }
                b.Sign("LA ROSA NAUTICA", 0f, 7.2f, -7.4f, 0f, 1f, b.Paint(0x2F5A4A));
            });
        }

        // The old wooden bridge over the way down to the sea
        private static void Sighs(CityBuilder b)
        {
            int wood = b.Planks(0x8A5A38), red = b.Paint(0x8A4A30);
            float x = -128f, y = b.Height(x, SOUTH - 17f);
            b.At(x, Math.Max(y, b.Height(x, SOUTH + 17f)), SOUTH, 0f, () =>
            {
                b.Box(0f, -0.25f, 0f, 3.4f, 0.3f, 37f, wood);
                foreach (float side in new[] { -1.6f, 1.6f })
                {
                    b.Box(side, 1f, 0f, 0.16f, 0.16f, 36f, red);
                    for (int i = 0; i <= 18; i++)
                        b.Box(side, 0f, -18f + i * 2f, 0.14f, 1.1f, 0.14f, red, -1, 0f, false);
                    foreach (float end in new[] { -1f, 1f })
                        b.Beam(new V3(side, -4.6f, end * 15f), new V3(side, -0.4f, end * 6f), 0.3f, 0.3f, red, false);
                }
                b.Box(0f, 1.1f, 0f, 0.1f, 0.1f, 0.1f, red, -1, 0f, false);
            });
        }
    }
}

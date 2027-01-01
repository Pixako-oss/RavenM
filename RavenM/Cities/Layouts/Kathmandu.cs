using System;
using static RavenM.Cities.Layouts.Shared;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Kathmandu under the snow of the Himalaya: pagodas around Durbar Square, the two great stupas with their eyes, the lanes of
    /// Thamel below strings of prayer flags, and the temples of Pashupatinath and Patan at the Bagmati.
    /// </summary>
    public static class Kathmandu
    {
        private static readonly float[] BAGMATI = { 300f, 470f, 276f, 300f, 262f, 120f, 262f, -60f, 240f, -150f, 176f, -198f, 60f, -202f, -120f, -200f, -300f, -206f, -470f, -214f };
        private const float HALF = 14f, DURBAR_X = -60f, DURBAR_Z = -8f, MONKEY_X = -246f, MONKEY_Z = 70f, BOUDHA_X = 174f, BOUDHA_Z = 198f, GOLD_X = 212f, GOLD_Z = -104f, PATAN_X = -36f, PATAN_Z = -288f, POND_X = 73f, POND_Z = 20f, TOWER_X = 14f, TOWER_Z = -112f, SINGHA_X = 146f, SINGHA_Z = 34f;

        public static CityMap Build()
        {
            var b = new CityBuilder("kathmandu", "Kathmandu", 723);
            b.Grows(CityTree.Round, CityTree.Round, CityTree.Banyan, CityTree.Blossom);
            b.Grows(CityTree.Pine, CityTree.Pine, CityTree.Fir, CityTree.Eucalyptus);
            b.Meadow = new CityMeadow { Height = 0.35f, Flowers = new[] { 0xF2A21E, 0xE8604A, 0xF2D24B }, Blooming = 0.12f };
            int stone = b.Stone(0xB0A594), paving = b.Paving(0xB5A896), asphalt = b.Asphalt, grass = b.Grass(0x6A9A46, 0x56823A), forest = b.Grass(0x4A7E3A, 0x3C6A30), bricks = b.Cobbles(0xA8694E), square = b.Paving(0xB98A6E), bed = b.Dirt(0x7A6E58, 0x645A48), white = b.Paint(0xF4F0E6), deck = b.Concrete(0xB5B0A4);
            var river = new CityRiver(BAGMATI, 3);
            bool IsEast(float x, float z) => x > 200f && river.Distance(x, z) > HALF && x > River(z);
            b.Landscape((x, z) =>
            {
                float land = 7f + CityMath.Fractal(x / 90f, z / 90f, 5, 2) * 0.8f;
                land += Hill(x, z, MONKEY_X, MONKEY_Z, 22f, 72f, 32f);
                land += 13f * CityMath.Smooth(HALF + 16f, HALF + 74f, x > River(z) && z > -190f ? river.Distance(x, z) : 0f);
                return CityMath.Lerp(-1.1f, land, CityBuilder.Bank(river, x, z, HALF));
            }, paving);
            bool OnMonkey(float x, float z) => Away(x, z, MONKEY_X, MONKEY_Z) < 74f;
            bool InField(float x, float z) => In(x, z, 73f, -96f, 29f, 62f);
            bool InPalace(float x, float z) => In(x, z, 73f, 172f, 29f, 45f);
            b.Cover(grass, (x, z, h) => InField(x, z) || InPalace(x, z) || In(x, z, POND_X, POND_Z, 29f, 34f) || In(x, z, SINGHA_X, 2f, 25f, 20f) || IsEast(x, z));
            b.Cover(forest, (x, z, h) => OnMonkey(x, z) && Away(x, z, MONKEY_X, MONKEY_Z) > 25f || IsEast(x, z) && river.Distance(x, z) > HALF + 24f);
            b.Cover(square, (x, z, h) => In(x, z, DURBAR_X, DURBAR_Z, 48f, 46f) || In(x, z, PATAN_X, PATAN_Z, 40f, 34f) || Away(x, z, BOUDHA_X, BOUDHA_Z) < 42f || In(x, z, GOLD_X + 2f, GOLD_Z, 24f, 34f));
            b.Cover(bed, (x, z, h) => h < 0.7f);
            b.Wild = (x, z) => OnMonkey(x, z) && Away(x, z, MONKEY_X, MONKEY_Z) > 30f || IsEast(x, z) && river.Distance(x, z) > HALF + 26f;
            b.NoHouses = (x, z) => river.Distance(x, z) < HALF + 10f || OnMonkey(x, z) || IsEast(x, z) || InField(x, z) || InPalace(x, z) || In(x, z, POND_X, POND_Z, 30f, 36f) || In(x, z, DURBAR_X, DURBAR_Z, 50f, 48f) || In(x, z, PATAN_X, PATAN_Z, 42f, 36f) || Away(x, z, BOUDHA_X, BOUDHA_Z) < 41f || In(x, z, GOLD_X + 4f, GOLD_Z, 32f, 38f) || In(x, z, SINGHA_X, 20f, 28f, 44f) || In(x, z, TOWER_X, TOWER_Z, 12f, 16f) || In(x, z, 124f, 76f, 9f, 9f) || In(x, z, -272f, -124f, 12f, 12f);

            string[] signs = { "MOMO", "TREKKING", "THANGKA", "TEA", "HOTEL", "CHIYA", "PASHMINA", "EVEREST", "DAL BHAT", "BOOKS", "KHUKURI", "YAK" };
            int[] shops = { b.Shops(0x3A4450, 0xC9302E), b.Shops(0x5A3A2A, 0xE9A23A), b.Shops(0x2F5A4A, 0xF0EBDF), b.Shops(0x35506A, 0xD0479A) };
            int[] flat = { b.Concrete(0xB5AEA0), b.Concrete(0xA39C90) };
            int wood = b.Paint(0x4A2E20), brick = b.Brick(0xA8553A, 0xBF8A70);
            var newar = new CityStyle
            {
                Walls = new[] { brick, b.Brick(0xB5623F, 0xC99A80), b.Brick(0x98503A, 0xB58A72), b.Plaster(0xE3CFA8) }, Shops = shops, Signs = signs, Roof = CityRoof.Gable, Roofs = new[] { b.RoofTiles(0x8A4A34), b.RoofTiles(0x7A4430) }, Trim = b.Paint(0x6A4630), Accents = new[] { wood, b.Paint(0x5A3A28) }, Inside = b.Plaster(0xE6D6BA),
                Window = CityWindow.Shutters, MinFloors = 2, MaxFloors = 4, MinWidth = 8f, MaxWidth = 12f, MinDepth = 8f, MaxDepth = 11f, Sidewalk = 2f, Behind = 0.7f, Alleys = 0.06f, Tables = 0.3f,
            };
            var town = new CityStyle
            {
                Walls = new[] { b.Plaster(0xE9A07A), b.Plaster(0xF0D9A0), b.Plaster(0x9CC4B0), b.Plaster(0xE3B8C4), b.Plaster(0xF0EADA), b.Plaster(0xA9C4DC), brick, b.Concrete(0xBDB6A8) }, Shops = shops, Signs = signs, Roofs = flat, Trim = b.Paint(0xF0E8D6), Accents = new[] { wood, b.Paint(0x3F6A58), white }, Inside = b.Plaster(0xEDE2CA),
                Window = CityWindow.Balconies, MinFloors = 3, MaxFloors = 6, MinWidth = 9f, MaxWidth = 14f, MinDepth = 9f, MaxDepth = 12f, Sidewalk = 3f, Behind = 0.7f, Alleys = 0.12f, Tanks = 0.8f, Banners = 0.5f, Tables = 0.25f,
            };
            b.Horizon(b.Grass(0x6F8F50, 0x5C7A42), town, 0f);
            b.NoDistantHouses = (x, z) => z > 800f;
            Peaks(b, -62f, 62f, 1500f, 440f, b.Dirt(0x6F7A8C, 0x5C6678), b.Paint(0xF4F7FA), 0.36f);
            Peaks(b, 80f, 285f, 1100f, 170f, b.Dirt(0x5A7A52, 0x4A6844));

            CityRoad Way(float width, CityStyle style, params float[] spots) => b.Road(width, style, asphalt, paving, spots);
            CityRoad Lane(float width, CityStyle style, params float[] spots) => b.Road(width, style, bricks, paving, spots);
            var kanti = Way(15f, town, 34f, 384f, 34f, 224f, 34f, 64f, 34f, -24f, 34f, -168f);
            var durbar = Way(16f, town, 112f, 384f, 112f, 224f, 112f, 64f, 112f, -24f, 112f, -168f);
            Way(13f, town, 34f, 224f, 112f, 224f);
            Way(13f, town, -168f, 64f, -116f, 62f, -4f, 62f, 34f, 64f, 112f, 64f, 182f, 66f, 236f, 66f);
            Way(14f, town, 34f, -24f, 112f, -24f, 180f, -24f, 232f, -20f);
            Way(14f, town, -340f, -166f, -168f, -166f, -116f, -165f, 34f, -168f, 112f, -168f, 176f, -160f);
            Way(13f, town, 180f, 66f, 180f, -24f, 178f, -100f, 176f, -160f);
            Way(13f, town, 236f, 340f, 236f, 136f, 234f, 66f, 232f, -20f, 232f, -52f);
            Way(13f, town, 112f, 136f, 236f, 136f);
            Way(13f, town, 112f, 262f, 236f, 262f);
            Way(13f, town, 34f, 318f, 236f, 318f);
            // The old city
            Lane(9f, newar, -116f, -165f, -116f, -62f, -116f, 62f);
            Lane(9f, newar, -4f, 62f, -4f, -62f, -6f, -166f);
            Lane(8f, newar, -168f, -62f, -116f, -62f, -4f, -62f, 34f, -62f);
            Lane(8f, newar, -60f, -62f, -60f, -166f);
            Lane(8f, newar, -116f, -114f, -6f, -114f);
            Lane(8f, newar, -168f, 0f, -116f, 0f);
            Lane(8f, newar, -4f, 20f, 34f, 20f);
            // Thamel
            foreach (float x in new[] { -116f, -66f, -16f })
                Lane(8f, town, x, 62f, x, 120f, x - 2f, 224f, x, 318f);
            foreach (float z in new[] { 120f, 172f, 224f, 270f })
                Lane(8f, town, -168f, z, 34f, z);
            Way(13f, town, -340f, 318f, -168f, 318f, 34f, 318f);
            Way(14f, town, -168f, 384f, -168f, 64f, -168f, -62f, -168f, -166f);
            Way(13f, town, -340f, 196f, -168f, 196f);
            Way(13f, town, -340f, 256f, -168f, 256f);
            Way(13f, town, -334f, 384f, -334f, 196f, -336f, 60f, -334f, -166f);
            Way(13f, town, -334f, -44f, -250f, -44f, -168f, -40f);
            Way(13f, town, -336f, -104f, -168f, -104f);
            Way(12f, town, -250f, -44f, -250f, -166f);
            // Around the stupa of Boudha
            Lane(7f, newar, Circle(BOUDHA_X, BOUDHA_Z, 37f));
            Lane(8f, null, BOUDHA_X, 136f, BOUDHA_X, 162f);
            Lane(8f, null, BOUDHA_X, 262f, BOUDHA_X, 234f);
            b.Road(8f, null, asphalt, -1, Spiral(MONKEY_X, MONKEY_Z, 72f, 23f, 90f, 520f));
            Way(11f, null, -168f, 68f, -176f, 69f);
            // Patan, south of the river
            Way(14f, town, -384f, -244f, -230f, -240f, -116f, -236f, 24f, -236f, 112f, -238f, 200f, -240f, 384f, -250f);
            foreach (float x in new[] { -230f, -170f, -92f, 24f, 112f, 190f })
                Way(x == -92f || x == 24f ? 11f : 13f, x == -92f || x == 24f ? newar : town, x, x < -116f ? -239f : -238f, x, -384f);
            Way(12f, newar, -230f, -296f, -92f, -296f);
            Way(12f, newar, 24f, -290f, 190f, -290f);
            Way(12f, newar, -230f, -340f, 190f, -340f);

            b.Quay(stone, 4f, river.Beside(0.02f, 0.98f, 90, t => HALF - 0.6f));
            b.Quay(stone, 4f, river.Beside(0.02f, 0.98f, 90, t => 0.6f - HALF));
            void Over(float x, float width)
            {
                float z = River_(x);
                Way(width, null, x, -166f, x, z + HALF + 6f);
                b.Bridge(x, z + HALF + 7f, x, z - HALF - 7f, width, 1.2f, deck, stone);
                Way(width, null, x, z - HALF - 6f, x, -238f);
            }
            Over(-230f, 12f);
            Over(-116f, 12f);
            Over(112f, 14f);
            b.Bridge(236f, -52f, 290f, -52f, 11f, 1.2f, deck, stone);
            Way(12f, null, 290f, -52f, 322f, -56f, 326f, -140f, 322f, -236f, 322f, -248f);
            Way(12f, null, 322f, -56f, 330f, 60f, 340f, 200f, 346f, 384f);

            int boudha = b.Point("Boudhanath", BOUDHA_X, 158f, 0, 10f, 16f, 90f);
            int narayan = b.Point("Narayanhiti", 73f, 146f, -1, 9f);
            int thamel = b.Point("Thamel", -66f, 172f, -1, 9f);
            int north = b.Point("Balaju", -250f, 226f, -1, 10f);
            int monkey = b.Point("Swayambhunath", MONKEY_X + 14f, MONKEY_Z - 16f, -1, 7f, 15f);
            int square_ = b.Point("Durbar Square", DURBAR_X + 6f, DURBAR_Z - 4f, -1, 9f);
            int pond = b.Point("Rani Pokhari", 112f, 44f, -1, 9f);
            int singha = b.Point("Singha Durbar", SINGHA_X, -10f, -1, 9f);
            int tundi = b.Point("Tundikhel", 73f, -112f, -1, 10f);
            int dhara = b.Point("Dharahara", TOWER_X - 6f, TOWER_Z + 22f, -1, 8f);
            int gold = b.Point("Pashupatinath", GOLD_X - 16f, GOLD_Z + 24f, -1, 8f);
            int kali = b.Point("Kalimati", -208f, -104f, -1, 9f);
            int patan = b.Point("Patan Durbar", PATAN_X - 4f, PATAN_Z + 4f, -1, 8f);
            int south = b.Point("Jhamsikhel", -170f, -300f, 1, 12f, 18f, 90f);
            b.Link(boudha, narayan, boudha, singha, boudha, gold, narayan, thamel, narayan, pond, thamel, north, north, monkey, thamel, square_, monkey, square_, monkey, kali, square_, pond, square_, dhara, pond, singha, singha, tundi, dhara, tundi, gold, tundi, gold, singha, dhara, kali, kali, south, tundi, patan, dhara, patan, patan, south, gold, patan);

            Durbar(b, brick, wood, white);
            Monkeys(b, white);
            b.RoundPlaza(BOUDHA_X, BOUDHA_Z, 31f, b.Paving(0xC9BBA6));
            Stupa(b, BOUDHA_X, BOUDHA_Z, 1f, 3, white);
            Pashupati(b, brick, wood, stone, river);
            Patan(b, brick, wood);
            Dharahara(b, white);
            Pond(b, white);
            Clock(b, white);
            Singha(b, white);
            Narayanhiti(b, white);
            b.Market(-272f, -124f, 0f, 2, 3, 0xE9A23A, 0xC9302E, 0x3F8A6C, 0x3E7FC4);
            // Prayer flags over the lanes
            foreach (float x in new[] { -116f, -66f, -16f })
                for (float z = 82f; z < 300f; z += 17f)
                {
                    float y = b.Height(x, z) + b.Random.Range(6.4f, 9f);
                    Flags(b, new V3(x - 5.6f, y, z + b.Random.Range(-3f, 3f)), new V3(x + 5.6f, y + b.Random.Range(-0.6f, 0.6f), z + b.Random.Range(-3f, 3f)), 0.8f);
                }
            foreach (float z in new[] { 120f, 172f, 224f, 270f })
                for (float x = -98f; x < 20f; x += 24f)
                    if (Math.Abs(x + 66f) > 9f && Math.Abs(x + 16f) > 9f)
                    {
                        float y = b.Height(x, z) + b.Random.Range(6.4f, 9f);
                        Flags(b, new V3(x, y, z - 5.6f), new V3(x + b.Random.Range(-3f, 3f), y, z + 5.6f), 0.8f);
                    }

            Army(b, boudha, south, new[] { tundi, north }, new[] { narayan, kali }, new[] { singha, pond }, new[] { thamel, dhara, gold, patan });
            b.VehicleAt(CityVehicleType.Quad, MONKEY_X + 19f, MONKEY_Z - 8f, 120f);
            b.VehicleAt(CityVehicleType.TransportHelicopter, 73f, -60f, 180f);
            b.VehicleAt(CityVehicleType.TransportHelicopter, -200f, -268f, 0f);
            b.Turret(CityTurretType.AntiAir, MONKEY_X + 20f, MONKEY_Z + 8f, 90f);
            b.Turret(CityTurretType.MachineGun, MONKEY_X + 21f, MONKEY_Z - 2f, 90f);
            b.Turret(CityTurretType.AntiTank, 73f, -140f, 180f);
            b.Turret(CityTurretType.MachineGun, DURBAR_X + 26f, DURBAR_Z - 30f, 120f);
            b.Turret(CityTurretType.AntiTank, 96f, 196f, 0f);
            b.Turret(CityTurretType.MachineGun, GOLD_X - 20f, GOLD_Z + 14f, 330f);
            b.Turret(CityTurretType.AntiAir, 200f, -46f, 180f);
            b.Turret(CityTurretType.AntiTank, -102f, -226f, 0f);

            b.Avenue(kanti, CityTree.Round, 19f, 3f, 0.9f);
            b.Avenue(durbar, CityTree.Blossom, 17f, 3f, 1f);
            for (int i = 0; i < 16; i++)
            {
                float x = b.Random.Range(-150f, 120f), z = b.Random.Range(-150f, 290f);
                if (b.IsFree(x, z, 2.4f, 4f, 0f, 2) && b.IsClear(x, z, 3f, 4f, 0f))
                    Mumbai.Rickshaw(b, x, z, b.Random.Range(0f, 360f));
            }
            b.Bus(38f, 150f, 0f, 0x3F8A5A);
            b.Bus(115f, -100f, 0f, 0x3E6FC4);
            b.Life(grass, CityTree.Round, 0.26f, new[] { 0xF0EDE4, 0xC9302E, 0xB9BEC2, 0x26282B, 0x3E6FC4, 0xC9302E }, b.Planter, b.FoodCart, b.Planter);
            b.Scatter(260, MONKEY_X, MONKEY_Z, 74f, 5.5f, (x, z) => b.Tree(b.Random.Pick(CityTree.Round, CityTree.Pine, CityTree.Oak, CityTree.Bush), x, z, b.Random.Range(0.8f, 1.2f)), (x, z) => OnMonkey(x, z) && Away(x, z, MONKEY_X, MONKEY_Z) > 27f);
            b.Scatter(800, 340f, 40f, 380f, 6.5f, (x, z) => b.Tree(b.Random.Pick(CityTree.Round, CityTree.Pine, CityTree.Oak, CityTree.Eucalyptus), x, z, b.Random.Range(0.8f, 1.2f)), (x, z) => IsEast(x, z) && river.Distance(x, z) > HALF + 22f && Away(x, z, 306f, -74f) > 14f);
            b.Scatter(40, 73f, 172f, 54f, 7f, (x, z) => b.Tree(b.Random.Pick(CityTree.Round, CityTree.Pine, CityTree.Blossom), x, z, 1f), (x, z) => InPalace(x, z) && Away(x, z, 73f, 146f) > 14f);
            b.Scatter(20, 73f, -96f, 70f, 9f, (x, z) => b.Tree(CityTree.Round, x, z, 1f), (x, z) => InField(x, z) && Math.Abs(x - 73f) > 23f);

            b.Map.Radius = 326f;
            b.Map.Sky = new CitySky { Sun = 0xFFEFD2, SunPitch = 46f, SunYaw = 40f, Sky = 0x6AA0D4, Fog = 0xD3DEE6, FogDensity = 0.0008f };
            b.Map.Eye = new V3(160f, 42f, 110f);
            b.Map.Target = new V3(176f, 34f, 220f);
            return b.Finish();
        }

        // Where the river is at a place on its way south, and on its way west
        private static float River(float z)
        {
            for (int i = 2; i < 12; i += 2)
                if (z > BAGMATI[i + 1])
                    return CityMath.Lerp(BAGMATI[i], BAGMATI[i - 2], CityMath.Clamp((z - BAGMATI[i + 1]) / (BAGMATI[i - 1] - BAGMATI[i + 1]), 0f, 1f));
            return BAGMATI[10];
        }

        private static float River_(float x)
        {
            for (int i = 12; i < BAGMATI.Length; i += 2)
                if (x > BAGMATI[i])
                    return CityMath.Lerp(BAGMATI[i + 1], BAGMATI[i - 1], (x - BAGMATI[i]) / (BAGMATI[i - 2] - BAGMATI[i]));
            return -200f;
        }

        /// <summary>
        /// A temple of brick and carved wood with wide roofs above each other, on steps that can be climbed from the front
        /// </summary>
        private static void Pagoda(CityBuilder b, float x, float z, float yaw, float size, int tiers, int steps, int brick, int wood, bool isGold = false)
        {
            int tiles = isGold ? b.Paint(0xD9A62E) : b.RoofTiles(0x8A4A34), gold = b.Paint(0xE0AE2E), cloth = b.Paint(0xC9302E), stone = b.Brick(0x9C5A42, 0xB58A72), dark = b.Paint(0x2E1E16);
            const float STEP = 1.1f;
            float foot = size * 1.24f + steps * 3f;
            b.Landmark(x, z, yaw, Math.Max(foot, size * 1.9f), Math.Max(foot, size * 1.9f), () =>
            {
                for (int i = 0; i < steps; i++)
                {
                    float wide = foot - i * 3f;
                    b.Box(0f, i == 0 ? -1f : i * STEP, 0f, wide, i == 0 ? STEP + 1f : STEP, wide, stone);
                }
                float y = steps * STEP;
                if (steps > 0)
                {
                    b.Ramp(0f, -0.1f, -foot / 2f - 0.6f + steps * 0.55f, size * 0.34f, y + 0.1f, steps * 1.9f + 1.4f, stone);
                    // Guards on both sides of the way up
                    foreach (float side in new[] { -1f, 1f })
                        for (int i = 0; i < Math.Min(steps, 4); i++)
                            b.Box(side * (size * 0.17f + 0.7f), (i + 1) * STEP - 0.2f, -foot / 2f + 0.9f + i * 1.5f, 0.7f, 1.5f, 0.8f, wood, -1, 0f, false);
                }
                float w = size;
                for (int i = 0; i < tiers; i++)
                {
                    float high = (i == 0 ? 0.46f : 0.3f) * size * (float)Math.Pow(0.92, i), eave = w * (i == 0 ? 1.8f : 1.72f), next = w * 0.72f, rise = (eave - next) * 0.27f;
                    b.Box(0f, i == 0 ? y - 0.5f : y, 0f, w, high + (i == 0 ? 0.5f : 0f) + 0.3f, w, brick);
                    for (int side = 0; side < 4; side++)
                    {
                        b.At(0f, y, 0f, side * 90f, () =>
                        {
                            foreach (float edge in new[] { -0.46f, 0.46f })
                                b.Box(edge * w, 0f, -w / 2f - 0.05f, 0.34f, high, 0.34f, wood, -1, 0f, false);
                            b.Box(0f, high * 0.94f, -w / 2f - 0.1f, w + 0.4f, high * 0.1f, 0.4f, wood, -1, 0f, false);
                            if (i == 0)
                            {
                                foreach (float along in new[] { -0.27f, 0f, 0.27f })
                                {
                                    b.Slab(along * w, 0f, -w / 2f, w * 0.19f, high * 0.72f, 0.2f, along == 0f ? gold : wood);
                                    b.Slab(along * w, 0f, -w / 2f - 0.16f, w * 0.11f, high * 0.62f, 0.1f, dark);
                                }
                            }
                            else
                            {
                                foreach (float along in new[] { -0.26f, 0.26f, 0f })
                                    b.Slab(along * w, high * 0.2f, -w / 2f, w * 0.17f, high * 0.5f, 0.16f, wood);
                            }
                            // The struts that carry the roof
                            int struts = 6;
                            for (int k = 0; k < struts; k++)
                            {
                                float along = (k / (struts - 1f) - 0.5f) * w * 0.94f;
                                b.Beam(new V3(along, high * 0.45f, -w / 2f - 0.1f), new V3(along * 1.5f, high * 1.02f, -eave / 2f + 0.7f), 0.2f, 0.28f, wood, false);
                            }
                            b.Box(0f, high * 0.99f, -eave / 2f + 0.1f, eave, 0.22f, 0.16f, cloth, -1, 0f, false);
                        });
                    }
                    b.Taper(0f, y + high, 0f, eave, eave, rise, next, next, tiles);
                    y += high + rise;
                    w = next;
                }
                // The last roof ends in a golden bell.
                b.Taper(0f, y, 0f, w, w, w * 0.42f, w * 0.2f, w * 0.2f, tiles);
                float s = Math.Max(0.7f, size * 0.07f);
                b.Round(0f, y + w * 0.4f, 0f, 10, gold, false, 1.3f * s, 0f, 1.2f * s, 0.5f * s, 0.5f * s, 1.4f * s, 0.8f * s, 1.7f * s, 0.25f * s, 2.4f * s, 0.05f * s, 5f * s);
            });
        }

        /// <summary>
        /// A white dome on terraces, and above it the golden cube from which the eyes of the Buddha look in all directions
        /// </summary>
        private static void Stupa(CityBuilder b, float x, float z, float size, int terraces, int white)
        {
            int gold = b.Paint(0xE3AE2E), saffron = b.Paint(0xE9B84A), blue = b.Paint(0x2F4F8A), red = b.Paint(0xB5302A), dark = b.Paint(0x1E1E22), plaster = b.Plaster(0xF4F0E6), cloth = b.Paint(0xE8742E);
            float radius = 17f * size;
            float ground = b.Height(x, z), high = terraces * 2.2f * size;
            b.Landmark(x, z, 0f, radius * 2f * 1.72f, radius * 2f * 1.72f, () =>
            {
                for (int i = 0; i < terraces; i++)
                {
                    // Two boxes across each other make the corners step in.
                    float wide = radius * (3.3f - i * 0.36f), less = wide * 0.72f, y = i * 2.2f * size;
                    b.Box(0f, i == 0 ? -1f : y, 0f, wide, 2.2f * size + (i == 0 ? 1f : 0f), less, plaster);
                    b.Box(0f, i == 0 ? -1f : y, 0f, less, 2.2f * size + (i == 0 ? 1f : 0f), wide, plaster);
                    b.Box(0f, i == 0 ? -1f : y, 0f, wide * 0.87f, 2.19f * size + (i == 0 ? 1f : 0f), wide * 0.87f, plaster);
                }
                if (terraces > 0)
                    b.Ramp(0f, -0.1f, -radius * 1.65f + high * 0.9f - 2f, 4.4f, high + 0.1f, high * 1.9f + 4f, plaster);
                b.At(0f, high, 0f, 0f, () =>
                {
                    float r = radius;
                    b.Round(0f, 0f, 0f, 36, plaster, true, r * 1.06f, 0f, r * 1.06f, r * 0.1f, r, r * 0.1f, r, r * 0.16f, r * 0.97f, r * 0.34f, r * 0.86f, r * 0.55f, r * 0.68f, r * 0.72f, r * 0.42f, r * 0.84f, r * 0.2f, r * 0.88f);
                    // Arcs of saffron, thrown on the dome each year
                    for (int i = 0; i < 12; i++)
                        for (int k = 0; k < 6; k++)
                        {
                            float turn = i * 30f;
                            V3 On(int part)
                            {
                                float along = (part / 6f - 0.5f) * 26f, up = 0.36f - 0.16f * CityMath.Cos((part / 6f - 0.5f) * 180f) + 0.14f, away = r * (0.985f - 0.16f * (up - 0.34f) / 0.2f);
                                return new V3(CityMath.Sin(turn + along) * away, r * up, CityMath.Cos(turn + along) * away);
                            }
                            b.Beam(On(k), On(k + 1), 0.3f * size, 0.5f * size, saffron, false);
                        }
                    // Small lamps and niches around the foot
                    for (int i = 0; i < 24; i++)
                        b.At(0f, 0f, 0f, i * 15f, () => b.Box(0f, 0.2f, -r * 1.05f, 1f * size, 1.3f * size, 0.5f, i % 2 == 0 ? cloth : gold, -1, 0f, false));
                    float half = r * 0.21f, y = r * 0.84f, cube = r * 0.36f;
                    b.Box(0f, y, 0f, half * 2.3f, r * 0.05f, half * 2.3f, gold);
                    b.Box(0f, y + r * 0.05f, 0f, half * 2f, cube, half * 2f, gold);
                    for (int side = 0; side < 4; side++)
                        b.At(0f, y + r * 0.05f, 0f, side * 90f, () =>
                        {
                            float s = half / 3.6f;
                            foreach (float eye in new[] { -1f, 1f })
                            {
                                // White, lid, iris, and a brow above
                                for (int k = -2; k <= 2; k++)
                                    b.Box(eye * 1.75f * s + k * 0.52f * s, (3f - 0.42f + Math.Abs(k) * 0.14f) * s, -half - 0.06f, 0.54f * s, (0.84f - Math.Abs(k) * 0.26f) * s, 0.1f, white, -1, 0f, false);
                                b.Disc(eye * 1.75f * s, 3f * s, -half - 0.14f, 0.4f * s, blue, 12);
                                b.Disc(eye * 1.75f * s, 3f * s, -half - 0.18f, 0.18f * s, dark, 8);
                                for (int k = -2; k < 2; k++)
                                {
                                    b.Beam(new V3((eye * 1.75f + k * 0.66f) * s, (3.7f - k * k * 0.1f) * s, -half - 0.12f), new V3((eye * 1.75f + (k + 1) * 0.66f) * s, (3.7f - (k + 1) * (k + 1) * 0.1f) * s, -half - 0.12f), 0.12f, 0.2f * s, dark, false);
                                    b.Beam(new V3((eye * 1.8f + k * 0.76f) * s, (4.6f - k * k * 0.13f) * s, -half - 0.12f), new V3((eye * 1.8f + (k + 1) * 0.76f) * s, (4.6f - (k + 1) * (k + 1) * 0.13f) * s, -half - 0.12f), 0.12f, 0.3f * s, red, false);
                                }
                            }
                            // The number one in between
                            b.Arch(0f, 1.5f * s, -half - 0.1f, 0.42f * s, 0.42f * s, 0.2f * s, 0.12f, red, 0f, 8, false);
                            b.Beam(new V3(0.5f * s, 1.5f * s, -half - 0.1f), new V3(-0.3f * s, 0.7f * s, -half - 0.1f), 0.12f, 0.2f * s, red, false);
                            b.Disc(0f, 5f * s, -half - 0.12f, 0.24f * s, red, 10);
                            b.Box(0f, cube - 0.1f, -half * 1.1f, half * 2.5f, 0.3f * size, half * 0.3f, cloth, -1, 0f, false);
                        });
                    // Thirteen steps to enlightenment
                    float top = y + r * 0.05f + cube;
                    b.Box(0f, top, 0f, half * 2.5f, r * 0.04f, half * 2.5f, gold);
                    for (int i = 0; i < 13; i++)
                    {
                        float wide = half * (2f - i * 0.118f);
                        b.Box(0f, top + r * 0.04f + i * r * 0.052f, 0f, wide, r * 0.046f, wide, gold, -1, 0f, i < 2);
                    }
                    top += r * 0.73f;
                    b.Round(0f, top, 0f, 14, gold, false, half * 0.5f, 0f, half * 0.9f, r * 0.03f, half * 0.9f, r * 0.05f, half * 0.34f, r * 0.11f, half * 0.16f, r * 0.2f, 0.06f, r * 0.34f);
                    b.Box(0f, top - r * 0.02f, 0f, half * 1.7f, r * 0.05f, half * 1.7f, cloth, -1, 0f, false);
                });
            });
            float peak = ground + high + radius * 2.1f;
            for (int i = 0; i < 12; i++)
            {
                float turn = i * 30f + 15f, away = radius * (terraces > 1 ? 1.5f : 1.3f);
                Flags(b, new V3(x, peak, z), new V3(x + CityMath.Sin(turn) * away, ground + high * 0.72f + 1f, z + CityMath.Cos(turn) * away), 3f * size);
            }
        }

        /// <summary>
        /// A string of flags in blue, white, red, green and yellow
        /// </summary>
        private static void Flags(CityBuilder b, V3 from, V3 to, float hang)
        {
            int[] colors = { b.Paint(0x2F6FC4), b.Paint(0xF4F2EA), b.Paint(0xC9302E), b.Paint(0x3F9A54), b.Paint(0xF2C92E) };
            int rope = b.Paint(0x4A4440);
            float length = (to - from).Length;
            int parts = Math.Max(4, (int)(length / 6f)), flags = (int)(length / 1.05f);
            V3 On(float t) => V3.Lerp(from, to, t) + new V3(0f, -CityMath.Sin(t * 180f) * hang, 0f);
            for (int i = 0; i < parts; i++)
                b.Beam(On((float)i / parts), On((i + 1f) / parts), 0.05f, 0.05f, rope, false, true);
            float yaw = CityBuilder.Direction(from.X, from.Z, to.X, to.Z) - 90f;
            for (int i = 1; i < flags; i++)
            {
                V3 at = On((float)i / flags);
                b.At(at.X, at.Y, at.Z, yaw, () => b.Box(0f, -0.62f, 0f, 0.62f, 0.6f, 0.05f, colors[i % 5], -1, 0f, false));
            }
        }

        // The square of the kings: many temples, the white palace and the tower with nine floors
        private static void Durbar(CityBuilder b, int brick, int wood, int white)
        {
            int tiles = b.RoofTiles(0x8A4A34), wall = b.Windows(0xF0EADB, 0x4A3A30), red = b.Windows(0xA8553A, 0x3A2A20), pale = b.Plaster(0xF0EADB), gold = b.Paint(0xE0AE2E), stone = b.Stone(0xB0A594);
            Pagoda(b, DURBAR_X - 26f, DURBAR_Z + 26f, 180f, 14f, 3, 7, brick, wood);
            Pagoda(b, DURBAR_X - 32f, DURBAR_Z - 22f, 90f, 12f, 3, 4, brick, wood);
            Pagoda(b, DURBAR_X - 6f, DURBAR_Z - 32f, 0f, 8f, 2, 3, brick, wood);
            Pagoda(b, DURBAR_X + 6f, DURBAR_Z + 20f, 180f, 7f, 2, 3, brick, wood);
            Pagoda(b, DURBAR_X - 10f, DURBAR_Z + 8f, 90f, 5f, 2, 2, brick, wood);
            // The palace: white with dark windows, and the wing of carved wood
            b.Landmark(DURBAR_X + 34f, DURBAR_Z + 18f, 90f, 48f, 20f, () =>
            {
                b.Hall(0f, -1f, 2f, 46f, 15f, 15f, wall, tiles);
                for (int i = 0; i <= 10; i++)
                    b.Box(-23f + i * 4.6f, -0.5f, -5.8f, 0.8f, 14.2f, 0.7f, pale);
                b.Box(0f, 13.4f, 2f, 48f, 0.9f, 17f, pale);
                b.Box(0f, -0.5f, -7f, 11f, 7f, 2.4f, gold, -1, 0f, false);
                b.Slab(0f, 0f, -8.3f, 4.6f, 5f, 0.1f, wood);
                b.Taper(0f, 6.5f, -7f, 13f, 4f, 1.4f, 9f, 1f, tiles, -1, 0f, false);
            });
            b.Landmark(DURBAR_X + 34f, DURBAR_Z - 26f, 90f, 30f, 20f, () =>
            {
                b.Hall(0f, -1f, 2f, 28f, 11f, 15f, red, tiles);
                // The tower with four roofs
                float y = 10f, w = 12f;
                for (int i = 0; i < 4; i++)
                {
                    b.Box(-6f, y, 2f, w, 5f, w, brick);
                    for (int side = 0; side < 4; side++)
                        b.At(-6f, y, 2f, side * 90f, () =>
                        {
                            b.Box(0f, 1.6f, -w / 2f - 0.2f, w * 0.8f, 2f, 0.5f, wood, -1, 0f, false);
                            for (int k = 0; k < 5; k++)
                                b.Beam(new V3((k - 2f) * w * 0.22f, 2.4f, -w / 2f), new V3((k - 2f) * w * 0.3f, 4.9f, -w * 0.8f), 0.18f, 0.24f, wood, false);
                        });
                    b.Taper(-6f, y + 4.9f, 2f, w * 1.7f, w * 1.7f, 2.2f, w * 0.75f, w * 0.75f, tiles);
                    y += 6.8f;
                    w *= 0.8f;
                }
                b.Round(-6f, y + 0.2f, 2f, 8, gold, false, 0.9f, 0f, 0.3f, 1.4f, 0.1f, 4f);
            });
            // A king on a tall pillar
            b.OnGround(DURBAR_X + 10f, DURBAR_Z + 4f, 90f, () =>
            {
                b.Box(0f, -0.5f, 0f, 2.4f, 1.4f, 2.4f, stone);
                b.Cylinder(0f, 0.9f, 0f, 0.5f, 9f, stone, 10);
                b.Round(0f, 9.9f, 0f, 10, gold, false, 0.5f, 0f, 1.3f, 0.6f, 1.3f, 0.9f);
                b.Box(0f, 10.8f, 0f, 0.8f, 1.5f, 0.6f, gold, -1, 0f, false);
                b.Dome(0f, 12.3f, 0f, 0.3f, 0.6f, gold, 8, false);
            });
            b.Reserve(DURBAR_X + 10f, DURBAR_Z + 4f, 3f, 3f);
            Nepal(b, DURBAR_X + 20f, DURBAR_Z + 40f, 18f);
        }

        // The only flag that isn't a rectangle
        private static void Nepal(CityBuilder b, float x, float z, float height)
        {
            int red = b.Paint(0xC9203A), blue = b.Paint(0x1F3F8A), white = b.Paint(0xF6F6F2);
            b.OnGround(x, z, 180f, () =>
            {
                b.Box(0f, -0.4f, 0f, 2f, 1f, 2f, b.Concrete(0xB9B6AC));
                b.Cylinder(0f, 0f, 0f, 0.15f, height, b.Paint(0xD9DBDA), 8);
                float s = height * 0.05f;
                foreach (float part in new[] { 0f, 1f })
                    for (int i = 0; i < 9; i++)
                    {
                        // Rows that get longer and then end: two triangles below each other
                        float y = height - 0.5f - (part * 4.2f + i * 0.5f) * s, wide = (0.4f + i * 0.78f) * s;
                        b.Box(0.2f + wide / 2f + 0.2f * s, y, 0f, wide + 0.4f * s, 0.52f * s, 0.06f, blue, -1, 0f, false);
                        if (i > 0 && i < 8)
                            b.Box(0.2f + wide / 2f, y, 0f, wide - 0.3f * s, 0.5f * s, 0.12f, red, -1, 0f, false);
                    }
                foreach (float side in new[] { -0.1f, 0.1f })
                {
                    b.Disc(0.2f + 1.9f * s, height - 0.5f - 2.9f * s, side, 0.7f * s, white, 12);
                    b.Disc(0.2f + 1.9f * s, height - 0.5f - 7f * s, side, 0.8f * s, white, 12);
                }
            });
            b.Reserve(x, z, 3f, 3f);
        }

        // The temple of the monkeys on its hill
        private static void Monkeys(CityBuilder b, int white)
        {
            b.RoundPlaza(MONKEY_X, MONKEY_Z, 25f, b.Paving(0xC4B49E));
            Stupa(b, MONKEY_X, MONKEY_Z + 2f, 0.62f, 0, white);
            foreach (float side in new[] { -1f, 1f })
                Shikhara(b, MONKEY_X + side * 15f, MONKEY_Z - 11f - (side > 0f ? -24f : 0f), 4.6f, 14f, b.Plaster(0xF4F0E6));
            int gold = b.Paint(0xE0AE2E), stone = b.Stone(0xB0A594);
            // The golden thunderbolt at the top of the stairs
            b.OnGround(MONKEY_X + 17f, MONKEY_Z + 2f - 4f, 90f, () =>
            {
                b.Cylinder(0f, -0.5f, 0f, 1.9f, 1.7f, stone, 14);
                b.Beam(new V3(-1.7f, 1.8f, 0f), new V3(1.7f, 1.8f, 0f), 0.35f, 0.35f, gold, false);
                foreach (float end in new[] { -1f, 1f })
                    Ball(b, end * 1.3f, 1.2f, 0f, 0.6f, gold, 8, 0f);
            });
            b.Reserve(MONKEY_X + 17f, MONKEY_Z - 2f, 4f, 4f);
        }

        /// <summary>
        /// A temple of stone with a tower that curves in toward the top
        /// </summary>
        private static void Shikhara(CityBuilder b, float x, float z, float size, float height, int stone)
        {
            int gold = b.Paint(0xE0AE2E), dark = b.Paint(0x35302C);
            b.Landmark(x, z, 0f, size * 1.7f, size * 1.7f, () =>
            {
                b.Box(0f, -1f, 0f, size * 1.7f, 2f, size * 1.7f, stone);
                b.Box(0f, 1f, 0f, size, height * 0.3f, size, stone);
                for (int side = 0; side < 4; side++)
                    b.At(0f, 1f, 0f, side * 90f, () =>
                    {
                        b.Slab(0f, 0f, -size / 2f, size * 0.34f, height * 0.2f, 0.1f, dark);
                        foreach (float edge in new[] { -0.62f, 0.62f })
                            b.Box(edge * size, 0f, -size * 0.66f, size * 0.12f, height * 0.26f, size * 0.12f, stone);
                        b.Box(0f, height * 0.26f, -size * 0.6f, size * 1.5f, height * 0.04f, size * 0.34f, stone, -1, 0f, false);
                        b.Taper(0f, height * 0.3f, -size * 0.58f, size * 0.5f, size * 0.2f, height * 0.16f, 0.1f, 0.1f, stone, -1, 0f, false);
                    });
                float y = 1f + height * 0.3f;
                for (int i = 0; i < 6; i++)
                {
                    float from = size * (1f - i * i * 0.022f), to = size * (1f - (i + 1) * (i + 1) * 0.022f), part = height * 0.1f;
                    b.Taper(0f, y, 0f, from, from, part, to, to, stone);
                    b.Box(0f, y + part - 0.15f, 0f, to * 1.08f, 0.2f, to * 1.08f, stone, -1, 0f, false);
                    y += part;
                }
                b.Cylinder(0f, y, 0f, size * 0.24f, height * 0.05f, stone, 12);
                b.Round(0f, y + height * 0.05f, 0f, 10, gold, false, size * 0.12f, 0f, size * 0.15f, height * 0.04f, 0.05f, height * 0.16f);
            });
        }

        // The golden temple at the holy river, and the stairs where the dead are burned
        private static void Pashupati(CityBuilder b, int brick, int wood, int stone, CityRiver river)
        {
            int white = b.Windows(0xEFE8D8, 0x4A3A30), tiles = b.RoofTiles(0x8A4A34), silver = b.Paint(0xC9CED0), fire = b.Paint(0xE8742E), logs = b.Paint(0x5A4030);
            Pagoda(b, GOLD_X, GOLD_Z, 270f, 15f, 2, 2, b.Paint(0xD9D3C4), wood, true);
            b.Landmark(GOLD_X - 4f, GOLD_Z - 30f, 0f, 40f, 10f, () =>
            {
                b.Hall(0f, -1f, 0f, 38f, 8f, 8f, white, tiles);
                b.Gable(0f, 7f, 0f, 40f, 10f, 3f, tiles, white);
            });
            for (int i = 0; i < 5; i++)
            {
                float z = GOLD_Z + 34f - i * 13f, x = River(z) - HALF - 5f;
                b.OnGround(x, z, 0f, () =>
                {
                    b.Box(0f, -2f, 0f, 6f, 2.7f, 6f, stone);
                    if (i % 2 == 0)
                    {
                        for (int k = 0; k < 4; k++)
                            b.Box(0f, 0.7f + k * 0.35f, (k % 2 - 0.5f) * 0.8f, k % 2 == 0 ? 2.6f : 1.8f, 0.32f, 0.5f, logs, -1, k % 2 * 90f, false);
                        b.Round(0f, 2f, 0f, 6, fire, false, 0.7f, 0f, 0.5f, 0.6f, 0.05f, 1.6f);
                    }
                    else
                    {
                        b.Cylinder(0f, 0.7f, 0f, 1.1f, 0.5f, silver, 10);
                        b.Round(0f, 1.2f, 0f, 8, stone, true, 0.9f, 0f, 0.9f, 1.4f, 1.3f, 1.5f, 0.1f, 3.2f);
                    }
                }, 2.4f);
                b.Reserve(x, z, 6f, 6f);
            }
            // Small shrines in a row on the other side
            for (int i = 0; i < 8; i++)
            {
                float z = -74f - i * 8f, x = River(z) + HALF + 11f;
                b.OnGround(x, z, 90f, () =>
                {
                    b.Box(0f, -1.5f, 0f, 4.4f, 5f, 4.4f, stone);
                    b.Slab(0f, 0.2f, -2.2f, 1.4f, 2.2f, 0.1f, wood);
                    b.Round(0f, 3.5f, 0f, 10, stone, false, 2.3f, 0f, 2f, 1.4f, 0.9f, 2.4f, 0.1f, 3.6f);
                }, 1.6f);
                b.Reserve(x, z, 5f, 5f);
            }
        }

        // The square of Patan with its temple of stone, and the temple with five roofs
        private static void Patan(CityBuilder b, int brick, int wood)
        {
            int stone = b.Stone(0xA89A88), red = b.Windows(0xA8553A, 0x3A2A20), tiles = b.RoofTiles(0x8A4A34), gold = b.Paint(0xE0AE2E);
            Pagoda(b, PATAN_X - 24f, PATAN_Z - 16f, 90f + 180f, 13f, 5, 5, brick, wood);
            Pagoda(b, PATAN_X - 26f, PATAN_Z + 20f, 270f, 9f, 3, 3, brick, wood);
            Pagoda(b, PATAN_X + 2f, PATAN_Z - 22f, 180f, 8f, 2, 3, brick, wood);
            // The temple of Krishna: three rows of small pavilions around a tower
            b.Landmark(PATAN_X + 2f, PATAN_Z + 22f, 0f, 17f, 17f, () =>
            {
                b.Box(0f, -1f, 0f, 16f, 2.4f, 16f, stone);
                float y = 1.4f;
                for (int i = 0; i < 3; i++)
                {
                    float wide = 12f - i * 3.2f, high = 3.4f - i * 0.4f;
                    b.Box(0f, y, 0f, wide * 0.62f, high, wide * 0.62f, stone);
                    for (int side = 0; side < 4; side++)
                        b.At(0f, y, 0f, side * 90f, () =>
                        {
                            for (int k = 0; k < 4; k++)
                                b.Cylinder(-wide / 2f + 0.4f + k * (wide - 0.8f) / 3f, 0f, -wide / 2f + 0.4f, 0.26f, high, stone, 8);
                            foreach (float along in new[] { -0.4f, 0f, 0.4f })
                            {
                                b.Box(along * wide, high + 0.5f, -wide / 2f + 1f, 1.5f, 1.1f, 1.5f, stone, -1, 0f, false);
                                b.Round(along * wide, high + 1.6f, -wide / 2f + 1f, 8, stone, false, 0.95f, 0f, 0.6f, 0.9f, 0.06f, 1.8f);
                            }
                        });
                    b.Box(0f, y + high, 0f, wide + 0.6f, 0.5f, wide + 0.6f, stone);
                    y += high + 0.5f;
                }
                for (int i = 0; i < 6; i++)
                    b.Taper(0f, y + i * 1.3f, 0f, 3.6f - i * i * 0.07f, 3.6f - i * i * 0.07f, 1.3f, 3.6f - (i + 1) * (i + 1) * 0.07f, 3.6f - (i + 1) * (i + 1) * 0.07f, stone);
                b.Round(0f, y + 7.8f, 0f, 8, gold, false, 0.6f, 0f, 0.7f, 0.6f, 0.05f, 2.6f);
            });
            // The palace, now a museum
            b.Landmark(PATAN_X + 32f, PATAN_Z, 90f, 58f, 16f, () =>
            {
                b.Hall(0f, -1f, 1f, 56f, 11f, 12f, red, tiles);
                b.Gable(0f, 10f, 1f, 58f, 16f, 4.4f, tiles, brick);
                for (int i = 0; i < 9; i++)
                    if (i != 4)
                    {
                        b.Box(-24f + i * 6f, 5.6f, -5.4f, 3f, 3f, 0.9f, wood, -1, 0f, false);
                        b.Box(-24f + i * 6f, -0.4f, -6.6f, 0.5f, 5f, 0.5f, wood);
                    }
                b.Box(0f, 4.4f, -6f, 56f, 0.5f, 2f, wood, -1, 0f, false);
                b.Slab(0f, 0f, -5f, 4.4f, 5f, 0.3f, gold);
                b.Slab(0f, 0f, -5.3f, 2.8f, 3.8f, 0.1f, wood);
            });
        }

        /// <summary>
        /// The white tower in the middle of the city, built again after the earthquake
        /// </summary>
        private static void Dharahara(CityBuilder b, int white)
        {
            int plaster = b.Plaster(0xF6F3EA), dark = b.Paint(0x3A4650), bronze = b.Paint(0x8A6A3A), gold = b.Paint(0xE0AE2E);
            b.Landmark(TOWER_X, TOWER_Z, 0f, 20f, 20f, () =>
            {
                b.Cylinder(0f, -1f, 0f, 9.4f, 2f, b.Stone(0xC4B8A4), 20);
                b.Hall(0f, 1f, 0f, 11f, 5f, 11f, b.Windows(0xF6F3EA, 0x4A545C), plaster);
                for (int i = 0; i < 9; i++)
                {
                    float from = 4.3f - i * 0.22f, to = 4.3f - (i + 1) * 0.22f;
                    b.Round(0f, 6f + i * 6f, 0f, 16, plaster, true, from + 0.5f, 0f, from + 0.5f, 0.4f, from, 0.4f, to, 6f);
                    for (int k = 0; k < 4; k++)
                        b.At(0f, 6f + i * 6f, 0f, k * 90f + i * 45f, () => b.Box(0f, 2f, -from + 0.1f, 1f, 2.2f, 0.3f, dark, -1, 0f, false));
                }
                b.Cylinder(0f, 60f, 0f, 3.9f, 0.6f, plaster, 16);
                for (int i = 0; i < 12; i++)
                    b.Box(CityMath.Sin(i * 30f) * 3.7f, 60.6f, CityMath.Cos(i * 30f) * 3.7f, 0.12f, 1.2f, 0.12f, dark, -1, 0f, false);
                b.Cylinder(0f, 60.6f, 0f, 2.1f, 4f, plaster, 12);
                b.Dome(0f, 64.6f, 0f, 2.5f, 3f, bronze, 14);
                b.Round(0f, 67.4f, 0f, 8, gold, false, 0.5f, 0f, 0.3f, 1.6f, 0.06f, 7f);
            });
        }

        // The queen's pond with the white temple in the middle
        private static void Pond(CityBuilder b, int white)
        {
            int plaster = b.Plaster(0xF6F3EA), gold = b.Paint(0xE0AE2E), rail = b.Paint(0x3F5A4A), stone = b.Stone(0xC4B8A4);
            Pool(b, POND_X - 2f, POND_Z, 0f, 44f, 54f, stone);
            b.OnGround(POND_X - 2f, POND_Z, 0f, () =>
            {
                b.Box(0f, -0.4f, 0f, 13f, 1.6f, 13f, stone);
                b.Box(12f, 0.6f, 0f, 22f, 0.5f, 2.8f, white);
                foreach (float side in new[] { -1.3f, 1.3f })
                    b.Box(12f, 1.6f, side, 22f, 0.12f, 0.12f, rail, -1, 0f, false);
                b.Box(0f, 1.2f, 0f, 7f, 4.6f, 7f, plaster);
                for (int side = 0; side < 4; side++)
                    b.At(0f, 1.2f, 0f, side * 90f, () =>
                    {
                        b.Slab(0f, 0f, -3.5f, 2f, 3f, 0.1f, rail);
                        b.Dome(3.6f, 4.6f, -3.6f, 1f, 1.5f, plaster, 10, false);
                        b.Box(3.6f, 0f, -3.6f, 1.3f, 4.6f, 1.3f, plaster);
                    });
                b.Box(0f, 5.8f, 0f, 8.4f, 0.6f, 8.4f, plaster);
                b.Round(0f, 6.4f, 0f, 14, plaster, true, 2.9f, 0f, 3f, 1.6f, 2.2f, 3f, 0.8f, 3.9f);
                b.Round(0f, 10.2f, 0f, 8, gold, false, 0.6f, 0f, 0.3f, 1f, 0.06f, 3.4f);
            });
        }

        private static void Clock(CityBuilder b, int white)
        {
            int dark = b.Paint(0x35302C), plaster = b.Plaster(0xEFE9DA);
            b.Landmark(126f, 78f, 0f, 9f, 9f, () =>
            {
                b.Box(0f, -1f, 0f, 7.4f, 5f, 7.4f, plaster);
                b.Box(0f, 4f, 0f, 5f, 18f, 5f, plaster);
                for (int side = 0; side < 4; side++)
                    b.At(0f, 0f, 0f, side * 90f, () =>
                    {
                        b.Disc(0f, 18.6f, -2.6f, 1.7f, dark, 18);
                        b.Disc(0f, 18.6f, -2.66f, 1.5f, white, 18);
                        b.Box(0f, 18.5f, -2.72f, 0.16f, 1.2f, 0.06f, dark, -1, 0f, false);
                        b.Box(0.4f, 18.5f, -2.72f, 0.9f, 0.16f, 0.06f, dark, -1, 0f, false);
                        b.Slab(0f, 7f, -2.5f, 1f, 6f, 0.1f, dark);
                        b.Slab(0f, 15.6f, -2.5f, 5.4f, 0.5f, 0.3f, white, false);
                        b.Taper(2.3f, 22f, -2.3f, 0.7f, 0.7f, 2.2f, 0.1f, 0.1f, white, -1, 0f, false);
                    });
                b.Dome(0f, 22f, 0f, 2.3f, 3f, white, 12);
                b.Cylinder(0f, 24.8f, 0f, 0.08f, 2.6f, dark, 6, false);
            });
        }

        // The seat of the government: a white palace with columns behind its long pool
        private static void Singha(CityBuilder b, int white)
        {
            int wall = b.Haussmann(0xF4F0E6), trim = b.Stone(0xE9E3D4), flat = b.Concrete(0xC9C4B8);
            b.Landmark(SINGHA_X, SINGHA_Z, 0f, 52f, 26f, () =>
            {
                b.Hall(0f, -1f, 2f, 50f, 17f, 17f, wall, flat);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Hall(side * 21f, -1f, -7f, 8f, 18f, 6f, wall, flat);
                    b.Dome(side * 21f, 17f, -7f, 3f, 3.4f, trim, 12);
                }
                b.Columns(0f, 0f, -8.6f, 30f, 10, 0.7f, 14f, trim);
                b.Box(0f, 14f, -7.8f, 33f, 1.4f, 4f, trim, flat);
                b.Box(0f, 15.4f, -7.6f, 13f, 3f, 3f, trim);
                b.Gable(0f, 18.4f, -7.6f, 3.4f, 14f, 3f, trim, trim, 90f);
                b.Sign("SINGHA DURBAR", 0f, 16.2f, -9.3f, 0f, 0.9f, b.Paint(0x35302C));
            });
            Pool(b, SINGHA_X + 15f, -2f, 0f, 9f, 26f, trim);
            Nepal(b, SINGHA_X - 16f, 8f, 15f);
        }

        private static void Narayanhiti(CityBuilder b, int white)
        {
            int pink = b.Windows(0xE3B8A4, 0x4A4A50), plain = b.Plaster(0xE3B8A4), roof = b.RoofTiles(0x8A4A34), pale = b.Stone(0xEDE3D4);
            b.Landmark(73f, 186f, 0f, 52f, 26f, () =>
            {
                foreach (float side in new[] { -1f, 1f })
                    b.Hall(side * 16f, -1f, 2f, 18f, 11f, 18f, pink, pale);
                b.Hall(0f, -1f, 2f, 14f, 16f, 20f, pink, pale);
                // The tower with the roof of a temple
                b.Box(0f, 15f, 2f, 9f, 8f, 9f, plain);
                b.Taper(0f, 23f, 2f, 16f, 16f, 5f, 6f, 6f, roof);
                b.Box(0f, 28f, 2f, 5f, 3f, 5f, plain);
                b.Taper(0f, 31f, 2f, 9f, 9f, 5f, 0.4f, 0.4f, roof);
                for (int i = 0; i < 4; i++)
                    b.Box(-5f + i * 3.33f, 0f, -9.4f, 0.8f, 10f, 0.8f, pale);
                b.Box(0f, 10f, -9f, 13f, 1f, 3.4f, pale);
                for (int i = 0; i < 3; i++)
                    b.Box(0f, -0.4f, -11f - i * 0.8f, 14f, 1.2f - i * 0.4f, 0.9f, pale);
            });
        }
    }
}

using System;
using static RavenM.Cities.Layouts.Shared;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Kyiv on its hills above the Dnipro: the Maidan and Khreshchatyk, churches with golden domes, the old quarter of Podil below
    /// them, the monastery and the tall statue in the south, and the left bank with its long blocks.
    /// </summary>
    public static class Kyiv
    {
        private static readonly float[] DNIPRO = { 170f, 470f, 178f, 300f, 198f, 150f, 206f, 0f, 192f, -150f, 170f, -300f, 160f, -470f };
        private const float HALF = 34f, SOPHIA_X = -222f, SOPHIA_Z = 112f, MICHAEL_X = -72f, MICHAEL_Z = 196f, ANDREW_X = 34f, ANDREW_Z = 190f, MOTHER_X = 62f, MOTHER_Z = -236f, LAVRA_X = 64f, LAVRA_Z = -150f, GATE_X = -226f, GATE_Z = 18f, MAIDAN_X = -24f, MAIDAN_Z = 52f, STADIUM_X = -254f, STADIUM_Z = -266f;

        public static CityMap Build()
        {
            var b = new CityBuilder("kyiv", "Kyiv", 482);
            b.Grows(CityTree.Round, CityTree.Poplar, CityTree.Round, CityTree.Birch);
            b.Grows(CityTree.Pine, CityTree.Fir, CityTree.Poplar);
            b.Meadow = new CityMeadow { Height = 0.35f, Flowers = new[] { 0xF2D24B, 0x5F8AD0, 0xF2EFE2 }, Blooming = 0.1f };
            int stone = b.Stone(0xB9B2A4), paving = b.Paving(0xBBB5A8), asphalt = b.Asphalt, cobbles = b.Cobbles(0x8A857C), grass = b.Grass(0x6F9C48, 0x5A853C), sand = b.Sand(0xE3D4A4, 0xD3C290), bed = b.Dirt(0x6C6853, 0x59563F), granite = b.Paving(0xC9BCB0), white = b.Paint(0xF4F2EA), gold = b.Paint(0xE9B62E), deck = b.Concrete(0xB9B6AC), steel = b.Paint(0xB9C0C4);
            var river = new CityRiver(DNIPRO, 3);
            b.Landscape((x, z) =>
            {
                float edge = 84f + 10f * CityMath.Sin(z * 1.6f);
                float land = 5f + CityMath.Fractal(x / 90f, z / 90f, 5, 2) * 0.7f + 14f * CityMath.Smooth(edge + 46f, edge - 50f, x) * CityMath.Smooth(246f, 176f, z);
                land += Hill(x, z, ANDREW_X, ANDREW_Z, 15f, 44f, 6f) + Hill(x, z, MOTHER_X, MOTHER_Z, 24f, 50f, 6f);
                if (x > 200f)
                    land = 4.2f + CityMath.Fractal(x / 90f, z / 90f, 5, 2) * 0.5f;
                return CityMath.Lerp(-6f, land, x > 200f ? CityMath.Smooth(HALF - 9f, HALF + 10f, river.Distance(x, z)) : CityBuilder.Bank(river, x, z, HALF));
            }, paving);
            // The green slopes above the river
            bool InHills(float x, float z) => x > 42f + 8f * CityMath.Sin(z * 2f) && x < 200f && z < 166f && river.Distance(x, z) > HALF + 21f || In(x, z, 4f, -52f, 30f, 42f) || Away(x, z, MOTHER_X, MOTHER_Z) < 46f || Away(x, z, ANDREW_X, ANDREW_Z) < 32f;
            bool InBeach(float x, float z) => x > 200f && river.Distance(x, z) < HALF + 26f && z > 30f;
            b.Cover(grass, (x, z, h) => InHills(x, z) || x > 200f && river.Distance(x, z) < HALF + 36f || In(x, z, SOPHIA_X, SOPHIA_Z, 40f, 36f) || In(x, z, GATE_X, GATE_Z, 24f, 24f) || In(x, z, -300f, -62f, 26f, 24f));
            b.Cover(sand, (x, z, h) => InBeach(x, z) || x > 200f && river.Distance(x, z) < HALF + 9f);
            b.Cover(granite, (x, z, h) => In(x, z, MAIDAN_X, MAIDAN_Z, 32f, 24f) || Away(x, z, MOTHER_X, MOTHER_Z) < 22f);
            b.Cover(bed, (x, z, h) => h < 0.6f);
            b.NoHouses = (x, z) => river.Distance(x, z) < HALF + 11f || InHills(x, z) || x > 200f && river.Distance(x, z) < HALF + 38f || In(x, z, SOPHIA_X, SOPHIA_Z, 43f, 40f) || In(x, z, MICHAEL_X, MICHAEL_Z, 36f, 27f) || In(x, z, GATE_X, GATE_Z, 27f, 26f) || In(x, z, MAIDAN_X, MAIDAN_Z, 36f, 28f) || In(x, z, 22f, 60f, 22f, 26f) || In(x, z, -226f, -62f, 32f, 24f) || In(x, z, -214f, -158f, 28f, 32f) || In(x, z, STADIUM_X, STADIUM_Z, 54f, 44f) || In(x, z, -130f, -126f, 20f, 22f);

            string[] signs = { "BORSCH", "KAVA", "VARENYKY", "TEATR", "KNYHY", "HOTEL", "MUZEI", "CHICKEN", "TORT", "MODA", "APTEKA", "JAZZ" };
            int[] shops = { b.Shops(0x3A4450, 0x3E7FC4), b.Shops(0x5A4438, 0xF2C93A), b.Shops(0x2F4A42, 0xF0EBDF), b.Shops(0x4A4040, 0xC9483E) };
            var old = new CityStyle
            {
                Walls = new[] { b.Plaster(0xE9D08A), b.Plaster(0xB9CFC4), b.Plaster(0xE3B8A0), b.Plaster(0xA9C0D8), b.Plaster(0xEDE0C4), b.Brick(0xB0694E, 0xCDB49A), b.Plaster(0xC9D0A0) }, Shops = shops, Signs = signs, Roof = CityRoof.Hip, Roofs = new[] { b.Corrugated(0x5F8A74), b.Corrugated(0x8A4A3E), b.Corrugated(0x6A7074) }, Trim = white, Accents = new[] { b.Paint(0x4A3E38), white }, Inside = b.Plaster(0xEFE8D6),
                Window = CityWindow.Sills, MinFloors = 2, MaxFloors = 4, MinWidth = 11f, MaxWidth = 17f, Sidewalk = 3.5f, Behind = 0.7f, Alleys = 0.2f, Tables = 0.4f,
            };
            var grand = new CityStyle
            {
                Walls = new[] { b.Haussmann(0xE6D8BC), b.Haussmann(0xDCC8A4), b.Plaster(0xD9C4A0), b.Brick(0xC9A074, 0xE3D0B0), b.Haussmann(0xE9DFCA) }, Shops = shops, Signs = signs, Roofs = new[] { b.Concrete(0xB0A894), b.Corrugated(0x6A7A74) }, Trim = b.Paint(0xF0E8D4), Accents = new[] { b.Paint(0x4A4640) }, Inside = b.Plaster(0xEFE8D8),
                Window = CityWindow.French, MinFloors = 4, MaxFloors = 8, MinWidth = 16f, MaxWidth = 23f, Sidewalk = 6f, Behind = 0.6f, Alleys = 0.14f, Banners = 0.3f, Tables = 0.3f, Others = new[] { old }, Mix = 0.25f,
            };
            var block = new CityStyle
            {
                Walls = new[] { b.Windows(0xD9D4C6), b.Windows(0xC9CFCF), b.Windows(0xE3DCC8), b.Concrete(0xC4C0B4), b.Windows(0xD9C4A8) }, Shops = shops, Signs = signs, Roofs = new[] { b.Concrete(0x9C9A92) }, Trim = b.Paint(0xC9C6BC), Accents = new[] { b.Paint(0x5A7A94), b.Paint(0xC9A25A) }, Inside = b.Plaster(0xE6E3D8),
                Window = CityWindow.Balconies, MinFloors = 7, MaxFloors = 14, MinWidth = 18f, MaxWidth = 23f, Sidewalk = 8f, Behind = 0.6f, Alleys = 0.5f,
            };
            b.Horizon(b.Grass(0x6F9450, 0x5C8040), block, 0.02f);

            CityRoad Way(float width, CityStyle style, params float[] spots) => b.Road(width, style, asphalt, paving, spots);
            CityRoad Lane(float width, CityStyle style, params float[] spots) => b.Road(width, style, cobbles, paving, spots);
            var main = Way(24f, grand, -24f, 126f, -58f, 62f, -70f, 10f, -86f, -70f, -100f, -160f, -110f, -340f);
            var high = Way(15f, grand, -120f, 156f, -168f, 156f, -172f, 62f, -168f, -20f, -174f, -100f, -180f, -212f, -182f, -340f);
            Way(14f, grand, -24f, 126f, -70f, 148f, -120f, 156f);
            Way(13f, old, -120f, 156f, -122f, 236f);
            Way(13f, old, -168f, 156f, -260f, 160f, -340f, 156f);
            Way(14f, grand, -340f, 58f, -172f, 62f, -58f, 62f);
            Way(14f, grand, -340f, -24f, -262f, -22f, -168f, -20f, -74f, -12f);
            Way(13f, grand, -116f, 62f, -118f, -16f);
            Way(13f, grand, -116f, 62f, -120f, 156f);
            Way(13f, grand, -340f, -100f, -174f, -100f, -92f, -106f);
            Way(13f, old, -262f, 160f, -264f, 58f, -262f, -22f, -262f, -212f);
            Way(13f, grand, -340f, -212f, -180f, -212f, -104f, -212f, 20f, -212f);
            Way(13f, grand, -182f, -300f, -108f, -298f, 20f, -296f);
            Way(13f, old, -314f, 156f, -314f, -212f);
            Way(12f, old, -262f, 160f, -262f, 340f);
            Way(12f, old, -340f, 236f, -122f, 236f);
            // The upper street along the parks
            var upper = Way(14f, grand, -70f, 10f, -18f, 8f, 22f, 14f, 44f, -8f, 38f, -90f, 22f, -110f, 20f, -212f, 20f, -340f);
            Way(13f, grand, -92f, -106f, -36f, -106f, 22f, -110f);
            Way(12f, grand, -36f, -106f, -42f, -212f, -44f, -340f);
            Way(12f, grand, -70f, 10f, -38f, -12f, -36f, -106f);
            // Down to the river and to Podil
            var shore = Way(15f, null, 124f, 340f, 129f, 300f, 149f, 150f, 157f, 0f, 143f, -150f, 121f, -300f, 117f, -340f);
            Way(13f, null, -24f, 126f, 24f, 130f, 84f, 140f, 149f, 150f);
            Way(13f, null, 38f, -90f, 92f, -84f, 149f, -84f);
            Way(13f, null, 20f, -296f, 70f, -300f, 121f, -300f);
            Lane(11f, old, -24f, 126f, -16f, 172f, 2f, 214f, 8f, 246f);
            Way(13f, old, -122f, 236f, -60f, 246f, 8f, 246f, 74f, 244f, 136f, 240f);
            Way(12f, old, -122f, 236f, -124f, 340f);
            foreach (float x in new[] { -60f, 8f, 74f })
                Way(12f, old, x, 246f, x - 2f, 340f);
            Way(12f, old, -262f, 296f, -124f, 296f, 129f, 296f);
            // The left bank
            Way(15f, block, 292f, -340f, 292f, 340f);
            Way(13f, block, 348f, -384f, 348f, 384f);
            foreach (float z in new[] { -176f, -100f, 74f, 236f })
                Way(13f, block, 292f, z, 384f, z);

            b.Quay(stone, 5f, river.Beside(0.02f, 0.98f, 80, t => (river.Beside(t, 1f).X < river.Beside(t, -1f).X ? 1f : -1f) * (HALF - 0.8f)));
            b.BridgeOver(river, 206f, -20f, HALF, 18f, 3f, deck, steel);
            b.BridgeOver(river, 180f, -248f, HALF, 16f, 3f, deck, b.Paint(0x6A8A74), CityBridge.Arches);
            b.BridgeOver(river, 198f, 152f, HALF, 11f, 4f, deck, white, CityBridge.Hanging);
            Way(16f, null, 252f, -19f, 292f, -20f);
            Way(16f, block, 292f, -20f, 384f, -20f);
            Way(15f, null, 222f, -254f, 292f, -254f);
            Way(15f, block, 292f, -254f, 384f, -254f);
            Way(13f, null, 241f, 158f, 292f, 158f);
            Way(13f, block, 292f, 158f, 384f, 158f);
            b.BoatRamp(river, 190f, 112f, HALF, 1f, stone);
            b.BoatRamp(river, 202f, 72f, HALF, 1f, stone, CityVehicleType.AttackBoat);
            b.CoastRamp(246f, 96f, 232f, 96f, b.Planks(0x9A7A58));
            b.CoastRamp(250f, 8f, 236f, 8f, b.Planks(0x9A7A58), CityVehicleType.AttackBoat);

            int university = b.Point("University", -178f, -128f, 0, 12f, 18f, 90f);
            int stadium = b.Point("Olympic Stadium", STADIUM_X, STADIUM_Z, -1, 9f);
            int gate = b.Point("Golden Gate", GATE_X + 20f, GATE_Z - 16f, -1, 9f);
            int sophia = b.Point("Saint Sophia", SOPHIA_X + 22f, SOPHIA_Z - 24f, -1, 9f);
            int market = b.Point("Bessarabka", -100f, -156f, -1, 9f);
            int maidan = b.Point("Maidan", MAIDAN_X - 16f, MAIDAN_Z - 12f, -1, 10f);
            int michael = b.Point("Saint Michael", MICHAEL_X, MICHAEL_Z - 26f, -1, 8f);
            int podil = b.Point("Podil", 8f, 272f, -1, 9f);
            int arch = b.Point("River Arch", 84f, 92f, -1, 9f);
            int park = b.Point("Mariinsky Park", 8f, -74f, -1, 9f);
            int lavra = b.Point("Monastery", LAVRA_X - 30f, LAVRA_Z + 18f, -1, 9f);
            int mother = b.Point("Motherland", MOTHER_X - 26f, MOTHER_Z - 20f, -1, 9f);
            int beach = b.Point("Hydropark", 254f, 118f, -1, 9f);
            int left = b.Point("Left Bank", 306f, -20f, 1, 12f, 18f, 90f);
            b.Link(university, stadium, university, gate, university, market, gate, sophia, sophia, michael, gate, maidan, michael, podil, michael, maidan, maidan, arch, podil, arch, maidan, park, market, park, market, stadium, park, lavra, lavra, mother, stadium, mother, arch, left, arch, beach, beach, left, mother, left, lavra, left);

            Maidan(b, white, gold, granite);
            Sophia(b, white, gold);
            Dome(b, MICHAEL_X, MICHAEL_Z + 6f, 180f, 34f, 26f, 14f, b.Windows(0x8FB4DC, 0x4A5A6A), white, gold, gold, true);
            Bells(b, MICHAEL_X + 24f, MICHAEL_Z - 14f, 30f, 0x8FB4DC, white, gold);
            Andrew(b, white, gold);
            Gate(b, gold);
            Arch(b, steel);
            b.DomeHall(-226f, -62f, 270f, 40f, 36f, 15f, 12f, b.Haussmann(0xE3CDA0), b.Stone(0xD9C9A4), b.Corrugated(0x6A8A7A));
            University(b);
            Palace(b, white);
            Lavra(b, white, gold);
            Mother(b, stone);
            Bowl(b, STADIUM_X, STADIUM_Z, 0f, 92f, 70f, 16f, b.Paint(0xF2C93A), b.Paint(0x3E7FC4), b.Glass(0x9CC4CC), white, b.Grass(0x5FA048, 0x4F8C3C), 15f);
            Goals(b, STADIUM_X, STADIUM_Z, 0f, 46f);
            b.Market(-128f, -128f, 0f, 2, 4, 0xF2C93A, 0x3E7FC4, 0xC9483E, 0xF0EBDF);
            b.Market(34f, 276f, 0f, 1, 3, 0xF2C93A, 0x3E7FC4, 0xC9483E, 0xF0EBDF);
            b.FerrisWheel(40f, 270f, 90f, 12f, white, b.Paint(0x3E7FC4));
            b.Ship(176f, 208f, 172f, 34f, 0xF0EDE4, false);
            foreach (var spot in new[] { new V3(206f, 60f, 20f), new V3(192f, -120f, 200f), new V3(178f, -200f, 10f) })
                b.SailBoat(spot.X, spot.Y, spot.Z, b.Random.Pick(0xF1ECE0, 0xF2C93A, 0x3E7FC4));

            Army(b, university, left, new[] { stadium, podil }, new[] { maidan, lavra, sophia }, new[] { arch, mother }, new[] { gate, michael, park, beach, market });
            b.VehicleAt(CityVehicleType.TransportHelicopter, -222f, -198f, 0f);
            b.VehicleAt(CityVehicleType.TransportHelicopter, 266f, -46f, 270f);
            b.Turret(CityTurretType.AntiAir, 92f, 72f, 90f);
            b.Turret(CityTurretType.AntiAir, MOTHER_X - 14f, MOTHER_Z + 22f, 0f);
            b.Turret(CityTurretType.AntiTank, 268f, -8f, 270f);
            b.Turret(CityTurretType.AntiTank, -46f, 40f, 200f);
            b.Turret(CityTurretType.MachineGun, -10f, 66f, 120f);
            b.Turret(CityTurretType.MachineGun, -188f, 84f, 130f);
            b.Turret(CityTurretType.AntiTank, -88f, -146f, 30f);
            b.Turret(CityTurretType.MachineGun, 24f, 258f, 180f);
            b.Metro(-50f, 86f, 30f, "METRO");
            b.Metro(308f, 6f, 0f, "METRO");

            b.Avenue(main, CityTree.Round, 15f, 3f, 1f);
            b.Avenue(high, CityTree.Round, 18f, 3f, 0.9f);
            b.Avenue(upper, CityTree.Round, 18f, 3f, 1f);
            b.Avenue(shore, CityTree.Poplar, 20f, 3f, 0.9f);
            b.Bus(-176f, 20f, 0f, 0xE9C23A);
            b.Bus(294f, 110f, 0f, 0x3E7FC4);
            b.Life(grass, CityTree.Round, 0.26f, new[] { 0xF0EDE4, 0xB9BEC2, 0x26282B, 0xC9302E, 0x3E6FC4, 0xE9C23A }, b.Planter, b.Kiosk, b.Planter, b.FoodCart);
            b.Scatter(420, 90f, -60f, 230f, 6f, (x, z) => b.Tree(b.Random.Pick(CityTree.Round, CityTree.Oak, CityTree.Birch, CityTree.Poplar), x, z, 1f), (x, z) => InHills(x, z) && Away(x, z, MOTHER_X, MOTHER_Z) > 30f && Away(x, z, 90f, 82f) > 32f);
            b.Scatter(60, 260f, 80f, 250f, 8f, (x, z) => b.Tree(b.Random.Pick(CityTree.Willow, CityTree.Birch, CityTree.Pine), x, z, 1f), (x, z) => x > 200f && river.Distance(x, z) > HALF + 24f && river.Distance(x, z) < HALF + 37f);
            b.Scatter(20, 250f, 110f, 60f, 6f, (x, z) => b.OnGround(x, z, b.Random.Range(0f, 360f), () =>
            {
                b.Cylinder(0f, -0.2f, 0f, 0.07f, 2.7f, white, 6, false);
                b.Round(0f, 2.3f, 0f, 8, b.Paint(b.Random.Pick(0xF2C93A, 0x3E7FC4, 0xE0484A)), false, 1.7f, 0f, 0f, 0.7f);
                b.Box(1.6f, 0.1f, 0f, 0.7f, 0.25f, 1.9f, white, -1, 0f, false);
            }), (x, z) => InBeach(x, z) && river.Distance(x, z) > HALF + 9f);

            b.Map.Radius = 326f;
            b.Map.Sky = new CitySky { Sun = 0xFFECCC, SunPitch = 38f, SunYaw = 220f, Sky = 0x74ACE0, Fog = 0xD3DEE6, FogDensity = 0.001f };
            b.Map.Eye = new V3(150f, 62f, -330f);
            b.Map.Target = new V3(44f, 32f, -170f);
            return b.Finish();
        }

        /// <summary>
        /// A dome as wide as a pear, with a lantern and a cross
        /// </summary>
        private static void Pear(CityBuilder b, float x, float y, float z, float radius, float drum, int wall, int dome, int gold)
        {
            int pane = b.Paint(0x4A5A6A);
            b.Round(x, y, z, 12, wall, true, radius * 0.86f, 0f, radius * 0.86f, drum, radius * 0.96f, drum, radius * 0.96f, drum + radius * 0.12f);
            for (int i = 0; i < 8; i++)
                b.Box(x + CityMath.Sin(i * 45f) * radius * 0.84f, y + drum * 0.24f, z + CityMath.Cos(i * 45f) * radius * 0.84f, radius * 0.22f, drum * 0.56f, radius * 0.12f, pane, -1, i * 45f, false);
            b.Round(x, y + drum + radius * 0.1f, z, 16, dome, false, radius * 0.94f, 0f, radius * 1.1f, radius * 0.3f, radius * 1.08f, radius * 0.62f, radius * 0.86f, radius * 0.98f, radius * 0.5f, radius * 1.28f, radius * 0.3f, radius * 1.5f);
            b.Cylinder(x, y + drum + radius * 1.55f, z, radius * 0.24f, radius * 0.4f, wall, 8, false);
            b.Round(x, y + drum + radius * 1.95f, z, 10, dome, false, radius * 0.3f, 0f, radius * 0.38f, radius * 0.16f, radius * 0.24f, radius * 0.44f, 0f, radius * 0.76f);
            b.Cross(x, y + drum + radius * 2.66f, z, radius * 0.8f, gold);
        }

        /// <summary>
        /// A church with seven domes, round walls in the back and a curved gable in front
        /// </summary>
        private static void Dome(CityBuilder b, float x, float z, float yaw, float width, float depth, float height, int wall, int white, int dome, int gold, bool hasGables)
        {
            b.Landmark(x, z, yaw, width + 4f, depth + 8f, () =>
            {
                b.Hall(0f, -1f, 0f, width, height + 1f, depth, wall, b.Corrugated(0x5F8A74));
                b.Slab(0f, height - 0.8f, -depth / 2f, width + 0.8f, 0.9f, 0.7f, white, false);
                for (int side = 0; side < 4; side++)
                    b.At(0f, 0f, 0f, side * 90f, () =>
                    {
                        float half = side % 2 == 0 ? width / 2f : depth / 2f, away = side % 2 == 0 ? depth / 2f : width / 2f;
                        b.Slab(0f, height - 0.8f, -away, half * 2f + 0.9f, 0.9f, 0.6f, white, false);
                        for (int i = 0; i <= 4; i++)
                            b.Slab(-half + 0.5f + i * (half - 0.5f) / 2f, 0f, -away, 0.8f, height - 0.8f, 0.3f, white);
                        if (hasGables)
                        {
                            b.Round(0f, height, -away + 0.6f, 4, wall, false, half * 0.34f, 0f, half * 0.3f, 1.6f, half * 0.14f, 3.4f, 0f, 4.4f);
                            b.Disc(0f, height + 1f, -away - half * 0.25f, 0.9f, gold, 12);
                        }
                    });
                foreach (float side in new[] { -0.3f, 0f, 0.3f })
                    b.Cylinder(side * width, -1f, depth / 2f, width * 0.11f, height * 0.9f + 1f, white, 12);
                Pear(b, 0f, height, 0f, width * 0.17f, width * 0.24f, white, dome, gold);
                foreach (float sx in new[] { -1f, 1f })
                {
                    foreach (float sz in new[] { -1f, 1f })
                        Pear(b, sx * width * 0.26f, height, sz * depth * 0.28f, width * 0.09f, width * 0.17f, white, dome, gold);
                    Pear(b, sx * width * 0.42f, height, 0f, width * 0.07f, width * 0.1f, white, dome, gold);
                }
            });
        }

        /// <summary>
        /// A bell tower of four floors that get smaller
        /// </summary>
        private static void Bells(CityBuilder b, float x, float z, float height, int color, int white, int gold)
        {
            int wall = b.Plaster(color), pane = b.Paint(0x3A4650);
            b.Landmark(x, z, 0f, height * 0.4f, height * 0.4f, () =>
            {
                for (int i = 0; i < 4; i++)
                {
                    float size = height * (0.32f - i * 0.05f), y = i * height * 0.22f, tall = height * 0.22f;
                    b.Box(0f, y - (i == 0 ? 1f : 0f), 0f, size, tall + (i == 0 ? 1f : 0f), size, wall);
                    b.Box(0f, y + tall - 0.4f, 0f, size + 0.9f, 0.6f, size + 0.9f, white);
                    for (int side = 0; side < 4; side++)
                        b.At(0f, y, 0f, side * 90f, () =>
                        {
                            b.Slab(0f, tall * 0.12f, -size / 2f, size * 0.32f, tall * 0.5f, 0.1f, pane);
                            b.Disc(0f, tall * 0.62f, -size / 2f - 0.1f, size * 0.16f, pane, 12);
                            b.Arch(0f, tall * 0.62f, -size / 2f - 0.15f, size * 0.18f, size * 0.18f, 0.3f, 0.3f, white, 0f, 8, false);
                            foreach (float along in new[] { -0.44f, -0.28f, 0.28f, 0.44f })
                                b.Slab(along * size, 0f, -size / 2f, size * 0.07f, tall, 0.25f, white);
                        });
                }
                Pear(b, 0f, height * 0.88f, 0f, height * 0.1f, height * 0.05f, white, gold, gold);
            });
        }

        private static void Maidan(CityBuilder b, int white, int gold, int granite)
        {
            int marble = b.Stone(0xEDE8DC), glass = b.Glass(0x8FC4D0, 0xE6EBE8), frame = b.Paint(0xE6EBE8), wall = b.Windows(0xE3D5B4, 0x55606A), bronze = b.Paint(0xC99A3A);
            // The column with a woman who holds a branch above her head
            b.OnGround(MAIDAN_X + 14f, MAIDAN_Z, 270f, () =>
            {
                b.Cylinder(0f, -1f, 0f, 9f, 1.8f, marble, 24);
                for (int side = 0; side < 4; side++)
                    b.At(0f, 0f, 0f, side * 90f, () =>
                    {
                        b.Box(-3.4f, 0.8f, -3.4f, 2.4f, 7f, 2.4f, marble);
                        b.Arch(0f, 5f, -3.6f, 2.2f, 2.4f, 0.6f, 1.8f, marble, 0f, 10, false);
                        b.Gable(0f, 9.4f, -3.4f, 9.4f, 2.6f, 2f, marble, marble);
                    });
                b.Box(0f, 7.6f, 0f, 9.4f, 1.9f, 9.4f, marble);
                b.Box(0f, 9.5f, 0f, 5f, 2.6f, 5f, marble);
                b.Round(0f, 12.1f, 0f, 14, marble, true, 1.5f, 0f, 1.25f, 1f, 1.15f, 27f, 1.9f, 28.4f, 2.2f, 29f);
                for (int i = 0; i < 4; i++)
                    b.Cylinder(0f, 15f + i * 6.4f, 0f, 1.42f, 0.5f, gold, 14, false);
                b.Round(0f, 41.1f, 0f, 12, gold, false, 1.3f, 0f, 1.5f, 0.8f, 0f, 2f);
                b.Round(0f, 42.2f, 0f, 10, bronze, false, 1.4f, 0f, 1f, 1.6f, 0.6f, 3.2f, 0.75f, 4.4f, 0.24f, 5f, 0.42f, 5.5f, 0.38f, 6.1f, 0f, 6.5f);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Beam(new V3(side * 0.6f, 46.4f, 0f), new V3(side * 1.6f, 49.4f, -0.3f), 0.3f, 0.3f, gold, false);
                    b.Beam(new V3(side * 1.6f, 49.4f, -0.3f), new V3(0f, 50.6f, -0.3f), 0.26f, 0.26f, gold, false);
                    b.Beam(new V3(side * 0.6f, 46f, 0.3f), new V3(side * 2.2f, 43.4f, 0.9f), 0.9f, 0.2f, gold, false);
                }
            });
            b.ReserveCircle(MAIDAN_X + 14f, MAIDAN_Z, 9.5f);
            // Round roofs of glass above the shops below the square
            foreach (var spot in new[] { new V3(-14f, 30f, 4.6f), new V3(-26f, 68f, 3.6f), new V3(4f, 72f, 4f) })
            {
                b.OnGround(spot.X, spot.Y, 0f, () =>
                {
                    b.Cylinder(0f, -0.5f, 0f, spot.Z + 0.5f, 1.4f, marble, 20);
                    b.Dome(0f, 0.9f, 0f, spot.Z, spot.Z * 0.8f, glass, 16);
                });
                b.ReserveCircle(spot.X, spot.Y, spot.Z + 1f);
            }
            b.Fountain(-34f, 52f, 3.4f, marble);
            // The hotel above the square
            b.Landmark(24f, 60f, 90f, 46f, 36f, () =>
            {
                b.Hall(0f, -1f, 4f, 44f, 15f, 16f, wall, white);
                b.Hall(0f, 14f, 4f, 26f, 26f, 15f, wall, white);
                b.Box(0f, 40f, 4f, 16f, 4f, 12f, wall, white);
                b.Slab(0f, 13f, -4f, 44.4f, 1f, 0.8f, white, false);
                b.Slab(0f, 39f, -3.5f, 26.4f, 1f, 0.8f, white, false);
                for (int i = -3; i <= 3; i++)
                    b.Slab(i * 4.1f, 15f, -3.5f, 0.7f, 24f, 0.4f, white, true, false);
                b.Sign("UKRAINA", 0f, 44.4f, -1.6f, 0f, 3f, gold);
            });
        }

        private static void Sophia(CityBuilder b, int white, int gold)
        {
            int green = b.Corrugated(0x4F8F6A);
            Dome(b, SOPHIA_X - 6f, SOPHIA_Z + 4f, 90f, 36f, 32f, 15f, b.Windows(0xF0EEE4, 0x4A5A5A), white, gold, gold, true);
            b.OnGround(SOPHIA_X - 6f, SOPHIA_Z + 4f, 90f, () =>
            {
                foreach (float sx in new[] { -15f, 15f })
                    foreach (float sz in new[] { -13f, 13f })
                        Pear(b, sx, 14.8f, sz, 2f, 2.2f, white, green, gold);
            });
            Bells(b, SOPHIA_X + 34f, SOPHIA_Z + 4f, 46f, 0x7FA9D0, white, gold);
            int wall = b.Plaster(0xF0EEE4);
            b.LongWall(SOPHIA_X + 34f, SOPHIA_Z + 13f, SOPHIA_X + 34f, SOPHIA_Z + 34f, 3.4f, 1f, wall, false);
            b.LongWall(SOPHIA_X + 34f, SOPHIA_Z - 5f, SOPHIA_X + 34f, SOPHIA_Z - 12f, 3.4f, 1f, wall, false);
            Rider(b, SOPHIA_X + 66f, SOPHIA_Z + 6f, 60f, b.Stone(0xA9A294), b.Paint(0x4F6A5A), 3.4f);
        }

        private static void Andrew(CityBuilder b, int white, int gold)
        {
            int wall = b.Windows(0x6FB8BE, 0x3F4A54), green = b.Paint(0x3F7F66);
            b.Landmark(ANDREW_X, ANDREW_Z, 180f, 28f, 30f, () =>
            {
                b.Box(0f, -3f, 0f, 27f, 4f, 27f, b.Stone(0xC9C0AC));
                b.Ramp(0f, -0.2f, -15f, 7f, 1.2f, 3.4f, white);
                b.Hall(0f, 1f, 0f, 13f, 13f, 22f, wall, white);
                b.Hall(0f, 1f, 0f, 21f, 13f, 10f, wall, white);
                for (int side = 0; side < 4; side++)
                    b.At(0f, 1f, 0f, side * 90f, () =>
                    {
                        float away = side % 2 == 0 ? 11f : 10.5f, half = side % 2 == 0 ? 6.5f : 5f;
                        foreach (float along in new[] { -1f, -0.72f, 0.72f, 1f })
                            b.Cylinder(along * (half - 0.4f), 0f, -away - 0.5f, 0.42f, 11.6f, white, 8, false);
                        b.Box(0f, 11.6f, -away - 0.3f, half * 2f + 1f, 1.2f, 1.4f, white, -1, 0f, false);
                        b.Gable(0f, 12.8f, -away - 0.2f, half * 2f + 0.8f, 1.6f, 2.4f, white, white);
                        b.Disc(0f, 13.6f, -away - 1.1f, 0.8f, gold, 12);
                    });
                Pear(b, 0f, 14f, 0f, 5f, 5.5f, wall, green, gold);
                foreach (float sx in new[] { -1f, 1f })
                    foreach (float sz in new[] { -1f, 1f })
                    {
                        b.Cylinder(sx * 8f, 1f, sz * 8f, 2f, 15f, wall, 10);
                        Pear(b, sx * 8f, 16f, sz * 8f, 2f, 2.6f, white, green, gold);
                    }
            });
        }

        private static void Gate(CityBuilder b, int gold)
        {
            int brick = b.Brick(0xB5806A, 0xD9C4B0), wood = b.Planks(0x8A6A48), roof = b.RoofTiles(0x5A4A3A), white = b.Paint(0xF0EEE4);
            b.Landmark(GATE_X, GATE_Z, 0f, 34f, 22f, () =>
            {
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Box(side * 8f, -1f, 0f, 8f, 13f, 18f, brick);
                    b.Box(side * 14.4f, -1f, 2f, 5f, 8f, 12f, brick);
                    b.Box(side * 14.4f, 7f, 2f, 5.6f, 3f, 12.6f, wood);
                    b.Gable(side * 14.4f, 10f, 2f, 13f, 6.4f, 2.4f, roof, wood, 90f);
                }
                foreach (float end in new[] { -8.6f, 8.6f })
                    b.Arch(0f, 5f, end, 4f, 4f, 1f, 1f, brick, 0f, 12, false);
                b.Box(0f, 9.4f, 0f, 8.4f, 2.6f, 18f, brick);
                b.Box(0f, 12f, 0f, 25f, 1f, 19.4f, wood);
                for (int i = 0; i < 9; i++)
                    foreach (float end in new[] { -9f, 9f })
                        b.Box(-11.2f + i * 2.8f, 13f, end, 1.9f, 1.3f, 0.6f, wood);
                b.Box(0f, 13f, 1f, 10f, 7f, 9f, white, roof);
                b.Gable(0f, 20f, 1f, 10.6f, 9.6f, 2f, roof, white);
                b.Cylinder(0f, 20f, 1f, 1.9f, 4.4f, white, 10);
                b.Onion(0f, 24.4f, 1f, 2.3f, gold, gold);
                for (int i = 0; i < 6; i++)
                    b.Box(-2.8f + i * 1.1f, 4.6f, -8f, 0.24f, 4.6f, 0.24f, b.Paint(0x3A3632), -1, 0f, false);
            });
        }

        /// <summary>
        /// A wide bow of steel like a rainbow, high above the river
        /// </summary>
        private static void Arch(CityBuilder b, int steel)
        {
            const int PARTS = 30;
            const float X = 90f, Z = 82f, R = 27f;
            float foot = b.Height(X, Z);
            b.KeepClear(X, Z, 12f, 60f);
            b.At(X, foot, Z, 90f, () =>
            {
                V3 On(float t) => new V3(-CityMath.Cos(t * 180f) * R, CityMath.Sin(t * 180f) * R * 1.05f - 1f, 0f);
                for (int i = 0; i < PARTS; i++)
                {
                    b.Beam(On(i / (float)PARTS), On((i + 1f) / PARTS), 3.2f, 2f, steel, i < 2 || i >= PARTS - 2);
                    b.Beam(On(i / (float)PARTS) * 0.955f, On((i + 1f) / PARTS) * 0.955f, 0.5f, 0.3f, b.Paint(i * 7 / PARTS == 0 ? 0xD9383A : i * 7 / PARTS == 1 ? 0xE9823A : i * 7 / PARTS == 2 ? 0xF2C93A : i * 7 / PARTS == 3 ? 0x3FA96A : i * 7 / PARTS == 4 ? 0x3E9FC4 : i * 7 / PARTS == 5 ? 0x3E5FC4 : 0x7A4FC4), false);
                }
                foreach (float side in new[] { -1f, 1f })
                    b.Box(side * R, -2f, 0f, 5f, 3.4f, 6f, b.Stone(0xB5ADA0));
            });
            b.Reserve(X, Z - R, 6f, 6f);
            b.Reserve(X, Z + R, 6f, 6f);
        }

        private static void University(CityBuilder b)
        {
            int red = b.Windows(0xA83A30, 0x3F4448), plain = b.Plaster(0xA83A30), dark = b.Paint(0x3A3632), roof = b.Corrugated(0x6A7074);
            b.Landmark(-216f, -158f, 270f, 54f, 40f, () =>
            {
                b.Hall(0f, -1f, 5f, 52f, 16f, 24f, red, roof);
                b.Slab(0f, 14f, -7f, 52.6f, 1f, 0.8f, plain, false);
                for (int i = 0; i < 8; i++)
                {
                    float x = -10.5f + i * 3f;
                    b.Cylinder(x, 0.4f, -11f, 0.85f, 12.4f, plain, 12);
                    b.Box(x, 12.4f, -11f, 2f, 0.7f, 2f, dark, -1, 0f, false);
                    b.Box(x, 0f, -11f, 2f, 0.8f, 2f, dark, -1, 0f, false);
                }
                b.Box(0f, 13.1f, -9.4f, 25f, 1.8f, 6f, plain);
                b.Gable(0f, 14.9f, -8f, 25.6f, 9f, 3.6f, roof, plain);
                b.Box(0f, -0.5f, -12f, 26f, 0.7f, 4f, b.Stone(0xB9B2A4));
            });
        }

        private static void Palace(CityBuilder b, int white)
        {
            int wall = b.Windows(0x8FBDD4, 0x4A5A6A), cream = b.Windows(0xF0E6CC, 0x4A5A6A), roof = b.Corrugated(0x5F8A74);
            b.Landmark(2f, -36f, 180f, 56f, 32f, () =>
            {
                b.Hall(0f, -1f, 5f, 32f, 12f, 15f, wall, roof);
                b.Gable(0f, 11f, 5f, 32.6f, 15.6f, 4f, roof, white);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Hall(side * 21f, -1f, 0f, 11f, 8f, 26f, cream, roof);
                    b.Gable(side * 21f, 7f, 0f, 26.6f, 11.6f, 3f, roof, white, 90f);
                }
                foreach (float along in new[] { -6f, -3.6f, 3.6f, 6f })
                    b.Cylinder(along, -0.5f, -3.4f, 0.5f, 10.5f, white, 10);
                b.Box(0f, 10f, -3f, 14f, 1.2f, 2f, white);
                b.Gable(0f, 11.2f, -2.4f, 14.4f, 3.4f, 2.6f, roof, white);
                b.Box(0f, 15f, 5f, 0.16f, 8f, 0.16f, white, -1, 0f, false);
                b.Box(1.8f, 21.6f, 5f, 3.4f, 1.1f, 0.08f, b.Paint(0x3E7FC4), -1, 0f, false);
                b.Box(1.8f, 20.5f, 5f, 3.4f, 1.1f, 0.08f, b.Paint(0xF2C93A), -1, 0f, false);
            });
        }

        /// <summary>
        /// The monastery of the caves: the cathedral, the great bell tower, and a wall around them
        /// </summary>
        private static void Lavra(CityBuilder b, int white, int gold)
        {
            int stone = b.Stone(0xEDE8DA), pane = b.Paint(0x3E4650);
            Dome(b, LAVRA_X + 2f, LAVRA_Z - 14f, 0f, 34f, 26f, 15f, b.Windows(0xF2EAD2, 0x4A5A5A), white, gold, gold, true);
            // The bell tower has columns around each of its floors.
            b.Landmark(LAVRA_X, LAVRA_Z + 24f, 0f, 20f, 20f, () =>
            {
                float y = -1f;
                for (int floor = 0; floor < 4; floor++)
                {
                    float radius = 8.4f - floor * 1.5f, tall = floor == 0 ? 13f : 12f;
                    b.Cylinder(0f, y, 0f, radius, tall, stone, 8);
                    b.Cylinder(0f, y + tall - 1f, 0f, radius + 0.9f, 1.2f, white, 8);
                    for (int i = 0; i < 8; i++)
                    {
                        float at = y, level = radius;
                        b.At(0f, at, 0f, i * 45f + 22.5f, () =>
                        {
                            b.Box(0f, 2f, -level * 0.925f, level * 0.3f, tall * 0.5f, 0.2f, pane, -1, 0f, false);
                            b.Disc(0f, 2f + tall * 0.5f, -level * 0.925f - 0.12f, level * 0.15f, pane, 10);
                        });
                        foreach (float off in new[] { -5f, 5f })
                            b.Cylinder(CityMath.Sin(i * 45f + off) * (radius + 0.3f), y, CityMath.Cos(i * 45f + off) * (radius + 0.3f), 0.4f, tall - 1f, white, 8, false);
                    }
                    y += tall;
                }
                Pear(b, 0f, y, 0f, 4f, 2.4f, stone, gold, gold);
            });
            int wall = b.Plaster(0xF2EEE0);
            b.LongWall(LAVRA_X - 26f, LAVRA_Z - 34f, LAVRA_X + 26f, LAVRA_Z - 34f, 4f, 1.2f, wall, true);
            b.LongWall(LAVRA_X + 26f, LAVRA_Z - 34f, LAVRA_X + 26f, LAVRA_Z + 30f, 4f, 1.2f, wall, true);
            b.LongWall(LAVRA_X - 26f, LAVRA_Z - 34f, LAVRA_X - 26f, LAVRA_Z - 2f, 4f, 1.2f, wall, true);
        }

        /// <summary>
        /// The tall woman of steel with a sword and a shield
        /// </summary>
        private static void Mother(CityBuilder b, int stone)
        {
            int steel = b.Paint(0xC4CCD2), dark = b.Paint(0x9AA4AC), bright = b.Paint(0xDCE3E8);
            b.Landmark(MOTHER_X, MOTHER_Z, 90f, 36f, 36f, () =>
            {
                b.Hall(0f, -2f, 0f, 30f, 9f, 30f, b.Concrete(0xC4BEB0), stone);
                b.Taper(0f, 7f, 0f, 21f, 21f, 9f, 12f, 12f, stone);
                b.Box(0f, 16f, 0f, 13f, 1.2f, 13f, stone);
                // The dress with its folds
                b.Round(0f, 17.2f, 0f, 14, steel, true, 5f, 0f, 4.4f, 3f, 3.7f, 11f, 3f, 18f, 2.5f, 21f);
                for (int i = 0; i < 14; i++)
                    b.Beam(new V3(CityMath.Sin(i * 25.7f) * 4.9f, 17.4f, CityMath.Cos(i * 25.7f) * 4.9f), new V3(CityMath.Sin(i * 25.7f) * 2.6f, 37.6f, CityMath.Cos(i * 25.7f) * 2.6f), 0.5f, 0.5f, i % 2 == 0 ? dark : bright, false);
                // The body, arms up
                b.Round(0f, 38.2f, 0f, 12, steel, false, 2.5f, 0f, 2.8f, 2.6f, 3.3f, 5f, 2.9f, 7f, 1.1f, 8.4f, 0.95f, 9.6f);
                b.Round(0f, 47.4f, -0.2f, 12, bright, false, 0.9f, 0f, 1.5f, 0.9f, 1.6f, 2.1f, 1.3f, 3.2f, 0f, 3.8f);
                b.Box(0f, 48.6f, -1.8f, 0.34f, 0.8f, 0.5f, bright, -1, 0f, false);
                b.Box(0f, 50f, 0.6f, 3.5f, 1.4f, 2.6f, dark, -1, 0f, false);
                foreach (float side in new[] { -0.6f, 0.6f })
                    b.Box(side, 49.3f, -1.66f, 0.5f, 0.24f, 0.2f, dark, -1, 0f, false);
                b.Beam(new V3(2.4f, 44.6f, 0f), new V3(5f, 50f, -0.4f), 1.7f, 1.7f, steel, false);
                b.Beam(new V3(5f, 50f, -0.4f), new V3(5.4f, 56.5f, -0.6f), 1.4f, 1.4f, steel, false);
                b.Beam(new V3(-2.4f, 44.6f, 0f), new V3(-5f, 50f, -0.4f), 1.7f, 1.7f, steel, false);
                b.Beam(new V3(-5f, 50f, -0.4f), new V3(-5.4f, 56f, -0.6f), 1.4f, 1.4f, steel, false);
                // The sword in her right hand, and the shield in the left
                b.Box(5.5f, 56f, -0.7f, 0.7f, 2.6f, 0.7f, dark, -1, 0f, false);
                b.Box(5.5f, 58.4f, -0.7f, 4f, 0.7f, 0.9f, dark, -1, 0f, false);
                b.Taper(5.5f, 59f, -0.7f, 1.2f, 0.4f, 15f, 0.3f, 0.16f, bright, -1, 0f, false);
                b.Box(-5.5f, 53f, -1.5f, 6f, 8f, 0.7f, steel, -1, 0f, false);
                b.Taper(-5.5f, 51f, -1.5f, 3f, 0.7f, 2f, 6f, 0.7f, steel, -1, 0f, false);
                b.Box(-5.5f, 54f, -1.95f, 0.5f, 5.4f, 0.2f, dark, -1, 0f, false);
                foreach (float side in new[] { -1.3f, 1.3f })
                {
                    b.Box(-5.5f + side, 54f, -1.95f, 0.5f, 5.4f, 0.2f, dark, -1, 0f, false);
                    b.Beam(new V3(-5.5f + side, 54.2f, -1.95f), new V3(-5.5f, 53f, -1.95f), 0.2f, 0.5f, dark, false);
                }
            });
        }
    }
}

using System;
using static RavenM.Cities.Layouts.Shared;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Jakarta from the old harbor to the towers of the south: Monas with its golden flame on the largest of squares, the mosque with
    /// the steel dome beside the cathedral with the iron spires, and the Dutch houses of Kota Tua.
    /// </summary>
    public static class Jakarta
    {
        private const float MONAS_X = 0f, MONAS_Z = -28f, KOTA_X = -106f, KOTA_Z = 166f, HI_X = -62f, HI_Z = -216f, FIELD_X = -248f, FIELD_Z = -226f, MOSQUE_X = 156f, MOSQUE_Z = 62f, CHURCH_X = 158f, CHURCH_Z = -28f, PLAY_X = 226f, PLAY_Z = 176f, DOCK_X = -226f;

        // Positive on land. The Java Sea is in the north, and the old harbor is a long basin.
        private static float Shore(float x, float z)
        {
            float coast = 226f + 8f * CityMath.Sin(x * 1.2f) + 14f * CityMath.Smooth(60f, 160f, x) - z;
            coast = Math.Min(coast, Math.Max(Math.Abs(x - DOCK_X) - 24f, 92f - z));
            return Math.Max(coast, Math.Min(12f - Math.Abs(x - DOCK_X - 37f), 312f - z));
        }

        public static CityMap Build()
        {
            var b = new CityBuilder("jakarta", "Jakarta", 1527);
            b.Grows(CityTree.Round, CityTree.Round, CityTree.Banyan, CityTree.FanPalm);
            b.Grows(CityTree.Bush, CityTree.Banana, CityTree.Fern, CityTree.Bush);
            b.Meadow = new CityMeadow { Height = 0.4f, Plants = new[] { CityTree.Fern, CityTree.Banana }, Planted = 0.3f, Flowers = new[] { 0xE85A78, 0xF2C84B, 0xF2EFE2 }, Blooming = 0.12f };
            int stone = b.Stone(0xB5AC9C), paving = b.Paving(0xB9B1A4), asphalt = b.Asphalt, grass = b.Grass(0x639E46, 0x50863A), sand = b.Sand(0xE3CFA0, 0xD3BD8C), bed = b.Dirt(0x6A6654, 0x565340), red = b.Paving(0xB08A76), cobbles = b.Cobbles(0x8C8478), white = b.Paint(0xF4F2EA), dock = b.Concrete(0xB5AFA2), wood = b.Paint(0x5A3A26);
            b.Landscape((x, z) =>
            {
                float shore = Shore(x, z), land = 5f + CityMath.Fractal(x / 90f, z / 90f, 5, 2) * 0.5f;
                if (x > 100f && z > 150f)
                    return CityMath.Lerp(-9f, land, CityMath.Smooth(-44f, 24f, shore));
                return CityMath.Lerp(-9f, land, CityMath.Smooth(-4f, 1.5f, shore));
            }, paving);
            bool InSquare(float x, float z) => In(x, z, MONAS_X, MONAS_Z, 88f, 84f);
            bool InFair(float x, float z) => In(x, z, PLAY_X, PLAY_Z, 84f, 34f);
            b.Cover(sand, (x, z, h) => x > 100f && Shore(x, z) < 24f);
            b.Cover(grass, (x, z, h) => InSquare(x, z) || InFair(x, z) && Shore(x, z) > 24f || In(x, z, MOSQUE_X + 14f, MOSQUE_Z, 50f, 36f) || In(x, z, FIELD_X, FIELD_Z + 62f, 50f, 14f));
            b.Cover(red, (x, z, h) => InSquare(x, z) && (Away(x, z, MONAS_X, MONAS_Z) < 32f || Math.Abs(Math.Abs(x - MONAS_X) - Math.Abs(z - MONAS_Z)) < 5f || Math.Abs(x - MONAS_X) < 4f || Math.Abs(z - MONAS_Z) < 4f));
            b.Cover(dock, (x, z, h) => Shore(x, z) < 20f && x < -150f);
            b.Cover(bed, (x, z, h) => h < 0f);
            b.NoHouses = (x, z) => Shore(x, z) < (x > 100f ? 30f : 13f) || InSquare(x, z) || InFair(x, z) || In(x, z, KOTA_X, KOTA_Z, 44f, 50f) || In(x, z, MOSQUE_X + 14f, MOSQUE_Z, 52f, 40f) || In(x, z, CHURCH_X, CHURCH_Z, 22f, 30f) || Away(x, z, HI_X, HI_Z) < 30f || In(x, z, FIELD_X, FIELD_Z, 54f, 46f) || In(x, z, 6f, 84f, 40f, 15f) || In(x, z, -122f, -24f, 14f, 30f) || In(x, z, -14f, -174f, 18f, 18f) || In(x, z, 68f, -218f, 18f, 18f) || In(x, z, -126f, -186f, 18f, 18f) || In(x, z, 104f, -206f, 15f, 18f) || In(x, z, DOCK_X, 150f, 50f, 70f);

            string[] signs = { "NASI GORENG", "SATE", "KOPI", "HOTEL", "BAKSO", "BATIK", "TOKO", "MIE AYAM", "APOTEK", "GADO GADO", "BUKU", "TEH" };
            int[] shops = { b.Shops(0x3A4450, 0xC9302E), b.Shops(0x5A4438, 0x3F8A5A), b.Shops(0x2F5A4A, 0xF0EBDF), b.Shops(0x35506A, 0xE9B93A) };
            int[] tiles = { b.RoofTiles(0xB0583C), b.RoofTiles(0x9A4C36), b.RoofTiles(0xC06A48) };
            var kampung = new CityStyle
            {
                Walls = new[] { b.Plaster(0xF0E6D0), b.Plaster(0x9CC4B8), b.Plaster(0xE9C08A), b.Plaster(0xA9C0DC), b.Plaster(0xE3A99A), b.Plaster(0xC9D49A) }, Shops = shops, Signs = signs, Roof = CityRoof.Hip, Roofs = tiles, Trim = white, Accents = new[] { white, wood, b.Paint(0x3F6A58) }, Inside = b.Plaster(0xEFE6D2),
                Window = CityWindow.Shutters, MinFloors = 1, MaxFloors = 3, MinWidth = 9f, MaxWidth = 14f, MinDepth = 9f, MaxDepth = 12f, Sidewalk = 3.5f, Behind = 0.8f, Alleys = 0.15f, Coolers = 0.3f, Tables = 0.3f,
            };
            var dutch = new CityStyle
            {
                Walls = new[] { b.Plaster(0xF4F0E4), b.Plaster(0xEDE4CE), b.Brick(0xB0604A, 0xCDB49A), b.Plaster(0xE9D8B0) }, Shops = shops, Signs = signs, Roof = CityRoof.Gable, Roofs = tiles, Trim = white, Accents = new[] { b.Paint(0x3F6A48), b.Paint(0x8A3A30) }, Inside = b.Plaster(0xEFE6D2),
                Window = CityWindow.Shutters, MinFloors = 2, MaxFloors = 3, MinWidth = 11f, MaxWidth = 17f, Sidewalk = 4f, Behind = 0.5f, Alleys = 0.06f, Tables = 0.6f,
            };
            var tower = new CityStyle
            {
                Walls = new[] { b.Glass(0x6F9CAC, 0xE6E6E0), b.Glass(0x4F7F90), b.Windows(0xE9E3D4), b.Glass(0x8FB8BC, 0xF0F0EA), b.Windows(0xD3CCBE) }, Shops = shops, Signs = signs, Roofs = new[] { b.Concrete(0xB5AEA0), b.Concrete(0xC9C2B4) }, Trim = white, Accents = new[] { b.Paint(0x6A8A94) }, Inside = b.Plaster(0xEFE9DA),
                Window = CityWindow.Lines, MinFloors = 8, MaxFloors = 19, MinWidth = 17f, MaxWidth = 23f, Sidewalk = 7f, Behind = 0.5f, Alleys = 0.35f, Others = new[] { kampung }, Mix = 0.25f,
            };
            b.Horizon(b.Grass(0x6F9A50, 0x5C843F), kampung, 0.04f);
            b.NoDistantHouses = (x, z) => z > 190f;

            CityRoad Way(float width, CityStyle style, params float[] spots) => b.Road(width, style, asphalt, paving, spots);
            CityRoad Lane(float width, CityStyle style, params float[] spots) => b.Road(width, style, cobbles, paving, spots);
            float w = MONAS_X - 96f, e = MONAS_X + 96f, n = MONAS_Z + 92f, s = MONAS_Z - 92f;
            var thamrin = Way(24f, tower, -62f, -384f, HI_X, HI_Z - 24f);
            var thamrin2 = Way(24f, tower, HI_X, HI_Z + 24f, -66f, -160f, w, s);
            Way(16f, null, Circle(HI_X, HI_Z, 24f));
            Way(18f, null, w, s, w, n);
            var merdeka = Way(18f, null, w, s, e, s);
            Way(18f, null, e, s, e, n);
            Way(18f, null, w, n, e, n);
            Way(14f, kampung, -384f, s, w, s);
            Way(14f, kampung, e, s, 230f, s, 384f, s);
            Way(14f, kampung, -384f, 0f, -148f, -2f, w, -2f);
            Way(14f, kampung, -290f, n + 2f, -160f, n + 2f, w, n);
            Way(14f, kampung, e, 18f, 230f, 18f, 384f, 20f);
            Way(14f, kampung, e, n + 48f, 230f, n + 46f, 384f, n + 46f);
            Way(14f, kampung, w, n, w + 2f, 104f, -50f, 110f, 30f, 112f, e, n + 48f);
            Way(14f, kampung, e, n, e, n + 48f, 100f, 206f);
            Way(14f, kampung, 230f, n + 46f, 230f, s, 232f, -384f);
            Way(13f, kampung, 300f, n + 46f, 300f, s, 300f, -384f);
            Way(14f, tower, HI_X + 24f, HI_Z, 40f, HI_Z + 16f, 130f, -196f, 230f, -196f, 384f, -196f);
            Way(14f, tower, HI_X - 24f, HI_Z, -160f, HI_Z + 20f, -190f, -160f);
            Way(14f, tower, 40f, s, 40f, HI_Z + 16f, 40f, -384f);
            Way(13f, tower, 130f, s, 130f, -196f, 130f, -384f);
            Way(13f, kampung, -190f, s, -190f, -290f, -190f, -384f);
            Way(13f, kampung, -160f, n + 2f, -160f, 0f, -162f, s);
            Way(13f, kampung, -230f, n + 2f, -230f, 0f, -230f, s);
            Way(13f, kampung, -300f, n + 2f, -300f, s, -310f, -160f, -312f, -384f);
            Way(13f, tower, -190f, -290f, -62f, -290f, 40f, -286f, 130f, -286f, 300f, -286f);
            Way(13f, kampung, -312f, -330f, -190f, -336f, 40f, -336f, 300f, -336f);
            // Kota Tua
            Lane(10f, dutch, KOTA_X - 36f, KOTA_Z - 30f, KOTA_X + 36f, KOTA_Z - 30f, KOTA_X + 36f, KOTA_Z + 34f, KOTA_X - 36f, KOTA_Z + 34f, KOTA_X - 36f, KOTA_Z - 30f);
            Way(13f, null, w + 2f, 104f, -104f, KOTA_Z - 30f);
            Way(13f, null, KOTA_X - 36f, KOTA_Z - 24f, -166f, 138f, -166f, n + 2f);
            Way(13f, null, KOTA_X - 36f, KOTA_Z + 30f, -166f, 204f, -189f, 206f, -189f, 296f);
            Lane(10f, dutch, KOTA_X + 36f, KOTA_Z, 0f, 164f, 46f, 164f, 100f, 164f);
            Lane(10f, dutch, -24f, 111f, -24f, 164f, -24f, 206f);
            Lane(10f, dutch, 46f, 112f, 46f, 164f, 46f, 206f);
            Way(13f, dutch, KOTA_X + 36f, KOTA_Z + 34f, -24f, 206f, 46f, 206f, 100f, 206f);
            // The amusement park on the beach
            var ancol = Way(13f, null, 100f, 206f, 140f, 196f, 148f, 152f, 148f, n + 47f);
            Way(13f, null, 300f, n + 46f, 302f, 150f, 300f, 190f);
            Way(14f, null, -290f, n + 2f, -290f, 200f, -290f, 384f);

            var wall = new float[16];
            for (int i = 0; i < 8; i++)
            {
                float x = -176f + i * 38f;
                wall[i * 2] = x;
                wall[i * 2 + 1] = 225.4f + 8f * CityMath.Sin(x * 1.2f) + 14f * CityMath.Smooth(60f, 160f, x);
            }
            b.Quay(stone, 5f, wall);
            b.Quay(dock, 5f, DOCK_X - 24.6f, 232f, DOCK_X - 24.6f, 91.5f, DOCK_X + 24.6f, 91.5f, DOCK_X + 24.6f, 312.4f, DOCK_X + 49.4f, 312.4f, DOCK_X + 49.4f, 230f);
            b.CoastRamp(DOCK_X - 32f, 184f, DOCK_X - 10f, 184f, dock);
            b.CoastRamp(DOCK_X + 46f, 262f, DOCK_X + 66f, 262f, dock, CityVehicleType.AttackBoat);
            b.CoastRamp(20f, 222f, 20f, 248f, stone);
            b.CoastRamp(206f, 222f, 206f, 256f, b.Planks(0x9A7A58), CityVehicleType.AttackBoat);

            int kemang = b.Point("Kemang", 40f, -296f, 0, 12f, 18f, 90f);
            int bung = b.Point("Gelora Bung Karno", FIELD_X, FIELD_Z + 61f, -1, 9f);
            int hi = b.Point("Bundaran HI", HI_X + 2f, HI_Z + 38f, -1, 8f);
            int kuningan = b.Point("Kuningan", 212f, -210f, -1, 9f);
            int monas = b.Point("Monas", MONAS_X - 24f, MONAS_Z - 24f, -1, 10f);
            int museum = b.Point("National Museum", -148f, -34f, -1, 9f);
            int senen = b.Point("Pasar Senen", 262f, -52f, -1, 9f);
            int church = b.Point("Cathedral", CHURCH_X - 32f, CHURCH_Z + 4f, -1, 8f);
            int mosque = b.Point("Istiqlal", MOSQUE_X - 30f, MOSQUE_Z - 20f, -1, 8f);
            int palace = b.Point("Merdeka Palace", -44f, n - 14f, -1, 8f);
            int glodok = b.Point("Glodok", 46f, 190f, -1, 9f);
            int kota = b.Point("Kota Tua", KOTA_X, KOTA_Z - 2f, -1, 10f);
            int ancol_ = b.Point("Ancol", PLAY_X - 30f, PLAY_Z + 6f, -1, 9f);
            int sunda = b.Point("Sunda Kelapa", -189f, 222f, 1, 11f, 18f, 90f);
            b.Link(kemang, bung, kemang, hi, kemang, kuningan, bung, hi, hi, monas, hi, kuningan, kuningan, senen, bung, museum, museum, monas, monas, church, senen, church, church, mosque, monas, palace, mosque, palace, palace, kota, palace, glodok, mosque, glodok, mosque, ancol_, glodok, ancol_, glodok, kota, kota, sunda, museum, kota, senen, mosque);
            b.LinkByWater(sunda, ancol_);

            Monas(b);
            Istiqlal(b, white);
            Cathedral(b, CHURCH_X, CHURCH_Z, 90f, 27f, 46f, 15f, b.Windows(0xE3DCCB, 0x3F4A50), b.Stone(0xD9D2C0), b.Corrugated(0x5A6468), 2, 26f, 5f, b.Paint(0x5A6468));
            Spires(b);
            Palace(b, n, white);
            Museum(b, white);
            Kota(b, tiles[0]);
            Welcome(b);
            Towers(b, white);
            Bowl(b, FIELD_X, FIELD_Z, 0f, 100f, 80f, 15f, b.Paint(0xC9302E), white, b.Concrete(0xC4BEB0), b.Paint(0xC9C2B4), b.Grass(0x5FA048, 0x4F8C3C), 20f);
            Goals(b, FIELD_X, FIELD_Z, 0f, 48f);
            Fair(b, white);
            b.Market(262f, -84f, 0f, 2, 4, 0xC9302E, 0x3F8A5A, 0xE9B93A, 0x3E7FC4);
            b.Market(70f, 138f, 90f, 1, 3, 0xC9302E, 0xE9B93A, 0xC9302E);
            // The schooners of the old harbor lie in a row.
            for (int i = 0; i < 5; i++)
                Pinisi(b, DOCK_X + 7f, 118f + i * 40f, 100f, b.Random.Pick(0xF0EDE4, 0x3F7A9A, 0xF0EDE4, 0x3F8A6A), b.Random.Pick(0xC9302E, 0x2F4F7A));
            b.Ship(-60f, 300f, 80f, 90f, 0x7A2E2A, true);
            foreach (var spot in new[] { new V3(60f, 270f, 30f), new V3(150f, 300f, 340f), new V3(250f, 276f, 60f) })
                b.SailBoat(spot.X, spot.Y, spot.Z, b.Random.Pick(0xF1ECE0, 0xC9302E, 0x3E7FC4));

            Army(b, kemang, sunda, new[] { monas, senen }, new[] { hi, kota, mosque }, new[] { kuningan, ancol_ }, new[] { bung, museum, palace, glodok });
            b.VehicleAt(CityVehicleType.TransportHelicopter, 78f, -316f, 0f);
            b.VehicleAt(CityVehicleType.TransportHelicopter, -270f, 214f, 180f);
            b.Turret(CityTurretType.AntiAir, MONAS_X + 40f, MONAS_Z - 12f, 180f);
            b.Turret(CityTurretType.AntiTank, MONAS_X - 46f, MONAS_Z + 30f, 0f);
            b.Turret(CityTurretType.MachineGun, MONAS_X - 32f, MONAS_Z - 32f, 220f);
            b.Turret(CityTurretType.AntiAir, PLAY_X - 52f, PLAY_Z + 12f, 0f);
            b.Turret(CityTurretType.AntiTank, MOSQUE_X - 30f, MOSQUE_Z + 20f, 0f);
            b.Turret(CityTurretType.MachineGun, KOTA_X - 18f, KOTA_Z - 12f, 180f);
            b.Turret(CityTurretType.AntiTank, -178f, 234f, 90f);
            b.Turret(CityTurretType.MachineGun, HI_X + 36f, HI_Z + 28f, 0f);

            b.Avenue(thamrin, CityTree.Round, 17f, 3f, 1f);
            b.Avenue(thamrin2, CityTree.Round, 17f, 3f, 1f);
            b.Avenue(merdeka, CityTree.Round, 17f, 3f, 1.1f);
            b.Avenue(ancol, CityTree.Palm, 14f, 3f, 1.1f);
            LongBus(b, -56f, -262f, 0f, 0x3E6FC4);
            LongBus(b, -68f, -320f, 180f, 0xE96A2E);
            LongBus(b, w - 4f, 40f, 0f, 0x3E6FC4);
            b.Life(grass, CityTree.Round, 0.28f, new[] { 0x4FA8D8, 0xF0EDE4, 0xB9BEC2, 0x26282B, 0xC9302E, 0x4FA8D8 }, b.Planter, b.FoodCart, b.FoodCart, b.Kiosk);
            b.Scatter(190, MONAS_X, MONAS_Z, 118f, 7f, (x, z) => b.Tree(b.Random.Pick(CityTree.Round, CityTree.Banyan, CityTree.Flame, CityTree.FanPalm), x, z, 1f), (x, z) => InSquare(x, z) && Away(x, z, MONAS_X, MONAS_Z) > 42f && Math.Abs(Math.Abs(x - MONAS_X) - Math.Abs(z - MONAS_Z)) > 9f && Math.Abs(x - MONAS_X) > 7f && Math.Abs(z - MONAS_Z) > 7f);
            b.Scatter(50, PLAY_X, 200f, 90f, 8f, (x, z) => b.Tree(CityTree.Palm, x, z, 1.1f), (x, z) => x > 150f && Shore(x, z) > 8f && Shore(x, z) < 52f && Away(x, z, PLAY_X - 30f, PLAY_Z + 6f) > 14f);
            b.Scatter(20, MOSQUE_X + 14f, MOSQUE_Z, 60f, 7f, (x, z) => b.Tree(CityTree.Round, x, z, 1f), (x, z) => In(x, z, MOSQUE_X + 14f, MOSQUE_Z, 48f, 34f));

            b.Map.Radius = 326f;
            b.Map.Sky = new CitySky { Sun = 0xFFEBCA, SunPitch = 48f, SunYaw = 40f, Sky = 0x74AED8, Fog = 0xD9E0DE, FogDensity = 0.0012f };
            b.Map.Eye = new V3(-170f, 66f, -74f);
            b.Map.Target = new V3(20f, 62f, -10f);
            return b.Finish();
        }

        /// <summary>
        /// The national monument: a bowl on a square foot, a tall white needle, and a flame of gold
        /// </summary>
        private static void Monas(CityBuilder b)
        {
            int marble = b.Stone(0xF0EDE4), gold = b.Paint(0xE9B62E), dark = b.Paint(0x4A5258), paving = b.Paving(0xD9D2C4);
            b.Landmark(MONAS_X, MONAS_Z, 0f, 52f, 52f, () =>
            {
                b.Box(0f, -1f, 0f, 50f, 1.6f, 50f, paving);
                for (int i = 0; i < 4; i++)
                    b.At(0f, 0f, 0f, i * 90f, () => b.Ramp(0f, -0.1f, -26.4f, 12f, 0.75f, 3f, paving));
                // The bowl: a foot that gets wider toward the top
                b.Hall(0f, 0.6f, 0f, 17f, 9f, 17f, b.Glass(0x54656E, 0xE6E3DA), marble);
                for (int i = 0; i < 6; i++)
                {
                    float from = 9f + (float)Math.Pow(i / 6f, 1.7) * 13.5f, to = 9f + (float)Math.Pow((i + 1) / 6f, 1.7) * 13.5f;
                    b.Taper(0f, 4.2f + i * 1.5f, 0f, from * 2f, from * 2f, 1.5f, to * 2f, to * 2f, marble);
                }
                b.Box(0f, 13.2f, 0f, 46f, 1.5f, 46f, marble, paving);
                for (int side = 0; side < 4; side++)
                    b.At(0f, 14.7f, 0f, side * 90f, () =>
                    {
                        b.Box(0f, 0f, -22.6f, 46f, 1.1f, 0.4f, marble);
                        for (int i = 0; i < 9; i++)
                            b.Slab(-20f + i * 5f, -1.3f, -23f, 3.4f, 1f, 0.06f, dark);
                    });
                // The needle bends in quickly and then goes straight up.
                float y = 14.7f, half = 6.4f;
                float[] widths = { 4.6f, 3.9f, 3.5f, 3.2f, 2.95f, 2.75f, 2.55f, 2.35f }, heights = { 5f, 8f, 12f, 14f, 15f, 15f, 15f, 12f };
                for (int i = 0; i < widths.Length; i++)
                {
                    b.Taper(0f, y, 0f, half * 2f, half * 2f, heights[i], widths[i] * 2f, widths[i] * 2f, marble);
                    half = widths[i];
                    y += heights[i];
                }
                for (int side = 0; side < 4; side++)
                    b.At(0f, 0f, 0f, side * 90f, () => b.Beam(new V3(0f, 24f, -4.1f), new V3(0f, y, -2.38f), 0.9f, 0.14f, dark, false));
                // The cup with the flame
                b.Taper(0f, y, 0f, 5f, 5f, 2.6f, 12f, 12f, marble);
                b.Box(0f, y + 2.6f, 0f, 12.4f, 1.3f, 12.4f, marble);
                b.Round(0f, y + 3.9f, 0f, 9, gold, false, 2.6f, 0f, 4.2f, 2f, 4.6f, 4.2f, 3.6f, 7f, 2f, 10f, 0.9f, 12.6f, 0.1f, 15f);
                for (int i = 0; i < 6; i++)
                    b.At(0f, y + 3.9f, 0f, i * 60f + 15f, () =>
                    {
                        float high = i % 2 == 0 ? 8f : 11f;
                        b.Round(0f, 1f, -3.1f, 5, gold, false, 1.1f, 0f, 1.5f, high * 0.35f, 0.9f, high * 0.7f, 0.06f, high);
                    });
            });
            Pool(b, MONAS_X, MONAS_Z + 46f, 0f, 14f, 22f, marble);
            Rider(b, MONAS_X, MONAS_Z + 70f, 0f, marble, b.Paint(0x4A5A4C), 4f);
        }

        /// <summary>
        /// The mosque of white marble and steel bars, one large round dome and one thin minaret
        /// </summary>
        private static void Istiqlal(CityBuilder b, int white)
        {
            int marble = b.Stone(0xF0EEE6), steel = b.Paint(0xB5BEC2), pale = b.Paint(0xE3E8E8), dark = b.Paint(0x3A464C), roof = b.Concrete(0xCFCCC2);
            b.Landmark(MOSQUE_X + 16f, MOSQUE_Z, 270f, 62f, 84f, () =>
            {
                b.Hall(0f, -1f, 18f, 46f, 19f, 42f, b.Glass(0x54656E, 0xF0EEE6), roof);
                for (int side = 0; side < 4; side++)
                    b.At(0f, 0f, 18f, side * 90f, () =>
                    {
                        float half = side % 2 == 0 ? 23f : 21f, away = side % 2 == 0 ? 21f : 23f;
                        int count = side % 2 == 0 ? 14 : 12;
                        for (int i = 0; i <= count; i++)
                            b.Box(-half + i * half * 2f / count, -0.5f, -away - 1f, 0.7f, 18.6f, 1.6f, marble, -1, 0f, i % 2 == 0);
                        foreach (float y in new[] { 5.4f, 11f })
                            b.Box(0f, y, -away - 0.7f, half * 2f, 0.5f, 1.2f, marble, -1, 0f, false);
                        b.Box(0f, 17.4f, -away - 0.9f, half * 2f + 3f, 1.5f, 2.6f, marble);
                    });
                // The dome on its ring of steel
                b.Round(0f, 18f, 18f, 28, marble, true, 18.6f, 0f, 18.6f, 2.4f);
                b.Dome(0f, 20.4f, 18f, 18f, 16.6f, pale, 28);
                for (int i = 0; i < 14; i++)
                    for (int k = 0; k < 6; k++)
                    {
                        V3 On(int part) => new V3(CityMath.Sin(i * 360f / 14f) * CityMath.Cos(part * 15f) * 18.15f, 20.4f + CityMath.Sin(part * 15f) * 16.75f, 18f + CityMath.Cos(i * 360f / 14f) * CityMath.Cos(part * 15f) * 18.15f);
                        b.Beam(On(k), On(k + 1), 0.3f, 0.3f, steel, false);
                    }
                b.Cylinder(0f, 37f, 18f, 0.25f, 8f, steel, 8, false);
                b.Arch(0f, 45f, 18f, 1.3f, 1.3f, 0.3f, 0.3f, steel, 180f, 12, false);
                // The court with its galleries
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Box(side * 21f, 8f, -22f, 7f, 0.9f, 36f, marble, roof);
                    for (int i = 0; i < 8; i++)
                        foreach (float x in new[] { 18f, 24f })
                            b.Box(side * x, -0.5f, -38f + i * 4.7f, 0.8f, 8.6f, 0.8f, marble);
                }
                b.Box(0f, 8f, -38f, 42f, 0.9f, 6f, marble, roof);
                for (int i = 0; i < 7; i++)
                    b.Box(-15f + i * 5f, -0.5f, -40.4f, 0.8f, 8.6f, 0.8f, marble);
            });
            // The minaret, as high as sixty-six meters and thirty more of steel
            b.OnGround(MOSQUE_X - 36f, MOSQUE_Z + 30f, 0f, () =>
            {
                b.Cylinder(0f, -1f, 0f, 2.5f, 67f, marble, 14);
                for (int i = 0; i < 9; i++)
                    b.Cylinder(0f, 12f + i * 6f, 0f, 2.9f, 1.2f, i % 2 == 0 ? dark : marble, 14, false);
                b.Cylinder(0f, 66f, 0f, 3.2f, 0.8f, marble, 14);
                for (int i = 0; i < 6; i++)
                    b.Beam(new V3(CityMath.Sin(i * 60f) * 1.8f, 66.6f, CityMath.Cos(i * 60f) * 1.8f), new V3(0f, 94f, 0f), 0.24f, 0.24f, steel, false);
                for (int i = 0; i < 4; i++)
                    b.Cylinder(0f, 71f + i * 5f, 0f, 1.5f - i * 0.28f, 0.3f, steel, 8, false);
            });
            b.Reserve(MOSQUE_X - 36f, MOSQUE_Z + 30f, 7f, 7f);
        }

        // The open spires of iron on the towers of the cathedral
        private static void Spires(CityBuilder b)
        {
            int iron = b.Paint(0x8A9498), dark = b.Paint(0x5A6468);
            float ground = b.Height(CHURCH_X, CHURCH_Z);
            b.At(CHURCH_X, ground, CHURCH_Z, 90f, () =>
            {
                // Where the towers of `Cathedral` stand
                const float WIDE = 27f, LONG = 46f;
                float nave = WIDE * 0.6f, thick = WIDE * 0.25f, front = -LONG * 0.36f;
                foreach (float side in new[] { -1f, 1f })
                    b.At(side * (nave / 2f + thick / 2f - 0.2f), 26f, front + thick / 2f - 0.8f, 0f, () =>
                    {
                        for (int i = 0; i < 8; i++)
                        {
                            V3 foot = new V3(CityMath.Sin(i * 45f) * 3f, 0f, CityMath.Cos(i * 45f) * 3f), middle = new V3(CityMath.Sin(i * 45f) * 1.9f, 11f, CityMath.Cos(i * 45f) * 1.9f);
                            b.Beam(foot, middle, 0.34f, 0.34f, iron, false);
                            b.Beam(middle, new V3(0f, 31f, 0f), 0.26f, 0.26f, iron, false);
                            V3 next = new V3(CityMath.Sin(i * 45f + 45f) * 1.9f, 11f, CityMath.Cos(i * 45f + 45f) * 1.9f);
                            b.Beam(foot, next, 0.16f, 0.16f, dark, false);
                        }
                        foreach (float y in new[] { 5.5f, 11f, 16f, 21f })
                            b.Cylinder(0f, y, 0f, y < 11f ? 2.5f : 1.9f * (31f - y) / 20f, 0.3f, iron, 8, false);
                    });
                // A third one over the crossing
                b.Round(0f, 21f, LONG * 0.2f, 8, dark, false, 1.7f, 0f, 1.4f, 4f, 0.1f, 19f);
            });
        }

        private static void Palace(CityBuilder b, float n, int white)
        {
            int wall = b.Haussmann(0xF6F3EA), trim = b.Paint(0xF6F3EA), flat = b.Concrete(0xCFC9BC);
            b.Landmark(6f, n + 22f, 0f, 74f, 24f, () =>
            {
                b.Hall(0f, -1f, 3f, 70f, 11f, 16f, wall, flat);
                b.Box(0f, -1f, -7.6f, 44f, 2f, 7f, trim);
                b.Ramp(0f, -0.1f, -12.4f, 18f, 1.1f, 2.6f, trim);
                b.Columns(0f, 1f, -10f, 40f, 8, 0.6f, 8f, trim);
                b.Box(0f, 9f, -7.4f, 45f, 1.6f, 7.4f, trim, flat);
                b.Gable(0f, 10.6f, -7.4f, 7.4f, 20f, 2.6f, trim, trim, 90f);
                for (int i = 0; i <= 35; i++)
                    b.Box(-35f + i * 2f, 10f, -5f, 0.3f, 1f, 0.3f, trim, -1, 0f, false);
            });
            Flag(b, -2f, n - 12f, 90f, 24f, false, 0xC9202E, 0xF4F2EA);
        }

        // The museum with the small elephant of bronze in front
        private static void Museum(CityBuilder b, int white)
        {
            int trim = b.Paint(0xF6F3EA), grey = b.Paint(0x5A6258);
            b.DomeHall(-124f, -28f, 270f, 46f, 26f, 11f, 0f, b.Plaster(0xF4F0E6), b.Stone(0xEFEBE0), b.RoofTiles(0xA8583C));
            b.OnGround(-107f, -28f, 270f, () =>
            {
                b.Box(0f, -0.4f, 0f, 2.4f, 2.6f, 3f, trim);
                b.Box(0f, 3f, 0.1f, 0.9f, 1f, 1.7f, grey, -1, 0f, false);
                b.Box(0f, 3.4f, -1f, 0.7f, 0.8f, 0.7f, grey, -1, 0f, false);
                b.Beam(new V3(0f, 3.6f, -1.3f), new V3(0f, 2.6f, -1.6f), 0.2f, 0.2f, grey, false);
                foreach (float x in new[] { -0.3f, 0.3f })
                    foreach (float z in new[] { -0.5f, 0.7f })
                        b.Box(x, 2.2f, z, 0.24f, 0.9f, 0.24f, grey, -1, 0f, false);
            });
        }

        /// <summary>
        /// The square of the Dutch town hall, with its small tower and green shutters
        /// </summary>
        private static void Kota(CityBuilder b, int tiles)
        {
            int wall = b.Windows(0xF4F0E4, 0x3F5A4A), plain = b.Plaster(0xF4F0E4), green = b.Paint(0x3F6A4A), gold = b.Paint(0xD9A93A), trim = b.Paint(0xE3DCC9);
            b.Landmark(KOTA_X, KOTA_Z - 15f, 180f, 60f, 18f, () =>
            {
                b.Hall(0f, -1f, 0f, 58f, 11f, 14f, wall, tiles);
                b.Gable(0f, 10f, 0f, 60f, 16f, 6f, tiles, plain);
                for (int i = 0; i < 12; i++)
                    if (i < 5 || i > 6)
                        foreach (float side in new[] { -1.1f, 1.1f })
                            b.Box(-26.5f + i * 4.8f + side, 1.2f, -7.1f, 0.7f, 2.4f, 0.14f, green, -1, 0f, false);
                // The entrance with its gable
                b.Box(0f, -1f, -8f, 11f, 12f, 3f, plain);
                b.Gable(0f, 11f, -8f, 3.4f, 12f, 3.6f, trim, plain, 90f);
                foreach (float x in new[] { -3.4f, 0f, 3.4f })
                {
                    b.Slab(x, 0f, -9.5f, 2f, 3.4f, 0.1f, green);
                    b.Arch(x, 3.4f, -9.6f, 1.1f, 1.1f, 0.4f, 0.3f, trim, 0f, 8, false);
                }
                b.Box(0f, 14f, 0f, 5f, 4f, 5f, plain);
                b.Round(0f, 18f, 0f, 8, plain, true, 2.2f, 0f, 2.2f, 3.4f);
                b.Round(0f, 21.4f, 0f, 8, b.Paint(0x4A5A5E), false, 2.8f, 0f, 2f, 1.4f, 0.6f, 2.4f, 0.1f, 5f);
                b.Box(0f, 26f, 0f, 0.9f, 0.5f, 0.1f, gold, -1, 0f, false);
            });
            // Cafe Batavia and the post office
            Arcades(b, KOTA_X + 2f, KOTA_Z + 48f, 0f, 46f, 14f, 10f, b.Windows(0xE9D8B0, 0x3A4A44), b.Plaster(0xE9D8B0), b.Paint(0xF4F0E4), tiles, b.Paint(0x3F6A4A));
            b.Sign("CAFE BATAVIA", KOTA_X + 2f, b.Height(KOTA_X, KOTA_Z + 40f) + 6.6f, KOTA_Z + 40.4f, 0f, 1.1f, b.Paint(0x8A3A30));
            for (int i = 0; i < 6; i++)
                b.Bicycles(KOTA_X - 24f + i * 9f, KOTA_Z + 21f, 0f);
        }

        // The boy and the girl who greet the visitors, high on two pillars in a round pool
        private static void Welcome(CityBuilder b)
        {
            int stone = b.Stone(0xC9C4B8), bronze = b.Paint(0x4F6A5A), jet = b.Paint(0xDDF0F6), water = b.Paint(0x3F9AC4);
            b.OnGround(HI_X, HI_Z, 180f, () =>
            {
                b.Round(0f, -0.5f, 0f, 30, stone, true, 15f, 0f, 15f, 1.3f, 14.2f, 1.3f, 14.2f, 0.6f);
                b.Cylinder(0f, 0f, 0f, 14.2f, 0.5f, water, 30, false);
                b.Cylinder(0f, 0f, 0f, 4f, 1.4f, stone, 20);
                foreach (float side in new[] { -1f, 1f })
                    b.Taper(side * 1.1f, 1.4f, 0f, 1.5f, 2.2f, 19f, 1f, 1.5f, stone);
                b.Box(0f, 20.4f, 0f, 4.4f, 0.8f, 2.6f, stone);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Taper(side * 1.1f, 21.2f, 0f, 1f, 0.8f, 2.6f, 0.8f, 0.6f, bronze);
                    b.Taper(side * 1.1f, 23.8f, 0f, 0.8f, 0.6f, 1.8f, 1.2f, 0.6f, bronze);
                    b.Dome(side * 1.1f, 25.7f, 0f, 0.4f, 1f, bronze, 8, false);
                    b.Beam(new V3(side * 1.6f, 25.3f, 0f), new V3(side * 2.9f, 27.9f, -0.6f), 0.3f, 0.3f, bronze, false);
                    b.Beam(new V3(side * 0.7f, 25.2f, 0f), new V3(side * 0.1f, 23.8f, -0.9f), 0.26f, 0.26f, bronze, false);
                }
                for (int i = 0; i < 16; i++)
                {
                    V3 from = new V3(CityMath.Sin(i * 22.5f) * 12f, 0.5f, CityMath.Cos(i * 22.5f) * 12f), top = new V3(CityMath.Sin(i * 22.5f) * 8.6f, 5f, CityMath.Cos(i * 22.5f) * 8.6f), to = new V3(CityMath.Sin(i * 22.5f) * 5.6f, 0.6f, CityMath.Cos(i * 22.5f) * 5.6f);
                    b.Beam(from, top, 0.12f, 0.12f, jet, false);
                    b.Beam(top, to, 0.12f, 0.12f, jet, false);
                }
            });
            b.ReserveCircle(HI_X, HI_Z, 15.5f);
        }

        // The highest towers. One of them has a top like the tip of a pen.
        private static void Towers(CityBuilder b, int white)
        {
            int glass = b.Glass(0x3F7F9A, 0xC9D9DC), wall = b.Windows(0xE9E6DC, 0x3E5A6A), flat = b.Concrete(0xC4C4BE);
            b.Landmark(-12f, -174f, 180f, 32f, 30f, () =>
            {
                b.Hall(0f, -1f, 0f, 30f, 11f, 28f, glass, flat);
                b.Box(0f, 10f, 0f, 21f, 136f, 17f, wall, flat);
                b.Box(0f, 10f, -5f, 13f, 142f, 11f, glass);
                // The curved blade at the top
                for (int i = 0; i < 9; i++)
                {
                    float t = i / 9f;
                    b.Box(-3f + t * t * 7f, 146f + i * 3.6f, 1f, 15f * (1f - t * t), 3.7f, 3f, white, -1, 0f, false);
                }
                b.Cylinder(5f, 170f, 1f, 0.35f, 40f, white, 8, false);
            });
            b.Skyscraper(68f, -218f, 25f, 25f, 148f, b.Glass(0x6F9CAC, 0xE6E6E0), white, 3);
            b.Skyscraper(-126f, -186f, 24f, 24f, 126f, b.Windows(0xE9E3D4), white, 2);
            b.Skyscraper(104f, -214f, 20f, 22f, 104f, b.Glass(0x8FB8BC, 0xF0F0EA), white, 1, 18f);
        }

        // The fun fair at the beach
        private static void Fair(CityBuilder b, int white)
        {
            b.FerrisWheel(PLAY_X + 44f, PLAY_Z - 6f, 0f, 17f, white, b.Paint(0xC9302E));
            int rail = b.Paint(0xE9A22E), post = b.Paint(0x3E7FC4);
            // A track that goes up, down and around
            V3 On(int i)
            {
                float turn = i * 360f / 44f;
                return new V3(PLAY_X + CityMath.Sin(turn) * 34f, 5f + 9f + 6.5f * CityMath.Sin(turn * 3f) + 2f * CityMath.Cos(turn * 2f), PLAY_Z - 10f + CityMath.Cos(turn) * 15f);
            }
            for (int i = 0; i < 44; i++)
            {
                V3 a = On(i), c = On(i + 1);
                foreach (float side in new[] { -0.7f, 0.7f })
                    b.Beam(a + new V3(side, 0f, side), c + new V3(side, 0f, side), 0.24f, 0.24f, rail, false, true);
                if (i % 3 == 0)
                {
                    float ground = b.Height(a.X, a.Z);
                    b.Cylinder(a.X, ground - 0.5f, a.Z, 0.24f, a.Y - ground + 0.4f, post, 6);
                }
            }
            for (int i = 0; i < 4; i++)
                b.Stall(PLAY_X - 56f + i * 10f, PLAY_Z - 22f, 0f, new[] { 0xC9302E, 0xE9B93A, 0x3E7FC4, 0x3F8A5A }[i]);
        }

        // A wooden freight schooner with a high bow
        private static void Pinisi(CityBuilder b, float x, float z, float yaw, int hull, int band)
        {
            int body = b.Paint(hull), stripe = b.Paint(band), deck = b.Planks(0xA88A62), mast = b.Paint(0x8A6A48), dark = b.Paint(0x2E2A26), house = b.Paint(0xF0EDE4), sail = b.Paint(0xD9C9A4);
            b.At(x, 0f, z, yaw, () =>
            {
                // The hull in slices, so that it swells in the middle and rises at the bow
                for (int i = 0; i < 24; i++)
                {
                    float t = (i + 0.5f) / 24f, at = -14f + i * 1.1f + 0.55f, bow = Math.Max(0f, 1f - t / 0.45f), stern = Math.Max(0f, (t - 0.7f) / 0.3f);
                    float half = 3.6f * (float)Math.Sqrt(Math.Max(0.02f, 1f - bow * bow)) * (1f - stern * stern * 0.3f), rim = 2.2f + bow * bow * 2.4f + stern * stern * 0.8f;
                    b.Box(0f, -2f, at, half * 1.9f, rim + 1.5f, 1.14f, body, deck);
                    foreach (float side in new[] { -1f, 1f })
                        b.Box(side * (half - 0.12f), rim - 0.6f, at, 0.24f, 1f, 1.14f, stripe, -1, 0f, false);
                }
                b.Box(0f, 2.2f, 8f, 5.6f, 3.4f, 5.4f, house);
                b.Box(0f, 5.6f, 8f, 6.4f, 0.3f, 6.2f, stripe);
                b.Box(0f, 3.8f, 5.24f, 4.6f, 0.9f, 0.1f, dark, -1, 0f, false);
                b.Beam(new V3(0f, 4f, -11f), new V3(0f, 7f, -20f), 0.3f, 0.3f, mast, false);
                foreach (float at in new[] { -4f, 3.4f })
                {
                    b.Cylinder(0f, 2f, at, 0.26f, at < 0f ? 17f : 14f, mast, 7);
                    b.Beam(new V3(0f, at < 0f ? 18f : 15f, at), new V3(0f, 6.6f, at < 0f ? -19f : -4f), 0.07f, 0.07f, dark, false);
                    // The sail is rolled up on its boom.
                    b.Beam(new V3(0f, 5.6f, at), new V3(0f, 7.4f, at + 6.6f), 0.5f, 0.5f, sail, false, true);
                    foreach (float side in new[] { -3f, 3f })
                        b.Beam(new V3(0f, at < 0f ? 16f : 13f, at), new V3(side, 2.6f, at + 0.8f), 0.06f, 0.06f, dark, false);
                }
            });
            b.Reserve(x, z, 8f, 28f, yaw);
        }
    }
}

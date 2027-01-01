using System;
using static RavenM.Cities.Layouts.Shared;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Karachi on the Arabian Sea: the white tomb of the founder on its hill, the markets and halls of the old center, the port with its
    /// cranes, the roundabout of the three swords, and the long beach of Clifton with its camels.
    /// </summary>
    public static class Karachi
    {
        private const float MAZAR_X = 20f, MAZAR_Z = 186f, FRERE_X = -62f, FRERE_Z = -14f, EMPRESS_X = 110f, EMPRESS_Z = 42f, SWORDS_X = 96f, SWORDS_Z = -96f, MOHATTA_X = 30f, MOHATTA_Z = -142f, TOOBA_X = 236f, TOOBA_Z = -24f, SHRINE_X = 168f, SHRINE_Z = -146f, DOCK_X = -226f;

        // Positive on land. The sea is in the south, with a beach in the east and the docks of the port in the west.
        private static float Shore(float x, float z)
        {
            float coast = z + 196f + 9f * CityMath.Sin(x * 1.1f) + 8f * CityMath.Smooth(-40f, -120f, x);
            coast = Math.Min(coast, Math.Max(Math.Abs(x - DOCK_X) - 34f, z + 40f));
            return Math.Max(coast, Math.Min(15f - Math.Abs(x - DOCK_X - 49f), z + 300f));
        }

        private static float Beach(float x) => CityMath.Smooth(-62f, -40f, x);

        public static CityMap Build()
        {
            var b = new CityBuilder("karachi", "Karachi", 1729);
            b.Grows(CityTree.DatePalm, CityTree.Round, CityTree.Acacia, CityTree.Eucalyptus);
            b.Grows(CityTree.Bush, CityTree.Bush, CityTree.Bush);
            b.Meadow = new CityMeadow { Height = 0.28f, Plants = new[] { CityTree.Bush }, Planted = 0.12f, Flowers = new[] { 0xE85A78, 0xF2C84B }, Blooming = 0.12f };
            int stone = b.Stone(0xCBB68E), paving = b.Paving(0xC4B594), asphalt = b.Asphalt, grass = b.Grass(0x86A050, 0x708A40), sand = b.Sand(0xCDB98E, 0xBCA67A), dust = b.Sand(0xC9B285, 0xB89F70), bed = b.Dirt(0x7A7050, 0x625A40), tiles = b.Paving(0xE0D2B4), white = b.Paint(0xF6F4EC), dock = b.Concrete(0xBDB4A2);
            float Mound(float x, float z) => CityMath.Smooth(92f, 56f, Math.Max(Math.Abs(x - MAZAR_X) * 0.86f, Math.Abs(z - MAZAR_Z) * 1.1f));
            b.Landscape((x, z) =>
            {
                float shore = Shore(x, z), land = 5f + CityMath.Fractal(x / 90f, z / 90f, 5, 2) * 0.5f + Mound(x, z) * 5f;
                float flat = CityMath.Lerp(-9f, land, CityMath.Smooth(-62f, 30f, shore)), steep = CityMath.Lerp(-9f, land, CityMath.Smooth(-4f, 1.5f, shore));
                return CityMath.Lerp(steep, flat, Beach(x));
            }, paving);
            bool InMazar(float x, float z) => In(x, z, MAZAR_X, MAZAR_Z, 96f, 72f);
            bool InFrere(float x, float z) => In(x, z, FRERE_X, FRERE_Z, 50f, 34f);
            b.Cover(dust, (x, z, h) => x > 250f && z > 120f || CityMath.Fractal(x / 60f, z / 60f, 9, 2) > 0.34f);
            b.Cover(grass, (x, z, h) => InMazar(x, z) || InFrere(x, z) || In(x, z, MOHATTA_X, MOHATTA_Z - 2f, 30f, 22f) || In(x, z, TOOBA_X, TOOBA_Z, 42f, 30f));
            b.Cover(tiles, (x, z, h) => InMazar(x, z) && (Math.Abs(x - MAZAR_X) < 8f || Math.Abs(z - MAZAR_Z) < 8f || In(x, z, MAZAR_X, MAZAR_Z, 36f, 32f)) || In(x, z, SHRINE_X, SHRINE_Z, 24f, 20f));
            b.Cover(sand, (x, z, h) => x > -50f && Shore(x, z) < 26f);
            b.Cover(dock, (x, z, h) => x < -140f && z < 20f && Shore(x, z) < 40f);
            b.Cover(bed, (x, z, h) => h < -1f);
            b.NoHouses = (x, z) => Shore(x, z) < (x > -62f ? 34f : 16f) || InMazar(x, z) || InFrere(x, z) || In(x, z, MOHATTA_X, MOHATTA_Z - 2f, 32f, 24f) || In(x, z, TOOBA_X, TOOBA_Z, 43f, 31f) || In(x, z, EMPRESS_X, EMPRESS_Z, 36f, 24f) || Away(x, z, SWORDS_X, SWORDS_Z) < 28f || In(x, z, SHRINE_X, SHRINE_Z, 26f, 22f) || x < -140f && z < -4f || In(x, z, -182f, 62f, 16f, 20f) || In(x, z, -128f, 106f, 18f, 18f) || In(x, z, -124f, -104f, 20f, 20f) || In(x, z, 196f, 110f, 26f, 16f) || In(x, z, -40f, 82f, 28f, 14f);

            string[] signs = { "BIRYANI", "CHAI", "KARAHI", "PAAN", "FABRICS", "HALWA", "TAILOR", "NIHARI", "MOBILES", "BOOKS", "JUICE", "CRICKET" };
            int[] shops = { b.Shops(0x3A4450, 0x2F7A4A), b.Shops(0x5A4438, 0xE9B93A), b.Shops(0x2F5A4A, 0xF0EBDF), b.Shops(0x35506A, 0xC9302E) };
            int[] flat = { b.Concrete(0xC4B594), b.Concrete(0xB5A684), b.Concrete(0xD3C6A6) };
            var old = new CityStyle
            {
                Walls = new[] { b.Stone(0xD9BE8C), b.Haussmann(0xE0C794), b.Plaster(0xEFE2C4), b.Stone(0xC9AC78), b.Plaster(0xDDB890) }, Shops = shops, Signs = signs, Roofs = flat, Trim = b.Stone(0xE9D9B0), Accents = new[] { b.Paint(0x3F6A5A), b.Paint(0x6A4630) }, Inside = b.Plaster(0xEFE4CC),
                Window = CityWindow.French, MinFloors = 2, MaxFloors = 4, MinWidth = 12f, MaxWidth = 19f, Sidewalk = 4f, Behind = 0.7f, Alleys = 0.08f, Coolers = 0.4f, Banners = 0.3f, Tanks = 0.15f, Tables = 0.25f,
            };
            var town = new CityStyle
            {
                Walls = new[] { b.Concrete(0xCDBF9E), b.Windows(0xE3D6B8), b.Plaster(0xF0E6CC), b.Plaster(0xC9D3C4), b.Concrete(0xBCAE90), b.Plaster(0xE3C0A0) }, Shops = shops, Signs = signs, Roofs = flat, Trim = b.Paint(0xE9DFC4), Accents = new[] { b.Paint(0x4A6A74), b.Paint(0xA88A5A) }, Inside = b.Plaster(0xEFE4CC),
                Window = CityWindow.Balconies, MinFloors = 3, MaxFloors = 7, MinWidth = 13f, MaxWidth = 20f, Sidewalk = 4.5f, Behind = 0.6f, Alleys = 0.14f, Coolers = 0.6f, Banners = 0.5f, Tanks = 0.3f, Tables = 0.2f, Others = new[] { old }, Mix = 0.2f,
            };
            b.Horizon(b.Sand(0xC4AE80, 0xB39A6C), town, 0.03f);
            b.NoDistantHouses = (x, z) => z < -170f || Away(x, z, 0f, 0f) > 900f && x < -300f;
            Peaks(b, 285f, 350f, 1300f, 150f, b.Dirt(0xA8936C, 0x94805A));

            CityRoad Way(float width, CityStyle style, params float[] spots) => b.Road(width, style, asphalt, paving, spots);
            float n = 100f, s = -62f;
            // M. A. Jinnah Road, from the port to the tomb
            var jinnah = Way(20f, old, -384f, n + 2f, -230f, n, -84f, n, MAZAR_X, n, 142f, n, 384f, n - 2f);
            Way(15f, town, -84f, 384f, -84f, 262f, -84f, n);
            Way(15f, town, 124f, 384f, 124f, 262f, 124f, n);
            Way(15f, town, -384f, 264f, -84f, 262f, MAZAR_X, 262f, 124f, 262f, 384f, 264f);
            Way(14f, town, -384f, 182f, -160f, 182f, -84f, 182f);
            Way(14f, town, 124f, 182f, 204f, 182f, 384f, 182f);
            Way(13f, town, -160f, 384f, -160f, 182f, -158f, n);
            Way(13f, town, -240f, 384f, -240f, 182f, -240f, n);
            Way(13f, town, 204f, 384f, 204f, 182f, 204f, 128f);
            Way(13f, town, 284f, 384f, 284f, 182f, 284f, n);
            Way(13f, town, MAZAR_X, 262f, MAZAR_X, 384f);
            // The old center
            var victoria = Way(16f, old, -124f, n, -122f, 40f, -122f, s, -120f, -74f);
            Way(14f, old, 0f, n, 0f, 32f, 0f, s);
            Way(14f, old, -122f, 32f, -62f, 32f, 0f, 32f, 64f, 20f, 160f, 16f);
            Way(14f, old, 64f, n, 64f, 20f, 64f, s);
            Way(14f, old, 160f, n, 160f, 16f, 160f, s);
            Way(14f, old, 160f, 16f, 284f, 16f, 384f, 18f);
            Way(16f, old, -172f, s, -122f, s, 0f, s, 64f, s, 160f, s, 284f, s, 384f, s);
            Way(14f, old, 284f, n, 284f, 16f, 284f, s, 284f, -130f);
            Way(14f, old, -384f, 20f, -230f, 20f, -122f, 20f);
            Way(13f, old, -170f, 20f, -170f, n);
            Way(13f, old, -290f, 20f, -290f, n);
            // Clifton
            Way(15f, null, Circle(SWORDS_X, SWORDS_Z, 17f));
            Way(14f, null, 64f, s, 76f, -74f, SWORDS_X - 11f, SWORDS_Z + 13f);
            Way(14f, null, SWORDS_X + 17f, SWORDS_Z, 200f, -100f, 284f, -130f);
            Way(14f, null, SWORDS_X - 17f, SWORDS_Z, 30f, -102f, -50f, -102f, -84f, -102f);
            var sea = Way(18f, null, -84f, s, -84f, -102f, -76f, -152f, -46f, -168f, 20f, -174f, 120f, -176f, 220f, -176f, 284f, -160f, 384f, -158f);
            Way(13f, null, SWORDS_X + 4f, SWORDS_Z - 17f, 104f, -140f, 106f, -175f);
            Way(13f, town, 284f, -130f, 284f, -160f);
            // The port
            Way(15f, null, -172f, s, -174f, -80f, -177f, -130f, -177f, -280f);
            Way(13f, null, -172f, s, -174f, -28f, -182f, -6f, -182f, 20f);

            b.Quay(dock, 5f, -384f, -18f, DOCK_X - 34.6f, -18f);
            b.Quay(dock, 5f, DOCK_X - 34.6f, -18f, DOCK_X - 34.6f, -40.6f, DOCK_X + 34.6f, -40.6f, DOCK_X + 34.6f, -300.4f, DOCK_X + 63.4f, -300.4f, DOCK_X + 63.4f, -192f);
            var edge = new float[14];
            for (int i = 0; i < 7; i++)
            {
                edge[i * 2] = -163f + i * 17f;
                edge[i * 2 + 1] = -196f - 9f * CityMath.Sin(edge[i * 2] * 1.1f) - 8f * CityMath.Smooth(-40f, -120f, edge[i * 2]) + 0.6f;
            }
            b.Quay(stone, 5f, edge);
            b.CoastRamp(DOCK_X + 42f, -100f, DOCK_X + 18f, -100f, dock, CityVehicleType.AttackBoat);
            b.CoastRamp(DOCK_X + 56f, -236f, DOCK_X + 76f, -236f, dock);
            b.CoastRamp(-10f, -192f, -10f, -232f, b.Planks(0x9A7A58));
            b.CoastRamp(180f, -196f, 180f, -236f, b.Planks(0x9A7A58), CityVehicleType.AttackBoat);

            int nazimabad = b.Point("Nazimabad", -84f, 262f, 0, 12f, 18f, 90f);
            int mazar = b.Point("Mazar e Quaid", MAZAR_X - 54f, MAZAR_Z - 10f, -1, 10f);
            int gulshan = b.Point("Gulshan", 204f, 206f, -1, 9f);
            int lyari = b.Point("Lyari", -240f, 140f, -1, 9f);
            int tower = b.Point("Merewether Tower", -186f, 84f, -1, 8f);
            int burns = b.Point("Burns Road", -62f, n - 3f, -1, 9f);
            int empress = b.Point("Empress Market", EMPRESS_X + 4f, EMPRESS_Z - 24f, -1, 8f);
            int station = b.Point("Cantt Station", 284f, 60f, -1, 9f);
            int frere = b.Point("Frere Hall", FRERE_X, FRERE_Z + 27f, -1, 7f);
            int tooba = b.Point("Masjid e Tooba", TOOBA_X - 28f, TOOBA_Z - 26f, -1, 8f);
            int swords = b.Point("Teen Talwar", SWORDS_X + 34f, SWORDS_Z - 6f, -1, 8f);
            int mohatta = b.Point("Mohatta Palace", MOHATTA_X - 42f, MOHATTA_Z + 2f, -1, 9f);
            int clifton = b.Point("Clifton Beach", 196f, -170f, -1, 10f);
            int port = b.Point("Port of Karachi", -177f, -150f, 1, 12f, 18f, 90f);
            b.Link(nazimabad, mazar, nazimabad, lyari, nazimabad, burns, mazar, gulshan, mazar, burns, mazar, empress, gulshan, station, lyari, tower, tower, burns, tower, frere, burns, frere, burns, empress, empress, station, empress, frere, empress, swords, station, tooba, tooba, swords, tooba, clifton, swords, clifton, swords, mohatta, mohatta, clifton, mohatta, port, frere, port, frere, mohatta, tower, port);
            b.LinkByWater(port, clifton);

            Mazar(b);
            Frere(b);
            Empress(b);
            Swords(b);
            Palace(b);
            Tooba(b);
            Shrine(b);
            Clock(b);
            Plaza(b);
            b.DomeHall(196f, 113f, 0f, 48f, 24f, 11f, 0f, b.Stone(0xD3B682), b.Stone(0xE3CFA0), flat[0], 2);
            b.DomeHall(-40f, 80f, 180f, 50f, 22f, 11f, 4f, b.Stone(0xD9BE8C), b.Stone(0xE9D9B0), b.Paint(0xB5573E), 2);
            b.Skyscraper(-124f, -106f, 24f, 24f, 124f, b.Glass(0x5A8EA0, 0xE0E0D8), white, 2);
            b.Market(112f, -14f, 0f, 2, 4, 0xC9302E, 0xE98A3A, 0x3F8A5A, 0xE9B93A);
            b.Market(-206f, 142f, 90f, 2, 4, 0x3F8A5A, 0xE9B93A, 0xC9302E, 0x3E7FC4);
            foreach (float z in new[] { -140f, -176f, -212f })
                b.HarborCrane(DOCK_X + 46f, z, 270f, z == -176f ? 0xE9A22E : 0x3E6FA8);
            b.Ship(DOCK_X - 2f, -170f, 0f, 96f, 0x7A2E2A, true);
            b.Ship(-60f, -310f, 80f, 90f, 0x2F4A62, true);
            for (int row = 0; row < 3; row++)
                for (int i = 0; i < 4; i++)
                    b.Container(-292f + i * 14f, -12f + row * 5f, 90f, b.Random.Pick(0xC9302E, 0x3E7FC4, 0x3F8A5A, 0xE98A3A), b.Random.Range(1, 4));
            for (int i = 0; i < 5; i++)
                b.Container(-154f - i % 2 * 4f, -100f - i * 16f, 0f, b.Random.Pick(0xC9302E, 0x3E7FC4, 0x3F8A5A, 0xE98A3A), b.Random.Range(1, 3));
            foreach (var spot in new[] { new V3(60f, -270f, 30f), new V3(120f, -300f, 340f), new V3(250f, -280f, 60f) })
                b.SailBoat(spot.X, spot.Y, spot.Z, b.Random.Pick(0xF1ECE0, 0xE98A3A, 0x3F8A5A));

            Army(b, nazimabad, port, new[] { mazar, tooba }, new[] { empress, swords, lyari }, new[] { burns, clifton, station }, new[] { frere, mohatta, tower, gulshan });
            b.VehicleAt(CityVehicleType.TransportHelicopter, -110f, 226f, 0f);
            b.VehicleAt(CityVehicleType.TransportHelicopter, -150f, -186f, 90f);
            b.Turret(CityTurretType.AntiAir, MAZAR_X - 60f, MAZAR_Z + 30f, 0f);
            b.Turret(CityTurretType.AntiTank, MAZAR_X - 20f, MAZAR_Z - 62f, 180f);
            b.Turret(CityTurretType.MachineGun, MAZAR_X + 22f, MAZAR_Z - 40f, 180f);
            b.Turret(CityTurretType.MachineGun, FRERE_X - 34f, FRERE_Z + 22f, 0f);
            b.Turret(CityTurretType.AntiTank, 226f, -192f, 180f);
            b.Turret(CityTurretType.AntiAir, MOHATTA_X - 58f, MOHATTA_Z - 6f, 0f);
            b.Turret(CityTurretType.AntiTank, -186f, -120f, 0f);
            b.Turret(CityTurretType.MachineGun, TOOBA_X - 36f, TOOBA_Z + 24f, 300f);

            b.Avenue(jinnah, CityTree.DatePalm, 18f, 3f, 1f);
            b.Avenue(sea, CityTree.DatePalm, 16f, 3f, 1.1f);
            b.Avenue(victoria, CityTree.Round, 19f, 3f, 0.9f);
            foreach (var spot in new[] { new V3(-180f, n - 3f, 90f), new V3(100f, n + 3f, 270f), new V3(-81f, 300f, 0f), new V3(200f, 260f, 90f), new V3(-60f, s + 3f, 90f), new V3(220f, s - 3f, 270f), new V3(281f, 140f, 180f), new V3(-173f, -226f, 0f) })
                Truck(b, spot.X, spot.Y, spot.Z);
            for (int i = 0; i < 18; i++)
            {
                float x = b.Random.Pick(61f, 157f, 3f), z = b.Random.Range(-50f, 90f);
                if (b.IsClear(x, z, 3f, 6f, 0f))
                    Mumbai.Rickshaw(b, x, z, 0f);
            }
            b.Life(grass, CityTree.Round, 0.2f, new[] { 0xF2B92E, 0xF0EDE4, 0xB9BEC2, 0x26282B, 0xF0EDE4, 0x3E6FC4 }, b.Planter, b.FoodCart, b.FoodCart, b.Kiosk);
            b.Scatter(14, 110f, -200f, 120f, 9f, (x, z) => Cairo.Camel(b, x, z, b.Random.Range(0f, 360f)), (x, z) => Shore(x, z) > -14f && Shore(x, z) < 8f && x > -30f);
            b.Scatter(110, MAZAR_X, MAZAR_Z, 116f, 7f, (x, z) => b.Tree(b.Random.Pick(CityTree.DatePalm, CityTree.Round, CityTree.Flame), x, z, 1f), (x, z) => InMazar(x, z) && !In(x, z, MAZAR_X, MAZAR_Z, 44f, 40f) && Math.Abs(x - MAZAR_X) > 13f && Math.Abs(z - MAZAR_Z) > 12f);
            b.Scatter(30, FRERE_X, FRERE_Z, 58f, 7f, (x, z) => b.Tree(b.Random.Pick(CityTree.Banyan, CityTree.Round, CityTree.DatePalm), x, z, 1f), (x, z) => In(x, z, FRERE_X, FRERE_Z, 47f, 31f) && z < FRERE_Z + 18f);

            b.Map.Radius = 326f;
            b.Map.Sky = new CitySky { Sun = 0xFFE6BC, SunPitch = 46f, SunYaw = 40f, Sky = 0x86B4D0, Fog = 0xE6DEC8, FogDensity = 0.0013f };
            b.Map.Eye = new V3(-26f, 32f, 108f);
            b.Map.Target = new V3(MAZAR_X, 27f, MAZAR_Z);
            return b.Finish();
        }

        /// <summary>
        /// The tomb: a cube of white marble whose walls lean in, with a tall pointed arch on each side and a round dome
        /// </summary>
        private static void Mazar(CityBuilder b)
        {
            int marble = b.Stone(0xF6F4EC), copper = b.Paint(0xC9B48A), floor = b.Paving(0xEDE8DA);
            b.Landmark(MAZAR_X, MAZAR_Z, 0f, 64f, 56f, () =>
            {
                for (int i = 0; i < 3; i++)
                    b.Box(0f, i == 0 ? -2f : i * 1.1f, 0f, 58f - i * 8f, i == 0 ? 3.1f : 1.1f, 50f - i * 8f, floor);
                for (int side = 0; side < 4; side++)
                    for (int i = 0; i < 3; i++)
                    {
                        int step = i;
                        b.At(0f, 0f, 0f, side * 90f, () => b.Ramp(0f, step == 0 ? -0.1f : step * 1.1f, -((side % 2 == 0 ? 25f : 29f) - step * 4f) - 1.3f, 11f, step == 0 ? 1.2f : 1.1f, 2.6f, floor));
                    }
                // Four corners and the tops of the arches. One can walk through in both directions.
                const float HIGH = 21f, LEAN = 0.075f;
                for (int side = 0; side < 4; side++)
                    b.At(0f, 3.3f, 0f, side * 90f, () =>
                    {
                        foreach (float x in new[] { -1f, 1f })
                            b.Taper(x * 8.9f, 0f, -11f, 8.2f, 4f, HIGH, 7.4f, 3.6f, marble, -1, 0f, true, x * (-HIGH * LEAN + 0.4f), HIGH * LEAN);
                        // The pointed arch: slices that come closer to each other
                        for (int i = 0; i < 9; i++)
                        {
                            float y = 9.4f + i * 0.9f, t = (i + 0.5f) / 9f, open = 4.9f * (float)Math.Sqrt(1f - Math.Pow(t, 1.7)), wide = 5.6f - open;
                            foreach (float x in new[] { -1f, 1f })
                                b.Box(x * (open + wide / 2f), y, -11f + y * LEAN, wide, 0.92f, 3.6f, marble, -1, 0f, false);
                        }
                        b.Box(0f, 17.4f, -11f + 18f * LEAN, 10.8f, 3.6f, 3.6f, marble);
                        // A frame around the arch
                        V3 old = new V3(-4.9f, 0f, -13.1f);
                        for (int i = 0; i <= 20; i++)
                        {
                            float t = i / 20f, y = t < 0.5f ? 9.4f * t * 2f : 9.4f + 8.2f * (1f - (1f - (t - 0.5f) * 2f));
                            float open = y <= 9.4f ? 4.9f : 4.9f * (float)Math.Sqrt(Math.Max(0f, 1f - Math.Pow((y - 9.4f) / 8.2f, 1.7)));
                            V3 at = new V3(-open, y, -13.1f + y * LEAN);
                            if (i > 0)
                                foreach (float x in new[] { 1f, -1f })
                                    b.Beam(new V3(old.X * x, old.Y, old.Z), new V3(at.X * x, at.Y, at.Z), 0.4f, 0.4f, copper, false);
                            old = at;
                        }
                        b.Box(0f, HIGH, -11f + HIGH * LEAN, 24f - HIGH * LEAN * 2f + 1.6f, 0.7f, 4.4f, marble, -1, 0f, false);
                    });
                b.Box(0f, 3.3f + HIGH + 0.5f, 0f, 22.6f, 0.9f, 22.6f, marble);
                b.Cylinder(0f, 25.7f, 0f, 10.4f, 1.3f, marble, 32);
                b.Dome(0f, 27f, 0f, 10.2f, 10.4f, marble, 32);
                // The grave under a large lamp
                b.Box(0f, 3.3f, 0f, 2f, 1.1f, 4f, marble);
                b.Cylinder(0f, 16f, 0f, 2.2f, 1.2f, copper, 12, false);
                b.Cylinder(0f, 14.6f, 0f, 1.4f, 1.4f, copper, 12, false);
                b.Cylinder(0f, 17.2f, 0f, 0.08f, 7.6f, copper, 6, false);
            });
            // Basins with fountains lead to it from the south.
            for (int i = 0; i < 2; i++)
            {
                float z = MAZAR_Z - 42f - i * 16f;
                foreach (float side in new[] { -1f, 1f })
                    Pool(b, MAZAR_X + side * 16f, z, 0f, 12f, 10f, marble);
            }
            Flag(b, MAZAR_X + 46f, MAZAR_Z - 50f, 90f, 30f, true, 0xF6F6F2, 0x1F6A3E, 0x1F6A3E, 0x1F6A3E);
        }

        // The hall of yellow and red stone with its steep roof and round tower
        private static void Frere(CityBuilder b)
        {
            int wall = b.Windows(0xD9BE8C, 0x4A4640), plain = b.Stone(0xD3B682), red = b.Paint(0xB5573E), slate = b.Corrugated(0x6A6460), dark = b.Paint(0x3A3632), trim = b.Stone(0xEADBB4);
            b.Landmark(FRERE_X, FRERE_Z - 2f, 0f, 48f, 26f, () =>
            {
                b.Hall(0f, -1f, 2f, 40f, 13f, 14f, wall, slate);
                b.Gable(0f, 12f, 2f, 41f, 15f, 7f, slate, plain);
                foreach (float face in new[] { -1f, 1f })
                {
                    // The gallery of pointed arches
                    b.Box(0f, 5.6f, 2f + face * 9f, 40f, 0.6f, 4f, trim);
                    for (int i = 0; i < 9; i++)
                    {
                        float x = -19f + i * 4.75f;
                        b.Box(x, -0.5f, 2f + face * 10.6f, 0.7f, 6.1f, 0.7f, plain);
                        if (i < 8)
                            foreach (float side in new[] { -1f, 1f })
                                b.Beam(new V3(x + 2.375f + side * 2.1f, 3.4f, 2f + face * 10.6f), new V3(x + 2.375f, 5.5f, 2f + face * 10.6f), 0.4f, 0.5f, red, false);
                    }
                    b.Box(0f, 11.6f, 2f + face * 7.2f, 40.6f, 0.6f, 0.6f, red, -1, 0f, false);
                }
                foreach (float x in new[] { -10f, 10f })
                {
                    b.Box(x, 11f, -4f, 6f, 5f, 3f, plain);
                    b.Gable(x, 16f, -3.4f, 4.6f, 6.4f, 4f, slate, plain, 90f);
                    b.Disc(x, 15f, -5.56f, 1.2f, dark, 12);
                }
                // The large tower with eight sides, and a small one
                b.Round(21f, -1f, -2f, 8, plain, true, 4.4f, 0f, 4.4f, 20f);
                b.Round(21f, 19f, -2f, 8, red, false, 5f, 0f, 5f, 0.8f);
                b.Round(21f, 19.8f, -2f, 8, slate, false, 4.8f, 0f, 0.1f, 13f);
                for (int i = 0; i < 8; i++)
                    b.At(21f, 0f, -2f, i * 45f, () =>
                    {
                        b.Slab(0f, 13f, -4.06f, 1.1f, 3.6f, 0.16f, dark);
                        b.Slab(0f, 6f, -4.06f, 1.1f, 3f, 0.16f, dark);
                        b.Arch(0f, 16.6f, -4.14f, 0.7f, 0.9f, 0.26f, 0.24f, red, 0f, 8, false);
                    });
                b.Round(-20.6f, -1f, -3f, 8, plain, true, 2f, 0f, 2f, 16f, 2.4f, 16f, 2.4f, 16.6f);
                b.Round(-20.6f, 15.6f, -3f, 8, slate, false, 2.3f, 0f, 0.05f, 7f);
            });
        }

        // The market with its four wings around a yard, and the clock tower in front
        private static void Empress(CityBuilder b)
        {
            int wall = b.Stone(0xD9BE8C), plain = b.Stone(0xCDAE78), trim = b.Stone(0xE9D9B0), dark = b.Paint(0x3A3632), face = b.Paint(0xF4F0E2), roof = b.RoofTiles(0xB5573E);
            b.Landmark(EMPRESS_X, EMPRESS_Z + 5f, 0f, 62f, 34f, () =>
            {
                b.Hall(0f, -1f, 2f, 58f, 9f, 24f, b.Windows(0xD9BE8C, 0x4A4640), roof);
                b.Gable(0f, 8f, 2f, 59f, 25f, 4.6f, roof, wall);
                for (int i = 0; i < 12; i++)
                    if (i < 5 || i > 6)
                    {
                        float x = -26f + i * 4.73f;
                        b.Box(x + 2.3f, -0.5f, -10.4f, 0.8f, 8.6f, 1f, trim);
                        b.Arch(x, 4.4f, -10.3f, 1.6f, 1.6f, 0.4f, 0.4f, plain, 0f, 10, false);
                        b.Slab(x, 0f, -10f, 2.6f, 4.4f, 0.12f, dark);
                    }
                // The tower, as high as fifty meters
                b.Box(0f, -1f, -11.4f, 8f, 27f, 8f, wall);
                foreach (float y in new[] { 8f, 16f, 25.4f })
                    b.Box(0f, y, -11.4f, 9f, 0.9f, 9f, trim);
                foreach (float x in new[] { -4f, 4f })
                    foreach (float z in new[] { -15.4f, -7.4f })
                    {
                        b.Box(x, -1f, z, 1.5f, 30f, 1.5f, trim, -1, 0f, false);
                        b.Taper(x, 29f, z, 1.5f, 1.5f, 3.6f, 0.05f, 0.05f, trim, -1, 0f, false);
                    }
                for (int side = 0; side < 4; side++)
                    b.At(0f, 0f, -11.4f, side * 90f, () =>
                    {
                        b.Disc(0f, 21f, -4.1f, 2.6f, dark, 20);
                        b.Disc(0f, 21f, -4.18f, 2.3f, face, 20);
                        b.Box(0f, 20.9f, -4.26f, 0.22f, 1.9f, 0.08f, dark, -1, 0f, false);
                        b.Box(0.6f, 20.8f, -4.26f, 1.3f, 0.22f, 0.08f, dark, -1, 0f, false);
                        foreach (float x in new[] { -1.3f, 1.3f })
                        {
                            b.Slab(x, 10f, -4f, 1.1f, 4f, 0.12f, dark);
                            b.Arch(x, 14f, -4.1f, 0.7f, 0.8f, 0.26f, 0.24f, trim, 0f, 8, false);
                        }
                    });
                b.Arch(0f, 4f, -15.5f, 2.2f, 2.2f, 0.5f, 0.4f, trim, 0f, 10, false);
                b.Slab(0f, 0f, -15.4f, 3.4f, 4f, 0.12f, dark);
                b.Box(0f, 26.3f, -11.4f, 5.4f, 3.4f, 5.4f, wall);
                b.Taper(0f, 29.7f, -11.4f, 6.4f, 6.4f, 6f, 0.2f, 0.2f, roof);
            });
        }

        // Three swords of white marble in the middle of the road
        private static void Swords(CityBuilder b)
        {
            int marble = b.Stone(0xF4F2EA), green = b.Grass(0x6F9A48, 0x5C843C), gold = b.Paint(0xC9A24A);
            b.OnGround(SWORDS_X, SWORDS_Z, 0f, () =>
            {
                b.Cylinder(0f, -0.5f, 0f, 7.4f, 0.9f, marble, 24);
                b.Cylinder(0f, 0.4f, 0f, 6.8f, 0.1f, green, 24, false);
                for (int i = 0; i < 3; i++)
                    b.At(0f, 0.4f, 0f, i * 120f, () =>
                    {
                        float high = i == 0 ? 23f : 19f;
                        b.Box(0f, 0f, -3.2f, 3f, 1.2f, 2.4f, marble);
                        // The blade bends like the sabers of old, with its tip up.
                        float x = 0f, wide = 1.7f;
                        for (int k = 0; k < 10; k++)
                        {
                            float t = k / 10f, next = (k + 1) / 10f, to = k == 9 ? 0.1f : 1.7f * (1f - next * next * 0.5f), shift = 1.5f * (next * next - t * t);
                            b.Taper(x, 1.2f + high * t, -3.2f, wide, 0.7f, high / 10f + 0.01f, to, k == 9 ? 0.1f : 0.6f, marble, -1, 0f, true, shift);
                            x += shift;
                            wide = to;
                        }
                        b.Box(0f, 3.6f, -3.2f, 3.4f, 0.5f, 1f, gold, -1, 0f, false);
                    });
            });
            b.ReserveCircle(SWORDS_X, SWORDS_Z, 7.6f);
        }

        // The pink palace with its many small domes
        private static void Palace(CityBuilder b)
        {
            int wall = b.Windows(0xD9A48A, 0x4A4640), plain = b.Stone(0xCD947A), trim = b.Stone(0xEAC9AE), dark = b.Paint(0x3A3632), roof = b.Concrete(0xD3B59A);
            b.Landmark(MOHATTA_X, MOHATTA_Z, 180f, 40f, 30f, () =>
            {
                b.Box(0f, -1f, 0f, 38f, 1.8f, 27f, trim);
                b.Ramp(0f, -0.1f, -14.6f, 9f, 0.9f, 2.4f, trim);
                b.Hall(0f, 0.8f, 1f, 32f, 11f, 20f, wall, roof);
                b.Box(0f, 11.8f, 1f, 33.4f, 0.8f, 21.4f, trim, roof);
                void Cap(float x, float y, float z, float size)
                {
                    for (int i = 0; i < 6; i++)
                        b.Cylinder(x + CityMath.Sin(i * 60f) * size * 0.8f, y, z + CityMath.Cos(i * 60f) * size * 0.8f, size * 0.1f, size * 1.2f, trim, 6, false);
                    b.Cylinder(x, y + size * 1.2f, z, size * 1.25f, 0.24f, trim, 12, false);
                    b.Onion(x, y + size * 1.3f, z, size * 0.9f, plain, trim);
                }
                foreach (float x in new[] { -1f, 1f })
                    foreach (float z in new[] { -9f, 11f })
                    {
                        b.Round(x * 16f, -1f, z, 8, plain, true, 2.7f, 0f, 2.7f, 14.4f, 3.3f, 14.4f, 3.3f, 15f);
                        Cap(x * 16f, 14f, z, 2.4f);
                        for (int i = 0; i < 8; i++)
                            foreach (float y in new[] { 3f, 8.6f })
                                b.At(x * 16f, 0f, z, i * 45f, () => b.Slab(0f, y, -2.5f, 0.9f, 2.6f, 0.14f, dark));
                    }
                b.Cylinder(0f, 12.6f, 1f, 5f, 3.4f, plain, 16);
                for (int i = 0; i < 12; i++)
                    b.At(0f, 12.6f, 1f, i * 30f, () => b.Slab(0f, 0.6f, -5f, 1f, 2f, 0.14f, dark));
                b.Cylinder(0f, 16f, 1f, 5.6f, 0.5f, trim, 16, false);
                b.Onion(0f, 16.4f, 1f, 4.9f, plain, trim);
                foreach (float x in new[] { -8.6f, 8.6f })
                    Cap(x, 12.6f, -6f, 1.7f);
                // The porch with its arches
                b.Box(0f, 7.2f, -11.4f, 15f, 1f, 5f, trim);
                for (int i = 0; i < 4; i++)
                    b.Box(-6.6f + i * 4.4f, 0.8f, -13.2f, 0.8f, 6.4f, 0.8f, plain);
                for (int i = 0; i < 3; i++)
                    b.Arch(-4.4f + i * 4.4f, 5f, -13.2f, 1.9f, 1.9f, 0.4f, 0.5f, plain, 0f, 10, false);
            });
        }

        // The mosque under one low, wide dome without any pillar, and a single minaret
        private static void Tooba(CityBuilder b)
        {
            int marble = b.Stone(0xF4F2EA), pale = b.Paint(0xF6F5EE), floor = b.Paving(0xEDE8DA), dark = b.Paint(0x3A4A50);
            b.Landmark(TOOBA_X + 4f, TOOBA_Z + 2f, 180f, 60f, 54f, () =>
            {
                b.Box(0f, -1f, 0f, 58f, 1.9f, 52f, floor);
                for (int side = 0; side < 4; side++)
                    b.At(0f, 0f, 0f, side * 90f, () => b.Ramp(0f, -0.1f, -(side % 2 == 0 ? 26f : 29f) - 1.2f, 12f, 1f, 2.4f, floor));
                // The wall around the hall is open on many sides.
                for (int i = 0; i < 24; i++)
                    b.At(0f, 0.9f, 0f, i * 15f, () =>
                    {
                        b.Box(0f, 0f, -21f, 1.2f, 5.4f, 1.6f, marble);
                        b.Box(0f, 4.6f, -21.6f, 5.9f, 1.2f, 2.8f, marble, -1, 0f, false);
                        if (i % 3 != 0)
                            b.Box(2.76f, 0f, -20.6f, 4.3f, 4.6f, 0.4f, pale);
                    });
                b.Round(0f, 6.4f, 0f, 40, pale, true, 23f, 0f, 22.4f, 0.6f, 20.4f, 3.2f, 17f, 5.8f, 12.4f, 8f, 6.6f, 9.3f, 0.1f, 9.8f);
                b.Cylinder(0f, 6.3f, 0f, 22.9f, 0.1f, pale, 40, false);
                b.Cylinder(0f, 16f, 0f, 0.3f, 3f, b.Paint(0xC9A24A), 6, false);
                b.Cylinder(25f, 0.9f, 20f, 1.5f, 40f, marble, 12);
                b.Cylinder(25f, 31f, 20f, 2.4f, 1f, pale, 12, false);
                b.Round(25f, 40.9f, 20f, 12, pale, false, 1.5f, 0f, 0.05f, 8f);
                for (int i = 0; i < 5; i++)
                    b.Slab(25f, 5f + i * 6f, 18.5f, 0.7f, 2.4f, 0.14f, dark);
            });
        }

        // The shrine on its hill at the sea, with a green dome and stripes of blue and white
        private static void Shrine(CityBuilder b)
        {
            int blue = b.Paint(0x3E8FB8), pale = b.Paint(0xF4F0E2), green = b.Paint(0x2F8A4E), gold = b.Paint(0xE0AE2E), dark = b.Paint(0x35484E), stone = b.Stone(0xE0D2B4);
            b.Landmark(SHRINE_X, SHRINE_Z, 0f, 26f, 26f, () =>
            {
                b.Box(0f, -1f, 0f, 24f, 2f, 24f, stone);
                for (int side = 0; side < 4; side++)
                    b.At(0f, 0f, 0f, side * 90f, () => b.Ramp(0f, -0.1f, -13f, 7f, 1.1f, 2.4f, stone));
                for (int i = 0; i < 8; i++)
                    b.Box(0f, 1f + i, 0f, 14f, 1f, 14f, i % 2 == 0 ? blue : pale);
                b.Box(0f, 9f, 0f, 15f, 0.7f, 15f, pale);
                b.Cylinder(0f, 9.7f, 0f, 5.6f, 2.4f, pale, 18);
                b.Dome(0f, 12.1f, 0f, 5.5f, 6.4f, green, 20);
                b.Cylinder(0f, 18.3f, 0f, 0.16f, 2f, gold, 6, false);
                foreach (float x in new[] { -1f, 1f })
                    foreach (float z in new[] { -1f, 1f })
                    {
                        b.Cylinder(x * 7f, 1f, z * 7f, 0.9f, 12f, pale, 10);
                        b.Dome(x * 7f, 13f, z * 7f, 1.1f, 1.6f, green, 10, false);
                    }
                for (int side = 0; side < 4; side++)
                    b.At(0f, 1f, 0f, side * 90f, () =>
                    {
                        b.Slab(0f, 0f, -7f, 3f, 4.4f, 0.16f, dark);
                        b.Arch(0f, 4.4f, -7.1f, 1.7f, 2f, 0.5f, 0.3f, gold, 0f, 10, false);
                    });
            });
            foreach (float side in new[] { -1f, 1f })
                for (int i = 0; i < 4; i++)
                    b.OnGround(SHRINE_X + side * 20f, SHRINE_Z - 12f + i * 8f, 0f, () =>
                    {
                        b.Cylinder(0f, 0f, 0f, 0.08f, 7f, dark, 6);
                        b.Box(side * 0.9f, 5.6f, 0f, 1.7f, 1.1f, 0.06f, i % 2 == 0 ? green : b.Paint(0xC9302E), -1, 0f, false);
                    });
        }

        // The slim old clock tower where the port meets the city
        private static void Clock(CityBuilder b)
        {
            int wall = b.Stone(0xD3B682), trim = b.Stone(0xE9D9B0), dark = b.Paint(0x3A3632), face = b.Paint(0xF4F0E2);
            b.OnGround(-184f, 62f, 90f, () =>
            {
                b.Box(0f, -0.6f, 0f, 9f, 1f, 9f, trim);
                foreach (float x in new[] { -2.6f, 2.6f })
                    foreach (float z in new[] { -2.6f, 2.6f })
                    {
                        b.Box(x, 0.4f, z, 1.8f, 7f, 1.8f, wall);
                        b.Box(x * 1.2f, 7f, z * 1.2f, 1f, 22f, 1f, trim, -1, 0f, false);
                        b.Taper(x * 1.2f, 29f, z * 1.2f, 1f, 1f, 3f, 0.05f, 0.05f, trim, -1, 0f, false);
                    }
                b.Box(0f, 7.4f, 0f, 6.6f, 20f, 6.6f, wall);
                foreach (float y in new[] { 7f, 17f, 26.6f })
                    b.Box(0f, y, 0f, 7.6f, 0.8f, 7.6f, trim);
                b.Taper(0f, 27.4f, 0f, 6f, 6f, 9f, 0.1f, 0.1f, wall);
                for (int side = 0; side < 4; side++)
                    b.At(0f, 0f, 0f, side * 90f, () =>
                    {
                        b.Arch(0f, 4.6f, -3.3f, 1.7f, 2.2f, 0.4f, 0.6f, trim, 0f, 10, false);
                        foreach (float x in new[] { -1.2f, 1.2f })
                            b.Slab(x, 10f, -3.3f, 1f, 5f, 0.12f, dark);
                        b.Disc(0f, 21.6f, -3.4f, 2.2f, dark, 18);
                        b.Disc(0f, 21.6f, -3.48f, 1.95f, face, 18);
                        b.Box(0f, 21.5f, -3.56f, 0.2f, 1.6f, 0.08f, dark, -1, 0f, false);
                        b.Box(0.5f, 21.4f, -3.56f, 1.1f, 0.2f, 0.08f, dark, -1, 0f, false);
                    });
            });
            b.Reserve(-184f, 62f, 9f, 9f);
        }

        // The round tower of the bank, once the highest of the country
        private static void Plaza(CityBuilder b)
        {
            int ring = b.Paint(0xE9E0C9), glass = b.Paint(0x4A5A60), flat = b.Concrete(0xC4B594), hall = b.Windows(0xE3D6B8, 0x4A5A60);
            b.Landmark(-142f, 72f, 90f, 24f, 24f, () =>
            {
                b.Hall(0f, -1f, 0f, 22f, 9f, 22f, hall, flat);
                b.Cylinder(0f, 8f, 0f, 9f, 74f, glass, 28);
                for (int i = 0; i < 22; i++)
                    b.Cylinder(0f, 8f + i * 3.4f, 0f, 9.3f, 1.3f, ring, 28, false);
                for (int i = 0; i < 28; i++)
                    b.Box(CityMath.Sin(i * 360f / 28f) * 9.35f, 8f, CityMath.Cos(i * 360f / 28f) * 9.35f, 0.4f, 74f, 0.4f, ring, -1, i * 360f / 28f, false);
                b.Cylinder(0f, 82f, 0f, 9.8f, 1.6f, ring, 28);
                b.Cylinder(0f, 83.6f, 0f, 5f, 4f, glass, 20);
                b.Cylinder(0f, 87.6f, 0f, 5.4f, 0.8f, ring, 20);
            });
        }

        /// <summary>
        /// A truck painted all over, with a crown of wood above the cabin
        /// </summary>
        private static void Truck(CityBuilder b, float x, float z, float yaw)
        {
            if (!b.IsClear(x, z, 3.4f, 10f, yaw))
                return;
            int first = b.Paint(b.Random.Pick(0xC9302E, 0x2F6FC4, 0x2F8A5A, 0xE98A2E)), second = b.Paint(b.Random.Pick(0xF2C92E, 0xF4F2EA)), third = b.Paint(b.Random.Pick(0x4FC0D8, 0xE85A9A)), dark = b.Paint(0x26282B), glass = b.Paint(0x4A5A66), chrome = b.Paint(0xC9D0D4);
            b.AlongGround(x, z, yaw, () =>
            {
                b.Box(0f, 0.6f, 1.4f, 2.4f, 0.4f, 6.4f, dark);
                b.Box(0f, 1f, 1.4f, 2.5f, 2.2f, 6.2f, first);
                foreach (float side in new[] { -1f, 1f })
                {
                    for (int i = 0; i < 6; i++)
                    {
                        b.Box(side * 1.27f, 1.2f, -1.1f + i * 1f, 0.06f, 1.7f, 0.74f, i % 2 == 0 ? second : third, -1, 0f, false);
                        b.Box(side * 1.31f, 1.8f, -1.1f + i * 1f, 0.05f, 0.5f, 0.4f, first, -1, 0f, false);
                    }
                    b.Box(side * 1.28f, 3f, 1.4f, 0.1f, 0.3f, 6.2f, second, -1, 0f, false);
                    foreach (float end in new[] { -3f, 2.4f, 3.7f })
                        b.Box(side * 1f, -0.05f, end, 0.4f, 1.1f, 1.1f, dark, -1, 0f, false);
                    b.Box(side * 1.2f, 1.9f, -2.9f, 0.06f, 0.9f, 1f, glass, -1, 0f, false);
                }
                b.Box(0f, 0.6f, -3.1f, 2.4f, 2.5f, 2f, first);
                b.Box(0f, 1.9f, -4.12f, 2.1f, 0.9f, 0.08f, glass, -1, 0f, false);
                b.Box(0f, 1f, -4.14f, 2f, 0.6f, 0.08f, chrome, -1, 0f, false);
                b.Box(0f, 0.5f, -4.3f, 2.5f, 0.4f, 0.3f, second, -1, 0f, false);
                // The crown leans out over the cabin.
                b.Taper(0f, 3.1f, -3f, 2.5f, 1.8f, 1.5f, 2.8f, 2.2f, second, -1, 0f, true, 0f, -0.5f);
                b.Taper(0f, 3.3f, -4.0f, 2f, 0.1f, 1f, 2.2f, 0.1f, third, -1, 0f, false, 0f, -0.5f);
                b.Box(0f, 4.6f, -3.6f, 1.2f, 0.5f, 0.3f, first, -1, 0f, false);
                for (int i = 0; i < 9; i++)
                    b.Box(-1f + i * 0.25f, 0.15f, -4.36f, 0.05f, 0.4f, 0.05f, chrome, -1, 0f, false);
            });
            b.MarkProp(x, z, 2.8f, 9f, yaw);
        }
    }
}

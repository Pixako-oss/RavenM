using System;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Lagos around its lagoon: the island with its towers and markets in the south, the mainland in the northwest, the village on stilts and the very long bridge over the water.
    /// </summary>
    public static class Lagos
    {
        private const float ISLAND = -62f, MAINLAND = 24f, LAGOON = -36f;

        public static CityMap Build()
        {
            var b = new CityBuilder("lagos", "Lagos", 1861);
            b.Grows(CityTree.Round, CityTree.Banyan, CityTree.Flame, CityTree.Round);
            b.Meadow = new CityMeadow { Height = 0.42f, Plants = new[] { CityTree.Fern, CityTree.Banana, CityTree.Bush, CityTree.Fern }, Planted = 1.1f, Flowers = new[] { 0xE0567A, 0xF0EBDF, 0xE9A02E } };
            int stone = b.Stone(0xC4B69C), paving = b.Paving(0xC2AE8E), sandy = b.Dirt(0xC9A676, 0xB28E60), grass = b.Grass(0x6F9A42, 0x598238), asphalt = b.Asphalt, white = b.Paint(0xF0EBDF), pale = b.Paint(0xE0D6C0), bed = b.Dirt(0x6E6348, 0x5B513A), concrete = b.Concrete(0xC4BBA8);
            float To(float x, float z, float ax, float az, float cx, float cz) => CityMath.DistanceToLine(x, z, ax, az, cx, cz, out _);
            float Hub(float x, float z, float hx, float hz) => 25f - (float)Math.Sqrt((x - hx) * (x - hx) + (z - hz) * (z - hz));
            float Village(float x, float z) => 19f - To(x, z, LAGOON - 20f, 150f, 60f, 142f);
            // Positive on land
            float Shore(float x, float z)
            {
                float land = Math.Max(ISLAND - z, Math.Min(z - MAINLAND, LAGOON - x + 8f * CityMath.Sin(z * 2.2f)));
                land = Math.Max(land, Math.Max(Village(x, z), z - 282f));
                return Math.Max(land, Math.Max(Hub(x, z, 216f, 40f), Hub(x, z, 176f, 176f)));
            }
            b.Landscape((x, z) =>
            {
                float land = CityMath.Lerp(5f, 3.2f, CityMath.Smooth(-3f, 6f, Village(x, z)) * CityMath.Smooth(LAGOON - 12f, LAGOON + 26f, x));
                return CityMath.Lerp(-5f, land, CityMath.Smooth(-2f, 1.5f, Shore(x, z)));
            }, paving);
            b.Cover(bed, (x, z, h) => h < 1f);
            b.Cover(sandy, (x, z, h) => h > 1f && Village(x, z) > -4f || x < -60f && z > 196f && h > 1f || z < -262f);
            b.Cover(grass, (x, z, h) => x < -262f && z > 60f && z < 170f || z > 300f && x > 0f);
            b.NoHouses = (x, z) => Shore(x, z) < 9f || Village(x, z) > -8f || x > LAGOON && z > MAINLAND || x < -196f && z > 60f && z < 166f || x > -46f && x < 46f && z > -214f && z < -150f;

            string[] signs = { "SUYA", "JOLLOF", "PHONES", "FASHION", "HOTEL", "BUKA", "MUSIC", "BARBER", "FABRICS", "PHARMACY", "AUTO", "NOLLYWOOD" };
            int[] shops = { b.Shops(0x3F7D4C, 0xE9C23C), b.Shops(0xB5422E, 0xF0EBDF), b.Shops(0x2F6B9A, 0xE0A02E), b.Shops(0xC9B48C, 0x7A3A2E) };
            int[] roofs = { b.Corrugated(0xA8684A), b.Corrugated(0x9A9C98), b.Corrugated(0x7F5540) };
            var low = new CityStyle
            {
                Walls = new[] { b.Plaster(0xE9CF94), b.Plaster(0xF0E6CC), b.Plaster(0xD98C5C), b.Plaster(0x9CC4B4), b.Plaster(0xE0A878), b.Plaster(0xD9C4A0) }, Shops = shops, Signs = signs, Roof = CityRoof.Hip, Roofs = roofs, Trim = white,
                Accents = new[] { b.Paint(0x3F7D4C), b.Paint(0x6B4630), b.Paint(0x2F6B9A) }, Inside = b.Plaster(0xEDE3CC), Window = CityWindow.Shutters, MinFloors = 1, MaxFloors = 4, MinWidth = 12f, MaxWidth = 18f, Sidewalk = 4f, Behind = 0.9f, Alleys = 0.3f, Coolers = 0.4f, Tanks = 0.3f, Tables = 0.4f,
            };
            var block = new CityStyle
            {
                Walls = new[] { b.Plaster(0xE0D2B0), b.Windows(0xD3C4A4), b.Plaster(0xC99C74), b.Windows(0xBFB8A4) }, Shops = shops, Signs = signs, Roofs = new[] { b.Concrete(0xB9AE98) }, Trim = pale,
                Accents = new[] { b.Paint(0xE0D6C0), b.Paint(0x3F7D4C) }, Inside = b.Plaster(0xEDE3CC), Window = CityWindow.Balconies, MinFloors = 4, MaxFloors = 9, MinWidth = 13f, MaxWidth = 19f, Coolers = 0.6f, Tanks = 0.4f, Banners = 0.4f, Behind = 0.8f,
            };
            var tower = new CityStyle
            {
                Walls = new[] { b.Glass(0x6F98A0), b.Glass(0x8FAAA0), b.Windows(0xD9CDB0), b.Glass(0x54707A) }, Signs = signs, Roofs = new[] { b.Concrete(0xB9AE98) }, Trim = pale, Inside = b.Plaster(0xE6E0D0), Window = CityWindow.Lines, MinFloors = 9, MaxFloors = 20, MinWidth = 15f, MaxWidth = 20f,
            };
            low.Others = new[] { block };
            low.Mix = 0.2f;
            block.Others = new[] { low, tower };
            block.Mix = 0.5f;
            b.Horizon(sandy, low, 0.03f);
            b.NoDistantHouses = (x, z) => x > LAGOON && z > ISLAND && z < 282f || z < -380f;

            CityRoad Way(float width, CityStyle style, params float[] spots) => b.Road(width, style, asphalt, paving, spots);
            // The island
            var marina = Way(14f, block, -330f, -84f, -268f, -84f, -170f, -86f, 0f, -82f, 120f, -84f, 210f, -84f, 320f, -86f);
            var broad = Way(13f, block, -330f, -142f, -170f, -140f, 0f, -138f, 124f, -140f, 216f, -142f, 320f, -140f);
            Way(13f, block, -320f, -220f, -176f, -218f, 0f, -224f, 128f, -222f, 222f, -220f, 320f, -218f);
            Way(13f, low, -250f, -290f, -180f, -286f, 0f, -290f, 130f, -288f, 250f, -286f);
            foreach (float x in new[] { -268f, -170f, -84f, 56f, 122f, 214f })
                Way(12f, block, x, -84f, x, -140f, x + 3f, -221f, x + 2f, -288f);
            // The mainland
            Way(14f, low, -170f, 44f, -172f, 110f, -168f, 180f, -172f, 250f, -170f, 320f);
            Way(14f, low, -268f, 44f, -170f, 44f, -96f, 46f, -66f, 46f);
            Way(13f, low, -268f, 44f, -330f, 50f);
            var western = Way(13f, low, -170f, 110f, -100f, 112f, -62f, 110f);
            Way(13f, low, -330f, 184f, -240f, 180f, -168f, 180f, -98f, 184f, -72f, 186f);
            Way(13f, low, -320f, 250f, -172f, 250f, -96f, 252f, -64f, 252f);
            Way(12f, low, -96f, 46f, -100f, 112f, -98f, 184f, -96f, 252f, -98f, 320f);
            Way(12f, low, -240f, 180f, -244f, 250f, -246f, 320f);
            Way(12f, low, -96f, 320f, -20f, 306f, 50f, 300f);
            b.Road(9f, null, sandy, -1, -100f, 148f, -40f, 150f, 52f, 142f);

            foreach (float x in new[] { -268f, -170f })
                b.Bridge(x, -84f, x, 44f, 14f, 3f, concrete, white);
            // The long bridge over the lagoon stands on two round islands.
            b.Road(14f, null, asphalt, paving, 215.7f, 22f, 216f, 40f, 210.9f, 57.3f);
            b.Road(14f, null, asphalt, paving, 181.1f, 158.7f, 176f, 176f, 163.2f, 188.6f);
            b.Bridge(214f, -84f, 215.7f, 22f, 14f, 1.6f, concrete, white);
            b.Bridge(210.9f, 57.3f, 181.1f, 158.7f, 14f, 1.6f, concrete, white);
            b.Bridge(163.2f, 188.6f, 50f, 300f, 14f, 1.6f, concrete, white);
            b.CoastRamp(-120f, -70f, -120f, -46f, stone);
            b.CoastRamp(150f, -70f, 150f, -46f, stone);
            b.CoastRamp(-220f, 32f, -220f, 8f, stone);
            b.CoastRamp(270f, -70f, 270f, -46f, stone, CityVehicleType.AttackBoat);
            b.CoastRamp(-52f, 222f, -28f, 222f, stone);
            b.Quay(stone, 4f, -384f, ISLAND + 1f, 384f, ISLAND + 1f);
            b.Quay(stone, 4f, LAGOON - 4f, MAINLAND - 1f, -384f, MAINLAND - 1f);

            int theater = b.Point("National Theatre", -216f, 96f, 0, 13f);
            int yaba = b.Point("Yaba", -134f, 218f, -1, 12f);
            int village = b.Point("Makoko", 26f, 144f, -1, 11f, 18f, 80f);
            int ebute = b.Point("Ebute Metta", -76f, 76f, -1, 12f);
            int idumota = b.Point("Idumota", -126f, -112f, -1, 12f);
            int square = b.Point("Independence Square", 0f, -184f, -1, 14f);
            int balogun = b.Point("Balogun Market", -222f, -180f, -1, 12f);
            int marinaPoint = b.Point("Marina", 90f, -112f, -1, 11f);
            int victoria = b.Point("Victoria Island", 262f, -113f, 1, 12f, 18f, 85f);
            int bridge = b.Point("Third Mainland Bridge", 176f, 176f, -1, 9f, 18f, 90f);
            b.Link(theater, yaba, theater, ebute, theater, balogun, yaba, village, ebute, village, ebute, idumota, idumota, balogun, idumota, square, balogun, square, square, marinaPoint, idumota, marinaPoint, marinaPoint, victoria, square, victoria, yaba, bridge, bridge, victoria);
            b.LinkByWater(village, marinaPoint, village, bridge, ebute, idumota);

            Theater(b, -256f, 108f, white);
            Arch(b, 0f, -204f, white);
            b.Mosque(-28f, -112f, 180f, 22f, b.Plaster(0xF0E6CC), b.Paint(0x3F8A64), 2, 30f);
            b.Skyscraper(24f, -112f, 22f, 22f, 92f, b.Windows(0xD9CDB0), white, 2);
            b.Skyscraper(168f, -112f, 22f, 22f, 76f, b.Glass(0x6F98A0), white, 1);
            b.Skyscraper(166f, -182f, 24f, 20f, 104f, b.Glass(0x54707A), white, 3, 18f);
            b.Market(-222f, -204f, 0f, 2, 5, 0xE9C23C, 0xB5422E, 0x3F7D4C, 0x2F6B9A, 0xC95F8A);
            b.Market(-126f, -124f, 0f, 1, 5, 0xE9C23C, 0xB5422E, 0x3F7D4C, 0x2F6B9A, 0xC95F8A);
            b.Market(-134f, 234f, 0f, 1, 5, 0xE9C23C, 0xB5422E, 0x3F7D4C, 0x2F6B9A);
            Stilts(b);
            // Yellow buses with black lines wait everywhere.
            foreach (var spot in new[] { new V3(-94f, 20f, 86f), new V3(-60f, 180f, -140f), new V3(-170f, 0f, 74f), new V3(40f, 90f, -140f), new V3(-170f, 180f, 214f), new V3(80f, 270f, -222f), new V3(-20f, 90f, -82f) })
            {
                b.Bus(spot.X, spot.Z, spot.Y, 0xE9B52E);
            }
            b.Ship(90f, -28f, 90f, 74f, 0x8A3A2B, true);
            foreach (var spot in new[] { new V3(110f, 20f, 30f), new V3(-90f, -10f, 200f), new V3(280f, 120f, 80f), new V3(120f, 230f, 320f) })
                b.SailBoat(spot.X, spot.Y, spot.Z, 0xD9A05C);

            b.Vehicles(theater, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(victoria, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(square, CityVehicleType.Tank);
            b.Vehicles(yaba, CityVehicleType.Apc);
            b.Vehicles(idumota, CityVehicleType.Apc);
            b.Vehicles(balogun, CityVehicleType.Jeep);
            b.Vehicles(marinaPoint, CityVehicleType.ArmedJeep);
            b.Vehicles(ebute, CityVehicleType.Quad);
            b.Turret(CityTurretType.MachineGun, 176f, 184f, 300f);
            b.Turret(CityTurretType.MachineGun, 48f, 148f, 90f);
            b.Turret(CityTurretType.AntiTank, -200f, 84f, 180f);
            b.Turret(CityTurretType.AntiTank, 246f, -124f, 270f);
            b.Turret(CityTurretType.MachineGun, 12f, -172f, 0f);

            b.Avenue(marina, CityTree.Palm, 18f, 3f, 1.1f);
            b.Avenue(broad, CityTree.Round, 26f, 3f, 0.9f);
            b.Avenue(western, CityTree.Palm, 18f, 3f, 1f);
            b.Life(grass, CityTree.Palm, 0.2f, new[] { 0xE9B52E, 0xE9B52E, 0xF0EBDF, 0xB5422E, 0x26282B, 0x6F7F86 }, b.FoodCart, b.FoodCart, b.Kiosk);
            b.Scatter(60, -290f, 115f, 60f, 6f, (x, z) => b.Tree(b.Random.Chance(0.5f) ? CityTree.Palm : CityTree.Round, x, z, 1.2f), (x, z) => x < -264f && z > 62f && z < 168f);

            b.Map.Radius = 318f;
            b.Map.Sky = new CitySky { Sun = 0xFFE4B4, SunPitch = 46f, SunYaw = 40f, Sky = 0x9AB0BC, Equator = 0xC4B49C, Fog = 0xD9CDB4, FogDensity = 0.0014f };
            b.Map.Eye = new V3(-6f, 17f, 96f);
            b.Map.Target = new V3(70f, 5f, 160f);
            return b.Finish();
        }

        /// <summary>
        /// The theater that looks like the cap of a soldier
        /// </summary>
        private static void Theater(CityBuilder b, float x, float z, int white)
        {
            int concrete = b.Concrete(0xD3C8B0), pane = b.Glass(0x6F98A0), crest = b.Paint(0x3F7D4C);
            b.Landmark(x, z, 270f, 58f, 50f, () =>
            {
                const int SIDES = 32;
                V3 On(float a, float r, float y) => new V3(CityMath.Sin(a) * r * 1.16f, y, CityMath.Cos(a) * r);
                float Rim(float a) => 17f + 7f * CityMath.Cos(a * 2f);
                b.Round(0f, -1f, 0f, 24, concrete, true, 21f, 0f, 21f, 9f);
                for (int i = 0; i < SIDES; i++)
                {
                    float a = 360f * i / SIDES, c = 360f * (i + 1) / SIDES;
                    // The wall leans out, and the edge of the roof goes up and down.
                    b.Panel(On(c, 21.3f, 0f), On(a, 21.3f, 0f), On(a, 21.3f, 7f), On(c, 21.3f, 7f), pane);
                    b.Panel(On(c, 21.6f, 7f), On(a, 21.6f, 7f), On(a, 24f, Rim(a)), On(c, 24f, Rim(c)), concrete);
                    b.Panel(On(a, 24f, Rim(a)), On(c, 24f, Rim(c)), On(c, 21.6f, 7f), On(a, 21.6f, 7f), concrete);
                    b.Panel(On(c, 24f, Rim(c)), On(a, 24f, Rim(a)), new V3(0f, 15f, 0f), new V3(0f, 15f, 0f), white);
                    b.Panel(new V3(0f, 15f, 0f), new V3(0f, 15f, 0f), On(a, 24f, Rim(a)), On(c, 24f, Rim(c)), white);
                    b.Beam(On(a, 24.2f, Rim(a)), On(c, 24.2f, Rim(c)), 0.9f, 1.6f, white, false);
                    b.Beam(On(a, 21.6f, 0f), On(a, 24.1f, Rim(a) - 0.6f), 0.7f, 0.7f, white, false);
                }
                b.Box(0f, -0.5f, -21f, 13f, 5.5f, 5f, concrete);
                b.Slab(0f, 0f, -23.5f, 9f, 4f, 0.1f, pane);
                b.Box(0f, 11f, -23f, 7f, 7f, 0.6f, crest, -1, 0f, false);
                b.Disc(0f, 14.5f, -23.4f, 2.4f, b.Paint(0xE9C23C), 16);
            });
        }

        /// <summary>
        /// The gate of the square, with its four white horses
        /// </summary>
        private static void Arch(CityBuilder b, float x, float z, int white)
        {
            int red = b.Paint(0xB5422E);
            b.Landmark(x, z, 180f, 52f, 9f, () =>
            {
                foreach (float at in new[] { -24f, -8f, 8f, 24f })
                {
                    b.Box(at, -1f, 0f, 4f, 10f, 5f, white);
                    b.Box(at, 9f, 0f, 5f, 0.8f, 6f, white);
                    // A horse that jumps
                    b.Beam(new V3(at, 11.6f, 1.2f), new V3(at, 13.4f, -1.2f), 1.1f, 1.3f, white, false);
                    b.Beam(new V3(at, 13.4f, -1.2f), new V3(at, 15.2f, -1.9f), 0.7f, 0.9f, white, false);
                    b.Beam(new V3(at, 15.2f, -1.7f), new V3(at, 14.6f, -3f), 0.5f, 0.6f, white, false);
                    foreach (float side in new[] { -0.35f, 0.35f })
                    {
                        b.Beam(new V3(at + side, 11.8f, 1.2f), new V3(at + side, 9.8f, 1.6f), 0.35f, 0.35f, white, false);
                        b.Beam(new V3(at + side, 13f, -1.2f), new V3(at + side, 12.2f, -2.8f), 0.3f, 0.3f, white, false);
                    }
                }
                foreach (float at in new[] { -16f, 16f })
                    b.Box(at, 6.4f, 0f, 12f, 1.6f, 2f, red);
                b.Box(0f, 6.4f, 0f, 12f, 1.6f, 2f, red);
            });
            b.KeepClear(x - 16f, z, 9f, 14f);
            b.KeepClear(x, z, 9f, 14f);
            b.KeepClear(x + 16f, z, 9f, 14f);
        }

        /// <summary>
        /// The village in the lagoon. Its huts stand on poles, and planks lead to them.
        /// </summary>
        private static void Stilts(CityBuilder b)
        {
            int[] walls = { b.Planks(0x8A6A48), b.Planks(0xA88A5C), b.Corrugated(0x4F8A9C), b.Corrugated(0xB5603C), b.Planks(0x6F5A42), b.Corrugated(0xC9A23C) };
            int[] roofs = { b.Corrugated(0x9A8C7C), b.Corrugated(0xA8603C), b.Corrugated(0x7F8482) };
            int pole = b.Paint(0x5B4630), dark = b.Paint(0x2E2620);
            for (int lane = 0; lane < 5; lane++)
            {
                float x = -14f + lane * 17f;
                foreach (float way in new[] { -1f, 1f })
                {
                    float start = CityMath.Lerp(150f, 142f, (x + 56f) / 116f) + way * 15f, length = 44f + 8f * CityMath.Sin(lane * 77f + way * 50f);
                    b.Pier(x, start, x, start + way * length, 3f);
                    for (float along = 11f; along < length + 2f; along += 9.4f)
                    {
                        foreach (float side in new[] { -1f, 1f })
                        {
                            if (side > 0f && lane < 4 && b.Random.Chance(0.5f) || b.Random.Chance(0.15f))
                                continue;
                            float hx = x + side * 4.9f, hz = start + way * along, height = b.Random.Range(2.5f, 3.2f), floor = b.Height(x, start) + 0.05f;
                            int wall = b.Random.Pick(walls), roof = b.Random.Pick(roofs);
                            b.At(hx, floor, hz, side > 0f ? 90f : 270f, () =>
                            {
                                foreach (float px in new[] { -3f, 3f })
                                    foreach (float pz in new[] { -2.2f, 2.2f })
                                        b.Cylinder(px, -8f, pz, 0.16f, 8f, pole, 5);
                                b.Box(0f, -0.4f, 0f, 7f, 0.4f, 6.4f, b.Planks());
                                // Three walls and a front with a wide door
                                b.Box(0f, 0f, 2.5f, 6.4f, height, 0.14f, wall);
                                foreach (float end in new[] { -1f, 1f })
                                {
                                    b.Box(end * 3.15f, 0f, 0.2f, 0.14f, height, 4.6f, wall);
                                    b.Box(end * 2.1f, 0f, -2.1f, 2.1f, height, 0.14f, wall);
                                }
                                b.Box(0f, height - 0.5f, -2.1f, 2.2f, 0.5f, 0.14f, wall);
                                b.Gable(0f, height, 0.1f, 7.4f, 6f, 1.3f, roof, wall);
                            });
                            b.Reserve(hx, hz, 7f, 7f);
                        }
                    }
                }
            }
            for (int i = 0; i < 16; i++)
            {
                // Narrow boats between the huts
                float x = b.Random.Range(-16f, 66f), z = b.Random.Chance(0.5f) ? b.Random.Range(196f, 214f) : b.Random.Range(72f, 92f), yaw = b.Random.Range(0f, 360f);
                b.At(x, 0f, z, yaw, () =>
                {
                    int hull = b.Random.Pick(walls);
                    b.Box(0f, -0.3f, 0f, 1.2f, 0.7f, 6f, hull, dark, 0f, false);
                    foreach (float end in new[] { -1f, 1f })
                        b.Beam(new V3(0f, 0.05f, end * 2.8f), new V3(0f, 0.6f, end * 4.4f), 0.9f, 0.5f, hull, false);
                });
            }
        }
    }
}

using System;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Hong Kong on both sides of its harbor: the towers below the Peak in the south, and Kowloon with its signs and its container port in the north.
    /// </summary>
    public static class HongKong
    {
        private const float SOUTH = 18f, NORTH = 112f, WEST = -240f, EAST = 226f;

        public static CityMap Build()
        {
            var b = new CityBuilder("hong_kong", "Hong Kong", 1841);
            b.Grows(CityTree.Round, CityTree.Banyan, CityTree.Round, CityTree.Flame);
            b.Meadow = new CityMeadow { Height = 0.42f, Plants = new[] { CityTree.Fern, CityTree.Banana, CityTree.Bush, CityTree.Fern }, Planted = 1.1f, Flowers = new[] { 0xE0567A, 0xF0EBDF, 0xE9A02E } };
            int stone = b.Stone(0xBDB6A6), paving = b.Paving(0xAFABA2), grass = b.Grass(0x5C8A44, 0x487236), forest = b.Grass(0x4C7A3C, 0x3B6430), asphalt = b.Asphalt, white = b.Paint(0xEDEBE4), pale = b.Paint(0xD9D6CC), bed = b.Dirt(0x6F6A58, 0x5C584A), concrete = b.Concrete(0xBDB9AE), gold = b.Paint(0xD9A93A), red = b.Paint(0xB8322A);
            float Peak(float x, float z) => CityMath.Smooth(-116f, -262f, z) * (36f + 7f * CityMath.Fractal(x / 80f, z / 80f, 5, 3));
            float Buddha(float x, float z) => 17f * (1f - CityMath.Smooth(20f, 62f, (float)Math.Sqrt((x - 262f) * (x - 262f) + (z - 266f) * (z - 266f))));
            // Positive on land. The hall for conventions stands on its own piece of land.
            float Shore(float x, float z) => Math.Max(Math.Max(SOUTH - z, z - NORTH), Math.Min(26f - Math.Abs(x - 116f), 52f - z));
            b.Landscape((x, z) => CityMath.Lerp(-6f, 5f + Peak(x, z) + Buddha(x, z), CityMath.Smooth(-2f, 1.5f, Shore(x, z))), paving);
            b.Cover(bed, (x, z, h) => h < 1f);
            b.Cover(forest, (x, z, h) => h > 8f);
            b.Cover(concrete, (x, z, h) => x > -216f && x < -86f && z > NORTH && z < 204f);
            b.NoHouses = (x, z) => Shore(x, z) < 9f || Peak(x, z) > 9f || Buddha(x, z) > 1f || x > -216f && x < -86f && z > NORTH && z < 204f || x > 178f && x < 240f && z > 196f && z < 262f;

            string[] signs = { "NOODLES", "TEA", "JADE", "TAILOR", "HOTEL", "DIM SUM", "GOLD", "PAWN", "WATCHES", "MASSAGE", "KARAOKE", "SEAFOOD", "CAMERA" };
            int[] shops = { b.Shops(0xB8322A, 0xE9C23C), b.Shops(0x2F5E50, 0xE4DDCB), b.Shops(0x3A3D48, 0xC23B30), b.Shops(0xC9BFA8, 0x2F6B9A) };
            int[] roofs = { b.Concrete(0xA8A59A), b.Concrete(0x8E8C84) };
            // High old houses with coolers and signs on every wall
            var kowloon = new CityStyle
            {
                Walls = new[] { b.Plaster(0xCFC6B4), b.Plaster(0xB9C4BC), b.Plaster(0xD9B8A4), b.Windows(0xBDB5A4), b.Plaster(0xC4CBCB), b.Plaster(0xD6CB9C) }, Shops = shops, Signs = signs, Roofs = roofs, Trim = pale,
                Accents = new[] { b.Paint(0x7A9A94), b.Paint(0xC98C7A), b.Paint(0xD9D6CC) }, Inside = b.Plaster(0xDDD8CA), Window = CityWindow.Sills, MinFloors = 6, MaxFloors = 12, MinWidth = 11f, MaxWidth = 16f, Alleys = 0.15f, Sidewalk = 4f, Behind = 0.85f, Coolers = 0.65f, Tanks = 0.2f, Banners = 0.95f, Tables = 0.25f, FireEscapes = 0.15f,
            };
            var tower = new CityStyle
            {
                Walls = new[] { b.Glass(0x5F8C9C), b.Glass(0x86AAB4), b.Glass(0x4A6670), b.Glass(0xA89A6A), b.Windows(0xCBC6B8) }, Signs = signs, Roofs = roofs, Trim = pale, Inside = b.Plaster(0xE3E0D8), Window = CityWindow.Lines, MinFloors = 14, MaxFloors = 30, MinWidth = 15f, MaxWidth = 20f, Behind = 0.6f, Others = new[] { kowloon }, Mix = 0.35f,
            };
            kowloon.Others = new[] { tower };
            kowloon.Mix = 0.1f;
            b.Horizon(forest, kowloon, 0.55f);
            b.NoDistantHouses = (x, z) => z < 0f;

            CityRoad Way(float width, CityStyle style, params float[] spots) => b.Road(width, style, asphalt, paving, spots);
            // The island
            var connaught = Way(14f, tower, -330f, -8f, WEST, -8f, 0f, -6f, EAST, -8f, 330f, -8f);
            var queens = Way(13f, tower, -320f, -56f, WEST, -54f, -80f, -58f, 40f, -54f, 140f, -58f, EAST, -56f, 320f, -58f);
            Way(12f, kowloon, WEST, -54f, -230f, -104f, -80f, -106f, 40f, -104f, 144f, -106f, 232f, -106f, EAST, -56f);
            foreach (float x in new[] { -160f, -80f, 40f, 140f })
                Way(12f, tower, x, -7f, x, -56f, x + 2f, -106f);
            Way(12f, kowloon, -320f, -56f, -300f, -108f, -230f, -104f);
            Way(12f, kowloon, 232f, -106f, 310f, -112f, 320f, -58f);
            // The winding road up to the Peak, from both sides
            b.Road(10f, null, asphalt, forest, -80f, -106f, -120f, -142f, -70f, -168f, 0f, -172f, 46f, -196f, 24f, -226f);
            b.Road(10f, null, asphalt, forest, 144f, -106f, 166f, -146f, 120f, -176f, 84f, -206f, 24f, -226f);
            // Kowloon
            var salisbury = Way(14f, kowloon, -66f, 132f, 14f, 132f, 100f, 132f, EAST, 134f, 330f, 134f);
            var nathan = Way(17f, kowloon, 14f, 132f, 14f, 210f, 16f, 320f);
            Way(12f, kowloon, -66f, 132f, -64f, 210f, -62f, 320f);
            Way(12f, kowloon, 100f, 132f, 98f, 210f, 96f, 320f);
            Way(12f, kowloon, 164f, 133f, 164f, 210f, 166f, 320f);
            Way(13f, kowloon, WEST, 214f, -150f, 214f, -64f, 212f, 14f, 210f, 98f, 210f, 164f, 210f, 176f, 208f);
            Way(12f, kowloon, -64f, 172f, 14f, 170f, 98f, 172f, 164f, 170f, EAST, 172f, 320f, 176f);
            Way(13f, kowloon, WEST, 270f, -150f, 272f, -62f, 266f, 16f, 264f, 97f, 266f, 165f, 268f);
            Way(13f, kowloon, WEST, 126f, WEST, 214f, WEST, 270f, -238f, 320f);
            Way(12f, kowloon, -150f, 214f, -150f, 272f, -148f, 320f);
            Way(12f, kowloon, EAST, 134f, EAST, 172f);
            Way(12f, kowloon, WEST, 170f, -330f, 172f);
            b.Road(12f, null, concrete, -1, WEST, 160f, -190f, 160f, -100f, 160f, -66f, 132f);

            HangingBridge(b, WEST, white);
            HangingBridge(b, EAST, b.Paint(0x5F7F8C));
            b.CoastRamp(-180f, 6f, -180f, 32f, stone);
            b.CoastRamp(176f, 6f, 176f, 32f, stone);
            b.CoastRamp(60f, 122f, 60f, 98f, stone);
            b.CoastRamp(-276f, 124f, -276f, 98f, stone, CityVehicleType.AttackBoat);
            b.CoastRamp(280f, 6f, 280f, 32f, stone, CityVehicleType.AttackBoat);
            b.Quay(stone, 4f, -384f, 19f, 89f, 19f);
            b.Quay(stone, 4f, 143f, 19f, 384f, 19f);
            b.Quay(stone, 4f, 89f, 19f, 89f, 53f);
            b.Quay(stone, 4f, 89f, 53f, 143f, 53f);
            b.Quay(stone, 4f, 143f, 53f, 143f, 19f);
            b.Quay(stone, 4f, 384f, 111f, -384f, 111f);

            int port = b.Point("Container Port", -226f, 188f, 0, 11f, 18f, 90f);
            int promenade = b.Point("Tsim Sha Tsui", 34f, 148f, -1, 10f, 18f, 80f);
            int mong = b.Point("Mong Kok", -24f, 238f, -1, 12f);
            int temple = b.Point("Temple", 208f, 214f, -1, 12f, 18f, 80f);
            int western = b.Point("Sheung Wan", -196f, -30f, -1, 11f, 18f, 80f);
            int central = b.Point("Central", -20f, -30f, -1, 12f);
            int peak = b.Point("The Peak", 6f, -240f, -1, 13f, 18f, 80f);
            int wan = b.Point("Wan Chai", 112f, 10f, -1, 11f);
            int bay = b.Point("Causeway Bay", 250f, -32f, 1, 11f, 18f, 90f);
            b.Link(port, promenade, port, mong, port, western, mong, promenade, mong, temple, promenade, temple, western, central, western, peak, central, peak, central, wan, wan, bay, peak, bay, temple, bay);
            b.LinkByWater(promenade, central, promenade, wan, port, western, promenade, bay);

            Bank(b, 90f, -30f, white);
            b.Landmark(-54f, -32f, 0f, 26f, 24f, () =>
            {
                // The gray bank that hangs on its frames
                int glass = b.Glass(0x6F858C), gray = b.Paint(0xA9AEAE);
                b.Hall(0f, -1f, 0f, 22f, 72f, 18f, glass, gray);
                foreach (float side in new[] { -1f, 1f })
                {
                    foreach (float end in new[] { -10f, 10f })
                        b.Box(side * 9f, -1f, end, 1.6f, 74f, 1.6f, gray);
                    for (int i = 0; i < 4; i++)
                        foreach (float half in new[] { -1f, 1f })
                            b.Beam(new V3(half * 9f, 22f + i * 16f, side * 10f), new V3(0f, 15f + i * 16f, side * 10f), 1f, 1f, gray, false);
                }
                b.Box(5f, 71f, 0f, 8f, 7f, 8f, gray);
                b.Beam(new V3(5f, 78f, 0f), new V3(-6f, 84f, 0f), 0.6f, 0.6f, red, false);
            });
            b.KeepClear(-54f, -32f, 15f, 26f);
            // The highest tower at the water, which gets thinner to its crown
            b.Landmark(-118f, -32f, 0f, 24f, 24f, () =>
            {
                int glass = b.Glass(0x9DB4B9);
                b.Hall(0f, -1f, 0f, 23f, 8f, 23f, b.Glass(0x4A6670), white);
                b.Hall(0f, 7f, 0f, 21f, 46f, 21f, glass, white);
                b.Hall(0f, 53f, 0f, 20f, 46f, 20f, glass, white);
                b.Hall(0f, 99f, 0f, 17f, 32f, 17f, glass, white);
                for (int side = 0; side < 4; side++)
                    b.At(0f, 131f, 0f, side * 90f, () => { for (int i = -3; i <= 3; i++) b.Beam(new V3(i * 2f, 0f, -7f), new V3(i * 1.8f, 7f - Math.Abs(i), -6f), 0.6f, 0.8f, white, false); });
            });
            Convention(b, 116f, 36f, white);
            b.FerrisWheel(-20f, 8f, 0f, 17f, white, b.Paint(0x7F9FB0));
            ClockTower(b, -12f, 148f);
            PeakTower(b, 24f, -254f, white);
            GreatBuddha(b, 262f, 266f, stone);
            Temple(b, 208f, 238f, red, gold);
            Floating(b, 40f, 78f, red, gold);
            for (int i = 0; i < 3; i++)
                b.HarborCrane(-192f + i * 34f, 124f, 0f, i % 2 == 0 ? 0xC23B30 : 0x2F6B9A);
            b.Ship(-158f, 94f, 90f, 96f, 0x2F4F6A, true);
            foreach (var spot in new[] { new V3(-30f, 34f, 0f), new V3(-54f, 100f, 90f) })
            {
                // The green and white ferries
                b.At(spot.X, 0f, spot.Y, spot.Z, () =>
                {
                    int green = b.Paint(0x2F6B4C);
                    b.Box(0f, -2f, 0f, 7f, 4f, 22f, green);
                    foreach (float end in new[] { -1f, 1f })
                        b.Taper(0f, -2f, end * 12.4f, 7f, 3f, 4f, 7f, 3f, green, -1, 0f, true, 0f, end * 0.8f);
                    b.Box(0f, 2f, 0f, 6.4f, 2.6f, 21f, white);
                    b.Box(0f, 3f, 0f, 6.5f, 1f, 19f, b.Paint(0x35444C), -1, 0f, false);
                    b.Box(0f, 4.6f, 0f, 6.8f, 0.3f, 23f, green);
                    b.Box(0f, 4.9f, 0f, 5.6f, 2.2f, 16f, white);
                    b.Box(0f, 7.1f, 0f, 6.4f, 0.3f, 18f, green);
                    b.Cylinder(0f, 7.2f, 0f, 1f, 3f, white, 10);
                });
                b.Reserve(spot.X, spot.Y, 8f, 28f, spot.Z);
            }
            foreach (float x in new[] { -70f, 4f })
                b.Pier(x, 14f, x, 40f, 8f);
            foreach (var spot in new[] { new V3(-110f, 62f, 40f), new V3(150f, 84f, 110f), new V3(290f, 70f, 250f), new V3(-290f, 58f, 70f) })
                Junk(b, spot.X, spot.Y, spot.Z);
            // The yard with its containers. There are lanes for vehicles between the rows.
            int[] boxes = { 0xB5422E, 0x2F6B9A, 0x3F7D4C, 0xE0A02E, 0xD9D6CC, 0x7A3F6B };
            for (float z = 138f; z < 204f; z += 1f)
            {
                if (z != 142f && z != 146f && z != 176f && z != 180f && z != 194f)
                    continue;
                for (float x = -206f; x < -92f; x += 7.4f)
                    if (b.Random.Chance(0.72f) && Math.Abs(x + 150f) > 5f)
                        b.Container(x, z, 90f, b.Random.Pick(boxes), b.Random.Range(1, 4));
            }
            b.Market(-34f, 252f, 90f, 1, 3, 0xB8322A, 0x2F6B9A, 0xE0A92E, 0x3F9A5C);
            b.Market(-206f, -80f, 0f, 2, 4, 0xB8322A, 0x2F6B9A, 0xE0A92E, 0x3F9A5C);
            foreach (float z in new[] { 186f, 236f, 290f })
                b.Bus(18f, z, 0f, 0xC23B30, true);
            b.Bus(-120f, -56f, 90f, 0xC23B30, true);

            b.Vehicles(port, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(bay, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(central, CityVehicleType.Apc);
            b.Vehicles(mong, CityVehicleType.Apc);
            b.Vehicles(temple, CityVehicleType.ArmedJeep);
            b.Vehicles(western, CityVehicleType.ArmedJeep);
            b.Vehicles(peak, CityVehicleType.Quad);
            b.Vehicles(promenade, CityVehicleType.Jeep);
            b.Turret(CityTurretType.AntiAir, -8f, -230f, 0f);
            b.Turret(CityTurretType.MachineGun, 16f, -224f, 0f);
            b.Turret(CityTurretType.AntiTank, -232f, 146f, 180f);
            b.Turret(CityTurretType.AntiTank, 218f, -22f, 0f);
            b.Turret(CityTurretType.MachineGun, 46f, 124f, 180f);
            b.Turret(CityTurretType.MachineGun, 200f, 200f, 200f);
            b.Metro(-2f, 188f, 90f, "MTR");
            b.Metro(0f, -70f, 0f, "MTR");
            b.Metro(118f, 192f, 90f, "MTR");

            b.Avenue(salisbury, CityTree.Palm, 16f, 3f, 1f);
            b.Avenue(connaught, CityTree.Round, 22f, 3f, 0.8f);
            b.Life(grass, CityTree.Round, 0.12f, new[] { 0xC8352B, 0xC8352B, 0xEDEBE4, 0x26282B, 0x3F7D4C, 0x8E9496 }, b.FoodCart, b.Planter, b.FoodCart);
            b.Scatter(620, 0f, -230f, 320f, 6f, (x, z) => b.Tree(b.Random.Chance(0.2f) ? CityTree.Palm : CityTree.Round, x, z, b.Random.Range(0.9f, 1.4f)), (x, z) => Peak(x, z) > 7f);
            b.Scatter(60, 262f, 266f, 70f, 6f, (x, z) => b.Tree(CityTree.Round, x, z, 1f), (x, z) => Buddha(x, z) > 1f);

            b.Map.Radius = 318f;
            b.Map.Sky = new CitySky { Sun = 0xFFE6C4, SunPitch = 38f, SunYaw = 60f, Sky = 0x8FA9BC, Fog = 0xBFCBCF, FogDensity = 0.0016f };
            b.Map.Eye = new V3(150f, 46f, 104f);
            b.Map.Target = new V3(10f, 36f, 0f);
            return b.Finish();
        }

        private static void HangingBridge(CityBuilder b, float x, int color)
        {
            b.Bridge(x, 2f, x, 126f, 13f, 7f, b.Concrete(0xBDB9AE), color, 1f, false);
            b.At(x, 0f, 64f, 0f, () =>
            {
                float Cable(float along) => 14f + 26f * (along / 34f) * (along / 34f);
                foreach (float end in new[] { -34f, 34f })
                {
                    foreach (float side in new[] { -7.6f, 7.6f })
                        b.Box(side, -8f, end, 1.8f, 49f, 2.4f, color);
                    b.Box(0f, 38f, end, 15f, 2f, 1.8f, color, -1, 0f, false);
                    b.Box(0f, 24f, end, 15f, 1.6f, 1.6f, color, -1, 0f, false);
                }
                foreach (float side in new[] { -7.6f, 7.6f })
                {
                    for (int i = -8; i < 8; i++)
                    {
                        float from = i * 4.25f, to = (i + 1) * 4.25f;
                        b.Beam(new V3(side, Cable(from), from), new V3(side, Cable(to), to), 0.5f, 0.5f, color, false);
                        b.Beam(new V3(side, 11f, from), new V3(side, Cable(from), from), 0.14f, 0.14f, color, false);
                    }
                    foreach (float end in new[] { -1f, 1f })
                        b.Beam(new V3(side, 40f, end * 34f), new V3(side, 5.4f, end * 61f), 0.5f, 0.5f, color, false);
                }
            });
        }

        /// <summary>
        /// The bank of glass triangles with white lines
        /// </summary>
        private static void Bank(CityBuilder b, float x, float z, int white)
        {
            int glass = b.Glass(0x557C8C), light = b.Glass(0x86AAB4);
            b.Landmark(x, z, 0f, 24f, 24f, () =>
            {
                b.Hall(0f, -1f, 0f, 23f, 9f, 23f, b.Stone(0x9A978C));
                float[] tops = { 50f, 70f, 90f, 112f };
                for (int i = 0; i < 4; i++)
                {
                    b.At(0f, 8f, 0f, i * 90f, () =>
                    {
                        // Each quarter has another height and a slanting roof.
                        V3 middle = new V3(0f, 0f, 0f), left = new V3(-10.5f, 0f, -10.5f), right = new V3(10.5f, 0f, -10.5f);
                        V3 Up(V3 v, float h) => new V3(v.X, h, v.Z);
                        float top = tops[i] - 8f, low = top - 14f;
                        int wall = i % 2 == 0 ? glass : light;
                        b.Panel(left, right, Up(right, low), Up(left, low), wall);
                        b.Panel(Up(right, low), right, left, Up(left, low), wall);
                        b.Panel(middle, left, Up(left, low), Up(middle, top), wall);
                        b.Panel(Up(middle, top), Up(left, low), left, middle, wall);
                        b.Panel(right, middle, Up(middle, top), Up(right, low), wall);
                        b.Panel(Up(right, low), Up(middle, top), middle, right, wall);
                        b.Panel(Up(left, low), Up(right, low), Up(middle, top), Up(middle, top), light);
                        b.Panel(Up(middle, top), Up(middle, top), Up(right, low), Up(left, low), light);
                        for (float y = 0f; y + 21f <= low + 1f; y += 21f)
                        {
                            float end = Math.Min(low, y + 21f);
                            b.Beam(new V3(-10.6f, y, -10.7f), new V3(10.6f, end, -10.7f), 0.7f, 0.4f, white, false);
                            b.Beam(new V3(10.6f, y, -10.7f), new V3(-10.6f, end, -10.7f), 0.7f, 0.4f, white, false);
                        }
                        b.Beam(Up(left, 0f), Up(left, low), 0.9f, 0.9f, white, false);
                        b.Beam(Up(left, low), Up(right, low), 0.7f, 0.7f, white, false);
                        b.Beam(Up(left, low), Up(middle, top), 0.7f, 0.7f, white, false);
                        b.Beam(Up(right, low), Up(middle, top), 0.7f, 0.7f, white, false);
                    });
                }
                b.Hall(0f, 8f, 0f, 14.8f, 40f, 14.8f, glass);
                foreach (float side in new[] { -2f, 2f })
                    b.Cylinder(side, 104f, 1f, 0.35f, 30f, white, 6, false);
            });
        }

        private static void Convention(CityBuilder b, float x, float z, int white)
        {
            int glass = b.Glass(0x86AAB4), roof = b.Paint(0xC9CDCB);
            b.Landmark(x, z, 180f, 42f, 24f, () =>
            {
                b.Hall(0f, -1f, 0f, 40f, 11f, 20f, glass, white);
                b.Box(0f, 5f, 0f, 42f, 0.6f, 23f, white);
                // Wings above each other, like those of a bird
                foreach (float side in new[] { -1f, 1f })
                {
                    for (int layer = 0; layer < 3; layer++)
                    {
                        float reach = 24f - layer * 6f, y = 10f + layer * 3.4f;
                        for (int i = 0; i < 5; i++)
                        {
                            float a = i / 5f, c = (i + 1) / 5f;
                            float ya = y + 5f * (1f - a * a) + 1.4f * a, yc = y + 5f * (1f - c * c) + 1.4f * c, da = 13f - 4f * a - layer * 2f, dc = 13f - 4f * c - layer * 2f;
                            V3 A(float s) => new V3(side * reach * a, ya, s * da);
                            V3 C(float s) => new V3(side * reach * c, yc, s * dc);
                            b.Panel(A(-1f), A(1f), C(1f), C(-1f), roof);
                            b.Panel(C(-1f), C(1f), A(1f), A(-1f), roof);
                        }
                    }
                }
                b.Hall(0f, 10f, 0f, 14f, 6f, 16f, glass, white);
            });
        }

        private static void ClockTower(CityBuilder b, float x, float z)
        {
            int brick = b.Brick(0xA8573E, 0xD9CBB0), stone = b.Paint(0xDCD0B8), pane = b.Paint(0x35302C);
            b.Landmark(x, z, 180f, 10f, 10f, () =>
            {
                b.Box(0f, -0.5f, 0f, 8f, 1.6f, 8f, stone);
                b.Box(0f, 1f, 0f, 6f, 24f, 6f, brick);
                b.Box(0f, 25f, 0f, 7f, 0.8f, 7f, stone);
                b.Box(0f, 25.8f, 0f, 5.4f, 5f, 5.4f, brick);
                b.Box(0f, 30.8f, 0f, 6.4f, 0.8f, 6.4f, stone);
                b.Round(0f, 31.6f, 0f, 8, stone, true, 2.2f, 0f, 2.2f, 4f);
                b.Dome(0f, 35.6f, 0f, 2.5f, 2.4f, stone, 10, false);
                b.Cylinder(0f, 38f, 0f, 0.1f, 4f, pane, 5, false);
                for (int side = 0; side < 4; side++)
                {
                    b.At(0f, 0f, 0f, side * 90f, () =>
                    {
                        b.Disc(0f, 28.3f, -2.76f, 1.7f, stone, 18);
                        b.Beam(new V3(0f, 28.3f, -2.8f), new V3(0.7f, 29.2f, -2.8f), 0.18f, 0.05f, pane, false);
                        b.Beam(new V3(0f, 28.3f, -2.8f), new V3(-0.9f, 27.6f, -2.8f), 0.18f, 0.05f, pane, false);
                        for (float y = 6f; y < 22f; y += 6f)
                            b.Slab(0f, y, -3f, 1f, 2.6f, 0.1f, pane);
                    });
                }
            });
        }

        /// <summary>
        /// The house on the Peak that is shaped like a wok
        /// </summary>
        private static void PeakTower(CityBuilder b, float x, float z, int white)
        {
            int glass = b.Glass(0x86AAB4);
            b.Landmark(x, z, 180f, 32f, 22f, () =>
            {
                foreach (float side in new[] { -1f, 1f })
                    b.Box(side * 7f, -1f, 0f, 5f, 15f, 11f, white);
                b.Hall(0f, 0f, 1f, 9f, 13f, 8f, glass);
                b.Taper(0f, 13f, 0f, 14f, 13f, 6f, 30f, 17f, white);
                b.Box(0f, 19f, 0f, 30f, 1f, 17f, white);
                b.Box(0f, 20f, 0f, 15f, 3f, 9f, glass, white);
                foreach (float side in new[] { -8.4f, 8.4f })
                    b.Slab(0f, 20f, side, 30f, 1.1f, 0.1f, glass);
            });
        }

        private static void GreatBuddha(CityBuilder b, float x, float z, int stone)
        {
            int bronze = b.Paint(0x7F7A5C), dark = b.Paint(0x5F5C46);
            b.Landmark(x, z, 55f, 34f, 34f, () =>
            {
                b.Round(0f, -2f, 0f, 24, stone, true, 15f, 0f, 15f, 3.4f, 12f, 3.4f, 12f, 6f, 9f, 6f, 9f, 8.6f);
                b.Ramp(0f, 0f, -14f, 5f, 6.6f, 12f, stone);
                b.At(0f, 6.6f, 0f, 0f, () =>
                {
                    // The seat is a lotus flower.
                    b.Round(0f, 0f, 0f, 20, dark, true, 5.6f, 0f, 7f, 2f, 6f, 2.2f);
                    for (int i = 0; i < 14; i++)
                        b.At(0f, 0f, 0f, i * 360f / 14f, () => b.Taper(0f, 0.2f, -6f, 2f, 0.8f, 2.4f, 0.4f, 0.4f, bronze, -1, 0f, false, 0f, -1f));
                    // Crossed legs, robe, chest, arms, head
                    b.Round(0f, 2.2f, 0f, 16, bronze, true, 5.4f, 0f, 5.6f, 1f, 4.4f, 2.4f, 3f, 3f);
                    foreach (float side in new[] { -1f, 1f })
                    {
                        b.Beam(new V3(side * 4.6f, 3.4f, -1.4f), new V3(-side * 1.4f, 3.2f, -4.4f), 2f, 1.8f, bronze, false);
                        b.Beam(new V3(side * 2.9f, 10.4f, 0f), new V3(side * 4.1f, 6.6f, -0.6f), 1.7f, 1.7f, bronze, false);
                    }
                    b.Taper(0f, 4.4f, 0.4f, 6f, 4.4f, 6.2f, 6.6f, 3.4f, bronze);
                    b.Taper(0f, 10.6f, 0.4f, 6.6f, 3.4f, 1f, 2.4f, 2f, bronze);
                    b.Beam(new V3(4.1f, 6.6f, -0.6f), new V3(3.2f, 9.4f, -2.8f), 1.3f, 1.3f, bronze, false);
                    b.Box(3.2f, 9.4f, -3f, 1.2f, 1.8f, 0.5f, bronze, -1, 0f, false);
                    b.Beam(new V3(-4.1f, 6.6f, -0.6f), new V3(-2.4f, 4.8f, -4f), 1.3f, 1.3f, bronze, false);
                    b.Round(0f, 11.4f, 0.2f, 14, bronze, true, 1.1f, 0f, 1.5f, 0.6f, 1.85f, 1.8f, 1.75f, 3f, 1.1f, 4f, 0.8f, 4.3f, 0.7f, 4.8f, 0f, 5.2f);
                    b.Beam(new V3(0f, 13.2f, -1.7f), new V3(0f, 14f, -1.6f), 0.35f, 0.4f, bronze, false);
                    foreach (float side in new[] { -1f, 1f })
                    {
                        b.Box(side * 0.7f, 13.9f, -1.6f, 0.7f, 0.14f, 0.3f, dark, -1, 0f, false);
                        b.Box(side * 1.85f, 12.4f, 0.2f, 0.3f, 1.7f, 0.7f, bronze, -1, 0f, false);
                    }
                    b.Box(0f, 12.6f, -1.6f, 0.8f, 0.14f, 0.3f, dark, -1, 0f, false);
                });
            });
        }

        private static void Temple(CityBuilder b, float x, float z, int red, int gold)
        {
            int tiles = b.RoofTiles(0xC9962E), dark = b.Paint(0x4A2A22), blue = b.Paint(0x2F6B7A);
            b.Landmark(x, z, 0f, 30f, 20f, () =>
            {
                b.Box(0f, -1f, 0f, 29f, 2f, 19f, b.Stone(0xBDB6A6));
                b.Hall(0f, 1f, 2f, 22f, 6f, 11f, red);
                b.Columns(0f, 1f, -5.6f, 24f, 6, 0.45f, 6f, red);
                b.Box(0f, 6.4f, 0f, 25f, 0.8f, 15f, blue);
                b.TempleRoof(7.2f, 31f, 21f, 7f, tiles, gold);
                for (int i = -2; i <= 2; i++)
                    b.Slab(i * 4.2f, 1f, -3.5f, 2.4f, 4f, 0.1f, i == 0 ? dark : gold);
                b.Ramp(0f, 0f, -10.6f, 7f, 1f, 3f, b.Stone(0xBDB6A6));
                foreach (float side in new[] { -7f, 7f })
                {
                    b.Cylinder(side, 1f, -8.4f, 0.8f, 1.2f, gold, 10);
                    b.Round(side, 5f, -6.4f, 8, red, false, 0.3f, 0f, 0.7f, 0.4f, 0.7f, 1f, 0.3f, 1.4f);
                }
            });
        }

        /// <summary>
        /// The restaurant on a ship that looks like a palace
        /// </summary>
        private static void Floating(CityBuilder b, float x, float z, int red, int gold)
        {
            int green = b.RoofTiles(0x3F7D5C), cream = b.Paint(0xE9DFC4);
            b.At(x, 0f, z, 0f, () =>
            {
                b.Box(0f, -4f, 0f, 46f, 6.4f, 17f, b.Paint(0x2F5E50));
                b.Box(0f, 2.4f, 0f, 42f, 4f, 14f, red);
                b.Box(0f, 6.4f, 0f, 44f, 0.6f, 16f, gold);
                b.Box(0f, 7f, 0f, 34f, 3.6f, 12f, cream);
                foreach (float face in new[] { 0f, 180f })
                {
                    b.At(0f, 0f, 0f, face, () =>
                    {
                        for (int i = -6; i <= 6; i++)
                        {
                            b.Slab(i * 3.1f, 3f, -7f, 1.8f, 2.6f, 0.1f, gold);
                            if (Math.Abs(i) < 6)
                                b.Slab(i * 2.9f, 7.6f, -6f, 1.7f, 2.2f, 0.1f, red);
                        }
                        b.Sign("JUMBO", 0f, 10.8f, -8.2f, 0f, 2.2f, gold, 0.3f);
                    });
                }
                b.At(0f, 10.6f, 0f, 0f, () => b.TempleRoof(0f, 38f, 16f, 4.6f, green, gold));
                foreach (float side in new[] { -16f, 16f })
                {
                    b.At(side, 7f, 0f, 0f, () => { b.Box(0f, 0f, 0f, 8f, 7f, 9f, red); });
                    b.At(side, 14f, 0f, 0f, () => b.TempleRoof(0f, 12f, 13f, 4f, green, gold));
                }
            });
            b.Reserve(x, z, 50f, 20f);
        }

        private static void Junk(CityBuilder b, float x, float z, float yaw)
        {
            int hull = b.Planks(0x5F4030), sail = b.Paint(0xB03A2A), mast = b.Paint(0x4A3526);
            b.At(x, 0f, z, yaw, () =>
            {
                b.Box(0f, -1f, 0f, 4f, 2.4f, 11f, hull);
                b.Taper(0f, -1f, -6.6f, 4f, 2.4f, 3f, 3f, 2.4f, hull, -1, 0f, true, 0f, -1.4f);
                b.Box(0f, 1.4f, 4.4f, 4.4f, 2f, 3.6f, hull);
                foreach (var part in new[] { new V3(-3.4f, 9f, 3.4f), new V3(1f, 12f, 4.6f) })
                {
                    b.Cylinder(0f, 1f, part.X, 0.14f, part.Y, mast, 6, false);
                    for (int i = 0; i < 4; i++)
                    {
                        float y = 2.8f + i * part.Y / 5.4f, w0 = part.Z * (1f - i * 0.12f), w1 = part.Z * (1f - (i + 1) * 0.12f), step = part.Y / 5.4f;
                        V3 A = new V3(0.2f, y, part.X - w0 * 0.4f), B = new V3(0.2f, y, part.X + w0), C = new V3(0.2f, y + step, part.X + w1 + 0.4f), D = new V3(0.2f, y + step, part.X - w1 * 0.4f);
                        b.Panel(A, B, C, D, sail);
                        b.Panel(D, C, B, A, sail);
                        b.Beam(A, B, 0.1f, 0.14f, mast, false);
                    }
                }
            });
        }
    }
}

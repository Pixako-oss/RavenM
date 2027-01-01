using System;
using static RavenM.Cities.Layouts.Shared;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Miami: the towers of downtown, the bay with its islands and bridges, and South Beach with its bright old hotels at the ocean.
    /// </summary>
    public static class Miami
    {
        private const float PORT_X = 70f, PORT_Z = -16f, WEST = -26f, RIVER = -84f, VILLA_X = -96f, VILLA_Z = -262f;

        private static float Box(float x, float z, float ax, float az, float bx, float bz) => Math.Min(Math.Min(x - ax, bx - x), Math.Min(z - az, bz - z));

        private static float Mainland(float x, float z) => WEST + 7f * CityMath.Sin(z * 1.3f) - x;

        private static float River(float x, float z) => Math.Abs(z - RIVER - 10f * CityMath.Sin(x * 1.1f)) - 15f;

        private static float Strand(float x, float z) => Math.Min(Math.Min(x - 138f, 264f + 5f * CityMath.Sin(z * 1.2f) - x), (z + 288f) * 0.9f);

        private static float Shore(float x, float z)
        {
            float land = Math.Min(Mainland(x, z), River(x, z));
            land = Math.Max(land, Strand(x, z));
            land = Math.Max(land, Box(x, z, PORT_X - 36f, PORT_Z - 62f, PORT_X + 36f, PORT_Z + 52f));
            foreach (float side in new[] { 38f, 96f })
                land = Math.Max(land, 22f * (1f - (float)Math.Sqrt((x - side) * (x - side) / (20f * 20f) + (z - 160f) * (z - 160f) / (46f * 46f))));
            return land;
        }

        public static CityMap Build()
        {
            var b = new CityBuilder("miami", "Miami", 1896);
            b.Grows(CityTree.Palm, CityTree.Palm, CityTree.FanPalm, CityTree.Palm);
            b.Grows(CityTree.Round, CityTree.Banyan, CityTree.Flame);
            b.Grows(CityTree.Bush, CityTree.Bush, CityTree.Banana);
            b.Meadow = new CityMeadow { Height = 0.3f, Flowers = new[] { 0xF2A0C0, 0xF2D24B }, Blooming = 0.05f };
            int stone = b.Stone(0xD3CCBC), paving = b.Paving(0xD0C8B8), asphalt = b.Asphalt, grass = b.Grass(0x6FAE48, 0x5A963C), sand = b.Sand(0xF2E6C8, 0xE6D8B4), bed = b.Sand(0xC9BE94, 0xB0A67E), white = b.Paint(0xF8F4EA), deck = b.Concrete(0xCFC9BC), pool = b.Plaster(0x5FC0D0);
            b.Landscape((x, z) =>
            {
                float shore = Shore(x, z), land = 5f + CityMath.Fractal(x / 90f, z / 90f, 5, 2) * 0.4f;
                float steep = CityMath.Lerp(x > 200f ? -9f : -6f, land, CityMath.Smooth(-2.5f, 1.5f, shore));
                float beach = x < 200f ? 0f : 1f, flat = shore < 0f ? -10f * CityMath.Smooth(0f, -56f, shore) : land * CityMath.Clamp(shore / 30f, 0f, 1f);
                return CityMath.Lerp(steep, flat, beach);
            }, paving);
            bool InPark(float x, float z) => x > -72f && x < WEST - 9f && z > 64f && z < 142f;
            bool InVilla(float x, float z) => In(x, z, VILLA_X, VILLA_Z, 46f, 44f);
            bool InLummus(float x, float z) => x > 219f && x < 232f && z > -230f;
            b.Cover(sand, (x, z, h) => x > 200f && Shore(x, z) < 30f);
            b.Cover(bed, (x, z, h) => h < 0.2f);
            b.Cover(grass, (x, z, h) => h > 3f && (InPark(x, z) || InVilla(x, z) || InLummus(x, z) || z > 104f && z < 216f && x > 10f && x < 124f || In(x, z, -230f, -176f, 46f, 40f)));
            b.NoHouses = (x, z) => Shore(x, z) < 13f || x > 214f || InPark(x, z) || InVilla(x, z) || x > 20f && x < 120f && z < 60f || In(x, z, -230f, -176f, 52f, 46f) || River(x, z) < 11f && x < 0f;

            string[] signs = { "CUBANO", "CAFECITO", "COLONY", "BREAKWATER", "AVALON", "SURF", "MOJITO", "CIGARS", "HOTEL", "LATIN", "TACOS", "DISCO" };
            int[] shops = { b.Shops(0x3F6A7A, 0xF08AA8), b.Shops(0xF0E6D6, 0x3FB5A8), b.Shops(0x5A4A5A, 0xF2C23A), b.Shops(0xE9DCC8, 0xF0745A) };
            int[] flat = { b.Concrete(0xD6D0C2), b.Paint(0xC9C2B2) };
            var deco = new CityStyle
            {
                Walls = new[] { b.Plaster(0xF7C9CE), b.Plaster(0xBFE6DC), b.Plaster(0xF9E6B0), b.Plaster(0xF6F0E4), b.Plaster(0xC4D6F0), b.Plaster(0xF6C49E), b.Plaster(0xDCC6EA) }, Shops = shops, Signs = signs, Roofs = flat, Trim = white, Accents = new[] { b.Paint(0xF0749A), b.Paint(0x3FB5A8), b.Paint(0x4F8AD0), b.Paint(0xF29A4A) }, Inside = b.Plaster(0xF6EEDE),
                Window = CityWindow.Lines, MinFloors = 2, MaxFloors = 5, MinWidth = 12f, MaxWidth = 19f, Sidewalk = 5f, Behind = 0.6f, Coolers = 0.4f, Banners = 0.8f, Tables = 0.5f,
            };
            var havana = new CityStyle
            {
                Walls = new[] { b.Plaster(0xF0DCA8), b.Plaster(0xE9A684), b.Plaster(0xA6D0C0), b.Plaster(0xF4EEE0), b.Plaster(0xE6C05A) }, Shops = shops, Signs = signs, Roof = CityRoof.Hip, Roofs = new[] { b.RoofTiles(0xC07048), b.RoofTiles(0xB5623F) }, Trim = white, Accents = new[] { b.Paint(0x3F8A7A), b.Paint(0xC9503A), white }, Inside = b.Plaster(0xF4EAD6),
                Window = CityWindow.Shutters, MinFloors = 1, MaxFloors = 3, MinWidth = 11f, MaxWidth = 16f, Sidewalk = 5f, Behind = 0.6f, Alleys = 0.45f, Coolers = 0.4f, Tables = 0.4f,
            };
            var tower = new CityStyle
            {
                Walls = new[] { b.Glass(0x6FB0C4), b.Glass(0x4F8AA0), b.Windows(0xF0EADC), b.Glass(0x9AC6CC), b.Plaster(0xF4EEE2) }, Shops = shops, Signs = signs, Roofs = flat, Trim = white, Accents = new[] { white }, Inside = b.Plaster(0xF0EADC), Window = CityWindow.Balconies, MinFloors = 9, MaxFloors = 21, MinWidth = 17f, MaxWidth = 23f, Sidewalk = 6f, Behind = 0.4f, Others = new[] { havana }, Mix = 0.22f,
            };
            b.Horizon(b.Grass(0x86A858, 0x6F924A), havana, 0.04f);
            b.NoDistantHouses = (x, z) => x > -60f;

            CityRoad Way(float width, CityStyle style, params float[] spots) => b.Road(width, style, asphalt, paving, spots);
            // Downtown
            var biscayne = Way(18f, tower, -82f, 340f, -82f, 60f, -78f, -8f, -78f, -57f);
            Way(18f, tower, -78f, -113f, -74f, -160f, -74f, -206f, -150f, -222f);
            Way(13f, tower, -46f, 52f, -46f, -40f);
            foreach (float z in new[] { 52f, 4f, -40f })
                Way(14f, tower, -340f, z, z > 50f ? -36f : -46f, z);
            Way(14f, tower, -340f, 152f, -82f, 152f);
            foreach (float z in new[] { 100f, 204f, 256f, 306f })
                Way(13f, havana, -340f, z, -82f, z);
            Way(13f, tower, -82f, 200f, -40f, 200f);
            Way(13f, tower, -82f, 262f, -40f, 262f);
            foreach (float x in new[] { -136f, -196f, -262f })
            {
                Way(13f, x > -150f ? tower : havana, x, 340f, x, -52f);
                Way(13f, havana, x, x < -250f ? -113f : x < -150f ? -118f : -116f, x, x < -150f ? -340f : -222f);
            }
            Way(14f, tower, -340f, -134f, -262f, -134f, -74f, -136f);
            Way(13f, havana, -340f, -226f, -262f, -226f, -150f, -222f, -142f, -340f);
            Way(13f, havana, -340f, -292f, -142f, -292f);
            // The bridges over the bay
            Way(15f, null, -82f, 20f, -44f, 20f);
            Way(15f, null, PORT_X - 30f, 20f, PORT_X + 30f, 20f);
            Way(13f, null, PORT_X, 20f, PORT_X, -62f);
            Way(13f, null, -82f, 160f, -46f, 160f);
            foreach (float x in new[] { 38f, 96f })
            {
                Way(12f, havana, x - 9f, 160f, x + 9f, 160f);
                Way(9f, havana, x, 188f, x, 132f);
            }
            // South Beach
            var ocean = Way(14f, deco, 210f, -250f, 210f, 340f);
            var collins = Way(13f, deco, 178f, -258f, 178f, 340f);
            Way(11f, deco, 149f, -250f, 149f, 340f);
            foreach (float z in new[] { -250f, -196f, -142f, -88f, -34f, 20f, 72f, 116f, 160f, 212f, 262f, 312f })
                Way(11f, deco, 147f, z, 210f, z);

            b.Bridge(-37f, 20f, PORT_X - 31f, 20f, 16f, 5f, deck, stone);
            b.Bridge(PORT_X + 31f, 20f, 145f, 20f, 16f, 2f, deck, stone);
            b.Bridge(-40f, 160f, 25f, 160f, 13f, 4f, deck, stone);
            b.Bridge(53f, 160f, 81f, 160f, 13f, 1.4f, deck, stone);
            b.Bridge(110f, 160f, 144f, 160f, 13f, 1.6f, deck, stone);
            foreach (float x in new[] { -78f, -136f, -196f, -262f })
            {
                float middle = RIVER + 10f * CityMath.Sin(x * 1.1f);
                b.Bridge(x, middle + 22f, x, middle - 22f, x == -78f ? 18f : 14f, 1.6f, deck, stone);
            }
            for (float side = -1f; side < 2f; side += 2f)
            {
                var spots = new float[32];
                for (int i = 0; i < 16; i++)
                {
                    spots[i * 2] = -384f + i * 23f;
                    spots[i * 2 + 1] = RIVER + 10f * CityMath.Sin(spots[i * 2] * 1.1f) + side * 15f;
                }
                b.Quay(stone, 5f, spots);
            }
            var bay = new float[34];
            for (int i = 0; i < 17; i++)
            {
                bay[i * 2 + 1] = -56f + i * 27f;
                bay[i * 2] = WEST + 7f * CityMath.Sin(bay[i * 2 + 1] * 1.3f);
            }
            b.Quay(stone, 5f, bay);
            var bay2 = new float[22];
            for (int i = 0; i < 11; i++)
            {
                bay2[i * 2 + 1] = -384f + i * 27.6f;
                bay2[i * 2] = WEST + 7f * CityMath.Sin(bay2[i * 2 + 1] * 1.3f);
            }
            b.Quay(stone, 5f, bay2);
            b.Quay(stone, 5f, 138f, -288f, 138f, 384f);
            b.Quay(stone, 5f, PORT_X - 36f, PORT_Z - 62f, PORT_X + 36f, PORT_Z - 62f, PORT_X + 36f, PORT_Z + 52f, PORT_X - 36f, PORT_Z + 52f, PORT_X - 36f, PORT_Z - 62f);
            b.CoastRamp(-34f, 118f, -12f, 118f, stone);
            b.CoastRamp(146f, 60f, 124f, 60f, stone);
            b.CoastRamp(146f, -160f, 124f, -160f, stone, CityVehicleType.AttackBoat);
            b.CoastRamp(-36f, -180f, -14f, -180f, stone, CityVehicleType.AttackBoat);
            b.CoastRamp(238f, -60f, 272f, -60f, stone);
            b.CoastRamp(238f, 140f, 272f, 140f, stone, CityVehicleType.AttackBoat);

            int home = b.Point("Little Havana", -229f, -106f, 0, 12f, 18f, 90f);
            int ball = b.Point("Ballpark", -230f, -226f, -1, 10f);
            int brickell = b.Point("Brickell", -74f, -148f, -1, 10f);
            int villa = b.Point("Villa", VILLA_X, VILLA_Z + 34f, -1, 9f);
            int wynwood = b.Point("Wynwood", -196f, 204f, -1, 10f);
            int overtown = b.Point("Overtown", -196f, 52f, -1, 10f);
            int downtown = b.Point("Downtown", -82f, 20f, -1, 10f);
            int park = b.Point("Bayfront Park", -56f, 100f, -1, 10f);
            int port = b.Point("Port of Miami", PORT_X, 2f, -1, 10f);
            int islands = b.Point("Star Islands", 96f, 160f, -1, 9f);
            int lincoln = b.Point("Lincoln Road", 196f, 158f, -1, 10f);
            int drive = b.Point("Ocean Drive", 212f, -34f, -1, 10f);
            int south = b.Point("South Pointe", 190f, -225f, 1, 12f, 18f, 90f);
            b.Link(home, ball, home, brickell, home, overtown, ball, villa, villa, brickell, brickell, downtown, overtown, downtown, overtown, wynwood, wynwood, park, downtown, park, downtown, port, park, islands, port, drive, islands, lincoln, lincoln, drive, drive, south);
            b.LinkByWater(brickell, south, port, brickell, drive, south);

            FreedomTower(b, white);
            Villa(b, white);
            Port(b, white);
            b.Stadium(-230f, -176f, 0f, 84f, 74f, b.Paint(0x3FA0C4), b.Concrete(0xE6E3DA), grass);
            Hotel(b, 197f, -8f, 0xF7C9CE, 0x3FB5A8, "COLONY");
            Hotel(b, 197f, 92f, 0xBFE6DC, 0xF0749A, "CLEVELANDER");
            Hotel(b, 197f, -114f, 0xF9E6B0, 0x4F8AD0, "BREAKWATER");
            b.Skyscraper(-58f, -18f, 22f, 24f, 104f, b.Glass(0x4F8AA0), white, 2);
            b.Skyscraper(-106f, 28f, 24f, 22f, 92f, b.Glass(0x8FC4CC), white, 1);
            b.Skyscraper(-52f, -128f, 22f, 22f, 88f, b.Glass(0x5F9AB0), white, 3);
            b.Skyscraper(-52f, -176f, 20f, 24f, 74f, b.Windows(0xF4EEE2), white, 1);
            b.Skyscraper(-104f, -176f, 22f, 22f, 96f, b.Glass(0x3F6F8A), white, 2);
            b.FerrisWheel(-50f, 78f, 90f, 21f, white, b.Paint(0xF0749A));
            b.Fountain(-58f, 124f, 6f, stone);
            Lifeguards(b, white);
            b.Market(-178f, 226f, 0f, 1, 4, 0xF08AA8, 0x3FB5A8, 0xF2C23A, 0xF0745A);
            foreach (var spot in new[] { new V3(6f, -130f, 30f), new V3(20f, -200f, 80f), new V3(104f, -120f, 200f), new V3(8f, 80f, 160f), new V3(118f, 100f, 20f), new V3(290f, -130f, 340f), new V3(300f, 40f, 10f), new V3(66f, 116f, 90f), new V3(12f, 230f, 140f) })
                b.SailBoat(spot.X, spot.Y, spot.Z, b.Random.Pick(0xF8F4EA, 0xF08AA8, 0x3FB5A8));

            b.Vehicles(home, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(south, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(downtown, CityVehicleType.Tank);
            b.Vehicles(lincoln, CityVehicleType.Tank);
            b.Vehicles(wynwood, CityVehicleType.Apc);
            b.Vehicles(overtown, CityVehicleType.Quad);
            b.Vehicles(brickell, CityVehicleType.Jeep);
            b.Vehicles(villa, CityVehicleType.Quad);
            b.Vehicles(drive, CityVehicleType.Apc);
            b.Vehicles(port, CityVehicleType.ArmedJeep);
            b.Vehicles(park, CityVehicleType.Quad);
            b.VehicleAt(CityVehicleType.TransportHelicopter, -280f, -86f + 34f, 90f);
            b.VehicleAt(CityVehicleType.TransportHelicopter, 236f, -200f, 0f);
            b.VehicleAt(CityVehicleType.AttackHelicopter, PORT_X + 22f, -50f, 0f);
            b.Turret(CityTurretType.AntiAir, 226f, -150f, 90f);
            b.Turret(CityTurretType.MachineGun, 240f, -34f, 90f);
            b.Turret(CityTurretType.AntiTank, 158f, 30f, 270f);
            b.Turret(CityTurretType.AntiTank, -52f, 34f, 90f);
            b.Turret(CityTurretType.AntiAir, -40f, 96f, 90f);
            b.Turret(CityTurretType.MachineGun, 110f, 148f, 270f);
            b.Turret(CityTurretType.MachineGun, PORT_X + 18f, 32f, 90f);
            b.Turret(CityTurretType.AntiAir, -246f, -70f, 180f);

            foreach (var road in new[] { biscayne, ocean, collins })
                b.Avenue(road, CityTree.Palm, 15f, 3f, 1.1f);
            b.Bus(-84f, 120f, 0f, 0xF2C23A);
            b.Bus(176f, 50f, 0f, 0x3FB5A8);
            b.Life(grass, CityTree.Palm, 0.24f, new[] { 0xF7C9CE, 0xF0EDE4, 0x3FB5A8, 0xB9BEC2, 0x26282B, 0xC23B30, 0xF2C23A }, b.Planter, b.FoodCart, b.Bicycles, b.Kiosk);
            b.Scatter(50, -54f, 102f, 50f, 7f, (x, z) => b.Tree(CityTree.Palm, x, z, 1f), InPark);
            b.Scatter(70, 226f, 60f, 290f, 7f, (x, z) => b.Tree(CityTree.Palm, x, z, 1.1f), InLummus);
            b.Scatter(50, VILLA_X, VILLA_Z, 62f, 7f, (x, z) => b.Tree(b.Random.Pick(CityTree.Palm, CityTree.Banyan, CityTree.Cypress), x, z, 1f), InVilla);
            b.Scatter(40, 66f, 160f, 66f, 7f, (x, z) => b.Tree(CityTree.Palm, x, z, 1f), (x, z) => Shore(x, z) > 2f);

            b.Map.Radius = 326f;
            b.Map.Sky = new CitySky { Sun = 0xFFF2DA, SunPitch = 44f, SunYaw = 130f, Sky = 0x5FB4EA, Fog = 0xD3E6EE, FogDensity = 0.001f };
            b.Map.Eye = new V3(262f, 24f, -84f);
            b.Map.Target = new V3(176f, 10f, 20f);
            return b.Finish();
        }

        private static void FreedomTower(CityBuilder b, int white)
        {
            int wall = b.Windows(0xF0D48C, 0x6A6A5A), trim = b.Paint(0xF6E6B8), roof = b.Concrete(0xD0BC8C);
            b.Landmark(-108f, 76f, 270f, 32f, 28f, () =>
            {
                b.Hall(0f, -1f, 0f, 30f, 13f, 26f, wall, roof);
                b.Slab(0f, 11f, -13f, 30.6f, 0.8f, 0.7f, trim, false);
                b.Hall(0f, 12f, 1f, 15f, 42f, 15f, wall, roof);
                b.Box(0f, 54f, 1f, 16f, 1f, 16f, trim);
                b.Box(0f, 55f, 1f, 11f, 8f, 11f, wall, roof);
                b.Cylinder(0f, 63f, 1f, 4f, 6f, trim, 8);
                b.Dome(0f, 69f, 1f, 3.8f, 3f, b.Paint(0xC9883A), 8);
                b.Cylinder(0f, 72f, 1f, 0.15f, 6f, white, 6, false);
                foreach (float sx in new[] { -1f, 1f })
                    foreach (float sz in new[] { -1f, 1f })
                        b.Taper(sx * 6.6f, 55f, 1f + sz * 6.6f, 1.4f, 1.4f, 5f, 0.3f, 0.3f, trim, -1, 0f, false);
            });
        }

        private static void Villa(CityBuilder b, int white)
        {
            int wall = b.Windows(0xF0E0BC, 0x6A7A7A), tiles = b.RoofTiles(0xC07048), stone = b.Stone(0xE0D3B8), water = b.Paint(0x5FB0B8), hedge = b.Paint(0x4F8040);
            b.Landmark(VILLA_X, VILLA_Z - 10f, 0f, 46f, 26f, () =>
            {
                b.Hall(0f, -1f, 3f, 22f, 9.6f, 15f, wall, stone);
                b.Gable(0f, 8.6f, 3f, 23f, 16f, 2.6f, tiles, wall, 0f);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Hall(side * 17f, -1f, 0f, 11f, 13f, 20f, wall, stone);
                    b.Taper(side * 17f, 12f, 0f, 12.4f, 21.4f, 3f, 2f, 10f, tiles);
                }
                for (int i = 0; i < 5; i++)
                {
                    b.Cylinder(-9.2f + i * 4.6f, -0.5f, -7f, 0.4f, 5f, white, 10);
                    if (i < 4)
                        b.Arch(-6.9f + i * 4.6f, 4.2f, -7f, 1.9f, 1.6f, 0.4f, 0.6f, white, 0f, 10, false);
                }
                b.Box(0f, 6f, -5.8f, 21f, 0.5f, 3f, white);
            });
            b.Landmark(VILLA_X, VILLA_Z + 15f, 0f, 30f, 14f, () =>
            {
                b.Box(0f, -0.5f, 0f, 24f, 0.95f, 8f, stone);
                b.Box(0f, 0.2f, 0f, 23f, 0.35f, 7f, water, -1, 0f, false);
                foreach (float side in new[] { -6f, 6f })
                    foreach (float along in new[] { -9f, 0f, 9f })
                        b.Box(along, -0.5f, side, 7f, 1.5f, 0.9f, hedge);
            });
        }

        private static void Port(CityBuilder b, int white)
        {
            int color = b.Corrugated(0xD0D3D2);
            b.Landmark(PORT_X - 18f, -30f, 90f, 34f, 18f, () => { b.Hall(0f, -1f, 0f, 32f, 9f, 16f, b.Glass(0x8FC4CC), white); b.Gable(0f, 8f, 0f, 33f, 17f, 3f, color, white); b.Sign("PORT", 0f, 5.6f, -8.4f, 0f, 1.6f, b.Paint(0xF0749A)); });
            b.HarborCrane(PORT_X + 26f, -40f, 90f, 0xE9742E);
            for (int i = 0; i < 4; i++)
                b.Container(PORT_X + 12f, -66f + i * 10f, 90f, b.Random.Pick(0xC9483A, 0x2F7AA8, 0xE9A23A, 0x3F9A6C), b.Random.Range(1, 4));
            Cruise(b, 16f, -64f, 0f);
            b.Ship(122f, -58f, 0f, 70f, 0x35506A, true);
        }

        /// <summary>
        /// A white cruise ship with a slide on its top
        /// </summary>
        internal static void Cruise(CityBuilder b, float x, float z, float yaw)
        {
            int hull = b.Paint(0xF6F4EE), blue = b.Paint(0x2F5F9A), glass = b.Paint(0x4A6070), red = b.Paint(0xD0383A), deck = b.Paint(0xB99A6C), pool = b.Paint(0x4FB0D0), yellow = b.Paint(0xF2C23A);
            b.At(x, 0f, z, yaw, () =>
            {
                b.Box(0f, -3f, 4f, 15f, 8.6f, 74f, hull);
                b.Box(0f, -3f, -35.6f, 11f, 9f, 6f, hull);
                b.Box(0f, -3f, -40f, 6.4f, 9.4f, 4f, hull);
                b.Box(0f, -3f, -43f, 2.4f, 9.8f, 3f, hull);
                b.Box(0f, 1f, 4f, 15.1f, 0.8f, 74.1f, blue, -1, 0f, false);
                for (int floor = 0; floor < 5; floor++)
                {
                    float length = 64f - floor * 4f, y = 5.6f + floor * 2.8f;
                    b.Box(0f, y, 5f + floor, 14.6f - floor * 0.3f, 2.8f, length, hull);
                    foreach (float side in new[] { -1f, 1f })
                        for (float along = -length / 2f + 2f; along < length / 2f - 1f; along += 3f)
                        {
                            b.Box(side * (7.32f - floor * 0.15f), y + 0.9f, 5f + floor + along, 0.08f, 1.4f, 2.1f, glass, -1, 0f, false);
                            b.Box(side * (7.5f - floor * 0.15f), y + 0.1f, 5f + floor + along, 0.5f, 0.7f, 2.7f, hull, -1, 0f, false);
                        }
                }
                b.Box(0f, 19.6f, -14f, 15.4f, 2.8f, 6f, hull);
                b.Box(0f, 20.4f, -17.05f, 15f, 1.2f, 0.1f, glass, -1, 0f, false);
                b.Box(0f, 19.6f, 10f, 12.6f, 0.2f, 38f, deck, -1, 0f, false);
                b.Box(0f, 19.7f, 2f, 6f, 0.25f, 9f, pool, -1, 0f, false);
                b.Taper(0f, 19.6f, 24f, 6f, 9f, 8f, 4.6f, 6f, red);
                foreach (float side in new[] { -2.2f, 2.2f })
                    b.Beam(new V3(side, 27f, 24f), new V3(side * 2.6f, 29f, 27f), 1f, 1f, red, false);
                for (int i = 0; i < 12; i++)
                    b.Beam(new V3(CityMath.Sin(i * 50f) * 3f, 26f - i * 0.5f, 13f + CityMath.Cos(i * 50f) * 3f), new V3(CityMath.Sin(i * 50f + 50f) * 3f, 25.5f - i * 0.5f, 13f + CityMath.Cos(i * 50f + 50f) * 3f), 1f, 0.5f, yellow, false);
                foreach (float side in new[] { -7.8f, 7.8f })
                    for (int i = 0; i < 6; i++)
                        b.Box(side, 6f, -12f + i * 8f, 1.3f, 1.4f, 5f, b.Paint(0xE9742E), -1, 0f, false);
            });
        }

        /// <summary>
        /// One of the old hotels with round corners and a tall sign in the middle
        /// </summary>
        private static void Hotel(CityBuilder b, float x, float z, int color, int accent, string name)
        {
            int wall = b.Windows(color, 0x5A7A84), plain = b.Plaster(color), bright = b.Paint(accent), white = b.Paint(0xF8F4EA);
            b.Landmark(x, z, 270f, 24f, 15f, () => { }, -1);
            b.OnGround(x, z, 270f, () =>
            {
                b.Hall(0f, -1f, 1f, 22f, 18.5f, 12f, wall, white);
                foreach (float y in new[] { 4.4f, 8f, 11.6f, 15.2f })
                    b.Slab(0f, y, -5f, 22.4f, 0.35f, 0.9f, bright, false);
                b.Box(0f, 4.6f, -6.2f, 2.4f, 21f, 1.8f, plain);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Box(side * 1.5f, 4.6f, -6.2f, 0.4f, 18f, 1.4f, bright, -1, 0f, false);
                    b.Box(side * 8f, 17.5f, -4.6f, 5f, 1.8f, 0.8f, plain);
                }
                for (int i = 0; i < name.Length; i++)
                    b.Sign(name.Substring(i, 1), 0f, 22.6f - i * 17f / name.Length, -7.15f, 0f, Math.Min(1.8f, 15f / name.Length), bright);
                b.Box(0f, 3.2f, -7.2f, 18f, 0.35f, 4f, white);
                foreach (float side in new[] { -8f, 8f })
                    b.Cylinder(side, -0.5f, -8.8f, 0.25f, 3.8f, white, 8);
            });
        }

        private static void Lifeguards(CityBuilder b, int white)
        {
            int[] colors = { b.Paint(0xF0749A), b.Paint(0x3FB5A8), b.Paint(0xF2C23A), b.Paint(0x8A6AD0), b.Paint(0xF0745A) };
            for (int i = 0; i < 6; i++)
            {
                float x = 246f, z = -212f + i * 88f;
                int first = colors[i % 5], second = colors[(i + 2) % 5];
                b.OnGround(x, z, 270f, () =>
                {
                    foreach (float sx in new[] { -1.8f, 1.8f })
                        foreach (float sz in new[] { -1.8f, 1.8f })
                            b.Box(sx, -0.8f, sz, 0.3f, 2.8f, 0.3f, white);
                    b.Box(0f, 1.9f, 0f, 5.4f, 0.25f, 5.4f, white);
                    b.Ramp(0f, -0.6f, -5f, 1.6f, 2.7f, 4.8f, white);
                    b.Box(0f, 2.1f, 0.9f, 3.6f, 2.5f, 2.8f, first);
                    b.Box(0f, 2.8f, -0.55f, 2.4f, 1.1f, 0.12f, b.Paint(0x3A4A56), -1, 0f, false);
                    b.Taper(0f, 4.6f, 0.5f, 5.4f, 5f, 1.1f, 2.4f, 1.8f, second);
                    b.Box(0f, 5.7f, 0.5f, 0.1f, 2f, 0.1f, white, -1, 0f, false);
                });
                b.Reserve(x, z, 9f, 7f);
            }
            int[] cloths = { colors[0], colors[1], colors[2], white };
            b.Scatter(80, 246f, 40f, 290f, 6f, (x, z) => b.OnGround(x, z, b.Random.Range(0f, 360f), () =>
            {
                b.Cylinder(0f, -0.2f, 0f, 0.06f, 2.5f, white, 6, false);
                b.Round(0f, 2f, 0f, 8, b.Random.Pick(cloths), false, 1.6f, 0f, 1f, 0.4f, 0f, 0.6f);
                b.Box(1.2f, 0f, 0f, 0.8f, 0.1f, 1.9f, b.Random.Pick(cloths), -1, 0f, false);
            }), (x, z) => x > 236f && b.Height(x, z) > 0.8f && b.Height(x, z) < 4.4f);
        }
    }
}

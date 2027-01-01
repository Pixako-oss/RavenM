using System;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Midtown Manhattan between its two rivers: the real avenues and the best known streets, with Broadway across them.
    /// The harbor with the statue is much closer than it should be.
    /// </summary>
    public static class NewYork
    {
        // From west to east, and from north to south
        private const float EIGHTH = -150f, SEVENTH = -92f, SIXTH = -34f, FIFTH = 24f, PARK = 84f, THIRD = 144f, FIRST = 214f;
        private const float S59 = 120f, S50 = 34f, S42 = -50f, S34 = -130f, S23 = -215f;

        public static CityMap Build()
        {
            var b = new CityBuilder("new_york", "New York", 1624);
            b.Grows(CityTree.Round, CityTree.Round, CityTree.Round, CityTree.Plane);
            int paving = b.Paving(0xAEABA4), grass = b.Grass(), stone = b.Stone(0xC9C0AE), trim = b.Paint(0xBDB4A2), bed = b.Dirt(0x6D6A55, 0x57563F), path = b.Dirt(0xC6B594, 0xB3A07E);
            float InPark(float x, float z) => CityMath.Smooth(132f, 150f, z) * (1f - CityMath.Smooth(300f, 325f, z)) * CityMath.Smooth(-139f, -122f, x) * (1f - CityMath.Smooth(-4f, 12f, x));
            float Lake(float x, float z) => (float)Math.Sqrt((x + 95f) * (x + 95f) / 2.2f + (z - 248f) * (z - 248f));
            float Island(float x, float z) => (float)Math.Sqrt((x + 190f) * (x + 190f) + (z + 344f) * (z + 344f));
            b.Landscape((x, z) =>
            {
                float land = CityBuilder.Coast(z, -293f, -289f) * CityBuilder.Coast(x, -289f, -285f) * (1f - CityBuilder.Coast(x, 285f, 289f));
                land = Math.Max(land, CityBuilder.Coast(x, 351f, 355f));
                land = Math.Max(land, 1f - CityMath.Smooth(27f, 31f, Island(x, z)));
                float height = CityMath.Lerp(-7f, 5f, land) + InPark(x, z) * 6f * CityMath.Fractal(x / 50f, z / 50f, 4, 3);
                return CityMath.Lerp(-2.5f, height, CityMath.Smooth(15f, 24f, Lake(x, z)));
            }, paving);
            b.Cover(bed, (x, z, h) => h < 1f);
            b.Cover(grass, (x, z, h) => InPark(x, z) > 0.1f && h > 0.4f || Island(x, z) < 22f);

            var brownstone = new CityStyle
            {
                Walls = new[] { b.Brick(0x8C4B38), b.Brick(0x6F4034, 0x8A7A6C), b.Brick(0xA8674A), b.Brick(0xB59A7C, 0xD0C5B0) },
                Shops = new[] { b.Shops(0x3A3A3E, 0xB33A32), b.Shops(0x4A3B2E, 0x2F6B4A), b.Shops(0x2A3850, 0xD9A93A), b.Shops(0x5B2A2A, 0xE0DACB) },
                Signs = new[] { "DELI", "PIZZA", "BAGELS", "DINER", "BAR", "HOTEL", "BOOKS", "JAZZ", "LIQUOR", "NEWS", "TAXI", "COFFEE" },
                Roofs = new[] { b.Paint(0x6B6864), b.Paint(0x57585A) }, Trim = trim, Inside = b.Brick(0x8C4B38),
                MinFloors = 4, MaxFloors = 7, MinWidth = 12f, MaxWidth = 18f, MinDepth = 11f, MaxDepth = 14f,
                Sidewalk = 4.5f, Behind = 0.8f, FireEscapes = 0.6f, Tanks = 0.45f, Coolers = 0.12f, Alleys = 0.2f,
            };
            var tower = new CityStyle
            {
                Walls = new[] { b.Windows(0xB5A68C), b.Windows(0x86796C), b.Windows(0xC4B59C), b.Windows(0x9C6B52) }, Shops = brownstone.Shops, Signs = brownstone.Signs,
                Roofs = brownstone.Roofs, Trim = trim, Inside = b.Plaster(0xC9C2B2), MinFloors = 9, MaxFloors = 20,
                MinWidth = 16f, MaxWidth = 22f, MinDepth = 14f, MaxDepth = 17f, Sidewalk = 4.5f, Tanks = 0.5f,
            };
            var glass = new CityStyle
            {
                Walls = new[] { b.Glass(0x54717F), b.Glass(0x41545E, 0x5A6468), b.Glass(0x7C98A6) }, Roofs = brownstone.Roofs, Trim = b.Paint(0x9BA2A6), Inside = b.Plaster(0xD5D5D0),
                MinFloors = 10, MaxFloors = 22, Window = CityWindow.Lines, Sidewalk = 4.5f,
            };
            brownstone.Others = new[] { tower, tower, glass };
            brownstone.Mix = 0.42f;
            b.Horizon(paving, tower, 0.3f);
            b.NoHouses = (x, z) => InPark(x, z) > 0.01f;

            int asphalt = b.Asphalt;
            b.Road(15f, brownstone, asphalt, paving, EIGHTH, -262f, EIGHTH, 320f);
            b.Road(15f, brownstone, asphalt, paving, SEVENTH, -262f, SEVENTH, S59);
            b.Road(15f, brownstone, asphalt, paving, SIXTH, -262f, SIXTH, S59);
            var fifth = b.Road(15f, brownstone, asphalt, paving, FIFTH, S23, FIFTH, 320f);
            b.Road(15f, brownstone, asphalt, paving, PARK, -262f, PARK, S42);
            var park = b.Road(18f, brownstone, asphalt, paving, PARK, 12f, PARK, 320f);
            b.Road(13f, brownstone, asphalt, paving, THIRD, -262f, THIRD, 320f);
            b.Road(13f, brownstone, asphalt, paving, FIRST, -262f, FIRST, 320f);
            foreach (float street in new[] { S59, S50, S42, S34, S23 })
                b.Road(street == S42 || street == S59 ? 15f : 13f, brownstone, asphalt, paving, -266f, street, 266f, street);
            b.Road(12f, null, asphalt, paving, -266f, 320f, -266f, -266f, 266f, -266f, 266f, 320f);
            b.Road(13f, brownstone, asphalt, paving, EIGHTH, S59, SEVENTH, -20f, SIXTH, S34, FIFTH, S23, 74f, -262f);
            b.RoundPlaza(-68f, 212f, 15f, path);

            b.Bridge(280f, S23, 361f, S23, 14f, 2.4f, b.Concrete(), stone);
            b.Cables(280f, S23, 361f, S23, 14f, 6f, 28f, 0.25f, b.Material(CityTexture.Stone, 0xB59B7C, 0, 3f), b.Paint(0x6E6A62), true);
            b.CoastRamp(-121f, -281f, -121f, -300f, stone);
            b.CoastRamp(60f, -281f, 60f, -300f, stone, CityVehicleType.AttackBoat);
            b.Quay(stone, 5f, -287f, 384f, -287f, -291f, 287f, -291f, 287f, 384f);
            b.Quay(stone, 5f, 353f, -384f, 353f, 384f);

            int circle = b.Point("Columbus Circle", EIGHTH, S59, 0, 14f);
            int green = b.Point("Central Park", -68f, 212f, -1, 14f);
            int times = b.Point("Times Square", SEVENTH, -18f, -1, 13f);
            int rock = b.Point("Rockefeller Center", -5f, 60f, -1, 12f);
            int grand = b.Point("Grand Central", PARK, S42 + 2f, -1, 12f);
            int empire = b.Point("Empire State", FIFTH, S34, -1, 12f);
            int nations = b.Point("United Nations", 238f, 0f, -1, 12f);
            int flatiron = b.Point("Flatiron", 34f, -208f, 1, 13f, 18f, 110f);
            int battery = b.Point("Battery Park", -121f, -240f, -1, 15f, 18f, 75f);
            b.Link(circle, green, circle, times, circle, rock, green, rock, times, rock, times, empire, rock, grand, grand, empire, grand, nations, empire, flatiron, nations, flatiron, grand, flatiron, empire, battery, flatiron, battery, times, battery);
            b.LinkByWater(battery, flatiron);

            int limestone = b.Windows(0xC6BBA4), silver = b.Paint(0xB9BEC0);
            // The Empire State Building, the one with the shining top, and the slab above the ice rink
            b.Skyscraper(-5f, -157f, 32f, 34f, 118f, limestone, trim, 4, 30f);
            Chrysler(b, 114f, -76f, silver);
            b.Skyscraper(-5f, 84f, 30f, 15f, 96f, limestone, trim, 2);
            b.At(-5f, b.Height(-5f, 76f), 75.6f, 0f, () => b.Statue(0f, 0f, 0f, 4.5f, stone, b.Paint(0xD9A93A)));
            b.Skyscraper(238f, -22f, 9f, 24f, 74f, b.Glass(0x5E8C9A), b.Paint(0xD8D8D2), 1);
            b.Skyscraper(-190f, -92f, 26f, 26f, 104f, b.Glass(0x41545E), b.Paint(0x4A5358), 1);
            b.Skyscraper(-5f, -14f, 26f, 24f, 116f, b.Glass(0x7FA3B0), silver, 2, 24f);
            b.Skyscraper(-182f, 146f, 24f, 24f, 92f, b.Glass(0x4C626C), b.Paint(0x59646A), 1);
            b.Skyscraper(-90f, 92f, 14f, 14f, 138f, b.Glass(0x86A7B4), silver, 1);
            b.Screens(-122f, 6f, 0f, 21f, 58f, "RAVEN", "LIVE", "NEWS", "SHOW");
            b.Screens(-62f, -24f, 0f, 19f, 48f, "NYC", "MUSICAL", "OPEN", "WOW");
            b.Screens(-122f, -28f, 0f, 19f, 40f, "HOTEL", "MOVIE", "TICKETS", "COLA");
            Station(b, PARK, -18f, stone);
            Library(b, 1f, -84f, stone);
            Flatiron(b, 24f, -246f, stone, trim);
            b.Statue(-131f, 139f, 45f, 9f, stone, b.Paint(0x6E7F78));
            Liberty(b, -190f, -344f, stone);
            b.Fountain(-38f, 172f, 6f, stone);

            b.Vehicles(circle, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(flatiron, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.VehicleAt(CityVehicleType.TransportHelicopter, -188f, 92f, 180f);
            b.VehicleAt(CityVehicleType.TransportHelicopter, 114f, -240f, 0f);
            b.Vehicles(battery, CityVehicleType.Jeep);
            b.Vehicles(grand, CityVehicleType.Apc);
            b.Vehicles(nations, CityVehicleType.Jeep);
            b.Vehicles(times, CityVehicleType.ArmedJeep);
            b.VehicleAt(CityVehicleType.Quad, -50f, 214f, 0f);
            b.Turret(CityTurretType.MachineGun, -80f, 200f, 180f);
            b.Turret(CityTurretType.AntiAir, -52f, 228f, 0f);
            b.Turret(CityTurretType.AntiTank, -160f, 102f, 160f);
            b.Turret(CityTurretType.AntiTank, 10f, -196f, 340f);
            b.Metro(-134f, 108f, 90f, "SUBWAY");
            b.Metro(-104f, -40f, 0f, "SUBWAY");
            b.Metro(40f, -146f, 0f, "SUBWAY");
            b.Metro(68f, -38f, 90f, "SUBWAY");

            b.Avenue(park, CityTree.Round, 14f, 2.6f, 0.75f);
            b.Avenue(fifth, CityTree.Round, 20f, 2.6f, 0.7f);
            b.Life(grass, CityTree.Round, 0.22f, new[] { 0xE8B52C, 0xE8B52C, 0xE8B52C, 0x2B2D30, 0xC9CBCB, 0x7A2E2A }, b.Hydrant, b.FoodCart, b.Kiosk);
            b.Bus(-26f, -90f, 0f, 0xD9DDE0);
            b.Bus(120f, 37f, 90f, 0xD9DDE0);
            b.Scatter(420, -64f, 228f, 100f, 5f, (x, z) => b.Tree(CityTree.Round, x, z, 1.15f), (x, z) => InPark(x, z) > 0.5f && b.Height(x, z) > 3f && (x + 68f) * (x + 68f) + (z - 212f) * (z - 212f) > 700f);
            b.Scatter(60, -64f, 228f, 90f, 3f, (x, z) => b.Bench(x, z, b.Random.Range(0f, 360f)), (x, z) => InPark(x, z) > 0.7f && b.Height(x, z) > 3f);

            b.Map.Radius = 310f;
            b.Map.Sky = new CitySky { Sun = 0xFFEFD6, SunPitch = 44f, SunYaw = 20f, Fog = 0xC2CDD8, FogDensity = 0.0013f };
            b.Map.Eye = new V3(-80f, 62f, 262f);
            b.Map.Target = new V3(10f, 62f, -60f);
            return b.Finish();
        }

        private static void Chrysler(CityBuilder b, float x, float z, int silver)
        {
            b.Skyscraper(x, z, 26f, 26f, 92f, b.Windows(0xBFC0BC), b.Paint(0x8E9192), 3);
            int dark = b.Paint(0x3A4246);
            b.OnGround(x, z, 0f, () =>
            {
                // Arches of steel that get smaller, with windows like rays
                float y = 92f, w = 14f;
                for (int i = 0; i < 5; i++)
                {
                    b.Taper(0f, y, 0f, w, w, 5f, w * 0.8f, w * 0.8f, silver, -1, 0f, false);
                    for (int side = 0; side < 4; side++)
                    {
                        float wide = w, up = y;
                        b.At(0f, 0f, 0f, side * 90f, () =>
                        {
                            b.Disc(0f, up + 1f, -wide / 2f - 0.1f, wide * 0.42f, silver, 14);
                            for (int ray = -2; ray <= 2; ray++)
                                b.Beam(new V3(CityMath.Sin(ray * 32f) * wide * 0.2f, up + 1f + CityMath.Cos(ray * 32f) * wide * 0.2f, -wide / 2f - 0.15f), new V3(CityMath.Sin(ray * 32f) * wide * 0.34f, up + 1f + CityMath.Cos(ray * 32f) * wide * 0.34f, -wide / 2f - 0.15f), wide * 0.07f, 0.1f, dark, false);
                        });
                    }
                    y += 4.2f;
                    w *= 0.78f;
                }
                b.Taper(0f, y, 0f, w, w, 28f, 0.1f, 0.1f, silver, -1, 0f, false);
            });
        }

        /// <summary>
        /// Grand Central: three tall arches, a clock with figures, and a hall that is open on both sides.
        /// </summary>
        private static void Station(CityBuilder b, float x, float z, int stone)
        {
            int wall = b.Material(CityTexture.Stone, 0xD2C7AE, 0, 2.6f), trim = b.Paint(0xDCD2BB), glass = b.Paint(0x4A6A78), dark = b.Paint(0x2E3336), gold = b.Paint(0xD9A93A), green = b.Paint(0x6FA08B);
            b.Landmark(x, z, 0f, 40f, 38f, () =>
            {
                foreach (float face in new[] { 0f, 180f })
                {
                    b.At(0f, 0f, 0f, face, () =>
                    {
                        const float F = -17f;
                        foreach (float side in new[] { -1f, 1f })
                        {
                            b.Box(side * 16.6f, -1f, F, 5.6f, 17f, 2.4f, wall);
                            b.Box(side * 5.4f, -1f, F, 2.8f, 17f, 2.4f, wall);
                            foreach (float pair in new[] { -0.6f, 0.6f })
                            {
                                b.Cylinder(side * 5.4f + pair, 0.5f, F - 1.6f, 0.45f, 12f, trim, 10, false);
                                b.Cylinder(side * 15f + pair, 0.5f, F - 1.6f, 0.45f, 12f, trim, 10, false);
                            }
                        }
                        foreach (float gate in new[] { -10.3f, 0f, 10.3f })
                        {
                            float half = gate == 0f ? 4f : 3.5f;
                            b.Box(gate, 9.6f, F, half * 2f + 0.2f, 6.4f, 2.4f, wall);
                            b.Panel(new V3(gate - half, 4.2f, F), new V3(gate - half, 9.6f, F), new V3(gate + half, 9.6f, F), new V3(gate + half, 4.2f, F), glass);
                            b.Disc(gate, 9.5f, F - 1.25f, half * 0.95f, glass, 16);
                            b.Arch(gate, 9.5f, F - 1.3f, half, half, 0.5f, 0.6f, trim, 0f, 10, false);
                            for (float bar = -half + 1f; bar < half; bar += 1f)
                                b.Box(gate + bar, 4.2f, F - 0.1f, 0.14f, 5.4f, 0.14f, dark, -1, 0f, false);
                            b.Box(gate, 4f, F - 0.6f, half * 2f, 0.4f, 1.4f, dark, -1, 0f, false);
                        }
                        b.Box(0f, 16f, F, 39.6f, 1.4f, 4f, trim);
                        b.Box(0f, 17.4f, F + 0.4f, 12f, 2f, 2.4f, trim, -1, 0f, false);
                        b.Disc(0f, 19.4f, F - 1f, 2f, trim, 16);
                        b.Disc(0f, 19.4f, F - 1.05f, 1.6f, gold, 16);
                        b.Disc(0f, 19.4f, F - 1.1f, 1.2f, b.Paint(0x35506A), 16);
                        foreach (float side in new[] { -3.4f, 0f, 3.4f })
                            b.Taper(side, side == 0f ? 21f : 19.4f, F + 0.4f, 1.8f, 1.2f, 3f, 0.6f, 0.6f, trim, -1, 0f, false);
                    });
                }
                foreach (float side in new[] { -1f, 1f })
                    b.Box(side * 18.6f, -1f, 0f, 1.4f, 17f, 32f, wall);
                b.Taper(0f, 16f, 0f, 38f, 31f, 4f, 33f, 26f, green);
                b.Box(0f, 15.5f, 0f, 38f, 0.5f, 33f, b.Paint(0x7FA6A0));
                // The desk with the clock in the middle of the hall
                b.Round(0f, 0f, 0f, 12, b.Planks(0x7A5638), true, 2.2f, 0f, 2.2f, 1.2f);
                b.Round(0f, 1.2f, 0f, 8, gold, false, 0.4f, 0f, 0.3f, 1.6f, 0.7f, 1.9f, 0.7f, 2.7f, 0.1f, 3f);
                foreach (float side in new[] { -12f, 12f })
                {
                    foreach (float end in new[] { -6f, 0f, 6f })
                        b.Box(side, 0f, end, 3.4f, 0.9f, 0.7f, b.Planks(0x7A5638));
                }
            });
            b.KeepClear(x, z, 26f, 46f);
        }

        private static void Library(CityBuilder b, float x, float z, int stone)
        {
            b.DomeHall(x, z, 270f, 34f, 18f, 11f, 0f, b.Material(CityTexture.Stone, 0xDCD4C2, 0, 2.6f), b.Paint(0xE6DFD0), stone);
        }

        /// <summary>
        /// The narrow triangle between two streets
        /// </summary>
        private static void Flatiron(CityBuilder b, float x, float z, int stone, int trim)
        {
            int wall = b.Windows(0xC9BA9C);
            b.Landmark(x, z, 180f, 18f, 30f, () =>
            {
                for (int part = 0; part < 3; part++)
                {
                    float bottom = part == 0 ? -1f : part == 1 ? 6f : 41f, top = part == 0 ? 6f : part == 1 ? 41f : 48f, grow = part == 1 ? 0f : 0.35f;
                    int surface = part == 1 ? wall : part == 0 ? stone : wall;
                    V3 L(float y) => new V3(-8.5f - grow, y, 14f + grow);
                    V3 R(float y) => new V3(8.5f + grow, y, 14f + grow);
                    V3 Nl(float y) => new V3(-1.2f - grow, y, -14f - grow);
                    V3 Nr(float y) => new V3(1.2f + grow, y, -14f - grow);
                    b.Panel(L(bottom), L(top), Nl(top), Nl(bottom), surface);
                    b.Panel(Nl(bottom), Nl(top), Nr(top), Nr(bottom), surface);
                    b.Panel(Nr(bottom), Nr(top), R(top), R(bottom), surface);
                    b.Panel(R(bottom), R(top), L(top), L(bottom), surface);
                    b.Panel(Nl(top), L(top), R(top), Nr(top), trim);
                    if (part == 1)
                        continue;
                    b.Panel(L(top - 1f) + new V3(-0.6f, 0f, 0.6f), L(top) + new V3(-0.6f, 0f, 0.6f), Nl(top) + new V3(-0.6f, 0f, -0.6f), Nl(top - 1f) + new V3(-0.6f, 0f, -0.6f), trim);
                    b.Panel(Nr(top - 1f) + new V3(0.6f, 0f, -0.6f), Nr(top) + new V3(0.6f, 0f, -0.6f), R(top) + new V3(0.6f, 0f, 0.6f), R(top - 1f) + new V3(0.6f, 0f, 0.6f), trim);
                }
                // Boxes that follow the shape, for the bullets
                for (int i = 0; i < 7; i++)
                {
                    float at = -12f + i * 4f;
                    b.Box(0f, -1f, at, 2f + (at + 14f) * 0.52f, 48.5f, 4f, stone);
                }
            });
        }

        private static void Liberty(CityBuilder b, float x, float z, int stone)
        {
            int copper = b.Paint(0x76A794), dark = b.Paint(0x628F7E), gold = b.Paint(0xE6B73A);
            b.OnGround(x, z, 20f, () =>
            {
                for (int i = 0; i < 8; i++)
                    b.Taper(CityMath.Sin(i * 45f) * 13f, -1f, CityMath.Cos(i * 45f) * 13f, 9f, 9f, 6f, 7f, 7f, stone, -1, i * 45f + 45f);
                b.Taper(0f, -1f, 0f, 26f, 26f, 6f, 24f, 24f, stone);
                b.Taper(0f, 5f, 0f, 16f, 16f, 20f, 11f, 11f, stone);
                b.Box(0f, 14f, 0f, 14.4f, 1f, 14.4f, stone, -1, 0f, false);
                b.Box(0f, 25f, 0f, 13f, 1.5f, 13f, stone);
                b.Round(0f, 26.5f, 0f, 14, copper, false, 5f, 0f, 4.6f, 4f, 4.2f, 10f, 3.6f, 20f, 3.4f, 24f, 1.4f, 27f);
                // Folds of the robe
                for (int i = 0; i < 12; i++)
                    b.Beam(new V3(CityMath.Sin(i * 30f) * 4.9f, 26.5f, CityMath.Cos(i * 30f) * 4.9f), new V3(CityMath.Sin(i * 30f + 14f) * 3.3f, 49f, CityMath.Cos(i * 30f + 14f) * 3.3f), 0.7f, 0.6f, dark, false);
                b.Round(0f, 51.5f, 0f, 10, copper, false, 1.1f, 0f, 1.2f, 1.2f, 1.7f, 2.4f, 1.8f, 4f, 1.1f, 5.4f, 0f, 5.9f);
                b.Round(0f, 55f, 0f, 12, dark, false, 1.9f, 0f, 2.1f, 0.9f);
                for (int i = 0; i < 7; i++)
                {
                    float angle = -72f + i * 24f;
                    b.Beam(new V3(CityMath.Sin(angle) * 1.8f, 55.6f + CityMath.Cos(angle) * 1f, 0f), new V3(CityMath.Sin(angle) * 4.6f, 55.6f + CityMath.Cos(angle) * 3.6f, 0f), 0.35f, 0.25f, copper, false);
                }
                b.Beam(new V3(2.6f, 48.6f, 0f), new V3(4.4f, 54f, -0.4f), 2f, 2f, copper, false);
                b.Beam(new V3(4.4f, 54f, -0.4f), new V3(5.4f, 62f, -0.5f), 1.4f, 1.4f, copper, false);
                b.Round(5.4f, 62f, -0.5f, 8, copper, false, 0.5f, 0f, 1.8f, 1.8f, 1.8f, 2.4f);
                b.Round(5.4f, 64.4f, -0.5f, 6, gold, false, 0.9f, 0f, 1.2f, 1.2f, 0f, 3.6f);
                b.Beam(new V3(-3f, 48f, -1f), new V3(-4f, 42f, -3.4f), 1.7f, 1.7f, copper, false);
                b.Box(-4f, 41f, -4f, 3f, 5f, 0.9f, dark, -1, 12f, false);
            });
        }
    }
}

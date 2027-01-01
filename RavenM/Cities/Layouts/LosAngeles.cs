using System;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Los Angeles from the pier in the west to the towers in the east, with the hills and their sign in the north.
    /// </summary>
    public static class LosAngeles
    {
        private static readonly float[] RIVER = { 250f, 470f, 246f, 300f, 252f, 120f, 270f, -60f, 268f, -220f, 280f, -384f, 284f, -470f };

        private const float COAST = -262f;

        public static CityMap Build()
        {
            var b = new CityBuilder("los_angeles", "Los Angeles", 1781);
            b.Grows(CityTree.Palm, CityTree.FanPalm);
            b.Grows(CityTree.Pine, CityTree.Eucalyptus, CityTree.StonePine);
            b.Grows(CityTree.Bush, CityTree.Bush, CityTree.Bush, CityTree.Agave);
            b.Meadow = new CityMeadow { Density = 1.2f, Plants = new[] { CityTree.Agave, CityTree.Bush } };
            int sand = b.Sand(0xE3D2A8, 0xD3BF90), paving = b.Paving(0xC9C2B4), grass = b.Grass(0x7C9A4E, 0x688741), dry = b.Dirt(0xB59E6A, 0x8C8250), concrete = b.Concrete(0xC4BEB0), asphalt = b.Asphalt, white = b.Paint(0xF1EEE6), stone = b.Stone(0xDDD2BC), bed = b.Sand(0xA89C78, 0x958A68);
            var river = new CityRiver(RIVER, 3);
            float Hills(float x, float z) => CityMath.Smooth(186f, 330f, z) * (46f + 22f * CityMath.Fractal(x / 70f, z / 70f, 4, 3)) * (1f - CityMath.Smooth(190f, 250f, x));
            b.Landscape((x, z) =>
            {
                float land = 5f + Hills(x, z);
                // The river is a dry channel of concrete that can be driven through.
                land = CityMath.Lerp(1.3f, land, CityMath.Smooth(9f, 24f, river.Distance(x, z)));
                return CityMath.Lerp(-6f, land, CityMath.Smooth(COAST - 30f, COAST + 8f, x));
            }, paving);
            b.Cover(sand, (x, z, h) => x < COAST + 14f);
            b.Cover(bed, (x, z, h) => x < COAST + 14f && h < 0.4f);
            b.Cover(concrete, (x, z, h) => river.Distance(x, z) < 23f);
            b.Cover(dry, (x, z, h) => h > 7.5f && x > COAST + 14f);
            b.Wild = (x, z) => Hills(x, z) > 13f;
            b.NoHouses = (x, z) => river.Distance(x, z) < 32f || x < COAST + 24f || Hills(x, z) > 13f || x > -20f && x < 84f && z > -258f && z < -196f;

            string[] signs = { "TACOS", "DINER", "MOTEL", "SURF", "DONUTS", "BURGER", "GYM", "MOVIES", "VINYL", "TATTOO", "BAR", "LIQUOR" };
            int[] shops = { b.Shops(0xD6C9AE, 0xC23B30), b.Shops(0x7FA3A8, 0xF1EEE6), b.Shops(0xC98C6A, 0x2F6B8C), b.Shops(0x3A3D42, 0xE0A92E) };
            int[] roofs = { b.Concrete(0xC4BBA8), b.Paint(0xB5AC9A) };
            var low = new CityStyle
            {
                Walls = new[] { b.Plaster(0xEFE2C6), b.Plaster(0xE3B89A), b.Plaster(0xF1EDE2), b.Plaster(0xB5CBC6), b.Plaster(0xE9CF9A), b.Brick(0xB06A4C) }, Shops = shops, Signs = signs, Roofs = roofs, Trim = white,
                Accents = new[] { b.Paint(0x2F6B7A), b.Paint(0xC98C6A) }, Inside = b.Plaster(0xEFE8D6), Window = CityWindow.Sills, MinFloors = 1, MaxFloors = 4, MinWidth = 14f, MaxWidth = 21f, Sidewalk = 5f, Behind = 0.65f, Coolers = 0.2f, FireEscapes = 0.15f, Banners = 0.25f, Tables = 0.3f, Alleys = 0.45f,
            };
            var spanish = new CityStyle
            {
                Walls = new[] { b.Plaster(0xF1E8D2), b.Plaster(0xE9D0A8), b.Plaster(0xF1EDE2) }, Shops = null, Signs = signs, Roof = CityRoof.Hip, Roofs = new[] { b.RoofTiles(0xB5603E), b.RoofTiles(0xA85636) }, Trim = b.Paint(0xE3D6BC),
                Accents = new[] { b.Paint(0x5B4030), b.Paint(0x3E6A5C) }, Inside = b.Plaster(0xEFE8D6), Window = CityWindow.Shutters, MinFloors = 2, MaxFloors = 3, MinWidth = 12f, MaxWidth = 17f,
            };
            var tower = new CityStyle
            {
                Walls = new[] { b.Glass(0x5F8494), b.Glass(0x8FAEB6), b.Windows(0xD6C6A6), b.Glass(0x4A5E68) }, Shops = null, Signs = signs, Roofs = roofs, Trim = b.Paint(0xC9C6BC), Inside = b.Plaster(0xE3E0D8), Window = CityWindow.Lines, MinFloors = 9, MaxFloors = 22, MinWidth = 16f, MaxWidth = 22f, Sidewalk = 5f, Behind = 0.6f,
            };
            low.Others = new[] { spanish };
            low.Mix = 0.35f;
            var downtown = new CityStyle
            {
                Walls = tower.Walls, Signs = signs, Roofs = roofs, Trim = tower.Trim, Inside = tower.Inside, Window = CityWindow.Lines, MinFloors = 9, MaxFloors = 22, MinWidth = 16f, MaxWidth = 22f, Sidewalk = 5f, Behind = 0.6f, Others = new[] { low }, Mix = 0.15f,
            };
            b.Horizon(dry, low);
            b.NoDistantHouses = (x, z) => z > 250f;

            CityRoad Way(float width, CityStyle style, params float[] spots) => b.Road(width, style, asphalt, paving, spots);
            var ocean = Way(14f, low, -226f, 190f, -226f, -300f);
            var hollywood = Way(16f, low, -226f, 152f, 100f, 152f, 212f, 150f);
            var sunset = Way(14f, spanish, -226f, 84f, -130f, 92f, 96f, 88f, 214f, 80f);
            var wilshire = Way(16f, low, -226f, 6f, -70f, 4f, 94f, 0f, 216f, 0f);
            Way(14f, low, -226f, -86f, 96f, -86f, 222f, -84f);
            Way(14f, low, -226f, -180f, 96f, -180f, 226f, -178f);
            Way(13f, low, -226f, -274f, 230f, -274f);
            var beverly = Way(15f, spanish, -146f, 152f, -146f, -300f);
            Way(14f, low, -66f, 152f, -66f, -300f);
            Way(14f, low, 14f, 152f, 14f, -180f);
            Way(14f, downtown, 96f, 152f, 96f, -300f);
            Way(13f, downtown, 156f, 151f, 156f, -178f);
            Way(14f, downtown, 212f, 150f, 216f, 0f, 224f, -100f, 230f, -274f);
            // Up into the hills
            b.Road(10f, null, asphalt, dry, 100f, 152f, 92f, 196f, 122f, 216f, 152f, 232f);
            b.Road(10f, null, asphalt, dry, -146f, 152f, -120f, 200f, -40f, 212f, 30f, 206f, 92f, 196f);
            // Behind the river
            Way(13f, low, 310f, 200f, 316f, -300f);

            int deck = b.Concrete(0xCFC8B8);
            foreach (float z in new[] { 80f, -84f })
                b.Bridge(river.At(river.Closest(260f, z)).X - 30f, z, 312f, z, 14f, 2f, deck, white);
            foreach (float z in new[] { 80f, -84f })
            {
                // White arches at both sides of the road
                float x = river.At(river.Closest(260f, z)).X + 6f;
                foreach (float side in new[] { -7.6f, 7.6f })
                {
                    b.Arch(x - 14f, 6.8f, z + side, 13f, 8f, 0.8f, 0.8f, white, 0f, 12, false);
                    b.Arch(x + 14f, 6.8f, z + side, 13f, 8f, 0.8f, 0.8f, white, 0f, 12, false);
                }
            }
            // Slopes into the channel
            b.Road(9f, null, concrete, -1, 228f, -140f, 252f, -156f, 266f, -200f);
            b.Road(9f, null, concrete, -1, 218f, 40f, 244f, 30f, 260f, -10f);

            int pier = b.Point("Santa Monica Pier", -240f, -40f, 0, 13f);
            int venice = b.Point("Venice Beach", -240f, -226f, -1, 13f);
            int hills = b.Point("Beverly Hills", -146f, 88f, -1, 12f);
            int walk = b.Point("Hollywood", -24f, 152f, -1, 12f);
            int observatory = b.Point("Observatory", 158f, 236f, -1, 13f, 18f, 80f);
            int mile = b.Point("Wilshire", -66f, 4f, -1, 12f);
            int stadium = b.Point("Stadium", 32f, -190f, -1, 12f);
            int union = b.Point("Union Station", 186f, 112f, -1, 12f);
            int center = b.Point("Downtown", 190f, -110f, 1, 14f, 18f, 80f);
            b.Link(pier, venice, pier, hills, pier, mile, venice, stadium, venice, mile, hills, walk, hills, mile, walk, observatory, walk, union, mile, walk, mile, center, stadium, center, observatory, union, union, center, mile, stadium);

            b.CoastRamp(-250f, 40f, -282f, 40f, sand);
            b.CoastRamp(-250f, -200f, -282f, -200f, sand);
            // The pier with its wheel and roller coaster
            b.Pier(COAST + 6f, -40f, -352f, -40f, 24f);
            Fair(b, white);
            Hollywood(b, white);
            Observatory(b, 166f, 262f, white);
            Theater(b, -44f, 178f);
            CityHall(b, 128f, -44f, stone, white);
            b.DomeHall(186f, 132f, 0f, 44f, 18f, 9f, 0f, b.Plaster(0xF1E8D2), white, b.RoofTiles(0xB5603E), 1);
            b.Stadium(32f, -228f, 0f, 96f, 56f, b.Paint(0x4A7FB0), b.Paint(0xE3DCCB), grass);
            b.Skyscraper(188f, -44f, 24f, 24f, 124f, b.Glass(0x8FAEB6), white, 3);
            b.Skyscraper(128f, -132f, 22f, 22f, 112f, b.Glass(0x5F8494), white, 2, 22f);
            b.Skyscraper(188f, -142f, 24f, 20f, 92f, b.Glass(0x4A5E68), white, 1);
            Records(b, 56f, 176f, white);
            Donut(b, 48f, -56f);
            b.Screens(-108f, 176f, 0f, 16f, 22f, "MOVIES", "STARS", "TAXI", "SHOW");
            b.Fountain(-180f, 60f, 4f, stone);

            b.Vehicles(pier, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(center, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.VehicleAt(CityVehicleType.AttackHelicopter, -246f, -10f, 90f);
            b.VehicleAt(CityVehicleType.AttackHelicopter, 188f, -76f, 270f);
            b.Vehicles(walk, CityVehicleType.Apc);
            b.Vehicles(stadium, CityVehicleType.Apc);
            b.Vehicles(mile, CityVehicleType.ArmedJeep);
            b.Vehicles(union, CityVehicleType.Jeep);
            b.Vehicles(venice, CityVehicleType.Quad);
            b.Turret(CityTurretType.AntiAir, 146f, 240f, 200f);
            b.Turret(CityTurretType.AntiAir, -56f, 22f, 0f);
            b.Turret(CityTurretType.MachineGun, 170f, 246f, 180f);
            b.Turret(CityTurretType.AntiTank, -210f, -28f, 90f);
            b.Turret(CityTurretType.AntiTank, 172f, -100f, 270f);

            b.Avenue(ocean, CityTree.Palm, 13f, 3f, 1.3f);
            b.Avenue(sunset, CityTree.Palm, 14f, 3f, 1.3f);
            b.Avenue(beverly, CityTree.Palm, 12f, 3f, 1.4f);
            b.Avenue(hollywood, CityTree.Palm, 22f, 3f, 1.2f);
            b.Avenue(wilshire, CityTree.Palm, 26f, 3f, 1.2f);
            // Stars in the sidewalk
            int pink = b.Paint(0xC97A7A), gold = b.Paint(0xE0B23C);
            for (float x = -130f; x < 90f; x += 5f)
            {
                foreach (float side in new[] { -1f, 1f })
                {
                    float px = x, pz = 152f + side * 10.6f;
                    b.OnGround(px, pz, 0f, () =>
                    {
                        for (int i = 0; i < 5; i++)
                        {
                            float a = i * 72f;
                            b.Panel(new V3(CityMath.Sin(a - 36f) * 0.32f, 0.03f, CityMath.Cos(a - 36f) * 0.32f), new V3(CityMath.Sin(a) * 0.8f, 0.03f, CityMath.Cos(a) * 0.8f), new V3(CityMath.Sin(a + 36f) * 0.32f, 0.03f, CityMath.Cos(a + 36f) * 0.32f), new V3(0f, 0.03f, 0f), i % 2 == 0 ? pink : gold);
                        }
                    });
                }
            }
            b.Life(grass, CityTree.Palm, 0.2f, new[] { 0xC23B30, 0xF1EEE6, 0x2F6B9A, 0x26282B, 0xE0A92E, 0x7FA3A8 }, b.Hydrant, b.FoodCart);
            b.Scatter(130, 0f, 290f, 230f, 6f, (x, z) => b.Tree(b.Random.Chance(0.6f) ? CityTree.Bush : CityTree.Pine, x, z, b.Random.Range(0.8f, 1.3f)), (x, z) => b.Height(x, z) > 8f);
            for (float z = -290f; z < 180f; z += 14f)
            {
                if (Math.Abs(z + 40f) < 26f || Math.Abs(z - 40f) < 10f || Math.Abs(z + 200f) < 10f)
                    continue;
                float at = z;
                b.OnGround(-262f, at, 0f, () =>
                {
                    b.Cylinder(0f, 0f, 0f, 0.05f, 2.2f, white, 5);
                    b.Round(0f, 2f, 0f, 8, b.Paint(b.Random.Pick(0xC23B30, 0xE0A92E, 0x2F8FB0, 0xF1EEE6)), false, 1.5f, 0f, 0f, 0.6f);
                    b.Box(1.2f, 0f, 0.6f, 0.8f, 0.1f, 2f, b.Paint(b.Random.Pick(0x3F7D4C, 0xC98C6A, 0x2F6B9A)), -1, 0f, false);
                });
            }
            foreach (float z in new[] { 110f, -130f })
            {
                // The huts of the lifeguards
                b.OnGround(-256f, z, 90f, () =>
                {
                    int blue = b.Paint(0x8FC0D0);
                    foreach (float side in new[] { -1.4f, 1.4f })
                        foreach (float end in new[] { -1.4f, 1.4f })
                            b.Beam(new V3(side * 1.5f, -0.5f, end * 1.5f), new V3(side, 2f, end), 0.2f, 0.2f, white);
                    b.Box(0f, 2f, 0f, 4.4f, 0.2f, 4.4f, white);
                    b.Box(0f, 2.2f, 0.4f, 2.8f, 2.2f, 2.8f, blue);
                    b.Gable(0f, 4.4f, 0f, 4.4f, 4.4f, 0.9f, white, blue);
                });
                b.MarkProp(-256f, z, 5f, 5f);
            }

            b.Map.Radius = 315f;
            b.Map.Sky = new CitySky { Sun = 0xFFDDAE, SunPitch = 32f, SunYaw = 35f, Sky = 0x9DB2C8, Equator = 0xC4B09A, Fog = 0xE0CDB8, FogDensity = 0.0014f, Thickness = 1.15f };
            b.Map.Eye = new V3(-34f, 38f, 92f);
            b.Map.Target = new V3(4f, 40f, 284f);
            return b.Finish();
        }

        private static void Hollywood(CityBuilder b, int white)
        {
            const string TEXT = "HOLLYWOOD";
            for (int i = 0; i < TEXT.Length; i++)
            {
                float x = -58f + i * 14.5f, z = 284f + 2f * CityMath.Sin(i * 57f);
                b.Sign(TEXT[i].ToString(), x, Math.Min(b.Height(x, z), Math.Min(b.Height(x - 4f, z), b.Height(x + 4f, z))) - 0.5f, z, 0f, 13f, white, 0.8f);
                foreach (float side in new[] { -3f, 3f })
                    b.OnGround(x + side, z + 1f, 0f, () => b.Beam(new V3(0f, 9f, 0f), new V3(0f, -1f, 5f), 0.3f, 0.3f, b.Paint(0x7A7466), false));
            }
        }

        private static void Fair(CityBuilder b, int white)
        {
            int red = b.Paint(0xC8352B), yellow = b.Paint(0xF2C230), blue = b.Paint(0x2F6FB0);
            b.At(-318f, 5f, -34f, 90f, () =>
            {
                const int SIDES = 20;
                V3 On(float angle, float r, float side) => new V3(side, 17f + CityMath.Cos(angle) * r, CityMath.Sin(angle) * r);
                for (int i = 0; i < SIDES; i++)
                {
                    float a = 360f * i / SIDES, c = 360f * (i + 1) / SIDES;
                    foreach (float side in new[] { -1f, 1f })
                    {
                        b.Beam(On(a, 14f, side), On(c, 14f, side), 0.4f, 0.4f, white, false);
                        b.Beam(On(a, 14f, side), On(a, 0.5f, side), 0.16f, 0.16f, i % 2 == 0 ? yellow : red, false);
                    }
                    var spot = On(a, 14f, 0f);
                    b.Box(0f, spot.Y - 2.2f, spot.Z, 1.8f, 1.8f, 1.8f, i % 3 == 0 ? red : i % 3 == 1 ? yellow : blue, -1, 0f, false);
                }
                foreach (float side in new[] { -2.4f, 2.4f })
                    foreach (float end in new[] { -6f, 6f })
                        b.Beam(new V3(side, 0f, end), new V3(side * 0.7f, 17f, 0f), 0.6f, 0.6f, white);
            });
            // The roller coaster goes around the end of the pier.
            for (int i = 0; i < 36; i++)
            {
                V3 On(float t)
                {
                    float a = t * 10f;
                    return new V3(-332f + CityMath.Sin(a) * 15f, 9f + 5f * CityMath.Sin(a * 3f) + 2f * CityMath.Cos(a * 2f), -41f + CityMath.Cos(a) * 9.6f);
                }
                V3 from = On(i), to = On(i + 1f);
                foreach (float side in new[] { 0f, 1f })
                    b.Beam(from + new V3(0f, side * 0.6f, 0f), to + new V3(0f, side * 0.6f, 0f), 0.9f - side * 0.5f, 0.25f, side > 0f ? red : yellow, false);
                if (i % 2 == 0)
                    b.Beam(new V3(from.X, 4.8f, from.Z), from, 0.35f, 0.35f, white, false);
            }
            b.At(COAST + 12f, 5f, -40f, 90f, () =>
            {
                // The arch at the entrance
                foreach (float side in new[] { -1f, 1f })
                    b.Box(side * 9f, 0f, 0f, 0.8f, 8f, 0.8f, white);
                b.Box(0f, 6f, 0f, 18f, 2.8f, 0.6f, blue);
                b.Arch(0f, 8.4f, 0f, 9f, 2.4f, 0.6f, 0.6f, blue, 0f, 12, false);
                foreach (float face in new[] { 0f, 180f })
                    b.Sign("SANTA MONICA", 0f, 6.6f, face == 0f ? -0.4f : 0.4f, face, 1.6f, white, 0.15f);
            });
        }

        private static void Observatory(CityBuilder b, float x, float z, int white)
        {
            int copper = b.Paint(0x6B6355), pane = b.Paint(0x3A444C);
            b.Landmark(x, z, 0f, 50f, 22f, () =>
            {
                b.Hall(0f, -3f, 0f, 48f, 10f, 11f, white);
                b.Hall(0f, -3f, -3f, 15f, 12f, 14f, white);
                b.Round(0f, 9f, 1f, 18, white, true, 6.6f, 0f, 6.6f, 3f);
                b.Dome(0f, 12f, 1f, 6.4f, 6.4f, copper, 18);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Round(side * 20f, 7f, 0f, 14, white, true, 4.2f, 0f, 4.2f, 2f);
                    b.Dome(side * 20f, 9f, 0f, 4f, 4f, copper, 14);
                    for (float along = 9f; along < 23f; along += 2.6f)
                        b.Slab(side * along, 1.6f, -5.5f, 1.1f, 3.6f, 0.1f, pane);
                }
                b.Slab(0f, 0f, -10f, 3.4f, 4.6f, 0.1f, pane);
                foreach (float along in new[] { -5f, 5f })
                    b.Slab(along, 1.4f, -10f, 1.3f, 5f, 0.1f, pane);
                b.Slab(0f, 7.6f, -10f, 15.6f, 0.6f, 0.4f, white);
            });
            b.OnGround(x - 18f, z - 26f, 0f, () => { b.Box(0f, -1f, 0f, 2.6f, 2f, 2.6f, white); b.Taper(0f, 1f, 0f, 1.6f, 1.6f, 9f, 0.7f, 0.7f, white); });
        }

        /// <summary>
        /// The cinema that looks like a temple
        /// </summary>
        private static void Theater(CityBuilder b, float x, float z)
        {
            int red = b.Paint(0xB8322A), green = b.Paint(0x4F8A74), stone = b.Stone(0xCDBB98), gold = b.Paint(0xD9A93A), dark = b.Paint(0x3A2420);
            b.Landmark(x, z, 0f, 34f, 24f, () =>
            {
                b.Hall(0f, -1f, 3f, 32f, 13f, 16f, stone);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Taper(side * 13f, -1f, -6f, 6.4f, 6f, 11f, 4.4f, 4.4f, stone);
                    b.Taper(side * 13f, 10f, -6f, 5.6f, 5.6f, 5f, 0.6f, 0.6f, green);
                    b.Cylinder(side * 5f, 0f, -6f, 0.7f, 13f, red, 10);
                    b.Box(side * 5f, 12.6f, -6f, 2.2f, 1f, 2.2f, gold, -1, 0f, false);
                }
                b.Box(0f, -1f, -4.6f, 9f, 15f, 1f, red);
                b.Slab(0f, 0f, -5.1f, 6f, 4.4f, 0.1f, dark);
                b.Disc(0f, 9f, -5.2f, 2.4f, gold, 16);
                b.Taper(0f, 13.6f, -4f, 17f, 9f, 3f, 11f, 5f, green);
                b.Taper(0f, 16.6f, -4f, 11f, 5f, 6f, 0.8f, 0.8f, green);
                b.Box(0f, 22f, -4f, 0.3f, 3f, 0.3f, gold, -1, 0f, false);
            });
        }

        private static void CityHall(CityBuilder b, float x, float z, int stone, int white)
        {
            int wall = b.Windows(0xDCD2BC);
            b.Landmark(x, z, 0f, 32f, 30f, () =>
            {
                b.Hall(0f, -1f, 0f, 31f, 16f, 28f, wall, white);
                b.Hall(0f, 15f, 0f, 14f, 62f, 14f, wall, white);
                for (int side = 0; side < 4; side++)
                {
                    b.At(0f, 0f, 0f, side * 90f, () =>
                    {
                        for (int i = -3; i <= 3; i++)
                            b.Slab(i * 2f, 15f, -7f, 0.6f, 60f, 0.4f, white, true, false);
                        b.Columns(0f, 77f, -5f, 9f, 6, 0.35f, 6f, white);
                    });
                }
                b.Box(0f, 77f, 0f, 8f, 6f, 8f, stone);
                b.Box(0f, 83f, 0f, 12f, 1f, 12f, white);
                b.Taper(0f, 84f, 0f, 11f, 11f, 9f, 3f, 3f, stone);
                b.Box(0f, 93f, 0f, 1.6f, 4f, 1.6f, white, -1, 0f, false);
            });
        }

        /// <summary>
        /// The round tower that looks like a stack of records
        /// </summary>
        private static void Records(CityBuilder b, float x, float z, int white)
        {
            int pane = b.Paint(0x4C626C);
            b.Landmark(x, z, 0f, 26f, 26f, () =>
            {
                b.Hall(0f, -1f, 0f, 24f, 5f, 24f, white);
                b.Cylinder(0f, 4f, 0f, 8.6f, 42f, pane, 24);
                for (int i = 0; i < 13; i++)
                    b.Round(0f, 4.4f + i * 3.3f, 0f, 24, white, false, 8.8f, 0f, 10.4f, 0.4f, 10.4f, 1f, 8.8f, 1.4f);
                b.Cylinder(0f, 46f, 0f, 8.4f, 1f, white, 24);
                b.Round(0f, 47f, 0f, 6, white, false, 1f, 0f, 0.2f, 22f);
            });
        }

        private static void Donut(CityBuilder b, float x, float z)
        {
            int dough = b.Paint(0xC98A4A), icing = b.Paint(0xE88FB0);
            b.Landmark(x, z, 0f, 13f, 11f, () =>
            {
                b.Hall(0f, -1f, 0f, 12f, 5f, 10f, b.Plaster(0xF1EDE2), b.Paint(0xE88FB0));
                b.Slab(0f, 0f, -5f, 1.8f, 2.8f, 0.1f, b.Paint(0x3A444C));
                foreach (float side in new[] { -3.6f, 3.6f })
                    b.Slab(side, 1f, -5f, 3f, 1.8f, 0.1f, b.Paint(0x4C626C));
                b.Sign("DONUTS", 0f, 2.9f, -5.3f, 0f, 1.1f, b.Paint(0xC8352B), 0.2f);
                const int SIDES = 20;
                for (int i = 0; i < SIDES; i++)
                {
                    float a = 360f * i / SIDES, c = 360f * (i + 1) / SIDES;
                    V3 A(float r, float w) => new V3(CityMath.Sin(a) * r, 9.4f + CityMath.Cos(a) * r, w);
                    V3 C(float r, float w) => new V3(CityMath.Sin(c) * r, 9.4f + CityMath.Cos(c) * r, w);
                    b.Beam(A(3.6f, 0f), C(3.6f, 0f), 2.4f, 2.4f, dough, false);
                    b.Beam(A(3.6f, -0.9f), C(3.6f, -0.9f), 1f, 1.8f, icing, false);
                }
            });
        }
    }
}

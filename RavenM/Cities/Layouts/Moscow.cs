using System;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Moscow in winter: the Kremlin above the river, Red Square next to it, and the ring of boulevards around them.
    /// </summary>
    public static class Moscow
    {
        private static readonly float[] MOSKVA =
        {
            -300f, -470f, -250f, -384f, -200f, -262f, -140f, -160f, -66f, -102f, 30f, -88f, 130f, -104f, 220f, -150f, 384f, -186f, 470f, -190f,
        };

        private const float HALF = 18f;

        /// <summary>The corners of the Kremlin, against the clock</summary>
        private static readonly V3[] WALLS = { new V3(-64f, 0f, -34f), new V3(52f, 0f, -34f), new V3(56f, 0f, 64f), new V3(10f, 0f, 92f), new V3(-42f, 0f, 48f) };

        private static bool InKremlin(float x, float z, float more)
        {
            for (int i = 0; i < WALLS.Length; i++)
            {
                V3 a = WALLS[i], c = WALLS[(i + 1) % WALLS.Length], along = (c - a).Normalized;
                if ((x - a.X) * along.Z - (z - a.Z) * along.X > more)
                    return false;
            }
            return true;
        }

        public static CityMap Build()
        {
            var b = new CityBuilder("moscow", "Moscow", 1147) { LampKind = 0 };
            b.Grows(CityTree.Round, CityTree.Bare);
            b.HasSnow = true;
            int snow = b.Material(CityTexture.Snow, 0xE9EEF3, 0xD3DCE6, 10f), paving = b.Paving(0xC4C8CC), cobbles = b.Cobbles(0x8E8C8A), stone = b.Stone(0xB9B4AA), white = b.Paint(0xEDEFF0), gold = b.Paint(0xE0B23C), asphalt = b.Asphalt, bed = b.Dirt(0x6E6F6E, 0x5C5D5C);
            var river = new CityRiver(MOSKVA, 3);
            bool InPark(float x, float z) => x > -196f && x < -112f && z > -300f && z < -196f && river.Distance(x, z) > HALF + 8f;
            b.Landscape((x, z) =>
            {
                float land = 5f + 1.2f * CityMath.Fractal(x / 90f, z / 90f, 8, 2) * CityMath.Smooth(HALF + 20f, HALF + 60f, river.Distance(x, z));
                // The Kremlin stands on a hill.
                land = InKremlin(x, z, 0f) ? 10f : land;
                return CityMath.Lerp(-5f, land, CityBuilder.Bank(river, x, z, HALF));
            }, snow);
            b.Cover(bed, (x, z, h) => h < 1f);
            b.NoHouses = (x, z) => InKremlin(x, z, 9f) || InPark(x, z);

            string[] signs = { "KVAS", "BORSCH", "METRO", "KAFE", "BANYA", "VODKA", "KINO", "TEATR", "HOTEL", "PELMENI", "KNIGI", "BLINI" };
            int[] shops = { b.Shops(0x4E5A66, 0x8C2F2B), b.Shops(0x6B4A3A, 0x2F5E86), b.Shops(0x3F4A46, 0xC9A24A) };
            int[] roofs = { b.Paint(0xE4E9EE), b.Paint(0x5F7F74), b.Paint(0xDCE3EA) };
            var town = new CityStyle
            {
                Walls = new[] { b.Plaster(0xE3C98C), b.Plaster(0xD9A98C), b.Plaster(0x9DB8A6), b.Plaster(0xC4CED6), b.Plaster(0xE6D8BE) }, Shops = shops, Signs = signs, Roof = CityRoof.Hip, Roofs = roofs, Trim = white,
                Accents = new[] { b.Paint(0x7A4A34), b.Paint(0x3E5A50) }, Inside = b.Plaster(0xE2D9C4), MinFloors = 3, MaxFloors = 5, MinWidth = 13f, MaxWidth = 20f, Sidewalk = 5f, Behind = 0.8f, Alleys = 0.3f,
            };
            var blocks = new CityStyle
            {
                Walls = new[] { b.Windows(0xC8BFAE), b.Windows(0xAEB4B6), b.Windows(0xBFA68C) }, Shops = shops, Signs = signs, Roofs = roofs, Trim = b.Paint(0xD6D6D2), Accents = new[] { b.Paint(0x9DB8C4), b.Paint(0xC4A98C) },
                Inside = b.Plaster(0xD9D4C6), Window = CityWindow.Balconies, MinFloors = 6, MaxFloors = 10, MinWidth = 16f, MaxWidth = 22f,
            };
            town.Others = new[] { blocks };
            town.Mix = 0.3f;
            b.Horizon(snow, blocks, 0.04f);

            CityRoad Way(float width, params float[] spots) => b.Road(width, town, asphalt, paving, spots);
            b.RiverRoad(river, HALF, -1f, 0.36f, 0.78f, 14, 12f, null, paving);
            b.RiverRoad(river, HALF, 1f, 0.36f, 0.8f, 14, 12f, town, paving);
            var ring = Way(14f, -112f, -98f, -152f, -30f, -156f, 44f, -116f, 140f, -40f, 190f, 40f, 196f, 140f, 172f, 204f, 100f, 222f, 10f, 212f, -104f);
            Way(14f, -92f, -78f, -86f, 10f, -56f, 74f, 4f, 118f, 72f, 122f, 144f, 104f, 204f, 100f);
            Way(13f, 144f, 104f, 148f, 20f, 146f, -70f);
            var tver = Way(16f, 40f, 122f, 40f, 196f, 0f, 300f);
            Way(13f, -86f, 10f, -156f, 44f, -240f, 60f, -330f, 52f);
            Way(13f, -152f, -30f, -240f, -40f, -320f, -60f);
            Way(13f, -240f, -40f, -240f, 60f, -220f, 160f, -116f, 140f, -130f, 300f);
            Way(12f, -240f, -40f, -226f, -130f, -260f, -200f);
            Way(12f, -124f, 234f, 22f, 250f, 160f, 250f, 240f, 220f);
            Way(13f, 140f, 172f, 160f, 250f, 170f, 310f);
            Way(13f, 204f, 100f, 240f, 220f, 262f, 300f);
            Way(13f, 222f, 10f, 320f, 26f);
            // The other side of the river
            Way(13f, -64f, -136f, -86f, -228f, -92f, -310f);
            Way(13f, 104f, -134f, 78f, -222f, 72f, -310f);
            Way(12f, -86f, -228f, 78f, -222f, 200f, -212f, 300f, -226f);
            Way(12f, 10f, -122f, 0f, -225f, -6f, -310f);
            Way(12f, 200f, -186f, 200f, -212f, 180f, -310f);
            b.RoundPlaza(-150f, -236f, 13f, paving);
            b.Road(9f, null, paving, snow, -86f, -228f, -150f, -236f, -166f, -290f);

            int deck = b.Concrete(0xB5B2AC);
            b.BridgeOver(river, -84f, -112f, HALF, 14f, 1.6f, deck, stone);
            b.BridgeOver(river, 116f, -100f, HALF, 15f, 1.6f, deck, stone);
            b.BridgeOver(river, 206f, -143f, HALF, 13f, 1.6f, deck, b.Paint(0x5F7F74));
            b.BoatRamp(river, -176f, -220f, HALF, 1f, stone);
            b.BoatRamp(river, -150f, -174f, HALF, -1f, stone);
            b.Quays(river, HALF, stone);

            // Red Square
            b.Plaza(88f, 24f, 50f, 122f, 0f, cobbles);
            b.Reserve(88f, 24f, 46f, 100f);
            int park = b.Point("Gorky Park", -132f, -232f, 0, 13f, 18f, 80f);
            int cathedral = b.Point("White Cathedral", -124f, -60f, -1, 12f, 18f, 125f);
            int arbat = b.Point("Arbat", -156f, 44f, -1, 13f);
            int kremlin = b.Point("Kremlin", 14f, 14f, -1, 13f);
            int square = b.Point("Red Square", 90f, 18f, -1, 14f);
            int theater = b.Point("Theater Square", 72f, 128f, -1, 12f);
            int south = b.Point("Zamoskvorechye", 78f, -222f, -1, 13f, 18f, 110f);
            int stations = b.Point("Three Stations", 238f, 216f, 1, 14f);
            b.Link(park, cathedral, park, south, cathedral, arbat, cathedral, kremlin, arbat, kremlin, arbat, theater, kremlin, square, square, theater, square, south, theater, stations, square, stations);

            Kremlin(b, white, gold, snow);
            Basil(b, 86f, -44f, gold, white);
            Arcade(b, 124f, 18f, white);
            Museum(b, 84f, 92f, white);
            // The dark steps of the tomb at the wall
            b.Landmark(68f, 18f, 270f, 14f, 9f, () =>
            {
                int red = b.Paint(0x7A2A24), black = b.Paint(0x2A2526);
                for (int i = 0; i < 4; i++)
                    b.Box(0f, i == 0 ? -1f : i * 1.7f, 0.4f, 13f - i * 2.6f, i == 0 ? 2.7f : 1.7f, 8f - i * 1.6f, i % 2 == 0 ? red : black);
                for (int i = 0; i < 6; i++)
                    b.Box(-2f + i * 0.8f, 6.8f, 0.4f, 0.3f, 1.4f, 2f, black, -1, 0f, false);
                b.Box(0f, 8.2f, 0.4f, 5.4f, 0.8f, 3.2f, red);
                b.Slab(0f, 0f, -3.6f, 2f, 2.6f, 0.1f, black);
            });
            b.Church(-172f, -84f, 90f, 34f, 17f, b.Plaster(0xEFEFEA), white, gold, gold);
            b.DomeHall(76f, 162f, 0f, 40f, 32f, 13f, 0f, b.Plaster(0xE9DFC8), white, b.Paint(0x5F7F74));
            b.OnGround(76f, 148f, 0f, () =>
            {
                // Four horses above the entrance
                int bronze = b.Paint(0x4E5A50);
                for (int i = 0; i < 4; i++)
                {
                    b.Box(-3f + i * 2f, 16.4f, 0f, 0.6f, 1.2f, 2f, bronze, -1, 0f, false);
                    b.Beam(new V3(-3f + i * 2f, 17.2f, -0.8f), new V3(-3f + i * 2f, 18.6f, -1.5f), 0.4f, 0.5f, bronze, false);
                }
            });
            b.StarTower(246f, -84f, 0f, 34f, 88f, b.Windows(0xCDBFA2), b.Paint(0xDCD0B6));
            b.StarTower(-206f, 100f, 90f, 34f, 96f, b.Windows(0xC9B999), b.Paint(0xD9CCB0));
            Station(b, 276f, 186f, white);
            b.Church(-20f, -186f, 0f, 15f, 9f, b.Plaster(0xC8452F), white, b.Paint(0x2F6B4A), gold);
            b.Church(182f, 200f, 0f, 15f, 9f, b.Plaster(0xEFEFEA), white, b.Paint(0x2F5E9A), gold);
            b.Church(-196f, 14f, 0f, 14f, 8f, b.Plaster(0xE3C98C), white, b.Paint(0x3B4046), gold);
            b.FerrisWheel(-168f, -262f, 40f, 19f, white, b.Paint(0xB8382A));

            b.Vehicles(park, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(stations, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(arbat, CityVehicleType.Apc);
            b.Vehicles(theater, CityVehicleType.Apc);
            b.Vehicles(south, CityVehicleType.ArmedJeep);
            b.Vehicles(cathedral, CityVehicleType.Jeep);
            b.VehicleAt(CityVehicleType.Tank, 34f, 4f, 90f);
            b.Turret(CityTurretType.AntiAir, 4f, 34f, 0f);
            b.Turret(CityTurretType.MachineGun, 90f, 42f, 0f);
            b.Turret(CityTurretType.MachineGun, 34f, 22f, 90f);
            b.Turret(CityTurretType.AntiTank, -122f, -216f, 30f);
            b.Turret(CityTurretType.AntiTank, 222f, 206f, 225f);
            b.Metro(98f, 140f, 180f, "METRO");
            b.Metro(-134f, 62f, 90f, "METRO");
            b.Metro(56f, -210f, 0f, "METRO");

            int frost = 0xDDE6EA;
            b.Avenue(ring, CityTree.Pine, 17f, 3f, 0.7f);
            b.Avenue(tver, CityTree.Round, 14f, 3f, 0.75f);
            b.Life(snow, CityTree.Pine, 0.14f, new[] { 0x26282B, 0x8C2F2B, 0xD9D7CF, 0x3F5A7A, 0x6B6E72, 0x3E5A50 }, Drift, Drift, b.Kiosk, (x, z, yaw) => b.PosterColumn(x, z));
            b.Scatter(120, -152f, -246f, 58f, 5f, (x, z) => b.Tree(b.Random.Chance(0.5f) ? CityTree.Pine : CityTree.Round, x, z, 1f, b.Random.Chance(0.5f) ? frost : -1), (x, z) => InPark(x, z));
            b.Scatter(60, -4f, 10f, 60f, 5f, (x, z) => b.Tree(CityTree.Pine, x, z, 0.8f), (x, z) => InKremlin(x, z, -8f) && z < 0f);

            void Drift(float x, float z, float yaw)
            {
                // Snow that was pushed off the street
                b.OnGround(x, z, yaw, () =>
                {
                    int cold = b.Paint(0xEDF2F6);
                    b.Dome(0f, -0.15f, 0f, 1.5f, 1f, cold, 8);
                    b.Dome(1.3f, -0.15f, 0.3f, 1.1f, 0.75f, cold, 7);
                    b.Dome(-1.2f, -0.15f, 0.2f, 0.9f, 0.6f, cold, 7);
                });
                b.MarkProp(x, z, 5f, 2.6f, yaw);
            }

            b.Map.Radius = 305f;
            b.Map.Sky = new CitySky { Sun = 0xF6EBDD, SunPitch = 30f, SunYaw = 210f, Sky = 0xAEBCCB, Equator = 0xA9B0B8, Ground = 0x8C9299, Fog = 0xD3DBE3, FogDensity = 0.0022f };
            b.Map.Eye = new V3(100f, 30f, -128f);
            b.Map.Target = new V3(74f, 20f, -20f);
            return b.Finish();
        }

        private static void Kremlin(CityBuilder b, int white, int gold, int snow)
        {
            int brick = b.Brick(0x9C3F30, 0xB98A7A), red = b.Paint(0xA34434), green = b.Paint(0x3F6F5C), star = b.Paint(0xD0322A), pane = b.Paint(0x35414A);

            void Tower(float x, float z, float yaw, float height, bool isGate, bool hasClock)
            {
                b.Landmark(x, z, yaw, 11f, 11f, () =>
                {
                    const float W = 9.4f;
                    if (isGate)
                    {
                        foreach (float side in new[] { -1f, 1f })
                            b.Box(side * 4.2f, -5f, 0f, 1.6f, 11.4f, W, brick);
                        b.Box(0f, 5.4f, 0f, W + 0.6f, 1f, W, brick);
                        b.Arch(0f, 4.2f, -W / 2f - 0.1f, 3.4f, 1.6f, 0.5f, 0.4f, white, 0f, 8, false);
                        b.Arch(0f, 4.2f, W / 2f + 0.1f, 3.4f, 1.6f, 0.5f, 0.4f, white, 0f, 8, false);
                    }
                    float low = isGate ? 6.4f : -5f;
                    b.Box(0f, low, 0f, W, height * 0.45f - low, W, brick);
                    for (int side = 0; side < 4; side++)
                    {
                        b.At(0f, 0f, 0f, side * 90f, () =>
                        {
                            for (float along = -4f; along <= 4.1f; along += 2f)
                                b.Box(along, height * 0.45f, -W / 2f + 0.2f, 1.1f, 1.6f, 0.5f, brick, -1, 0f, false);
                            foreach (float along in new[] { -2f, 2f })
                                b.Slab(along, height * 0.28f, -W / 2f, 0.9f, 2.2f, 0.1f, pane);
                            b.Slab(0f, height * 0.45f - 0.6f, -W / 2f, W + 0.4f, 0.5f, 0.3f, white, false);
                            if (hasClock)
                            {
                                b.Disc(0f, height * 0.57f, -3.15f, 2.2f, gold, 20);
                                b.Disc(0f, height * 0.57f, -3.2f, 1.9f, b.Paint(0x22262B), 20);
                                b.Beam(new V3(0f, height * 0.57f, -3.25f), new V3(0f, height * 0.57f + 1.6f, -3.25f), 0.18f, 0.05f, gold, false);
                                b.Beam(new V3(0f, height * 0.57f, -3.25f), new V3(1f, height * 0.57f + 0.5f, -3.25f), 0.24f, 0.05f, gold, false);
                            }
                            else
                                b.Slab(0f, height * 0.5f, -3f, 1.6f, 3f, 0.1f, pane);
                        });
                    }
                    b.Box(0f, height * 0.45f, 0f, 6f, height * 0.2f, 6f, brick);
                    b.Box(0f, height * 0.65f, 0f, 6.6f, 0.5f, 6.6f, white, -1, 0f, false);
                    b.Taper(0f, height * 0.65f + 0.5f, 0f, 6.2f, 6.2f, height * 0.33f, 0.4f, 0.4f, green);
                    for (int i = 0; i < 5; i++)
                        b.Beam(new V3(0f, height + 1f, 0f), new V3(CityMath.Sin(i * 72f) * 1.4f, height + 1f + CityMath.Cos(i * 72f) * 1.4f, 0f), 0.5f, 0.3f, star, false);
                });
            }

            var gates = new[] { false, true, false, true, false };
            for (int i = 0; i < WALLS.Length; i++)
            {
                V3 from = WALLS[i], to = WALLS[(i + 1) % WALLS.Length], middle = V3.Lerp(from, to, 0.5f), way = (to - from).Normalized;
                float length = (to - from).Length, yaw = CityBuilder.Direction(from.X, from.Z, to.X, to.Z) + 90f;
                foreach (float side in new[] { -1f, 1f })
                {
                    V3 start = middle + way * (side * 5f), end = middle + way * (side * (length / 2f - 4f));
                    b.LongWall(start.X, start.Z, end.X, end.Z, 5.5f, 2.2f, brick, true);
                }
                Tower(from.X, from.Z, yaw, i == 1 ? 26f : 30f, false, false);
                Tower(middle.X, middle.Z, yaw, gates[i] ? 44f : 28f, gates[i], i == 1);
                if (!gates[i])
                    continue;
                V3 outside = middle + new V3(way.Z, 0f, -way.X) * 9f;
                b.KeepClear(middle.X, middle.Z, 7f, 34f, yaw);
                b.KeepClear(outside.X, outside.Z, 7f, 12f, yaw);
            }
            b.Plaza(0f, 26f, 76f, 34f, 0f, b.Paving(0xC4C8CC));
            // The palace, the churches with golden domes and the high bell tower
            int yellow = b.Plaster(0xE3BE72);
            b.Landmark(-26f, -14f, 0f, 50f, 14f, () =>
            {
                b.Hall(0f, -1f, 0f, 48f, 13f, 12f, yellow);
                b.Taper(0f, 12f, 0f, 48.6f, 12.6f, 3f, 40f, 4f, green);
                foreach (float face in new[] { 0f, 180f })
                {
                    b.At(0f, 0f, 0f, face, () =>
                    {
                        for (float along = -22f; along <= 22f; along += 2.75f)
                        {
                            b.Slab(along, 1f, -6f, 1.3f, 3.2f, 0.1f, pane);
                            b.Slab(along, 6f, -6f, 1.3f, 3.8f, 0.1f, pane);
                            b.Slab(along + 1.375f, 0f, -6f, 0.5f, 11.4f, 0.3f, white, true, false);
                        }
                        b.Slab(0f, 5f, -6f, 48f, 0.4f, 0.3f, white, false);
                        b.Slab(0f, 11.4f, -6f, 48f, 0.6f, 0.5f, white, false);
                    });
                }
            });
            b.Church(-4f, 60f, 0f, 14f, 10f, b.Plaster(0xF1F1EC), white, gold, gold);
            b.Church(18f, -14f, 0f, 13f, 9f, b.Plaster(0xF1F1EC), white, gold, gold);
            b.Landmark(-20f, 46f, 0f, 9f, 9f, () =>
            {
                b.Round(0f, -1f, 0f, 8, b.Plaster(0xF1F1EC), true, 4f, 0f, 3.8f, 18f, 4.3f, 18f, 4.3f, 19f, 3.1f, 19f, 3f, 30f, 3.4f, 30f, 3.4f, 31f, 2.4f, 31f, 2.3f, 38f);
                foreach (float y in new[] { 13f, 25f })
                {
                    for (int i = 0; i < 8; i++)
                        b.Box(CityMath.Sin(i * 45f) * (y > 20f ? 2.8f : 3.6f), y, CityMath.Cos(i * 45f) * (y > 20f ? 2.8f : 3.6f), 1.2f, 3.4f, 0.4f, pane, -1, i * 45f, false);
                }
                b.Onion(0f, 37f, 0f, 2.9f, gold, gold);
                b.Cross(0f, 45.6f, 0f, 2.6f, gold);
            });
        }

        /// <summary>
        /// Nine churches on one base, each with another dome
        /// </summary>
        private static void Basil(CityBuilder b, float x, float z, int gold, int white)
        {
            int brick = b.Brick(0xA84532, 0xD8C4B0), red = b.Paint(0xB04A34), green = b.Paint(0x2F7A5A), pane = b.Paint(0x3A2E2C);
            int[] colors = { 0x2F6FB0, 0xF0EFE8, 0x2F8A5A, 0xE9C23C, 0xC23B30, 0x2F8A5A, 0xE07A2E, 0x2F5E9A, 0xC23B30, 0xE9C23C, 0x3F7D4C, 0xF0EFE8, 0x2F6FB0, 0xE9C23C, 0xC23B30, 0xF0EFE8 };
            b.Landmark(x, z, 0f, 32f, 32f, () =>
            {
                b.Hall(0f, -2f, 0f, 27f, 6f, 27f, brick, white);
                for (int side = 0; side < 4; side++)
                {
                    b.At(0f, 0f, 0f, side * 90f, () =>
                    {
                        for (float along = -11.4f; along <= 11.5f; along += 3.8f)
                        {
                            b.Slab(along, 0f, -13.5f, 2f, 2.2f, 0.1f, pane);
                            b.Disc(along, 2.2f, -13.62f, 1f, pane, 12);
                            b.Arch(along, 2.2f, -13.65f, 1.15f, 1.15f, 0.3f, 0.3f, white, 0f, 8, false);
                        }
                        b.Slab(0f, 3.7f, -13.5f, 27.4f, 0.4f, 0.4f, white, false);
                    });
                }
                void Tower(float tx, float tz, float radius, float height, int number)
                {
                    int sides = 8;
                    b.Round(tx, 4f, tz, sides, brick, true, radius, 0f, radius, height * 0.62f, radius * 1.12f, height * 0.64f, radius * 1.12f, height * 0.68f, radius * 0.74f, height * 0.68f, radius * 0.74f, height);
                    // Rows of round gables
                    for (int i = 0; i < sides; i++)
                    {
                        float angle = 360f * i / sides;
                        b.At(tx, 4f, tz, angle, () =>
                        {
                            float away = -radius * 0.93f;
                            b.Slab(0f, height * 0.2f, away, radius * 0.34f, height * 0.26f, 0.1f, pane);
                            b.Arch(0f, height * 0.5f, away - 0.15f, radius * 0.34f, radius * 0.34f, 0.22f, 0.3f, white, 0f, 6, false);
                            b.Arch(0f, height * 0.68f, -radius * 0.8f, radius * 0.3f, radius * 0.42f, 0.3f, 0.4f, i % 2 == 0 ? green : white, 0f, 6, false);
                            b.Slab(0f, height * 0.78f, -radius * 0.69f, radius * 0.2f, height * 0.16f, 0.1f, pane);
                        });
                    }
                    b.Round(tx, 4f + height - 0.3f, tz, sides, white, false, radius * 0.84f, 0f, radius * 0.84f, 0.5f);
                    b.Swirl(tx, 4f + height, tz, radius * 1.05f, b.Paint(colors[number * 2 % 16]), b.Paint(colors[(number * 2 + 1) % 16]), gold, number % 2 == 0 ? 90f : 0f);
                }
                for (int i = 0; i < 8; i++)
                {
                    bool isBig = i % 2 == 0;
                    Tower(CityMath.Sin(i * 45f) * (isBig ? 9.4f : 11.4f), CityMath.Cos(i * 45f) * (isBig ? 9.4f : 11.4f), isBig ? 3.2f : 2.3f, isBig ? 14f : 9f, i);
                }
                // The tent in the middle
                b.Round(0f, 4f, 0f, 8, brick, true, 4.2f, 0f, 4.2f, 14f, 4.8f, 14.4f, 4.8f, 15.4f, 3.7f, 15.4f, 0.9f, 32f);
                for (int i = 0; i < 8; i++)
                {
                    b.Beam(new V3(CityMath.Cos(i * 45f + 22.5f) * 3.7f, 19.4f, CityMath.Sin(i * 45f + 22.5f) * 3.7f), new V3(CityMath.Cos(i * 45f + 22.5f) * 0.9f, 36f, CityMath.Sin(i * 45f + 22.5f) * 0.9f), 0.35f, 0.35f, white, false);
                    b.At(0f, 0f, 0f, i * 45f, () => b.Arch(0f, 17.6f, -4.4f, 1.3f, 1.8f, 0.35f, 0.4f, white, 0f, 6, false));
                }
                b.Round(0f, 36f, 0f, 8, white, false, 1.1f, 0f, 1f, 1.8f);
                b.Swirl(0f, 37.6f, 0f, 1.7f, gold, gold, gold, 0f);
            });
        }

        /// <summary>
        /// The long department store with its glass roofs
        /// </summary>
        private static void Arcade(CityBuilder b, float x, float z, int white)
        {
            int wall = b.Stone(0xDDD3BE), pane = b.Paint(0x3D4A54), glass = b.Paint(0x9DB6C4);
            b.Landmark(x, z, 90f, 84f, 20f, () =>
            {
                b.Hall(0f, -1f, 0f, 82f, 14f, 18f, wall);
                for (float along = -34f; along <= 34f; along += 17f)
                    b.Gable(along, 13f, 0f, 16f, 11f, 3.4f, glass, wall, 0f, false);
                foreach (float part in new[] { -36f, 0f, 36f })
                {
                    b.Hall(part, -1f, 0f, part == 0f ? 13f : 9f, 17f, 19f, wall);
                    foreach (float side in new[] { -1f, 1f })
                    {
                        b.Box(part + side * (part == 0f ? 4.6f : 3f), 16f, -7.4f, 3f, 2f, 3f, wall);
                        b.Taper(part + side * (part == 0f ? 4.6f : 3f), 18f, -7.4f, 3.2f, 3.2f, 6f, 0.4f, 0.4f, b.Paint(0x7F8B90), -1, 0f, false);
                    }
                }
                foreach (float face in new[] { 0f, 180f })
                {
                    b.At(0f, 0f, 0f, face, () =>
                    {
                        for (float along = -38.7f; along <= 39f; along += 4.3f)
                        {
                            float away = Math.Abs(along) < 6.5f || Math.Abs(along) > 31.5f ? -9.5f : -9f;
                            b.Slab(along, 0.3f, away, 2.6f, 2.8f, 0.1f, pane);
                            b.Disc(along, 3.1f, away - 0.12f, 1.3f, pane, 12);
                            foreach (float row in new[] { 5.6f, 9.2f })
                                b.Slab(along, row, away, 2.2f, 2.5f, 0.1f, pane);
                            b.Slab(along + 2.15f, 0f, away, 0.7f, 12.6f, 0.4f, white, true, false);
                        }
                        foreach (float row in new[] { 4.8f, 8.6f, 12.4f })
                            b.Slab(0f, row, -9.1f, 82f, 0.4f, 0.6f, white, false);
                    });
                }
            });
        }

        private static void Museum(CityBuilder b, float x, float z, int white)
        {
            int brick = b.Brick(0x9C3F30, 0xB98A7A), roof = b.Paint(0xE4E9EE), pane = b.Paint(0x35302F), gold = b.Paint(0xE0B23C);
            b.Landmark(x, z, 0f, 40f, 18f, () =>
            {
                b.Hall(0f, -1f, 0f, 38f, 13f, 15f, brick);
                b.Gable(0f, 12f, 0f, 38f, 14f, 5f, roof, brick);
                foreach (float side in new[] { -1f, 1f })
                {
                    foreach (float at in new[] { 6f, 17f })
                    {
                        float tall = at == 6f ? 26f : 19f, w = at == 6f ? 5f : 5.6f;
                        b.Box(side * at, -1f, -6.4f, w, tall, 5f, brick);
                        b.Taper(side * at, tall - 1f, -6.4f, w + 0.4f, 5.4f, at == 6f ? 11f : 8f, 0.3f, 0.3f, roof, -1, 0f, false);
                        b.Cylinder(side * at, tall + (at == 6f ? 9f : 6f), -6.4f, 0.1f, 2.4f, gold, 5, false);
                        for (float row = 3f; row < tall - 4f; row += 4.4f)
                        {
                            b.Slab(side * at, row, -8.9f, 1.4f, 2.4f, 0.1f, pane);
                            b.Arch(side * at, row + 2.4f, -9f, 0.85f, 0.85f, 0.25f, 0.25f, white, 0f, 6, false);
                        }
                    }
                }
                b.Slab(0f, 0f, -7.5f, 3.4f, 4.4f, 0.1f, pane);
                foreach (float face in new[] { 0f, 180f })
                {
                    b.At(0f, 0f, 0f, face, () =>
                    {
                        for (float along = -13.4f; along <= 13.5f; along += 2.68f)
                            b.Slab(along, 6.4f, -7.5f, 1.2f, 3f, 0.1f, pane);
                        for (float along = -18f; along <= 18f; along += 1.5f)
                            b.Slab(along, 11.4f, -7.5f, 0.8f, 1.6f, 0.4f, white);
                    });
                }
            });
        }

        private static void Station(CityBuilder b, float x, float z, int white)
        {
            int wall = b.Plaster(0x8FB59B), green = b.Paint(0x3F6F5C), pane = b.Paint(0x35414A);
            b.Landmark(x, z, 300f, 50f, 17f, () =>
            {
                b.Hall(0f, -1f, 0f, 48f, 9f, 14f, wall);
                b.Taper(0f, 8f, 0f, 48.6f, 14.6f, 3f, 40f, 5f, green);
                b.Hall(0f, -1f, -1f, 13f, 13f, 15f, wall);
                b.Taper(0f, 12f, -1f, 13.6f, 15.6f, 6f, 6f, 5f, green);
                b.Box(17f, -1f, -4f, 6f, 24f, 6f, wall);
                b.Box(17f, 22f, -4f, 6.8f, 1f, 6.8f, white);
                b.Taper(17f, 23f, -4f, 6f, 6f, 9f, 0.3f, 0.3f, green);
                b.Disc(17f, 18f, -7.1f, 2f, white, 18);
                b.Slab(0f, 0f, -8.5f, 5f, 6.4f, 0.1f, pane);
                b.Disc(0f, 6.4f, -8.62f, 2.5f, pane, 16);
                b.Arch(0f, 6.4f, -8.65f, 2.8f, 2.8f, 0.5f, 0.4f, white, 0f, 10, false);
                for (float along = -22f; along <= 22f; along += 3f)
                {
                    if (Math.Abs(along) > 7f && Math.Abs(along - 17f) > 3.4f)
                    {
                        b.Slab(along, 1.6f, -7f, 1.4f, 4f, 0.1f, pane);
                        b.Slab(along + 1.5f, 0f, -7f, 0.4f, 7.6f, 0.2f, white, true, false);
                    }
                }
            });
        }
    }
}

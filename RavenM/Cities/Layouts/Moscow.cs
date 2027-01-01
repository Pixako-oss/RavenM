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

        /// <summary>The height of Red Square, the middle of its gate, and the middle of the tomb</summary>
        private const float SQUARE = 5.2f, GATE_Z = -13f, TOMB_Z = 24f;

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
                if (InKremlin(x, z, 0f))
                {
                    // The way through the gate at Red Square climbs it.
                    float climb = CityMath.Lerp(SQUARE, 10f, CityMath.Clamp((48f - x) / 20f, 0f, 1f));
                    land = CityMath.Lerp(climb, 10f, x < 28f ? 1f : CityMath.Smooth(4.8f, 12f, Math.Abs(z - GATE_Z)));
                }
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

            // Red Square, with a strip of snow along the wall
            b.Plaza(85f, 24f, 58f, 122f, 0f, snow, SQUARE, 3f);
            b.Cover(paving, (x, z, h) => x > 63f && x < 114f && z > -37f && z < 85f);
            b.Cover(cobbles, (x, z, h) => x > 74f && x < 108f && z > -22f && z < 76f && !(Math.Abs(x - 91f) < 1.6f) || x > 30f && x < 64f && Math.Abs(z - GATE_Z) < 4.6f);
            b.Cover(paving, (x, z, h) => x > 21f && x <= 30f && z > GATE_Z - 4.6f && z < 12f);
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
            RedSquare(b, snow, white);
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
            b.VehicleAt(CityVehicleType.Tank, 32f, 4f, 180f);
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
            b.Map.Eye = new V3(112f, 24f, -48f);
            b.Map.Target = new V3(64f, 15f, 18f);
            return b.Finish();
        }

        private static void Kremlin(CityBuilder b, int white, int gold, int snow)
        {
            int brick = b.Brick(0x9C3F30, 0xB98A7A), green = b.Paint(0x3F6F5C), ridge = b.Paint(0x345C4D), star = b.Paint(0xD0322A), pane = b.Paint(0x35414A), plinth = b.Stone(0xCFCABF);

            // A star with five points that is thicker in its middle
            void Star(float y, float size)
            {
                V3 Corner(int i, float face) => new V3(CityMath.Sin(i * 36f) * (i % 2 == 0 ? size : size * 0.42f) * face, y + CityMath.Cos(i * 36f) * (i % 2 == 0 ? size : size * 0.42f), 0f);
                foreach (float face in new[] { 0f, 180f })
                {
                    b.At(0f, 0f, 0f, face, () =>
                    {
                        V3 middle = new V3(0f, y, -size * 0.22f);
                        for (int i = 0; i < 10; i++)
                            b.Panel(middle, Corner(i, 1f), Corner(i + 1, 1f), middle, star);
                    });
                }
                for (int i = 0; i < 10; i++)
                    b.Beam(Corner(i, 1f), Corner(i + 1, 1f), 0.1f, 0.1f, gold, false);
            }

            // The round passage of a gate, with a rim of white stone on both sides
            void Passage(float half, float spring, float rise, float top, float depth)
            {
                const int PARTS = 12;
                V3 On(int i, float more, float z) => new V3(CityMath.Cos(180f * i / PARTS) * (half + more), spring + CityMath.Sin(180f * i / PARTS) * (rise + more), z);
                for (int i = 0; i < PARTS; i++)
                {
                    b.Panel(On(i + 1, 0f, depth / 2f), On(i + 1, 0f, -depth / 2f), On(i, 0f, -depth / 2f), On(i, 0f, depth / 2f), brick);
                    V3 side = On(i, 0f, 0f), next = On(i + 1, 0f, 0f);
                    float low = Math.Max(side.Y, next.Y);
                    b.Solid((side.X + next.X) / 2f, low, 0f, Math.Abs(side.X - next.X), top - low, depth);
                }
                foreach (float face in new[] { 0f, 180f })
                {
                    b.At(0f, 0f, 0f, face, () =>
                    {
                        float front = -depth / 2f, rim = front - 0.3f;
                        for (int i = 0; i < PARTS; i++)
                        {
                            V3 side = On(i, 0f, front), next = On(i + 1, 0f, front);
                            b.Panel(next, new V3(next.X, top, front), new V3(side.X, top, front), side, brick);
                            b.Panel(On(i + 1, 0f, rim), On(i + 1, 0.5f, rim), On(i, 0.5f, rim), On(i, 0f, rim), white);
                            b.Panel(On(i + 1, 0f, front), On(i + 1, 0f, rim), On(i, 0f, rim), On(i, 0f, front), white);
                            b.Panel(On(i + 1, 0.5f, rim), On(i + 1, 0.5f, front), On(i, 0.5f, front), On(i, 0.5f, rim), white);
                        }
                        foreach (float side in new[] { -1f, 1f })
                            b.Slab(side * (half + 0.25f), -0.5f, front, 0.5f, spring + 0.5f, 0.3f, white, true, false);
                    });
                }
            }

            // The tooth of a wall, which ends in two points
            void Tooth(float x, float y, float z, float width, float depth)
            {
                b.Box(x, y, z, width, 0.9f, depth, brick, -1, 0f, false);
                foreach (float side in new[] { -1f, 1f })
                    b.Taper(x + side * width * 0.25f, y + 0.9f, z, width / 2f, depth, 0.6f, width * 0.14f, depth, brick, -1, 0f, false, side * width * 0.17f);
            }

            void Tower(float x, float z, float yaw, float height, bool isGate, bool hasClock)
            {
                b.Landmark(x, z, yaw, 11f, 11f, () =>
                {
                    const float W = 9.4f, HALF_GATE = 3.3f;
                    float body = height * 0.42f, upper = height * 0.62f, tent = isGate ? height * 0.7f : upper, low = isGate ? 6.6f : -5f;
                    if (isGate)
                    {
                        foreach (float side in new[] { -1f, 1f })
                            b.Box(side * (W / 2f + HALF_GATE) / 2f, -5f, 0f, W / 2f - HALF_GATE, low + 5f, W, brick);
                        Passage(HALF_GATE, 3.7f, 2.2f, low, W);
                    }
                    b.Box(0f, low, 0f, W, body - low, W, brick);
                    // The part that sticks out at the top
                    b.Box(0f, body, 0f, W + 1f, 1.3f, W + 1f, brick, -1, 0f, false);
                    for (int side = 0; side < 4; side++)
                    {
                        b.At(0f, 0f, 0f, side * 90f, () =>
                        {
                            bool isPassage = isGate && side % 2 == 0;
                            foreach (float end in new[] { -1f, 1f })
                            {
                                b.Slab(end * (W / 2f - 0.45f), -1f, -W / 2f, 0.9f, body + 1f, 0.22f, brick, true, false);
                                if (isPassage)
                                    b.Slab(end * (W / 2f - 0.3f), -1f, -W / 2f, 1f, 2.1f, 0.4f, plinth);
                            }
                            if (!isPassage)
                                b.Slab(0f, -1f, -W / 2f, W + 0.8f, 2.1f, 0.4f, plinth);
                            b.Slab(0f, body * 0.62f, -W / 2f, W + 0.6f, 0.35f, 0.3f, white, false);
                            // Small arches carry the edge.
                            for (float along = -3.9f; along <= 4f; along += 1.3f)
                                b.Arch(along, body - 0.75f, -W / 2f - 0.25f, 0.5f, 0.6f, 0.2f, 0.4f, white, 0f, 4, false);
                            b.Slab(0f, body + 1.15f, -W / 2f - 0.5f, W + 1.3f, 0.3f, 0.15f, white, false);
                            for (float along = -3.2f; along <= 3.3f; along += 1.6f)
                                Tooth(along, body + 1.3f, -W / 2f - 0.25f, 1f, 0.4f);
                            // A white point on each corner
                            b.Box(-W / 2f - 0.1f, body + 1.3f, -W / 2f - 0.1f, 0.9f, 1.5f, 0.9f, white, -1, 0f, false);
                            b.Taper(-W / 2f - 0.1f, body + 2.8f, -W / 2f - 0.1f, 1f, 1f, 2.2f, 0.1f, 0.1f, green, -1, 0f, false);
                            foreach (float along in new[] { -2.2f, 2.2f })
                            {
                                float y = body * 0.7f;
                                b.Slab(along, y, -W / 2f, 1f, 2f, 0.1f, pane);
                                b.Slab(along, y - 0.3f, -W / 2f, 1.5f, 0.25f, 0.3f, white);
                                b.Arch(along, y + 2f, -W / 2f - 0.1f, 0.65f, 0.65f, 0.2f, 0.3f, white, 0f, 6, false);
                                if (!isPassage)
                                    b.Slab(along, body * 0.34f, -W / 2f, 0.5f, 1.7f, 0.1f, pane);
                            }
                            if (isPassage && hasClock)
                            {
                                // The picture above the gate
                                b.Slab(0f, 7.6f, -W / 2f, 2.3f, 3f, 0.3f, white);
                                b.Slab(0f, 7.85f, -W / 2f - 0.3f, 1.8f, 2.5f, 0.06f, gold);
                            }
                            // The second part
                            b.Box(-2.9f, body + 1.3f, -2.9f, 0.65f, upper - body - 1.3f, 0.65f, white, -1, 0f, false);
                            float face = (body + 1.3f + upper) / 2f + 0.3f;
                            if (hasClock)
                            {
                                b.Disc(0f, face, -3.3f, 2.45f, gold, 24);
                                b.Disc(0f, face, -3.42f, 2.15f, b.Paint(0x22262B), 24);
                                for (int i = 0; i < 12; i++)
                                {
                                    float sin = CityMath.Sin(i * 30f), cos = CityMath.Cos(i * 30f), from = i % 3 == 0 ? 1.45f : 1.7f;
                                    b.Beam(new V3(sin * from, face + cos * from, -3.5f), new V3(sin * 2f, face + cos * 2f, -3.5f), 0.05f, 0.16f, gold, false);
                                }
                                b.Beam(new V3(0f, face - 0.3f, -3.55f), new V3(0f, face + 1.7f, -3.55f), 0.05f, 0.14f, gold, false);
                                b.Beam(new V3(-0.2f, face - 0.1f, -3.55f), new V3(1f, face + 0.6f, -3.55f), 0.05f, 0.2f, gold, false);
                            }
                            else
                            {
                                b.Slab(0f, face - 1.3f, -3f, 1.5f, 2.3f, 0.1f, pane);
                                b.Arch(0f, face + 1f, -3.1f, 0.9f, 0.9f, 0.25f, 0.3f, white, 0f, 6, false);
                            }
                            b.Slab(0f, upper - 0.1f, -3f, 6.9f, 0.5f, 0.45f, white);
                            if (isGate)
                            {
                                // Where the bells hang
                                foreach (float end in new[] { -1f, 1f })
                                    b.Box(end * 2.1f, upper + 0.4f, -2.1f, 0.7f, tent - upper - 0.4f, 0.7f, brick, -1, 0f, false);
                                b.Arch(0f, tent - 1.5f, -2.3f, 1.75f, 1.2f, 0.35f, 0.4f, white, 0f, 8, false);
                            }
                            // Ribs and a small window in the roof
                            float tall = height - tent - 0.5f;
                            b.Beam(new V3(-3.1f, tent + 0.5f, -3.1f), new V3(-0.2f, height, -0.2f), 0.22f, 0.22f, ridge, false);
                            b.Box(0f, tent + 0.5f + tall * 0.2f, -2.35f, 1f, 1.3f, 1f, white, -1, 0f, false);
                            b.Slab(0f, tent + 0.7f + tall * 0.2f, -2.85f, 0.6f, 0.9f, 0.05f, pane);
                            b.Taper(0f, tent + 1.8f + tall * 0.2f, -2.35f, 1.3f, 1.3f, 1.2f, 0.1f, 0.1f, green, -1, 0f, false);
                        });
                    }
                    b.Box(0f, body + 1.3f, 0f, 6f, upper - body - 1.3f, 6f, brick);
                    if (isGate)
                    {
                        b.Box(0f, upper, 0f, 5.4f, 0.4f, 5.4f, white, -1, 0f, false);
                        b.Taper(0f, tent - 1.9f, 0f, 1.5f, 1.5f, 1.3f, 0.5f, 0.5f, gold, -1, 0f, false);
                    }
                    b.Box(0f, tent, 0f, 6.7f, 0.5f, 6.7f, white, -1, 0f, false);
                    b.Taper(0f, tent + 0.5f, 0f, 6.3f, 6.3f, height - tent - 0.5f, 0.5f, 0.5f, green);
                    b.Round(0f, height, 0f, 8, gold, false, 0.45f, 0f, 0.55f, 0.25f, 0.12f, 0.5f, 0.1f, 1.2f);
                    Star(height + 2.3f, 1.5f);
                });
            }

            // The round tower behind the tomb
            void RoundTower(float x, float z)
            {
                b.Landmark(x, z, 0f, 8f, 8f, () =>
                {
                    b.Round(0f, -5f, 0f, 14, brick, true, 4f, 0f, 4f, 15.4f, 4.5f, 16f, 4.5f, 17.2f, 3f, 17.2f, 3f, 20.5f);
                    b.Round(0f, -1f, 0f, 14, plinth, false, 4.35f, 0f, 4.35f, 2f, 4f, 2.2f);
                    b.Round(0f, 8f, 0f, 14, white, false, 4.2f, 0f, 4.2f, 0.35f);
                    b.Round(0f, 12f, 0f, 14, white, false, 4.65f, 0f, 4.65f, 0.3f);
                    b.Round(0f, 15.3f, 0f, 14, white, false, 3.3f, 0f, 3.3f, 0.4f);
                    b.Round(0f, 15.7f, 0f, 14, green, false, 3.2f, 0f, 0.5f, 6.4f);
                    b.Round(0f, 22f, 0f, 8, gold, false, 0.5f, 0f, 0.55f, 0.3f, 0.06f, 0.5f, 0.05f, 2.4f);
                    for (int i = 0; i < 14; i++)
                    {
                        b.At(0f, 0f, 0f, 360f * i / 14f, () =>
                        {
                            if (i % 2 == 0)
                                Tooth(0f, 12.2f, -4.2f, 0.95f, 0.4f);
                            else
                                b.Slab(0f, 9.2f, -3.9f, 0.7f, 1.8f, 0.1f, pane);
                        });
                    }
                });
            }

            void Wall(V3 start, V3 end)
            {
                const float HEIGHT = 5.5f, THICK = 2.2f;
                b.LongWall(start.X, start.Z, end.X, end.Z, HEIGHT, THICK, brick, false);
                float length = (end - start).Length, yaw = CityBuilder.Direction(start.X, start.Z, end.X, end.Z) - 90f;
                int parts = Math.Max(1, (int)(length / 14f));
                for (int i = 0; i < parts; i++)
                {
                    V3 middle = V3.Lerp(start, end, (i + 0.5f) / parts);
                    float part = length / parts, highest = float.MinValue, lowest = float.MaxValue;
                    for (float along = -0.5f; along <= 0.5f; along += 0.1f)
                    {
                        foreach (float side in new[] { -1.4f, 1.4f })
                        {
                            float h = b.Height(middle.X + CityMath.Cos(yaw) * along * part + CityMath.Sin(yaw) * side, middle.Z - CityMath.Sin(yaw) * along * part + CityMath.Cos(yaw) * side);
                            highest = Math.Max(highest, h);
                            lowest = Math.Min(lowest, h);
                        }
                    }
                    b.At(middle.X, highest + HEIGHT, middle.Z, yaw, () =>
                    {
                        foreach (float face in new[] { 0f, 180f })
                        {
                            b.At(0f, 0f, 0f, face, () =>
                            {
                                b.Slab(0f, -0.7f, -THICK / 2f, part, 0.3f, 0.2f, white, false);
                                for (float along = -part / 2f + 1f; along < part / 2f - 0.5f; along += 2.1f)
                                    Tooth(along, -0.02f, -THICK / 2f + 0.25f, 1.3f, 0.5f);
                            });
                        }
                    });
                    // White stone at the foot of the outside
                    b.At(middle.X, lowest - 0.5f, middle.Z, yaw, () =>
                    {
                        foreach (float face in new[] { 0f, 180f })
                            b.At(0f, 0f, 0f, face, () => b.Slab(0f, 0f, -THICK / 2f, part, 1.6f, 0.25f, plinth, false));
                    });
                }
            }

            for (int i = 0; i < WALLS.Length; i++)
            {
                V3 from = WALLS[i], to = WALLS[(i + 1) % WALLS.Length], way = (to - from).Normalized;
                float length = (to - from).Length, yaw = CityBuilder.Direction(from.X, from.Z, to.X, to.Z) + 90f;
                // The gate to Red Square is next to the cathedral, and not in the middle.
                bool isSquare = i == 1, isGate = isSquare || i == 3;
                float at = isSquare ? (GATE_Z - from.Z) / way.Z : length / 2f, second = isSquare ? (TOMB_Z - from.Z) / way.Z : -1f;
                V3 middle = from + way * at;
                Wall(from + way * 4f, middle - way * 5f);
                if (isSquare)
                {
                    V3 tower = from + way * second;
                    Wall(middle + way * 5f, tower - way * 3.5f);
                    Wall(tower + way * 3.5f, to - way * 4f);
                    RoundTower(tower.X, tower.Z);
                }
                else
                    Wall(middle + way * 5f, to - way * 4f);
                Tower(from.X, from.Z, yaw, i == 1 ? 26f : 30f, false, false);
                Tower(middle.X, middle.Z, yaw, isSquare ? 50f : isGate ? 42f : 28f, isGate, isSquare);
                if (!isGate)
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
        /// What stands on Red Square: the tomb with its steps and stands at the wall, the round stone platform and the monument.
        /// </summary>
        private static void RedSquare(CityBuilder b, int snow, int white)
        {
            int red = b.Stone(0x74302A), dark = b.Stone(0x3A3436), light = b.Stone(0xBFB9AE), rim = b.Paint(0x8A3A32), black = b.Paint(0x211D1F), granite = b.Paint(0x9B958B);
            const float TOMB_X = 66.5f;
            b.Landmark(TOMB_X, TOMB_Z, 270f, 23f, 13f, () =>
            {
                const float WIDE = 18f, DEEP = 12f, TOP = 3.8f;
                // Goes around a step: a band of stone, or the edge that hangs over it
                void Band(float y, float z, float width, float depth, float height, float away, int surface)
                {
                    b.Slab(0f, y, z - depth / 2f, width + away * 2f, height, away, surface);
                    b.At(0f, 0f, z, 180f, () => b.Slab(0f, y, -depth / 2f, width + away * 2f, height, away, surface));
                    foreach (float side in new[] { 90f, 270f })
                        b.At(0f, 0f, z, side, () => b.Slab(0f, y, -width / 2f, depth, height, away, surface, false));
                }
                void Step(float y, float z, float width, float depth, float height, int surface, int band)
                {
                    b.Box(0f, y, z, width, height, depth, surface);
                    Band(y + height - 0.22f, z, width, depth, 0.22f, 0.16f, rim);
                    Band(y, z, width, depth, 0.3f, 0.1f, band);
                }
                b.Hall(0f, -1f, 0f, WIDE, TOP + 1f, DEEP, red, -1, 0f, true);
                Band(-0.6f, 0f, WIDE, DEEP, 0.9f, 0.14f, dark);
                Band(TOP - 0.3f, 0f, WIDE, DEEP, 0.3f, 0.2f, rim);
                // The glass coffin
                b.Box(0f, -0.5f, 0.8f, 3.6f, 1.1f, 2f, dark);
                b.Box(0f, 0.6f, 0.8f, 3f, 0.3f, 1.4f, red);
                b.Taper(0f, 0.9f, 0.8f, 2.6f, 1f, 0.7f, 2.2f, 0.5f, b.Paint(0xA9C3CC));
                // The entrance, with the name above it
                b.Slab(0f, 0f, -DEEP / 2f, 2.4f, 2.5f, 0.1f, black);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Slab(side * 1.6f, -0.5f, -DEEP / 2f, 0.8f, 3f, 0.55f, dark);
                    b.Slab(side * 5.2f, 0.9f, -DEEP / 2f, 5.4f, 1.9f, 0.12f, dark);
                    b.Slab(side * 5.2f, 1.1f, -DEEP / 2f - 0.12f, 5f, 1.5f, 0.05f, red);
                }
                b.Slab(0f, 2.5f, -DEEP / 2f, 5.4f, 0.95f, 0.6f, dark);
                // In the letters of the real one
                int letter = b.Paint(0xC8554A);
                float[][] name =
                {
                    new[] { 0f, 0f, 0.35f, 1f, 0.35f, 1f, 0.7f, 0f },
                    new[] { 0f, 0f, 0f, 1f, 0f, 1f, 0.6f, 1f, 0f, 0.5f, 0.5f, 0.5f, 0f, 0f, 0.6f, 0f },
                    new[] { 0f, 0f, 0f, 1f, 0.6f, 0f, 0.6f, 1f, 0f, 0.5f, 0.6f, 0.5f },
                    new[] { 0f, 0f, 0f, 1f, 0.6f, 0f, 0.6f, 1f, 0f, 0f, 0.6f, 1f },
                    new[] { 0f, 0f, 0f, 1f, 0.6f, 0f, 0.6f, 1f, 0f, 0.5f, 0.6f, 0.5f },
                };
                for (int i = 0; i < name.Length; i++)
                {
                    V3 At(int from) => new V3(-1.55f + i * 0.63f + name[i][from] * 0.6f, 2.72f + name[i][from + 1] * 0.5f, -DEEP / 2f - 0.63f);
                    for (int line = 0; line < name[i].Length; line += 4)
                        b.Beam(At(line), At(line + 2), 0.07f, 0.07f, letter, false);
                }
                // The terrace, where the leaders stood
                b.Box(0f, TOP, -DEEP / 2f + 0.2f, WIDE + 0.2f, 1f, 0.4f, dark, rim);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Box(side * (WIDE / 2f - 0.15f), TOP, -1.7f, 0.3f, 1f, 8f, dark, rim);
                    // Stairs on both sides lead up to it.
                    const int STEPS = 13;
                    for (int i = 0; i < STEPS; i++)
                        b.Box(side * (WIDE / 2f + 1f), -0.5f, -3.6f + i * 0.5f, 1.8f, 0.5f + TOP * (i + 1) / STEPS, 0.5f, light);
                    b.Box(side * (WIDE / 2f + 1f), -0.5f, 3.85f, 1.8f, TOP + 0.5f, 2.4f, light);
                    b.Box(side * (WIDE / 2f + 1f), TOP, 4.95f, 1.8f, 1f, 0.2f, dark, rim);
                    b.Box(side * (WIDE / 2f + 1.8f), TOP, 3.85f, 0.2f, 1f, 2.4f, dark, rim);
                }
                Step(TOP, 0.5f, 14f, 9f, 1.5f, red, dark);
                Step(TOP + 1.5f, 0.5f, 11f, 7f, 1.2f, dark, red);
                Step(TOP + 2.7f, 0.5f, 8.6f, 5.4f, 1.1f, red, dark);
                // The hall of pillars at the top
                float last = TOP + 3.8f;
                b.Box(0f, last, 0.5f, 4.8f, 1.7f, 2f, red);
                foreach (float z in new[] { -1.5f, 2.5f })
                {
                    for (int i = 0; i < 8; i++)
                        b.Box(-3.15f + i * 0.9f, last, z, 0.36f, 1.7f, 0.36f, dark, -1, 0f, false);
                }
                foreach (float side in new[] { -3.15f, 3.15f })
                {
                    for (int i = 1; i < 4; i++)
                        b.Box(side, last, -1.5f + i, 0.36f, 1.7f, 0.36f, dark, -1, 0f, false);
                }
                b.Box(0f, last + 1.7f, 0.5f, 7.6f, 0.45f, 5.3f, red);
                b.Box(0f, last + 2.15f, 0.5f, 6.4f, 0.35f, 4.2f, dark);
                b.Box(0f, last + 2.5f, 0.5f, 5.9f, 0.1f, 3.7f, snow, -1, 0f, false);
            });
            // Rows of stone benches for guests, and spruces in front of the wall
            foreach (float z in new[] { 5.5f, 42.5f, 56f })
            {
                b.Landmark(61f, z, 270f, 11f, 3f, () =>
                {
                    for (int i = 0; i < 3; i++)
                    {
                        b.Box(0f, -0.4f, -1f + i, 11f, 0.85f + i * 0.45f, 1f, light);
                        b.Box(0f, 0.45f + i * 0.45f, -0.85f + i, 11f, 0.06f, 0.6f, snow, -1, 0f, false);
                    }
                });
            }
            foreach (float z in new[] { -31f, -26.5f, -22f, 1f, 5.5f, 10f, 38f, 42.5f, 47f, 51.5f, 56f })
                b.Tree(CityTree.Pine, 57.6f, z, 0.62f, 0x56756F);
            // A curb between the snow and the square
            foreach (var part in new[] { new V3(-37f, 0f, -18.5f), new V3(-7.5f, 0f, 12.5f), new V3(35.5f, 0f, 84f) })
            {
                b.At(63f, SQUARE, (part.X + part.Z) / 2f, 0f, () => b.Box(0f, -0.3f, 0f, 0.5f, 0.55f, part.Z - part.X, granite));
                for (float z = part.X + 1f; z < part.Z; z += 6f)
                {
                    b.At(63f, SQUARE, z, 0f, () =>
                    {
                        b.Box(0f, 0.2f, 0f, 0.4f, 0.8f, 0.4f, granite);
                        b.Taper(0f, 1f, 0f, 0.5f, 0.5f, 0.25f, 0.05f, 0.05f, granite, -1, 0f, false);
                        if (z + 6f < part.Z)
                            b.Beam(new V3(0f, 0.8f, 0f), new V3(0f, 0.8f, 6f), 0.06f, 0.06f, b.Paint(0x2B2E31), false);
                    });
                }
            }
            // The round platform where the tsars spoke
            b.Landmark(101f, -14f, 0f, 12f, 12f, () =>
            {
                b.Round(0f, -0.5f, 0f, 20, light, true, 5.6f, 0f, 5.6f, 0.75f, 5.1f, 0.75f, 5.1f, 1f, 0f, 1f);
                for (int i = 0; i < 20; i++)
                {
                    // Open at the gate
                    if (i == 9 || i == 10 || i == 11)
                        continue;
                    b.At(0f, 0f, 0f, i * 18f, () =>
                    {
                        b.Box(0f, 0.4f, 4.85f, 1.56f, 1.1f, 0.4f, light);
                        b.Box(0f, 1.5f, 4.85f, 1.62f, 0.16f, 0.56f, white, -1, 0f, false);
                    });
                }
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Box(side * 2.1f, 0f, -4.7f, 0.7f, 2.3f, 0.7f, light);
                    b.Taper(side * 2.1f, 2.3f, -4.7f, 0.9f, 0.9f, 0.5f, 0.1f, 0.1f, white, -1, 0f, false);
                }
                b.Round(0f, 0.4f, 0f, 14, light, true, 1.7f, 0f, 1.7f, 0.5f, 1.3f, 0.5f, 1.3f, 0.9f);
            });
            // The monument of the two heroes in front of the cathedral
            b.Landmark(79f, -20f, 0f, 6f, 5f, () =>
            {
                int bronze = b.Paint(0x4C6157);
                b.Box(0f, -0.5f, 0f, 5.4f, 0.9f, 4.2f, light);
                b.Box(0f, 0.4f, 0f, 4.2f, 2.2f, 3f, red);
                b.Box(0f, 2.6f, 0f, 4.6f, 0.3f, 3.4f, light);
                b.Slab(0f, 0.9f, -1.5f, 3.2f, 1.2f, 0.08f, bronze);
                // One stands and points, and the other one sits with a shield.
                b.Taper(-0.7f, 2.9f, 0f, 1.1f, 0.9f, 1.5f, 0.7f, 0.5f, bronze);
                b.Taper(-0.7f, 4.4f, 0f, 0.7f, 0.5f, 1f, 1f, 0.5f, bronze);
                b.Dome(-0.7f, 5.45f, 0f, 0.3f, 0.6f, bronze, 8, false);
                b.Beam(new V3(-1.1f, 5.2f, 0f), new V3(-2f, 6.3f, -0.4f), 0.22f, 0.22f, bronze, false);
                b.Beam(new V3(-0.3f, 5.2f, 0f), new V3(0.5f, 4.6f, -0.3f), 0.22f, 0.22f, bronze, false);
                b.Box(1f, 2.9f, 0.3f, 1.2f, 1f, 1f, bronze);
                b.Taper(1f, 3.9f, 0.3f, 0.7f, 0.5f, 1f, 0.95f, 0.5f, bronze, -1, 0f, false);
                b.Dome(1f, 4.95f, 0.3f, 0.3f, 0.6f, bronze, 8, false);
                b.Beam(new V3(0.75f, 3.8f, 0f), new V3(0.75f, 2.9f, -0.9f), 0.3f, 0.3f, bronze, false);
                b.Disc(1.7f, 3.6f, -0.75f, 0.65f, bronze, 12);
            });
            foreach (float z in new[] { -4f, 46f, 70f })
            {
                b.Lamp(72.5f, z);
                b.Lamp(109.5f, z);
            }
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
                        b.Box(part + side * (part == 0f ? 4.6f : 3f), 18f, -7.4f, 3.5f, 0.35f, 3.5f, white, -1, 0f, false);
                        b.Taper(part + side * (part == 0f ? 4.6f : 3f), 18.35f, -7.4f, 3.2f, 3.2f, 6f, 0.4f, 0.4f, b.Paint(0x7F8B90), -1, 0f, false);
                        b.Cylinder(part + side * (part == 0f ? 4.6f : 3f), 24.3f, -7.4f, 0.08f, 1.8f, b.Paint(0xE0B23C), 5, false);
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
                            b.Arch(along, 3.15f, away - 0.1f, 1.5f, 1.15f, 0.3f, 0.35f, white, 0f, 8, false);
                            b.Slab(along, 4f, away, 0.4f, 0.75f, 0.35f, white);
                            foreach (float row in new[] { 5.6f, 9.2f })
                            {
                                b.Slab(along, row, away, 2.2f, 2.5f, 0.1f, pane);
                                b.Slab(along, row - 0.25f, away, 2.7f, 0.22f, 0.35f, white);
                                if (row < 6f)
                                    b.Slab(along, row + 2.55f, away, 2.6f, 0.25f, 0.3f, white);
                                else
                                    b.Arch(along, row + 2.45f, away - 0.1f, 1.25f, 0.5f, 0.2f, 0.3f, white, 0f, 6, false);
                            }
                            b.Slab(along + 2.15f, 0f, away, 0.7f, 12.6f, 0.4f, white, true, false);
                        }
                        foreach (float row in new[] { 4.8f, 8.6f, 12.4f })
                            b.Slab(0f, row, -9f, 82f, 0.4f, 0.6f, white, false);
                        // A railing of stone along the edge of the roof
                        for (float along = -30f; along <= 30.1f; along += 2.15f)
                        {
                            if (Math.Abs(along) > 7f)
                                b.Box(along, 13f, -8.7f, 0.45f, 1.1f, 0.45f, white, -1, 0f, false);
                        }
                        foreach (float middle in new[] { -19f, 19f })
                            b.Box(middle, 13.9f, -8.7f, 24f, 0.25f, 0.5f, white, -1, 0f, false);
                        // The main entrance
                        b.Arch(0f, 11.6f, -9.7f, 3.4f, 2.6f, 0.5f, 0.5f, white, 0f, 12, false);
                        b.Slab(0f, 15.3f, -9.5f, 13.6f, 0.7f, 0.5f, white);
                        foreach (float part in new[] { -36f, 36f })
                            b.Slab(part, 15.3f, -9.5f, 9.6f, 0.7f, 0.5f, white);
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
                        foreach (float row in new[] { 5.2f, 10.8f, tall - 2f })
                            b.Box(side * at, row, -6.4f, w + 0.4f, 0.4f, 5.4f, white, -1, 0f, false);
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
                        {
                            b.Slab(along, 6.4f, -7.5f, 1.2f, 3f, 0.1f, pane);
                            b.Slab(along, 6.1f, -7.5f, 1.8f, 0.25f, 0.35f, white);
                            b.Arch(along, 9.4f, -7.6f, 0.75f, 0.75f, 0.22f, 0.3f, white, 0f, 6, false);
                            b.Slab(along + 1.34f, 5.4f, -7.5f, 0.55f, 5.5f, 0.25f, brick, true, false);
                        }
                        foreach (float row in new[] { 5.2f, 10.8f })
                            b.Slab(0f, row, -7.5f, 38f, 0.35f, 0.4f, white, false);
                        // A row of pointed gables along the roof
                        for (float along = -17.1f; along <= 17.2f; along += 3.8f)
                        {
                            b.Box(along, 11.9f, -7.2f, 3.4f, 1.1f, 0.6f, brick, -1, 0f, false);
                            b.Gable(along, 13f, -7.2f, 3.4f, 0.6f, 1.5f, white, brick, 0f, false);
                            b.Arch(along, 11.9f, -7.6f, 1.1f, 1.3f, 0.2f, 0.25f, white, 0f, 6, false);
                        }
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

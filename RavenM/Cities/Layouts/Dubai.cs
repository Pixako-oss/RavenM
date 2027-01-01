using System;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Dubai along its main road, turned so that the coast is in the north: the marina in the west, the old city at the creek in the east.
    /// </summary>
    public static class Dubai
    {
        private const float COAST = 176f, ISLE_X = -96f, ISLE_Z = 252f, LAKE_X = 10f, LAKE_Z = -112f;

        private static readonly float[] CREEK = { 168f, 260f, 172f, 170f, 178f, 90f, 160f, 20f, 170f, -60f, 220f, -120f, 262f, -190f, 270f, -250f };
        private static readonly float[] MARINA = { -300f, 150f, -286f, 96f, -230f, 76f, -190f, 100f, -186f, 200f };

        public static CityMap Build()
        {
            var b = new CityBuilder("dubai", "Dubai", 1971);
            b.Grows(CityTree.Palm, CityTree.DatePalm);
            b.Meadow = new CityMeadow { Height = 0.25f, Plants = new[] { CityTree.Bush, CityTree.Agave }, Flowers = new[] { 0xE0567A, 0xF0EBDF } };
            int sand = b.Sand(0xE3CDA0, 0xD6BC8A), paving = b.Paving(0xD6CDB8), white = b.Paint(0xF1EEE6), stone = b.Stone(0xDCD3BE), asphalt = b.Asphalt, grass = b.Grass(0x6F9A48, 0x5F883E), steel = b.Paint(0xB9C3C8), bed = b.Sand(0xB9AE8A, 0xA89C78);
            var creek = new CityRiver(CREEK, 3);
            var marina = new CityRiver(MARINA, 3);
            float Round(float x, float z, float cx, float cz) => (float)Math.Sqrt((x - cx) * (x - cx) + (z - cz) * (z - cz));
            float Lake(float x, float z) => (float)Math.Sqrt((x - LAKE_X) * (x - LAKE_X) / 2.6f + (z - LAKE_Z) * (z - LAKE_Z));
            bool InTown(float x, float z) => Math.Sqrt(x * x + z * z) < 330f && z < COAST - 24f;
            b.Landscape((x, z) =>
            {
                float land = 5f + 9f * CityMath.Smooth(300f, 380f, -z) * CityMath.Fractal(x / 60f, z / 60f, 4, 2);
                float beach = CityMath.Lerp(land, -5f, CityMath.Smooth(COAST - 10f, COAST + 26f, z));
                float level = Math.Min(beach, Math.Min(CityMath.Lerp(-5f, land, CityBuilder.Bank(creek, x, z, 20f)), CityMath.Lerp(-5f, land, CityBuilder.Bank(marina, x, z, 15f))));
                level = Math.Min(level, CityMath.Lerp(-3f, land, CityMath.Smooth(23f, 26f, Lake(x, z))));
                return CityMath.Lerp(5f, level, CityMath.Smooth(27f, 34f, Round(x, z, ISLE_X, ISLE_Z)));
            }, sand);
            b.Cover(paving, (x, z, h) => InTown(x, z));
            b.Cover(bed, (x, z, h) => h < 0f);
            b.NoHouses = (x, z) => z > COAST - 30f || Lake(x, z) < 34f;

            string[] signs = { "GOLD", "OUD", "SOUK", "CAFE", "SPICE", "DATES", "HOTEL", "SILK", "PEARL", "SHAWARMA", "DUBAI", "PERFUME" };
            int[] shops = { b.Shops(0xB89A6A, 0x2F6B4A), b.Shops(0x4A5358, 0xD9A93A), b.Shops(0xC9B48A, 0x8C2F2B) };
            int[] roofs = { b.Concrete(0xC9C0AC), b.Plaster(0xD6CAB0) };
            var town = new CityStyle
            {
                Walls = new[] { b.Plaster(0xE9D9B6), b.Plaster(0xF0E8D6), b.Plaster(0xD9C096), b.Plaster(0xE3CDA4) }, Shops = shops, Signs = signs, Roofs = roofs, Trim = b.Paint(0xF1E8D4), Accents = new[] { b.Paint(0xE9DFC8), b.Paint(0x5F9AA6) },
                Inside = b.Plaster(0xEFE4CC), Window = CityWindow.Balconies, MinFloors = 3, MaxFloors = 6, MinWidth = 13f, MaxWidth = 19f, Sidewalk = 5f, Behind = 0.75f, Coolers = 0.25f, Tables = 0.35f,
            };
            var glass = new CityStyle
            {
                Walls = new[] { b.Glass(0x5F93A6), b.Glass(0x8FB3BE), b.Glass(0x4A6F80), b.Glass(0xB9A77C, 0xD6C9A8) }, Signs = signs, Roofs = roofs, Trim = b.Paint(0xD6D9D9), Inside = b.Plaster(0xE9E6DE), Window = CityWindow.Lines, MinFloors = 9, MaxFloors = 22, MinWidth = 15f, MaxWidth = 21f,
            };
            town.Others = new[] { glass };
            town.Mix = 0.35f;
            var road = new CityStyle
            {
                Walls = glass.Walls, Signs = signs, Roofs = roofs, Trim = glass.Trim, Inside = glass.Inside, Window = CityWindow.Lines, MinFloors = 12, MaxFloors = 26, MinWidth = 16f, MaxWidth = 21f, MinDepth = 15f, MaxDepth = 18f, Sidewalk = 12f, Behind = 0f, Alleys = 0.8f,
            };
            b.Horizon(sand, glass, 0.4f);
            b.NoDistantHouses = (x, z) => z < -420f || z > 120f || Math.Abs(x) > 760f;

            CityRoad Way(float width, params float[] spots) => b.Road(width, town, asphalt, paving, spots);
            var main = b.Road(24f, road, asphalt, paving, -384f, 12f, 140f, 12f);
            b.Road(20f, road, asphalt, paving, 184f, 14f, 384f, 20f);
            var beach = Way(14f, -160f, 138f, -96f, 140f, 60f, 138f, 142f, 134f);
            var palm = Way(13f, -230f, 40f, -170f, 46f, -160f, 138f);
            Way(13f, -330f, 40f, -230f, 40f, -230f, 12f);
            Way(13f, -96f, 140f, -92f, 74f, -90f, 12f);
            Way(13f, 60f, 138f, 54f, 74f, 50f, 12f);
            Way(12f, -170f, 76f, -92f, 74f, 54f, 74f, 130f, 72f, 142f, 134f);
            Way(13f, 130f, 72f, 122f, 12f);
            // Downtown around the lake
            Way(13f, -90f, 12f, -88f, -80f, -70f, -168f, 10f, -184f, 92f, -166f, 104f, -80f, 122f, 12f);
            Way(13f, 10f, -184f, 14f, -300f);
            Way(13f, -200f, 12f, -204f, -90f, -196f, -190f, -70f, -168f);
            Way(12f, -204f, -90f, -88f, -80f);
            Way(12f, -204f, -90f, -320f, -96f);
            Way(12f, -196f, -190f, -190f, -296f);
            Way(12f, -196f, -190f, -290f, -200f);
            Way(13f, 92f, -166f, 150f, -200f, 180f, -290f);
            Way(12f, 14f, -266f, 100f, -262f, 166f, -250f);
            Way(12f, 14f, -266f, -90f, -262f, -192f, -256f);
            // Deira on the other side of the creek
            Way(13f, 206f, 140f, 212f, 90f, 204f, 14f, 216f, -50f, 268f, -110f);
            Way(12f, 212f, 90f, 330f, 96f);
            Way(12f, 206f, 140f, 262f, 142f, 320f, 140f);
            Way(12f, 262f, 142f, 264f, 16f, 268f, -110f, 330f, -120f);

            int deck = b.Concrete(0xD6CDB8);
            b.Bridge(140f, 12f, 184f, 14f, 18f, 1.6f, deck, white);
            b.BridgeOver(creek, 176f, 72f, 20f, 13f, 1.6f, deck, white);
            b.BridgeOver(creek, 196f, -92f, 20f, 13f, 1.6f, deck, white);
            Way(12f, 104f, -80f, 166f, -108f);
            // The way to the hotel on its island
            b.Road(9f, null, asphalt, paving, -96f, 140f, -96f, 152f);
            b.Bridge(-96f, 150f, -96f, 230f, 10f, 2f, deck, white);
            b.BoatRamp(creek, 178f, 112f, 20f, 1f, stone);
            b.BoatRamp(creek, 168f, 44f, 20f, -1f, stone);
            b.BoatRamp(marina, -216f, 82f, 15f, 1f, stone);
            b.Quays(creek, 20f, stone, 0.2f);
            b.Quays(marina, 15f, stone, 0.12f, 0.82f);
            b.VehicleAt(CityVehicleType.AttackBoat, -60f, 236f, 90f);

            int west = b.Point("Marina", -226f, 28f, 0, 14f, 18f, 80f);
            int sail = b.Point("Sail Hotel", -96f, 232f, -1, 8f, 14f, 60f);
            int jumeirah = b.Point("Jumeirah", -20f, 110f, -1, 14f);
            int bay = b.Point("Business Bay", -146f, -82f, -1, 13f);
            int khalifa = b.Point("Sky Tower", 6f, -70f, -1, 13f);
            int frame = b.Point("Golden Frame", 128f, -146f, -1, 14f);
            int souk = b.Point("Gold Souk", 236f, 112f, -1, 13f);
            int deira = b.Point("Deira", 264f, 4f, 1, 14f);
            b.Link(west, bay, west, jumeirah, jumeirah, sail, west, sail, bay, khalifa, jumeirah, khalifa, khalifa, frame, bay, frame, jumeirah, souk, frame, deira, souk, deira, khalifa, deira);

            SkyTower(b, 10f, -34f, white, steel);
            SailHotel(b, ISLE_X, ISLE_Z + 6f, white);
            Frame(b, 134f, -122f);
            Metro(b, white);
            Mosque(b, -20f, 86f);
            b.Skyscraper(-254f, 118f, 17f, 17f, 118f, b.Glass(0x8FB3BE), white, 1);
            Twist(b, -212f, 122f);
            b.Skyscraper(-160f, 104f, 16f, 16f, 96f, b.Glass(0xB9A77C, 0xD6C9A8), white, 2, 20f);
            // The two towers with the pointed tops
            foreach (float side in new[] { -1f, 1f })
            {
                b.Landmark(76f + side * 13f, -20f, 0f, 17f, 15f, () =>
                {
                    float height = side < 0f ? 98f : 80f;
                    b.Hall(0f, -1f, 0f, 16f, height, 14f, b.Glass(0x9DB6C0));
                    b.Taper(0f, height - 1f, 0f, 16f, 14f, 24f, 0.3f, 14f, b.Glass(0x9DB6C0));
                    b.Cylinder(0f, height + 22f, 0f, 0.3f, 18f, white, 6, false);
                });
            }
            b.Market(238f, 130f, 0f, 1, 5, 0xD9A93A, 0xB8382A, 0x2F6B8C);
            b.Market(236f, 124f, 0f, 1, 4, 0xF1E8D4, 0xD9A93A);
            for (int i = 0; i < 5; i++)
                Windtower(b, i < 3 ? 226f + i * 16f : 290f, i < 3 ? 68f : 60f - (i - 3) * 22f);
            foreach (var spot in new[] { new V3(176f, 0f, 96f), new V3(172f, 0f, 130f), new V3(162f, 0f, 22f), new V3(-20f, 0f, 250f), new V3(60f, 0f, 280f), new V3(-200f, 0f, 250f), new V3(-272f, 0f, 90f) })
                b.SailBoat(spot.X, spot.Z, spot.X * 5f);

            b.Vehicles(west, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(deira, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.VehicleAt(CityVehicleType.AttackHelicopter, -206f, -16f, 90f);
            b.VehicleAt(CityVehicleType.AttackHelicopter, 236f, 38f, 270f);
            b.VehicleAt(CityVehicleType.TransportHelicopter, -96f, 272f, 180f);
            b.Vehicles(bay, CityVehicleType.Apc);
            b.Vehicles(jumeirah, CityVehicleType.Apc);
            b.Vehicles(frame, CityVehicleType.ArmedJeep);
            b.Vehicles(bay, CityVehicleType.Jeep);
            b.Turret(CityTurretType.AntiAir, 26f, -72f, 180f);
            b.Turret(CityTurretType.AntiAir, -34f, 118f, 0f);
            b.Turret(CityTurretType.MachineGun, -88f, 224f, 180f);
            b.Turret(CityTurretType.AntiTank, -206f, 28f, 90f);
            b.Turret(CityTurretType.AntiTank, 246f, 8f, 270f);

            b.Avenue(beach, CityTree.Palm, 12f, 2.8f, 1f);
            b.Avenue(palm, CityTree.Palm, 12f, 2.8f, 1f);
            b.Avenue(main, CityTree.Palm, 18f, 4f, 1f);
            b.Life(grass, CityTree.Palm, 0.14f, new[] { 0xF1EEE6, 0xF1EEE6, 0x26282B, 0xE0B22C, 0x8C2F2B, 0xC9CBCB }, b.FoodCart, b.Hydrant);
            b.Scatter(30, LAKE_X, LAKE_Z, 62f, 5f, (x, z) => b.Tree(CityTree.Palm, x, z, 1f), (x, z) => Lake(x, z) > 27f && Lake(x, z) < 34f);
            for (int i = 0; i < 26; i++)
            {
                // Umbrellas on the beach
                float x = -150f + i * 10.5f;
                if (Math.Abs(x + 96f) > 12f)
                    b.OnGround(x, 164f, 0f, () =>
                    {
                        b.Cylinder(0f, 0f, 0f, 0.05f, 2.2f, white, 5);
                        b.Round(0f, 2f, 0f, 8, b.Paint(b.Random.Pick(0xC23B30, 0xE0A92E, 0x2F8FB0, 0xF1EEE6)), false, 1.5f, 0f, 0f, 0.6f);
                        b.Box(1.2f, 0f, 0.6f, 0.7f, 0.35f, 1.8f, white, -1, 0f, false);
                    });
            }

            b.Map.Radius = 315f;
            b.Map.Sky = new CitySky { Sun = 0xFFEDC9, SunPitch = 48f, SunYaw = 210f, Sky = 0x9DBBD0, Equator = 0xBDB49C, Ground = 0x8C7E60, Fog = 0xDFD8C4, FogDensity = 0.0013f, Thickness = 1.1f };
            b.Map.Eye = new V3(-176f, 30f, 322f);
            b.Map.Target = new V3(-62f, 54f, 170f);
            return b.Finish();
        }

        /// <summary>
        /// The highest tower of all, with three wings that end one after the other
        /// </summary>
        private static void SkyTower(CityBuilder b, float x, float z, int white, int steel)
        {
            int glass = b.Glass(0x9DB8C4, 0xC9D3D6);
            b.Landmark(x, z, 0f, 44f, 44f, () =>
            {
                b.Round(0f, -1f, 0f, 24, white, true, 20f, 0f, 20f, 1.4f);
                for (int wing = 0; wing < 3; wing++)
                {
                    int w = wing;
                    b.At(0f, 0f, 0f, wing * 120f, () =>
                    {
                        for (int part = 0; part < 4; part++)
                        {
                            float reach = 17f - part * 3.6f, top = 34f + part * 44f + w * 14f, width = 8f - part * 0.7f;
                            b.Box(0f, 1f, -reach / 2f, width, top, reach, glass, steel);
                            b.Cylinder(0f, 1f, -reach, width / 2f, top + 1.5f, glass, 10);
                            foreach (float side in new[] { -1f, 1f })
                                b.Box(side * width / 2f, 1f, -reach, 0.4f, top + 4f, 0.4f, steel, -1, 0f, false);
                        }
                    });
                }
                b.Hall(0f, 0.4f, 0f, 12.5f, 190f, 12.5f, glass, steel);
                b.Round(0f, 1f, 0f, 12, glass, false, 4.4f, 189f, 4.2f, 214f, 2.6f, 214f, 2.2f, 236f, 1f, 236f, 0.3f, 280f);
                // Three doors below small roofs
                for (int i = 0; i < 3; i++)
                    b.At(0f, 0f, 0f, i * 120f + 60f, () => b.Round(0f, 1f, -9f, 14, white, false, 4f, 3.4f, 3f, 4f));
            });
        }

        private static void SailHotel(CityBuilder b, float x, float z, int white)
        {
            int glass = b.Glass(0x6FA3B8, 0xDDE3E3), cloth = b.Paint(0xF6F5EF);
            b.Landmark(x, z, 180f, 34f, 26f, () =>
            {
                b.Hall(0f, -4f, 0f, 32f, 9f, 22f, b.Windows(0xEDE6D4), white);
                const int PARTS = 12;
                const float HEIGHT = 92f;
                float Out(float t) => 15f * (1f - t * t * 0.86f);
                for (int i = 0; i < PARTS; i++)
                {
                    float t0 = i / (float)PARTS, t1 = (i + 1) / (float)PARTS, y = 5f + t0 * HEIGHT, tall = HEIGHT / PARTS;
                    b.Taper(0f, y, 10f, Out(t0) * 1.1f, 3f, tall, Out(t1) * 1.1f, 3f, glass);
                    foreach (float side in new[] { -1f, 1f })
                    {
                        b.Beam(new V3(side * Out(t0), y, -6f), new V3(side * Out(t1), y + tall, -6f), 2.4f, 2.4f, white, false);
                        b.Panel(new V3(side * Out(t0) * 0.55f, y, 9f), new V3(side * Out(t1) * 0.55f, y + tall, 9f), new V3(side * Out(t1), y + tall, -6f), new V3(side * Out(t0), y, -6f), glass);
                        b.Panel(new V3(side * Out(t0), y, -6f), new V3(side * Out(t1), y + tall, -6f), new V3(side * Out(t1) * 0.55f, y + tall, 9f), new V3(side * Out(t0) * 0.55f, y, 9f), glass);
                    }
                    // The sail bulges out in the middle.
                    float f0 = -6f - 5f * CityMath.Sin(t0 * 180f), f1 = -6f - 5f * CityMath.Sin(t1 * 180f);
                    foreach (float side in new[] { -1f, 1f })
                    {
                        V3 a = new V3(side * Out(t0) * 0.96f, y, -6f), c = new V3(side * Out(t1) * 0.96f, y + tall, -6f), d = new V3(0f, y + tall, f1), e = new V3(0f, y, f0);
                        b.Panel(a, c, d, e, cloth);
                        b.Panel(e, d, c, a, cloth);
                    }
                    if (i % 2 == 1)
                        b.Beam(new V3(-Out(t1), y + tall, -6f), new V3(Out(t1), y + tall, -6f), 0.5f, 0.5f, white, false);
                }
                b.Hall(0f, 5f, 4f, 12f, 86f, 9f, glass);
                // The round place for helicopters, and the mast
                b.Round(0f, 82f, 14f, 18, white, false, 3f, 0f, 7f, 1.6f, 7f, 2.4f);
                b.Cylinder(0f, 90f, 2f, 0.8f, 28f, white, 8, false);
            });
        }

        private static void Frame(CityBuilder b, float x, float z)
        {
            int gold = b.Paint(0xD9AE46), pale = b.Paint(0xEBCF86);
            b.Landmark(x, z, 150f, 42f, 8f, () =>
            {
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Box(side * 17f, -1f, 0f, 5f, 74f, 6f, gold);
                    for (float y = 3f; y < 70f; y += 5f)
                    {
                        foreach (float face in new[] { 0f, 180f })
                            b.At(side * 17f, y, 0f, face, () => { b.Arch(0f, 0f, -3.05f, 1.9f, 1.9f, 0.3f, 0.2f, pale, 0f, 8, false); b.Disc(0f, 2.4f, -3.1f, 0.6f, pale, 8); });
                    }
                }
                b.Box(0f, 67f, 0f, 39f, 7f, 6f, gold);
                b.Box(0f, 69f, 0f, 28f, 2.6f, 6.2f, b.Paint(0x4C626C), -1, 0f, false);
                b.Box(0f, -1f, 0f, 30f, 1.2f, 6f, gold);
            });
            b.KeepClear(x, z, 24f, 24f, 150f);
        }

        private static void Twist(CityBuilder b, float x, float z)
        {
            int wall = b.Windows(0xD9D3C4, 0x4A6F80), trim = b.Paint(0xE6E1D4);
            b.Landmark(x, z, 0f, 20f, 20f, () =>
            {
                for (int i = 0; i < 22; i++)
                {
                    b.Box(0f, i == 0 ? -1f : i * 5f, 0f, 14f, i == 0 ? 6f : 5f, 14f, wall, trim, i * 4.1f);
                    b.Box(0f, i * 5f + 4.7f, 0f, 14.6f, 0.4f, 14.6f, trim, -1, i * 4.1f, false);
                }
            });
        }

        /// <summary>
        /// The railway on pillars next to the main road, with its golden stations
        /// </summary>
        private static void Metro(CityBuilder b, int white)
        {
            int concrete = b.Concrete(0xD0C9B8), gold = b.Paint(0xC9A046), glass = b.Paint(0x6FA3B8), blue = b.Paint(0x2F6FA0);
            const float Z = -8f;
            for (float x = -340f; x < 130f; x += 20f)
            {
                b.At(x, 5f, Z, 0f, () =>
                {
                    b.Box(10f, 8f, 0f, 20.1f, 1.2f, 6f, concrete);
                    foreach (float side in new[] { -2.8f, 2.8f })
                        b.Box(10f, 9.2f, side, 20.1f, 0.9f, 0.3f, concrete, -1, 0f, false);
                    // Not where other roads go through
                    b.Taper(10f, 7f, 0f, 2f, 2f, 1f, 3f, 5f, concrete);
                });
                float at = x + 10f;
                foreach (float crossing in new[] { -230f, -200f, -90f, 50f, 122f })
                {
                    if (Math.Abs(at - crossing) < 11f)
                        at = crossing + (at < crossing ? -11f : 11f);
                }
                b.At(at, 5f, Z, 0f, () => b.Cylinder(0f, -1f, 0f, 1f, 9f, concrete, 10));
                b.Reserve(at, Z, 3f, 3f);
            }
            foreach (float x in new[] { -146f, 14f })
            {
                b.At(x, 5f, Z, 0f, () =>
                {
                    for (int i = 0; i < 8; i++)
                    {
                        // A shell made of rings
                        float along = -21f + i * 6f, r0 = 3f + 4f * CityMath.Sin(180f * i / 8f), r1 = 3f + 4f * CityMath.Sin(180f * (i + 1) / 8f);
                        for (int part = 0; part < 8; part++)
                        {
                            float a = part * 22.5f - 90f, c = a + 22.5f;
                            b.Panel(new V3(along - 3f, 9f + CityMath.Cos(a) * r0, CityMath.Sin(a) * r0), new V3(along + 3f, 9f + CityMath.Cos(a) * r1, CityMath.Sin(a) * r1),
                                new V3(along + 3f, 9f + CityMath.Cos(c) * r1, CityMath.Sin(c) * r1), new V3(along - 3f, 9f + CityMath.Cos(c) * r0, CityMath.Sin(c) * r0), part % 4 == 1 ? glass : gold);
                        }
                    }
                    b.Box(0f, 8f, 0f, 46f, 1.2f, 9f, concrete);
                });
            }
            b.At(-60f, 5f, Z, 0f, () =>
            {
                for (int i = 0; i < 3; i++)
                {
                    b.Box(i * 14f, 9.6f, 0f, 13.4f, 3f, 2.7f, white, -1, 0f, false);
                    b.Box(i * 14f, 10.7f, 0f, 13.5f, 1f, 2.8f, b.Paint(0x2B3942), -1, 0f, false);
                    b.Box(i * 14f, 9.8f, 0f, 13.5f, 0.4f, 2.8f, blue, -1, 0f, false);
                }
            });
        }

        private static void Mosque(CityBuilder b, float x, float z)
        {
            b.Mosque(x, z - 2f, 180f, 20f, b.Stone(0xF0E6CE), b.Paint(0xE3D3AE), 2, 34f);
        }

        /// <summary>
        /// A house of the old city with a tower that catches the wind
        /// </summary>
        private static void Windtower(CityBuilder b, float x, float z)
        {
            int wall = b.Plaster(0xD6B884), wood = b.Paint(0x6B4A30), pane = b.Paint(0x3F3A32);
            b.Landmark(x, z, 0f, 13f, 13f, () =>
            {
                b.Hall(0f, -1f, 0f, 12f, 7f, 12f, wall);
                b.Box(0f, 6f, 0f, 12.4f, 0.8f, 12.4f, wall);
                b.Box(-3f, 6f, -3f, 4f, 7f, 4f, wall);
                for (int side = 0; side < 4; side++)
                {
                    b.At(-3f, 0f, -3f, side * 90f, () =>
                    {
                        foreach (float along in new[] { -1f, 0f, 1f })
                            b.Slab(along, 8.4f, -2f, 0.6f, 3.6f, 0.08f, pane);
                        for (float y = 8f; y < 12.6f; y += 2.2f)
                            b.Box(0f, y, -2.2f, 3.4f, 0.12f, 0.9f, wood, -1, 0f, false);
                    });
                    b.At(0f, 0f, 0f, side * 90f, () =>
                    {
                        b.Slab(0f, 0f, -6f, 1.8f, 2.8f, 0.1f, wood);
                        foreach (float along in new[] { -4f, 4f })
                            b.Slab(along, 1.4f, -6f, 1.2f, 1.8f, 0.1f, pane);
                    });
                }
            });
        }
    }
}

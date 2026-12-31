using System;
using System.Collections.Generic;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// The real Paris at about an eighth of its size: the bend of the Seine, the main streets and the landmarks are where
    /// they are in the city. Only the houses, the streets and the river are wider than they would be at that size.
    /// </summary>
    public static class Paris
    {
        /// <summary>
        /// The Seine from the Austerlitz bridge in the east to the Grenelle bridge in the west
        /// </summary>
        private static readonly float[] SEINE =
        {
            470f, -330f, 364f, -216f, 285f, -140f, 205f, -96f, 162f, -73f, 129f, -56f, 66f, -31f, -22f, 12f, -72f, 20f, -165f, 22f, -212f, 6f, -252f, -29f, -292f, -81f, -355f, -160f, -470f, -330f,
        };

        private const float ISLAND_X = 205f, ISLAND_Z = -96f, ISLAND_YAW = 119f;

        private static float HalfWidth(float x, float z)
        {
            float away = (float)Math.Sqrt((x - ISLAND_X) * (x - ISLAND_X) + (z - ISLAND_Z) * (z - ISLAND_Z));
            return 19f + 27f * (1f - CityMath.Smooth(48f, 96f, away));
        }

        public static CityMap Build()
        {
            var b = new CityBuilder("paris", "Paris", 75) { LampKind = 0 };
            int cream = 0xE2D5B8, slate = b.Paint(0x59616B), stone = b.Stone(0xD8CDB4), pale = b.Paint(0xE6DCC5);
            int asphalt = b.Asphalt, paving = b.Paving(0xC4B9A3), grass = b.Grass();
            int gravel = b.Dirt(0xCDBD9A, 0xBBAA86), bed = b.Dirt(0x6D6A55, 0x57563F);
            var seine = new CityRiver(SEINE, 3);

            float Island(float x, float z)
            {
                float sin = CityMath.Sin(ISLAND_YAW), cos = CityMath.Cos(ISLAND_YAW), dx = x - ISLAND_X, dz = z - ISLAND_Z;
                float along = (dx * sin + dz * cos) / 64f, across = (dx * cos - dz * sin) / 24f;
                return (float)Math.Sqrt(along * along + across * across);
            }
            b.Landscape((x, z) =>
            {
                float land = 5.5f + 1.2f * CityMath.Fractal(x / 90f, z / 90f, 3, 2);
                // Montmartre in the north, and the hill of the Pantheon
                land += 24f * (1f - CityMath.Smooth(18f, 78f, (float)Math.Sqrt((x - 176f) * (x - 176f) + (z - 318f) * (z - 318f))));
                land += 4f * (1f - CityMath.Smooth(30f, 90f, (float)Math.Sqrt((x - 222f) * (x - 222f) + (z + 238f) * (z + 238f))));
                float river = seine.Distance(x, z), width = HalfWidth(x, z);
                float bank = CityMath.Smooth(width - 2.5f, width + 1f, river);
                bank = Math.Max(bank, 1f - CityMath.Smooth(0.95f, 1.07f, Island(x, z)));
                return CityMath.Lerp(-5f, CityMath.Lerp(5.6f, land, CityMath.Smooth(width + 14f, width + 34f, river)), bank);
            }, paving);
            b.Cover(bed, (x, z, h) => h < 1f);
            b.Cover(stone, (x, z, h) => h >= -1.5f && h < 4.9f);
            b.Cover(grass, (x, z, h) => h > 14f);

            var houses = new CityStyle
            {
                Walls = new[] { b.Haussmann(cream), b.Haussmann(0xDCCCAB), b.Haussmann(0xE8DDC6) },
                Shops = new[] { b.Shops(0x4A2C2A, 0xA33B32), b.Shops(0x23402F, 0x2F6B4A), b.Shops(0x2A3850, 0x3E5F96), b.Shops(0x5A4A30, 0xC79A3C) },
                Signs = new[] { "CAFE", "HOTEL", "BAR", "TABAC", "LIVRES", "FLEURS", "BISTRO", "VINS", "PAIN", "FROMAGE", "CINEMA", "PARIS" },
                Window = CityWindow.French,
                Roof = CityRoof.Mansard,
                Roofs = new[] { slate, b.Paint(0x666E77) },
                Trim = pale,
                Accents = new[] { b.Paint(0x3C4F46), b.Paint(0x5B3A2E), b.Paint(0x2F3E54) },
                Inside = b.Plaster(0xDDD0B2),
                MinFloors = 4,
                MaxFloors = 6,
                MinWidth = 13f,
                MaxWidth = 19f,
                Sidewalk = 5f,
                Behind = 0.95f,
                Tables = 0.4f,
            };
            b.Horizon(paving, houses);

            // The star around the arch
            var champs = b.Road(20f, houses, asphalt, paving, -229f, 151f, -8f, 70f);
            b.Road(16f, houses, asphalt, paving, -229f, 151f, -330f, 188f);
            b.Road(12f, houses, asphalt, paving, -229f, 151f, -286f, 28f);
            b.Road(12f, houses, asphalt, paving, -229f, 151f, -176f, 50f);
            b.Road(12f, houses, asphalt, paving, -229f, 151f, -212f, 280f);
            b.Road(11f, houses, asphalt, paving, -229f, 151f, -300f, 255f);
            // Boulevard Haussmann, and the great boulevards past the Madeleine and the opera
            var haussmann = b.Road(13f, houses, asphalt, paving, -229f, 151f, -100f, 178f, 20f, 184f, 130f, 182f, 262f, 164f);
            b.Road(13f, houses, asphalt, paving, -100f, 178f, -74f, 94f);
            var great = b.Road(14f, houses, asphalt, paving, 16f, 122f, 82f, 114f, 170f, 122f, 285f, 92f);
            b.Road(13f, houses, asphalt, paving, -8f, 70f, 16f, 122f);
            // Rivoli, the avenue of the opera and Sebastopol
            b.Road(12f, houses, asphalt, paving, -8f, 70f, 55f, 74f, 120f, 56f, 188f, 28f, 240f, -8f, 320f, -62f);
            b.Road(13f, houses, asphalt, paving, 82f, 114f, 118f, 56f);
            var sebastopol = b.Road(13f, houses, asphalt, paving, 226f, 0f, 224f, 100f, 216f, 164f, 176f, 240f);
            // The left bank: Saint-Germain, Saint-Michel, Rennes and Montparnasse
            var germain = b.Road(13f, houses, asphalt, paving, -36f, -30f, 20f, -88f, 78f, -122f, 160f, -162f, 235f, -196f, 320f, -240f);
            b.Road(13f, houses, asphalt, paving, 172f, -166f, 150f, -226f, 140f, -300f);
            b.Road(13f, houses, asphalt, paving, 78f, -122f, 20f, -240f);
            b.Road(14f, houses, asphalt, paving, -160f, -178f, -90f, -196f, 20f, -240f, 140f, -276f);
            b.Road(12f, houses, asphalt, paving, -36f, -30f, -24f, -100f, -46f, -206f);
            b.Road(12f, houses, asphalt, paving, -168f, -18f, -132f, -80f, -128f, -186f);
            b.Road(12f, houses, asphalt, paving, 235f, -196f, 262f, -290f);
            b.Road(12f, houses, asphalt, paving, -262f, -120f, -214f, -164f, -160f, -178f);
            // Along the river
            float Bank(float t) => HalfWidth(seine.At(t).X, seine.At(t).Z) + 13f;
            b.Road(12f, houses, asphalt, paving, seine.Beside(0.2f, 0.45f, 9, t => -Bank(t)));
            b.Road(12f, houses, asphalt, paving, seine.Beside(0.49f, 0.845f, 13, t => -Bank(t)));
            b.Road(12f, houses, asphalt, paving, seine.Beside(0.505f, 0.845f, 12, Bank));

            int deck = b.Concrete(0xCBC2AE);
            void Bridge(float x, float z, float width, float rise)
            {
                float t = seine.Closest(x, z), reach = HalfWidth(x, z) + 7f;
                V3 from = seine.Beside(t, reach), to = seine.Beside(t, -reach);
                b.Bridge(from.X, from.Z, to.X, to.Z, width, rise, deck, stone);
            }
            Bridge(-252f, -29f, 13f, 1.4f);
            Bridge(-72f, 20f, 16f, 1.2f);
            Bridge(-26f, 13f, 14f, 1.2f);
            Bridge(72f, -34f, 13f, 1.2f);
            // Both arms at the island
            foreach (float side in new[] { -1f, 1f })
            {
                float t = seine.Closest(190f, -88f);
                V3 land = seine.Beside(t, side * 53f), quay = seine.Beside(t, side * 15f);
                b.Bridge(land.X, land.Z, quay.X, quay.Z, 12f, 0.6f, deck, stone, 1f, false);
            }
            foreach (float side in new[] { -1f, 1f })
            {
                float t = seine.Closest(-72f, 20f);
                foreach (float edge in new[] { -11f, 11f })
                {
                    V3 spot = seine.Beside(t, side * 25f), next = seine.Beside(t + 0.001f, side * 25f);
                    float yaw = CityBuilder.Direction(spot.X, spot.Z, next.X, next.Z);
                    GoldenColumn(b, spot.X + CityMath.Sin(yaw) * edge, spot.Z + CityMath.Cos(yaw) * edge, stone);
                }
            }

            // Boats are at the slopes, so that swimmers can get out too.
            var boats = new List<V3>();
            foreach (var spot in new[] { new V3(-196f, 0f, 1f), new V3(-130f, 0f, -1f), new V3(20f, 0f, 1f), new V3(100f, 0f, -1f), new V3(125f, 0f, 1f) })
            {
                float t = seine.ClosestX(spot.X), width = HalfWidth(seine.At(t).X, seine.At(t).Z);
                V3 top = seine.Beside(t, spot.Z * (width + 6f)), low = seine.Beside(t, spot.Z * (width - 11f)), boat = seine.Beside(t, spot.Z * (width - 15f));
                b.Slipway(top.X, top.Z, low.X, low.Z, 8f, stone);
                boats.Add(boat);
            }
            foreach (int side in new[] { -1, 1 })
                b.Quay(stone, 5f, seine.Beside(0.02f, 0.98f, 90, t => side * (HalfWidth(seine.At(t).X, seine.At(t).Z) - 0.8f)));
            var shore = new List<float>();
            for (float angle = 0f; angle <= 360f; angle += 10f)
            {
                float along = CityMath.Cos(angle) * 65.5f, across = CityMath.Sin(angle) * 25.2f, sin = CityMath.Sin(ISLAND_YAW), cos = CityMath.Cos(ISLAND_YAW);
                shore.Add(ISLAND_X + along * sin + across * cos);
                shore.Add(ISLAND_Z + along * cos - across * sin);
            }
            b.Quay(stone, 4.4f, shore.ToArray());

            // The Field of Mars behind the tower, and the lawn in front of the Invalides
            const float EIFFEL_X = -205f, EIFFEL_Z = -78f, FIELD = 141f;
            float fx = CityMath.Sin(FIELD), fz = CityMath.Cos(FIELD);
            b.Plaza(EIFFEL_X, EIFFEL_Z, 62f, 62f, FIELD, gravel);
            b.Plaza(EIFFEL_X + fx * 66f, EIFFEL_Z + fz * 66f, 40f, 68f, FIELD, gravel);
            b.Plaza(EIFFEL_X + fx * 66f, EIFFEL_Z + fz * 66f, 22f, 66f, FIELD, grass);
            b.Reserve(EIFFEL_X + fx * 34f, EIFFEL_Z + fz * 34f, 58f, 138f, FIELD);
            b.Plaza(-80f, -58f, 40f, 44f, 0f, grass);
            b.Plaza(-80f, -58f, 9f, 46f, 0f, gravel);
            b.Reserve(-80f, -56f, 42f, 52f);
            // The Tuileries between the square and the Louvre, and the Luxembourg garden
            b.Plaza(38f, 38f, 52f, 34f, 14f, gravel);
            foreach (float across in new[] { -10f, 10f })
                b.Plaza(38f + across * 0.24f, 38f + across * 0.97f, 48f, 11f, 14f, grass, float.NaN, 2f);
            b.Reserve(38f, 38f, 52f, 34f, 14f);
            b.Plaza(94f, -212f, 62f, 52f, 0f, grass);
            b.Plaza(94f, -212f, 8f, 52f, 0f, gravel);
            b.Plaza(94f, -212f, 62f, 8f, 0f, gravel);
            b.Reserve(94f, -212f, 62f, 52f);

            int arch = b.Point("Arc de Triomphe", -201f, 141f, 0, 10f);
            int eiffel = b.Point("Eiffel Tower", EIFFEL_X, EIFFEL_Z);
            int concorde = b.Point("Place de la Concorde", -8f, 66f);
            int invalides = b.Point("Les Invalides", -80f, -62f);
            int opera = b.Point("Opera", 82f, 116f);
            int louvre = b.Point("Louvre", 112f, 17f, -1, 12f);
            int island = b.Point("Notre-Dame", 194f, -90f, -1, 11f, 15f, 52f);
            int latin = b.Point("Latin Quarter", 214f, -190f, 1, 10f);
            b.Link(arch, eiffel, arch, concorde, arch, opera, eiffel, invalides, concorde, invalides, concorde, opera, concorde, louvre,
                opera, louvre, louvre, island, invalides, latin, island, latin, louvre, latin);
            b.LinkByWater(eiffel, concorde, concorde, louvre);

            Arch(b, -229f, 151f, CityBuilder.Direction(-8f, 70f, -229f, 151f), stone);
            Tower(b, EIFFEL_X, EIFFEL_Z, FIELD);
            Chaillot(b, stone);
            Obelisk(b, -8f, 76f, stone);
            b.Fountain(-27f, 58f, 4.6f, stone);
            b.Fountain(12f, 50f, 4.6f, stone);
            DomeChurch(b, -82f, -122f, stone);
            Cathedral(b, 226f, -106f, stone, slate);
            Louvre(b, 118f, 14f, stone, slate);
            Opera(b, 82f, 150f, stone);
            Temple(b, 16f, 150f, stone);
            GlassHall(b, -84f, 60f, stone);
            Pantheon(b, 222f, -240f, stone);
            Station(b, 36f, -66f, stone);
            Basilica(b, 176f, 322f);
            b.Skyscraper(-12f, -262f, 26f, 18f, 92f, b.Glass(0x3A342F, 0x4A433C), b.Paint(0x4A433C), 1);
            // The palace in the garden
            b.Landmark(94f, -176f + 2f, 180f, 34f, 14f, () =>
            {
                b.Box(0f, -1f, 0f, 32f, 10f, 11f, b.Haussmann(0xE0D4B8), slate);
                foreach (float side in new[] { -13f, 13f })
                    b.Box(side, -1f, 0f, 7f, 13f, 13f, b.Haussmann(0xE0D4B8), slate);
            });

            b.Vehicles(arch, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(latin, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(concorde, CityVehicleType.ArmedJeep);
            b.Vehicles(eiffel, CityVehicleType.Apc, CityVehicleType.Jeep);
            b.Vehicles(opera, CityVehicleType.Apc, CityVehicleType.Jeep);
            b.Vehicles(invalides, CityVehicleType.Quad);
            b.VehicleAt(CityVehicleType.Dinghy, boats[0].X, boats[0].Z, 60f);
            b.VehicleAt(CityVehicleType.Dinghy, boats[3].X, boats[3].Z, -65f);

            b.Turret(CityTurretType.MachineGun, -22f, 74f, 290f);
            b.Turret(CityTurretType.MachineGun, -196f, -52f, 20f);
            b.Turret(CityTurretType.AntiTank, -196f, 126f, 130f);
            b.Turret(CityTurretType.AntiTank, 190f, -196f, 290f);
            b.Turret(CityTurretType.MachineGun, 184f, -98f, 210f);
            b.Camp(-190f, 158f, 20f);
            b.Camp(228f, -180f, 200f);

            b.Metro(20f, 98f, 66f);
            b.Metro(100f, 104f, 0f);
            b.Metro(-150f, 134f, 200f);
            b.Metro(206f, -172f, 25f);
            b.Avenue(champs, CityTree.Round, 11f, 3f, 1f);
            b.Avenue(great, CityTree.Round, 15f, 3f, 0.85f);
            b.Avenue(haussmann, CityTree.Round, 19f, 3f, 0.8f);
            b.Avenue(germain, CityTree.Round, 16f, 3f, 0.85f);
            b.Avenue(sebastopol, CityTree.Round, 18f, 3f, 0.8f);
            b.Houses();
            for (float along = 38f; along < 100f; along += 9f)
            {
                foreach (float across in new[] { -16f, 16f })
                    b.Tree(CityTree.Round, EIFFEL_X + fx * along + fz * across, EIFFEL_Z + fz * along - fx * across, 0.9f);
            }
            for (float along = -21f; along <= 21f; along += 8.4f)
            {
                foreach (float across in new[] { -10f, 10f })
                    b.Tree(CityTree.Round, 38f + along * 0.97f + across * 0.24f, 38f - along * 0.24f + across * 0.97f, 0.8f);
            }
            b.Scatter(120, 94f, -212f, 30f, 6f, (x, z) => b.Tree(CityTree.Round, x, z, 0.95f), (x, z) => Math.Abs(x - 94f) > 7f && Math.Abs(z + 212f) > 7f);
            b.Fountain(94f, -212f, 4f, stone);
            b.Sidewalks(26f, (x, z, yaw) => b.Bench(x, z, yaw), b.Bin, b.Bicycles, b.Planter, (x, z, yaw) => b.PosterColumn(x, z), b.Kiosk, b.BusStop, b.Planter);
            b.TrafficLights();
            b.Streets(0.12f, 0x2E3F5C, 0x8C2F2B, 0xD9D7CF, 0x3B3D40, 0x5E7A6B, 0xB9A26A);
            b.Gardens(60, grass, CityTree.Round);

            b.Map.Radius = 300f;
            b.Map.Sky = new CitySky { Sun = 0xFFEBCB, SunPitch = 42f, SunYaw = 215f, Fog = 0xCAD3DA, FogDensity = 0.0013f, Grading = 1 };
            b.Map.Eye = new V3(-70f, 62f, 42f);
            b.Map.Target = new V3(-205f, 32f, -78f);
            return b.Finish();
        }

        /// <summary>
        /// A palace with three wings around the glass pyramid. Open towards the gardens.
        /// </summary>
        private static void Louvre(CityBuilder b, float x, float z, int stone, int slate)
        {
            int wall = b.Haussmann(0xDDD0B0), glass = b.Glass(0x86A9B8, 0xD8DEE0);
            b.Landmark(x, z, 17f, 82f, 42f, () =>
            {
                foreach (float side in new[] { -1f, 1f })
                {
                    Wing(8f, side * 16.5f, 58f, 9f);
                    // Pavilions at the ends
                    foreach (float end in new[] { -24f, 8f })
                    {
                        b.Box(end, -1f, side * 16.5f, 9f, 16f, 10.4f, wall);
                        b.Taper(end, 15f, side * 16.5f, 9.6f, 11f, 5.5f, 5f, 5f, slate);
                    }
                }
                Wing(36f, 0f, 9f, 24f);
                b.Box(36f, -1f, 0f, 10.4f, 17f, 9f, wall);
                b.Dome(36f, 16f, 0f, 5f, 6f, slate, 8);
                b.Box(8f, -0.6f, 0f, 14f, 0.9f, 14f, stone);
                b.Taper(8f, 0.3f, 0f, 12f, 12f, 8f, 0f, 0f, glass);
                foreach (float side in new[] { -8.6f, 8.6f })
                    b.Taper(16f, 0f, side * 0.9f, 2.6f, 2.6f, 1.7f, 0f, 0f, glass);
            });

            void Wing(float wx, float wz, float width, float depth)
            {
                b.Box(wx, -1f, wz, width, 12f, depth, wall);
                b.Box(wx, 11f, wz, width + 0.6f, 0.5f, depth + 0.6f, stone, -1, 0f, false);
                b.Taper(wx, 11.5f, wz, width, depth, 3f, width - 3f, depth - 4f, slate);
            }
        }

        private static void Opera(CityBuilder b, float x, float z, int stone)
        {
            int gold = b.Paint(0xD9A93A), green = b.Paint(0x6FA08B);
            b.Landmark(x, z, 0f, 38f, 34f, () =>
            {
                b.Box(0f, -1f, 0f, 36f, 2f, 32f, stone);
                b.Box(0f, 1f, 2f, 32f, 15f, 26f, stone);
                b.Columns(0f, 6.6f, -13f, 26f, 8, 0.6f, 7f, stone);
                b.Box(0f, 1f, -13f, 30f, 5.6f, 4f, stone);
                for (float side = -11.2f; side < 12f; side += 5.6f)
                    b.Box(side, 1f, -15.05f, 2.6f, 4.4f, 0.1f, b.Paint(0x3A3630), -1, 0f, false);
                b.Box(0f, 13.6f, -13f, 32f, 2.6f, 4.6f, stone);
                foreach (float side in new[] { -13.5f, 13.5f })
                {
                    b.Taper(side, 16.2f, -13f, 2.4f, 2f, 4.5f, 0.6f, 0.6f, gold, -1, 0f, false);
                }
                b.Round(0f, 16f, 1f, 16, green, false, 10f, 0f, 9.6f, 3f, 7f, 5.5f, 2f, 6.8f, 1.2f, 8.4f, 0f, 9f);
                b.Gable(0f, 16f, 11f, 30f, 8f, 6f, green, stone);
            });
        }

        /// <summary>
        /// The Madeleine: a church like a Greek temple, open inside.
        /// </summary>
        private static void Temple(CityBuilder b, float x, float z, int stone)
        {
            b.Landmark(x, z, 0f, 22f, 34f, () =>
            {
                b.Box(0f, -1f, 1f, 20f, 1.9f, 30f, stone);
                b.Ramp(0f, 0f, -16f, 20f, 0.9f, 4f, stone);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Box(side * 6.5f, 0.9f, 2f, 0.8f, 10f, 22f, stone);
                    for (float along = -12f; along <= 15.2f; along += 3.4f)
                        b.Cylinder(side * 9f, 0.9f, along, 0.6f, 10f, stone, 8);
                    b.Cylinder(side * 3f, 0.9f, -12f, 0.6f, 10f, stone, 8);
                    b.Box(side * 4.4f, 0.9f, -9f, 4f, 10f, 0.8f, stone);
                }
                b.Box(0f, 5.9f, -9f, 5f, 5f, 0.8f, stone);
                b.Box(0f, 0.9f, 13f, 13f, 10f, 0.8f, stone);
                b.Box(0f, 10.9f, 1f, 20f, 1.4f, 30f, stone);
                b.Gable(0f, 12.3f, 1f, 30f, 20f, 4f, stone, stone, 90f);
            });
        }

        /// <summary>
        /// The Grand Palais with its roof of glass
        /// </summary>
        private static void GlassHall(CityBuilder b, float x, float z, int stone)
        {
            int glass = b.Glass(0x8FB0B0, 0x6F9A8E);
            b.Landmark(x, z, 160f, 44f, 22f, () =>
            {
                b.Box(0f, -1f, 0f, 42f, 10f, 20f, stone);
                b.Columns(0f, 0f, -11f, 36f, 10, 0.55f, 8f, stone);
                b.Box(0f, 8f, -10.6f, 40f, 1.4f, 2.6f, stone);
                b.Taper(0f, 9f, 0f, 40f, 17f, 5f, 36f, 7f, glass);
                b.Dome(0f, 13f, 0f, 7f, 7f, glass, 12);
                b.Cylinder(0f, 19.6f, 0f, 0.5f, 3f, stone, 6, false);
            });
        }

        private static void Pantheon(CityBuilder b, float x, float z, int stone)
        {
            b.Landmark(x, z, 0f, 32f, 40f, () =>
            {
                b.Box(0f, -1f, 3f, 28f, 13f, 28f, stone);
                b.Box(0f, -1f, -13f, 18f, 1.8f, 8f, stone);
                b.Columns(0f, 0.8f, -15.6f, 15f, 6, 0.7f, 10f, stone);
                b.Box(0f, 10.8f, -13.6f, 18f, 1.4f, 6f, stone);
                b.Gable(0f, 12.2f, -13.6f, 6f, 18f, 3.4f, stone, stone, 90f);
                b.Round(0f, 12f, 3f, 16, stone, true, 8f, 0f, 8f, 3f, 6f, 3f, 6f, 11f, 6.8f, 11f, 6.8f, 12f);
                for (int i = 0; i < 12; i++)
                    b.Cylinder(CityMath.Sin(i * 30f) * 7.3f, 15f, 3f + CityMath.Cos(i * 30f) * 7.3f, 0.4f, 8f, stone, 6, false);
                b.Dome(0f, 24f, 3f, 6f, 7.5f, b.Paint(0x8C9698), 14);
                b.Cylinder(0f, 31f, 3f, 1.1f, 3.4f, stone, 8, false);
                b.Taper(0f, 34.4f, 3f, 1.4f, 1.4f, 3f, 0f, 0f, b.Paint(0xD9A93A), -1, 0f, false);
            });
        }

        /// <summary>
        /// The museum at the river that was a station, with its large clocks
        /// </summary>
        private static void Station(CityBuilder b, float x, float z, int stone)
        {
            b.Landmark(x, z, 26f, 46f, 15f, () =>
            {
                b.Box(0f, -1f, 0f, 44f, 12f, 13f, b.Haussmann(0xDED2B4), stone);
                b.Taper(0f, 11f, 0f, 44f, 13f, 4f, 40f, 5f, b.Paint(0x5E676E));
                foreach (float side in new[] { -18f, 18f })
                {
                    b.Box(side, -1f, 0f, 8f, 17f, 14f, stone);
                    b.Box(side, 9.6f, 7.02f, 4f, 4f, 0.12f, b.Paint(0xEDE6D3), -1, 0f, false);
                    b.Box(side, 11.5f, 7.1f, 0.25f, 1.7f, 0.12f, b.Paint(0x2A2D2F), -1, 0f, false);
                    b.Box(side + 0.6f, 11.4f, 7.1f, 1.3f, 0.25f, 0.12f, b.Paint(0x2A2D2F), -1, 0f, false);
                    b.Taper(side, 16f, 0f, 8.4f, 14.4f, 3.4f, 4f, 9f, b.Paint(0x5E676E));
                }
            });
        }

        /// <summary>
        /// Sacre-Coeur on its hill
        /// </summary>
        private static void Basilica(CityBuilder b, float x, float z)
        {
            int white = b.Stone(0xEDEAE0);
            b.Landmark(x, z, 0f, 32f, 34f, () =>
            {
                b.Box(0f, -4f, 0f, 24f, 15f, 28f, white);
                b.Box(0f, -4f, -15f, 16f, 12f, 3f, white);
                foreach (float side in new[] { -4.5f, 0f, 4.5f })
                    b.Box(side, 0f, -16.55f, 2.6f, 5f, 0.1f, b.Paint(0x4A443C), -1, 0f, false);
                b.Round(0f, 11f, 1f, 14, white, false, 6f, 0f, 5.4f, 7f);
                b.Dome(0f, 18f, 1f, 5.6f, 11f, white, 14, false);
                b.Cylinder(0f, 28.6f, 1f, 1f, 3.4f, white, 8, false);
                b.Dome(0f, 32f, 1f, 1.1f, 2f, white, 8, false);
                foreach (float sx in new[] { -8.5f, 8.5f })
                {
                    foreach (float sz in new[] { -8f, 10f })
                    {
                        b.Cylinder(sx, 11f, sz, 2.6f, 4f, white, 10, false);
                        b.Dome(sx, 15f, sz, 2.7f, 5.4f, white, 10, false);
                    }
                }
                b.Box(0f, -4f, 15.5f, 7f, 34f, 5f, white);
                b.Dome(0f, 30f, 15.5f, 3f, 5f, white, 10, false);
            });
        }

        /// <summary>
        /// The two curved wings across the river from the tower
        /// </summary>
        private static void Chaillot(CityBuilder b, int stone)
        {
            foreach (float side in new[] { -1f, 1f })
            {
                for (int i = 0; i < 3; i++)
                {
                    float along = side * (13f + i * 11f), back = i * i * 2.2f, yaw = 141f;
                    float x = -300f + CityMath.Cos(yaw) * along - CityMath.Sin(yaw) * (4f - back), z = 34f - CityMath.Sin(yaw) * along - CityMath.Cos(yaw) * (4f - back);
                    b.Landmark(x, z, yaw + side * i * 14f + 180f, 11.6f, 9f, () =>
                    {
                        b.Box(0f, -1f, 0f, 11.4f, i == 0 ? 15f : 11f, 8f, stone);
                        for (float px = -4.4f; px <= 4.5f; px += 2.2f)
                            b.Box(px, 0f, -4.1f, 0.9f, 9f, 0.3f, b.Paint(0x4A5054), -1, 0f, false);
                    });
                }
            }
        }

        private static void GoldenColumn(CityBuilder b, float x, float z, int stone)
        {
            b.OnGround(x, z, 0f, () =>
            {
                b.Box(0f, -4f, 0f, 3f, 14f, 3f, stone);
                b.Box(0f, 10f, 0f, 3.8f, 0.6f, 3.8f, stone, -1, 0f, false);
                b.Dome(0f, 10.6f, 0f, 1.3f, 2.8f, b.Paint(0xD9A93A), 8, false);
            });
        }

        private static void Arch(CityBuilder b, float x, float z, float yaw, int stone)
        {
            b.OnGround(x, z, yaw, () =>
            {
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Box(side * 9f, -1f, 0f, 9f, 21f, 14f, stone);
                    b.Box(side * 9f, 0f, 0f, 9.8f, 1.6f, 14.8f, stone);
                    b.Box(side * 9f, 3f, -7.4f, 4f, 8f, 0.9f, stone, -1, 0f, false);
                    b.Box(side * 9f, 3f, 7.4f, 4f, 8f, 0.9f, stone, -1, 0f, false);
                }
                b.Arch(0f, 13f, 0f, 5.2f, 5.2f, 1.6f, 14f, stone);
                b.Box(0f, 19f, 0f, 9f, 1.2f, 14f, stone);
                b.Box(0f, 20f, 0f, 27.6f, 1f, 14.8f, stone);
                b.Box(0f, 21f, 0f, 27f, 5.5f, 14f, stone);
                b.Box(0f, 26.5f, 0f, 28f, 1f, 15f, stone);
            });
            b.Reserve(x, z, 30f, 17f, yaw);
        }

        /// <summary>
        /// Four curved legs that meet high above the point. Both platforms are real, but there is no way up.
        /// </summary>
        private static void Tower(CityBuilder b, float x, float z, float yaw)
        {
            int iron = b.Paint(0x7D6248), dark = b.Paint(0x69513B), stone = b.Stone(0xCFC4AC);
            // How far the legs are from the middle at some heights
            float[] heights = { 0f, 14f, 29f, 45f, 62f, 85f, 112f }, away = { 25f, 19f, 14f, 9f, 5.4f, 3f, 1.4f }, thick = { 5.4f, 4.6f, 3.8f, 2.8f, 2f, 1.4f, 1f };
            b.OnGround(x, z, yaw, () =>
            {
                for (int corner = 0; corner < 4; corner++)
                {
                    float sx = corner % 2 == 0 ? 1f : -1f, sz = corner < 2 ? 1f : -1f;
                    b.Box(sx * 25f, -1f, sz * 25f, 8f, 2.6f, 8f, stone);
                    for (int i = 0; i + 1 < heights.Length; i++)
                    {
                        float half = thick[i] / 2f, next = thick[i + 1] / 2f;
                        for (int post = 0; post < 4; post++)
                        {
                            float px = post % 2 == 0 ? 1f : -1f, pz = post < 2 ? 1f : -1f;
                            b.Beam(new V3(sx * away[i] + px * half, heights[i] + 1f, sz * away[i] + pz * half),
                                new V3(sx * away[i + 1] + px * next, heights[i + 1] + 1f, sz * away[i + 1] + pz * next), 0.7f, 0.7f, iron, i == 0);
                        }
                        // Crossed bars between the posts
                        const int CROSSES = 3;
                        for (int step = 0; step < CROSSES; step++)
                        {
                            float t0 = step / (float)CROSSES, t1 = (step + 1) / (float)CROSSES;
                            float h0 = CityMath.Lerp(heights[i], heights[i + 1], t0) + 1f, h1 = CityMath.Lerp(heights[i], heights[i + 1], t1) + 1f;
                            float a0 = CityMath.Lerp(away[i], away[i + 1], t0), a1 = CityMath.Lerp(away[i], away[i + 1], t1);
                            float w0 = CityMath.Lerp(half, next, t0), w1 = CityMath.Lerp(half, next, t1);
                            foreach (float s in new[] { -1f, 1f })
                            {
                                b.Beam(new V3(sx * a0 - w0, h0, sz * a0 + s * w0), new V3(sx * a1 + w1, h1, sz * a1 + s * w1), 0.3f, 0.3f, dark, false);
                                b.Beam(new V3(sx * a0 + w0, h0, sz * a0 + s * w0), new V3(sx * a1 - w1, h1, sz * a1 + s * w1), 0.3f, 0.3f, dark, false);
                                b.Beam(new V3(sx * a0 + s * w0, h0, sz * a0 - w0), new V3(sx * a1 + s * w1, h1, sz * a1 + w1), 0.3f, 0.3f, dark, false);
                                b.Beam(new V3(sx * a0 + s * w0, h0, sz * a0 + w0), new V3(sx * a1 + s * w1, h1, sz * a1 - w1), 0.3f, 0.3f, dark, false);
                            }
                        }
                    }
                }
                for (int side = 0; side < 4; side++)
                {
                    b.At(0f, 0f, 0f, side * 90f, () =>
                    {
                        b.Arch(0f, 9f, -20.5f, 17.5f, 15f, 0.8f, 0.8f, iron, 0f, 14, false);
                        b.Box(0f, 27.5f, -15.4f, 34f, 3f, 1f, iron);
                        b.Box(0f, 58f, -6.6f, 15f, 2f, 0.8f, iron);
                    });
                }
                b.Box(0f, 30f, 0f, 35f, 0.8f, 35f, dark);
                b.Box(0f, 60f, 0f, 16f, 0.8f, 16f, dark);
                b.Box(0f, 112f, 0f, 6f, 3f, 6f, dark);
                b.Dome(0f, 115f, 0f, 2.4f, 3f, iron, 8, false);
                b.Box(0f, 118f, 0f, 0.5f, 12f, 0.5f, iron, -1, 0f, false);
            });
            foreach (float sx in new[] { -25f, 25f })
            {
                foreach (float sz in new[] { -25f, 25f })
                    b.Reserve(x + sx * CityMath.Cos(yaw) + sz * CityMath.Sin(yaw), z - sx * CityMath.Sin(yaw) + sz * CityMath.Cos(yaw), 10f, 10f, yaw);
            }
        }

        private static void Obelisk(CityBuilder b, float x, float z, int stone)
        {
            b.OnGround(x, z, 0f, () =>
            {
                b.Box(0f, -0.5f, 0f, 5f, 1.3f, 5f, stone);
                b.Box(0f, 0.8f, 0f, 2.8f, 2.6f, 2.8f, stone);
                b.Taper(0f, 3.4f, 0f, 1.9f, 1.9f, 15f, 1.2f, 1.2f, b.Paint(0xC99F78));
                b.Taper(0f, 18.4f, 0f, 1.2f, 1.2f, 1.6f, 0f, 0f, b.Paint(0xD9A93A));
            });
            b.Reserve(x, z, 6f, 6f);
        }

        /// <summary>
        /// Its nave is open, with doors at the front and at both sides.
        /// </summary>
        private static void Cathedral(CityBuilder b, float x, float z, int stone, int slate)
        {
            float ground = b.Plaza(x, z, 24f, 46f, ISLAND_YAW);
            int glass = b.Paint(0x35436B), rose = b.Paint(0x7B4B86);
            b.At(x, ground, z, ISLAND_YAW, () =>
            {
                // Two towers with a gate between them
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Box(side * 7f, -1f, -20f, 7f, 33f, 7f, stone);
                    b.Box(side * 7f, 32f, -20f, 7.8f, 0.8f, 7.8f, stone);
                    b.Box(side * 7f, 19f, -23.55f, 1.4f, 9f, 0.1f, glass, -1, 0f, false);
                    b.Box(side * 9f, 19f, -23.55f, 1f, 9f, 0.1f, glass, -1, 0f, false);
                    b.Box(side * 5f, 19f, -23.55f, 1f, 9f, 0.1f, glass, -1, 0f, false);
                    // The walls of the nave have a door on each side.
                    b.Box(side * 7f, 0f, -9f, 1.2f, 14f, 15f, stone);
                    b.Box(side * 7f, 0f, 10.5f, 1.2f, 14f, 18f, stone);
                    b.Box(side * 7f, 4f, 0f, 1.2f, 10f, 3f, stone);
                    for (float along = -13f; along <= 16f; along += 5.8f)
                    {
                        b.Box(side * 7.65f, 5f, along, 0.1f, 6f, 1.6f, glass, -1, 0f, false);
                        if (Math.Abs(along + 1.4f) > 2f)
                            b.Beam(new V3(side * 10f, 0f, along + 2.9f), new V3(side * 7.4f, 11f, along + 2.9f), 0.8f, 0.8f, stone, false);
                    }
                    for (float along = -11f; along <= 14f; along += 5f)
                        b.Cylinder(side * 3.6f, 0f, along, 0.5f, 13f, stone, 8);
                }
                b.Box(0f, 5f, -20f, 7f, 19f, 5f, stone);
                b.Disc(0f, 16f, -22.56f, 3.3f, stone);
                b.Disc(0f, 16f, -22.6f, 2.9f, glass);
                b.Disc(0f, 16f, -22.64f, 1.7f, rose);
                b.Disc(0f, 16f, -22.68f, 0.8f, b.Paint(0xC9A24A), 8);
                // The kings above the gates
                b.Box(0f, 11.4f, -23.6f, 21f, 0.3f, 0.5f, stone, -1, 0f, false);
                for (float king = -9.6f; king <= 9.7f; king += 1.6f)
                    b.Box(king, 9.6f, -23.6f, 0.6f, 1.7f, 0.3f, b.Paint(0xB3A98F), -1, 0f, false);
                b.Box(0f, 9.2f, -23.6f, 21f, 0.3f, 0.6f, stone, -1, 0f, false);
                foreach (float side in new[] { -7f, 7f })
                {
                    b.Box(side, 0f, -23.6f, 3f, 4.6f, 0.2f, b.Paint(0x3B2C22), -1, 0f, false);
                    b.Disc(side, 4.6f, -23.72f, 1.5f, b.Paint(0x3B2C22), 10);
                }
                b.Box(0f, 0f, 19.5f, 14f, 14f, 1.2f, stone);
                b.Gable(0f, 14f, 1.4f, 37.5f, 16f, 7.5f, slate, stone, 90f);
                b.Taper(0f, 19f, 3f, 2.4f, 2.4f, 20f, 0f, 0f, slate, -1, 0f, false);
            });
            b.Reserve(x, z, 21f, 48f, ISLAND_YAW);
        }

        private static void DomeChurch(CityBuilder b, float x, float z, int stone)
        {
            float ground = b.Plaza(x, z, 40f, 34f, 0f);
            int gold = b.Paint(0xD9A93A);
            b.At(x, ground, z, 180f, () =>
            {
                b.Box(0f, -1f, 0f, 34f, 1.6f, 28f, stone);
                b.Box(0f, 0.6f, 0f, 28f, 14f, 22f, stone);
                for (float px = -8f; px <= 8f; px += 4f)
                    b.Cylinder(px, 0.6f, -12.4f, 0.7f, 11f, stone, 8);
                b.Box(0f, 11.6f, -12.2f, 20f, 1.4f, 3.2f, stone);
                b.Gable(0f, 13f, -12.2f, 20f, 3.2f, 3f, stone, stone);
                b.Round(0f, 14.6f, 0f, 16, stone, true, 9.5f, 0f, 9.5f, 9f, 10f, 9f, 10f, 10f);
                b.Dome(0f, 24.6f, 0f, 9f, 12f, gold, 16);
                b.Cylinder(0f, 36f, 0f, 1.6f, 4f, gold, 8, false);
                b.Taper(0f, 40f, 0f, 1.4f, 1.4f, 8f, 0f, 0f, gold, -1, 0f, false);
            });
            b.Reserve(x, z, 38f, 34f);
        }
    }
}

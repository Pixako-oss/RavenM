using System;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Istanbul on two continents: the old city, Galata on the other side of the Golden Horn, and Asia behind the Bosphorus.
    /// </summary>
    public static class Istanbul
    {
        private static readonly float[] BOSPHORUS = { 250f, 470f, 238f, 384f, 196f, 200f, 176f, 90f, 176f, 0f, 200f, -110f, 262f, -250f, 330f, -384f, 370f, -470f };
        private static readonly float[] HORN = { 176f, 6f, 110f, 12f, 40f, 34f, -40f, 76f, -120f, 132f, -190f, 210f, -236f, 300f, -260f, 384f, -270f, 470f };

        private const float WIDE = 42f, HALF = 21f;

        public static CityMap Build()
        {
            var b = new CityBuilder("istanbul", "Istanbul", 1453) { LampKind = 0 };
            b.Grows(CityTree.Poplar, CityTree.Cypress);
            b.Grows(CityTree.Round, CityTree.Plane, CityTree.StonePine, CityTree.Olive, CityTree.Plane);
            b.Grows(CityTree.Palm, CityTree.DatePalm);
            b.Meadow = new CityMeadow { Flowers = new[] { 0xC4434B, 0xE9CF4F, 0xD9789A }, Blooming = 0.16f };
            int stone = b.Stone(0xC9BFA8), pale = b.Paint(0xE6DECB), paving = b.Paving(0xBEB4A2), cobbles = b.Cobbles(0x8C8378), grass = b.Grass(0x76964C, 0x5F8040), asphalt = b.Asphalt, bed = b.Dirt(0x6D6A55, 0x57563F), lead = b.Paint(0x8C979C);
            var strait = new CityRiver(BOSPHORUS, 3);
            var horn = new CityRiver(HORN, 3);
            float Round(float x, float z, float cx, float cz) => (float)Math.Sqrt((x - cx) * (x - cx) + (z - cz) * (z - cz));
            b.Landscape((x, z) =>
            {
                float sea = 1f - CityMath.Smooth(-292f, -288f, z);
                float shore = Math.Min(Math.Min(strait.Distance(x, z) - WIDE, horn.Distance(x, z) - HALF), z + 288f);
                float hills = 6.5f * (1f - CityMath.Smooth(20f, 130f, Round(x, z, 56f, 190f))) + 4.5f * (1f - CityMath.Smooth(20f, 130f, Round(x, z, -80f, -60f))) + 9f * CityMath.Smooth(270f, 370f, x);
                float land = 5f + hills * CityMath.Smooth(16f, 70f, shore);
                float bank = Math.Min(Math.Min(CityBuilder.Bank(strait, x, z, WIDE), CityBuilder.Bank(horn, x, z, HALF)), 1f - sea);
                // The islet with the Maiden's Tower
                bank = Math.Max(bank, 1f - CityMath.Smooth(11f, 14f, Round(x, z, 200f, -52f)));
                return CityMath.Lerp(-6f, land, bank);
            }, paving);
            b.Cover(bed, (x, z, h) => h < 1f);
            bool InGarden(float x, float z) => x > 74f && x < 170f && z < -14f && z > -104f && strait.Distance(x, z) > WIDE + 8f && horn.Distance(x, z) > HALF + 8f;
            b.Cover(grass, (x, z, h) => InGarden(x, z));
            b.NoHouses = (x, z) => InGarden(x, z) || Round(x, z, 200f, -52f) < 20f;

            string[] signs = { "KEBAP", "SIMIT", "CAY", "BAKLAVA", "HAMAM", "HALI", "LOKUM", "OTEL", "BALIK", "KAHVE", "BAZAR", "DONER" };
            int[] shops = { b.Shops(0x6B4A34, 0xB8382A), b.Shops(0x3F5A66, 0xE4DDCB), b.Shops(0x4F6B4A, 0xD9A93A), b.Shops(0x7A3B34, 0x2F6B8C) };
            int[] roofs = { b.RoofTiles(0xB0583A), b.RoofTiles(0xA04E36), b.RoofTiles(0xBD6A48) };
            var ottoman = new CityStyle
            {
                Walls = new[] { b.Plaster(0xE8C98E), b.Plaster(0xD98E6C), b.Plaster(0xB5C7B8), b.Plaster(0xE9DFC8), b.Planks(0x9C6B4A), b.Plaster(0xC97B66), b.Plaster(0x9DB5C2) }, Shops = shops, Signs = signs, Roof = CityRoof.Hip, Roofs = roofs, Trim = pale,
                Accents = new[] { b.Paint(0x5B4030), b.Paint(0x3E6A5C), b.Paint(0xF0EAD8) }, Inside = b.Plaster(0xE6DAC0), Window = CityWindow.Shutters, MinFloors = 3, MaxFloors = 5, MinWidth = 10f, MaxWidth = 15f, Sidewalk = 3.6f, Behind = 0.9f, Tables = 0.45f, Alleys = 0.35f,
            };
            var modern = new CityStyle
            {
                Walls = new[] { b.Plaster(0xDCD2BE), b.Brick(0xC98C6A, 0xE0D0B8), b.Plaster(0xE3C3A0) }, Shops = shops, Signs = signs, Roof = CityRoof.Gable, Roofs = roofs, Trim = pale, Accents = new[] { b.Paint(0xC9B7A0), b.Paint(0x7D9AA6) },
                Inside = b.Plaster(0xE6DAC0), Window = CityWindow.Balconies, MinFloors = 4, MaxFloors = 7, Coolers = 0.2f, Tables = 0.3f, Banners = 0.1f,
            };
            ottoman.Others = new[] { modern };
            ottoman.Mix = 0.35f;
            b.Horizon(paving, ottoman, 0.02f);

            CityRoad Way(float width, params float[] spots) => b.Road(width, ottoman, asphalt, paving, spots);
            // The old city
            var coast = Way(13f, -330f, -262f, -150f, -266f, 20f, -268f, 130f, -258f, 172f, -214f);
            var divan = Way(14f, 60f, -128f, 0f, -108f, -60f, -86f, -150f, -78f, -240f, -92f, -330f, -84f);
            Way(12f, 60f, -128f, 96f, -132f, 128f, -180f, 130f, -258f);
            Way(12f, 0f, -108f, 4f, -190f, 20f, -268f);
            Way(13f, 60f, -128f, 52f, -60f, 42f, -8f);
            Way(12f, -60f, -86f, -70f, -180f, -64f, -266f);
            Way(12f, -150f, -78f, -158f, -170f, -150f, -266f);
            Way(12f, -240f, -92f, -250f, -180f, -244f, -264f);
            Way(12f, -250f, -180f, -158f, -170f, -70f, -180f, 4f, -190f);
            b.RiverRoad(horn, HALF, -1f, 0.24f, 0.84f, 16, 13f, ottoman, paving);
            Way(12f, -60f, -86f, -46f, -10f, -22f, 24f);
            Way(12f, -150f, -78f, -140f, 20f, -112f, 84f);
            Way(12f, -240f, -92f, -232f, 60f, -220f, 160f);
            Way(12f, -46f, -10f, -140f, 20f, -232f, 60f, -320f, 70f);
            // Galata and Pera
            b.RiverRoad(horn, HALF, 1f, 0.19f, 0.84f, 16, 13f, ottoman, paving);
            var istiklal = b.Road(12f, ottoman, cobbles, paving, 60f, 62f, 62f, 130f, 60f, 190f, 50f, 246f);
            Way(13f, 50f, 246f, 40f, 310f);
            Way(13f, 60f, 62f, 116f, 60f, 122f, 130f, 138f, 206f, 172f, 300f);
            Way(12f, 62f, 130f, 122f, 130f);
            Way(12f, 50f, 246f, 104f, 232f, 142f, 220f);
            Way(12f, 62f, 130f, -20f, 134f, -80f, 160f);
            Way(12f, 50f, 246f, -40f, 240f, -130f, 236f, -154f, 228f);
            Way(12f, -20f, 134f, -40f, 240f, -50f, 310f);
            Way(12f, -130f, 236f, -140f, 310f);
            // Asia
            Way(13f, 296f, 310f, 262f, 196f, 240f, 90f, 240f, 0f, 262f, -90f, 318f, -210f);
            Way(12f, 240f, 90f, 330f, 100f);
            Way(12f, 240f, 0f, 330f, -10f);
            Way(12f, 262f, 196f, 330f, 200f);

            int deck = b.Concrete(0xBDB7A8);
            b.BridgeOver(horn, 44f, 30f, HALF, 15f, 1.6f, deck, stone, CityBridge.Arches);
            b.BridgeOver(horn, -100f, 116f, HALF, 14f, 1.6f, deck, stone, CityBridge.Arches);
            float at = strait.Closest(196f, 206f);
            V3 west = strait.Beside(at, WIDE + 9f), east = strait.Beside(at, -WIDE - 9f);
            // The first bridge between the continents
            b.Bridge(west.X, west.Z, east.X, east.Z, 14f, 6f, b.Paint(0xC3C8C8), b.Paint(0xA9B1B4), 1f, true, CityBridge.Hanging);
            b.BoatRamp(horn, 78f, 20f, HALF, -1f, stone);
            b.BoatRamp(horn, -10f, 60f, HALF, 1f, stone);
            b.BoatRamp(strait, 176f, 60f, WIDE, -1f, stone, CityVehicleType.AttackBoat);
            b.BoatRamp(strait, 176f, 110f, WIDE, 1f, stone, CityVehicleType.AttackBoat);
            b.Quays(horn, HALF, stone, 0.14f);
            b.Quays(strait, WIDE, stone);
            b.Quay(stone, 5f, -384f, -289.5f, 232f, -289.5f);

            int sultan = b.Point("Sultanahmet", 60f, -150f, 0, 13f);
            int bazaar = b.Point("Grand Bazaar", -60f, -86f, -1, 12f);
            int fener = b.Point("Fener", -140f, 20f, -1, 12f);
            int eminonu = b.Point("Eminonu", 42f, -14f, -1, 13f, 18f, 80f);
            int galata = b.Point("Galata", 62f, 88f, -1, 11f, 18f, 90f);
            int uskudar = b.Point("Uskudar", 240f, 46f, -1, 13f, 18f, 90f);
            int ortakoy = b.Point("Ortakoy", 124f, 176f, -1, 12f, 18f, 90f);
            int taksim = b.Point("Taksim", 34f, 262f, 1, 14f);
            b.Link(sultan, bazaar, sultan, eminonu, bazaar, fener, bazaar, eminonu, eminonu, galata, fener, galata, fener, taksim, galata, taksim, galata, ortakoy, ortakoy, taksim, ortakoy, uskudar);
            b.LinkByWater(eminonu, uskudar, galata, uskudar);

            // Hagia Sophia, the Blue Mosque and Suleymaniye on their hills
            int rose = b.Plaster(0xC98A6E);
            b.Mosque(106f, -112f, 90f, 28f, rose, lead, 4, 40f);
            b.Mosque(62f, -222f, 180f, 34f, b.Stone(0xCFCCC4), b.Paint(0x7F93A0), 6, 46f);
            b.Mosque(-96f, -34f, 0f, 30f, b.Stone(0xD6CDB8), lead, 4, 42f);
            b.Mosque(-196f, -126f, 0f, 24f, b.Stone(0xD6CDB8), lead, 2, 36f);
            b.Mosque(92f, 176f, 270f, 16f, b.Stone(0xEAE4D6), lead, 2, 26f);
            b.Mosque(276f, 40f, 90f, 24f, b.Stone(0xD6CDB8), lead, 2, 36f);
            Galata(b, 88f, 96f, stone);
            Topkapi(b, 118f, -58f, stone, lead);
            Bazaar(b, -34f, -138f, stone);
            Maiden(b, 200f, -52f);
            b.Landmark(24f, -160f, 0f, 5f, 5f, () =>
            {
                b.Box(0f, -0.5f, 0f, 4f, 2.4f, 4f, stone);
                b.Taper(0f, 1.9f, 0f, 2.2f, 2.2f, 17f, 1.5f, 1.5f, b.Stone(0xC79A7C));
                b.Taper(0f, 18.9f, 0f, 1.5f, 1.5f, 1.4f, 0.1f, 0.1f, b.Stone(0xC79A7C), -1, 0f, false);
            });
            b.Statue(34f, 284f, 180f, 9f, stone, b.Paint(0x5B4A38));
            b.Ship(214f, 130f, 10f, 40f, 0xE8E4DA, false);
            b.Ship(268f, -330f, 60f, 74f, 0x7A2F2A, true);
            foreach (var spot in new[] { new V3(150f, 0f, 20f), new V3(10f, 0f, 46f), new V3(-60f, 0f, 92f), new V3(196f, 0f, -140f), new V3(-170f, 0f, 186f), new V3(100f, 0f, -330f) })
                b.SailBoat(spot.X, spot.Z, spot.X * 3f, b.Random.Pick(0xF1ECE0, 0xD9A08C, 0xE9D9A8));

            b.Vehicles(sultan, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(taksim, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(bazaar, CityVehicleType.Apc);
            b.Vehicles(ortakoy, CityVehicleType.Apc);
            b.Vehicles(uskudar, CityVehicleType.ArmedJeep, CityVehicleType.Jeep);
            b.Vehicles(fener, CityVehicleType.Jeep);
            b.Turret(CityTurretType.MachineGun, 52f, -26f, 0f);
            b.Turret(CityTurretType.MachineGun, 48f, 74f, 200f);
            b.Turret(CityTurretType.AntiTank, 74f, -138f, 330f);
            b.Turret(CityTurretType.AntiTank, 48f, 250f, 180f);
            b.Turret(CityTurretType.MachineGun, 230f, 60f, 270f);
            b.Market(-90f, -108f, 10f, 2, 4, 0xB8382A, 0xD9A93A, 0x2F6B8C, 0x7A3A6B);
            b.Market(20f, -30f, 0f, 2, 3, 0xB8382A, 0xE4DDCB, 0x2F6B8C);

            b.Avenue(coast, CityTree.Palm, 18f, 2.4f, 0.9f);
            b.Avenue(divan, CityTree.Round, 17f, 2.4f, 0.75f);
            b.Avenue(istiklal, CityTree.Round, 24f, 2.2f, 0.6f);
            b.Bus(60f, 158f, 0f, 0xB8241F);
            b.Life(grass, CityTree.Poplar, 0.16f, new[] { 0xE0B22C, 0xE0B22C, 0xEDEBE4, 0x26282B, 0x2F5E86, 0x8C2F2B }, b.FoodCart, b.Kiosk, b.Planter);
            b.Scatter(80, 108f, -56f, 60f, 5f, (x, z) => b.Tree(b.Random.Chance(0.5f) ? CityTree.Poplar : CityTree.Round, x, z, 1f), InGarden);

            b.Map.Radius = 310f;
            b.Map.Sky = new CitySky { Sun = 0xFFE3BC, SunPitch = 34f, SunYaw = 255f, Sky = 0x9DB0C2, Fog = 0xD6CFC4, FogDensity = 0.0015f, Grading = 1 };
            b.Map.Eye = new V3(40f, 34f, -92f);
            b.Map.Target = new V3(100f, 22f, -112f);
            return b.Finish();
        }

        private static void Galata(CityBuilder b, float x, float z, int stone)
        {
            int roof = b.Paint(0x5F6E78), pane = b.Paint(0x3A3A38), wall = b.Stone(0xC4B090);
            b.Landmark(x, z, 0f, 16f, 16f, () =>
            {
                b.Round(0f, -1.5f, 0f, 18, wall, true, 7f, 0f, 6.6f, 26f, 7.1f, 26f, 7.1f, 27f, 6.4f, 27f, 6.4f, 33f, 7.3f, 33f, 7.3f, 34.4f, 6f, 34.4f, 6f, 38f);
                b.Round(0f, 36.5f, 0f, 18, roof, false, 6.6f, 0f, 0.4f, 13f, 0.1f, 17f);
                for (int i = 0; i < 12; i++)
                {
                    b.At(0f, 0f, 0f, i * 30f, () =>
                    {
                        b.Slab(0f, 26.6f, -6.4f, 1.7f, 3.4f, 0.1f, pane);
                        b.Disc(0f, 30f, -6.52f, 0.85f, pane, 10);
                        b.Slab(0f, 33.6f, -5.9f, 1.2f, 1.8f, 0.1f, pane);
                    });
                    if (i % 3 == 0)
                        b.At(0f, 0f, 0f, i * 30f, () =>
                        {
                            foreach (float row in new[] { 7f, 13f, 19f })
                                b.Slab(0f, row, -6.75f, 0.9f, 2f, 0.12f, pane);
                        });
                }
            });
        }

        private static void Topkapi(CityBuilder b, float x, float z, int stone, int lead)
        {
            b.Landmark(x, z, 270f, 30f, 14f, () =>
            {
                b.Hall(0f, -1f, 2f, 28f, 8f, 9f, stone, lead);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Round(side * 6f, -1f, -4f, 8, stone, true, 2.6f, 0f, 2.6f, 13f);
                    b.Round(side * 6f, 12f, -4f, 8, lead, false, 3f, 0f, 0.1f, 8f);
                }
                b.Box(0f, -1f, -3f, 9f, 11f, 3f, stone);
                b.Slab(0f, 0f, -4.5f, 3.4f, 5f, 0.1f, b.Paint(0x4A3526));
                for (float along = -13f; along <= 13f; along += 3.2f)
                {
                    b.Dome(along, 7f, 2f, 1.4f, 1.3f, lead, 10, false);
                    if (Math.Abs(along) > 5f)
                        b.Slab(along, 1.4f, -2.5f, 1.4f, 3f, 0.1f, b.Paint(0x3A444C));
                }
                b.Box(10f, 7f, 3f, 4f, 9f, 4f, stone);
                b.Taper(10f, 16f, 3f, 4.6f, 4.6f, 7f, 0.1f, 0.1f, lead, -1, 0f, false);
            });
        }

        /// <summary>
        /// The hall of the bazaar, which has a wide passage from one end to the other
        /// </summary>
        private static void Bazaar(CityBuilder b, float x, float z, int stone)
        {
            int wall = b.Plaster(0xDDBE8C), lead = b.Paint(0x8C979C), red = b.Paint(0xA3402E), cream = b.Paint(0xEFE4CC);
            b.Landmark(x, z, 90f, 52f, 24f, () =>
            {
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Box(0f, -1f, side * 10.6f, 50f, 9f, 1f, wall);
                    foreach (float end in new[] { -1f, 1f })
                        b.Box(end * 24.6f, -1f, side * 7.4f, 1f, 9f, 7.4f, wall);
                    for (float along = -20f; along <= 20f; along += 5f)
                    {
                        b.Cylinder(along, 0f, side * 3.8f, 0.4f, 6f, stone, 8);
                        b.Arch(along + 2.5f, 5f, side * 3.8f, 2.4f, 2.2f, 0.5f, 0.6f, (int)(along + 20f) % 10 < 5 ? red : cream, 0f, 8, false);
                        // Stands with goods along the walls
                        b.Box(along + 2.5f, 0f, side * 8.6f, 4f, 1f, 1.8f, b.Planks(0x7A5638));
                        for (int i = 0; i < 4; i++)
                            b.Dome(along + 1f + i * 1f, 1f, side * 8.4f, 0.42f, 0.55f, b.Paint(b.Random.Pick(0xD9A93A, 0xB8382A, 0x7A3A6B, 0x3F7D4C, 0xC8672E)), 7, false);
                        b.Slab(along + 2.5f, 2.6f, side > 0f ? 10.1f : -10.1f + 0.06f, 2.6f, 2.2f, 0.05f, b.Paint(b.Random.Pick(0xA3402E, 0x2F5E86, 0x7A3A6B)));
                    }
                }
                b.Box(0f, 8f, 0f, 50.6f, 0.6f, 22.6f, wall, lead);
                foreach (float end in new[] { -1f, 1f })
                    b.Arch(end * 24.6f, 4.4f, 0f, 3.6f, 3.4f, 0.8f, 1.1f, stone, 90f, 10, false);
                for (float along = -21f; along <= 21f; along += 6f)
                {
                    foreach (float across in new[] { -6f, 0f, 6f })
                        b.Dome(along, 8.6f, across, 2.3f, 1.9f, lead, 10, false);
                }
            });
            b.KeepClear(x, z, 7f, 66f);
        }

        private static void Maiden(CityBuilder b, float x, float z)
        {
            int white = b.Plaster(0xEFE9DA), lead = b.Paint(0x5F6E78), pane = b.Paint(0x3A444C);
            b.OnGround(x, z, 0f, () =>
            {
                b.Box(0f, -1f, 0f, 15f, 1.6f, 15f, b.Stone(0xC9BFA8));
                b.Box(-1f, 0.6f, 0f, 11f, 5f, 9f, white);
                b.Gable(-1f, 5.6f, 0f, 11.6f, 9.6f, 2.6f, b.RoofTiles(0xB0583A), white);
                b.Box(3f, 0.6f, 0f, 4.6f, 14f, 4.6f, white);
                b.Box(3f, 14.6f, 0f, 5.8f, 0.5f, 5.8f, white);
                b.Box(3f, 15f, 0f, 3.4f, 3f, 3.4f, white);
                b.Dome(3f, 18f, 0f, 2.1f, 2f, lead, 10, false);
                b.Cylinder(3f, 20f, 0f, 0.1f, 6f, lead, 5, false);
                for (float along = -5f; along < 1f; along += 2f)
                    b.Slab(along, 2f, -4.5f, 0.9f, 2f, 0.1f, pane);
                b.Slab(3f, 9f, -2.3f, 0.9f, 2f, 0.1f, pane);
            });
        }
    }
}

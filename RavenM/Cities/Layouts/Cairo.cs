using System;
using System.Collections.Generic;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Cairo at both sides of the Nile, with the pyramids in the southwest and the citadel on its hill in the east.
    /// </summary>
    public static class Cairo
    {
        private const float ISLAND = 60f, HILL_X = 246f, HILL_Z = -152f;

        private static float Middle(float z) => 6f * CityMath.Sin(z * 0.9f);
        private static float Half(float z) => 23f + 30f * (1f - CityMath.Smooth(70f, 135f, Math.Abs(z - ISLAND)));
        private static float East(float z) => Middle(z) + Half(z);
        private static float West(float z) => Middle(z) - Half(z);

        public static CityMap Build()
        {
            var b = new CityBuilder("cairo", "Cairo", 969);
            b.Grows(CityTree.Palm, CityTree.DatePalm);
            b.Meadow = new CityMeadow { Height = 0.4f, Density = 1.1f, Plants = new[] { CityTree.Bush, CityTree.Agave }, Flowers = new[] { 0xE0567A, 0xF0EBDF } };
            int stone = b.Stone(0xD2BC8C), pale = b.Paint(0xE2D2AC), paving = b.Paving(0xC4B08A), sand = b.Sand(), asphalt = b.Asphalt, grass = b.Grass(0x7F9A4A, 0x9A9A5C), dust = b.Dirt(0xC9AE7E, 0xB59A6C), bed = b.Dirt(0x7A6A4C, 0x655840), quay = b.Stone(0xB9A47C);
            float Island(float x, float z) => (float)Math.Sqrt((x - 1f) * (x - 1f) / 484f + (z - ISLAND) * (z - ISLAND) / 6700f);
            float Hill(float x, float z) => (float)Math.Sqrt((x - HILL_X) * (x - HILL_X) + (z - HILL_Z) * (z - HILL_Z));
            // The desert begins behind the last houses of Giza.
            float Desert(float x, float z) => CityMath.Smooth(-20f, 20f, -x * 0.75f - z - 235f);
            b.Landscape((x, z) =>
            {
                float land = 5f + Desert(x, z) * (5f + 5f * CityMath.Fractal(x / 70f, z / 70f, 11, 2));
                land = CityMath.Lerp(24f, land, CityMath.Smooth(44f, 92f, Hill(x, z)));
                float bank = Math.Max(CityMath.Smooth(-2f, 1.5f, x - East(z)), 1f - CityMath.Smooth(-1.5f, 2f, x - West(z)));
                bank = Math.Max(bank, 1f - CityMath.Smooth(0.95f, 1.06f, Island(x, z)));
                return CityMath.Lerp(-5f, land, bank);
            }, dust);
            b.Cover(sand, (x, z, h) => Desert(x, z) > 0.4f);
            b.Cover(bed, (x, z, h) => h < 1f);
            b.Cover(grass, (x, z, h) => h > 2f && Island(x, z) < 1f);
            b.NoHouses = (x, z) => Desert(x, z) > 0.2f || Island(x, z) < 1.2f || Hill(x, z) < 90f;

            string[] signs = { "KOSHARI", "CAFE", "CAIRO", "NILE", "SHISHA", "PAPYRUS", "SPICE", "HOTEL", "BAZAAR", "FALAFEL", "GOLD", "TEA" };
            int[] shops = { b.Shops(0x8C6A42, 0x2F6B4A), b.Shops(0xA98A5A, 0xB04A2E), b.Shops(0x6B5238, 0x3E5F96), b.Shops(0xB89A6A, 0xD9A93A) };
            int[] roofs = { b.Concrete(0xBCA884), b.Plaster(0xC4AD82) };
            var flats = new CityStyle
            {
                Walls = new[] { b.Plaster(0xD9BE8E), b.Plaster(0xC9A877), b.Brick(0xB57F56, 0xCBB28A), b.Plaster(0xE3CFA6), b.Brick(0xC4966A, 0xD6C09A) }, Shops = shops, Signs = signs, Roofs = roofs, Trim = pale,
                Accents = new[] { b.Paint(0xC9B088), b.Paint(0x7D9A8C), b.Paint(0x9A6B4A) }, Inside = b.Plaster(0xDCCBA2), Window = CityWindow.Balconies, MinFloors = 4, MaxFloors = 8, MinWidth = 11f, MaxWidth = 17f,
                Sidewalk = 4f, Behind = 0.85f, Coolers = 0.35f, Tables = 0.3f, Banners = 0.12f,
            };
            var old = new CityStyle
            {
                Walls = new[] { b.Stone(0xCDB07C), b.Plaster(0xD6BA88), b.Stone(0xD8C294) }, Shops = shops, Signs = signs, Roofs = roofs, Trim = b.Paint(0xBFA373), Accents = new[] { b.Paint(0x6B4A30), b.Paint(0x4E7A72) },
                Inside = b.Plaster(0xDCCBA2), Window = CityWindow.Shutters, MinFloors = 2, MaxFloors = 4, MinWidth = 10f, MaxWidth = 15f, Tables = 0.3f,
            };
            flats.Others = new[] { old };
            flats.Mix = 0.4f;
            b.Horizon(sand, flats);
            b.NoDistantHouses = (x, z) => Desert(x, z) > 0.1f || x > 300f && z < 60f;

            CityRoad Way(float width, params float[] spots) => b.Road(width, flats, asphalt, paving, spots);
            float[] Along(Func<float, float> bank, float away, params float[] zs)
            {
                var spots = new List<float>();
                foreach (float z in zs)
                {
                    spots.Add(bank(z) + away);
                    spots.Add(z);
                }
                return spots.ToArray();
            }
            var corniche = Way(13f, Along(East, 14f, -300f, -190f, -110f, -55f, -20f, 30f, 100f, 140f, 185f, 230f, 300f));
            var west = Way(13f, Along(West, -14f, -250f, -190f, -110f, -55f, -20f, 30f, 100f, 140f, 185f, 230f, 300f));
            float e30 = East(30f) + 14f, w30 = West(30f) - 14f, e100 = East(100f) + 14f, w100 = West(100f) - 14f;
            Way(14f, e30, 30f, 112f, 30f, 186f, 40f, 256f, 60f, 325f, 72f);
            Way(13f, e100, 100f, 152f, 104f, 256f, 60f);
            Way(13f, 112f, 30f, 152f, 104f, 170f, 200f, 180f, 300f);
            Way(13f, 112f, 30f, 98f, -60f, 74f, -180f, 66f, -300f);
            Way(12f, 186f, 40f, 188f, -60f, 160f, -170f, 74f, -180f, East(-190f) + 14f, -190f);
            Way(12f, 98f, -60f, 188f, -60f, 262f, -44f, 320f, -40f);
            Way(12f, 256f, 60f, 252f, 190f, 240f, 300f);
            Way(12f, East(230f) + 14f, 230f, 170f, 200f, 252f, 190f, 320f, 180f);
            Way(12f, 160f, -170f, 150f, -300f);
            Way(12f, 66f, -270f, 153f, -264f, 230f, -260f);
            // The way up to the citadel
            b.Road(11f, null, asphalt, stone, 262f, -44f, 256f, -80f, 246f, -122f);
            Way(14f, w30, 30f, -130f, 22f, -220f, 30f, -320f, 26f);
            Way(13f, w100, 100f, -126f, 110f, -218f, 114f, -310f, 120f);
            Way(13f, -130f, 22f, -126f, 110f, -120f, 212f, -124f, 300f);
            Way(12f, West(230f) - 14f, 230f, -120f, 212f, -216f, 210f, -290f, 216f);
            Way(12f, -220f, 30f, -218f, 114f, -216f, 210f, -210f, 300f);
            Way(14f, -130f, 22f, -118f, -70f, -112f, -130f);
            Way(12f, -220f, 30f, -216f, -40f, -118f, -70f, West(-55f) - 14f, -55f);
            Way(12f, West(-190f) - 14f, -190f, -70f, -160f, -112f, -130f);
            b.Road(11f, null, dust, sand, -112f, -130f, -146f, -176f, -138f, -240f, -170f, -300f);
            // The roads on the island
            var garden = b.Road(9f, null, asphalt, paving, 0f, 112f, 0f, 100f, 0f, 30f, 0f, 14f);

            int deck = b.Concrete(0xC9B892), rail = b.Paint(0x6F8577);
            foreach (float z in new[] { 30f, 100f })
            {
                b.Bridge(East(z) + 7f, z, 15f, z, 13f, 1.2f, deck, rail);
                b.Bridge(West(z) - 7f, z, -14f, z, 13f, 1.2f, deck, rail);
            }
            b.Bridge(East(-110f) + 7f, -110f, West(-110f) - 7f, -110f, 13f, 1.6f, deck, rail);
            void Ramp(float z, bool isEast, CityVehicleType boat)
            {
                float shore = isEast ? East(z) : West(z), way = isEast ? -1f : 1f;
                b.CoastRamp(shore - way * 6f, z, shore + way * 11f, z, quay, boat);
            }
            Ramp(-160f, true, CityVehicleType.Dinghy);
            Ramp(-14f, false, CityVehicleType.Dinghy);
            Ramp(64f, true, CityVehicleType.Dinghy);
            var banks = new List<float>();
            for (float z = -384f; z <= 384f; z += 8f)
                banks.Add(z);
            b.Quay(quay, 5f, Along(East, 0.8f, banks.ToArray()));
            b.Quay(quay, 5f, Along(West, -0.8f, banks.ToArray()));

            int giza = b.Point("Giza Pyramids", -134f, -214f, 0, 14f);
            int dokki = b.Point("Dokki", -130f, 22f, -1, 12f);
            int gezira = b.Point("Cairo Tower", 4f, 76f, -1, 9f);
            int tahrir = b.Point("Tahrir Square", 112f, 30f, -1, 16f);
            int ramses = b.Point("Ramses Station", 170f, 196f, -1, 13f);
            int khan = b.Point("Khan el-Khalili", 230f, 92f, -1, 13f);
            int coptic = b.Point("Old Cairo", 74f, -180f, -1, 12f);
            int citadel = b.Point("Citadel", 240f, -134f, 1, 13f);
            b.Link(giza, dokki, giza, coptic, dokki, gezira, gezira, tahrir, tahrir, ramses, tahrir, coptic, tahrir, khan, ramses, khan, khan, citadel, coptic, citadel, dokki, coptic);
            b.LinkByWater(gezira, coptic);

            Pyramid(b, -232f, -208f, 88f, 56f, sand);
            Pyramid(b, -318f, -296f, 82f, 54f, sand);
            Pyramid(b, -240f, -330f, 44f, 27f, sand);
            Pyramid(b, -196f, -336f, 20f, 12f, sand);
            Sphinx(b, -160f, -196f, stone);
            CairoTower(b, -7f, 60f);
            Museum(b, 92f, 68f);
            b.Statue(131f, 48f, 220f, 9f, stone, b.Paint(0x5B4A38));
            b.Landmark(102f, 8f, 0f, 9f, 9f, () => b.Taper(0f, -0.5f, 0f, 2.2f, 2.2f, 17f, 1.2f, 1.2f, stone));
            Station(b, 206f, 226f, stone);
            Fort(b, HILL_X, HILL_Z, stone);
            Church(b, 100f, -206f, stone);
            b.Mosque(208f, 96f, 45f, 20f, stone, b.Paint(0xC2A878), 1, 32f);
            b.Mosque(214f, -30f, 0f, 24f, stone, b.Paint(0xC9B48A), 2, 38f);
            b.Mosque(-170f, 72f, 90f, 20f, b.Stone(0xE2D2AC), b.Paint(0x5E8F7E), 1, 30f);
            b.Market(236f, 100f, 0f, 3, 5, 0xB04A2E, 0xD9A93A, 0x2F6B8C, 0x7A3A6B, 0x3F7D4C);
            b.Market(94f, -156f, 0f, 2, 3, 0xB04A2E, 0xD9A93A, 0x3F7D4C);
            b.Skyscraper(54f + 44f, 128f, 20f, 16f, 58f, b.Windows(0xD9C7A0), pale, 1);

            b.Vehicles(giza, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.VehicleAt(CityVehicleType.Tank, 262f, -118f, 330f);
            b.VehicleAt(CityVehicleType.ArmedJeep, 222f, -122f, 40f);
            b.VehicleAt(CityVehicleType.Jeep, 214f, -134f, 60f);
            b.VehicleAt(CityVehicleType.Quad, 274f, -134f, 320f);
            b.VehicleAt(CityVehicleType.AttackHelicopter, -166f, -262f, 60f);
            b.VehicleAt(CityVehicleType.AttackHelicopter, 214f, -160f, 300f);
            b.Vehicles(dokki, CityVehicleType.Apc);
            b.Vehicles(khan, CityVehicleType.Apc);
            b.Vehicles(tahrir, CityVehicleType.ArmedJeep);
            b.Vehicles(coptic, CityVehicleType.Jeep);
            b.Vehicles(ramses, CityVehicleType.Quad);
            b.Turret(CityTurretType.AntiAir, -118f, -230f, 45f);
            b.Turret(CityTurretType.AntiAir, 262f, -138f, 320f);
            b.Turret(CityTurretType.MachineGun, 12f, 88f, 90f);
            b.Turret(CityTurretType.MachineGun, 124f, 14f, 120f);
            b.Turret(CityTurretType.AntiTank, 236f, -112f, 0f);
            b.Camp(-122f, -196f, 60f);

            b.Avenue(corniche, CityTree.Palm, 15f, 2.6f, 1f);
            b.Avenue(west, CityTree.Palm, 16f, 2.6f, 1f);
            b.Avenue(garden, CityTree.Palm, 10f, 2.4f, 0.9f);
            foreach (var spot in new[] { new V3(4f, 0f, -210f), new V3(-8f, 0f, -30f), new V3(36f, 0f, 0f), new V3(-34f, 0f, 150f), new V3(10f, 0f, 210f), new V3(-6f, 0f, -260f) })
                b.SailBoat(spot.X, spot.Z, spot.X * 7f, 0xF1ECE0);
            b.Life(grass, CityTree.Palm, 0.18f, new[] { 0xEDEBE4, 0xEDEBE4, 0x26282B, 0x2F5E86, 0x9C3B34, 0xB9A26A }, b.FoodCart, Jars);
            b.Scatter(40, 0f, ISLAND, 78f, 5f, (x, z) => b.Tree(CityTree.Palm, x, z, 1f), (x, z) => Island(x, z) < 0.88f);
            b.Scatter(12, -160f, -240f, 60f, 6f, (x, z) => Camel(b, x, z, b.Random.Range(0f, 360f)), (x, z) => Desert(x, z) > 0.8f);
            b.Scatter(40, -200f, -250f, 160f, 5f, (x, z) => b.OnGround(x, z, x * 9f, () => b.Box(0f, -0.6f, 0f, b.Random.Range(1f, 2.6f), b.Random.Range(1.2f, 2.6f), b.Random.Range(1f, 2f), stone)), (x, z) => Desert(x, z) > 0.8f);
            b.Scatter(16, -120f, -160f, 60f, 5f, (x, z) => b.Tree(CityTree.Palm, x, z, 1f), (x, z) => Desert(x, z) < 0.7f && b.Height(x, z) > 3f);

            void Jars(float x, float z, float yaw)
            {
                b.OnGround(x, z, yaw, () =>
                {
                    for (int i = 0; i < 4; i++)
                        b.Round(-1.2f + i * 0.8f, 0f, i % 2 * 0.3f, 8, b.Paint(b.Random.Pick(0xA9623C, 0x8C4B2E, 0xC08A5A)), false, 0.2f, 0f, 0.36f, 0.35f, 0.3f, 0.7f, 0.14f, 0.85f, 0.2f, 1f);
                });
                b.MarkProp(x, z, 3f, 1.4f, yaw);
            }

            b.Map.Radius = 310f;
            b.Map.Sky = new CitySky { Sun = 0xFFE2B0, SunPitch = 46f, SunYaw = 235f, Sky = 0xA9B2B8, Equator = 0xB8A98C, Ground = 0x7A6A4C, Fog = 0xDCCBA6, FogDensity = 0.0016f, Thickness = 1.25f };
            b.Map.Eye = new V3(-96f, 44f, -120f);
            b.Map.Target = new V3(-232f, 22f, -214f);
            return b.Finish();
        }

        /// <summary>
        /// Rows of large blocks that get smaller. The lowest ones can be climbed with some effort.
        /// </summary>
        private static void Pyramid(CityBuilder b, float x, float z, float width, float height, int ground)
        {
            int block = b.Stone(0xCDB07A), old = b.Stone(0xBFA06C);
            b.Landmark(x, z, 0f, width, width, () =>
            {
                float part = 1.9f;
                int rows = (int)(height / part);
                for (int row = 0; row < rows; row++)
                {
                    float w = width * (1f - row / (float)rows) + 0.6f;
                    b.Box(0f, row == 0 ? -3f : row * part, 0f, w, row == 0 ? part + 3f : part, w, row % 5 == 3 ? old : block);
                }
            }, ground);
            // Fallen blocks around it
            for (int i = 0; i < 16; i++)
            {
                float angle = i * 22.5f + 8f, away = width * 0.62f;
                b.OnGround(x + CityMath.Clamp(CityMath.Sin(angle) * away * 1.5f, -away, away), z + CityMath.Clamp(CityMath.Cos(angle) * away * 1.5f, -away, away), angle * 3f, () => b.Box(0f, -0.5f, 0f, 1.8f, 1.6f, 1.4f, block));
            }
        }

        private static void Sphinx(CityBuilder b, float x, float z, int stone)
        {
            int face = b.Paint(0xC9AE78), dark = b.Paint(0x8C744A);
            b.Landmark(x, z, 270f, 13f, 34f, () =>
            {
                b.Box(0f, -1f, 3f, 7f, 6.4f, 22f, stone);
                b.Taper(0f, 5.4f, 3f, 6.6f, 21.6f, 1.4f, 4.6f, 20f, stone);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Box(side * 2.9f, -1f, -11.6f, 1.9f, 2.6f, 9f, stone);
                    b.Box(side * 4.4f, -1f, 9f, 2.4f, 4f, 8f, stone);
                }
                b.Box(0f, 4f, -7.6f, 4.6f, 4f, 3.4f, stone);
                // The head with its cloth
                b.Taper(0f, 7.6f, -8f, 3f, 3f, 4f, 3.2f, 3f, face);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Taper(side * 2.1f, 6.6f, -7.6f, 1.9f, 2.6f, 5.4f, 0.8f, 2.4f, stone, -1, 0f, true, side * -0.5f);
                    b.Slab(side * 0.7f, 10f, -9.5f, 0.6f, 0.35f, 0.06f, dark);
                }
                b.Box(0f, 11.4f, -7.8f, 3.6f, 0.9f, 3.2f, stone);
                b.Box(0f, 9.2f, -9.6f, 0.5f, 0.6f, 0.3f, dark, -1, 0f, false);
                b.Box(0f, 8.5f, -9.55f, 1.2f, 0.2f, 0.12f, dark, -1, 0f, false);
            });
        }

        private static void CairoTower(CityBuilder b, float x, float z)
        {
            int lattice = b.Paint(0xE0CDA2), dark = b.Paint(0x9A855C), pane = b.Paint(0x4C5C60);
            b.Landmark(x, z, 0f, 11f, 11f, () =>
            {
                b.Round(0f, -0.5f, 0f, 16, b.Paint(0xC9B48A), true, 6f, 0f, 5.6f, 2.4f);
                b.Round(0f, 1.5f, 0f, 12, dark, true, 2.6f, 0f, 2.4f, 66f);
                // Diagonal pieces that open up like a flower at the top
                for (int i = 0; i < 12; i++)
                {
                    foreach (float way in new[] { -1f, 1f })
                    {
                        for (int level = 0; level < 8; level++)
                        {
                            float a = i * 30f + way * level * 15f, y = 2f + level * 8f;
                            b.Beam(new V3(CityMath.Sin(a) * 3.2f, y, CityMath.Cos(a) * 3.2f), new V3(CityMath.Sin(a + way * 15f) * 3.2f, y + 8f, CityMath.Cos(a + way * 15f) * 3.2f), 0.34f, 0.34f, lattice, false);
                        }
                    }
                    b.Beam(new V3(CityMath.Sin(i * 30f) * 3.2f, 66f, CityMath.Cos(i * 30f) * 3.2f), new V3(CityMath.Sin(i * 30f) * 6f, 76f, CityMath.Cos(i * 30f) * 6f), 0.5f, 0.5f, lattice, false);
                }
                b.Round(0f, 67f, 0f, 16, pane, false, 3.2f, 0f, 5.2f, 7f);
                b.Round(0f, 76f, 0f, 16, lattice, false, 6.4f, 0f, 6.4f, 0.8f);
                b.Round(0f, 76.8f, 0f, 12, pane, false, 3f, 0f, 3f, 3.4f);
                b.Round(0f, 80.2f, 0f, 12, lattice, false, 3.4f, 0f, 3.4f, 0.6f, 0.5f, 0.8f, 0.3f, 14f);
            });
        }

        private static void Museum(CityBuilder b, float x, float z)
        {
            int red = b.Plaster(0xC07A5C), trim = b.Paint(0xE6D3AE), pane = b.Paint(0x4A4A44);
            b.Landmark(x, z, 180f, 40f, 24f, () =>
            {
                b.Hall(0f, -1f, 0f, 38f, 11f, 20f, red);
                b.Box(0f, 10f, 0f, 38.8f, 0.9f, 20.8f, trim);
                b.Box(0f, -1f, -9f, 11f, 15f, 6f, red);
                b.Box(0f, 14f, -9f, 11.8f, 0.9f, 6.8f, trim);
                b.Arch(0f, 5.4f, -12.2f, 3.4f, 3.4f, 1f, 0.6f, trim, 0f, 12, false);
                b.Slab(0f, 0f, -12f, 5.6f, 5.4f, 0.1f, pane);
                b.Disc(0f, 5.4f, -12.15f, 2.8f, pane, 14);
                b.Dome(0f, 10.9f, 2f, 5.4f, 4.6f, b.Paint(0xD6C096), 16);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Box(side * 17.4f, -1f, -8.4f, 5.4f, 13f, 6f, red);
                    b.Box(side * 17.4f, 12f, -8.4f, 6f, 0.8f, 6.6f, trim);
                    for (float along = 7.4f; along < 14.6f; along += 2.4f)
                    {
                        b.Slab(side * along, 1.4f, -10f, 1.3f, 6f, 0.1f, pane);
                        b.Cylinder(side * (along + 1.2f), 0f, -10.6f, 0.28f, 9.6f, trim, 8);
                    }
                }
                for (int side = 1; side < 4; side++)
                {
                    float length = side == 2 ? 36f : 18f, away = side == 2 ? 10f : 19f;
                    b.At(0f, 0f, 0f, side * 90f, () =>
                    {
                        for (float along = -length / 2f + 1.6f; along < length / 2f - 1f; along += 3f)
                            b.Slab(along, 1.6f, -away, 1.4f, 6f, 0.1f, pane);
                    });
                }
            });
        }

        private static void Station(CityBuilder b, float x, float z, int stone)
        {
            int pane = b.Paint(0x3F4A4A), trim = b.Paint(0xEBDDB8);
            b.Landmark(x, z, 225f, 40f, 16f, () =>
            {
                b.Hall(0f, -1f, 0f, 38f, 10f, 13f, stone);
                foreach (float part in new[] { -16f, 0f, 16f })
                {
                    float w = part == 0f ? 12f : 7f, h = part == 0f ? 15f : 12f;
                    b.Hall(part, -1f, -0.4f, w, h, 14f, stone);
                    for (float along = -w / 2f + 0.6f; along < w / 2f; along += 1.2f)
                        b.Box(part + along, h - 1f, -7f, 0.6f, 1.2f, 0.5f, trim, -1, 0f, false);
                    b.Slab(part, 0f, -7.4f, w * 0.45f, h * 0.45f, 0.1f, pane);
                    b.Arch(part, h * 0.45f, -7.5f, w * 0.225f, w * 0.25f, 0.5f, 0.3f, trim, 0f, 8, false);
                    b.Disc(part, h * 0.45f, -7.45f, w * 0.22f, pane, 12);
                }
                for (float along = -13f; along <= 13f; along += 2.6f)
                {
                    if (Math.Abs(along) > 6.5f && Math.Abs(along) < 12f)
                        b.Slab(along, 1.4f, -6.5f, 1.2f, 5f, 0.1f, pane);
                }
            });
        }

        /// <summary>
        /// The walls around the top of the hill, and the large mosque inside
        /// </summary>
        private static void Fort(CityBuilder b, float x, float z, int stone)
        {
            const int SIDES = 12;
            for (int i = 0; i < SIDES; i++)
            {
                float a = 360f * i / SIDES + 15f, c = a + 360f / SIDES;
                V3 from = new V3(x + CityMath.Sin(a) * 45f, 0f, z + CityMath.Cos(a) * 45f), to = new V3(x + CityMath.Sin(c) * 45f, 0f, z + CityMath.Cos(c) * 45f);
                // The road goes through the north side.
                if (i != SIDES - 1)
                    b.LongWall(from.X, from.Z, to.X, to.Z, 5f, 2f, stone, true);
                b.OnGround(from.X, from.Z, 0f, () => b.Round(0f, -3f, 0f, 12, stone, true, 3.6f, 0f, 3.2f, 10f, 3.8f, 10.4f, 3.8f, 12f));
            }
            b.Mosque(x + 2f, z - 14f, 180f, 27f, b.Stone(0xE0D0AA), b.Paint(0xAEB4B2), 2, 46f);
        }

        /// <summary>
        /// The church with two bell towers, and what is left of the round Roman towers
        /// </summary>
        private static void Church(CityBuilder b, float x, float z, int stone)
        {
            int white = b.Plaster(0xEFE4CC), roman = b.Brick(0xB98A62, 0xD6C09A), wood = b.Paint(0x5B4030);
            b.Landmark(x, z, 90f, 20f, 26f, () =>
            {
                b.Box(0f, -1f, 2f, 15f, 9f, 20f, white);
                b.Gable(0f, 8f, 2f, 20f, 15f, 3.4f, wood, white, 90f);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Box(side * 6f, -1f, -9f, 4f, 15f, 4f, white);
                    b.Box(side * 6f, 14f, -9f, 3f, 4f, 3f, white);
                    b.Slab(side * 6f, 14.6f, -10.5f, 1.2f, 2.4f, 0.1f, wood);
                    b.Dome(side * 6f, 18f, -9f, 1.6f, 1.8f, white, 10, false);
                    b.Box(side * 6f, 19.8f, -9f, 0.16f, 1.6f, 0.16f, wood, -1, 0f, false);
                    b.Box(side * 6f, 20.6f, -9f, 0.8f, 0.16f, 0.16f, wood, -1, 0f, false);
                }
                for (int i = 0; i < 3; i++)
                {
                    b.Slab(-2.6f + i * 2.6f, 0f, -8f, 1.6f, 4f, 0.1f, wood);
                    b.Arch(-2.6f + i * 2.6f, 4f, -8.1f, 0.9f, 0.9f, 0.3f, 0.2f, stone, 0f, 8, false);
                }
            });
            b.Landmark(x + 4f, z + 26f, 0f, 14f, 14f, () => b.Round(0f, -1f, 0f, 18, roman, true, 6.4f, 0f, 6.2f, 8f, 5.4f, 8f, 5.4f, 3f));
        }

        internal static void Camel(CityBuilder b, float x, float z, float yaw)
        {
            b.OnGround(x, z, yaw, () =>
            {
                int fur = b.Paint(0xB98F5A), cloth = b.Paint(b.Random.Pick(0xB04A2E, 0x2F6B8C, 0x7A3A6B));
                foreach (float side in new[] { -0.3f, 0.3f })
                {
                    foreach (float end in new[] { -0.75f, 0.75f })
                        b.Box(side, 0f, end, 0.18f, 1.2f, 0.18f, fur, -1, 0f, false);
                }
                b.Round(0f, 1.05f, 0f, 8, fur, false, 0.35f, 0f, 0.55f, 0.3f, 0.5f, 0.7f, 0.3f, 1f, 0.1f, 1.2f);
                b.Box(0f, 1.1f, 0f, 0.75f, 0.75f, 2f, fur, -1, 0f, false);
                b.Box(0f, 1.6f, 0f, 0.95f, 0.35f, 0.9f, cloth, -1, 0f, false);
                b.Beam(new V3(0f, 1.5f, -0.95f), new V3(0f, 1.4f, -1.5f), 0.3f, 0.36f, fur, false);
                b.Beam(new V3(0f, 1.35f, -1.4f), new V3(0f, 2.3f, -1.8f), 0.26f, 0.3f, fur, false);
                b.Box(0f, 2.2f, -2f, 0.26f, 0.3f, 0.6f, fur, -1, 0f, false);
                b.Box(0f, 0f, 0f, 0.01f, 0.01f, 0.01f, fur);
            });
            b.MarkProp(x, z, 2f, 4f, yaw);
        }
    }
}

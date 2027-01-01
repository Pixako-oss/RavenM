using System;
using static RavenM.Cities.Layouts.Shared;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Reykjavik: bright houses of iron around the great church on its hill, the harbor, the concert hall of glass, hot springs,
    /// and a volcano that has just woken up in the southeast.
    /// </summary>
    public static class Reykjavik
    {
        private const float CHURCH_X = 34f, CHURCH_Z = -8f, TANKS_X = 44f, TANKS_Z = -214f, FIRE_X = 262f, FIRE_Z = -248f, LAGOON_X = 196f, LAGOON_Z = -118f, NORTH = 204f;

        private static float Pond(float x, float z) => (float)Math.Sqrt((x + 76f) * (x + 76f) / (24f * 24f) + (z + 24f) * (z + 24f) / (52f * 52f));

        private static float Lagoon(float x, float z) => (float)Math.Sqrt((x - LAGOON_X) * (x - LAGOON_X) / (36f * 36f) + (z - LAGOON_Z) * (z - LAGOON_Z) / (24f * 24f)) + 0.3f * (CityMath.Fractal(x / 16f, z / 16f, 9, 2) - 0.5f);

        private static float Shore(float x, float z)
        {
            float land = Math.Min(NORTH + 12f * CityMath.Sin(x * 0.9f + 20f) - 26f * CityMath.Smooth(150f, 300f, x) - z, x + 306f + 16f * CityMath.Sin(z * 1.3f));
            // The old harbor
            land = Math.Min(land, Math.Max(Math.Abs(x + 128f) - 52f, 142f - z));
            land = Math.Max(land, Math.Min(Math.Min(x + 150f, -106f - x), Math.Min(z - 120f, 172f - z)));
            return land;
        }

        private static float Volcano(float x, float z)
        {
            float r = Away(x, z, FIRE_X, FIRE_Z);
            return r < 15f ? CityMath.Lerp(31f, 42f, r * r / 225f) : 42f * (float)Math.Pow(Math.Max(0f, 1f - (r - 15f) / 92f), 1.5);
        }

        // Where the lava runs down to the lagoon
        private static float Lava(float x, float z)
        {
            float t = CityMath.Clamp((FIRE_X - x) / 90f, 0f, 1f), along = FIRE_Z + t * 46f + 9f * CityMath.Sin(t * 400f);
            return x > FIRE_X - 92f && x < FIRE_X + 4f ? Math.Abs(z - along) - 3.6f + 1.6f * t : 50f;
        }

        public static CityMap Build()
        {
            var b = new CityBuilder("reykjavik", "Reykjavik", 1786);
            b.Grows(CityTree.Round, CityTree.Birch, CityTree.Birch, CityTree.Pine);
            b.Grows(CityTree.Pine, CityTree.Fir, CityTree.Pine);
            b.Meadow = new CityMeadow { Height = 0.3f, Flowers = new[] { 0x8A6AD0, 0x7A5AC4, 0xF2EFE2 }, Blooming = 0.3f };
            int stone = b.Stone(0x77777A), paving = b.Paving(0xA3A3A0), asphalt = b.Asphalt, grass = b.Grass(0x7F9C4C, 0x6A863F), moss = b.Grass(0x8A9A58, 0x6F7F48), black = b.Dirt(0x45423F, 0x343230), snow = b.Material(CityTexture.Snow, 0xEDF2F6, 0xD6E0EA, 9f), bed = b.Dirt(0x4F4E48, 0x3F3E3A), fire = b.Plaster(0xF2681E), milk = b.Plaster(0x9FD3DC), runway = b.Concrete(0x77777A), white = b.Paint(0xF4F4F0), steel = b.Paint(0xB9BEC2);
            b.Landscape((x, z) =>
            {
                float land = 5f + CityMath.Fractal(x / 80f, z / 80f, 5, 2) * 0.8f + Hill(x, z, CHURCH_X, CHURCH_Z, 30f, 116f, 9f) + Hill(x, z, TANKS_X, TANKS_Z, 26f, 78f, 13f) + Volcano(x, z);
                if (Lava(x, z) < 0f)
                    land -= 1.2f;
                land = CityMath.Lerp(3.6f, land, CityMath.Smooth(0.9f, 1.05f, Lagoon(x, z)));
                land = CityMath.Lerp(-1.4f, land, CityMath.Smooth(0.95f, 1.04f, Pond(x, z)));
                land = CityMath.Lerp(-8f, land, CityMath.Smooth(-3f, 2f, Shore(x, z)));
                // Mount Esja on the other side of the water
                return land + CityMath.Smooth(340f, 384f, z) * (30f + 70f * CityMath.Fractal(x / 60f, z / 60f, 31, 3));
            }, paving);
            bool InField(float x, float z) => x > -276f && x < -128f && z > -320f && z < -96f;
            b.Cover(grass, (x, z, h) => Hill(x, z, TANKS_X, TANKS_Z, 26f, 78f, 1f) > 0.03f || Pond(x, z) < 1.35f || InField(x, z) || In(x, z, 120f, 100f, 26f, 30f));
            b.Cover(moss, (x, z, h) => x > 128f && z < -52f || Volcano(x, z) > 0.1f || x < -282f || z > 300f);
            b.Cover(black, (x, z, h) => h > 0f && h < 3.4f && Shore(x, z) < 6f || Volcano(x, z) > 5f + 9f * CityMath.Fractal(x / 15f, z / 15f, 12, 3) || Lagoon(x, z) < 1.5f || x > 128f && z < -52f && CityMath.Fractal(x / 17f, z / 17f, 14, 3) > 0.56f || z > 300f && CityMath.Fractal(x / 22f, h / 9f, 14, 3) > 0.45f);
            b.Cover(snow, (x, z, h) => h > 52f);
            b.Cover(runway, (x, z, h) => InField(x, z) && x > -160f && z > -250f && z < -150f || InField(x, z) && Math.Abs(z + 200f) < 7f && x > -216f);
            b.Cover(bed, (x, z, h) => h < 0.2f);
            b.Cover(milk, (x, z, h) => Lagoon(x, z) < 1f);
            b.Cover(fire, (x, z, h) => Lava(x, z) < 0f || Away(x, z, FIRE_X, FIRE_Z) < 11f);
            b.Wild = (x, z) => Volcano(x, z) > 1f || Shore(x, z) < 4f;
            b.NoHouses = (x, z) => Shore(x, z) < 14f || Pond(x, z) < 1.3f || Hill(x, z, TANKS_X, TANKS_Z, 26f, 78f, 1f) > 0.05f || InField(x, z) || x > 126f && z < -56f || Away(x, z, CHURCH_X, CHURCH_Z + 2f) < 40f || In(x, z, 96f, 178f, 50f, 24f) || x < -286f || In(x, z, 120f, 100f, 27f, 31f);

            string[] signs = { "FISH", "WOOL", "KAFFI", "BOOKS", "LOBSTER", "HOTEL", "HOT DOGS", "PUFFIN", "BAKARI", "VIKING", "MUSIC", "POOL" };
            int[] shops = { b.Shops(0x3A4450, 0xC9383A), b.Shops(0x5A4A40, 0xF0EBDF), b.Shops(0x2F4A52, 0xE9B93A), b.Shops(0x4A5A54, 0x3F8AB5) };
            var iron = new CityStyle
            {
                Walls = new[] { b.Corrugated(0xC9483E), b.Corrugated(0xE9C64E), b.Corrugated(0x3F7FA8), b.Corrugated(0xF0EEE4), b.Corrugated(0x4F8F6A), b.Corrugated(0xE08A4A), b.Corrugated(0x8FB8C8), b.Corrugated(0x6A4A6A) }, Shops = shops, Signs = signs, Roof = CityRoof.Gable, Roofs = new[] { b.Corrugated(0xA8352F), b.Corrugated(0x35586E), b.Corrugated(0x4A4E50), b.Corrugated(0x3F7A58) }, Trim = white,
                Accents = new[] { white }, Inside = b.Planks(0xD9C4A0), Window = CityWindow.Sills, MinFloors = 1, MaxFloors = 3, MinWidth = 9f, MaxWidth = 14f, Sidewalk = 4f, Behind = 0.7f, Alleys = 0.35f, Tables = 0.2f,
            };
            var block = new CityStyle
            {
                Walls = new[] { b.Plaster(0xE9E6DC), b.Concrete(0xC4C4C0), b.Plaster(0xD3DDE0), b.Windows(0xD6D3CA), b.Plaster(0xE3D2B8) }, Shops = shops, Signs = signs, Roofs = new[] { b.Corrugated(0x6A7074), b.Concrete(0x9A9A96) }, Trim = white, Accents = new[] { b.Paint(0x3A4450) }, Inside = b.Plaster(0xEAE8E0),
                Window = CityWindow.Lines, MinFloors = 3, MaxFloors = 6, MinWidth = 13f, MaxWidth = 20f, Sidewalk = 5f, Behind = 0.5f, Others = new[] { iron }, Mix = 0.4f,
            };
            b.Horizon(b.Grass(0x8A9A5C, 0x74834C), iron, 0f);
            b.NoDistantHouses = (x, z) => z > 180f || x < -280f || x > 120f && z < -50f;

            CityRoad Way(float width, CityStyle style, params float[] spots) => b.Road(width, style, asphalt, paving, spots);
            // Laugavegur and the streets to the church
            var main = Way(12f, iron, -60f, 92f, 0f, 84f, 70f, 72f, 150f, 58f, 220f, 40f, 340f, 26f);
            var shore = Way(15f, block, -56f, 146f, 0f, 156f, 60f, 148f, 130f, 138f, 220f, 118f, 340f, 104f);
            Way(11f, iron, CHURCH_X - 4f, 30f, 20f, 82f);
            var ring = b.Road(12f, null, asphalt, paving, Circle(CHURCH_X, CHURCH_Z + 2f, 42f, 46f));
            Way(11f, iron, -60f, 92f, -46f, 40f, -42f, -30f, -44f, -96f);
            Way(10f, iron, -46f, 40f, -6f, 22f);
            Way(10f, iron, 60f, 30f, 70f, 72f, 72f, 148f);
            Way(10f, iron, 76f, -4f, 128f, -6f, 160f, 4f, 174f, 50f);
            Way(10f, iron, 0f, 84f, 0f, 156f);
            Way(10f, iron, -42f, -24f, -7f, -18f);
            Way(10f, iron, 20f, -52f, 16f, -96f);
            Way(10f, iron, 62f, -44f, 84f, -96f);
            Way(12f, block, 110f, -4f, 112f, -96f);
            Way(13f, block, 200f, 44f, 206f, 120f);
            Way(13f, block, 272f, 34f, 276f, 112f);
            Way(13f, block, 160f, 4f, 250f, -14f, 340f, -22f);
            Way(13f, block, 150f, 58f, 152f, 134f);
            // Around the pond and to the harbor
            Way(12f, iron, -60f, 92f, -110f, 92f, -114f, 30f, -112f, -60f, -100f, -96f);
            Way(14f, block, -208f, 92f, -110f, 92f);
            Way(14f, block, -56f, 146f, -60f, 92f);
            Way(11f, block, -128f, 92f, -128f, 160f);
            Way(13f, iron, -208f, 180f, -208f, 92f, -206f, -80f);
            Way(12f, iron, -262f, 150f, -260f, 30f, -250f, -80f);
            Way(11f, iron, -262f, 150f, -208f, 148f);
            Way(11f, iron, -260f, 30f, -207f, 30f, -114f, 30f);
            Way(11f, iron, -254f, -28f, -207f, -28f, -113f, -28f);
            Way(11f, iron, -160f, 92f, -160f, -80f);
            // The ring road in the south
            var south = Way(16f, block, -340f, -84f, -250f, -80f, -100f, -96f, 16f, -96f, 112f, -96f, 130f, -60f, 160f, 4f);
            Way(13f, block, -100f, -96f, -106f, -200f, -96f, -290f, -98f, -340f);
            Way(13f, block, -96f, -290f, 44f, -304f, 160f, -296f);
            Way(13f, block, 112f, -96f, 126f, -180f, 130f, -240f, 126f, -298f);
            Way(12f, null, 130f, -240f, 158f, -236f, 168f, -190f, 160f, -150f, 124f, -160f);
            b.Road(8f, null, asphalt, -1, Spiral(TANKS_X, TANKS_Z, 78f, 36f, 340f, 250f, 1f));
            b.Road(22f, null, runway, -1, -236f, -330f, -236f, -106f);
            b.Plaza(CHURCH_X, CHURCH_Z + 2f, 52f, 62f, 0f, paving);

            b.Quay(stone, 5f, -180f, NORTH - 4f, -180f, 142f, -150f, 142f);
            b.Quay(stone, 5f, -150f, 142f, -150f, 172f, -106f, 172f, -106f, 142f, -76f, 142f, -76f, NORTH - 2f);
            b.CoastRamp(-164f, 130f, -164f, 154f, stone);
            b.CoastRamp(-92f, 130f, -92f, 154f, stone, CityVehicleType.AttackBoat);
            b.CoastRamp(30f, 184f, 30f, 226f, stone, CityVehicleType.AttackBoat);
            b.CoastRamp(214f, 160f, 214f, 200f, stone);
            b.CoastRamp(-280f, 90f, -318f, 90f, stone);

            int light = b.Point("Lighthouse", -262f, 128f, 0, 12f, 18f, 90f);
            int harbor = b.Point("Old Harbor", -128f, 128f, -1, 10f);
            int airport = b.Point("Airport", -144f, -200f, -1, 12f);
            int west = b.Point("West Side", -207f, 2f, -1, 10f);
            int pond = b.Point("City Pond", -42f, -56f, -1, 9f);
            int harpa = b.Point("Concert Hall", 64f, 166f, -1, 9f);
            int laugavegur = b.Point("Main Street", 20f, 82f, -1, 9f);
            int church = b.Point("Church", CHURCH_X, CHURCH_Z + 30f, -1, 9f);
            int perlan = b.Point("Glass Dome", TANKS_X, TANKS_Z + 24f, -1, 9f);
            int voyager = b.Point("Sun Voyager", 166f, 134f, -1, 10f);
            int hlemmur = b.Point("East Side", 222f, 40f, -1, 10f);
            int springs = b.Point("Hot Springs", 160f, -150f, -1, 11f);
            int lava = b.Point("Lava Field", 146f, -238f, 1, 12f, 18f, 90f);
            b.Link(light, west, light, harbor, harbor, laugavegur, harbor, west, west, airport, west, pond, airport, perlan, airport, pond, pond, church, pond, perlan, harpa, laugavegur, laugavegur, church, harpa, voyager, church, hlemmur, voyager, hlemmur, hlemmur, springs, perlan, lava, perlan, springs, springs, lava, church, perlan);
            b.LinkByWater(harbor, harpa, harpa, voyager);

            Church(b);
            Harpa(b);
            Perlan(b, white, steel);
            TownHall(b);
            Voyager(b, steel);
            Lighthouse(b, white);
            Airport(b, white, steel);
            Springs(b, white, milk);
            Fire(b);
            b.Statue(CHURCH_X, CHURCH_Z + 36f, 180f, 6f, stone, b.Paint(0x5F8A7A));
            foreach (var spot in new[] { new V3(-166f, 184f, 0f), new V3(-90f, 184f, 180f), new V3(-116f, 190f, 90f), new V3(-20f, 250f, 110f) })
                Trawler(b, spot.X, spot.Y, spot.Z);
            b.Ship(-250f, 244f, 70f, 70f, 0xF0EDE4, false);
            foreach (var spot in new[] { new V3(66f, 246f, 30f), new V3(130f, 230f, 100f), new V3(-330f, 30f, 20f) })
                b.SailBoat(spot.X, spot.Y, spot.Z, b.Random.Pick(0xF1ECE0, 0xC9483E));
            b.Market(-116f, 110f, 90f, 1, 2, 0xC9483E, 0x3F7FA8, 0xE9C64E);

            b.Vehicles(light, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(lava, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(harbor, CityVehicleType.Apc);
            b.Vehicles(airport, CityVehicleType.Tank);
            b.Vehicles(west, CityVehicleType.Quad);
            b.Vehicles(pond, CityVehicleType.Jeep);
            b.Vehicles(laugavegur, CityVehicleType.Quad);
            b.Vehicles(hlemmur, CityVehicleType.Tank);
            b.Vehicles(voyager, CityVehicleType.Apc);
            b.Vehicles(springs, CityVehicleType.Quad);
            b.Vehicles(perlan, CityVehicleType.ArmedJeep);
            b.VehicleAt(CityVehicleType.TransportHelicopter, -142f, -236f, 0f);
            b.VehicleAt(CityVehicleType.AttackHelicopter, -142f, -166f, 0f);
            b.VehicleAt(CityVehicleType.TransportHelicopter, 158f, -270f, 0f);
            b.VehicleAt(CityVehicleType.TransportHelicopter, -228f, 168f, 90f);
            b.Turret(CityTurretType.AntiAir, TANKS_X - 24f, TANKS_Z + 14f, 320f);
            b.Turret(CityTurretType.MachineGun, TANKS_X + 20f, TANKS_Z + 20f, 30f);
            b.Turret(CityTurretType.AntiTank, 52f, 34f, 0f);
            b.Turret(CityTurretType.MachineGun, 14f, 34f, 340f);
            b.Turret(CityTurretType.AntiAir, -120f, 150f, 0f);
            b.Turret(CityTurretType.AntiTank, 180f, 144f, 90f);
            b.Turret(CityTurretType.AntiAir, -166f, -130f, 180f);
            b.Turret(CityTurretType.MachineGun, -220f, 104f, 90f);

            b.Avenue(shore, CityTree.Birch, 26f, 3f, 0.8f);
            b.Avenue(south, CityTree.Birch, 26f, 3f, 0.8f);
            b.Bus(90f, 147f, 100f, 0xE9C64E);
            b.Bus(-150f, 94f, 90f, 0xE9C64E);
            b.Life(grass, CityTree.Birch, 0.22f, new[] { 0xF0EDE4, 0xB9BEC2, 0x26282B, 0xC9302E, 0x3E6FC4, 0xE9C64E }, b.Planter, b.Bicycles, b.Kiosk);
            b.Scatter(260, TANKS_X, TANKS_Z, 80f, 5f, (x, z) => b.Tree(b.Random.Pick(CityTree.Pine, CityTree.Fir, CityTree.Birch), x, z, 0.9f), (x, z) => Away(x, z, TANKS_X, TANKS_Z) > 42f && Away(x, z, TANKS_X, TANKS_Z) < 74f);
            b.Scatter(20, -76f, -24f, 70f, 8f, (x, z) => b.Tree(CityTree.Birch, x, z, 0.9f), (x, z) => Pond(x, z) > 1.15f && Pond(x, z) < 1.32f);
            b.Scatter(110, 210f, -180f, 150f, 8f, (x, z) => b.Boulder(x, z, b.Random.Range(0.9f, 2.4f), b.Dirt(0x45423F, 0x343230)), (x, z) => x > 134f && z < -62f && Lava(x, z) > 2f && Lagoon(x, z) > 1.1f && Away(x, z, FIRE_X, FIRE_Z) > 20f);

            b.Map.Radius = 326f;
            b.Map.Sky = new CitySky { Sun = 0xFFE6C8, SunPitch = 26f, SunYaw = 215f, Sky = 0x86B4DA, Fog = 0xD3DEE8, FogDensity = 0.0012f };
            b.Map.Eye = new V3(4f, 40f, 112f);
            b.Map.Target = new V3(36f, 28f, 0f);
            return b.Finish();
        }

        /// <summary>
        /// Hallgrimskirkja. Its front looks like columns of cooled lava.
        /// </summary>
        private static void Church(CityBuilder b)
        {
            int wall = b.Concrete(0xCFCCC2), pale = b.Concrete(0xDDDAD0), glass = b.Paint(0x4A5660), door = b.Planks(0x6A4A34);
            b.Landmark(CHURCH_X, CHURCH_Z - 4f, 180f, 46f, 50f, () =>
            {
                // The tower with a wing of columns on both sides
                b.Box(0f, -1f, -18f, 10f, 48f, 9f, pale);
                b.Taper(0f, 47f, -18f, 9f, 8f, 9f, 3f, 3f, pale);
                b.Taper(0f, 56f, -18f, 3f, 3f, 8f, 0.3f, 0.3f, b.Paint(0x6F8A84), -1, 0f, false);
                b.Cross(0f, 63.6f, -18f, 2.6f, b.Paint(0xC9B04A));
                for (int i = 1; i <= 9; i++)
                    foreach (float side in new[] { -1f, 1f })
                    {
                        float high = 45f * (float)Math.Pow(1f - i / 10.6f, 1.25) + 3f;
                        b.Box(side * (4.6f + i * 1.75f), -1f, -18f + i * 0.9f, 1.5f, high, 3.4f, i % 2 == 0 ? wall : pale);
                        b.Taper(side * (4.6f + i * 1.75f), high - 1f, -18f + i * 0.9f, 1.5f, 3.4f, 1.6f, 0.4f, 1f, pale, -1, 0f, false);
                    }
                foreach (float along in new[] { -3.4f, -1.1f, 1.1f, 3.4f })
                    b.Box(along, 8f, -22.7f, 0.9f, 42f - Math.Abs(along) * 2f, 1f, wall, -1, 0f, false);
                for (int i = 0; i < 3; i++)
                    b.Box(0f, 15f + i * 9f, -22.8f, 1.1f, 5f, 0.3f, glass, -1, 0f, false);
                b.Box(0f, 0f, -22.7f, 3.6f, 5.4f, 0.3f, door, -1, 0f, false);
                b.Disc(0f, 42f, -23.3f, 1.7f, glass, 16);
                // The nave
                b.Hall(0f, -1f, 3f, 17f, 16f, 32f, b.Windows(0xCFCCC2, 0x55646E), wall);
                b.Gable(0f, 15f, 3f, 33f, 18f, 9f, b.Concrete(0x8F9694), pale, 90f);
                for (int i = 0; i < 6; i++)
                    foreach (float side in new[] { -1f, 1f })
                        b.Taper(side * 9.4f, -1f, -9f + i * 5f, 1.8f, 1.2f, 18f, 0.5f, 1f, pale);
                b.Cylinder(0f, -1f, 20f, 7f, 15f, wall, 12);
                b.Dome(0f, 14f, 20f, 7.4f, 8f, pale, 12);
            });
        }

        /// <summary>
        /// The concert hall, a leaning block of colored glass
        /// </summary>
        private static void Harpa(CityBuilder b)
        {
            int[] panes = { b.Paint(0x5F8FA4), b.Paint(0x3F6A84), b.Paint(0x8AB8C0), b.Paint(0xC9B45A), b.Paint(0x4F7F8A), b.Paint(0x2F4E66) };
            int dark = b.Paint(0x2E3238);
            b.Landmark(98f, 178f, 180f, 62f, 32f, () =>
            {
                void Block(float x, float z, float width, float depth, float high, float lean)
                {
                    b.Hall(x, -1f, z, width, 9f, depth, b.Glass(0x4F7488), dark);
                    b.Taper(x, 8f, z, width, depth, high - 8f, width - 2f, depth - 1f, dark, -1, 0f, true, lean, -1.4f);
                    for (int row = 0; row < (int)((high - 8f) / 2.6f); row++)
                    {
                        float t = row * 2.6f / (high - 8f);
                        for (int i = 0; i < (int)(width / 2.6f); i++)
                            foreach (float face in new[] { -1f, 1f })
                                b.Box(x + lean * t - width / 2f + 1.5f + i * 2.55f, 8f + row * 2.6f, z - 1.4f * t + face * (depth / 2f - t * 0.5f), 2.2f, 2.3f, 0.5f, panes[(int)(CityMath.Fractal(i * 0.7f + x, row * 0.8f + face, 4, 2) * 11f) % 6], -1, 0f, false);
                        for (int i = 0; i < (int)(depth / 2.6f); i++)
                            foreach (float face in new[] { -1f, 1f })
                                b.Box(x + lean * t + face * (width / 2f - t), 8f + row * 2.6f, z - 1.4f * t - depth / 2f + 1.5f + i * 2.55f, 0.5f, 2.3f, 2.2f, panes[(int)(CityMath.Fractal(i * 0.7f, row * 0.8f + x + face, 6, 2) * 11f) % 6], -1, 0f, false);
                    }
                }
                Block(-13f, 0f, 30f, 26f, 30f, 3f);
                Block(16f, 2f, 26f, 22f, 23f, -3f);
            });
        }

        private static void Perlan(CityBuilder b, int white, int steel)
        {
            int glass = b.Paint(0x6F94A4), tank = b.Corrugated(0xC9CED0);
            b.Landmark(TANKS_X, TANKS_Z, 0f, 42f, 42f, () =>
            {
                for (int i = 0; i < 6; i++)
                    b.Cylinder(CityMath.Sin(i * 60f + 30f) * 13.4f, -1f, CityMath.Cos(i * 60f + 30f) * 13.4f, 6.2f, 15f, tank, 20);
                b.Cylinder(0f, 14f, 0f, 17.6f, 1f, steel, 28);
                b.Cylinder(0f, 15f, 0f, 14.4f, 0.8f, white, 28);
                b.Dome(0f, 15.8f, 0f, 13.6f, 11f, glass, 24);
                for (int i = 0; i < 12; i++)
                    for (int k = 0; k < 6; k++)
                    {
                        V3 On(int part) => new V3(CityMath.Sin(i * 30f) * CityMath.Cos(part * 15f) * 13.8f, 15.8f + CityMath.Sin(part * 15f) * 11.2f, CityMath.Cos(i * 30f) * CityMath.Cos(part * 15f) * 13.8f);
                        b.Beam(On(k), On(k + 1), 0.25f, 0.25f, white, false);
                    }
                foreach (float y in new[] { 4.6f, 8.4f })
                    b.Cylinder(0f, 15.8f + y, 0f, CityMath.Cos(y / 11f * 62f) * 14.2f, 0.25f, white, 24, false);
                for (int i = 0; i < 24; i++)
                    b.Box(CityMath.Sin(i * 15f) * 17.2f, 15f, CityMath.Cos(i * 15f) * 17.2f, 0.15f, 1.1f, 0.15f, white, -1, 0f, false);
                // Stairs to the deck
                b.Ramp(-22f, -0.3f, 2f, 3f, 15.3f, 24f, steel);
                b.Box(-20f, 13.8f, 14f, 9f, 1.2f, 5f, steel);
                b.Box(-16f, 13.8f, 10f, 9f, 1.2f, 8f, steel);
            });
        }

        private static void TownHall(CityBuilder b)
        {
            int wall = b.Concrete(0xC9C8C2), glass = b.Glass(0x54707E), roof = b.Corrugated(0xB0B6B8);
            b.Landmark(-78f, 42f, 180f, 34f, 22f, () =>
            {
                foreach (float side in new[] { -8f, 8f })
                {
                    b.Hall(side, -1f, 0f, 13f, 11f, 20f, glass, wall);
                    b.Round(side, 9.6f, 0f, 4, roof, false, 1f, 0f, 1f, 0.2f);
                    for (int i = 0; i < 8; i++)
                    {
                        V3 On(int k) => new V3(side - 7f * CityMath.Cos(k * 22.5f), 10f + 4f * CityMath.Sin(k * 22.5f), 0f);
                        b.Beam(On(i) , On(i + 1), 21f, 0.5f, roof);
                    }
                    for (int i = 0; i < 5; i++)
                        b.Cylinder(side - 6f + i * 3f, -2f, -11.4f, 0.4f, 12f, wall, 10);
                }
            });
        }

        /// <summary>
        /// The ship of steel at the shore that wants to sail to the sun
        /// </summary>
        private static void Voyager(CityBuilder b, int steel)
        {
            b.OnGround(176f, 160f, 75f, () =>
            {
                b.Cylinder(0f, -0.5f, 0f, 7f, 0.9f, b.Stone(0x9A9A9A), 20);
                b.Beam(new V3(-7f, 2.4f, 0f), new V3(7f, 2f, 0f), 0.35f, 0.35f, steel);
                b.Beam(new V3(7f, 2f, 0f), new V3(10f, 5.4f, 0f), 0.3f, 0.3f, steel, false);
                b.Beam(new V3(-7f, 2.4f, 0f), new V3(-9.6f, 5f, 0f), 0.3f, 0.3f, steel, false);
                for (int i = 0; i < 7; i++)
                {
                    float x = -5.4f + i * 1.8f;
                    foreach (float side in new[] { -1f, 1f })
                    {
                        b.Beam(new V3(x, 2.2f, 0f), new V3(x, 0.4f, side * 1.4f), 0.2f, 0.2f, steel);
                        b.Beam(new V3(x, 2.2f, 0f), new V3(x + 0.6f, 4f, side * 2f), 0.2f, 0.2f, steel, false);
                        b.Beam(new V3(x + 0.6f, 4f, side * 2f), new V3(x + 1f, 6f + (i % 3) * 0.6f, side * 2.4f), 0.18f, 0.18f, steel, false);
                    }
                }
            });
            b.Reserve(176f, 160f, 15f, 15f);
        }

        private static void Lighthouse(CityBuilder b, int white)
        {
            int yellow = b.Paint(0xE9B93A), red = b.Paint(0xC9383A), glass = b.Paint(0x7FA0AE);
            b.Landmark(-284f, 156f, 90f, 12f, 12f, () =>
            {
                b.Cylinder(0f, -1f, 0f, 5f, 1.6f, b.Stone(0x77777A), 16);
                b.Round(0f, 0.6f, 0f, 16, white, true, 3.2f, 0f, 2.2f, 19f);
                b.Cylinder(0f, 8f, 0f, 2.9f, 3f, red, 16, false);
                b.Cylinder(0f, 19.6f, 0f, 3.2f, 0.6f, yellow, 16);
                b.Cylinder(0f, 20.2f, 0f, 1.7f, 2.8f, glass, 12);
                b.Round(0f, 23f, 0f, 12, red, false, 2.2f, 0f, 0.4f, 1.6f, 0f, 2.4f);
                b.Box(0f, 0.6f, -3f, 1.4f, 2.4f, 0.8f, b.Planks(0x6A4A34), -1, 0f, false);
            });
        }

        private static void Airport(CityBuilder b, int white, int steel)
        {
            int line = b.Paint(0xF0EBDD);
            b.Landmark(-122f, -214f, 90f, 32f, 16f, () => { b.Hall(0f, -1f, 0f, 30f, 8f, 13f, b.Glass(0x54707E), white); b.Sign("REYKJAVIK", 0f, 7.6f, -6.8f, 0f, 1.4f, b.Paint(0x2F4A6A)); });
            b.Landmark(-124f, -164f, 90f, 26f, 18f, () => { b.Hall(0f, -1f, 0f, 24f, 8f, 16f, b.Corrugated(0xC9CED0), steel); b.Gable(0f, 7f, 0f, 17f, 25f, 3f, b.Corrugated(0xA8352F), steel, 90f); });
            Airliner(b, -170f, -214f, 90f, 0x2F4A8A, 0.8f);
            Airliner(b, -236f, -300f, 180f, 0xE9C64E, 0.8f);
            for (int i = 0; i < 9; i++)
                b.OnGround(-236f, -312f + i * 24f, 0f, () => b.Box(0f, -0.2f, 0f, 0.7f, 0.24f, 10f, line, -1, 0f, false));
        }

        /// <summary>
        /// The milky hot lake between the lava, and a geyser
        /// </summary>
        private static void Springs(CityBuilder b, int white, int milk)
        {
            int steam = b.Paint(0xE9EFF2), wall = b.Glass(0x54707E), dark = b.Stone(0x45423F);
            b.Landmark(150f, -116f, 270f, 26f, 14f, () => { b.Hall(0f, -1f, 0f, 24f, 7f, 12f, wall, dark); b.Box(0f, 6f, -2f, 26f, 0.8f, 18f, dark); });
            void Puff(float x, float y, float z, float size) => b.Round(x, y, z, 7, steam, false, size * 0.3f, 0f, size, size * 0.5f, size * 0.8f, size * 1.2f, 0f, size * 1.6f);
            b.OnGround(214f, -66f, 0f, () =>
            {
                b.Round(0f, -0.4f, 0f, 14, b.Dirt(0xB59A78, 0x9A8262), true, 5f, 0f, 3.4f, 0.9f, 1.4f, 1.2f);
                b.Round(0f, 0.8f, 0f, 8, steam, false, 0.9f, 0f, 0.5f, 7f, 1.3f, 12f, 0.7f, 15f, 0f, 17f);
                Puff(1.4f, 12f, 0.6f, 2.2f);
                Puff(-1.6f, 15f, -0.6f, 1.8f);
            });
            b.Reserve(214f, -66f, 11f, 11f);
            b.Scatter(9, LAGOON_X, LAGOON_Z, 34f, 9f, (x, z) => b.OnGround(x, z, 0f, () => Puff(0f, 0.6f, 0f, b.Random.Range(0.6f, 1.2f))), (x, z) => Lagoon(x, z) < 0.8f);
        }

        /// <summary>
        /// Smoke and fire over the crater
        /// </summary>
        private static void Fire(CityBuilder b)
        {
            int fire = b.Paint(0xF2681E), hot = b.Paint(0xF9B83A);
            int[] smoke = { b.Paint(0x4F4C4A), b.Paint(0x6A6664), b.Paint(0x85817E) };
            b.At(FIRE_X, b.Height(FIRE_X, FIRE_Z), FIRE_Z, 0f, () =>
            {
                for (int i = 0; i < 9; i++)
                {
                    float a = i * 40f, lean = 2f + i % 3 * 2f;
                    b.Beam(new V3(CityMath.Sin(a) * 2f, 0f, CityMath.Cos(a) * 2f), new V3(CityMath.Sin(a) * lean * 2f, 11f + i % 4 * 4f, CityMath.Cos(a) * lean * 2f), 1.1f, 1.1f, i % 2 == 0 ? fire : hot, false);
                }
                for (int i = 0; i < 9; i++)
                {
                    float size = 4f + i * 1.7f;
                    b.Round(i * i * 0.5f + CityMath.Sin(i * 130f) * 3f, 16f + i * 7f, i * 2f + CityMath.Cos(i * 130f) * 3f, 9, smoke[i % 3], false, size * 0.3f, 0f, size, size * 0.5f, size * 0.9f, size * 1.2f, 0f, size * 1.7f);
                }
            });
        }

        private static void Trawler(CityBuilder b, float x, float z, float yaw)
        {
            int hull = b.Paint(b.Random.Pick(0x2F5F8A, 0xA8352F, 0x2F6A58)), white = b.Paint(0xF0EEE6), glass = b.Paint(0x3A4A56), steel = b.Paint(0xB9BEC2), orange = b.Paint(0xE0742E);
            b.At(x, 0f, z, yaw, () =>
            {
                b.Box(0f, -2f, 2f, 5.6f, 3.8f, 16f, hull);
                b.Box(0f, -2f, -7.4f, 4f, 4.4f, 3.4f, hull);
                b.Box(0f, -2f, -9.8f, 1.8f, 4.9f, 2f, hull);
                b.Box(0f, 1.8f, -2.4f, 4.2f, 3f, 5f, white);
                b.Box(0f, 3.4f, -4.95f, 3.8f, 0.9f, 0.1f, glass, -1, 0f, false);
                b.Box(0f, 4.8f, -2.4f, 4.6f, 0.3f, 5.6f, hull);
                b.Cylinder(0f, 5f, -1.6f, 0.15f, 5f, steel, 6, false);
                foreach (float side in new[] { -2.2f, 2.2f })
                    b.Box(side, 1.8f, 9f, 0.25f, 5f, 0.25f, steel, -1, 0f, false);
                b.Box(0f, 6.6f, 9f, 4.7f, 0.25f, 0.25f, steel, -1, 0f, false);
                b.Box(0f, 1.8f, 5f, 2.6f, 0.9f, 2.6f, orange, -1, 0f, false);
            });
        }
    }
}

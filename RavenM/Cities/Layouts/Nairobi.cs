using System;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Nairobi with its round tower in the middle, and the park in the south where giraffes walk in front of the city.
    /// </summary>
    public static class Nairobi
    {
        private const float PARK = -92f;

        public static CityMap Build()
        {
            var b = new CityBuilder("nairobi", "Nairobi", 1899);
            b.Meadow = new CityMeadow { Height = 0.75f, Density = 1.3f, Plants = new[] { CityTree.Bush, CityTree.Agave }, Blooming = 0.02f };
            int stone = b.Stone(0xB9AC94), paving = b.Paving(0xBCAA90), grass = b.Grass(0x6A9444, 0x557C38), savanna = b.Grass(0xC4A95C, 0xA88F4A), soil = b.Dirt(0xB0603C, 0x96502F), asphalt = b.Asphalt, white = b.Paint(0xF0EBDF), pale = b.Paint(0xE0D6C0), rock = b.Stone(0xA8886A), mud = b.Dirt(0x7A6448, 0x66523A);
            float Round(float x, float z, float cx, float cz) => (float)Math.Sqrt((x - cx) * (x - cx) + (z - cz) * (z - cz));
            float Hole(float x, float z) => (float)Math.Sqrt((x - 46f) * (x - 46f) / 2.2f + (z + 214f) * (z + 214f));
            float Pond(float x, float z) => (float)Math.Sqrt((x + 244f) * (x + 244f) + (z - 128f) * (z - 128f) / 1.8f);
            bool InUhuru(float x, float z) => x < -190f && z > 48f && z < 232f;
            b.Landscape((x, z) =>
            {
                float wild = CityMath.Smooth(PARK - 10f, PARK - 60f, z);
                float land = 5f + wild * (4f + 7f * CityMath.Fractal(x / 75f, z / 75f, 6, 3)) + 13f * wild * (1f - CityMath.Smooth(10f, 52f, Round(x, z, -96f, -236f)));
                land = CityMath.Lerp(-1.8f, CityMath.Lerp(4.4f, land, CityMath.Smooth(24f, 52f, Hole(x, z))), CityMath.Smooth(12f, 22f, Hole(x, z)));
                return CityMath.Lerp(-2f, land, CityMath.Smooth(13f, 19f, Pond(x, z)));
            }, paving);
            b.Cover(savanna, (x, z, h) => z < PARK - 14f);
            b.Cover(mud, (x, z, h) => z < PARK && Hole(x, z) < 27f);
            b.Cover(grass, (x, z, h) => InUhuru(x, z) || Pond(x, z) < 24f);
            bool InKibera(float x, float z) => x < -148f && z < 36f && z > PARK - 14f;
            b.Cover(soil, (x, z, h) => InKibera(x, z));
            b.Wild = (x, z) => z < PARK - 8f;
            b.NoHouses = (x, z) => z < PARK - 8f || InUhuru(x, z) || Round(x, z, 2f, 62f) < 40f;

            string[] signs = { "NYAMA CHOMA", "MPESA", "DUKA", "HOTEL", "CHAI", "SAFARI", "BUTCHERY", "SALON", "MATATU", "CAFE", "BOOKS", "CHAPATI" };
            int[] shops = { b.Shops(0x3F7D4C, 0xF0EBDF), b.Shops(0xB5422E, 0xE9C23C), b.Shops(0x4A3A30, 0x3F7D4C), b.Shops(0x2F6B9A, 0xF0EBDF) };
            var town = new CityStyle
            {
                Walls = new[] { b.Plaster(0xEDE0C4), b.Stone(0xC9BB9C), b.Plaster(0xD9B48C), b.Windows(0xC4B89E), b.Plaster(0xC9D0C0) }, Shops = shops, Signs = signs, Roofs = new[] { b.Concrete(0xB5A994), b.Corrugated(0xA8543C) }, Trim = pale,
                Accents = new[] { b.Paint(0x3F7D4C), b.Paint(0x6B4630) }, Inside = b.Plaster(0xEDE3CC), Window = CityWindow.Sills, MinFloors = 3, MaxFloors = 7, MinWidth = 13f, MaxWidth = 19f, Sidewalk = 4.5f, Behind = 0.75f, Tanks = 0.4f, Coolers = 0.2f, Tables = 0.3f, Banners = 0.3f,
            };
            var tower = new CityStyle
            {
                Walls = new[] { b.Glass(0x6A94A0), b.Glass(0x86A898), b.Windows(0xD6C8AA), b.Glass(0x4F6C78) }, Signs = signs, Roofs = new[] { b.Concrete(0xB5A994) }, Trim = pale, Inside = b.Plaster(0xE6E0D0), Window = CityWindow.Lines, MinFloors = 9, MaxFloors = 20, MinWidth = 15f, MaxWidth = 20f,
            };
            town.Others = new[] { tower };
            town.Mix = 0.28f;
            var tin = new CityStyle
            {
                Walls = new[] { b.Corrugated(0xA8684A), b.Corrugated(0x8E8C84), b.Corrugated(0xB98A5C), b.Plaster(0xB5794E), b.Corrugated(0x5F8A94) }, Signs = signs, Roof = CityRoof.Hip, Roofs = new[] { b.Corrugated(0x9A6A4A), b.Corrugated(0xA3A19A), b.Corrugated(0x7F5A44) }, Trim = b.Paint(0x8A7458),
                Accents = new[] { b.Paint(0x6B4630), b.Paint(0x4F7A8A) }, Inside = b.Planks(0x9A7C58), MinFloors = 1, MaxFloors = 2, FloorHeight = 3f, MinWidth = 10f, MaxWidth = 13f, MinDepth = 10f, MaxDepth = 11f, Sidewalk = 2f, Behind = 1f, Alleys = 0.12f, Tables = 0.3f,
            };
            b.Horizon(savanna, town, 0.05f);
            b.NoDistantHouses = (x, z) => z < 60f;

            CityRoad Way(float width, CityStyle style, params float[] spots) => b.Road(width, style, asphalt, paving, spots);
            // The center leans a little, like the real one.
            var uhuru = Way(17f, town, -164f, -64f, -172f, 40f, -168f, 140f, -150f, 240f, -142f, 320f);
            var kenyatta = Way(15f, town, -172f, 40f, -90f, 16f, 60f, 4f, 160f, 0f, 300f, -8f);
            Way(13f, town, -168f, 140f, -84f, 122f, 66f, 120f, 168f, 112f, 300f, 110f);
            Way(13f, town, -154f, 216f, -78f, 196f, 72f, 190f, 176f, 184f, 300f, 184f);
            Way(13f, town, -146f, 280f, -72f, 266f, 78f, 260f, 184f, 256f, 270f, 250f);
            var mombasa = Way(16f, town, -330f, -60f, -164f, -64f, -92f, -66f, 56f, -70f, 156f, -72f, 320f, -76f);
            Way(13f, town, -92f, -66f, -90f, 16f, -84f, 122f, -78f, 196f, -72f, 320f);
            Way(13f, town, 56f, -70f, 60f, 4f, 66f, 120f, 72f, 190f, 78f, 320f);
            Way(13f, town, 156f, -72f, 160f, 0f, 168f, 112f, 176f, 184f, 184f, 256f, 186f, 310f);
            Way(12f, town, 244f, -74f, 246f, -5f, 250f, 110f, 252f, 184f, 254f, 250f);
            // Kibera
            b.Road(8f, tin, soil, -1, -164f, -40f, -230f, -24f, -310f, -28f);
            b.Road(8f, tin, soil, -1, -171f, 20f, -236f, 16f, -310f, 20f);
            b.Road(8f, tin, soil, -1, -230f, -62f, -230f, -24f, -236f, 16f);
            b.Road(8f, tin, soil, -1, -286f, -61f, -284f, -26f, -288f, 18f);
            // Tracks through the park
            b.Road(8f, null, soil, -1, -92f, -66f, -96f, -130f, -40f, -170f, 10f, -172f, 90f, -172f, 156f, -160f, 156f, -72f);
            b.Road(8f, null, soil, -1, -96f, -130f, -170f, -170f, -200f, -236f, -120f, -290f, -30f, -272f, 46f, -262f, 120f, -236f, 90f, -172f);
            b.Road(8f, null, soil, -1, 156f, -160f, 230f, -180f, 240f, -240f, 120f, -236f);
            b.Road(8f, null, soil, -1, -170f, -170f, -250f, -130f, -244f, -62f);

            int lodge = b.Point("Safari Lodge", -196f, -196f, 0, 13f, 18f, 80f);
            int kibera = b.Point("Kibera", -256f, -4f, -1, 10f);
            int park = b.Point("Uhuru Park", -208f, 92f, -1, 13f);
            int hole = b.Point("Watering Hole", 34f, -180f, -1, 11f);
            int station = b.Point("Railway Station", -16f, -84f, -1, 11f);
            int kicc = b.Point("City Square", 2f, 32f, -1, 11f);
            int market = b.Point("City Market", -16f, 156f, -1, 12f);
            int river = b.Point("River Road", 116f, 150f, -1, 12f);
            int lions = b.Point("Lion Rock", 200f, -148f, -1, 14f, 18f, 80f);
            int east = b.Point("Eastleigh", 220f, 222f, 1, 13f);
            b.Link(lodge, kibera, lodge, hole, lodge, station, kibera, park, kibera, station, park, market, park, kicc, hole, station, hole, lions, station, kicc, kicc, market, kicc, river, market, river, river, east, lions, east, station, lions, market, east);

            Kicc(b, 2f, 66f, white);
            Station(b, -16f, -106f);
            b.DomeHall(-126f, 84f, 270f, 40f, 24f, 12f, 0f, b.Stone(0xD3C6A6), white, b.RoofTiles(0xA8543C), 1);
            b.Mosque(14f, 224f, 180f, 24f, b.Plaster(0xF0E6CC), b.Paint(0x6FA08A), 2, 28f);
            b.Skyscraper(110f, 58f, 24f, 22f, 118f, b.Glass(0x6A94A0), white, 3, 24f);
            b.Skyscraper(-36f, 160f, 20f, 20f, 82f, b.Windows(0xD6C8AA), white, 1);
            b.Market(-6f, 170f, 0f, 2, 4, 0xB5422E, 0x3F7D4C, 0xE9C23C, 0x2F6B9A);
            b.Market(116f, 166f, 0f, 1, 4, 0xB5422E, 0x3F7D4C, 0xE9C23C);
            b.Statue(-196f, 150f, 90f, 6f, stone, b.Paint(0x4E4A40));
            Lodge(b, -214f, -214f);
            Lodge(b, -224f, -186f);
            Lodge(b, -176f, -222f);
            // Round rocks where lions like to lie
            foreach (var spot in new[] { new V3(206f, 6f, -128f), new V3(214f, 4f, -134f), new V3(196f, 4f, -124f), new V3(-104f, 7f, -236f), new V3(-94f, 5f, -246f), new V3(-88f, 4f, -230f), new V3(140f, 4f, -210f), new V3(10f, 3.4f, -238f) })
            {
                b.OnGround(spot.X, spot.Z, spot.X * 7f, () => b.Round(0f, -spot.Y * 0.4f, 0f, 9, rock, true, spot.Y * 1.1f, 0f, spot.Y * 1.2f, spot.Y * 0.4f, spot.Y * 0.9f, spot.Y * 0.9f, spot.Y * 0.3f, spot.Y * 1.2f));
                b.Reserve(spot.X, spot.Z, spot.Y * 2.2f, spot.Y * 2.2f);
            }
            foreach (var spot in new[] { new V3(66f, 60f, -186f), new V3(78f, 200f, -194f), new V3(-20f, 120f, -206f), new V3(-140f, 30f, -144f), new V3(180f, 300f, -200f), new V3(-54f, 80f, -140f) })
                Giraffe(b, spot.X, spot.Z, spot.Y);
            foreach (var spot in new[] { new V3(80f, 250f, -222f), new V3(86f, 210f, -216f), new V3(150f, 20f, -186f) })
                Elephant(b, spot.X, spot.Z, spot.Y, spot.X == 86f ? 0.65f : 1f);
            for (int i = 0; i < 9; i++)
                Zebra(b, 110f + b.Random.Range(-26f, 26f), -128f + b.Random.Range(-14f, 14f), b.Random.Range(0f, 360f));
            for (int i = 0; i < 6; i++)
                Zebra(b, -150f + b.Random.Range(-20f, 20f), -200f + b.Random.Range(-14f, 14f), b.Random.Range(0f, 360f));
            foreach (var spot in new[] { new V3(-90f, 0f, 60f), new V3(20f, 90f, -68f), new V3(64f, 0f, 90f), new V3(120f, 90f, 115f), new V3(-20f, 90f, 192f) })
                b.Bus(spot.X, spot.Z, spot.Y, b.Random.Pick(0xB5422E, 0x7A3F8C, 0x3F7D4C, 0xE9A02E));

            b.Vehicles(lodge, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad, CityVehicleType.Jeep);
            b.Vehicles(east, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad, CityVehicleType.Jeep);
            b.VehicleAt(CityVehicleType.AttackHelicopter, -166f, -186f, 30f);
            b.VehicleAt(CityVehicleType.AttackHelicopter, 214f, 230f, 230f);
            b.Vehicles(station, CityVehicleType.Apc);
            b.Vehicles(market, CityVehicleType.Apc);
            b.Vehicles(hole, CityVehicleType.ArmedJeep);
            b.Vehicles(lions, CityVehicleType.Quad);
            b.Vehicles(park, CityVehicleType.Jeep);
            b.Turret(CityTurretType.AntiAir, -106f, -218f, 30f);
            b.Turret(CityTurretType.AntiAir, 140f, 142f, 230f);
            b.Turret(CityTurretType.MachineGun, -8f, 22f, 180f);
            b.Turret(CityTurretType.MachineGun, 190f, -140f, 270f);
            b.Turret(CityTurretType.AntiTank, -180f, -180f, 40f);
            b.Turret(CityTurretType.AntiTank, 200f, 206f, 230f);

            b.Avenue(uhuru, CityTree.Blossom, 14f, 3f, 1.1f);
            b.Avenue(kenyatta, CityTree.Palm, 18f, 3f, 1f);
            b.Avenue(mombasa, CityTree.Acacia, 24f, 4f, 0.9f);
            b.Life(grass, CityTree.Blossom, 0.15f, new[] { 0xF0EBDF, 0xF0EBDF, 0xB5422E, 0x3F7D4C, 0x6F7F86, 0xD6C8AA }, b.FoodCart, b.Kiosk, b.FoodCart);
            b.Scatter(170, 0f, -210f, 330f, 12f, (x, z) => b.Tree(CityTree.Acacia, x, z, b.Random.Range(1f, 1.7f)), (x, z) => z < PARK - 22f && Hole(x, z) > 28f);
            b.Scatter(150, 0f, -210f, 330f, 6f, (x, z) => b.Tree(CityTree.Bush, x, z, b.Random.Range(0.5f, 1f), 0xA39A4E), (x, z) => z < PARK - 20f && Hole(x, z) > 24f);
            b.Scatter(70, -250f, 140f, 110f, 7f, (x, z) => b.Tree(b.Random.Chance(0.4f) ? CityTree.Blossom : CityTree.Round, x, z, 1.2f), (x, z) => InUhuru(x, z) && Pond(x, z) > 20f);

            b.Map.Radius = 318f;
            b.Map.Sky = new CitySky { Sun = 0xFFE0A8, SunPitch = 30f, SunYaw = 20f, Sky = 0x9DB6CC, Equator = 0xC9B08C, Fog = 0xE3D2B0, FogDensity = 0.0012f };
            b.Map.Eye = new V3(42f, 13f, -226f);
            b.Map.Target = new V3(48f, 24f, -60f);
            return b.Finish();
        }

        /// <summary>
        /// The round tower with its hat, next to the hall that looks like a closed flower
        /// </summary>
        private static void Kicc(CityBuilder b, float x, float z, int white)
        {
            int clay = b.Paint(0xC4885C), dark = b.Paint(0x7A5238), pane = b.Paint(0x3F4A4C), stone = b.Stone(0xC9BB9C);
            b.Landmark(x, z, 0f, 62f, 42f, () =>
            {
                b.Hall(-6f, -1f, 2f, 34f, 9f, 30f, stone);
                b.Cylinder(-6f, 8f, 4f, 9.6f, 78f, pane, 24);
                for (int i = 0; i < 24; i++)
                    b.Round(-6f, 9.6f + i * 3.2f, 4f, 24, clay, false, 9.7f, 0f, 10.3f, 0.3f, 10.3f, 1.3f, 9.7f, 1.6f);
                for (int i = 0; i < 12; i++)
                    b.At(-6f, 8f, 4f, i * 30f, () => b.Slab(0f, 0f, -9.8f, 1f, 78f, 0.9f, clay, true, false));
                // The platform on the top has the shape of a mushroom.
                b.Round(-6f, 86f, 4f, 24, clay, false, 9.8f, 0f, 13.6f, 4f, 13.6f, 6.4f, 8f, 7.4f, 8f, 10f, 0.4f, 12f);
                b.Cylinder(-6f, 97f, 4f, 0.3f, 16f, white, 6, false);
                b.Round(21f, -1f, 2f, 16, clay, true, 9.4f, 0f, 8f, 6f, 5.4f, 14f, 2.4f, 21f, 0.2f, 26f);
                for (int i = 0; i < 16; i++)
                {
                    float a = i * 22.5f;
                    b.Beam(new V3(21f + CityMath.Sin(a) * 9.4f, -1f, 2f + CityMath.Cos(a) * 9.4f), new V3(21f + CityMath.Sin(a) * 5.5f, 13f, 2f + CityMath.Cos(a) * 5.5f), 0.5f, 0.5f, dark, false);
                }
                for (float along = -20f; along <= 8f; along += 4f)
                {
                    b.Slab(along, 0.6f, -13f, 2.2f, 5.4f, 0.1f, pane);
                    b.Slab(along + 2f, 0f, -13f, 0.7f, 8.4f, 0.8f, clay, true, false);
                }
                b.Slab(-6f, 0f, -13f, 30f, 0.6f, 6f, stone);
            });
        }

        private static void Station(CityBuilder b, float x, float z)
        {
            int wall = b.Plaster(0xE9DCBE), trim = b.Paint(0xA8543C), pane = b.Paint(0x3F4A4C), steel = b.Paint(0x8A8078), wood = b.Planks(0x5F4A36), gravel = b.Dirt(0x8E8476, 0x7A7064);
            b.Landmark(x, z, 180f, 74f, 12f, () =>
            {
                b.Hall(0f, -1f, 0f, 72f, 8f, 9f, wall);
                b.Hall(0f, -1f, -0.4f, 14f, 13f, 10f, wall);
                foreach (float part in new[] { -22f, 22f })
                    b.Gable(part, 7f, 0f, 30f, 11f, 3f, b.RoofTiles(0xA8543C), wall);
                b.Gable(0f, 12f, -0.4f, 15f, 11.4f, 4f, b.RoofTiles(0xA8543C), wall);
                b.Disc(0f, 9.4f, -5.5f, 1.5f, pane, 16);
                b.Sign("NAIROBI", 0f, 5f, -5.6f, 0f, 1.5f, trim, 0.2f);
                b.Slab(0f, 0f, -5.4f, 5f, 4.4f, 0.1f, pane);
                for (float along = -33f; along <= 33f; along += 4f)
                    if (Math.Abs(along) > 8f)
                        b.Slab(along, 1.4f, -4.5f, 1.8f, 3f, 0.1f, pane);
            });
            // The tracks at the edge of the park, with an old train
            b.Plaza(x, z - 15f, 190f, 9f, 0f, gravel);
            b.At(x, b.Height(x, z - 15f), z - 15f, 0f, () =>
            {
                foreach (float side in new[] { -0.75f, 0.75f })
                    b.Box(0f, 0.1f, side, 188f, 0.16f, 0.12f, steel, -1, 0f, false);
                for (float along = -93f; along < 94f; along += 1.6f)
                    b.Box(along, 0f, 0f, 0.35f, 0.12f, 2.6f, wood, -1, 0f, false);
                int green = b.Paint(0x3F6B4C), red = b.Paint(0x9C3A2C), black = b.Paint(0x2E2C2A);
                b.Box(-30f, 1f, 0f, 9f, 0.6f, 2.8f, black);
                b.Beam(new V3(-34.4f, 2.8f, 0f), new V3(-28f, 2.8f, 0f), 2.1f, 2.1f, green);
                b.Box(-27f, 1.6f, 0f, 3f, 3.2f, 2.8f, green, black);
                b.Cylinder(-33.4f, 3.8f, 0f, 0.35f, 1.2f, black, 8, false);
                for (int car = 0; car < 4; car++)
                {
                    b.Box(-18f + car * 13f, 1f, 0f, 12f, 3.2f, 2.9f, car % 2 == 0 ? red : green, black);
                    foreach (float side in new[] { -1.48f, 1.48f })
                        b.Box(-18f + car * 13f, 2.6f, side, 10.6f, 1f, 0.06f, b.Paint(0xD9CFA8), -1, 0f, false);
                }
                for (float along = -33f; along < 27f; along += 3.2f)
                    foreach (float side in new[] { -0.9f, 0.9f })
                        b.Box(along, 0.25f, side, 0.9f, 0.8f, 0.14f, black, -1, 0f, false);
            });
            b.Reserve(x - 4f, z - 15f, 68f, 5f);
        }

        /// <summary>
        /// A round hut with a roof of straw. It is open at the front.
        /// </summary>
        private static void Lodge(CityBuilder b, float x, float z)
        {
            int wall = b.Plaster(0xC99C6C), straw = b.Planks(0xC4A25C), pole = b.Paint(0x5B4630);
            b.Landmark(x, z, CityBuilder.Direction(-196f, -196f, x, z), 15f, 15f, () =>
            {
                const int SIDES = 12;
                for (int i = 1; i < SIDES; i++)
                    b.At(0f, 0f, 0f, i * 360f / SIDES, () => b.Box(0f, -1f, -5.6f, 3.1f, 4f, 0.3f, wall));
                for (int i = 0; i < SIDES; i++)
                    b.At(0f, 0f, 0f, (i + 0.5f) * 360f / SIDES, () => b.Cylinder(0f, 0f, -6.9f, 0.14f, 3f, pole, 5));
                b.Round(0f, 2.8f, 0f, 14, straw, true, 7.8f, 0f, 4.4f, 2.8f, 0.3f, 5.4f);
                b.Box(0f, 0f, 3f, 3f, 0.9f, 1.2f, pole);
            });
        }

        private static void Legs(CityBuilder b, float width, float length, float height, float thick, int color)
        {
            foreach (float side in new[] { -1f, 1f })
                foreach (float end in new[] { -1f, 1f })
                    b.Taper(side * width, 0f, end * length, thick * 0.7f, thick * 0.7f, height, thick, thick, color, -1, 0f, false);
        }

        private static void Giraffe(CityBuilder b, float x, float z, float yaw)
        {
            int fur = b.Paint(0xD9A85C), spot = b.Paint(0x8A5A30);
            b.OnGround(x, z, yaw, () =>
            {
                Legs(b, 0.4f, 0.95f, 2.3f, 0.3f, fur);
                b.Beam(new V3(0f, 2.9f, 1.2f), new V3(0f, 3.3f, -1.1f), 1.1f, 1.2f, fur, false);
                b.Beam(new V3(0f, 3.4f, -0.9f), new V3(0f, 6f, -2.1f), 0.45f, 0.6f, fur, false);
                b.Beam(new V3(0f, 6f, -1.9f), new V3(0f, 5.8f, -2.9f), 0.36f, 0.42f, fur, false);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Box(side * 0.12f, 6.1f, -2f, 0.07f, 0.4f, 0.07f, spot, -1, 0f, false);
                    for (int i = 0; i < 6; i++)
                        b.Box(side * 0.56f, 2.6f + i % 2 * 0.55f + i * 0.06f, 0.95f - i * 0.36f, 0.03f, 0.36f, 0.3f, spot, -1, 0f, false);
                    for (int i = 0; i < 4; i++)
                        b.Box(side * 0.24f, 4f + i * 0.5f, -1.16f - i * 0.23f, 0.03f, 0.3f, 0.24f, spot, -1, 0f, false);
                }
                b.Solid(0f, 0f, 0f, 1.1f, 3.5f, 2.6f);
                b.Beam(new V3(0f, 3.1f, 1.3f), new V3(0f, 2f, 1.6f), 0.08f, 0.08f, spot, false);
            });
            b.Reserve(x, z, 3f, 4f, yaw);
        }

        private static void Zebra(CityBuilder b, float x, float z, float yaw)
        {
            if (!b.IsFree(x, z, 3f, 3f, yaw))
                return;
            int white = b.Paint(0xEDEAE0), black = b.Paint(0x2A2826);
            b.OnGround(x, z, yaw, () =>
            {
                Legs(b, 0.2f, 0.55f, 0.8f, 0.17f, white);
                b.Box(0f, 0.75f, 0f, 0.55f, 0.62f, 1.5f, white, -1, 0f, false);
                b.Beam(new V3(0f, 1.15f, -0.65f), new V3(0f, 1.75f, -1.05f), 0.26f, 0.4f, white, false);
                b.Beam(new V3(0f, 1.75f, -0.95f), new V3(0f, 1.5f, -1.5f), 0.22f, 0.26f, white, false);
                for (int i = 0; i < 6; i++)
                    b.Box(0f, 0.74f, -0.62f + i * 0.25f, 0.57f, 0.64f, 0.09f, black, -1, 0f, false);
                b.Beam(new V3(0f, 1.4f, -0.5f), new V3(0f, 1.95f, -0.9f), 0.07f, 0.16f, black, false);
                b.Solid(0f, 0f, 0f, 0.55f, 1.4f, 1.6f);
                b.Box(0f, 1.42f, -1.5f, 0.2f, 0.2f, 0.12f, black, -1, 0f, false);
            });
            b.Reserve(x, z, 1.5f, 3f, yaw);
        }

        private static void Elephant(CityBuilder b, float x, float z, float yaw, float size)
        {
            int skin = b.Paint(0x8A827A), dark = b.Paint(0x736C66), tusk = b.Paint(0xEDE6D0);
            float s = size;
            b.OnGround(x, z, yaw, () =>
            {
                Legs(b, 0.7f * s, 1.1f * s, 1.6f * s, 0.75f * s, skin);
                b.Solid(0f, 0f, 0f, 2f * s, 1.4f * s, 3f * s);
                b.Box(0f, 1.3f * s, 0f, 2.1f * s, 2f * s, 3.3f * s, skin);
                b.Box(0f, 3.1f * s, 0f, 1.4f * s, 0.4f * s, 2.6f * s, skin, -1, 0f, false);
                b.Box(0f, 1.9f * s, -2.2f * s, 1.3f * s, 1.5f * s, 1.3f * s, skin);
                b.Beam(new V3(0f, 2.4f * s, -2.8f * s), new V3(0f, 1f * s, -3.3f * s), 0.45f * s, 0.45f * s, skin, false);
                b.Beam(new V3(0f, 1f * s, -3.3f * s), new V3(0f, 0.3f * s, -3.1f * s), 0.32f * s, 0.32f * s, skin, false);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Box(side * 1.05f * s, 1.7f * s, -1.9f * s, 0.9f * s, 1.5f * s, 0.14f, dark, -1, side * 24f, false);
                    b.Beam(new V3(side * 0.45f * s, 2f * s, -2.8f * s), new V3(side * 0.5f * s, 1.5f * s, -3.7f * s), 0.14f * s, 0.14f * s, tusk, false);
                }
            });
            b.Reserve(x, z, 3.4f * s, 7f * s, yaw);
        }
    }
}

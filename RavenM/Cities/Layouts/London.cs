using System;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// London from the palace to the Tower at about a ninth of its size, on both sides of the Thames.
    /// </summary>
    public static class London
    {
        private static readonly float[] THAMES =
        {
            -90f, -470f, -90f, -384f, -92f, -250f, -84f, -150f, -80f, -80f, -62f, -20f, -10f, 12f, 60f, 28f, 130f, 20f, 180f, 0f, 250f, -28f, 384f, -60f, 470f, -80f,
        };

        private const float HALF = 19f;

        public static CityMap Build()
        {
            var b = new CityBuilder("london", "London", 1066) { LampKind = 0 };
            b.Grows(CityTree.Round, CityTree.Plane, CityTree.Round, CityTree.Round);
            b.Meadow = new CityMeadow { Height = 0.3f, Flowers = new[] { 0xF2EFE2, 0xE9CF4F, 0x8E7FC0 }, Blooming = 0.1f };
            int stone = b.Stone(0xCFC6B0), pale = b.Paint(0xE4DDCB), paving = b.Paving(0xB4AFA4), grass = b.Grass(0x68924A, 0x527B3C), asphalt = b.Asphalt, bed = b.Dirt(0x6D6552, 0x575040), slate = b.Paint(0x535A62), gravel = b.Dirt(0xB9A07E, 0xA88E6C);
            var thames = new CityRiver(THAMES, 3);
            // Green Park and St James's Park, on both sides of the Mall
            float Park(float x, float z) => Math.Min(CityMath.Smooth(-252f, -236f, x) * (1f - CityMath.Smooth(-150f, -141f, x)),
                CityMath.Smooth(-106f, -99f, z) * (1f - CityMath.Smooth(-0.35f * (x + 141f) - 26f, -0.35f * (x + 141f) - 18f, z)));
            float Lake(float x, float z) => CityMath.DistanceToLine(x, z, -208f, -86f, -160f, -74f, out _);
            b.Landscape((x, z) =>
            {
                float land = 5f + 1.6f * CityMath.Smooth(60f, 260f, z) + CityMath.Fractal(x / 90f, z / 90f, 5, 2) * 0.8f * CityMath.Smooth(60f, 100f, z);
                land = CityMath.Lerp(-5f, land, CityBuilder.Bank(thames, x, z, HALF));
                return CityMath.Lerp(-1.6f, land, CityMath.Smooth(4.5f, 9f, Lake(x, z)));
            }, paving);
            b.Cover(bed, (x, z, h) => h < 1f);
            b.Cover(grass, (x, z, h) => Park(x, z) > 0.1f && h > 0.3f);
            b.NoHouses = (x, z) => Park(x, z) > 0.01f;

            string[] signs = { "PUB", "TEA", "FISH", "TAXI", "BOOKS", "CHIPS", "TAILOR", "BANK", "ARMS", "POST", "GIN", "PIES" };
            int[] shops = { b.Shops(0x1F3B2D, 0x8C2F2B), b.Shops(0x23293A, 0xD8CDB4), b.Shops(0x6B1F22, 0xC9A24A), b.Shops(0x25272A, 0x3E5F96), b.Shops(0x2F4F63, 0xE4DDCB) };
            int[] roofs = { slate, b.Paint(0x5F5A56) }, doors = { b.Paint(0x1F3B2D), b.Paint(0x7A1F22), b.Paint(0x1E2C48), b.Paint(0x222326) };
            var terrace = new CityStyle
            {
                Walls = new[] { b.Brick(0xB39A6E, 0xD2C8B0), b.Brick(0x9C5A42), b.Brick(0xA58B66, 0xC9BEA5), b.Brick(0x8A4C3A) }, Shops = shops, Signs = signs,
                Roof = CityRoof.Gable, Roofs = roofs, Trim = pale, Accents = doors, Inside = b.Plaster(0xE2DBC8), MinFloors = 3, MaxFloors = 5, MinWidth = 11f, MaxWidth = 17f, Sidewalk = 4.5f, Behind = 0.8f, Tables = 0.3f,
            };
            var stucco = new CityStyle
            {
                Walls = new[] { b.Plaster(0xEDE8DA), b.Plaster(0xE3DAC4), b.Stone(0xD4CBB6) }, Shops = shops, Signs = signs, Window = CityWindow.French, Roof = CityRoof.Mansard,
                Roofs = roofs, Trim = b.Paint(0xF1EDE1), Accents = doors, Inside = b.Plaster(0xE2DBC8), MinFloors = 4, MaxFloors = 6, Tables = 0.3f,
            };
            var office = new CityStyle
            {
                Walls = new[] { b.Glass(0x5E7C86), b.Glass(0x465A62), b.Windows(0xC9BFA8) }, Roofs = roofs, Trim = b.Paint(0xB7BBBA), Inside = b.Plaster(0xD8D6CE), MinFloors = 6, MaxFloors = 13, Window = CityWindow.Lines,
            };
            terrace.Others = new[] { stucco, stucco, office };
            terrace.Mix = 0.45f;
            b.Horizon(paving, terrace, 0.03f);

            CityRoad Way(float width, params float[] spots) => b.Road(width, terrace, asphalt, paving, spots);
            var mall = b.Road(15f, null, b.Material(CityTexture.Asphalt, 0x8A5A4C, 0, 12f), paving, -130f, -14f, -222f, -80f);
            var hall = Way(14f, -130f, -14f, -139f, -80f, -139f, -190f, -136f, -300f);
            var strand = Way(13f, -130f, -14f, -100f, 22f, -60f, 52f, 20f, 78f, 55f, 88f);
            Way(13f, -177f, 31f, -290f, -18f);
            Way(12f, -177f, 31f, -172f, -4f, -130f, -14f);
            Way(13f, -177f, 31f, -205f, 80f, -212f, 134f, -208f, 300f);
            var oxford = Way(13f, -320f, 130f, -212f, 134f, -100f, 126f, -36f, 122f, 46f, 118f, 110f, 122f, 150f, 84f);
            Way(12f, -100f, 22f, -100f, 126f, -90f, 300f);
            Way(13f, -30f, 62f, -36f, 122f, -36f, 300f);
            Way(13f, 46f, 40f, 46f, 118f, 50f, 300f);
            Way(13f, 150f, 84f, 160f, 200f, 180f, 300f);
            Way(12f, 150f, 84f, 230f, 112f, 320f, 118f);
            Way(12f, 160f, 200f, 260f, 210f, 310f, 190f);
            Way(12f, 110f, 122f, 105f, 210f, 100f, 300f);
            Way(12f, 46f, 214f, 105f, 210f, 160f, 200f);
            Way(12f, -208f, 214f, -95f, 212f, -36f, 210f, 46f, 214f);
            Way(13f, 150f, 84f, 158f, 48f, 250f, 58f, 320f, 48f);
            Way(12f, 55f, 88f, 58f, 58f, 158f, 48f);
            Way(12f, -139f, -110f, -228f, -112f, -236f, -170f, -139f, -176f);
            Way(12f, -236f, -170f, -300f, -190f);
            Way(12f, -236f, -170f, -230f, -290f, -136f, -290f);
            // South of the river
            Way(13f, -139f, -80f, -112f, -78f);
            Way(13f, -48f, -80f, -14f, -92f, 0f, -190f, 60f, -240f, 110f, -300f);
            Way(13f, -14f, -92f, -6f, -44f, 60f, -42f, 140f, -54f, 205f, -72f, 285f, -92f, 330f, -100f);
            Way(12f, 0f, -190f, -40f, -230f, -40f, -300f);
            Way(13f, 58f, -10f, 60f, -42f, 58f, -140f, 60f, -240f);
            Way(13f, 146f, -14f, 140f, -54f, 122f, -160f, 60f, -240f);
            Way(12f, 285f, -92f, 262f, -170f, 122f, -160f, 58f, -140f, -7f, -140f);
            Way(12f, 262f, -170f, 200f, -240f, 60f, -240f);

            int deck = b.Concrete(0xBDB7A8);
            b.BridgeOver(thames, -80f, -79f, HALF, 14f, 1.4f, deck, b.Paint(0x5F8368));
            b.BridgeOver(thames, -30f, 2f, HALF, 13f, 1.4f, deck, stone);
            b.BridgeOver(thames, 50f, 26f, HALF, 13f, 1.4f, b.Concrete(), b.Paint(0x9C3B34));
            b.BridgeOver(thames, 152f, 12f, HALF, 14f, 1.2f, deck, stone);
            TowerBridge(b, thames, stone, slate);
            b.BoatRamp(thames, -90f, -196f, HALF, -1f, stone);
            b.BoatRamp(thames, -72f, -50f, HALF, 1f, stone);
            b.BoatRamp(thames, 98f, 24f, HALF, 1f, stone);
            b.BoatRamp(thames, 14f, 18f, HALF, -1f, stone);
            b.Quays(thames, HALF, stone);

            int palace = b.Point("Buckingham Palace", -218f, -96f, 0, 12f);
            int trafalgar = b.Point("Trafalgar Square", -124f, 12f, -1, 13f);
            int ben = b.Point("Big Ben", -160f, -130f, -1, 13f);
            int eye = b.Point("London Eye", -32f, -66f, -1, 12f, 18f, 75f);
            int museum = b.Point("British Museum", -150f, 152f, -1, 12f);
            int paul = b.Point("St Paul's", 62f, 100f, -1, 12f);
            int borough = b.Point("Borough Market", 100f, -72f, -1, 13f);
            int bank = b.Point("Bank", 150f, 88f, -1, 11f);
            int tower = b.Point("Tower of London", 196f, 78f, 1, 12f, 18f, 90f);
            b.Link(palace, trafalgar, palace, ben, trafalgar, ben, ben, eye, trafalgar, eye, trafalgar, museum, museum, paul, trafalgar, paul, eye, borough, paul, borough, paul, bank, bank, tower, borough, tower, borough, bank);
            b.LinkByWater(eye, borough);

            Palace(b, -252f, -94f, stone);
            Parliament(b, -117f, -104f, slate);
            // The column with its lions, and the gallery behind it
            b.Landmark(-142f, 14f, 0f, 9f, 9f, () =>
            {
                int bronze = b.Paint(0x4E4A42);
                b.Box(0f, -0.5f, 0f, 9f, 1.4f, 9f, stone);
                b.Box(0f, 0.9f, 0f, 4.4f, 5f, 4.4f, stone);
                b.Round(0f, 5.9f, 0f, 14, stone, true, 1.7f, 0f, 1.5f, 1f, 1.3f, 25f, 2.1f, 27f, 2.1f, 28f);
                b.Taper(0f, 33.9f, 0f, 1f, 0.9f, 2.6f, 1.3f, 0.7f, bronze, -1, 0f, false);
                b.Dome(0f, 36.5f, 0f, 0.4f, 0.9f, bronze, 8, false);
                for (int i = 0; i < 4; i++)
                {
                    b.At(CityMath.Sin(45f + i * 90f) * 5.4f, 0.9f, CityMath.Cos(45f + i * 90f) * 5.4f, 225f + i * 90f, () =>
                    {
                        b.Box(0f, 0f, 0f, 1.2f, 1.2f, 3.2f, bronze);
                        b.Box(0f, 1.1f, -1.3f, 1f, 1.1f, 1.1f, bronze, -1, 0f, false);
                    });
                }
            });
            b.DomeHall(-141f, 48f, 0f, 50f, 20f, 10f, 3.6f, stone, pale, slate);
            b.Fountain(-116f, 2f, 3.6f, stone);
            b.DomeHall(-150f, 182f, 0f, 58f, 34f, 12f, 0f, stone, pale, b.Paint(0x9DB6BE));
            b.OnGround(-150f, 184f, 0f, () => b.Dome(0f, 12f, 0f, 11f, 6f, b.Glass(0xA9C0C6), 18));
            b.FerrisWheel(-46f, -56f, 72f, 27f, b.Paint(0xEDEFF0), b.Paint(0x9CC3D2));
            b.Screens(-157f, 62f, 215f, 18f, 24f, "LONDON", "COLA", "SHOW", "TEA");
            b.Statue(-190f, 30f, 90f, 6f, stone, b.Paint(0xA9AEB0));
            Cathedral(b, 94f, 88f, stone);
            Castle(b, 226f, 14f, stone, slate);
            b.Landmark(176f, -98f, 0f, 24f, 24f, () =>
            {
                int glass = b.Glass(0x8CB0BE);
                for (int i = 0; i < 8; i++)
                    b.Hall(0f, i == 0 ? -1f : i * 14f, 0f, 24f - i * 1.9f, i == 0 ? 15f : 14f, 24f - i * 1.9f, glass);
                b.Taper(0f, 112f, 0f, 9f, 9f, 6f, 6f, 6f, glass);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Taper(side * 1.4f, 117f, 0f, 2.4f, 5f, 16f, 0.2f, 1f, glass, -1, 0f, false, side * -0.6f);
                    b.Slab(0f, 0f, side * 12f, 8f, 5f, 0.5f, b.Paint(0x3C4A50));
                }
            });
            // The curved tower of the City with its spirals
            b.Landmark(196f, 156f, 0f, 24f, 24f, () =>
            {
                int glass = b.Glass(0x4F6F78), dark = b.Paint(0x263238);
                float[] shape = { 9f, 0f, 11f, 18f, 11.6f, 34f, 10.6f, 52f, 7.6f, 68f, 3.4f, 78f, 0f, 82f };
                b.Round(0f, -0.5f, 0f, 24, glass, true, shape);
                for (int line = 0; line < 8; line++)
                {
                    for (int i = 0; i + 3 < shape.Length - 2; i += 2)
                    {
                        float a = line * 45f + i * 16f, c = a + 32f;
                        b.Beam(new V3(CityMath.Sin(a) * shape[i] * 1.01f, shape[i + 1], CityMath.Cos(a) * shape[i] * 1.01f), new V3(CityMath.Sin(c) * shape[i + 2] * 1.01f, shape[i + 3], CityMath.Cos(c) * shape[i + 2] * 1.01f), 1.4f, 0.5f, dark, false);
                    }
                }
            });
            // The power station that is a museum now
            b.Landmark(97f, -21f, 180f, 46f, 17f, () =>
            {
                int brick = b.Brick(0x8E6248), dark = b.Paint(0x2F3538);
                b.Hall(0f, -1f, 0f, 46f, 14f, 15f, brick, slate);
                b.Box(0f, 13f, 2f, 42f, 3f, 9f, b.Glass(0xAFC3C8));
                b.Taper(0f, -1f, -7f, 6f, 6f, 42f, 5f, 5f, brick);
                for (float along = -20f; along <= 20f; along += 4f)
                {
                    if (Math.Abs(along) > 3.5f)
                    {
                        b.Slab(along, 2f, -7.5f, 1.1f, 9.5f, 0.1f, dark);
                        b.At(0f, 0f, 0f, 180f, () => b.Slab(along, 2f, -7.5f, 1.1f, 9.5f, 0.1f, dark));
                    }
                }
            });
            Globe(b, 24f, -18f);
            b.Market(100f, -92f, 0f, 2, 5, 0x3F7D4C, 0xE4DDCB, 0xA33B32);

            b.Vehicles(palace, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(tower, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(trafalgar, CityVehicleType.Apc);
            b.Vehicles(paul, CityVehicleType.Apc);
            b.Vehicles(eye, CityVehicleType.Jeep);
            b.Vehicles(borough, CityVehicleType.ArmedJeep);
            b.Vehicles(museum, CityVehicleType.Quad);
            b.Turret(CityTurretType.MachineGun, -170f, -122f, 40f);
            b.Turret(CityTurretType.MachineGun, -20f, -58f, 90f);
            b.Turret(CityTurretType.AntiTank, -206f, -84f, 55f);
            b.Turret(CityTurretType.AntiTank, 186f, 90f, 270f);
            b.Metro(-162f, 20f, 300f, "TUBE");
            b.Metro(-84f, 116f, 0f, "TUBE");
            b.Metro(134f, 66f, 0f, "TUBE");
            b.Metro(-30f, -100f, 90f, "TUBE");

            b.Avenue(mall, CityTree.Round, 9f, 3f, 1f);
            b.Avenue(hall, CityTree.Round, 22f, 3f, 0.8f);
            b.Avenue(strand, CityTree.Round, 26f, 3f, 0.8f);
            b.Bus(-139f, -46f, 183f, 0xB8241F, true);
            b.Bus(-62f, 126f, 95f, 0xB8241F, true);
            b.Bus(18f, 75f, 72f, 0xB8241F, true);
            b.Bus(100f, -45f, 98f, 0xB8241F, true);
            b.Bus(154f, 130f, 5f, 0xB8241F, true);
            b.Life(grass, CityTree.Round, 0.16f, new[] { 0x1C1D1F, 0x1C1D1F, 0x1C1D1F, 0x8C2F2B, 0xD9D7CF, 0x2E3F5C, 0x1F4032 }, (x, z, yaw) => b.Booth(x, z, yaw, 0xB3201C), (x, z, yaw) => b.PostBox(x, z), b.Kiosk);
            b.Scatter(200, -196f, -60f, 60f, 5f, (x, z) => b.Tree(CityTree.Round, x, z, 1.1f), (x, z) => Park(x, z) > 0.6f && b.Height(x, z) > 3f);
            b.Scatter(24, -196f, -60f, 60f, 3f, (x, z) => b.Bench(x, z, b.Random.Range(0f, 360f)), (x, z) => Park(x, z) > 0.6f && b.Height(x, z) > 4f);

            b.Map.Radius = 300f;
            b.Map.Sky = new CitySky { Sun = 0xF4E8D4, SunPitch = 38f, SunYaw = 200f, Sky = 0x93A4B4, Fog = 0xBFC8CE, FogDensity = 0.0016f };
            b.Map.Eye = new V3(-54f, 26f, -8f);
            b.Map.Target = new V3(-104f, 24f, -100f);
            return b.Finish();
        }

        private static void Palace(CityBuilder b, float x, float z, int stone)
        {
            b.Landmark(x, z, 270f, 62f, 20f, () =>
            {
                int trim = b.Paint(0xE4DDCB), pane = b.Paint(0x3A4850), black = b.Paint(0x222426), gold = b.Paint(0xD9A93A);
                b.Hall(0f, -1f, 1f, 58f, 15f, 14f, stone, b.Paint(0x6D7378));
                foreach (float part in new[] { -26f, 0f, 26f })
                {
                    float w = part == 0f ? 14f : 9f;
                    b.Hall(part, -1f, 0.4f, w, 16.4f, 15.4f, stone, b.Paint(0x6D7378));
                    b.Columns(part, 5f, -7.8f, w - 1.6f, part == 0f ? 6 : 4, 0.42f, 8f, trim);
                    b.Box(part, 13f, -7.6f, w + 0.5f, 0.9f, 1.4f, trim, -1, 0f, false);
                    b.Gable(part, 15.4f, -4f, 8f, w, 2.4f, trim, trim, 90f, false);
                }
                for (float along = -28f; along <= 28f; along += 2.6f)
                {
                    foreach (float row in new[] { 1f, 5.6f, 10f })
                        b.Slab(along, row, Math.Abs(along) < 7f || Math.Abs(along) > 21.5f ? -7.3f : -6f, 1.2f, row == 5.6f ? 3.2f : 2.2f, 0.1f, pane);
                }
                b.Box(0f, 4.6f, -7.6f, 15f, 0.5f, 2.6f, trim);
                b.Box(0f, 16f, 1f, 0.14f, 9f, 0.14f, trim, -1, 0f, false);
                b.Slab(1.5f, 22f, 1f, 2.8f, 1.8f, 0.05f, b.Paint(0x23356B));
                // The fence, with an open gate in the middle
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Box(side * 18f, -0.6f, -9.6f, 24f, 1.1f, 0.5f, stone);
                    for (float along = 6.4f; along < 30f; along += 0.6f)
                        b.Box(side * along, 0.5f, -9.6f, 0.07f, 2.4f, 0.07f, black, -1, 0f, false);
                    foreach (float post in new[] { 6f, 14f, 22f, 30f })
                    {
                        b.Box(side * post, -0.6f, -9.6f, 1f, 4f, 1f, stone);
                        b.Dome(side * post, 3.4f, -9.6f, 0.45f, 0.9f, gold, 8, false);
                    }
                }
            });
            // The memorial in front of it
            b.OnGround(-206f, -100f, 90f, () =>
            {
                int white = b.Paint(0xEDEAE0);
                b.Round(0f, -0.5f, 0f, 16, stone, true, 5f, 0f, 5f, 1f, 3.6f, 1f, 3.6f, 1.8f);
                b.Taper(0f, 1.3f, 0f, 3f, 3f, 8f, 1.8f, 1.8f, white);
                b.Taper(0f, 9.3f, 0f, 1f, 1f, 2.4f, 0.6f, 0.6f, b.Paint(0xE0B23C), -1, 0f, false);
                b.Beam(new V3(0f, 11f, 0f), new V3(1.6f, 12.4f, 0f), 0.4f, 0.8f, b.Paint(0xE0B23C), false);
                b.Beam(new V3(0f, 11f, 0f), new V3(-1.6f, 12.4f, 0f), 0.4f, 0.8f, b.Paint(0xE0B23C), false);
            });
            b.Reserve(-206f, -100f, 9f, 9f);
        }

        /// <summary>
        /// The clock tower next to the bridge, and the long building behind it.
        /// </summary>
        private static void Parliament(CityBuilder b, float x, float z, int slate)
        {
            int wall = b.Stone(0xC4AE7F), trim = b.Paint(0xD6C191), pane = b.Paint(0x3B4247), gold = b.Paint(0xD9A93A), white = b.Paint(0xF2EFE4), dark = b.Paint(0x2B2E31);
            void Spire(float px, float y, float pz, float size, float height) => b.Taper(px, y, pz, size, size, height, 0.05f, 0.05f, trim, -1, 0f, false);
            b.Landmark(x, z, 0f, 11f, 11f, () =>
            {
                b.Hall(0f, -1f, 0f, 9f, 6f, 9f, wall);
                b.Hall(0f, 5f, 0f, 7.6f, 36f, 7.6f, wall);
                b.Hall(0f, 41f, 0f, 8.8f, 9f, 8.8f, trim);
                b.Box(0f, 50f, 0f, 7.8f, 3.4f, 7.8f, wall);
                b.Taper(0f, 53.4f, 0f, 8.8f, 8.8f, 7f, 5f, 5f, slate);
                b.Box(0f, 60.4f, 0f, 4.4f, 3f, 4.4f, gold, -1, 0f, false);
                b.Taper(0f, 63.4f, 0f, 5f, 5f, 12f, 0.1f, 0.1f, slate, -1, 0f, false);
                for (int side = 0; side < 4; side++)
                {
                    b.At(0f, 0f, 0f, side * 90f, () =>
                    {
                        for (int i = -3; i <= 3; i++)
                            b.Slab(i * 1.15f, 5f, -3.8f, 0.3f, 36f, 0.25f, trim, true, false);
                        for (float row = 9f; row < 40f; row += 6f)
                        {
                            b.Slab(0f, row + 4.4f, -3.8f, 7.6f, 0.35f, 0.35f, trim, false);
                            foreach (float along in new[] { -1.7f, -0.58f, 0.58f, 1.7f })
                                b.Slab(along, row, -3.8f, 0.55f, 3.4f, 0.06f, pane, false, false);
                        }
                        b.Disc(0f, 45.5f, -4.45f, 3.7f, gold, 24);
                        b.Disc(0f, 45.5f, -4.5f, 3.4f, white, 24);
                        for (int hour = 0; hour < 12; hour++)
                            b.Beam(new V3(CityMath.Sin(hour * 30f) * 2.7f, 45.5f + CityMath.Cos(hour * 30f) * 2.7f, -4.52f), new V3(CityMath.Sin(hour * 30f) * 3.2f, 45.5f + CityMath.Cos(hour * 30f) * 3.2f, -4.52f), 0.2f, 0.06f, dark, false);
                        b.Beam(new V3(0f, 45.5f, -4.56f), new V3(1.5f, 46.6f, -4.56f), 0.34f, 0.06f, dark, false);
                        b.Beam(new V3(0f, 45.5f, -4.56f), new V3(-0.6f, 48.4f, -4.56f), 0.24f, 0.06f, dark, false);
                        for (float along = -2.8f; along <= 2.8f; along += 1.4f)
                            b.Slab(along, 50.5f, -3.9f, 0.8f, 2.4f, 0.06f, pane, false, false);
                        Spire(-4.1f, 50f, -4.1f, 0.9f, 5f);
                    });
                }
            });
            b.Landmark(x, z - 43f, 90f, 70f, 17f, () =>
            {
                b.Hall(0f, -1f, 0f, 70f, 15f, 14f, wall);
                b.Gable(0f, 14f, 0f, 69f, 12f, 5f, slate, wall);
                foreach (float face in new[] { 0f, 180f })
                {
                    b.At(0f, 0f, 0f, face, () =>
                    {
                        for (float along = -33.6f; along <= 33.7f; along += 3.36f)
                        {
                            b.Slab(along, 0f, -7f, 0.7f, 14.6f, 0.7f, trim, true, false);
                            Spire(along, 14.6f, -7.3f, 0.7f, 3f);
                            if (along > 33f)
                                continue;
                            foreach (float row in new[] { 1.2f, 5.6f, 10f })
                            {
                                b.Slab(along + 1.68f, row, -7f, 1.7f, 3.2f, 0.06f, pane, false, false);
                                b.Slab(along + 1.68f, row, -7f, 0.16f, 3.2f, 0.12f, trim, true, false);
                            }
                        }
                        foreach (float row in new[] { 4.8f, 9.2f, 13.6f })
                            b.Slab(0f, row, -7f, 70f, 0.35f, 0.4f, trim, false);
                    });
                }
                // The tower in the middle, and the great square one at the end
                b.Box(-6f, 14f, 0f, 6f, 8f, 6f, wall);
                b.Taper(-6f, 22f, 0f, 6.6f, 6.6f, 17f, 0.2f, 0.2f, slate, -1, 0f, false);
                b.Hall(-30f, -1f, 0f, 12f, 47f, 12f, wall);
                for (int side = 0; side < 4; side++)
                {
                    b.At(-30f, 0f, 0f, side * 90f, () =>
                    {
                        b.Box(-5.6f, -1f, -5.6f, 2.4f, 51f, 2.4f, trim);
                        Spire(-5.6f, 50f, -5.6f, 2.4f, 5f);
                        foreach (float row in new[] { 18f, 32f })
                        {
                            foreach (float along in new[] { -2.4f, 0f, 2.4f })
                                b.Slab(along, row, -6f, 1.5f, 10f, 0.08f, pane, false, false);
                            b.Slab(0f, row + 11f, -6f, 9f, 0.4f, 0.3f, trim, false);
                        }
                        b.Slab(0f, 1f, -6f, 4.4f, 9f, 0.1f, pane);
                    });
                }
                b.Box(-30f, 46f, 0f, 0.2f, 12f, 0.2f, dark, -1, 0f, false);
                b.Slab(-28.2f, 54.6f, 0f, 3.4f, 2.2f, 0.05f, b.Paint(0x23356B));
            });
        }

        private static void Cathedral(CityBuilder b, float x, float z, int stone)
        {
            int lead = b.Paint(0x7E8A8E), pale = b.Paint(0xE4DDCB);
            b.DomeHall(x, z, 90f, 34f, 50f, 15f, 10.5f, stone, pale, lead, 2);
            b.Box(x + 1.5f, b.Height(x, z) + 47f, z, 0.4f, 6f, 0.4f, b.Paint(0xD9A93A), -1, 0f, false);
            b.Box(x + 1.5f, b.Height(x, z) + 50.4f, z, 0.4f, 0.4f, 2.4f, b.Paint(0xD9A93A), -1, 0f, false);
        }

        /// <summary>
        /// The White Tower with walls and round towers around it. Two gates lead inside.
        /// </summary>
        private static void Castle(CityBuilder b, float x, float z, int stone, int slate)
        {
            int wall = b.Stone(0xB3A88E), pale = b.Stone(0xD5CCB6), pane = b.Paint(0x2E3336);
            const float R = 25f;
            b.Plaza(x, z, R * 2f + 4f, R * 2f - 4f, 0f, b.Grass(0x68924A, 0x527B3C));
            foreach (float side in new[] { -1f, 1f })
            {
                b.LongWall(x - R, z + side * (R - 4f), x - 4f, z + side * (R - 4f), 6.5f, 2f, wall, true);
                b.LongWall(x + 4f, z + side * (R - 4f), x + R, z + side * (R - 4f), 6.5f, 2f, wall, true);
                b.LongWall(x + side * R, z - R + 4f, x + side * R, z + R - 4f, 6.5f, 2f, wall, true);
                foreach (float end in new[] { -1f, 1f })
                    Round(x + side * R, z + end * (R - 4f), 3.4f, 9f);
                foreach (float gate in new[] { -5.4f, 5.4f })
                    Round(x + gate, z + side * (R - 4f), 2f, 9f);
                b.KeepClear(x, z + side * (R - 4f), 7f, 14f);
            }
            void Round(float px, float pz, float radius, float height)
            {
                b.OnGround(px, pz, 0f, () =>
                {
                    b.Round(0f, -1.5f, 0f, 14, wall, true, radius, 0f, radius * 0.95f, height, radius * 1.08f, height, radius * 1.08f, height + 1.6f);
                    for (int i = 0; i < 8; i++)
                        b.Box(CityMath.Sin(i * 45f) * radius, height, CityMath.Cos(i * 45f) * radius, 1f, 1.1f, 0.6f, wall, -1, i * 45f, false);
                });
            }
            b.OnGround(x, z, 0f, () =>
            {
                b.Hall(0f, -1f, 0f, 19f, 20f, 17f, pale, slate);
                foreach (float side in new[] { -1f, 1f })
                {
                    foreach (float end in new[] { -1f, 1f })
                    {
                        b.Box(side * 9.3f, -1f, end * 8.3f, 4f, 26f, 4f, pale);
                        b.Dome(side * 9.3f, 25f, end * 8.3f, 1.9f, 3.4f, slate, 10, false);
                        b.Cylinder(side * 9.3f, 28f, end * 8.3f, 0.08f, 2f, b.Paint(0xD9A93A), 5, false);
                    }
                }
                for (int side = 0; side < 4; side++)
                {
                    float away = side % 2 == 0 ? 8.5f : 9.5f;
                    b.At(0f, 0f, 0f, side * 90f, () =>
                    {
                        foreach (float along in new[] { -5f, -1.7f, 1.7f, 5f })
                        {
                            foreach (float row in new[] { 4f, 9f, 14f })
                            {
                                b.Slab(along, row, -away, 1f, 2.4f, 0.06f, pane, false, false);
                                b.Arch(along, row + 2.4f, -away - 0.05f, 0.55f, 0.55f, 0.25f, 0.2f, b.Paint(0xE4DDCB), 0f, 6, false);
                            }
                        }
                    });
                }
            });
            b.Reserve(x, z, 25f, 23f);
            b.KeepClear(x, z, 48f, 34f);
        }

        private static void TowerBridge(CityBuilder b, CityRiver thames, int stone, int slate)
        {
            float t = thames.Closest(282f, -36f);
            V3 from = thames.Beside(t, HALF + 9f), to = thames.Beside(t, -HALF - 9f), middle = V3.Lerp(from, to, 0.5f);
            float yaw = CityBuilder.Direction(from.X, from.Z, to.X, to.Z), length = (to - from).Length;
            int blue = b.Paint(0x6FA3BE), white = b.Paint(0xE9ECEC), wall = b.Stone(0xC3B79C), pane = b.Paint(0x37424A);
            b.Bridge(from.X, from.Z, to.X, to.Z, 14f, 2f, b.Concrete(0xB9B3A5), blue);
            b.At(middle.X, 0f, middle.Z, yaw, () =>
            {
                foreach (float end in new[] { -1f, 1f })
                {
                    float z = end * 11f;
                    foreach (float side in new[] { -1f, 1f })
                    {
                        b.Box(side * 8.6f, -7f, z, 3.6f, 31f, 7f, wall);
                        b.Box(side * 8.6f, -7f, z, 5f, 11f, 11f, stone);
                        foreach (float edge in new[] { -1f, 1f })
                        {
                            b.Cylinder(side * 10f, 4f, z + edge * 3.4f, 1f, 26f, wall, 8, false);
                            b.Round(side * 10f, 30f, z + edge * 3.4f, 8, slate, false, 1.3f, 0f, 0f, 6f);
                        }
                        foreach (float row in new[] { 9f, 16f })
                            b.At(side * 8.6f, 0f, z, side * -90f, () => b.Slab(0f, row, -1.8f, 3f, 4f, 0.1f, pane));
                        // Chains down to the land
                        b.Beam(new V3(side * 7.6f, 24f, z + end * 3f), new V3(side * 7.6f, 8f, end * (length / 2f - 2f)), 0.5f, 1f, blue, false);
                        for (float along = 0.2f; along < 0.95f; along += 0.15f)
                            b.Beam(new V3(side * 7.6f, CityMath.Lerp(24f, 8f, along), CityMath.Lerp(z + end * 3f, end * (length / 2f - 2f), along)), new V3(side * 7.6f, 7f, CityMath.Lerp(z + end * 3f, end * (length / 2f - 2f), along)), 0.15f, 0.15f, white, false);
                        // The walkways at the top
                        if (end > 0f)
                        {
                            b.Box(side * 5f, 24f, 0f, 2.4f, 3f, 16f, blue);
                            for (float along = -7f; along <= 7f; along += 2f)
                                b.Box(side * 5f, 24.4f, along, 2.5f, 2.2f, 1.4f, white, -1, 0f, false);
                        }
                    }
                    b.Box(0f, 14f, z, 14f, 16f, 7f, wall);
                    b.Arch(0f, 12f, z - 3.6f, 6.6f, 2.6f, 0.8f, 0.4f, white, 0f, 10, false);
                    b.Arch(0f, 12f, z + 3.6f, 6.6f, 2.6f, 0.8f, 0.4f, white, 0f, 10, false);
                    foreach (float face in new[] { -1f, 1f })
                    {
                        foreach (float along in new[] { -4f, 0f, 4f })
                            b.At(0f, 0f, z, face > 0f ? 180f : 0f, () => b.Slab(along, 18f, -3.5f, 2f, 8f, 0.1f, pane));
                    }
                    b.Taper(0f, 30f, z, 17f, 7f, 9f, 6f, 1f, slate);
                    b.Taper(0f, 38f, z, 2f, 2f, 7f, 0.1f, 0.1f, slate, -1, 0f, false);
                }
            });
        }

        /// <summary>
        /// The round theater of wood
        /// </summary>
        private static void Globe(CityBuilder b, float x, float z)
        {
            b.Landmark(x, z, 0f, 20f, 20f, () =>
            {
                int plaster = b.Plaster(0xEFE8D6), beam = b.Paint(0x4B3728), straw = b.Paint(0xB49A62);
                const int SIDES = 14;
                for (int i = 0; i < SIDES; i++)
                {
                    float angle = 360f * i / SIDES;
                    // One side is open towards the yard.
                    b.At(CityMath.Sin(angle) * 8.4f, 0f, CityMath.Cos(angle) * 8.4f, angle + 180f, () =>
                    {
                        if (i != SIDES / 2)
                            b.Box(0f, -1f, 0f, 3.9f, 9f, 0.4f, plaster);
                        else
                            b.Box(0f, 3f, 0f, 3.9f, 5f, 0.4f, plaster);
                        foreach (float side in new[] { -1.8f, 0f, 1.8f })
                            b.Box(side, side == 0f && i == SIDES / 2 ? 3f : 0f, 0.24f, 0.25f, side == 0f && i == SIDES / 2 ? 5f : 8f, 0.12f, beam, -1, 0f, false);
                        b.Box(0f, 3.2f, 0.24f, 3.9f, 0.25f, 0.12f, beam, -1, 0f, false);
                        b.Box(0f, 5.6f, 0.24f, 3.9f, 0.25f, 0.12f, beam, -1, 0f, false);
                    });
                }
                b.Round(0f, 8f, 0f, SIDES, straw, false, 9.4f, -0.4f, 6.8f, 2.6f, 4.6f, 0.4f);
                b.Box(0f, 0f, 3.4f, 6f, 1.2f, 4f, b.Planks());
            });
        }
    }
}

using System;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Berlin from the column in the Tiergarten to the television tower at the Alexanderplatz, with the Spree around the Museum Island.
    /// </summary>
    public static class Berlin
    {
        private static readonly float[] SPREE =
        {
            470f, -196f, 330f, -165f, 250f, -130f, 208f, -66f, 200f, 24f, 166f, 98f, 92f, 130f, 0f, 127f, -100f, 110f, -190f, 128f, -300f, 114f, -470f, 130f,
        };
        private static readonly float[] CANAL = { 232f, -108f, 152f, -84f, 118f, -30f, 114f, 50f, 138f, 114f };

        private const float HALF = 13f, NARROW = 7.5f;

        public static CityMap Build()
        {
            var b = new CityBuilder("berlin", "Berlin", 1237) { LampKind = 0 };
            b.Grows(CityTree.Round, CityTree.Round, CityTree.Round, CityTree.Plane, CityTree.Birch);
            b.Meadow = new CityMeadow { Height = 0.3f, Flowers = new[] { 0xF2EFE2, 0xE9CF4F }, Blooming = 0.06f };
            int stone = b.Stone(0xC4B99F), pale = b.Paint(0xE2DAC6), paving = b.Paving(0xAFAAA0), grass = b.Grass(0x66904A, 0x507A3C), asphalt = b.Asphalt, bed = b.Dirt(0x66604F, 0x524C3E), copper = b.Paint(0x6FA08E), slate = b.Paint(0x50565C), gravel = b.Dirt(0xBBA683, 0xA9946F);
            var spree = new CityRiver(SPREE, 3);
            var canal = new CityRiver(CANAL, 3);
            bool InGarden(float x, float z) => x < -117f && z > -116f && z < 92f;
            float Lake(float x, float z) => CityMath.DistanceToLine(x, z, -196f, -84f, -146f, -66f, out _);
            b.Landscape((x, z) =>
            {
                float land = 5f + 5f * CityMath.Smooth(200f, 320f, z) * CityMath.Smooth(-60f, 120f, x) + CityMath.Fractal(x / 80f, z / 80f, 7, 2) * (InGarden(x, z) ? 0.9f : 0.3f);
                land = CityMath.Lerp(-4.5f, land, Math.Min(CityBuilder.Bank(spree, x, z, HALF), CityBuilder.Bank(canal, x, z, NARROW)));
                return CityMath.Lerp(-1.6f, land, CityMath.Smooth(4f, 9f, Lake(x, z)));
            }, paving);
            b.Cover(bed, (x, z, h) => h < 1f);
            b.Cover(grass, (x, z, h) => InGarden(x, z) && h > 0.4f);
            bool OnIsland(float x, float z) => spree.Distance(x, z) > HALF && canal.Distance(x, z) > NARROW && x > 112f && x < 205f && z > -100f && z < 108f;
            b.NoHouses = (x, z) => InGarden(x, z) || OnIsland(x, z) && z > -98f || spree.Distance(x, z) < HALF + 9f || canal.Distance(x, z) < NARROW + 8f || x > 31f && x < 80f && z > -146f && z < -50f
                || x > -76f && x < -48f && z > -40f && z < 0f || x > -236f && x < -124f && z > 168f && z < 244f;

            string[] signs = { "CAFE", "KINO", "CURRY", "BIER", "HOTEL", "KEBAP", "BUCH", "BANK", "CLUB", "THEATER", "BROT", "EIS" };
            int[] shops = { b.Shops(0x2E3A34, 0xB5352B), b.Shops(0x35383E, 0xE0B52E), b.Shops(0x5A4636, 0x3F6B4C), b.Shops(0xCFC6B2, 0x3E5F96) };
            int[] roofs = { b.RoofTiles(0xA8553E), slate, b.RoofTiles(0x8E4A38) };
            // The old houses with their high floors
            var old = new CityStyle
            {
                Walls = new[] { b.Plaster(0xE4D3A8), b.Plaster(0xD8C3B0), b.Plaster(0xC9CDBB), b.Plaster(0xE6DCC8), b.Plaster(0xC9A98A), b.Stone(0xCFC3A8) }, Shops = shops, Signs = signs, Roof = CityRoof.Mansard, Roofs = roofs, Trim = b.Paint(0xF0EADC),
                Accents = new[] { b.Paint(0x4A3A2E), b.Paint(0x3F5A4A) }, Inside = b.Plaster(0xE9E2D0), Window = CityWindow.French, MinFloors = 4, MaxFloors = 5, FloorHeight = 3.8f, MinWidth = 14f, MaxWidth = 21f, Sidewalk = 5f, Behind = 0.75f, Tables = 0.45f,
            };
            var modern = new CityStyle
            {
                Walls = new[] { b.Glass(0x6A8A94), b.Windows(0xCFC8B8), b.Windows(0xB7A893), b.Brick(0x9C5A42) }, Shops = shops, Signs = signs, Roofs = new[] { b.Concrete(0xA9A69C) }, Trim = b.Paint(0xC9C9C2), Inside = b.Plaster(0xDCDAD2), Window = CityWindow.Lines, MinFloors = 5, MaxFloors = 8, Sidewalk = 5f, Behind = 0.6f,
            };
            // The long blocks of the east, out of plates
            var plate = new CityStyle
            {
                Walls = new[] { b.Windows(0xD6CFBE), b.Windows(0xC3BBAA), b.Windows(0xD9B48A), b.Plaster(0xC9D3CC) }, Shops = shops, Signs = signs, Roofs = new[] { b.Concrete(0x9F9C94) }, Trim = b.Paint(0xE3DFD3), Accents = new[] { b.Paint(0xD08A3E), b.Paint(0x5F8FA3), b.Paint(0xB9B5A8) }, Inside = b.Plaster(0xE3DED0),
                Window = CityWindow.Balconies, MinFloors = 7, MaxFloors = 11, MinWidth = 18f, MaxWidth = 26f, Sidewalk = 6f, Behind = 0.5f, Others = new[] { old, modern }, Mix = 0.4f,
            };
            old.Others = new[] { modern };
            old.Mix = 0.22f;
            modern.Others = new[] { old };
            modern.Mix = 0.4f;
            b.Horizon(b.Grass(0x7E9A5C, 0x6B874C), old, 0.04f);

            CityRoad Way(float width, CityStyle style, params float[] spots) => b.Road(width, style, asphalt, paving, spots);
            var june = Way(20f, null, -384f, -24f, -230f, -20f, -104f, -20f);
            var linden = b.Road(20f, old, asphalt, paving, -104f, -20f, -40f, -20f, 98f, -20f);
            Way(13f, modern, -80f, 44f, -104f, 22f, -104f, -20f, -102f, -130f, -96f, -196f);
            Way(12f, null, -104f, 22f, -150f, 18f, -192f, 62f, -190f, 100f);
            Way(12f, null, -230f, -20f, -208f, -70f, -204f, -126f);
            Way(12f, null, -230f, -20f, -192f, 62f);
            Way(12f, null, -230f, -20f, -286f, 50f, -296f, 90f);
            Way(13f, modern, -102f, -130f, -204f, -126f, -340f, -122f);
            Way(13f, old, -40f, 84f, -40f, -20f, -42f, -120f, -40f, -198f, -38f, -310f);
            var friedrich = Way(13f, old, 24f, 96f, 24f, -20f, 24f, -196f, 24f, -310f);
            Way(13f, old, 86f, 96f, 86f, -20f, 86f, -152f, 88f, -194f, 84f, -310f);
            var leipzig = Way(15f, modern, -340f, -234f, -200f, -206f, -96f, -196f, -40f, -198f, 24f, -196f, 88f, -194f, 210f, -200f, 300f, -214f, 340f, -232f);
            Way(12f, old, -80f, 44f, -40f, 42f, 24f, 42f, 86f, 42f);
            Way(12f, old, -40f, 84f, 24f, 96f, 86f, 96f);
            Way(12f, old, -42f, -72f, 24f, -72f);
            Way(12f, old, -42f, -134f, 24f, -134f);
            Way(12f, old, 24f, -152f, 86f, -152f, 156f, -140f, 210f, -200f);
            Way(12f, modern, -204f, -126f, -200f, -206f, -206f, -310f);
            Way(12f, modern, -96f, -196f, -106f, -310f);
            Way(12f, old, -340f, -290f, -206f, -272f, -104f, -266f, -38f, -262f, 24f, -262f, 84f, -262f, 210f, -268f, 340f, -290f);
            Way(13f, plate, 210f, -200f, 210f, -310f);
            Way(13f, plate, 300f, -214f, 306f, -310f);
            // North of the river
            Way(13f, old, -340f, 166f, -296f, 158f, -190f, 160f, -100f, 148f, -40f, 166f, 24f, 168f, 120f, 168f, 190f, 148f, 234f, 104f);
            var tor = Way(14f, old, -340f, 262f, -190f, 254f, -60f, 252f, 24f, 250f, 120f, 244f, 200f, 226f, 284f, 184f, 340f, 160f);
            Way(13f, old, -100f, 148f, -60f, 252f, -56f, 326f);
            Way(13f, old, 24f, 168f, 24f, 250f, 28f, 326f);
            Way(13f, old, 120f, 168f, 120f, 244f, 130f, 326f);
            Way(12f, old, 190f, 148f, 200f, 226f, 216f, 326f);
            Way(12f, old, -296f, 158f, -290f, 258f, -290f, 326f);
            // Around the Alexanderplatz
            Way(15f, plate, 232f, -20f, 300f, -6f, 340f, 2f);
            Way(13f, plate, 246f, -84f, 232f, -20f, 232f, 40f, 234f, 104f, 284f, 184f);
            Way(13f, plate, 300f, -6f, 304f, 92f, 284f, 184f);
            Way(12f, plate, 234f, 104f, 304f, 92f, 340f, 88f);
            Way(13f, plate, 246f, -84f, 300f, -108f, 340f, -116f);

            int deck = b.Concrete(0xB9B4A7), sand = b.Stone(0xBFA98A);
            b.Bridge(98f, -20f, 132f, -20f, 16f, 0.9f, deck, stone, 1f, false);
            b.Road(16f, null, asphalt, paving, 132f, -20f, 186f, -20f);
            b.Bridge(186f, -20f, 232f, -20f, 16f, 1.3f, deck, stone);
            b.BridgeOver(canal, 114f, 42f, NARROW, 10f, 0.9f, deck, stone);
            b.BridgeOver(spree, 24f, 128f, HALF, 13f, 1.4f, deck, b.Paint(0x4E5A5C));
            b.BridgeOver(spree, -100f, 110f, HALF, 12f, 1.4f, deck, stone, CityBridge.Arches);
            b.BridgeOver(spree, -190f, 128f, HALF, 13f, 1.3f, deck, stone);
            b.BridgeOver(spree, -298f, 114f, HALF, 12f, 1.3f, deck, stone);
            Oberbaum(b, spree, slate);
            b.BoatRamp(spree, -146f, 119f, HALF, 1f, stone);
            b.BoatRamp(spree, 60f, 130f, HALF, -1f, stone);
            b.BoatRamp(spree, 197f, 46f, HALF, -1f, stone);
            b.BoatRamp(spree, -240f, 121f, HALF, -1f, stone);
            b.Quays(spree, HALF, stone);
            b.Quays(canal, NARROW, stone, 0.1f, 0.9f);

            int column = b.Point("Victory Column", -262f, -60f, 0, 15f);
            int reichstag = b.Point("Reichstag", -166f, 66f, -1, 13f);
            int gate = b.Point("Brandenburg Gate", -58f, -20f, -1, 13f);
            int potsdamer = b.Point("Potsdamer Platz", -98f, -200f, -1, 13f);
            int station = b.Point("Central Station", -180f, 172f, -1, 12f);
            int gendarmen = b.Point("Gendarmenmarkt", 42f, -98f, -1, 10f);
            int charlie = b.Point("Checkpoint Charlie", 24f, -240f, -1, 11f);
            int island = b.Point("Museum Island", 142f, 14f, -1, 13f);
            int courts = b.Point("Scheunenviertel", 120f, 206f, -1, 12f);
            int alex = b.Point("Alexanderplatz", 272f, 62f, 1, 15f, 18f, 80f);
            b.Link(column, reichstag, column, gate, column, potsdamer, reichstag, gate, reichstag, station, gate, gendarmen, gate, potsdamer, gate, island, potsdamer, charlie, gendarmen, charlie, gendarmen, island, station, courts, island, alex, courts, alex, charlie, alex, island, courts);
            b.LinkByWater(reichstag, courts, courts, island, station, courts, station, island);

            Gate(b, -86f, -20f, sand, copper);
            Reichstag(b, -124f, 66f, sand);
            Column(b, -230f, -20f, stone);
            b.DomeHall(163f, 16f, 270f, 32f, 34f, 17f, 8.4f, b.Stone(0xB5AB94), pale, copper, 4);
            Museum(b, 148f, 54f, pale, slate);
            Palace(b, 158f, -56f, pale);
            // The concert hall between its two churches with the same towers
            b.DomeHall(66f, -98f, 90f, 40f, 24f, 14f, 0f, b.Plaster(0xDDD2B8), pale, slate);
            TwinChurch(b, 58f, -62f, 180f, pale, copper);
            TwinChurch(b, 58f, -134f, 0f, pale, copper);
            b.Statue(44f, -84f, 90f, 5f, stone, b.Paint(0xC9C5B8));
            PotsdamerTowers(b, slate);
            Checkpoint(b);
            Wall(b);
            CentralStation(b, -180f, 212f);
            TelevisionTower(b, 262f, 24f);
            TownHall(b, 268f, -44f);
            WorldClock(b, 286f, 76f);
            b.Skyscraper(326f, 44f, 20f, 16f, 92f, b.Windows(0xB9C3C4), b.Paint(0x8E999C), 1, 12f);

            b.Vehicles(column, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(alex, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(gate, CityVehicleType.Tank);
            b.Vehicles(potsdamer, CityVehicleType.Apc);
            b.Vehicles(courts, CityVehicleType.Apc);
            b.Vehicles(station, CityVehicleType.Jeep);
            b.Vehicles(charlie, CityVehicleType.ArmedJeep);
            b.Vehicles(island, CityVehicleType.Quad);
            b.VehicleAt(CityVehicleType.Quad, -150f, 48f, 0f);
            b.Turret(CityTurretType.MachineGun, -66f, -32f, 270f);
            b.Turret(CityTurretType.MachineGun, 138f, 26f, 90f);
            b.Turret(CityTurretType.AntiTank, -236f, -40f, 90f);
            b.Turret(CityTurretType.AntiTank, 250f, 74f, 270f);
            b.Turret(CityTurretType.AntiAir, -178f, 48f, 90f);
            b.Metro(-28f, -38f, 90f, "U BAHN");
            b.Metro(8f, -182f, 0f, "U BAHN");
            b.Metro(250f, 88f, 0f, "U BAHN");
            b.Metro(8f, 236f, 0f, "S BAHN");

            // Two rows of lime trees in the middle of the avenue that is named after them
            for (float x = -30f; x < 92f; x += 11f)
            {
                if (Math.Abs(x + 40f) > 14f && Math.Abs(x - 24f) > 13f && Math.Abs(x - 86f) > 13f)
                    foreach (float side in new[] { -13.4f, 13.4f })
                        b.Tree(CityTree.Round, x, -20f + side, 0.85f);
            }
            b.Avenue(june, CityTree.Round, 12f, 4f, 1.1f);
            b.Avenue(tor, CityTree.Round, 18f, 3f, 0.8f);
            b.Avenue(friedrich, CityTree.Round, 24f, 3f, 0.7f);
            b.Avenue(leipzig, CityTree.Plane, 18f, 3f, 0.8f);
            b.Bus(-40f, 20f, 2f, 0xE0B52E, true);
            b.Bus(52f, -23f, 90f, 0xE0B52E, true);
            b.Bus(70f, 168f, 90f, 0xE0B52E, true);
            b.Market(286f, 122f, 0f, 1, 3, 0xB5352B, 0xE4DDCB, 0x3F6B4C);
            b.Life(grass, CityTree.Round, 0.2f, new[] { 0xE9DFC0, 0x26282B, 0xB9BEC2, 0x2E3F5C, 0x8C2F2B, 0x8FB3C4, 0xE0B52E }, b.Kiosk, (x, z, yaw) => b.PosterColumn(x, z), b.Bicycles, (x, z, yaw) => b.PostBox(x, z));
            b.Scatter(700, -250f, -14f, 150f, 5f, (x, z) => b.Tree(b.Random.Chance(0.15f) ? CityTree.Birch : CityTree.Round, x, z, 1.15f), (x, z) => InGarden(x, z) && b.Height(x, z) > 3.5f && !(x > -190f && z > 36f) && x > -345f);
            b.Scatter(160, -250f, -14f, 150f, 3f, (x, z) => b.Tree(CityTree.Bush, x, z, 1f), (x, z) => InGarden(x, z) && b.Height(x, z) > 3.5f && !(x > -190f && z > 36f));
            b.Scatter(30, -230f, -20f, 110f, 3f, (x, z) => b.Bench(x, z, b.Random.Range(0f, 360f)), (x, z) => InGarden(x, z) && b.Height(x, z) > 4f);

            b.Map.Radius = 320f;
            b.Map.Sky = new CitySky { Sun = 0xFFEBCD, SunPitch = 36f, SunYaw = 30f, Sky = 0x86A9CC, Fog = 0xC6D0D8, FogDensity = 0.0013f };
            b.Map.Eye = new V3(-176f, 26f, -44f);
            b.Map.Target = new V3(-60f, 20f, -10f);
            return b.Finish();
        }

        /// <summary>
        /// Six columns on each side, with the wagon and its four horses on top. Cars fit through the middle.
        /// </summary>
        private static void Gate(CityBuilder b, float x, float z, int stone, int copper)
        {
            b.OnGround(x, z, 270f, () =>
            {
                int trim = b.Paint(0xCDBB9C);
                float[] walls = { -15.2f, -9.6f, -4f, 4f, 9.6f, 15.2f };
                foreach (float along in walls)
                {
                    b.Box(along, -1f, 0f, 1.5f, 15f, 8f, stone);
                    foreach (float face in new[] { -1f, 1f })
                    {
                        b.Cylinder(along, -0.5f, face * 5.2f, 1.25f, 1f, trim, 14);
                        b.Round(along, 0.5f, face * 5.2f, 16, stone, true, 1.05f, 0f, 0.86f, 12.2f, 1.25f, 12.8f, 1.25f, 13.5f);
                    }
                }
                b.Box(0f, 14f, 0f, 33.5f, 1.4f, 13f, trim);
                b.Box(0f, 15.4f, 0f, 32.6f, 1.6f, 12.2f, stone);
                b.Box(0f, 17f, 0f, 34f, 0.6f, 13.4f, trim);
                for (float along = -15.6f; along <= 15.7f; along += 1.3f)
                    foreach (float face in new[] { 0f, 180f })
                        b.At(0f, 0f, 0f, face, () => b.Slab(along, 15.6f, -6.1f, 0.5f, 1.2f, 0.16f, trim, true, false));
                b.Box(0f, 17.6f, 0f, 17f, 2.6f, 8f, stone);
                b.Box(0f, 20.2f, 0f, 12f, 1.4f, 6.4f, trim);
                // It drives into the city, so towards the back.
                b.At(0f, 21.6f, 0f, 180f, () =>
                {
                    for (int i = 0; i < 4; i++)
                    {
                        float along = -2.7f + i * 1.8f;
                        b.Box(along, 1.5f, -1.6f, 0.9f, 1.1f, 2.5f, copper, -1, 0f, false);
                        b.Beam(new V3(along, 2.3f, -2.6f), new V3(along, 3.8f, -3.5f), 0.45f, 0.7f, copper, false);
                        b.Box(along, 3.5f, -3.9f, 0.4f, 0.5f, 1f, copper, -1, 0f, false);
                        foreach (float leg in new[] { -2.6f, -0.6f })
                            foreach (float side in new[] { -0.3f, 0.3f })
                                b.Beam(new V3(along + side, 1.7f, leg), new V3(along + side, 0f, leg - (leg < -1f ? 0.5f : 0f)), 0.2f, 0.2f, copper, false);
                    }
                    b.Box(0f, 0.9f, 1.3f, 2f, 1f, 1.5f, copper, -1, 0f, false);
                    foreach (float side in new[] { -1.2f, 1.2f })
                        b.At(side, 0.8f, 1.3f, 90f, () => b.Disc(0f, 0f, 0f, 0.8f, copper, 12));
                    b.Taper(0f, 1.9f, 1.2f, 0.9f, 0.8f, 2.6f, 0.6f, 0.5f, copper, -1, 0f, false);
                    b.Dome(0f, 4.5f, 1.2f, 0.32f, 0.6f, copper, 8, false);
                    b.Cylinder(0.8f, 2.4f, 1f, 0.07f, 4.4f, copper, 5, false);
                    b.Dome(0.8f, 6.4f, 1f, 0.5f, 0.5f, copper, 8, false);
                    foreach (float side in new[] { -1f, 1f })
                        b.Beam(new V3(side * 0.3f, 3.8f, 1.5f), new V3(side * 1.7f, 5.2f, 1.9f), 0.15f, 1f, copper, false);
                });
                // The little houses at both sides
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Hall(side * 23f, -1f, 0f, 11f, 9f, 11f, stone);
                    b.Columns(side * 23f, 0f, -6.6f, 9f, 5, 0.5f, 7f, trim);
                    b.Box(side * 23f, 7f, -5.8f, 11.4f, 1f, 3f, trim);
                    b.Gable(side * 23f, 8f, -1f, 13f, 11.4f, 2f, trim, trim, 90f);
                }
            });
            b.Reserve(x, z, 16f, 60f);
            b.KeepClear(x, z, 30f, 5f);
        }

        /// <summary>
        /// The parliament with its four towers and the dome of glass. A spiral leads up inside the dome, for the looks.
        /// </summary>
        private static void Reichstag(CityBuilder b, float x, float z, int stone)
        {
            int trim = b.Paint(0xD6C7A8), pane = b.Paint(0x36424A), glass = b.Glass(0xA9C6CC), steel = b.Paint(0xC9D2D4);
            b.Landmark(x, z, 90f, 56f, 36f, () =>
            {
                b.Hall(0f, -1f, 2f, 52f, 16f, 28f, stone, b.Concrete(0xB7B2A4));
                foreach (float side in new[] { -1f, 1f })
                {
                    foreach (float end in new[] { -1f, 1f })
                    {
                        b.Box(side * 23f, -1f, 2f + end * 11.6f, 9f, 24f, 8f, stone);
                        b.Box(side * 23f, 23f, 2f + end * 11.6f, 9.8f, 0.9f, 8.8f, trim);
                    }
                }
                // Six columns, and the words above them
                b.Box(0f, -1f, -14.6f, 21f, 2.2f, 7f, trim);
                for (int step = 0; step < 4; step++)
                    b.Box(0f, -1f, -18.3f - step * 0.5f, 20f, 1.9f - step * 0.45f, 0.5f, trim);
                b.Columns(0f, 1.2f, -16.8f, 17f, 6, 0.8f, 11.6f, trim);
                b.Box(0f, 12.8f, -14.8f, 20.4f, 1.8f, 5.6f, trim);
                b.Sign("DEM DEUTSCHEN VOLKE", 0f, 13.2f, -17.7f, 0f, 1f, b.Paint(0x5A4A32), 0.1f);
                b.Gable(0f, 14.6f, -14.8f, 5.6f, 20.4f, 3.6f, trim, stone, 90f);
                for (int face = 0; face < 4; face++)
                {
                    float length = face % 2 == 0 ? 36f : 15f, away = face % 2 == 0 ? 14f : 26f;
                    int current = face;
                    b.At(0f, 0f, 2f, face * 90f, () =>
                    {
                        for (float along = -length / 2f + 2f; along < length / 2f; along += 4f)
                        {
                            if (current == 0 && Math.Abs(along) < 10.6f)
                                continue;
                            b.Slab(along, 1.4f, -away, 1.7f, 3f, 0.08f, pane);
                            b.Slab(along, 6f, -away, 1.9f, 4.6f, 0.08f, pane);
                            b.Arch(along, 10.6f, -away - 0.1f, 1.1f, 1.1f, 0.35f, 0.3f, trim, 0f, 8, false);
                            b.Slab(along + 2f, 5f, -away, 0.6f, 8.4f, 0.4f, trim, true, false);
                        }
                        b.Slab(0f, 4.8f, -away, length, 0.5f, 0.4f, trim, false);
                        b.Slab(0f, 14.2f, -away, length, 0.8f, 0.6f, trim, false);
                    });
                }
                b.Round(0f, 15f, 2f, 24, glass, true, 9.4f, 0f, 9.3f, 2f, 8.6f, 5f, 7f, 8f, 4.4f, 10.4f, 1.6f, 11.4f);
                for (int i = 0; i < 24; i++)
                {
                    float[] shape = { 9.5f, 0f, 9.4f, 2f, 8.7f, 5f, 7.1f, 8f, 4.5f, 10.4f, 1.6f, 11.5f };
                    for (int p = 0; p + 3 < shape.Length; p += 2)
                        b.Beam(new V3(CityMath.Sin(i * 15f) * shape[p], 15f + shape[p + 1], 2f + CityMath.Cos(i * 15f) * shape[p]), new V3(CityMath.Sin(i * 15f) * shape[p + 2], 15f + shape[p + 3], 2f + CityMath.Cos(i * 15f) * shape[p + 2]), 0.16f, 0.16f, steel, false);
                }
                for (int i = 0; i < 40; i++)
                {
                    float a = i * 27f, c = a + 27f, up = i * 0.21f, r = 9.6f - up * up * 0.036f - up * 0.06f;
                    b.Beam(new V3(CityMath.Sin(a) * r, 15.4f + up, 2f + CityMath.Cos(a) * r), new V3(CityMath.Sin(c) * r, 15.6f + up, 2f + CityMath.Cos(c) * r), 0.14f, 0.3f, steel, false);
                }
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Cylinder(side * 23f, 23.9f, -9.6f, 0.1f, 7f, steel, 5, false);
                    for (int i = 0; i < 3; i++)
                        b.Slab(side * 23f + 1.6f, 29.8f - i * 0.7f, -9.6f, 3f, 0.7f, 0.05f, b.Paint(i == 0 ? 0x26282B : i == 1 ? 0xB8241F : 0xE0B52E));
                }
            });
        }

        private static void Column(CityBuilder b, float x, float z, int stone)
        {
            int gold = b.Paint(0xE0B23C), red = b.Stone(0x9C6A58), pale = b.Paint(0xD9CDB2);
            b.RoundPlaza(x, z, 27f, b.Asphalt);
            b.OnGround(x, z, 0f, () =>
            {
                b.Round(0f, -0.5f, 0f, 24, stone, true, 11f, 0f, 11f, 1f, 10f, 1f, 10f, 1.5f);
                b.Box(0f, 1f, 0f, 10.6f, 6f, 10.6f, red);
                b.Box(0f, 7f, 0f, 11.6f, 0.8f, 11.6f, pale);
                b.Cylinder(0f, 7.8f, 0f, 4f, 4f, red, 16);
                b.Columns(0f, 7.8f, -4.9f, 7f, 5, 0.3f, 4f, pale);
                for (int i = 0; i < 16; i++)
                    b.Cylinder(CityMath.Sin(i * 22.5f) * 5f, 7.8f, CityMath.Cos(i * 22.5f) * 5f, 0.3f, 4f, pale, 8, false);
                b.Cylinder(0f, 11.8f, 0f, 5.6f, 0.8f, pale, 20);
                for (int drum = 0; drum < 4; drum++)
                {
                    b.Cylinder(0f, 12.6f + drum * 7f, 0f, 2.6f - drum * 0.16f, 7f, stone, 18);
                    b.Cylinder(0f, 19f + drum * 7f, 0f, 2.9f - drum * 0.16f, 0.6f, gold, 18, false);
                    for (int i = 0; i < 10; i++)
                        b.Cylinder(CityMath.Sin(i * 36f) * (2.6f - drum * 0.16f), 14f + drum * 7f, CityMath.Cos(i * 36f) * (2.6f - drum * 0.16f), 0.14f, 3.6f, gold, 6, false);
                }
                b.Cylinder(0f, 40.6f, 0f, 3.1f, 0.8f, pale, 18);
                b.Cylinder(0f, 41.4f, 0f, 1.3f, 1.4f, pale, 12);
                // Victory, with her wings and a wreath
                b.Taper(0f, 42.8f, 0f, 2f, 1.8f, 4.4f, 1f, 0.8f, gold, -1, 0f, false);
                b.Box(0f, 47.2f, 0f, 1.5f, 1.6f, 0.8f, gold, -1, 0f, false);
                b.Dome(0f, 48.8f, 0f, 0.45f, 0.9f, gold, 8, false);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Beam(new V3(side * 0.3f, 47.4f, 0.4f), new V3(side * 2.9f, 50.4f, 1.6f), 0.2f, 1.9f, gold, false);
                    b.Beam(new V3(side * 2.9f, 50.4f, 1.6f), new V3(side * 2.6f, 47.2f, 2f), 0.2f, 1f, gold, false);
                }
                b.Beam(new V3(-0.7f, 48.4f, 0f), new V3(-1.5f, 50.2f, -0.8f), 0.3f, 0.3f, gold, false);
                b.Beam(new V3(0.7f, 48.2f, 0f), new V3(1.9f, 47.6f, -0.9f), 0.3f, 0.3f, gold, false);
                b.Cylinder(1.9f, 45f, -0.9f, 0.08f, 6f, gold, 5, false);
            });
            b.Reserve(x, z, 22f, 22f);
        }

        /// <summary>
        /// The museum with the long row of columns at the garden
        /// </summary>
        private static void Museum(CityBuilder b, float x, float z, int pale, int slate)
        {
            int wall = b.Plaster(0xDCCFB2), red = b.Paint(0x9C5A48), pane = b.Paint(0x3E4A50);
            b.Landmark(x, z, 0f, 44f, 24f, () =>
            {
                b.Hall(0f, -1f, 2.5f, 43f, 13f, 18f, wall, slate);
                b.Box(0f, -1f, -9f, 43f, 2f, 6f, pale);
                for (int step = 0; step < 2; step++)
                    b.Box(0f, -1f, -12.3f - step * 0.5f, 18f, 1.6f - step * 0.5f, 0.5f, pale);
                b.Columns(0f, 1f, -10.6f, 40f, 16, 0.55f, 9.4f, pale);
                b.Box(0f, 10.4f, -9f, 43f, 1.8f, 6f, pale);
                b.Slab(0f, 1f, -6.5f, 38f, 9f, 0.06f, red);
                for (float along = -20f; along <= 20f; along += 2.6f)
                    b.Box(along, 12.2f, -11.4f, 0.5f, 1.2f, 0.5f, pale, -1, 0f, false);
                b.Box(0f, 12f, 3f, 16f, 3.4f, 13f, wall, slate);
                foreach (float face in new[] { 90f, 180f, 270f })
                {
                    float length = face == 180f ? 40f : 15f, away = face == 180f ? 9f : 21.5f;
                    b.At(0f, 0f, 2.5f, face, () =>
                    {
                        for (float along = -length / 2f + 2f; along < length / 2f; along += 4f)
                            foreach (float row in new[] { 1f, 6.6f })
                                b.Slab(along, row, -away, 1.5f, 3.4f, 0.08f, pane);
                    });
                }
            });
        }

        /// <summary>
        /// The palace of the kings that was built again, with a yard inside
        /// </summary>
        private static void Palace(CityBuilder b, float x, float z, int pale)
        {
            int wall = b.Plaster(0xE3CE9A), pane = b.Paint(0x3E4A50), copper = b.Paint(0x6FA08E);
            b.Landmark(x, z, 0f, 48f, 34f, () =>
            {
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Hall(0f, -1f, side * 12f, 48f, 15f, 10f, wall);
                    b.Hall(side * 19f, -1f, 0f, 10f, 15f, 14f, wall);
                }
                for (int face = 0; face < 4; face++)
                {
                    float length = face % 2 == 0 ? 46f : 32f, away = face % 2 == 0 ? 17f : 24f;
                    b.At(0f, 0f, 0f, face * 90f, () =>
                    {
                        for (float along = -length / 2f + 1.5f; along < length / 2f; along += 3.3f)
                        {
                            foreach (float row in new[] { 1f, 5.4f, 9.8f })
                            {
                                b.Slab(along, row, -away, 1.3f, 2.7f, 0.08f, pane);
                                b.Slab(along, row + 2.8f, -away, 2f, 0.35f, 0.4f, pale);
                            }
                            b.Slab(along + 1.65f, 0f, -away, 0.4f, 13.6f, 0.2f, pale, true, false);
                        }
                        b.Slab(0f, 13.4f, -away, length + 1f, 0.9f, 0.7f, pale, false);
                        for (float along = -length / 2f; along <= length / 2f; along += 3.3f)
                            b.Box(along, 14f, -away + 0.4f, 0.4f, 1.3f, 0.4f, pale, -1, 0f, false);
                    });
                }
                b.Round(-19f, 14f, 0f, 12, pale, true, 4.6f, 0f, 4.6f, 4f, 4f, 4f, 4f, 7f);
                b.Dome(-19f, 21f, 0f, 4.2f, 5f, copper, 12);
                b.Cylinder(-19f, 26f, 0f, 0.9f, 2f, pale, 8, false);
                b.Dome(-19f, 28f, 0f, 1f, 1.2f, copper, 8, false);
            });
        }

        private static void TwinChurch(CityBuilder b, float x, float z, float yaw, int pale, int copper)
        {
            int wall = b.Plaster(0xDDD2B8), gold = b.Paint(0xE0B23C), pane = b.Paint(0x3E4A50);
            b.Landmark(x, z, yaw, 22f, 20f, () =>
            {
                b.Hall(0f, -1f, 0f, 15f, 13f, 15f, wall);
                for (int face = 0; face < 4; face++)
                {
                    b.At(0f, 0f, 0f, face * 90f, () =>
                    {
                        b.Box(0f, -1f, -8.6f, 11f, 1.3f, 3f, pale);
                        b.Columns(0f, 0.3f, -9.3f, 9f, 6, 0.42f, 8.7f, pale);
                        b.Box(0f, 9f, -8.6f, 10.6f, 1f, 2.6f, pale);
                        b.Gable(0f, 10f, -8.6f, 2.6f, 10.6f, 2f, pale, pale, 90f);
                        b.Slab(0f, 0.7f, -7.5f, 2f, 4f, 0.08f, pane);
                    });
                }
                b.Cylinder(0f, 12f, 0f, 5.2f, 12f, wall, 18);
                for (int i = 0; i < 14; i++)
                {
                    float a = i * 360f / 14f;
                    b.Cylinder(CityMath.Sin(a) * 6.3f, 13f, CityMath.Cos(a) * 6.3f, 0.38f, 7.4f, pale, 8, false);
                    b.Box(CityMath.Sin(a) * 5.2f, 21.6f, CityMath.Cos(a) * 5.2f, 0.9f, 1.9f, 0.16f, pane, -1, a, false);
                }
                b.Cylinder(0f, 12f, 0f, 6.9f, 1f, pale, 18);
                b.Cylinder(0f, 20.4f, 0f, 6.9f, 0.9f, pale, 18, false);
                b.Cylinder(0f, 24f, 0f, 5.6f, 0.7f, pale, 18, false);
                b.Dome(0f, 24.7f, 0f, 5.3f, 7.6f, copper, 18);
                b.Cylinder(0f, 32f, 0f, 1f, 2.4f, pale, 8, false);
                b.Dome(0f, 34.4f, 0f, 1.1f, 1.3f, copper, 8, false);
                b.Taper(0f, 35.6f, 0f, 0.7f, 0.5f, 2.4f, 0.3f, 0.3f, gold, -1, 0f, false);
            });
        }

        private static void PotsdamerTowers(CityBuilder b, int slate)
        {
            // The slim tower of brick with its steps, the curved one of glass, and the tent between them
            int brick = b.Windows(0x8E4F3C), trim = b.Paint(0xB59A84), glass = b.Glass(0x6F96A6), steel = b.Paint(0xC3CCCF), white = b.Paint(0xE9ECEC);
            b.Landmark(-128f, -230f, 0f, 24f, 24f, () =>
            {
                b.Hall(0f, -1f, 0f, 22f, 44f, 22f, brick);
                b.Hall(0f, 43f, 0f, 18f, 20f, 18f, brick);
                b.Hall(0f, 63f, 0f, 12f, 15f, 12f, brick);
                foreach (float corner in new[] { -8f, 8f })
                    foreach (float end in new[] { -8f, 8f })
                        b.Box(corner, 63f, end, 1.4f, 4f, 1.4f, trim, -1, 0f, false);
                for (int side = 0; side < 4; side++)
                {
                    b.At(0f, 0f, 0f, side * 90f, () =>
                    {
                        b.Slab(0f, 42.6f, -11f, 22.6f, 0.9f, 0.3f, trim, false);
                        b.Slab(0f, 62.6f, -9f, 18.6f, 0.9f, 0.3f, trim, false);
                        b.Slab(0f, 77.6f, -6f, 12.6f, 0.9f, 0.3f, trim, false);
                    });
                }
            });
            b.Landmark(-136f, -164f, 0f, 30f, 20f, () =>
            {
                b.Hall(0f, -1f, 0f, 24f, 80f, 16f, glass);
                foreach (float side in new[] { -1f, 1f })
                {
                    // Round at the ends. Only the outside is solid, as people can go into the middle.
                    for (int i = 0; i < 8; i++)
                    {
                        V3 On(int k, float y) => new V3(side * (12f + 8f * CityMath.Sin(k * 22.5f)), y, -side * 8f * CityMath.Cos(k * 22.5f));
                        b.Panel(On(i, -1f), On(i, 79f), On(i + 1, 79f), On(i + 1, -1f), glass);
                        b.Panel(On(i, 79f), new V3(side * 12f, 79f, 0f), new V3(side * 12f, 79f, 0f), On(i + 1, 79f), steel);
                    }
                    b.Solid(side * 14f, -1f, 0f, 3.6f, 80f, 15f);
                    b.Solid(side * 17f, -1f, 0f, 3f, 80f, 11f);
                }
                foreach (float level in new[] { 20f, 40f, 60f, 78.5f })
                    foreach (float face in new[] { 0f, 180f })
                        b.At(0f, 0f, 0f, face, () => b.Slab(0f, level, -8f, 24f, 0.5f, 0.3f, steel, false));
            });
            b.Landmark(-170f, -240f, 0f, 40f, 34f, () =>
            {
                // A forum with glass houses around a yard, under a roof like a tent
                foreach (float side in new[] { -1f, 1f })
                    b.Hall(side * 16f, -1f, 0f, 8f, 20f, 32f, glass);
                b.Hall(0f, -1f, 12f, 24f, 20f, 8f, glass);
                const int SIDES = 20;
                for (int i = 0; i < SIDES; i++)
                {
                    float a = 360f * i / SIDES, c = 360f * (i + 1) / SIDES;
                    V3 In(float t) => new V3(CityMath.Sin(t) * 2f, 37f, CityMath.Cos(t) * 2f);
                    V3 Out(float t) => new V3(CityMath.Sin(t) * 20f, 22f + (i % 2 == 0 == (t == a) ? 2f : 0f), CityMath.Cos(t) * 17f);
                    b.Panel(Out(a), Out(c), In(c), In(a), white);
                    b.Panel(In(a), In(c), Out(c), Out(a), steel);
                    b.Beam(Out(a), In(a), 0.2f, 0.2f, steel, false);
                    if (i % 4 == 0)
                        b.Beam(Out(a), new V3(Out(a).X * 0.86f, 18f, Out(a).Z * 0.86f), 0.4f, 0.4f, steel, false);
                }
                b.Cylinder(0f, 24f, 0f, 0.5f, 16f, steel, 8, false);
            });
            // The first traffic light of Europe stands on the square.
            b.OnGround(-78f, -214f, 0f, () =>
            {
                int green = b.Paint(0x3E5A4A), dark = b.Paint(0x2B2E31);
                for (int i = 0; i < 5; i++)
                    b.Cylinder(CityMath.Sin(i * 72f) * 1.1f, 0f, CityMath.Cos(i * 72f) * 1.1f, 0.14f, 5.4f, green, 6);
                b.Cylinder(0f, 5f, 0f, 1.6f, 2.6f, green, 5);
                for (int i = 0; i < 5; i++)
                {
                    b.At(0f, 0f, 0f, i * 72f + 36f, () =>
                    {
                        b.Disc(0f, 9f, -1.02f, 0.7f, b.Paint(0xF0EADC), 14);
                        b.Box(0f, 7.6f, 0f, 1.3f, 2.3f, 2f, dark, -1, 0f, false);
                    });
                }
                b.Dome(0f, 9.9f, 0f, 1.3f, 1.2f, green, 5, false);
            });
            b.Reserve(-78f, -214f, 4f, 4f);
        }

        private static void Checkpoint(CityBuilder b)
        {
            int white = b.Paint(0xE9E6DC), pane = b.Paint(0x3E4A50), dark = b.Paint(0x2B2E31);
            // The hut stands in the middle of the street, and cars fit past it on both sides.
            b.OnGround(24f, -222f, 0f, () =>
            {
                b.Box(0f, 0f, 0f, 2.6f, 3f, 5f, white, b.Paint(0x8E8F8A));
                b.Box(0f, 3f, 0f, 3.2f, 0.25f, 5.8f, dark);
                for (int side = 0; side < 4; side++)
                {
                    float away = side % 2 == 0 ? 2.5f : 1.3f;
                    b.At(0f, 0f, 0f, side * 90f, () => b.Slab(0f, 1.2f, -away, side % 2 == 0 ? 1.8f : 3.6f, 1.2f, 0.06f, pane));
                }
                b.Sign("US ARMY CHECKPOINT", 0f, 3.3f, -2.6f, 0f, 0.5f, dark, 0.1f);
                b.Sandbags(0f, -5f, 0f, 3f);
            });
            b.OnGround(33.6f, -232f, 0f, () =>
            {
                b.Cylinder(0f, 0f, 0f, 0.12f, 5.6f, dark, 6);
                b.Box(0f, 3.2f, 0f, 3.4f, 2.2f, 0.16f, white);
                b.Sign("YOU ARE LEAVING", 0f, 4.5f, -0.12f, 0f, 0.32f, dark, 0.05f);
                b.Sign("THE AMERICAN", 0f, 4f, -0.12f, 0f, 0.32f, dark, 0.05f);
                b.Sign("SECTOR", 0f, 3.5f, -0.12f, 0f, 0.32f, dark, 0.05f);
            });
            b.Reserve(24f, -222f, 4f, 7f);
        }

        /// <summary>
        /// A piece of the wall with its paintings. There are gaps to go through.
        /// </summary>
        private static void Wall(CityBuilder b)
        {
            int concrete = b.Concrete(0xBDB9AE), pipe = b.Concrete(0xCFCBC0);
            int[] colors = { b.Paint(0xD8432F), b.Paint(0xE9B52E), b.Paint(0x2F7FB5), b.Paint(0x3F9A5C), b.Paint(0x7A4FA0), b.Paint(0xF0EADC), b.Paint(0xE07A3A), b.Paint(0x26282B) };
            for (int i = 0; i < 74; i++)
            {
                float x = 98f + i * 1.5f;
                if (i % 18 > 14 || Math.Abs(x - 210f) < 12f)
                    continue;
                int piece = i;
                b.OnGround(x, -232f, 0f, () =>
                {
                    b.Box(0f, -0.6f, 0f, 1.44f, 4f, 0.35f, concrete);
                    b.Box(0f, -0.3f, 0.6f, 1.44f, 0.4f, 1.2f, concrete);
                    b.Box(0f, 3.3f, 0f, 1.5f, 0.42f, 0.55f, pipe);
                    foreach (float face in new[] { 0f, 180f })
                    {
                        b.At(0f, 0f, 0f, face, () =>
                        {
                            int first = colors[(piece / 3 + (face > 0f ? 3 : 0)) % colors.Length], second = colors[(piece * 5 / 3 + 2) % colors.Length];
                            b.Slab(0f, 0.3f, -0.18f, 1.42f, 2.8f, 0.02f, first, false, false);
                            b.Disc(piece % 3 == 0 ? 0.2f : -0.2f, 1.1f + piece % 4 * 0.45f, -0.22f, 0.55f, second, 10);
                            b.Beam(new V3(-0.6f, 0.5f + piece % 5 * 0.3f, -0.21f), new V3(0.6f, 0.9f + piece % 7 * 0.25f, -0.21f), 0.22f, 0.02f, colors[(piece + 5) % colors.Length], false);
                        });
                    }
                });
                b.Reserve(x, -232f, 1.5f, 3f);
            }
        }

        /// <summary>
        /// Two long roofs of glass that cross each other, with trains under the upper one
        /// </summary>
        private static void CentralStation(CityBuilder b, float x, float z)
        {
            int glass = b.Glass(0xA3C0C8), steel = b.Paint(0x9AA6AA), deck = b.Concrete(0xB9B4A7), red = b.Paint(0xC0392B), pale = b.Paint(0xE6E4DC), dark = b.Paint(0x2F363A);
            b.Landmark(x, z, 0f, 104f, 54f, () =>
            {
                // The tracks lie on a bridge, above the hall.
                b.Box(0f, 7f, 0f, 104f, 1f, 26f, deck);
                for (float along = -48f; along <= 48f; along += 12f)
                    foreach (float side in new[] { -10.5f, 0f, 10.5f })
                        if (Math.Abs(along) > 2f || side != 0f)
                            b.Cylinder(along, -1f, side, 0.8f, 8f, deck, 10);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Box(side * 40f, -1f, 0f, 1f, 9f, 26f, pale);
                    b.Box(0f, 8f, side * 12.8f, 104f, 1.1f, 0.3f, steel);
                    // Stairs up to the platforms
                    b.Beam(new V3(side * 32f, 0f, -7f), new V3(side * 18f, 8f, -7f), 4f, 0.5f, deck);
                    foreach (float track in new[] { -3.2f, 3.2f })
                        b.Box(0f, 8f, side * 6f + track * 0.14f, 104f, 0.16f, 0.15f, dark, -1, 0f, false);
                    b.Hall(side * 31f, -1f, 20f, 30f, 22f, 12f, glass);
                }
                // The upper roof along the tracks
                const int PARTS = 9;
                for (int i = 0; i < PARTS; i++)
                {
                    float a = -90f + 180f * i / PARTS, c = -90f + 180f * (i + 1) / PARTS;
                    V3 On(float t, float at, float more) => new V3(at, 9f + CityMath.Cos(t) * (11f + more), CityMath.Sin(t) * (13f + more));
                    b.Panel(On(a, -50f, 0f), On(c, -50f, 0f), On(c, 50f, 0f), On(a, 50f, 0f), glass);
                    b.Panel(On(a, 50f, 0f), On(c, 50f, 0f), On(c, -50f, 0f), On(a, -50f, 0f), glass);
                    for (float along = -50f; along <= 50f; along += 10f)
                        b.Beam(On(a, along, 0.1f), On(c, along, 0.1f), 0.3f, 0.3f, steel, false);
                }
                // The high hall across it, open at both ends
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Box(side * 11f, 21f, 0f, 0.4f, 5f, 52f, steel, -1, 0f, false);
                    foreach (float end in new[] { -25f, 25f })
                        b.Box(side * 11f, -1f, end, 1f, 24f, 1f, steel);
                }
                for (int i = 0; i < 6; i++)
                {
                    float a = -90f + 180f * i / 6f, c = -90f + 180f * (i + 1) / 6f;
                    V3 On(float t, float at) => new V3(CityMath.Sin(t) * 11f, 25f + CityMath.Cos(t) * 5f, at);
                    b.Panel(On(a, 26f), On(c, 26f), On(c, -26f), On(a, -26f), glass);
                    b.Panel(On(a, -26f), On(c, -26f), On(c, 26f), On(a, 26f), glass);
                    for (float along = -26f; along <= 26f; along += 13f)
                        b.Beam(On(a, along), On(c, along), 0.4f, 0.4f, steel, false);
                }
                b.Sign("HAUPTBAHNHOF", 0f, 21.6f, -26.2f, 0f, 1.6f, red, 0.3f);
                // A train that waits
                for (int car = -1; car <= 1; car++)
                {
                    b.Box(car * 21f, 8.9f, 6f, 20f, 3.2f, 3f, pale);
                    b.Box(car * 21f, 9.1f, 6f, 20.06f, 0.5f, 3.06f, red, -1, 0f, false);
                    b.Box(car * 21f, 10.3f, 6f, 18f, 1f, 3.08f, dark, -1, 0f, false);
                    b.Box(car * 21f, 8.2f, 6f, 15f, 0.8f, 2f, dark);
                }
            });
        }

        private static void TelevisionTower(CityBuilder b, float x, float z)
        {
            int shaft = b.Concrete(0xC6C4BC), steel = b.Glass(0xB6C3C8), pane = b.Paint(0x36424A), red = b.Paint(0xC0392B), white = b.Paint(0xECEAE2);
            b.Landmark(x, z, 0f, 32f, 30f, () =>
            {
                b.Round(0f, -1f, 0f, 20, shaft, true, 8f, 0f, 5f, 8f, 3.6f, 20f, 3f, 60f, 2.5f, 84f);
                // The pavilion with its folded roofs
                for (int i = 0; i < 6; i++)
                {
                    b.At(0f, 0f, 0f, i * 60f, () =>
                    {
                        b.Box(0f, -1f, -11f, 6f, 5f, 5f, steel);
                        b.Panel(new V3(-5f, 3.6f, -7f), new V3(0f, 7.6f, -7f), new V3(0f, 5f, -15.5f), new V3(-5f, 3.6f, -14f), white);
                        b.Panel(new V3(0f, 7.6f, -7f), new V3(5f, 3.6f, -7f), new V3(5f, 3.6f, -14f), new V3(0f, 5f, -15.5f), white);
                        b.Panel(new V3(-5f, 3.6f, -14f), new V3(0f, 5f, -15.5f), new V3(0f, 7.6f, -7f), new V3(-5f, 3.6f, -7f), white);
                        b.Panel(new V3(0f, 5f, -15.5f), new V3(5f, 3.6f, -14f), new V3(5f, 3.6f, -7f), new V3(0f, 7.6f, -7f), white);
                    });
                }
                b.Round(0f, 81f, 0f, 24, steel, true, 2.6f, 0f, 6f, 1.8f, 7.8f, 4.6f, 8.4f, 8f, 7.8f, 11.4f, 6f, 14.2f, 2.6f, 16f);
                b.Round(0f, 87.6f, 0f, 24, pane, false, 8.36f, 0f, 8.5f, 0.3f, 8.5f, 1.3f, 8.36f, 1.5f);
                b.Round(0f, 90.2f, 0f, 24, pane, false, 8.3f, 0f, 8.4f, 0.2f, 8.2f, 1.2f, 8f, 1.3f);
                for (int part = 0; part < 5; part++)
                    b.Cylinder(0f, 97f + part * 7f, 0f, 1.2f - part * 0.2f, 7f, part % 2 == 0 ? white : red, 10, false);
            });
        }

        /// <summary>
        /// The red town hall
        /// </summary>
        private static void TownHall(CityBuilder b, float x, float z)
        {
            int brick = b.Brick(0xA04A36, 0xB98A72), trim = b.Paint(0xC78E74), pane = b.Paint(0x35302C), slate = b.Paint(0x50565C);
            b.Landmark(x, z, 180f, 46f, 24f, () =>
            {
                b.Hall(0f, -1f, 1f, 45f, 15f, 20f, brick, slate);
                b.Box(0f, -1f, -7f, 9f, 32f, 9f, brick);
                b.Box(0f, 31f, -7f, 10f, 1f, 10f, trim);
                b.Box(0f, 32f, -7f, 6.6f, 9f, 6.6f, brick);
                b.Box(0f, 41f, -7f, 7.4f, 0.8f, 7.4f, trim);
                b.Cylinder(0f, 41.8f, -7f, 0.12f, 8f, slate, 5, false);
                for (int side = 0; side < 4; side++)
                {
                    b.At(0f, 0f, -7f, side * 90f, () =>
                    {
                        b.Disc(0f, 27.4f, -4.56f, 2f, b.Paint(0xF0EADC), 18);
                        b.Beam(new V3(0f, 27.4f, -4.6f), new V3(0.3f, 29f, -4.6f), 0.18f, 0.05f, pane, false);
                        b.Beam(new V3(0f, 27.4f, -4.6f), new V3(-1f, 27f, -4.6f), 0.22f, 0.05f, pane, false);
                        foreach (float corner in new[] { -1f, 1f })
                        {
                            b.Box(corner * 4.4f, 14f, -4.4f, 1f, 18f, 1f, trim, -1, 0f, false);
                            b.Slab(corner * 1.4f, 33.4f, -3.3f, 1.2f, 5f, 0.08f, pane);
                        }
                    });
                    float length = side % 2 == 0 ? 45f : 20f, away = side % 2 == 0 ? 10f : 22.5f;
                    bool isFront = side == 0;
                    b.At(0f, 0f, 1f, side * 90f, () =>
                    {
                        for (float along = -length / 2f + 2f; along < length / 2f; along += 3.7f)
                        {
                            if (isFront && Math.Abs(along) < 5.4f)
                                continue;
                            b.Slab(along, 1f, -away, 1.5f, 2.4f, 0.08f, pane);
                            b.Slab(along, 5f, -away, 1.7f, 4.2f, 0.08f, pane);
                            b.Arch(along, 9.2f, -away - 0.1f, 1f, 1f, 0.3f, 0.3f, trim, 0f, 8, false);
                            b.Slab(along, 11.2f, -away, 1f, 1.4f, 0.08f, pane);
                        }
                        b.Slab(0f, 4.2f, -away, length, 0.4f, 0.3f, trim, false);
                        b.Slab(0f, 13.4f, -away, length, 0.7f, 0.5f, trim, false);
                    });
                }
            });
        }

        private static void WorldClock(CityBuilder b, float x, float z)
        {
            int steel = b.Paint(0x8E9AA0), dark = b.Paint(0x35404A), bright = b.Paint(0xD9D3C4);
            b.OnGround(x, z, 0f, () =>
            {
                b.Cylinder(0f, 0f, 0f, 0.7f, 3.6f, dark, 10);
                b.Cylinder(0f, 3.4f, 0f, 3.2f, 2.2f, steel, 24);
                for (int i = 0; i < 24; i++)
                    b.Box(CityMath.Sin(i * 15f) * 3.2f, 3.7f, CityMath.Cos(i * 15f) * 3.2f, 0.66f, 1.6f, 0.1f, i % 3 == 0 ? bright : dark, -1, i * 15f, false);
                foreach (float lean in new[] { 0f, 50f, 110f })
                    for (int i = 0; i < 20; i++)
                        b.Beam(Ring(lean, i * 18f), Ring(lean, i * 18f + 18f), 0.1f, 0.1f, steel, false);
                V3 Ring(float lean, float a) => new V3(CityMath.Sin(a) * 2.2f * CityMath.Cos(lean), 8f + CityMath.Cos(a) * 2.2f, CityMath.Sin(a) * 2.2f * CityMath.Sin(lean));
                b.Cylinder(0f, 5.6f, 0f, 0.1f, 4.6f, steel, 5, false);
                b.Dome(0f, 7.6f, 0f, 0.6f, 0.8f, bright, 10, false);
            });
            b.Reserve(x, z, 8f, 8f);
        }

        /// <summary>
        /// The bridge of red brick with two towers and a railway above the walkway
        /// </summary>
        private static void Oberbaum(CityBuilder b, CityRiver spree, int slate)
        {
            float t = spree.Closest(300f, -152f);
            V3 from = spree.Beside(t, HALF + 9f), to = spree.Beside(t, -HALF - 9f), middle = V3.Lerp(from, to, 0.5f);
            float yaw = CityBuilder.Direction(from.X, from.Z, to.X, to.Z), length = (to - from).Length;
            int brick = b.Brick(0x9C4A36, 0xB98A72), trim = b.Paint(0xC78E74), yellow = b.Paint(0xE0B52E), dark = b.Paint(0x35302C);
            b.Bridge(from.X, from.Z, to.X, to.Z, 13f, 1.6f, b.Concrete(0xB9B4A7), brick, 1f, true, CityBridge.Arches);
            b.At(middle.X, 0f, middle.Z, yaw, () =>
            {
                // The railway stands on arches at one side.
                for (float along = -length / 2f + 3f; along < length / 2f - 2f; along += 6f)
                {
                    b.Box(8.6f, -6f, along, 3.4f, 15f, 1.3f, brick);
                    b.At(8.6f, 0f, along + 3f, 90f, () => b.Arch(0f, 9f, 0f, 2.4f, 2.2f, 0.6f, 3.2f, trim, 0f, 8, false));
                }
                b.Box(8.6f, 11.4f, 0f, 4.4f, 1.1f, length + 6f, brick);
                foreach (float edge in new[] { 6.5f, 10.7f })
                    b.Box(edge, 12.5f, 0f, 0.3f, 0.9f, length + 6f, trim);
                foreach (float car in new[] { -7f, 7f })
                {
                    b.Box(8.6f, 12.9f, car, 2.5f, 2.9f, 13f, yellow);
                    b.Box(8.6f, 14.1f, car, 2.58f, 1f, 11.6f, dark, -1, 0f, false);
                }
                foreach (float end in new[] { -1f, 1f })
                {
                    b.Box(8.6f, -6f, end * 9f + end * 4f, 5.4f, 28f, 5.4f, brick);
                    b.Box(8.6f, 22f, end * 13f, 6.2f, 0.9f, 6.2f, trim);
                    foreach (float side in new[] { -2.4f, 2.4f })
                        foreach (float other in new[] { -2.4f, 2.4f })
                            b.Taper(8.6f + side, 22.9f, end * 13f + other, 1f, 1f, 3.4f, 0.1f, 0.1f, trim, -1, 0f, false);
                    b.Taper(8.6f, 22.9f, end * 13f, 4.6f, 4.6f, 9f, 0.1f, 0.1f, slate);
                }
            });
        }
    }
}

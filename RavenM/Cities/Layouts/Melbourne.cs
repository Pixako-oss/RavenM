using System;
using static RavenM.Cities.Layouts.Shared;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Melbourne: the grid with its trams north of the Yarra, the yellow station with its dome, the sharp walls of Federation Square, the
    /// large cricket ground, the shrine on its long lawn, and the beach of St Kilda with the laughing face of Luna Park.
    /// </summary>
    public static class Melbourne
    {
        private const float HALF = 16f, SWANSTON = 46f, FLINDERS = 66f, EUREKA_X = -62f, EUREKA_Z = -56f, SPIRE_X = 8f, SPIRE_Z = -56f, SHRINE_X = 140f, SHRINE_Z = -146f, CRICKET_X = 288f, CRICKET_Z = 92f, LUNA_X = 2f, LUNA_Z = -204f, CARLTON_X = 170f, CARLTON_Z = 236f, MARKET_X = -205f, MARKET_Z = 232f, WHEEL_X = -306f, WHEEL_Z = 108f, BOWL_X = 176f, BOWL_Z = -58f;
        private static readonly float[] YARRA = { -400f, -24f, -300f, -10f, -200f, -1f, -60f, 2f, 60f, 0f, 200f, -2f, 290f, 6f, 400f, 30f };

        // Positive on land. The bay is in the south.
        private static float Shore(float x, float z) => z + 276f + 6f * CityMath.Sin(x * 1.3f);

        public static CityMap Build()
        {
            var b = new CityBuilder("melbourne", "Melbourne", 1835);
            b.Grows(CityTree.Round, CityTree.Plane, CityTree.Eucalyptus, CityTree.Plane);
            b.Grows(CityTree.Poplar, CityTree.Poplar, CityTree.Cypress);
            b.Meadow = new CityMeadow { Height = 0.32f, Flowers = new[] { 0xF2EFE2, 0xE9CF4F, 0xB57AC4 }, Blooming = 0.08f };
            int stone = b.Stone(0x6E6A66), paving = b.Paving(0x8C8A86), asphalt = b.Asphalt, grass = b.Grass(0x6FA048, 0x5A883A), sand = b.Sand(0xE3CD9A, 0xD3BB86), bed = b.Dirt(0x6E6450, 0x5A5240), blue = b.Cobbles(0x6E7072), tiles = b.Paving(0xC99A72), gravel = b.Dirt(0xD0B88A, 0xBCA478), white = b.Paint(0xF4F1E8), deck = b.Concrete(0xB5AFA2), iron = b.Paint(0x3A5A50);
            var river = new CityRiver(YARRA, 3);
            b.Landscape((x, z) =>
            {
                float land = 5f + CityMath.Fractal(x / 90f, z / 90f, 5, 2) * 0.5f + Hill(x, z, SHRINE_X, SHRINE_Z, 26f, 60f, 3.4f);
                land = CityMath.Lerp(-6f, land, CityBuilder.Bank(river, x, z, HALF));
                return CityMath.Lerp(-10f, land, CityMath.Smooth(-46f, 26f, Shore(x, z)));
            }, paving);
            bool InDomain(float x, float z) => x > 62f && x < 220f && z > -190f && z < -24f;
            bool InCarlton(float x, float z) => In(x, z, CARLTON_X, 262f, 33f, 54f);
            bool InSquare(float x, float z) => x > 58f && x < 126f && z > 22f && z < 57f;
            bool InCricket(float x, float z) => x > 218f && z > 24f && z < 142f;
            b.Cover(grass, (x, z, h) => InDomain(x, z) || InCarlton(x, z) || InCricket(x, z) || In(x, z, 88f, 217f, 30f, 8f) || river.Distance(x, z) < HALF + 9f && (x < -290f || x > 226f) || Shore(x, z) < 34f);
            b.Cover(gravel, (x, z, h) => InDomain(x, z) && (Math.Abs(x - SHRINE_X) < 5f && z < -84f || Away(x, z, SHRINE_X, SHRINE_Z) < 27f) || InCarlton(x, z) && (Math.Abs(x - CARLTON_X) < 4f || z > 262f && z < 284f));
            b.Cover(tiles, (x, z, h) => InSquare(x, z));
            b.Cover(sand, (x, z, h) => Shore(x, z) < 25f);
            b.Cover(bed, (x, z, h) => h < 0.4f && z > -200f || h < -2f);
            b.NoHouses = (x, z) => river.Distance(x, z) < HALF + 9f || Shore(x, z) < 34f || InDomain(x, z) || InCarlton(x, z) || InCricket(x, z) || InSquare(x, z) || In(x, z, -18f, 42f, 48f, 15f) || In(x, z, EUREKA_X, EUREKA_Z, 19f, 19f) || In(x, z, SPIRE_X, SPIRE_Z, 26f, 24f) || In(x, z, LUNA_X, LUNA_Z, 39f, 31f) || In(x, z, 88f, 232f, 35f, 24f) || In(x, z, MARKET_X, MARKET_Z, 46f, 25f) || In(x, z, 244f, 200f, 24f, 32f) || Away(x, z, WHEEL_X, WHEEL_Z) < 34f || In(x, z, 76f, 103f, 20f, 32f) || In(x, z, 0f, 170f, 15f, 15f) || In(x, z, -95f, 104f, 16f, 16f) || In(x, z, -232f, 104f, 22f, 32f);

            string[] signs = { "COFFEE", "FOOTY", "FISH CHIPS", "TRAM", "PUB", "MILK BAR", "LANEWAY", "BOOKS", "PIES", "HOTEL", "BREWERY", "RECORDS" };
            int[] shops = { b.Shops(0x3A4450, 0xE9B93A), b.Shops(0x2F4A3E, 0xF0EBDF), b.Shops(0x5A3A34, 0xC9302E), b.Shops(0x35506A, 0xE9742E) };
            int[] slate = { b.RoofTiles(0x5A6068), b.Corrugated(0x8A949A), b.Corrugated(0x9A4A3A) };
            int[] flat = { b.Concrete(0xADA89E), b.Concrete(0x9A968C) };
            var old = new CityStyle
            {
                Walls = new[] { b.Haussmann(0xD9C7A0), b.Brick(0x9A5140, 0xD3C3A8), b.Haussmann(0xC9B48C), b.Brick(0xB08A5E, 0xD9CDB4), b.Plaster(0xE6DCC6) }, Shops = shops, Signs = signs, Roofs = flat, Trim = b.Paint(0xE9E0CC), Accents = new[] { iron, b.Paint(0x6A3A34) }, Inside = b.Plaster(0xEFE8D8),
                Window = CityWindow.Sills, MinFloors = 3, MaxFloors = 6, MinWidth = 12f, MaxWidth = 18f, Sidewalk = 4.6f, Behind = 0.6f, Alleys = 0.1f, Coolers = 0.2f, Banners = 0.4f, Tables = 0.6f,
            };
            var modern = new CityStyle
            {
                Walls = new[] { b.Glass(0x5F8A9C, 0xD9DAD4), b.Glass(0x46687A, 0xC4CACB), b.Windows(0xD9D3C4), b.Glass(0x8AA8AE, 0xE6E6E0) }, Shops = shops, Signs = signs, Roofs = flat, Trim = white, Accents = new[] { b.Paint(0x5A6A74) }, Inside = b.Plaster(0xEFEAE0),
                Window = CityWindow.Lines, MinFloors = 9, MaxFloors = 19, MinWidth = 17f, MaxWidth = 23f, Sidewalk = 5f, Behind = 0.5f, Alleys = 0.14f, Others = new[] { old }, Mix = 0.55f,
            };
            var terrace = new CityStyle
            {
                Walls = new[] { b.Brick(0xA65C46, 0xD3BFA4), b.Plaster(0xEFE6D4), b.Plaster(0xD9CBB0), b.Brick(0x8A4A3C, 0xCDB79C), b.Plaster(0xC4CCC4) }, Shops = shops, Signs = signs, Roof = CityRoof.Hip, Roofs = slate, Trim = white, Accents = new[] { iron, b.Paint(0x4A5A74) }, Inside = b.Plaster(0xEFE8D8),
                Window = CityWindow.Balconies, MinFloors = 2, MaxFloors = 2, MinWidth = 9f, MaxWidth = 13f, MinDepth = 9f, MaxDepth = 12f, Sidewalk = 4.4f, Behind = 0.8f, Alleys = 0.2f, Tables = 0.3f,
            };
            b.Horizon(b.Grass(0x86A05C, 0x70884C), terrace, 0.03f);
            b.NoDistantHouses = (x, z) => z < -230f;

            CityRoad Way(float width, CityStyle style, params float[] spots) => b.Road(width, style, asphalt, paving, spots);
            CityRoad Lane(float width, CityStyle style, params float[] spots) => b.Road(width, style, blue, -1, spots);
            // The grid
            var flinders = Way(17f, modern, -384f, FLINDERS, -260f, FLINDERS, -150f, FLINDERS, -40f, FLINDERS, SWANSTON, FLINDERS, 130f, FLINDERS, 210f, FLINDERS);
            var collins = Way(17f, modern, -384f, 142f, -260f, 142f, -150f, 142f, -40f, 142f, SWANSTON, 142f, 130f, 142f, 210f, 142f, 290f, 156f, 384f, 158f);
            Way(15f, modern, -384f, 199f, -260f, 199f, -150f, 199f, -40f, 199f, SWANSTON, 199f, 130f, 199f, 210f, 199f);
            Way(15f, old, -384f, 264f, -260f, 264f, -150f, 264f, -40f, 264f, SWANSTON, 264f, 130f, 264f);
            Way(15f, terrace, -384f, 326f, -260f, 326f, -150f, 326f, -40f, 326f, SWANSTON, 326f, 130f, 326f, 210f, 326f, 384f, 326f);
            Way(15f, old, -260f, 27f, -260f, FLINDERS, -260f, 142f, -260f, 264f, -260f, 326f, -260f, 384f);
            Way(15f, modern, -150f, 27f, -150f, FLINDERS, -150f, 142f, -150f, 264f, -150f, 326f, -150f, 384f);
            Way(15f, modern, -40f, FLINDERS, -40f, 142f, -40f, 264f, -40f, 326f, -40f, 384f);
            var swanston = Way(18f, old, SWANSTON, 26f, SWANSTON, FLINDERS, SWANSTON, 142f, SWANSTON, 264f, SWANSTON, 326f, SWANSTON, 384f);
            Way(15f, modern, 130f, FLINDERS, 130f, 142f, 130f, 264f, 130f, 326f, 130f, 384f);
            var spring = Way(16f, old, 210f, 24f, 210f, FLINDERS, 210f, 142f, 210f, 264f, 210f, 326f, 210f, 384f);
            Way(14f, terrace, 290f, 156f, 290f, 242f, 290f, 326f, 290f, 384f);
            Way(14f, terrace, 210f, 242f, 290f, 242f, 384f, 242f);
            // The small lanes
            Lane(6f, old, -95f, FLINDERS, -95f, 84f);
            Lane(6f, old, 3f, FLINDERS, 3f, 142f);
            Lane(6f, old, -205f, 142f, -205f, 199f);
            Lane(6f, old, -95f, 142f, -95f, 199f, -95f, 264f);
            Lane(6f, old, -40f, 104f, SWANSTON, 104f);
            Lane(6f, old, 3f, 199f, 3f, 264f);
            Lane(6f, old, 88f, 142f, 88f, 199f);
            Lane(6f, old, 130f, 104f, 210f, 104f);
            // South of the river
            Way(15f, modern, -384f, -96f, -260f, -92f, -150f, -92f, -50f, -92f, SWANSTON, -92f);
            var kilda = Way(20f, old, SWANSTON, -25f, SWANSTON, -92f, SWANSTON, -168f, SWANSTON, -234f);
            Way(15f, terrace, -260f, -30f, -260f, -92f, -260f, -168f, -260f, -234f);
            Way(15f, old, -150f, -26f, -150f, -92f, -150f, -168f, -150f, -234f);
            Way(14f, terrace, -50f, -92f, -50f, -168f, -50f, -234f);
            Way(14f, terrace, -384f, -168f, -260f, -168f, -150f, -168f, -50f, -168f, SWANSTON, -168f);
            Way(14f, terrace, 210f, -26f, 226f, -60f, 228f, -120f, 228f, -200f, 228f, -234f);
            Way(14f, terrace, SWANSTON, -200f, 130f, -200f, 228f, -200f, 310f, -200f, 384f, -200f);
            Way(14f, terrace, 226f, -60f, 310f, -58f, 384f, -56f);
            Way(13f, terrace, 228f, -130f, 310f, -130f, 384f, -130f);
            Way(13f, terrace, 310f, -58f, 310f, -130f, 310f, -200f, 310f, -236f);
            var beach = Way(16f, null, -384f, -236f, -260f, -234f, -150f, -234f, SWANSTON, -234f, 130f, -234f, 228f, -234f, 310f, -236f, 384f, -236f);
            foreach (float x in new[] { -260f, -150f, SWANSTON, 210f })
                b.BridgeOver(river, x, 0f, HALF, x == SWANSTON ? 18f : 14f, 1.5f, deck, x == SWANSTON ? b.Stone(0x8A7E6C) : iron, x == SWANSTON ? CityBridge.Arches : CityBridge.Plain);
            b.Quays(river, HALF, stone, 0.15f, 0.76f);

            b.BoatRamp(river, -82f, 2f, HALF, 1f, stone);
            b.BoatRamp(river, 110f, -1f, HALF, -1f, stone);
            int planks = b.Planks(0x9A7A58);
            b.CoastRamp(-196f, -252f, -196f, -280f, planks, CityVehicleType.AttackBoat);
            b.CoastRamp(-52f, -252f, -52f, -280f, planks);
            b.CoastRamp(112f, -252f, 112f, -280f, planks, CityVehicleType.AttackBoat);
            b.CoastRamp(296f, -252f, 296f, -280f, planks);

            int pier = b.Point("St Kilda Beach", 84f, -240f, 0, 12f, 18f, 90f);
            int luna = b.Point("Luna Park", LUNA_X, LUNA_Z - 30f, -1, 8f);
            int port = b.Point("Port Melbourne", -204f, -240f, -1, 9f);
            int prahran = b.Point("South Yarra", 268f, -200f, -1, 9f);
            int shrine = b.Point("Shrine of Remembrance", SHRINE_X, SHRINE_Z + 34f, -1, 9f);
            int south = b.Point("South Melbourne", -150f, -130f, -1, 9f);
            int arts = b.Point("Southbank", -24f, -92f, -1, 9f);
            int richmond = b.Point("Cricket Ground", 214f, 92f, -1, 8f);
            int square = b.Point("Federation Square", 70f, 40f, -1, 7f);
            int station = b.Point("Flinders Street", -24f, FLINDERS + 2f, -1, 8f);
            int docks = b.Point("Docklands", -262f, 104f, -1, 9f);
            int library = b.Point("State Library", 88f, 210f, -1, 8f);
            int market = b.Point("Victoria Market", MARKET_X, MARKET_Z - 30f, -1, 8f);
            int carlton = b.Point("Carlton Gardens", CARLTON_X, 276f, 1, 12f, 18f, 90f);
            b.Link(pier, luna, pier, shrine, pier, prahran, luna, port, luna, south, port, south, prahran, shrine, prahran, richmond, shrine, arts, shrine, square, south, arts, south, docks, arts, station, arts, square, richmond, square, richmond, carlton, square, station, square, library, station, library, station, docks, docks, market, market, library, library, carlton);
            b.LinkByWater(port, pier);

            Station(b);
            Federation(b);
            Cathedral(b, 76f, 105f, 0f, 20f, 50f, 14f, b.Brick(0xC4A06A, 0xE3D3B0), b.Stone(0xC9AC78), slate[0], 2, 30f, 15f, b.Stone(0xB59A6C), false, 16f);
            Eureka(b);
            Spire(b, white);
            Shrine(b);
            Bowl(b, CRICKET_X, CRICKET_Z, 0f, 126f, 98f, 17f, b.Paint(0x3E6FA0), b.Paint(0x6A94B8), deck, white, b.Grass(0x62A446, 0x56963E), 16f);
            Cricket(b, white);
            Luna(b, white);
            MusicBowl(b);
            Market(b);
            b.DomeHall(CARLTON_X, CARLTON_Z, 0f, 58f, 24f, 12f, 8f, b.Plaster(0xE9D9B4), b.Plaster(0xF2E8CE), slate[0], 2);
            b.Fountain(CARLTON_X, 213f, 4f, b.Stone(0xC9BFA8));
            b.DomeHall(88f, 236f, 0f, 58f, 24f, 11f, 8.5f, b.Stone(0xC4B696), b.Stone(0xD3C7AA), b.Paint(0x6E8A80));
            b.DomeHall(244f, 200f, 90f, 50f, 28f, 13f, 0f, b.Stone(0xC9BA98), b.Stone(0xD9CDB0), flat[0]);
            b.FerrisWheel(WHEEL_X, WHEEL_Z, 90f, 27f, white, b.Paint(0x3E7FC4));
            b.Skyscraper(0f, 170f, 24f, 24f, 124f, b.Glass(0x46687A, 0xC4CACB), white, 3, 22f);
            b.Skyscraper(-95f, 104f, 26f, 26f, 138f, b.Windows(0xD3CBB8, 0x46606A), white, 2, 18f);
            b.Skyscraper(-230f, 104f, 24f, 24f, 104f, b.Glass(0x8AA8AE, 0xE6E6E0), white, 2);
            // The pier with its white pavilion
            b.Pier(60f, -258f, 60f, -346f, 6f);
            Pavilion(b, 60f, -346f, white);
            for (int i = 0; i < 12; i++)
                BathingBox(b, 150f + i * 5.2f, -254f - 6f * CityMath.Sin((150f + i * 5.2f) * 1.3f) * 0.5f, i);
            foreach (float x in new[] { -330f, -240f, -140f, -40f, 190f, 250f, 330f })
                b.SailBoat(x, -322f - Math.Abs(x) % 23f, 40f + x);
            b.Ship(-200f, -360f, 90f, 74f, 0x2F4A62, true);
            Tram(b, SWANSTON - 3.4f, 170f, 0f);
            Tram(b, SWANSTON + 3.6f, 232f, 180f);
            Tram(b, SWANSTON + 4f, -130f, 180f);
            Tram(b, -95f, 139f, 90f);
            Tram(b, 170f, 145f, 270f);
            Tram(b, 130f, -237f, 90f);

            Army(b, pier, carlton, new[] { south, library }, new[] { prahran, docks, richmond }, new[] { arts, station, luna }, new[] { port, market, library });
            b.VehicleAt(CityVehicleType.TransportHelicopter, 96f, -182f, 0f);
            b.VehicleAt(CityVehicleType.TransportHelicopter, CARLTON_X - 20f, 300f, 180f);
            b.Turret(CityTurretType.AntiTank, SHRINE_X - 24f, SHRINE_Z + 40f, 0f);
            b.Turret(CityTurretType.MachineGun, SHRINE_X + 24f, SHRINE_Z + 40f, 0f);
            b.Turret(CityTurretType.AntiAir, SHRINE_X + 50f, SHRINE_Z + 26f, 0f);
            b.Turret(CityTurretType.AntiAir, CARLTON_X + 22f, 300f, 180f);
            b.Turret(CityTurretType.MachineGun, 66f, 30f, 200f);
            b.Turret(CityTurretType.AntiTank, 20f, -250f, 180f);
            b.Turret(CityTurretType.AntiTank, 236f, 36f, 220f);
            b.Turret(CityTurretType.MachineGun, -290f, 74f, 200f);

            b.Avenue(collins, CityTree.Round, 17f, 3f, 1f);
            b.Avenue(kilda, CityTree.Round, 15f, 3f, 1.1f);
            b.Avenue(swanston, CityTree.Round, 18f, 3f, 0.9f);
            b.Avenue(spring, CityTree.Round, 17f, 3f, 1f);
            b.Avenue(beach, CityTree.Palm, 16f, 3f, 1.1f);
            b.Avenue(flinders, CityTree.Round, 22f, 3f, 0.9f);
            b.Life(grass, CityTree.Round, 0.3f, new[] { 0xF4F2EC, 0xB9BEC2, 0x26282B, 0xC9302E, 0x2F62B0, 0xE9C42E }, b.Planter, b.FoodCart, b.Kiosk, b.Planter);
            // The avenue of poplars that leads to the shrine, and the gardens around it
            for (int i = 0; i < 6; i++)
                foreach (float side in new[] { -11f, 11f })
                    b.Tree(CityTree.Cypress, SHRINE_X + side, -36f - i * 9f, 0.9f);
            foreach (float x in new[] { 90f, 190f })
                b.Scatter(34, x, -130f, 62f, 8f, (px, pz) => b.Tree(b.Random.Pick(CityTree.Plane, CityTree.Eucalyptus, CityTree.Palm), px, pz, 1.15f), (px, pz) => InDomain(px, pz) && Away(px, pz, SHRINE_X, SHRINE_Z) > 40f && Math.Abs(px - SHRINE_X) > 20f && Away(px, pz, 96f, -182f) > 15f && Away(px, pz, BOWL_X, BOWL_Z) > 34f);
            b.Scatter(30, CRICKET_X, CRICKET_Z, 84f, 8f, (x, z) => b.Tree(CityTree.Round, x, z, 1f), (x, z) => InCricket(x, z) && !In(x, z, CRICKET_X, CRICKET_Z, 64f, 52f) && Away(x, z, 214f, 92f) > 12f);
            b.Scatter(24, CARLTON_X, 262f, 60f, 7f, (x, z) => b.Tree(CityTree.Round, x, z, 1f), (x, z) => InCarlton(x, z) && Math.Abs(x - CARLTON_X) > 10f && !In(x, z, CARLTON_X, CARLTON_Z, 33f, 17f) && Away(x, z, CARLTON_X, 276f) > 13f && Away(x, z, CARLTON_X - 20f, 300f) > 14f);

            b.Map.Radius = 326f;
            b.Map.Sky = new CitySky { Sun = 0xFFEED2, SunPitch = 44f, SunYaw = 40f, Sky = 0x6AA8DA, Fog = 0xD9E2E4, FogDensity = 0.0011f };
            b.Map.Eye = new V3(78f, 34f, -36f);
            b.Map.Target = new V3(8f, 20f, 60f);
            return b.Finish();
        }

        /// <summary>
        /// The station: a long yellow front with red stripes, a clock tower, and at the corner the large arch with its clocks under the dome
        /// </summary>
        private static void Station(CityBuilder b)
        {
            int wall = b.Windows(0xE0B860, 0x4A5A5E), plain = b.Plaster(0xE0B860), cream = b.Plaster(0xF0E0B4), red = b.Brick(0xA8583E, 0xD3A888), copper = b.Paint(0x5E9A86), roof = b.Corrugated(0x6E7C80), dark = b.Paint(0x34302C), pane = b.Paint(0x6F98A4), gold = b.Paint(0xE0B23E);
            b.Landmark(-20f, 42f, 180f, 86f, 20f, () =>
            {
                // East is at the left here.
                b.Hall(6f, -1f, 1.5f, 72f, 12f, 15f, wall, roof);
                b.Box(6f, 10.9f, 1.5f, 73f, 0.9f, 16f, cream, roof);
                foreach (float y in new[] { 3.4f, 7.2f })
                    b.Box(6f, y, -6.1f, 72f, 0.35f, 0.3f, red, -1, 0f, false);
                for (int i = 0; i < 9; i++)
                {
                    float x = -26f + i * 8f;
                    b.Box(x, -0.5f, -6.3f, 1f, 12.4f, 0.8f, red);
                    b.Dome(x, 11.9f, -6.3f, 0.7f, 1.2f, copper, 8, false);
                }
                // The awning over the sidewalk
                b.Box(8f, 3.6f, -8.2f, 66f, 0.25f, 3.6f, dark, -1, 0f, false);
                // The clock tower in the west
                b.Box(38f, -1f, 0f, 7f, 24f, 7f, plain);
                b.Box(38f, 23f, 0f, 8f, 0.8f, 8f, cream);
                b.Box(38f, 23.8f, 0f, 5.4f, 4f, 5.4f, red);
                b.Dome(38f, 27.8f, 0f, 3f, 3.6f, copper, 12);
                b.Cylinder(38f, 31.2f, 0f, 0.14f, 3f, gold, 6, false);
                for (int side = 0; side < 4; side++)
                    b.At(38f, 0f, 0f, side * 90f, () => Clock(b, 0f, 19.4f, -3.6f, 2.2f, 3f));
                // The corner with the dome
                b.Hall(-35f, -1f, 0f, 13f, 15f, 18f, plain, roof, 0f, true);
                b.Box(-35f, 13.8f, 0f, 14f, 1f, 19f, cream, roof);
                foreach (float x in new[] { -41.5f, -28.5f })
                    foreach (float z in new[] { -9f, 9f })
                    {
                        b.Box(x, -1f, z, 2.4f, 18f, 2.4f, red);
                        b.Dome(x, 17f, z, 1.4f, 2.2f, copper, 10, false);
                    }
                // The entrance looks to the corner.
                b.At(-35f, 0f, 0f, 0f, () =>
                {
                    foreach (float turn in new[] { 0f, 90f })
                        b.At(0f, 0f, 0f, turn, () =>
                        {
                            float front = turn == 0f ? -9.2f : -6.7f;
                            b.Disc(0f, 9f, front - 0.06f, 3.6f, pane, 22);
                            for (int i = -2; i <= 2; i++)
                                b.Box(i * 1.3f, 9f - (float)Math.Sqrt(12.6f - i * i * 1.69f), front - 0.1f, 0.16f, 2f * (float)Math.Sqrt(12.6f - i * i * 1.69f), 0.12f, cream, -1, 0f, false);
                            b.Box(0f, 8.9f, front - 0.1f, 7f, 0.2f, 0.14f, cream, -1, 0f, false);
                            b.Arch(0f, 9f, front - 0.2f, 4f, 4f, 0.8f, 0.5f, cream, 0f, 14, false);
                            b.Box(0f, 5f, front - 0.3f, 9.4f, 1.3f, 0.6f, red, -1, 0f, false);
                            for (int i = 0; i < 5; i++)
                                Clock(b, -3.6f + i * 1.8f, 5.65f, front - 0.66f, 0.56f, i * 2f + 1f);
                        });
                    b.Cylinder(0f, 14.8f, 0f, 6f, 3.6f, plain, 20);
                    for (int i = 0; i < 10; i++)
                        b.At(0f, 14.8f, 0f, i * 36f, () =>
                        {
                            b.Box(0f, 0.7f, -6.02f, 1.5f, 2.2f, 0.2f, pane, -1, 0f, false);
                            b.Box(0f, 0f, -6f, 0.1f, 0.1f, 0.1f, cream, -1, 0f, false);
                        });
                    b.Cylinder(0f, 18.4f, 0f, 6.6f, 0.7f, cream, 20, false);
                    b.Dome(0f, 19.1f, 0f, 6.1f, 6.4f, copper, 20);
                    b.Cylinder(0f, 25f, 0f, 1.3f, 1.8f, cream, 10, false);
                    b.Dome(0f, 26.8f, 0f, 1.5f, 1.6f, copper, 10, false);
                    b.Cylinder(0f, 28.2f, 0f, 0.1f, 2.6f, gold, 6, false);
                });
            });
        }

        private static void Clock(CityBuilder b, float x, float y, float z, float radius, float hour)
        {
            int dark = b.Paint(0x2E2C2A), face = b.Paint(0xF6F2E4);
            b.Disc(x, y, z, radius, dark, 18);
            b.Disc(x, y, z - 0.05f, radius * 0.86f, face, 18);
            b.Beam(new V3(x, y, z - 0.12f), new V3(x + CityMath.Sin(hour * 30f) * radius * 0.5f, y + CityMath.Cos(hour * 30f) * radius * 0.5f, z - 0.12f), radius * 0.12f, 0.04f, dark, false);
            b.Beam(new V3(x, y, z - 0.12f), new V3(x + 0.01f, y + radius * 0.74f, z - 0.12f), radius * 0.09f, 0.04f, dark, false);
        }

        // Walls of triangles in zinc, glass and sandstone that lean out over the square
        private static void Federation(CityBuilder b)
        {
            int[] colors = { b.Paint(0x8A8E8C), b.Paint(0xA4A39C), b.Paint(0xC29A70), b.Paint(0x5E6E74), b.Paint(0xD0B48C), b.Paint(0x74797A) };
            int glass = b.Glass(0x5F8A9C, 0x8A8E8C), flat = b.Concrete(0x8E8A84), steel = b.Paint(0x6A7074);
            void Shard(float x, float z, float yaw, float width, float depth, float high, float lean)
            {
                b.Landmark(x, z, yaw, width + 1f, depth + 1f, () =>
                {
                    b.Hall(0f, -0.6f, 0f, width, 5.2f, depth, glass, flat);
                    b.Box(0f, 4.6f, 0f, width - 0.4f, high - 4.8f, depth - 0.4f, flat);
                    for (int side = 0; side < 4; side++)
                        b.At(0f, 0f, 0f, side * 90f, () =>
                        {
                            float wide = side % 2 == 0 ? width : depth, away = (side % 2 == 0 ? depth : width) / 2f;
                            int parts = (int)(wide / 2.6f), rows = (int)((high - 4.4f) / 2.6f);
                            V3 On(int i, int row)
                            {
                                float up = row / (float)rows, out_ = away + 0.1f + up * lean;
                                return new V3(CityMath.Lerp(-1f, 1f, i / (float)parts) * (wide / 2f + 0.1f + up * lean), CityMath.Lerp(4.5f, high, up), -out_);
                            }
                            for (int i = 0; i < parts; i++)
                                for (int row = 0; row < rows; row++)
                                {
                                    int first = (i * 5 + row * 3 + side) % 6, second = (i * 3 + row * 7 + side * 2 + 1) % 6;
                                    V3 p = On(i, row), q = On(i, row + 1), r = On(i + 1, row + 1), s = On(i + 1, row);
                                    if ((i + row) % 2 == 0)
                                    {
                                        b.Panel(p, q, r, r, colors[first]);
                                        b.Panel(p, r, s, s, colors[second]);
                                    }
                                    else
                                    {
                                        b.Panel(p, q, s, s, colors[first]);
                                        b.Panel(q, r, s, s, colors[second]);
                                    }
                                }
                        });
                    b.Box(0f, high - 0.3f, 0f, width + lean * 2f + 0.1f, 0.3f, depth + lean * 2f + 0.1f, steel, flat, 0f, false);
                });
            }
            Shard(104f, 46f, 0f, 30f, 14f, 15f, 1.2f);
            Shard(108f, 30.5f, 0f, 22f, 9f, 11f, 0.9f);
        }

        // The tall tower with a crown of gold and a red line down its side
        private static void Eureka(CityBuilder b)
        {
            int glass = b.Glass(0x4F7488, 0xC9CED0), gold = b.Paint(0xE3B23A), deep = b.Paint(0xC4922A), red = b.Paint(0xC9302E), white = b.Paint(0xF0EFEA), lobby = b.Windows(0xD9D3C4, 0x46606A), flat = b.Concrete(0xA8A49A);
            b.Landmark(EUREKA_X, EUREKA_Z, 0f, 32f, 32f, () =>
            {
                b.Hall(0f, -1f, 0f, 31f, 9f, 31f, lobby, flat);
                b.Box(0f, 8f, 0f, 24f, 112f, 20f, glass, flat);
                foreach (float x in new[] { -11.4f, 11.4f })
                    b.Box(x, 8f, 0f, 3f, 96f, 22.6f, glass, flat);
                for (int i = 1; i < 12; i++)
                    b.Box(0f, 8f + i * 8f, 0f, 24.5f, 0.5f, 20.5f, white, -1, 0f, false);
                // The crown
                b.Box(0f, 120f, 0f, 24.2f, 16f, 20.2f, gold, flat);
                for (int i = 0; i < 9; i++)
                    b.Box(-10.8f + i * 2.7f, 120f, 0f, 0.3f, 16.2f, 20.7f, deep, -1, 0f, false);
                b.Box(-4f, 136f, 0f, 14f, 7f, 16f, gold, flat);
                foreach (float side in new[] { -1f, 1f })
                    b.Box(7.6f, 40f, side * 10.3f, 1.4f, 98f, 0.5f, red, -1, 0f, false);
                b.Box(7.6f, 137f, 0f, 1.4f, 1.2f, 21f, red, -1, 0f, false);
                b.Cylinder(-4f, 143f, 0f, 0.3f, 12f, white, 8, false);
            });
        }

        // The spire of the Arts Centre: a skirt of white steel that becomes a needle
        private static void Spire(CityBuilder b, int white)
        {
            int wall = b.Windows(0xC9B694, 0x4A5A5E), flat = b.Concrete(0xBDB19A), gold = b.Paint(0xE0B23E);
            b.Landmark(SPIRE_X, SPIRE_Z, 90f, 42f, 44f, () =>
            {
                b.Hall(0f, -1f, 0f, 40f, 9f, 42f, wall, flat);
                b.Box(0f, 7.6f, 0f, 41f, 1f, 43f, b.Plaster(0xDDCDAA), flat);
                float[] radius = { 17f, 12.4f, 8.6f, 5.6f, 3.6f, 2.5f, 1.7f, 1.1f, 0.6f }, high = { 8.6f, 12f, 16.4f, 22f, 29f, 37f, 46f, 56f, 67f };
                const int SIDES = 12;
                V3 On(float i, int ring) => new V3(CityMath.Sin(i * 360f / SIDES) * radius[ring], high[ring], CityMath.Cos(i * 360f / SIDES) * radius[ring]);
                for (int ring = 0; ring < 8; ring++)
                {
                    float thick = ring < 3 ? 0.42f : ring < 6 ? 0.28f : 0.2f;
                    for (int i = 0; i < SIDES; i++)
                    {
                        float shift = ring % 2 * 0.5f;
                        b.Beam(On(i + shift, ring), On(i + 0.5f + shift, ring + 1), thick, thick, white, false);
                        b.Beam(On(i + shift, ring), On(i - 0.5f + shift, ring + 1), thick, thick, white, false);
                        b.Beam(On(i + 0.5f + shift, ring + 1), On(i + 1.5f + shift, ring + 1), thick * 0.7f, thick * 0.7f, white, false);
                    }
                }
                b.Cylinder(0f, 8.6f, 0f, 1.2f, 30f, white, 10);
                b.Cylinder(0f, 66f, 0f, 0.3f, 14f, gold, 8, false);
            });
        }

        // The shrine: a temple of grey granite with a roof like a pyramid of steps
        private static void Shrine(CityBuilder b)
        {
            int granite = b.Stone(0xB9B2A2), plain = b.Stone(0xC9C2B0), dark = b.Paint(0x4A4A48), copper = b.Paint(0x6E8A80);
            b.Landmark(SHRINE_X, SHRINE_Z, 180f, 46f, 50f, () =>
            {
                for (int i = 0; i < 3; i++)
                    b.Box(0f, -2f, 0f, 44f - i * 5f, 2.5f + i * 0.5f, 48f - i * 5f, granite);
                foreach (float turn in new[] { 0f, 180f })
                    b.At(0f, 0f, 0f, turn, () => b.Ramp(0f, -0.3f, -23.6f, 16f, 1.9f, 6f, plain));
                b.Hall(0f, 1.4f, 0f, 22f, 12f, 22f, granite, plain, 0f, true);
                b.Box(0f, 13f, 0f, 24f, 1.4f, 24f, plain);
                for (int i = 0; i < 8; i++)
                    b.Box(0f, 14.4f + i * 1.3f, 0f, 20f - i * 2.1f, 1.3f, 20f - i * 2.1f, i % 2 == 0 ? granite : plain);
                b.Box(0f, 24.8f, 0f, 2.4f, 1.6f, 2.4f, copper, -1, 0f, false);
                foreach (float turn in new[] { 0f, 180f })
                    b.At(0f, 0f, 0f, turn, () =>
                    {
                        for (int i = 0; i < 8; i++)
                            b.Cylinder(-8.4f + i * 2.4f, 1.4f, -16f, 0.72f, 9f, plain, 12);
                        b.Box(0f, 10.4f, -13.6f, 19.4f, 1.6f, 6.4f, plain);
                        b.Gable(0f, 12f, -13.6f, 6.6f, 20f, 3.6f, granite, plain, 90f);
                    });
                // The four groups of stone at the corners
                foreach (float x in new[] { -1f, 1f })
                    foreach (float z in new[] { -1f, 1f })
                    {
                        b.Box(x * 13.6f, 1.4f, z * 13.6f, 4.4f, 7f, 4.4f, granite);
                        b.Taper(x * 13.6f, 8.4f, z * 13.6f, 4.4f, 4.4f, 2.6f, 1.6f, 1.6f, plain);
                    }
                b.Slab(0f, 1.4f, -11.1f, 4f, 7f, 0.1f, dark);
            });
        }

        // The six masts with lights around the cricket ground
        private static void Cricket(CityBuilder b, int white)
        {
            int steel = b.Paint(0xC4C9CC), lamp = b.Paint(0xFFF6D8), pitch = b.Dirt(0xC9B484, 0xB9A474);
            for (int i = 0; i < 6; i++)
            {
                float turn = 30f + i * 60f, x = CRICKET_X + CityMath.Sin(turn) * 67f, z = CRICKET_Z + CityMath.Cos(turn) * 52.5f;
                b.OnGround(x, z, turn + 180f, () =>
                {
                    b.Taper(0f, -0.6f, 0f, 1.5f, 1.5f, 46f, 0.9f, 0.9f, steel);
                    b.Box(0f, 43f, 0.9f, 8f, 7.4f, 0.5f, white, -1, 0f, false);
                    for (int row = 0; row < 5; row++)
                        for (int k = 0; k < 6; k++)
                            b.Box(-3.2f + k * 1.28f, 43.5f + row * 1.4f, 1.3f, 0.9f, 1f, 0.35f, lamp, -1, 0f, false);
                });
                b.Reserve(x, z, 2f, 2f);
            }
            b.OnGround(CRICKET_X, CRICKET_Z, 0f, () =>
            {
                b.Box(0f, -0.3f, 0f, 3.2f, 0.34f, 20f, pitch, -1, 0f, false);
                foreach (float end in new[] { -9f, 9f })
                    for (int i = -1; i <= 1; i++)
                        b.Box(i * 0.12f, 0f, end, 0.05f, 0.75f, 0.05f, white, -1, 0f, false);
            });
        }

        /// <summary>
        /// Luna Park: one enters through the mouth of a large face between two towers, and a wooden coaster runs around it all
        /// </summary>
        private static void Luna(CityBuilder b, int white)
        {
            int skin = b.Paint(0xF2C98A), cheek = b.Paint(0xE98A6A), red = b.Paint(0xC9302E), blue = b.Paint(0x2F7FC4), dark = b.Paint(0x26282B), yellow = b.Paint(0xF2C22E), tower = b.Plaster(0xF0E3C4), green = b.Paint(0x3F9A7A), wood = b.Paint(0xEDE9DE), rail = b.Paint(0xA83A34);
            b.Landmark(LUNA_X, LUNA_Z, 0f, 74f, 56f, () =>
            {
                const float FRONT = -25f;
                // The face
                b.Arch(0f, 2.2f, FRONT, 6.2f, 8f, 5.4f, 3f, skin, 0f, 18);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Box(side * 6.2f, -0.8f, FRONT, 5.4f, 3.4f, 3f, skin);
                    b.Disc(side * 7f, 5.6f, FRONT - 1.62f, 1.5f, cheek, 18);
                    b.Disc(side * 3.1f, 9.9f, FRONT - 1.66f, 1.7f, dark, 18);
                    b.Disc(side * 3.1f, 9.9f, FRONT - 1.72f, 1.5f, white, 18);
                    b.Disc(side * 2.9f, 9.7f, FRONT - 1.78f, 0.9f, blue, 16);
                    b.Disc(side * 2.9f, 9.7f, FRONT - 1.84f, 0.45f, dark, 14);
                    b.Beam(new V3(side * 1.4f, 12.3f, FRONT - 1.7f), new V3(side * 3.2f, 12.9f, FRONT - 1.7f), 0.3f, 0.5f, dark, false);
                    b.Beam(new V3(side * 3.2f, 12.9f, FRONT - 1.7f), new V3(side * 4.9f, 11.9f, FRONT - 1.7f), 0.3f, 0.5f, dark, false);
                }
                Ball(b, 0f, 7.9f, FRONT - 1.9f, 0.95f, cheek, 14);
                // It laughs with all of its teeth.
                b.Box(0f, 5.2f, FRONT, 6.6f, 2.5f, 2.6f, skin);
                b.Box(0f, 5f, FRONT - 1.5f, 6.2f, 1.2f, 0.5f, dark, -1, 0f, false);
                for (int i = 0; i < 7; i++)
                    b.Box(-2.58f + i * 0.86f, 4.9f - 0.2f * (1f - Math.Abs(i - 3) / 3f), FRONT - 1.7f, 0.78f, 1.3f, 0.4f, white, -1, 0f, false);
                b.Box(0f, 6.1f, FRONT - 1.6f, 6.8f, 0.6f, 0.7f, red, -1, 0f, false);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Beam(new V3(side * 3.3f, 6.4f, FRONT - 1.6f), new V3(side * 4.5f, 6.9f, FRONT - 1.6f), 0.6f, 0.6f, red, false);
                    b.Beam(new V3(side * 4.5f, 6.9f, FRONT - 1.6f), new V3(side * 5.2f, 7.9f, FRONT - 1.6f), 0.5f, 0.5f, red, false);
                    b.Beam(new V3(side * 3.3f, 6.3f, FRONT - 1.6f), new V3(side * 3.5f, 2f, FRONT - 1.6f), 0.5f, 0.5f, red, false);
                }
                // The rays of the sun behind it
                for (int i = 0; i < 13; i++)
                {
                    float turn = -84f + i * 14f, x = CityMath.Sin(turn), y = CityMath.Cos(turn);
                    b.Beam(new V3(x * 8.4f, 2.4f + y * 10.2f, FRONT + 0.6f), new V3(x * 11f, 2.4f + y * 13f, FRONT + 0.6f), 0.5f, 1.3f, i % 2 == 0 ? yellow : red, false);
                }
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Box(side * 13.4f, -1f, FRONT, 5f, 17f, 5f, tower);
                    for (int i = 0; i < 4; i++)
                        b.Box(side * 13.4f, 3f + i * 3.4f, FRONT, 5.2f, 0.4f, 5.2f, i % 2 == 0 ? red : blue, -1, 0f, false);
                    b.Box(side * 13.4f, 16f, FRONT, 5.8f, 0.6f, 5.8f, yellow);
                    foreach (float x in new[] { -2f, 2f })
                        foreach (float z in new[] { -2f, 2f })
                            b.Cylinder(side * 13.4f + x, 16.6f, FRONT + z, 0.3f, 3.2f, white, 8, false);
                    b.Box(side * 13.4f, 19.8f, FRONT, 5.4f, 0.4f, 5.4f, red);
                    b.Dome(side * 13.4f, 20.2f, FRONT, 2.7f, 4.4f, green, 14);
                    b.Cylinder(side * 13.4f, 24.4f, FRONT, 0.1f, 2.4f, yellow, 6, false);
                    b.Box(side * 25f, -1f, FRONT, 18f, 5f, 0.6f, tower);
                    b.Box(side * 25f, 4f, FRONT, 18.2f, 0.4f, 0.8f, red, -1, 0f, false);
                }
                b.Box(0f, 15.8f, FRONT + 1f, 21f, 2.6f, 0.5f, blue, -1, 0f, false);
                b.Sign("LUNA PARK", 0f, 17f, FRONT + 0.6f, 0f, 1.9f, yellow);
                // The coaster
                const int PARTS = 56;
                V3 Track(float i)
                {
                    float t = i / PARTS * 360f, x = CityMath.Sin(t), z = CityMath.Cos(t);
                    float px = CityMath.Clamp(x * 42f, -33f, 33f), pz = CityMath.Clamp(z * 30f, -19f, 23f);
                    return new V3(px, 7.4f + 3.6f * CityMath.Sin(t * 5f) + (z > 0f ? 2f * z : 0f), pz);
                }
                for (int i = 0; i < PARTS; i++)
                {
                    V3 p = Track(i), q = Track(i + 1);
                    b.Beam(p, q, 2.2f, 0.25f, wood, true, true);
                    V3 way = q - p;
                    float length = (float)Math.Sqrt(way.X * way.X + way.Z * way.Z);
                    V3 across = new V3(way.Z / length, 0f, -way.X / length);
                    foreach (float side in new[] { -0.9f, 0.9f })
                    {
                        V3 to = across * side, up = new V3(0f, 0.25f, 0f);
                        b.Beam(p + to + up, q + to + up, 0.14f, 0.2f, rail, false);
                        V3 top = p + to, foot = new V3(top.X + across.X * side * 0.8f, -0.5f, top.Z + across.Z * side * 0.8f);
                        b.Beam(foot, top, 0.26f, 0.26f, wood, i % 2 == 0);
                        V3 next = q + to;
                        b.Beam(new V3(foot.X, 0.6f, foot.Z), new V3(next.X, next.Y - 0.4f, next.Z), 0.14f, 0.14f, wood, false);
                        b.Beam(new V3(top.X, top.Y * 0.5f, top.Z), new V3(next.X, top.Y * 0.5f, next.Z), 0.14f, 0.14f, wood, false);
                    }
                }
                for (int car = 0; car < 4; car++)
                {
                    V3 p = Track(9f + car * 0.62f);
                    b.Box(p.X, p.Y + 0.45f, p.Z, 1.5f, 1f, 1.9f, car % 2 == 0 ? red : yellow, dark, CityBuilder.Direction(Track(9f + car * 0.62f).X, Track(9f + car * 0.62f).Z, Track(9.3f + car * 0.62f).X, Track(9.3f + car * 0.62f).Z), false);
                }
                // The carousel
                b.Cylinder(12f, -0.6f, 4f, 6f, 0.9f, tower, 20);
                b.Cylinder(12f, 0.3f, 4f, 1.2f, 4.6f, blue, 12);
                for (int i = 0; i < 20; i++)
                    b.At(12f, 4.6f, 4f, i * 18f, () => b.Panel(new V3(-1.02f, 0f, -6.5f), new V3(0f, 2.6f, 0f), new V3(0f, 2.6f, 0f), new V3(1.02f, 0f, -6.5f), i % 2 == 0 ? red : white));
                for (int i = 0; i < 10; i++)
                    b.At(12f, 0.3f, 4f, i * 36f, () =>
                    {
                        b.Cylinder(0f, 0f, -4.6f, 0.08f, 4.4f, yellow, 6, false);
                        float y = 0.9f + i % 2 * 0.5f;
                        b.Box(0f, y, -4.6f, 1.5f, 0.6f, 0.5f, i % 3 == 0 ? white : i % 3 == 1 ? skin : dark, -1, 0f, false);
                        b.Beam(new V3(0.6f, y + 0.4f, -4.6f), new V3(1f, y + 1.1f, -4.6f), 0.3f, 0.4f, white, false);
                    });
            });
            b.FerrisWheel(LUNA_X - 13f, LUNA_Z + 4f, 0f, 9f, white, red);
        }

        // The roof of the music bowl hangs from its masts like a tent.
        private static void MusicBowl(CityBuilder b)
        {
            int cloth = b.Paint(0xC9D0D2), under = b.Paint(0x9AA4A8), mast = b.Paint(0xE6E6E0), stage = b.Concrete(0xA8A296), dark = b.Paint(0x4A4E50);
            b.Landmark(BOWL_X, BOWL_Z, 180f, 46f, 36f, () =>
            {
                const int WIDE = 12, DEEP = 8;
                V3 On(int i, int k)
                {
                    float u = i / (float)WIDE * 2f - 1f, v = k / (float)DEEP;
                    float ridge = CityMath.Lerp(15f, 4.4f, v) - 5f * CityMath.Sin(v * 180f) * 0.5f;
                    float edge = 3.2f + 1.2f * (1f - v);
                    return new V3(u * CityMath.Lerp(22f, 12f, v), edge + (ridge - edge) * (float)Math.Pow(1f - Math.Abs(u), 1.5f), -12f + v * 27f + 4f * Math.Abs(u));
                }
                for (int i = 0; i < WIDE; i++)
                    for (int k = 0; k < DEEP; k++)
                    {
                        b.Panel(On(i, k), On(i, k + 1), On(i + 1, k + 1), On(i + 1, k), cloth);
                        V3 less = new V3(0f, -0.12f, 0f);
                        b.Panel(On(i + 1, k) + less, On(i + 1, k + 1) + less, On(i, k + 1) + less, On(i, k) + less, under);
                    }
                for (int i = 0; i < WIDE; i++)
                    b.Beam(On(i, 0), On(i + 1, 0), 0.5f, 0.5f, mast, false);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Beam(new V3(side * 5.4f, -1f, -13f), new V3(side * 0.5f, 19f, -12f), 0.8f, 0.8f, mast);
                    b.Beam(new V3(side * 22f, 4f, -8f), new V3(side * 23f, -0.6f, -13f), 0.2f, 0.2f, dark, false);
                }
                b.Beam(new V3(0f, 18.6f, -12f), On(WIDE / 2, DEEP), 0.2f, 0.2f, dark, false);
                b.Box(0f, -1f, 5f, 20f, 2.2f, 11f, stage);
                b.Ramp(-12.4f, -0.1f, 5f, 4f, 1.3f, 5f, stage, 90f);
                b.Box(0f, 1.2f, 11f, 20f, 3f, 0.6f, dark);
            });
        }

        // The long open sheds of the market
        private static void Market(CityBuilder b)
        {
            int post = b.Paint(0x3A5A50), roof = b.Corrugated(0x9AA4A4), cream = b.Paint(0xE9DFC4);
            for (int shed = 0; shed < 3; shed++)
            {
                float z = MARKET_Z - 12f + shed * 13.5f;
                b.OnGround(MARKET_X, z, 0f, () =>
                {
                    for (int i = 0; i < 9; i++)
                        foreach (float side in new[] { -4.4f, 4.4f })
                            b.Box(-37f + i * 9.25f, -0.6f, side, 0.35f, 5f, 0.35f, post);
                    b.Box(0f, 4.3f, 0f, 77f, 0.3f, 10f, cream);
                    b.Gable(0f, 4.6f, 0f, 78f, 11f, 2.2f, roof, cream);
                });
                for (int i = 0; i < 8; i++)
                    b.Stall(MARKET_X - 32.4f + i * 9.25f, z, i % 2 == 0 ? 0f : 180f, new[] { 0xC9302E, 0x3F8A5A, 0xE9B93A, 0x2F7FC4 }[(i + shed) % 4]);
            }
        }

        private static void Pavilion(CityBuilder b, float x, float z, int white)
        {
            int red = b.RoofTiles(0xA8483A), deck = b.Planks(0x9A7A58), pane = b.Paint(0x6F98A4), post = b.Paint(0x6B5238);
            b.At(x, 5.1f, z - 7f, 0f, () =>
            {
                b.Box(0f, -0.5f, 0f, 20f, 0.5f, 18f, deck);
                foreach (float px in new[] { -9f, 0f, 9f })
                    foreach (float pz in new[] { -8f, 8f })
                        b.Cylinder(px, -11f, pz, 0.4f, 10.6f, post, 6, false);
                b.Box(0f, 0f, -2f, 11f, 4f, 9f, white);
                b.Box(0f, 1.4f, -2f, 11.1f, 1.6f, 7.6f, pane, -1, 0f, false);
                b.Box(0f, 1.4f, -2f, 9.6f, 1.6f, 9.1f, pane, -1, 0f, false);
                b.Taper(0f, 4f, -2f, 12.6f, 10.6f, 2.6f, 4f, 3f, red);
                b.Box(0f, 6.6f, -2f, 3f, 2.4f, 2.4f, white);
                b.Taper(0f, 9f, -2f, 3.8f, 3.2f, 2f, 0.2f, 0.2f, red, -1, 0f, false);
                b.Cylinder(0f, 10.8f, -2f, 0.08f, 2f, white, 6, false);
            });
            b.Reserve(x, z - 7f, 20f, 18f);
        }

        // A little house to change clothes, in bright stripes
        private static void BathingBox(CityBuilder b, float x, float z, int index)
        {
            int[] colors = { 0xC9302E, 0x2F7FC4, 0xF2C22E, 0x3F9A6A, 0xE9742E, 0x8A4AA0, 0x3FB0B8, 0xE86A9A };
            int wall = b.Paint(colors[index * 3 % 8]), other = b.Paint(colors[(index * 5 + 2) % 8]), white = b.Paint(0xF6F2E8), roof = b.Corrugated(0xB9BEC0);
            b.OnGround(x, z, 0f, () =>
            {
                foreach (float px in new[] { -1.2f, 1.2f })
                    foreach (float pz in new[] { -1.4f, 1.4f })
                        b.Box(px, -1.4f, pz, 0.25f, 2f, 0.25f, white, -1, 0f, false);
                b.Box(0f, 0.5f, 0f, 3f, 2.5f, 3.6f, wall);
                b.Gable(0f, 3f, 0f, 4.2f, 3.5f, 1.2f, roof, wall, 90f);
                b.Box(0f, 0.6f, -1.83f, 1.2f, 2.1f, 0.08f, white, -1, 0f, false);
                for (int i = 0; i < 4; i++)
                {
                    float at = index % 3 == 0 ? 0f : -1.35f + i * 0.9f;
                    if (index % 3 == 0)
                        b.Box(0f, 0.6f + i * 0.66f, -1.81f, 3f, 0.3f, 0.06f, other, -1, 0f, false);
                    else if (Math.Abs(at) > 0.7f)
                        b.Box(at, 0.5f, -1.81f, 0.3f, 2.5f, 0.06f, index % 3 == 1 ? white : other, -1, 0f, false);
                }
                b.Box(0f, 0.2f, -2.5f, 1.6f, 0.25f, 1.4f, white);
            });
            b.Reserve(x, z, 4f, 5f);
        }

        // An old tram in green and cream
        private static void Tram(CityBuilder b, float x, float z, float yaw)
        {
            int green = b.Paint(0x2F5F44), cream = b.Paint(0xEFE2BE), glass = b.Paint(0x35424C), dark = b.Paint(0x3A3C3E), gold = b.Paint(0xE0B23E), lamp = b.Paint(0xFFF2C8);
            b.OnGround(x, z, yaw, () =>
            {
                b.Box(0f, 0.55f, 0f, 2.6f, 1.15f, 13.4f, green);
                b.Box(0f, 1.7f, 0f, 2.6f, 1.3f, 13.4f, cream);
                b.Box(0f, 3f, 0f, 2.7f, 0.35f, 13.6f, green, -1, 0f, false);
                b.Taper(0f, 3.35f, 0f, 2.6f, 13.4f, 0.4f, 1.7f, 12.4f, cream, -1, 0f, false);
                b.Box(0f, 1.66f, 0f, 2.66f, 0.08f, 13.46f, gold, -1, 0f, false);
                for (int i = 0; i < 8; i++)
                    b.Box(0f, 1.85f, -5.4f + i * 1.54f, 2.66f, 0.95f, 1.2f, glass, -1, 0f, false);
                foreach (float end in new[] { -1f, 1f })
                {
                    foreach (float side in new[] { -0.85f, 0f, 0.85f })
                        b.Box(side, 1.85f, end * 6.72f, 0.7f, 0.95f, 0.06f, glass, -1, 0f, false);
                    b.Box(0f, 1.05f, end * 6.76f, 0.4f, 0.4f, 0.1f, lamp, -1, 0f, false);
                    b.Box(0f, 3.05f, end * 6.84f, 1.4f, 0.3f, 0.06f, dark, -1, 0f, false);
                    b.Box(0f, 0.18f, end * 3.9f, 1.9f, 0.5f, 2.6f, dark, -1, 0f, false);
                    foreach (float wheel in new[] { -0.8f, 0.8f })
                        foreach (float side in new[] { -1f, 1f })
                            b.Box(side * 0.78f, 0f, end * 3.9f + wheel, 0.2f, 0.66f, 0.66f, dark, -1, 0f, false);
                }
                b.Beam(new V3(0f, 3.7f, 1f), new V3(0f, 5.4f, 5f), 0.08f, 0.08f, dark, false);
            });
            b.MarkProp(x, z, 3f, 14f, yaw);
        }
    }
}

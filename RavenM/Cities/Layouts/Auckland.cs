using System;
using static RavenM.Cities.Layouts.Shared;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Auckland between the harbor and its volcanoes: the Sky Tower, the steel bridge to the north shore, the Ferry Building and the wharves,
    /// the crater of Mount Eden, the museum on its hill, and the cone of Rangitoto far across the water.
    /// </summary>
    public static class Auckland
    {
        private const float SKY_X = -92f, SKY_Z = 26f, BRIDGE_X = -200f, EDEN_X = -66f, EDEN_Z = -222f, MUSEUM_X = 196f, MUSEUM_Z = -66f, TREE_X = 196f, TREE_Z = -252f, QUAY = 126f, COAST = 164f, QUEEN = -14f, FIELD_X = -236f, FIELD_Z = -176f, PARK_X = 74f, PARK_Z = 26f;

        // Positive on land. The harbor is in the north, with a bay in the east, and the north shore beyond the bridge.
        private static float Shore(float x, float z)
        {
            float coast = COAST - z;
            if (x < -150f)
                coast = 128f - z + 4f * CityMath.Sin(x * 3f);
            if (x > 236f)
                coast = 128f - z + 14f * CityMath.Smooth(310f, 384f, x) + 5f * CityMath.Sin(x * 2.4f);
            // The basin of the yachts
            coast = Math.Min(coast, Math.Max(Math.Abs(x + 84f) - 17f, 110f - z));
            coast = Math.Max(coast, Math.Min(15f - Math.Abs(x + 44f), 244f - z));
            coast = Math.Max(coast, Math.Min(15f - Math.Abs(x - 52f), 254f - z));
            coast = Math.Max(coast, Math.Min(Math.Min(x - 126f, 222f - x), 204f - z));
            coast = Math.Max(coast, Math.Min(Math.Min(x + 150f, -101f - x), 204f - z));
            return Math.Max(coast, Math.Min(z - 268f - 5f * CityMath.Sin(x * 2f), -128f - x));
        }

        private static float Eden(float x, float z)
        {
            float away = Away(x, z, EDEN_X, EDEN_Z), cone = 30f * (1f - CityMath.Smooth(20f, 76f, away));
            return Math.Max(0f, cone - 15f * (1f - CityMath.Smooth(3f, 19f, away)));
        }

        public static CityMap Build()
        {
            var b = new CityBuilder("auckland", "Auckland", 1840);
            b.Grows(CityTree.Round, CityTree.Round, CityTree.Flame, CityTree.Round, CityTree.Oak);
            b.Grows(CityTree.Bush, CityTree.Fern, CityTree.Bush, CityTree.Agave);
            b.Meadow = new CityMeadow { Height = 0.36f, Plants = new[] { CityTree.Fern, CityTree.Bush }, Planted = 0.16f, Flowers = new[] { 0xF2EFE2, 0xF2D24B }, Blooming = 0.1f };
            int stone = b.Stone(0x6A6864), paving = b.Paving(0xA09C94), asphalt = b.Asphalt, grass = b.Grass(0x6CA846, 0x589038), sand = b.Sand(0xE6D3A4, 0xD6C18E), rock = b.Stone(0x5A544E), bed = b.Dirt(0x6A6654, 0x565340), dock = b.Concrete(0xB5B0A4), planks = b.Planks(0x9A7E5E), tiles = b.Paving(0xC4B69E), white = b.Paint(0xF5F3EC), steel = b.Paint(0x8E999E), deck = b.Concrete(0xB0ACA2);
            bool IsWild(float x, float z) => x < -152f || x > 236f || x < -100f && z > 240f;
            b.Landscape((x, z) =>
            {
                float land = 5f + CityMath.Fractal(x / 90f, z / 90f, 5, 2) * 0.5f + 7f * CityMath.Smooth(70f, -60f, z) + Eden(x, z) + Hill(x, z, MUSEUM_X, MUSEUM_Z, 44f, 78f, 4f) + Hill(x, z, TREE_X, TREE_Z, 14f, 62f, 15f) + (z > 240f ? 3f * CityMath.Smooth(280f, 340f, z) : 0f);
                return CityMath.Lerp(-10f, land, IsWild(x, z) ? CityMath.Smooth(-30f, 20f, Shore(x, z)) : CityMath.Smooth(-3f, 1.5f, Shore(x, z)));
            }, paving);
            bool InDomain(float x, float z) => In(x, z, MUSEUM_X, MUSEUM_Z - 4f, 62f, 50f);
            bool InEden(float x, float z) => Away(x, z, EDEN_X, EDEN_Z) < 74f;
            bool InCornwall(float x, float z) => In(x, z, TREE_X, TREE_Z, 62f, 52f);
            bool InAlbert(float x, float z) => In(x, z, PARK_X - 6f, PARK_Z, 24f, 34f);
            b.Cover(grass, (x, z, h) => InDomain(x, z) || InEden(x, z) || InCornwall(x, z) || InAlbert(x, z) || In(x, z, 198f, -176f, 62f, 26f) || In(x, z, FIELD_X, FIELD_Z, 66f, 54f) || z > 240f && x < -120f || IsWild(x, z) && Shore(x, z) < 30f);
            b.Cover(rock, (x, z, h) => InEden(x, z) && Away(x, z, EDEN_X, EDEN_Z) < 17f && CityMath.Fractal(x / 9f, z / 9f, 21, 2) > 0.6f);
            b.Cover(tiles, (x, z, h) => InDomain(x, z) && z > MUSEUM_Z + 14f && Math.Abs(x - MUSEUM_X) < 24f || InAlbert(x, z) && Math.Abs(z - PARK_Z) < 2.4f || Away(x, z, SKY_X, SKY_Z) < 30f);
            b.Cover(planks, (x, z, h) => Math.Abs(x + 44f) < 16f && z > COAST || x > -104f && x < -98f && z > 108f);
            b.Cover(dock, (x, z, h) => (x > 122f && x < 226f || x > -152f && x < -104f && z < 240f) && z > QUAY + 14f || Math.Abs(x - 52f) < 16f && z > COAST);
            b.Cover(sand, (x, z, h) => IsWild(x, z) && Shore(x, z) < 15f);
            b.Cover(bed, (x, z, h) => h < -1.5f);
            b.NoHouses = (x, z) => z > QUAY + 2f && z < 276f && x < 384f && !(x > 232f && Shore(x, z) > 30f) || Shore(x, z) < (IsWild(x, z) ? 26f : 8f) || InDomain(x, z) || In(x, z, MUSEUM_X, -12f, 24f, 13f) || InEden(x, z) || InCornwall(x, z) || InAlbert(x, z) || In(x, z, FIELD_X, FIELD_Z, 68f, 56f) || Away(x, z, SKY_X, SKY_Z) < 33f || In(x, z, 110f, 24f, 22f, 15f) || In(x, z, 14f, 2f, 22f, 15f) || Math.Abs(x - BRIDGE_X) < 15f && (z > 84f) || In(x, z, 22f, 104f, 15f, 14f) || In(x, z, -32f, 50f, 12f, 13f) || In(x, z, 60f, 104f, 14f, 13f);

            string[] signs = { "PIES", "FLAT WHITE", "DAIRY", "KIWI", "FISH CHIPS", "RUGBY", "SURF", "SUSHI", "HOTEL", "BOOKS", "PAVLOVA", "SAILS" };
            int[] shops = { b.Shops(0x3A4450, 0x3FB0B8), b.Shops(0x2F4A3E, 0xF0EBDF), b.Shops(0x5A4438, 0xE9B93A), b.Shops(0x35506A, 0xC9302E) };
            int[] sheets = { b.Corrugated(0xA8483A), b.Corrugated(0x6A7A80), b.Corrugated(0x4A6A58), b.Corrugated(0xB9BEC0) };
            int[] flat = { b.Concrete(0xB0ACA4), b.Concrete(0x9C9890) };
            // Houses of wood with roofs of sheet metal
            var villa = new CityStyle
            {
                Walls = new[] { b.Plaster(0xF4F0E4), b.Plaster(0xDCE6E4), b.Plaster(0xF0E4C4), b.Plaster(0xC9D6C4), b.Plaster(0xE6D3C4), b.Plaster(0xB9CCD6) }, Shops = shops, Signs = signs, Roof = CityRoof.Gable, Roofs = sheets, Trim = white, Accents = new[] { b.Paint(0x3A5A6A), b.Paint(0x8A3A34), b.Paint(0x3F6A54) }, Inside = b.Plaster(0xF0EADC),
                Window = CityWindow.Shutters, MinFloors = 1, MaxFloors = 2, MinWidth = 10f, MaxWidth = 14f, MinDepth = 9f, MaxDepth = 12f, Sidewalk = 5f, Behind = 0.7f, Alleys = 0.35f, Tables = 0.25f,
            };
            var town = new CityStyle
            {
                Walls = new[] { b.Plaster(0xEFE6D2), b.Brick(0xA85E46, 0xD9C4A8), b.Haussmann(0xDDCDA8), b.Concrete(0xCDC8BA), b.Windows(0xE6E0D0) }, Shops = shops, Signs = signs, Roofs = flat, Trim = white, Accents = new[] { b.Paint(0x3A5A6A), b.Paint(0x7A4A3A) }, Inside = b.Plaster(0xF0EADC),
                Window = CityWindow.Sills, MinFloors = 3, MaxFloors = 6, MinWidth = 13f, MaxWidth = 19f, Sidewalk = 4.6f, Behind = 0.6f, Alleys = 0.14f, Coolers = 0.25f, Banners = 0.4f, Tables = 0.5f,
            };
            var city = new CityStyle
            {
                Walls = new[] { b.Glass(0x5F98A0, 0xDCE0DA), b.Glass(0x4A7A84, 0xC9CFCE), b.Windows(0xE3DED0), b.Glass(0x86B0B4, 0xEDEDE6) }, Shops = shops, Signs = signs, Roofs = flat, Trim = white, Accents = new[] { b.Paint(0x5A7078) }, Inside = b.Plaster(0xF0EADC),
                Window = CityWindow.Lines, MinFloors = 7, MaxFloors = 15, MinWidth = 17f, MaxWidth = 23f, Sidewalk = 5.4f, Behind = 0.5f, Alleys = 0.2f, Others = new[] { town }, Mix = 0.45f,
            };
            b.Horizon(b.Grass(0x7AA856, 0x649046), villa, 0.01f);
            b.NoDistantHouses = (x, z) => z > 120f && x > -130f;

            CityRoad Way(float width, CityStyle style, params float[] spots) => b.Road(width, style, asphalt, paving, spots);
            var quay = Way(17f, city, -148f, QUAY - 6f, -112f, 104f, -84f, 96f, -56f, 104f, -36f, QUAY - 4f, QUEEN, QUAY, 100f, QUAY, 190f, QUAY - 4f, 236f, 104f);
            Way(16f, villa, 236f, 104f, 300f, 92f, 384f, 92f);
            Way(14f, null, -148f, QUAY - 6f, -126f, 140f, -126f, 156f);
            Way(16f, villa, -384f, 78f, -290f, 78f, BRIDGE_X, 78f, -148f, 82f, -148f, QUAY - 6f);
            Way(15f, null, BRIDGE_X, 78f, BRIDGE_X, 108f);
            Way(15f, null, BRIDGE_X, 290f, BRIDGE_X, 306f);
            Way(14f, villa, -384f, 308f, BRIDGE_X, 306f, -152f, 304f);
            Way(13f, villa, BRIDGE_X, 306f, BRIDGE_X, 384f);
            // The city
            var queen = Way(18f, city, QUEEN, QUAY, QUEEN, 82f, QUEEN, 24f, QUEEN, -40f, QUEEN, -96f);
            Way(15f, city, -148f, 82f, -120f, 76f, QUEEN, 76f, 42f, 76f, 100f, 76f, 148f, 74f);
            Way(15f, city, -148f, 82f, -148f, 26f, -148f, -40f, -148f, -96f);
            Way(14f, city, -48f, 76f, -48f, 24f);
            Way(14f, city, -55f, 24f, QUEEN, 24f);
            Way(15f, city, -148f, -20f, -92f, -20f, QUEEN, -22f, 42f, -22f, 128f, -22f);
            Way(14f, town, 42f, QUAY, 42f, 76f, 42f, -22f, 42f, -96f);
            Way(14f, town, 100f, QUAY, 100f, 76f);
            Way(14f, town, 92f, 76f, 92f, -22f, 92f, -96f);
            Way(14f, town, 148f, QUAY - 2f, 148f, 74f, 136f, 30f, 128f, -22f, 126f, -96f);
            var karangahape = Way(16f, town, -384f, -98f, -290f, -98f, -148f, -96f, QUEEN, -96f, 42f, -96f, 126f, -96f);
            Way(14f, town, -92f, -20f, -92f, -96f);
            Way(14f, villa, -290f, 78f, -290f, -10f, -290f, -98f);
            Way(14f, villa, -290f, -10f, -218f, -10f, -148f, -12f);
            Way(13f, villa, -218f, 78f, -218f, -10f, -218f, -97f);
            // East
            Way(14f, villa, 148f, 74f, 200f, 62f, 268f, 48f, 384f, 48f);
            Way(14f, villa, 133f, 6f, 200f, 4f, 268f, 0f, 384f, 0f);
            Way(14f, villa, 200f, 62f, 200f, 4f);
            Way(14f, villa, 268f, 98f, 268f, 48f, 268f, 0f, 274f, -66f, 272f, -136f, 272f, -190f);
            Way(13f, villa, 274f, -66f, 384f, -66f);
            Way(14f, null, 126f, -96f, 130f, -138f, 196f, -140f, 272f, -136f);
            Way(13f, villa, 272f, -136f, 384f, -136f);
            // South
            Way(14f, villa, QUEEN + 20f, -96f, 18f, -150f, 20f, -230f, 10f, -310f);
            Way(14f, villa, 130f, -138f, 118f, -200f, 118f, -254f, 116f, -310f);
            Way(13f, villa, 18f, -152f, 74f, -152f, 128f, -150f);
            Way(13f, villa, 20f, -226f, 118f, -226f);
            Way(13f, null, -148f, -96f, -158f, -150f, -158f, -240f, -150f, -310f);
            Way(15f, villa, -384f, -312f, -150f, -310f, 10f, -310f, 116f, -310f, 196f, -314f, 384f, -314f);
            Way(13f, villa, 272f, -190f, 274f, -250f, 272f, -314f);
            Way(13f, villa, -312f, -98f, -314f, -200f, -312f, -312f);
            Way(13f, villa, -314f, -242f, -236f, -244f, -158f, -240f);
            // The way up to the crater
            b.Road(6f, null, asphalt, -1, Spiral());

            b.Quay(stone, 5f, -67.5f, 111f, -67.5f, COAST, -59.5f, COAST, -59.5f, 243.5f, -28.5f, 243.5f, -28.5f, COAST - 0.5f, 36.5f, COAST - 0.5f, 36.5f, 253.5f, 67.5f, 253.5f, 67.5f, COAST - 0.5f, 125.5f, COAST - 0.5f, 125.5f, 203.5f, 222.5f, 203.5f, 222.5f, 150f);
            b.Quay(stone, 5f, -149.5f, 150f, -149.5f, 203.5f, -101f, 203.5f, -101f, 110.5f, -67.5f, 110.5f);
            b.CoastRamp(-4f, 154f, -4f, 180f, stone, CityVehicleType.AttackBoat);
            b.CoastRamp(96f, 154f, 96f, 180f, stone);
            b.CoastRamp(-126f, 194f, -126f, 220f, dock, CityVehicleType.AttackBoat);
            b.CoastRamp(-250f, 102f, -250f, 132f, planks);
            b.CoastRamp(286f, 106f, 286f, 138f, planks);
            b.CoastRamp(-158f, 294f, -158f, 262f, planks);

            int cornwall = b.Point("One Tree Hill", 118f, -256f, 0, 12f, 18f, 90f);
            int newmarket = b.Point("Newmarket", 130f, -138f, -1, 9f);
            int eden = b.Point("Mount Eden", EDEN_X + 36f, EDEN_Z + 2f, -1, 8f);
            int rugby = b.Point("Eden Park", FIELD_X + 74f, FIELD_Z + 28f, -1, 7f);
            int ponsonby = b.Point("Ponsonby", -218f, -50f, -1, 9f);
            int road = b.Point("Karangahape Road", -50f, -96f, -1, 9f);
            int museum = b.Point("Auckland Museum", MUSEUM_X, MUSEUM_Z + 34f, -1, 8f);
            int albert = b.Point("Albert Park", PARK_X - 6f, PARK_Z - 12f, -1, 8f);
            int sky = b.Point("Sky Tower", SKY_X + 2f, SKY_Z - 40f, -1, 8f);
            int ferry = b.Point("Ferry Building", QUEEN, 104f, -1, 9f);
            int port = b.Point("Container Port", 160f, 150f, -1, 9f);
            int bay = b.Point("Mission Bay", 268f, 92f, -1, 9f);
            int wynyard = b.Point("Wynyard Quarter", -126f, 158f, -1, 8f);
            int bridge = b.Point("Harbour Bridge", BRIDGE_X, 78f, 1, 12f, 18f, 90f);
            int north = b.Point("Northcote", -172f, 302f, -1, 9f);
            b.Link(cornwall, newmarket, cornwall, eden, newmarket, museum, newmarket, road, eden, road, eden, rugby, rugby, ponsonby, rugby, road, ponsonby, bridge, ponsonby, sky, road, sky, road, albert, museum, albert, museum, bay, albert, ferry, albert, port, sky, ferry, sky, wynyard, ferry, port, ferry, wynyard, port, bay, wynyard, bridge, bridge, north);
            b.LinkByWater(north, bridge, north, wynyard, bay, ferry, ferry, wynyard);

            SkyTower(b, white);
            HarborBridge(b, steel, deck);
            Museum(b);
            Hills(b, white);
            Campus(b);
            Cloud(b, white);
            Silos(b);
            Civic(b);
            Arcades(b, 8f, 150f, 0f, 44f, 15f, 12f, b.Brick(0xC98A4E, 0xE3CFA6), b.Stone(0xD9BC8C), b.Stone(0xE9DABA), sheets[0], -1, true);
            Bowl(b, FIELD_X, FIELD_Z, 0f, 116f, 92f, 15f, b.Paint(0x2F5F9A), b.Paint(0x26282B), deck, white, b.Grass(0x62A446, 0x56963E), 14f);
            Goals(b, FIELD_X, FIELD_Z, 0f, 60f);
            b.Skyscraper(22f, 104f, 24f, 22f, 112f, b.Glass(0x5F98A0, 0xDCE0DA), white, 1);
            b.Skyscraper(-32f, 50f, 20f, 22f, 92f, b.Glass(0x4A7A84, 0xC9CFCE), white, 2);
            b.Skyscraper(66f, 104f, 24f, 20f, 84f, b.Windows(0xE3DED0, 0x4A6A74), white, 1);
            // The building at the end of the wharf, like a ship
            int cabin = b.Windows(0xF2F0E8, 0x4A6A74);
            b.Landmark(-44f, 206f, 0f, 20f, 64f, () =>
            {
                b.Hall(0f, -0.6f, 0f, 19f, 12f, 52f, cabin, deck);
                b.Box(0f, 11.2f, -2f, 21f, 0.6f, 58f, white, deck);
                b.Box(0f, 11.8f, -4f, 15f, 3.4f, 40f, cabin, deck);
                b.Box(0f, 15.2f, -4f, 17f, 0.5f, 44f, white, deck);
                foreach (float x in new[] { -4f, 4f })
                    b.Cylinder(x, 15.6f, 6f, 1.1f, 5f, steel, 12);
            });
            // The port
            foreach (float x in new[] { 142f, 172f, 202f })
                b.HarborCrane(x, 192f, 0f, x == 172f ? 0xC9302E : 0x3E7FC4);
            for (int i = 0; i < 18; i++)
                b.Container(136f + i % 6 * 15f, 168f + i / 6 * 5f, 90f, b.Random.Pick(0xC9302E, 0x3E7FC4, 0x3F8A5A, 0xE98A3A, 0xC9C4B8), b.Random.Range(1, 4));
            b.Ship(178f, 217f, 90f, 76f, 0x2F4A62, true);
            Miami.Cruise(b, 79f, 208f, 0f);
            Athens.Ferry(b, 20f, 190f, 0f, 0x2F7FC4);
            b.Pier(-26f, 158f, -26f, 180f, 5f);
            // The yachts
            for (int i = 0; i < 4; i++)
                foreach (float side in new[] { -1f, 1f })
                    b.SailBoat(-84f + side * 11f, 122f + i * 12f, 90f, i % 2 == 0 ? 0xF4F2EA : 0x26282B);
            for (int i = 0; i < 16; i++)
                b.SailBoat(-360f + i % 8 * 17f, 152f + i / 8 * 18f, i * 11f);
            foreach (float x in new[] { 110f, 240f, 300f, 350f, -60f })
                b.SailBoat(x, 300f + x % 37f, x * 3f, x == 240f ? 0x26282B : 0xF4F2EA);
            TallShip(b, -4f, 296f, 70f, 34f, b.Paint(0x2E2A28), white, true);
            b.Pier(244f, 118f, 244f, 176f, 5f);

            Army(b, cornwall, bridge, new[] { road, ferry }, new[] { newmarket, ponsonby, bay }, new[] { sky, port }, new[] { rugby, north, albert });
            b.VehicleAt(CityVehicleType.TransportHelicopter, 152f, -226f, 0f);
            b.VehicleAt(CityVehicleType.TransportHelicopter, -236f, 102f, 180f);
            b.Turret(CityTurretType.AntiAir, EDEN_X - 20f, EDEN_Z + 2f, 0f);
            b.Turret(CityTurretType.MachineGun, EDEN_X + 4f, EDEN_Z + 23f, 0f);
            b.Turret(CityTurretType.AntiTank, MUSEUM_X - 20f, MUSEUM_Z + 40f, 0f);
            b.Turret(CityTurretType.AntiAir, MUSEUM_X + 20f, MUSEUM_Z + 40f, 0f);
            b.Turret(CityTurretType.AntiTank, 114f, 150f, 0f);
            b.Turret(CityTurretType.MachineGun, -140f, 184f, 300f);
            b.Turret(CityTurretType.AntiTank, 300f, 106f, 0f);

            b.Avenue(queen, CityTree.Round, 17f, 3f, 0.9f);
            b.Avenue(quay, CityTree.Palm, 17f, 3f, 1.1f);
            b.Avenue(karangahape, CityTree.Round, 18f, 3f, 0.9f);
            b.Life(grass, CityTree.Round, 0.3f, new[] { 0xF4F2EC, 0xB9BEC2, 0x26282B, 0xC9302E, 0x2F62B0, 0x3F7A5A }, b.Planter, b.FoodCart, b.Kiosk, b.Planter);
            b.Scatter(40, MUSEUM_X, MUSEUM_Z, 84f, 7f, (x, z) => b.Tree(b.Random.Pick(CityTree.Round, CityTree.Oak, CityTree.Flame), x, z, 1.1f), (x, z) => InDomain(x, z) && !In(x, z, MUSEUM_X, MUSEUM_Z + 12f, 48f, 36f));
            b.Scatter(40, EDEN_X, EDEN_Z, 76f, 7f, (x, z) => b.Tree(b.Random.Pick(CityTree.Round, CityTree.Flame, CityTree.Oak), x, z, 1f), (x, z) => Away(x, z, EDEN_X, EDEN_Z) > 50f && InEden(x, z) && Away(x, z, EDEN_X + 36f, EDEN_Z + 2f) > 12f);
            b.Scatter(30, TREE_X, TREE_Z, 80f, 8f, (x, z) => b.Tree(b.Random.Pick(CityTree.Round, CityTree.Olive), x, z, 1f), (x, z) => InCornwall(x, z) && Away(x, z, TREE_X, TREE_Z) > 24f && Away(x, z, 152f, -226f) > 15f);
            b.Scatter(20, PARK_X - 6f, PARK_Z, 42f, 7f, (x, z) => b.Tree(b.Random.Pick(CityTree.Palm, CityTree.Oak, CityTree.Flame), x, z, 1f), (x, z) => InAlbert(x, z) && Away(x, z, PARK_X - 6f, PARK_Z - 12f) > 11f);
            foreach (float x in new[] { 262f, 300f, 340f })
                b.Scatter(6, x, 108f, 20f, 8f, (px, pz) => b.Tree(CityTree.Flame, px, pz, 1.1f), (px, pz) => Shore(px, pz) > 15f && Shore(px, pz) < 25f && Away(px, pz, 286f, 106f) > 8f);
            foreach (float x in new[] { -330f, -260f, -160f })
                b.Scatter(14, x, 296f, 40f, 8f, (px, pz) => b.Tree(b.Random.Pick(CityTree.Round, CityTree.Flame, CityTree.Oak), px, pz, 1.1f), IsGrove);

            b.Map.Radius = 326f;
            b.Map.Sky = new CitySky { Sun = 0xFFEFD4, SunPitch = 46f, SunYaw = 40f, Sky = 0x5FA6DE, Fog = 0xD6E4EA, FogDensity = 0.0009f };
            b.Map.Eye = new V3(-340f, 50f, 220f);
            b.Map.Target = new V3(-150f, 46f, 90f);
            return b.Finish();
        }

        private static bool IsGrove(float x, float z) => z > 284f && Shore(x, z) > 12f && Math.Abs(x - BRIDGE_X) > 17f && Away(x, z, -172f, 302f) > 13f && Away(x, z, -158f, 294f) > 10f;

        // A road around the mountain up to the rim of its crater
        private static float[] Spiral()
        {
            const int PARTS = 40;
            var spots = new float[PARTS * 2 + 2];
            for (int i = 0; i <= PARTS; i++)
            {
                float t = i / (float)PARTS, turn = 90f + t * 450f, away = CityMath.Lerp(78f, 25f, t);
                spots[i * 2] = EDEN_X + CityMath.Sin(turn) * away;
                spots[i * 2 + 1] = EDEN_Z + CityMath.Cos(turn) * away;
            }
            return spots;
        }

        /// <summary>
        /// The Sky Tower: a shaft on eight legs, the round decks, and the long mast
        /// </summary>
        private static void SkyTower(CityBuilder b, int white)
        {
            int concrete = b.Concrete(0xD3D0C6), glass = b.Paint(0x3A6A70), pale = b.Paint(0xE6E6E0), steel = b.Paint(0xB9C0C4), red = b.Paint(0xC9302E), hall = b.Glass(0x5F98A0, 0xDCE0DA), flat = b.Concrete(0xB0ACA4);
            b.Landmark(SKY_X, SKY_Z, 0f, 50f, 50f, () =>
            {
                b.Hall(0f, -1f, 0f, 46f, 10f, 46f, hall, flat);
                b.Box(0f, 8.8f, 0f, 47.4f, 0.9f, 47.4f, pale, flat);
                b.Round(0f, 8f, 0f, 24, concrete, true, 6.4f, 0f, 5.4f, 20f, 5.2f, 106f);
                for (int i = 0; i < 8; i++)
                    b.At(0f, 9f, 0f, i * 45f + 22.5f, () =>
                    {
                        b.Beam(new V3(0f, 0f, -14f), new V3(0f, 26f, -5.4f), 1.6f, 1.4f, concrete);
                        b.Box(0f, 26f, -5.3f, 0.8f, 78f, 0.5f, pale, -1, 0f, false);
                    });
                b.Cylinder(0f, 34f, 0f, 6.2f, 1.6f, pale, 24, false);
                // The decks
                b.Round(0f, 112f, 0f, 28, pale, false, 5.2f, 0f, 10.5f, 5f, 10.5f, 6f);
                b.Cylinder(0f, 118f, 0f, 10.9f, 3f, glass, 28);
                b.Cylinder(0f, 121f, 0f, 11.5f, 0.8f, pale, 28, false);
                b.Cylinder(0f, 121.8f, 0f, 10.6f, 2.6f, glass, 28, false);
                b.Cylinder(0f, 124.4f, 0f, 11.2f, 0.8f, pale, 28, false);
                b.Round(0f, 125.2f, 0f, 28, pale, false, 8.6f, 0f, 8.2f, 2.6f, 5f, 3.6f);
                b.Cylinder(0f, 128f, 0f, 4.4f, 9f, concrete, 20, false);
                b.Round(0f, 137f, 0f, 24, pale, false, 4.4f, 0f, 6.6f, 2f, 6.6f, 2.8f);
                b.Cylinder(0f, 139.8f, 0f, 6.3f, 2.2f, glass, 24, false);
                b.Cylinder(0f, 142f, 0f, 6.7f, 0.7f, pale, 24, false);
                b.Cylinder(0f, 142.7f, 0f, 3f, 6f, concrete, 16, false);
                for (int i = 0; i < 3; i++)
                    b.Cylinder(0f, 148.7f + i * 9f, 0f, 1.9f - i * 0.5f, 9f, steel, 12, false);
                for (int i = 0; i < 4; i++)
                    b.Cylinder(0f, 175.7f + i * 4f, 0f, 0.5f - i * 0.09f, 4f, i % 2 == 0 ? red : white, 8, false);
            });
        }

        /// <summary>
        /// The bridge over the harbor: a truss of grey steel that is an arch above the road in the middle and lies below it at both sides
        /// </summary>
        private static void HarborBridge(CityBuilder b, int steel, int deck)
        {
            const float SOUTH = 112f, NORTH = 286f, WIDTH = 16f, RISE = 15f;
            b.Bridge(BRIDGE_X, SOUTH, BRIDGE_X, NORTH, WIDTH, RISE, deck, steel);
            float start = b.Height(BRIDGE_X, SOUTH), end = b.Height(BRIDGE_X, NORTH);
            float Road(float t) => CityMath.Lerp(start, end, t) + RISE * CityMath.Smooth(0f, 0.38f, Math.Min(t, 1f - t));
            const float FROM = 0.27f, TO = 0.73f;
            float Top(float t) => Road(t) + (t > FROM && t < TO ? 17f * CityMath.Sin((t - FROM) / (TO - FROM) * 180f) : 0f) + 0.4f;
            float Low(float t) => t > FROM && t < TO ? Road(t) - 1.4f - 5f * Math.Abs((t - 0.5f) / (TO - 0.5f)) * Math.Abs((t - 0.5f) / (TO - 0.5f)) : Road(t) - 1.4f - 5f * CityMath.Smooth(0.08f, FROM, Math.Min(t, 1f - t));
            int concrete = b.Concrete(0xB5B0A4), lamp = b.Paint(0xF2E6C0);
            foreach (float side in new[] { -1f, 1f })
            {
                float x = BRIDGE_X + side * (WIDTH / 2f + 0.9f);
                V3 At(float t, float y) => new V3(x, y, CityMath.Lerp(SOUTH, NORTH, t));
                const int PARTS = 34;
                for (int i = 2; i < PARTS - 2; i++)
                {
                    float t = i / (float)PARTS, next = (i + 1f) / PARTS;
                    b.Beam(At(t, Low(t)), At(next, Low(next)), 0.7f, 0.7f, steel, false, true);
                    bool isHigh = t >= FROM && next <= TO;
                    float top = Top(t), topNext = Top(next);
                    b.Beam(At(t, top), At(next, topNext), 0.8f, 0.8f, steel, false, true);
                    b.Beam(At(t, Low(t)), At(t, top), 0.35f, 0.35f, steel, false, true);
                    b.Beam(At(t, i % 2 == 0 ? Low(t) : top), At(next, i % 2 == 0 ? topNext : Low(next)), 0.35f, 0.35f, steel, false, true);
                    if (isHigh && side > 0f && top > Road(t) + 7f)
                    {
                        b.Box(BRIDGE_X, top - 0.3f, CityMath.Lerp(SOUTH, NORTH, t), WIDTH + 2f, 0.5f, 0.5f, steel, -1, 0f, false);
                        b.Box(BRIDGE_X, top + 0.5f, CityMath.Lerp(SOUTH, NORTH, t), 0.3f, 0.5f, 0.3f, lamp, -1, 0f, false);
                    }
                }
            }
            foreach (float t in new[] { FROM, TO })
            {
                float z = CityMath.Lerp(SOUTH, NORTH, t);
                b.Taper(BRIDGE_X, -11f, z, 22f, 6f, 12f + Low(t) - 1.5f, 19f, 3.6f, concrete);
            }
        }

        // The museum like a Greek temple, with the cenotaph on its court
        private static void Museum(CityBuilder b)
        {
            int pale = b.Stone(0xE3DCCB), plain = b.Stone(0xD6CDB8), copper = b.Paint(0x8AA89A), dark = b.Paint(0x4A4A46), flat = b.Concrete(0xBDB8AA);
            b.Landmark(MUSEUM_X, MUSEUM_Z - 10f, 180f, 80f, 46f, () =>
            {
                b.Box(0f, -2f, 0f, 78f, 3.2f, 42f, plain);
                b.Hall(0f, 1f, 3f, 74f, 14f, 32f, b.Haussmann(0xE3DCCB), flat);
                b.Box(0f, 14.6f, 3f, 76f, 1.4f, 34f, pale, flat);
                for (int i = 0; i < 4; i++)
                    b.Box(0f, -2f, -22f - i * 0.9f, 32f, 3f - i * 0.75f, 1f, plain);
                b.Ramp(-20f, -0.3f, -21.4f, 7f, 1.6f, 4f, plain);
                b.Ramp(20f, -0.3f, -21.4f, 7f, 1.6f, 4f, plain);
                // The front with eight pillars
                for (int i = 0; i < 8; i++)
                {
                    b.Cylinder(-13.3f + i * 3.8f, 1f, -18.6f, 0.95f, 12f, pale, 14);
                    b.Box(-13.3f + i * 3.8f, 13f, -18.6f, 2.4f, 0.7f, 2.4f, plain, -1, 0f, false);
                }
                b.Box(0f, 13.7f, -16.6f, 31f, 2.2f, 7f, pale);
                b.Gable(0f, 15.9f, -16.6f, 7.4f, 32f, 4.6f, plain, pale, 90f);
                b.Slab(0f, 1f, -13.1f, 5f, 8f, 0.1f, dark);
                // At the back the newer dome of copper
                b.Round(0f, 16f, 8f, 28, copper, true, 13f, 0f, 13f, 1.6f, 11.6f, 3.8f, 8.6f, 5.6f, 4.6f, 6.6f, 0f, 7f);
            });
            b.OnGround(MUSEUM_X, MUSEUM_Z + 22f, 180f, () =>
            {
                b.Box(0f, -0.6f, 0f, 7f, 1.2f, 5f, plain);
                b.Box(0f, 0.6f, 0f, 3.6f, 6.4f, 2.6f, pale);
                b.Box(0f, 7f, 0f, 4f, 0.5f, 3f, plain);
                b.Taper(0f, 7.5f, 0f, 2.8f, 2f, 1.4f, 2.2f, 1.4f, pale);
            });
            b.Reserve(MUSEUM_X, MUSEUM_Z + 22f, 7f, 5f);
        }

        // The obelisk on One Tree Hill with its tree, the marker on Mount Eden, and the island across the water
        private static void Hills(CityBuilder b, int white)
        {
            int stone = b.Stone(0x8E8A80), bronze = b.Paint(0x4A5A4C), dark = b.Paint(0x3A3A38), far = b.Paint(0x4F6E5E), farther = b.Paint(0x5A7A6A);
            b.OnGround(TREE_X, TREE_Z, 90f, () =>
            {
                for (int i = 0; i < 3; i++)
                    b.Box(0f, -1f, 0f, 11f - i * 2f, 1.4f + i * 0.5f, 11f - i * 2f, stone);
                b.Box(0f, 1.4f, 0f, 4.6f, 4f, 4.6f, stone);
                b.Taper(0f, 5.4f, 0f, 3.2f, 3.2f, 21f, 1.9f, 1.9f, stone);
                b.Taper(0f, 26.4f, 0f, 1.9f, 1.9f, 2f, 0.05f, 0.05f, stone);
                b.Box(0f, 2f, -3f, 1.2f, 2.8f, 0.9f, bronze, -1, 0f, false);
                b.Cylinder(0f, 4.8f, -3f, 0.32f, 0.6f, bronze, 8, false);
            });
            b.Reserve(TREE_X, TREE_Z, 11f, 11f);
            b.Tree(CityTree.Oak, TREE_X + 12f, TREE_Z + 5f, 1.5f);
            b.OnGround(EDEN_X - 22f, EDEN_Z + 12f, 0f, () =>
            {
                b.Box(0f, -0.6f, 0f, 2.4f, 1.6f, 2.4f, stone);
                b.Box(0f, 1f, 0f, 0.7f, 2.6f, 0.7f, white);
                b.Box(0f, 3.6f, 0f, 1.5f, 0.5f, 1.5f, dark);
            });
            b.Reserve(EDEN_X - 22f, EDEN_Z + 12f, 2.4f, 2.4f);
            // Rangitoto looks the same from everywhere.
            b.Round(330f, -4f, 760f, 40, far, false, 330f, 0f, 250f, 16f, 170f, 40f, 90f, 72f, 50f, 92f, 26f, 104f, 16f, 104f, 8f, 99f);
            b.Round(-160f, -4f, 900f, 30, farther, false, 220f, 0f, 150f, 16f, 60f, 30f, 10f, 34f);
        }

        // The old building of the university with its white tower like a crown
        private static void Campus(CityBuilder b)
        {
            int wall = b.Haussmann(0xEFE9DA), pale = b.Stone(0xF2EDE0), plain = b.Stone(0xDDD6C4), roof = b.Corrugated(0x6A7A80), pane = b.Paint(0x4A6070), dark = b.Paint(0x2E3032), face = b.Paint(0xF6F2E4);
            b.Landmark(112f, 24f, 90f, 42f, 20f, () =>
            {
                b.Hall(0f, -1f, 2f, 40f, 11f, 14f, wall, roof);
                b.Box(0f, 9.8f, 2f, 41f, 0.8f, 15f, pale, roof);
                for (int i = 0; i < 9; i++)
                    b.Taper(-19f + i * 4.75f, 10.6f, -5f, 0.8f, 0.8f, 2.4f, 0.1f, 0.1f, pale, -1, 0f, false);
                b.Box(0f, -1f, -4f, 9f, 24f, 9f, pale);
                foreach (float x in new[] { -4.4f, 4.4f })
                    foreach (float z in new[] { -8.4f, 0.4f })
                    {
                        b.Box(x, -1f, z, 1.5f, 27f, 1.5f, plain);
                        b.Taper(x, 26f, z, 1.5f, 1.5f, 4f, 0.1f, 0.1f, pale, -1, 0f, false);
                    }
                for (int side = 0; side < 4; side++)
                    b.At(0f, 0f, -4f, side * 90f, () =>
                    {
                        b.Disc(0f, 19f, -4.56f, 1.6f, dark, 18);
                        b.Disc(0f, 19f, -4.62f, 1.4f, face, 18);
                        b.Box(0f, 18.9f, -4.68f, 0.14f, 1.1f, 0.05f, dark, -1, 0f, false);
                        b.Box(0.4f, 18.9f, -4.68f, 0.8f, 0.14f, 0.05f, dark, -1, 0f, false);
                        b.Slab(0f, 9f, -4.5f, 1.8f, 7f, 0.1f, pane);
                    });
                // The crown has eight sides, with an open gallery and pinnacles.
                b.Cylinder(0f, 23f, -4f, 4.6f, 1f, plain, 8);
                b.Cylinder(0f, 24f, -4f, 2.2f, 7f, pane, 8);
                for (int i = 0; i < 8; i++)
                    b.At(0f, 24f, -4f, i * 45f + 22.5f, () =>
                    {
                        b.Box(0f, 0f, -3.8f, 0.7f, 7f, 0.9f, pale);
                        b.Taper(0f, 7f, -3.8f, 0.8f, 0.9f, 3.6f, 0.08f, 0.08f, pale, -1, 0f, false);
                        b.Beam(new V3(0f, 7f, -3.6f), new V3(0f, 10.6f, -1.4f), 0.4f, 0.5f, pale, false);
                    });
                b.Cylinder(0f, 30.6f, -4f, 3.8f, 0.8f, plain, 8, false);
                b.Cylinder(0f, 31.4f, -4f, 1.9f, 4f, pale, 8, false);
                b.Round(0f, 35.4f, -4f, 8, plain, false, 2.3f, 0f, 1.3f, 1.4f, 0.1f, 6f);
                b.Slab(0f, 0f, -8.5f, 3f, 5f, 0.1f, dark);
            });
        }

        // The white hall on the wharf with its back like a wave
        private static void Cloud(CityBuilder b, int white)
        {
            int glass = b.Paint(0x86B8BC), rib = b.Paint(0xC9D0D2), inside = b.Paint(0xE3E6E4);
            b.Landmark(52f, 206f, 0f, 20f, 78f, () =>
            {
                const int PARTS = 18, SIDES = 10;
                V3 On(float part, int side)
                {
                    float turn = side * 180f / SIDES, z = -37f + part * 74f / PARTS;
                    float high = 7.6f + 1.9f * CityMath.Sin(part * 62f) + 0.8f * CityMath.Sin(part * 27f), wide = 9f + 0.7f * CityMath.Sin(part * 47f);
                    return new V3(-CityMath.Cos(turn) * wide, (float)Math.Pow(CityMath.Sin(turn), 0.62f) * high, z);
                }
                for (int part = 0; part < PARTS; part++)
                {
                    for (int side = 0; side < SIDES; side++)
                    {
                        int color = side < 1 || side >= SIDES - 1 ? glass : white;
                        V3 p = On(part, side), q = On(part + 1, side), r = On(part + 1, side + 1), s = On(part, side + 1);
                        b.Panel(p, q, r, s, color);
                        b.Panel(s, r, q, p, color == glass ? glass : inside);
                        if (part % 2 == 0)
                            b.Beam(p, s, 0.3f, 0.3f, rib, false);
                    }
                }
                for (int side = 0; side < SIDES; side++)
                    b.Beam(On(PARTS, side), On(PARTS, side + 1), 0.3f, 0.3f, rib, false);
                // What bullets and people can't go through
                foreach (float x in new[] { -8.9f, 8.9f })
                    b.Box(x, -0.4f, 0f, 0.3f, 5.2f, 74f, rib);
                b.Box(0f, 7f, 0f, 9f, 0.2f, 74f, inside);
            });
        }

        private static void Silos(CityBuilder b)
        {
            int concrete = b.Concrete(0xC4BFB2), pale = b.Paint(0xDDDAD0), steel = b.Paint(0x8E999E), blue = b.Paint(0x3FA0B0);
            b.Landmark(-112f, 176f, 0f, 16f, 42f, () =>
            {
                for (int i = 0; i < 6; i++)
                {
                    float x = i % 2 == 0 ? -3.9f : 3.9f, z = -13f + i / 2 * 9f;
                    b.Cylinder(x, -0.6f, z, 4.4f, 22f, concrete, 20);
                    b.Cylinder(x, 21.4f, z, 4.6f, 0.6f, pale, 20, false);
                }
                b.Cylinder(0f, -0.6f, 15f, 5f, 15f, blue, 20);
                b.Cylinder(0f, 14.4f, 15f, 5.2f, 0.5f, pale, 20, false);
                b.Box(0f, 22f, -4f, 3f, 2.6f, 26f, steel);
                for (int i = 0; i < 20; i++)
                    b.Box(-8.3f, i * 1.1f, -4f, 0.1f, 0.1f, 0.7f, steel, -1, 0f, false);
            });
        }

        // The old theater with its tower and letters
        private static void Civic(CityBuilder b)
        {
            int wall = b.Haussmann(0xE3D3A8), plain = b.Plaster(0xDDC796), flat = b.Concrete(0xB0ACA4), blue = b.Paint(0x2F4F7A), gold = b.Paint(0xE0B23E), red = b.Paint(0xB5302E), lamp = b.Paint(0xFFF2C8);
            b.Landmark(14f, 2f, 270f, 27f, 38f, () =>
            {
                b.Hall(0f, -1f, 0f, 26f, 15f, 36f, wall, flat);
                b.Box(0f, 13.8f, 0f, 27f, 1f, 37f, plain, flat);
                b.Box(-9f, -1f, -17f, 7f, 30f, 5f, plain);
                b.Box(-9f, 29f, -17f, 5f, 3f, 3.6f, blue);
                b.Taper(-9f, 32f, -17f, 4f, 3f, 4f, 0.4f, 0.4f, gold, -1, 0f, false);
                string word = "CIVIC";
                for (int i = 0; i < word.Length; i++)
                    b.Sign(word[i].ToString(), -9f, 26f - i * 3.6f, -19.7f, 0f, 2.8f, red);
                b.Box(2f, 4.4f, -19.6f, 18f, 1.2f, 3.4f, blue, -1, 0f, false);
                b.Box(2f, 4.3f, -19.6f, 17f, 0.1f, 3f, lamp, -1, 0f, false);
                b.Sign("THEATRE", 2f, 5.1f, -21.4f, 0f, 1f, lamp);
            });
        }
    }
}

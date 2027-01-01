using System;
using static RavenM.Cities.Layouts.Shared;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Warsaw: the colorful Old Town behind its red walls, the Palace of Culture between towers of glass, the park with the palace on the
    /// water, and the stadium on the other side of the Vistula.
    /// </summary>
    public static class Warsaw
    {
        private static readonly float[] VISTULA = { 146f, 470f, 142f, 300f, 152f, 180f, 176f, 60f, 196f, -60f, 214f, -180f, 236f, -320f, 250f, -470f };
        private const float HALF = 36f, CULTURE_X = -152f, CULTURE_Z = -22f, MARKET_X = 26f, MARKET_Z = 226f, CASTLE_X = 76f, CASTLE_Z = 150f, WATER_X = 112f, WATER_Z = -262f, ARENA_X = 306f, ARENA_Z = -30f;

        // The lake in the park has two parts, and the palace stands between them.
        private static float Lake(float x, float z)
        {
            float north = Away(x, (z - WATER_Z) * 0.62f, WATER_X, 20f) / 15f, south = Away(x, (z - WATER_Z) * 0.62f, WATER_X, -20f) / 15f;
            return Math.Min(north, south);
        }

        public static CityMap Build()
        {
            var b = new CityBuilder("warsaw", "Warsaw", 1596);
            b.Grows(CityTree.Round, CityTree.Oak, CityTree.Round, CityTree.Birch);
            b.Grows(CityTree.Pine, CityTree.Fir, CityTree.Poplar);
            b.Meadow = new CityMeadow { Height = 0.35f, Flowers = new[] { 0xD9483E, 0xF2EFE2, 0x6A7AD0 }, Blooming = 0.08f };
            int stone = b.Stone(0xB9B2A4), paving = b.Paving(0xB9B3A7), asphalt = b.Asphalt, cobbles = b.Cobbles(0x8F8880), grass = b.Grass(0x6F9C48, 0x5A853C), sand = b.Sand(0xDCCFA4, 0xCCBD90), bed = b.Dirt(0x6C6853, 0x59563F), white = b.Paint(0xF4F2EA), deck = b.Concrete(0xB5B2A8), copper = b.Corrugated(0x6FA08A), gravel = b.Sand(0xD3C4A0, 0xC4B48E);
            var river = new CityRiver(VISTULA, 3);
            b.Landscape((x, z) =>
            {
                float near = river.Distance(x, z), land = 5f + CityMath.Fractal(x / 90f, z / 90f, 5, 2) * 0.6f;
                if (x < Middle(VISTULA, z))
                    land += 7f * CityMath.Smooth(HALF + 24f, HALF + 74f, near) * CityMath.Smooth(66f, 130f, Away(x, z, WATER_X, WATER_Z));
                land = CityMath.Lerp(-5f, land, x < Middle(VISTULA, z) ? CityBuilder.Bank(river, x, z, HALF) : CityMath.Smooth(HALF - 8f, HALF + 9f, near));
                land -= 3.2f * (1f - CityMath.Smooth(1.3f, 3.4f, Lake(x, z)));
                return CityMath.Lerp(-1.4f, land, CityMath.Smooth(0.95f, 1.2f, Lake(x, z)));
            }, paving);
            bool InPark(float x, float z) => x > 62f && x < 172f && z < -196f;
            bool InSaxon(float x, float z) => In(x, z, -44f, 92f, 32f, 26f);
            bool IsEast(float x, float z) => x > 150f && Middle(VISTULA, z) < x;
            b.Cover(grass, (x, z, h) => InPark(x, z) && river.Distance(x, z) > HALF + 21f || InSaxon(x, z) || IsEast(x, z) && river.Distance(x, z) < HALF + 30f || In(x, z, CULTURE_X - 4f, 42f, 40f, 12f) || x > 84f && z > 172f && z < 300f && river.Distance(x, z) > HALF + 21f);
            b.Cover(sand, (x, z, h) => IsEast(x, z) && river.Distance(x, z) < HALF + 12f);
            b.Cover(gravel, (x, z, h) => InPark(x, z) && (Math.Abs(x - 78f) < 3f || Math.Abs(x - 148f) < 3f || Math.Abs(z + 210f) < 3f || Math.Abs(z + 262f) < 13f && Math.Abs(x - WATER_X) < 36f) || InSaxon(x, z) && (Math.Abs(z - 92f) < 4f || Math.Abs(x + 44f) < 3f));
            b.Cover(bed, (x, z, h) => h < 0.8f);
            b.NoHouses = (x, z) => river.Distance(x, z) < HALF + 11f || InPark(x, z) || InSaxon(x, z) || IsEast(x, z) && river.Distance(x, z) < HALF + 32f || In(x, z, CULTURE_X, CULTURE_Z, 56f, 52f) || In(x, z, MARKET_X, MARKET_Z, 16f, 14f) || In(x, z, 34f, 138f, 24f, 20f) || In(x, z, CASTLE_X, CASTLE_Z, 24f, 30f) || In(x, z, 76f, 196f, 14f, 20f) || Away(x, z, ARENA_X, ARENA_Z) < 58f || In(x, z, 6f, 284f, 24f, 20f) || x < -28f && x > -44f && z > 170f && z < 280f || In(x, z, -214f, -66f, 15f, 15f) || In(x, z, -214f, 18f, 15f, 15f) || In(x, z, -124f, -128f, 40f, 18f) || In(x, z, 262f, 156f, 24f, 38f) || In(x, z, 58f, 24f, 18f, 26f);

            string[] signs = { "PIEROGI", "KAWA", "PIWO", "TEATR", "KSIAZKI", "HOTEL", "MUZEUM", "LODY", "PIEKARNIA", "MODA", "CHOPIN", "APTEKA" };
            int[] shops = { b.Shops(0x3A4450, 0xC9383A), b.Shops(0x5A4438, 0xF0EBDF), b.Shops(0x2F4A42, 0xE9B93A), b.Shops(0x4A4040, 0x3F8A6C) };
            int[] tiles = { b.RoofTiles(0xB5583E), b.RoofTiles(0xA04E38), b.RoofTiles(0xC06A4A) };
            var old = new CityStyle
            {
                Walls = new[] { b.Plaster(0xE9C46A), b.Plaster(0xC9624A), b.Plaster(0x9AB890), b.Plaster(0xE8A878), b.Plaster(0xEADCBE), b.Plaster(0x8FAFC0), b.Plaster(0xD98A6A) }, Shops = shops, Signs = signs, Roof = CityRoof.Gable, Roofs = tiles, Trim = b.Paint(0xF0E8D4), Accents = new[] { b.Paint(0x5A4434), b.Paint(0x3F5A4A) }, Inside = b.Plaster(0xEFE6D0),
                Window = CityWindow.Sills, MinFloors = 3, MaxFloors = 4, MinWidth = 8f, MaxWidth = 11f, MinDepth = 9f, MaxDepth = 11f, Sidewalk = 2.5f, Behind = 0.6f, Alleys = 0.05f, Tables = 0.6f,
            };
            var town = new CityStyle
            {
                Walls = new[] { b.Haussmann(0xE3D6BC), b.Plaster(0xD9CBAA), b.Plaster(0xE6D3A4), b.Windows(0xCFC8B8), b.Brick(0xB0694E, 0xCDB49A) }, Shops = shops, Signs = signs, Roof = CityRoof.Hip, Roofs = new[] { tiles[0], b.Corrugated(0x6A7074), copper }, Trim = white, Accents = new[] { b.Paint(0x4A4640) }, Inside = b.Plaster(0xEFE8D8),
                Window = CityWindow.French, MinFloors = 4, MaxFloors = 6, MinWidth = 14f, MaxWidth = 21f, Sidewalk = 4.5f, Behind = 0.7f, Alleys = 0.16f, Tables = 0.3f, Banners = 0.2f,
            };
            var tower = new CityStyle
            {
                Walls = new[] { b.Glass(0x5F8496), b.Glass(0x3F4E5A), b.Glass(0x8FB0BC), b.Windows(0xD3CEC2) }, Shops = shops, Signs = signs, Roofs = new[] { b.Concrete(0x9C9A92) }, Trim = b.Paint(0xC9CCCB), Inside = b.Plaster(0xE6E3D8), Window = CityWindow.Lines, MinFloors = 8, MaxFloors = 20, MinWidth = 17f, MaxWidth = 23f, Sidewalk = 7f, Behind = 0.5f, Others = new[] { town }, Mix = 0.4f,
            };
            b.Horizon(b.Grass(0x7F9C58, 0x6A864A), town, 0.03f);

            CityRoad Way(float width, CityStyle style, params float[] spots) => b.Road(width, style, asphalt, paving, spots);
            CityRoad Lane(float width, CityStyle style, params float[] spots) => b.Road(width, style, cobbles, paving, spots);
            // The large streets
            var marsz = Way(22f, tower, -86f, 340f, -86f, 120f, -84f, -104f, -80f, -220f, -76f, -340f);
            var jeroz = Way(22f, tower, -340f, -98f, -84f, -104f, 32f, -106f, 120f, -106f, 168f, -106f);
            Way(15f, tower, -340f, 62f, -86f, 60f, 18f, 52f, 110f, 42f, 129f, 39f);
            Way(15f, tower, -236f, -340f, -240f, -98f, -240f, 62f, -240f, 340f);
            Way(13f, tower, -308f, -340f, -306f, 340f);
            Way(13f, town, -340f, 130f, -86f, 130f, -6f, 126f);
            var royal = Lane(15f, town, 30f, 120f, 18f, 52f, 26f, -20f, 32f, -106f, 40f, -184f, 44f, -340f);
            Way(13f, town, -84f, -30f, 26f, -30f);
            Way(12f, town, -28f, 54f, -28f, -30f, -26f, -106f, -22f, -188f, -20f, -340f);
            Way(13f, town, -340f, -170f, -82f, -170f, -24f, -172f, 39f, -176f);
            Way(13f, town, -340f, -240f, -79f, -240f, 42f, -246f);
            Way(13f, town, -340f, -306f, 43f, -306f);
            Way(13f, town, -160f, -106f, -158f, -340f);
            Way(13f, town, -160f, 130f, -160f, 340f);
            Way(13f, town, -340f, 196f, -86f, 196f, -44f, 196f);
            Way(13f, town, -340f, 262f, -86f, 262f, -46f, 262f);
            Way(13f, town, -340f, 318f, -86f, 318f, 62f, 318f);
            Way(13f, town, 39f, -184f, 96f, -184f, 164f, -182f);
            // The Old Town
            Lane(9f, old, MARKET_X - 19f, MARKET_Z - 17f, MARKET_X + 19f, MARKET_Z - 17f, MARKET_X + 19f, MARKET_Z + 17f, MARKET_X - 19f, MARKET_Z + 17f, MARKET_X - 19f, MARKET_Z - 17f);
            Lane(8f, old, 30f, 158f, 45f, 206f);
            Lane(8f, old, 8f, 156f, 7f, 209f);
            Lane(8f, old, 6f, 262f, 7f, 243f);
            Lane(8f, old, 45f, 243f, 46f, 318f);
            Lane(8f, old, -22f, 156f, -22f, 262f, 6f, 262f);
            Lane(8f, old, -22f, 200f, 7f, 200f);
            Lane(8f, old, -22f, 226f, 7f, 226f);
            Lane(9f, old, 6f, 262f, 6f, 318f);
            Lane(10f, null, -6f, 126f, -22f, 156f);
            b.Plaza(32f, 138f, 44f, 36f, 0f, cobbles);
            b.Plaza(MARKET_X, MARKET_Z, 29f, 25f, 0f, cobbles);
            // Along the river
            var bank = Way(15f, null, 86f, 340f, 92f, 300f, 101f, 180f, 126f, 56f, 146f, -60f, 164f, -180f, 186f, -320f, 190f, -340f);
            Way(13f, null, 30f, 120f, 62f, 112f, 112f, 110f);
            // The other bank
            var east = Way(15f, town, 212f, 340f, 214f, 200f, 226f, 108f, 244f, 40f, 250f, -40f, 268f, -116f, 284f, -200f, 300f, -340f);
            Way(13f, town, 214f, 200f, 384f, 210f);
            Way(13f, town, 226f, 108f, 384f, 112f);
            Way(13f, town, 268f, -116f, 384f, -122f);
            Way(13f, town, 290f, -250f, 384f, -254f);
            Way(13f, town, 300f, 340f, 298f, 110f);
            Way(13f, town, 213f, 272f, 384f, 276f);

            b.Quay(stone, 5f, river.Beside(0.02f, 0.98f, 80, t => (river.Beside(t, 1f).X < river.Beside(t, -1f).X ? 1f : -1f) * (HALF - 0.8f)));
            b.BridgeOver(river, 166f, 110f, HALF, 15f, 3f, deck, b.Paint(0x6A8A74));
            b.BridgeOver(river, 182f, 30f, HALF, 15f, 3f, deck, white);
            b.BridgeOver(river, 202f, -106f, HALF, 20f, 3f, deck, stone, CityBridge.Arches);
            CableBridge(b, river, white);
            Way(14f, null, 207f, 124f, 224f, 120f);
            Way(15f, null, 224f, 42f, 244f, 40f);
            Way(18f, null, 242f, -99f, 266f, -106f);
            b.BoatRamp(river, 176f, 60f, HALF, 1f, stone);
            b.BoatRamp(river, 170f, 84f, HALF, 1f, stone, CityVehicleType.AttackBoat);
            b.BoatRamp(river, 190f, -20f, HALF, -1f, sand);
            b.BoatRamp(river, 194f, -48f, HALF, -1f, sand, CityVehicleType.AttackBoat);

            int spire = b.Point("Business District", -240f, 6f, 0, 12f, 18f, 90f);
            int culture = b.Point("Palace of Culture", CULTURE_X + 50f, CULTURE_Z + 4f, -1, 9f);
            int central = b.Point("Central Station", -160f, -152f, -1, 9f);
            int saxon = b.Point("Saxon Garden", -58f, 92f, -1, 9f);
            int muranow = b.Point("Muranow", -160f, 196f, -1, 10f);
            int market = b.Point("Old Town Market", MARKET_X, MARKET_Z - 9f, -1, 8f);
            int castle = b.Point("Castle Square", 36f, 124f, -1, 9f);
            int world = b.Point("New World Street", 30f, -66f, -1, 9f);
            int mokotow = b.Point("Mokotow", -24f, -242f, -1, 9f);
            int palace = b.Point("Palace on the Water", WATER_X - 30f, WATER_Z, -1, 9f);
            int mermaid = b.Point("Riverside", 108f, 76f, -1, 9f);
            int praga = b.Point("Praga", 248f, 112f, -1, 9f);
            int arena = b.Point("National Stadium", ARENA_X - 4f, ARENA_Z + 64f, 1, 12f, 18f, 90f);
            int south = b.Point("Saska Kepa", 276f, -152f, -1, 9f);
            b.Link(spire, culture, spire, central, spire, muranow, culture, saxon, culture, world, culture, central, central, mokotow, muranow, saxon, muranow, market, saxon, castle, market, castle, castle, mermaid, world, mermaid, world, palace, mokotow, palace, mermaid, praga, mermaid, arena, world, south, palace, south, south, arena, praga, arena);

            Culture(b, stone);
            Square(b, white);
            Castle(b, copper);
            Cathedral(b, 76f, 200f, 90f, 22f, 32f, 14f, b.Windows(0xB5604A, 0x3F4A50), b.Brick(0xA85540, 0xCDB49A), tiles[1], 1, 20f, 9f, copper);
            Walls(b, tiles[1]);
            Saxon(b, white);
            Water(b, white, copper);
            Mermaid(b, stone);
            Station(b);
            Bowl(b, ARENA_X, ARENA_Z, 90f, 104f, 92f, 24f, b.Paint(0xC9302E), white, b.Plaster(0xD9363A), white, b.Grass(0x5FA048, 0x4F8C3C), 18f);
            b.OnGround(ARENA_X, ARENA_Z, 90f, () =>
            {
                // Silver bands between the red ones, and the needle above the field
                for (int i = 0; i < 40; i += 2)
                    b.At(CityMath.Cos(i * 9f) * 52.6f, 0f, CityMath.Sin(i * 9f) * 46.6f, CityBuilder.Direction(0f, 0f, CityMath.Cos(i * 9f) * 52f, CityMath.Sin(i * 9f) * 46f), () => b.Beam(new V3(0f, 6f, 0f), new V3(0f, 31f, 2.4f), 1.6f, 0.5f, white, false));
                b.Cylinder(0f, 36f, 0f, 0.5f, 26f, white, 8, false);
                for (int i = 0; i < 20; i++)
                    b.Beam(new V3(CityMath.Cos(i * 18f) * 33f, 30f, CityMath.Sin(i * 18f) * 27f), new V3(0f, 38f, 0f), 0.14f, 0.14f, white, false);
            });
            Goals(b, ARENA_X, ARENA_Z, 90f, 52f);
            // Two churches of red brick on the other bank
            Cathedral(b, 262f, 160f, 180f, 28f, 46f, 16f, b.Windows(0xB55F48, 0x3F4A50), b.Brick(0xA85540, 0xCDB49A), copper, 2, 30f, 24f, copper);
            Sail(b);
            b.Skyscraper(-214f, 18f, 24f, 24f, 104f, b.Glass(0x6F98AA), white, 2, 22f);
            b.Landmark(58f, 24f, 270f, 46f, 26f, () =>
            {
                int wall = b.Haussmann(0xE6DABC), plain = b.Stone(0xD9CCAC);
                b.Hall(0f, -1f, 2f, 44f, 14f, 18f, wall, copper);
                b.Gable(0f, 13f, 2f, 45f, 19f, 4f, copper, plain);
                b.Columns(0f, 0f, -9.4f, 14f, 6, 0.7f, 11f, plain);
                b.Box(0f, 11f, -8.4f, 17f, 2f, 4f, plain);
                b.Gable(0f, 13f, -8f, 17.6f, 5f, 3f, copper, plain);
            });
            Copernicus(b, 2f, 30f, stone);
            b.Market(-118f, 156f, 0f, 2, 3, 0xC9383A, 0xF0EBDF, 0xE9B93A, 0x3F8A6C);
            b.Market(320f, 142f, 0f, 2, 3, 0xC9383A, 0xF0EBDF, 0xE9B93A, 0x3F8A6C);
            b.Ship(178f, -214f, 190f, 34f, 0xF0EDE4, false);
            b.SailBoat(182f, 66f, 20f, 0xF1ECE0);
            b.SailBoat(150f, 240f, 190f, 0xC9383A);

            Army(b, spire, arena, new[] { muranow, world }, new[] { culture, praga, central }, new[] { mermaid, mokotow, south }, new[] { castle, saxon, market, palace });
            b.VehicleAt(CityVehicleType.TransportHelicopter, -270f, -40f, 90f);
            b.VehicleAt(CityVehicleType.TransportHelicopter, 334f, 74f, 270f);
            b.Turret(CityTurretType.AntiAir, CULTURE_X + 42f, CULTURE_Z - 32f, 90f);
            b.Turret(CityTurretType.AntiAir, 90f, -214f, 30f);
            b.Turret(CityTurretType.AntiTank, 246f, 16f, 270f);
            b.Turret(CityTurretType.AntiTank, 22f, 150f, 200f);
            b.Turret(CityTurretType.MachineGun, MARKET_X - 8f, MARKET_Z + 6f, 200f);
            b.Turret(CityTurretType.MachineGun, 104f, 94f, 90f);
            b.Turret(CityTurretType.AntiTank, 48f, -92f, 90f);
            b.Turret(CityTurretType.MachineGun, -66f, 104f, 270f);
            b.Metro(-102f, 46f, 90f, "METRO");
            b.Metro(-68f, -122f, 0f, "METRO");

            b.Avenue(marsz, CityTree.Round, 18f, 3f, 0.9f);
            b.Avenue(jeroz, CityTree.Round, 20f, 3f, 0.9f);
            b.Avenue(royal, CityTree.Round, 20f, 3f, 0.8f);
            b.Avenue(bank, CityTree.Poplar, 22f, 3f, 0.9f);
            b.Avenue(east, CityTree.Oak, 20f, 3f, 0.9f);
            b.Bus(-88f, -60f, 0f, 0xD9363A);
            b.Bus(-200f, 64f, 90f, 0xD9363A);
            b.Life(grass, CityTree.Round, 0.28f, new[] { 0xF0EDE4, 0xB9BEC2, 0x26282B, 0xC9302E, 0x3E6FC4, 0x8A9A94 }, b.Planter, b.Bicycles, b.Kiosk, b.Planter);
            b.Scatter(160, 118f, -262f, 90f, 6.5f, (x, z) => b.Tree(b.Random.Pick(CityTree.Round, CityTree.Oak, CityTree.Birch, CityTree.Willow), x, z, 1f), (x, z) => InPark(x, z) && Lake(x, z) > 1.7f && river.Distance(x, z) > HALF + 24f && Math.Abs(z - WATER_Z) > 15f);
            b.Scatter(50, -44f, 92f, 40f, 7f, (x, z) => b.Tree(CityTree.Oak, x, z, 1f), (x, z) => InSaxon(x, z) && Math.Abs(z - 92f) > 7f);
            b.Scatter(120, 210f, 0f, 340f, 8f, (x, z) => b.Tree(b.Random.Pick(CityTree.Willow, CityTree.Poplar, CityTree.Birch), x, z, 1f), (x, z) => IsEast(x, z) && river.Distance(x, z) > HALF + 15f && river.Distance(x, z) < HALF + 30f);
            b.Scatter(40, 92f, 236f, 70f, 6f, (x, z) => b.Tree(b.Random.Pick(CityTree.Birch, CityTree.Round), x, z, 1f), (x, z) => x > 84f && z > 222f && z < 300f && river.Distance(x, z) > HALF + 23f);

            b.Map.Radius = 326f;
            b.Map.Sky = new CitySky { Sun = 0xFFEDD0, SunPitch = 36f, SunYaw = 215f, Sky = 0x76AADC, Fog = 0xD3DDE4, FogDensity = 0.001f };
            b.Map.Eye = new V3(10f, 64f, 84f);
            b.Map.Target = new V3(44f, 16f, 160f);
            return b.Finish();
        }

        private static void CableBridge(CityBuilder b, CityRiver river, int white)
        {
            float t = river.Closest(182f, 30f);
            V3 from = river.Beside(t, HALF + 7f), to = river.Beside(t, -HALF - 7f);
            if (from.X > to.X)
            {
                var other = from;
                from = to;
                to = other;
            }
            V3 at = V3.Lerp(from, to, 0.34f);
            float yaw = CityBuilder.Direction(from.X, from.Z, to.X, to.Z), length = (to - from).Length;
            b.At(at.X, 0f, at.Z, yaw, () =>
            {
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Beam(new V3(side * 9.6f, -5f, 0f), new V3(side * 9.6f, 14f, 0f), 2.2f, 2.2f, white);
                    b.Beam(new V3(side * 9.6f, 14f, 0f), new V3(0f, 46f, 0f), 2f, 2f, white, false);
                    for (int i = 1; i <= 7; i++)
                    {
                        b.Beam(new V3(side * 8f, 7.4f, i * length * 0.085f), new V3(0f, 32f + i * 1.8f, 0f), 0.18f, 0.18f, white, false);
                        b.Beam(new V3(side * 8f, 7.2f, -i * length * 0.045f), new V3(0f, 32f + i * 1.8f, 0f), 0.18f, 0.18f, white, false);
                    }
                }
                b.Box(0f, 44f, 0f, 2f, 9f, 2f, white, -1, 0f, false);
            });
        }

        /// <summary>
        /// The Palace of Culture: a tower in steps with clocks and a needle, and four wings at its foot
        /// </summary>
        private static void Culture(CityBuilder b, int stone)
        {
            int wall = b.Windows(0xD9CCAE, 0x5A5448), plain = b.Stone(0xDACDB0), gold = b.Paint(0xC9A84A), clock = b.Paint(0xF4F0E0), dark = b.Paint(0x3A3A38);
            b.Landmark(CULTURE_X, CULTURE_Z, 270f, 84f, 78f, () =>
            {
                void Crown(float x, float y, float z, float size, float high)
                {
                    b.Box(x, y, z, size + 1f, 1f, size + 1f, plain);
                    foreach (float sx in new[] { -0.5f, 0f, 0.5f })
                        foreach (float sz in new[] { -0.5f, 0f, 0.5f })
                            if (sx != 0f || sz != 0f)
                            {
                                b.Box(x + sx * size, y + 1f, z + sz * size, size * 0.12f, high, size * 0.12f, plain, -1, 0f, false);
                                b.Taper(x + sx * size, y + 1f + high, z + sz * size, size * 0.12f, size * 0.12f, high * 0.7f, 0.05f, 0.05f, plain, -1, 0f, false);
                            }
                }
                b.Hall(0f, -1f, 0f, 44f, 21f, 44f, wall, plain);
                Crown(0f, 20f, 0f, 43f, 2.4f);
                b.Hall(0f, 20f, 0f, 30f, 70f, 30f, wall, plain);
                Crown(0f, 90f, 0f, 29f, 3f);
                b.Hall(0f, 90f, 0f, 21f, 13f, 21f, wall, plain);
                Crown(0f, 103f, 0f, 20f, 2.4f);
                b.Box(0f, 103f, 0f, 14f, 10f, 14f, plain);
                for (int side = 0; side < 4; side++)
                    b.At(0f, 0f, 0f, side * 90f, () =>
                    {
                        b.Disc(0f, 108f, -7.1f, 4.2f, dark, 24);
                        b.Disc(0f, 108f, -7.2f, 3.8f, clock, 24);
                        b.Box(0f, 108f, -7.3f, 0.4f, 3.2f, 0.1f, dark, -1, 0f, false);
                        b.Box(1f, 107.9f, -7.3f, 2f, 0.4f, 0.1f, dark, -1, 0f, false);
                        for (int i = -3; i <= 3; i++)
                            b.Slab(i * 4.4f, 20f, -15f, 1f, 69f, 0.5f, plain, true, false);
                    });
                Crown(0f, 113f, 0f, 13f, 2f);
                b.Box(0f, 113f, 0f, 8f, 7f, 8f, plain);
                b.Taper(0f, 120f, 0f, 8f, 8f, 5f, 3f, 3f, plain);
                b.Round(0f, 125f, 0f, 8, gold, false, 1.4f, 0f, 1.1f, 6f, 0.5f, 7f, 0.1f, 30f);
                // The wings with their own small towers
                foreach (float sx in new[] { -1f, 1f })
                    foreach (float sz in new[] { -1f, 1f })
                    {
                        b.Hall(sx * 31f, -1f, sz * 27f, 20f, 15f, 20f, wall, plain);
                        b.Box(sx * 31f, 14f, sz * 27f, 9f, 6f, 9f, plain);
                        Crown(sx * 31f, 20f, sz * 27f, 8f, 1.4f);
                    }
                b.Columns(0f, 0f, -24.5f, 26f, 8, 0.8f, 10f, plain);
                b.Box(0f, 10f, -23.6f, 29f, 2.4f, 4.4f, plain);
                foreach (float side in new[] { -18f, 18f })
                {
                    b.Box(side, -0.5f, -27f, 3f, 3f, 3f, stone);
                    b.Round(side, 2.5f, -27f, 8, plain, false, 1.1f, 0f, 0.9f, 1.4f, 1f, 2.6f, 0.4f, 3.2f, 0.5f, 3.8f, 0f, 4.3f);
                }
            });
        }

        // The king on his column in front of the castle, and the mermaid on the market
        private static void Square(CityBuilder b, int white)
        {
            int granite = b.Stone(0xC4AE9E), bronze = b.Paint(0x4F6A58), gold = b.Paint(0xD9A93A);
            b.OnGround(32f, 146f, 180f, () =>
            {
                for (int i = 0; i < 3; i++)
                    b.Box(0f, -0.5f + i * 0.5f, 0f, 7f - i * 1.2f, 0.5f, 7f - i * 1.2f, granite);
                b.Box(0f, 1f, 0f, 3f, 4f, 3f, granite);
                b.Cylinder(0f, 5f, 0f, 0.95f, 13f, granite, 16);
                b.Box(0f, 18f, 0f, 2.6f, 1.2f, 2.6f, white);
                b.Round(0f, 19.2f, 0f, 10, bronze, false, 0.9f, 0f, 0.8f, 1.4f, 0.9f, 2.6f, 0.3f, 3.2f, 0.45f, 3.6f, 0.35f, 4.2f, 0f, 4.5f);
                b.Box(1.2f, 19f, -0.4f, 0.16f, 6.4f, 0.16f, gold, -1, 0f, false);
                b.Box(1.2f, 24f, -0.4f, 1.3f, 0.16f, 0.16f, gold, -1, 0f, false);
                b.Beam(new V3(-0.6f, 21.2f, 0f), new V3(-1.3f, 19.8f, -0.9f), 0.3f, 0.3f, bronze, false);
                b.Beam(new V3(-1.3f, 19.4f, -1f), new V3(-1.8f, 23f, -1.2f), 0.14f, 0.24f, gold, false);
            });
            b.Reserve(32f, 146f, 8f, 8f);
            b.Fountain(MARKET_X + 2f, MARKET_Z + 4f, 2.6f, granite);
            b.Statue(MARKET_X + 2f, MARKET_Z + 4f, 180f, 2.6f, granite, bronze);
            for (int i = 0; i < 3; i++)
                b.Stall(MARKET_X - 10f + i * 10f, MARKET_Z - 3f, 0f, i % 2 == 0 ? 0xC9383A : 0xF0EBDF);
        }

        private static void Castle(CityBuilder b, int copper)
        {
            int wall = b.Windows(0xC9705A, 0x4A4844), plain = b.Plaster(0xC9705A), roof = b.RoofTiles(0xA04E38), trim = b.Stone(0xDCCFB4);
            b.Landmark(CASTLE_X + 2f, CASTLE_Z, 90f, 54f, 42f, () =>
            {
                b.Hall(0f, -1f, -13f, 52f, 13f, 12f, wall, roof);
                b.Hall(0f, -1f, 13f, 52f, 13f, 12f, wall, roof);
                foreach (float side in new[] { -20f, 20f })
                {
                    b.Hall(side, -1f, 0f, 12f, 13f, 14.4f, wall, roof);
                    b.Gable(side, 12f, 0f, 27f, 12.6f, 4.4f, roof, plain, 90f);
                    b.Box(side * 1.2f, -1f, -18f, 7f, 17f, 6f, plain);
                    b.Taper(side * 1.2f, 16f, -18f, 7.6f, 6.6f, 5f, 0.4f, 0.4f, roof);
                }
                b.Gable(0f, 12f, -13f, 52.6f, 12.8f, 4.6f, roof, plain);
                b.Gable(0f, 12f, 13f, 52.6f, 12.8f, 4.6f, roof, plain);
                b.Slab(0f, 11.2f, -19f, 52f, 0.8f, 0.5f, trim, false);
                // The clock tower above the gate
                b.Box(0f, -1f, -19.4f, 9f, 28f, 8f, plain);
                b.Arch(0f, 3f, -23.5f, 2f, 2f, 0.7f, 0.5f, trim, 0f, 8, false);
                b.Slab(0f, 0f, -23.4f, 3.4f, 3.6f, 0.1f, b.Paint(0x3A3230));
                for (int side = 0; side < 4; side++)
                    b.At(0f, 0f, -19.4f, side * 90f, () =>
                    {
                        float away = side % 2 == 0 ? 4f : 4.5f;
                        b.Slab(0f, 26f, -away, 9.4f, 0.9f, 0.8f, trim, false);
                        b.Disc(0f, 22.6f, -away - 0.1f, 2f, b.Paint(0x35383A), 20);
                        b.Disc(0f, 22.6f, -away - 0.2f, 1.7f, b.Paint(0xE9C24A), 20);
                        b.Slab(0f, 15f, -away, 1.4f, 3f, 0.1f, b.Paint(0x3A3230));
                    });
                b.Round(0f, 27f, -19.4f, 8, copper, false, 5.4f, 0f, 4.6f, 1.6f, 3.4f, 4.4f, 2f, 6f, 1.9f, 6.2f);
                b.Cylinder(0f, 33f, -19.4f, 1.6f, 4f, trim, 8);
                b.Round(0f, 37f, -19.4f, 8, copper, false, 2.1f, 0f, 2f, 1.4f, 0.9f, 3.6f, 0.2f, 5f, 0.1f, 13f);
            });
        }

        // The red walls of the Old Town and its round gate
        private static void Walls(CityBuilder b, int tiles)
        {
            int brick = b.Brick(0xB0604A, 0xCDB49A);
            b.LongWall(-34f, 172f, -34f, 194f, 6f, 1.6f, brick, true);
            b.LongWall(-34f, 208f, -34f, 256f, 6f, 1.6f, brick, true);
            b.LongWall(-34f, 270f, -14f, 280f, 6f, 1.6f, brick, true);
            foreach (float z in new[] { 172f, 232f })
            {
                b.OnGround(-34f, z, 0f, () => { b.Box(0f, -1f, 0f, 6f, 11f, 6f, brick); b.Taper(0f, 10f, 0f, 7f, 7f, 5f, 0.3f, 0.3f, tiles); });
                b.Reserve(-34f, z, 6f, 6f);
            }
            b.OnGround(6f, 286f, 0f, () =>
            {
                // The street goes through the middle.
                for (int i = 0; i < 20; i++)
                {
                    float a = i * 18f + 9f;
                    bool isOpen = Math.Abs(CityMath.Sin(a)) < 0.36f;
                    b.At(CityMath.Sin(a) * 13f, 0f, CityMath.Cos(a) * 13f, a, () =>
                    {
                        b.Box(0f, isOpen ? 5.4f : -1f, 0f, 4.3f, isOpen ? 4.2f : 10.6f, 2f, brick);
                        b.Box(0f, 9.6f, 0f, 2f, 1.5f, 1.6f, brick);
                        b.Box(0f, 11.1f, 0f, 2.1f, 0.3f, 1.8f, tiles, -1, 0f, false);
                        if (!isOpen)
                            b.Box(0f, 4f, 1.04f, 0.6f, 1.6f, 0.1f, b.Paint(0x3A2E2A), -1, 0f, false);
                    });
                }
                foreach (float a in new[] { 45f, 135f, 225f, 315f })
                {
                    float x = CityMath.Sin(a) * 13f, z = CityMath.Cos(a) * 13f;
                    b.Cylinder(x, -1f, z, 2.6f, 14f, brick, 12);
                    b.Round(x, 13f, z, 12, tiles, false, 3.1f, 0f, 0f, 5.4f);
                }
            });
            foreach (float side in new[] { -11f, 11f })
                b.Reserve(6f + side, 286f, 10f, 24f);
        }

        // Three arches that are left of the old palace, with a flame that always burns
        private static void Saxon(CityBuilder b, int white)
        {
            int stone = b.Stone(0xD9CEB4), fire = b.Paint(0xF2882E);
            b.Landmark(-10f, 92f, 270f, 24f, 10f, () =>
            {
                for (int i = 0; i < 4; i++)
                    foreach (float z in new[] { -2.4f, 2.4f })
                        b.Box(-9.3f + i * 6.2f, -0.5f, z, 1.8f, 8f, 1.6f, stone);
                for (int i = 0; i < 3; i++)
                    foreach (float z in new[] { -2.4f, 2.4f })
                        b.Arch(-6.2f + i * 6.2f, 4.4f, z, 2.2f, 2.2f, 0.7f, 1.4f, stone, 0f, 10, false);
                b.Box(0f, 7.4f, 0f, 21f, 1.6f, 6.6f, stone);
                for (int i = 0; i < 15; i++)
                    foreach (float z in new[] { -2.8f, 2.8f })
                        b.Box(-9.8f + i * 1.4f, 9f, z, 0.3f, 1f, 0.3f, white, -1, 0f, false);
                foreach (float z in new[] { -2.8f, 2.8f })
                    b.Box(0f, 10f, z, 21f, 0.3f, 0.5f, white, -1, 0f, false);
                b.Box(0f, -0.3f, 0f, 3f, 0.7f, 2.2f, b.Paint(0x35383A));
                b.Round(0f, 0.6f, 1.4f, 6, fire, false, 0.3f, 0f, 0.4f, 0.4f, 0f, 1.3f);
            });
            b.Fountain(-44f, 92f, 5f, stone);
        }

        // The white palace between both halves of its lake
        private static void Water(CityBuilder b, int white, int copper)
        {
            int wall = b.Windows(0xF0EAD8, 0x55606A), stone = b.Stone(0xE0D8C4);
            b.Landmark(WATER_X, WATER_Z, 180f, 34f, 22f, () =>
            {
                b.Hall(0f, -1f, 0f, 28f, 10f, 15f, wall, stone);
                b.Slab(0f, 8.6f, -7.5f, 28.4f, 0.7f, 0.6f, white, false);
                b.Box(0f, 9f, 0f, 9f, 4f, 8f, wall, copper);
                for (int i = -2; i <= 2; i++)
                    if (i != 0)
                        foreach (float end in new[] { -8.6f, 8.6f })
                            b.Cylinder(i * 2.2f - Math.Sign(i) * 0.6f, -0.4f, end, 0.5f, 8.4f, white, 10);
                foreach (float end in new[] { -8.4f, 8.4f })
                {
                    b.Box(0f, 8f, end, 10.6f, 1.2f, 2.4f, white);
                    b.Gable(0f, 9.2f, end, 10.8f, 2.6f, 2.2f, white, white);
                }
                for (int i = 0; i < 14; i++)
                    foreach (float end in new[] { -7.2f, 7.2f })
                        b.Box(-13f + i * 2f, 9f, end, 0.3f, 1f, 0.3f, white, -1, 0f, false);
                foreach (float side in new[] { -12f, 12f })
                    b.Round(side, 9f, -7f, 8, white, false, 0.5f, 0f, 0.5f, 1.4f, 0.3f, 2f, 0.4f, 2.5f, 0f, 2.9f);
            });
            foreach (float side in new[] { -24f, 24f })
                b.Statue(WATER_X + side, WATER_Z + 10f, 0f, 3.4f, stone, white);
            // Chopin under his willow of bronze
            int bronze = b.Paint(0x4A5F52);
            b.OnGround(90f, -222f, 0f, () =>
            {
                b.Cylinder(0f, -0.5f, 0f, 5f, 1.1f, stone, 20);
                b.Box(0f, 0.6f, 0f, 4f, 2f, 3f, stone);
                b.Round(0f, 2.6f, 0f, 8, bronze, false, 1.2f, 0f, 1f, 1.4f, 0.7f, 2.6f, 0.3f, 3f, 0.45f, 3.4f, 0.4f, 4f, 0f, 4.3f);
                b.Beam(new V3(1.6f, 2.6f, 0.6f), new V3(2f, 7f, 0.4f), 0.7f, 0.7f, bronze, false);
                for (int i = 0; i < 7; i++)
                    b.Beam(new V3(2f - i * 0.5f, 7f + CityMath.Sin(i * 26f) * 1.2f, 0.4f), new V3(1.4f - i * 0.62f, 7f + CityMath.Sin(i * 26f + 26f) * 1.1f - i * 0.16f, 0.3f), 0.9f, 1.1f, bronze, false);
            });
            b.Reserve(90f, -222f, 11f, 11f);
        }

        private static void Mermaid(CityBuilder b, int stone)
        {
            int bronze = b.Paint(0x4F6A58), steel = b.Paint(0xA9B2B6);
            b.OnGround(118f, 64f, 270f, () =>
            {
                b.Cylinder(0f, -0.5f, 0f, 5.4f, 1f, stone, 20);
                b.Cylinder(0f, 0.5f, 0f, 4.8f, 0.08f, b.Paint(0x3F8AB0), 20, false);
                b.Box(0f, 0.3f, 0f, 2.4f, 3.4f, 2.4f, stone);
                for (int i = 0; i < 6; i++)
                    b.Beam(new V3(CityMath.Sin(i * 60f) * 1.1f, 3.8f + i * 0.14f, CityMath.Cos(i * 60f) * 1.1f), new V3(CityMath.Sin(i * 60f + 60f) * 1.1f, 3.94f + i * 0.14f, CityMath.Cos(i * 60f + 60f) * 1.1f), 0.6f + i * 0.08f, 0.5f, bronze, false);
                b.Round(0f, 4.4f, 0f, 10, bronze, false, 0.9f, 0f, 0.75f, 0.9f, 0.55f, 1.7f, 0.75f, 2.6f, 0.25f, 3.1f, 0.42f, 3.5f, 0.38f, 4.1f, 0f, 4.5f);
                b.Beam(new V3(0.6f, 6.8f, 0f), new V3(1.3f, 8.6f, 0f), 0.28f, 0.28f, bronze, false);
                b.Beam(new V3(1.3f, 8.4f, -0.1f), new V3(1.1f, 11.6f, -0.5f), 0.12f, 0.3f, steel, false);
                b.Beam(new V3(-0.6f, 6.8f, 0f), new V3(-1f, 6f, -0.9f), 0.28f, 0.28f, bronze, false);
                b.At(-1f, 6.2f, -1.1f, 0f, () => b.Beam(new V3(0f, 0f, 0f), new V3(0f, 0f, -0.24f), 1.7f, 1.7f, steel, false));
            });
            b.Reserve(118f, 64f, 11f, 11f);
        }

        private static void Station(CityBuilder b)
        {
            int glass = b.Glass(0x6F8F9C, 0xC9CCCB), roof = b.Paint(0xD3D6D6), dark = b.Paint(0x4A5054);
            b.Landmark(-122f, -134f, 180f, 62f, 32f, () =>
            {
                b.Hall(0f, -1f, 0f, 54f, 12f, 24f, glass, dark);
                b.Taper(0f, 11f, 0f, 55f, 25f, 4f, 62f, 32f, roof);
                b.Box(0f, 15f, 0f, 62f, 1.2f, 32f, roof);
                for (int i = -5; i <= 5; i++)
                    foreach (float end in new[] { -15.9f, 15.9f })
                        b.Box(i * 5.6f, 13f, end, 0.5f, 3.2f, 0.5f, dark, -1, 0f, false);
                b.Sign("WARSZAWA CENTRALNA", 0f, 16.6f, -15f, 0f, 2f, b.Paint(0x2F5FA8));
            });
        }

        // A tower with a curved side like a sail
        private static void Sail(CityBuilder b)
        {
            int glass = b.Glass(0x54788C, 0xDADDDC), white = b.Paint(0xE6E9E9);
            b.Landmark(-214f, -66f, 270f, 27f, 27f, () =>
            {
                const int PARTS = 14;
                const float HIGH = 106f;
                b.Hall(0f, -1f, 0f, 24f, 9f, 22f, glass, white);
                for (int i = 0; i < PARTS; i++)
                {
                    float t = i / (float)PARTS, u = (i + 1f) / PARTS, wide = 24f - 17f * t * t, next = 24f - 17f * u * u;
                    b.Taper(-12f + wide / 2f, 8f + HIGH * t, 0f, wide, 20f - 3f * t, HIGH / PARTS, next, 20f - 3f * u, glass, white, 0f, true, (next - wide) / 2f);
                    foreach (float end in new[] { -1f, 1f })
                        b.Beam(new V3(-12f + wide, 8f + HIGH * t, end * (10f - 1.5f * t)), new V3(-12f + next, 8f + HIGH * u, end * (10f - 1.5f * u)), 0.8f, 0.6f, white, false);
                }
                b.Box(-11f, 8f + HIGH, 0f, 1f, 8f, 1f, white, -1, 0f, false);
            });
        }

        // The astronomer with his globe of rings
        private static void Copernicus(CityBuilder b, float x, float z, int stone)
        {
            int bronze = b.Paint(0x4F6A58), gold = b.Paint(0xC9A23A);
            b.OnGround(x, z, 180f, () =>
            {
                b.Box(0f, -0.5f, 0f, 3.4f, 4f, 3.4f, stone);
                b.Box(0f, 3.5f, 0f, 3.9f, 0.4f, 3.9f, stone);
                b.Box(0f, 3.9f, 0.5f, 1.6f, 1.2f, 1.4f, bronze, -1, 0f, false);
                b.Round(0f, 4.4f, 0f, 8, bronze, false, 1f, 0f, 0.9f, 0.9f, 0.7f, 2.2f, 0.25f, 2.6f, 0.42f, 3f, 0.36f, 3.6f, 0f, 3.9f);
                for (int ring = 0; ring < 3; ring++)
                    for (int i = 0; i < 12; i++)
                    {
                        V3 On(int k) => ring == 0 ? new V3(-1.3f + CityMath.Sin(k * 30f) * 0.7f, 6f + CityMath.Cos(k * 30f) * 0.7f, -0.6f) : ring == 1 ? new V3(-1.3f, 6f + CityMath.Cos(k * 30f) * 0.7f, -0.6f + CityMath.Sin(k * 30f) * 0.7f) : new V3(-1.3f + CityMath.Cos(k * 30f) * 0.7f, 6f, -0.6f + CityMath.Sin(k * 30f) * 0.7f);
                        b.Beam(On(i), On(i + 1), 0.08f, 0.08f, gold, false);
                    }
            });
            b.Reserve(x, z, 4f, 4f);
        }
    }
}

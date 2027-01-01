using System;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// What a battle far away from all cities looks like.
    /// </summary>
    public enum FieldKind
    {
        Temperate,
        Desert,
        Snow,
        Jungle,
    }

    /// <summary>
    /// The maps of the strategy mode for battles outside of the cities. Both sides have the same way to everything.
    /// </summary>
    public static class Battlefield
    {
        private const float BASE = 196f;

        /// <summary>
        /// The colors, plants and houses of a landscape.
        /// </summary>
        private class Nature
        {
            public FieldKind Kind;
            public int Ground, Path, Beach, Bed, Rock, Crops, Wood, Trim;
            public CityStyle Houses;

            public Nature(CityBuilder b, FieldKind kind)
            {
                Kind = kind;
                b.Lushness = 0.55f;
                Trim = b.Paint(0xE6E0D0);
                Wood = b.Planks(0x8A6A48);
                string[] signs = { "FARM", "INN", "MILL" };
                switch (kind)
                {
                    case FieldKind.Desert:
                        Ground = b.Sand(0xDDBF8C, 0xCDAA76);
                        Path = b.Dirt(0xC09A68, 0xA98558);
                        Beach = b.Sand(0xE9D7AE, 0xDCC79A);
                        Bed = b.Sand(0xB9A67E, 0xA8946E);
                        Rock = b.Material(CityTexture.Rock, 0xB98E62, 0x9A7450, 5f);
                        Crops = b.Grass(0x8F9A4E, 0x7B8640);
                        b.Grows(CityTree.Round, CityTree.DatePalm, CityTree.DatePalm, CityTree.Acacia);
                        b.Grows(CityTree.Bush, CityTree.Agave, CityTree.Bush);
                        b.Meadow = new CityMeadow { Height = 0.35f, Density = 1.2f, Plants = new[] { CityTree.Agave, CityTree.Bush } };
                        Houses = new CityStyle
                        {
                            Walls = new[] { b.Plaster(0xD9B98A), b.Plaster(0xC9A676), b.Plaster(0xE6CDA0) }, Roofs = new[] { b.Plaster(0xCDB083) }, Trim = b.Paint(0xB08A5C), Inside = b.Plaster(0xE3D2AE), Window = CityWindow.Sills,
                        };
                        break;
                    case FieldKind.Snow:
                        Ground = b.Material(CityTexture.Snow, 0xE9EEF3, 0xD3DCE6, 10f);
                        Path = b.Material(CityTexture.Snow, 0xC4CCD3, 0xA9AEB0, 7f);
                        Beach = b.Material(CityTexture.Snow, 0xCBD0D0, 0xB4B6B2, 9f);
                        Bed = b.Dirt(0x6E6F6E, 0x5C5D5C);
                        Rock = b.Material(CityTexture.Rock, 0x8E9296, 0x74787C, 5f);
                        Crops = b.Dirt(0x8C8074, 0xC4CAD0);
                        b.HasSnow = true;
                        b.Grows(CityTree.Round, CityTree.Pine, CityTree.Pine, CityTree.Pine, CityTree.Bare);
                        b.Grows(CityTree.Bush, CityTree.Bare, CityTree.Pine);
                        Houses = new CityStyle
                        {
                            Walls = new[] { b.Planks(0x7A4A34), b.Planks(0x8C6A4C), b.Planks(0x5F6E72) }, Roof = CityRoof.Gable, Roofs = new[] { b.Paint(0xE4E9EE), b.Paint(0xDCE3EA) }, Trim = b.Paint(0xE9E6DC), Inside = b.Planks(0xB08E66),
                        };
                        break;
                    case FieldKind.Jungle:
                        Ground = b.Grass(0x55803A, 0x476C30);
                        Path = b.Dirt(0x9A6E48, 0x835A3A);
                        Beach = b.Sand(0xE9D9B0, 0xDCC898);
                        Bed = b.Sand(0xA89A74, 0x94865F);
                        Rock = b.Material(CityTexture.Rock, 0x7C8068, 0x5F6A4C, 5f);
                        Crops = b.Grass(0x7FA83E, 0x6E9634);
                        b.Grows(CityTree.Round, CityTree.Banyan, CityTree.Palm, CityTree.Palm, CityTree.Round, CityTree.Round, CityTree.Flame, CityTree.Round);
                        b.Grows(CityTree.Bush, CityTree.Fern, CityTree.Banana, CityTree.Bush);
                        b.Meadow = new CityMeadow { Height = 0.5f, Density = 1.15f, Blooming = 0.05f, Flowers = new[] { 0xE0567A, 0xF0EBDF, 0xE9A02E }, Plants = new[] { CityTree.Fern, CityTree.Banana, CityTree.Fern, CityTree.Bush }, Planted = 1.6f };
                        Houses = new CityStyle
                        {
                            Walls = new[] { b.Planks(0xA8865C), b.Planks(0x8A6A48), b.Corrugated(0x6F9A8C) }, Roof = CityRoof.Gable, Roofs = new[] { b.Planks(0xB59A5E), b.Corrugated(0xA8603C) }, Trim = b.Paint(0x6B5238), Inside = b.Planks(0xB89A70), Window = CityWindow.Shutters, Accents = new[] { b.Paint(0x3F7A6C), b.Paint(0xC9A23C) },
                        };
                        break;
                    default:
                        Ground = b.Grass(0x738F45, 0x5E7D3B);
                        Path = b.Dirt(0xA88F68, 0x8E7752);
                        Beach = b.Sand(0xDCCBA0, 0xCBB888);
                        Bed = b.Dirt(0x8C8060, 0x766C50);
                        Rock = b.Material(CityTexture.Rock, 0x94918A, 0x7C7A72, 5f);
                        Crops = b.Grass(0xCFAE52, 0xBD9A44);
                        b.Grows(CityTree.Round, CityTree.Round, CityTree.Round, CityTree.Birch, CityTree.Poplar, CityTree.Pine);
                        b.Meadow = new CityMeadow { Height = 0.4f, Density = 1.15f, Blooming = 0.1f, Flowers = new[] { 0xF2EFE2, 0xE9CF4F, 0xC4434B, 0x8E7FC0 }, Planted = 0.3f };
                        Houses = new CityStyle
                        {
                            Walls = new[] { b.Plaster(0xE9DFC8), b.Brick(0xA8654C), b.Stone(0xC4B89E), b.Plaster(0xDCC9A0) }, Roof = CityRoof.Gable, Roofs = new[] { b.RoofTiles(0xA8553C), b.RoofTiles(0x8A4A38) }, Trim = Trim, Inside = b.Plaster(0xE9E0CC), Window = CityWindow.Shutters, Accents = new[] { b.Paint(0x4F7A5A), b.Paint(0x3F5A7A), b.Paint(0x8C3F2F) },
                        };
                        break;
                }
                Houses.Signs = signs;
                Houses.MinFloors = 1;
                Houses.MaxFloors = 2;
                Houses.MinWidth = 11f;
                Houses.MaxWidth = 15f;
                Houses.MinDepth = 9f;
                Houses.MaxDepth = 11f;
                Houses.Alleys = 0.9f;
                Houses.Behind = 0.25f;
                Houses.Tables = 0f;
                Houses.Sidewalk = 3.5f;
            }
        }

        private static CitySky SkyOf(FieldKind kind)
        {
            switch (kind)
            {
                case FieldKind.Desert:
                    return new CitySky { Sun = 0xFFE2B0, SunPitch = 46f, SunYaw = 215f, Sky = 0xA9B8C4, Equator = 0xB8A98C, Ground = 0x7A6A4C, Fog = 0xE0CDA4, FogDensity = 0.0015f, Thickness = 1.2f };
                case FieldKind.Snow:
                    return new CitySky { Sun = 0xFFF0DC, SunPitch = 24f, SunYaw = 200f, Sky = 0xA9BACB, Equator = 0xB4BCC4, Ground = 0x8C949C, Fog = 0xD3DDE6, FogDensity = 0.0024f };
                case FieldKind.Jungle:
                    return new CitySky { Sun = 0xFFF0CC, SunPitch = 52f, SunYaw = 160f, Sky = 0x8FB0B8, Equator = 0x8FA08C, Ground = 0x4C5A3C, Fog = 0xB9CDBE, FogDensity = 0.0026f };
                default:
                    return new CitySky { Sun = 0xFFF0D0, SunPitch = 40f, SunYaw = 200f, Sky = 0x93B4D4, Equator = 0x9AA48C, Ground = 0x5C6044, Fog = 0xCBD9E2, FogDensity = 0.0013f };
            }
        }

        private static float Round(float x, float z, float cx, float cz) => (float)Math.Sqrt((x - cx) * (x - cx) + (z - cz) * (z - cz));

        /// <summary>
        /// A battle on land, with a river or a dry valley in the south of the middle.
        /// </summary>
        public static CityMap Field(string id, string name, int seed, FieldKind kind)
        {
            var b = new CityBuilder(id, name, seed);
            var nature = new Nature(b, kind);
            const float HALF = 11f;
            bool hasWater = kind == FieldKind.Temperate || kind == FieldKind.Jungle;
            float River(float x) => -66f + 15f * CityMath.Sin(x * 1.1f + 90f);
            float Bank(float x, float z) => Math.Abs(z - River(x));
            b.Landscape((x, z) =>
            {
                float rough = kind == FieldKind.Jungle ? 11f : kind == FieldKind.Desert ? 9f : 7f;
                float hills = 5.5f + rough * CityMath.Fractal(x / 75f, z / 75f, seed, 3) * CityMath.Smooth(16f, 70f, Bank(x, z));
                // Higher at the edges, so that nobody looks behind the map.
                hills += 26f * CityMath.Smooth(262f, 372f, Round(x * 0.94f, z, 0f, 0f)) * (0.6f + 0.7f * CityMath.Fractal(x / 40f, z / 40f, seed + 3, 2));
                float low = hasWater ? -4f : kind == FieldKind.Snow ? 3.4f : 2f;
                return CityMath.Lerp(low, hills, CityMath.Smooth(HALF - 5f, HALF + (hasWater ? 5f : 11f), Bank(x, z)));
            }, nature.Ground);
            b.Cover(hasWater ? nature.Bed : kind == FieldKind.Snow ? b.Material(CityTexture.Snow, 0xB4CCDA, 0xCBDCE6, 14f) : nature.Path, (x, z, h) => Bank(x, z) < (hasWater ? HALF + 3f : HALF - 2f));
            if (kind == FieldKind.Desert)
                b.Cover(nature.Crops, (x, z, h) => Round(x, z, 0f, 25f) < 34f && Round(x, z, 0f, 25f) > 20f);
            b.Horizon(nature.Ground, nature.Houses);
            b.NoDistantHouses = (x, z) => true;
            b.Wild = (x, z) => true;

            CityRoad Way(CityStyle style, params float[] spots) => b.Road(8f, style, nature.Path, -1, spots);
            Way(null, -BASE, 0f, -120f, 14f, -50f, 24f);
            Way(nature.Houses, -50f, 24f, 50f, 24f);
            Way(null, 50f, 24f, 120f, 14f, BASE, 0f);
            Way(null, -BASE, 0f, -150f, 70f, -84f, 118f);
            Way(nature.Houses, -84f, 118f, -40f, 128f);
            Way(null, -40f, 128f, 0f, 130f, 40f, 128f, 84f, 118f, 150f, 70f, BASE, 0f);
            Way(null, 0f, 130f, 0f, 24f);
            Way(null, -BASE, 0f, -150f, -14f, -112f, River(-112f) + 22f);
            Way(null, BASE, 0f, 150f, -14f, 112f, River(112f) + 22f);
            Way(null, 0f, 24f, 0f, River(0f) + 22f);
            Way(null, 0f, River(0f) - 22f, 0f, -140f);
            Way(null, -112f, River(-112f) - 22f, -84f, -142f, 0f, -140f, 84f, -142f, 112f, River(112f) - 22f);
            foreach (float x in new[] { -112f, 0f, 112f })
            {
                if (hasWater)
                    b.Bridge(x, River(x) + 20f, x, River(x) - 20f, 8f, 1f, nature.Wood, b.Paint(0x6B5238), 1f, false);
                else
                    Way(null, x, River(x) + 22f, x, River(x) - 22f);
            }

            int west = b.Point("West Camp", -BASE, 0f, 0, 15f, 18f, 90f);
            int east = b.Point("East Camp", BASE, 0f, 1, 15f, 18f, 90f);
            int village = b.Point(kind == FieldKind.Desert ? "Oasis" : "Village", 0f, 25f, -1, 12f);
            int farm = b.Point(kind == FieldKind.Jungle ? "Plantation" : "Farm", -84f, 120f, -1, 12f);
            int chapel = b.Point(kind == FieldKind.Jungle ? "Temple" : kind == FieldKind.Desert ? "Mosque" : "Chapel", 84f, 120f, -1, 12f);
            int mill = b.Point(kind == FieldKind.Snow ? "Sawmill" : kind == FieldKind.Desert ? "Trading Post" : "Lumber Yard", -84f, -142f, -1, 12f);
            int depot = b.Point("Depot", 84f, -142f, -1, 12f);
            b.Link(west, village, west, farm, west, mill, east, village, east, chapel, east, depot, village, farm, village, chapel, village, mill, village, depot, farm, chapel, mill, depot);

            Camp(b, nature, -BASE, 0f, 1f);
            Camp(b, nature, BASE, 0f, -1f);
            Holy(b, nature, 92f, 148f);
            Lumber(b, nature, -84f, -166f);
            Depot(b, 84f, -168f);
            Barn(b, nature, -104f, 146f, 0f);
            b.Vehicles(village, CityVehicleType.Jeep);
            b.Turret(CityTurretType.MachineGun, 0f, 40f, 0f);
            b.Turret(CityTurretType.MachineGun, -70f, -134f, 30f);
            b.Turret(CityTurretType.MachineGun, 70f, -134f, 330f);

            // Fields next to the farm
            bool InCrops(float x, float z) => x > -176f && x < -112f && z > 112f && z < 176f || x > -60f && x < -18f && z > 142f && z < 190f || x > 128f && x < 186f && z > 96f && z < 150f;
            if (kind != FieldKind.Desert)
            {
                b.Cover(nature.Crops, (x, z, h) => InCrops(x, z) && (kind != FieldKind.Snow || (int)(x * 0.5f + 400f) % 2 == 0));
                if (kind != FieldKind.Snow)
                    b.Meadow.Grown = (x, z) => InCrops(x, z) ? 2f : 1f;
            }
            Finish(b, nature, seed, (x, z) => !InCrops(x, z) && Bank(x, z) > HALF + 6f);

            b.Map.Radius = 292f;
            b.Map.Sky = SkyOf(kind);
            b.Map.Eye = new V3(-66f, 30f, -28f);
            b.Map.Target = new V3(10f, 6f, 40f);
            return b.Finish();
        }

        /// <summary>
        /// A battle along a beach. The sea is in the south, and both sides have their own pier.
        /// </summary>
        public static CityMap Coast(string id, string name, int seed, FieldKind kind)
        {
            var b = new CityBuilder(id, name, seed);
            var nature = new Nature(b, kind);
            float Shore(float x) => -46f + 9f * CityMath.Sin(x * 2.3f + 90f) - 16f * CityMath.Smooth(70f, 0f, Math.Abs(x));
            b.Landscape((x, z) =>
            {
                float inland = z - Shore(x);
                float rough = kind == FieldKind.Jungle ? 11f : 8f;
                float hills = 5.2f + rough * CityMath.Fractal(x / 75f, z / 75f, seed, 3) * CityMath.Smooth(26f, 90f, inland);
                hills += 24f * CityMath.Smooth(262f, 372f, Round(x * 0.94f, z, 0f, 0f)) * CityMath.Smooth(20f, 110f, inland) * (0.6f + 0.7f * CityMath.Fractal(x / 40f, z / 40f, seed + 3, 2));
                return CityMath.Lerp(-6f, hills, CityMath.Smooth(-26f, 22f, inland));
            }, nature.Ground);
            b.Cover(nature.Beach, (x, z, h) => z - Shore(x) < 17f + 4f * CityMath.Sin(x * 7f));
            b.Cover(nature.Bed, (x, z, h) => h < -1.5f);
            b.Horizon(nature.Ground, nature.Houses);
            b.NoDistantHouses = (x, z) => true;
            b.Wild = (x, z) => true;

            CityRoad Way(CityStyle style, params float[] spots) => b.Road(8f, style, nature.Path, -1, spots);
            Way(null, -BASE, 14f, -130f, 8f, -60f, 6f, 0f, 4f, 60f, 6f, 130f, 8f, BASE, 14f);
            Way(null, -BASE, 14f, -130f, 62f, -56f, 92f);
            Way(nature.Houses, -56f, 92f, 56f, 92f);
            Way(null, 56f, 92f, 130f, 62f, BASE, 14f);
            Way(null, 0f, 4f, 0f, 92f);
            Way(null, -BASE, 14f, -176f, 100f, -104f, 172f, 0f, 178f, 104f, 172f, 176f, 100f, BASE, 14f);
            Way(null, 0f, 92f, 0f, 178f);

            int west = b.Point("West Landing", -BASE, 14f, 0, 15f, 18f, 150f);
            int east = b.Point("East Landing", BASE, 14f, 1, 15f, 18f, 150f);
            int beach = b.Point("Beach", 0f, -14f, -1, 12f, 20f);
            int village = b.Point(kind == FieldKind.Snow ? "Whaling Village" : "Fishing Village", 0f, 93f, -1, 12f);
            int farm = b.Point(kind == FieldKind.Jungle ? "Temple" : kind == FieldKind.Desert ? "Mosque" : "Chapel", -104f, 170f, -1, 12f);
            int light = b.Point("Lighthouse", 104f, 170f, -1, 12f);
            b.Link(west, beach, east, beach, west, village, east, village, west, farm, east, light, beach, village, village, farm, village, light, farm, light);
            b.LinkByWater(west, beach, east, beach);

            Camp(b, nature, -BASE, 14f, 1f);
            Camp(b, nature, BASE, 14f, -1f);
            foreach (float side in new[] { -1f, 1f })
                Harbor(b, side * (BASE - 4f), Shore(side * BASE) + 2f, side);
            Holy(b, nature, -98f, 198f);
            Lighthouse(b, 118f, 192f);
            foreach (float side in new[] { -1f, 1f })
            {
                Bunker(b, side * 46f, -12f, 0f);
                b.Turret(CityTurretType.MachineGun, side * 24f, -26f, 180f);
            }
            b.Turret(CityTurretType.AntiTank, 0f, 6f, 180f);
            b.Vehicles(village, CityVehicleType.Jeep);
            // What should have kept boats away
            for (int i = 0; i < 26; i++)
            {
                float x = -130f + i * 10.4f + b.Random.Range(-2f, 2f), z = Shore(x) + b.Random.Range(-3f, 4f);
                if (b.IsFree(x, z, 5f, 3f, 0f, 255, -1.5f))
                    b.Hedgehogs(x, z, b.Random.Range(0f, 180f));
            }
            foreach (var spot in new[] { new V3(-90f, 30f, -150f), new V3(84f, 200f, -176f) })
                b.SailBoat(spot.X, spot.Z, spot.Y);
            Finish(b, nature, seed, (x, z) => z - Shore(x) > 22f);
            b.Scatter(26, 0f, -20f, 230f, 4f, (x, z) => b.Tree(CityTree.Palm, x, z, 1f), (x, z) => (kind == FieldKind.Jungle || kind == FieldKind.Desert) && z - Shore(x) < 24f && z - Shore(x) > 10f);

            b.Map.Radius = 292f;
            b.Map.Sky = SkyOf(kind);
            b.Map.Eye = new V3(-110f, 32f, -96f);
            b.Map.Target = new V3(10f, 4f, 20f);
            return b.Finish();
        }

        /// <summary>
        /// Islands in the open sea, with bridges between them that boats can go under.
        /// </summary>
        public static CityMap Islands(string id, string name, int seed)
        {
            var b = new CityBuilder(id, name, seed);
            var nature = new Nature(b, FieldKind.Jungle);
            // X, Z and radius of each
            var isles = new[] { new V3(-214f, 0f, 66f), new V3(214f, 0f, 66f), new V3(0f, 0f, 50f), new V3(-84f, 150f, 42f), new V3(84f, -150f, 42f), new V3(96f, 140f, 36f), new V3(-96f, -140f, 36f) };
            float Land(float x, float z)
            {
                float most = -1000f;
                foreach (var isle in isles)
                {
                    float dx = x - isle.X, dz = z - isle.Y, away = (float)Math.Sqrt(dx * dx + dz * dz);
                    most = Math.Max(most, isle.Z + 5f * (CityMath.Fractal(x / 26f, z / 26f, seed, 2) - 0.5f) - away);
                }
                return most;
            }
            b.Landscape((x, z) =>
            {
                float land = Land(x, z), hills = 4.6f + 5f * CityMath.Fractal(x / 34f, z / 34f, seed + 1, 3) * CityMath.Smooth(14f, 32f, land);
                return CityMath.Lerp(-8f, hills, CityMath.Smooth(-13f, 9f, land));
            }, nature.Ground);
            b.Cover(nature.Beach, (x, z, h) => Land(x, z) < 8f);
            b.Cover(nature.Bed, (x, z, h) => h < -2f);
            b.Horizon(nature.Beach, nature.Houses);
            b.NoDistantHouses = (x, z) => true;
            b.Wild = (x, z) => true;

            CityRoad Way(CityStyle style, params float[] spots) => b.Road(8f, style, nature.Path, -1, spots);
            void Cross(int from, int to)
            {
                V3 a = isles[from], c = isles[to];
                float dx = c.X - a.X, dz = c.Y - a.Y, length = (float)Math.Sqrt(dx * dx + dz * dz);
                dx /= length;
                dz /= length;
                float start = a.Z - 13f, end = length - c.Z + 13f;
                Way(null, a.X, a.Y, a.X + dx * (start + 2f), a.Y + dz * (start + 2f));
                Way(null, a.X + dx * (end - 2f), a.Y + dz * (end - 2f), c.X, c.Y);
            }
            void Span(int from, int to)
            {
                V3 a = isles[from], c = isles[to];
                float dx = c.X - a.X, dz = c.Y - a.Y, length = (float)Math.Sqrt(dx * dx + dz * dz);
                dx /= length;
                dz /= length;
                float start = a.Z - 13f, end = length - c.Z + 13f, yaw = CityBuilder.Direction(a.X, a.Y, c.X, c.Y);
                b.Bridge(a.X + dx * start, a.Y + dz * start, a.X + dx * end, a.Y + dz * end, 7f, 3.4f, nature.Wood, b.Paint(0x6B5238), 1f, false);
                for (float along = start + 24f; along < end - 12f; along += 26f)
                    b.At(a.X + dx * along, 0f, a.Y + dz * along, yaw, () =>
                    {
                        foreach (float side in new[] { -2.8f, 2.8f })
                            b.Cylinder(side, -9f, 0f, 0.4f, 13.6f, b.Paint(0x5B4630), 6);
                    });
            }
            int[] ways = { 0, 3, 0, 6, 3, 2, 6, 2, 2, 5, 2, 4, 5, 1, 4, 1 };
            for (int i = 0; i < ways.Length; i += 2)
                Cross(ways[i], ways[i + 1]);
            for (int i = 0; i < ways.Length; i += 2)
                Span(ways[i], ways[i + 1]);

            int west = b.Point("West Harbor", -214f, 0f, 0, 15f, 18f, 120f);
            int east = b.Point("East Harbor", 214f, 0f, 1, 15f, 18f, 120f);
            int middle = b.Point("Temple Island", 0f, 0f, -1, 12f);
            int north = b.Point("Palm Island", -84f, 150f, -1, 11f);
            int south = b.Point("Fisher Island", 84f, -150f, -1, 11f);
            int radio = b.Point("Radio Island", 96f, 140f, -1, 11f);
            int wreck = b.Point("Wreck Island", -96f, -140f, -1, 11f);
            b.Link(west, north, west, wreck, north, middle, wreck, middle, middle, radio, middle, south, radio, east, south, east);
            b.LinkByWater(west, middle, east, middle, west, north, west, wreck, east, radio, east, south, north, radio, wreck, south);

            Camp(b, nature, -214f, 0f, 1f, true);
            Camp(b, nature, 214f, 0f, -1f, true);
            foreach (float side in new[] { -1f, 1f })
            {
                Harbor(b, side * 214f, -58f, side);
                Harbor(b, side * 214f, 58f, side, true);
            }
            Temple(b, nature, 2f, 26f, 15f);
            Radio(b, 106f, 152f);
            Hut(b, nature, -96f, 166f);
            Hut(b, nature, 70f, -166f);
            Hut(b, nature, 98f, -168f);
            Hut(b, nature, -84f, -158f);
            b.Ship(-150f, -186f, 62f, 70f, 0x6B4A38, true);
            b.Turret(CityTurretType.MachineGun, -12f, -18f, 200f);
            b.Turret(CityTurretType.MachineGun, 84f, 124f, 200f);
            b.Turret(CityTurretType.MachineGun, -84f, -124f, 20f);
            b.Turret(CityTurretType.AntiAir, 16f, -14f, 180f);
            Finish(b, nature, seed, (x, z) => Land(x, z) > 9f, 420);
            b.Scatter(700, 0f, 0f, 300f, 4f, (x, z) => b.Tree(CityTree.Palm, x, z, 1f), (x, z) => Land(x, z) < 11f && Land(x, z) > 2f && b.Random.Chance(0.4f));

            b.Map.Radius = 312f;
            b.Map.Sky = new CitySky { Sun = 0xFFF2D4, SunPitch = 50f, SunYaw = 200f, Sky = 0x86B4D8, Equator = 0x9AB4BC, Ground = 0x5C6A5C, Fog = 0xC4DCE6, FogDensity = 0.0011f };
            b.Map.Eye = new V3(-70f, 36f, -84f);
            b.Map.Target = new V3(10f, 4f, 20f);
            return b.Finish();
        }

        #region Places

        /// <summary>
        /// Where one side starts: tents and walls of earth, eight vehicles and two helicopters. `way` is 1 when the enemy is in the east.
        /// </summary>
        private static void Camp(CityBuilder b, Nature nature, float x, float z, float way, bool isSmall = false)
        {
            float back = isSmall ? 34f : 42f, reach = isSmall ? 34f : 44f;
            b.Plaza(x - way * 8f, z, isSmall ? 62f : 84f, isSmall ? 62f : 92f, 0f, -1, float.NaN, 14f);
            b.Plaza(x - way * (back - 9f), z, 26f, isSmall ? 44f : 58f, 0f, nature.Path, float.NaN, 8f);
            float yaw = way > 0f ? 90f : 270f;
            var types = new[] { CityVehicleType.Tank, CityVehicleType.Apc, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Apc, CityVehicleType.Tank, CityVehicleType.Quad, CityVehicleType.ArmedJeep };
            for (int i = 0; i < 8; i++)
                b.VehicleAt(types[i], x - way * (i < 4 ? back - 16f : back - 2f), z + (i % 4 - 1.5f) * (isSmall ? 10f : 13f), yaw);
            b.VehicleAt(CityVehicleType.TransportHelicopter, x + way * (isSmall ? 2f : 0f), z + reach - (isSmall ? 6f : 4f), yaw);
            b.VehicleAt(CityVehicleType.AttackHelicopter, x + way * (isSmall ? 2f : 0f), z - reach + (isSmall ? 6f : 4f), yaw);
            if (!isSmall)
            {
                b.Camp(x + way * 22f, z + 21f, yaw);
                b.Camp(x + way * 22f, z - 21f, yaw);
            }
            float front = isSmall ? 31f : 36f;
            foreach (float side in new[] { -1f, 1f })
            {
                b.Hesco(x + way * front, z + side * 11f, 90f);
                b.Hesco(x + way * front, z + side * 16f, 90f);
                b.Turret(side < 0f ? CityTurretType.AntiTank : CityTurretType.MachineGun, x + way * (front - 6f), z + side * (isSmall ? 12f : 9f), yaw);
                b.Drums(x - way * 4f, z + side * 20f, yaw);
            }
            b.Turret(CityTurretType.AntiAir, x + way * 10f, z + 13f, yaw);
        }

        /// <summary>
        /// A pier with six boats. Two of their places have room for larger ships.
        /// </summary>
        private static void Harbor(CityBuilder b, float x, float z, float side, bool isNorth = false)
        {
            float way = isNorth ? 1f : -1f, yaw = isNorth ? 0f : 180f;
            if (isNorth)
            {
                // The islands have half of their boats on the other side.
                b.Pier(x, z, x, z + 34f, 4f);
                b.VehicleAt(CityVehicleType.Dinghy, x - 9f, z + 30f, yaw);
                b.VehicleAt(CityVehicleType.Dinghy, x + 9f, z + 30f, yaw);
                b.VehicleAt(CityVehicleType.AttackBoat, x - side * 30f, z + 46f, yaw);
                return;
            }
            b.Pier(x, z, x, z + way * 48f, 4f);
            b.VehicleAt(CityVehicleType.Dinghy, x - 9f, z + way * 40f, yaw);
            b.VehicleAt(CityVehicleType.Dinghy, x + 9f, z + way * 40f, yaw);
            b.VehicleAt(CityVehicleType.Dinghy, x - 9f, z + way * 54f, yaw);
            b.VehicleAt(CityVehicleType.Dinghy, x + 9f, z + way * 54f, yaw);
            b.VehicleAt(CityVehicleType.AttackBoat, x - 34f, z + way * 62f, yaw);
            b.VehicleAt(CityVehicleType.AttackBoat, x + 34f, z + way * 62f, yaw);
        }

        private static void Holy(CityBuilder b, Nature nature, float x, float z)
        {
            switch (nature.Kind)
            {
                case FieldKind.Jungle:
                    Temple(b, nature, x, z + 4f, 20f);
                    return;
                case FieldKind.Desert:
                    b.Mosque(x, z + 4f, 0f, 20f, b.Plaster(0xE9D9B4), b.Paint(0x5E8F7E), 2, 26f);
                    return;
                default:
                    int wall = nature.Kind == FieldKind.Snow ? b.Planks(0x9A7658) : b.Stone(0xCBC2AC), roof = nature.Houses.Roofs[0];
                    b.Landmark(x, z, 0f, 12f, 26f, () =>
                    {
                        b.Hall(0f, -0.5f, 3f, 11f, 7.5f, 18f, wall);
                        b.At(0f, 7f, 3f, 90f, () => b.Gable(0f, 0f, 0f, 19f, 12.4f, 5f, roof, wall));
                        b.Hall(0f, -0.5f, -8.9f, 6f, 15f, 6f, wall);
                        b.Taper(0f, 14.5f, -8.9f, 6.8f, 6.8f, 8f, 0.1f, 0.1f, roof);
                        b.Cross(0f, 22.3f, -8.9f, 1.8f, b.Paint(0xD9B24A));
                        foreach (float side in new[] { -1f, 1f })
                            for (float along = -3f; along < 11f; along += 4.5f)
                                b.Box(side * 5.5f, 2f, along, 0.12f, 3f, 1.1f, b.Paint(0x3A444C), -1, 0f, false);
                        b.Box(0f, 0f, -11.9f, 1.8f, 2.9f, 0.12f, b.Paint(0x3A2E26), -1, 0f, false);
                    });
                    return;
            }
        }

        /// <summary>
        /// Large steps of stone with a small house on top
        /// </summary>
        private static void Temple(CityBuilder b, Nature nature, float x, float z, float size)
        {
            int stone = b.Stone(0x9A9A80), moss = nature.Rock;
            b.Landmark(x, z, 0f, size, size, () =>
            {
                for (int i = 0; i < 4; i++)
                    b.Box(0f, i * 1.8f - 0.6f, 0f, size * (1f - i * 0.2f), 2.4f, size * (1f - i * 0.2f), stone, i % 2 == 0 ? moss : stone);
                // Stairs at the front and the back
                foreach (float turned in new[] { 0f, 180f })
                    b.At(0f, 0f, 0f, turned, () => b.Ramp(0f, 0f, -size * 0.43f, 3.4f, 7.2f, size * 0.46f, stone));
                float w = size * 0.13f;
                foreach (float sx in new[] { -w, w })
                    foreach (float sz in new[] { -w, w })
                        b.Box(sx, 7.2f, sz, 0.8f, 2.7f, 0.8f, stone);
                b.Box(0f, 9.9f, 0f, size * 0.36f, 0.6f, size * 0.36f, stone, moss);
                b.Taper(0f, 10.5f, 0f, size * 0.3f, size * 0.3f, 1.8f, size * 0.12f, size * 0.12f, stone, moss);
            });
        }

        private static void Lumber(CityBuilder b, Nature nature, float x, float z)
        {
            int bark = b.Material(CityTexture.Bark, 0x7A5C44, 0x54402E, 0.9f), cut = b.Paint(0xD0AE7C);
            b.Landmark(x, z, 0f, 26f, 14f, () =>
            {
                // An open shed
                foreach (float sx in new[] { -11f, -3.7f, 3.7f, 11f })
                    foreach (float sz in new[] { -5.5f, 5.5f })
                        b.Box(sx, 0f, sz, 0.35f, 4.2f, 0.35f, nature.Wood);
                b.Gable(0f, 4.2f, 0f, 25f, 14f, 2.6f, nature.Houses.Roofs[0], nature.Wood);
                for (int i = 0; i < 3; i++)
                    b.Box(-7f + i * 7f, 0f, 2.6f, 4.6f, 1f + i % 2 * 0.5f, 1.6f, b.Planks(0xC9A878));
                b.Box(0f, 0f, -2f, 5f, 0.9f, 1.3f, b.Paint(0x6E7478));
            });
            foreach (var spot in new[] { new V3(x - 22f, 20f, z + 8f), new V3(x + 24f, 100f, z + 2f), new V3(x + 22f, 80f, z + 18f), new V3(x - 24f, 95f, z + 22f) })
            {
                b.OnGround(spot.X, spot.Z, spot.Y, () =>
                {
                    for (int row = 0; row < 3; row++)
                        for (int i = 0; i < 4 - row; i++)
                            b.At((i - (3 - row) / 2f) * 0.95f, 0.45f + row * 0.8f, 0f, 0f, () => Log(b, 6f, 0.47f, bark, cut));
                    b.Solid(0f, 0f, 0f, 3.6f, 1.1f, 6f);
                    b.Solid(0f, 1.1f, 0f, 1.9f, 1f, 6f);
                });
                b.MarkProp(spot.X, spot.Z, 4.4f, 6.6f, spot.Y);
            }
        }

        /// <summary>
        /// A trunk that lies along Z
        /// </summary>
        private static void Log(CityBuilder b, float length, float radius, int bark, int cut)
        {
            const int SIDES = 7;
            V3 P(int i, float z) => new V3(CityMath.Cos(i * 360f / SIDES) * radius, CityMath.Sin(i * 360f / SIDES) * radius, z);
            for (int i = 0; i < SIDES; i++)
            {
                b.Panel(P(i + 1, -length / 2f), P(i + 1, length / 2f), P(i, length / 2f), P(i, -length / 2f), bark);
                b.Panel(new V3(0f, 0f, -length / 2f), P(i + 1, -length / 2f), P(i + 1, -length / 2f), P(i, -length / 2f), cut);
                b.Panel(new V3(0f, 0f, length / 2f), P(i, length / 2f), P(i, length / 2f), P(i + 1, length / 2f), cut);
            }
        }

        private static void Depot(CityBuilder b, float x, float z)
        {
            int steel = b.Corrugated(0x7E8C74), dark = b.Paint(0x3E463C);
            b.Landmark(x, z, 0f, 30f, 14f, () =>
            {
                b.Hall(0f, -0.5f, 0f, 28f, 6f, 13f, steel, b.Corrugated(0x8C9490));
                foreach (float at in new[] { -8f, 0f, 8f })
                    b.Box(at, 0f, -6.5f, 3.6f, 3.4f, 0.12f, dark, -1, 0f, false);
            });
            foreach (var spot in new[] { new V3(x - 26f, 0f, z + 14f), new V3(x + 26f, 20f, z + 12f), new V3(x + 30f, 90f, z + 30f) })
                b.Container(spot.X, spot.Z, spot.Y, b.Random.Pick(0xA33D2E, 0x2F5E86, 0x3E7350), 1);
            // Tanks for fuel
            foreach (float side in new[] { -1f, 1f })
                b.Landmark(x + side * 24f, z - 8f, 0f, 9f, 9f, () => b.Round(0f, -0.5f, 0f, 14, b.Paint(0xC9CCC4), true, 4f, 0f, 4f, 6f, 0.3f, 7.2f));
        }

        private static void Barn(CityBuilder b, Nature nature, float x, float z, float yaw)
        {
            int wall = nature.Kind == FieldKind.Desert ? b.Plaster(0xC9A676) : b.Planks(0x9A4A38);
            b.Landmark(x, z, yaw, 20f, 13f, () =>
            {
                b.Hall(0f, -0.5f, 0f, 19f, 6.5f, 12f, wall);
                b.Gable(0f, 6f, 0f, 20f, 13.2f, 4f, nature.Houses.Roofs[0], wall);
                b.Box(0f, 0f, -6f, 4f, 3.6f, 0.12f, b.Paint(0x3A2A22), -1, 0f, false);
            });
            int straw = b.Planks(0xD0B060);
            for (int i = 0; i < 7; i++)
            {
                float px = x + 14f + i % 4 * 3f, pz = z - 3f + i / 4 * 4f;
                if (!b.IsFree(px, pz, 2.4f, 2.4f, 0f))
                    continue;
                b.OnGround(px, pz, 0f, () => b.Cylinder(0f, -0.1f, 0f, 1f, 1.5f, straw, 10));
                b.MarkProp(px, pz, 2.4f, 2.4f);
            }
        }

        private static void Hut(CityBuilder b, Nature nature, float x, float z)
        {
            if (b.IsFree(x, z, 11f, 9f, 0f))
                b.House(nature.Houses, x, z, 11f, 9f, CityBuilder.Direction(x, z, 0f, 0f) + 180f, 1);
        }

        private static void Bunker(CityBuilder b, float x, float z, float yaw)
        {
            int concrete = b.Concrete(0x9C9A90);
            b.Landmark(x, z, yaw, 10f, 8f, () =>
            {
                // Open towards the land, with a slit towards the sea
                b.Box(0f, -1f, -3.6f, 10f, 2.2f, 0.8f, concrete);
                b.Box(0f, 1.9f, -3.6f, 10f, 1f, 0.8f, concrete);
                foreach (float side in new[] { -4.6f, 4.6f })
                    b.Box(side, -1f, 0f, 0.8f, 3.9f, 8f, concrete);
                foreach (float side in new[] { -3.1f, 3.1f })
                    b.Box(side, -1f, 3.6f, 3.8f, 3.9f, 0.8f, concrete);
                b.Box(0f, 2.9f, 0f, 11f, 0.9f, 9f, concrete);
            });
        }

        private static void Lighthouse(CityBuilder b, float x, float z)
        {
            int white = b.Plaster(0xEFEBE0), red = b.Paint(0xB5322B), dark = b.Paint(0x3A4046);
            b.Landmark(x, z, 0f, 12f, 12f, () =>
            {
                b.Hall(0f, -0.5f, 0f, 9f, 4.5f, 9f, white);
                b.Round(0f, 4f, 0f, 16, white, true, 3.2f, 0f, 2.9f, 6f);
                b.Round(0f, 10f, 0f, 16, red, true, 2.9f, 0f, 2.6f, 5f);
                b.Round(0f, 15f, 0f, 16, white, true, 2.6f, 0f, 2.3f, 5f, 3.3f, 5.2f, 3.3f, 5.6f);
                b.Round(0f, 20.6f, 0f, 10, b.Paint(0xF6EBC4), true, 1.6f, 0f, 1.6f, 2.4f);
                b.Round(0f, 23f, 0f, 12, red, true, 2.4f, 0f, 0.2f, 1.8f);
                for (int i = 0; i < 8; i++)
                    b.Box(CityMath.Sin(i * 45f) * 1.7f, 20.6f, CityMath.Cos(i * 45f) * 1.7f, 0.14f, 2.4f, 0.14f, dark, -1, 0f, false);
                b.Box(0f, 0f, -4.5f, 1.4f, 2.6f, 0.12f, dark, -1, 0f, false);
            });
        }

        private static void Radio(CityBuilder b, float x, float z)
        {
            b.Landmark(x, z, 0f, 9f, 9f, () => b.LatticeTower(new[] { b.Paint(0xB5322B), b.Paint(0xE9E6DC) }, 3, 0f, 2.6f, 0.4f, 12f, 1.5f, 0.3f, 24f, 0.8f, 0.22f, 34f, 0.2f, 0.14f));
        }

        #endregion

        /// <summary>
        /// Houses, trees, stones and things to hide behind.
        /// </summary>
        private static void Finish(CityBuilder b, Nature nature, int seed, Func<float, float, bool> isLand, int trees = 0)
        {
            b.Houses();
            b.Streets(0f);
            bool isJungle = nature.Kind == FieldKind.Jungle, isDesert = nature.Kind == FieldKind.Desert;
            // The trees stand in woods, with open ground between them.
            float Woods(float x, float z) => CityMath.Fractal(x / 48f, z / 48f, seed + 11, 2);
            if (trees == 0)
                trees = isJungle ? 3600 : isDesert ? 300 : 2600;
            float thick = isJungle ? 0.38f : isDesert ? 0.56f : 0.5f;
            b.Scatter(trees, 0f, 0f, 335f, isJungle ? 3f : 3.5f, (x, z) => b.Tree(CityTree.Round, x, z, b.Random.Range(0.85f, 1.35f)), (x, z) => isLand(x, z) && (Woods(x, z) > thick || Round(x, z, 0f, 0f) > 285f));
            b.Scatter(isDesert ? 160 : 260, 0f, 0f, 330f, 4f, (x, z) => b.Tree(CityTree.Bush, x, z, b.Random.Range(0.8f, 1.4f)), isLand);
            b.Scatter(isDesert ? 260 : 130, 0f, 0f, 340f, 5f, (x, z) => b.Boulder(x, z, b.Random.Range(0.8f, isDesert ? 2.8f : 1.9f), nature.Rock), isLand);
        }
    }

    public static class SeaIslands
    {
        public static CityMap Build() => Battlefield.Islands("sea_islands", "Island Sea", 1805);
    }

    public static class FieldJungle
    {
        public static CityMap Build() => Battlefield.Field("field_jungle", "Jungle", 1942, FieldKind.Jungle);
    }

    public static class FieldDesert
    {
        public static CityMap Build() => Battlefield.Field("field_desert", "Desert", 1941, FieldKind.Desert);
    }

    public static class FieldTemperate
    {
        public static CityMap Build() => Battlefield.Field("field_temperate", "Countryside", 1815, FieldKind.Temperate);
    }

    public static class FieldSnow
    {
        public static CityMap Build() => Battlefield.Field("field_snow", "Snowfield", 1812, FieldKind.Snow);
    }

    public static class CoastTemperate
    {
        public static CityMap Build() => Battlefield.Coast("coast_temperate", "Green Coast", 1944, FieldKind.Temperate);
    }

    public static class CoastDesert
    {
        public static CityMap Build() => Battlefield.Coast("coast_desert", "Desert Coast", 1917, FieldKind.Desert);
    }

    public static class CoastJungle
    {
        public static CityMap Build() => Battlefield.Coast("coast_jungle", "Jungle Coast", 1943, FieldKind.Jungle);
    }

    public static class CoastSnow
    {
        public static CityMap Build() => Battlefield.Coast("coast_snow", "Frozen Coast", 1939, FieldKind.Snow);
    }
}

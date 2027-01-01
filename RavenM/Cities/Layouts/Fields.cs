using System;
using System.Collections.Generic;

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
                        b.Grows(CityTree.Round, CityTree.Acacia, CityTree.Cactus, CityTree.Acacia, CityTree.DatePalm);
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
                        b.Grows(CityTree.Round, CityTree.Fir, CityTree.Fir, CityTree.Fir, CityTree.Fir, CityTree.Fir, CityTree.Bare);
                        b.Grows(CityTree.Bush, CityTree.Bare, CityTree.Fir);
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
                        b.Grows(CityTree.Round, CityTree.Giant, CityTree.Giant, CityTree.Giant, CityTree.Oak, CityTree.Oak, CityTree.Oak, CityTree.Oak, CityTree.Palm, CityTree.Banyan);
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
                        b.Grows(CityTree.Round, CityTree.Oak, CityTree.Oak, CityTree.Oak, CityTree.Fir, CityTree.Fir, CityTree.Birch);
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
        /// Everything that has to stay open and rather flat. The mountains rise in between.
        /// </summary>
        private class Valleys
        {
            private readonly List<float[]> ways = new List<float[]>();
            private readonly List<V3> places = new List<V3>();

            public void Way(params float[] spots) => ways.Add(spots);
            public void Place(float x, float z, float radius) => places.Add(new V3(x, radius, z));

            /// <returns>how far the closest of them is away, in meters</returns>
            public float Away(float x, float z)
            {
                float best = 1000f;
                foreach (var way in ways)
                {
                    for (int i = 0; i + 3 < way.Length; i += 2)
                        best = Math.Min(best, CityMath.DistanceToLine(x, z, way[i], way[i + 1], way[i + 2], way[i + 3], out _));
                }
                foreach (var place in places)
                    best = Math.Min(best, Math.Max(0f, Round(x, z, place.X, place.Z) - place.Y));
                return best;
            }

            public void Roads(CityBuilder b, int surface)
            {
                foreach (var way in ways)
                    b.Road(7f, null, surface, -1, way);
            }
        }

        /// <summary>
        /// The mountains of a landscape. `away` is how far the next road or place is.
        /// </summary>
        private static float Mountains(FieldKind kind, float x, float z, float away, int seed)
        {
            float Ridges(float size, int other) => 1f - Math.Abs(2f * CityMath.Fractal(x / size, z / size, seed + other, 3) - 1f);
            float rim = CityMath.Smooth(232f, 352f, Round(x * 0.95f, z, 0f, 0f)) * CityMath.Smooth(6f, 62f, away);
            if (kind == FieldKind.Desert)
            {
                // Table mountains with steep sides and steps in them
                float field = CityMath.Fractal(x / 52f, z / 52f, seed + 21, 3) + 0.14f * rim, edge = CityMath.Smooth(11f, 30f, away);
                float mesa = 15f * CityMath.Smooth(0.45f, 0.49f, field * edge) + 13f * CityMath.Smooth(0.52f, 0.56f, field * edge) + 20f * rim * CityMath.Smooth(0.58f, 0.62f, field);
                float dunes = 7f * Ridges(38f, 5) * CityMath.Smooth(6f, 30f, away);
                return mesa + dunes * (1f - CityMath.Smooth(0f, 12f, mesa)) + rim * 22f;
            }
            float high = kind == FieldKind.Snow ? 34f : kind == FieldKind.Jungle ? 30f : 31f;
            float ridge = kind == FieldKind.Jungle ? CityMath.Smooth(0.3f, 0.62f, CityMath.Fractal(x / 40f, z / 40f, seed + 21, 3)) : Ridges(84f, 21);
            float rough = kind == FieldKind.Snow ? 9f : 5f;
            return CityMath.Smooth(4f, 56f, away) * (high * (0.3f + 0.75f * ridge * ridge) + rough * CityMath.Fractal(x / 15f, z / 15f, seed + 9, 2))
                + rim * (kind == FieldKind.Jungle ? 48f : 72f) * (0.45f + 0.75f * Ridges(85f, 33));
        }

        /// <summary>
        /// Bare rock on steep ground, and snow on the highest mountains.
        /// </summary>
        private static void Cliffs(CityBuilder b, Nature nature)
        {
            bool isJungle = nature.Kind == FieldKind.Jungle;
            if (nature.Kind == FieldKind.Temperate)
                b.Cover(b.Material(CityTexture.Snow, 0xE9EEF3, 0xD3DCE6, 10f), (x, z, h) => h > 74f + 12f * CityMath.Fractal(x / 20f, z / 20f, 5, 2));
            b.Cover(nature.Rock, (x, z, h) => h > 6f && Steep(b, x, z) > (isJungle ? 1.3f : nature.Kind == FieldKind.Desert ? 0.62f : 1.05f) + 0.25f * (CityMath.Fractal(x / 9f, z / 9f, 77, 2) - 0.5f));
        }

        /// <returns>1 for 45 degrees</returns>
        private static float Steep(CityBuilder b, float x, float z)
        {
            const float STEP = 1.8f;
            float along = b.Height(x + STEP, z) - b.Height(x - STEP, z), across = b.Height(x, z + STEP) - b.Height(x, z - STEP);
            return (float)Math.Sqrt(along * along + across * across) / (2f * STEP);
        }

        /// <summary>
        /// A battle on land: lanes through the woods with mountains between them, and a river or a dry valley in the south of the middle.
        /// </summary>
        public static CityMap Field(string id, string name, int seed, FieldKind kind)
        {
            var b = new CityBuilder(id, name, seed);
            var nature = new Nature(b, kind);
            const float HALF = 11f;
            bool hasWater = kind == FieldKind.Temperate || kind == FieldKind.Jungle;
            float River(float x) => -66f + 15f * CityMath.Sin(x * 1.1f + 90f);
            float Bank(float x, float z) => Math.Abs(z - River(x));

            var open = new Valleys();
            open.Way(-BASE, 0f, -120f, 14f, -50f, 24f, 0f, 20f, 50f, 24f, 120f, 14f, BASE, 0f);
            open.Way(-BASE, 0f, -152f, 76f, -84f, 124f, -40f, 146f, 0f, 150f, 40f, 146f, 84f, 124f, 152f, 76f, BASE, 0f);
            open.Way(0f, 150f, 14f, 112f, -8f, 70f, 0f, 20f);
            open.Way(0f, 20f, 0f, River(0f) + 22f);
            foreach (float side in new[] { -1f, 1f })
            {
                open.Way(side * BASE, 0f, side * 152f, -14f, side * 112f, River(side * 112f) + 22f);
                open.Way(side * 112f, River(side * 112f) - 22f, side * 84f, -146f, 0f, -142f);
                open.Place(side * (BASE + 14f), 0f, 54f);
                open.Place(side * 84f, -160f, 30f);
                open.Place(side * 90f, 136f, 24f);
            }
            open.Way(0f, River(0f) - 22f, 0f, -142f);
            open.Place(0f, 22f, 26f);
            open.Place(0f, 156f, 16f);

            b.Landscape((x, z) =>
            {
                float bank = Bank(x, z), away = Math.Min(open.Away(x, z), Math.Max(0f, bank - HALF));
                float ground = 5.5f + 4f * CityMath.Fractal(x / 60f, z / 60f, seed, 2) * CityMath.Smooth(16f, 60f, bank) + Mountains(kind, x, z, away, seed);
                // The lookout is on a mountain that roads lead up to.
                ground += 19f * CityMath.Smooth(84f, 16f, Round(x, z, 0f, 158f));
                float low = hasWater ? -4f : kind == FieldKind.Snow ? 3.4f : 2f;
                return CityMath.Lerp(low, ground, CityMath.Smooth(HALF - 5f, HALF + (hasWater ? 5f : 11f), bank));
            }, nature.Ground);
            Cliffs(b, nature);
            b.Cover(hasWater ? nature.Bed : kind == FieldKind.Snow ? b.Material(CityTexture.Snow, 0xB4CCDA, 0xCBDCE6, 14f) : nature.Path, (x, z, h) => Bank(x, z) < (hasWater ? HALF + 3f : HALF - 2f));
            if (kind == FieldKind.Desert)
                b.Cover(nature.Crops, (x, z, h) => Round(x, z, 0f, 22f) < 31f && Round(x, z, 0f, 22f) > 17f);
            b.Horizon(nature.Ground, nature.Houses);
            b.NoDistantHouses = (x, z) => true;
            b.Wild = (x, z) => true;

            open.Roads(b, nature.Path);
            foreach (float x in new[] { -112f, 0f, 112f })
            {
                if (hasWater)
                    b.Bridge(x, River(x) + 20f, x, River(x) - 20f, 8f, 1f, nature.Wood, b.Paint(0x6B5238), 1f, false);
                else
                    b.Road(7f, null, nature.Path, -1, x, River(x) + 22f, x, River(x) - 22f);
            }

            int west = b.Point("West Camp", -BASE, 0f, 0, 15f, 18f, 90f);
            int east = b.Point("East Camp", BASE, 0f, 1, 15f, 18f, 90f);
            int middle = b.Point(kind == FieldKind.Desert ? "Oasis" : kind == FieldKind.Snow ? "Hunters' Camp" : kind == FieldKind.Jungle ? "Clearing" : "Hamlet", 0f, 22f, -1, 12f);
            int lodge = b.Point(kind == FieldKind.Desert ? "Canyon" : kind == FieldKind.Jungle ? "Ranger Hut" : "Lodge", -84f, 126f, -1, 12f);
            int holy = b.Point(kind == FieldKind.Jungle ? "Temple" : kind == FieldKind.Desert ? "Mosque" : "Chapel", 84f, 126f, -1, 12f);
            int lookout = b.Point("Lookout", 0f, 154f, -1, 12f);
            int mill = b.Point(kind == FieldKind.Snow ? "Sawmill" : kind == FieldKind.Desert ? "Trading Post" : "Lumber Yard", -84f, -146f, -1, 12f);
            int depot = b.Point("Depot", 84f, -146f, -1, 12f);
            b.Link(west, middle, west, lodge, west, mill, east, middle, east, holy, east, depot, middle, lookout, lodge, lookout, holy, lookout, middle, mill, middle, depot, mill, depot);

            Camp(b, nature, -BASE, 0f, 1f);
            Camp(b, nature, BASE, 0f, -1f);
            Holy(b, nature, 92f, 150f);
            Lumber(b, nature, -84f, -168f);
            Depot(b, 84f, -170f);
            Radio(b, 7f, 170f);
            b.Camp(-9f, 168f, 200f);
            Hut(b, nature, -98f, 146f, -84f, 126f);
            Hut(b, nature, -22f, 36f, 0f, 22f);
            Hut(b, nature, 23f, 38f, 0f, 22f);
            if (kind != FieldKind.Snow)
                Hut(b, nature, 25f, 6f, 0f, 22f);
            b.Vehicles(middle, CityVehicleType.Jeep);
            b.Vehicles(lookout, CityVehicleType.Quad);
            b.Turret(CityTurretType.MachineGun, -6f, 140f, 200f);
            b.Turret(CityTurretType.AntiTank, 9f, 141f, 170f);
            b.Turret(CityTurretType.MachineGun, 0f, 38f, 0f);
            b.Turret(CityTurretType.MachineGun, -70f, -138f, 30f);
            b.Turret(CityTurretType.MachineGun, 70f, -138f, 330f);
            Finish(b, nature, seed, (x, z) => Bank(x, z) > HALF + 6f, open.Away);

            b.Map.Radius = 292f;
            b.Map.Sky = SkyOf(kind);
            b.Map.Eye = new V3(-10f, 58f, 150f);
            b.Map.Target = new V3(-14f, 20f, 20f);
            return b.Finish();
        }

        /// <summary>
        /// A battle along a beach below mountains. The sea is in the south, and both sides have their own pier.
        /// </summary>
        public static CityMap Coast(string id, string name, int seed, FieldKind kind)
        {
            var b = new CityBuilder(id, name, seed);
            var nature = new Nature(b, kind);
            float Shore(float x) => -46f + 9f * CityMath.Sin(x * 2.3f + 90f) - 16f * CityMath.Smooth(70f, 0f, Math.Abs(x));

            var open = new Valleys();
            open.Way(-BASE, 14f, -130f, 8f, -60f, 4f, 0f, 2f, 60f, 4f, 130f, 8f, BASE, 14f);
            open.Way(-BASE, 14f, -140f, 64f, -62f, 88f, 0f, 92f, 62f, 88f, 140f, 64f, BASE, 14f);
            open.Way(-BASE, 14f, -182f, 104f, -104f, 176f, 0f, 190f, 104f, 176f, 182f, 104f, BASE, 14f);
            open.Way(0f, 92f, -16f, 140f, 0f, 190f);
            open.Way(0f, 2f, 0f, 92f);
            foreach (float side in new[] { -1f, 1f })
            {
                open.Place(side * (BASE + 14f), 14f, 54f);
                open.Place(side * 104f, 182f, 26f);
            }
            open.Place(0f, 92f, 28f);
            open.Place(0f, 194f, 16f);

            b.Landscape((x, z) =>
            {
                float inland = z - Shore(x), away = Math.Min(open.Away(x, z), Math.Max(0f, inland - 30f));
                float ground = 5.2f + 3f * CityMath.Fractal(x / 60f, z / 60f, seed, 2) * CityMath.Smooth(26f, 80f, inland) + Mountains(kind, x, z, away, seed);
                ground += 20f * CityMath.Smooth(92f, 16f, Round(x, z, 0f, 196f));
                return CityMath.Lerp(-12f, ground, CityMath.Smooth(-34f, 22f, inland));
            }, nature.Ground);
            Cliffs(b, nature);
            b.Cover(nature.Beach, (x, z, h) => z - Shore(x) < 17f + 4f * CityMath.Sin(x * 7f));
            b.Cover(nature.Bed, (x, z, h) => h < -1.5f);
            b.Horizon(nature.Ground, nature.Houses);
            b.NoDistantHouses = (x, z) => true;
            b.Wild = (x, z) => true;
            open.Roads(b, nature.Path);

            int west = b.Point("West Landing", -BASE, 14f, 0, 15f, 18f, 150f);
            int east = b.Point("East Landing", BASE, 14f, 1, 15f, 18f, 150f);
            int beach = b.Point("Beach", 0f, -14f, -1, 12f, 20f);
            int valley = b.Point(kind == FieldKind.Desert ? "Oasis" : kind == FieldKind.Jungle ? "Clearing" : "Valley", 0f, 92f, -1, 12f);
            int holy = b.Point(kind == FieldKind.Jungle ? "Temple" : kind == FieldKind.Desert ? "Mosque" : "Chapel", -104f, 176f, -1, 12f);
            int light = b.Point("Lighthouse", 104f, 176f, -1, 12f);
            int lookout = b.Point("Lookout", 0f, 194f, -1, 12f);
            b.Link(west, beach, east, beach, west, valley, east, valley, west, holy, east, light, beach, valley, valley, lookout, holy, lookout, light, lookout);
            b.LinkByWater(west, beach, east, beach);

            Camp(b, nature, -BASE, 14f, 1f);
            Camp(b, nature, BASE, 14f, -1f);
            foreach (float side in new[] { -1f, 1f })
                Harbor(b, side * (BASE - 4f), Shore(side * BASE) + 2f, side);
            Holy(b, nature, -98f, 202f);
            Lighthouse(b, 118f, 196f);
            Radio(b, 8f, 211f);
            b.Camp(-9f, 208f, 200f);
            foreach (float side in new[] { -1f, 1f })
            {
                Bunker(b, side * 46f, -14f, 0f);
                b.Turret(CityTurretType.MachineGun, side * 24f, -26f, 180f);
                Hut(b, nature, side * 22f, 106f, 0f, 92f);
            }
            b.Turret(CityTurretType.AntiTank, 9f, -4f, 180f);
            b.Turret(CityTurretType.MachineGun, -7f, 181f, 180f);
            b.Vehicles(valley, CityVehicleType.Jeep);
            b.Vehicles(lookout, CityVehicleType.Quad);
            // What should have kept boats away
            for (int i = 0; i < 26; i++)
            {
                float x = -130f + i * 10.4f + b.Random.Range(-2f, 2f), z = Shore(x) + b.Random.Range(-3f, 4f);
                if (b.IsFree(x, z, 5f, 3f, 0f, 255, -1.5f))
                    b.Hedgehogs(x, z, b.Random.Range(0f, 180f));
            }
            foreach (var spot in new[] { new V3(-90f, 30f, -150f), new V3(84f, 200f, -176f) })
                b.SailBoat(spot.X, spot.Z, spot.Y);
            Finish(b, nature, seed, (x, z) => z - Shore(x) > 22f, open.Away);
            b.Scatter(40, 0f, -20f, 230f, 4f, (x, z) => b.Tree(CityTree.Palm, x, z, 1f), (x, z) => (kind == FieldKind.Jungle || kind == FieldKind.Desert) && z - Shore(x) < 24f && z - Shore(x) > 10f);

            b.Map.Radius = 292f;
            b.Map.Sky = SkyOf(kind);
            b.Map.Eye = new V3(-120f, 40f, -110f);
            b.Map.Target = new V3(10f, 16f, 50f);
            return b.Finish();
        }

        /// <summary>
        /// A battle between two fleets in the open sea. Both start on a large ship, and everything else is reached by boat or helicopter.
        /// </summary>
        /// <param name="isLarge">For large battles: as large as the ground can be in the game, and each side has three ships at anchor</param>
        public static CityMap OpenSea(string id, string name, int seed, bool isLarge = false)
        {
            // The small one has the largest size of the game's own maps.
            var b = new CityBuilder(id, name, seed, isLarge ? 4096 : 2048, isLarge ? 2049 : 1025);
            var nature = new Nature(b, FieldKind.Jungle);
            const float DEEP = -13.5f, SUPPLIES = 640f;
            // Not twice as far as on the small one, as it would take too long until the fleets meet.
            float fleet = isLarge ? 1300f : 820f;
            V3 lightAt = new V3(260f, 0f, 620f), wreckAt = new V3(-260f, 0f, -620f), north = new V3(-330f, 0f, 360f), south = new V3(330f, 0f, -360f);
            if (isLarge)
            {
                lightAt = new V3(420f, 0f, 1180f);
                wreckAt = new V3(-420f, 0f, -1180f);
                north = new V3(-430f, 0f, 560f);
                south = new V3(430f, 0f, -560f);
            }
            // X, Z and radius of the islands. The last two numbers are the height and how long they are.
            // Only the first two are fought over, and the others are far away from every route.
            var isles = new[]
            {
                new[] { lightAt.X - 8f, lightAt.Z + 9f, 60f, 15f, 1.5f }, new[] { wreckAt.X, wreckAt.Z, 54f, 4f, 1.6f },
                new[] { -610f, 850f, 74f, 46f, 1.4f }, new[] { 640f, -860f, 78f, 50f, 1.3f }, new[] { 860f, 800f, 58f, 38f, 1.1f }, new[] { -850f, -800f, 60f, 40f, 1.2f },
            };
            if (isLarge)
            {
                isles = new[]
                {
                    new[] { lightAt.X - 8f, lightAt.Z + 9f, 60f, 15f, 1.5f }, new[] { wreckAt.X, wreckAt.Z, 54f, 4f, 1.6f },
                    new[] { -1380f, 1690f, 130f, 88f, 1.4f }, new[] { 1420f, -1700f, 140f, 94f, 1.3f }, new[] { 1720f, 1560f, 104f, 66f, 1.1f }, new[] { -1710f, -1580f, 110f, 72f, 1.2f },
                    new[] { -250f, 1800f, 84f, 52f, 1.5f }, new[] { 290f, -1810f, 78f, 48f, 1.6f },
                };
            }
            float Land(float x, float z, out float high)
            {
                float most = -1000f;
                high = 0f;
                if (!Array.Exists(isles, i => Math.Abs(x - i[0]) < i[2] * i[4] + 60f && Math.Abs(z - i[1]) < i[2] + 60f))
                    return most;
                // The coast isn't round.
                float wx = x + 34f * (CityMath.Fractal(x / 34f, z / 34f, seed, 3) - 0.5f), wz = z + 34f * (CityMath.Fractal(x / 34f, z / 34f, seed + 50, 3) - 0.5f);
                foreach (var isle in isles)
                {
                    float dx = (wx - isle[0]) / isle[4], dz = (wz - isle[1]) * 1.15f, land = isle[2] - (float)Math.Sqrt(dx * dx + dz * dz);
                    if (land <= most)
                        continue;
                    most = land;
                    high = isle[3] * CityMath.Smooth(0f, isle[2] * 0.75f, land);
                }
                return most;
            }
            b.Landscape((x, z) =>
            {
                float land = Land(x, z, out float high);
                if (land < -15f)
                    return DEEP;
                float ground = 2.2f + high * (0.55f + 0.9f * CityMath.Fractal(x / 17f, z / 17f, seed + 7, 3));
                // Level ground for the two that people fight for
                ground = CityMath.Lerp(ground, 4.6f, CityMath.Smooth(38f, 20f, Round(x, z, lightAt.X, lightAt.Z)));
                ground = CityMath.Lerp(ground, 3f, CityMath.Smooth(38f, 20f, Round(x, z, wreckAt.X, wreckAt.Z)));
                return CityMath.Lerp(DEEP, ground, CityMath.Smooth(-15f, 4f, land));
            }, nature.Ground);
            b.Cover(nature.Beach, (x, z, h) => h < 3.4f);
            b.Cover(nature.Rock, (x, z, h) => h > -2f && Steep(b, x, z) > 0.62f || h > -4f && Land(x, z, out float high) < 9f && high > 6f);
            b.Cover(nature.Bed, (x, z, h) => h < -4f);
            b.Horizon(nature.Bed, nature.Houses);
            b.NoDistantHouses = (x, z) => true;
            b.Wild = (x, z) => true;

            int west = b.Point("West Fleet", -fleet, 0f, 0, 2f, 34f, 120f);
            int east = b.Point("East Fleet", fleet, 0f, 1, 2f, 34f, 120f);
            int rig = b.Point("Oil Rig", 0f, 0f, -1, 2f, 52f, 74f);
            int northFort = b.Point("North Fort", north.X, north.Z, -1, 2f, 42f, 62f);
            int southFort = b.Point("South Fort", south.X, south.Z, -1, 2f, 42f, 62f);
            int light = b.Point("Lighthouse Rock", lightAt.X, lightAt.Z, -1, 9f, 44f, 72f);
            int wreck = b.Point("Shipwreck", wreckAt.X, wreckAt.Z, -1, 9f, 44f, 72f);
            b.LinkByWater(west, northFort, west, rig, west, wreck, northFort, rig, northFort, light, rig, light, rig, wreck, rig, southFort, wreck, southFort, east, southFort, east, rig, east, light);
            foreach (float side in new[] { -fleet, fleet })
            {
                foreach (float z in isLarge ? new[] { 0f, SUPPLIES, -SUPPLIES } : new[] { 0f })
                    b.Map.Areas.Add(new CityBox { Center = new V3(side, 0f, z), Size = new V3(120f, 0f, 260f) });
            }
            foreach (var spot in new[] { new V3(0f, 0f, 0f), north, south })
                b.Map.Areas.Add(new CityBox { Center = spot, Size = new V3(170f, 0f, 170f) });
            foreach (var spot in new[] { lightAt, wreckAt })
                b.Map.Areas.Add(new CityBox { Center = spot, Size = new V3(250f, 0f, 190f) });

            Flagship(b, west, -fleet, 0f, 1f);
            Flagship(b, east, fleet, 0f, -1f);
            if (isLarge)
            {
                int westNorth = b.Point("West Supply Ship", -fleet, SUPPLIES, 0, 2f, 34f, 120f), westSouth = b.Point("West Tender", -fleet, -SUPPLIES, 0, 2f, 34f, 120f);
                int eastNorth = b.Point("East Tender", fleet, SUPPLIES, 1, 2f, 34f, 120f), eastSouth = b.Point("East Supply Ship", fleet, -SUPPLIES, 1, 2f, 34f, 120f);
                b.LinkByWater(west, westNorth, west, westSouth, east, eastNorth, east, eastSouth, westNorth, northFort, westNorth, light, westSouth, wreck, westSouth, southFort, eastNorth, light, eastNorth, northFort, eastSouth, southFort, eastSouth, wreck);
                SupplyShip(b, westNorth, -fleet, SUPPLIES, 1f, 0x35506B, CityVehicleType.AircraftCarrier);
                SupplyShip(b, westSouth, -fleet, -SUPPLIES, 1f, 0x4E5F4A, CityVehicleType.Battleship);
                SupplyShip(b, eastNorth, fleet, SUPPLIES, -1f, 0x6B3A35, CityVehicleType.Battleship);
                SupplyShip(b, eastSouth, fleet, -SUPPLIES, -1f, 0x5A4A3A, CityVehicleType.AircraftCarrier);
            }
            OilRig(b, rig, 0f, 0f);
            SeaFort(b, northFort, north.X, north.Z, 0f);
            SeaFort(b, southFort, south.X, south.Z, 180f);

            Lighthouse(b, lightAt.X + 8f, lightAt.Z + 14f);
            Landing(b, lightAt.X - 6f, lightAt.Z - 24f, 0f, 34f);
            b.Turret(CityTurretType.AntiTank, lightAt.X - 14f, lightAt.Z - 14f, 190f);
            b.Turret(CityTurretType.MachineGun, lightAt.X + 14f, lightAt.Z - 10f, 160f);
            Landing(b, wreckAt.X - 4f, wreckAt.Z + 24f, 180f, 38f);
            b.Turret(CityTurretType.AntiTank, wreckAt.X + 8f, wreckAt.Z + 16f, 10f);
            b.Turret(CityTurretType.MachineGun, wreckAt.X - 16f, wreckAt.Z + 14f, 340f);
            Wreck(b, wreckAt.X + 28f, wreckAt.Z - 13f, 62f);
            foreach (float x in new[] { 10f, -14f })
                b.Crates(wreckAt.X + x, wreckAt.Z - 9f, x);

            bool IsLand(float x, float z) => b.Height(x, z) > 1.6f;
            foreach (var isle in isles)
            {
                float x0 = isle[0], z0 = isle[1], reach = isle[2] * isle[4] + 20f;
                int count = (int)(isle[2] * isle[4]);
                b.Scatter(count * 6, x0, z0, reach, 3.4f, (x, z) => b.Tree(CityTree.Round, x, z, b.Random.Range(0.7f, 1.05f)), (x, z) => b.Height(x, z) > 5f && Steep(b, x, z) < 0.9f && b.Random.Chance(0.7f));
                b.Scatter(count * 3, x0, z0, reach, 4f, (x, z) => b.Tree(CityTree.Palm, x, z, 1f), (x, z) => IsLand(x, z) && b.Height(x, z) < 5f && b.Random.Chance(0.4f));
                b.Scatter(count, x0, z0, reach, 3f, (x, z) => b.Tree(CityTree.Bush, x, z, b.Random.Range(0.7f, 1.2f)), IsLand);
                b.Scatter(count / 2, x0, z0, reach, 4f, (x, z) => b.Boulder(x, z, b.Random.Range(0.9f, 2.6f), nature.Rock), IsLand);
            }

            b.Map.Radius = isLarge ? 1960f : 980f;
            b.Map.BoatRadius = 5f;
            b.Map.Sky = new CitySky { Sun = 0xFFE9C4, SunPitch = 34f, SunYaw = 215f, Sky = 0x86ADD0, Equator = 0x9AACB4, Ground = 0x56666C, Fog = 0xC2D5E0, FogDensity = isLarge ? 0.0004f : 0.0006f };
            b.Map.Eye = isLarge ? new V3(-1165f, 52f, 455f) : new V3(-84f, 40f, -76f);
            b.Map.Target = isLarge ? new V3(-1282f, 6f, 650f) : new V3(0f, 10f, 0f);
            return b.Finish();
        }

        #region At sea

        /// <summary>
        /// A way down from a deck to the water: a ramp along the side and a pontoon that boats lie at. Local, and goes towards negative Z.
        /// </summary>
        /// <param name="x">The edge of the deck</param>
        /// <param name="outwards">1 when the sea is at positive X</param>
        /// <param name="strip">How far the pontoon goes on next to the ramp, for ships that lie there</param>
        private static void Gangway(CityBuilder b, float x, float outwards, float top, float from, float length, float pontoon, float strip = 0f)
        {
            const float WIDE = 3.6f, LOW = 0.9f;
            int steel = b.Paint(0x6E757A), planks = b.Planks(0x8C7A62), yellow = b.Paint(0xD9A62E);
            float middle = x + outwards * WIDE / 2f;
            b.Box(middle, top - 0.5f, from + 2.5f, WIDE, 0.5f, 5f, steel);
            b.Beam(new V3(middle, LOW - 0.02f, from - length - 0.2f), new V3(middle, top, from + 0.1f), WIDE, 0.3f, steel, true, true);
            b.Box(x + outwards * 3f, LOW - 0.9f, from - length - pontoon / 2f + 4f, 6f, 0.9f, pontoon + 8f, planks);
            b.JettyOn(x + outwards * 3f, LOW, from - length - pontoon, 0f);
            if (strip > 0f)
                b.Box(x + outwards * 4.8f, LOW - 0.9f, from - length + 4f + strip / 2f, 2.4f, 0.9f, strip, planks);
            // Slopes along the outside, so that swimmers can walk out of the water. Boats land closer to the free end.
            const float DEEP = -2f, SLOPE = 7.5f, WIDTH = 1.6f;
            float beside = x + outwards * (6f + WIDTH / 2f);
            for (float along = from - length - pontoon + 10f; along + SLOPE + 1.5f <= from - length + 8f; along += 26f)
            {
                b.Box(beside, LOW - 0.3f, along + 0.75f, WIDTH, 0.3f, 1.5f, steel, planks);
                b.Beam(new V3(beside, LOW, along + 1.45f), new V3(beside, DEEP, along + 1.5f + SLOPE), WIDTH, 0.25f, steel, true, true);
                b.Box(beside + outwards * (WIDTH / 2f - 0.1f), LOW, along + 0.75f, 0.1f, 0.04f, 1.5f, yellow, -1, 0f, false);
            }
            // Rail on the outside
            b.Beam(new V3(x + outwards * (WIDE - 0.1f), LOW + 1.1f, from - length), new V3(x + outwards * (WIDE - 0.1f), top + 1.1f, from), 0.08f, 0.08f, yellow, false);
            for (float along = 0f; along <= length; along += length / 5f)
                b.Box(x + outwards * (WIDE - 0.1f), CityMath.Lerp(top, LOW, along / length), from - along, 0.08f, 1.1f, 0.08f, yellow, -1, 0f, false);
            for (float along = 3f; along < pontoon; along += 8f)
                b.Cylinder(x + outwards * 5.5f, LOW, from - length - along, 0.18f, 0.6f, steel, 6, false);
        }

        /// <summary>
        /// A pier from the land at this spot, with a pontoon and boats at its end.
        /// </summary>
        private static void Landing(CityBuilder b, float x, float z, float yaw, float length)
        {
            float top = b.Height(x, z) + 0.05f;
            int posts = b.Paint(0x6B5238);
            b.At(x, 0f, z, yaw, () =>
            {
                b.Box(0f, top - 0.5f, -length / 2f, 3.6f, 0.5f, length, b.Planks());
                for (float along = 4f; along <= length; along += 7f)
                {
                    foreach (float side in new[] { -1.5f, 1.5f })
                        b.Cylinder(side, -8f, -along, 0.3f, top + 7.4f, posts, 6, false);
                }
                Gangway(b, -1.8f, 1f, top, -length, 10f, 14f);
                b.VehicleOn(CityVehicleType.Dinghy, -5.3f, 0.4f, -length - 15f, 180f);
                b.VehicleOn(CityVehicleType.AttackBoat, 9f, 0.4f, -length - 14f, 180f);
            });
        }

        /// <summary>
        /// The ship that a team starts on. It lies at anchor, with helicopters on its deck and boats on both sides.
        /// </summary>
        private static void Flagship(CityBuilder b, int point, float x, float z, float way)
        {
            const float TOP = 10f, HALF = 15f, LONG = 74f;
            int hull = b.Paint(0x7C868C), dark = b.Paint(0x4A5257), deck = b.Material(CityTexture.Asphalt, 0x5B6064, 0x4E5357, 6f), white = b.Paint(0xE4E4DC), red = b.Paint(0x8C3A30), yellow = b.Paint(0xD9A62E), glass = b.Paint(0x26323A);
            float yaw = way > 0f ? 0f : 180f;
            b.At(x, 0f, z, yaw, () =>
            {
                // Positive X looks at the enemy, and the bow is at negative Z.
                b.Box(0f, -7f, 6f, 26f, 8f, LONG * 2f - 24f, red);
                b.Box(0f, 1f, 4f, 28f, TOP - 1.6f, LONG * 2f - 20f, hull);
                b.Taper(0f, -7f, -LONG + 10f, 10f, 8f, TOP + 6.4f, 28f, 18f, hull, -1, 0f, true, 0f, -5f);
                b.Box(0f, TOP - 0.6f, 0f, HALF * 2f, 0.6f, LONG * 2f, dark, deck);
                // Lines on the deck
                for (float along = -LONG + 6f; along < LONG - 6f; along += 9f)
                    b.Box(-3f, TOP, along, 0.5f, 0.03f, 5f, white, -1, 0f, false);
                foreach (float side in new[] { -HALF + 0.5f, HALF - 0.5f })
                    b.Box(side, TOP, 0f, 0.25f, 0.03f, LONG * 2f - 2f, yellow, -1, 0f, false);
                foreach (float end in new[] { -46f, 46f })
                {
                    for (int i = 0; i < 16; i++)
                        b.Box(-3f + CityMath.Sin(i * 22.5f) * 7f, TOP, end + CityMath.Cos(i * 22.5f) * 7f, 2.9f, 0.04f, 0.35f, white, -1, i * 22.5f, false);
                    b.Box(-3f, TOP, end, 0.5f, 0.05f, 5f, white, -1, 0f, false);
                    foreach (float side in new[] { -1.8f, 1.8f })
                        b.Box(-3f + side, TOP, end, 0.5f, 0.05f, 6f, white, -1, 0f, false);
                }
                // The tower
                b.Box(-10.6f, TOP, 4f, 7f, 7f, 26f, hull, dark);
                b.Box(-10.8f, TOP + 7f, 1f, 6.4f, 3.4f, 15f, hull, dark);
                b.Box(-10.8f, TOP + 8.5f, 1f, 6.55f, 1.1f, 15.15f, glass, -1, 0f, false);
                b.Box(-10.8f, TOP + 10.4f, 1f, 7.4f, 0.4f, 16f, dark);
                b.Box(-10.8f, TOP + 7f, 12f, 3.6f, 6f, 5f, dark);
                b.At(-10.8f, TOP + 10.8f, 2f, 0f, () => b.LatticeTower(new[] { dark, hull }, 3, 0f, 1.1f, 0.16f, 6f, 0.6f, 0.12f, 13f, 0.15f, 0.08f));
                b.Box(-10.8f, TOP + 15f, 2f, 5f, 0.5f, 0.3f, white, -1, 30f, false);
                b.Box(-7.05f, TOP, -3f, 0.1f, 2.3f, 1.2f, dark, -1, 0f, false);
                // Things to hide behind
                foreach (var spot in new[] { new V3(6f, 0f, -18f), new V3(9f, 90f, 20f), new V3(4f, 0f, 66f), new V3(-10f, 90f, -26f), new V3(8f, 0f, -66f) })
                {
                    b.At(spot.X, TOP, spot.Z, spot.Y, () =>
                    {
                        b.Box(0f, 0f, 0f, 2.4f, 2.5f, 6f, b.Corrugated(b.Random.Pick(0x6E7A5C, 0x5C6B78, 0x8A7A54)));
                        b.Box(2.3f, 0f, 1.6f, 1.4f, 1.2f, 1.4f, b.Planks(0x8A7048));
                    });
                }
                Plane(b, 9.5f, TOP, 4f, 250f);
                Plane(b, 9.5f, TOP, 36f, 250f);
                Plane(b, 9f, TOP, -38f, 290f);
                foreach (float side in new[] { -1f, 1f })
                    Gangway(b, side * HALF, side, TOP, 24f, 24f, side > 0f ? 96f : 56f, 50f);
                // The chain of the anchor
                b.Beam(new V3(3f, 7f, -LONG - 1f), new V3(5f, -13f, -LONG - 16f), 0.25f, 0.25f, dark, false);

                foreach (float end in new[] { -62f, -52f, -30f, -8f, 12f, 28f, 56f, 64f })
                {
                    for (float side = -12f; side < 14f; side += 5f)
                    {
                        bool isFree = Math.Abs(side + 3f) > 8f || Math.Abs(Math.Abs(end) - 46f) > 11f;
                        if (isFree && b.IsOpen(side, TOP, end))
                            b.SpawnOn(point, side, TOP, end);
                    }
                }
                b.PointOn(point, 1f, TOP, -4f);
                b.VehicleOn(CityVehicleType.AttackHelicopter, -3f, TOP, -46f, 90f);
                b.VehicleOn(CityVehicleType.TransportHelicopter, -3f, TOP, 46f, 90f);
                b.TurretOn(CityTurretType.AntiAir, 11f, TOP, -56f, 90f);
                b.TurretOn(CityTurretType.AntiAir, 11f, TOP, 56f, 90f);
                b.TurretOn(CityTurretType.AntiTank, 12f, TOP, -10f, 90f);
                b.TurretOn(CityTurretType.MachineGun, 12.5f, TOP, 14f, 90f);
                b.TurretOn(CityTurretType.MachineGun, -12.5f, TOP, -40f, 270f);
                // Boats at the pontoons
                b.VehicleOn(CityVehicleType.Dinghy, 24.5f, 0.4f, -12f, 180f);
                b.VehicleOn(CityVehicleType.Dinghy, 24.5f, 0.4f, -22f, 180f);
                b.VehicleOn(CityVehicleType.AttackBoat, 26f, 0.4f, -34f, 180f);
                b.VehicleOn(CityVehicleType.AttackBoat, 26f, 0.4f, -47f, 180f);
                b.VehicleOn(CityVehicleType.LandingCraft, 26.6f, 0f, -65f, 180f);
                b.VehicleOn(CityVehicleType.LandingCraft, 26.6f, 0f, -87f, 180f);
                // Each of the large ones has a free way ahead.
                b.VehicleOn(CityVehicleType.AircraftCarrier, 46.8f, 0f, 93f, 0f);
                b.VehicleOn(CityVehicleType.Cruiser, -32.4f, 0f, 64f, 0f);
                b.VehicleOn(CityVehicleType.Destroyer, -30f, 0f, -51f, 180f);
            });
        }

        /// <summary>
        /// A freighter at anchor that is the base of a part of a large fleet, with containers and cranes on its deck and room for large ships on both sides.
        /// </summary>
        /// <param name="largest">What lies on the side of the enemy. There is room for the largest ship.</param>
        private static void SupplyShip(CityBuilder b, int point, float x, float z, float way, int color, CityVehicleType largest)
        {
            const float TOP = 8f, HALF = 13f, LONG = 74f;
            int hull = b.Paint(color), red = b.Paint(0x8C3A30), dark = b.Paint(0x4A5257), white = b.Paint(0xE4E4DC), yellow = b.Paint(0xD9A62E), glass = b.Paint(0x26323A), deck = b.Material(CityTexture.Asphalt, 0x6E5A50, 0x5E4C44, 6f);
            b.At(x, 0f, z, way > 0f ? 0f : 180f, () =>
            {
                // Positive X looks at the enemy, and the bow is at negative Z.
                b.Box(0f, -7f, 6f, 23f, 8f, LONG * 2f - 24f, red);
                b.Box(0f, 1f, 4f, 25f, TOP - 1.6f, LONG * 2f - 20f, hull);
                b.Taper(0f, -7f, -LONG + 10f, 9f, 8f, TOP + 6.4f, 25f, 18f, hull, -1, 0f, true, 0f, -5f);
                b.Box(0f, TOP - 0.6f, 0f, HALF * 2f, 0.6f, LONG * 2f, dark, deck);
                foreach (float side in new[] { -HALF + 0.5f, HALF - 0.5f })
                    b.Box(side, TOP, 0f, 0.25f, 0.03f, LONG * 2f - 2f, yellow, -1, 0f, false);

                // The bridge at the stern, with a wing to each side
                b.Box(0f, TOP, 58f, 16f, 9f, 12f, white, dark);
                b.Box(0f, TOP + 9f, 57f, 22f, 0.4f, 9f, dark);
                b.Box(0f, TOP + 9.4f, 57f, 14f, 3.2f, 8f, white, dark);
                b.Box(0f, TOP + 10.6f, 57f, 14.15f, 1.2f, 8.15f, glass, -1, 0f, false);
                for (int floor = 0; floor < 3; floor++)
                {
                    for (float at = -6f; at <= 6f; at += 3f)
                        b.Box(at, TOP + 1.2f + floor * 2.8f, 51.95f, 1.2f, 1f, 0.1f, glass, -1, 0f, false);
                }
                b.Box(0f, TOP + 12.6f, 57f, 15f, 0.35f, 9f, dark);
                b.Round(0f, TOP + 9f, 66f, 14, hull, true, 2.2f, 0f, 2f, 7f);
                b.Box(0f, TOP, 66f, 6f, 9f, 5f, white);
                b.Cylinder(0f, TOP + 12.9f, 56f, 0.2f, 7f, dark, 6, false);
                b.Box(0f, TOP + 17f, 56f, 4f, 0.4f, 0.3f, white, -1, 25f, false);

                // Cranes in the middle line
                foreach (float at in new[] { -38f, 2f })
                {
                    b.Cylinder(0f, TOP, at, 1.3f, 15f, yellow, 10);
                    b.Box(0f, TOP + 15f, at, 3.4f, 2.6f, 4f, yellow);
                    b.Beam(new V3(0f, TOP + 16.6f, at - 1f), new V3(5f, TOP + 20f, at - 22f), 0.9f, 1.1f, yellow, false);
                    b.Beam(new V3(4.9f, TOP + 20f, at - 21.5f), new V3(4.9f, TOP + 8f, at - 21.5f), 0.12f, 0.12f, dark, false);
                    b.Box(4.9f, TOP + 7.4f, at - 21.5f, 0.7f, 0.8f, 0.7f, dark, -1, 0f, false);
                }
                // Containers, with lanes along both sides and between the stacks
                foreach (float at in new[] { -54f, -27f, -13f, 15f, 41f })
                {
                    for (int row = -1; row <= 1; row++)
                    {
                        // One row is missing here and there, so that there is a way through.
                        int high = b.Random.Chance(0.12f) ? 0 : b.Random.Chance(0.6f) ? 2 : 1;
                        for (int level = 0; level < high; level++)
                            b.Box(row * 3.1f, TOP + level * 2.55f, at, 2.44f, 2.55f, 9f, b.Corrugated(b.Random.Pick(0xA33D2E, 0x2F5E86, 0x3E7350, 0xC08A3A, 0x8E8E88)));
                    }
                }
                foreach (var spot in new[] { new V3(8f, 0f, -45f), new V3(-8f, 0f, -18f), new V3(8f, 0f, 27f), new V3(-8f, 0f, 30f), new V3(8.5f, 0f, 4f) })
                    b.Box(spot.X, TOP, spot.Z, 1.5f, 1.3f, 1.5f, b.Planks(0x8A7048));
                // Where a helicopter lands, in front of everything
                for (int i = 0; i < 16; i++)
                    b.Box(CityMath.Sin(i * 22.5f) * 6f, TOP, -66f + CityMath.Cos(i * 22.5f) * 6f, 2.5f, 0.04f, 0.35f, white, -1, i * 22.5f, false);

                foreach (float side in new[] { -1f, 1f })
                    Gangway(b, side * HALF, side, TOP, 24f, 22f, side > 0f ? 96f : 56f, 46f);
                b.Beam(new V3(3f, 5f, -LONG - 1f), new V3(5f, -13f, -LONG - 14f), 0.25f, 0.25f, dark, false);

                for (float along = -58f; along <= 48f; along += 6f)
                {
                    foreach (float side in new[] { -10.5f, -7f, 7f, 10.5f })
                    {
                        if (b.IsOpen(side, TOP, along))
                            b.SpawnOn(point, side, TOP, along);
                    }
                }
                b.PointOn(point, 6.5f, TOP, -5f);
                b.VehicleOn(CityVehicleType.TransportHelicopter, 0f, TOP, -66f, 90f);
                b.TurretOn(CityTurretType.AntiAir, 10f, TOP, -48f, 90f);
                b.TurretOn(CityTurretType.AntiAir, -10f, TOP, 44f, 270f);
                b.TurretOn(CityTurretType.AntiTank, 11f, TOP, 12f, 90f);
                b.TurretOn(CityTurretType.MachineGun, 11f, TOP, -22f, 90f);
                b.TurretOn(CityTurretType.MachineGun, -11f, TOP, -30f, 270f);
                b.VehicleOn(CityVehicleType.Dinghy, 22.5f, 0.4f, -12f, 180f);
                b.VehicleOn(CityVehicleType.Dinghy, 22.5f, 0.4f, -22f, 180f);
                b.VehicleOn(CityVehicleType.AttackBoat, 24f, 0.4f, -34f, 180f);
                b.VehicleOn(CityVehicleType.AttackBoat, 24f, 0.4f, -47f, 180f);
                b.VehicleOn(CityVehicleType.LandingCraft, 24.6f, 0f, -65f, 180f);
                // Each of the large ones has a free way ahead.
                if (largest == CityVehicleType.Battleship)
                {
                    b.VehicleOn(largest, 34f, 0f, 84f, 0f);
                    b.VehicleOn(CityVehicleType.Cruiser, -30.4f, 0f, 64f, 0f);
                }
                else
                {
                    b.VehicleOn(largest, 44.8f, 0f, 93f, 0f);
                    b.VehicleOn(CityVehicleType.Destroyer, -28f, 0f, 51f, 0f);
                }
                b.VehicleOn(CityVehicleType.Destroyer, -28f, 0f, -51f, 180f);
            });
        }

        /// <summary>
        /// A parked jet, only for the looks and to hide behind.
        /// </summary>
        private static void Plane(CityBuilder b, float x, float y, float z, float yaw)
        {
            int body = b.Paint(0x8A949A), dark = b.Paint(0x5A646A), glass = b.Paint(0x26323A);
            b.At(x, y, z, yaw, () =>
            {
                b.Box(0f, 1f, 1f, 1.5f, 1.3f, 8f, body);
                b.Taper(0f, 1f, -4.6f, 1.5f, 3.2f, 1.3f, 0.7f, 2f, body, -1, 0f, false, 0f, 0.5f);
                b.Box(0f, 2.3f, -2f, 0.9f, 0.6f, 2f, glass, -1, 0f, false);
                b.Box(0f, 1.5f, 1.6f, 8f, 0.16f, 2.6f, dark, body);
                b.Box(0f, 1.6f, 4.8f, 4.2f, 0.14f, 1.3f, dark, body, 0f, false);
                foreach (float side in new[] { -0.9f, 0.9f })
                    b.Taper(side, 2.2f, 4.3f, 0.14f, 1.8f, 1.9f, 0.1f, 0.9f, dark, -1, 0f, false, 0f, 0.5f);
                foreach (var wheel in new[] { new V3(0f, 0f, -3f), new V3(-1f, 0f, 2f), new V3(1f, 0f, 2f) })
                    b.Box(wheel.X, 0f, wheel.Z, 0.2f, 1f, 0.4f, dark, -1, 0f, false);
            });
        }

        private static void OilRig(CityBuilder b, int point, float x, float z)
        {
            const float TOP = 10f, HALF = 20f;
            int yellow = b.Paint(0xD9A02E), steel = b.Paint(0x7A8288), dark = b.Paint(0x4A5257), red = b.Paint(0xB5432F), deck = b.Material(CityTexture.Asphalt, 0x7C827F, 0x6E7471, 5f), white = b.Paint(0xE4E4DC), rust = b.Paint(0x8A5A3C);
            b.At(x, 0f, z, 0f, () =>
            {
                foreach (float sx in new[] { -14f, 14f })
                {
                    foreach (float sz in new[] { -14f, 14f })
                    {
                        b.Cylinder(sx, -14f, sz, 1.9f, TOP + 13.4f, yellow, 12);
                        b.Cylinder(sx, -1f, sz, 2.2f, 2.4f, rust, 12, false);
                    }
                    b.Beam(new V3(sx, 2.2f, -14f), new V3(sx, TOP - 1.4f, 14f), 0.7f, 0.7f, yellow, false);
                    b.Beam(new V3(sx, TOP - 1.4f, -14f), new V3(sx, 2.2f, 14f), 0.7f, 0.7f, yellow, false);
                    b.Beam(new V3(-14f, sx > 0f ? 2.2f : TOP - 1.4f, 14f * Math.Sign(sx)), new V3(14f, sx > 0f ? TOP - 1.4f : 2.2f, 14f * Math.Sign(sx)), 0.7f, 0.7f, yellow, false);
                }
                b.Box(0f, TOP - 1.2f, 0f, HALF * 2f, 1.2f, HALF * 2f, yellow, deck);
                // The upper deck, with a ramp from both sides
                b.Box(0f, TOP + 4.6f, 9f, 26f, 0.5f, 18f, dark, deck);
                foreach (float sx in new[] { -12f, 0f, 12f })
                {
                    foreach (float sz in new[] { 1f, 17f })
                        b.Box(sx, TOP, sz, 0.6f, 4.6f, 0.6f, yellow);
                }
                foreach (float side in new[] { -1f, 1f })
                    b.Ramp(side * 16f, TOP - 0.02f, 9f, 5f, 5.12f, 14f, steel, 0f);
                foreach (float side in new[] { -1f, 1f })
                    b.Box(side * 15.75f, TOP + 4.6f, 17f, 5.5f, 0.5f, 2f, steel);
                // Rooms for the crew
                b.Box(-7f, TOP, 12f, 9f, 3.4f, 7f, white, steel);
                b.Box(7f, TOP, 12f, 9f, 3.4f, 7f, white, steel);
                foreach (float side in new[] { -7f, 7f })
                    b.Box(side, TOP + 1.4f, 8.45f, 6f, 1f, 0.1f, dark, -1, 0f, false);
                // The tower that drills
                b.At(0f, TOP, -9f, 0f, () => b.LatticeTower(new[] { red, white }, 5, 0f, 4f, 0.5f, 15f, 2.6f, 0.36f, 32f, 1.1f, 0.26f));
                b.Cylinder(0f, -14f, -9f, 0.5f, TOP + 30f, steel, 8, false);
                b.Box(0f, TOP + 31.5f, -9f, 3f, 0.4f, 3f, dark, -1, 0f, false);
                // Tanks and pipes
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Round(side * 14f, TOP, -14f, 14, white, true, 3.2f, 0f, 3.2f, 4.5f, 0.4f, 5.4f);
                    b.Beam(new V3(side * 12f, TOP + 0.7f, -11f), new V3(side * 3f, TOP + 0.7f, 2f), 0.4f, 0.4f, red, false);
                }
                // The arm with the flame
                b.Beam(new V3(18f, TOP + 0.5f, -18f), new V3(34f, TOP + 16f, -34f), 0.8f, 0.8f, steel, false);
                b.Taper(34f, TOP + 15.8f, -34f, 1f, 1f, 4f, 0.1f, 0.1f, b.Paint(0xF2A63A), -1, 0f, false);
                // A crane
                b.Cylinder(-16f, TOP, -2f, 1f, 9f, yellow, 10);
                b.Box(-16f, TOP + 9f, -2f, 3f, 2.4f, 4f, yellow);
                b.Beam(new V3(-16f, TOP + 11f, -3f), new V3(-30f, TOP + 20f, -20f), 0.7f, 0.9f, yellow, false);
                b.Beam(new V3(-29.6f, TOP + 20f, -19.6f), new V3(-29.6f, TOP + 9f, -19.6f), 0.1f, 0.1f, dark, false);
                // Where helicopters land
                b.Round(0f, TOP + 9.4f, 24f, 16, dark, true, 8.5f, 0f, 8.5f, 0.5f);
                b.Cylinder(0f, TOP + 5.1f, 20f, 1f, 4.4f, yellow, 8);
                foreach (float side in new[] { -2f, 2f })
                    b.Box(side, TOP + 9.9f, 24f, 0.6f, 0.04f, 6f, white, -1, 0f, false);
                b.Box(0f, TOP + 9.9f, 24f, 4f, 0.04f, 0.6f, white, -1, 0f, false);
                // Things to hide behind
                foreach (var spot in new[] { new V3(8f, 20f, -6f), new V3(-8f, 70f, -4f), new V3(0f, 0f, 2.4f), new V3(10f, 90f, -17f), new V3(-9f, 90f, -17.5f) })
                    b.At(spot.X, TOP, spot.Z, spot.Y, () => b.Box(0f, 0f, 0f, 1.6f, 1.4f, 3.2f, b.Random.Chance(0.5f) ? rust : steel));
                foreach (var spot in new[] { new V3(-5f, 0f, 9f), new V3(6f, 40f, 12f) })
                    b.At(spot.X, TOP + 5.1f, spot.Z, spot.Y, () => b.Box(0f, 0f, 0f, 1.6f, 1.3f, 3f, steel));
                // A rail with gaps
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Box(side * (HALF - 0.1f), TOP + 1f, -13f, 0.1f, 0.1f, 13f, yellow, -1, 0f, false);
                    b.Box(side * 11f, TOP + 1f, -HALF + 0.1f, 17f, 0.1f, 0.1f, yellow, -1, 0f, false);
                }
                Gangway(b, HALF, 1f, TOP, 4f, 22f, 16f);
                b.At(0f, 0f, 0f, 180f, () => Gangway(b, HALF, 1f, TOP, -6f, 22f, 16f));

                for (float sx = -17f; sx < 18f; sx += 4f)
                {
                    for (float sz = -18f; sz < 6f; sz += 4f)
                    {
                        if (b.IsOpen(sx, TOP, sz))
                            b.SpawnOn(point, sx, TOP, sz);
                    }
                }
                b.PointOn(point, 4f, TOP, -2f);
                b.TurretOn(CityTurretType.AntiAir, 9f, TOP + 5.1f, 4f, 90f);
                b.TurretOn(CityTurretType.AntiTank, -9f, TOP + 5.1f, 4f, 270f);
                b.TurretOn(CityTurretType.MachineGun, 18f, TOP, -12f, 90f);
                b.TurretOn(CityTurretType.MachineGun, -18f, TOP, -12f, 270f);
                b.VehicleOn(CityVehicleType.Dinghy, 29.5f, 0.4f, -28f, 180f);
                b.VehicleOn(CityVehicleType.Dinghy, -29.5f, 0.4f, 38f, 0f);
                b.VehicleOn(CityVehicleType.AttackBoat, 31f, 0.4f, -13f, 180f);
                b.VehicleOn(CityVehicleType.AttackBoat, -31f, 0.4f, 23f, 0f);
            });
        }

        /// <summary>
        /// A fort on two thick legs, as those in the mouth of the Thames.
        /// </summary>
        private static void SeaFort(CityBuilder b, int point, float x, float z, float yaw)
        {
            const float TOP = 9f;
            int concrete = b.Concrete(0x9C9A90), rust = b.Paint(0x7A5240), dark = b.Paint(0x4A4A46), deck = b.Concrete(0x86857C);
            b.At(x, 0f, z, yaw, () =>
            {
                foreach (float end in new[] { -7f, 7f })
                {
                    b.Cylinder(0f, -14f, end, 3.8f, TOP + 13f, concrete, 14);
                    b.Cylinder(0f, -1f, end, 4f, 2.4f, dark, 14, false);
                }
                b.Box(0f, TOP - 1f, 0f, 20f, 1f, 30f, concrete, deck);
                // The house in the middle can be walked through.
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Box(side * 5f, TOP, 0f, 0.5f, 3.4f, 12f, rust);
                    foreach (float end in new[] { -5.75f, 5.75f })
                        b.Box(side * 3.1f, TOP, end, 3.4f, 3.4f, 0.5f, rust);
                }
                b.Box(0f, TOP + 3.4f, 0f, 11f, 0.4f, 13f, rust, dark);
                b.Box(0f, TOP + 3.8f, 1f, 4f, 2.6f, 4f, rust, dark);
                b.Box(0f, TOP + 5f, -1.05f, 3.2f, 0.9f, 0.1f, b.Paint(0x26323A), -1, 0f, false);
                b.Cylinder(0f, TOP + 6.4f, 1f, 0.12f, 7f, dark, 6, false);
                // Walls to hide behind
                foreach (float side in new[] { -1f, 1f })
                {
                    foreach (float end in new[] { -14.7f, 14.7f })
                        b.Box(side * 6f, TOP, end, 7f, 1.1f, 0.5f, concrete);
                    b.Box(side * 9.7f, TOP, side * -7f, 0.5f, 1.1f, 9f, concrete);
                    b.Box(side * 2.5f, TOP, side * 10f, 2.4f, 1.3f, 1.2f, b.Planks(0x8A7048));
                }
                Gangway(b, 10f, 1f, TOP, 4f, 20f, 12f);

                for (float sx = -8f; sx <= 8f; sx += 4f)
                {
                    for (float sz = -13f; sz <= 13f; sz += 3.25f)
                    {
                        if (b.IsOpen(sx, TOP, sz))
                            b.SpawnOn(point, sx, TOP, sz);
                    }
                }
                b.PointOn(point, 0f, TOP, 0f);
                b.TurretOn(CityTurretType.AntiAir, -7f, TOP, 11.5f, 0f);
                b.TurretOn(CityTurretType.AntiTank, 6.5f, TOP, -11.5f, 180f);
                b.TurretOn(CityTurretType.MachineGun, -8f, TOP, -6f, 270f);
                b.VehicleOn(CityVehicleType.Dinghy, 19.5f, 0.4f, -14f, 180f);
                b.VehicleOn(CityVehicleType.AttackBoat, 21f, 0.4f, -28f, 180f);
            });
        }

        /// <summary>
        /// What is left of the front half of a freighter: ribs, and a few plates that are still on them. Lies on the ground, with the bow at negative Z.
        /// </summary>
        private static void Wreck(CityBuilder b, float x, float z, float yaw)
        {
            const int RIBS = 15;
            const float STEP = 3.6f;
            int rust = b.Paint(0x7A4A34), dark = b.Paint(0x4E342A), plate = b.Corrugated(0x8A5A42);
            b.At(x, b.Height(x, z) - 1.2f, z, yaw, () =>
            {
                b.Box(0f, 0f, 0f, 1.2f, 1.5f, RIBS * STEP + 4f, dark);
                for (int i = 0; i < RIBS; i++)
                {
                    float along = (i - (RIBS - 1) / 2f) * STEP, wide = CityMath.Lerp(2.4f, 7f, Math.Min(1f, i / 6f)), high = b.Random.Range(4.5f, 9.5f);
                    foreach (float side in new[] { -1f, 1f })
                    {
                        float top = b.Random.Chance(0.15f) ? 3f : high;
                        b.Beam(new V3(0f, 1f, along), new V3(side * wide * 0.8f, 1.7f, along), 0.45f, 0.5f, rust);
                        b.Beam(new V3(side * wide * 0.8f, 1.6f, along), new V3(side * wide, 3.6f, along), 0.45f, 0.5f, rust);
                        b.Beam(new V3(side * wide, 3.4f, along), new V3(side * wide * 1.06f, top + 0.5f, along), 0.45f, 0.5f, rust);
                        float next = CityMath.Lerp(2.4f, 7f, Math.Min(1f, (i + 1) / 6f));
                        if (i < RIBS - 1 && i % 5 != 2 && b.Random.Chance(0.75f))
                            b.Beam(new V3(side * (wide + 0.2f), 2.9f, along), new V3(side * (next + 0.2f), 2.9f, along + STEP), 0.15f, 2.6f, b.Random.Chance(0.5f) ? plate : rust);
                        if (i < RIBS - 1 && top > 7f && b.Random.Chance(0.6f))
                            b.Beam(new V3(side * (wide + 0.4f), 5.9f, along), new V3(side * (next + 0.4f), 5.9f, along + STEP), 0.15f, 2.4f, b.Random.Chance(0.5f) ? plate : rust);
                    }
                    if (i % 4 == 1)
                        b.Beam(new V3(-wide, 5f, along), new V3(wide, 5f, along), 0.4f, 0.4f, dark);
                }
                // The stem, and a mast that fell over
                b.Beam(new V3(0f, 0.5f, -RIBS * STEP / 2f), new V3(0f, 10f, -RIBS * STEP / 2f - 4f), 0.7f, 1.2f, rust);
                b.Beam(new V3(-3f, 2f, 12f), new V3(12f, 1.6f, 26f), 0.6f, 0.6f, dark);
            });
        }

        #endregion

        #region Places

        /// <summary>
        /// Where one side starts: tents and walls of earth, eight vehicles and two helicopters. `way` is 1 when the enemy is in the east.
        /// </summary>
        private static void Camp(CityBuilder b, Nature nature, float x, float z, float way)
        {
            const float back = 42f, reach = 44f, front = 36f;
            b.Plaza(x - way * 8f, z, 84f, 92f, 0f, -1, float.NaN, 14f);
            b.Plaza(x - way * (back - 9f), z, 26f, 58f, 0f, nature.Path, float.NaN, 8f);
            float yaw = way > 0f ? 90f : 270f;
            var types = new[] { CityVehicleType.Tank, CityVehicleType.Apc, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Apc, CityVehicleType.Tank, CityVehicleType.Quad, CityVehicleType.ArmedJeep };
            for (int i = 0; i < 8; i++)
                b.VehicleAt(types[i], x - way * (i < 4 ? back - 16f : back - 2f), z + (i % 4 - 1.5f) * 13f, yaw);
            b.VehicleAt(CityVehicleType.MobileArtillery, x - way * (back - 8f), z + 34f, yaw);
            b.VehicleAt(CityVehicleType.TransportHelicopter, x, z + reach - 4f, yaw);
            b.VehicleAt(CityVehicleType.AttackHelicopter, x, z - reach + 4f, yaw);
            b.Camp(x + way * 22f, z + 21f, yaw);
            b.Camp(x + way * 22f, z - 21f, yaw);
            foreach (float side in new[] { -1f, 1f })
            {
                b.Hesco(x + way * front, z + side * 11f, 90f);
                b.Hesco(x + way * front, z + side * 16f, 90f);
                b.Turret(side < 0f ? CityTurretType.AntiTank : CityTurretType.MachineGun, x + way * (front - 6f), z + side * 9f, yaw);
                b.Drums(x - way * 4f, z + side * 20f, yaw);
            }
            b.Turret(CityTurretType.AntiAir, x + way * 10f, z + 13f, yaw);
        }

        /// <summary>
        /// A long pier with boats. At its end, where the water is deep, lie a destroyer and an aircraft carrier.
        /// </summary>
        private static void Harbor(CityBuilder b, float x, float z, float side)
        {
            const float yaw = 180f;
            b.Pier(x, z, x, z - 104f, 4f);
            foreach (float way in new[] { -1f, 1f })
            {
                b.VehicleAt(CityVehicleType.Dinghy, x + way * 5.5f, z - 32f, yaw);
                b.VehicleAt(CityVehicleType.LandingCraft, x + way * 7.5f, z - 50f, yaw);
                b.VehicleAt(CityVehicleType.AttackBoat, x + way * 7f, z - 70f, yaw);
            }
            b.VehicleAt(CityVehicleType.Destroyer, x - side * 11.5f, z - 133f, yaw);
            b.VehicleAt(CityVehicleType.AircraftCarrier, x + side * 28f, z - 176f, yaw);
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

        private static void Hut(CityBuilder b, Nature nature, float x, float z, float toX = 0f, float toZ = 0f)
        {
            if (b.IsFree(x, z, 11f, 9f, 0f))
                b.House(nature.Houses, x, z, 11f, 9f, CityBuilder.Direction(x, z, toX, toZ) + 180f, 1);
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
        private static void Finish(CityBuilder b, Nature nature, int seed, Func<float, float, bool> isLand, Func<float, float, float> away)
        {
            b.Houses();
            b.Streets(0f);
            bool isJungle = nature.Kind == FieldKind.Jungle, isDesert = nature.Kind == FieldKind.Desert;
            float steepest = isJungle ? 1.6f : isDesert ? 0.5f : 1.3f, highest = nature.Kind == FieldKind.Temperate ? 72f : 200f;
            // The woods begin next to the roads, with a few glades in them.
            bool IsWood(float x, float z)
            {
                float edge = away(x, z);
                return edge > 6f && isLand(x, z) && CityMath.Fractal(x / 42f, z / 42f, seed + 11, 2) > (isDesert ? 0.5f : 0.33f) - 0.1f * CityMath.Smooth(20f, 60f, edge)
                    && Steep(b, x, z) < steepest && b.Height(x, z) < highest;
            }
            b.Scatter(isDesert ? 700 : 17000, 0f, 0f, 350f, isJungle ? 3.2f : 2.6f, (x, z) => b.Tree(CityTree.Round, x, z, b.Random.Range(0.8f, 1.3f)), IsWood);
            b.Scatter(isDesert ? 260 : 420, 0f, 0f, 330f, 3f, (x, z) => b.Tree(CityTree.Bush, x, z, b.Random.Range(0.8f, 1.4f)), (x, z) => isLand(x, z) && Steep(b, x, z) < steepest);
            b.Scatter(isDesert ? 420 : 220, 0f, 0f, 340f, 5f, (x, z) => b.Boulder(x, z, b.Random.Range(0.8f, isDesert ? 3f : 2.2f), nature.Rock), (x, z) => isLand(x, z) && away(x, z) > 4f);
        }
    }

    public static class SeaIslands
    {
        public static CityMap Build() => Battlefield.OpenSea("sea_islands", "Open Sea", 1805);
    }

    public static class SeaOcean
    {
        public static CityMap Build() => Battlefield.OpenSea("sea_ocean", "Open Ocean", 2411, true);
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

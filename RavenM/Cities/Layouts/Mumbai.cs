using System;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Mumbai between the round bay with its promenade in the west and the harbor with the Gateway in the east.
    /// </summary>
    public static class Mumbai
    {
        private const float BAY_X = -336f, BAY_Z = 10f, BAY = 190f, HARBOR = 250f, LINK = -270f;

        public static CityMap Build()
        {
            var b = new CityBuilder("mumbai", "Mumbai", 1507);
            b.Grows(CityTree.Round, CityTree.Banyan, CityTree.Flame, CityTree.Round);
            b.Meadow = new CityMeadow { Height = 0.42f, Plants = new[] { CityTree.Fern, CityTree.Banana, CityTree.Bush, CityTree.Fern }, Planted = 1.1f, Flowers = new[] { 0xE0567A, 0xF0EBDF, 0xE9A02E } };
            int stone = b.Stone(0xC4B28E), paving = b.Paving(0xBDAA8C), grass = b.Grass(0x7A9A48, 0x63823C), soil = b.Dirt(0xB98A5C, 0x9C7048), asphalt = b.Asphalt, white = b.Paint(0xF0EBDF), pale = b.Paint(0xE6D9BC), bed = b.Sand(0x9C8C68, 0x847654), sand = b.Sand(0xDCC594, 0xC9B07E), basalt = b.Stone(0xC9A56A);
            float Round(float x, float z, float cx, float cz) => (float)Math.Sqrt((x - cx) * (x - cx) + (z - cz) * (z - cz));
            float Islet(float x, float z) => Math.Max(24f - Round(x, z, -214f, 46f), 5f - CityMath.DistanceToLine(x, z, -214f, 46f, -140f, 30f, out _));
            // Positive on land
            float Shore(float x, float z)
            {
                float land = Math.Min(Round(x, z, BAY_X, BAY_Z) - BAY, HARBOR + 7f * CityMath.Sin(z * 1.1f) - x);
                land = Math.Min(land, Math.Max(z + 300f, -400f));
                return Math.Min(land, x + 356f);
            }
            b.Landscape((x, z) =>
            {
                float shore = Shore(x, z), land = 5f + 15f * (1f - CityMath.Smooth(10f, 74f, Round(x, z, -272f, 262f)));
                float h = CityMath.Lerp(-5f, land, CityMath.Smooth(-2f, 1.5f, shore));
                return Math.Max(h, CityMath.Lerp(-5f, 3.4f, CityMath.Smooth(-3f, 3f, Islet(x, z))));
            }, paving);
            bool InMaidan(float x, float z) => x > -40f && x < 22f && z > -214f && z < -38f;
            bool InSlum(float x, float z) => z > 176f && x > 62f;
            bool InHill(float x, float z) => Round(x, z, -272f, 262f) < 76f && Shore(x, z) > 6f;
            b.Cover(bed, (x, z, h) => h < 1f);
            b.Cover(soil, (x, z, h) => InSlum(x, z) && h > 1f);
            b.Cover(grass, (x, z, h) => InMaidan(x, z) || InHill(x, z));
            b.NoHouses = (x, z) => Shore(x, z) < 11f || InMaidan(x, z) || InHill(x, z) || x > 178f && z > -182f && z < -64f || x > 42f && x < 176f && z > 52f && z < 116f || Islet(x, z) > -4f;

            string[] signs = { "CHAI", "VADA PAV", "SAREES", "HOTEL", "CINEMA", "JEWELS", "SPICES", "TAILOR", "BOLLYWOOD", "SWEETS", "CHEMIST", "DOSA" };
            int[] shops = { b.Shops(0xC9A23C, 0xB5322B), b.Shops(0x3F6B7A, 0xF0EBDF), b.Shops(0x7A3F2E, 0x3F8A5C), b.Shops(0xE0D0A8, 0xC95F2E) };
            var art = new CityStyle
            {
                Walls = new[] { b.Plaster(0xF0E2BC), b.Plaster(0xF2D9C4), b.Plaster(0xD3E0D0), b.Plaster(0xEBC98C), b.Plaster(0xF0EBDF) }, Shops = shops, Signs = signs, Roofs = new[] { b.Concrete(0xBDB29A) }, Trim = b.Paint(0xC9805C),
                Accents = new[] { b.Paint(0x3F7A80), b.Paint(0xC9805C), b.Paint(0xE0B040) }, Inside = b.Plaster(0xF0E8D2), Window = CityWindow.Balconies, MinFloors = 4, MaxFloors = 6, MinWidth = 14f, MaxWidth = 20f, Sidewalk = 5f, Behind = 0.7f, Coolers = 0.4f, Tanks = 0.5f, Tables = 0.15f,
            };
            var old = new CityStyle
            {
                Walls = new[] { b.Stone(0xC9AE80), b.Plaster(0xE0B07C), b.Plaster(0xC9D0B4), b.Plaster(0xD98F6C), b.Plaster(0xE9D9B0), b.Brick(0xA8603C) }, Shops = shops, Signs = signs, Roof = CityRoof.Hip, Roofs = new[] { b.RoofTiles(0xA8543C), b.RoofTiles(0x944A36), b.Corrugated(0x8E8A80) }, Trim = pale,
                Accents = new[] { b.Paint(0x3F7A5C), b.Paint(0x6B4630), b.Paint(0x3F6B8A) }, Inside = b.Plaster(0xF0E8D2), Window = CityWindow.Shutters, MinFloors = 2, MaxFloors = 5, MinWidth = 12f, MaxWidth = 18f, Sidewalk = 4f, Behind = 0.85f, Banners = 0.35f, Coolers = 0.3f, Tables = 0.3f,
            };
            var tower = new CityStyle
            {
                Walls = new[] { b.Windows(0xE3D6B8), b.Glass(0x7FA0A4), b.Windows(0xD6C4A4), b.Glass(0x5F8088) }, Signs = signs, Roofs = new[] { b.Concrete(0xBDB29A) }, Trim = pale, Inside = b.Plaster(0xF0E8D2), Window = CityWindow.Lines, MinFloors = 11, MaxFloors = 24, MinWidth = 14f, MaxWidth = 19f,
            };
            old.Others = new[] { tower, art };
            old.Mix = 0.25f;
            art.Others = new[] { tower };
            art.Mix = 0.15f;
            var slum = new CityStyle
            {
                Walls = new[] { b.Corrugated(0x4F8AA8), b.Brick(0xB5714A), b.Corrugated(0xA88A64), b.Plaster(0x6FB0A8), b.Plaster(0xE0A85C), b.Corrugated(0x8E8C84), b.Plaster(0xD98AA0) }, Signs = signs, Roofs = new[] { b.Corrugated(0x4F7FA8), b.Corrugated(0x9A968C), b.Corrugated(0xA8684A) }, Trim = b.Paint(0xA88E6A),
                Accents = new[] { b.Paint(0x3F6B8A), b.Paint(0x8A5A3C) }, Inside = b.Plaster(0xA8C4C0), MinFloors = 1, MaxFloors = 3, FloorHeight = 3f, MinWidth = 10f, MaxWidth = 12f, MinDepth = 10f, MaxDepth = 11f, Sidewalk = 1.4f, Behind = 1f, Alleys = 0.1f, Tanks = 0.5f, Coolers = 0.1f,
            };
            b.Horizon(soil, old, 0.3f);
            b.NoDistantHouses = (x, z) => x < -150f && z < 180f || x > 240f;

            CityRoad Way(float width, CityStyle style, params float[] spots) => b.Road(width, style, asphalt, paving, spots);
            // The promenade follows the bay.
            V3 Around(float angle, float away) => new V3(BAY_X + CityMath.Sin(angle) * (BAY + away), 0f, BAY_Z + CityMath.Cos(angle) * (BAY + away));
            var spots = new float[26];
            for (int i = 0; i < 13; i++)
            {
                V3 at = Around(26f + i * 10.8f, 20f);
                spots[i * 2] = at.X;
                spots[i * 2 + 1] = at.Z;
            }
            var drive = b.Road(16f, art, asphalt, paving, spots);
            V3 north = Around(26f, 20f), south = Around(26f + 12 * 10.8f, 20f);
            Way(13f, old, LINK, 222f, north.X, north.Z);
            Way(13f, old, LINK, -196f, south.X, south.Z);
            Way(13f, old, -128f, 54f, -60f, 52f, 30f, 42f, 110f, 40f, 196f, 36f);
            Way(13f, old, -124f, -24f, -56f, -24f, 32f, -24f, 112f, -26f, 200f, -28f);
            Way(13f, old, -152f, -104f, -58f, -112f);
            Way(13f, old, south.X + 48f, south.Z + 27f, -130f, -206f, -56f, -226f, 34f, -228f, 110f, -226f, 210f, -222f);
            Way(13f, old, -56f, -24f, -58f, -112f, -56f, -226f, -50f, -286f);
            Way(13f, old, 32f, -24f, 34f, -120f, 34f, -228f, 36f, -286f);
            Way(13f, old, 110f, 40f, 112f, -26f, 112f, -122f, 110f, -226f, 112f, -286f);
            Way(13f, old, 34f, -120f, 112f, -122f, 166f, -124f);
            Way(13f, old, 196f, 36f, 200f, -28f, 172f, -66f, 166f, -124f, 174f, -184f, 210f, -222f);
            Way(13f, old, -160f, 130f, -64f, 130f, 30f, 128f, 112f, 128f, 198f, 130f);
            Way(13f, old, -60f, 52f, -64f, 130f, -66f, 212f, -62f, 320f);
            Way(13f, old, 30f, 42f, 30f, 128f, 34f, 210f, 38f, 320f);
            Way(13f, old, 196f, 36f, 198f, 130f);
            Way(13f, old, north.X + 30f, north.Z + 4f, -150f, 212f, -66f, 212f, 34f, 210f);
            Way(13f, old, -150f, 212f, -152f, 320f);
            Way(12f, old, -152f, 274f, -64f, 272f, 36f, 270f);
            // Narrow lanes of the slum
            Way(11f, slum, 34f, 210f, 118f, 204f, 200f, 210f, 198f, 130f);
            Way(11f, slum, 118f, 204f, 114f, 128f);
            b.Road(7f, slum, soil, -1, 72f, 207f, 76f, 250f, 70f, 306f);
            b.Road(7f, slum, soil, -1, 118f, 204f, 124f, 256f, 118f, 310f);
            b.Road(7f, slum, soil, -1, 164f, 207f, 170f, 252f, 166f, 306f);
            b.Road(7f, slum, soil, -1, 36f, 250f, 76f, 250f, 124f, 256f, 170f, 252f, 222f, 256f);
            b.Road(7f, slum, soil, -1, 38f, 292f, 72f, 288f, 120f, 292f, 168f, 290f, 216f, 288f);
            b.Road(6f, null, stone, -1, -140f, 30f, -190f, 41f);
            b.Road(9f, null, asphalt, grass, LINK + 2f, 222f, -286f, 244f, -272f, 262f);

            SeaLink(b, white);
            b.CoastRamp(236f, -64f, 264f, -64f, stone);
            b.CoastRamp(234f, -172f, 264f, -172f, stone);
            b.CoastRamp(-154f, 76f, -180f, 72f, stone);
            b.CoastRamp(-232f, -184f, -247f, -148f, stone);
            b.CoastRamp(236f, 198f, 264f, 198f, stone, CityVehicleType.AttackBoat);
            var wall = new float[64];
            for (int i = 0; i < 32; i++)
            {
                V3 at = Around(4f + i * 5.5f, -1f);
                wall[i * 2] = at.X;
                wall[i * 2 + 1] = at.Z;
            }
            b.Quay(stone, 3f, wall);
            var east = new float[46];
            for (int i = 0; i < 23; i++)
            {
                float z = -300f + i * 30f;
                east[i * 2] = HARBOR + 7f * CityMath.Sin(z * 1.1f) + 1f;
                east[i * 2 + 1] = z;
            }
            b.Quay(stone, 3f, east);

            int nariman = b.Point("Nariman Point", -196f, -214f, 0, 12f, 18f, 85f);
            int chowpatty = b.Point("Chowpatty", -140f, 158f, -1, 12f, 18f, 90f);
            int malabar = b.Point("Malabar Hill", -272f, 262f, -1, 11f, 18f, 80f);
            int maidan = b.Point("Oval Maidan", -12f, -126f, -1, 14f);
            int fort = b.Point("Flora Fountain", 72f, -74f, -1, 11f);
            int bazaar = b.Point("Crawford Market", -14f, 88f, -1, 12f);
            int terminus = b.Point("Victoria Terminus", 110f, 62f, -1, 11f);
            int gateway = b.Point("Gateway of India", 208f, -118f, -1, 12f, 18f, 95f);
            int dharavi = b.Point("Dharavi", 146f, 232f, 1, 9f, 18f, 132f);
            b.Link(nariman, malabar, nariman, maidan, malabar, chowpatty, chowpatty, bazaar, maidan, fort, maidan, bazaar, fort, gateway, fort, terminus, bazaar, terminus, terminus, dharavi, bazaar, dharavi, gateway, terminus, nariman, chowpatty);
            b.LinkByWater(gateway, dharavi, nariman, chowpatty);

            Gateway(b, 232f, -118f, basalt);
            Taj(b, 140f, -96f, white);
            Terminus(b, 108f, 94f, white);
            b.Mosque(-216f, 48f, 110f, 20f, b.Plaster(0xF4F1E8), b.Paint(0xF4F1E8), 1, 26f);
            ClockTower(b, 62f, -152f, white);
            b.Fountain(72f, -58f, 4f, stone);
            b.DomeHall(-10f, 106f, 0f, 46f, 18f, 9f, 0f, b.Brick(0xB5714A, 0xE0D0A8), white, b.RoofTiles(0xA8543C), 1);
            Gopuram(b, 74f, 158f);
            b.Skyscraper(-86f, 92f, 22f, 20f, 96f, b.Windows(0xE3D6B8), white, 2);
            b.Skyscraper(-108f, -172f, 22f, 20f, 84f, b.Glass(0x7FA0A4), white, 1);
            b.Skyscraper(-96f, -66f, 20f, 20f, 72f, b.Windows(0xD6C4A4), white, 2);
            b.Market(-14f, 70f, 0f, 1, 5, 0xE9A02E, 0xC93F6B, 0x3F8A5C, 0x2F6B9A, 0xB5322B);
            b.Market(72f, -94f, 0f, 1, 4, 0xE9A02E, 0xC93F6B, 0x3F8A5C, 0x2F6B9A);
            b.Market(-136f, 178f, 0f, 1, 4, 0xE9A02E, 0xC93F6B, 0x3F8A5C);
            foreach (var spot in new[] { new V3(-56f, 0f, -70f), new V3(70f, 90f, 41f), new V3(-20f, 90f, 130f), new V3(112f, 0f, -170f), new V3(-110f, 90f, 211f) })
                b.Bus(spot.X, spot.Z, spot.Y, 0xC23B30, spot.X > 0f);
            for (int i = 0; i < 34; i++)
            {
                // Black taxis were not enough: small yellow and green rickshaws stand at the streets.
                var road = b.Roads[b.Random.Range(0, b.Roads.Count)];
                int at = b.Random.Range(1, road.Path.Count);
                V3 a = road.Path[at - 1], c = road.Path[at];
                float yaw = CityBuilder.Direction(a.X, a.Z, c.X, c.Z), away = (road.Width / 2f - 1.6f) * (b.Random.Chance(0.5f) ? 1f : -1f);
                Rickshaw(b, c.X + CityMath.Cos(yaw) * away, c.Z - CityMath.Sin(yaw) * away, yaw);
            }
            foreach (var spot in new[] { new V3(290f, -90f, 20f), new V3(300f, -140f, 200f), new V3(282f, 60f, 100f), new V3(-210f, -60f, 40f), new V3(-300f, 30f, 300f), new V3(-190f, 110f, 170f) })
                b.SailBoat(spot.X, spot.Y, spot.Z, b.Random.Pick(0xF1ECE0, 0xE0A04C, 0xC95F3C));
            b.Ship(318f, -30f, 10f, 80f, 0x3F4A52, true);

            b.Vehicles(nariman, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(dharavi, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(maidan, CityVehicleType.Tank);
            b.Vehicles(terminus, CityVehicleType.Apc);
            b.Vehicles(chowpatty, CityVehicleType.Apc);
            b.Vehicles(gateway, CityVehicleType.ArmedJeep);
            b.Vehicles(bazaar, CityVehicleType.Jeep);
            b.Vehicles(fort, CityVehicleType.Quad);
            b.Turret(CityTurretType.MachineGun, -262f, 252f, 180f);
            b.Turret(CityTurretType.MachineGun, 212f, -100f, 0f);
            b.Turret(CityTurretType.MachineGun, 0f, -110f, 0f);
            b.Turret(CityTurretType.AntiTank, -180f, -206f, 60f);
            b.Turret(CityTurretType.AntiTank, 128f, 222f, 200f);

            b.Avenue(drive, CityTree.Palm, 13f, 3f, 1.1f);
            b.Life(grass, CityTree.Palm, 0.18f, new[] { 0x26282B, 0xE9B52E, 0xF0EBDF, 0xF0EBDF, 0xB5322B, 0x8E9496 }, b.FoodCart, b.FoodCart, b.Kiosk);
            b.Scatter(60, -9f, -126f, 92f, 7f, (x, z) => b.Tree(CityTree.Palm, x, z, 1.2f), (x, z) => InMaidan(x, z) && (x < -32f || x > 14f));
            b.Scatter(90, -272f, 262f, 78f, 6f, (x, z) => b.Tree(b.Random.Chance(0.4f) ? CityTree.Palm : CityTree.Round, x, z, 1.1f), InHill);

            b.Map.Radius = 318f;
            b.Map.Sky = new CitySky { Sun = 0xFFDDA8, SunPitch = 34f, SunYaw = 300f, Sky = 0xA3B0B8, Equator = 0xC9B290, Fog = 0xE0CFAE, FogDensity = 0.0015f };
            b.Map.Eye = new V3(292f, 24f, -172f);
            b.Map.Target = new V3(200f, 17f, -102f);
            return b.Finish();
        }

        private static void SeaLink(CityBuilder b, int white)
        {
            const float FROM = -200f, TO = 222f;
            b.Bridge(LINK, FROM, LINK, TO, 14f, 5f, b.Concrete(0xC9C2B2), white);
            float middle = (FROM + TO) / 2f;
            int cable = b.Paint(0xE0DCCB);
            foreach (float end in new[] { -62f, 62f })
            {
                b.At(LINK, 0f, middle + end, 0f, () =>
                {
                    foreach (float side in new[] { -1f, 1f })
                    {
                        b.Beam(new V3(side * 10f, -8f, 0f), new V3(side * 8.4f, 10f, 0f), 2.4f, 3f, white);
                        b.Beam(new V3(side * 8.4f, 10f, 0f), new V3(side * 1f, 62f, 0f), 2f, 2.6f, white, false);
                        for (int i = 1; i <= 10; i++)
                            foreach (float way in new[] { -1f, 1f })
                                b.Beam(new V3(side * (4.6f - i * 0.34f), 36f + i * 2.4f, 0f), new V3(side * 7.2f, 10f - Math.Abs(end + way * i * 5.6f) * 0.012f, way * i * 5.6f), 0.16f, 0.16f, cable, false);
                    }
                    b.Box(0f, 60f, 0f, 2.6f, 8f, 2.6f, white, -1, 0f, false);
                });
            }
        }

        private static void Gateway(CityBuilder b, float x, float z, int stone)
        {
            int trim = b.Paint(0xE0C48C), dark = b.Stone(0xA8865A);
            b.Landmark(x, z, 90f, 34f, 16f, () =>
            {
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Box(side * 8f, -1f, 0f, 7f, 20f, 11f, stone);
                    b.Box(side * 14f, -1f, 0f, 5f, 13f, 9f, stone);
                    b.Box(side * 14f, 12f, 0f, 5.6f, 0.8f, 9.6f, trim);
                    foreach (float face in new[] { -1f, 1f })
                    {
                        b.Arch(side * 14f, 4.6f, face * 4.7f, 1.5f, 2f, 0.5f, 0.6f, trim, 0f, 8, false);
                        b.Slab(side * 14f, 0f, face * 4.5f, 2.6f, 4.8f, 0.1f, dark);
                        b.Slab(side * 8f, 3f, face * 5.5f, 2f, 5f, 0.1f, dark);
                        b.Slab(side * 8f, 11f, face * 5.5f, 4f, 0.5f, 0.4f, trim, false);
                        b.Cylinder(side * 11f, 0f, face * 5.4f, 0.7f, 19f, stone, 10);
                        b.Cylinder(side * 5f, 0f, face * 5.4f, 0.6f, 19f, stone, 10);
                        // Four towers on the roof
                        b.Cylinder(side * 11f, 19f, face * 5.2f, 1.1f, 6f, stone, 10);
                        b.Dome(side * 11f, 25f, face * 5.2f, 1.4f, 2.2f, trim, 10, false);
                    }
                }
                b.Arch(0f, 10f, 0f, 4.9f, 6f, 1.2f, 10.6f, trim, 0f, 12);
                b.Box(0f, 16.8f, 0f, 10f, 3.2f, 11f, stone);
                b.Box(0f, 19f, 0f, 24f, 1.2f, 12f, trim);
                b.Dome(0f, 20f, 0f, 5f, 3.4f, stone, 14);
            });
            b.KeepClear(x, z, 16f, 9f);
        }

        /// <summary>
        /// The palace hotel at the water, with its red domes
        /// </summary>
        private static void Taj(CityBuilder b, float x, float z, int white)
        {
            int wall = b.Stone(0xC4AE8C), red = b.Paint(0xA84A3A), pane = b.Paint(0x3F4446), pale = b.Paint(0xEBDFC4);
            b.Landmark(x, z, 90f, 48f, 24f, () =>
            {
                b.Hall(0f, -1f, 0f, 46f, 20f, 18f, wall, pale);
                b.Hall(0f, -1f, -1f, 11f, 23f, 20f, wall, pale);
                b.Round(0f, 22f, 0f, 8, wall, false, 5f, 0f, 5f, 4f);
                b.Dome(0f, 26f, 0f, 5.2f, 6.4f, red, 16);
                b.Cylinder(0f, 32f, 0f, 0.3f, 5f, pale, 6, false);
                foreach (float side in new[] { -1f, 1f })
                {
                    foreach (float end in new[] { -1f, 1f })
                    {
                        b.Round(side * 22f, -1f, end * 8f, 10, wall, true, 3.2f, 0f, 3.2f, 24f);
                        b.Dome(side * 22f, 23f, end * 8f, 3.5f, 4.2f, red, 12);
                        b.Cylinder(side * 22f, 27f, end * 8f, 0.14f, 2.4f, pale, 5, false);
                    }
                    b.At(0f, 0f, 0f, side > 0f ? 0f : 180f, () =>
                    {
                        for (float along = -17f; along <= 17.1f; along += 3.4f)
                        {
                            float away = Math.Abs(along) < 5.5f ? side > 0f ? -11f : -9f : -9f;
                            for (int floor = 0; floor < 4; floor++)
                            {
                                float y = 0.8f + floor * 4.6f;
                                b.Slab(along, y, away, 1.7f, 2.7f, 0.1f, pane);
                                b.Arch(along, y + 2.7f, away - 0.1f, 1f, 0.9f, 0.35f, 0.4f, pale, 0f, 6, false);
                                if (floor > 0)
                                    b.Slab(along, y - 0.5f, away, 2.6f, 0.9f, 0.9f, white);
                            }
                        }
                    });
                }
            });
        }

        private static void Terminus(CityBuilder b, float x, float z, int white)
        {
            int wall = b.Stone(0xCFAE74), pane = b.Paint(0x3F3A34), slate = b.Paint(0x6F7A78), red = b.RoofTiles(0xA8543C);
            b.Landmark(x, z, 0f, 92f, 28f, () =>
            {
                b.Hall(0f, -1f, 2f, 90f, 15f, 16f, wall);
                foreach (float part in new[] { -30f, 30f })
                    b.Gable(part, 14f, 2f, 30f, 17f, 5f, red, wall);
                b.Hall(0f, -1f, 0f, 20f, 21f, 20f, wall);
                // The big dome with ribs in the middle
                b.Round(0f, 20f, 0f, 8, wall, true, 8f, 0f, 8f, 6f);
                b.Round(0f, 26f, 0f, 8, slate, false, 8.6f, 0f, 7.6f, 5f, 4.6f, 9.4f, 1.2f, 12f);
                b.Taper(0f, 38f, 0f, 0.9f, 0.8f, 4.4f, 0.5f, 0.5f, white, -1, 0f, false);
                for (int i = 0; i < 8; i++)
                    b.At(0f, 0f, 0f, i * 45f + 22.5f, () => b.Slab(0f, 21f, -7.4f, 1.8f, 4f, 0.1f, pane));
                foreach (float side in new[] { -1f, 1f })
                {
                    foreach (float end in new[] { -1f, 1f })
                    {
                        b.Cylinder(side * 10f, -1f, end * 10f, 1.8f, 25f, wall, 8);
                        b.Round(side * 10f, 24f, end * 10f, 8, white, false, 2.2f, 0f, 2.2f, 0.6f, 1.7f, 0.6f, 0.1f, 8f);
                    }
                    b.Hall(side * 42f, -1f, -1f, 9f, 21f, 24f, wall);
                    b.Taper(side * 42f, 20f, -7f, 9f, 10f, 9f, 0.4f, 0.4f, red);
                    b.Taper(side * 42f, 20f, 5f, 9f, 10f, 9f, 0.4f, 0.4f, red);
                    b.Disc(side * 42f, 15f, -13.1f, 2f, white, 16);
                }
                foreach (float face in new[] { 0f, 180f })
                {
                    b.At(0f, 0f, 2f, face, () =>
                    {
                        for (float along = -35f; along <= 35f; along += 3.5f)
                        {
                            if (Math.Abs(along) < 12f)
                                continue;
                            for (int floor = 0; floor < 2; floor++)
                            {
                                float y = floor * 6.6f;
                                b.Slab(along, y + 0.4f, -8f, 2.2f, 3.8f, 0.1f, pane);
                                b.Arch(along, y + 4.2f, -8.1f, 1.3f, 1.5f, 0.5f, 0.5f, white, 0f, 6, false);
                                b.Cylinder(along + 1.75f, y, -8.3f, 0.22f, 5f, white, 6, false);
                            }
                        }
                        b.Slab(0f, 6f, -8f, 70f, 0.5f, 0.6f, white, false);
                        b.Slab(0f, 13.2f, -8f, 70f, 0.8f, 0.6f, white, false);
                    });
                }
                b.Slab(0f, 0f, -10f, 6f, 7f, 0.1f, pane);
                b.Arch(0f, 7f, -10.2f, 3.6f, 4f, 1f, 1f, white, 0f, 10, false);
                b.Disc(0f, 15.6f, -10.1f, 2.6f, white, 20);
                b.Beam(new V3(0f, 15.6f, -10.2f), new V3(0f, 17.4f, -10.2f), 0.25f, 0.05f, pane, false);
                b.Beam(new V3(0f, 15.6f, -10.2f), new V3(1.2f, 15f, -10.2f), 0.25f, 0.05f, pane, false);
            });
        }

        private static void ClockTower(CityBuilder b, float x, float z, int white)
        {
            int wall = b.Stone(0xC4AE80), pane = b.Paint(0x3F3A34);
            b.Landmark(x, z, 90f, 34f, 20f, () =>
            {
                b.Hall(-9f, -1f, 0f, 16f, 11f, 13f, wall);
                b.Gable(-9f, 10f, 0f, 17f, 14f, 6f, b.RoofTiles(0xA8543C), wall);
                b.Hall(8f, -1f, 0f, 8f, 27f, 8f, wall);
                b.Box(8f, 26f, 0f, 9f, 1f, 9f, white);
                b.Round(8f, 27f, 0f, 8, wall, true, 3.8f, 0f, 3.4f, 22f);
                b.Round(8f, 49f, 0f, 8, white, false, 4f, 0f, 4f, 0.8f, 3f, 0.8f, 2.6f, 5f, 1.4f, 8f, 0.1f, 13f);
                for (int side = 0; side < 4; side++)
                {
                    b.At(8f, 0f, 0f, side * 90f, () =>
                    {
                        b.Disc(0f, 21f, -4.06f, 2.4f, white, 18);
                        b.Beam(new V3(0f, 21f, -4.1f), new V3(0f, 22.8f, -4.1f), 0.24f, 0.05f, pane, false);
                        b.Beam(new V3(0f, 21f, -4.1f), new V3(1.2f, 21.6f, -4.1f), 0.24f, 0.05f, pane, false);
                        b.Slab(0f, 6f, -4f, 1.8f, 8f, 0.1f, pane);
                        b.Slab(0f, 31f, -3.5f, 1.2f, 12f, 0.1f, pane);
                    });
                }
                for (float along = -15f; along < -2f; along += 3f)
                    foreach (float face in new[] { -6.5f, 6.5f })
                        b.Slab(along, 1f, face, 1.5f, 7f, 0.1f, pane);
            });
        }

        /// <summary>
        /// The gate of a temple: a steep tower with many steps full of colorful figures
        /// </summary>
        private static void Gopuram(CityBuilder b, float x, float z)
        {
            int[] colors = { b.Paint(0xE0A03C), b.Paint(0x4F9AA8), b.Paint(0xC95F7A), b.Paint(0x6FA85C), b.Paint(0xE9D9A8), b.Paint(0xC9603C) };
            int stone = b.Stone(0xC4A880), pane = b.Paint(0x3F3A34);
            b.Landmark(x, z, 0f, 18f, 22f, () =>
            {
                b.Hall(0f, -1f, -4f, 14f, 6f, 9f, stone);
                b.Slab(0f, 0f, -8.5f, 3f, 4f, 0.1f, pane);
                b.Hall(0f, -1f, 6f, 15f, 5f, 9f, b.Plaster(0xE9C48C), colors[4]);
                for (int i = 0; i < 6; i++)
                {
                    float w = 12.6f - i * 1.6f, d = 7.8f - i * 0.9f, y = 5f + i * 2.5f;
                    b.Box(0f, y, -4f, w, 2.1f, d, colors[i % colors.Length]);
                    b.Box(0f, y + 2.1f, -4f, w + 0.5f, 0.4f, d + 0.5f, colors[4], -1, 0f, false);
                    for (float along = -w / 2f + 0.6f; along < w / 2f; along += 1.3f)
                        foreach (float face in new[] { -1f, 1f })
                        {
                            int color = b.Random.Pick(colors);
                            b.Box(along, y, -4f + face * (d / 2f + 0.15f), 0.55f, 1.5f, 0.5f, color, -1, 0f, false);
                            b.Box(along, y + 1.5f, -4f + face * (d / 2f + 0.15f), 0.35f, 0.35f, 0.35f, colors[0], -1, 0f, false);
                        }
                }
                b.Beam(new V3(-2.3f, 20.6f, -4f), new V3(2.3f, 20.6f, -4f), 2.2f, 1.8f, colors[0], false);
                for (int i = -1; i <= 1; i++)
                    b.Round(i * 1.5f, 21.4f, -4f, 6, colors[0], false, 0.25f, 0f, 0.4f, 0.5f, 0f, 1.5f);
            });
        }

        internal static void Rickshaw(CityBuilder b, float x, float z, float yaw)
        {
            if (!b.IsClear(x, z, 1.8f, 3f, yaw))
                return;
            b.AlongGround(x, z, yaw, () =>
            {
                int yellow = b.Paint(0xE9B52E), green = b.Paint(0x2F6B4C), black = b.Paint(0x232425);
                b.Box(0f, 0.3f, 0.1f, 1.35f, 0.8f, 2.1f, green);
                b.Box(0f, 0.3f, -1.15f, 0.8f, 0.9f, 0.5f, green, -1, 0f, false);
                foreach (float side in new[] { -0.62f, 0.62f })
                {
                    b.Box(side, 1.1f, -0.9f, 0.07f, 0.8f, 0.07f, black, -1, 0f, false);
                    b.Box(side, 1.1f, 0.7f, 0.07f, 0.8f, 0.9f, yellow, -1, 0f, false);
                    b.Box(side, 0f, 0.8f, 0.14f, 0.55f, 0.55f, black, -1, 0f, false);
                }
                b.Box(0f, 1.1f, 1.1f, 1.3f, 0.8f, 0.07f, yellow, -1, 0f, false);
                b.Box(0f, 1.9f, 0.05f, 1.45f, 0.12f, 2.4f, yellow);
                b.Box(0f, 0f, -1.25f, 0.14f, 0.5f, 0.5f, black, -1, 0f, false);
            });
            b.MarkProp(x, z, 1.8f, 3f, yaw);
        }
    }
}

using System;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Buenos Aires with its very wide avenue, the pink palace, the old docks in the east and the colorful houses of La Boca at the river in the south.
    /// </summary>
    public static class BuenosAires
    {
        private static readonly float[] RIACHUELO = { -470f, -330f, -384f, -318f, -200f, -296f, -60f, -276f, 60f, -292f, 200f, -292f, 330f, -296f, 470f, -300f };

        private const float HALF = 16f, COAST = 326f, DOCK = 202f, WEST = -46f, EAST = -10f;

        public static CityMap Build()
        {
            var b = new CityBuilder("buenos_aires", "Buenos Aires", 1536);
            b.Grows(CityTree.Round, CityTree.Plane, CityTree.Round, CityTree.Banyan);
            b.Grows(CityTree.Palm, CityTree.DatePalm, CityTree.FanPalm);
            int stone = b.Stone(0xCDC2AC), paving = b.Paving(0xB9B1A2), grass = b.Grass(0x6C9A48, 0x57823C), asphalt = b.Asphalt, white = b.Paint(0xF0EBDF), pale = b.Paint(0xE3D8C0), bed = b.Dirt(0x6F634C, 0x5C523F), slate = b.Paint(0x59626A), reeds = b.Grass(0x8C9A56, 0x74853F);
            var river = new CityRiver(RIACHUELO, 3);
            // The dock goes from the Riachuelo to the north between straight walls.
            float Dock(float x, float z) => Math.Max(Math.Abs(x - DOCK) - 15f, z - 236f);
            b.Landscape((x, z) =>
            {
                float land = CityMath.Lerp(-5f, 5f, CityBuilder.Bank(river, x, z, HALF));
                if (z > -300f)
                    land = CityMath.Lerp(-5f, land, CityMath.Smooth(-1.5f, 1.5f, Dock(x, z)));
                return CityMath.Lerp(land, -6f, CityMath.Smooth(COAST - 4f, COAST + 22f, x));
            }, paving);
            bool InPark(float x, float z) => z > 240f && x < 30f || x > 296f && z > -270f;
            bool InMiddle(float x, float z) => x > WEST + 8f && x < EAST - 8f && z > -262f && z < 238f;
            b.Cover(bed, (x, z, h) => h < 1f);
            b.Cover(grass, (x, z, h) => InPark(x, z) && x < 200f || InMiddle(x, z) || x > 62f && x < 118f && z > -40f && z < 20f);
            b.Cover(reeds, (x, z, h) => x > 296f && z > -270f && h > 1f);
            b.NoHouses = (x, z) => InPark(x, z) || InMiddle(x, z) || river.Distance(x, z) < HALF + 12f || Dock(x, z) < 12f || x > 58f && x < 166f && z > -56f && z < 38f || x < -206f && z > -48f && z < 28f || x < -208f && z > 158f && z < 224f || x > 58f && x < 164f && z > -246f && z < -178f;

            string[] signs = { "CAFE", "TANGO", "PARRILLA", "LIBROS", "HOTEL", "PIZZA", "TEATRO", "KIOSCO", "HELADOS", "CUERO", "BAR", "FARMACIA" };
            int[] shops = { b.Shops(0x3A2E28, 0xB5352B), b.Shops(0x2F4A40, 0xE4DDCB), b.Shops(0x6B4A32, 0x3F6B4C), b.Shops(0xD3C7AC, 0x7A2F35) };
            var old = new CityStyle
            {
                Walls = new[] { b.Stone(0xE0D5BC), b.Plaster(0xEBE1C8), b.Stone(0xD3C6AA), b.Plaster(0xD9CBB4), b.Plaster(0xE3C9A4) }, Shops = shops, Signs = signs, Roof = CityRoof.Mansard, Roofs = new[] { slate, b.Paint(0x4F5A60) }, Trim = white,
                Accents = new[] { b.Paint(0x4A3A2E), b.Paint(0x3F5A4A) }, Inside = b.Plaster(0xEDE3CC), Window = CityWindow.French, MinFloors = 4, MaxFloors = 7, MinWidth = 13f, MaxWidth = 20f, Sidewalk = 4.5f, Behind = 0.7f, Tables = 0.55f,
            };
            var flat = new CityStyle
            {
                Walls = new[] { b.Plaster(0xDCD3C0), b.Windows(0xC9BFAA), b.Brick(0xA8654A), b.Windows(0xB9B4A6) }, Shops = shops, Signs = signs, Roofs = new[] { b.Concrete(0xB5AE9E), b.Plaster(0xA8604A) }, Trim = pale,
                Accents = new[] { b.Paint(0xD9D3C4), b.Paint(0x6F7F78) }, Inside = b.Plaster(0xEDE3CC), Window = CityWindow.Balconies, MinFloors = 5, MaxFloors = 11, MinWidth = 13f, MaxWidth = 18f, Coolers = 0.2f, Tanks = 0.15f, Behind = 0.7f,
            };
            old.Others = new[] { flat };
            old.Mix = 0.4f;
            // Houses of corrugated iron in the paint that was left from the ships
            var boca = new CityStyle
            {
                Walls = new[] { b.Corrugated(0x2F7FB5), b.Corrugated(0xE9B52E), b.Corrugated(0xD0483A), b.Corrugated(0x3F9A5C), b.Corrugated(0xE07A3A), b.Corrugated(0x7A5AA0), b.Corrugated(0x4FB0B5) }, Shops = shops, Signs = signs, Roof = CityRoof.Hip, Roofs = new[] { b.Corrugated(0x8E9496), b.Corrugated(0xA8604A) }, Trim = b.Paint(0xF0EBDF),
                Accents = new[] { b.Paint(0xD0483A), b.Paint(0xE9B52E), b.Paint(0x2F7FB5), b.Paint(0x3F9A5C) }, Inside = b.Planks(0xB08A5C), Window = CityWindow.Shutters, MinFloors = 2, MaxFloors = 3, MinWidth = 10f, MaxWidth = 14f, Behind = 0.9f, Tables = 0.6f,
            };
            var brick = new CityStyle
            {
                Walls = new[] { b.Brick(0xA8533A), b.Brick(0x9C4A34) }, Shops = shops, Signs = signs, Roof = CityRoof.Hip, Roofs = new[] { slate }, Trim = pale, Accents = new[] { b.Paint(0x2F4A40) }, Inside = b.Plaster(0xEDE3CC), Window = CityWindow.Sills, MinFloors = 4, MaxFloors = 4, MinWidth = 18f, MaxWidth = 24f, Alleys = 0.15f, Tables = 0.5f,
            };
            var tower = new CityStyle
            {
                Walls = new[] { b.Glass(0x6A94A4), b.Glass(0x8FB0B8), b.Windows(0xD9D3C4) }, Signs = signs, Roofs = new[] { b.Concrete(0xB5AE9E) }, Trim = white, Inside = b.Plaster(0xE6E2D8), Window = CityWindow.Lines, MinFloors = 12, MaxFloors = 26, MinWidth = 16f, MaxWidth = 21f, Behind = 0.4f, Others = new[] { brick }, Mix = 0.35f,
            };
            b.Horizon(b.Grass(0x86A05C, 0x718A4C), flat, 0.1f);
            b.NoDistantHouses = (x, z) => x > 300f;

            CityRoad Way(float width, CityStyle style, params float[] spots) => b.Road(width, style, asphalt, paving, spots);
            var west = Way(15f, old, WEST, 232f, WEST, -90f, WEST, -170f, WEST, -238f);
            var east = Way(15f, old, EAST, 232f, EAST, -90f, EAST, -170f, EAST, -238f);
            Way(13f, old, -330f, 150f, -200f, 150f, 172f, 150f);
            var corrientes = Way(14f, old, -330f, 70f, -200f, 70f, 172f, 70f);
            var mayo = Way(16f, old, -200f, -10f, 50f, -10f);
            Way(13f, old, -330f, -90f, -200f, -90f, 172f, -90f);
            Way(13f, old, -330f, -170f, -200f, -170f, 172f, -170f);
            var libertador = Way(14f, old, -330f, 232f, -200f, 232f, 172f, 232f, 262f, 256f);
            Way(13f, old, -200f, 300f, -200f, -238f);
            Way(13f, old, -122f, 232f, -122f, -240f);
            Way(13f, old, -278f, 232f, -278f, 150f);
            Way(13f, old, -278f, -90f, -278f, -244f);
            Way(13f, old, 50f, 232f, 50f, -170f);
            Way(13f, old, 110f, 232f, 110f, 70f);
            Way(15f, old, 172f, 232f, 172f, -170f);
            Way(12f, boca, -278f, -244f, -200f, -238f, -122f, -240f, WEST, -238f, EAST, -238f, 50f, -254f, 172f, -254f);
            Way(12f, boca, 50f, -170f, 50f, -254f);
            Way(12f, boca, 172f, -170f, 172f, -254f);
            // Puerto Madero
            var madero = Way(13f, brick, 234f, 226f, 234f, -240f);
            Way(13f, tower, 284f, 230f, 284f, -236f);
            foreach (float z in new[] { 226f, 110f, 20f, -70f, -160f, -236f })
                Way(12f, tower, 234f, z, 284f, z);
            Way(13f, tower, 262f, 256f, 284f, 230f);
            // On the other side of the Riachuelo
            Way(13f, boca, -200f, -340f, -60f, -322f, 60f, -336f, 200f, -336f, 300f, -340f);

            int deck = b.Concrete(0xBDB5A6), iron = b.Paint(0x4E5A5C);
            foreach (float z in new[] { 110f, -70f, -160f })
                b.Bridge(172f, z, 234f, z, 12f, 1.8f, deck, iron, 1f, false);
            WomansBridge(b, white);
            b.BridgeOver(river, -122f, -286f, HALF, 13f, 1.8f, deck, stone);
            b.BridgeOver(river, 50f, -291f, HALF, 13f, 1.8f, deck, stone);
            b.BoatRamp(river, -20f, -281f, HALF, -1f, stone);
            b.BoatRamp(river, 110f, -292f, HALF, -1f, stone);
            b.CoastRamp(312f, 168f, 342f, 168f, stone, CityVehicleType.AttackBoat);
            b.CoastRamp(312f, 100f, 342f, 100f, stone);
            b.Quays(river, HALF, stone, 0.02f, 0.66f);
            b.Quay(stone, 4f, DOCK - 16f, -274f, DOCK - 16f, 237f);
            b.Quay(stone, 4f, DOCK - 16f, 237f, DOCK + 16f, 237f);
            b.Quay(stone, 4f, DOCK + 16f, 237f, DOCK + 16f, -274f);

            int congress = b.Point("Congress", -214f, 8f, 0, 14f);
            int recoleta = b.Point("Recoleta", -156f, 250f, -1, 13f);
            int obelisk = b.Point("Obelisk", -28f, 34f, -1, 11f);
            int telmo = b.Point("San Telmo", -84f, -128f, -1, 12f);
            int mayor = b.Point("Plaza de Mayo", 74f, -8f, -1, 13f);
            int retiro = b.Point("Retiro", 80f, 190f, -1, 13f);
            int laBoca = b.Point("La Boca", 24f, -212f, -1, 11f, 18f, 95f);
            int puerto = b.Point("Puerto Madero", 258f, -28f, -1, 12f);
            int reserve = b.Point("Costanera", 302f, 134f, 1, 13f, 18f, 85f);
            b.Link(congress, recoleta, congress, obelisk, congress, telmo, recoleta, obelisk, recoleta, retiro, obelisk, mayor, obelisk, retiro, telmo, laBoca, telmo, mayor, mayor, puerto, laBoca, puerto, retiro, reserve, puerto, reserve, mayor, retiro);
            b.LinkByWater(laBoca, reserve);

            // The white needle in the middle of the avenue
            b.Landmark(-28f, 70f, 0f, 9f, 9f, () =>
            {
                int pane = b.Paint(0x4A5056);
                b.Box(0f, -0.5f, 0f, 9f, 1f, 9f, stone);
                b.Taper(0f, 0.5f, 0f, 6.6f, 6.6f, 50f, 4.6f, 4.6f, white);
                b.Taper(0f, 50.5f, 0f, 4.6f, 4.6f, 5f, 0.2f, 0.2f, white, -1, 0f, false);
                for (int side = 0; side < 4; side++)
                    b.At(0f, 0f, 0f, side * 90f, () => { b.Slab(0f, 50.8f, -2.2f, 0.9f, 1.4f, 0.4f, pane); b.Slab(0f, 0.6f, -3.2f, 1.6f, 2.6f, 0.2f, pane); });
            });
            PinkPalace(b, 142f, -10f);
            b.DomeHall(-250f, -10f, 270f, 62f, 28f, 15f, 9f, b.Stone(0xDDD5C2), white, b.Paint(0x6F9A8A));
            b.DomeHall(-84f, 106f, 180f, 44f, 26f, 17f, 0f, b.Plaster(0xE3CFA4), white, slate);
            // The first government house of the city, with its white arches
            b.Landmark(88f, -52f, 180f, 40f, 11f, () =>
            {
                int pane = b.Paint(0x4A3A2E);
                b.Hall(0f, -1f, 0.8f, 38f, 9f, 8f, white);
                b.Gable(0f, 8f, 0.8f, 39f, 9.4f, 2.6f, b.RoofTiles(0xB5603E), white);
                for (int i = -5; i <= 5; i++)
                {
                    b.Slab(i * 3.4f, 0f, -3.2f, 2f, 2.6f, 0.1f, pane);
                    b.Arch(i * 3.4f, 2.6f, -3.3f, 1.2f, 1f, 0.4f, 0.4f, pale, 0f, 8, false);
                    b.Slab(i * 3.4f, 4.4f, -3.2f, 1.4f, 2.6f, 0.1f, pane);
                }
                b.Box(0f, -1f, -0.6f, 6f, 17f, 6f, white);
                b.Round(0f, 16f, -0.6f, 8, b.Paint(0x4F7A9A), false, 3f, 0f, 2.4f, 2f, 0.4f, 3.6f, 0.2f, 6f);
                b.Disc(0f, 12f, -3.75f, 1.2f, pane, 14);
            });
            // The little white pyramid on the square
            b.Landmark(98f, -10f, 0f, 6f, 6f, () => { b.Box(0f, -0.5f, 0f, 5f, 1.6f, 5f, white); b.Taper(0f, 1f, 0f, 2.4f, 2.4f, 9f, 0.9f, 0.9f, white); b.Taper(0f, 10f, 0f, 0.8f, 0.7f, 2.4f, 0.4f, 0.4f, white, -1, 0f, false); });
            ClockTower(b, 142f, 192f);
            Cemetery(b, -244f, 190f, stone, white);
            Flower(b, -84f, 272f);
            b.Stadium(112f, -212f, 0f, 92f, 56f, b.Paint(0xE9B52E), b.Paint(0x2F4F8F), grass);
            Transporter(b, 150f, -292f);
            b.Ship(200f, 60f, 0f, 44f, 0xE6E4DC, false);
            b.Ship(206f, -120f, 180f, 50f, 0x8A2F2B, true);
            foreach (float z in new[] { 190f, 86f, -100f, -200f })
                b.HarborCrane(DOCK + 24f, z, 90f, 0xC9A02E);
            b.Market(-90f, -150f, 0f, 1, 4, 0xD0483A, 0xE9B52E, 0x2F7FB5, 0x3F9A5C);

            b.Vehicles(congress, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(reserve, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(mayor, CityVehicleType.Apc);
            b.Vehicles(obelisk, CityVehicleType.Tank);
            b.Vehicles(recoleta, CityVehicleType.Apc);
            b.Vehicles(telmo, CityVehicleType.ArmedJeep);
            b.Vehicles(retiro, CityVehicleType.Jeep);
            b.Vehicles(laBoca, CityVehicleType.Quad);
            b.Vehicles(puerto, CityVehicleType.Jeep);
            b.Turret(CityTurretType.MachineGun, -28f, 20f, 180f);
            b.Turret(CityTurretType.MachineGun, 118f, -26f, 270f);
            b.Turret(CityTurretType.AntiTank, -214f, 24f, 90f);
            b.Turret(CityTurretType.AntiTank, 298f, 116f, 270f);
            b.Turret(CityTurretType.MachineGun, 244f, -36f, 270f);
            b.Metro(-68f, 56f, 90f, "SUBTE");
            b.Metro(66f, 56f, 90f, "SUBTE");
            b.Metro(-108f, -24f, 0f, "SUBTE");

            // Jacarandas bloom along the wide avenue.
            const int PURPLE = 0x9C7FCB;
            for (float z = -226f; z < 230f; z += 13f)
            {
                bool crossing = false;
                foreach (float road in new[] { 150f, 70f, -10f, -90f, -170f })
                    crossing |= Math.Abs(z - road) < 13f;
                if (!crossing && Math.Abs(z - 34f) > 12f)
                    foreach (float x in new[] { WEST + 11f, EAST - 11f })
                        b.Tree(CityTree.Blossom, x, z, 1.15f, PURPLE);
            }
            b.Avenue(mayo, CityTree.Round, 14f, 3f, 1f);
            b.Avenue(libertador, CityTree.Round, 14f, 3f, 1.1f);
            b.Avenue(madero, CityTree.Palm, 18f, 3f, 1f);
            b.Life(grass, CityTree.Round, 0.2f, new[] { 0x26282B, 0xE0B52E, 0xF0EBDF, 0x7FA3B8, 0xB5352B }, b.Kiosk, b.FoodCart, b.Planter);
            b.Scatter(110, -140f, 285f, 200f, 7f, (x, z) => b.Tree(b.Random.Chance(0.3f) ? CityTree.Blossom : CityTree.Round, x, z, 1.2f, b.Random.Chance(0.3f) ? PURPLE : -1), (x, z) => z > 246f && x < 26f);
            b.Scatter(100, 308f, -40f, 250f, 6f, (x, z) => b.Tree(b.Random.Chance(0.6f) ? CityTree.Bush : CityTree.Poplar, x, z, 0.9f), (x, z) => x > 300f && x < 322f && z > -260f && z < 90f);

            b.Map.Radius = 318f;
            b.Map.Sky = new CitySky { Sun = 0xFFF0D2, SunPitch = 44f, SunYaw = 320f, Sky = 0x8CB4DC, Fog = 0xD0DAE2, FogDensity = 0.0012f };
            b.Map.Eye = new V3(-34f, 24f, -34f);
            b.Map.Target = new V3(-27f, 22f, 70f);
            return b.Finish();
        }

        private static void PinkPalace(CityBuilder b, float x, float z)
        {
            int pink = b.Plaster(0xD98A80), trim = b.Paint(0xF0DCCB), pane = b.Paint(0x4A3E3E), roof = b.Paint(0x5F666A);
            b.Landmark(x, z, 90f, 66f, 34f, () =>
            {
                b.Hall(0f, -1f, 2f, 64f, 14f, 27f, pink);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Hall(side * 24f, -1f, -0.4f, 15f, 17f, 29f, pink);
                    b.Taper(side * 24f, 16f, -0.4f, 15.6f, 29.6f, 2f, 11f, 25f, roof);
                    b.Slab(side * 24f, 15.4f, -14.9f, 15.6f, 0.7f, 0.5f, trim, false);
                }
                // The high arch between both halves
                b.Hall(0f, -1f, -1.4f, 13f, 18f, 27f, pink);
                b.Slab(0f, 0f, -14.9f, 6f, 9f, 0.1f, pane);
                b.Arch(0f, 9f, -15f, 3.4f, 3.4f, 0.8f, 0.8f, trim, 0f, 12, false);
                b.Disc(0f, 9f, -14.96f, 3f, pane, 16);
                b.Gable(0f, 17f, -1.4f, 27f, 13.4f, 3f, roof, pink, 90f);
                for (int side = 0; side < 4; side++)
                {
                    float length = side % 2 == 0 ? 60f : 25f;
                    int face = side;
                    b.At(0f, 0f, 0f, side * 90f, () =>
                    {
                        for (float along = -length / 2f + 1.5f; along < length / 2f - 1f; along += 3.6f)
                        {
                            float away = face % 2 == 1 ? 32f : face == 2 ? 15.5f : Math.Abs(along) > 16.4f ? 14.9f : 11.5f;
                            if (face == 0 && Math.Abs(along) < 7.4f)
                                continue;
                            b.Slab(along, 1f, -away, 1.5f, 3.2f, 0.1f, pane);
                            b.Slab(along, 6f, -away, 1.5f, 4.4f, 0.1f, pane);
                            b.Arch(along, 10.4f, -away - 0.1f, 0.95f, 0.9f, 0.3f, 0.3f, trim, 0f, 6, false);
                            b.Slab(along, 5.4f, -away, 2.6f, 0.3f, 0.9f, trim);
                            b.Slab(along + 1.8f, 0f, -away, 0.5f, 12.4f, 0.3f, trim, true, false);
                        }
                    });
                }
                b.Slab(0f, 12.4f, -11.5f, 34f, 0.7f, 0.5f, trim, false);
                b.Cylinder(0f, 19f, -2f, 0.12f, 11f, trim, 5, false);
                for (int i = 0; i < 3; i++)
                    b.Slab(2f, 28f - i * 0.8f, -2f, 3.8f, 0.8f, 0.05f, b.Paint(i == 1 ? 0xF4F2EC : 0x8FC0E3));
            });
        }

        private static void ClockTower(CityBuilder b, float x, float z)
        {
            int brick = b.Brick(0xA8533A, 0xD9CBB0), stone = b.Paint(0xE3D8C0), copper = b.Paint(0x6F9A8A), pane = b.Paint(0x35302C);
            b.Landmark(x, z, 0f, 15f, 15f, () =>
            {
                b.Box(0f, -0.6f, 0f, 14f, 1.6f, 14f, stone);
                b.Hall(0f, 1f, 0f, 9f, 6f, 9f, stone);
                b.Hall(0f, 7f, 0f, 7f, 32f, 7f, brick);
                b.Box(0f, 39f, 0f, 8.4f, 1f, 8.4f, stone);
                b.Hall(0f, 40f, 0f, 7f, 7f, 7f, brick);
                b.Box(0f, 47f, 0f, 8.4f, 1f, 8.4f, stone);
                b.Round(0f, 48f, 0f, 8, stone, false, 2.8f, 0f, 2.8f, 3f);
                b.Dome(0f, 51f, 0f, 3.2f, 3.4f, copper, 8, false);
                b.Cylinder(0f, 54f, 0f, 0.12f, 4f, copper, 5, false);
                for (int side = 0; side < 4; side++)
                {
                    b.At(0f, 0f, 0f, side * 90f, () =>
                    {
                        b.Disc(0f, 43.5f, -3.56f, 2.6f, stone, 20);
                        b.Beam(new V3(0f, 43.5f, -3.62f), new V3(0.2f, 45.6f, -3.62f), 0.2f, 0.05f, pane, false);
                        b.Beam(new V3(0f, 43.5f, -3.62f), new V3(-1.2f, 43f, -3.62f), 0.26f, 0.05f, pane, false);
                        for (float y = 11f; y < 36f; y += 7f)
                            b.Slab(0f, y, -3.5f, 1.2f, 3f, 0.1f, pane);
                        foreach (float corner in new[] { -3.3f, 3.3f })
                            b.Slab(corner, 7f, -3.5f, 0.9f, 32f, 0.2f, stone, true, false);
                    });
                }
            });
        }

        /// <summary>
        /// Rows of small stone houses for the dead, with narrow lanes between them
        /// </summary>
        private static void Cemetery(CityBuilder b, float x, float z, int stone, int white)
        {
            int pane = b.Paint(0x35302C), dark = b.Stone(0x8E877A);
            for (int row = 0; row < 6; row++)
            {
                for (int column = 0; column < 5; column++)
                {
                    if (row == 2 && column == 2)
                        continue;
                    float px = x - 24f + column * 10.5f, pz = z - 24f + row * 10f, height = b.Random.Range(3.4f, 5.4f);
                    int wall = b.Random.Pick(stone, white, dark), kind = b.Random.Range(0, 3);
                    b.OnGround(px, pz, row % 2 == 0 ? 0f : 180f, () =>
                    {
                        b.Box(0f, -1f, 0f, 5.4f, 1.4f, 6f, dark);
                        b.Box(0f, 0.4f, 0f, 4.4f, height, 5f, wall);
                        b.Slab(0f, 0.4f, -2.5f, 1.4f, 2.4f, 0.1f, pane);
                        if (kind == 0)
                            b.Gable(0f, 0.4f + height, 0f, 5.4f, 5f, 1.4f, dark, wall, 90f);
                        else if (kind == 1)
                            b.Dome(0f, 0.4f + height, 0f, 2f, 2f, dark, 10);
                        else
                            b.Box(0f, 0.4f + height, 0f, 5f, 0.6f, 5.6f, white);
                        b.Cross(0f, 0.4f + height + (kind == 2 ? 0.6f : kind == 0 ? 1.3f : 1.9f), 0f, 1.2f, white);
                    });
                    b.Reserve(px, pz, 5.4f, 6f);
                }
            }
            b.Statue(x - 3f, z - 4f, 0f, 5f, stone, b.Paint(0x4E5A50));
        }

        /// <summary>
        /// The huge flower of steel in its pond
        /// </summary>
        private static void Flower(CityBuilder b, float x, float z)
        {
            int steel = b.Glass(0xB9C6CE), shade = b.Paint(0x8E9AA2), pond = b.Paint(0x4F7F92);
            b.Landmark(x, z, 0f, 30f, 30f, () =>
            {
                b.Round(0f, -0.5f, 0f, 24, b.Stone(0xCDC2AC), true, 14f, 0f, 14f, 1f, 13f, 1f, 13f, 0.7f);
                b.Disc(0f, 0f, 0f, 0.1f, pond, 6);
                b.Round(0f, 0.2f, 0f, 24, pond, false, 13f, 0f, 0.1f, 0.05f);
                b.Round(0f, 0f, 0f, 8, shade, true, 1.6f, 0f, 1f, 5f, 0.2f, 6f);
                for (int i = 0; i < 6; i++)
                {
                    b.At(0f, 4f, 0f, i * 60f, () =>
                    {
                        V3[] rim = { new V3(0f, 0f, -0.6f), new V3(0f, 3f, -4.5f), new V3(0f, 9f, -8.6f), new V3(0f, 16f, -11f) };
                        float[] half = { 0.5f, 3.4f, 4.6f, 0.3f };
                        for (int p = 0; p < 3; p++)
                        {
                            V3 L(int k) => new V3(-half[k], rim[k].Y, rim[k].Z);
                            V3 R(int k) => new V3(half[k], rim[k].Y, rim[k].Z);
                            b.Panel(L(p), R(p), R(p + 1), L(p + 1), steel);
                            b.Panel(L(p + 1), R(p + 1), R(p), L(p), shade);
                        }
                    });
                }
            });
        }

        /// <summary>
        /// The white footbridge over the dock whose needle leans over the water
        /// </summary>
        private static void WomansBridge(CityBuilder b, int white)
        {
            b.Bridge(180f, -10f, 224f, -10f, 6f, 0.8f, b.Planks(0xC9B58E), white, 1f, false);
            b.Beam(new V3(196f, 4f, -7f), new V3(214f, 38f, -7f), 1.8f, 1.8f, white, false);
            b.Cylinder(196f, -6f, -10f, 2.4f, 10.4f, white, 14);
            for (int i = 1; i <= 9; i++)
                b.Beam(new V3(196f + 1.8f * i, 4f + 3.4f * i, -7f), new V3(197f + 2.8f * i, 6f, -7.2f), 0.12f, 0.12f, white, false);
        }

        /// <summary>
        /// The old iron bridge that carried a platform over the river
        /// </summary>
        private static void Transporter(CityBuilder b, float x, float z)
        {
            int iron = b.Paint(0x3F4648);
            foreach (float side in new[] { -1f, 1f })
            {
                b.At(x, 4f, z + side * 23f, 0f, () => b.LatticeTower(new[] { iron }, 6, 0f, 4.4f, 0.7f, 36f, 3f, 0.6f));
                b.Reserve(x, z + side * 23f, 10f, 10f);
            }
            foreach (float side in new[] { -3f, 3f })
            {
                b.Beam(new V3(x + side, 40f, z - 30f), new V3(x + side, 40f, z + 30f), 0.6f, 0.8f, iron, false);
                b.Beam(new V3(x + side, 46f, z - 24f), new V3(x + side, 46f, z + 24f), 0.6f, 0.6f, iron, false);
                for (int i = -4; i < 4; i++)
                {
                    b.Beam(new V3(x + side, 40f, z + i * 6f), new V3(x + side, 46f, z + (i + 1) * 6f), 0.35f, 0.35f, iron, false);
                    b.Beam(new V3(x + side, 46f, z + i * 6f), new V3(x + side, 40f, z + (i + 1) * 6f), 0.35f, 0.35f, iron, false);
                }
            }
            b.Box(x, 6.4f, z + 9f, 8f, 0.6f, 7f, b.Planks());
            foreach (float side in new[] { -3f, 3f })
                foreach (float end in new[] { -3f, 3f })
                    b.Beam(new V3(x + side, 7f, z + 9f + end), new V3(x + side, 40f, z + 9f), 0.1f, 0.1f, iron, false);
        }
    }
}

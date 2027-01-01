using System;
using static RavenM.Cities.Layouts.Shared;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Madrid from the Royal Palace to the Retiro: the red square of Plaza Mayor, Gran Via, Cibeles and the Puerta de Alcala, with
    /// the stadium and the leaning towers in the north.
    /// </summary>
    public static class Madrid
    {
        private static readonly float[] MANZANARES = { -284f, 470f, -282f, 240f, -290f, 90f, -280f, -60f, -270f, -200f, -262f, -470f };
        private const float HALF = 11f, PALACE_X = -214f, PALACE_Z = 4f, MAYOR_X = -92f, MAYOR_Z = -94f, CIBELES_X = 96f, CIBELES_Z = 24f, ALCALA_X = 198f, ALCALA_Z = 40f, LAKE_X = 258f, LAKE_Z = -66f, TEMPLE_X = -214f, TEMPLE_Z = 196f, RING_X = 257f, RING_Z = 206f, STADIUM_X = 22f, STADIUM_Z = 250f;

        private static float Lake(float x, float z) => (float)Math.Pow(Math.Pow(Math.Abs(x - LAKE_X) / 40f, 4) + Math.Pow(Math.Abs(z - LAKE_Z) / 24f, 4), 0.25);

        private static bool InRetiro(float x, float z) => x > 190f && z < 6f && z > -188f;

        public static CityMap Build()
        {
            var b = new CityBuilder("madrid", "Madrid", 1561);
            b.Grows(CityTree.Round, CityTree.Plane, CityTree.Round, CityTree.Oak);
            b.Grows(CityTree.Pine, CityTree.StonePine, CityTree.Cypress);
            b.Meadow = new CityMeadow { Height = 0.3f, Flowers = new[] { 0xD9483E, 0xF2D24B, 0xF6F0E4 }, Blooming = 0.07f };
            int stone = b.Stone(0xC9BDA4), paving = b.Paving(0xC6BBA6), asphalt = b.Asphalt, grass = b.Grass(0x7F9C4C, 0x6A863F), dry = b.Grass(0xA8A060, 0x8F8A4E), bed = b.Dirt(0x7A6E52, 0x665C44), court = b.Paving(0xDCD0B8), gravel = b.Sand(0xD9C49A, 0xC9B286), white = b.Paint(0xF4F0E6), cream = b.Stone(0xE9DFC8), slate = b.RoofTiles(0x4F565E);
            var river = new CityRiver(MANZANARES, 3);
            b.Landscape((x, z) =>
            {
                float land = 5f + CityMath.Fractal(x / 90f, z / 90f, 5, 2) * 0.6f + Hill(x, z, PALACE_X, PALACE_Z, 48f, 74f, 3.4f) + Hill(x, z, TEMPLE_X, TEMPLE_Z, 30f, 62f, 5f);
                // The country park on the other side goes up and down.
                land += CityMath.Smooth(-306f, -350f, x) * (2f + 9f * CityMath.Fractal(x / 50f, z / 50f, 9, 2));
                land = CityMath.Lerp(-2.4f, land, CityBuilder.Bank(river, x, z, HALF));
                return CityMath.Lerp(-1.4f, land, CityMath.Smooth(0.95f, 1.06f, Lake(x, z)));
            }, paving);
            bool InTemple(float x, float z) => Away(x, z, TEMPLE_X, TEMPLE_Z) < 48f;
            bool InSabatini(float x, float z) => In(x, z, PALACE_X, 78f, 34f, 14f);
            b.Cover(grass, (x, z, h) => InRetiro(x, z) || InTemple(x, z) || InSabatini(x, z) || In(x, z, -250f, -20f, 9f, 60f));
            b.Cover(dry, (x, z, h) => x < -304f);
            b.Cover(court, (x, z, h) => In(x, z, PALACE_X, PALACE_Z, 34f, 60f) || In(x, z, MAYOR_X, MAYOR_Z, 36f, 28f));
            b.Cover(gravel, (x, z, h) => InRetiro(x, z) && (Math.Abs(Lake(x, z) - 1.2f) < 0.12f || Math.Abs(x - 212f - 6f * CityMath.Sin(z * 2f)) < 3.4f || Math.Abs(z + 112f - 5f * CityMath.Sin(x * 2f)) < 3.4f || Math.Abs(x - 318f) < 3.4f || Away(x, z, 236f, -150f) < 15f));
            b.Cover(bed, (x, z, h) => h < 0.8f);
            b.NoHouses = (x, z) => river.Distance(x, z) < HALF + 10f || x < -262f || InRetiro(x, z) || InTemple(x, z) || In(x, z, PALACE_X, 20f, 40f, 78f) || In(x, z, MAYOR_X, MAYOR_Z, 42f, 34f) || In(x, z, -36f, -32f, 30f, 28f) || Away(x, z, CIBELES_X, CIBELES_Z) < 34f || Away(x, z, ALCALA_X, ALCALA_Z) < 32f || In(x, z, 138f, -11f, 32f, 22f) || In(x, z, 130f, -106f, 28f, 50f) || In(x, z, 150f, -250f, 38f, 26f) || Away(x, z, RING_X, RING_Z) < 42f || In(x, z, STADIUM_X, STADIUM_Z, 52f, 42f) || In(x, z, 58f, 320f, 14f, 15f) || In(x, z, 134f, 320f, 14f, 15f) || Away(x, z, 60f, 38f) < 14f || In(x, z, -214f, -102f, 24f, 32f) || In(x, z, PALACE_X, -92f, 34f, 46f);

            string[] signs = { "TAPAS", "CHURROS", "JAMON", "FLAMENCO", "VINO", "TEATRO", "LIBROS", "HOTEL", "CAFE", "FARMACIA", "PAELLA", "MODA" };
            int[] shops = { b.Shops(0x5A3A30, 0xC9382E), b.Shops(0x3A4A44, 0xE9B93A), b.Shops(0x2F3E52, 0xF0EBDF), b.Shops(0x6A4A30, 0x3F8A5C) };
            int[] tiles = { b.RoofTiles(0xB5694A), b.RoofTiles(0xA85E42), b.RoofTiles(0xC07A56) };
            int iron = b.Paint(0x35383A);
            var old = new CityStyle
            {
                Walls = new[] { b.Plaster(0xE6C79A), b.Plaster(0xD9A070), b.Plaster(0xE9DCC0), b.Plaster(0xD08A70), b.Plaster(0xC9B48E), b.Plaster(0xE3B8A0) }, Shops = shops, Signs = signs, Roof = CityRoof.Hip, Roofs = tiles, Trim = b.Paint(0xF0E6D0), Accents = new[] { iron, b.Paint(0x5A4A3A) }, Inside = b.Plaster(0xEFE6D2),
                Window = CityWindow.Balconies, MinFloors = 3, MaxFloors = 5, MinWidth = 10f, MaxWidth = 16f, Sidewalk = 3.5f, Behind = 0.9f, Alleys = 0.12f, Banners = 0.3f, Tables = 0.5f,
            };
            var grand = new CityStyle
            {
                Walls = new[] { b.Haussmann(0xE6DAC0), b.Haussmann(0xDCCBA8), b.Brick(0xB0694E, 0xCDB49A), b.Haussmann(0xEDE4D2) }, Shops = shops, Signs = signs, Roof = CityRoof.Mansard, Roofs = new[] { slate, b.Concrete(0x8A7F72) }, Trim = white, Accents = new[] { iron }, Inside = b.Plaster(0xEFE8D8),
                Window = CityWindow.French, MinFloors = 5, MaxFloors = 8, MinWidth = 15f, MaxWidth = 21f, Sidewalk = 5f, Behind = 0.7f, Alleys = 0.1f, Banners = 0.6f, Tables = 0.3f,
            };
            var modern = new CityStyle
            {
                Walls = new[] { b.Glass(0x6F8F9C), b.Brick(0xA8583E, 0xC9A88E), b.Windows(0xDDD3BE), b.Glass(0x46545E) }, Shops = shops, Signs = signs, Roofs = new[] { b.Concrete(0xB5AC9A) }, Trim = b.Paint(0xD9D3C6), Accents = new[] { iron }, Inside = b.Plaster(0xE9E3D6),
                Window = CityWindow.Lines, MinFloors = 6, MaxFloors = 14, MinWidth = 16f, MaxWidth = 23f, Sidewalk = 6f, Behind = 0.5f, Others = new[] { grand }, Mix = 0.5f,
            };
            b.Horizon(b.Grass(0xB0A468, 0x989054), old, 0.03f);
            b.NoDistantHouses = (x, z) => x < -270f;

            CityRoad Way(float width, CityStyle style, params float[] spots) => b.Road(width, style, asphalt, paving, spots);
            // Castellana, the long avenue
            var north = Way(24f, modern, CIBELES_X, CIBELES_Z + 24f, 96f, 150f, 96f, 340f);
            var prado = Way(22f, grand, CIBELES_X, CIBELES_Z - 24f, 96f, -100f, 96f, -200f, 96f, -340f);
            b.Road(13f, null, asphalt, paving, Circle(CIBELES_X, CIBELES_Z, 24f));
            b.Road(13f, null, asphalt, paving, Circle(ALCALA_X, ALCALA_Z, 23f));
            var alcala = Way(17f, grand, CIBELES_X + 24f, CIBELES_Z + 4f, ALCALA_X - 23f, ALCALA_Z - 2f);
            Way(17f, grand, ALCALA_X + 23f, ALCALA_Z + 4f, 340f, 62f);
            Way(17f, grand, CIBELES_X - 24f, CIBELES_Z - 2f, 34f, 8f, -8f, -14f);
            var via = Way(20f, grand, 34f, 8f, -8f, 44f, -70f, 86f, -124f, 112f, -168f, 124f);
            // The old town around Sol
            Way(12f, old, -60f, -24f, -110f, -34f, -172f, -44f);
            Way(12f, old, -58f, -12f, -110f, 14f, -172f, 22f);
            Way(13f, old, -168f, 124f, -172f, 22f, -172f, -44f, -166f, -150f, -160f, -340f);
            Way(10f, old, -36f, 62f, -36f, -8f);
            Way(10f, old, -88f, -30f, -90f, -62f);
            Way(12f, old, -94f, -126f, -98f, -210f, -104f, -340f);
            Way(12f, old, -54f, -94f, -6f, -108f, 44f, -142f, 88f, -192f);
            Way(11f, old, -8f, -30f, 40f, -44f, 88f, -58f);
            Way(10f, old, -6f, -30f, -6f, -108f);
            Way(10f, old, 40f, -44f, 44f, -142f);
            Way(10f, old, -130f, -94f, -168f, -98f);
            Way(10f, old, -110f, 14f, -112f, 104f);
            Way(11f, old, -166f, -150f, -96f, -158f, -6f, -162f, 44f, -142f);
            Way(11f, old, -164f, -210f, -98f, -210f, -2f, -216f, 88f, -200f);
            Way(11f, old, -160f, -276f, -100f, -276f, 88f, -272f);
            Way(11f, old, -6f, -108f, -2f, -216f, -6f, -340f);
            Way(11f, old, 44f, -206f, 44f, -340f);
            Way(11f, old, -52f, -94f, -50f, -160f, -52f, -340f);
            // Malasana in the north
            foreach (float x in new[] { -124f, -70f })
                Way(11f, old, x, x < -100f ? 112f : 86f, x, 340f);
            Way(11f, old, -36f, 62f, -36f, 340f);
            Way(10f, old, 26f, 18f, 24f, 196f);
            Way(11f, old, -166f, 158f, 86f, 152f);
            Way(11f, old, -10f, 46f, -10f, 96f, 86f, 96f);
            Way(12f, old, -164f, 200f, 86f, 196f);
            Way(12f, old, -160f, 256f, -36f, 256f);
            Way(12f, modern, -160f, 302f, 86f, 302f);
            Way(13f, old, -168f, 124f, -166f, 158f, -162f, 210f, -160f, 340f);
            // Salamanca in the east
            foreach (float x in new[] { 156f, 210f })
                Way(13f, grand, x, x < 200f ? 46f : 64f, x, 340f);
            Way(13f, grand, 306f, 58f, 306f, 340f);
            foreach (float z in new[] { 104f, 154f, 258f, 302f })
                Way(13f, grand, 106f, z, 340f, z);
            Way(13f, grand, 106f, 206f, 210f, 206f);
            // Around the Retiro and the station
            var park = Way(14f, grand, ALCALA_X - 8f, ALCALA_Z - 24f, 180f, -20f, 180f, -196f, 96f, -200f);
            Way(14f, modern, 180f, -196f, 340f, -200f);
            Way(13f, modern, 208f, -200f, 206f, -340f);
            Way(13f, modern, 274f, -200f, 272f, -340f);
            Way(13f, modern, 106f, -294f, 340f, -290f);
            // Across the river
            b.Quays(river, HALF, stone, 0.03f, 0.97f, 80);
            b.BridgeOver(river, -286f, 118f, HALF, 13f, 1.4f, b.Concrete(0xC4B9A4), stone, CityBridge.Arches);
            b.BridgeOver(river, -272f, -152f, HALF, 14f, 1.4f, b.Concrete(0xC4B9A4), stone, CityBridge.Arches);
            Way(13f, old, -168f, 124f, -230f, 122f, -270f, 119f);
            Way(13f, old, -166f, -150f, -220f, -152f, -255f, -152f);
            Way(13f, null, -306f, 117f, -330f, 116f);
            Way(13f, null, -291f, -152f, -320f, -152f);
            Way(12f, null, -384f, 150f, -330f, 116f, -324f, 20f, -318f, -60f, -320f, -152f, -384f, -220f);
            b.Plaza(-36f, -22f, 54f, 30f, 0f, paving);

            int palace = b.Point("Royal Palace", PALACE_X + 2f, PALACE_Z - 54f, 0, 12f, 18f, 90f);
            int casa = b.Point("Casa de Campo", -322f, -18f, -1, 10f);
            int debod = b.Point("Temple of Debod", TEMPLE_X + 24f, TEMPLE_Z - 24f, -1, 9f);
            int mayor = b.Point("Plaza Mayor", MAYOR_X + 12f, MAYOR_Z, -1, 9f);
            int sol = b.Point("Puerta del Sol", -34f, -22f, -1, 9f);
            int latina = b.Point("La Latina", -98f, -210f, -1, 9f);
            int callao = b.Point("Gran Via", -70f, 86f, -1, 9f);
            int malasana = b.Point("Malasana", -70f, 198f, -1, 9f);
            int bernabeu = b.Point("Stadium", STADIUM_X, STADIUM_Z, -1, 10f);
            int cibeles = b.Point("Cibeles", CIBELES_X + 4f, CIBELES_Z - 42f, -1, 9f);
            int atocha = b.Point("Atocha", 96f, -222f, -1, 10f);
            int retiro = b.Point("Retiro", 226f, -112f, -1, 10f);
            int ventas = b.Point("Bullring", RING_X, RING_Z, -1, 9f);
            int towers = b.Point("Salamanca", 306f, 104f, 1, 12f, 18f, 90f);
            b.Link(palace, casa, palace, debod, palace, mayor, casa, debod, debod, callao, debod, malasana, mayor, sol, mayor, latina, latina, atocha, sol, callao, callao, malasana, malasana, bernabeu, sol, cibeles, callao, cibeles, cibeles, bernabeu, cibeles, atocha, atocha, retiro, cibeles, retiro, bernabeu, ventas, cibeles, ventas, ventas, towers, retiro, towers);

            Palace(b, cream, slate);
            Cathedral(b, PALACE_X, -102f, 180f, 30f, 52f, 17f, b.Windows(0xE6DCC6, 0x4A545C), cream, slate, 2, 27f, 12f, slate, true, 14f);
            Mayor(b, slate, cream);
            Sol(b, white);
            Metropolis(b, white);
            Cibeles(b, white);
            Gate(b, cream);
            Museum(b, cream);
            Station(b);
            Debod(b);
            Retiro(b, white, cream);
            Bowl(b, RING_X, RING_Z, 0f, 62f, 62f, 11f, b.Brick(0xC98A64, 0xDCC0A0), b.Paint(0xE9C64E), b.Brick(0xB5583C, 0xD9B890), b.RoofTiles(0xB5694A), b.Sand(0xE3BE7C, 0xD6AE6C), 4f, true);
            Bowl(b, STADIUM_X, STADIUM_Z, 0f, 92f, 72f, 20f, b.Paint(0x2F4FA0), white, b.Concrete(0xD0D0CC), b.Paint(0xD9DCDD), b.Grass(0x5FA048, 0x4F8C3C), 15f);
            Goals(b, STADIUM_X, STADIUM_Z, 0f, 46f);
            LeaningTowers(b);
            b.Fountain(-168f, 150f, 3f, stone);
            b.Market(-116f, -186f, 0f, 1, 3, 0xC9382E, 0xE9B93A, 0xF0EBDF, 0x3F8A5C);
            b.Market(-58f, 216f, 90f, 1, 3, 0xC9382E, 0xE9B93A, 0xF0EBDF, 0x3F8A5C);

            Army(b, palace, towers, new[] { bernabeu, atocha }, new[] { cibeles, casa, sol }, new[] { debod, retiro }, new[] { mayor, latina, callao, ventas, malasana });
            b.VehicleAt(CityVehicleType.TransportHelicopter, PALACE_X - 18f, PALACE_Z - 54f, 0f);
            b.VehicleAt(CityVehicleType.TransportHelicopter, 272f, 84f, 270f);
            b.Turret(CityTurretType.AntiAir, TEMPLE_X + 4f, TEMPLE_Z - 34f, 90f);
            b.Turret(CityTurretType.AntiAir, 300f, -150f, 270f);
            b.Turret(CityTurretType.AntiTank, 112f, -12f, 300f);
            b.Turret(CityTurretType.AntiTank, -14f, -24f, 270f);
            b.Turret(CityTurretType.MachineGun, MAYOR_X, MAYOR_Z + 12f, 0f);
            b.Turret(CityTurretType.MachineGun, -54f, 100f, 130f);
            b.Turret(CityTurretType.AntiTank, 84f, 232f, 180f);
            b.Turret(CityTurretType.MachineGun, 198f, -104f, 270f);
            b.Metro(-52f, -14f, 90f, "METRO");
            b.Metro(112f, 128f, 0f, "METRO");

            b.Avenue(north, CityTree.Plane, 18f, 3f, 1f);
            b.Avenue(prado, CityTree.Plane, 18f, 3f, 1f);
            b.Avenue(alcala, CityTree.Round, 18f, 3f, 0.9f);
            b.Avenue(park, CityTree.Round, 20f, 3f, 0.9f);
            b.Bus(-30f, 60f, 120f, 0x3E6FC4);
            b.Bus(100f, 180f, 0f, 0x3E6FC4);
            b.Life(grass, CityTree.Plane, 0.3f, new[] { 0xF0EDE4, 0xB9BEC2, 0x26282B, 0xC9302E, 0x3E6FC4, 0xC9A04A }, b.Planter, b.Kiosk, b.Bicycles, b.Planter);
            b.Scatter(130, 260f, -90f, 110f, 7f, (x, z) => b.Tree(b.Random.Pick(CityTree.Round, CityTree.Plane, CityTree.Pine, CityTree.Oak), x, z, 1f), (x, z) => InRetiro(x, z) && Lake(x, z) > 1.36f && Away(x, z, 236f, -150f) > 20f);
            b.Scatter(50, TEMPLE_X, TEMPLE_Z, 46f, 6f, (x, z) => b.Tree(b.Random.Pick(CityTree.StonePine, CityTree.Cypress, CityTree.Round), x, z, 1f), (x, z) => InTemple(x, z) && Away(x, z, TEMPLE_X, TEMPLE_Z) > 29f);
            b.Scatter(130, -340f, 0f, 330f, 8f, (x, z) => b.Tree(b.Random.Pick(CityTree.StonePine, CityTree.Oak, CityTree.Oak), x, z, 1f), (x, z) => x < -308f);

            b.Map.Radius = 326f;
            b.Map.Sky = new CitySky { Sun = 0xFFEBC8, SunPitch = 46f, SunYaw = 215f, Sky = 0x5F9EDC, Fog = 0xD9DFE0, FogDensity = 0.001f };
            b.Map.Eye = new V3(76f, 44f, 66f);
            b.Map.Target = new V3(122f, 16f, -20f);
            return b.Finish();
        }

        /// <summary>
        /// The Royal Palace: four long wings around a court, with statues on the roof
        /// </summary>
        private static void Palace(CityBuilder b, int stone, int slate)
        {
            int wall = b.Haussmann(0xEFE6D2), lead = b.Concrete(0x8F949A);
            b.Landmark(PALACE_X, PALACE_Z + 12f, 0f, 62f, 78f, () =>
            {
                b.Hall(-18.5f, -1f, -31f, 21f, 18f, 13f, wall, lead);
                b.Hall(18.5f, -1f, -31f, 21f, 18f, 13f, wall, lead);
                b.Hall(0f, 5f, -31f, 16f, 12f, 13f, wall, lead);
                b.Hall(0f, -1f, 31f, 58f, 18f, 13f, wall, lead);
                foreach (float side in new[] { -1f, 1f })
                    b.Hall(side * 22.5f, -1f, 0f, 13f, 18f, 49f, wall, lead);
                // Flat pillars all around, and the edge with its statues
                for (int side = 0; side < 4; side++)
                    b.At(0f, 0f, 0f, side * 90f, () =>
                    {
                        float half = side % 2 == 0 ? 29f : 37.5f, away = side % 2 == 0 ? 37.5f : 29f;
                        for (float along = -half + 1f; along <= half; along += 7f)
                            if (side != 0 || Math.Abs(along) > 4.5f)
                                b.Slab(along, 4.2f, -away, 1f, 12f, 0.5f, stone);
                        b.Slab(0f, 16.6f, -away, half * 2f + 1f, 0.9f, 0.8f, stone, false);
                        for (float along = -half + 1f; along <= half; along += 2f)
                            b.Box(along, 17.5f, -away + 0.2f, 0.4f, 1.1f, 0.4f, stone, -1, 0f, false);
                        b.Box(0f, 18.6f, -away + 0.2f, half * 2f, 0.3f, 0.7f, stone, -1, 0f, false);
                        for (float along = -half + 4f; along <= half; along += 10f)
                            b.Round(along, 18.9f, -away + 0.2f, 6, stone, false, 0.6f, 0f, 0.5f, 1.4f, 0.6f, 2.2f, 0.25f, 2.6f, 0.34f, 3f, 0f, 3.4f);
                    });
                foreach (float side in new[] { -4.6f, 4.6f })
                    b.Cylinder(side, -0.5f, -38f, 0.9f, 15.5f, stone, 12);
                b.Box(0f, 15f, -38f, 12f, 1.6f, 2f, stone);
                b.Box(0f, 18.5f, -36f, 9f, 5f, 3f, stone);
                b.Disc(0f, 21f, -37.6f, 1.7f, b.Paint(0xF4F0E0), 18);
                b.Gable(0f, 23.5f, -36f, 10f, 3.6f, 1.6f, slate, stone);
                b.Box(0f, 25f, -36f, 0.16f, 7f, 0.16f, b.Paint(0xE0E0DC), -1, 0f, false);
                b.Box(1.7f, 29.6f, -36f, 3.2f, 0.6f, 0.08f, b.Paint(0xC9302E), -1, 0f, false);
                b.Box(1.7f, 30.2f, -36f, 3.2f, 1.1f, 0.08f, b.Paint(0xF2C23A), -1, 0f, false);
                b.Box(1.7f, 31.3f, -36f, 3.2f, 0.6f, 0.08f, b.Paint(0xC9302E), -1, 0f, false);
                b.Box(22.5f, 17f, 24f, 9f, 7f, 9f, stone);
                b.Dome(22.5f, 24f, 24f, 4.8f, 5f, slate, 14);
            });
            foreach (float x in new[] { -18f, 0f, 18f })
                Pool(b, PALACE_X + x, 80f, 0f, 9f, 12f, stone);
        }

        /// <summary>
        /// Four red houses with slate roofs around a square, with a walk behind pillars. There is a gate in the middle of each.
        /// </summary>
        private static void Mayor(CityBuilder b, int slate, int stone)
        {
            int red = b.Windows(0xB5503A, 0x55483E), dark = b.Paint(0x3F464E), gold = b.Paint(0xD9A93A);
            b.Landmark(MAYOR_X, MAYOR_Z, 0f, 80f, 64f, () =>
            {
                for (int side = 0; side < 4; side++)
                {
                    b.At(0f, 0f, 0f, side * 90f, () =>
                    {
                        float half = side % 2 == 0 ? 39f : 21f, away = side % 2 == 0 ? 26.5f : 34.5f;
                        foreach (float end in new[] { -1f, 1f })
                        {
                            float from = 4.5f, wide = half - from, at = end * (from + wide / 2f);
                            b.Hall(at, -1f, away, wide, 14.5f, 9f, red, slate);
                            b.Gable(at, 13.5f, away, wide, 10f, 4.4f, slate, red);
                            for (float along = from + 3f; along < half - 1f; along += 6f)
                            {
                                b.Box(end * along, 13.5f, away - 4f, 1.7f, 2.4f, 1.8f, red, slate, 0f, false);
                                b.Box(end * along, 14f, away - 5f, 0.9f, 1.3f, 0.1f, dark, -1, 0f, false);
                            }
                            for (float along = from; along < half - 8f; along += 4f)
                                b.Box(end * along, -0.5f, away - 7.4f, 0.8f, 4.6f, 0.8f, stone);
                            b.Box(end * (from + (half - 8f - from) / 2f), 4.1f, away - 6.2f, half - 8f - from, 0.5f, 3.4f, stone);
                        }
                        // The house above the gate
                        b.Box(0f, 6f, away, 9.4f, 8.5f, 8f, red, slate);
                        b.Arch(0f, 2.8f, away - 4.2f, 4.2f, 3f, 0.5f, 0.6f, stone, 0f, 10, false);
                        b.Gable(0f, 14.5f, away, 9.4f, 9f, 4.2f, slate, red);
                        if (side % 2 == 0)
                            foreach (float end in new[] { -6.6f, 6.6f })
                            {
                                b.Box(end, 13f, away - 2.4f, 4.4f, 6.5f, 4.4f, red);
                                b.Taper(end, 19.5f, away - 2.4f, 5f, 5f, 5.4f, 1f, 1f, slate);
                                b.Box(end, 24.9f, away - 2.4f, 0.16f, 3f, 0.16f, gold, -1, 0f, false);
                            }
                    });
                }
            });
            Rider(b, MAYOR_X, MAYOR_Z, 0f, stone, b.Paint(0x4F5F54), 3.4f);
        }

        /// <summary>
        /// The house with the clock, the bear at its tree, and the sign on the roof
        /// </summary>
        private static void Sol(CityBuilder b, int white)
        {
            int wall = b.Windows(0xC9694E, 0x4A4440), bronze = b.Paint(0x5F5444), leaf = b.Paint(0x4F6A48), stone = b.Stone(0xCFC4AC);
            b.Landmark(-36f, -49f, 180f, 50f, 17f, () =>
            {
                b.Hall(0f, -1f, 0f, 48f, 14f, 15f, wall, b.Concrete(0xA89C88));
                b.Slab(0f, 12.6f, -7.5f, 48.4f, 0.8f, 0.6f, white, false);
                for (int i = -5; i <= 5; i++)
                    b.Slab(i * 4.6f, 4.4f, -7.5f, 0.6f, 8.4f, 0.3f, white, true, false);
                b.Box(0f, 13f, -4f, 7f, 7f, 7f, white);
                b.Disc(0f, 17f, -7.6f, 2f, b.Paint(0x35383A), 20);
                b.Disc(0f, 17f, -7.66f, 1.75f, b.Paint(0xF6F2E4), 20);
                b.Box(0f, 17f, -7.72f, 0.16f, 1.4f, 0.06f, b.Paint(0x26282B), -1, 0f, false);
                b.Box(0.4f, 16.94f, -7.72f, 0.9f, 0.16f, 0.06f, b.Paint(0x26282B), -1, 0f, false);
                b.Round(0f, 20f, -4f, 8, white, false, 2.2f, 0f, 2.2f, 2.6f, 0.2f, 4f);
                b.Box(0f, 22.6f, -4f, 0.2f, 5f, 0.2f, b.Paint(0x35383A), -1, 0f, false);
                b.Dome(0f, 25f, -4f, 0.8f, 0.8f, b.Paint(0xD9A93A), 10, false);
            });
            // The bear and the strawberry tree
            b.OnGround(-16f, -12f, 300f, () =>
            {
                b.Box(0f, -0.5f, 0f, 3.4f, 2f, 5f, stone);
                b.Beam(new V3(0f, 1.5f, 1.3f), new V3(0f, 3.6f, 0.5f), 1.2f, 1f, bronze);
                b.Beam(new V3(0f, 3.4f, 0.5f), new V3(0f, 4.4f, -0.2f), 0.7f, 0.7f, bronze, false);
                foreach (float side in new[] { -0.45f, 0.45f })
                {
                    b.Beam(new V3(side, 3.2f, 0.2f), new V3(side * 0.6f, 3.6f, -1.1f), 0.3f, 0.3f, bronze, false);
                    b.Box(side * 0.6f, 4.6f, 0.2f, 0.24f, 0.3f, 0.2f, bronze, -1, 0f, false);
                }
                b.Cylinder(0f, 1.5f, -1.4f, 0.22f, 3.6f, bronze, 8);
                b.Round(0f, 4.6f, -1.4f, 8, leaf, false, 0.5f, 0f, 1.5f, 0.8f, 1.3f, 1.8f, 0f, 2.6f);
            });
            b.Reserve(-16f, -12f, 5f, 5f);
            b.OnGround(-44f, -22f, 0f, () => { b.Cylinder(0f, -0.5f, 0f, 4.6f, 1.2f, stone, 20); b.Cylinder(0f, 0.7f, 0f, 4.1f, 0.06f, b.Paint(0x3F8AB0), 20, false); b.Cylinder(0f, 0.5f, 0f, 1.1f, 1.8f, stone, 12); });
            b.Reserve(-44f, -22f, 10f, 10f);
        }

        /// <summary>
        /// The round corner of Gran Via with a golden winged woman on top
        /// </summary>
        private static void Metropolis(CityBuilder b, int white)
        {
            int wall = b.Haussmann(0xF0EADA), black = b.Paint(0x35393E), gold = b.Paint(0xE0B03A);
            b.Landmark(60f, 40f, 30f, 24f, 24f, () =>
            {
                b.Hall(0f, -1f, 3f, 20f, 25f, 15f, wall, black);
                b.Taper(0f, 24f, 3f, 20f, 15f, 4f, 16f, 11f, black);
                b.Cylinder(0f, 4.5f, -6f, 6.4f, 19.5f, white, 20);
                for (int i = -3; i <= 3; i++)
                {
                    float a = i * 26f;
                    b.Cylinder(CityMath.Sin(a) * 6.9f, 4.5f, -6f - CityMath.Cos(a) * 6.9f, 0.5f, 16f, white, 8, false);
                    b.At(0f, 0f, -6f, -a, () => { foreach (float y in new[] { 7f, 12f, 17f }) b.Box(0f, y, -6.4f, 1.6f, 3.2f, 0.14f, black, -1, 0f, false); });
                }
                foreach (float side in new[] { -4.5f, 4.5f })
                    b.Box(side, -1f, -10f, 1.2f, 5.6f, 1.2f, white);
                b.Cylinder(0f, 20.6f, -6f, 7.5f, 1f, white, 20);
                b.Cylinder(0f, 24f, -6f, 5f, 4f, white, 20);
                b.Dome(0f, 28f, -6f, 5.2f, 7f, black, 20);
                for (int i = 0; i < 10; i++)
                    for (int part = 0; part < 4; part++)
                    {
                        float a = i * 36f, u = part * 20f, v = (part + 1) * 20f;
                        b.Beam(new V3(CityMath.Sin(a) * CityMath.Cos(u) * 5.25f, 28f + CityMath.Sin(u) * 7.1f, -6f + CityMath.Cos(a) * CityMath.Cos(u) * 5.25f), new V3(CityMath.Sin(a) * CityMath.Cos(v) * 5.25f, 28f + CityMath.Sin(v) * 7.1f, -6f + CityMath.Cos(a) * CityMath.Cos(v) * 5.25f), 0.3f, 0.2f, gold, false);
                    }
                b.Cylinder(0f, 34.6f, -6f, 1.2f, 2f, gold, 10, false);
                b.Round(0f, 36.6f, -6f, 8, gold, false, 0.7f, 0f, 0.5f, 1.6f, 0.6f, 2.4f, 0.2f, 2.9f, 0.35f, 3.3f, 0f, 3.7f);
                foreach (float side in new[] { -1f, 1f })
                    b.Beam(new V3(side * 0.3f, 38.6f, -5.8f), new V3(side * 2.6f, 41f, -5.4f), 0.2f, 1.2f, gold, false);
            });
        }

        /// <summary>
        /// The goddess in her cart drawn by lions, and the white palace behind her
        /// </summary>
        private static void Cibeles(CityBuilder b, int white)
        {
            int stone = b.Stone(0xDDD3BE), water = b.Paint(0x3F8AB0), wall = b.Windows(0xF0EAD9, 0x55606A), plain = b.Stone(0xEFE8D6), slate = b.Concrete(0x8A9096), jet = b.Paint(0xDCEBF2);
            b.OnGround(CIBELES_X, CIBELES_Z, 0f, () =>
            {
                b.Cylinder(0f, -0.5f, 0f, 14f, 1.4f, stone, 32);
                b.Cylinder(0f, 0.9f, 0f, 13.2f, 0.08f, water, 32, false);
                b.Cylinder(0f, 0.5f, 0f, 4.6f, 1.6f, stone, 12);
                b.Box(0f, 2.1f, 0.8f, 3f, 1.6f, 3.4f, white);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Beam(new V3(side * 1.6f, 2.9f, 1f), new V3(side * 2f, 2.9f, 1f), 2.4f, 2.4f, white, false);
                    // A lion on each side
                    b.Beam(new V3(side * 1.1f, 2.6f, -2f), new V3(side * 1.1f, 2.7f, -4.6f), 1f, 1.1f, white, false);
                    b.Round(side * 1.1f, 2.5f, -5f, 8, white, false, 0.5f, 0f, 0.95f, 0.6f, 0.8f, 1.5f, 0f, 1.9f);
                    foreach (float along in new[] { -2.3f, -4.4f })
                        b.Box(side * 1.1f, 1.2f, along, 0.7f, 1.3f, 0.4f, white, -1, 0f, false);
                }
                b.Round(0f, 3.7f, 1f, 10, white, false, 1.3f, 0f, 1.2f, 1f, 0.6f, 2f, 0.75f, 2.8f, 0.25f, 3.3f, 0.45f, 3.8f, 0.4f, 4.4f, 0f, 4.6f);
                for (int i = 0; i < 12; i++)
                {
                    float a = i * 30f;
                    for (int part = 0; part < 4; part++)
                    {
                        float t = part / 4f, u = (part + 1) / 4f;
                        b.Beam(new V3(CityMath.Sin(a) * (12.4f - t * 6f), 0.9f + 12f * t * (1f - t), CityMath.Cos(a) * (12.4f - t * 6f)), new V3(CityMath.Sin(a) * (12.4f - u * 6f), 0.9f + 12f * u * (1f - u), CityMath.Cos(a) * (12.4f - u * 6f)), 0.16f, 0.16f, jet, false);
                    }
                }
            });
            b.ReserveCircle(CIBELES_X, CIBELES_Z, 15f);
            b.Landmark(148f, -14f, 90f, 32f, 42f, () =>
            {
                b.Hall(0f, -1f, 4f, 30f, 19f, 30f, wall, slate);
                b.Hall(0f, 18f, 4f, 14f, 11f, 14f, wall, slate);
                void Spire(float x, float y, float z, float size)
                {
                    b.Box(x, y, z, size, size * 1.4f, size, plain);
                    for (int i = 0; i < 4; i++)
                        b.Taper(x + (i % 2 == 0 ? -0.42f : 0.42f) * size, y + size * 1.4f, z + (i < 2 ? -0.42f : 0.42f) * size, size * 0.2f, size * 0.2f, size * 0.8f, 0.05f, 0.05f, plain, -1, 0f, false);
                    b.Round(x, y + size * 1.4f, z, 8, plain, false, size * 0.34f, 0f, size * 0.3f, size * 0.7f, size * 0.1f, size * 1.1f, 0f, size * 2f);
                }
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Hall(side * 11f, -1f, -13f, 8f, 25f, 8f, wall, slate);
                    Spire(side * 11f, 24f, -13f, 5f);
                    Spire(side * 5.4f, 29f, -1.4f, 3.2f);
                    Spire(side * 5.4f, 29f, 9.4f, 3.2f);
                    Spire(side * 13f, 18f, 17f, 3.4f);
                }
                Spire(0f, 29f, 4f, 6.5f);
                // The tall front between both towers
                b.Box(0f, 9f, -12.4f, 14f, 9f, 2f, plain);
                for (int i = -2; i <= 2; i++)
                {
                    b.Box(i * 3f, -0.5f, -12.6f, 0.8f, 9.5f, 1f, plain);
                    b.Slab(i * 2.8f, 11f, -13.4f, 1.4f, 5f, 0.1f, b.Paint(0x3E4A54));
                    Spire(i * 3f, 18f, -12.4f, 1.3f);
                }
            });
        }

        /// <summary>
        /// Puerta de Alcala: five ways through a wide gate of pale stone
        /// </summary>
        private static void Gate(CityBuilder b, int stone)
        {
            int dark = b.Stone(0xB5A88E), pale = b.Paint(0xF4EEDF);
            b.OnGround(ALCALA_X, ALCALA_Z, 82f, () =>
            {
                foreach (float along in new[] { -11.4f, -7.2f, -2.9f, 2.9f, 7.2f, 11.4f })
                {
                    b.Box(along, -1f, 0f, 1.7f, 10f, 4f, stone);
                    foreach (float face in new[] { -2.3f, 2.3f })
                        b.Cylinder(along, -0.5f, face, 0.45f, 9f, pale, 10, false);
                }
                b.Box(0f, 8.6f, 0f, 24.6f, 1.5f, 5.4f, stone);
                foreach (float face in new[] { 0f, 180f })
                    b.At(0f, 0f, 0f, face, () =>
                    {
                        foreach (float along in new[] { -5.05f, 0f, 5.05f })
                            b.Arch(along, 5.4f, -1.9f, along == 0f ? 2.1f : 1.4f, 2f, 0.5f, 0.5f, pale, 0f, 10, false);
                        foreach (float along in new[] { -9.3f, 9.3f })
                            b.Box(along, 5f, 0f, 2.6f, 3.6f, 3.9f, dark);
                        b.Slab(0f, 11.2f, -1.9f, 7f, 2.6f, 0.1f, dark);
                        b.Sign("REGE CAROLO", 0f, 11.9f, -2.05f, 0f, 0.8f, b.Paint(0x6A5A44), 0.08f);
                    });
                b.Box(0f, 10.1f, 0f, 9f, 4.6f, 3.8f, stone);
                b.Gable(0f, 14.7f, 0f, 9.6f, 4.4f, 1.8f, stone, stone);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Round(side * 3.4f, 15f, 0f, 8, pale, false, 0.8f, 0f, 0.6f, 1f, 0.7f, 1.8f, 0.2f, 2.3f, 0.35f, 2.8f, 0f, 3.1f);
                    foreach (float along in new[] { 7f, 11f })
                        b.Round(side * along, 10.1f, 0f, 8, pale, false, 0.7f, 0f, 0.5f, 1f, 0.7f, 1.6f, 0.3f, 2f, 0f, 2.6f);
                }
            });
            b.ReserveCircle(ALCALA_X, ALCALA_Z, 14f);
        }

        /// <summary>
        /// The Prado: a long house with a temple in the middle and round halls at both ends
        /// </summary>
        private static void Museum(CityBuilder b, int stone)
        {
            int brick = b.Brick(0xB5654A, 0xD9BFA0), roof = b.Concrete(0x9C9488), pane = b.Paint(0x3E4650);
            b.Landmark(138f, -106f, 90f, 92f, 34f, () =>
            {
                b.Hall(0f, -1f, 2f, 90f, 14f, 18f, brick, roof);
                foreach (float side in new[] { -36f, 36f })
                {
                    b.Hall(side, -1f, 0f, 18f, 17f, 26f, brick, roof);
                    b.Dome(side, 16f, 0f, 6f, 4f, stone, 16);
                }
                b.Columns(0f, 0f, -12f, 18f, 6, 0.9f, 12f, stone);
                b.Box(0f, 12f, -10f, 21f, 2.2f, 7f, stone);
                b.Box(0f, 14.2f, -6f, 19f, 3.4f, 12f, stone);
                for (int i = 0; i < 15; i++)
                    foreach (float side in new[] { -1f, 1f })
                    {
                        float along = side * (12f + i * 1.05f);
                        if (i % 2 == 0)
                            b.Cylinder(along, 6.6f, -7.5f, 0.32f, 5.6f, stone, 8, false);
                        if (i % 4 == 1)
                            b.Arch(along, 3f, -7.1f, 1.1f, 1.1f, 0.4f, 0.3f, stone, 0f, 8, false);
                    }
                foreach (float side in new[] { -19.5f, 19.5f })
                    b.Slab(side, 12.2f, -7f, 17f, 0.8f, 1f, stone, false);
                b.Sign("PRADO", 0f, 15f, -12.3f, 0f, 1.6f, pane);
            });
            b.Statue(116f, -106f, 90f, 4f, stone, b.Paint(0x5A5A52));
        }

        /// <summary>
        /// Atocha with its round roof of iron and glass, and palms inside
        /// </summary>
        private static void Station(CityBuilder b)
        {
            int brick = b.Brick(0xB5583C, 0xDABF9C), stone = b.Stone(0xDACDB0), iron = b.Paint(0x6A4038), glass = b.Paint(0x6F8F9C);
            b.Landmark(150f, -250f, 90f, 46f, 66f, () =>
            {
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Hall(side * 19f, -1f, 0f, 7f, 11f, 60f, brick, stone);
                    b.Box(side * 19f, -1f, -29f, 8f, 20f, 6f, brick, stone);
                    b.Box(side * 19f, 19f, -29f, 8.6f, 0.8f, 6.6f, stone);
                    b.Round(side * 19f, 19.8f, -29f, 10, stone, false, 1.4f, 0f, 1.5f, 1.4f, 0f, 3f);
                }
                const int PARTS = 14;
                V3 On(int i, float z, float more) => new V3(-CityMath.Cos(i * 180f / PARTS) * (15.6f + more), 9f + CityMath.Sin(i * 180f / PARTS) * (14f + more), z);
                for (int i = 0; i < PARTS; i++)
                {
                    b.Panel(On(i, 29f, 0f), On(i + 1, 29f, 0f), On(i + 1, -29f, 0f), On(i, -29f, 0f), glass);
                    b.Panel(On(i, -29f, -0.1f), On(i + 1, -29f, -0.1f), On(i + 1, 29f, -0.1f), On(i, 29f, -0.1f), iron);
                    for (float z = -29f; z <= 29.1f; z += 7.25f)
                        b.Beam(On(i, z, 0.1f), On(i + 1, z, 0.1f), 0.5f, 0.5f, iron, false);
                    b.Beam(On(i, -29f, 0.1f), On(i, 29f, 0.1f), 0.2f, 0.25f, iron, false);
                }
                foreach (float end in new[] { -29f, 29f })
                {
                    for (int i = 1; i < PARTS; i++)
                    {
                        V3 top = On(i, end, 0f);
                        b.Beam(new V3(top.X, 9f, end), top, 0.24f, 0.3f, iron, false);
                    }
                    for (float y = 9f; y < 22f; y += 4f)
                    {
                        float half = 15.6f * (float)Math.Sqrt(Math.Max(0f, 1f - (y - 9f) * (y - 9f) / 196f));
                        b.Box(0f, y, end, half * 2f, 0.5f, 0.4f, iron, -1, 0f, false);
                    }
                }
                b.Disc(0f, 18f, -29.5f, 2f, b.Paint(0xF4F0E0), 18);
                b.Sign("ATOCHA", 0f, 10.6f, -29.6f, 0f, 2.6f, b.Paint(0xF4F0E0));
                for (int i = 0; i < 5; i++)
                    b.Box(0f, -0.5f, -14f + i * 9f, 10f, 1.2f, 2.4f, stone);
            });
            for (int i = 0; i < 4; i++)
                b.Tree(CityTree.Palm, 136f + i * 9f, -250f, 0.9f);
        }

        /// <summary>
        /// An old temple from Egypt behind two gates, standing in flat water
        /// </summary>
        private static void Debod(CityBuilder b)
        {
            int sand = b.Stone(0xD9BE8C), dark = b.Paint(0x5A4A34), stone = b.Stone(0xC4B594);
            b.OnGround(TEMPLE_X, TEMPLE_Z, 90f, () =>
            {
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Box(side * 8.4f, -0.4f, 0f, 9.4f, 0.55f, 40f, b.Paint(0x3F8AB0));
                    b.Box(side * 13.4f, -0.4f, 0f, 0.7f, 0.95f, 41f, stone);
                    foreach (float end in new[] { -20.2f, 20.2f })
                        b.Box(side * 8.4f, -0.4f, end, 10f, 0.95f, 0.7f, stone);
                }
                foreach (float z in new[] { -14f, -5f })
                {
                    foreach (float side in new[] { -1f, 1f })
                        b.Taper(side * 2.7f, -0.5f, z, 2.2f, 2.6f, 6f, 1.9f, 2f, sand);
                    b.Box(0f, 5.5f, z, 7.6f, 1.4f, 2.4f, sand);
                    b.Box(0f, 6.9f, z, 8.4f, 0.5f, 3f, sand);
                    b.Slab(0f, 5.8f, z - 1.2f, 2.4f, 0.8f, 0.1f, dark);
                }
                b.Hall(0f, -0.9f, 11f, 15f, 7.4f, 12f, sand, stone);
                b.Box(0f, 6.5f, 11f, 16f, 0.6f, 13f, sand);
                for (int i = -2; i <= 2; i++)
                    if (i != 0)
                        b.Round(i * 2.9f, -0.5f, 4.4f, 10, sand, true, 0.55f, 0f, 0.5f, 5.2f, 0.9f, 6f, 0.9f, 6.4f);
                b.Box(0f, 5.9f, 4.4f, 15f, 1.2f, 2f, sand);
            });
            b.Reserve(TEMPLE_X, TEMPLE_Z, 42f, 30f);
        }

        /// <summary>
        /// The lake with the king above his half circle of columns, boats, and the palace of glass
        /// </summary>
        private static void Retiro(CityBuilder b, int white, int stone)
        {
            int bronze = b.Paint(0x4F5F54), glass = b.Glass(0x9CC4CC, 0xE6EBE8), frame = b.Paint(0xEEF2EE), wood = b.Planks(0x9A7452);
            b.Landmark(LAKE_X + 54f, LAKE_Z, 90f, 48f, 18f, () =>
            {
                b.Box(0f, -1f, 1f, 46f, 2f, 16f, stone);
                for (int i = 0; i < 4; i++)
                    b.Box(0f, -1f, -7.5f - i * 0.8f, 30f, 1.8f - i * 0.45f, 0.9f, stone);
                for (int i = 0; i <= 16; i++)
                {
                    float a = -80f + i * 10f;
                    if (Math.Abs(a) < 12f)
                        continue;
                    foreach (float r in new[] { 17f, 20f })
                        b.Cylinder(CityMath.Sin(a) * r, 1f, -11f + CityMath.Cos(a) * r, 0.5f, 6f, white, 10);
                    V3 from = new V3(CityMath.Sin(a - 5f) * 18.5f, 7.6f, -11f + CityMath.Cos(a - 5f) * 18.5f), to = new V3(CityMath.Sin(a + 5f) * 18.5f, 7.6f, -11f + CityMath.Cos(a + 5f) * 18.5f);
                    b.Beam(from, to, 4.6f, 1.2f, stone, false);
                }
                b.Box(0f, 1f, 2f, 7f, 7f, 7f, stone);
                b.Box(0f, 8f, 2f, 4.4f, 7f, 4.4f, stone);
                b.Box(0f, 15f, 2f, 5.2f, 0.6f, 6f, stone);
                foreach (float side in new[] { -5.4f, 5.4f })
                {
                    b.Box(side, 1f, -5f, 2.2f, 1.4f, 4f, stone);
                    b.Beam(new V3(side, 3f, -3.6f), new V3(side, 3.1f, -6f), 1.1f, 1.3f, bronze, false);
                    b.Dome(side, 3.2f, -6.4f, 0.9f, 1.1f, bronze, 8, false);
                }
            });
            b.At(LAKE_X + 52f, b.Height(LAKE_X + 52f, LAKE_Z) + 15.6f, LAKE_Z, 90f, () =>
            {
                b.Beam(new V3(0f, 2.1f, -1.3f), new V3(0f, 2f, 1.4f), 1.1f, 1.2f, bronze, false);
                foreach (float side in new[] { -0.36f, 0.36f })
                    foreach (float along in new[] { -1.2f, 1.3f })
                        b.Box(side, 0f, along, 0.34f, 1.8f, 0.4f, bronze, -1, 0f, false);
                b.Beam(new V3(0f, 2.3f, -1.1f), new V3(0f, 3.6f, -1.9f), 0.5f, 0.8f, bronze, false);
                b.Beam(new V3(0f, 3.6f, -1.7f), new V3(0f, 3f, -2.7f), 0.4f, 0.5f, bronze, false);
                b.Beam(new V3(0f, 2.5f, 0f), new V3(0f, 4f, 0.1f), 0.9f, 0.6f, bronze, false);
                b.Dome(0f, 4f, 0.1f, 0.34f, 0.7f, bronze, 8, false);
            });
            for (int i = 0; i < 7; i++)
            {
                float a = i * 52f, x = LAKE_X + CityMath.Sin(a) * 24f, z = LAKE_Z + CityMath.Cos(a) * 11f;
                b.At(x, 0f, z, a * 1.7f, () =>
                {
                    b.Taper(0f, -0.3f, 0f, 1f, 3f, 0.8f, 1.6f, 4.2f, b.Paint(0x3E7FA8));
                    b.Box(0f, 0.4f, 0f, 1.5f, 0.12f, 0.5f, wood, -1, 0f, false);
                });
            }
            b.Landmark(236f, -150f, 0f, 30f, 26f, () =>
            {
                b.Hall(0f, -1f, 2f, 26f, 8f, 13f, glass, glass);
                b.Hall(0f, -1f, -1f, 11f, 11f, 20f, glass, glass);
                b.Gable(0f, 7f, 2f, 26f, 13f, 3f, glass, frame);
                b.Gable(0f, 10f, -1f, 20f, 11f, 3.4f, glass, frame, 90f);
                b.Round(0f, 12f, 1f, 8, glass, false, 5f, 0f, 5f, 3.4f);
                b.Dome(0f, 15.4f, 1f, 5.3f, 4.4f, glass, 12, false);
                for (int i = 0; i < 8; i++)
                    b.Beam(new V3(CityMath.Sin(i * 45f) * 5.3f, 15.4f, 1f + CityMath.Cos(i * 45f) * 5.3f), new V3(0f, 20f, 1f), 0.24f, 0.24f, frame, false);
                b.Cylinder(0f, 19.6f, 1f, 0.2f, 2.4f, frame, 6, false);
            });
        }

        /// <summary>
        /// Puerta de Europa: two towers that lean to each other over the avenue
        /// </summary>
        private static void LeaningTowers(CityBuilder b)
        {
            int glass = b.Glass(0x3F4A54), red = b.Paint(0xB5382E), steel = b.Paint(0xB9BEC2);
            foreach (float side in new[] { -1f, 1f })
            {
                float x = 96f + side * 38f;
                b.Landmark(x, 320f, 0f, 28f, 28f, () =>
                {
                    const float HIGH = 84f, LEAN = 20f;
                    b.Hall(0f, -1f, 0f, 21f, 8f, 21f, glass, steel);
                    b.Taper(0f, 7f, 0f, 21f, 21f, HIGH, 21f, 21f, glass, steel, 0f, true, -side * LEAN);
                    foreach (float end in new[] { -10.6f, 10.6f })
                    {
                        foreach (float edge in new[] { -10.5f, 10.5f })
                            b.Beam(new V3(edge, 7f, end), new V3(edge - side * LEAN, 7f + HIGH, end), 0.7f, 0.5f, red, false);
                        for (int i = 0; i < 4; i++)
                        {
                            float y0 = 7f + i * HIGH / 4f, y1 = y0 + HIGH / 4f, s0 = -side * LEAN * i / 4f, s1 = -side * LEAN * (i + 1) / 4f;
                            b.Beam(new V3(-10.5f + s0, y0, end), new V3(10.5f + s1, y1, end), 0.4f, 0.3f, steel, false);
                            b.Beam(new V3(-10.5f + s1, y1, end), new V3(10.5f + s1, y1, end), 0.7f, 0.4f, red, false);
                        }
                    }
                    b.Cylinder(-side * LEAN, 7f + HIGH, 0f, 7f, 0.5f, b.Paint(side < 0f ? 0x3E6FC4 : 0x3F8A5C), 20, false);
                });
            }
        }
    }
}

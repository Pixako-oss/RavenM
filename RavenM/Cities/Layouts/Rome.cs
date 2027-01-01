using System;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Rome from St Peter's to the station, with the old forum and the Colosseum in the south east.
    /// </summary>
    public static class Rome
    {
        private static readonly float[] TIBER =
        {
            -40f, 470f, -50f, 384f, -78f, 296f, -140f, 210f, -158f, 130f, -148f, 62f, -116f, 0f, -104f, -60f, -124f, -130f, -158f, -200f, -150f, -300f, -170f, -384f, -180f, -470f,
        };

        private const float HALF = 13f;
        private const float PETER_X = -252f, PETER_Z = 128f, ARENA_X = 188f, ARENA_Z = -122f, STEPS_Z = 216f;

        public static CityMap Build()
        {
            var b = new CityBuilder("rome", "Rome", 753) { LampKind = 0 };
            b.Grows(CityTree.Pine, CityTree.StonePine, CityTree.StonePine, CityTree.Cypress);
            b.Grows(CityTree.Round, CityTree.Round, CityTree.Plane, CityTree.Olive);
            b.Meadow = new CityMeadow { Height = 0.35f, Flowers = new[] { 0xC8402F, 0xF2EFE2, 0xE9CF4F }, Blooming = 0.1f };
            int stone = b.Stone(0xCDBD9C), marble = b.Paint(0xEEEAE0), pale = b.Paint(0xE0D3B8), paving = b.Paving(0xB3A894), cobbles = b.Cobbles(0x77736D), grass = b.Grass(0x86964E, 0x6C8040), asphalt = b.Asphalt, bed = b.Dirt(0x6F664E, 0x5A523E), earth = b.Dirt(0xC2A67C, 0xAD9068), lead = b.Paint(0x8E9AA2), tiles = b.RoofTiles(0xB8694A);
            var tiber = new CityRiver(TIBER, 3);
            float Away(float x, float z, float cx, float cz) => (float)Math.Sqrt((x - cx) * (x - cx) + (z - cz) * (z - cz));
            // The park in the north east lies above the city, behind the stairs.
            float Park(float x, float z) => CityMath.Smooth(74f, 104f, x) * CityMath.Smooth(176f, 204f, z) * (1f - CityMath.Smooth(226f, 250f, x));
            float Palatine(float x, float z) => 1f - CityMath.Smooth(20f, 46f, Away(x, (z + 160f) * 1.25f - 160f, 62f, -160f));
            float Janiculum(float x, float z) => 1f - CityMath.Smooth(14f, 68f, Away(x * 1.2f, z, -306f * 1.2f, -14f));
            bool InForum(float x, float z) => x > 26f && z > -128f && z < -50f && x < 128f && x + z < 42f;
            bool InCircus(float x, float z) => Math.Abs(z + 260f) < 27f && x > -48f && x < 116f;
            b.Landscape((x, z) =>
            {
                float land = 5f + CityMath.Fractal(x / 90f, z / 90f, 9, 2) * 0.5f;
                land += 12f * Park(x, z) + 13f * Palatine(x, z) + 20f * Janiculum(x, z) + 3.5f * CityMath.Smooth(110f, 200f, x) * CityMath.Smooth(-20f, 60f, z) * (1f - CityMath.Smooth(150f, 190f, z));
                if (Math.Abs(z - STEPS_Z) < 9f && x > 66f && x < 104f)
                    land -= 2f;
                land -= InCircus(x, z) ? 1.6f * CityMath.Smooth(27f, 20f, Math.Abs(z + 260f)) * CityMath.Smooth(82f, 74f, Math.Abs(x - 34f)) : 0f;
                return CityMath.Lerp(-4.5f, land, CityBuilder.Bank(tiber, x, z, HALF));
            }, paving);
            b.Cover(bed, (x, z, h) => h < 1f);
            b.Cover(grass, (x, z, h) => Park(x, z) > 0.1f || Palatine(x, z) > 0.03f || Janiculum(x, z) > 0.05f || InCircus(x, z));
            b.Cover(earth, (x, z, h) => InForum(x, z) && CityMath.Fractal(x / 16f, z / 16f, 31, 2) > 0.42f || InCircus(x, z) && Math.Abs(z + 260f) < 16f && Math.Abs(x - 34f) < 70f && Math.Abs(z + 260f) > 4f);
            b.Cover(grass, (x, z, h) => InForum(x, z) && CityMath.Fractal(x / 16f, z / 16f, 31, 2) <= 0.42f);
            b.NoHouses = (x, z) => Park(x, z) > 0.02f || Palatine(x, z) > 0.01f || Janiculum(x, z) > 0.03f || InForum(x, z) || InCircus(x, z) || tiber.Distance(x, z) < HALF + 9f || Away(x, z, PETER_X, PETER_Z) < 44f || x < -268f && Math.Abs(z - PETER_Z) < 46f
                || x > -98f && x < -66f && z > 64f && z < 158f || Away(x, z, ARENA_X, ARENA_Z) < 46f || Away(x, z, 16f, 292f) < 30f || x > -36f && x < 6f && z > 62f && z < 140f || x > 32f && x < 80f && z > 104f && z < 146f
                || x > -30f && x < 70f && z > -60f && z < 4f || Away(x, z, -194f, 200f) < 34f || Away(x, z, -210f, -84f) < 15f;

            string[] signs = { "BAR", "PIZZA", "GELATO", "PASTA", "CAFFE", "HOTEL", "VINO", "MODA", "PANE", "TABACCHI", "LIBRI", "TRATTORIA" };
            int[] shops = { b.Shops(0x5A3A2A, 0xB5452F), b.Shops(0x3F4A3A, 0xE4D8BE), b.Shops(0x6B4A32, 0x4F7A4C), b.Shops(0xCDBB98, 0x8C3F2F) };
            var old = new CityStyle
            {
                Walls = new[] { b.Plaster(0xD9A066), b.Plaster(0xE0B878), b.Plaster(0xC97F55), b.Plaster(0xE6CFA0), b.Plaster(0xD08A6A), b.Plaster(0xE3C08F) }, Shops = shops, Signs = signs, Roof = CityRoof.Hip, Roofs = new[] { tiles, b.RoofTiles(0xA85C40), b.RoofTiles(0xC17E58) }, Trim = b.Paint(0xEBDFC6),
                Accents = new[] { b.Paint(0x4F6B4C), b.Paint(0x6B4A36), b.Paint(0x5F7468) }, Inside = b.Plaster(0xEFE3C8), Window = CityWindow.Shutters, MinFloors = 3, MaxFloors = 5, MinWidth = 11f, MaxWidth = 18f, Sidewalk = 4f, Behind = 0.85f, Tables = 0.55f, Alleys = 0.3f,
            };
            var grand = new CityStyle
            {
                Walls = new[] { b.Stone(0xDCCBA6), b.Plaster(0xE8D5AE), b.Plaster(0xD5B48A), b.Plaster(0xDDBFA0) }, Shops = shops, Signs = signs, Roof = CityRoof.Hip, Roofs = new[] { tiles, b.RoofTiles(0xA85C40) }, Trim = marble,
                Accents = new[] { b.Paint(0x3E4440) }, Inside = b.Plaster(0xEFE3C8), Window = CityWindow.French, MinFloors = 4, MaxFloors = 6, FloorHeight = 3.8f, MinWidth = 15f, MaxWidth = 22f, Sidewalk = 4.5f, Behind = 0.75f, Tables = 0.4f, Others = new[] { old }, Mix = 0.3f,
            };
            var flat = new CityStyle
            {
                Walls = new[] { b.Plaster(0xD8B98C), b.Plaster(0xCF9F7A), b.Windows(0xD9CDB4), b.Plaster(0xE2D2AC) }, Shops = shops, Signs = signs, Roofs = new[] { b.Concrete(0xB9AE9C), b.Plaster(0xB0674A) }, Trim = pale, Accents = new[] { b.Paint(0xD9CDB4), b.Paint(0x6B7A62) }, Inside = b.Plaster(0xEFE3C8),
                Window = CityWindow.Balconies, MinFloors = 5, MaxFloors = 8, MinWidth = 15f, MaxWidth = 21f, Sidewalk = 4.5f, Behind = 0.7f, Coolers = 0.2f, Tables = 0.3f, Others = new[] { grand }, Mix = 0.4f,
            };
            old.Others = new[] { grand };
            old.Mix = 0.2f;
            b.Horizon(b.Grass(0x94A060, 0x7E8C50), old);

            CityRoad Way(float width, CityStyle style, params float[] spots) => b.Road(width, style, asphalt, paving, spots);
            CityRoad Lane(float width, CityStyle style, params float[] spots) => b.Road(width, style, cobbles, paving, spots);
            var corso = Way(13f, grand, 16f, 292f, 16f, 156f, 18f, 14f);
            Way(13f, grand, 18f, 14f, -44f, 34f, -112f, 58f, -122f, 62f);
            Way(13f, old, -174f, 66f, -190f, 66f, -216f, 92f);
            var conciliazione = Way(16f, grand, -212f, 128f, -186f, 128f);
            Way(13f, old, -190f, 66f, -186f, 128f, -184f, 160f);
            Way(12f, flat, -186f, 128f, -228f, 176f, -230f, 240f, -140f, 264f, -112f, 296f);
            Way(12f, flat, -340f, 226f, -230f, 240f);
            Way(12f, flat, -230f, 240f, -232f, 320f);
            Way(12f, flat, -140f, 264f, -160f, 330f);
            Way(13f, grand, -52f, 292f, 16f, 292f);
            Lane(12f, grand, 16f, 292f, -50f, 216f, -114f, 166f, -122f, 110f, -112f, 58f);
            Lane(12f, grand, -44f, 34f, -48f, 156f, -50f, 216f);
            Lane(12f, old, -48f, 156f, 16f, 156f, 78f, 158f);
            Lane(12f, grand, 16f, 216f, 62f, 216f);
            Lane(12f, grand, 16f, 292f, 58f, 250f, 62f, 216f, 78f, 158f, 98f, 96f, 92f, 34f, 62f, 6f);
            Lane(12f, old, 16f, 84f, 98f, 96f);
            Way(15f, grand, 62f, 6f, 130f, 46f, 208f, 96f, 260f, 112f);
            var fori = Way(17f, null, 18f, 14f, 62f, 6f, 100f, -36f, 142f, -80f);
            Way(13f, flat, 142f, -80f, 174f, -20f, 226f, 54f, 260f, 112f);
            Way(13f, null, 142f, -80f, 214f, -68f, 240f, -120f, 218f, -172f, 140f, -184f);
            var gregorio = Way(14f, null, 142f, -80f, 138f, -130f, 140f, -184f, 136f, -222f, 128f, -310f);
            Way(13f, flat, 226f, 54f, 246f, -40f, 240f, -120f, 246f, -230f, 226f, -320f);
            Way(13f, flat, 246f, -40f, 340f, -54f);
            Way(13f, flat, 240f, -120f, 340f, -140f);
            Way(13f, flat, 128f, -250f, 246f, -230f, 340f, -236f);
            Way(13f, flat, 98f, 96f, 146f, 142f, 262f, 164f, 340f, 172f);
            Way(13f, null, 146f, 142f, 158f, 200f, 172f, 262f, 176f, 330f);
            Way(13f, flat, 260f, 112f, 262f, 164f, 262f, 330f);
            Way(13f, flat, 262f, 244f, 340f, 250f);
            Way(13f, flat, 260f, 112f, 268f, 40f, 246f, -40f);
            Way(13f, flat, 268f, 40f, 340f, 30f);
            // Along the river to the south
            Way(13f, old, 18f, 14f, -56f, -12f, -78f, -18f, -74f, -80f, -92f, -144f, -74f, -214f, -70f, -320f);
            Lane(12f, old, -74f, -80f, -24f, -88f, -8f, -146f, -20f, -222f);
            Way(13f, null, -74f, -214f, -20f, -222f, 60f, -222f, 136f, -222f);
            Way(13f, flat, -70f, -302f, 40f, -302f, 128f, -302f);
            Way(13f, old, -144f, -8f, -184f, 4f, -190f, 66f);
            Lane(13f, old, -144f, -8f, -176f, -64f, -200f, -164f, -206f, -320f);
            Lane(12f, old, -176f, -64f, -238f, -84f, -340f, -106f);
            Lane(12f, old, -154f, -142f, -200f, -164f, -340f, -190f);
            Lane(12f, old, -184f, 4f, -244f, 44f, -216f, 92f);
            Lane(12f, old, -238f, -84f, -262f, -176f, -270f, -320f);
            Way(12f, old, -203f, -250f, -340f, -262f);

            b.BridgeOver(tiber, -150f, 64f, HALF, 13f, 1.3f, b.Concrete(0xB9AE9C), stone, CityBridge.Arches);
            b.BridgeOver(tiber, -80f, 293f, HALF, 13f, 1.3f, b.Concrete(0xB9AE9C), stone, CityBridge.Arches);
            b.BridgeOver(tiber, -111f, -14f, HALF, 13f, 1.3f, b.Concrete(0xB9AE9C), stone, CityBridge.Arches);
            b.BridgeOver(tiber, -126f, -140f, HALF, 12f, 1.3f, b.Concrete(0xB9AE9C), stone, CityBridge.Arches);
            Angels(b, tiber, stone, marble);
            b.BoatRamp(tiber, -156f, 104f, HALF, 1f, stone);
            b.BoatRamp(tiber, -106f, -76f, HALF, -1f, stone);
            b.BoatRamp(tiber, -128f, 30f, HALF, -1f, stone);
            b.Quays(tiber, HALF, stone);

            int peter = b.Point("St Peter's Square", PETER_X + 6f, PETER_Z + 16f, 0, 14f);
            int castle = b.Point("Castel Sant'Angelo", -184f, 160f, -1, 11f);
            int trastevere = b.Point("Trastevere", -194f, -84f, -1, 12f);
            int navona = b.Point("Piazza Navona", -82f, 96f, -1, 9f);
            int popolo = b.Point("Piazza del Popolo", 2f, 286f, -1, 13f);
            int steps = b.Point("Spanish Steps", 52f, 214f, -1, 10f);
            int venezia = b.Point("Piazza Venezia", 16f, 12f, -1, 13f);
            int forum = b.Point("Forum", 78f, -96f, -1, 12f);
            int arena = b.Point("Colosseum", ARENA_X, ARENA_Z, -1, 10f);
            int circus = b.Point("Circus Maximus", 30f, -250f, -1, 13f);
            int termini = b.Point("Termini", 266f, 120f, 1, 15f, 18f, 85f);
            b.Link(peter, castle, peter, trastevere, castle, navona, castle, popolo, navona, venezia, navona, steps, popolo, steps, steps, termini, steps, venezia, venezia, forum, venezia, termini, trastevere, venezia, trastevere, circus, forum, arena, forum, circus, circus, arena, arena, termini);
            b.LinkByWater(castle, trastevere);

            Basilica(b, -322f, PETER_Z, stone, marble, lead);
            Colonnade(b, stone, marble);
            Castle(b, -198f, 202f, stone);
            Navona(b, stone, marble, lead);
            Pantheon(b, -16f, 92f, stone, lead);
            Trevi(b, 56f, 112f, stone, marble);
            Steps(b, stone, marble, lead);
            Popolo(b, stone, marble, lead);
            Altar(b, 18f, -36f, marble);
            Forum(b, stone, marble, earth);
            TriumphalArch(b, 139f, -156f, 90f, 1f, marble);
            b.KeepClear(139f, -156f, 30f, 4f);
            Arena(b, ARENA_X, ARENA_Z, stone);
            RoundTemple(b, -96f, -112f, marble, tiles);
            Church(b, -218f, -84f, 270f, marble, tiles);
            b.DomeHall(226f, 20f, 0f, 30f, 40f, 15f, 6f, b.Plaster(0xE6D5B0), marble, lead);
            b.Landmark(252f, 6f, 0f, 8f, 8f, () =>
            {
                int brick = b.Brick(0xB5704E, 0xD9BE98);
                b.Box(0f, -1f, 0f, 6.4f, 42f, 6.4f, brick);
                b.Taper(0f, 41f, 0f, 7f, 7f, 9f, 0.2f, 0.2f, lead);
                for (int side = 0; side < 4; side++)
                    b.At(0f, 0f, 0f, side * 90f, () =>
                    {
                        foreach (float row in new[] { 12f, 20f, 28f, 35f })
                        {
                            foreach (float along in new[] { -1.4f, 1.4f })
                            {
                                b.Slab(along, row, -3.2f, 1.4f, 3f, 0.08f, b.Paint(0x3A332C));
                                b.Arch(along, row + 3f, -3.3f, 0.9f, 0.9f, 0.3f, 0.2f, marble, 0f, 6, false);
                            }
                            b.Slab(0f, row - 1f, -3.2f, 6.8f, 0.5f, 0.4f, marble, false);
                        }
                    });
            });
            Termini(b, 306f, 112f);
            b.Landmark(0f, -326f, 20f, 22f, 22f, () => b.Taper(0f, -1f, 0f, 21f, 21f, 27f, 0.1f, 0.1f, b.Stone(0xDDD5C2)));

            b.Vehicles(peter, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(termini, CityVehicleType.Tank, CityVehicleType.ArmedJeep, CityVehicleType.Jeep, CityVehicleType.Quad);
            b.Vehicles(venezia, CityVehicleType.Tank);
            b.Vehicles(popolo, CityVehicleType.Apc);
            b.Vehicles(circus, CityVehicleType.Apc);
            b.Vehicles(trastevere, CityVehicleType.ArmedJeep);
            b.Vehicles(castle, CityVehicleType.Jeep);
            b.VehicleAt(CityVehicleType.Jeep, 136f, -104f, 180f);
            b.VehicleAt(CityVehicleType.Quad, 40f, 200f, 90f);
            b.Turret(CityTurretType.MachineGun, 30f, 28f, 0f);
            b.Turret(CityTurretType.MachineGun, 92f, -84f, 90f);
            b.Turret(CityTurretType.AntiTank, -214f, 142f, 90f);
            b.Turret(CityTurretType.AntiTank, 246f, 96f, 250f);
            b.Turret(CityTurretType.AntiAir, 46f, -246f, 0f);
            b.Turret(CityTurretType.MachineGun, 104f, 232f, 260f);
            b.Metro(32f, 268f, 0f, "METRO");
            b.Metro(244f, 128f, 90f, "METRO");
            b.Metro(128f, -66f, 0f, "METRO");

            b.Avenue(fori, CityTree.Pine, 15f, 3f, 1f);
            b.Avenue(gregorio, CityTree.Pine, 17f, 3f, 1f);
            b.Avenue(conciliazione, CityTree.Round, 14f, 3f, 0.7f);
            b.Avenue(corso, CityTree.Round, 40f, 3f, 0.6f);
            b.Bus(172f, 74f, 57f, 0xB5352B);
            b.Bus(262f, 210f, 0f, 0xB5352B);
            b.Market(-34f, -44f, 60f, 1, 3, 0xE4DDCB, 0xB5452F, 0x4F7A4C);
            b.Life(grass, CityTree.Round, 0.24f, new[] { 0xB5352B, 0xE4E0D4, 0x8FB3C4, 0x26282B, 0xB9BEC2, 0xD9B44A, 0x5F7F6A }, b.Kiosk, b.Planter, b.Bicycles, b.FoodCart);
            b.Scatter(190, 168f, 260f, 110f, 7f, (x, z) => b.Tree(CityTree.Pine, x, z, 1.15f), (x, z) => Park(x, z) > 0.5f && (x > 126f || Math.Abs(z - STEPS_Z) > 24f));
            b.Scatter(60, 62f, -160f, 44f, 6f, (x, z) => b.Tree(CityTree.Pine, x, z, 1f), (x, z) => Palatine(x, z) > 0.25f);
            b.Scatter(110, -306f, -14f, 66f, 6f, (x, z) => b.Tree(b.Random.Chance(0.6f) ? CityTree.Pine : CityTree.Round, x, z, 1f), (x, z) => Janiculum(x, z) > 0.1f);
            b.Scatter(40, 168f, 260f, 100f, 3f, (x, z) => b.Bench(x, z, b.Random.Range(0f, 360f)), (x, z) => Park(x, z) > 0.9f);
            b.Scatter(40, 62f, -160f, 46f, 4f, (x, z) => b.Boulder(x, z, b.Random.Range(0.7f, 1.6f), stone), (x, z) => Palatine(x, z) > 0.05f);

            b.Map.Radius = 322f;
            b.Map.Sky = new CitySky { Sun = 0xFFE6BC, SunPitch = 38f, SunYaw = 60f, Sky = 0x7FB0DC, Fog = 0xCCD8E2, FogDensity = 0.0012f };
            b.Map.Eye = new V3(92f, 30f, -34f);
            b.Map.Target = new V3(184f, 10f, -122f);
            return b.Finish();
        }

        private static void Basilica(CityBuilder b, float x, float z, int stone, int marble, int lead)
        {
            int pane = b.Paint(0x3A332C), gold = b.Paint(0xD9A93A);
            b.Landmark(x, z, 270f, 66f, 62f, () =>
            {
                b.Hall(0f, -1f, -24f, 62f, 20f, 11f, stone, marble);
                b.Hall(0f, -1f, 6f, 34f, 24f, 49f, stone, lead);
                foreach (float side in new[] { -1f, 1f })
                    b.Hall(side * 23.1f, -1f, 12f, 12f, 20f, 20f, stone, lead);
                // The steps, which are wide and flat
                for (int step = 0; step < 3; step++)
                    b.Box(0f, -1f, -30.4f - step * 1.1f, 46f, 1.9f - step * 0.45f, 1.2f, marble);
                b.Columns(0f, 0.9f, -30f, 24f, 4, 1.1f, 13f, marble);
                foreach (float side in new[] { -1f, 1f })
                    foreach (float along in new[] { 17f, 23f, 29.4f })
                        b.Cylinder(side * along, -0.5f, -29.8f, 0.95f, 14.4f, marble, 10);
                b.Box(0f, 13.9f, -30f, 62.6f, 1.8f, 2.6f, marble, -1, 0f, false);
                b.Gable(0f, 15.7f, -30f, 3f, 26f, 4.4f, marble, stone, 90f, false);
                b.Box(0f, 19f, -24f, 63f, 0.8f, 12f, marble);
                for (int i = -6; i <= 6; i++)
                {
                    b.Taper(i * 4.9f, 19.8f, -29f, 1.2f, 1f, 3f, 0.8f, 0.7f, marble, -1, 0f, false);
                    b.Dome(i * 4.9f, 22.8f, -29f, 0.45f, 0.8f, marble, 8, false);
                }
                for (float along = -27f; along <= 27f; along += 6f)
                {
                    b.Slab(along, 0.4f, -29.5f, 2.8f, 6.4f, 0.1f, pane);
                    b.Arch(along, 6.8f, -29.7f, 1.6f, 1.6f, 0.4f, 0.3f, marble, 0f, 8, false);
                    b.Slab(along, 10f, -29.5f, 2f, 3f, 0.1f, pane);
                }
                foreach (float face in new[] { 90f, 180f, 270f })
                {
                    float length = face == 180f ? 30f : 44f, away = face == 180f ? 30.5f : 17f;
                    b.At(0f, 0f, face == 180f ? 0f : 6f, face, () =>
                    {
                        for (float along = -length / 2f + 2f; along < length / 2f; along += 6f)
                        {
                            b.Slab(along, 5f, -away, 2f, 6f, 0.1f, pane);
                            b.Slab(along + 3f, 0f, -away, 1.2f, 22f, 0.5f, marble, true, false);
                        }
                        b.Slab(0f, 21f, -away, length + 2f, 1.4f, 0.8f, marble, false);
                    });
                }
                b.Round(0f, 22f, 12f, 24, stone, true, 13.6f, 0f, 13.6f, 3f, 11.6f, 3f, 11.6f, 12f);
                for (int i = 0; i < 16; i++)
                {
                    float a = i * 22.5f;
                    foreach (float off in new[] { -3f, 3f })
                        b.Cylinder(CityMath.Sin(a + off) * 12.8f, 25f, 12f + CityMath.Cos(a + off) * 12.8f, 0.4f, 7f, marble, 8, false);
                    b.Box(CityMath.Sin(a) * 12.8f, 32f, 12f + CityMath.Cos(a) * 12.8f, 2.6f, 1f, 1.6f, marble, -1, a, false);
                    b.Box(CityMath.Sin(a + 11.25f) * 11.6f, 26.6f, 12f + CityMath.Cos(a + 11.25f) * 11.6f, 1.7f, 3.8f, 0.3f, pane, -1, a + 11.25f, false);
                }
                b.Dome(0f, 34f, 12f, 11.6f, 15f, lead, 24);
                for (int i = 0; i < 16; i++)
                {
                    for (int part = 0; part < 5; part++)
                    {
                        float low = part * 17f, high = low + 17f;
                        V3 On(float up) => new V3(CityMath.Sin(i * 22.5f) * 11.7f * CityMath.Cos(up), 34f + 15.1f * CityMath.Sin(up), 12f + CityMath.Cos(i * 22.5f) * 11.7f * CityMath.Cos(up));
                        b.Beam(On(low), On(high), 0.5f, 0.3f, marble, false);
                    }
                }
                b.Round(0f, 48.4f, 12f, 12, marble, false, 2.8f, 0f, 2.8f, 0.8f, 2f, 0.8f, 2f, 5f, 2.5f, 5.2f, 0.4f, 8.4f);
                b.Dome(0f, 56.4f, 12f, 0.7f, 1.2f, gold, 8, false);
                b.Cross(0f, 57.4f, 12f, 3f, gold);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Cylinder(side * 20f, 19f, 12f, 4.4f, 5f, stone, 14);
                    b.Dome(side * 20f, 24f, 12f, 4.6f, 5f, lead, 14);
                    b.Cylinder(side * 20f, 28.8f, 12f, 0.7f, 2f, marble, 8, false);
                    b.Box(side * 27.6f, 19f, -25f, 6f, 4f, 7f, stone, marble);
                    b.Disc(side * 27.6f, 21f, -28.56f, 1.5f, marble, 16);
                    // The arms that lead down to the square
                    b.Box(side * 33.4f, -1f, -36f, 4f, 11f, 14f, stone, b.RoofTiles(0xB8694A));
                }
            });
        }

        /// <summary>
        /// Two arms of columns around the square, with the obelisk in its middle. People can walk between the columns.
        /// </summary>
        private static void Colonnade(CityBuilder b, int stone, int marble)
        {
            const float INNER = 31f, OUTER = 38f;
            b.RoundPlaza(PETER_X, PETER_Z, 44f, b.Cobbles(0x8A857C), 5.4f);
            b.OnGround(PETER_X, PETER_Z, 0f, () =>
            {
                int roof = b.RoofTiles(0xB8694A);
                foreach (float side in new[] { 0f, 180f })
                {
                    const int PARTS = 14;
                    for (int i = 0; i <= PARTS; i++)
                    {
                        float a = side - 62f + 124f * i / PARTS;
                        foreach (float radius in new[] { INNER, OUTER })
                            b.Cylinder(CityMath.Sin(a) * radius, -0.3f, CityMath.Cos(a) * radius, 0.75f, 8.3f, marble, 10);
                        b.Taper(CityMath.Sin(a) * INNER, 9.9f, CityMath.Cos(a) * INNER, 0.9f, 0.9f, 2.3f, 0.6f, 0.6f, marble, -1, a, false);
                        b.Dome(CityMath.Sin(a) * INNER, 12.1f, CityMath.Cos(a) * INNER, 0.34f, 0.6f, marble, 8, false);
                        if (i == PARTS)
                            continue;
                        float middle = a + 62f / PARTS, width = 124f / PARTS * 3.1416f / 180f * (OUTER + 1f) + 0.3f;
                        b.Box(CityMath.Sin(middle) * 34.5f, 8f, CityMath.Cos(middle) * 34.5f, width, 1.4f, 9f, stone, -1, middle);
                        b.Box(CityMath.Sin(middle) * 34.5f, 9.4f, CityMath.Cos(middle) * 34.5f, width, 0.5f, 9.6f, marble, roof, middle, false);
                    }
                }
                b.Box(0f, -0.3f, 0f, 7f, 1f, 7f, stone);
                b.Box(0f, 0.7f, 0f, 4f, 3.4f, 4f, marble);
                b.Taper(0f, 4.1f, 0f, 2.6f, 2.6f, 20f, 1.6f, 1.6f, b.Stone(0xB98A6E));
                b.Taper(0f, 24.1f, 0f, 1.6f, 1.6f, 2f, 0.1f, 0.1f, b.Stone(0xB98A6E), -1, 0f, false);
                b.Cross(0f, 26f, 0f, 2.4f, b.Paint(0xD9A93A));
            });
            b.Reserve(PETER_X, PETER_Z, 8f, 8f);
            foreach (float side in new[] { -18f, 18f })
                b.Fountain(PETER_X, PETER_Z + side * 1.05f - 2f * Math.Sign(side), 3.2f, stone);
        }

        private static void Castle(CityBuilder b, float x, float z, int stone)
        {
            int brick = b.Brick(0xB98A64, 0xD2BC98), wall = b.Stone(0xB8A27C), pane = b.Paint(0x3A332C), bronze = b.Paint(0x4E6A5C), pale = b.Paint(0xE0D3B8);
            b.Landmark(x, z, 0f, 50f, 50f, () =>
            {
                b.Box(0f, -1f, 0f, 40f, 9f, 40f, brick);
                foreach (float side in new[] { -1f, 1f })
                    foreach (float end in new[] { -1f, 1f })
                        b.Round(side * 19.5f, -1f, end * 19.5f, 14, brick, true, 5.4f, 0f, 5f, 10f, 5.6f, 10f, 5.6f, 11.6f);
                for (int side = 0; side < 4; side++)
                {
                    b.At(0f, 0f, 0f, side * 90f, () =>
                    {
                        for (float along = -13f; along <= 13f; along += 2.6f)
                            b.Box(along, 8f, -19.4f, 1.4f, 1.4f, 1f, brick, -1, 0f, false);
                        b.Slab(0f, 0f, -20f, 4f, 4.4f, 0.1f, pane);
                        b.Arch(0f, 4.4f, -20.1f, 2.2f, 2f, 0.5f, 0.4f, pale, 0f, 10, false);
                    });
                }
                b.Round(0f, 7f, 0f, 28, wall, true, 16f, 0f, 15.6f, 14f, 16.8f, 15f, 16.8f, 17f);
                for (int i = 0; i < 28; i++)
                    b.Box(CityMath.Sin(i * 360f / 28f) * 16.4f, 24f, CityMath.Cos(i * 360f / 28f) * 16.4f, 1.8f, 1.5f, 0.8f, wall, -1, i * 360f / 28f, false);
                for (int i = 0; i < 14; i++)
                    b.Box(CityMath.Sin(i * 360f / 14f) * 15.9f, 16f, CityMath.Cos(i * 360f / 14f) * 15.9f, 0.9f, 1.8f, 0.3f, pane, -1, i * 360f / 14f, false);
                b.Box(0f, 23f, 0f, 20f, 7f, 15f, brick, pale);
                b.Box(0f, 30f, 1f, 11f, 6f, 10f, pale);
                b.Box(0f, 36f, 1f, 4f, 2f, 4f, pale);
                b.Taper(0f, 38f, 1f, 1.6f, 1.2f, 3.6f, 0.9f, 0.7f, bronze, -1, 0f, false);
                b.Dome(0f, 41.6f, 1f, 0.45f, 0.9f, bronze, 8, false);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Beam(new V3(side * 0.4f, 40.6f, 1.4f), new V3(side * 2.3f, 43.6f, 2.2f), 0.2f, 1.5f, bronze, false);
                    for (float along = -7.5f; along <= 7.6f; along += 3f)
                        b.At(0f, 0f, 0f, side > 0f ? 0f : 180f, () => b.Slab(along, 25f, -7.5f, 1.3f, 2.6f, 0.1f, pane));
                }
                b.Beam(new V3(0.6f, 40.4f, 1f), new V3(1.4f, 42.4f, 0f), 0.14f, 0.14f, bronze, false);
            });
        }

        private static void Angels(CityBuilder b, CityRiver tiber, int stone, int marble)
        {
            float t = tiber.Closest(-154f, 166f);
            V3 from = tiber.Beside(t, HALF + 8f), to = tiber.Beside(t, -HALF - 8f);
            float yaw = CityBuilder.Direction(from.X, from.Z, to.X, to.Z), length = (to - from).Length;
            b.Bridge(from.X, from.Z, to.X, to.Z, 11f, 1.3f, b.Cobbles(0x8A857C), stone, 1f, true, CityBridge.Arches);
            V3 middle = V3.Lerp(from, to, 0.5f);
            b.At(middle.X, 0f, middle.Z, yaw, () =>
            {
                for (int i = 0; i < 5; i++)
                {
                    float along = (i - 2) * length * 0.19f;
                    foreach (float side in new[] { -1f, 1f })
                    {
                        b.Box(side * 5.5f, 4f, along, 1.6f, 4.6f, 1.6f, stone);
                        b.At(side * 5.5f, 8.6f, along, side * -90f, () =>
                        {
                            b.Taper(0f, 0f, 0f, 1f, 0.9f, 2.4f, 0.6f, 0.5f, marble, -1, 0f, false);
                            b.Dome(0f, 2.4f, 0f, 0.3f, 0.6f, marble, 8, false);
                            foreach (float wing in new[] { -1f, 1f })
                                b.Beam(new V3(wing * 0.2f, 1.8f, 0.3f), new V3(wing * 1.3f, 2.9f, 0.6f), 0.12f, 0.9f, marble, false);
                        });
                    }
                }
            });
        }

        private static void Navona(CityBuilder b, int stone, int marble, int lead)
        {
            b.Plaza(-82f, 111f, 26f, 92f, 0f, b.Cobbles(0x8A857C));
            b.Fountain(-82f, 146f, 4f, stone);
            b.Fountain(-82f, 74f, 4f, stone);
            // The fountain of the four rivers, with an obelisk on its rocks
            b.OnGround(-82f, 114f, 0f, () =>
            {
                int rock = b.Stone(0xB5A88C), water = b.Paint(0x6FA3B5), granite = b.Stone(0xA9806A);
                b.Round(0f, -0.5f, 0f, 20, marble, true, 6.2f, 0f, 6.2f, 1.3f, 5.6f, 1.3f, 5.6f, 0.9f);
                b.Round(0f, 0.2f, 0f, 20, water, false, 5.6f, 0f, 0.1f, 0.05f);
                for (int i = 0; i < 4; i++)
                {
                    float a = 45f + i * 90f;
                    b.Taper(CityMath.Sin(a) * 2f, 0f, CityMath.Cos(a) * 2f, 2.6f, 2.4f, 3.4f, 1.4f, 1.2f, rock, -1, a);
                    b.At(CityMath.Sin(a) * 2.8f, 2.4f, CityMath.Cos(a) * 2.8f, a + 180f, () =>
                    {
                        b.Taper(0f, 0f, 0f, 1f, 0.9f, 1.3f, 0.8f, 0.5f, marble, -1, 0f, false);
                        b.Dome(0f, 1.3f, 0f, 0.3f, 0.6f, marble, 8, false);
                        b.Beam(new V3(0.3f, 1.1f, 0f), new V3(0.9f, 1.9f, -0.5f), 0.18f, 0.18f, marble, false);
                    });
                }
                b.Box(0f, 3f, 0f, 2.8f, 2.6f, 2.8f, marble);
                b.Taper(0f, 5.6f, 0f, 1.7f, 1.7f, 12f, 1f, 1f, granite);
                b.Taper(0f, 17.6f, 0f, 1f, 1f, 1.2f, 0.1f, 0.1f, granite, -1, 0f, false);
            });
            b.Reserve(-82f, 114f, 13f, 13f);
            b.DomeHall(-103f, 112f, 270f, 27f, 18f, 11f, 5f, b.Plaster(0xE8DCC0), marble, lead, 2);
        }

        /// <summary>
        /// The round temple under its dome of concrete, with the hole in the middle. People can go in through the porch.
        /// </summary>
        private static void Pantheon(CityBuilder b, float x, float z, int stone, int lead)
        {
            int wall = b.Brick(0xB08C6A, 0xC9B08A), granite = b.Paint(0xB3A79B), marble = b.Paint(0xEEEAE0), floor = b.Material(CityTexture.Paving, 0xC9A88A, 0, 4f), inside = b.Plaster(0xD9C7A8), dark = b.Paint(0x8E8474);
            b.Landmark(x, z, 180f, 36f, 46f, () =>
            {
                const float R = 14f, MIDDLE = 7f, TOP = 14f;
                const int SIDES = 24;
                b.Box(0f, -1f, MIDDLE, 27f, 1.15f, 27f, floor, -1, 0f, false);
                b.Solid(0f, -1f, MIDDLE, 27f, 1.15f, 27f);
                for (int i = 0; i < SIDES; i++)
                {
                    float a = 360f * i / SIDES;
                    // The door is at negative Z.
                    if (i == SIDES / 2)
                    {
                        b.Box(0f, 7.4f, MIDDLE - R + 0.8f, 3.8f, TOP - 7.4f, 2f, wall);
                        continue;
                    }
                    b.Box(CityMath.Sin(a) * (R - 0.8f), -1f, MIDDLE + CityMath.Cos(a) * (R - 0.8f), 3.85f, TOP + 1f, 2f, wall, -1, a);
                    b.Box(CityMath.Sin(a) * (R - 1.9f), 0f, MIDDLE + CityMath.Cos(a) * (R - 1.9f), 3.3f, TOP, 0.2f, inside, -1, a, false);
                    if (i % 3 == 0)
                    {
                        foreach (float off in new[] { -4f, 4f })
                            b.Cylinder(CityMath.Sin(a + off) * (R - 2.5f), 0.1f, MIDDLE + CityMath.Cos(a + off) * (R - 2.5f), 0.34f, 6.6f, marble, 8);
                        b.Box(CityMath.Sin(a) * (R - 2.5f), 6.7f, MIDDLE + CityMath.Cos(a) * (R - 2.5f), 3f, 0.9f, 1f, marble, -1, a, false);
                    }
                }
                foreach (float up in new[] { 5.8f, 10.4f, TOP })
                    b.Round(0f, up, MIDDLE, SIDES, marble, false, R + 0.1f, 0f, R + 0.6f, 0.2f, R + 0.6f, 0.7f, R - 0.2f, 0.8f);
                // The dome from outside and from inside
                float[] shape = { 14f, 14f, 13.2f, 14.8f, 12.4f, 15.6f, 11.2f, 16.6f, 8.6f, 18.8f, 5.4f, 20.2f, 2.2f, 20.8f };
                float[] under = { 12.2f, 14f, 12f, 15.4f, 10.8f, 17f, 8.2f, 19f, 5f, 20.1f, 2.2f, 20.7f };
                for (int i = 0; i < SIDES; i++)
                {
                    V3 On(float[] from, int k, int side) => new V3(CityMath.Sin(360f * side / SIDES) * from[k], from[k + 1], MIDDLE + CityMath.Cos(360f * side / SIDES) * from[k]);
                    for (int k = 0; k + 3 < shape.Length; k += 2)
                        b.Panel(On(shape, k, i), On(shape, k, i + 1), On(shape, k + 2, i + 1), On(shape, k + 2, i), lead);
                    for (int k = 0; k + 3 < under.Length; k += 2)
                    {
                        b.Panel(On(under, k, i + 1), On(under, k, i), On(under, k + 2, i), On(under, k + 2, i + 1), inside);
                        b.Beam(On(under, k, i), On(under, k + 2, i), 0.3f, 0.2f, dark, false);
                    }
                }
                // The porch
                b.Box(0f, -1f, -13f, 27f, 1.15f, 14f, floor);
                foreach (float row in new[] { -18.4f, -13.6f, -9f })
                {
                    for (int i = 0; i < 8; i++)
                    {
                        if (row > -18f && i != 0 && i != 2 && i != 5 && i != 7)
                            continue;
                        b.Round(-12f + i * 24f / 7f, 0.1f, row, 12, granite, true, 0.85f, 0f, 0.75f, 0.5f, 0.66f, 9.4f, 0.95f, 10f, 0.95f, 10.6f);
                    }
                }
                b.Box(0f, 10.7f, -13f, 27f, 1.6f, 13.4f, marble);
                b.Sign("M AGRIPPA L F COS TERTIVM FECIT", 0f, 11f, -19.7f, 0f, 0.75f, b.Paint(0x5A4A32), 0.1f);
                b.Gable(0f, 12.3f, -12.6f, 13.6f, 27.4f, 5f, b.RoofTiles(0xB8694A), stone, 90f);
                b.Box(0f, -1f, -6.6f, 27f, 15f, 1.2f, wall, -1, 0f, false);
                foreach (float side in new[] { -1f, 1f })
                    b.Solid(side * 8f, -1f, -6.6f, 11f, 15f, 1.2f);
                b.Slab(0f, 0.15f, -7.2f, 4.6f, 7.2f, 0.06f, b.Paint(0x2E2822));
            });
            b.KeepClear(x, z + 2f, 3f, 24f);
            // The obelisk on the square in front
            b.OnGround(x, z + 38f, 0f, () =>
            {
                b.Round(0f, -0.4f, 0f, 12, stone, true, 3.4f, 0f, 3.4f, 1.2f, 2.9f, 1.2f, 2.9f, 0.9f);
                b.Box(0f, 0f, 0f, 2f, 3f, 2f, marble);
                b.Taper(0f, 3f, 0f, 1.1f, 1.1f, 7f, 0.7f, 0.7f, b.Stone(0xA9806A));
                b.Taper(0f, 10f, 0f, 0.7f, 0.7f, 0.9f, 0.1f, 0.1f, b.Stone(0xA9806A), -1, 0f, false);
            });
            b.Reserve(x, z + 38f, 7f, 7f);
        }

        private static void Trevi(CityBuilder b, float x, float z, int stone, int marble)
        {
            int wall = b.Plaster(0xE6D3AA), pane = b.Paint(0x4A4238), water = b.Paint(0x6FB3C4), rock = b.Stone(0xDDD2BC), tiles = b.RoofTiles(0xB8694A);
            b.Landmark(x, z, 180f, 44f, 34f, () =>
            {
                b.Hall(0f, -1f, 10f, 42f, 20f, 13f, wall, tiles);
                b.Slab(0f, 18f, 3.5f, 43f, 1f, 0.9f, marble, false);
                // The arch in the middle, with the god of the sea
                b.Box(0f, -1f, 3f, 15f, 21f, 2f, marble);
                b.Box(0f, 20f, 3.4f, 16f, 3.4f, 2.4f, marble);
                b.Slab(0f, 3f, 2f, 5f, 8f, 0.1f, b.Paint(0xB3A68C));
                b.Disc(0f, 11f, 1.9f, 2.5f, b.Paint(0xB3A68C), 18);
                b.Arch(0f, 11f, 1.8f, 2.8f, 2.8f, 0.6f, 0.5f, marble, 0f, 12, false);
                foreach (float along in new[] { -6.6f, -3.6f, 3.6f, 6.6f })
                {
                    b.Cylinder(along, 3.4f, 1.4f, 0.55f, 12.6f, marble, 10, false);
                    b.Taper(along, 16.9f, 1.3f, 1f, 0.9f, 2.4f, 0.7f, 0.6f, marble, -1, 0f, false);
                    b.Dome(along, 19.3f, 1.3f, 0.34f, 0.7f, marble, 8, false);
                }
                b.Box(0f, 16f, 1.6f, 15.6f, 0.9f, 1.6f, marble, -1, 0f, false);
                foreach (float side in new[] { -1f, 1f })
                {
                    for (float along = 9.6f; along < 21f; along += 4f)
                    {
                        b.Slab(side * along, 4f, 3.5f, 1.8f, 4f, 0.1f, pane);
                        b.Slab(side * along, 10.6f, 3.5f, 1.8f, 4f, 0.1f, pane);
                        b.Slab(side * along, 15f, 3.5f, 2.6f, 0.4f, 0.5f, marble);
                        b.Slab(side * (along + 2f), 2f, 3.5f, 0.8f, 16f, 0.3f, marble, true, false);
                    }
                    // Horses of the sea
                    b.At(side * 5f, 1.6f, -2.4f, side * 30f, () =>
                    {
                        b.Box(0f, 0.6f, 0f, 0.9f, 1.1f, 2.4f, marble, -1, 0f, false);
                        b.Beam(new V3(0f, 1.3f, -1f), new V3(0f, 2.8f, -1.9f), 0.45f, 0.7f, marble, false);
                        b.Box(0f, 2.5f, -2.3f, 0.4f, 0.5f, 1f, marble, -1, 0f, false);
                    });
                }
                b.At(0f, 4f, -0.4f, 0f, () =>
                {
                    b.Round(0f, 0f, 0f, 10, rock, false, 2f, 0f, 1.6f, 1f, 0f, 1.1f);
                    b.Taper(0f, 1f, 0f, 1.5f, 1.1f, 3.6f, 1.1f, 0.8f, marble, -1, 0f, false);
                    b.Dome(0f, 4.6f, 0f, 0.5f, 0.9f, marble, 8, false);
                    b.Beam(new V3(0.5f, 4.2f, 0f), new V3(1.9f, 4.4f, -1f), 0.35f, 0.35f, marble, false);
                });
                // Rocks with steps of water, and the wide pool
                for (int i = 0; i < 3; i++)
                {
                    b.Taper(0f, -1f, 0.4f - i * 1.5f, 19f - i * 3.4f, 4f, 4.8f - i * 1.3f, 16f - i * 3.4f, 2.6f, rock);
                    b.Box(0f, 3.7f - i * 1.3f, -0.9f - i * 1.5f, 5f + i * 1.6f, 0.16f, 1.6f, water, -1, 0f, false);
                }
                for (int i = 0; i < 9; i++)
                    b.Taper(-16f + i * 4f, -0.6f, 1.2f - b.Random.Range(0f, 1.6f), 3.6f, 3.2f, b.Random.Range(1.6f, 3.4f), 2f, 1.8f, rock, -1, i * 31f);
                b.Box(0f, -0.4f, -7f, 30f, 0.6f, 12f, water, -1, 0f, false);
                b.Box(0f, -1f, -13.2f, 32f, 1.9f, 1f, marble);
                foreach (float side in new[] { -15.6f, 15.6f })
                    b.Box(side, -1f, -6.6f, 1f, 1.9f, 13f, marble);
            });
        }

        /// <summary>
        /// The wide stairs up to the church with two towers
        /// </summary>
        private static void Steps(CityBuilder b, int stone, int marble, int lead)
        {
            const int COUNT = 24;
            const float FIRST = 71f, LENGTH = 1.1f;
            float low = b.Height(66f, STEPS_Z), high = b.Height(112f, STEPS_Z), rise = (high - low) / COUNT;
            for (int i = 0; i < COUNT; i++)
            {
                // Narrow in the middle, and with a landing
                float wide = 17f - 3f * CityMath.Sin(180f * i / COUNT), top = low + rise * (i + 1);
                b.Box(FIRST + (i + 0.5f) * LENGTH, top - 4f, STEPS_Z, LENGTH, 4f, wide, stone);
            }
            b.Box(FIRST + COUNT * LENGTH + 4f, high - 4f, STEPS_Z, 8f, 4.02f, 20f, stone);
            foreach (float side in new[] { -1f, 1f })
            {
                float z = STEPS_Z + side * 9.3f;
                b.Beam(new V3(FIRST, low + 0.4f, z), new V3(FIRST + COUNT * LENGTH, high + 0.6f, z), 1.2f, 3.4f, marble);
                b.Box(FIRST - 0.4f, low - 1f, z, 2f, 3.2f, 2f, marble);
                b.Dome(FIRST - 0.4f, low + 2.2f, z, 0.9f, 1f, marble, 10, false);
                for (int i = 0; i < 4; i++)
                    b.Box(FIRST + 3f + i * 6.4f, low + (i * 6.4f + 3f) / LENGTH * rise + 1.2f, z, 1.1f, 1.4f, 1.1f, b.Paint(b.Random.Pick(0xC75B8A, 0xD9779E)), -1, 0f, false);
            }
            b.KeepClear(84f, STEPS_Z, 30f, 19f);
            b.Landmark(118f, STEPS_Z, 90f, 24f, 24f, () =>
            {
                int wall = b.Plaster(0xE8DCC0), pane = b.Paint(0x4A4238);
                b.Hall(0f, -1f, 1f, 17f, 16f, 22f, wall, lead);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Box(side * 7.6f, -1f, -9f, 5.4f, 23f, 5.4f, wall);
                    b.Box(side * 7.6f, 22f, -9f, 6.2f, 0.8f, 6.2f, marble);
                    b.Round(side * 7.6f, 22.8f, -9f, 8, wall, true, 2.2f, 0f, 2.2f, 4.4f);
                    b.Dome(side * 7.6f, 27.2f, -9f, 2.5f, 2.6f, lead, 10, false);
                    b.Cross(side * 7.6f, 29.6f, -9f, 1.6f, marble);
                    b.Slab(side * 7.6f, 15f, -11.7f, 1.6f, 3.4f, 0.1f, pane);
                    b.Slab(side * 7.6f, 7f, -11.7f, 1.3f, 2.6f, 0.1f, pane);
                }
                b.Slab(0f, 0f, -10f, 3f, 5f, 0.16f, b.Paint(0x4A3526));
                b.Disc(0f, 11f, -10.06f, 1.7f, pane, 16);
                b.Arch(0f, 11f, -10.1f, 1.9f, 1.9f, 0.4f, 0.3f, marble, 0f, 12, false);
                b.Slab(0f, 7.4f, -10f, 10f, 0.6f, 0.4f, marble, false);
                b.Gable(0f, 15f, -9f, 2.4f, 10f, 2.6f, marble, wall, 90f, false);
            });
            // The ship-shaped fountain at the foot
            b.OnGround(58f, STEPS_Z + 12f, 0f, () =>
            {
                b.Round(0f, -0.4f, 0f, 16, stone, true, 3f, 0f, 3f, 0.9f, 2.6f, 0.9f, 2.6f, 0.7f);
                b.Box(0f, 0.3f, 0f, 1.2f, 0.9f, 3.6f, marble);
            });
            b.Reserve(58f, STEPS_Z + 12f, 6f, 6f);
        }

        private static void Popolo(CityBuilder b, int stone, int marble, int lead)
        {
            b.RoundPlaza(16f, 292f, 27f, b.Cobbles(0x8A857C));
            b.OnGround(18f, 298f, 0f, () =>
            {
                int granite = b.Stone(0xB98A6E);
                b.Box(0f, -0.4f, 0f, 8f, 1f, 8f, stone);
                b.Box(0f, 0.6f, 0f, 3.6f, 3.6f, 3.6f, marble);
                b.Taper(0f, 4.2f, 0f, 2.3f, 2.3f, 18f, 1.4f, 1.4f, granite);
                b.Taper(0f, 22.2f, 0f, 1.4f, 1.4f, 1.8f, 0.1f, 0.1f, granite, -1, 0f, false);
                foreach (float x in new[] { -3.2f, 3.2f })
                    foreach (float z in new[] { -3.2f, 3.2f })
                    {
                        b.Box(x, 0.6f, z, 1f, 0.9f, 2.2f, marble);
                        b.Box(x, 1.4f, z - 0.8f, 0.8f, 0.7f, 0.8f, marble, -1, 0f, false);
                    }
            });
            b.Reserve(18f, 298f, 9f, 9f);
            foreach (float side in new[] { -1f, 1f })
                b.DomeHall(16f + side * 22f, 250f, 180f, 20f, 24f, 10f, 5.4f, b.Plaster(0xE8DCC0), marble, lead);
            // The gate of the old wall
            b.Landmark(16f, 330f, 0f, 30f, 8f, () =>
            {
                foreach (float along in new[] { -12f, -5f, 5f, 12f })
                    b.Box(along, -1f, 0f, 4f, 11f, 6f, stone);
                b.Box(0f, 9.6f, 0f, 29f, 5f, 6.4f, stone);
                b.Box(0f, 14.6f, 0f, 30f, 0.8f, 7f, marble);
                b.Gable(0f, 15.4f, 0f, 3f, 12f, 2.4f, marble, stone, 90f);
                foreach (float along in new[] { -8.5f, 0f, 8.5f })
                    b.Arch(along, 7.6f, -3.1f, along == 0f ? 3f : 1.5f, 1.8f, 0.5f, 0.4f, marble, 0f, 8, false);
            });
        }

        /// <summary>
        /// The huge white monument with its row of columns. Stairs lead up to the terrace.
        /// </summary>
        private static void Altar(CityBuilder b, float x, float z, int marble)
        {
            int white = b.Stone(0xEDE9DE), bronze = b.Paint(0x4A5248), green = b.Paint(0x5F8A7A), gold = b.Paint(0xD9A93A), pane = b.Paint(0x5A554C);
            b.Landmark(x, z, 180f, 76f, 40f, () =>
            {
                b.Box(0f, -1f, 6f, 74f, 9f, 28f, white);
                b.Box(0f, 8f, 11f, 70f, 7f, 16f, white);
                b.Box(0f, 15f, 15f, 70f, 12f, 6f, white);
                foreach (float side in new[] { -1f, 1f })
                {
                    // The stairs are left and right of the statue.
                    b.Beam(new V3(side * 13f, 0f, -19f), new V3(side * 13f, 8f, -7.5f), 12f, 1f, white, true, true);
                    b.Beam(new V3(side * 24f, 8f, -6f), new V3(side * 24f, 15f, 4f), 7f, 1f, white, true, true);
                    for (int i = 0; i < 9; i++)
                        b.Box(side * 13f, i * 0.89f, -18.2f + i * 1.28f, 12f, 0.16f, 0.3f, marble, -1, 0f, false);
                    b.Box(side * 31f, 15f, 9f, 11f, 15f, 12f, white, marble);
                    b.Columns(side * 31f, 15f, 2f, 8.6f, 4, 0.55f, 10.4f, marble);
                    b.Box(side * 31f, 25.4f, 2.6f, 11.6f, 1.6f, 3.4f, marble, -1, 0f, false);
                    b.Gable(side * 31f, 27f, 2.6f, 3.4f, 11.6f, 2.6f, marble, white, 90f, false);
                    // Wagons with four horses on top
                    b.At(side * 31f, 30.4f, 7f, 0f, () =>
                    {
                        for (int i = 0; i < 4; i++)
                        {
                            float along = -2.1f + i * 1.4f;
                            b.Box(along, 1.2f, -1.4f, 0.7f, 0.9f, 2f, bronze, -1, 0f, false);
                            b.Beam(new V3(along, 1.9f, -2.2f), new V3(along, 3f, -2.9f), 0.35f, 0.55f, bronze, false);
                            foreach (float leg in new[] { -2.2f, -0.6f })
                                b.Box(along, 0f, leg, 0.5f, 1.3f, 0.25f, bronze, -1, 0f, false);
                        }
                        b.Box(0f, 0.6f, 1.2f, 1.8f, 1f, 1.4f, bronze, -1, 0f, false);
                        b.Taper(0f, 1.6f, 1.2f, 0.9f, 0.8f, 2.8f, 0.6f, 0.5f, bronze, -1, 0f, false);
                        foreach (float wing in new[] { -1f, 1f })
                            b.Beam(new V3(wing * 0.3f, 3.6f, 1.4f), new V3(wing * 2f, 5.6f, 1.8f), 0.16f, 1.1f, bronze, false);
                    });
                    b.Taper(side * 20f, -0.5f, -17f, 4f, 4f, 5f, 3f, 3f, white);
                    b.Taper(side * 20f, 4.5f, -17f, 2f, 1.6f, 3f, 1f, 0.9f, gold, -1, 0f, false);
                }
                for (int i = 0; i < 16; i++)
                {
                    float along = -24f + i * 48f / 15f;
                    b.Round(along, 15f, 10.6f, 10, marble, true, 0.95f, 0f, 0.8f, 0.6f, 0.68f, 10.4f, 1f, 11f, 1f, 11.6f);
                }
                b.Box(0f, 26.6f, 13.4f, 52f, 2.4f, 8f, marble);
                b.Box(0f, 29f, 13.4f, 51f, 1.8f, 7f, white);
                for (int i = 0; i < 16; i++)
                    b.Taper(-24f + i * 3.2f, 29f, 9.8f, 1f, 0.8f, 2.6f, 0.7f, 0.6f, marble, -1, 0f, false);
                // The king on his horse
                b.Box(0f, 7f, -3f, 8f, 5f, 9f, white);
                b.Box(0f, 12f, -3f, 4.4f, 2.4f, 7f, marble);
                b.At(0f, 14.4f, -3f, 0f, () =>
                {
                    b.Box(0f, 2.6f, 0f, 1.7f, 2f, 5f, bronze, -1, 0f, false);
                    foreach (float side in new[] { -0.6f, 0.6f })
                        foreach (float end in new[] { -2f, 2f })
                            b.Box(side, 0f, end, 0.45f, 2.8f, 0.5f, bronze, -1, 0f, false);
                    b.Beam(new V3(0f, 4f, -2.2f), new V3(0f, 6.4f, -3.6f), 0.8f, 1.3f, bronze, false);
                    b.Box(0f, 5.8f, -4.4f, 0.7f, 0.9f, 1.9f, bronze, -1, 0f, false);
                    b.Beam(new V3(0f, 4f, 2.4f), new V3(0f, 1.6f, 3.6f), 0.4f, 0.5f, bronze, false);
                    b.Taper(0f, 4.4f, 0.2f, 1.5f, 1f, 2.8f, 1.1f, 0.7f, bronze, -1, 0f, false);
                    b.Dome(0f, 7.2f, 0.2f, 0.5f, 1f, bronze, 8, false);
                });
                for (float along = -33f; along <= 33f; along += 4.4f)
                    if (Math.Abs(along) > 5f)
                        b.Slab(along, 9.6f, 3f, 1.8f, 3.6f, 0.1f, pane);
                b.Slab(0f, 7.2f, -8f, 74f, 0.8f, 0.4f, marble, false);
                b.Slab(0f, 14.2f, 3f, 70f, 0.8f, 0.5f, marble, false);
                foreach (float side in new[] { -1f, 1f })
                {
                    b.Cylinder(side * 10f, 8f, 0f, 0.14f, 14f, green, 6, false);
                    for (int i = 0; i < 3; i++)
                        b.Slab(side * 10f + 0.7f + i * 1.1f, 19.6f, 0f, 1.1f, 2.2f, 0.05f, b.Paint(i == 0 ? 0x3F8A4C : i == 1 ? 0xF0EADC : 0xC0392B));
                }
            });
        }

        /// <param name="size">1 for an arch that cars fit through</param>
        private static void TriumphalArch(CityBuilder b, float x, float z, float yaw, float size, int marble)
        {
            int stone = b.Stone(0xD6C8A8), dark = b.Paint(0xB3A58A);
            b.OnGround(x, z, yaw, () =>
            {
                foreach (float along in new[] { -9.6f, -4.4f, 4.4f, 9.6f })
                {
                    b.Box(along * size, -1f, 0f, 2.6f * size, 9f * size + 1f, 6f * size, stone);
                    foreach (float face in new[] { -1f, 1f })
                    {
                        b.Box(along * size, -0.5f, face * 3.6f * size, 1.6f * size, 2.4f * size, 1.4f * size, marble);
                        b.Cylinder(along * size, 1.9f * size, face * 3.7f * size, 0.45f * size, 8.4f * size, marble, 10, false);
                        b.Box(along * size, 10.3f * size, face * 3.7f * size, 1.3f * size, 1f * size, 1.3f * size, marble, -1, 0f, false);
                        b.Taper(along * size, 11.3f * size, face * 3.7f * size, 1f * size, 0.8f * size, 2.4f * size, 0.6f * size, 0.6f * size, dark, -1, 0f, false);
                    }
                }
                b.Box(0f, 9f * size, 0f, 21.8f * size, 2.4f * size, 6f * size, stone);
                foreach (float side in new[] { -1f, 1f })
                    b.Box(side * 7f * size, 5f * size, 0f, 2.7f * size, 4f * size, 6f * size, stone);
                b.Box(0f, 11.4f * size, 0f, 22.4f * size, 0.6f * size, 6.8f * size, marble);
                b.Box(0f, 12f * size, 0f, 21f * size, 4f * size, 5.6f * size, stone);
                b.Box(0f, 16f * size, 0f, 22f * size, 0.6f * size, 6.4f * size, marble);
                foreach (float face in new[] { 0f, 180f })
                {
                    b.At(0f, 0f, 0f, face, () =>
                    {
                        b.Arch(0f, 6f * size, -3.1f * size, 3.1f * size, 2.8f * size, 0.6f * size, 0.5f, marble, 0f, 12, false);
                        foreach (float side in new[] { -7f, 7f })
                        {
                            b.Arch(side * size, 3.8f * size, -3.1f * size, 1.4f * size, 1.2f * size, 0.4f * size, 0.4f, marble, 0f, 8, false);
                            b.Disc(side * size, 7.4f * size, -3.06f * size, 1.1f * size, marble, 14);
                            b.Slab(side * size, 12.8f * size, -2.8f * size, 4f * size, 2.4f * size, 0.1f, dark);
                        }
                        b.Sign("IMP CAES", 0f, 14f * size, -2.9f * size, 0f, 0.9f * size, b.Paint(0x6B5A42), 0.08f);
                    });
                }
            });
            foreach (float along in new[] { -9.6f, -4.4f, 4.4f, 9.6f })
                b.Reserve(x + CityMath.Cos(yaw) * along * size, z - CityMath.Sin(yaw) * along * size, 3f, 7f, yaw);
        }

        /// <summary>
        /// What is left of the old middle of the city: temples, walls and columns that lie around
        /// </summary>
        private static void Forum(CityBuilder b, int stone, int marble, int earth)
        {
            int brick = b.Brick(0xB0714E, 0xCFA884), granite = b.Paint(0xB3A08C), dark = b.Paint(0x3A332C);
            void Column(float x, float z, float height)
            {
                b.OnGround(x, z, 0f, () =>
                {
                    b.Box(0f, -0.4f, 0f, 1.7f, 0.9f, 1.7f, marble);
                    b.Round(0f, 0.5f, 0f, 10, b.Random.Chance(0.5f) ? marble : granite, true, 0.62f, 0f, 0.5f, height, 0.8f, height + 0.3f, 0.8f, height + 0.9f);
                });
                b.Reserve(x, z, 2f, 2f);
            }
            TriumphalArch(b, 52f, -72f, 20f, 0.8f, marble);
            // Eight columns of a temple with the beam above them
            b.Landmark(44f, -104f, 200f, 19f, 12f, () =>
            {
                b.Box(0f, -1f, 0f, 18f, 2.6f, 11f, stone);
                b.Ramp(0f, 0f, -7.4f, 8f, 1.6f, 4f, stone);
                for (int i = 0; i < 6; i++)
                    b.Round(-7.5f + i * 3f, 1.6f, -4.4f, 10, granite, true, 0.75f, 0f, 0.6f, 9f, 0.95f, 9.4f, 0.95f, 10f);
                foreach (float side in new[] { -7.5f, 7.5f })
                    b.Round(side, 1.6f, -1.4f, 10, granite, true, 0.75f, 0f, 0.6f, 9f, 0.95f, 9.4f, 0.95f, 10f);
                b.Box(0f, 11.6f, -4.4f, 17f, 1.8f, 1.6f, marble);
                foreach (float side in new[] { -7.5f, 7.5f })
                    b.Box(side, 11.6f, -2.4f, 1.6f, 1.8f, 3.6f, marble);
            });
            // The house of the senate
            b.Landmark(82f, -62f, 0f, 15f, 18f, () =>
            {
                b.Hall(0f, -1f, 0f, 13f, 15f, 16f, brick);
                b.Gable(0f, 14f, 0f, 16.6f, 13.6f, 3.4f, b.RoofTiles(0xB8694A), brick, 90f);
                b.Slab(0f, 0f, -8f, 3f, 5.4f, 0.14f, b.Paint(0x4F6B5C));
                foreach (float along in new[] { -3.6f, 0f, 3.6f })
                    b.Slab(along, 8f, -8f, 1.8f, 3f, 0.1f, dark);
            });
            // Three high halls that lost their front
            b.Landmark(108f, -104f, 315f, 42f, 16f, () =>
            {
                foreach (float along in new[] { -20f, -6.8f, 6.8f, 20f })
                    b.Box(along, -1f, 1f, 2.4f, 15f, 13f, brick);
                b.Box(0f, -1f, 7f, 42f, 15f, 1.6f, brick);
                foreach (float along in new[] { -13.4f, 0f, 13.4f })
                {
                    for (float deep = -4f; deep <= 6.5f; deep += 1.75f)
                        b.Arch(along, 10f, deep, 5.6f, 5.4f, 1.1f, 1.8f, brick, 0f, 10, false);
                    b.Slab(along, 4f, 6.2f, 2.4f, 3.4f, 0.1f, dark);
                    b.At(0f, 0f, 0f, 180f, () =>
                    {
                        foreach (float row in new[] { 2f, 8f })
                        {
                            foreach (float off in new[] { -3f, 0f, 3f })
                            {
                                b.Slab(along + off, row, -7.8f, 1.7f, 2.6f, 0.08f, dark);
                                b.Disc(along + off, row + 2.6f, -7.86f, 0.85f, dark, 12);
                                b.Arch(along + off, row + 2.6f, -7.9f, 1.1f, 1.1f, 0.35f, 0.25f, stone, 0f, 8, false);
                            }
                        }
                        b.Slab(along, 6.6f, -7.8f, 13.4f, 0.5f, 0.3f, stone, false);
                    });
                }
                b.Box(0f, 15f, 1.6f, 43f, 1.4f, 12f, brick);
            });
            float[] spots = { 60f, -92f, 65f, -94f, 70f, -96f, 75f, -98f, 66f, -112f, 72f, -114f, 84f, -84f, 89f, -86f, 94f, -76f, 34f, -84f, 34f, -90f, 92f, -120f, 97f, -121f, 102f, -122f, 56f, -120f };
            for (int i = 0; i + 1 < spots.Length; i += 2)
                Column(spots[i], spots[i + 1], b.Random.Chance(0.4f) ? b.Random.Range(1.5f, 4f) : b.Random.Range(7f, 9.5f));
            // Low walls of houses that are gone, good to hide behind
            float[] walls = { 56f, -86f, 20f, 9f, 78f, -108f, 20f, 8f, 84f, -126f, 0f, 12f, 62f, -102f, 110f, 7f, 40f, -62f, 20f, 8f, 100f, -86f, 45f, 7f, 72f, -84f, 110f, 6f, 50f, -128f, 10f, 9f };
            for (int i = 0; i + 3 < walls.Length; i += 4)
            {
                float length = walls[i + 3];
                float x = walls[i], z = walls[i + 1], yaw = walls[i + 2];
                if (!b.IsClear(x, z, length, 2f, yaw))
                    continue;
                b.OnGround(x, z, yaw, () =>
                {
                    b.Box(-length * 0.25f, -0.6f, 0f, length * 0.5f, 2.4f, 1f, brick);
                    b.Box(length * 0.2f, -0.6f, 0f, length * 0.4f, 1.6f, 1f, brick);
                    b.Box(-length * 0.4f, 1.8f, 0f, length * 0.2f, 0.9f, 1f, brick);
                });
                b.Reserve(x, z, length, 2f, yaw);
            }
            // Pieces of columns on the ground
            b.Scatter(26, 74f, -94f, 48f, 4f, (x, z) =>
            {
                int kind = b.Random.Range(0, 2);
                b.OnGround(x, z, b.Random.Range(0f, 180f), () =>
                {
                    if (kind == 0)
                        b.Beam(new V3(-1.4f, 0.5f, 0f), new V3(1.4f, 0.5f, 0f), 1.1f, 1.1f, granite);
                    else
                        b.Box(0f, -0.1f, 0f, 1.6f, 1f, 1.1f, marble);
                });
            }, (x, z) => x + z < 30f && z > -126f && z < -56f && x > 30f);
        }

        /// <summary>
        /// The Colosseum. The high outer wall stands in the north only, and four ways lead into the arena.
        /// </summary>
        private static void Arena(CityBuilder b, float x, float z, int stone)
        {
            const float LONG = 36f, WIDE = 31f;
            const int SIDES = 48;
            int wall = b.Stone(0xD2BD94), trim = b.Paint(0xE0CFA8), shade = b.Stone(0xB59C74), sand = b.Sand(0xD9BE8C, 0xC9AB78), seat = b.Stone(0xC4B08A);
            float height = b.Plaza(x, z, LONG * 2f + 4f, WIDE * 2f + 4f, 0f, sand);
            b.At(x, height, z, 0f, () =>
            {
                V3 On(float a, float scale, float up) => new V3(CityMath.Sin(a) * LONG * scale, up, CityMath.Cos(a) * WIDE * scale);
                for (int i = 0; i < SIDES; i++)
                {
                    float a = 360f * i / SIDES, c = 360f * (i + 1) / SIDES, middle = (a + c) / 2f;
                    V3 from = On(a, 1f, 0f), to = On(c, 1f, 0f), center = V3.Lerp(from, to, 0.5f);
                    float turn = CityBuilder.Direction(from.X, from.Z, to.X, to.Z) - 90f, length = (to - from).Length;
                    // The ways in from the west and the east are wide enough for tanks.
                    bool isGate = (i + 1) % 12 < 2 || i % 24 >= 10 && i % 24 < 14;
                    // High from the west over the north to the east, and broken at both ends
                    float fromNorth = Math.Abs(a > 180f ? a - 360f : a);
                    int tiers = fromNorth < 78f ? 4 : fromNorth < 92f ? 3 : 2;
                    for (int tier = 0; tier < tiers; tier++)
                    {
                        float y = tier * 6f;
                        // Without the one in the middle of a gate, so that cars fit through
                        if (tier > 0 || i % 12 != 0)
                            b.Box(from.X, y - (tier == 0 ? 1f : 0f), from.Z, 1.5f, 6f + (tier == 0 ? 1f : 0f), 2.4f, wall, -1, turn);
                        if (tier > 0 || i % 12 != 0)
                            b.At(from.X, y, from.Z, turn, () => b.Cylinder(0f, 0f, 1.25f, 0.34f, 5.4f, trim, 6, false));
                        if (fromNorth > 80f && tier == tiers - 1 && i % 3 == 0)
                            continue;
                        b.At(center.X, y, center.Z, turn, () =>
                        {
                            if (tier < 3)
                            {
                                b.Box(0f, 5f, 0f, length, 1f, 2.2f, wall);
                                b.Arch(0f, 3.4f, 0f, length / 2f - 0.75f, 1.6f, 0.8f, 2f, wall, 0f, 8, false);
                            }
                            else
                            {
                                // The top has small windows only.
                                b.Box(0f, 0f, 0f, length, 6f, 2f, wall);
                                if (i % 2 == 0)
                                    b.At(0f, 0f, 0f, 180f, () => b.Slab(0f, 2f, -1f, 1f, 1.5f, 0.1f, b.Paint(0x3A332C)));
                            }
                            b.Box(0f, 5.5f, 0.2f, length + 0.2f, 0.5f, 2.9f, trim, -1, 0f, false);
                        });
                    }
                    if (isGate)
                        continue;
                    // The rows of seats, which people can walk up
                    V3 low = On(middle, 0.56f, 1.6f), high = On(middle, 0.84f, 9.2f);
                    float wide = (On(c, 0.84f, 0f) - On(a, 0.84f, 0f)).Length + 0.15f, direction = CityBuilder.Direction(low.X, low.Z, high.X, high.Z);
                    b.Beam(low, high, wide, 0.7f, seat);
                    for (int row = 0; row < 7; row++)
                    {
                        V3 spot = V3.Lerp(low, high, (row + 0.6f) / 7f);
                        b.Box(spot.X, spot.Y + 0.02f, spot.Z, CityMath.Lerp((On(c, 0.56f, 0f) - On(a, 0.56f, 0f)).Length, wide, row / 7f), 0.3f, 0.5f, row % 3 == 2 ? trim : shade, -1, direction, false);
                    }
                    b.Box(low.X, -1f, low.Z, (On(c, 0.56f, 0f) - On(a, 0.56f, 0f)).Length + 0.3f, 2.6f, 0.8f, shade, -1, direction);
                    V3 back = On(middle, 0.855f, 0f);
                    b.Box(back.X, -1f, back.Z, wide + 0.2f, 11f, 0.8f, shade, -1, direction);
                }
                // Walls along the four ways in. Two of them have stairs up to the seats.
                for (int gate = 0; gate < 4; gate++)
                {
                    foreach (float side in new[] { -1f, 1f })
                    {
                        float a = gate * 90f + side * (gate % 2 == 1 ? 2f : 1f) * 360f / SIDES;
                        V3 inner = On(a, 0.56f, 0f), outer = On(a, 0.86f, 0f);
                        b.Beam(new V3(inner.X, 0.9f, inner.Z), new V3(outer.X, 4.5f, outer.Z), 0.6f, 3.4f, shade);
                        b.Beam(new V3(inner.X, 0f, inner.Z), new V3(outer.X, 0f, outer.Z), 0.6f, 2f, shade);
                    }
                    V3 foot = On(gate * 90f + 24f, 0.45f, 0f), top = On(gate * 90f + 24f, 0.57f, 1.9f);
                    b.Beam(foot, top, 2.4f, 0.4f, seat);
                }
                // The cellars under the arena lie open on one side.
                for (int i = -2; i <= 2; i++)
                    b.Box(-10f + i * 0.3f, -0.6f, i * 3.4f, 9f, 1.7f, 0.6f, b.Brick(0xB0714E, 0xCFA884));
            });
            b.Reserve(x - 10f, z, 11f, 16f);
            foreach (float side in new[] { -1f, 1f })
            {
                b.KeepClear(x + side * LONG * 0.8f, z, LONG * 0.7f, 8f);
                b.KeepClear(x, z + side * WIDE * 0.8f, 4f, WIDE * 0.5f);
            }
        }

        private static void RoundTemple(CityBuilder b, float x, float z, int marble, int tiles)
        {
            b.Landmark(x, z, 0f, 13f, 13f, () =>
            {
                for (int step = 0; step < 3; step++)
                    b.Cylinder(0f, -1f, 0f, 6.4f - step * 0.5f, 1.4f + step * 0.4f, marble, 20);
                b.Cylinder(0f, 1.2f, 0f, 3.4f, 7f, b.Stone(0xDDD2BC), 16);
                for (int i = 0; i < 16; i++)
                    b.Round(CityMath.Sin(i * 22.5f) * 5f, 1.2f, CityMath.Cos(i * 22.5f) * 5f, 8, marble, true, 0.4f, 0f, 0.32f, 6f, 0.5f, 6.5f);
                b.Round(0f, 7.7f, 0f, 20, tiles, true, 5.8f, 0f, 5.8f, 0.4f, 0f, 3f);
            });
        }

        private static void Church(CityBuilder b, float x, float z, float yaw, int marble, int tiles)
        {
            b.Landmark(x, z, yaw, 24f, 22f, () =>
            {
                int wall = b.Plaster(0xD9B98C), gold = b.Paint(0xD9A93A), brick = b.Brick(0xB0714E, 0xCFA884), pane = b.Paint(0x3A332C);
                b.Hall(0f, -1f, 2f, 15f, 12f, 17f, wall);
                b.Gable(0f, 11f, 2f, 17.4f, 15.6f, 3.6f, tiles, wall, 90f);
                // The porch and the golden pictures above it
                b.Columns(0f, 0f, -9.4f, 13f, 5, 0.4f, 4.4f, marble);
                b.Box(0f, 4.4f, -8f, 15f, 1f, 3.8f, marble);
                b.Slab(0f, 7.6f, -6.5f, 12f, 2.6f, 0.1f, gold, false);
                for (int i = -4; i <= 4; i++)
                    b.Slab(i * 1.3f, 7.9f, -6.6f, 0.6f, 1.9f, 0.06f, b.Paint(i % 2 == 0 ? 0x8C3F3A : 0x3E5F96), false, false);
                b.Box(8.9f, -1f, 2f, 4.4f, 25f, 4.4f, brick);
                b.Taper(8.9f, 24f, 2f, 4.8f, 4.8f, 4f, 0.2f, 0.2f, tiles);
                for (int side = 0; side < 4; side++)
                    b.At(8.9f, 0f, 2f, side * 90f, () =>
                    {
                        foreach (float row in new[] { 14f, 19f })
                            foreach (float along in new[] { -0.9f, 0.9f })
                                b.Slab(along, row, -2.2f, 1f, 2.6f, 0.08f, pane);
                        b.Slab(0f, 18f, -2.2f, 4.7f, 0.3f, 0.25f, marble, false);
                    });
            });
            b.Fountain(x + 30f, z + 11f, 2.8f, b.Stone(0xCDBD9C));
        }

        /// <summary>
        /// The long station with its roof like a wave
        /// </summary>
        private static void Termini(CityBuilder b, float x, float z)
        {
            int white = b.Stone(0xE3DCCB), glass = b.Glass(0x7F9AA3), roof = b.Concrete(0xC9C4B8), pane = b.Paint(0x4A5358);
            b.Landmark(x, z, 90f, 88f, 44f, () =>
            {
                b.Hall(0f, -1f, 10f, 86f, 19f, 16f, white);
                for (float along = -41f; along <= 41f; along += 2.6f)
                    foreach (float row in new[] { 6f, 10f, 14f })
                        b.Slab(along, row, 2f, 1.7f, 1.3f, 0.08f, pane, false, false);
                b.Hall(0f, -1f, -4f, 70f, 7f, 12f, glass);
                // The wave
                const int PARTS = 10;
                for (int i = 0; i < PARTS; i++)
                {
                    V3 On(int k) => new V3(0f, 8f + 2.6f * CityMath.Sin(k * 360f / PARTS * 0.8f + 20f) + k * 0.16f, 2f - k * 2.1f);
                    b.Beam(On(i), On(i + 1), 72f, 0.5f, roof);
                }
                for (float along = -33f; along <= 33f; along += 11f)
                    b.Taper(along, -0.5f, -17f, 0.8f, 0.8f, 9f, 1.2f, 1.2f, roof);
                b.Sign("ROMA TERMINI", 0f, 10.6f, -19.6f, 0f, 1.8f, b.Paint(0x8C2F2B), 0.3f);
            });
        }
    }
}

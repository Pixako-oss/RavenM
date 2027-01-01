using System;
using static RavenM.Cities.Layouts.Shared;

namespace RavenM.Cities.Layouts
{
    /// <summary>
    /// Tehran below the snow of the Alborz: the white Azadi Tower at the gate of the city, the Milad Tower on its hill, the long avenue of
    /// plane trees, the palace and the bazaar in the south, and a steel bridge for walkers between two parks.
    /// </summary>
    public static class Tehran
    {
        private const float AZADI_X = -222f, AZADI_Z = -66f, MILAD_X = -196f, MILAD_Z = 190f, GOLESTAN_X = 92f, GOLESTAN_Z = -190f, BAZAAR_X = 218f, BAZAAR_Z = -232f, MOSQUE_X = 244f, MOSQUE_Z = -46f, THEATER_X = -44f, THEATER_Z = -36f, GATE_X = 32f, GATE_Z = -128f, VALLEY_X = 148f, BRIDGE_Z = 222f, MUSEUM_X = -52f, MUSEUM_Z = -196f;

        // The valley of the highway between the two parks
        private static float Valley(float x, float z) => CityMath.Smooth(34f, 17f, Math.Abs(x - VALLEY_X)) * CityMath.Smooth(118f, 178f, z);

        public static CityMap Build()
        {
            var b = new CityBuilder("tehran", "Tehran", 1796);
            b.Grows(CityTree.Plane, CityTree.Plane, CityTree.Poplar, CityTree.Cypress);
            b.Grows(CityTree.Bush, CityTree.Bush, CityTree.Bush);
            b.Meadow = new CityMeadow { Height = 0.3f, Plants = new[] { CityTree.Bush }, Planted = 0.14f, Flowers = new[] { 0xC9304A, 0xF2C84B, 0xF2EFE2 }, Blooming = 0.16f };
            int stone = b.Stone(0xCDBFA4), paving = b.Paving(0xBDB19C), asphalt = b.Asphalt, grass = b.Grass(0x77A04E, 0x628A40), dust = b.Sand(0xC4B08C, 0xB09C78), tiles = b.Paving(0xDCD0B8), brick = b.Paving(0xC49A74), cobbles = b.Cobbles(0xA39682), white = b.Paint(0xF4F0E4), deck = b.Concrete(0xB5AFA2);
            b.Landscape((x, z) =>
            {
                float land = 5f + CityMath.Fractal(x / 90f, z / 90f, 5, 2) * 0.6f + CityMath.Smooth(70f, 300f, z) * 8f;
                land += CityMath.Smooth(84f, 30f, Away(x, z, MILAD_X, MILAD_Z)) * 6f;
                return land - Valley(x, z) * 8f;
            }, paving);
            bool InAzadi(float x, float z) => Math.Abs(x - AZADI_X) / 84f * (Math.Abs(x - AZADI_X) / 84f) + Math.Abs(z - AZADI_Z) / 66f * (Math.Abs(z - AZADI_Z) / 66f) < 1f;
            bool InPark(float x, float z) => x > 44f && x < 252f && z > 148f && z < 306f;
            bool InCity(float x, float z) => In(x, z, -40f, THEATER_Z + 2f, 44f, 34f);
            b.Cover(grass, (x, z, h) => InAzadi(x, z) || InPark(x, z) || InCity(x, z) || Away(x, z, MILAD_X, MILAD_Z) < 66f || In(x, z, GOLESTAN_X, GOLESTAN_Z, 40f, 34f));
            b.Cover(tiles, (x, z, h) => InAzadi(x, z) && (Math.Abs(x - AZADI_X) < 7f || Math.Abs(z - AZADI_Z) < 7f || Math.Abs(Math.Abs(x - AZADI_X) - Math.Abs(z - AZADI_Z) * 1.2f) < 4f || Away(x, z, AZADI_X, AZADI_Z) < 31f) || Away(x, z, THEATER_X, THEATER_Z) < 26f || Away(x, z, MILAD_X, MILAD_Z) < 32f);
            b.Cover(brick, (x, z, h) => In(x, z, BAZAAR_X, BAZAAR_Z, 50f, 34f) || In(x, z, GOLESTAN_X, GOLESTAN_Z, 9f, 32f));
            b.Cover(dust, (x, z, h) => InPark(x, z) && Valley(x, z) > 0.1f && Valley(x, z) < 0.9f);
            b.NoHouses = (x, z) => InAzadi(x, z) || InPark(x, z) || InCity(x, z) || Away(x, z, MILAD_X, MILAD_Z) < 74f || In(x, z, GOLESTAN_X, GOLESTAN_Z, 43f, 38f) || In(x, z, BAZAAR_X, BAZAAR_Z, 52f, 36f) || In(x, z, MOSQUE_X, MOSQUE_Z, 34f, 38f) || In(x, z, GATE_X + 6f, GATE_Z + 10f, 23f, 30f) || In(x, z, MUSEUM_X, MUSEUM_Z, 27f, 18f) || In(x, z, 84f, 32f, 15f, 15f) || In(x, z, -76f, 128f, 18f, 18f) || In(x, z, 96f, -64f, 30f, 16f) || In(x, z, 300f, 120f, 20f, 20f);

            string[] signs = { "KEBAB", "CHAY", "BAKERY", "SAFFRON", "CARPETS", "PISTACHIO", "BOOKS", "ICE CREAM", "PHARMACY", "JUICE", "GOLD", "CAFE" };
            int[] shops = { b.Shops(0x3A4450, 0x2F7A7A), b.Shops(0x5A4438, 0xE9B93A), b.Shops(0x2F5A4A, 0xF0EBDF), b.Shops(0x35506A, 0xC9302E) };
            int[] flat = { b.Concrete(0xBDB19A), b.Concrete(0xADA18A), b.Concrete(0xCDC2AC) };
            var old = new CityStyle
            {
                Walls = new[] { b.Brick(0xC99E6E, 0xE3D0AC), b.Brick(0xB98A5E, 0xDCC8A4), b.Plaster(0xE9DABA), b.Haussmann(0xE3D0A8), b.Brick(0xD3B082, 0xEADCBC) }, Shops = shops, Signs = signs, Roofs = flat, Trim = b.Stone(0xE9DCC0), Accents = new[] { b.Paint(0x2F7A80), b.Paint(0x6A4630) }, Inside = b.Plaster(0xEFE4CC),
                Window = CityWindow.French, MinFloors = 2, MaxFloors = 3, MinWidth = 11f, MaxWidth = 17f, Sidewalk = 4f, Behind = 0.7f, Alleys = 0.06f, Coolers = 0.3f, Banners = 0.2f, Tables = 0.3f,
            };
            var town = new CityStyle
            {
                Walls = new[] { b.Stone(0xE3D9C4), b.Brick(0xD3B98C, 0xE9DCC0), b.Plaster(0xEFE8D8), b.Windows(0xDDD2BC), b.Concrete(0xC4BBA8), b.Brick(0xB98A66, 0xDCC8AC) }, Shops = shops, Signs = signs, Roofs = flat, Trim = white, Accents = new[] { b.Paint(0x4A6A74), b.Paint(0x8A7A5A) }, Inside = b.Plaster(0xEFE8D8),
                Window = CityWindow.Balconies, MinFloors = 4, MaxFloors = 7, MinWidth = 14f, MaxWidth = 20f, Sidewalk = 5f, Behind = 0.6f, Alleys = 0.12f, Coolers = 0.5f, Tanks = 0.1f, Tables = 0.3f, Others = new[] { old }, Mix = 0.15f,
            };
            b.Horizon(dust, town, 0.06f);
            b.NoDistantHouses = (x, z) => z > 620f;
            Peaks(b, 306f, 414f, 1150f, 300f, b.Dirt(0x8A7A68, 0x76685A), b.Paint(0xF6F8FA), 0.34f);

            CityRoad Way(float width, CityStyle style, params float[] spots) => b.Road(width, style, asphalt, paving, spots);
            CityRoad Lane(float width, CityStyle style, params float[] spots) => b.Road(width, style, cobbles, paving, spots);
            // Valiasr, the long avenue from the station to the mountains
            var valiasr = Way(20f, town, 16f, -384f, 16f, -254f, 14f, -160f, 14f, -88f, 16f, 12f, 16f, 70f, 20f, 140f, 22f, 250f, 24f, 384f);
            var enghelab = Way(20f, town, -130f, 12f, -60f, 12f, 16f, 12f, 130f, 12f, 200f, 10f, 384f, 8f);
            var azadi = new float[50];
            for (int i = 0; i < 25; i++)
            {
                azadi[i * 2] = AZADI_X + CityMath.Cos(i * 15f) * 94f;
                azadi[i * 2 + 1] = AZADI_Z + CityMath.Sin(i * 15f) * 76f;
            }
            Way(16f, null, azadi);
            Way(16f, town, AZADI_X + 94f, AZADI_Z, -100f, -86f, 14f, -88f);
            Way(15f, town, -384f, AZADI_Z, AZADI_X - 94f, AZADI_Z);
            Way(15f, town, AZADI_X, AZADI_Z + 76f, -218f, 80f);
            Way(15f, town, AZADI_X, AZADI_Z - 76f, AZADI_X, -254f, AZADI_X, -384f);
            Way(14f, null, -130f, 12f, AZADI_X + 66f, AZADI_Z + 53f);
            Way(15f, town, 14f, -88f, 64f, -92f, 150f, -94f, 200f, -96f, 384f, -98f);
            Way(15f, town, -384f, 80f, -218f, 80f, -120f, 76f, 16f, 70f, 130f, 72f, 200f, 72f, 384f, 72f);
            Way(14f, town, -120f, 76f, -112f, 140f, -112f, 250f, -112f, 384f);
            Way(14f, town, -112f, 170f, 21f, 176f);
            Way(14f, town, -112f, 262f, 22f, 258f);
            Way(14f, town, -60f, 12f, -58f, 74f);
            Way(14f, town, 20f, 130f, 70f, 134f, 200f, 132f, 260f, 130f, 384f, 130f);
            Way(14f, town, 130f, 132f, 130f, 72f, 130f, 12f, 150f, -94f);
            Way(14f, town, 200f, 132f, 200f, 72f, 200f, 10f, 200f, -96f);
            Way(14f, town, 284f, 384f, 272f, 240f, 268f, 130f, 284f, 72f, 284f, 8f, 284f, -98f, 286f, -180f);
            Way(14f, town, 22f, 320f, 100f, 322f);
            Way(14f, town, 196f, 322f, 280f, 322f, 384f, 322f);
            // Through the gate
            Lane(6f, null, GATE_X + 6f, -91f, GATE_X + 6f, -144f);
            // The highway in the valley
            Way(18f, null, VALLEY_X, 133f, VALLEY_X, 180f, VALLEY_X, 384f);
            // The old south
            Way(14f, old, 14f, -160f, -60f, -160f, -130f, -162f, AZADI_X, -162f);
            Way(14f, old, 14f, -144f, 70f, -144f, 150f, -144f, 150f, -94f);
            Way(14f, old, 150f, -144f, 152f, -200f, 152f, -270f);
            Way(14f, old, 150f, -180f, 286f, -180f, 384f, -180f);
            Way(14f, old, -384f, -254f, AZADI_X, -254f, -130f, -254f, 16f, -254f, 60f, -262f, 152f, -284f, 286f, -284f, 384f, -284f);
            Way(13f, old, -130f, -162f, -130f, -254f, -130f, -384f);
            Way(13f, old, 286f, -180f, 286f, -284f, 286f, -384f);
            Way(13f, old, 152f, -270f, 152f, -384f);
            Lane(8f, old, 218f, -284f, 218f, -340f);
            Lane(8f, old, -60f, -160f, -60f, -86f);

            int bazaar = b.Point("Grand Bazaar", BAZAAR_X - 66f, BAZAAR_Z + 6f, 0, 11f, 18f, 90f);
            int golestan = b.Point("Golestan Palace", GOLESTAN_X - 22f, GOLESTAN_Z - 22f, -1, 8f);
            int mosque = b.Point("Baharestan", MOSQUE_X - 44f, MOSQUE_Z - 46f, -1, 9f);
            int museum = b.Point("National Museum", -52f, -160f, -1, 9f);
            int gomrok = b.Point("Gomrok", -130f, -254f, -1, 9f);
            int gate = b.Point("National Garden", GATE_X + 2f, -96f, -1, 8f);
            int freedom = b.Point("Azadi Square", AZADI_X + 42f, AZADI_Z + 8f, -1, 10f);
            int theater = b.Point("City Theater", THEATER_X + 26f, THEATER_Z + 12f, -1, 7f);
            int revolution = b.Point("Enghelab", 130f, 12f, -1, 9f);
            int tarasht = b.Point("Tarasht", -218f, 80f, -1, 9f);
            int laleh = b.Point("Valiasr Square", 16f, 70f, -1, 9f);
            int ashrafi = b.Point("Haft e Tir", 268f, 126f, -1, 9f);
            int milad = b.Point("Milad Tower", MILAD_X + 36f, MILAD_Z - 24f, -1, 9f);
            int taleghani = b.Point("Taleghani Park", 228f, 262f, -1, 9f);
            int abo = b.Point("Water and Fire Park", 76f, 244f, 1, 11f, 18f, 90f);
            b.Link(bazaar, golestan, bazaar, mosque, golestan, gate, golestan, museum, museum, gomrok, museum, gate, gomrok, freedom, gate, theater, gate, mosque, freedom, theater, freedom, tarasht, mosque, revolution, theater, revolution, theater, laleh, revolution, laleh, revolution, ashrafi, tarasht, milad, tarasht, laleh, laleh, abo, laleh, ashrafi, ashrafi, taleghani, taleghani, abo, milad, abo);

            Azadi(b);
            Milad(b);
            Golestan(b);
            Bazaar(b);
            Sepahsalar(b);
            Theater(b);
            Gate(b);
            Museum(b);
            Tabiat(b, deck);
            b.DomeHall(96f, -60f, 180f, 54f, 24f, 11f, 0f, b.Brick(0xD3B082, 0xEADCBC), b.Stone(0xE3D5B8), flat[0], 2);
            b.Skyscraper(84f, 32f, 20f, 20f, 76f, b.Windows(0xE3D9C4, 0x4A5A60), white, 1);
            b.Skyscraper(-76f, 128f, 24f, 24f, 96f, b.Glass(0x5A8EA0, 0xE6E0D0), white, 2);
            b.Skyscraper(302f, 104f, 24f, 24f, 104f, b.Windows(0xEFE8D8, 0x4A5A60), white, 1);
            b.Market(-174f, -208f, 0f, 2, 4, 0xC9302E, 0x2F7A7A, 0xE9B93A, 0x3E7FC4);
            b.Market(236f, -316f, 90f, 1, 3, 0xC9302E, 0x2F7A7A, 0xE9B93A);

            Army(b, bazaar, abo, new[] { freedom, revolution }, new[] { museum, laleh, ashrafi }, new[] { milad, mosque }, new[] { golestan, gomrok, tarasht, taleghani });
            b.VehicleAt(CityVehicleType.TransportHelicopter, 130f, -234f, 0f);
            b.VehicleAt(CityVehicleType.TransportHelicopter, 64f, 290f, 180f);
            b.Turret(CityTurretType.AntiAir, AZADI_X + 52f, AZADI_Z - 18f, 0f);
            b.Turret(CityTurretType.AntiTank, AZADI_X + 20f, AZADI_Z + 46f, 60f);
            b.Turret(CityTurretType.MachineGun, AZADI_X + 24f, AZADI_Z - 32f, 140f);
            b.Turret(CityTurretType.MachineGun, MILAD_X + 24f, MILAD_Z - 44f, 180f);
            b.Turret(CityTurretType.AntiAir, MILAD_X + 48f, MILAD_Z + 14f, 90f);
            b.Turret(CityTurretType.AntiTank, 92f, 168f, 180f);
            b.Turret(CityTurretType.MachineGun, 206f, 236f, 180f);
            b.Turret(CityTurretType.AntiTank, THEATER_X - 32f, THEATER_Z - 16f, 180f);

            b.Avenue(valiasr, CityTree.Plane, 11f, 3f, 1.15f);
            b.Avenue(enghelab, CityTree.Plane, 15f, 3f, 1f);
            LongBus(b, -96f, 9f, 90f, 0xC9302E);
            LongBus(b, 60f, 15f, 270f, 0xC9302E);
            LongBus(b, 11f, -210f, 0f, 0x3E7FC4);
            b.Life(grass, CityTree.Plane, 0.25f, new[] { 0xF0EDE4, 0xF0EDE4, 0xB9BEC2, 0xF2B92E, 0x3F8A5A, 0x26282B }, b.Planter, b.FoodCart, b.Kiosk, b.Kiosk);
            b.Scatter(60, AZADI_X, AZADI_Z, 80f, 8f, (x, z) => b.Tree(b.Random.Pick(CityTree.Pine, CityTree.Cypress, CityTree.Round), x, z, 0.9f), (x, z) => InAzadi(x, z) && Away(x, z, AZADI_X, AZADI_Z) > 46f && Away(x, z, AZADI_X + 42f, AZADI_Z + 8f) > 13f && Math.Abs(x - AZADI_X) > 11f && Math.Abs(z - AZADI_Z) > 11f);
            b.Scatter(150, VALLEY_X, 226f, 130f, 7f, (x, z) => b.Tree(b.Random.Pick(CityTree.Pine, CityTree.Plane, CityTree.Cypress, CityTree.Poplar), x, z, 1f), (x, z) => InPark(x, z) && Math.Abs(x - VALLEY_X) > 20f && Math.Abs(z - BRIDGE_Z) > 11f && Away(x, z, 76f, 244f) > 16f && Away(x, z, 228f, 262f) > 14f && Away(x, z, 64f, 290f) > 14f);
            b.Scatter(60, MILAD_X, MILAD_Z, 66f, 7f, (x, z) => b.Tree(b.Random.Pick(CityTree.Pine, CityTree.Cypress), x, z, 1f), (x, z) => Away(x, z, MILAD_X, MILAD_Z) > 38f && Away(x, z, MILAD_X + 36f, MILAD_Z - 24f) > 14f);

            b.Map.Radius = 326f;
            b.Map.Sky = new CitySky { Sun = 0xFFEACA, SunPitch = 40f, SunYaw = 40f, Sky = 0x74ACD8, Fog = 0xDFE0DC, FogDensity = 0.0009f };
            b.Map.Eye = new V3(-262f, 24f, -150f);
            b.Map.Target = new V3(-212f, 34f, -40f);
            return b.Finish();
        }

        /// <summary>
        /// The tower of white marble: four legs that sweep up into one body, over a large pointed arch
        /// </summary>
        private static void Azadi(CityBuilder b)
        {
            int marble = b.Stone(0xF4F1E8), rib = b.Paint(0xE0DACB), blue = b.Paint(0x4FA0B0), dark = b.Paint(0x3A4A50), floor = b.Paving(0xE6DECC);
            const float HIGH = 46f, ARCH = 20f, SMALL = 13f;
            // Half of the width and the depth of the whole tower at a height
            float Wide(float y) => y < 30f ? 9.6f + 13.4f * (float)Math.Pow(1f - y / 30f, 2.3) : 9.6f - 0.4f * (y - 30f) / 16f;
            float Deep(float y) => y < 30f ? 6.6f + 9.4f * (float)Math.Pow(1f - y / 30f, 2.3) : 6.6f - 0.3f * (y - 30f) / 16f;
            float Open(float y) => 11.4f * (float)Math.Sqrt(Math.Max(0f, 1f - Math.Pow(y / ARCH, 1.5)));
            float Side(float y) => 8f * (float)Math.Sqrt(Math.Max(0f, 1f - Math.Pow(y / SMALL, 1.6)));
            b.Landmark(AZADI_X, AZADI_Z, 0f, 56f, 44f, () =>
            {
                b.Box(0f, -1f, 0f, 54f, 1.5f, 42f, floor);
                for (int side = 0; side < 4; side++)
                    b.At(0f, 0f, 0f, side * 90f, () => b.Ramp(0f, -0.1f, -(side % 2 == 0 ? 21f : 27f) - 1f, 20f, 0.6f, 2f, floor));
                const int PARTS = 46;
                for (int i = 0; i < PARTS; i++)
                {
                    float y = HIGH * i / PARTS, to = HIGH * (i + 1) / PARTS, high = to - y + 0.01f, middle = (y + to) / 2f;
                    float w0 = Wide(y), w1 = Wide(to), d0 = Deep(y), d1 = Deep(to), a0 = Open(y), a1 = Open(to), s0 = Side(y), s1 = Side(to);
                    bool solid = i < 24 && i % 2 == 0 || i == PARTS - 1;
                    if (middle < SMALL)
                        foreach (float x in new[] { -1f, 1f })
                            foreach (float z in new[] { -1f, 1f })
                                b.Taper(x * (w0 + a0) / 2f, 0.5f + y, z * (d0 + s0) / 2f, w0 - a0, d0 - s0, high, w1 - a1, d1 - s1, marble, -1, 0f, solid, x * (w1 + a1 - w0 - a0) / 2f, z * (d1 + s1 - d0 - s0) / 2f);
                    else if (middle < ARCH)
                        foreach (float x in new[] { -1f, 1f })
                            b.Taper(x * (w0 + a0) / 2f, 0.5f + y, 0f, w0 - a0, d0 * 2f, high, w1 - a1, d1 * 2f, marble, -1, 0f, solid, x * (w1 + a1 - w0 - a0) / 2f, 0f);
                    else
                        b.Taper(0f, 0.5f + y, 0f, w0 * 2f, d0 * 2f, high, w1 * 2f, d1 * 2f, marble, -1, 0f, solid);
                }
                foreach (float turn in new[] { 0f, 180f })
                    b.At(0f, 0.5f, 0f, turn, () =>
                    {
                        // Lines along the legs, and the net of ribs over the arch
                        foreach (float x in new[] { -1f, 1f })
                            for (int line = 0; line < 4; line++)
                            {
                                V3 old = new V3(0f, 0f, 0f);
                                for (int i = 0; i <= 14; i++)
                                {
                                    float y = i * 3.2f, part = 0.14f + line * 0.24f, inner = y < ARCH ? Open(y) : 0f;
                                    V3 at = new V3(x * CityMath.Lerp(inner, Wide(y), part), y, -Deep(y) - 0.06f);
                                    if (i > 0)
                                        b.Beam(old, at, 0.34f, 0.3f, rib, false);
                                    old = at;
                                }
                            }
                        V3 last = new V3(0f, 0f, 0f);
                        for (int i = 0; i <= 24; i++)
                        {
                            float t = i / 12f - 1f, y = ARCH * (1f - (float)Math.Pow(Math.Abs(t), 2.2)), x = Math.Sign(t) * Open(y);
                            V3 at = new V3(x, y, -Deep(y) - 0.15f);
                            if (i > 0)
                                b.Beam(last, at, 0.7f, 0.6f, blue, false);
                            last = at;
                        }
                        for (int k = 0; k < 4; k++)
                            foreach (float x in new[] { -1f, 1f })
                            {
                                float from = 8f + k * 3.4f, to = 24f + k * 2.6f;
                                b.Beam(new V3(x * (Open(from) + 0.5f), from, -Deep(from) - 0.2f), new V3(-x * (1.2f + k * 1.9f), to, -Deep(to) - 0.2f), 0.4f, 0.34f, blue, false);
                            }
                        // The slits in the upper part
                        for (int i = 0; i < 3; i++)
                        {
                            b.Slab((i - 1) * 4.4f, 36f, -Deep(38f) + 0.08f, 1.5f, 5.4f, 0.24f, dark);
                            b.Arch((i - 1) * 4.4f, 41.4f, -Deep(41f) - 0.16f, 0.95f, 1.3f, 0.3f, 0.26f, blue, 0f, 8, false);
                        }
                    });
                // The crown with its steps
                b.Box(0f, 0.5f + HIGH, 0f, 19.6f, 1.2f, 13.4f, marble);
                foreach (float x in new[] { -1f, 1f })
                    for (int i = 0; i < 3; i++)
                        b.Box(x * (8.4f - i * 2.4f), 1.7f + HIGH, 0f, 2.4f, 3.4f - i * 1.1f, 12f - i * 2f, marble, -1, 0f, false);
            });
            foreach (float side in new[] { -1f, 1f })
            {
                Pool(b, AZADI_X + side * 52f, AZADI_Z - 22f * side, 0f, 20f, 9f, floor);
                b.Fountain(AZADI_X, AZADI_Z + side * 48f, 3.6f, floor);
            }
        }

        /// <summary>
        /// The tower for television: a thin shaft with eight sides, and a round head of many floors below the mast
        /// </summary>
        private static void Milad(CityBuilder b)
        {
            int concrete = b.Concrete(0xD3CDBE), glass = b.Paint(0x3F6A80), ring = b.Paint(0xE6E2D6), steel = b.Paint(0xB0B8BC), red = b.Paint(0xC9302E), hall = b.Glass(0x6FA0AC, 0xE9E4D6);
            b.Landmark(MILAD_X, MILAD_Z, 0f, 48f, 48f, () =>
            {
                b.Round(0f, -2f, 0f, 24, concrete, true, 22f, 0f, 22f, 2.6f, 20f, 3.2f);
                b.Cylinder(0f, 1.1f, 0f, 20.2f, 0.1f, concrete, 24);
                for (int side = 0; side < 4; side++)
                    b.At(0f, 0f, 0f, side * 90f, () => b.Ramp(0f, -0.6f, -22.6f, 9f, 1.8f, 5f, concrete));
                // The entrance halls between the legs
                for (int i = 0; i < 4; i++)
                    b.At(0f, 1.2f, 0f, i * 90f + 45f, () => b.Hall(0f, -0.4f, -11f, 9f, 7f, 8f, hall, concrete));
                b.Round(0f, 1.2f, 0f, 8, concrete, true, 9f, 0f, 7f, 7f, 5.4f, 18f, 4.6f, 34f, 4.1f, 60f, 3.8f, 92f);
                for (int i = 0; i < 8; i++)
                    b.At(0f, 1.2f, 0f, i * 45f + 22.5f, () =>
                    {
                        b.Beam(new V3(0f, 0f, -9f), new V3(0f, 18f, -5.5f), 1.4f, 1.2f, ring, false);
                        b.Beam(new V3(0f, 18f, -5.5f), new V3(0f, 92f, -3.7f), 0.9f, 0.6f, ring, false);
                    });
                // The head
                b.Round(0f, 86f, 0f, 28, ring, false, 3.8f, 0f, 9f, 7f, 14f, 10f);
                float[] radius = { 14f, 15f, 15.4f, 15f, 13.4f, 11f, 8.6f };
                for (int i = 0; i < radius.Length; i++)
                {
                    b.Cylinder(0f, 96f + i * 3.2f, 0f, radius[i] - 0.5f, 2.3f, glass, 28, i % 2 == 0);
                    b.Cylinder(0f, 98.2f + i * 3.2f, 0f, radius[i], 1f, ring, 28, false);
                }
                b.Round(0f, 118.4f, 0f, 20, ring, false, 7.4f, 0f, 5f, 3f, 2.6f, 5f, 2.2f, 9f);
                for (int i = 0; i < 5; i++)
                    b.Box(0f, 127f + i * 8.4f, 0f, 2.2f - i * 0.4f, 8.4f, 2.2f - i * 0.4f, i % 2 == 0 ? steel : red, -1, 0f, false);
            });
        }

        // The palace: a front of mirrors with two columns, colored tiles, and a pair of towers with small pavilions
        private static void Golestan(CityBuilder b)
        {
            int wall = b.Haussmann(0xE9D6A8), plain = b.Plaster(0xE3CFA0), yellow = b.Paint(0xE0B04A), blue = b.Paint(0x3E7FB0), rose = b.Paint(0xD3808A), dark = b.Paint(0x35484E), roof = b.Concrete(0xC9BEA4), marble = b.Stone(0xF0EBDC), glass = b.Paint(0x8AC0CC), gold = b.Paint(0xD9A93A);
            void Tiles(float x, float y, float z, float wide, float high)
            {
                int[] colors = { blue, yellow, rose };
                int columns = Math.Max(1, (int)(wide / 1.1f)), rows = Math.Max(1, (int)(high / 1.1f));
                for (int i = 0; i < columns; i++)
                    for (int k = 0; k < rows; k++)
                        b.Box(x - wide / 2f + (i + 0.5f) * wide / columns, y + (k + 0.5f) * high / rows - 0.34f, z, 0.68f, 0.68f, 0.14f, colors[(i + k) % 3], -1, 0f, false);
            }
            b.Landmark(GOLESTAN_X, GOLESTAN_Z + 20f, 0f, 66f, 20f, () =>
            {
                b.Hall(0f, -1f, 2f, 62f, 11f, 13f, wall, roof);
                b.Box(0f, 9.6f, 2f, 63f, 0.7f, 14f, blue, roof);
                // The open throne hall in the middle
                b.Box(0f, -0.6f, -5.6f, 20f, 2f, 4f, marble);
                foreach (float x in new[] { -3.4f, 3.4f })
                {
                    b.Cylinder(x, 1.4f, -6.4f, 0.55f, 8.6f, marble, 12);
                    b.Cylinder(x, 8.8f, -6.4f, 0.9f, 1f, gold, 12, false);
                }
                foreach (float x in new[] { -9f, 9f })
                {
                    b.Box(x, -0.6f, -5.4f, 2.4f, 11f, 4f, plain);
                    Tiles(x, 1.6f, -7.45f, 2f, 8f);
                }
                b.Box(0f, 10f, -5.4f, 21f, 2.6f, 4.4f, plain);
                Tiles(0f, 10.4f, -7.66f, 19.6f, 2f);
                b.Slab(0f, 1.4f, -4.5f, 15.6f, 8.4f, 0.1f, glass);
                foreach (float x in new[] { -1f, 1f })
                {
                    for (int i = 0; i < 4; i++)
                        Tiles(x * (14f + i * 4.6f), 7.4f, -4.6f, 3.2f, 1.9f);
                    // The two towers of the sun
                    b.Box(x * 29f, -1f, -2f, 8f, 21f, 8f, plain);
                    for (int side = 0; side < 4; side++)
                        b.At(x * 29f, 0f, -2f, side * 90f, () =>
                        {
                            Tiles(0f, 1.4f, -4.06f, 7f, 2f);
                            Tiles(0f, 10.4f, -4.06f, 7f, 2f);
                            Tiles(0f, 17.4f, -4.06f, 7f, 2f);
                            foreach (float at in new[] { -2f, 2f })
                            {
                                b.Slab(at, 4.4f, -4f, 1.6f, 4.6f, 0.12f, dark);
                                b.Slab(at, 12.8f, -4f, 1.6f, 3.6f, 0.12f, dark);
                            }
                        });
                    b.Box(x * 29f, 20f, -2f, 8.8f, 0.7f, 8.8f, blue);
                    foreach (float a in new[] { -2.6f, 2.6f })
                        foreach (float c in new[] { -2.6f, 2.6f })
                            b.Cylinder(x * 29f + a, 20.7f, -2f + c, 0.24f, 4f, marble, 6, false);
                    b.Box(x * 29f, 24.7f, -2f, 7f, 0.5f, 7f, blue, -1, 0f, false);
                    b.Taper(x * 29f, 25.2f, -2f, 6.4f, 6.4f, 2.6f, 0.6f, 0.6f, yellow, -1, 0f, false);
                    b.Cylinder(x * 29f, 27.8f, -2f, 0.12f, 1.6f, gold, 6, false);
                }
            });
            Pool(b, GOLESTAN_X, GOLESTAN_Z - 10f, 0f, 9f, 34f, marble);
            foreach (float side in new[] { -1f, 1f })
                for (int i = 0; i < 4; i++)
                    b.Tree(CityTree.Cypress, GOLESTAN_X + side * 12f, GOLESTAN_Z - 28f + i * 9f, 0.8f);
        }

        /// <summary>
        /// The bazaar: long halls under rows of small brick domes, which cross each other, with a high gate
        /// </summary>
        private static void Bazaar(CityBuilder b)
        {
            int wall = b.Brick(0xC99E6E, 0xE3D0AC), roof = b.Plaster(0xCDAF84), trim = b.Stone(0xE9DCC0), blue = b.Paint(0x2F8A94), gold = b.Paint(0xE0B04A);
            b.Landmark(BAZAAR_X, BAZAAR_Z, 0f, 92f, 62f, () =>
            {
                // Two halls along X are open at their ends.
                void Nave(float length)
                {
                    int bays = (int)(length / 9f);
                    foreach (float side in new[] { -1f, 1f })
                        for (int i = 0; i < bays; i++)
                        {
                            float at = -length / 2f + (i + 0.5f) * length / bays;
                            bool isOpen = Math.Abs(at) < 6f || i % 3 == 1;
                            b.Box(at - length / bays / 2f, -1f, side * 5.4f, 1.6f, 8f, 1.6f, wall);
                            if (!isOpen)
                                b.Box(at, -1f, side * 5.4f, length / bays - 1.4f, 7f, 0.7f, wall);
                            else
                                b.Box(at, 4.2f, side * 5.4f, length / bays - 1.4f, 2f, 0.7f, wall);
                            b.Arch(at, 3.6f, side * 5.9f, 2.9f, 2.6f, 0.5f, 0.3f, trim, 0f, 10, false);
                            if (!isOpen)
                                b.Box(at, 0f, side * 5.02f, 5f, 1f, 0.3f, blue, -1, 0f, false);
                        }
                    b.Box(length / 2f, -1f, 5.4f, 1.6f, 8f, 1.6f, wall);
                    b.Box(length / 2f, -1f, -5.4f, 1.6f, 8f, 1.6f, wall);
                    b.Box(0f, 6.2f, 0f, length + 1f, 1.1f, 12.4f, wall, roof);
                    for (int i = 0; i < bays; i++)
                    {
                        float at = -length / 2f + (i + 0.5f) * length / bays;
                        b.Cylinder(at, 7.2f, 0f, 3.6f, 0.9f, wall, 12, false);
                        b.Dome(at, 8.1f, 0f, 3.5f, 2.7f, roof, 12);
                        b.Cylinder(at, 10.6f, 0f, 0.7f, 0.9f, trim, 8, false);
                    }
                }
                foreach (float z in new[] { -18f, 18f })
                    b.At(0f, 0f, z, 0f, () => Nave(81f));
                foreach (float x in new[] { -30f, 30f })
                    b.At(x, 0f, 0f, 90f, () =>
                    {
                        foreach (float side in new[] { -1f, 1f })
                            for (int i = 0; i < 3; i++)
                                b.Box(-8f + i * 8f, -1f, side * 5.4f, i == 1 ? 1.6f : 5f, 8f, 0.9f, wall);
                        b.Box(0f, 6.2f, 0f, 23.4f, 1.1f, 12.4f, wall, roof);
                        foreach (float at in new[] { -6f, 6f })
                            b.Dome(at, 7.3f, 0f, 4f, 3f, roof, 12);
                    });
                // The gates with tiles in blue and a pointed arch
                foreach (float turn in new[] { 0f, 180f })
                    b.At(0f, 0f, 0f, turn, () =>
                    {
                        foreach (float x in new[] { -1f, 1f })
                        {
                            b.Box(x * 6.4f, -1f, -26f, 3.4f, 14f, 3.4f, wall);
                            b.Box(x * 6.4f, 1f, -27.76f, 2.2f, 10f, 0.14f, blue, -1, 0f, false);
                            b.Cylinder(x * 7.4f, 13f, -26f, 0.8f, 4f, blue, 10, false);
                            b.Dome(x * 7.4f, 17f, -26f, 1f, 1.5f, gold, 10, false);
                            foreach (float y in new[] { 6.6f, 8.2f, 9.8f })
                                b.Box(x * (4.7f - (y - 6.6f) * 0.9f), y, -26f, 1.6f + (y - 6.6f) * 1.6f, 1.7f, 2.6f, wall, -1, 0f, false);
                        }
                        b.Box(0f, 11.2f, -26f, 16.2f, 1.8f, 3.4f, wall);
                        b.Box(0f, 11.5f, -27.76f, 14f, 1.1f, 0.14f, blue, -1, 0f, false);
                        foreach (float x in new[] { -1f, 1f })
                            b.Beam(new V3(x * 4.6f, 6.4f, -27.8f), new V3(0f, 11f, -27.8f), 0.4f, 0.5f, gold, false);
                    });
            });
            foreach (float side in new[] { -1f, 1f })
                for (int i = 0; i < 3; i++)
                    b.Stall(BAZAAR_X + side * 9f, BAZAAR_Z - 5f + i * 5f, 90f, b.Random.Pick(0xC9302E, 0x2F7A7A, 0xE9B93A));
        }

        // The large mosque with a blue dome and many minarets
        private static void Sepahsalar(CityBuilder b)
        {
            int brick = b.Brick(0xD3B082, 0xEADCBC), blue = b.Paint(0x2F8FA0), yellow = b.Paint(0xE0B04A), dark = b.Paint(0x35484E), pale = b.Paint(0xEFE6D0), roof = b.Concrete(0xC9BEA4);
            b.Landmark(MOSQUE_X, MOSQUE_Z, 180f, 58f, 66f, () =>
            {
                b.Hall(0f, -1f, 16f, 50f, 12f, 28f, b.Haussmann(0xDCC194), roof);
                // The tall portal
                foreach (float x in new[] { -1f, 1f })
                {
                    b.Box(x * 8.4f, -1f, 0f, 4.6f, 22f, 6f, brick);
                    b.Box(x * 8.4f, 1f, -3.1f, 3f, 18f, 0.16f, blue, -1, 0f, false);
                    for (int i = 0; i < 6; i++)
                        b.Box(x * 8.4f, 2f + i * 3f, -3.2f, 1.4f, 1.4f, 0.14f, yellow, -1, 0f, false);
                }
                b.Box(0f, 18f, 0f, 12.6f, 3f, 6f, brick);
                b.Box(0f, 18.5f, -3.1f, 19f, 1.8f, 0.16f, blue, -1, 0f, false);
                for (int i = 0; i < 6; i++)
                {
                    float t = i / 6f, open = 6f * (float)Math.Sqrt(1f - t * t);
                    foreach (float x in new[] { -1f, 1f })
                        b.Box(x * (open + 6.2f) / 2f, 11f + i * 1.2f, 0f, 6.4f - open, 1.22f, 5.4f, blue, -1, 0f, false);
                }
                b.Slab(0f, 0f, 1.9f, 11.4f, 17.6f, 0.1f, dark);
                b.Slab(0f, 0f, 1.6f, 3f, 4.6f, 0.2f, yellow);
                // The dome on its high drum
                b.Cylinder(0f, 11f, 18f, 10f, 6f, brick, 24);
                for (int i = 0; i < 16; i++)
                    b.At(0f, 11f, 18f, i * 22.5f, () =>
                    {
                        b.Slab(0f, 1.2f, -9.95f, 1.5f, 3.2f, 0.16f, dark);
                        b.Arch(0f, 4.4f, -10.1f, 0.9f, 1f, 0.3f, 0.24f, blue, 0f, 8, false);
                    });
                b.Cylinder(0f, 17f, 18f, 10.3f, 0.8f, blue, 24, false);
                b.Round(0f, 17.8f, 18f, 24, blue, true, 9.6f, 0f, 10.2f, 2f, 9.8f, 5f, 7.6f, 8.6f, 4.2f, 11.4f, 0.1f, 13.4f);
                for (int i = 0; i < 12; i++)
                    b.At(0f, 17.8f, 18f, i * 30f, () =>
                    {
                        b.Beam(new V3(0f, 2f, -10.24f), new V3(0f, 5f, -9.84f), 0.5f, 0.2f, yellow, false);
                        b.Beam(new V3(0f, 5f, -9.84f), new V3(0f, 8.6f, -7.64f), 0.4f, 0.2f, yellow, false);
                    });
                b.Cylinder(0f, 31f, 18f, 0.14f, 2.4f, yellow, 6, false);
                // Minarets with rings of tiles and an open top
                foreach (float x in new[] { -1f, 1f })
                    foreach (float z in new[] { 0f, 30f })
                    {
                        float high = z == 0f ? 32f : 26f, at = z == 0f ? x * 11.6f : x * 23f;
                        b.Cylinder(at, -1f, z, 1.7f, high, brick, 14);
                        for (int i = 0; i < 6; i++)
                            b.Cylinder(at, 4f + i * (high - 8f) / 6f, z, 1.8f, 1.3f, i % 2 == 0 ? blue : yellow, 14, false);
                        b.Round(at, high - 1f, z, 14, blue, false, 1.7f, 0f, 2.5f, 1f, 2.5f, 1.8f);
                        b.Cylinder(at, high - 0.2f, z, 2.3f, 0.2f, pale, 14, false);
                        for (int i = 0; i < 6; i++)
                            b.Cylinder(at + CityMath.Sin(i * 60f) * 1.5f, high, z + CityMath.Cos(i * 60f) * 1.5f, 0.16f, 3.6f, pale, 6, false);
                        b.Cylinder(at, high + 3.5f, z, 2f, 0.4f, yellow, 12, false);
                        b.Dome(at, high + 3.9f, z, 1.5f, 2f, blue, 12, false);
                    }
                // The yard with its arcades
                foreach (float x in new[] { -1f, 1f })
                {
                    b.Box(x * 23f, 4.6f, -15f, 5f, 1.4f, 30f, brick, roof);
                    for (int i = 0; i < 6; i++)
                    {
                        b.Box(x * 20.8f, -0.6f, -28f + i * 5.2f, 0.9f, 5.4f, 0.9f, brick);
                        b.Arch(x * 20.8f, 3f, -25.4f + i * 5.2f, 2.1f, 1.8f, 0.4f, 0.6f, blue, 90f, 8, false);
                    }
                    b.Box(x * 25f, -0.6f, -15f, 0.8f, 5.6f, 30f, brick);
                    b.Box(x * 15.4f, -0.6f, -30f, 19f, 5.6f, 1f, brick);
                }
                foreach (float x in new[] { -5f, 5f })
                    b.Box(x, -0.6f, -30f, 2f, 10f, 2f, brick);
                b.Box(0f, 7.4f, -30f, 12f, 2f, 2f, brick);
                b.Box(0f, 7.8f, -31.06f, 11f, 1f, 0.14f, blue, -1, 0f, false);
            });
            b.Fountain(MOSQUE_X, MOSQUE_Z + 16f, 2.6f, pale);
        }

        // The round theater with its slim columns all around
        private static void Theater(CityBuilder b)
        {
            int wall = b.Brick(0xD3B082, 0xEADCBC), pale = b.Paint(0xEFE6D0), glass = b.Paint(0x4A5A60), blue = b.Paint(0x2F8A94), flat = b.Concrete(0xC9BEA4);
            b.Landmark(THEATER_X, THEATER_Z, 0f, 42f, 42f, () =>
            {
                b.Cylinder(0f, -1f, 0f, 20f, 1.8f, flat, 32);
                foreach (float turn in new[] { 0f, 90f, 180f, 270f })
                    b.At(0f, 0f, 0f, turn, () => b.Ramp(0f, -0.1f, -20.8f, 8f, 0.9f, 2.4f, flat));
                b.Cylinder(0f, 0.8f, 0f, 13f, 4f, glass, 32);
                b.Cylinder(0f, 4.8f, 0f, 13.6f, 7f, wall, 32);
                for (int i = 0; i < 32; i++)
                    b.At(0f, 0f, 0f, i * 11.25f, () =>
                    {
                        b.Box(0f, 0.8f, -17.4f, 0.6f, 11.2f, 0.7f, pale);
                        b.Beam(new V3(0f, 9.6f, -17.4f), new V3(1.7f, 11.8f, -17.1f), 0.4f, 0.4f, pale, false);
                        b.Beam(new V3(0f, 9.6f, -17.4f), new V3(-1.7f, 11.8f, -17.1f), 0.4f, 0.4f, pale, false);
                        b.Box(0f, 7.2f, -13.7f, 1.2f, 1.2f, 0.16f, blue, -1, 0f, false);
                        b.Box(0f, 9.2f, -13.7f, 1.2f, 1.2f, 0.16f, i % 2 == 0 ? pale : blue, -1, 0f, false);
                    });
                b.Cylinder(0f, 12f, 0f, 18.6f, 1.5f, pale, 32);
                b.Cylinder(0f, 13.5f, 0f, 10f, 4f, wall, 28);
                b.Cylinder(0f, 17.5f, 0f, 10.5f, 0.7f, pale, 28);
            });
        }

        // The gate of the old military ground, three arches with painted tiles and two open towers
        private static void Gate(CityBuilder b)
        {
            int brick = b.Brick(0xD3B082, 0xEADCBC), blue = b.Paint(0x2F7FA8), yellow = b.Paint(0xE0B04A), pale = b.Paint(0xEFE6D0), iron = b.Paint(0x2F3A3A), green = b.Paint(0x3F8A6A);
            b.OnGround(GATE_X + 6f, GATE_Z + 2f, 0f, () =>
            {
                float[] piers = { -14f, -5f, 5f, 14f };
                foreach (float x in piers)
                {
                    b.Box(x, -1f, 0f, 3f, 10f, 4.4f, brick);
                    foreach (float face in new[] { -2.3f, 2.3f })
                    {
                        b.Cylinder(x, -0.4f, face * 1.1f, 0.4f, 8.4f, pale, 8, false);
                        b.Box(x, 7.6f, face, 2.2f, 1.1f, 0.24f, blue, -1, 0f, false);
                    }
                }
                foreach (float face in new[] { -2.24f, 2.24f })
                {
                    b.Arch(0f, 4.6f, face, 3.7f, 3.6f, 0.6f, 0.4f, yellow, 0f, 14, false);
                    foreach (float x in new[] { -9.5f, 9.5f })
                        b.Arch(x, 4f, face, 3f, 3f, 0.5f, 0.4f, yellow, 0f, 12, false);
                    for (int i = 0; i < 15; i++)
                        b.Box(-13.8f + i * 1.97f, 9.6f, face * 1.02f, 1.2f, 1.2f, 0.16f, new[] { blue, green, yellow }[i % 3], -1, 0f, false);
                }
                b.Box(0f, 9f, 0f, 31f, 2.4f, 4.4f, brick);
                b.Box(0f, 11.4f, 0f, 32f, 0.6f, 5.2f, pale);
                b.Box(0f, 12f, 0f, 9f, 3.4f, 3.4f, brick);
                b.Gable(0f, 15.4f, 0f, 3.6f, 10f, 2f, pale, brick, 90f);
                foreach (float face in new[] { -1.8f, 1.8f })
                    b.Box(0f, 12.7f, face, 6f, 2f, 0.2f, blue, -1, 0f, false);
                foreach (float x in new[] { -12f, 12f })
                {
                    foreach (float a in new[] { -1.5f, 1.5f })
                        foreach (float c in new[] { -1.5f, 1.5f })
                            b.Box(x + a, 12f, c, 0.6f, 4.4f, 0.6f, brick, -1, 0f, false);
                    b.Box(x, 16.4f, 0f, 4.6f, 0.5f, 4.6f, pale, -1, 0f, false);
                    b.Dome(x, 16.9f, 0f, 2f, 2f, blue, 12, false);
                }
                foreach (float x in new[] { -9.5f, 9.5f })
                    for (int i = 0; i < 7; i++)
                        b.Box(x - 2.4f + i * 0.8f, 0f, 0f, 0.1f, 3.4f, 0.1f, iron, -1, 0f, i % 3 == 0);
            });
            foreach (float x in new[] { -14f, -9.5f, -5f, 5f, 9.5f, 14f })
                b.Reserve(GATE_X + 6f + x, GATE_Z + 2f, 4.4f, 5f);
        }

        // The museum with its one giant arch of brick, like the palace of an old king
        private static void Museum(CityBuilder b)
        {
            int wall = b.Brick(0xB98A5E, 0xCDAA80), dark = b.Paint(0x3A3632), roof = b.Concrete(0xBDB19A);
            b.Landmark(MUSEUM_X, MUSEUM_Z, 180f, 52f, 26f, () =>
            {
                b.Hall(0f, -1f, 4f, 50f, 12f, 16f, b.Windows(0xB98A5E, 0x4A4640), roof);
                foreach (float x in new[] { -1f, 1f })
                {
                    b.Box(x * 9f, -1f, -6.4f, 6f, 18f, 7f, wall);
                    for (int i = 0; i < 3; i++)
                        b.Box(x * (16f + i * 3.6f), -1f, -4.6f, 1.2f, 12f, 1f, wall);
                }
                // The arch is high and round like an egg.
                for (int i = 0; i < 12; i++)
                {
                    float y = 6f + i * 0.84f, t = (i + 0.5f) / 12f, open = 6f * (float)Math.Sqrt(1f - t * t);
                    foreach (float x in new[] { -1f, 1f })
                        b.Box(x * (open + 6.1f) / 2f, y, -6.4f, 6.2f - open, 0.86f, 7f, wall, -1, 0f, i % 3 == 0);
                }
                b.Box(0f, 15.8f, -6.4f, 24f, 1.6f, 7f, wall, roof);
                b.Slab(0f, 0f, -4f, 3.4f, 5f, 0.12f, dark);
                for (int i = 0; i < 3; i++)
                    b.Slab((i - 1) * 3f, 6.6f, -4f, 1.4f, 2.6f, 0.12f, dark);
            });
        }

        /// <summary>
        /// The bridge of nature: bent pipes of steel on two trees of columns, with a second floor under the roof, over the highway
        /// </summary>
        private static void Tabiat(CityBuilder b, int deck)
        {
            const float FROM = 104f, TO = 192f;
            int steel = b.Paint(0xC4CBCE), wood = b.Planks(0xA88A62), dark = b.Paint(0x7A858A), glass = b.Paint(0x9CC4CC);
            b.Bridge(FROM, BRIDGE_Z, TO, BRIDGE_Z, 8f, 1.4f, deck, dark, 1f, false);
            float low = Math.Min(b.Height(FROM, BRIDGE_Z), b.Height(TO, BRIDGE_Z));
            b.At((FROM + TO) / 2f, 0f, BRIDGE_Z, 0f, () =>
            {
                V3 On(float u, float face, bool isTop)
                {
                    float t = u / 44f, wave = CityMath.Cos(t * 180f) * 1.6f;
                    return new V3(u, low + (isTop ? 7.6f + wave : 0.4f - wave * 0.3f), face * (isTop ? 4.4f : 5.2f + 1.4f * (1f - t * t)));
                }
                for (int i = 0; i < 16; i++)
                {
                    float u = -44f + i * 5.5f, next = u + 5.5f;
                    foreach (float face in new[] { -1f, 1f })
                    {
                        b.Beam(On(u, face, true), On(next, face, true), 0.55f, 0.55f, steel, false);
                        b.Beam(On(u, face, false), On(next, face, false), 0.6f, 0.6f, steel, false);
                        b.Beam(On(i % 2 == 0 ? u : next, face, false), On(i % 2 == 0 ? next : u, face, true), 0.36f, 0.36f, steel, false);
                        b.Beam(On(i % 2 == 0 ? u : next, face, true), On(i % 2 == 0 ? next : u, face, false), 0.2f, 0.2f, dark, false);
                    }
                    b.Beam(On(u, -1f, true), On(u, 1f, true), 0.3f, 0.3f, steel, false);
                    if (i > 3 && i < 12)
                    {
                        // The roof is a wooden terrace in the middle.
                        V3 a = On(u, 0f, true), c = On(next, 0f, true);
                        b.Beam(new V3(a.X, a.Y + 0.4f, 0f), new V3(c.X, c.Y + 0.4f, 0f), 8.6f, 0.24f, wood, false);
                        foreach (float face in new[] { -4.2f, 4.2f })
                            b.Beam(new V3(a.X, a.Y + 1.4f, face), new V3(c.X, c.Y + 1.4f, face), 0.08f, 0.9f, glass, false);
                    }
                }
                // The columns spread out like branches.
                foreach (float at in new[] { -19f, 19f })
                    foreach (float face in new[] { -1f, 1f })
                    {
                        float ground = b.Height((FROM + TO) / 2f + at, BRIDGE_Z + face * 2f) - 0.6f;
                        V3 foot = new V3(at, ground, face * 2f), knee = new V3(at, CityMath.Lerp(ground, low, 0.5f), face * 2.6f);
                        b.Beam(foot, knee, 1.1f, 1.1f, steel);
                        foreach (float way in new[] { -6.5f, 0f, 6.5f })
                            b.Beam(knee, On(at + way, face, false), 0.6f, 0.6f, steel, false);
                    }
            });
        }
    }
}

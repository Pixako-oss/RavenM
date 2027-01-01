using System;
using System.Collections.Generic;
using System.Linq;
using RavenM.Cities;

namespace RavenM.Vehicles
{
    /// <summary>
    /// A warship between the destroyer and the battleship, with three turrets of two guns each, and missiles between its funnels.
    /// </summary>
    public static class Cruiser
    {
        private const int HULL = 0x868F95, PLATE = 0x7F888E, HOUSE = 0x9AA4AA, DARK = 0x6B757B, DECK = 0x565F64, LINE = 0xC9CDC9;

        private const float HALF = 60f, BEAM = 7.4f, MAIN = 4.2f, FIRST = 7.1f, SECOND = 9.9f, ROOF = 12.5f, GUNS = 1.2f;
        private const int STEPS = 34;

        /// <summary>
        /// The height of the deck. It rises towards the bow.
        /// </summary>
        private static float DeckY(float z) => MAIN + 2.9f * (float)Math.Pow(CityMath.Clamp((z - 20f) / 40f, 0f, 1f), 1.6);

        private static float Edge(float z) => Width((z + HALF) / (2f * HALF), BEAM, 0.58f, 2.2f);

        private static float Width(float s, float beam, float straight, float round)
        {
            float bow = s <= straight ? 1f : 1f - (float)Math.Pow((s - straight) / (1f - straight), round);
            return beam * Math.Max(0f, bow) * CityMath.Lerp(0.8f, 1f, CityMath.Smooth(0f, 0.3f, s));
        }

        private static V3 Spot(int step, int level)
        {
            float s = step / (float)STEPS, deck = DeckY(-HALF + 2f * HALF * s);
            switch (level)
            {
                case 0: return new V3(Width(s, 0.8f, 0.6f, 2f), -4f + 1.6f * CityMath.Smooth(0.25f, 0f, s), CityMath.Lerp(-56f, 49f, s));
                case 1: return new V3(Width(s, 5.7f, 0.3f, 1.5f), -2.9f + 1.2f * CityMath.Smooth(0.2f, 0f, s), CityMath.Lerp(-57.5f, 50.5f, s));
                case 2: return new V3(Width(s, 6.7f, 0.36f, 1.7f), -0.3f, CityMath.Lerp(-59f, 53f, s));
                case 3: return new V3(Width(s, 6.8f, 0.37f, 1.7f), 0.35f, CityMath.Lerp(-59.2f, 53.6f, s));
                case 4: return new V3(Width(s, 7.2f, 0.47f, 1.9f), deck * 0.62f, CityMath.Lerp(-59.7f, 56.8f, s));
                default: return new V3(Width(s, BEAM, 0.58f, 2.2f), deck, CityMath.Lerp(-HALF, HALF, s));
            }
        }

        public static VehicleModel Build()
        {
            var b = new ModelBuilder("cruiser", "Cruiser");
            b.Hull(STEPS, 5, Spot, (i, level) => level < 2 ? ModelBuilder.RUST : level == 2 ? ModelBuilder.BLACK : level == 4 && i >= 23 && i <= 24 ? ModelBuilder.TEAM : (i * 7 + level * 3) % 5 < 2 ? PLATE : HULL,
                deck: Mark.NONE, solids: 12);
            Deck(b);
            Front(b);
            FrontHouse(b);
            Tower(b);
            Middle(b);
            RearHouse(b);
            b.Model.BoardingHeight = MAIN;
            foreach (float z in new[] { -45f, -14f, 8f, 25f })
                ModelBuilder.Both(s => b.HullLadder(Spot, STEPS, 5, s, z, DeckY(z), ModelBuilder.YELLOW));
            return b.Finish();
        }

        private static void Deck(ModelBuilder b)
        {
            const float PAD = -48f;
            var marks = new List<Mark>();
            marks.AddRange(ModelBuilder.Ring(0f, PAD, 4.8f, 0.3f, LINE, DECK, 24));
            marks.Add(ModelBuilder.Line(-1.3f, PAD - 1.8f, -1.3f, PAD + 1.8f, 0.45f, LINE));
            marks.Add(ModelBuilder.Line(1.3f, PAD - 1.8f, 1.3f, PAD + 1.8f, 0.45f, LINE));
            marks.Add(ModelBuilder.Line(-1.3f, PAD, 1.3f, PAD, 0.45f, LINE));
            marks.Add(ModelBuilder.Line(-5.4f, -58f, 5.4f, -58f, 0.2f, LINE));
            marks.Add(ModelBuilder.Line(0f, -57.9f, 0f, PAD - 4.9f, 0.2f, LINE));
            b.ShipDeck(Spot, STEPS, 5, DECK, 18f, marks);
            ModelBuilder.Both(s =>
            {
                V3 At(float z) => new V3(s * (Edge(z) - 0.12f), DeckY(z), z);
                b.Rail(HOUSE, new[] { -59.7f, -54f, -47f, -40f, -33f, -26f, -18f, -10f, -2f, 6f, 13f, 20f, 27f, 33f, 39f, 44f, 48.5f, 52.5f, 55.5f, 57.5f }.Select(At).ToArray());
                foreach (float z in new[] { -55f, -36f, 24f, 47f })
                    b.Bollards(s * (Edge(z) - 0.75f), DeckY(z), z);
            });
            b.Rail(HOUSE, new V3(-5.8f, MAIN, -59.75f), new V3(-3.1f, MAIN, -59.75f));
            b.Rail(HOUSE, new V3(-1.2f, MAIN, -59.75f), new V3(5.8f, MAIN, -59.75f));
            // A step at the back to climb on board from a boat or the water
            b.Block(0f, 0.25f, -60.1f, 7f, 0.14f, 1.8f, DARK, solid: true);
            b.Stairs(1.9f, 0.39f, -60.8f, 1.1f, MAIN - 0.39f + 0.02f, 4f, DARK, HOUSE, -90f, false);
            b.Bar(0f, MAIN, -59.5f, 0f, MAIN + 3.4f, -60f, 0.08f, HOUSE);
            b.Block(0f, MAIN + 2.2f, -60.9f, 0.02f, 1.05f, 1.8f, ModelBuilder.TEAM);
            b.HullNumber("52", Spot, STEPS, 4, 5, 41f, 4.4f, 2f);
        }

        private static void Front(ModelBuilder b)
        {
            b.Winch(-1.3f, DeckY(50f), 50f);
            b.Winch(1.3f, DeckY(50f), 50f);
            b.Detail(() => ModelBuilder.Both(s =>
            {
                b.Bar(s * 1.3f, DeckY(50.4f) + 0.1f, 50.4f, s * 1.1f, DeckY(53.5f) + 0.06f, 53.5f, 0.14f, ModelBuilder.BLACK);
                b.Anchor(s, z => b.HullSpot(Spot, STEPS, 4, 5, s, z, 5f), 51.5f, 1.2f);
            }));
            b.Bar(0f, DeckY(58.5f), 58.5f, 0f, DeckY(58.5f) + 2.4f, 58.6f, 0.07f, HOUSE);
            // Something against the waves, in front of the guns
            ModelBuilder.Both(s => b.Bar(new V3(0f, DeckY(48f) + 0.35f, 48.3f), new V3(s * 3.4f, DeckY(46f) + 0.35f, 46.4f), 0.07f, 0.8f, HULL));

            float first = DeckY(39f);
            b.Round(0f, first - 0.4f, 39f, 16, DARK, (2.5f, 0f), (2.5f, 0.65f));
            b.GunHouse("gun_front", 0f, first + 0.25f, 39f, 0f, 2, GUNS, HOUSE, DARK);
            float second = DeckY(28f);
            b.Round(0f, second - 0.3f, 28f, 16, HOUSE, (2.7f, 0f), (2.5f, 2.6f), (2.5f, 2.75f));
            b.Solid(0f, second, 28f, 4.4f, 2.4f, 4.4f);
            b.GunHouse("gun_high", 0f, second + 2.45f, 28f, 0f, 2, GUNS, HOUSE, DARK);
        }

        private static IEnumerable<Mark> PortHoles(float from, float to, float y, int count)
        {
            for (int i = 0; i < count; i++)
            {
                float x = CityMath.Lerp(from, to, i / (count - 1f));
                yield return ModelBuilder.Disc(x, y, 0.24f, DARK, 10);
                yield return ModelBuilder.Disc(x, y, 0.17f, ModelBuilder.GLASS, 10);
            }
        }

        private static void FrontHouse(ModelBuilder b)
        {
            // The lower floor, from z = -8 to 21
            b.Block(0f, MAIN - 0.2f, 6.5f, 10.8f, FIRST - MAIN + 0.2f, 29f, HOUSE, 10.4f, 28f, -0.4f, DECK, true, marks: side =>
                side == BlockSide.Front ? PortHoles(-3.6f, 3.6f, 1.9f, 5)
                : side == BlockSide.Right || side == BlockSide.Left ? PortHoles(-11f, 11f, 1.9f, 11) : null);
            ModelBuilder.Both(s => b.Door(s * 3.8f, MAIN, -8f, DARK));
            b.Stairs(-1.8f, MAIN, -11.9f, 1.3f, FIRST - MAIN + 0.02f, 4f, DARK, HOUSE);
            b.Rail(HOUSE, new V3(5.05f, FIRST, 20f), new V3(5.05f, FIRST, -7.6f), new V3(-1.05f, FIRST, -7.6f));
            b.Rail(HOUSE, new V3(-2.55f, FIRST, -7.6f), new V3(-5.05f, FIRST, -7.6f), new V3(-5.05f, FIRST, 20f), new V3(5.05f, FIRST, 20f));
            // The next one, from z = 4 to 18.5
            b.Block(0f, FIRST, 11.25f, 7.6f, SECOND - FIRST, 14.5f, HOUSE, 7.6f, 14f, -0.25f, DECK, true, marks: side =>
                side == BlockSide.Front ? PortHoles(-2.5f, 2.5f, 1.7f, 4) : side == BlockSide.Right || side == BlockSide.Left ? PortHoles(-5f, 5f, 1.7f, 6) : null);
            b.Door(0f, FIRST, 4f, DARK);
            b.Stairs(2.6f, FIRST, 0.2f, 1.2f, SECOND - FIRST + 0.02f, 3.8f, DARK, HOUSE);
            b.Rail(HOUSE, new V3(3.7f, SECOND, 8.8f), new V3(3.7f, SECOND, 4.1f), new V3(3.3f, SECOND, 4.1f));
            b.Rail(HOUSE, new V3(1.9f, SECOND, 4.1f), new V3(-3.7f, SECOND, 4.1f), new V3(-3.7f, SECOND, 8.8f));
            b.Bridge(SECOND, 3.5f, 9.3f, 17.4f, ROOF - SECOND, 6f, HOUSE, DARK, DECK);
            b.Seat(ModelSeatKind.Passenger, 5f, SECOND, 11f, 60f);
            b.Seat(ModelSeatKind.Passenger, -5f, SECOND, 11f, -60f);
            ModelBuilder.Both(s =>
            {
                b.MachineGun(s > 0f ? "gun_right" : "gun_left", s * 4.75f, FIRST, 2f, s * 90f, HULL);
                b.AutoCannon(s > 0f ? "cannon_right" : "cannon_left", s * 4.05f, FIRST, -5.4f, s * 90f, HOUSE, 0.9f);
                b.Detail(() =>
                {
                    b.Block(s * 5.45f, MAIN + 0.5f, 3f, 0.3f, 0.9f, 0.7f, 0xA8382E);
                    b.Block(s * 5.45f, MAIN + 0.4f, 12f, 0.3f, 1.1f, 1.4f, DARK);
                });
                b.Rafts(s * 4.5f, FIRST, 15f, 2, 0f);
            });
        }

        private static void Tower(ModelBuilder b)
        {
            // A house with flat radars on its slanted walls
            const float Y = ROOF + 0.2f, Z = 13f;
            b.Block(0f, Y, Z, 5.4f, 4.2f, 5.4f, HOUSE, 3f, 3f, -0.5f, DARK, true, marks: side =>
                side == BlockSide.Top || side == BlockSide.Bottom ? null : new[] { ModelBuilder.Rect(0f, 2f, 2.3f, 2.3f, DARK), ModelBuilder.Rect(0f, 2f, 2f, 2f, 0xB9BFBD) });
            b.Rangefinder(0f, Y + 4.2f, Z - 0.5f, 5f, HOUSE, DARK);
            ModelBuilder.Both(s =>
            {
                b.Round(s * 2.9f, Y, Z + 3.1f, 8, HOUSE, (0.3f, 0f), (0.25f, 0.5f));
                b.Round(s * 2.9f, Y + 0.5f, Z + 3.1f, 12, ModelBuilder.WHITE, (0.35f, 0f), (0.55f, 0.25f), (0.58f, 0.55f), (0.45f, 0.9f), (0.2f, 1.08f));
            });
            b.Mast(0f, SECOND, 6.6f, 17f, 1.15f, HOUSE);
            b.Block(0f, SECOND + 9.2f, 7.3f, 1.3f, 0.12f, 1.8f, DARK);
            b.Radar("radar", 0f, SECOND + 9.3f, 7.6f, 3.4f, 1.1f, HOUSE);
            b.Funnel(0f, FIRST, -3.6f, 3.4f, 7.6f, 5f, HOUSE);
        }

        private static void Middle(ModelBuilder b)
        {
            // Two launchers with four missiles each, one to each side
            foreach (float s in new[] { 1f, -1f })
            {
                float z = s > 0f ? -14.3f : -17.3f;
                b.Block(0f, MAIN, z, 3.4f, 0.7f, 2.3f, DARK, 2.6f, 1.9f, solid: true);
                b.At(0f, MAIN + 1.25f, z, () =>
                {
                    foreach (float across in new[] { -0.5f, 0.5f })
                    {
                        foreach (float high in new[] { 0f, 0.95f })
                        {
                            b.Barrel(across, high, -2.3f, 10, HOUSE, (0.43f, 0f), (0.43f, 4.6f));
                            b.Barrel(across, high, 2.3f, 10, HULL, (0.47f, 0f), (0.47f, 0.18f), (0.3f, 0.22f));
                            b.Barrel(across, high, -2.45f, 10, ModelBuilder.BLACK, (0.33f, 0f), (0.38f, 0.16f));
                        }
                    }
                    foreach (float along in new[] { -1.5f, 1.3f })
                        b.Block(0f, -0.6f, along, 2.1f, 2.1f, 0.16f, DARK);
                    b.Solid(0f, -0.5f, 0f, 2f, 2f, 4.6f);
                }, s * 90f, 14f);
            }
        }

        private static void RearHouse(ModelBuilder b)
        {
            // From z = -38 to -20
            const float ROOF = 7f;
            b.Block(0f, MAIN - 0.2f, -29f, 9.6f, ROOF - MAIN + 0.2f, 18f, HOUSE, 9.2f, 17.4f, 0f, DECK, true, marks: side =>
                side == BlockSide.Right || side == BlockSide.Left ? PortHoles(-7.5f, 0f, 1.9f, 4).Concat(ModelBuilder.Row(3f, 7f, 1.6f, 2, 1.7f, 1f, DARK)).Concat(ModelBuilder.Row(3f, 7f, 1.35f, 2, 1.5f, 0.08f, HOUSE)).Concat(ModelBuilder.Row(3f, 7f, 1.75f, 2, 1.5f, 0.08f, HOUSE))
                : side == BlockSide.Back ? new[] { ModelBuilder.Rect(-1f, 1.55f, 4.4f, 2.6f, DARK), ModelBuilder.Rect(-1f, 1.5f, 4f, 2.4f, 0xB2B8B8) }.Concat(Enumerable.Range(0, 4).Select(i => ModelBuilder.Rect(-1f, 0.55f + i * 0.55f, 4f, 0.06f, DARK))) : null);
            b.Door(2.5f, MAIN, -20f, DARK, 180f);
            b.Stairs(3.4f, MAIN, -41.7f, 1.2f, ROOF - MAIN + 0.02f, 3.8f, DARK, HOUSE);
            b.Rail(HOUSE, new V3(4.1f, ROOF, -37.6f), new V3(4.5f, ROOF, -37.6f), new V3(4.5f, ROOF, -20.4f), new V3(-4.5f, ROOF, -20.4f), new V3(-4.5f, ROOF, -37.6f), new V3(2.7f, ROOF, -37.6f));
            b.Funnel(0f, ROOF, -23.2f, 3f, 6.4f, 4f, HOUSE);
            b.Block(0f, ROOF, -27.6f, 2.4f, 2.3f, 2f, HOUSE, 1.8f, 1.5f, solid: true);
            b.Rangefinder(0f, ROOF + 2.3f, -27.6f, 3.4f, HOUSE, DARK);
            b.Round(0f, ROOF, -33.4f, 14, DARK, (2.2f, 0f), (2.2f, 0.4f));
            b.GunHouse("gun_back", 0f, ROOF + 0.4f, -33.4f, 180f, 2, GUNS * 0.95f, HOUSE, DARK);
            ModelBuilder.Both(s =>
            {
                b.AutoCannon(s > 0f ? "cannon_back_right" : "cannon_back_left", s * 3.5f, ROOF, -27.2f, s * 90f, HOUSE, 0.85f);
                b.MachineGun(s > 0f ? "gun_back_right" : "gun_back_left", s * 5.3f, MAIN, -43f, s * 115f, HULL);
                b.Seat(ModelSeatKind.Passenger, s * 3.2f, MAIN, -45f, 180f);
                b.ShipBoat(s * 5.2f, MAIN, -15.8f, 0.8f);
                b.Rafts(s * 3.9f, ROOF, -22f, 1, 0f);
            });
        }
    }
}

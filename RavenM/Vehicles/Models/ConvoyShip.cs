using System;
using System.Collections.Generic;
using System.Linq;
using RavenM.Cities;

namespace RavenM.Vehicles
{
    /// <summary>
    /// A cargo ship that brings supplies and troops over the sea. It only has a few light guns against boats.
    /// </summary>
    public static class ConvoyShip
    {
        private const int HULL = 0x4D585E, PLATE = 0x475157, HOUSE = 0xB4B8B0, DARK = 0x5B656A, DECK = 0x6A4A40, LINE = 0xC9CDC9, CRANE = 0xB08A3A;
        private const int OLIVE = 0x5C6444, TAN = 0x978461, BLUE = 0x4F6876, BROWN = 0x7C4838, WOOD = 0x8C6D47, CANVAS = 0x66684E;
        private static readonly int[] BOXES = { OLIVE, TAN, BLUE, OLIVE, BROWN, ModelBuilder.TEAM, OLIVE, BLUE, TAN };

        private const float HALF = 38f, BEAM = 6f, MAIN = 3.2f, FIRST = 6f, SECOND = 8.8f, ROOF = 11.5f, HATCH = MAIN + 0.9f;
        private const int STEPS = 26;

        private static float DeckY(float z) => MAIN + 2.4f * CityMath.Smooth(25.5f, 31f, z) + 0.5f * CityMath.Smooth(31f, 38f, z);

        private static float Edge(float z) => Width((z + HALF) / (2f * HALF), BEAM, 0.7f, 2.4f);

        /// <summary>
        /// Almost like a box, so that much fits in. Only the bow is round.
        /// </summary>
        private static float Width(float s, float beam, float straight, float round)
        {
            float bow = s <= straight ? 1f : 1f - (float)Math.Pow((s - straight) / (1f - straight), round);
            return beam * Math.Max(0f, bow) * CityMath.Lerp(0.8f, 1f, CityMath.Smooth(0f, 0.14f, s));
        }

        private static V3 Spot(int step, int level)
        {
            float s = step / (float)STEPS, deck = DeckY(-HALF + 2f * HALF * s), lift = CityMath.Smooth(0.16f, 0f, s);
            switch (level)
            {
                case 0: return new V3(Width(s, 3.6f, 0.62f, 2f) * (1f - 0.75f * lift), -3.2f + 1.5f * lift, CityMath.Lerp(-35.5f, 33.5f, s));
                case 1: return new V3(Width(s, 5.4f, 0.6f, 2f) * (1f - 0.35f * lift), -2.5f + 1.5f * lift, CityMath.Lerp(-36.3f, 34.5f, s));
                case 2: return new V3(Width(s, 5.9f, 0.64f, 2.1f), 0f, CityMath.Lerp(-37.4f, 35.4f, s));
                case 3: return new V3(Width(s, 5.95f, 0.64f, 2.1f), 0.5f, CityMath.Lerp(-37.5f, 35.7f, s));
                case 4: return new V3(Width(s, BEAM, 0.67f, 2.2f), deck * 0.72f, CityMath.Lerp(-37.9f, 36.9f, s));
                default: return new V3(Width(s, BEAM, 0.7f, 2.4f), deck, CityMath.Lerp(-HALF, HALF, s));
            }
        }

        public static VehicleModel Build()
        {
            var b = new ModelBuilder("convoy_ship", "Convoy ship");
            b.Hull(STEPS, 5, Spot, (i, level) => level < 2 ? ModelBuilder.RUST : level == 2 ? ModelBuilder.BLACK : level == 4 && i >= 17 && i <= 18 ? ModelBuilder.TEAM : (i * 5 + level * 3) % 7 < 2 ? PLATE : HULL,
                deck: Mark.NONE, solids: 9);
            Deck(b);
            Bow(b);
            Hatches(b);
            Cargo(b);
            Crane(b, 12f);
            Crane(b, -2.5f);
            House(b);
            Bridge(b);
            Stern(b);
            ModelBuilder.Both(s =>
            {
                // Troops stand between the cargo and the side of the ship.
                foreach (float z in new[] { 0.6f, 3f, 5.4f, 7.8f })
                    b.Seat(ModelSeatKind.Passenger, s * 4.95f, MAIN, z, s * 90f);
            });
            b.Model.BoardingHeight = MAIN;
            foreach (float z in new[] { -25f, -7f, 11f })
                ModelBuilder.Both(s => b.HullLadder(Spot, STEPS, 5, s, z, DeckY(z), ModelBuilder.YELLOW));
            return b.Finish();
        }

        private static void Deck(ModelBuilder b)
        {
            for (int i = 0; i < STEPS; i++)
            {
                V3 a = Spot(i, 5), c = Spot(i + 1, 5), along = c - a;
                along.X = 0f;
                float length = along.Length;
                b.Sheet(DECK, new V3(0f, -99f, a.Z), new V3(0f, a.Y, a.Z), new V3(1f, 0f, 0f), along.Normalized, new[] { new V2(-a.X, 0f), new V2(a.X, 0f), new V2(c.X, length), new V2(-c.X, length) });
            }
            ModelBuilder.Both(s =>
            {
                b.Rail(HOUSE, new[] { -37.6f, -33f, -28f, -22f, -16f, -10f, -4f, 2f, 8f, 14f, 20f, 25f, 28f, 31f, 33.5f, 35.5f, 37f }.Select(z => new V3(s * (Edge(z) - 0.12f), DeckY(z), z)).ToArray());
                foreach (float z in new[] { -30.5f, -14.4f, 11.9f, 27.5f })
                    b.Bollards(s * (Edge(z) - 0.55f), DeckY(z), z);
            });
            b.Rail(HOUSE, new V3(-4.5f, MAIN, -37.75f), new V3(-3.3f, MAIN, -37.75f));
            b.Rail(HOUSE, new V3(-1.5f, MAIN, -37.75f), new V3(4.5f, MAIN, -37.75f));
            // A step to climb on board from a boat or the water
            b.Block(0f, 0.25f, -38.1f, 5f, 0.14f, 1.6f, DARK, solid: true);
            b.Stairs(1.6f, 0.39f, -38.75f, 1f, MAIN - 0.39f + 0.02f, 3.3f, DARK, HOUSE, -90f, false);
        }

        private static void Bow(ModelBuilder b)
        {
            b.Winch(0f, DeckY(32.4f), 32.4f);
            b.Detail(() => ModelBuilder.Both(s =>
            {
                b.Bar(s * 0.4f, DeckY(32.6f) + 0.1f, 32.6f, s * 1.3f, DeckY(34.6f) + 0.06f, 34.6f, 0.12f, ModelBuilder.BLACK);
                b.Anchor(s, z => b.HullSpot(Spot, STEPS, 4, 5, s, z, 4.7f), 32f, 1f);
            }));
            float foot = DeckY(29.5f);
            b.Round(0f, foot - 0.1f, 29.5f, 8, HOUSE, (0.22f, 0f), (0.12f, 6.6f));
            b.Bar(-0.9f, foot + 5f, 29.5f, 0.9f, foot + 5f, 29.5f, 0.1f, HOUSE);
            b.Detail(() => ModelBuilder.Both(s => b.Round(s * 0.8f, foot + 5.05f, 29.5f, 8, ModelBuilder.WHITE, (0.12f, 0f), (0.14f, 0.25f))));
            b.Block(0f, MAIN, 26.6f, 2.6f, 2.2f, 1.6f, HOUSE, solid: true);
            b.Door(0f, MAIN, 25.8f, DARK);
            ModelBuilder.Both(s => b.Vent(s * 2.2f, DeckY(29.5f), 29.8f, HOUSE));
        }

        #region Cargo

        private static readonly (float From, float To)[] holds = { (13.6f, 24.6f), (-1f, 10.4f), (-14.6f, -4f) };

        private static void Hatches(ModelBuilder b)
        {
            foreach (var (from, to) in holds)
            {
                float middle = (from + to) / 2f, length = to - from;
                b.Block(0f, MAIN - 0.1f, middle, 8.4f, HATCH - MAIN + 0.1f, length, DARK, 8.2f, length - 0.2f, 0f, 0x626C70, true, marks: side =>
                    side == BlockSide.Top ? Enumerable.Range(1, 4).Select(i => ModelBuilder.Rect(0f, length * (i / 5f - 0.5f), 8f, 0.1f, DARK))
                    : side == BlockSide.Left || side == BlockSide.Right ? ModelBuilder.Row(-length / 2f + 0.8f, length / 2f - 0.8f, 0.55f, 6, 0.12f, 0.75f, PLATE) : null);
            }
        }

        private static void Box(ModelBuilder b, float x, float y, float z, int color)
        {
            // Ribs on the long sides, and doors with bars at one end
            b.Block(x, y, z, 2.42f, 2.55f, 6f, color, solid: true, marks: side =>
            {
                switch (side)
                {
                    case BlockSide.Left:
                    case BlockSide.Right:
                        return ModelBuilder.Row(-2.6f, 2.6f, 1.28f, 12, 0.13f, 2.1f, ModelBuilder.BLACK);
                    case BlockSide.Back:
                    case BlockSide.Front:
                        return ModelBuilder.Row(-0.85f, 0.85f, 1.28f, 4, 0.06f, 2.3f, LINE).Concat(new[] { ModelBuilder.Rect(0f, 1.28f, 0.05f, 2.4f, ModelBuilder.BLACK) });
                    case BlockSide.Top:
                        return ModelBuilder.Row(-0.9f, 0.9f, 0f, 2, 0.08f, 5.7f, ModelBuilder.BLACK);
                    default:
                        return null;
                }
            });
        }

        private static void Crate(ModelBuilder b, float x, float y, float z, float size, float height, int color)
        {
            b.Block(x, y, z, size, height, size, color, solid: true, marks: side => side == BlockSide.Top || side == BlockSide.Bottom ? null : new[]
            {
                ModelBuilder.Rect(0f, 0.08f, size, 0.1f, ModelBuilder.BLACK), ModelBuilder.Rect(0f, height - 0.1f, size, 0.08f, DARK),
                ModelBuilder.Line(-size * 0.45f, 0.15f, size * 0.45f, height - 0.15f, 0.09f, DARK),
            });
        }

        private static void Cargo(ModelBuilder b)
        {
            int next = 0;
            // Containers in the first and the last hold. Some places on top are empty.
            void Stack(float z, params int[] heights)
            {
                for (int i = 0; i < heights.Length; i++)
                {
                    for (int level = 0; level < heights[i]; level++)
                        Box(b, (i - 1) * 2.55f, HATCH + level * 2.58f, z, BOXES[next++ % BOXES.Length]);
                }
            }
            Stack(21.4f, 1, 2, 1);
            b.At(0f, 0f, 0f, () =>
            {
                // Fuel for the troops
                foreach (float x in new[] { -2.9f, 0f, 2.9f })
                {
                    b.Barrel(x, HATCH + 1.1f, 14f, 14, x == 0f ? HOUSE : OLIVE, (0.5f, 0f), (1f, 0.25f), (1f, 3.35f), (0.5f, 3.6f));
                    b.Block(x, HATCH, 14.9f, 1.7f, 0.5f, 0.25f, DARK);
                    b.Block(x, HATCH, 16.7f, 1.7f, 0.5f, 0.25f, DARK);
                    b.Solid(x, HATCH, 15.8f, 1.6f, 2f, 3.5f);
                    b.Detail(() => b.Round(x, HATCH + 2.05f, 15.8f, 8, DARK, (0.3f, 0f), (0.3f, 0.2f)));
                }
            });
            Stack(-11.3f, 2, 1, 2);
            // Crates next to the last containers
            Crate(b, -2.7f, HATCH, -6f, 1.9f, 1.7f, WOOD);
            Crate(b, 2.5f, HATCH, -5.7f, 2.2f, 1.5f, WOOD);
            Crate(b, 2.4f, HATCH + 1.5f, -5.8f, 1.4f, 1.1f, OLIVE);
            Crate(b, 0f, HATCH, -5.9f, 1.6f, 1.2f, OLIVE);

            // Two trucks under canvas, and supplies next to them
            foreach (float x in new[] { -2.3f, 2.3f })
            {
                b.Block(x, HATCH + 0.35f, 8.2f, 2.3f, 1f, 2f, OLIVE, 2.2f, 1.3f, -0.25f, solid: true);
                b.Block(x, HATCH + 1.35f, 7.9f, 2.1f, 0.85f, 1.3f, OLIVE, 1.9f, 1.1f, -0.05f, marks: side =>
                    side == BlockSide.Bottom || side == BlockSide.Top ? null : new[] { ModelBuilder.Rect(0f, 0.42f, side == BlockSide.Front || side == BlockSide.Back ? 1.7f : 0.8f, 0.5f, ModelBuilder.GLASS) });
                b.Block(x, HATCH + 0.5f, 4.9f, 2.35f, 0.7f, 4.3f, OLIVE, solid: true);
                b.Block(x, HATCH + 1.2f, 4.9f, 2.35f, 0.95f, 4.3f, CANVAS, hasBottom: false, solid: true);
                b.Block(x, HATCH + 2.15f, 4.9f, 2.35f, 0.45f, 4.3f, CANVAS, 1.5f, 4.3f, hasBottom: false);
                foreach (float wheel in new[] { 8.1f, 5f, 3.7f })
                {
                    foreach (float side in new[] { -1f, 1f })
                        b.Axle(x + side * 1f - 0.16f, HATCH + 0.48f, wheel, 10, ModelBuilder.BLACK, (0.48f, 0f), (0.48f, 0.32f));
                }
            }
            b.Block(-2f, HATCH, 0.7f, 3.4f, 1.1f, 2.4f, CANVAS, 2.9f, 1.9f, solid: true);
            b.Detail(() =>
            {
                foreach (float z in new[] { 0.1f, 1.3f })
                    b.Bar(-3.72f, HATCH, z, -3.45f, HATCH + 1.12f, z, 0.05f, TAN, false);
                for (int i = 0; i < 8; i++)
                    b.Round(1.3f + i % 4 * 0.68f, HATCH, 0.3f + i / 4 * 0.7f, 10, i % 3 == 0 ? ModelBuilder.TEAM : OLIVE, (0.3f, 0f), (0.3f, 0.3f), (0.32f, 0.31f), (0.32f, 0.35f), (0.3f, 0.36f), (0.3f, 0.9f));
            });
            b.Solid(2.3f, HATCH, 0.65f, 2.8f, 0.9f, 1.5f);
        }

        private static void Crane(ModelBuilder b, float z)
        {
            const float TOP = 14.2f;
            b.Block(0f, MAIN, z, 6.6f, 1.1f, 1.3f, HOUSE, solid: true);
            ModelBuilder.Both(s =>
            {
                b.Round(s * 2.7f, MAIN + 1.1f, z, 10, CRANE, (0.34f, 0f), (0.24f, TOP - MAIN - 1.1f));
                b.Solid(s * 2.7f, MAIN + 1.1f, z, 0.6f, 4f, 0.6f);
                // One arm to each side of the ship, over the cargo
                float ahead = s * 9.4f;
                V3 foot = new V3(s * 2.7f, MAIN + 1.7f, z + s * 0.35f), end = new V3(s * 2.2f, TOP - 1.5f, z + ahead), top = new V3(s * 2.7f, TOP - 0.2f, z);
                b.Bar(foot, end, 0.2f, 0.26f, CRANE);
                b.Detail(() =>
                {
                    b.Bar(top, end, 0.045f, 0.045f, ModelBuilder.BLACK, false);
                    b.Bar(end, end - new V3(0f, 2.2f, 0f), 0.04f, 0.04f, ModelBuilder.BLACK, false);
                    b.Block(end.X, end.Y - 2.6f, end.Z, 0.28f, 0.42f, 0.2f, ModelBuilder.YELLOW);
                    b.Axle(s * 1.3f - 0.5f, MAIN + 1.45f, z, 10, ModelBuilder.GUN, (0.34f, 0f), (0.34f, 0.08f), (0.2f, 0.09f), (0.2f, 0.9f), (0.34f, 0.91f), (0.34f, 1f));
                });
            });
            b.Bar(-2.7f, TOP - 0.9f, z, 2.7f, TOP - 0.9f, z, 0.3f, CRANE);
            b.Bar(-2.7f, TOP - 3.4f, z, 2.7f, TOP - 3.4f, z, 0.18f, CRANE);
        }

        #endregion

        #region House

        private static IEnumerable<Mark> Windows(float from, float to, float y, int count) =>
            ModelBuilder.Row(from, to, y, count, 0.72f, 0.72f, DARK).Concat(ModelBuilder.Row(from, to, y, count, 0.58f, 0.58f, ModelBuilder.GLASS));

        private static void House(ModelBuilder b)
        {
            // Two floors. The upper one is shorter, so that the stairs have room behind it.
            b.Block(0f, MAIN - 0.2f, -22.7f, 9f, FIRST - MAIN + 0.2f, 13f, HOUSE, top: DECK, solid: true, marks: side =>
                side == BlockSide.Front ? Windows(-3.2f, 3.2f, 1.9f, 5)
                : side == BlockSide.Left || side == BlockSide.Right ? Windows(-4.6f, 4.6f, 1.9f, 6) : null);
            b.Door(-1.2f, MAIN, -29.25f, DARK);
            b.Block(0f, FIRST, -20.6f, 9f, SECOND - FIRST, 8.8f, HOUSE, top: DECK, solid: true, marks: side =>
                side == BlockSide.Front ? Windows(-3.2f, 3.2f, 1.6f, 5).Concat(new[] { ModelBuilder.Rect(0f, 0.45f, 9f, 0.5f, ModelBuilder.TEAM) })
                : side == BlockSide.Left || side == BlockSide.Right ? Windows(-3f, 3f, 1.6f, 4).Concat(new[] { ModelBuilder.Rect(0f, 0.45f, 8.8f, 0.5f, ModelBuilder.TEAM) }) : null);
            b.Door(-0.9f, FIRST, -25.05f, DARK);
            b.Stairs(2.9f, MAIN, -33.1f, 1.2f, FIRST - MAIN + 0.02f, 3.9f, DARK, HOUSE);
            b.Stairs(-3.4f, FIRST, -28.9f, 1.2f, SECOND - FIRST + 0.02f, 3.9f, DARK, HOUSE);
            b.Rail(HOUSE, new V3(2.2f, FIRST, -29.1f), new V3(-4.4f, FIRST, -29.1f), new V3(-4.4f, FIRST, -25f));
            b.Rail(HOUSE, new V3(3.6f, FIRST, -29.1f), new V3(4.4f, FIRST, -29.1f), new V3(4.4f, FIRST, -25f));

            // The funnel, with a band in the color of the team
            const float X = 1.3f, Z = -27.1f;
            b.Block(X, FIRST, Z, 2.5f, 3.6f, 2.8f, HOUSE, 2.3f, 2.5f, -0.1f, solid: true);
            b.Block(X, FIRST + 3.6f, Z - 0.1f, 2.3f, 1f, 2.5f, ModelBuilder.TEAM, 2.25f, 2.4f, -0.04f, hasBottom: false, solid: true);
            b.Block(X, FIRST + 4.6f, Z - 0.14f, 2.25f, 0.8f, 2.4f, ModelBuilder.BLACK, 2.1f, 2.2f, -0.06f, hasBottom: false);
            ModelBuilder.Both(s => b.Round(X + s * 0.5f, FIRST + 5.4f, Z - 0.2f, 8, ModelBuilder.GUN, (0.34f, 0f), (0.34f, 0.6f), (0.26f, 0.6f), (0.26f, 0.25f)));

            // An orange lifeboat on each side
            ModelBuilder.Both(s =>
            {
                float x = s * 5.25f, y = 6.1f, z = -20.4f;
                b.Block(x, y, z, 0.5f, 0.6f, 4f, 0xC9552E, 1.3f, 5f);
                b.Block(x, y + 0.6f, z, 1.3f, 0.65f, 5f, 0xC9552E, 0.7f, 3.4f, hasBottom: false);
                b.Block(x, y + 1.2f, z - 1f, 0.6f, 0.35f, 0.9f, HOUSE);
                foreach (float along in new[] { -1.8f, 1.8f })
                {
                    b.Bar(s * 4.4f, 6.3f, z + along, s * 4.7f, 8.1f, z + along, 0.16f, DARK);
                    b.Bar(s * 4.7f, 8.1f, z + along, x, 8.2f, z + along, 0.16f, DARK);
                    b.Bar(x, 8.2f, z + along, x, y + 1f, z + along, 0.05f, ModelBuilder.BLACK);
                }
            });
        }

        private static void Bridge(ModelBuilder b)
        {
            const float FRONT = -16.5f, REAR = -22f, W = 3.3f, TALL = ROOF - SECOND;
            var windows = Enumerable.Range(0, 5).Select(i => (0.8f + i * 1.25f, 1.07f, 1.05f, 2.05f)).ToArray();
            b.Wall(-W, FRONT, W, FRONT, SECOND, TALL, 0.14f, HOUSE, windows);
            ModelBuilder.Both(s => b.Wall(s * W, REAR, s * W, FRONT, SECOND, TALL, 0.14f, HOUSE, (0.9f, 0.95f, 0.05f, 2.05f), (2.5f, 1f, 1.05f, 2.05f), (3.7f, 1f, 1.05f, 2.05f), (4.8f, 0.9f, 1.05f, 2.05f)));
            b.Wall(-W, REAR, W, REAR, SECOND, TALL, 0.14f, HOUSE, (1.2f, 0.95f, 0.05f, 2.05f), (4.3f, 1.8f, 1.2f, 2f));
            b.Block(0f, ROOF, (FRONT + REAR) / 2f, 2f * W + 0.6f, 0.18f, FRONT - REAR + 0.7f, HOUSE, top: DARK, solid: true);
            // Inside
            b.Block(0f, SECOND, FRONT - 0.95f, 5f, 1f, 0.7f, DARK, 5f, 0.5f, 0.1f, 0x3F474B, true, marks: side => side == BlockSide.Top ? ModelBuilder.Row(-2.1f, 2.1f, 0f, 5, 0.55f, 0.3f, 0x4E8F9C) : null);
            b.Block(2.1f, SECOND, REAR + 1.1f, 1.3f, 0.9f, 1.2f, DARK, top: 0xC7C9B8, solid: true);
            b.Seat(ModelSeatKind.Driver, 0f, SECOND, FRONT - 1.8f);

            ModelBuilder.Both(s =>
            {
                // A wing on each side with a machine gun
                b.Block(s * 5.2f, SECOND - 0.16f, -22.6f, 1.5f, 0.16f, 3.6f, DECK, solid: true);
                b.Bar(s * 4.5f, SECOND - 1.5f, -22.6f, s * 5.8f, SECOND - 0.1f, -22.6f, 0.14f, HOUSE);
                b.MachineGun(s > 0f ? "gun_right" : "gun_left", s * 5.35f, SECOND, -23.1f, s * 90f, HULL);
                b.Rail(HOUSE, new V3(s * 3.5f, SECOND, FRONT + 0.1f), new V3(s * 4.4f, SECOND, FRONT + 0.1f), new V3(s * 4.4f, SECOND, -20.8f), new V3(s * 5.9f, SECOND, -20.8f), new V3(s * 5.9f, SECOND, -22f));
                b.Rail(HOUSE, new V3(s * 5.9f, SECOND, -24.3f), new V3(s * 4.4f, SECOND, -24.4f), new V3(s * 4.4f, SECOND, -24.95f));
            });
            b.Rail(HOUSE, new V3(4.4f, SECOND, -24.95f), new V3(-2.7f, SECOND, -24.95f));

            // The mast with the radar
            const float Y = ROOF + 0.18f, Z = -20.2f;
            b.Round(0f, Y, Z, 8, HOUSE, (0.28f, 0f), (0.14f, 5.4f));
            b.Bar(-1.7f, Y + 4f, Z, 1.7f, Y + 4f, Z, 0.1f, HOUSE);
            b.Block(0f, Y + 1.9f, Z + 0.45f, 0.7f, 0.1f, 1f, DARK);
            b.Radar("radar", 0f, Y + 2f, Z + 0.6f, 2f, 0.55f, HOUSE);
            b.Block(0f, Y + 4.4f, Z - 0.75f, 0.02f, 0.8f, 1.3f, ModelBuilder.TEAM);
            b.Detail(() => ModelBuilder.Both(s =>
            {
                b.Bar(s * 1.6f, Y + 4f, Z, s * 1.6f, Y + 5.2f, Z, 0.04f, ModelBuilder.BLACK);
                b.Bar(s * 1.5f, Y + 4f, Z, s * 3.1f, Y, Z - 1f, 0.02f, ModelBuilder.BLACK, false);
                b.Round(s * 2.3f, Y, FRONT - 1f, 8, DARK, (0.07f, 0f), (0.07f, 0.45f));
                b.Barrel(s * 2.3f, Y + 0.6f, FRONT - 1.15f, 10, DARK, (0.15f, 0f), (0.22f, 0.3f));
                b.Barrel(s * 2.3f, Y + 0.6f, FRONT - 0.845f, 10, 0xF4EFC9, (0.19f, 0f), (0.19f, 0.01f));
            }));
        }

        private static void Stern(ModelBuilder b)
        {
            b.AutoCannon("cannon_back", -2.2f, MAIN, -34.6f, 180f, HULL, 0.9f);
            b.Rafts(-4.1f, MAIN, -31.3f, 1, 0f);
            b.Bar(0f, MAIN, -37.6f, 0f, MAIN + 2.8f, -37.95f, 0.07f, HOUSE);
            b.Block(0f, MAIN + 1.8f, -38.7f, 0.02f, 0.9f, 1.5f, ModelBuilder.TEAM);
        }

        #endregion
    }
}

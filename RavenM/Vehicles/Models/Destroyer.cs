using System;
using System.Collections.Generic;
using System.Linq;
using RavenM.Cities;

namespace RavenM.Vehicles
{
    /// <summary>
    /// A warship with guns on all sides. People can walk on its deck and into its bridge.
    /// </summary>
    public static class Destroyer
    {
        private const int HULL = 0x8C969C, PLATE = 0x868F95, HOUSE = 0x9AA4AA, DARK = 0x6B757B, DECK = 0x565F64, LINE = 0xC9CDC9;

        private const float HALF = 45f, BEAM = 5.6f, MAIN = 3.6f, FIRST = 6.6f, BRIDGE_ROOF = 9.3f;
        private const int STEPS = 30;

        /// <summary>
        /// The height of the deck. It rises towards the bow.
        /// </summary>
        private static float DeckY(float z) => MAIN + 2.2f * (float)Math.Pow(CityMath.Clamp((z - 12f) / 33f, 0f, 1f), 1.6);

        /// <summary>
        /// Half of the width of the deck.
        /// </summary>
        private static float Edge(float z) => Width((z + HALF) / (2f * HALF), BEAM, 0.55f, 2.3f);

        private static float Width(float s, float beam, float straight, float round)
        {
            float bow = s <= straight ? 1f : 1f - (float)Math.Pow((s - straight) / (1f - straight), round);
            return beam * Math.Max(0f, bow) * CityMath.Lerp(0.86f, 1f, CityMath.Smooth(0f, 0.3f, s));
        }

        private static V3 Spot(int step, int level)
        {
            float s = step / (float)STEPS, deck = DeckY(-HALF + 2f * HALF * s);
            switch (level)
            {
                case 0: return new V3(Width(s, 0.5f, 0.6f, 2f), -3f + 1.3f * CityMath.Smooth(0.25f, 0f, s), CityMath.Lerp(-42f, 36f, s));
                case 1: return new V3(Width(s, 4.1f, 0.3f, 1.5f), -2.1f + 0.9f * CityMath.Smooth(0.2f, 0f, s), CityMath.Lerp(-43f, 37.5f, s));
                case 2: return new V3(Width(s, 5f, 0.35f, 1.7f), -0.25f, CityMath.Lerp(-44.2f, 39.6f, s));
                case 3: return new V3(Width(s, 5.1f, 0.36f, 1.7f), 0.3f, CityMath.Lerp(-44.3f, 40.1f, s));
                case 4: return new V3(Width(s, 5.45f, 0.45f, 1.9f), deck * 0.62f, CityMath.Lerp(-44.7f, 42.5f, s));
                default: return new V3(Width(s, BEAM, 0.55f, 2.3f), deck, CityMath.Lerp(-HALF, HALF, s));
            }
        }

        public static VehicleModel Build()
        {
            var b = new ModelBuilder("destroyer", "Destroyer");
            b.Hull(STEPS, 5, Spot, (i, level) => level < 2 ? ModelBuilder.RUST : level == 2 ? ModelBuilder.BLACK : level == 4 && i >= 20 && i <= 21 ? ModelBuilder.TEAM : (i * 7 + level * 3) % 5 < 2 ? PLATE : HULL,
                deck: Mark.NONE, solids: 10);
            Deck(b);
            HullNumbers(b);
            Foredeck(b);
            FrontHouse(b);
            Mast(b);
            Middle(b);
            Back(b);
            foreach (float z in new[] { 31f, -28f, -41f })
                ModelBuilder.Both(s => b.Bollards(s * (Edge(z) - 0.75f), DeckY(z), z));
            b.Model.BoardingHeight = MAIN;
            foreach (float z in new[] { -33f, -2f, 17f })
                ModelBuilder.Both(s => b.HullLadder(Spot, STEPS, 5, s, z, DeckY(z), ModelBuilder.YELLOW));
            return b.Finish();
        }

        #region Hull

        private static void Deck(ModelBuilder b)
        {
            // The helicopter deck is painted on the back.
            var marks = new List<Mark>();
            marks.AddRange(ModelBuilder.Ring(0f, -35f, 3.9f, 0.28f, LINE, DECK, 24));
            marks.Add(ModelBuilder.Line(-1.1f, -36.5f, -1.1f, -33.5f, 0.4f, LINE));
            marks.Add(ModelBuilder.Line(1.1f, -36.5f, 1.1f, -33.5f, 0.4f, LINE));
            marks.Add(ModelBuilder.Line(-1.1f, -35f, 1.1f, -35f, 0.4f, LINE));
            marks.Add(ModelBuilder.Line(-4.6f, -43.6f, 4.6f, -43.6f, 0.2f, LINE));
            marks.Add(ModelBuilder.Line(-4.6f, -26.2f, 4.6f, -26.2f, 0.2f, LINE));
            marks.Add(ModelBuilder.Line(0f, -43.5f, 0f, -39.1f, 0.2f, LINE));
            marks.Add(ModelBuilder.Line(0f, -30.9f, 0f, -26.3f, 0.2f, LINE));
            for (int i = 0; i < STEPS; i++)
            {
                V3 a = Spot(i, 5), c = Spot(i + 1, 5);
                V3 x = new V3(1f, 0f, 0f), along = c - a;
                along.X = 0f;
                float length = along.Length;
                along = along.Normalized;
                // The marks are all on the level part.
                var here = a.Z < 10f ? marks.Select(m => new Mark { Color = m.Color, Shape = m.Shape.Select(p => new V2(p.X, p.Y - a.Z)).ToArray() }) : null;
                b.Sheet(DECK, new V3(0f, -99f, a.Z), new V3(0f, a.Y, a.Z), x, along, new[] { new V2(-a.X, 0f), new V2(a.X, 0f), new V2(c.X, length), new V2(-c.X, length) }, here);
            }
            // Railings around everything but the helicopter deck, which has nets
            ModelBuilder.Both(s =>
            {
                V3 At(float z) => new V3(s * (Edge(z) - 0.12f), DeckY(z), z);
                b.Rail(HOUSE, new[] { -24f, -18f, -12f, -6f, 0f, 6f, 12f, 17f, 22f, 27f, 32f, 36f, 39.5f, 42f }.Select(At).ToArray());
                b.Detail(() =>
                {
                    for (float z = -44f; z < -25f; z += 3.1f)
                    {
                        float x1 = Edge(z), x2 = Edge(z + 2.9f);
                        V3 middle = new V3(s * (x1 + 0.6f), MAIN - 9f, z + 1.4f);
                        V3 p1 = new V3(s * x1, MAIN - 0.08f, z), p2 = new V3(s * (x1 + 1.1f), MAIN + 0.12f, z), p3 = new V3(s * (x2 + 1.1f), MAIN + 0.12f, z + 2.9f), p4 = new V3(s * x2, MAIN - 0.08f, z + 2.9f);
                        b.Bar(p1, p2, 0.07f, 0.07f, HOUSE);
                        b.Bar(p2, p3, 0.07f, 0.07f, HOUSE);
                        b.Bar(p3, p4, 0.07f, 0.07f, HOUSE);
                        for (int i = 1; i < 4; i++)
                        {
                            b.Bar(V3.Lerp(p1, p2, i / 4f), V3.Lerp(p4, p3, i / 4f), 0.03f, 0.03f, DARK, false);
                            b.Bar(V3.Lerp(p1, p4, i / 4f), V3.Lerp(p2, p3, i / 4f), 0.03f, 0.03f, DARK, false);
                        }
                    }
                });
            });
            // A step at the back to climb on board from a boat or the water
            b.Block(0f, 0.25f, -45.1f, 5f, 0.14f, 1.6f, DARK, solid: true);
            b.Stairs(1.4f, 0.39f, -45.75f, 1f, MAIN - 0.39f + 0.02f, 3.3f, DARK, HOUSE, -90f, false);
        }

        private static void HullNumbers(ModelBuilder b)
        {
            // On the plates at the bow. They hang 6 cm in front of the bent hull, and are only there from close up.
            b.Detail(() => ModelBuilder.Both(s =>
            {
                float y = 3.1f;
                V3 On(float z, float height) => b.HullSpot(Spot, STEPS, 4, 5, s, z, height) + new V3(s * 0.06f, 0f, 0f);
                foreach (var mark in ModelBuilder.Number("106", 0f, 0f, 1.7f, ModelBuilder.WHITE))
                {
                    // Short pieces follow the bend.
                    float from = mark.Shape.Min(p => p.X), to = mark.Shape.Max(p => p.X), low = mark.Shape.Min(p => p.Y), high = mark.Shape.Max(p => p.Y);
                    V3 P(float along, float up) => On(29.5f + s * along, y + 0.95f + up);
                    V3 inside = new V3(0f, 3f, 29f);
                    b.Face(ModelBuilder.WHITE, inside, P(from, low), P(to, low), P(to, high));
                    b.Face(ModelBuilder.WHITE, inside, P(from, low), P(to, high), P(from, high));
                }
            }));
        }

        private static void Foredeck(ModelBuilder b)
        {
            // The anchor gear
            b.Winch(0f, DeckY(35f), 35f);
            b.Detail(() => ModelBuilder.Both(s =>
            {
                b.Bar(s * 0.4f, DeckY(35.4f) + 0.1f, 35.4f, s * 1f, DeckY(39f) + 0.06f, 39f, 0.12f, ModelBuilder.BLACK);
                b.Anchor(s, z => b.HullSpot(Spot, STEPS, 4, 5, s, z, 4.1f), 38f, 1f);
            }));
            b.Bar(0f, DeckY(44f), 44f, 0f, DeckY(44f) + 2.2f, 44.1f, 0.06f, HOUSE);
            // Something against the waves, in front of the gun
            ModelBuilder.Both(s => b.Bar(new V3(0f, DeckY(31.5f) + 0.3f, 32.3f), new V3(s * 3f, DeckY(30f) + 0.3f, 30.6f), 0.06f, 0.7f, HULL));

            float gun = DeckY(24f) + 0.15f;
            b.Round(0f, gun - 0.45f, 25f, 16, DARK, (1.9f, 0f), (1.9f, 0.6f));
            BigGun(b, "gun_front", 0f, gun + 0.15f, 25f, 0f, 1f);

            // Rows of hatches with missiles below
            float low = DeckY(18.5f) - 0.05f;
            b.Block(0f, low - 0.4f, 18.4f, 4.4f, 0.85f, 4.6f, HOUSE, 4.2f, 4.4f, 0f, DARK, true, marks: side =>
            {
                if (side != BlockSide.Top)
                    return null;
                var hatches = new List<Mark>();
                for (int row = 0; row < 4; row++)
                {
                    hatches.AddRange(ModelBuilder.Row(-1.55f, 1.55f, -1.55f + row * 1.03f, 4, 0.86f, 0.84f, HOUSE));
                    hatches.AddRange(ModelBuilder.Row(-1.55f, 1.55f, -1.55f + row * 1.03f - 0.28f, 4, 0.5f, 0.08f, DECK));
                }
                return hatches;
            });
        }

        /// <summary>
        /// The main gun. Its crew is inside.
        /// </summary>
        private static void BigGun(ModelBuilder b, string name, float x, float y, float z, float yaw, float scale)
        {
            b.Part(name, x, y, z, () =>
            {
                float s = scale;
                b.Block(0f, 0f, -0.35f * s, 2.7f * s, 0.55f * s, 3.9f * s, HULL, 3f * s, 4.1f * s, solid: true);
                b.Block(0f, 0.55f * s, -0.35f * s, 3f * s, 1.55f * s, 4.1f * s, HOUSE, 1.75f * s, 2.1f * s, -0.45f * s, solid: true, marks: side =>
                    side == BlockSide.Front ? new[] { ModelBuilder.Rect(0f, 0.65f * s, 0.75f * s, 1.7f * s, ModelBuilder.BLACK) }
                    : side == BlockSide.Right || side == BlockSide.Left ? new[] { ModelBuilder.Rect((side == BlockSide.Right ? -1f : 1f) * 0.7f * s, 0.65f * s, 0.8f * s, 0.55f * s, ModelBuilder.TEAM) }
                    : side == BlockSide.Back ? new[] { ModelBuilder.Rect(0f, 0.6f * s, 0.9f * s, 1f * s, DARK), ModelBuilder.Rect(0f, 0.6f * s, 0.8f * s, 0.9f * s, HULL) } : null);
                b.Detail(() => b.Round(0.45f * s, 2.1f * s, -0.9f * s, 8, DARK, (0.25f * s, 0f), (0.22f * s, 0.12f * s)));
                b.Seat(ModelSeatKind.Gunner, 0f, -0.2f * s, -0.8f * s, isEnclosed: true, turret: name, gun: name + "_gun");
                b.Part(name + "_gun", 0f, 1.05f * s, 0.75f * s, () =>
                {
                    b.Axle(-0.34f * s, 0f, 0f, 10, DARK, (0.42f * s, 0f), (0.42f * s, 0.68f * s));
                    b.Block(0f, -0.24f * s, 0.5f * s, 0.5f * s, 0.48f * s, 0.9f * s, HULL, 0.42f * s, 0.9f * s);
                    b.Barrel(0f, 0f, 0.95f * s, 10, HULL, (0.19f * s, 0f), (0.17f * s, 1f * s), (0.13f * s, 1.05f * s), (0.1f * s, 4.3f * s), (0.13f * s, 4.32f * s), (0.13f * s, 4.6f * s));
                    b.Barrel(0f, 0f, 5.56f * s, 10, ModelBuilder.BLACK, (0.075f * s, 0f), (0.075f * s, 0.01f));
                    b.Muzzle(0f, 0f, 6.1f * s);
                }, pitch: 4f);
            }, yaw);
        }

        #endregion

        #region Houses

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
            // The lower floor, from z = 0 to 15
            b.Block(0f, MAIN - 0.3f, 7.5f, 8.2f, FIRST - MAIN + 0.3f, 15f, HOUSE, 7.6f, 14f, -0.5f, DECK, true, marks: side =>
                side == BlockSide.Front ? PortHoles(-2.6f, 2.6f, 2.1f, 4)
                : side == BlockSide.Right || side == BlockSide.Left ? PortHoles(-5f, 5f, 2.1f, 6).Concat(new[] { ModelBuilder.Rect(side == BlockSide.Right ? -6.6f : 6.6f, 1.6f, 0.9f, 3f, PLATE) }) : null);
            b.Door(2.3f, MAIN, 0f, DARK);
            ModelBuilder.Both(s => b.Detail(() =>
            {
                b.Block(s * 4.15f, MAIN + 0.5f, 4f, 0.3f, 0.9f, 0.7f, 0xA8382E);
                b.Block(s * 4.12f, MAIN + 0.4f, 8f, 0.3f, 1.1f, 1.3f, DARK);
            }));
            // Up from the main deck
            b.Stairs(-2f, MAIN, -3.9f, 1.3f, FIRST - MAIN + 0.02f, 4f, DARK, HOUSE);

            // The bridge: z from 4.5 to 12.5
            const float FRONT = 12.2f, REAR = 5.2f, W = 3.5f, TALL = BRIDGE_ROOF - FIRST;
            var windows = Enumerable.Range(0, 6).Select(i => (0.65f + i * 1.14f, 0.94f, 1.15f, 2.05f)).ToArray();
            b.Wall(-W, FRONT, W, FRONT, FIRST, TALL, 0.14f, HOUSE, windows);
            ModelBuilder.Both(s =>
            {
                b.Wall(s * W, REAR, s * W, FRONT, FIRST, TALL, 0.14f, HOUSE, (1.1f, 1f, 0.05f, 2.05f), (3.2f, 1.2f, 1.15f, 2.05f), (4.7f, 1.2f, 1.15f, 2.05f), (6.15f, 1.1f, 1.15f, 2.05f));
                // A wing outside on each side, above the walkway
                b.Plate(FIRST + 0.02f, 0.16f, new[] { (REAR - 0.3f, Math.Min(s * 3.5f, s * 5.9f), Math.Max(s * 3.5f, s * 5.9f)), (REAR + 3f, Math.Min(s * 3.5f, s * 5.9f), Math.Max(s * 3.5f, s * 5.9f)) }, DECK, HOUSE, null, true);
                b.Rail(HOUSE, new V3(s * 3.75f, FIRST, REAR + 2.9f), new V3(s * 5.8f, FIRST, REAR + 2.9f), new V3(s * 5.8f, FIRST, REAR - 0.25f), new V3(s * 3.75f, FIRST, REAR - 0.25f));
                b.Bar(s * 4f, FIRST - 1.6f, REAR + 1.4f, s * 5.6f, FIRST - 0.1f, REAR + 1.4f, 0.14f, HOUSE);
                b.Rail(HOUSE, new V3(s * 3.7f, FIRST, REAR - 0.25f), new V3(s * 3.7f, FIRST, 0.1f), new V3(s > 0f ? 0.1f : -2.75f, FIRST, 0.1f));
            });
            b.Rail(HOUSE, new V3(0.1f, FIRST, 0.1f), new V3(-1.25f, FIRST, 0.1f));
            b.Wall(-W, REAR, W, REAR, FIRST, TALL, 0.14f, HOUSE, (1.3f, 1f, 0.05f, 2.05f), (4.6f, 2f, 1.3f, 2.0f));
            b.Block(0f, BRIDGE_ROOF, (FRONT + REAR) / 2f - 0.05f, 2f * W + 0.5f, 0.2f, FRONT - REAR + 0.7f, HOUSE, 2f * W + 0.1f, FRONT - REAR + 0.3f, 0f, DARK, true);
            b.Block(0f, FIRST + 0.16f, FRONT + 0.1f, 2f * W + 0.1f, 0.45f, 0.1f, ModelBuilder.TEAM);
            // Inside
            b.Block(0f, FIRST, FRONT - 1.1f, 5.4f, 1f, 0.75f, DARK, 5.4f, 0.5f, 0.1f, 0x3F474B, true, marks: side => side == BlockSide.Top ? ModelBuilder.Row(-2.3f, 2.3f, 0f, 6, 0.55f, 0.3f, 0x4E8F9C) : null);
            b.Block(2.2f, FIRST, REAR + 1.5f, 1.2f, 0.9f, 1.6f, DARK, top: 0xC7C9B8, solid: true);
            b.Seat(ModelSeatKind.Driver, 0f, FIRST, FRONT - 2f);
            b.Seat(ModelSeatKind.Passenger, 4.9f, FIRST, REAR + 1.9f, 60f);
            b.Seat(ModelSeatKind.Passenger, -4.9f, FIRST, REAR + 1.9f, -60f);
            ModelBuilder.Both(s =>
            {
                b.MachineGun(s > 0f ? "gun_right" : "gun_left", s * 3.1f, FIRST, 2.2f, s * 90f, HULL);
                b.Detail(() =>
                {
                    b.Round(s * 5.3f, FIRST, REAR + 2.5f, 8, DARK, (0.08f, 0f), (0.08f, 1.05f));
                    b.Barrel(s * 5.3f, FIRST + 1.25f, REAR + 2.35f, 10, DARK, (0.16f, 0f), (0.24f, 0.3f));
                    b.Barrel(s * 5.3f, FIRST + 1.25f, REAR + 2.655f, 10, 0xF4EFC9, (0.2f, 0f), (0.2f, 0.01f));
                });
            });
        }

        private static void Mast(ModelBuilder b)
        {
            const float Z = 7.2f, Y = BRIDGE_ROOF + 0.2f;
            b.Block(0f, Y, Z, 3.6f, 3.6f, 3.6f, HOUSE, 1.9f, 1.9f, -0.5f, DARK, true, marks: side =>
                side == BlockSide.Top || side == BlockSide.Bottom ? null : new[] { ModelBuilder.Rect(0f, 1.9f, 1.5f, 1.5f, DARK), ModelBuilder.Rect(0f, 1.9f, 1.3f, 1.3f, 0xB9BFBD) });
            b.Block(0f, Y + 3.6f, Z - 0.5f, 3f, 0.14f, 2.6f, DARK);
            // Four legs that come together
            foreach (float sx in new[] { -1f, 1f })
            {
                foreach (float sz in new[] { -1f, 1f })
                    b.Bar(new V3(sx * 0.75f, Y + 3.7f, Z - 0.5f + sz * 0.75f), new V3(sx * 0.22f, Y + 10f, Z - 0.9f + sz * 0.22f), 0.16f, 0.16f, HOUSE);
            }
            b.Detail(() =>
            {
                for (int i = 0; i < 5; i++)
                {
                    float w1 = CityMath.Lerp(0.75f, 0.22f, i / 5f), w2 = CityMath.Lerp(0.75f, 0.22f, (i + 1f) / 5f), y1 = Y + 3.7f + i * 1.26f, y2 = y1 + 1.26f, z1 = Z - 0.5f - 0.08f * i, z2 = z1 - 0.08f;
                    ModelBuilder.Both(s =>
                    {
                        b.Bar(s * w1, y1, z1 + w1, s * w2, y2, z2 - w2, 0.07f, HOUSE, false);
                        b.Bar(s * w1, y1, z1 + s * w1, -s * w2, y2, z2 + s * w2, 0.07f, HOUSE, false);
                        b.Bar(s * w2, y2, z2 - w2, s * w2, y2, z2 + w2, 0.07f, HOUSE, false);
                    });
                }
                ModelBuilder.Both(s =>
                {
                    b.Bar(s * 2.9f, Y + 7.3f, Z - 0.75f, s * 2.9f, Y + 8.5f, Z - 0.75f, 0.05f, ModelBuilder.BLACK);
                    b.Bar(s * 1.9f, Y + 7.3f, Z - 0.75f, s * 1.9f, Y + 8.1f, Z - 0.75f, 0.05f, ModelBuilder.BLACK);
                    b.Round(s * 2.4f, Y + 7.35f, Z - 0.75f, 8, ModelBuilder.WHITE, (0.16f, 0f), (0.16f, 0.35f), (0.05f, 0.5f));
                    b.Bar(s * 2.8f, Y + 7.2f, Z - 0.8f, s * 3.5f, Y + 0.1f, Z - 2f, 0.02f, ModelBuilder.BLACK, false);
                });
            });
            b.Bar(-3f, Y + 7.25f, Z - 0.75f, 3f, Y + 7.25f, Z - 0.75f, 0.14f, HOUSE);
            b.Bar(-1.6f, Y + 9.2f, Z - 0.85f, 1.6f, Y + 9.2f, Z - 0.85f, 0.1f, HOUSE);
            b.Bar(0f, Y + 10f, Z - 0.9f, 0f, Y + 13f, Z - 0.9f, 0.12f, HOUSE);
            b.Block(0f, Y + 8.7f, Z - 1.75f, 0.02f, 0.9f, 1.5f, ModelBuilder.TEAM);
            b.Block(0f, Y + 5.6f, Z + 0.15f, 1.3f, 0.12f, 1.2f, DARK);
            b.Radar("radar", 0f, Y + 5.7f, Z + 0.35f, 2.6f, 0.9f, HOUSE);
            ModelBuilder.Both(s =>
            {
                // White domes on both sides of the roof
                b.Round(s * 2.7f, BRIDGE_ROOF + 0.2f, 7.4f, 8, HOUSE, (0.3f, 0f), (0.25f, 0.5f));
                b.Round(s * 2.7f, BRIDGE_ROOF + 0.7f, 7.4f, 12, ModelBuilder.WHITE, (0.35f, 0f), (0.55f, 0.25f), (0.58f, 0.55f), (0.45f, 0.9f), (0.2f, 1.08f));
            });
            b.Round(0f, BRIDGE_ROOF + 0.2f, 10.6f, 10, HOUSE, (0.5f, 0f), (0.4f, 0.7f));
            b.Block(0f, BRIDGE_ROOF + 0.9f, 10.6f, 1.5f, 0.75f, 0.8f, HULL, 1.3f, 0.7f, marks: side => side == BlockSide.Front ? new[] { ModelBuilder.Disc(-0.42f, 0.38f, 0.2f, ModelBuilder.GLASS, 10), ModelBuilder.Disc(0.42f, 0.38f, 0.2f, ModelBuilder.GLASS, 10) } : null);
        }

        private static void Middle(ModelBuilder b)
        {
            // The house below the funnel, from z = -15 to -5
            const float ROOF = 5.9f;
            b.Block(0f, MAIN - 0.2f, -10f, 7.8f, ROOF - MAIN + 0.2f, 10f, HOUSE, 7.4f, 9.4f, 0f, DECK, true, marks: side =>
                side == BlockSide.Right || side == BlockSide.Left ? ModelBuilder.Row(-3f, 3f, 1.35f, 3, 1.4f, 0.8f, DARK).Concat(ModelBuilder.Row(-3f, 3f, 1.1f, 3, 1.2f, 0.06f, HOUSE)).Concat(ModelBuilder.Row(-3f, 3f, 1.35f, 3, 1.2f, 0.06f, HOUSE)).Concat(ModelBuilder.Row(-3f, 3f, 1.6f, 3, 1.2f, 0.06f, HOUSE)) : null);
            b.Door(0f, MAIN, -5.05f, DARK, 180f);
            // The funnel: a wide foot, a band in the team color, and a black top with pipes
            b.Block(0f, ROOF, -10.6f, 3.9f, 2.3f, 6f, HOUSE, 3.5f, 5.2f, -0.3f, solid: true);
            b.Block(0f, ROOF + 2.3f, -10.9f, 3.5f, 0.9f, 5.2f, ModelBuilder.TEAM, 3.35f, 4.9f, -0.12f, hasBottom: false, solid: true);
            b.Block(0f, ROOF + 3.2f, -11.02f, 3.35f, 0.6f, 4.9f, HOUSE, 3.25f, 4.7f, -0.08f, hasBottom: false);
            b.Block(0f, ROOF + 3.8f, -11.1f, 3.25f, 0.8f, 4.7f, ModelBuilder.BLACK, 3.1f, 4.4f, -0.1f, hasBottom: false, solid: true);
            foreach (float z in new[] { -12.3f, -11f, -9.8f })
                ModelBuilder.Both(s => b.Round(s * 0.7f, ROOF + 4.5f, z, 8, ModelBuilder.GUN, (0.42f, 0f), (0.42f, 0.75f), (0.32f, 0.75f), (0.32f, 0.3f)));
            ModelBuilder.Both(s =>
            {
                b.AutoCannon(s > 0f ? "cannon_right" : "cannon_left", s * 2.95f, ROOF, -6.6f, s * 90f, HOUSE, 0.85f);
                // A torpedo launcher under it would block the walkway, so there are rafts.
                b.Rafts(s * 3.2f, ROOF, -12.3f, 2, 0f);
                b.Vent(s * 2.7f, ROOF, -9.4f, HOUSE, s * 90f);
            });
        }

        private static void Back(ModelBuilder b)
        {
            // The hangar, from z = -24 to -16
            const float ROOF = 8.1f;
            b.Block(0f, MAIN - 0.2f, -20.2f, 8.2f, ROOF - MAIN + 0.2f, 7.8f, HOUSE, 7.5f, 7.2f, 0.1f, DECK, true, marks: side =>
            {
                switch (side)
                {
                    case BlockSide.Back:
                        return new[] { ModelBuilder.Rect(0f, 1.9f, 5.4f, 3.5f, DARK), ModelBuilder.Rect(0f, 1.85f, 5f, 3.3f, 0xB2B8B8) }
                            .Concat(Enumerable.Range(0, 6).Select(i => ModelBuilder.Rect(0f, 0.5f + i * 0.53f, 5f, 0.06f, DARK)));
                    case BlockSide.Left:
                    case BlockSide.Right:
                        return ModelBuilder.Number("106", 0f, 2.6f, 1.5f, ModelBuilder.WHITE).Concat(new[] { ModelBuilder.Rect(0f, 0.95f, 4.3f, 0.35f, ModelBuilder.TEAM) });
                    default:
                        return null;
                }
            });
            b.Ladder(-3.4f, MAIN, -24.05f, ROOF - MAIN, HOUSE);
            b.Rail(HOUSE, new V3(-3.6f, ROOF, -23.5f), new V3(-3.6f, ROOF, -16.7f), new V3(3.6f, ROOF, -16.7f), new V3(3.6f, ROOF, -23.5f));
            b.Round(0f, ROOF, -20.6f, 14, DARK, (1.5f, 0f), (1.5f, 0.35f));
            BigGun(b, "gun_back", 0f, ROOF + 0.35f, -20.6f, 180f, 0.78f);
            ModelBuilder.Both(s =>
            {
                b.MachineGun(s > 0f ? "gun_back_right" : "gun_back_left", s * 4.35f, MAIN, -25.1f, s * 125f, HULL);
                b.Seat(ModelSeatKind.Passenger, s * 2.5f, MAIN, -27.5f, 180f);
            });
            b.Bar(0f, MAIN, -44.7f, 0f, MAIN + 3.2f, -45.1f, 0.07f, HOUSE);
            b.Block(0f, MAIN + 2.1f, -45.9f, 0.02f, 0.95f, 1.7f, ModelBuilder.TEAM);
            // Two boats next to the hangar hang over the walkway.
            ModelBuilder.Both(s =>
            {
                float x = s * 5f, y = 6.4f, z = -11f;
                b.Block(x, y, z, 0.9f, 0.35f, 3.6f, ModelBuilder.BLACK, 1.5f, 4.2f);
                b.Barrel(x - 0.72f, y + 0.5f, z - 2.1f, 8, 0xC9552E, (0.16f, 0f), (0.24f, 0.2f), (0.24f, 3.7f), (0.14f, 4.3f));
                b.Barrel(x + 0.72f, y + 0.5f, z - 2.1f, 8, 0xC9552E, (0.16f, 0f), (0.24f, 0.2f), (0.24f, 3.7f), (0.14f, 4.3f));
                b.Bar(x - 0.7f, y + 0.5f, z + 2.1f, x + 0.7f, y + 0.5f, z + 2.1f, 0.34f, 0xC9552E);
                b.Block(x, y + 0.35f, z - 1.7f, 0.5f, 0.75f, 0.4f, ModelBuilder.GUN);
                b.Block(x, y + 0.35f, z, 0.5f, 0.6f, 0.5f, DARK);
                foreach (float along in new[] { -1.5f, 1.5f })
                {
                    b.Bar(s * 3.6f, 5.9f, z + along, s * 4.1f, 8.3f, z + along, 0.16f, HOUSE);
                    b.Bar(s * 4.1f, 8.3f, z + along, s * 5f, 8.5f, z + along, 0.16f, HOUSE);
                    b.Bar(s * 5f, 8.5f, z + along, s * 5f, y + 0.5f, z + along, 0.04f, ModelBuilder.BLACK);
                }
            });
        }

        #endregion
    }
}

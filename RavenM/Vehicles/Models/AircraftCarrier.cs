using System;
using System.Collections.Generic;
using System.Linq;
using RavenM.Cities;

namespace RavenM.Vehicles
{
    /// <summary>
    /// The biggest ship. Its deck has room for four planes, and below it is a hangar that people can walk through.
    /// </summary>
    public static class AircraftCarrier
    {
        private const int HULL = 0x868F95, PLATE = 0x7F888E, HOUSE = 0x97A1A7, DARK = 0x666F75, DECK = 0x4D5357, FLOOR = 0x62696C, LINE = 0xD5D8D2, INSIDE = 0xA9AEA9;

        public const float DECK_Y = 13f, HANGAR_Y = 5f;
        private const float THICK = 0.5f, CEILING = DECK_Y - THICK, SIDE = 13f, HANGAR_BACK = -66f, HANGAR_FRONT = 55f, STERN = -86f;

        // The outline of the flight deck, from the stern to the bow
        private static readonly (float Z, float Left, float Right)[] outline =
        {
            (-90f, -15f, 15f), (-72f, -15f, 15f), (-60f, -20.5f, 15f), (-52f, -21f, 20.5f), (2f, -21f, 20.5f), (45f, -13.6f, 20.5f), (48f, -13.4f, 20.5f), (58f, -13f, 13.5f), (74f, -11.8f, 11.8f), (90f, -8.5f, 8.5f),
        };

        // The stairs between the hangar and the deck: x, and z where they start
        private static readonly (float X, float Z)[] stairs = { (11.9f, -6f), (-11.9f, 36f) };
        private const float STAIRS_DEPTH = 10f, STAIRS_WIDTH = 1.5f;

        // Lifts on the right side. Below them are openings in the side of the hangar.
        private static readonly float[] lifts = { -30f, 38f };
        private const float LIFT = 14f;

        /// <summary>The flight deck as level areas, without the stairs</summary>
        public static readonly (float Left, float Right, float Back, float Front)[] Runway =
        {
            (-10.9f, 10.9f, -88f, 74f), (10.9f, 15f, -88f, -52f), (10.9f, 20.4f, -52f, -1.4f), (12.9f, 20.4f, -1.4f, 4f), (10.9f, 20.4f, 4f, 48f), (10.9f, 13f, 48f, 58f),
            (-15f, -10.9f, -88f, -60f), (-20.5f, -10.9f, -60f, 2f), (-13.6f, -10.9f, 2f, 40.6f), (-13.3f, -12.9f, 40.6f, 46f), (-13.1f, -10.9f, 46f, 57f),
        };

        private static float Edge(float z, bool isRight)
        {
            for (int i = 1; i < outline.Length; i++)
            {
                if (z <= outline[i].Z)
                {
                    float t = (z - outline[i - 1].Z) / (outline[i].Z - outline[i - 1].Z);
                    return isRight ? CityMath.Lerp(outline[i - 1].Right, outline[i].Right, t) : CityMath.Lerp(outline[i - 1].Left, outline[i].Left, t);
                }
            }
            return 0f;
        }

        public static VehicleModel Build()
        {
            var b = new ModelBuilder("aircraft_carrier", "Aircraft Carrier");
            foreach (float z in new[] { 36f, -15f, -30f, -45f })
                b.Model.PlaneSpots.Add(new V3(13f, DECK_Y, z));
            b.Model.TakeoffStart = new V3(-5.5f, DECK_Y, -84f);
            LowerHull(b);
            Bow(b);
            Hangar(b);
            FlightDeck(b);
            Edges(b);
            Stern(b);
            Island(b);
            Guns(b);
            b.Model.BoardingHeight = HANGAR_Y;
            // Ladders to the hangar and the open deck behind it, with a hatch where there is a wall
            foreach (float z in new[] { -78f, -56f, -30f, 15f, 38f })
                b.HullLadder(Spot, STEPS, 4, 1f, z, HANGAR_Y, ModelBuilder.YELLOW);
            foreach (float z in new[] { -78f, -56f, -28f, -4f, 24f, 50f })
                b.HullLadder(Spot, STEPS, 4, -1f, z, HANGAR_Y, ModelBuilder.YELLOW);
            foreach (float z in new[] { -56f, 15f })
                b.Door(SIDE, HANGAR_Y, z, DARK, -90f);
            foreach (float z in new[] { -56f, -28f, -4f, 24f, 50f })
                b.Door(-SIDE, HANGAR_Y, z, DARK, 90f);
            return b.Finish();
        }

        #region Hull

        private const int STEPS = 32;

        private static float Width(float s, float beam, float straight, float round)
        {
            float bow = s <= straight ? 1f : 1f - (float)Math.Pow((s - straight) / (1f - straight), round);
            return beam * Math.Max(0f, bow) * CityMath.Lerp(0.82f, 1f, CityMath.Smooth(0f, 0.12f, s));
        }

        private static V3 Spot(int step, int level)
        {
            float s = step / (float)STEPS;
            switch (level)
            {
                case 0: return new V3(Width(s, 5f, 0.6f, 2f), -5f + 2f * CityMath.Smooth(0.2f, 0f, s), CityMath.Lerp(-80f, 74f, s));
                case 1: return new V3(Width(s, 10.5f, 0.45f, 1.7f), -3.6f + 1.5f * CityMath.Smooth(0.18f, 0f, s), CityMath.Lerp(-82f, 75f, s));
                case 2: return new V3(Width(s, 12f, 0.5f, 1.8f), -0.45f, CityMath.Lerp(-85f, 77.5f, s));
                case 3: return new V3(Width(s, 12.2f, 0.5f, 1.8f), 0.4f, CityMath.Lerp(-85.2f, 78f, s));
                default: return new V3(Width(s, SIDE, 0.6f, 2f), HANGAR_Y, CityMath.Lerp(STERN, 82f, s));
            }
        }

        private static void LowerHull(ModelBuilder b)
        {
            b.Hull(STEPS, 4, Spot, (i, level) => level < 2 ? ModelBuilder.RUST : level == 2 ? ModelBuilder.BLACK : i % 5 < 2 ? PLATE : HULL, solids: 8);
        }

        /// <summary>
        /// The part of the hull in front of the hangar. It gets wider up to the flight deck.
        /// </summary>
        private static void Bow(ModelBuilder b)
        {
            const int PARTS = 8;
            V3 Point(int step, int level)
            {
                // Follows the lower hull at its foot.
                float t = step / (float)PARTS, s = CityMath.Lerp((HANGAR_FRONT - STERN) / (82f - STERN), 1f, t);
                V3 low = new V3(Width(s, SIDE, 0.6f, 2f), HANGAR_Y, CityMath.Lerp(STERN, 82f, s));
                V3 high = new V3(13f * (1f - 0.94f * (float)Math.Pow(t, 2.6f)), CEILING, CityMath.Lerp(HANGAR_FRONT, 88.5f, t));
                return V3.Lerp(low, high, level / 2f) - new V3(level == 1 ? 0.5f * t : 0f, 0f, 0f);
            }
            b.Hull(PARTS, 2, Point, (i, level) => level == 1 && i >= 1 && i <= 2 ? ModelBuilder.TEAM : (i + level) % 3 == 0 ? PLATE : HULL, hasStern: false, deck: DARK, solids: 4);
            b.Detail(() => ModelBuilder.Both(s =>
            {
                b.Anchor(s, z => b.HullSpot(Spot, STEPS, 3, 4, s, z, 3.6f), 74.5f, 1.35f);
            }));
        }

        #endregion

        #region Hangar

        private static void Hangar(ModelBuilder b)
        {
            const float LENGTH = HANGAR_FRONT - HANGAR_BACK, TALL = CEILING - HANGAR_Y;
            var marks = new List<Mark>();
            ModelBuilder.Both(s => marks.Add(ModelBuilder.Line(s * 9.6f, HANGAR_BACK + 2f, s * 9.6f, HANGAR_FRONT - 2f, 0.18f, ModelBuilder.YELLOW)));
            foreach (float z in lifts)
                marks.Add(ModelBuilder.Line(10.6f, z - LIFT / 2f, 10.6f, z + LIFT / 2f, 0.35f, ModelBuilder.YELLOW));
            b.Plate(HANGAR_Y + 0.03f, 0.3f, new[] { (HANGAR_BACK, -SIDE, SIDE), (HANGAR_FRONT, -SIDE, SIDE) }, FLOOR, DARK, marks);
            b.Solid(0f, HANGAR_Y - 0.3f, (HANGAR_BACK + HANGAR_FRONT) / 2f, 2f * SIDE, 0.33f, LENGTH);

            // The right side is open at the lifts, and the left one has a row of smaller openings.
            b.Wall(SIDE - 0.15f, HANGAR_BACK, SIDE - 0.15f, HANGAR_FRONT, HANGAR_Y, TALL, 0.3f, HULL, lifts.Select(z => (z - HANGAR_BACK, LIFT - 1f, 0f, TALL - 0.8f)).ToArray());
            b.Wall(-SIDE + 0.15f, HANGAR_BACK, -SIDE + 0.15f, HANGAR_FRONT, HANGAR_Y, TALL, 0.3f, HULL, new[] { -40f, -16f, 8f }.Select(z => (z - HANGAR_BACK, 7f, 1.05f, 3.6f)).ToArray());
            b.Wall(-SIDE, HANGAR_BACK, SIDE, HANGAR_BACK, HANGAR_Y, TALL, 0.3f, HULL, (SIDE, 9f, 0f, 5.5f));
            b.Wall(-SIDE, HANGAR_FRONT, SIDE, HANGAR_FRONT, HANGAR_Y, TALL, 0.3f, INSIDE);

            // Beams below the deck, posts along the walls, and lamps
            for (float z = HANGAR_BACK + 5f; z < HANGAR_FRONT; z += 9f)
            {
                if (stairs.Any(s => z > s.Z + STAIRS_DEPTH * 0.35f && z < s.Z + STAIRS_DEPTH + 0.5f))
                    b.Block(0f, CEILING - 0.6f, z, 21.5f, 0.6f, 0.4f, INSIDE);
                else
                    b.Block(0f, CEILING - 0.6f, z, 2f * SIDE - 0.6f, 0.6f, 0.4f, INSIDE);
                float at = z;
                b.Detail(() =>
                {
                    ModelBuilder.Both(s =>
                    {
                        if (s < 0f || lifts.All(lift => Math.Abs(lift - at) > LIFT / 2f))
                            b.Block(s * (SIDE - 0.5f), HANGAR_Y, at, 0.4f, TALL - 0.6f, 0.4f, INSIDE);
                        b.Block(s * 5f, CEILING - 0.75f, at, 2.4f, 0.14f, 0.3f, 0xF6F2DC);
                    });
                });
            }

            // What stands around down there
            var random = new CityRandom(7);
            foreach (var (x, z) in new[] { (-10.6f, -58f), (-10.6f, -52f), (-10.6f, -25f), (-10.6f, 0f), (10.6f, -58f), (10.6f, -52f), (10.6f, 14f), (10.6f, 20f), (-10f, 50f), (9f, 51f), (4f, 52f) })
            {
                float wide = random.Range(1.6f, 2.4f), tall = random.Range(0.9f, 1.6f);
                int color = random.Pick(0x5A6148, 0x6E6A55, 0x4E5A63);
                b.Block(x, HANGAR_Y, z, wide, tall, random.Range(1.5f, 2.6f), color, solid: true, marks: side => side == BlockSide.Top ? null : new[] { ModelBuilder.Rect(0f, tall / 2f, 0.7f, 0.25f, ModelBuilder.YELLOW) });
                if (random.Chance(0.6f))
                    b.Block(x + 0.1f, HANGAR_Y + tall, z, wide * 0.7f, 0.7f, 1.1f, 0x7A7F66, solid: true);
            }
            Tractor(b, -6f, HANGAR_Y + 0.03f, 44f, 150f);

            foreach (var (x, z) in stairs)
                b.Stairs(x, HANGAR_Y + 0.03f, z, STAIRS_WIDTH, DECK_Y - HANGAR_Y - 0.01f, STAIRS_DEPTH, DARK, ModelBuilder.YELLOW);
        }

        /// <summary>
        /// A low yellow car that pulls planes.
        /// </summary>
        private static void Tractor(ModelBuilder b, float x, float y, float z, float yaw)
        {
            b.At(x, y, z, () =>
            {
                b.Block(0f, 0.25f, 0f, 1.7f, 0.5f, 3.2f, ModelBuilder.YELLOW, 1.6f, 3f);
                b.Block(0f, 0.75f, 0.85f, 1.5f, 0.3f, 1.2f, ModelBuilder.YELLOW, 1.4f, 1f);
                b.Block(0f, 0.75f, -0.5f, 0.6f, 0.45f, 0.5f, ModelBuilder.BLACK, 0.6f, 0.3f, -0.1f);
                b.Solid(0f, 0f, 0f, 1.7f, 1f, 3.2f);
                ModelBuilder.Both(s =>
                {
                    foreach (float end in new[] { -1f, 1f })
                        b.Axle(s * 0.78f - 0.13f, 0.32f, end, 10, ModelBuilder.BLACK, (0.32f, 0f), (0.32f, 0.26f));
                });
            }, yaw);
        }

        #endregion

        #region Flight deck

        private static void FlightDeck(ModelBuilder b)
        {
            var marks = new List<Mark>();
            // The team color at the stern, and the number at the bow
            marks.Add(ModelBuilder.Rect(0f, -88.2f, 30f, 2.4f, ModelBuilder.TEAM));
            marks.AddRange(ModelBuilder.Number("17", -1f, 78f, 6f, LINE));

            // The landing strip points a bit to the left.
            V2 from = new V2(1f, -86.5f), to = new V2(-9f, 15f);
            float dx = to.X - from.X, dz = to.Y - from.Y, length = (float)Math.Sqrt(dx * dx + dz * dz);
            dx /= length;
            dz /= length;
            V2 On(float across, float along) => new V2(from.X + dx * along + dz * across, from.Y + dz * along - dx * across);
            Mark Strip(float a1, float l1, float a2, float l2, float width, int color)
            {
                V2 p = On(a1, l1), q = On(a2, l2);
                return ModelBuilder.Line(p.X, p.Y, q.X, q.Y, width, color);
            }
            for (int i = 0; i < 4; i++)
                marks.Add(Strip(-9f, 18f + i * 8f, 9f, 18f + i * 8f, 0.16f, ModelBuilder.BLACK));
            marks.Add(Strip(-9f, 0f, -9f, length, 0.45f, LINE));
            marks.Add(Strip(9f, 0f, 9f, length, 0.45f, LINE));
            marks.Add(Strip(-9f, length, 9f, length, 0.45f, LINE));
            for (float along = 9f; along < length - 4f; along += 9f)
                marks.Add(Strip(0f, along, 0f, along + 5f, 0.5f, ModelBuilder.YELLOW));
            for (int i = -3; i <= 3; i++)
            {
                if (i != 0)
                    marks.Add(Strip(i * 2.3f, 1f, i * 2.3f, 6.5f, 0.9f, LINE));
            }

            // Two tracks that launch planes, with plates behind them that lift against the blast
            foreach (var (x, back) in new[] { (-5.5f, 26f), (3.5f, 34f) })
            {
                marks.Add(ModelBuilder.Line(x, back, x, 86f, 0.9f, 0x3C4144));
                marks.Add(ModelBuilder.Line(x, back, x, 86f, 0.18f, LINE));
                marks.Add(ModelBuilder.Rect(x, back - 4f, 5.6f, 3.4f, 0x6E7476));
                marks.AddRange(ModelBuilder.Row(x - 2f, x + 2f, back - 4f, 3, 0.1f, 3.4f, 0x3C4144));
            }

            // Lifts, and where planes stand
            foreach (float z in lifts)
            {
                marks.Add(ModelBuilder.Rect(16.8f, z, 7f, LIFT, ModelBuilder.YELLOW));
                marks.Add(ModelBuilder.Rect(16.8f, z, 6.6f, LIFT - 0.4f, 0x565C60));
            }
            foreach (var spot in b.Model.PlaneSpots)
            {
                foreach (float sx in new[] { -1f, 1f })
                {
                    foreach (float sz in new[] { -1f, 1f })
                    {
                        float x = spot.X + sx * 6.6f, z = spot.Z + sz * 6.6f;
                        marks.Add(ModelBuilder.Rect(x - sx * 0.8f, z, 1.6f, 0.22f, LINE));
                        marks.Add(ModelBuilder.Rect(x, z - sz * 0.8f, 0.22f, 1.6f, LINE));
                    }
                }
                marks.Add(ModelBuilder.Line(spot.X, spot.Z - 5f, spot.X, spot.Z + 5f, 0.25f, ModelBuilder.YELLOW));
                marks.Add(ModelBuilder.Line(spot.X - 1.2f, spot.Z + 4f, spot.X + 1.2f, spot.Z + 4f, 0.25f, ModelBuilder.YELLOW));
            }
            // Around the island
            marks.Add(ModelBuilder.Line(10.5f, 5f, 10.5f, 26f, 0.25f, ModelBuilder.TEAM));
            foreach (var (x, z) in stairs)
                marks.Add(ModelBuilder.Rect(x, z + 7.3f, STAIRS_WIDTH + 0.5f, 5.4f, Mark.NONE));
            b.Plate(DECK_Y, THICK, outline, DECK, HULL, marks, true);

            foreach (var (x, z) in stairs)
            {
                float half = STAIRS_WIDTH / 2f + 0.35f, low = z + 4.5f, high = z + STAIRS_DEPTH;
                b.Rail(ModelBuilder.YELLOW, new V3(x - half, DECK_Y, high), new V3(x - half, DECK_Y, low), new V3(x + half, DECK_Y, low), new V3(x + half, DECK_Y, high));
            }
            Tractor(b, 18.6f, DECK_Y, -3f, 20f);
        }

        /// <summary>
        /// The walkways along the flight deck, a bit lower, and what holds the deck where it sticks out.
        /// </summary>
        private static void Edges(ModelBuilder b)
        {
            const float Y = DECK_Y - 1.2f, WIDE = 1.5f;
            ModelBuilder.Both(s =>
            {
                bool isRight = s > 0f;
                var parts = isRight
                    ? new[] { (-88f, -74f), (-50.5f, -38f), (-22f, -4f), (-4f, 14f), (14f, 30.5f), (60f, 73f), (74f, 88f) }
                    : new[] { (-88f, -74f), (-58.5f, -40f), (-40f, -20f), (-20f, 1f), (3f, 22f), (22f, 44f), (60f, 73f), (74f, 88f) };
                foreach (var (from, to) in parts)
                {
                    float a = Edge(from, isRight), c = Edge(to, isRight), inner = -0.1f * s;
                    var edges = isRight ? new[] { (from, a + inner, a + WIDE), (to, c + inner, c + WIDE) } : new[] { (from, a - WIDE, a + inner), (to, c - WIDE, c + inner) };
                    b.Plate(Y, 0.14f, edges, FLOOR, DARK, null, true);
                    b.Rail(HOUSE, new V3(a, Y, from), new V3(a + s * (WIDE - 0.06f), Y, from), new V3(c + s * (WIDE - 0.06f), Y, to), new V3(c, Y, to));
                    // The wall between the walkway and the deck, with boxes
                    b.Face(PLATE, new V3(0f, Y, from), new V3(a, Y, from), new V3(c, Y, to), new V3(c, CEILING, to), new V3(a, CEILING, from));
                    b.Detail(() =>
                    {
                        for (float z = from + 2f; z < to - 2f; z += 5.5f)
                            b.Block(Edge(z, isRight) + s * 0.2f, Y, z, 0.4f, 0.85f, 1.3f, (int)z % 2 == 0 ? HOUSE : 0xA8382E);
                    });
                }

                // Slanted plates from the hull up to where the deck ends
                var fairings = isRight ? new[] { (-52f, -38f), (-22f, 2f), (2f, 30f) } : new[] { (-60f, -44.5f), (-35.5f, -20.5f), (-11.5f, 2f), (13f, 30f) };
                foreach (var (from, to) in fairings)
                {
                    V3 a = new V3(s * SIDE, 7.6f, from), c = new V3(s * SIDE, 7.6f, to), d = new V3(Edge(to, isRight), CEILING, to), e = new V3(Edge(from, isRight), CEILING, from);
                    b.Face(PLATE, new V3(0f, 13f, from), a, c, d);
                    b.Face(PLATE, new V3(0f, 13f, from), a, d, e);
                    b.Face(DARK, new V3(s * 15f, 11f, to), a, e, new V3(s * SIDE, CEILING, from));
                    b.Face(DARK, new V3(s * 15f, 11f, from), c, d, new V3(s * SIDE, CEILING, to));
                }
            });
            // Rails next to the lifts, and white rafts below the walkways
            foreach (float z in lifts)
            {
                foreach (float end in new[] { -1f, 1f })
                    b.Block(SIDE + 0.25f, HANGAR_Y - 1f, z + end * (LIFT / 2f - 0.1f), 0.5f, CEILING - HANGAR_Y + 1f, 0.5f, ModelBuilder.YELLOW);
            }
            foreach (float z in new[] { -52f, -28f, -4f, 21f })
                b.Rafts(-Math.Abs(Edge(z, false)) - 0.1f, 10.55f, z, 4, 0f);
        }

        private static void Stern(ModelBuilder b)
        {
            // Ropes and winches are on the open deck behind the hangar.
            V3 At(float z, float away = 0.25f)
            {
                float s = (z - STERN) / (82f - STERN);
                return new V3(Width(s, SIDE, 0.6f, 2f) - away, HANGAR_Y, z);
            }
            float[] steps = { STERN + 0.05f, -81f, -76f, -71f, HANGAR_BACK };
            b.Plate(HANGAR_Y + 0.03f, 0.3f, steps.Select(z => (z, -At(z, 0f).X, At(z, 0f).X)).ToArray(), FLOOR, DARK, null, true);
            ModelBuilder.Both(s =>
            {
                V3 Side(V3 p) => new V3(s * p.X, p.Y, p.Z);
                b.Rail(HOUSE, steps.Reverse().Select(z => Side(At(z))).Concat(new[] { new V3(s > 0f ? 3.9f : -1.1f, HANGAR_Y, STERN + 0.1f) }).ToArray());
                foreach (float z in new[] { -84.5f, -74f })
                    b.Block(s * 10.3f, HANGAR_Y, z, 0.9f, CEILING - HANGAR_Y, 0.9f, HULL, solid: true);
                b.Bollards(s * 8.5f, HANGAR_Y, -80f);
                b.Seat(ModelSeatKind.Passenger, s * 5f, HANGAR_Y, -83.5f, 180f);
            });
            b.Winch(-4.5f, HANGAR_Y, -76f, 1.4f);
            b.Winch(4.5f, HANGAR_Y, -76f, 1.4f);
            // A floating step for boats, and stairs up from it
            b.Block(0f, 0.3f, STERN - 1f, 15f, 0.25f, 2.4f, DARK, top: FLOOR, solid: true);
            b.Stairs(-4.6f, 0.55f, STERN - 0.75f, 1.3f, HANGAR_Y - 0.5f, 5.6f, DARK, ModelBuilder.YELLOW, 90f);
            b.Plate(HANGAR_Y + 0.03f, 0.14f, new[] { (STERN - 1.5f, 0.9f, 3.9f), (STERN + 0.1f, 0.9f, 3.9f) }, FLOOR, DARK, null, true);
            b.Rail(ModelBuilder.YELLOW, new V3(1f, HANGAR_Y, STERN - 1.45f), new V3(3.85f, HANGAR_Y, STERN - 1.45f), new V3(3.85f, HANGAR_Y, STERN + 0.1f));
            // The name plate under the flight deck
            b.Block(0f, 9.6f, -89.6f, 20f, CEILING - 9.6f, 0.4f, HULL, marks: side => side == BlockSide.Back
                ? ModelBuilder.Number("17", 0f, 1.45f, 1.9f, ModelBuilder.WHITE).Concat(new[] { ModelBuilder.Rect(-6f, 1.45f, 5f, 0.9f, ModelBuilder.TEAM), ModelBuilder.Rect(6f, 1.45f, 5f, 0.9f, ModelBuilder.TEAM) }) : null);
            ModelBuilder.Both(s => b.Bar(s * 9.6f, 10f, -89.6f, s * 9.6f, CEILING, -85f, 0.3f, HULL));
            b.Bar(0f, DECK_Y - 0.3f, -90.1f, 0f, DECK_Y + 3f, -90.8f, 0.09f, HOUSE);
            b.Block(0f, DECK_Y + 1.6f, -91.9f, 0.02f, 1.3f, 2.4f, ModelBuilder.TEAM);
        }

        #endregion

        #region Island

        private static void Island(ModelBuilder b)
        {
            const float X = 17.4f, W = 5.8f, FIRST = 16.4f, ROOF = 19.3f;
            // The lower floor, from z = 2 to 24
            b.Block(X, DECK_Y, 13f, W, FIRST - DECK_Y, 22f, HOUSE, top: DECK, solid: true, marks: side =>
            {
                switch (side)
                {
                    case BlockSide.Left:
                        return new[] { -8f, -2f, 7.5f }.SelectMany(z => new[] { ModelBuilder.Rect(z, 1.1f, 1.06f, 2.1f, DARK), ModelBuilder.Rect(z, 1.1f, 0.9f, 1.95f, PLATE) })
                            .Concat(ModelBuilder.Row(1f, 5f, 2f, 4, 0.6f, 0.45f, ModelBuilder.GLASS)).Concat(new[] { ModelBuilder.Rect(0f, 3f, 22f, 0.35f, ModelBuilder.TEAM) });
                    case BlockSide.Right:
                        return ModelBuilder.Row(-8f, 8f, 1.9f, 9, 0.6f, 0.45f, ModelBuilder.GLASS).Concat(new[] { ModelBuilder.Rect(0f, 3f, 22f, 0.35f, ModelBuilder.TEAM) });
                    default:
                        return new[] { ModelBuilder.Rect(0f, 3f, W, 0.35f, ModelBuilder.TEAM) };
                }
            });
            b.Stairs(X - 1.9f, DECK_Y, -2.4f, 1.3f, FIRST - DECK_Y + 0.02f, 4.5f, DARK, HOUSE);
            float left = X - W / 2f, right = X + W / 2f;
            b.Rail(HOUSE, new V3(left + 1.75f, FIRST, 2.1f), new V3(right - 0.1f, FIRST, 2.1f), new V3(right - 0.1f, FIRST, 14f));
            b.Rail(HOUSE, new V3(left + 0.3f, FIRST, 2.1f), new V3(left + 0.1f, FIRST, 2.1f), new V3(left + 0.1f, FIRST, 14f));

            // The bridge: z from 14 to 23.5
            const float REAR = 14f, FRONT = 23.5f, TALL = ROOF - FIRST;
            b.Wall(left + 0.1f, FRONT, right - 0.1f, FRONT, FIRST, TALL, 0.16f, HOUSE, Enumerable.Range(0, 4).Select(i => (0.85f + i * 1.3f, 1.08f, 1.1f, 2.15f)).ToArray());
            foreach (float x in new[] { left + 0.1f, right - 0.1f })
                b.Wall(x, REAR, x, FRONT, FIRST, TALL, 0.16f, HOUSE, Enumerable.Range(0, 5).Select(i => (2f + i * 1.55f, 1.3f, 1.1f, 2.15f)).ToArray());
            b.Wall(left + 0.1f, REAR, right - 0.1f, REAR, FIRST, TALL, 0.16f, HOUSE, (0.9f, 1.05f, 0.03f, 2.1f));
            b.Block(X, ROOF, (REAR + FRONT) / 2f + 0.1f, W + 0.5f, 0.2f, FRONT - REAR + 0.9f, DARK, solid: true);
            b.Block(X, FIRST, FRONT - 1.1f, 4.6f, 1f, 0.8f, DARK, 4.6f, 0.5f, 0.1f, 0x3F474B, true, marks: side => side == BlockSide.Top ? ModelBuilder.Row(-1.9f, 1.9f, 0f, 5, 0.55f, 0.3f, 0x4E8F9C) : null);
            b.Block(X + 1.4f, FIRST, REAR + 2.6f, 1.4f, 0.9f, 2.2f, DARK, top: 0xC7C9B8, solid: true);
            b.Seat(ModelSeatKind.Driver, X - 0.4f, FIRST, FRONT - 2.1f);
            b.Seat(ModelSeatKind.Passenger, X - 1.9f, FIRST, 10f, -90f);
            b.Seat(ModelSeatKind.Passenger, X - 1.9f, FIRST, 7f, -90f);

            // The highest floor looks over the flight deck.
            b.Block(X, ROOF + 0.2f, 18.4f, W - 0.4f, 2.5f, 8.4f, HOUSE, W + 0.4f, 9f, 0f, DARK, true, marks: side => side == BlockSide.Top || side == BlockSide.Bottom ? null
                : ModelBuilder.Row(side == BlockSide.Front || side == BlockSide.Back ? -2f : -3.4f, side == BlockSide.Front || side == BlockSide.Back ? 2f : 3.4f, 1.6f, side == BlockSide.Front || side == BlockSide.Back ? 4 : 6, 1.08f, 0.95f, ModelBuilder.GLASS));
            float top = ROOF + 2.7f;
            b.Rail(HOUSE, new V3(left, top, 14.2f), new V3(left, top, 22.7f), new V3(right, top, 22.7f), new V3(right, top, 14.2f));

            // The funnel, with a walkway next to it
            b.Block(X + 1f, FIRST, 7.5f, 3.1f, 4.6f, 7f, HOUSE, 2.6f, 5.8f, -0.5f, solid: true, hasBottom: false, marks: side =>
                side == BlockSide.Left || side == BlockSide.Right ? ModelBuilder.Number("17", 0f, 2.5f, 2.6f, ModelBuilder.WHITE) : null);
            b.Block(X + 1f, FIRST + 4.6f, 7f, 2.6f, 0.9f, 5.8f, ModelBuilder.TEAM, 2.5f, 5.6f, -0.1f, hasBottom: false, solid: true);
            b.Block(X + 1f, FIRST + 5.5f, 6.9f, 2.5f, 1f, 5.6f, ModelBuilder.BLACK, 2.35f, 5.2f, -0.12f, hasBottom: false, solid: true);
            foreach (float z in new[] { 5.1f, 6.8f, 8.5f })
                b.Round(X + 1f, FIRST + 6.4f, z, 10, ModelBuilder.GUN, (0.62f, 0f), (0.62f, 0.9f), (0.5f, 0.9f), (0.5f, 0.3f));

            // The mast
            const float Z = 16.6f;
            b.Block(X, top, Z, 2.6f, 2.6f, 2.8f, HOUSE, 1.8f, 1.9f, 0f, DARK, true);
            b.Block(X, top + 2.6f, Z, 3.4f, 0.16f, 3.4f, DARK);
            foreach (float sx in new[] { -1f, 1f })
            {
                foreach (float sz in new[] { -1f, 1f })
                    b.Bar(new V3(X + sx * 0.8f, top + 2.7f, Z + sz * 0.8f), new V3(X + sx * 0.25f, top + 10f, Z + sz * 0.25f), 0.2f, 0.2f, HOUSE);
            }
            b.Detail(() =>
            {
                for (int i = 0; i < 5; i++)
                {
                    float w1 = CityMath.Lerp(0.8f, 0.25f, i / 5f), w2 = CityMath.Lerp(0.8f, 0.25f, (i + 1f) / 5f), y1 = top + 2.7f + i * 1.46f, y2 = y1 + 1.46f;
                    ModelBuilder.Both(s =>
                    {
                        b.Bar(X + s * w1, y1, Z + w1, X + s * w2, y2, Z - w2, 0.08f, HOUSE, false);
                        b.Bar(X + s * w1, y1, Z + s * w1, X - s * w2, y2, Z + s * w2, 0.08f, HOUSE, false);
                    });
                }
                ModelBuilder.Both(s =>
                {
                    b.Bar(X + s * 3.6f, top + 7.3f, Z, X + s * 3.6f, top + 9.2f, Z, 0.06f, ModelBuilder.BLACK);
                    b.Bar(X + s * 2.4f, top + 7.3f, Z, X + s * 2.4f, top + 8.6f, Z, 0.06f, ModelBuilder.BLACK);
                    b.Round(X + s * 3f, top + 7.35f, Z, 8, ModelBuilder.WHITE, (0.2f, 0f), (0.2f, 0.45f), (0.06f, 0.65f));
                });
                foreach (float z in new[] { 15f, 18f, 21f })
                    b.Bar(right - 0.3f, top, z, right + 0.5f, top + 4.5f, z, 0.04f, ModelBuilder.BLACK);
            });
            b.Bar(X - 3.7f, top + 7.2f, Z, X + 3.7f, top + 7.2f, Z, 0.16f, HOUSE);
            b.Bar(X, top + 10f, Z, X, top + 13.5f, Z, 0.14f, HOUSE);
            b.Block(X, top + 8.6f, Z - 1.6f, 0.02f, 1.3f, 2.3f, ModelBuilder.TEAM);
            b.Radar("radar", X, top + 2.75f, Z + 1.1f, 3.4f, 1.2f, HOUSE);
            b.Round(X, top, 20.8f, 10, HOUSE, (0.9f, 0f), (0.7f, 0.9f));
            b.Radar("radar_big", X, top + 0.9f, 20.8f, 5f, 2.1f, 0xB9BFBD);
            ModelBuilder.Both(s => b.Round(X + s * 1.9f, ROOF + 2.7f, 15f, 12, ModelBuilder.WHITE, (0.5f, 0f), (0.75f, 0.3f), (0.8f, 0.75f), (0.62f, 1.2f), (0.25f, 1.45f)));
        }

        private static void Guns(ModelBuilder b)
        {
            foreach (var (name, x, z, yaw) in new[] { ("gun_front_right", 15.6f, 63.5f, 50f), ("gun_front_left", -15.6f, 63.5f, -50f), ("gun_back_right", 17.6f, -78f, 130f), ("gun_back_left", -17.6f, -78f, -130f) })
            {
                float s = Math.Sign(x);
                const float Y = 10.9f;
                // A round platform on a foot that grows out of the hull
                float wall = z > 0f ? 11.6f : 10.3f, width = Math.Abs(x) - wall;
                b.Block(s * (wall + width / 2f), Y - 3.2f, z, width, 3f, 2f, PLATE, width, 3.6f);
                b.Round(x, Y - 0.25f, z, 14, HULL, (2.1f, -0.9f), (2.5f, 0f), (2.5f, 0.25f));
                b.Solid(x, Y - 0.4f, z, 4f, 0.4f, 4f);
                b.AutoCannon(name, x, Y, z, yaw, HOUSE, 1.25f);
            }
        }

        #endregion
    }
}

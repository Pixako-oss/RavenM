using System;
using System.Collections.Generic;
using System.Linq;
using RavenM.Cities;

namespace RavenM.Vehicles
{
    /// <summary>
    /// Things that the large gun ships share.
    /// </summary>
    public partial class ModelBuilder
    {
        /// <summary>
        /// The deck of a hull whose highest level is its edge.
        /// </summary>
        /// <param name="flat">Up to where the deck is level. The marks have to be on that part.</param>
        public void ShipDeck(Func<int, int, V3> spot, int steps, int level, int color, float flat, IList<Mark> marks)
        {
            for (int i = 0; i < steps; i++)
            {
                V3 a = spot(i, level), c = spot(i + 1, level), along = c - a;
                along.X = 0f;
                float length = along.Length;
                var here = a.Z < flat ? marks.Select(m => new Mark { Color = m.Color, Shape = m.Shape.Select(p => new V2(p.X, p.Y - a.Z)).ToArray() }) : null;
                Sheet(color, new V3(0f, -99f, a.Z), new V3(0f, a.Y, a.Z), new V3(1f, 0f, 0f), along.Normalized,
                    new[] { new V2(-a.X, 0f), new V2(a.X, 0f), new V2(c.X, length), new V2(-c.X, length) }, here);
            }
        }

        /// <summary>
        /// A number on both sides of a bent hull. It hangs 6 cm in front of it, and is only there from close up.
        /// </summary>
        public void HullNumber(string text, Func<int, int, V3> spot, int steps, int lower, int higher, float z, float y, float height)
        {
            Detail(() => Both(s =>
            {
                V3 inside = new V3(0f, y, z);
                foreach (var mark in Number(text, 0f, 0f, height, WHITE))
                {
                    float from = mark.Shape.Min(p => p.X), to = mark.Shape.Max(p => p.X), low = mark.Shape.Min(p => p.Y), high = mark.Shape.Max(p => p.Y);
                    V3 P(float along, float up) => HullSpot(spot, steps, lower, higher, s, z + s * along, y + up) + new V3(s * 0.06f, 0f, 0f);
                    Face(WHITE, inside, P(from, low), P(to, low), P(to, high));
                    Face(WHITE, inside, P(from, low), P(to, high), P(from, high));
                }
            }));
        }

        /// <summary>
        /// A turret with several big guns next to each other. Its crew is inside.
        /// </summary>
        public void GunHouse(string name, float x, float y, float z, float yaw, int guns, float scale, int color, int dark)
        {
            Part(name, x, y, z, () =>
            {
                const float APART = 1.2f;
                float s = scale, wide = (1.5f + guns * 1.05f) * s;
                Block(0f, 0f, -0.5f * s, wide * 0.9f, 0.45f * s, 4.3f * s, dark);
                Block(0f, 0.45f * s, -0.7f * s, wide, 1.55f * s, 5f * s, color, wide * 0.86f, 3.4f * s, -0.6f * s, solid: true, marks: side =>
                    side == BlockSide.Front ? Row(-(guns - 1) / 2f * APART * s, (guns - 1) / 2f * APART * s, 0.85f * s, guns, 0.72f * s, 1.5f * s, BLACK)
                    : side == BlockSide.Right || side == BlockSide.Left ? new[] { Rect((side == BlockSide.Right ? -1f : 1f) * 0.9f * s, 0.7f * s, 1f * s, 0.6f * s, TEAM) }
                    : side == BlockSide.Back ? new[] { Rect(0f, 0.7f * s, 1f * s, 1f * s, dark), Rect(0f, 0.7f * s, 0.86f * s, 0.86f * s, color) } : null);
                // The eyes of the rangefinder stick out on both sides.
                Both(side =>
                {
                    Block(side * (wide * 0.47f + 0.15f * s), 0.95f * s, -2.3f * s, 0.55f * s, 0.55f * s, 0.7f * s, color, 0.45f * s, 0.6f * s);
                    Block(side * (wide * 0.47f + 0.2f * s), 1.08f * s, -1.94f * s, 0.3f * s, 0.28f * s, 0.06f * s, GLASS);
                });
                Detail(() =>
                {
                    Both(side => Round(side * wide * 0.27f, 2f * s, -1.9f * s, 8, dark, (0.26f * s, 0f), (0.22f * s, 0.14f * s)));
                    Block(0f, 2f * s, -1.1f * s, 0.5f * s, 0.1f * s, 1.1f * s, dark);
                    Ladder(wide * 0.3f, 0.3f * s, -3.2f * s, 1.5f * s, dark);
                });
                // Nobody's head sticks out of a small one.
                Seat(ModelSeatKind.Gunner, 0f, Math.Min(-0.2f * s, 2f * s - 1.95f), -0.8f * s, isEnclosed: true, turret: name, gun: name + "_gun");
                Part(name + "_gun", 0f, 1.2f * s, 0.55f * s, () =>
                {
                    for (int i = 0; i < guns; i++)
                    {
                        float at = (i - (guns - 1) / 2f) * APART * s;
                        // A bag around the foot keeps the water out.
                        Barrel(at, 0f, 0.2f * s, 8, dark, (0.34f * s, 0f), (0.36f * s, 0.75f * s), (0.24f * s, 1.15f * s));
                        Barrel(at, 0f, 1.3f * s, 10, color, (0.2f * s, 0f), (0.19f * s, 1.5f * s), (0.14f * s, 1.55f * s), (0.11f * s, 5f * s), (0.14f * s, 5.02f * s), (0.14f * s, 5.3f * s));
                        Barrel(at, 0f, 6.61f * s, 10, BLACK, (0.085f * s, 0f), (0.085f * s, 0.01f));
                        Muzzle(at, 0f, 7.1f * s);
                    }
                }, pitch: 4f);
            }, yaw);
        }

        /// <summary>
        /// A bridge that people can walk into, with the seat of the driver and a wing outside on each side.
        /// </summary>
        /// <param name="half">Half of its width</param>
        /// <param name="wing">How far the wings reach from the middle</param>
        public void Bridge(float y, float half, float rear, float front, float tall, float wing, int color, int dark, int floor)
        {
            const float STEP = 1.14f, THICK = 0.14f;
            float length = front - rear;
            int count = (int)((2f * half - 0.2f) / STEP);
            Wall(-half, front, half, front, y, tall, THICK, color, Enumerable.Range(0, count).Select(i => (half + (i - (count - 1) / 2f) * STEP, 0.94f, 1.15f, 2.05f)).ToArray());
            Both(s =>
            {
                var holes = new List<(float, float, float, float)> { (1.1f, 1f, 0.05f, 2.05f) };
                for (float along = 3.2f; along < length - 0.7f; along += 1.4f)
                    holes.Add((along, 1.15f, 1.15f, 2.05f));
                Wall(s * half, rear, s * half, front, y, tall, THICK, color, holes.ToArray());
                // The wing
                float inner = s * (half - 0.05f), outer = s * wing, last = rear + 3.2f, first = rear - 0.3f;
                var edge = (Math.Min(inner, outer), Math.Max(inner, outer));
                Plate(y + 0.02f, 0.16f, new[] { (first, edge.Item1, edge.Item2), (last, edge.Item1, edge.Item2) }, floor, color, null, true);
                Rail(color, new V3(s * (half + 0.25f), y, last - 0.06f), new V3(s * (wing - 0.06f), y, last - 0.06f), new V3(s * (wing - 0.06f), y, first + 0.06f), new V3(s * (half + 0.25f), y, first + 0.06f));
                Bar(s * half, y - 1.7f, rear + 1.4f, outer - s * 0.3f, y - 0.1f, rear + 1.4f, 0.16f, color);
                Detail(() =>
                {
                    Round(s * (wing - 0.5f), y, last - 0.5f, 8, dark, (0.08f, 0f), (0.08f, 1.05f));
                    Barrel(s * (wing - 0.5f), y + 1.25f, last - 0.65f, 10, dark, (0.16f, 0f), (0.24f, 0.3f));
                    Barrel(s * (wing - 0.5f), y + 1.25f, last - 0.345f, 10, 0xF4EFC9, (0.2f, 0f), (0.2f, 0.01f));
                });
            });
            Wall(-half, rear, half, rear, y, tall, THICK, color, (half, 1f, 0.05f, 2.05f));
            Block(0f, y + tall, (front + rear) / 2f, 2f * half + 0.5f, 0.2f, length + 0.7f, color, 2f * half + 0.1f, length + 0.3f, 0f, dark, true);
            Block(0f, y + 0.16f, front + 0.1f, 2f * half + 0.1f, 0.45f, 0.1f, TEAM);
            // Inside
            Block(0f, y, front - 1.1f, 2f * half - 1.6f, 1f, 0.75f, dark, 2f * half - 1.6f, 0.5f, 0.1f, 0x3F474B, true,
                marks: side => side == BlockSide.Top ? Row(-half + 1.2f, half - 1.2f, 0f, 6, 0.55f, 0.3f, 0x4E8F9C) : null);
            Block(half - 1.3f, y, rear + 2.6f, 1.2f, 0.9f, 1.4f, dark, top: 0xC7C9B8, solid: true);
            Seat(ModelSeatKind.Driver, 0f, y, front - 2f);
        }

        /// <summary>
        /// A funnel that leans back, with a band in the color of the team and pipes in its top.
        /// </summary>
        public void Funnel(float x, float y, float z, float width, float height, float depth, int color)
        {
            float low = height * 0.6f, band = height * 0.16f, lean = height * 0.05f;
            Block(x, y, z, width, low, depth, color, width * 0.88f, depth * 0.88f, -lean * 2f, solid: true);
            z -= lean * 2f;
            Block(x, y + low, z, width * 0.88f, band, depth * 0.88f, TEAM, width * 0.85f, depth * 0.85f, -lean * 0.6f, hasBottom: false, solid: true);
            z -= lean * 0.6f;
            Block(x, y + low + band, z, width * 0.85f, height - low - band, depth * 0.85f, BLACK, width * 0.8f, depth * 0.78f, -lean * 0.8f, hasBottom: false, solid: true);
            z -= lean * 0.8f;
            Block(x, y + height - 0.05f, z, width * 0.86f, 0.18f, depth * 0.84f, GUN);
            foreach (float along in new[] { -0.24f, 0f, 0.24f })
                Both(s => Round(x + s * width * 0.18f, y + height + 0.1f, z + along * depth, 8, GUN, (width * 0.11f, 0f), (width * 0.11f, 0.7f), (width * 0.08f, 0.7f), (width * 0.08f, 0.3f)));
            Detail(() => Both(s =>
            {
                Bar(x + s * width * 0.46f, y + 0.1f, z + lean * 3f + depth * 0.5f, x + s * width * 0.36f, y + height + 1f, z + depth * 0.42f, 0.12f, STEEL);
                for (int i = 0; i < 3; i++)
                    Vent(x + s * (width / 2f + 0.3f), y, z + (i - 0.6f) * depth * 0.3f, color, s * 90f);
            }));
        }

        /// <summary>
        /// Looks for ships from the top of a tower: a round house with two long arms. A part of its own that doesn't turn.
        /// </summary>
        public void Rangefinder(float x, float y, float z, float width, int color, int dark)
        {
            Round(x, y, z, 10, dark, (width * 0.16f, 0f), (width * 0.15f, 0.3f));
            Block(x, y + 0.3f, z, width * 0.36f, 1.3f, width * 0.36f, color, width * 0.3f, width * 0.3f, solid: true);
            Axle(x - width / 2f, y + 1f, z + width * 0.05f, 8, color, (0.3f, 0f), (0.3f, 0.5f), (0.2f, 0.55f), (0.2f, width - 0.55f), (0.3f, width - 0.5f), (0.3f, width));
            Both(s => Block(x + s * (width / 2f - 0.25f), y + 0.85f, z + width * 0.05f + 0.3f, 0.3f, 0.3f, 0.05f, GLASS));
        }

        /// <summary>
        /// A mast of four legs that come together, with yards for flags and aerials.
        /// </summary>
        public void Mast(float x, float y, float z, float height, float foot, int color)
        {
            foreach (float sx in new[] { -1f, 1f })
            {
                foreach (float sz in new[] { -1f, 1f })
                    Bar(new V3(x + sx * foot, y, z + sz * foot), new V3(x + sx * foot * 0.28f, y + height * 0.7f, z + sz * foot * 0.28f), 0.16f, 0.16f, color);
            }
            Detail(() =>
            {
                const int PARTS = 5;
                for (int i = 0; i < PARTS; i++)
                {
                    float w1 = CityMath.Lerp(foot, foot * 0.28f, i / (float)PARTS), w2 = CityMath.Lerp(foot, foot * 0.28f, (i + 1f) / PARTS);
                    float y1 = y + height * 0.7f * i / PARTS, y2 = y + height * 0.7f * (i + 1) / PARTS;
                    Both(s =>
                    {
                        Bar(x + s * w1, y1, z + w1, x + s * w2, y2, z - w2, 0.07f, color, false);
                        Bar(x + s * w1, y1, z + s * w1, x - s * w2, y2, z + s * w2, 0.07f, color, false);
                        Bar(x + s * w2, y2, z - w2, x + s * w2, y2, z + w2, 0.07f, color, false);
                    });
                }
                Both(s =>
                {
                    Bar(x + s * 2.9f, y + height * 0.52f, z, x + s * 2.9f, y + height * 0.52f + 1.2f, z, 0.05f, BLACK);
                    Round(x + s * 2.3f, y + height * 0.52f, z, 8, WHITE, (0.16f, 0f), (0.16f, 0.35f), (0.05f, 0.5f));
                });
            });
            Bar(x - 3f, y + height * 0.52f, z, x + 3f, y + height * 0.52f, z, 0.14f, color);
            Bar(x - 1.7f, y + height * 0.66f, z, x + 1.7f, y + height * 0.66f, z, 0.1f, color);
            Bar(x, y + height * 0.7f, z, x, y + height, z, 0.13f, color);
            Block(x, y + height * 0.72f, z - 1f, 0.02f, 1f, 1.6f, TEAM);
        }

        /// <summary>
        /// A boat in its cradle, next to the houses of a ship.
        /// </summary>
        public void ShipBoat(float x, float y, float z, float scale = 1f)
        {
            float s = scale;
            Block(x, y + 0.35f * s, z, 0.9f * s, 0.8f * s, 5f * s, WHITE, 1.9f * s, 6f * s);
            Block(x, y + 1.15f * s, z, 1.95f * s, 0.12f * s, 6.05f * s, 0xC9552E);
            Block(x, y + 1.27f * s, z + 0.5f * s, 1.5f * s, 0.75f * s, 3f * s, 0xC9552E, 1.1f * s, 2.4f * s);
            Detail(() =>
            {
                foreach (float along in new[] { -1.5f, 1.5f })
                    Block(x, y, z + along * s, 1.5f * s, 0.5f * s, 0.25f * s, STEEL);
            });
            Solid(x, y, z, 1.9f * s, 1.9f * s, 5.6f * s);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using RavenM.Cities;

namespace RavenM.Vehicles
{
    /// <summary>
    /// Things that are on more than one vehicle.
    /// </summary>
    public partial class ModelBuilder
    {
        public const int BLACK = 0x25282A;
        public const int STEEL = 0x4A4F52;
        public const int GUN = 0x3A3E41;
        public const int GLASS = 0x223A48;
        public const int WHITE = 0xE4E6E2;
        public const int YELLOW = 0xD9B23C;
        public const int RUST = 0x6B332C;

        /// <summary>
        /// A railing along some spots. People can't walk through it, but jump over it.
        /// </summary>
        public void Rail(int color, params V3[] spots)
        {
            const float HEIGHT = 1.02f, WIDTH = 0.045f;
            for (int i = 1; i < spots.Length; i++)
            {
                V3 from = spots[i - 1], to = spots[i], high = new V3(0f, HEIGHT, 0f);
                float length = (to - from).Length;
                int posts = Math.Max(1, (int)Math.Round(length / 1.9f));
                Detail(() =>
                {
                    Bar(from + high, to + high, WIDTH, WIDTH, color, false);
                    Bar(from + high * 0.52f, to + high * 0.52f, WIDTH * 0.7f, WIDTH * 0.7f, color, false);
                    for (int post = i == 1 ? 0 : 1; post <= posts; post++)
                    {
                        V3 foot = V3.Lerp(from, to, post / (float)posts);
                        Bar(foot, foot + high, WIDTH, WIDTH, color, false);
                    }
                });
                V3 across = V3.Cross(new V3(0f, 1f, 0f), to - from).Normalized * 0.04f;
                SolidPoints(new[] { from - across, from + across, to - across, to + across }.SelectMany(p => new[] { p, p + high }));
            }
        }

        /// <summary>
        /// Stairs that go up towards the front. Solid as a slope.
        /// </summary>
        public void Stairs(float x, float y, float z, float width, float height, float depth, int color, int rail, float yaw = 0f, bool hasRails = true)
        {
            At(x, y, z, () =>
            {
                int steps = (int)Math.Round(height / 0.25f);
                for (int i = 0; i < steps; i++)
                    Block(0f, height * (i + 1) / steps - 0.06f, depth * (i + 0.5f) / steps, width, 0.06f, depth / steps + 0.06f, color);
                Both(side =>
                {
                    float edge = side * (width / 2f + 0.03f);
                    Bar(new V3(edge, -0.02f, 0f), new V3(edge, height - 0.1f, depth), 0.06f, 0.26f, color);
                    if (!hasRails)
                        return;
                    Detail(() =>
                    {
                        Bar(edge, 1f, 0.1f, edge, height + 1f, depth, 0.05f, rail);
                        for (int i = 0; i <= 3; i++)
                            Bar(edge, height * i / 3f, depth * i / 3f + 0.05f, edge, height * i / 3f + 1f, depth * i / 3f + 0.05f, 0.045f, rail, false);
                    });
                });
                float half = width / 2f;
                SolidPoints(new[] { -half, half }.SelectMany(s => new[]
                {
                    new V3(s, 0f, -0.1f), new V3(s, -0.2f, 0.1f), new V3(s, height, depth), new V3(s, height - 0.3f, depth),
                }));
            }, yaw);
        }

        /// <summary>
        /// A ladder on a wall whose front looks towards negative Z.
        /// </summary>
        public void Ladder(float x, float y, float z, float height, int color, float yaw = 0f)
        {
            Detail(() => At(x, y, z, () =>
            {
                Both(side => Bar(side * 0.22f, 0f, -0.12f, side * 0.22f, height, -0.12f, 0.05f, color));
                for (float step = 0.25f; step < height; step += 0.35f)
                    Bar(-0.22f, step, -0.12f, 0.22f, step, -0.12f, 0.035f, color, false);
            }, yaw));
        }

        /// <summary>
        /// Two bollards for ropes.
        /// </summary>
        public void Bollards(float x, float y, float z, float yaw = 0f)
        {
            Detail(() => At(x, y, z, () =>
            {
                Block(0f, 0f, 0f, 0.35f, 0.06f, 0.95f, STEEL);
                foreach (float along in new[] { -0.28f, 0.28f })
                    Round(0f, 0.05f, along, 8, STEEL, (0.11f, 0f), (0.11f, 0.38f), (0.15f, 0.4f), (0.15f, 0.47f));
            }, yaw));
        }

        /// <summary>
        /// Barrels with life rafts, in a cradle.
        /// </summary>
        public void Rafts(float x, float y, float z, int count, float yaw)
        {
            Detail(() => At(x, y, z, () =>
            {
                for (int i = 0; i < count; i++)
                {
                    float along = (i - (count - 1) / 2f) * 1.55f;
                    Block(0f, 0f, along - 0.4f, 0.6f, 0.22f, 0.08f, STEEL);
                    Block(0f, 0f, along + 0.4f, 0.6f, 0.22f, 0.08f, STEEL);
                    Barrel(0f, 0.48f, along - 0.65f, 10, WHITE, (0.2f, 0f), (0.31f, 0.08f), (0.31f, 0.62f), (0.34f, 0.63f), (0.34f, 0.69f), (0.31f, 0.7f), (0.31f, 1.22f), (0.2f, 1.3f));
                }
            }, yaw));
        }

        /// <summary>
        /// A dish that turns on a mast. A part of its own.
        /// </summary>
        public void Radar(string name, float x, float y, float z, float width, float height, int color)
        {
            Part(name, x, y, z, () =>
            {
                Round(0f, 0f, 0f, 8, STEEL, (0.16f, 0f), (0.12f, 0.35f));
                const int PARTS = 6;
                for (int i = 0; i < PARTS; i++)
                {
                    float a = -1f + 2f * i / PARTS, b = -1f + 2f * (i + 1) / PARTS;
                    V3 P(float s, float h) => new V3(s * width / 2f, 0.3f + h * height, (s * s - 1f) * width * 0.12f + 0.1f);
                    V3 back = new V3(0f, height / 2f, -9f), ahead = new V3(0f, height / 2f, 9f);
                    Face(color, back, P(a, 0f), P(b, 0f), P(b, 1f), P(a, 1f));
                    Face(STEEL, ahead, P(a, 0f), P(b, 0f), P(b, 1f), P(a, 1f));
                }
                Bar(0f, 0.3f + height / 2f, -width * 0.12f, 0f, 0.3f + height * 0.4f, width * 0.22f, 0.07f, STEEL);
                Block(0f, 0.25f + height * 0.4f, width * 0.22f, 0.22f, 0.2f, 0.15f, STEEL);
            });
        }

        /// <summary>
        /// A machine gun on a post with a shield. The gunner stands behind it.
        /// </summary>
        public void MachineGun(string name, float x, float y, float z, float yaw, int shield, float post = 1.05f, bool hasSeat = true)
        {
            Round(x, y, z, 8, STEEL, (0.2f, 0f), (0.2f, 0.06f), (0.08f, 0.08f), (0.07f, post - 0.1f));
            Part(name, x, y + post, z, () =>
            {
                Round(0f, -0.12f, 0f, 8, STEEL, (0.11f, 0f), (0.11f, 0.12f));
                Both(side => Block(side * 0.1f, -0.04f, 0f, 0.04f, 0.26f, 0.2f, STEEL));
                if (hasSeat)
                    Seat(ModelSeatKind.Gunner, 0f, -post, -0.95f, turret: name, gun: name + "_gun");
                Part(name + "_gun", 0f, 0.14f, 0f, () =>
                {
                    Block(0f, -0.07f, -0.1f, 0.13f, 0.16f, 0.62f, GUN);
                    Block(0f, 0.09f, -0.12f, 0.1f, 0.03f, 0.3f, STEEL);
                    Barrel(0f, 0.01f, 0.2f, 8, GUN, (0.045f, 0f), (0.045f, 0.45f), (0.026f, 0.46f), (0.026f, 0.98f), (0.04f, 1f), (0.04f, 1.12f));
                    Muzzle(0f, 0.01f, 1.34f);
                    Both(side => Bar(side * 0.05f, 0f, -0.4f, side * 0.08f, 0.02f, -0.56f, 0.035f, BLACK));
                    Block(-0.2f, -0.1f, -0.02f, 0.24f, 0.22f, 0.3f, 0x5A6148);
                    // Two halves with a gap for the barrel
                    Both(side => Block(side * 0.33f, -0.34f, 0.24f, 0.5f, 0.82f, 0.035f, shield, 0.42f, 0.035f, -0.1f, shiftX: -side * 0.03f));
                    Block(0f, -0.34f, 0.24f, 0.17f, 0.24f, 0.035f, shield, 0.17f, 0.035f, -0.03f);
                });
            }, yaw);
        }

        /// <summary>
        /// A small turret with an automatic gun against boats, aimed from inside.
        /// </summary>
        public void AutoCannon(string name, float x, float y, float z, float yaw, int color, float scale = 1f)
        {
            Round(x, y, z, 12, STEEL, (0.95f * scale, 0f), (0.85f * scale, 0.35f * scale));
            Part(name, x, y + 0.35f * scale, z, () =>
            {
                float s = scale;
                Round(0f, 0f, 0f, 12, color, (0.9f * s, 0f), (0.9f * s, 0.14f * s));
                Both(side => Block(side * 0.5f * s, 0.14f * s, -0.05f * s, 0.26f * s, 1.05f * s, 1.15f * s, color, 0.2f * s, 0.6f * s, 0.05f * s, solid: true));
                Block(0f, 0.14f * s, -0.45f * s, 0.8f * s, 0.55f * s, 0.5f * s, color, 0.8f * s, 0.35f * s);
                Seat(ModelSeatKind.Gunner, 0f, -0.2f * s, -0.45f * s, isEnclosed: true, turret: name, gun: name + "_gun");
                Part(name + "_gun", 0f, 0.95f * s, 0.05f * s, () =>
                {
                    Axle(-0.4f * s, 0f, 0f, 10, STEEL, (0.14f * s, 0f), (0.14f * s, 0.8f * s));
                    Block(0f, -0.2f * s, -0.1f * s, 0.5f * s, 0.42f * s, 1f * s, color, 0.4f * s, 0.85f * s);
                    Block(0.34f * s, -0.16f * s, 0f, 0.2f * s, 0.34f * s, 0.55f * s, STEEL);
                    Barrel(0f, 0f, 0.35f * s, 8, GUN, (0.1f * s, 0f), (0.085f * s, 0.5f * s), (0.05f * s, 0.52f * s), (0.045f * s, 1.95f * s), (0.075f * s, 1.97f * s), (0.075f * s, 2.25f * s));
                    Muzzle(0f, 0f, 2.7f * s);
                }, pitch: 3f);
            }, yaw);
        }

        /// <summary>
        /// A rope locker, a fan, a hatch: what stands around on decks.
        /// </summary>
        public void Vent(float x, float y, float z, int color, float yaw = 0f, float scale = 1f)
        {
            Detail(() => At(x, y, z, () =>
            {
                Round(0f, 0f, 0f, 8, color, (0.17f * scale, 0f), (0.17f * scale, 0.5f * scale));
                Block(0f, 0.42f * scale, 0.06f * scale, 0.44f * scale, 0.36f * scale, 0.5f * scale, color, 0.3f * scale, 0.34f * scale, -0.04f * scale,
                    marks: side => side == BlockSide.Front ? new[] { Rect(0f, 0.15f * scale, 0.3f * scale, 0.2f * scale, BLACK) } : null);
            }, yaw));
        }

        /// <summary>
        /// A steel door with a wheel, on a wall whose front looks towards negative Z.
        /// </summary>
        public void Door(float x, float y, float z, int color, float yaw = 0f)
        {
            Detail(() => At(x, y, z, () =>
            {
                Chamfer(0f, 0.15f, 0.8f, 1.85f, 0.07f, color);
                Bar(-0.16f, 1.05f, -0.1f, 0.16f, 1.05f, -0.1f, 0.04f, STEEL);
                Bar(0f, 0.89f, -0.1f, 0f, 1.21f, -0.1f, 0.04f, STEEL);
                foreach (float high in new[] { 0.4f, 1.7f })
                    Block(0.42f, high, -0.04f, 0.1f, 0.14f, 0.1f, STEEL);
            }, yaw));
        }

        private void Chamfer(float x, float y, float width, float height, float depth, int color)
        {
            At(x, y + height / 2f, 0f, () => Block(0f, 0f, 0f, width, depth, height, color, width - 0.08f, height - 0.08f), 0f, 90f);
        }

        /// <summary>
        /// Two lines of chain from the deck to an anchor, and the winch.
        /// </summary>
        public void Winch(float x, float y, float z, float scale = 1f)
        {
            Detail(() => At(x, y, z, () =>
            {
                Block(0f, 0f, 0f, 1.7f * scale, 0.12f, 0.9f * scale, STEEL);
                Axle(-0.75f * scale, 0.42f * scale, 0f, 10, GUN, (0.34f * scale, 0f), (0.34f * scale, 0.1f), (0.2f * scale, 0.11f), (0.2f * scale, 1.4f * scale), (0.34f * scale, 1.41f * scale), (0.34f * scale, 1.5f * scale));
                Block(0f, 0.1f, -0.35f * scale, 0.5f * scale, 0.55f * scale, 0.35f * scale, 0x6E777C);
            }));
        }
    }
}

using System;
using System.Linq;
using RavenM.Cities;

namespace RavenM.Vehicles
{
    /// <summary>
    /// A boat that brings soldiers and a jeep to a beach. Its front is a ramp.
    /// </summary>
    public static class LandingCraft
    {
        private const int HULL = 0x76807F, INSIDE = 0x8B9391, FLOOR = 0x555C5E, DARK = 0x5E6868;

        public const float LENGTH = 15.5f, WIDTH = 5.2f;
        private const float STERN = -7.6f, BOW = 7.1f, WELL = 3.7f, FLOOR_Y = 0.35f, ENGINE_Y = 1.25f, WELL_BACK = -3.1f;

        private static float Top(float z) => 1.95f + 0.55f * CityMath.Smooth(2f, BOW, z);

        public static VehicleModel Build()
        {
            var b = new ModelBuilder("landing_craft", "Landing Craft");

            // The skin: flat below, and bent upwards at the bow so that it slides onto the beach.
            const int STEPS = 12;
            float[] outer = { 1.9f, 2.45f, 2.6f, 2.6f, 2.6f, 2.6f };
            V3 Spot(int step, int level)
            {
                float z = CityMath.Lerp(STERN, BOW, step / (float)STEPS), rise = CityMath.Smooth(1.5f, BOW + 2.5f, z);
                float keel = -1f + 1.45f * rise, top = Top(z);
                float y = level == 0 ? keel : level == 1 ? Math.Max(keel + 0.05f, -0.65f + 0.95f * rise) : level == 2 ? Math.Max(keel + 0.1f, 0.12f + 0.35f * rise)
                    : level == 3 ? CityMath.Lerp(0.3f + 0.35f * rise, top, 0.3f) : level == 4 ? CityMath.Lerp(0.3f, top, 0.68f) : top;
                float x = outer[level] - (level < 2 ? 0f : 0.1f * rise);
                return new V3(x, y, z + (step == 0 ? (level < 2 ? 0.5f : 0f) : 0f));
            }
            b.Hull(STEPS, 5, Spot, (i, level) => level < 2 ? ModelBuilder.RUST : level == 3 && i >= 2 && i <= 4 ? ModelBuilder.TEAM : i % 3 == 1 ? 0x727C7B : HULL);

            // What is solid: the floor, both sides, and the engine at the back
            b.Solid(0f, -0.8f, (STERN + 1f + 4.6f) / 2f, 4.6f, 0.8f + FLOOR_Y, 4.6f - STERN - 1f);
            b.Solid(0f, -0.1f, 5.6f, 4.6f, 0.1f + FLOOR_Y, 3f);
            ModelBuilder.Both(s => b.Solid(s * (WELL / 2f + 0.37f), FLOOR_Y, (WELL_BACK + BOW) / 2f, 0.74f, 1.6f, BOW - WELL_BACK));
            b.Solid(0f, FLOOR_Y, (STERN + WELL_BACK) / 2f, WIDTH, ENGINE_Y - FLOOR_Y, WELL_BACK - STERN);
            ModelBuilder.Both(s => b.Solid(s * 2.5f, ENGINE_Y, (STERN + WELL_BACK) / 2f, 0.2f, 0.7f, WELL_BACK - STERN));
            b.Solid(0f, ENGINE_Y, STERN + 0.08f, WIDTH, 0.7f, 0.16f);

            // The well
            var grip = Enumerable.Range(0, 14).Select(i => ModelBuilder.Rect(0f, WELL_BACK + 0.7f + i * 0.72f, WELL - 0.5f, 0.07f, 0x666E70)).ToList();
            b.Plate(FLOOR_Y, 0.1f, new[] { (WELL_BACK, -WELL / 2f, WELL / 2f), (BOW, -WELL / 2f, WELL / 2f) }, FLOOR, FLOOR, grip);
            const int PARTS = 5;
            ModelBuilder.Both(s =>
            {
                float inner = s * WELL / 2f;
                for (int i = 0; i < PARTS; i++)
                {
                    float z1 = CityMath.Lerp(WELL_BACK, BOW, i / (float)PARTS), z2 = CityMath.Lerp(WELL_BACK, BOW, (i + 1f) / PARTS);
                    V3 behind = new V3(s * 9f, 1f, z1), below = new V3(s * 2.2f, -9f, z1);
                    b.Face(i % 2 == 0 ? INSIDE : 0x858D8B, behind, new V3(inner, FLOOR_Y, z1), new V3(inner, FLOOR_Y, z2), new V3(inner, Top(z2), z2), new V3(inner, Top(z1), z1));
                    b.Face(DARK, below, new V3(inner, Top(z1), z1), new V3(inner, Top(z2), z2), new V3(s * 2.6f, Top(z2), z2), new V3(s * 2.6f, Top(z1), z1));
                }
                b.Face(HULL, new V3(0f, 1f, 0f), new V3(inner, FLOOR_Y - 0.1f, BOW), new V3(s * 2.5f, 0.3f, BOW), new V3(s * 2.52f, Top(BOW), BOW), new V3(inner, Top(BOW), BOW));
                // Ribs, a bench and a rail to hold on to
                b.Detail(() =>
                {
                    for (float z = WELL_BACK + 1f; z < BOW - 1f; z += 1.55f)
                        b.Block(s * (WELL / 2f - 0.05f), FLOOR_Y, z, 0.1f, Top(z) - FLOOR_Y - 0.05f, 0.12f, DARK);
                    b.Bar(s * (WELL / 2f - 0.13f), 1.55f, WELL_BACK + 1f, s * (WELL / 2f - 0.13f), 1.65f, 5f, 0.05f, ModelBuilder.STEEL);
                    // Old tires along the outside
                    for (float z = -5.6f; z < 4f; z += 2.3f)
                    {
                        b.Axle(s * 2.7f - 0.09f, 0.95f, z, 10, ModelBuilder.BLACK, (0.26f, 0f), (0.36f, 0.05f), (0.36f, 0.13f), (0.26f, 0.18f));
                        b.Bar(s * 2.68f, 1.25f, z, s * 2.55f, Top(z) + 0.02f, z, 0.03f, 0xB8A57C);
                    }
                });
                b.Block(s * (WELL / 2f - 0.28f), FLOOR_Y + 0.42f, 0.2f, 0.46f, 0.06f, 5.4f, 0x8A6F4D);
                for (int i = 0; i < 4; i++)
                    b.Block(s * (WELL / 2f - 0.28f), FLOOR_Y, -2.2f + i * 1.6f, 0.4f, 0.42f, 0.07f, DARK);
                // The sides of the back
                b.Block(s * 2.5f, ENGINE_Y, (STERN + WELL_BACK) / 2f, 0.16f, 0.7f, WELL_BACK - STERN, HULL, top: DARK);
                // Arms that hold the ramp
                b.Block(s * 2.23f, Top(BOW) - 0.05f, 6.2f, 0.42f, 0.5f, 1.2f, HULL, 0.34f, 0.6f, -0.2f);
                b.Axle(s * 2.23f - 0.14f, Top(BOW) + 0.5f, 6.1f, 10, ModelBuilder.STEEL, (0.18f, 0f), (0.18f, 0.28f));
            });

            // The deck over the engine
            b.Plate(ENGINE_Y, 0.08f, new[] { (STERN + 0.05f, -2.5f, 2.5f), (WELL_BACK, -2.5f, 2.5f) }, FLOOR, DARK,
                new[] { ModelBuilder.Rect(0f, -6.7f, 1.9f, 0.9f, DARK) }.Concat(ModelBuilder.Row(-0.7f, 0.7f, -6.7f, 7, 0.09f, 0.7f, ModelBuilder.BLACK)).ToList());
            b.Block(0f, ENGINE_Y, STERN + 0.04f, WIDTH - 0.1f, 0.7f, 0.16f, HULL, top: DARK,
                marks: side => side == BlockSide.Back ? ModelBuilder.Number("27", -1.5f, 0.36f, 0.5f, ModelBuilder.WHITE).Concat(new[] { ModelBuilder.Rect(1.4f, 0.36f, 1.3f, 0.42f, ModelBuilder.TEAM) }) : null);
            V3 wall = new V3(0f, 0.8f, -9f);
            b.Face(INSIDE, wall, new V3(-WELL / 2f, FLOOR_Y, WELL_BACK), new V3(WELL / 2f, FLOOR_Y, WELL_BACK), new V3(WELL / 2f, ENGINE_Y, WELL_BACK), new V3(-WELL / 2f, ENGINE_Y, WELL_BACK));
            // Two steps up to it
            b.Block(0.95f, FLOOR_Y, WELL_BACK + 0.48f, 0.9f, 0.3f, 0.32f, DARK, solid: true);
            b.Block(0.95f, FLOOR_Y, WELL_BACK + 0.16f, 0.9f, 0.6f, 0.32f, DARK, solid: true);

            Wheelhouse(b);

            // Gunners stand in half round shields on both sides.
            ModelBuilder.Both(s =>
            {
                float x = s * 1.72f, z = -3.95f;
                b.At(x, ENGINE_Y, z, () =>
                {
                    const int SIDES = 7;
                    for (int i = 0; i < SIDES; i++)
                    {
                        float a = -100f + 200f * i / SIDES, c = -100f + 200f * (i + 1) / SIDES;
                        V3 P(float angle, float r, float y) => new V3(CityMath.Sin(angle) * r, y, CityMath.Cos(angle) * r);
                        V3 middle = P((a + c) / 2f, 0.77f, 0.45f);
                        int paint = i == 3 ? ModelBuilder.TEAM : HULL;
                        b.Face(paint, middle, P(a, 0.8f, 0f), P(c, 0.8f, 0f), P(c, 0.8f, 0.95f), P(a, 0.8f, 0.95f));
                        b.Face(INSIDE, middle, P(a, 0.74f, 0f), P(c, 0.74f, 0f), P(c, 0.74f, 0.95f), P(a, 0.74f, 0.95f));
                        b.Face(DARK, middle, P(a, 0.74f, 0.95f), P(c, 0.74f, 0.95f), P(c, 0.8f, 0.95f), P(a, 0.8f, 0.95f));
                    }
                    foreach (float end in new[] { -100f, 100f })
                    {
                        V3 P(float r, float y) => new V3(CityMath.Sin(end) * r, y, CityMath.Cos(end) * r);
                        b.Face(DARK, P(0.77f, 0.45f) + new V3(0f, 0f, 0.5f), P(0.74f, 0f), P(0.8f, 0f), P(0.8f, 0.95f), P(0.74f, 0.95f));
                    }
                }, s * 20f);
                b.MachineGun(s > 0f ? "gun_right" : "gun_left", x, ENGINE_Y, z + 0.35f, s * 15f, DARK);
            });

            // The ramp is built as if it lay open.
            b.Part("ramp", 0f, FLOOR_Y - 0.02f, BOW + 0.02f, () =>
            {
                const float HEIGHT = 2.75f, W = 4.3f;
                b.Block(0f, -0.08f, HEIGHT / 2f, W, 0.16f, HEIGHT, HULL, solid: true, marks: side =>
                    side == BlockSide.Top ? Enumerable.Range(0, 7).Select(i => ModelBuilder.Rect(0f, -1.1f + i * 0.37f, W - 0.7f, 0.1f, DARK))
                    : side == BlockSide.Bottom ? new[] { ModelBuilder.Rect(0f, 0.35f, W - 0.5f, 0.5f, ModelBuilder.TEAM) }.Concat(ModelBuilder.Number("27", 0f, -0.5f, 0f + 0.7f, ModelBuilder.WHITE).Select(Mirror)) : null);
                ModelBuilder.Both(s => b.Block(s * (W / 2f - 0.1f), 0.08f, HEIGHT / 2f, 0.14f, 0.16f, HEIGHT - 0.3f, DARK));
                b.Block(0f, -0.14f, HEIGHT, W - 0.3f, 0.2f, 0.18f, ModelBuilder.STEEL);
                b.Detail(() =>
                {
                    for (int i = -2; i <= 2; i++)
                        b.Block(i * 0.85f, -0.15f, HEIGHT / 2f, 0.1f, 0.08f, HEIGHT - 0.5f, DARK);
                });
            }, pitch: 78f);

            b.Seat(ModelSeatKind.Passenger, -1.3f, FLOOR_Y, 4.4f);
            b.Seat(ModelSeatKind.Passenger, 1.3f, FLOOR_Y, 4.4f);
            b.Seat(ModelSeatKind.Passenger, 0f, FLOOR_Y, 3.6f);
            b.Seat(ModelSeatKind.Passenger, -1.3f, FLOOR_Y, 2.6f);
            b.Seat(ModelSeatKind.Passenger, 1.3f, FLOOR_Y, 2.6f);
            b.Seat(ModelSeatKind.Passenger, 0f, FLOOR_Y, 1.8f);
            b.Seat(ModelSeatKind.Passenger, -1.3f, FLOOR_Y, 0.8f);
            b.Seat(ModelSeatKind.Passenger, 1.3f, FLOOR_Y, 0.8f);
            return b.Finish();
        }

        private static void Wheelhouse(ModelBuilder b)
        {
            const float Z = -5.15f, W = 1.7f, D = 1.6f;
            b.At(0f, ENGINE_Y, Z, () =>
            {
                b.Seat(ModelSeatKind.Driver, 0f, 0.25f, 0.05f);
                b.Block(0f, 0f, 0f, W, 0.25f, D, DARK, solid: true);
                // Walls up to the chest, and a roof on posts
                b.Wall(-W / 2f, D / 2f, W / 2f, D / 2f, 0f, 2.25f, 0.07f, HULL, (W / 2f, W - 0.5f, 1.35f, 2f));
                ModelBuilder.Both(s => b.Wall(s * W / 2f, -D / 2f, s * W / 2f, D / 2f, 0f, 2.25f, 0.07f, HULL, (0.25f, 0.9f, 0.3f, 2f), (1.12f, 0.6f, 1.35f, 2f)));
                b.Block(0f, 2.25f, -0.05f, W + 0.2f, 0.09f, D + 0.3f, DARK, top: ModelBuilder.TEAM, solid: true);
                // The wheel, and the panel it is on
                b.Block(0f, 0.25f, 0.58f, 1.1f, 0.85f, 0.3f, ModelBuilder.STEEL, 1.1f, 0.16f, 0.06f);
                b.Detail(() => b.At(0f, 1.15f, 0.42f, () =>
                {
                    for (int i = 0; i < 10; i++)
                        b.Bar(CityMath.Sin(i * 36f) * 0.2f, CityMath.Cos(i * 36f) * 0.2f, 0f, CityMath.Sin(i * 36f + 36f) * 0.2f, CityMath.Cos(i * 36f + 36f) * 0.2f, 0f, 0.035f, ModelBuilder.BLACK, false);
                    b.Bar(-0.2f, 0f, 0f, 0.2f, 0f, 0f, 0.03f, ModelBuilder.BLACK, false);
                    b.Bar(0f, 0f, 0f, 0f, -0.15f, 0.2f, 0.05f, ModelBuilder.BLACK, false);
                }, 0f, 20f));
                // A mast with a lamp, a flag and a radio
                b.Bar(0.5f, 2.3f, -0.5f, 0.5f, 4.1f, -0.5f, 0.07f, ModelBuilder.STEEL);
                b.Bar(0.1f, 3.5f, -0.5f, 0.9f, 3.5f, -0.5f, 0.05f, ModelBuilder.STEEL);
                b.Block(0.5f, 4.1f, -0.5f, 0.14f, 0.16f, 0.14f, ModelBuilder.WHITE);
                b.Block(0.5f, 3.62f, -0.95f, 0.02f, 0.42f, 0.75f, ModelBuilder.TEAM);
                b.Detail(() =>
                {
                    b.Bar(-0.6f, 2.3f, -0.6f, -0.72f, 4.6f, -0.85f, 0.025f, ModelBuilder.BLACK);
                    b.Round(-0.45f, 2.34f, 0.45f, 8, ModelBuilder.STEEL, (0.05f, 0f), (0.05f, 0.15f));
                    b.Barrel(-0.45f, 2.6f, 0.32f, 10, ModelBuilder.STEEL, (0.12f, 0f), (0.17f, 0.22f));
                    b.Barrel(-0.45f, 2.6f, 0.545f, 10, 0xF4EFC9, (0.15f, 0f), (0.15f, 0.01f));
                });
            });
            // Behind the wheelhouse: exhausts, a ring to swim with, and bollards
            b.Detail(() =>
            {
                ModelBuilder.Both(s =>
                {
                    b.Round(s * 1.35f, ENGINE_Y, -6.8f, 8, ModelBuilder.STEEL, (0.12f, 0f), (0.12f, 1.1f), (0.09f, 1.1f));
                    b.Bollards(s * 2.05f, ENGINE_Y, -7.05f);
                });
                b.At(0f, ENGINE_Y + 1.1f, -6.02f, () =>
                {
                    for (int i = 0; i < 12; i++)
                        b.Bar(new V3(CityMath.Sin(i * 30f) * 0.3f, CityMath.Cos(i * 30f) * 0.3f, 0f), new V3(CityMath.Sin(i * 30f + 30f) * 0.3f, CityMath.Cos(i * 30f + 30f) * 0.3f, 0f), 0.13f, 0.1f,
                            i % 3 == 0 ? ModelBuilder.WHITE : 0xC9552E, false);
                });
            });
        }

        /// <summary>
        /// For the side of the ramp that is below when it lies open.
        /// </summary>
        private static Mark Mirror(Mark mark)
        {
            return new Mark { Color = mark.Color, Shape = mark.Shape.Select(p => new V2(-p.X, p.Y)).ToArray() };
        }
    }
}

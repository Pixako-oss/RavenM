using System;
using System.Linq;
using RavenM.Cities;

namespace RavenM.Vehicles
{
    /// <summary>
    /// A long gun on tracks. Shoots far, but has thin armor.
    /// </summary>
    public static class MobileArtillery
    {
        private const int BODY = 0x6F7355, LIGHT = 0x7B7F60, DARK = 0x565A43, TRACK = 0x2E2F2D, TIRE = 0x3A3B38;

        public static VehicleModel Build()
        {
            var b = new ModelBuilder("mobile_artillery", "Mobile Artillery");

            // The hull, with its front on the right of this list
            b.Block(0f, 0.45f, 0f, 1.95f, 0.75f, 6.1f, DARK, 1.95f, 6.5f, 0.1f, solid: true);
            b.Block(0f, 1.2f, -0.55f, 3.1f, 0.55f, 5.3f, BODY, top: LIGHT, solid: true);
            b.Block(0f, 1.2f, 2.75f, 3.1f, 0.55f, 1.3f, BODY, 3f, 0.25f, -0.52f, solid: true);
            b.Block(0f, 0.55f, 3.2f, 1.95f, 0.66f, 0.5f, BODY, 1.95f, 0.5f, 0.1f);
            // Team color on the fenders
            ModelBuilder.Both(s => b.Block(s * 1.56f, 1.14f, -0.5f, 0.07f, 0.5f, 5.3f, BODY, marks: side =>
                side == (s > 0f ? BlockSide.Right : BlockSide.Left) ? new[]
                {
                    ModelBuilder.Rect(s * 1.75f, 0.27f, 1.2f, 0.32f, ModelBuilder.TEAM),
                    ModelBuilder.Rect(s * 0.3f, 0.25f, 0.03f, 0.5f, DARK), ModelBuilder.Rect(s * -1f, 0.25f, 0.03f, 0.5f, DARK),
                } : null));

            Tracks(b);

            // The driver's hatch, lamps, the grille of the engine, and tools
            b.Round(-0.85f, 1.75f, 1.5f, 10, LIGHT, (0.36f, 0f), (0.33f, 0.09f));
            b.Detail(() =>
            {
                for (int i = -1; i <= 1; i++)
                    b.Block(-0.85f + i * 0.24f, 1.75f, 1.93f, 0.18f, 0.12f, 0.1f, ModelBuilder.GLASS);
                b.Block(0.75f, 1.75f, 1.35f, 1.2f, 0.05f, 1.15f, DARK, marks: side => side == BlockSide.Top ? ModelBuilder.Row(-0.45f, 0.45f, 0f, 7, 0.07f, 0.95f, ModelBuilder.BLACK) : null);
                ModelBuilder.Both(s =>
                {
                    b.Block(s * 1.2f, 1.38f, 3f, 0.34f, 0.26f, 0.22f, DARK, 0.3f, 0.2f);
                    b.Barrel(s * 1.2f, 1.51f, 3.08f, 8, 0xF2EDC8, (0.09f, 0f), (0.09f, 0.05f));
                    b.Bar(s * 0.7f, 0.85f, 3.52f, s * 0.7f, 0.85f, 3.75f, 0.14f, ModelBuilder.STEEL);
                    b.Bar(s * 1.42f, 1.78f, 0.75f, s * 1.42f, 1.78f, 1.9f, 0.05f, 0x8A6F4D);
                });
                b.Bar(-0.5f, 0.8f, 3.6f, 0.5f, 0.8f, 3.6f, 0.04f, 0x9A8A62);
                b.Block(1.45f, 1.76f, 2.0f, 0.14f, 0.05f, 0.3f, ModelBuilder.STEEL);
            });
            // The rest for the barrel during long ways
            b.Bar(-0.35f, 1.6f, 2.75f, -0.1f, 2.0f, 2.95f, 0.08f, ModelBuilder.STEEL);
            b.Bar(0.35f, 1.6f, 2.75f, 0.1f, 2.0f, 2.95f, 0.08f, ModelBuilder.STEEL);
            // The spade behind it, lifted
            b.Block(0f, 0.95f, -3.42f, 2.3f, 0.75f, 0.12f, DARK, 2.1f, 0.12f, -0.22f);
            ModelBuilder.Both(s => b.Bar(s * 0.85f, 0.65f, -3.1f, s * 0.85f, 1.1f, -3.5f, 0.12f, ModelBuilder.STEEL));

            b.Seat(ModelSeatKind.Driver, -0.85f, 0.75f, 1.4f, isEnclosed: true, isStanding: false);
            Turret(b);
            return b.Finish();
        }

        private static void Tracks(ModelBuilder b)
        {
            // Around the wheels, from the lower front: (z, y)
            var path = new[] { (2.45f, 0f), (-2.35f, 0f), (-3.05f, 0.42f), (-3.12f, 0.72f), (-2.9f, 0.98f), (-2.5f, 1.06f), (2.55f, 1.06f), (3.02f, 0.98f), (3.28f, 0.72f), (3.2f, 0.45f) };
            ModelBuilder.Both(s =>
            {
                float middle = s * 1.28f;
                const float HALF = 0.24f, THICK = 0.07f;
                for (int i = 0; i < path.Length; i++)
                {
                    var (z1, y1) = path[i];
                    var (z2, y2) = path[(i + 1) % path.Length];
                    V3 from = new V3(middle, y1, z1), to = new V3(middle, y2, z2);
                    V3 along = (to - from).Normalized, inwards = V3.Cross(along, new V3(1f, 0f, 0f)).Normalized;
                    if (V3.Dot(inwards, new V3(middle, 0.55f, 0f) - (from + to) * 0.5f) < 0f)
                        inwards *= -1f;
                    from += inwards * (THICK / 2f);
                    to += inwards * (THICK / 2f);
                    b.Bar(from, to, HALF * 2f, THICK, TRACK);
                    b.Detail(() =>
                    {
                        int links = (int)((to - from).Length / 0.17f);
                        for (int link = 0; link < links; link++)
                        {
                            V3 spot = V3.Lerp(from, to, (link + 0.5f) / links) - inwards * (THICK / 2f);
                            b.Bar(spot - along * 0.035f, spot + along * 0.035f, HALF * 2f - 0.04f, 0.05f, 0x3C3D3A);
                        }
                    });
                }
                for (int i = 0; i < 7; i++)
                    Wheel(b, $"wheel_{(s > 0f ? "right" : "left")}_{i + 1}", middle, 0.42f, 2.32f - i * 0.775f, 0.345f, s, false);
                Wheel(b, $"wheel_{(s > 0f ? "right" : "left")}_front", middle, 0.7f, 2.93f, 0.29f, s, true);
                Wheel(b, $"wheel_{(s > 0f ? "right" : "left")}_back", middle, 0.7f, -2.78f, 0.28f, s, true);
                // Nothing solid right above the ground, because the springs of the wheels hold it up
                b.Solid(middle, 0.3f, 0.07f, 0.5f, 0.8f, 6.1f);
            });
        }

        private static void Wheel(ModelBuilder b, string name, float x, float y, float z, float radius, float side, bool isGear)
        {
            b.Part(name, x, y, z, () =>
            {
                float outer = side * 0.2f;
                b.Axle(-0.17f, 0f, 0f, 12, isGear ? ModelBuilder.STEEL : TIRE, (radius, 0f), (radius, 0.34f));
                // A disc that sticks out a bit, with bolts to see it turn
                if (side > 0f)
                    b.Axle(0.17f, 0f, 0f, 12, BODY, (radius * 0.78f, 0f), (radius * 0.7f, 0.03f), (radius * 0.35f, 0.035f), (radius * 0.3f, 0.09f));
                else
                    b.Axle(-0.26f, 0f, 0f, 12, BODY, (radius * 0.3f, 0f), (radius * 0.35f, 0.055f), (radius * 0.7f, 0.06f), (radius * 0.78f, 0.09f));
                b.Detail(() =>
                {
                    for (int i = 0; i < 5; i++)
                        b.Block(outer + side * 0.015f, CityMath.Cos(i * 72f) * radius * 0.52f - 0.03f, CityMath.Sin(i * 72f) * radius * 0.52f, 0.05f, 0.06f, 0.06f, DARK);
                });
            });
        }

        private static void Turret(ModelBuilder b)
        {
            b.Round(0f, 1.75f, -1.35f, 16, DARK, (1.25f, 0f), (1.25f, 0.1f));
            b.Part("turret", 0f, 1.85f, -1.35f, () =>
            {
                // A wide box with sloped sides, built from three rings so that it gets wider and then narrower
                b.Block(0f, 0f, -0.2f, 2.7f, 0.4f, 3.3f, BODY, 3f, 3.5f, 0f, solid: true);
                b.Block(0f, 0.4f, -0.2f, 3f, 0.95f, 3.5f, BODY, 2.45f, 2.9f, -0.12f, LIGHT, true, marks: side =>
                {
                    float back = side == BlockSide.Right ? -1f : 1f;
                    switch (side)
                    {
                        case BlockSide.Right:
                        case BlockSide.Left:
                            return new[]
                            {
                                ModelBuilder.Rect(back * 0.85f, 0.5f, 1.15f, 0.62f, ModelBuilder.TEAM),
                                ModelBuilder.Rect(-back * 0.25f, 0.48f, 0.82f, 0.78f, DARK), ModelBuilder.Rect(-back * 0.25f, 0.48f, 0.74f, 0.7f, LIGHT),
                                ModelBuilder.Rect(-back * 0.52f, 0.48f, 0.05f, 0.2f, ModelBuilder.STEEL),
                            };
                        case BlockSide.Back:
                            return new[]
                            {
                                ModelBuilder.Rect(0f, 0.45f, 1.24f, 0.84f, DARK), ModelBuilder.Rect(0f, 0.45f, 1.16f, 0.76f, LIGHT),
                                ModelBuilder.Rect(0f, 0.45f, 0.04f, 0.76f, DARK),
                            };
                        default:
                            return null;
                    }
                });
                // Boxes at the back, and smoke launchers at the front
                ModelBuilder.Both(s =>
                {
                    b.Block(s * 1.02f, 0.3f, -2.16f, 0.72f, 0.62f, 0.5f, LIGHT, 0.66f, 0.44f);
                    b.Detail(() =>
                    {
                        b.Block(s * 1.02f, 0.66f, -2.43f, 0.74f, 0.05f, 0.05f, DARK);
                        for (int i = 0; i < 4; i++)
                            b.At(s * (1.2f + i * 0.075f), 0.86f, 1.2f - i * 0.1f, () => b.Barrel(0f, 0f, 0f, 7, ModelBuilder.GUN, (0.055f, 0f), (0.055f, 0.3f)), s * (25f + i * 8f), 25f);
                        b.Bar(s * 1.05f, 1.34f, -1.4f, s * 1.12f, 3.3f, -1.75f, 0.025f, ModelBuilder.BLACK);
                        b.Round(s * 1.05f, 1.34f, -1.4f, 8, ModelBuilder.STEEL, (0.07f, 0f), (0.05f, 0.14f));
                        b.Bar(s * 1.1f, 1.37f, -0.9f, s * 1.1f, 1.45f, -0.9f, 0.04f, ModelBuilder.STEEL);
                        b.Bar(s * 1.1f, 1.45f, -0.9f, s * 1.1f, 1.45f, 0.3f, 0.04f, ModelBuilder.STEEL);
                        b.Bar(s * 1.1f, 1.37f, 0.3f, s * 1.1f, 1.45f, 0.3f, 0.04f, ModelBuilder.STEEL);
                    });
                });
                // A sight, and a hatch without a gun
                b.Block(0.72f, 1.35f, 0.55f, 0.4f, 0.32f, 0.45f, LIGHT, 0.34f, 0.38f, marks: side => side == BlockSide.Front ? new[] { ModelBuilder.Rect(0f, 0.17f, 0.26f, 0.18f, ModelBuilder.GLASS) } : null);
                b.Round(0.62f, 1.35f, -0.55f, 12, DARK, (0.38f, 0f), (0.34f, 0.1f));

                // The commander's machine gun
                b.Round(-0.62f, 1.35f, -0.5f, 12, DARK, (0.46f, 0f), (0.44f, 0.16f), (0.34f, 0.17f));
                b.Part("top", -0.62f, 1.52f, -0.5f, () =>
                {
                    b.Seat(ModelSeatKind.Gunner, 0f, -1.05f, -0.12f, turret: "top", gun: "top_gun");
                    b.Bar(-0.2f, 0f, 0.42f, -0.2f, 0.25f, 0.42f, 0.06f, ModelBuilder.STEEL);
                    b.Bar(0.2f, 0f, 0.42f, 0.2f, 0.25f, 0.42f, 0.06f, ModelBuilder.STEEL);
                    b.Part("top_gun", 0f, 0.28f, 0.42f, () =>
                    {
                        b.Block(0f, -0.07f, 0f, 0.13f, 0.16f, 0.6f, ModelBuilder.GUN);
                        b.Barrel(0f, 0.01f, 0.3f, 8, ModelBuilder.GUN, (0.04f, 0f), (0.04f, 0.3f), (0.025f, 0.31f), (0.025f, 0.85f), (0.038f, 0.86f), (0.038f, 0.98f));
                        b.Block(-0.2f, -0.09f, 0.05f, 0.22f, 0.2f, 0.28f, DARK);
                        b.Block(0f, -0.2f, 0.2f, 0.85f, 0.16f, 0.035f, BODY);
                        ModelBuilder.Both(s => b.Block(s * 0.26f, -0.05f, 0.2f, 0.33f, 0.42f, 0.035f, BODY, 0.28f, 0.035f, -0.06f));
                        b.Muzzle(0f, 0.01f, 1.5f);
                    });
                });

                b.Seat(ModelSeatKind.Gunner, 0.6f, -0.6f, -0.2f, isEnclosed: true, isStanding: false, turret: "turret", gun: "gun");
                b.Part("gun", 0f, 0.62f, 1.1f, () =>
                {
                    // The shield that the barrel goes through
                    b.Axle(-0.5f, 0f, 0f, 10, DARK, (0.42f, 0f), (0.42f, 1f));
                    b.Block(0f, -0.3f, 0.34f, 0.72f, 0.6f, 0.5f, BODY, 0.6f, 0.5f);
                    b.Barrel(0f, 0f, 0.5f, 12, BODY, (0.24f, 0f), (0.22f, 0.75f), (0.16f, 0.8f), (0.145f, 2.2f));
                    b.Barrel(0f, 0f, 2.7f, 12, DARK, (0.145f, 0f), (0.21f, 0.07f), (0.21f, 0.95f), (0.135f, 1.05f));
                    b.Barrel(0f, 0f, 3.75f, 12, BODY, (0.135f, 0f), (0.115f, 2.15f));
                    // The brake at its end has holes on both sides.
                    b.Barrel(0f, 0f, 5.9f, 10, ModelBuilder.GUN, (0.13f, 0f), (0.19f, 0.06f), (0.19f, 0.2f), (0.12f, 0.24f), (0.12f, 0.34f), (0.19f, 0.38f), (0.19f, 0.52f), (0.14f, 0.56f));
                    ModelBuilder.Both(s => b.Barrel(s * 0.2f, 0.3f, 0.35f, 8, ModelBuilder.STEEL, (0.08f, 0f), (0.08f, 0.85f), (0.05f, 0.86f)));
                    b.Solid(0f, -0.16f, 3.4f, 0.32f, 0.32f, 6f);
                    b.Muzzle(0f, 0f, 6.75f);
                }, pitch: 2f);
            });
        }
    }
}

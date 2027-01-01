using System;

namespace RavenM.Cities
{
    public enum CityBridge
    {
        Plain,
        /// <summary>A steel deck that hangs on cables between two towers</summary>
        Hanging,
        /// <summary>Three stone arches</summary>
        Arches,
    }

    /// <summary>
    /// What makes the large bridges look like real ones. `Bridge` builds the part that is driven on.
    /// </summary>
    public partial class CityBuilder
    {
        /// <summary>
        /// One piece of a slim steel deck with sharp edges, and its open railing.
        /// </summary>
        private void SteelDeck(V3 a, V3 b, V3 across, float width, int deck, int steel)
        {
            int dark = Paint(0x7E888C);
            V3 At(V3 spot, float x, float y) => spot + across * x + new V3(0f, y, 0f);
            float half = width / 2f, nose = half + 1.3f, low = half - 2.6f;
            foreach (float s in new[] { -1f, 1f })
            {
                Quad(deck, At(a, s * half, 0f), At(b, s * half, 0f), At(b, s * nose, -0.75f), At(a, s * nose, -0.75f), s);
                Quad(dark, At(a, s * nose, -0.75f), At(b, s * nose, -0.75f), At(b, s * low, -1.9f), At(a, s * low, -1.9f), s);
                // The edge, with two rails on posts
                float rail = s * (half - 0.2f);
                Beam(At(a, rail, 0.2f), At(b, rail, 0.2f), 0.35f, 0.4f, deck);
                Beam(At(a, rail, 1.1f), At(b, rail, 1.1f), 0.12f, 0.1f, steel);
                Beam(At(a, rail, 0.75f), At(b, rail, 0.75f), 0.06f, 0.06f, steel, false);
                for (int i = 0; i < 2; i++)
                    Beam(At(V3.Lerp(a, b, i / 2f), rail, 0.4f), At(V3.Lerp(a, b, i / 2f), rail, 1.1f), 0.1f, 0.1f, steel, false);
            }
            Quad(dark, At(a, low, -1.9f), At(b, low, -1.9f), At(b, -low, -1.9f), At(a, -low, -1.9f), 1f);
        }

        /// <summary>A flat piece that is turned around for the other side of a bridge</summary>
        private void Quad(int surface, V3 a, V3 b, V3 c, V3 d, float side)
        {
            if (side > 0f)
                Face(surface, a, b, c, d, false);
            else
                Face(surface, d, c, b, a, false);
        }

        /// <summary>
        /// The towers, the cables and the lamps of a hanging bridge.
        /// </summary>
        private void HangingParts(Func<float, V3> spot, float length, float yaw, float width, int steel)
        {
            const float TOWER = 0.17f, HIGH = 31f, TOP = 1.5f;
            int white = Paint(0xD5D9D8), cable = Paint(0x6B7579), wire = Paint(0x8D979A), base_ = Concrete(0xB7B2A6), red = Paint(0xC2352B), light = Paint(0xF6EBC4);
            V3 middle = spot(0.5f);
            float side = width / 2f + 2.1f, tower = length * (0.5f - TOWER);
            At(middle.X, 0f, middle.Z, yaw, () =>
            {
                float Deck(float z) => spot(CityMath.Clamp(z / length + 0.5f, 0f, 1f)).Y;
                float foot = Deck(tower), top = foot + HIGH, lowest = Deck(0f) + 2f;
                foreach (float end in new[] { -tower, tower })
                {
                    // Both legs stand on one block in the water, get thinner and lean towards each other.
                    Box(0f, -8f, end, side * 2f + 5f, 9.6f, 5.4f, base_);
                    Box(0f, 1.6f, end, side * 2f + 4f, 0.5f, 4.4f, base_);
                    foreach (float s in new[] { -1f, 1f })
                    {
                        Taper(s * side, 2.1f, end, 2.5f, 3f, top - 2.1f, TOP, 1.9f, white, -1, 0f, true, -s * 0.5f);
                        // A darker groove makes them look slim.
                        foreach (float face in new[] { -1f, 1f })
                        {
                            V3 low = new V3(s * side, 4f, end + face * 1.5f), up = new V3(s * (side - 0.48f), top - 1.5f, end + face * 0.99f);
                            Beam(low, up, 0.5f, 0.1f, steel, false);
                        }
                        Box(s * (side - 0.5f), top, end, 1.9f, 0.8f, 2.5f, steel, -1, 0f, false);
                        Box(s * (side - 0.5f), top + 0.8f, end, 0.9f, 0.5f, 1.5f, white, -1, 0f, false);
                        Cylinder(s * (side - 0.5f), top + 1.3f, end, 0.14f, 0.5f, red, 6, false);
                    }
                    // Below the deck, above the street, and at the top
                    Cross(foot - 3.5f, 1.6f, 1.5f);
                    Cross(foot + HIGH * 0.5f, 1.5f, 1.9f);
                    Cross(top - 2f, 1.8f, 2.3f);

                    void Cross(float y, float high, float corner)
                    {
                        float lean = CityMath.Clamp((y - 2.1f) / (top - 2.1f), 0f, 1f), inside = side - lean * 0.5f - 0.6f;
                        Box(0f, y, end, inside * 2f, high, 1.5f - lean * 0.3f, white);
                        foreach (float s in new[] { -1f, 1f })
                        {
                            // The corners are round, in two steps.
                            foreach (float face in new[] { -1f, 1f })
                            {
                                float z = end + face * 0.55f;
                                V3 out_ = World(s * inside, y, z), bottom = World(s * inside, y - corner, z), bend = World(s * (inside - corner * 0.38f), y - corner * 0.38f, z), tip = World(s * (inside - corner), y, z);
                                Quad(white, out_, tip, bend, out_, -s * face);
                                Quad(white, out_, bend, bottom, out_, -s * face);
                            }
                            V3 In(float x, float yy, float z) => World(s * (inside - x), y - yy, end + z);
                            Quad(white, In(0f, corner, -0.55f), In(corner * 0.38f, corner * 0.38f, -0.55f), In(corner * 0.38f, corner * 0.38f, 0.55f), In(0f, corner, 0.55f), -s);
                            Quad(white, In(corner * 0.38f, corner * 0.38f, -0.55f), In(corner, 0f, -0.55f), In(corner, 0f, 0.55f), In(corner * 0.38f, corner * 0.38f, 0.55f), -s);
                        }
                    }
                }

                // The cable hangs in a curve between the towers, and goes down to a block on land behind them.
                float cableTop = top + 0.5f, landed = length / 2f - 1.5f;
                float Hang(float z)
                {
                    float away = Math.Abs(z);
                    if (away <= tower)
                        return lowest + (cableTop - lowest) * (z / tower) * (z / tower);
                    float part = (away - tower) / (landed - tower);
                    return CityMath.Lerp(cableTop, Deck(landed) + 1.6f, part) - 1.1f * 4f * part * (1f - part);
                }
                float Side(float z) => side - 0.5f * CityMath.Smooth(0f, 1f, (Hang(z) - lowest) / (cableTop - lowest));
                foreach (float s in new[] { -1f, 1f })
                {
                    Cable(-tower, tower, 28);
                    Cable(-landed, -tower, 6);
                    Cable(tower, landed, 6);
                    foreach (float end in new[] { -1f, 1f })
                    {
                        float ground = Deck(end * landed);
                        Taper(s * side, ground - 5f, end * (landed + 0.2f), 2.6f, 5f, 7.2f, 1.8f, 2.6f, base_);
                    }
                    // Pairs of wires in a zigzag, as on the real one
                    const float STEP = 3.1f;
                    int pairs = (int)((tower - 2f) * 2f / STEP);
                    for (int i = 0; i < pairs; i++)
                    {
                        float at = (i + 0.5f - pairs / 2f) * STEP;
                        foreach (float way in new[] { -1f, 1f })
                        {
                            float high = at + way * STEP * 0.46f;
                            if (Math.Abs(high) < tower - 1f)
                                Beam(new V3(s * (width / 2f + 0.9f), Deck(at) - 0.5f, at), new V3(s * Side(high), Hang(high), high), 0.07f, 0.07f, wire, false);
                        }
                    }

                    void Cable(float from, float to, int parts)
                    {
                        for (int i = 0; i < parts; i++)
                        {
                            float a = CityMath.Lerp(from, to, i / (float)parts), b = CityMath.Lerp(from, to, (i + 1f) / parts);
                            Beam(new V3(s * Side(a), Hang(a), a), new V3(s * Side(b), Hang(b), b), 0.42f, 0.42f, cable, false);
                        }
                    }
                }
                // Lamps on both sides
                for (float z = -tower + 6f; z <= tower - 5.9f; z += (tower * 2f - 12f) / 4f)
                {
                    foreach (float s in new[] { -1f, 1f })
                    {
                        float x = s * (width / 2f - 0.2f), y = Deck(z);
                        Taper(x, y + 0.4f, z, 0.22f, 0.22f, 5.6f, 0.12f, 0.12f, steel, -1, 0f, false);
                        Beam(new V3(x, y + 5.9f, z), new V3(x - s * 1.7f, y + 6.3f, z), 0.1f, 0.1f, steel, false);
                        Box(x - s * 1.8f, y + 6.2f, z, 0.9f, 0.12f, 0.35f, light, steel, 0f, false);
                    }
                }
            });
        }

        /// <summary>
        /// A low stone wall with pillars at the edge of a bridge.
        /// </summary>
        private void Balustrade(V3 a, V3 b, V3 across, float width, int stone)
        {
            int cap = Paint(0xDDD5C3);
            foreach (float s in new[] { -1f, 1f })
            {
                V3 At(V3 spot, float x, float y) => spot + across * (s * (width / 2f + x)) + new V3(0f, y, 0f);
                Beam(At(a, -0.2f, 0.4f), At(b, -0.2f, 0.4f), 0.34f, 0.8f, stone);
                Beam(At(a, -0.2f, 0.88f), At(b, -0.2f, 0.88f), 0.5f, 0.16f, cap, false);
                // The edge of the street sticks out a bit.
                Beam(At(a, 0.05f, -0.1f), At(b, 0.05f, -0.1f), 0.5f, 0.3f, cap, false);
                Box(a.X + across.X * s * (width / 2f - 0.2f), a.Y, a.Z + across.Z * s * (width / 2f - 0.2f), 0.6f, 1.15f, 0.6f, stone, cap, Direction(a.X, a.Z, b.X, b.Z), false);
            }
        }

        /// <summary>
        /// Three flat arches with pointed pillars below a bridge, and lamps on it.
        /// </summary>
        private void StoneArches(Func<float, V3> spot, float length, float yaw, float width, int stone)
        {
            const int SPANS = 3, PARTS = 10;
            const float PIER = 2.6f, SPRING = 0.5f;
            V3 middle = spot(0.5f);
            int rim = Paint(0xDDD5C3), iron = Paint(0x26302C), light = Paint(0xF6EBC4);
            At(middle.X, 0f, middle.Z, yaw, () =>
            {
                float Deck(float z) => spot(CityMath.Clamp(z / length + 0.5f, 0f, 1f)).Y;
                // The ends stand on land.
                float all = length - 14f, span = all / SPANS, half = width / 2f - 0.05f;
                for (int i = 0; i < SPANS; i++)
                {
                    float center = (i - (SPANS - 1) / 2f) * span, open = span / 2f - PIER / 2f, rise = Math.Min(Deck(center - open), Deck(center + open)) - 1.5f - SPRING;
                    V3 On(int part, float more) => new V3(0f, SPRING + CityMath.Sin(180f * part / PARTS) * (rise + more), center - CityMath.Cos(180f * part / PARTS) * (open + more));
                    for (int part = 0; part < PARTS; part++)
                    {
                        V3 a = On(part, 0f), b = On(part + 1, 0f);
                        foreach (float s in new[] { -1f, 1f })
                        {
                            V3 Out(V3 at, float y, float x) => World(s * x, y, at.Z);
                            Quad(stone, Out(a, a.Y, half), Out(a, Deck(a.Z) - 0.2f, half), Out(b, Deck(b.Z) - 0.2f, half), Out(b, b.Y, half), s);
                            // A rim of lighter stone around the arch
                            V3 c = On(part, 0.45f), d = On(part + 1, 0.45f);
                            Quad(rim, Out(a, a.Y, half + 0.12f), Out(c, c.Y, half + 0.12f), Out(d, d.Y, half + 0.12f), Out(b, b.Y, half + 0.12f), s);
                            Quad(rim, Out(b, b.Y, half), Out(a, a.Y, half), Out(a, a.Y, half + 0.12f), Out(b, b.Y, half + 0.12f), -s);
                        }
                        Quad(stone, World(-half, a.Y, a.Z), World(half, a.Y, a.Z), World(half, b.Y, b.Z), World(-half, b.Y, b.Z), 1f);
                    }
                }
                for (int i = 0; i <= SPANS; i++)
                {
                    float z = (i - SPANS / 2f) * span, top = Deck(z) - 0.25f;
                    bool isEnd = i == 0 || i == SPANS;
                    Box(0f, -8f, z, half * 2f, top + 8f, PIER, stone);
                    foreach (float s in new[] { -1f, 1f })
                    {
                        // The side of the pillar that splits the water
                        if (!isEnd)
                        {
                            Box(s * half, -8f, z, 1.8f, 10.2f, 1.8f, stone, -1, 45f);
                            At(s * half, 2.2f, z, 45f, () => Taper(0f, 0f, 0f, 1.9f, 1.9f, 1f, 0.1f, 0.1f, rim, -1, 0f, false));
                        }
                        float x = s * (width / 2f - 0.2f), y = Deck(z);
                        Box(x, y, z, 0.8f, 1.35f, 0.8f, stone, rim);
                        Taper(x, y + 1.35f, z, 0.24f, 0.24f, 2.7f, 0.1f, 0.1f, iron, -1, 0f, false);
                        Taper(x, y + 4.05f, z, 0.26f, 0.26f, 0.5f, 0.42f, 0.42f, light, -1, 0f, false);
                        Taper(x, y + 4.55f, z, 0.56f, 0.56f, 0.3f, 0.08f, 0.08f, iron, -1, 0f, false);
                    }
                }
            });
        }
    }
}

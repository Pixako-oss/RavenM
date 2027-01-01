using System;
using System.Collections.Generic;
using System.Linq;
using RavenM.Cities;

namespace RavenM.Vehicles
{
    public enum BlockSide
    {
        Front,
        Back,
        Left,
        Right,
        Top,
        Bottom,
    }

    public partial class ModelBuilder
    {
        #region Solids

        private void SolidPoints(IEnumerable<V3> points)
        {
            Model.Solids.Add(new ModelSolid { Part = part, Points = points.Select(World).ToArray() });
        }

        /// <summary>
        /// Makes a box solid without showing it.
        /// </summary>
        public void Solid(float x, float y, float z, float width, float height, float depth)
        {
            V3 half = new V3(width / 2f, height / 2f, depth / 2f), middle = new V3(x, y + height / 2f, z);
            if (right.X > 0.9999f && up.Y > 0.9999f)
            {
                Model.Solids.Add(new ModelSolid { Part = part, BoxCenter = World(middle), BoxSize = half * 2f });
                return;
            }
            var points = new List<V3>();
            for (int i = 0; i < 8; i++)
                points.Add(middle + new V3((i & 1) == 0 ? -half.X : half.X, (i & 2) == 0 ? -half.Y : half.Y, (i & 4) == 0 ? -half.Z : half.Z));
            SolidPoints(points);
        }

        #endregion

        #region Blocks

        /// <summary>
        /// A box whose bottom is at `y`. Its top can be smaller and moved.
        /// </summary>
        /// <param name="marks">What is painted on each side. (0, 0) is the middle of the lower edge, and X goes right for someone who looks at it.</param>
        public void Block(float x, float y, float z, float width, float height, float depth, int color, float topWidth = -1f, float topDepth = -1f,
            float shift = 0f, int top = -3, bool solid = false, Func<BlockSide, IEnumerable<Mark>> marks = null, bool hasBottom = true, float shiftX = 0f)
        {
            if (topWidth < 0f)
                topWidth = width;
            if (topDepth < 0f)
                topDepth = depth;
            V3 Low(float sx, float sz) => new V3(x + sx * width / 2f, y, z + sz * depth / 2f);
            V3 High(float sx, float sz) => new V3(x + shiftX + sx * topWidth / 2f, y + height, z + shift + sz * topDepth / 2f);
            V3 inside = (Low(-1f, -1f) + Low(1f, 1f) + High(-1f, -1f) + High(1f, 1f)) * 0.25f;

            void Wall(BlockSide side, float ax, float az, float bx, float bz)
            {
                // From the left to the right of who looks at it.
                V3 a = Low(ax, az), b = Low(bx, bz), c = High(bx, bz), d = High(ax, az);
                var painted = marks?.Invoke(side);
                if (painted == null)
                {
                    Face(color, inside, a, b, c, d);
                    return;
                }
                V3 middle = (a + b) * 0.5f, across = (b - a).Normalized;
                V3 rise = (c + d) * 0.5f - middle;
                rise -= across * V3.Dot(rise, across);
                V3 high = rise.Normalized;
                V2 Flat(V3 p) => new V2(V3.Dot(p - middle, across), V3.Dot(p - middle, high));
                Sheet(color, inside, middle, across, high, new[] { Flat(a), Flat(b), Flat(c), Flat(d) }, painted);
            }
            Wall(BlockSide.Front, 1f, 1f, -1f, 1f);
            Wall(BlockSide.Back, -1f, -1f, 1f, -1f);
            Wall(BlockSide.Right, 1f, -1f, 1f, 1f);
            Wall(BlockSide.Left, -1f, 1f, -1f, -1f);

            V3 up3 = new V3(0f, 0f, 1f), right3 = new V3(1f, 0f, 0f);
            Sheet(top == -3 ? color : top, inside, new V3(x + shiftX, y + height, z + shift), right3, up3,
                Rect(0f, 0f, topWidth, topDepth, 0).Shape, marks?.Invoke(BlockSide.Top));
            if (hasBottom)
                Sheet(color, inside, new V3(x, y, z), right3, up3, Rect(0f, 0f, width, depth, 0).Shape, marks?.Invoke(BlockSide.Bottom));

            if (!solid)
                return;
            if (Math.Abs(topWidth - width) < 0.01f && Math.Abs(topDepth - depth) < 0.01f && Math.Abs(shift) < 0.01f && Math.Abs(shiftX) < 0.01f)
                Solid(x, y, z, width, height, depth);
            else
                SolidPoints(new[] { Low(-1f, -1f), Low(1f, -1f), Low(-1f, 1f), Low(1f, 1f), High(-1f, -1f), High(1f, -1f), High(-1f, 1f), High(1f, 1f) });
        }

        /// <summary>
        /// A box with cut edges.
        /// </summary>
        public void Chamfered(float x, float y, float z, float width, float height, float depth, float cut, int color, int top = -3, bool solid = false)
        {
            Block(x, y, z, width, height - cut, depth, color);
            Block(x, y + height - cut, z, width, cut, depth, color, width - cut * 2f, depth - cut * 2f, 0f, top, hasBottom: false);
            if (solid)
                Solid(x, y, z, width, height, depth);
        }

        /// <summary>
        /// A level plate between its left and right edge, which are (x, z) from the back to the front.
        /// </summary>
        /// <param name="marks">In X and Z</param>
        public void Plate(float y, float thickness, IList<(float Z, float Left, float Right)> edges, int color, int side, IList<Mark> marks = null, bool solid = false)
        {
            for (int i = 1; i < edges.Count; i++)
            {
                var (z1, l1, r1) = edges[i - 1];
                var (z2, l2, r2) = edges[i];
                if (z2 - z1 < 1e-3f)
                    continue;
                var shape = new[] { new V2(l1, z1), new V2(r1, z1), new V2(r2, z2), new V2(l2, z2) };
                V3 inside = new V3((l1 + r1) / 2f, y - thickness / 2f, (z1 + z2) / 2f);
                V3 x = new V3(1f, 0f, 0f), z = new V3(0f, 0f, 1f), low = new V3(0f, y - thickness, 0f), high = new V3(0f, y, 0f);
                var holes = marks?.Where(m => m.Color == Mark.NONE).ToList();
                Sheet(color, inside, high, x, z, shape, marks);
                Sheet(side, inside, low, x, z, shape, holes);
                V3 P(float px, float pz, float py) => new V3(px, py, pz);
                Face(side, inside, P(l1, z1, y), P(l2, z2, y), P(l2, z2, y - thickness), P(l1, z1, y - thickness));
                Face(side, inside, P(r1, z1, y), P(r2, z2, y), P(r2, z2, y - thickness), P(r1, z1, y - thickness));
                // Steps in the outline, and both ends
                void Edge(float from, float to, float ez, float behind)
                {
                    if (to - from > 1e-3f)
                        Face(side, new V3((from + to) / 2f, y - thickness / 2f, ez + behind), P(from, ez, y), P(to, ez, y), P(to, ez, y - thickness), P(from, ez, y - thickness));
                }
                if (i == 1)
                    Edge(l1, r1, z1, 1f);
                if (i == edges.Count - 1)
                    Edge(l2, r2, z2, -1f);
                if (!solid)
                    continue;
                foreach (var piece in Cut(0, shape, holes))
                {
                    if (piece.Color != Mark.NONE)
                        SolidPoints(piece.Shape.SelectMany(p => new[] { new V3(p.X, y, p.Y), new V3(p.X, y - thickness, p.Y) }));
                }
            }
        }

        /// <summary>
        /// A wall with holes for doors and windows.
        /// </summary>
        /// <param name="holes">Their middle along the wall from its start, width, lower and upper edge</param>
        public void Wall(float x1, float z1, float x2, float z2, float y, float height, float thickness, int color, params (float Along, float Width, float Low, float High)[] holes)
        {
            float length = (float)Math.Sqrt((x2 - x1) * (x2 - x1) + (z2 - z1) * (z2 - z1));
            float yaw = (float)(Math.Atan2(x2 - x1, z2 - z1) * 180.0 / Math.PI);
            At(x1, y, z1, () =>
            {
                float at = 0f;
                void Piece(float from, float to, float low, float high)
                {
                    if (to - from > 0.01f && high - low > 0.01f)
                        Block(0f, low, (from + to) / 2f, thickness, high - low, to - from, color, solid: true);
                }
                foreach (var hole in holes.OrderBy(h => h.Along))
                {
                    float from = hole.Along - hole.Width / 2f, to = hole.Along + hole.Width / 2f;
                    Piece(at, from, 0f, height);
                    Piece(from, to, 0f, hole.Low);
                    Piece(from, to, hole.High, height);
                    at = to;
                }
                Piece(at, length, 0f, height);
            }, yaw);
        }

        #endregion

        #region Round things

        /// <summary>
        /// Something round that stands at `y`.
        /// </summary>
        /// <param name="rings">Radius and height, from below</param>
        public void Round(float x, float y, float z, int sides, int color, params (float Radius, float Height)[] rings)
        {
            V3 P(int i, int ring) => new V3(x + CityMath.Sin(360f * (i + 0.5f) / sides) * rings[ring].Radius, y + rings[ring].Height, z + CityMath.Cos(360f * (i + 0.5f) / sides) * rings[ring].Radius);
            for (int ring = 1; ring < rings.Length; ring++)
            {
                // Flat parts look up or down, and the others outwards.
                var (r1, h1) = rings[ring - 1];
                var (r2, h2) = rings[ring];
                for (int i = 0; i < sides; i++)
                {
                    V3 a = P(i, ring - 1), b = P(i + 1, ring - 1), c = P(i + 1, ring), d = P(i, ring);
                    V3 middle = (a + b + c + d) * 0.25f, axis = new V3(x, middle.Y, z);
                    V3 outwards = (middle - axis).Normalized;
                    // Turned by 90 degrees from the line between the rings.
                    V3 normal = outwards * (h2 - h1) + new V3(0f, r1 - r2, 0f);
                    Face(color, middle - normal, a, b, c, d);
                }
            }
            if (rings[0].Radius > 0.001f)
                Face(color, new V3(x, y + rings[0].Height + 1f, z), Enumerable.Range(0, sides).Select(i => P(i, 0)).ToArray());
            int last = rings.Length - 1;
            if (rings[last].Radius > 0.001f)
                Face(color, new V3(x, y + rings[last].Height - 1f, z), Enumerable.Range(0, sides).Select(i => P(i, last)).ToArray());
        }

        /// <summary>
        /// The same, but it lies and points to the front.
        /// </summary>
        public void Barrel(float x, float y, float z, int sides, int color, params (float Radius, float Along)[] rings)
        {
            At(x, y, z, () => Round(0f, 0f, 0f, sides, color, rings), 0f, -90f);
        }

        /// <summary>
        /// The same, but it points to the right.
        /// </summary>
        public void Axle(float x, float y, float z, int sides, int color, params (float Radius, float Along)[] rings)
        {
            At(x, y, z, () => Round(0f, 0f, 0f, sides, color, rings), 90f, -90f);
        }

        /// <summary>
        /// A bar between two spots.
        /// </summary>
        public void Bar(V3 from, V3 to, float width, float height, int color, bool hasEnds = true)
        {
            V3 along = (to - from).Normalized;
            V3 side = V3.Cross(Math.Abs(along.Y) > 0.95f ? new V3(0f, 0f, 1f) : new V3(0f, 1f, 0f), along).Normalized * (width / 2f);
            V3 high = V3.Cross(along, side).Normalized * (height / 2f);
            V3[] ring = { side * -1f - high, side - high, side + high, high - side };
            V3 middle = (from + to) * 0.5f;
            for (int i = 0; i < 4; i++)
                Face(color, middle, from + ring[i], from + ring[(i + 1) % 4], to + ring[(i + 1) % 4], to + ring[i]);
            if (!hasEnds)
                return;
            Face(color, middle, ring.Select(r => from + r).ToArray());
            Face(color, middle, ring.Select(r => to + r).ToArray());
        }

        public void Bar(float x1, float y1, float z1, float x2, float y2, float z2, float width, int color, bool hasEnds = true)
        {
            Bar(new V3(x1, y1, z1), new V3(x2, y2, z2), width, width, color, hasEnds);
        }

        #endregion

        #region Hulls

        /// <summary>
        /// The skin of a hull, on both sides.
        /// </summary>
        /// <param name="spot">A spot on the right side for a step along the hull and a step from the keel to the deck</param>
        /// <param name="color">For each plate</param>
        public void Hull(int steps, int levels, Func<int, int, V3> spot, Func<int, int, int> color, bool hasStern = true, int deck = Mark.NONE, int solids = 0)
        {
            V3 Left(V3 p) => new V3(-p.X, p.Y, p.Z);
            for (int i = 0; i < steps; i++)
            {
                float middle = (spot(i, levels).Y + spot(i, 0).Y) / 2f;
                for (int level = 0; level < levels; level++)
                {
                    V3 a = spot(i, level), b = spot(i + 1, level), c = spot(i + 1, level + 1), d = spot(i, level + 1);
                    V3 inside = new V3(0f, Math.Max(middle, (a.Y + d.Y) / 2f), (a.Z + b.Z + c.Z + d.Z) / 4f - 1.5f);
                    int paint = color(i, level);
                    if (paint == Mark.NONE)
                        continue;
                    // Bent plates are two triangles.
                    Face(paint, inside, a, b, c);
                    Face(paint, inside, a, c, d);
                    Face(paint, inside, Left(a), Left(b), Left(c));
                    Face(paint, inside, Left(a), Left(c), Left(d));
                }
                V3 k1 = spot(i, 0), k2 = spot(i + 1, 0), d1 = spot(i, levels), d2 = spot(i + 1, levels);
                Face(color(i, 0), new V3(0f, 99f, k1.Z), k1, k2, Left(k2), Left(k1));
                if (deck != Mark.NONE)
                    Face(deck, new V3(0f, -99f, d1.Z), d1, d2, Left(d2), Left(d1));
            }
            if (hasStern)
            {
                for (int level = 0; level < levels; level++)
                {
                    V3 a = spot(0, level), b = spot(0, level + 1);
                    Face(color(0, level), new V3(0f, a.Y, a.Z + 5f), a, b, Left(b), Left(a));
                }
            }
            for (int i = 0; i < solids; i++)
            {
                int from = i * steps / solids, to = (i + 1) * steps / solids;
                var points = new List<V3>();
                for (int step = from; step <= to; step++)
                {
                    if (step != from && step != to && step != (from + to) / 2)
                        continue;
                    for (int level = 0; level <= levels; level++)
                    {
                        points.Add(spot(step, level));
                        points.Add(Left(spot(step, level)));
                    }
                }
                SolidPoints(points);
            }
        }

        /// <summary>
        /// A spot on the skin of a hull, between two of its levels.
        /// </summary>
        public V3 HullSpot(Func<int, int, V3> spot, int steps, int lower, int higher, float side, float z, float y)
        {
            V3 Line(int level)
            {
                for (int i = 0; i < steps; i++)
                {
                    V3 p = spot(i, level), q = spot(i + 1, level);
                    if (z >= p.Z && z <= q.Z)
                        return V3.Lerp(p, q, (z - p.Z) / (q.Z - p.Z));
                }
                return spot(steps, level);
            }
            V3 low = Line(lower), high = Line(higher);
            return new V3(side * V3.Lerp(low, high, (y - low.Y) / (high.Y - low.Y)).X, y, z);
        }

        /// <summary>
        /// A ladder that follows the side of a hull, from below the water up to a deck.
        /// </summary>
        /// <param name="spot">The skin of the hull at a step and a level</param>
        /// <param name="top">The height of the deck</param>
        public void HullLadder(Func<int, int, V3> spot, int steps, int levels, float side, float z, float top, int color)
        {
            const float DEEP = -1.4f, HALF = 0.3f, AWAY = 0.14f;
            V3 Skin(float y)
            {
                V3 p = default;
                for (int level = 0; level < levels; level++)
                {
                    p = HullSpot(spot, steps, level, level + 1, side, z, y);
                    if (y <= LevelHeight(spot, steps, level + 1, z))
                        break;
                }
                return p + new V3(side * AWAY, 0f, 0f);
            }
            var heights = new List<float> { DEEP };
            for (int level = 0; level <= levels; level++)
            {
                float y = LevelHeight(spot, steps, level, z);
                if (y > DEEP + 0.1f && y < top - 0.1f)
                    heights.Add(y);
            }
            heights.Add(top);
            foreach (float end in new[] { -HALF, HALF })
            {
                V3 along = new V3(0f, 0f, end);
                for (int i = 1; i < heights.Count; i++)
                    Bar(Skin(heights[i - 1]) + along, Skin(heights[i]) + along, 0.08f, 0.08f, color);
                // Handles that reach over the railing
                V3 foot = Skin(top) + along;
                Bar(foot, foot + new V3(0f, 1.15f, 0f), 0.08f, 0.08f, color);
                Bar(foot + new V3(0f, 1.15f, 0f), foot + new V3(-side * 0.5f, 1.15f, 0f), 0.08f, 0.08f, color);
            }
            for (float y = DEEP + 0.2f; y < top; y += 0.35f)
            {
                V3 middle = Skin(y);
                Bar(middle - new V3(0f, 0f, HALF), middle + new V3(0f, 0f, HALF), 0.06f, 0.06f, color);
            }
        }

        private static float LevelHeight(Func<int, int, V3> spot, int steps, int level, float z)
        {
            for (int i = 0; i < steps; i++)
            {
                V3 p = spot(i, level), q = spot(i + 1, level);
                if (z >= p.Z && z <= q.Z)
                    return CityMath.Lerp(p.Y, q.Y, (z - p.Z) / (q.Z - p.Z));
            }
            return spot(steps, level).Y;
        }

        /// <summary>
        /// An anchor that hangs on a hull.
        /// </summary>
        /// <param name="spot">The skin of the hull at a place along it</param>
        public void Anchor(float side, Func<float, V3> spot, float z, float scale)
        {
            V3 middle = spot(z) + new V3(side * 0.12f * scale, 0f, 0f);
            V3 along = (spot(z + 0.5f) - spot(z - 0.5f)).Normalized, low = new V3(-side * 0.35f, -1f, 0f).Normalized;
            V3 end = middle + low * (1.1f * scale);
            Bar(middle - low * (0.1f * scale), end, 0.24f * scale, 0.2f * scale, BLACK);
            Both(s => Bar(end, end + along * (s * 0.75f * scale) - low * (0.4f * scale), 0.24f * scale, 0.24f * scale, BLACK));
            Bar(middle - low * 0.1f - along * (0.35f * scale), middle - low * 0.1f + along * (0.35f * scale), 0.3f * scale, 0.5f * scale, STEEL);
        }

        #endregion
    }
}

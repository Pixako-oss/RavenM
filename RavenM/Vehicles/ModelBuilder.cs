using System;
using System.Collections.Generic;
using System.Linq;
using RavenM.Cities;

namespace RavenM.Vehicles
{
    /// <summary>
    /// A spot on a flat surface.
    /// </summary>
    public struct V2
    {
        public float X, Y;

        public V2(float x, float y)
        {
            X = x;
            Y = y;
        }
    }

    /// <summary>
    /// Something painted on a surface. It becomes part of the surface, so it can't flicker.
    /// </summary>
    public class Mark
    {
        /// <summary>A hole</summary>
        public const int NONE = -2;

        /// <summary>Convex</summary>
        public V2[] Shape;
        public int Color;
    }

    /// <summary>
    /// The shapes that vehicles are made of.
    /// </summary>
    public partial class ModelBuilder
    {
        /// <summary>The color of whoever owns the vehicle</summary>
        public const int TEAM = -1;

        public readonly VehicleModel Model;

        private int part;
        private bool isDetail;

        // Where the current thing is, and its directions.
        private V3 origin = new V3(0f, 0f, 0f), right = new V3(1f, 0f, 0f), up = new V3(0f, 1f, 0f), front = new V3(0f, 0f, 1f);

        public ModelBuilder(string id, string name)
        {
            Model = new VehicleModel { Id = id, Name = name };
            Model.Parts.Add(new ModelPart { Name = "body" });
        }

        #region Places

        private V3 World(V3 p) => origin + right * p.X + up * p.Y + front * p.Z;

        /// <summary>
        /// Builds something around another spot.
        /// </summary>
        /// <param name="yaw">To the right</param>
        /// <param name="pitch">Front up</param>
        /// <param name="roll">Right side up</param>
        public void At(float x, float y, float z, Action build, float yaw = 0f, float pitch = 0f, float roll = 0f)
        {
            V3 o = origin, r = right, u = up, f = front;
            origin = World(new V3(x, y, z));
            void Turn(ref V3 a, ref V3 b, float angle)
            {
                V3 old = a;
                float cos = CityMath.Cos(angle), sin = CityMath.Sin(angle);
                a = old * cos + b * sin;
                b = b * cos - old * sin;
            }
            Turn(ref front, ref right, yaw);
            Turn(ref front, ref up, pitch);
            Turn(ref right, ref up, roll);
            build();
            origin = o;
            right = r;
            up = u;
            front = f;
        }

        /// <summary>
        /// Builds something once on each side. The argument is 1 for the right and -1 for the left.
        /// </summary>
        public static void Both(Action<float> build)
        {
            build(1f);
            build(-1f);
        }

        /// <summary>
        /// Starts a part that can move. Its shapes are around its pivot.
        /// </summary>
        public void Part(string name, float x, float y, float z, Action build, float yaw = 0f, float pitch = 0f)
        {
            int oldPart = part;
            V3 o = origin, r = right, u = up, f = front;
            Model.Parts.Add(new ModelPart { Name = name, Parent = part, Pivot = World(new V3(x, y, z)), Yaw = yaw, Pitch = pitch });
            part = Model.Parts.Count - 1;
            origin = new V3(0f, 0f, 0f);
            right = new V3(1f, 0f, 0f);
            up = new V3(0f, 1f, 0f);
            front = new V3(0f, 0f, 1f);
            build();
            part = oldPart;
            origin = o;
            right = r;
            up = u;
            front = f;
        }

        /// <summary>
        /// Builds something that is too small to be seen from far away.
        /// </summary>
        public void Detail(Action build)
        {
            bool old = isDetail;
            isDetail = true;
            build();
            isDetail = old;
        }

        public void Muzzle(float x, float y, float z) => Model.Parts[part].Muzzles.Add(World(new V3(x, y, z)));

        public ModelSeat Seat(ModelSeatKind kind, float x, float y, float z, float yaw = 0f, bool isEnclosed = false, bool isStanding = true,
            string turret = null, string gun = null)
        {
            var seat = new ModelSeat
            {
                Kind = kind,
                Part = part,
                Position = World(new V3(x, y, z)),
                Yaw = yaw,
                IsEnclosed = isEnclosed,
                IsStanding = isStanding,
                Turret = turret,
                Gun = gun,
            };
            Model.Seats.Add(seat);
            return seat;
        }

        /// <summary>
        /// Works out how big everything became.
        /// </summary>
        public VehicleModel Finish()
        {
            V3 low = new V3(1e9f, 1e9f, 1e9f), high = low * -1f;
            foreach (var solid in Model.Solids)
            {
                V3 pivot = new V3(0f, 0f, 0f);
                for (int i = solid.Part; i >= 0; i = Model.Parts[i].Parent)
                    pivot += Model.Parts[i].Pivot;
                var points = solid.Points ?? new[] { solid.BoxCenter - solid.BoxSize.Value * 0.5f, solid.BoxCenter + solid.BoxSize.Value * 0.5f };
                foreach (var p in points.Select(x => x + pivot))
                {
                    low = new V3(Math.Min(low.X, p.X), Math.Min(low.Y, p.Y), Math.Min(low.Z, p.Z));
                    high = new V3(Math.Max(high.X, p.X), Math.Max(high.Y, p.Y), Math.Max(high.Z, p.Z));
                }
            }
            Model.Size = high - low;
            Model.Draft = Math.Max(0f, -low.Y);
            return Model;
        }

        #endregion

        #region Faces

        private void Add(int color, IList<V3> corners, V3 normal)
        {
            var mesh = isDetail ? Model.Parts[part].Details : Model.Parts[part].Mesh;
            int first = mesh.Corners.Count;
            foreach (var corner in corners)
            {
                mesh.Corners.Add(corner);
                mesh.Normals.Add(normal);
                mesh.Colors.Add(color);
            }
            for (int i = 2; i < corners.Count; i++)
                mesh.Triangles.AddRange(new[] { first, first + i - 1, first + i });
        }

        /// <summary>
        /// A flat convex face, whose front looks away from a spot.
        /// </summary>
        public void Face(int color, V3 inside, params V3[] corners)
        {
            var points = new List<V3>();
            foreach (var corner in corners.Select(World))
            {
                if (points.Count == 0 || ((corner - points[points.Count - 1]).Length > 1e-4f && (corner - points[0]).Length > 1e-4f))
                    points.Add(corner);
            }
            if (points.Count < 3)
                return;
            V3 normal = new V3(0f, 0f, 0f), middle = new V3(0f, 0f, 0f);
            for (int i = 0; i < points.Count; i++)
            {
                normal += V3.Cross(points[i] - points[0], points[(i + 1) % points.Count] - points[0]);
                middle += points[i] * (1f / points.Count);
            }
            if (normal.Length < 1e-7f)
                return;
            if (V3.Dot(normal, middle - World(inside)) < 0f)
            {
                normal *= -1f;
                points.Reverse();
            }
            Add(color, points, normal.Normalized);
        }

        /// <summary>
        /// A flat convex surface with things painted on it.
        /// </summary>
        /// <param name="middle">The spot (0, 0) of the shape</param>
        /// <param name="inside">A spot behind it</param>
        public void Sheet(int color, V3 inside, V3 middle, V3 x, V3 y, V2[] shape, IEnumerable<Mark> marks = null)
        {
            foreach (var piece in Cut(color, shape, marks))
            {
                if (piece.Color != Mark.NONE)
                    Face(piece.Color, inside, piece.Shape.Select(p => middle + x * p.X + y * p.Y).ToArray());
            }
        }

        /// <summary>
        /// Divides a surface into convex pieces with one color each. Later marks cover earlier ones.
        /// </summary>
        public static List<Mark> Cut(int color, V2[] shape, IEnumerable<Mark> marks)
        {
            var pieces = new List<Mark> { new Mark { Color = color, Shape = shape } };
            if (marks == null)
                return pieces;
            foreach (var mark in marks)
            {
                var next = new List<Mark>();
                foreach (var piece in pieces)
                {
                    if (!Touch(piece.Shape, mark.Shape))
                    {
                        next.Add(piece);
                        continue;
                    }
                    // Cuts off what is outside of each edge. The rest is under the mark.
                    var rest = piece.Shape;
                    float turn = Area(mark.Shape) < 0f ? -1f : 1f;
                    for (int i = 0; i < mark.Shape.Length && rest.Length > 2; i++)
                    {
                        V2 a = mark.Shape[i], b = mark.Shape[(i + 1) % mark.Shape.Length];
                        var outside = Half(rest, a, b, -turn);
                        if (outside.Length > 2 && Math.Abs(Area(outside)) > 1e-4f)
                            next.Add(new Mark { Color = piece.Color, Shape = outside });
                        rest = Half(rest, a, b, turn);
                    }
                    if (rest.Length > 2 && Math.Abs(Area(rest)) > 1e-4f)
                        next.Add(new Mark { Color = mark.Color, Shape = rest });
                }
                pieces = next;
            }
            return pieces;
        }

        private static float Side(V2 a, V2 b, V2 p) => (b.X - a.X) * (p.Y - a.Y) - (b.Y - a.Y) * (p.X - a.X);

        private static float Area(V2[] shape)
        {
            float area = 0f;
            for (int i = 0; i < shape.Length; i++)
            {
                V2 a = shape[i], b = shape[(i + 1) % shape.Length];
                area += (a.X * b.Y - b.X * a.Y) / 2f;
            }
            return area;
        }

        /// <summary>
        /// Whether two convex shapes overlap.
        /// </summary>
        private static bool Touch(V2[] a, V2[] b)
        {
            bool Apart(V2[] edges, V2[] others)
            {
                float turn = Area(edges) < 0f ? -1f : 1f;
                for (int i = 0; i < edges.Length; i++)
                {
                    V2 from = edges[i], to = edges[(i + 1) % edges.Length];
                    float length = (float)Math.Sqrt((to.X - from.X) * (to.X - from.X) + (to.Y - from.Y) * (to.Y - from.Y));
                    if (length > 1e-5f && others.All(p => Side(from, to, p) * turn < 1e-4f * length))
                        return true;
                }
                return false;
            }
            return !Apart(a, b) && !Apart(b, a);
        }

        /// <summary>
        /// What is left of a convex shape on one side of a line.
        /// </summary>
        private static V2[] Half(V2[] shape, V2 a, V2 b, float turn)
        {
            var result = new List<V2>();
            for (int i = 0; i < shape.Length; i++)
            {
                V2 p = shape[i], q = shape[(i + 1) % shape.Length];
                float from = Side(a, b, p) * turn, to = Side(a, b, q) * turn;
                if (from >= 0f)
                    result.Add(p);
                if ((from > 0f && to < 0f) || (from < 0f && to > 0f))
                {
                    float t = from / (from - to);
                    result.Add(new V2(p.X + (q.X - p.X) * t, p.Y + (q.Y - p.Y) * t));
                }
            }
            return result.ToArray();
        }

        #endregion

        #region Marks

        public static Mark Rect(float x, float y, float width, float height, int color)
        {
            return new Mark
            {
                Color = color,
                Shape = new[] { new V2(x - width / 2f, y - height / 2f), new V2(x + width / 2f, y - height / 2f), new V2(x + width / 2f, y + height / 2f), new V2(x - width / 2f, y + height / 2f) },
            };
        }

        public static Mark Line(float x1, float y1, float x2, float y2, float width, int color)
        {
            float dx = x2 - x1, dy = y2 - y1, scale = width / 2f / (float)Math.Sqrt(dx * dx + dy * dy);
            float nx = -dy * scale, ny = dx * scale;
            return new Mark { Color = color, Shape = new[] { new V2(x1 - nx, y1 - ny), new V2(x2 - nx, y2 - ny), new V2(x2 + nx, y2 + ny), new V2(x1 + nx, y1 + ny) } };
        }

        public static Mark Disc(float x, float y, float radius, int color, int sides = 16)
        {
            return new Mark
            {
                Color = color,
                Shape = Enumerable.Range(0, sides).Select(i => new V2(x + CityMath.Cos(360f * i / sides) * radius, y + CityMath.Sin(360f * i / sides) * radius)).ToArray(),
            };
        }

        public static IEnumerable<Mark> Ring(float x, float y, float radius, float width, int color, int inner, int sides = 16)
        {
            yield return Disc(x, y, radius, color, sides);
            yield return Disc(x, y, radius - width, inner, sides);
        }

        // The seven lines of a digit, as on a calculator.
        private static readonly string[] digits = { "abcdef", "bc", "abged", "abgcd", "fgbc", "afgcd", "afgedc", "abc", "abcdefg", "abcdfg" };

        /// <summary>
        /// A number, for hulls and decks.
        /// </summary>
        public static IEnumerable<Mark> Number(string text, float x, float y, float height, int color)
        {
            float width = height * 0.55f, line = height * 0.17f, step = width + line * 1.3f;
            for (int i = 0; i < text.Length; i++)
            {
                float middle = x + (i - (text.Length - 1) / 2f) * step, w = width / 2f - line / 2f, h = height / 2f - line / 2f;
                foreach (char side in digits[text[i] - '0'])
                {
                    switch (side)
                    {
                        case 'a': yield return Rect(middle, y + h, width, line, color); break;
                        case 'g': yield return Rect(middle, y, width, line, color); break;
                        case 'd': yield return Rect(middle, y - h, width, line, color); break;
                        case 'b': yield return Rect(middle + w, y + h / 2f, line, h + line, color); break;
                        case 'c': yield return Rect(middle + w, y - h / 2f, line, h + line, color); break;
                        case 'e': yield return Rect(middle - w, y - h / 2f, line, h + line, color); break;
                        case 'f': yield return Rect(middle - w, y + h / 2f, line, h + line, color); break;
                    }
                }
            }
        }

        /// <summary>
        /// A row of windows or other rectangles.
        /// </summary>
        public static IEnumerable<Mark> Row(float from, float to, float y, int count, float width, float height, int color)
        {
            for (int i = 0; i < count; i++)
                yield return Rect(CityMath.Lerp(from, to, count == 1 ? 0.5f : i / (count - 1f)), y, width, height, color);
        }

        #endregion
    }
}

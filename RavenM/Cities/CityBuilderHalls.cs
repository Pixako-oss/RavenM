using System;
using System.Collections.Generic;
using System.Linq;

namespace RavenM.Cities
{
    /// <summary>
    /// The inside of landmarks. Their walls are made at the end, when it's known what hangs on them: everything dark that
    /// looks like a window or a door becomes one. Halls that stand in each other share their rooms.
    /// </summary>
    public partial class CityBuilder
    {
        private class HallPlan
        {
            public V3 Middle;
            public float Yaw, Width, Depth, Floor, Top;
            public int Surface, Roof;
            public List<Opening>[] Openings;
            public List<float> Levels;
            public int Group;
            public HallPlan Below, Above;
            public Shaft Stairs;
            public int Index;
            /// <summary>Which of the two flights comes first, so that it goes on from the hall below</summary>
            public int FirstLane;
            /// <summary>Without desks</summary>
            public bool IsEmpty;

            public float SideLength(int side) => side % 2 == 0 ? Width : Depth;
            public float SideAway(int side) => (side % 2 == 0 ? Depth : Width) / 2f;
        }

        /// <summary>
        /// A hole in a wall. X goes along the wall, and Y starts at the lowest floor.
        /// </summary>
        private class Opening
        {
            public float Left, Right, Bottom, Top;
            public bool HasGlass;
        }

        /// <summary>
        /// Two flights of stairs next to each other, in the middle of this rectangle.
        /// </summary>
        private class Shaft
        {
            public float X, Z, Yaw, Length;
        }

        private readonly List<HallPlan> halls = new List<HallPlan>();

        /// <summary>
        /// The same as `Box`, but with rooms inside. For large parts of landmarks that stand on the ground or on another hall.
        /// </summary>
        public void Hall(float x, float y, float z, float width, float height, float depth, int surface, int top = -1, float yaw = 0f, bool isEmpty = false)
        {
            At(x, y, z, yaw, () =>
            {
                Only(CityDetail.Far, () => Box(0f, 0f, 0f, width, height, depth, surface, top, 0f, false));
                // The paving around it must not come through the floor.
                GroundUnder(origin.X, origin.Z, width, depth, turn, out _, out float highest);
                float floor = Math.Max(origin.Y + 0.05f, Math.Min(highest + 0.18f, origin.Y + height - 3f)) - origin.Y;
                halls.Add(new HallPlan { Middle = origin, Yaw = turn, Width = width, Depth = depth, Floor = origin.Y + floor, Top = origin.Y + height, Surface = surface, Roof = top == -1 ? surface : top, IsEmpty = isEmpty, Index = halls.Count });
            });
        }

        private static V3 LocalOf(HallPlan hall, V3 spot)
        {
            float sin = CityMath.Sin(hall.Yaw), cos = CityMath.Cos(hall.Yaw), x = spot.X - hall.Middle.X, z = spot.Z - hall.Middle.Z;
            return new V3(x * cos - z * sin, spot.Y - hall.Floor, x * sin + z * cos);
        }

        private static V3 WorldOf(HallPlan hall, float x, float y, float z)
        {
            float sin = CityMath.Sin(hall.Yaw), cos = CityMath.Cos(hall.Yaw);
            return new V3(hall.Middle.X + x * cos + z * sin, hall.Floor + y, hall.Middle.Z - x * sin + z * cos);
        }

        /// <summary>
        /// Where a spot on one of the walls is. `away` goes outwards.
        /// </summary>
        private static V3 OnWall(HallPlan hall, int side, float along, float y, float away)
        {
            float sin = CityMath.Sin(side * 90f), cos = CityMath.Cos(side * 90f), z = -hall.SideAway(side) - away;
            return WorldOf(hall, along * cos + z * sin, y, -along * sin + z * cos);
        }

        private static bool Contains(HallPlan hall, V3 spot, float margin)
        {
            var local = LocalOf(hall, spot);
            return Math.Abs(local.X) < hall.Width / 2f - margin && Math.Abs(local.Z) < hall.Depth / 2f - margin && local.Y > -0.5f && spot.Y < hall.Top - 0.05f;
        }

        private void BuildHalls()
        {
            if (halls.Count == 0)
                return;
            var gone = new HashSet<Side>();
            foreach (var hall in halls)
            {
                hall.Openings = new[] { new List<Opening>(), new List<Opening>(), new List<Opening>(), new List<Opening>() };
                for (int side = 0; side < 4; side++)
                {
                    PictureOpenings(hall, side);
                    DarkOpenings(hall, side, gone);
                }
            }
            foreach (var face in gone)
                MoveToFar(face);
            walls.RemoveAll(gone.Contains);

            FindGroups();
            foreach (var group in halls.GroupBy(x => x.Group).ToList())
                FindLevels(group.ToList());
            foreach (var group in halls.GroupBy(x => x.Group).ToList())
            {
                foreach (var hall in group)
                    AddDoors(hall);
                RemoveBlocked(group);
                FindStairs(group.ToList());
            }
#if HALLS
            foreach (var h in halls)
                Console.WriteLine($"  hall {h.Index} group {h.Group} at {h.Middle.X:0},{h.Floor:0.0},{h.Middle.Z:0} yaw {h.Yaw} {h.Width:0}x{h.Depth:0} top {h.Top:0.0} levels {string.Join("/", h.Levels.Select(l => l.ToString("0.0")))} stairs {(h.Stairs == null ? "no" : $"{h.Stairs.X:0.0},{h.Stairs.Z:0.0} yaw {h.Stairs.Yaw} long {h.Stairs.Length:0.0}")} above {h.Above?.Index} doors {string.Join(" ", h.Openings.Select(o => o.Count(x => !x.HasGlass) + "+" + o.Count(x => x.HasGlass)))}");
#endif
            foreach (var hall in halls)
            {
                At(hall.Middle.X, hall.Floor, hall.Middle.Z, hall.Yaw, () =>
                {
                    Only(CityDetail.Near, () => HallEnds(hall));
                    Only(CityDetail.Near, () => HallWalls(hall, PlainOf(hall.Surface), -1));
                    Only(CityDetail.Hollow, () => HallHollow(hall));
                    Only(CityDetail.Close, () => Inside(() => HallRooms(hall)));
                });
            }
        }

        #region What the walls look like

        /// <summary>
        /// Walls with a picture of windows get them at the same spots.
        /// </summary>
        private void PictureOpenings(HallPlan hall, int side)
        {
            if (!HasWholeTiles(hall.Surface) || Map.Materials[hall.Surface].Texture == CityTexture.Shops)
                return;
            var material = Map.Materials[hall.Surface];
            float across = material.Texture == CityTexture.Glass ? 4f : 2f, bottom = hall.Middle.Y - hall.Floor, height = hall.Top - hall.Middle.Y, length = hall.SideLength(side);
            int columns = Parts(length, material.Width / across), rows = Parts(height, material.Height / across);
            float wide = length / columns, high = height / rows;
            var hole = HoleOf(hall.Surface);
            for (int row = 0; row < rows; row++)
            {
                float low = bottom + (row + hole.Bottom) * high, up = bottom + (row + hole.Top) * high;
                if (low < 0.1f)
                    continue;
                for (int column = 0; column < columns; column++)
                    AddOpening(hall, side, new Opening { Left = -length / 2f + (column + hole.Left) * wide, Right = -length / 2f + (column + hole.Right) * wide, Bottom = low, Top = up, HasGlass = true });
            }
        }

        private void DarkOpenings(HallPlan hall, int side, HashSet<Side> gone)
        {
            V3 normal = OnWall(hall, side, 0f, 0f, 1f) - OnWall(hall, side, 0f, 0f, 0f), right = OnWall(hall, side, 1f, 0f, 0f) - OnWall(hall, side, 0f, 0f, 0f), start = OnWall(hall, side, 0f, 0f, 0f);
            float half = hall.SideLength(side) / 2f - THICK, top = hall.Top - hall.Floor - 0.45f;
            var small = new List<KeyValuePair<Side, Opening>>();
            foreach (var face in walls)
            {
                if (!IsDark(face.Surface) || V3.Dot(face.Mesh.Normals[face.First], normal) < 0.99f)
                    continue;
                float left = float.MaxValue, end = float.MinValue, low = float.MaxValue, high = float.MinValue, away = 0f;
                for (int i = 0; i < 4; i++)
                {
                    var spot = face.Mesh.Vertices[face.First + i] - start;
                    float along = V3.Dot(spot, right);
                    left = Math.Min(left, along);
                    end = Math.Max(end, along);
                    low = Math.Min(low, spot.Y);
                    high = Math.Max(high, spot.Y);
                    away = Math.Max(away, Math.Abs(V3.Dot(spot, normal) - 0.25f));
                }
                if (away > 0.4f || end - left > 14f || high - low > 20f)
                    continue;
                if (end - left < 0.5f || high - low < 0.7f)
                {
                    small.Add(new KeyValuePair<Side, Opening>(face, new Opening { Left = left, Right = end, Bottom = low, Top = high }));
                    continue;
                }
                left = Math.Max(left, -half);
                end = Math.Min(end, half);
                high = Math.Min(high, top);
                low = Math.Max(low, 0f);
                if (end - left < 0.45f || high - low < 0.6f)
                    continue;
                gone.Add(face);
                // Things on the wall at this spot would be in the way.
                Map.Boxes.RemoveAll(x => x.Size.X < 15f && Math.Min(x.Size.X, x.Size.Z) < 0.9f && IsIn(x));
                bool isDoor = low < 0.9f && high > 1.9f && end - left > 1f;
                AddOpening(hall, side, new Opening { Left = left, Right = end, Bottom = isDoor ? 0f : low, Top = high, HasGlass = !isDoor });

                bool IsIn(CityBox box)
                {
                    var spot = box.Center - start;
                    float along = V3.Dot(spot, right), out_ = V3.Dot(spot, normal), wide = Math.Max(box.Size.X, box.Size.Z) / 2f;
                    return Math.Abs(out_) < 0.6f && along - wide > left - 0.15f && along + wide < end + 0.15f
                        && spot.Y - box.Size.Y / 2f > low - 0.9f && spot.Y + box.Size.Y / 2f < high + 0.5f;
                }
            }
            // The rest of a round window would float in the hole that its larger parts made.
            foreach (var part in small)
                if (hall.Openings[side].Any(x => x.Left < part.Value.Left + 0.15f && x.Right > part.Value.Right - 0.15f && x.Bottom < part.Value.Bottom + 0.15f && x.Top > part.Value.Top - 0.15f))
                    gone.Add(part.Key);
        }

        private bool IsDark(int surface)
        {
            int color = surface >= PALETTE_OFFSET ? Map.Palette[surface - PALETTE_OFFSET] : Map.Materials[surface].Texture == CityTexture.Glass || Map.Materials[surface].Texture == CityTexture.Planks ? Map.Materials[surface].Color : 0xFFFFFF;
            return ((color >> 16) & 255) * 0.3f + ((color >> 8) & 255) * 0.59f + (color & 255) * 0.11f < 92f;
        }

        /// <summary>
        /// Adds an opening, or makes another one larger that is at the same spot.
        /// </summary>
        private static void AddOpening(HallPlan hall, int side, Opening added)
        {
            var list = hall.Openings[side];
            while (true)
            {
                var other = list.Find(x => x.Left < added.Right + 0.12f && added.Left < x.Right + 0.12f && x.Bottom < added.Top + 0.12f && added.Bottom < x.Top + 0.12f);
                if (other == null)
                    break;
                list.Remove(other);
                added = new Opening
                {
                    Left = Math.Min(other.Left, added.Left),
                    Right = Math.Max(other.Right, added.Right),
                    Bottom = Math.Min(other.Bottom, added.Bottom),
                    Top = Math.Max(other.Top, added.Top),
                    HasGlass = other.HasGlass && added.HasGlass,
                };
            }
            list.Add(added);
        }

        /// <summary>
        /// A flat window is only needed while the wall is flat too.
        /// </summary>
        private void MoveToFar(Side face)
        {
            var spots = face.Mesh.Vertices;
            // Further out, because the screen can't tell them apart from that far away.
            var ahead = face.Mesh.Normals[face.First] * 0.1f;
            V3 a = spots[face.First] + ahead, b = spots[face.First + 1] + ahead, c = spots[face.First + 2] + ahead, d = spots[face.First + 3] + ahead;
            var hall = halls.OrderBy(x => Flat(x.Middle, a)).First();
            At(hall.Middle.X, hall.Middle.Y, hall.Middle.Z, 0f, () => Only(CityDetail.Far, () => Face(face.Surface, a, b, c, d, false)));
            for (int i = 1; i < 4; i++)
                spots[face.First + i] = a;
        }

        #endregion

        #region Rooms

        private void FindGroups()
        {
            foreach (var hall in halls)
                hall.Group = hall.Index;
            foreach (var one in halls)
            {
                foreach (var two in halls)
                {
                    if (one.Index >= two.Index || Flat(one.Middle, two.Middle) > (one.Width + one.Depth + two.Width + two.Depth) / 2f)
                        continue;
                    // Is one on top of the other?
                    foreach (var pair in new[] { new[] { one, two }, new[] { two, one } })
                    {
                        if (Math.Abs(pair[0].Top - pair[1].Floor) < 0.8f && Contains(pair[0], new V3(pair[1].Middle.X, pair[0].Floor + 1f, pair[1].Middle.Z), 2f) && pair[0].Above == null)
                        {
                            pair[0].Above = pair[1];
                            pair[1].Below = pair[0];
                        }
                    }
                    if (one.Top < two.Floor + 1f || two.Top < one.Floor + 1f || Math.Abs(one.Floor - two.Floor) > 1f || !DoMeet(one, two))
                        continue;
                    int old = two.Group;
                    foreach (var hall in halls.Where(x => x.Group == old).ToList())
                        hall.Group = one.Group;
                }
            }
            foreach (var group in halls.GroupBy(x => x.Group))
            {
                // One floor for all of them
                float floor = group.Max(x => x.Floor);
                foreach (var hall in group.Where(x => x.Floor < floor - 0.001f))
                {
                    float by = floor - hall.Floor;
                    hall.Floor = floor;
                    foreach (var opening in hall.Openings.SelectMany(x => x))
                    {
                        opening.Bottom = Math.Max(0f, opening.Bottom - by);
                        opening.Top -= by;
                    }
                }
            }
        }

        private static bool DoMeet(HallPlan one, HallPlan two)
        {
            foreach (var pair in new[] { new[] { one, two }, new[] { two, one } })
            {
                for (int i = 0; i <= 8; i++)
                {
                    for (int j = 0; j <= 8; j++)
                    {
                        if (Contains(pair[1], WorldOf(pair[0], pair[0].Width * (i / 8f - 0.5f), 1.2f, pair[0].Depth * (j / 8f - 0.5f)), 0.6f))
                            return true;
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// Floors are where they cut as few windows in half as possible.
        /// </summary>
        private static void FindLevels(List<HallPlan> group)
        {
            float top = group.Max(x => x.Top - x.Floor);
            var levels = new List<float> { 0f };
            var openings = group.SelectMany(x => x.Openings).SelectMany(x => x).ToList();
            while (true)
            {
                float last = levels[levels.Count - 1], next = -1f;
                int fewest = int.MaxValue;
                // Not so high that the stairs get too long
                for (float at = last + 3.3f; at < Math.Min(top - 2.6f, last + 5f); at += 0.1f)
                {
                    int cut = openings.Count(x => x.Bottom < at + 0.25f && x.Top > at - SLAB - 0.05f);
                    if (cut >= fewest)
                        continue;
                    fewest = cut;
                    next = at;
                }
                if (next < 0f)
                    break;
                levels.Add(next);
            }
            foreach (var hall in group)
                hall.Levels = levels.Where(x => x < hall.Top - hall.Floor - 2.5f).ToList();
        }

        private bool IsFreeOfBoxes(V3 spot, float yaw, float width, float height, float depth)
        {
            for (float x = -0.5f; x <= 0.5f; x += 0.25f)
            {
                for (float z = -0.5f; z <= 0.5f; z += 0.25f)
                {
                    float px = spot.X + x * width * CityMath.Cos(yaw) + z * depth * CityMath.Sin(yaw), pz = spot.Z - x * width * CityMath.Sin(yaw) + z * depth * CityMath.Cos(yaw);
                    foreach (var box in near)
                    {
                        if (box.Center.Y + box.Size.Y / 2f > spot.Y + 0.5f && box.Center.Y - box.Size.Y / 2f < spot.Y + height
                            && OutsideOf(px, pz, box.Center.X, box.Center.Z, box.Size.X, box.Size.Z, box.Yaw) < 0.15f)
                            return false;
                    }
                }
            }
            return true;
        }

        private List<CityBox> near = new List<CityBox>();
        private readonly List<V3> nearSolids = new List<V3>();

        private void LookAround(HallPlan hall)
        {
            float reach = (hall.Width + hall.Depth) / 2f + 6f;
            near = Map.Boxes.FindAll(x => Flat(x.Center, hall.Middle) < reach + (x.Size.X + x.Size.Z) / 2f);
            // The roof and the floor of the halls themselves don't count.
            near.RemoveAll(x => halls.Any(h => Flat(h.Middle, x.Center) < 0.01f && Math.Abs(h.Width - x.Size.X) < 0.01f && Math.Abs(h.Depth - x.Size.Z) < 0.01f));
            nearSolids.Clear();
            foreach (var solid in Map.Solids)
            {
                for (int i = 0; i < solid.Triangles.Count; i += 3)
                {
                    V3 p = solid.Vertices[solid.Triangles[i]], q = solid.Vertices[solid.Triangles[i + 1]] - p, r = solid.Vertices[solid.Triangles[i + 2]] - p;
                    if (Flat(p, hall.Middle) > reach + 60f)
                        continue;
                    int steps = Math.Min(60, 1 + (int)Math.Max(q.Length, r.Length));
                    for (int u = 0; u <= steps; u++)
                    {
                        for (int v = 0; v <= steps - u; v++)
                        {
                            var spot = p + q * (u / (float)steps) + r * (v / (float)steps);
                            if (Flat(spot, hall.Middle) < reach)
                                nearSolids.Add(spot);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Every hall on the ground can be entered from several sides.
        /// </summary>
        private void AddDoors(HallPlan hall)
        {
            if (hall.Below != null)
                return;
            LookAround(hall);
            const float WIDTH = 2f, HEIGHT = 2.6f;
            for (int side = 0; side < 4; side++)
            {
                float length = hall.SideLength(side);
                var list = hall.Openings[side];
                foreach (var door in list.Where(x => !x.HasGlass).ToList())
                {
                    if (!IsGood((door.Left + door.Right) / 2f) && !list.Exists(x => false))
                    {
                        // It only looked like a door.
                        door.HasGlass = true;
                        door.Bottom = Math.Min(0.5f, door.Top - 0.5f);
                    }
                }
                int found = list.Count(x => !x.HasGlass), wanted = length > 40f ? 3 : length > 20f ? 2 : 1;
                foreach (float part in new[] { 0f, 0.3f, -0.3f, 0.15f, -0.15f, 0.22f, -0.22f, 0.38f, -0.38f, 0.08f, -0.08f })
                {
                    if (found >= wanted)
                        break;
                    float at = length * part;
                    if (Math.Abs(at) > length / 2f - THICK - WIDTH / 2f - 0.2f || !IsGood(at) || list.Exists(x => !x.HasGlass && x.Left < at + 8f && x.Right > at - 8f))
                        continue;
                    AddOpening(hall, side, new Opening { Left = at - WIDTH / 2f, Right = at + WIDTH / 2f, Bottom = 0f, Top = Math.Min(HEIGHT, hall.Top - hall.Floor - 0.5f) });
                    found++;
                }

                bool IsGood(float at)
                {
                    V3 front = OnWall(hall, side, at, 0f, 1.6f), further = OnWall(hall, side, at, 0f, 3f);
                    if (halls.Exists(x => x != hall && Contains(x, front + new V3(0f, 1f, 0f), -0.6f)))
                        return false;
                    if (nearSolids.Exists(x => Flat(x, front) < 0.95f && x.Y > front.Y + 0.5f && x.Y < front.Y + 3f))
                        return false;
                    // Something to stand on, no more than a step away
                    float stand = Math.Max(Height(front.X, front.Z), near.Where(x => OutsideOf(front.X, front.Z, x.Center.X, x.Center.Z, x.Size.X, x.Size.Z, x.Yaw) <= 0f && x.Center.Y + x.Size.Y / 2f < front.Y + 0.55f)
                        .Select(x => x.Center.Y + x.Size.Y / 2f).DefaultIfEmpty(float.MinValue).Max());
                    return Math.Abs(stand - front.Y) < 0.55f && IsFreeOfBoxes(OnWall(hall, side, at, 0f, 1.4f), hall.Yaw + side * 90f, 1.6f, 2.2f, 2.4f) && Height(further.X, further.Z) > 0.2f;
                }
            }
        }

        /// <summary>
        /// There are no walls where halls meet.
        /// </summary>
        private void RemoveBlocked(IEnumerable<HallPlan> group)
        {
            var all = group.ToList();
            foreach (var hall in all)
            {
                for (int side = 0; side < 4; side++)
                {
                    float length = hall.SideLength(side);
                    foreach (var other in all.Where(x => x != hall))
                    {
                        float from = float.NaN;
                        for (float at = -length / 2f; at <= length / 2f + 0.25f; at += 0.25f)
                        {
                            bool isIn = at <= length / 2f && Contains(other, OnWall(hall, side, at, 1f, -THICK / 2f), THICK * 0.9f);
                            if (isIn && float.IsNaN(from))
                                from = at;
                            if (isIn || float.IsNaN(from))
                                continue;
                            float to = at - 0.25f;
                            if (to - from > 0.5f)
                                hall.Openings[side].Add(new Opening { Left = from, Right = to, Bottom = -1f, Top = Math.Min(other.Top, hall.Top) - hall.Floor - 0.4f });
                            from = float.NaN;
                        }
                    }
                }
            }
        }

        private void FindStairs(List<HallPlan> group)
        {
            float served = 0f;
            // Halls with enough space for them come first.
            foreach (bool isNarrow in new[] { false, true })
            foreach (var hall in group.OrderByDescending(x => x.Top).ThenByDescending(x => x.Width * x.Depth))
            {
                if (hall.Stairs != null)
                    continue;
                bool isLast = hall.Above == null;
                if (hall.Levels.Count < 2 && isLast || hall.Levels[hall.Levels.Count - 1] + hall.Floor < served)
                    continue;
                // The steepest part decides how long they are.
                var heights = new List<float>();
                for (var part = hall; part != null; part = part.Above)
                {
                    for (int i = 1; i < part.Levels.Count; i++)
                        heights.Add(part.Levels[i] - part.Levels[i - 1]);
                    if (part.Above != null)
                        heights.Add(part.Above.Floor - part.Floor - part.Levels[part.Levels.Count - 1]);
                }
                float least = heights.DefaultIfEmpty(3.5f).Max() * 1.12f, length = Math.Max(FLIGHT, least);
                LookAround(hall);
                var why = new List<string>();
hall.Stairs = isNarrow ? Search(Math.Max(least, 4.5f), 2.2f, true) ?? Search(Math.Max(least, 4.5f), 2.2f, false) : Search(length, 3f, true) ?? Search(Math.Max(least, 4.8f), 3f, false);
#if HALLS
                Console.WriteLine($"  search {hall.Index} length {length:0.0} levels {hall.Levels.Count} {(hall.Stairs == null ? "failed " + string.Join(" ", why.GroupBy(x => x).Select(x => x.Key + ":" + x.Count())) : "ok")}");
#endif
                if (hall.Stairs == null)
                    continue;
                served = hall.Levels[hall.Levels.Count - 1] + hall.Floor + 1f;

                Shaft Search(float flight, float landings, bool keepsDoors)
                {
                    float wide = STAIRS * 2f + 0.3f, deep = flight + landings;
                    foreach (float yaw in new[] { 0f, 90f })
                    {
                        float sizeX = (yaw == 0f ? wide : deep) / 2f, sizeZ = (yaw == 0f ? deep : wide) / 2f, x1 = hall.Width / 2f - THICK - sizeX, z1 = hall.Depth / 2f - THICK - sizeZ;
                        if (x1 < 0f || z1 < 0f)
                            continue;
                        for (int step = 0; step <= 20; step++)
                        {
                            foreach (float pz in new[] { 1f, 0f, -1f, 0.5f, -0.5f })
                            {
                                // From both ends to the middle
                                float x = (step % 2 == 0 ? 1f : -1f) * (1f - step / 20f) * x1, z = pz * z1;
                                if (Fits(x, z, sizeX, sizeZ, keepsDoors))
                                    return new Shaft { X = x, Z = z, Yaw = yaw, Length = flight };
                            }
                        }
                    }
                    return null;
                }

                bool No(string reason)
                {
                    why.Add(reason);
                    return false;
                }

                bool Fits(float x, float z, float sizeX, float sizeZ, bool keepsDoors)
                {
                    for (var above = hall.Above; above != null; above = above.Above)
                    {
                        foreach (float cx in new[] { -1f, 1f })
                        {
                            foreach (float cz in new[] { -1f, 1f })
                            {
                                if (!Contains(above, WorldOf(hall, x + cx * sizeX, above.Floor - hall.Floor + 1f, z + cz * sizeZ), THICK - 0.05f))
                                    return No("1");
                            }
                        }
                    }
                    float high = hall.Top - hall.Floor - 0.6f;
                    var middle = WorldOf(hall, x, 0.1f, z);
                    if (!IsFreeOfBoxes(middle, hall.Yaw, sizeX * 2f, high, sizeZ * 2f))
                        return No("2");
                    if (nearSolids.Exists(s => s.Y > hall.Floor + 0.4f && s.Y < hall.Top - 0.6f && OutsideOf(s.X, s.Z, middle.X, middle.Z, sizeX * 2f, sizeZ * 2f, hall.Yaw) < 0.3f))
                        return No("3");
                    // The floors of other halls would be in the way.
                    foreach (var other in halls.Where(o => o != hall && o.Group == hall.Group))
                    {
                        for (float cx = -1f; cx <= 1f; cx += 0.5f)
                        {
                            for (float cz = -1f; cz <= 1f; cz += 0.5f)
                            {
                                if (Contains(other, WorldOf(hall, x + cx * sizeX, 1f, z + cz * sizeZ), -0.2f))
                                    return No("4");
                            }
                        }
                    }
                    // Nobody should run from the door into the stairs.
                    for (int side = 0; keepsDoors && side < 4; side++)
                    {
                        foreach (var door in hall.Openings[side].Where(o => !o.HasGlass && o.Bottom <= 0f && o.Right - o.Left < 6f))
                        {
                            var inside = OnWall(hall, side, (door.Left + door.Right) / 2f, 0f, -THICK - 0.9f);
                            if (OutsideOf(inside.X, inside.Z, middle.X, middle.Z, sizeX * 2f, sizeZ * 2f, hall.Yaw) < 0.9f)
                                return No("5");
                        }
                    }
                    return true;
                }
            }
            // Without stairs it's one high room.
            foreach (var hall in group.Where(x => x.Stairs == null))
                hall.Levels.RemoveAll(x => x > 0f && x + hall.Floor > served);
            // Floors that don't go on in the next hall can't be reached.
            var joined = new HashSet<HallPlan>(group.Where(x => x.Stairs != null));
            while (true)
            {
                var next = group.Find(x => !joined.Contains(x) && joined.Any(y => DoMeet(x, y)));
                if (next == null)
                    break;
                float highest = joined.Where(x => DoMeet(x, next)).Max(x => x.Levels[x.Levels.Count - 1]);
                next.Levels.RemoveAll(x => x > highest + 0.01f);
                joined.Add(next);
            }
            // Those on top go on where the ones below end.
            foreach (var hall in group.Where(x => x.Stairs != null && x.Above != null))
            {
                var spot = LocalOf(hall.Above, WorldOf(hall, hall.Stairs.X, 0f, hall.Stairs.Z));
                hall.Above.Stairs = new Shaft { X = spot.X, Z = spot.Z, Yaw = hall.Stairs.Yaw + hall.Yaw - hall.Above.Yaw, Length = hall.Stairs.Length };
                hall.Above.FirstLane = (hall.FirstLane + hall.Levels.Count) % 2;
            }
        }

        #endregion

        #region Building

        /// <summary>
        /// What is below the lowest floor, and the roof. Stairs can go through it to the next hall.
        /// </summary>
        private void HallEnds(HallPlan hall)
        {
            if (hall.Below == null || hall.Below.Stairs == null)
                Box(0f, hall.Middle.Y - hall.Floor, 0f, hall.Width, hall.Floor - hall.Middle.Y, hall.Depth, hall.Surface);
            float w = hall.Width / 2f, d = hall.Depth / 2f, top = hall.Top - hall.Floor;
            var shaft = hall.Above == null ? null : hall.Stairs;
            if (shaft == null)
            {
                Roof(-w, w, -d, d);
                return;
            }
            bool isTurned = Math.Abs(CityMath.Sin(shaft.Yaw)) > 0.5f;
            float hx = isTurned ? shaft.Length / 2f : STAIRS, hz = isTurned ? STAIRS : shaft.Length / 2f;
            Roof(-w, shaft.X - hx, -d, d);
            Roof(shaft.X + hx, w, -d, d);
            Roof(shaft.X - hx, shaft.X + hx, -d, shaft.Z - hz);
            Roof(shaft.X - hx, shaft.X + hx, shaft.Z + hz, d);

            void Roof(float left, float right, float front, float back)
            {
                Face(hall.Roof, World(left, top, front), World(left, top, back), World(right, top, back), World(right, top, front), false);
                AddBox(new CityBox { Center = World((left + right) / 2f, top - 0.2f, (front + back) / 2f), Size = new V3(right - left, 0.4f, back - front), Yaw = turn });
            }
        }

        /// <summary>
        /// The walls of a hall without their openings. Either surface can be -1 to leave that side out.
        /// </summary>
        private void HallWalls(HallPlan hall, int outside, int inside)
        {
            float height = hall.Top - hall.Floor;
            for (int i = 0; i < 4; i++)
            {
                int side = i;
                float length = hall.SideLength(side), half = length / 2f - (side % 2 == 0 ? 0f : THICK);
                var openings = hall.Openings[side];
                At(0f, 0f, 0f, side * 90f, () => At(0f, 0f, -hall.SideAway(side) + THICK / 2f, 0f, () =>
                {
                    var columns = openings.SelectMany(x => new[] { x.Left, x.Right }).Concat(new[] { -half, half }).Where(x => x >= -half && x <= half).Distinct().OrderBy(x => x).ToList();
                    var rows = openings.SelectMany(x => new[] { x.Bottom, x.Top }).Concat(new[] { 0f, height }).Where(x => x >= 0f && x <= height).Distinct().OrderBy(x => x).ToList();
                    // Pieces next to each other in a row are one, and so are the same ones in the rows above.
                    var open = new List<float[]>();
                    for (int row = 0; row + 1 < rows.Count; row++)
                    {
                        float y = (rows[row] + rows[row + 1]) / 2f;
                        var now = new List<float[]>();
                        for (int column = 0; column + 1 < columns.Count; column++)
                        {
                            float x = (columns[column] + columns[column + 1]) / 2f;
                            if (openings.Exists(o => o.Left < x && o.Right > x && o.Bottom < y && o.Top > y))
                                continue;
                            if (now.Count > 0 && now[now.Count - 1][1] == columns[column])
                                now[now.Count - 1][1] = columns[column + 1];
                            else
                                now.Add(new[] { columns[column], columns[column + 1], rows[row], rows[row + 1] });
                        }
                        for (int k = 0; k < now.Count; k++)
                        {
                            var same = open.Find(x => x[0] == now[k][0] && x[1] == now[k][1]);
                            if (same == null)
                                continue;
                            same[3] = now[k][3];
                            open.Remove(same);
                            now[k] = same;
                        }
                        foreach (var piece in open)
                            Piece(piece);
                        open = now;
                    }
                    foreach (var piece in open)
                        Piece(piece);

                    void Piece(float[] piece)
                    {
                        WallPiece(piece[0], piece[1], piece[2], piece[3], outside, inside, true);
                        if (inside == -1)
                            return;
                        float f = -THICK / 2f, b = THICK / 2f;
                        Face(inside, World(piece[0], piece[3], f), World(piece[0], piece[3], b), World(piece[1], piece[3], b), World(piece[1], piece[3], f), false);
                        Face(inside, World(piece[0], piece[2], b), World(piece[0], piece[2], f), World(piece[1], piece[2], f), World(piece[1], piece[2], b), false);
                    }

                    if (outside == -1)
                        return;
                    int frame = Paint(0xD9D5C8);
                    foreach (var window in openings.Where(x => x.HasGlass))
                    {
                        float left = Math.Max(window.Left, -half), right = Math.Min(window.Right, half), wide = right - left, high = window.Top - window.Bottom;
                        if (wide < 0.3f || high < 0.3f)
                            continue;
                        int across = Math.Max(1, (int)(wide / 1.5f + 0.5f)), up = Math.Max(1, (int)(high / 2.2f + 0.5f));
                        for (int c = 0; c < across; c++)
                        {
                            for (int r = 0; r < up; r++)
                                Glazing(left + wide * (c + 0.5f) / across, window.Bottom + high * r / up, 0f, wide / across, high / up);
                        }
                        foreach (float turned in new[] { 0f, 180f })
                        {
                            At((left + right) / 2f, 0f, 0f, turned, () =>
                            {
                                for (int c = 1; c < across; c++)
                                    Card(-wide / 2f + wide * c / across, window.Bottom, -0.04f, 0.07f, high, frame);
                                for (int r = 1; r < up; r++)
                                    Card(0f, window.Bottom + high * r / up, -0.04f, wide, 0.07f, frame);
                            });
                        }
                    }
                }));
            }
        }

        private void HallHollow(HallPlan hall)
        {
            float w = hall.Width / 2f - 0.02f, d = hall.Depth / 2f - 0.02f, height = hall.Top - hall.Floor - 0.05f;
            int planks = Paint(0x6E5A44), paper = Paint(0x8C8474), under = Paint(0xA39C8E);
            Face(paper, World(-w, 0f, d), World(-w, height, d), World(w, height, d), World(w, 0f, d), false);
            Face(paper, World(w, 0f, -d), World(w, height, -d), World(-w, height, -d), World(-w, 0f, -d), false);
            Face(paper, World(w, 0f, d), World(w, height, d), World(w, height, -d), World(w, 0f, -d), false);
            Face(paper, World(-w, 0f, -d), World(-w, height, -d), World(-w, height, d), World(-w, 0f, d), false);
            foreach (float level in hall.Levels.Concat(new[] { height }))
            {
                float y = level + 0.01f + hall.Index % 3 * 0.01f;
                if (level < height)
                    Face(planks, World(-w, y, -d), World(-w, y, d), World(w, y, d), World(w, y, -d), false);
                if (level > 0f)
                    Face(under, World(-w, y - SLAB, d), World(-w, y - SLAB, -d), World(w, y - SLAB, -d), World(w, y - SLAB, d), false);
            }
        }

        private void HallRooms(HallPlan hall)
        {
            int paper = Plaster(Random.Pick(0xD9D0BC, 0xCFC6B2, 0xC9CFC8)), planks = Planks(0x9A7B58), trim = Paint(0xD9D3C4), rail = Paint(0x4A3B2E);
            float w = hall.Width / 2f - THICK, d = hall.Depth / 2f - THICK, height = hall.Top - hall.Floor, shift = hall.Index % 3 * 0.01f;
            HallWalls(hall, -1, paper);
            Face(planks, World(-w, 0.02f + shift, -d), World(-w, 0.02f + shift, d), World(w, 0.02f + shift, d), World(w, 0.02f + shift, -d), false);
            Face(trim, World(-w, height - 0.4f, d), World(-w, height - 0.4f, -d), World(w, height - 0.4f, -d), World(w, height - 0.4f, d), false);

            var levels = hall.Levels.ToList();
            if (hall.Above != null && hall.Stairs != null)
                levels.Add(hall.Above.Floor - hall.Floor);
            var shaft = hall.Stairs;
            for (int level = 0; level < levels.Count; level++)
            {
                float y = levels[level] + shift;
                // Which lane it starts on depends on all floors below.
                int lane = (level + hall.FirstLane) % 2;
                if (level < hall.Levels.Count && stage != Stage.Draw && RoomSpot(out V3 spot))
                    Map.Rooms.Add(spot);
                if (level < hall.Levels.Count && !hall.IsEmpty)
                    Desks(y + 0.02f);
                if (level + 1 < levels.Count)
                {
                    float next = levels[level + 1] + shift;
                    if (shaft == null)
                    {
                        Box(0f, next - SLAB, 0f, w * 2f, SLAB, d * 2f, trim, planks);
                    }
                    else
                    {
                        // Everything around the stairs, as seen from above
                        bool isTurned = Math.Abs(CityMath.Sin(shaft.Yaw)) > 0.5f;
                        float sign = Math.Abs(CityMath.Cos(shaft.Yaw)) > 0.5f ? CityMath.Cos(shaft.Yaw) : CityMath.Sin(shaft.Yaw);
                        float laneAt = (lane == 0 ? 0.5f : -0.5f) * STAIRS, half = shaft.Length / 2f;
                        float cx = shaft.X + (isTurned ? 0f : laneAt * sign), cz = shaft.Z - (isTurned ? laneAt * sign : 0f);
                        float hx = isTurned ? half : STAIRS / 2f, hz = isTurned ? STAIRS / 2f : half;
                        Slab_(-w, cx - hx, -d, d);
                        Slab_(cx + hx, w, -d, d);
                        Slab_(cx - hx, cx + hx, -d, cz - hz);
                        Slab_(cx - hx, cx + hx, cz + hz, d);
                        At(shaft.X, y, shaft.Z, shaft.Yaw, () =>
                        {
                            bool toBack = lane == 0;
                            Stairs(laneAt, -half, half, next - y, toBack, trim, planks);
                            foreach (float s in new[] { -1f, 1f })
                                Box(laneAt + s * (STAIRS / 2f + 0.06f), next - y, 0f, 0.1f, 0.95f, shaft.Length, rail);
                            Box(laneAt, next - y, toBack ? -half - 0.06f : half + 0.06f, STAIRS, 0.95f, 0.1f, rail);
                        });

                        void Slab_(float left, float right, float front, float back)
                        {
                            if (right - left > 0.02f && back - front > 0.02f)
                                Box((left + right) / 2f, next - SLAB, (front + back) / 2f, right - left, SLAB, back - front, trim, planks);
                        }
                    }
                }

                // Desks with chairs, with enough space between them to walk
                void Desks(float ground)
                {
                    int wood = Planks(0x7A5C3E), cloth = Paint(Random.Pick(0x3F5A73, 0x7A3B3B, 0x56704A));
                    var middle = shaft == null ? new V3() : World(shaft.X, 0f, shaft.Z);
                    int left = 14;
                    for (float x = -w + 3.2f; x < w - 2.8f; x += 5f)
                    {
                        for (float z = -d + 3.2f; z < d - 2.8f; z += 5f)
                        {
                            if (!Random.Chance(0.4f) || left <= 0)
                                continue;
                            var at = World(x, 0f, z);
                            if (shaft != null && OutsideOf(at.X, at.Z, middle.X, middle.Z, STAIRS * 2f, shaft.Length, hall.Yaw + shaft.Yaw) < 2.4f)
                                continue;
                            left--;
                            Box(x, ground + 0.7f, z, 1.8f, 0.07f, 0.9f, wood, -1, 0f, false);
                            foreach (float side in new[] { -0.8f, 0.8f })
                                Box(x + side, ground, z, 0.08f, 0.7f, 0.8f, wood, -1, 0f, false);
                            AddBox(new CityBox { Center = World(x, ground + 0.38f, z), Size = new V3(1.8f, 0.76f, 0.9f), Yaw = turn });
                            Box(x, ground, z + 0.95f, 0.5f, 0.45f, 0.5f, cloth);
                            Box(x, ground + 0.45f, z + 1.17f, 0.5f, 0.5f, 0.07f, cloth);
                        }
                    }
                }

                bool RoomSpot(out V3 found)
                {
                    foreach (var at in new[] { new V3(0f, 0f, 0f), new V3(-0.5f, 0f, 0f), new V3(0.5f, 0f, 0f), new V3(0f, 0f, -0.6f), new V3(0f, 0f, 0.6f), new V3(-0.7f, 0f, -0.6f), new V3(0.7f, 0f, 0.6f) })
                    {
                        found = World(at.X * w, y + 0.1f, at.Z * d);
                        if (shaft == null)
                            return true;
                        var middle = World(shaft.X, 0f, shaft.Z);
                        if (OutsideOf(found.X, found.Z, middle.X, middle.Z, STAIRS * 2f, shaft.Length + 1f, hall.Yaw + shaft.Yaw) > 1f)
                            return true;
                    }
                    found = new V3();
                    return false;
                }
            }
        }

        #endregion
    }
}

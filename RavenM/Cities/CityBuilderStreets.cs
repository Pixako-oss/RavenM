using System;
using System.Collections.Generic;

namespace RavenM.Cities
{
    public enum CityRoof
    {
        Flat,
        Gable,
        Hip,
        Mansard,
    }

    /// <summary>
    /// What the houses of a district look like.
    /// </summary>
    public class CityStyle
    {
        public int[] Walls;
        /// <summary>The ground floor along the street, or null for the same as above</summary>
        public int[] Shops;
        public CityRoof Roof;
        public int[] Roofs;
        public int Trim;
        /// <summary>The walls of houses that can be entered</summary>
        public int Inside;
        public int MinFloors = 3, MaxFloors = 6;
        public float FloorHeight = 3.5f;
        public float MinWidth = 12f, MaxWidth = 20f;
        public float MinDepth = 11f, MaxDepth = 15f;
        /// <summary>How often there is a way between two houses</summary>
        public float Alleys = 0.35f;
        /// <summary>How often a house can be entered</summary>
        public float Open = 0.12f;
        /// <summary>From the edge of the road to the houses</summary>
        public float Sidewalk = 4f;
        /// <summary>How much of the space behind the first houses is used</summary>
        public float Behind = 0.6f;
    }

    public class CityRoad
    {
        public List<V3> Path = new List<V3>();
        public float Width;
        public CityStyle Style;
    }

    public partial class CityBuilder
    {
        public readonly List<CityRoad> Roads = new List<CityRoad>();

        #region Roads

        /// <summary>
        /// A road through the given spots, as X and Z of each. The ground is leveled under it.
        /// </summary>
        /// <param name="style">The houses along it, or null for none</param>
        /// <param name="edge">The surface next to the road, or -1</param>
        public CityRoad Road(float width, CityStyle style, int surface, int edge, params float[] spots)
        {
            var road = new CityRoad { Width = width, Style = style };
            for (int i = 0; i + 3 < spots.Length; i += 2)
            {
                float ax = spots[i], az = spots[i + 1], bx = spots[i + 2], bz = spots[i + 3];
                float length = (float)Math.Sqrt((bx - ax) * (bx - ax) + (bz - az) * (bz - az));
                int steps = Math.Max(1, (int)(length / 4f));
                for (int step = i == 0 ? 0 : 1; step <= steps; step++)
                {
                    float x = CityMath.Lerp(ax, bx, step / (float)steps), z = CityMath.Lerp(az, bz, step / (float)steps);
                    road.Path.Add(new V3(x, Height(x, z), z));
                }
            }

            // Level out the bumps along the way.
            var path = road.Path;
            for (int round = 0; round < 14; round++)
            {
                for (int i = 1; i + 1 < path.Count; i++)
                {
                    var spot = path[i];
                    spot.Y = path[i - 1].Y * 0.25f + spot.Y * 0.5f + path[i + 1].Y * 0.25f;
                    path[i] = spot;
                }
            }

            float side = edge >= 0 ? 4f : 1f, blend = 9f, reach = width / 2f + side + blend;
            for (int i = 0; i + 1 < path.Count; i++)
            {
                var a = path[i];
                var b = path[i + 1];
                float x = (a.X + b.X) / 2f, z = (a.Z + b.Z) / 2f, near = reach + (b - a).Length / 2f;
                if (edge >= 0)
                {
                    CoverNear(x, z, near, edge, (px, pz) => (UsedAt(px, pz) & (ROAD | RESERVED)) == 0
                        && CityMath.DistanceToLine(px, pz, a.X, a.Z, b.X, b.Z, out _) <= width / 2f + side);
                }
            }

            // All pieces together, so that the ground follows the closest one.
            var done = new Dictionary<int, V3>();
            float cell = CityMap.SIZE / (float)(CityMap.HEIGHT_POINTS - 1);
            for (int i = 0; i + 1 < path.Count; i++)
            {
                var a = path[i];
                var b = path[i + 1];
                float x = (a.X + b.X) / 2f, z = (a.Z + b.Z) / 2f, near = reach + (b - a).Length / 2f;
                Range(x, near, cell, CityMap.HEIGHT_POINTS, out int west, out int east);
                Range(z, near, cell, CityMap.HEIGHT_POINTS, out int south, out int north);
                for (int row = south; row <= north; row++)
                {
                    for (int column = west; column <= east; column++)
                    {
                        float distance = CityMath.DistanceToLine(column * cell - CityMap.SIZE / 2f, row * cell - CityMap.SIZE / 2f,
                            a.X, a.Z, b.X, b.Z, out float along);
                        if (distance > reach)
                            continue;
                        int key = row * CityMap.HEIGHT_POINTS + column;
                        if (!done.TryGetValue(key, out var best) || distance < best.X)
                            done[key] = new V3(distance, CityMath.Lerp(a.Y, b.Y, along), 0f);
                    }
                }
            }
            for (int row = 0; row < CityMap.HEIGHT_POINTS; row++)
            {
                for (int column = 0; column < CityMap.HEIGHT_POINTS; column++)
                {
                    if (!done.TryGetValue(row * CityMap.HEIGHT_POINTS + column, out var best))
                        continue;
                    float part = 1f - CityMath.Smooth(width / 2f + side, reach, best.X);
                    Map.Heights[row, column] = CityMath.Lerp(Map.Heights[row, column], best.Y, part);
                }
            }

            for (int i = 0; i + 1 < path.Count; i++)
            {
                var a = path[i];
                var b = path[i + 1];
                float x = (a.X + b.X) / 2f, z = (a.Z + b.Z) / 2f, length = (b - a).Length;
                CoverNear(x, z, width / 2f + length, surface, (px, pz) => CityMath.DistanceToLine(px, pz, a.X, a.Z, b.X, b.Z, out _) <= width / 2f);
                Mark(x, z, width, length + 1f, Direction(a.X, a.Z, b.X, b.Z), ROAD);
            }
            Roads.Add(road);
            return road;
        }

        private byte UsedAt(float x, float z)
        {
            int row = Cell(z), column = Cell(x);
            return InMap(row, column) ? used[row, column] : (byte)0;
        }

        /// <summary>
        /// Dashes along the middle of all roads that are wide enough.
        /// </summary>
        public void RoadMarkings(int color = 0xE6E3D8)
        {
            int paint = Paint(color);
            for (int index = 0; index < Roads.Count; index++)
            {
                var road = Roads[index];
                if (road.Width < 9f)
                    continue;
                for (int i = 2; i + 3 < road.Path.Count; i += 2)
                {
                    var a = road.Path[i];
                    var b = road.Path[i + 1];
                    var middle = V3.Lerp(a, b, 0.5f);
                    if (OnOtherRoad(middle, index))
                        continue;
                    float yaw = Direction(a.X, a.Z, b.X, b.Z);
                    void Stripe(float side, float length, float width) => At(middle.X, 0f, middle.Z, yaw, () =>
                    {
                        V3 On(float x, float z)
                        {
                            var spot = World(x, 0f, z);
                            spot.Y = Height(spot.X, spot.Z) + 0.04f;
                            return spot;
                        }
                        Face(paint, On(side - width / 2f, -length / 2f), On(side - width / 2f, length / 2f),
                            On(side + width / 2f, length / 2f), On(side + width / 2f, -length / 2f), false);
                    });
                    Stripe(0f, 3f, 0.25f);
                    if (road.Width >= 18f)
                    {
                        Stripe(-road.Width / 4f, 3f, 0.2f);
                        Stripe(road.Width / 4f, 3f, 0.2f);
                    }
                }
            }
        }

        private bool OnOtherRoad(V3 spot, int index)
        {
            for (int i = 0; i < Roads.Count; i++)
            {
                if (i == index)
                    continue;
                foreach (var other in Roads[i].Path)
                {
                    float dx = other.X - spot.X, dz = other.Z - spot.Z, reach = Roads[i].Width / 2f + 3f;
                    if (dx * dx + dz * dz < reach * reach)
                        return true;
                }
            }
            return false;
        }

        /// <summary>
        /// A bridge that can be driven on. It starts and ends on the ground.
        /// </summary>
        /// <param name="rise">How much higher the middle is</param>
        public void Bridge(float ax, float az, float bx, float bz, float width, float rise, int deck, int side, float railing = 1f, bool piers = true)
        {
            float startY = Height(ax, az), endY = Height(bx, bz);
            float length = (float)Math.Sqrt((bx - ax) * (bx - ax) + (bz - az) * (bz - az));
            float yaw = Direction(ax, az, bx, bz);
            int parts = Math.Max(4, (int)(length / 9f));
            V3 Spot(float t)
            {
                // Flat at both ends, so that vehicles don't get stuck.
                float height = CityMath.Lerp(startY, endY, t) + rise * CityMath.Smooth(0f, 0.38f, Math.Min(t, 1f - t));
                return new V3(CityMath.Lerp(ax, bx, t), height + 0.06f, CityMath.Lerp(az, bz, t));
            }

            for (int i = 0; i < parts; i++)
            {
                V3 a = Spot(i / (float)parts), b = Spot((i + 1) / (float)parts);
                Beam(a, b, width, 1.2f, deck, true, true);
                foreach (float edge in new[] { -1f, 1f })
                {
                    var shift = new V3(CityMath.Cos(yaw), 0f, -CityMath.Sin(yaw)) * (edge * (width / 2f - 0.2f));
                    shift.Y = railing / 2f;
                    if (railing > 0f)
                        Beam(a + shift, b + shift, 0.4f, railing, side);
                }
                if (piers && i > 0 && i % 3 == 0)
                {
                    float ground = Height(a.X, a.Z);
                    if (a.Y - ground > 3f)
                        Box(a.X, ground - 1f, a.Z, width * 0.7f, a.Y - ground, 2.2f, side, -1, yaw);
                }
            }
            Mark((ax + bx) / 2f, (az + bz) / 2f, width + 4f, length + 8f, yaw, ROAD);
        }

        /// <summary>
        /// A slope between two spots that goes down into the water, for people and boats.
        /// </summary>
        public void Slipway(float ax, float az, float bx, float bz, float width, int surface, float depth = -1.1f)
        {
            float top = Height(ax, az), x = (ax + bx) / 2f, z = (az + bz) / 2f;
            float length = (float)Math.Sqrt((bx - ax) * (bx - ax) + (bz - az) * (bz - az));
            float yaw = Direction(ax, az, bx, bz);
            Move(x, z, length / 2f + width, (px, pz, h) =>
            {
                CityMath.DistanceToLine(px, pz, ax, az, bx, bz, out float along);
                return new V3(CityMath.Lerp(top, depth, along), 1f - CityMath.Smooth(0.5f, 3f, OutsideOf(px, pz, x, z, width, length, yaw)), 0f);
            });
            CoverNear(x, z, length / 2f + width, surface, (px, pz) => OutsideOf(px, pz, x, z, width, length, yaw) < 0.5f);
            Reserve(x, z, width + 3f, length + 4f, yaw);
        }

        /// <summary>
        /// An upright wall along the water. Leaves out the slopes and other low places.
        /// </summary>
        /// <param name="spots">X and Z of each spot on the edge</param>
        public void Quay(int surface, float thickness, params float[] spots)
        {
            for (int i = 0; i + 3 < spots.Length; i += 2)
            {
                float ax = spots[i], az = spots[i + 1], bx = spots[i + 2], bz = spots[i + 3];
                float length = (float)Math.Sqrt((bx - ax) * (bx - ax) + (bz - az) * (bz - az)), yaw = Direction(ax, az, bx, bz) - 90f;
                int parts = Math.Max(1, (int)(length / 6f + 0.5f));
                for (int part = 0; part < parts; part++)
                {
                    float t = (part + 0.5f) / parts, x = CityMath.Lerp(ax, bx, t), z = CityMath.Lerp(az, bz, t);
                    float land = Math.Max(Height(x + CityMath.Sin(yaw) * thickness, z + CityMath.Cos(yaw) * thickness),
                        Height(x - CityMath.Sin(yaw) * thickness, z - CityMath.Cos(yaw) * thickness));
                    bool isSlope = false;
                    EachCell(x, z, length / parts, thickness, yaw, (row, column) =>
                    {
                        isSlope |= InMap(row, column) && (used[row, column] & RESERVED) != 0;
                        return true;
                    });
                    if (!isSlope && land > 1.5f)
                        Box(x, -7f, z, length / parts + 0.6f, land + 7.12f, thickness, surface, -1, yaw);
                }
            }
        }

        #endregion

        #region Houses

        /// <summary>
        /// Puts houses along all roads that have a style, and fills the space behind them.
        /// </summary>
        public void Houses(float reach = 340f)
        {
            foreach (var road in Roads)
            {
                if (road.Style == null)
                    continue;
                foreach (int side in new[] { -1, 1 })
                    HousesAlong(road, side, reach);
            }

            foreach (var road in Roads)
            {
                if (road.Style != null && road.Style.Behind > 0f)
                    HousesBehind(road, reach);
            }
        }

        private void HousesAlong(CityRoad road, int side, float reach)
        {
            var style = road.Style;
            var path = road.Path;
            float along = Random.Range(0f, 6f);
            var lengths = new float[path.Count];
            for (int i = 1; i < path.Count; i++)
                lengths[i] = lengths[i - 1] + Flat(path[i - 1], path[i]);

            while (along < lengths[path.Count - 1])
            {
                float width = Random.Range(style.MinWidth, style.MaxWidth), depth = Random.Range(style.MinDepth, style.MaxDepth);
                int index = 0;
                while (index + 2 < path.Count && lengths[index + 1] < along + width / 2f)
                    index++;
                var a = path[index];
                var b = path[index + 1];
                float yaw = Direction(a.X, a.Z, b.X, b.Z);
                float t = (along + width / 2f - lengths[index]) / Math.Max(0.01f, lengths[index + 1] - lengths[index]);
                var middle = V3.Lerp(a, b, t);
                float away = side * (road.Width / 2f + style.Sidewalk + depth / 2f);
                float x = middle.X + CityMath.Cos(yaw) * away, z = middle.Z - CityMath.Sin(yaw) * away;

                if (x * x + z * z < reach * reach && TryHouse(style, x, z, width, depth, yaw + (side > 0 ? 90f : -90f)))
                    along += width + (Random.Chance(style.Alleys) ? Random.Range(4f, 7f) : 0.3f);
                else
                    along += 3f;
            }
        }

        private static float Flat(V3 a, V3 b)
        {
            float dx = a.X - b.X, dz = a.Z - b.Z;
            return (float)Math.Sqrt(dx * dx + dz * dz);
        }

        private void HousesBehind(CityRoad road, float reach)
        {
            var style = road.Style;
            for (int i = 0; i + 1 < road.Path.Count; i += 2)
            {
                float yaw = Direction(road.Path[i].X, road.Path[i].Z, road.Path[i + 1].X, road.Path[i + 1].Z);
                foreach (int side in new[] { -1, 1 })
                {
                    if (!Random.Chance(style.Behind))
                        continue;
                    float width = Random.Range(style.MinWidth, style.MaxWidth), depth = Random.Range(style.MinDepth, style.MaxDepth);
                    float away = side * (road.Width / 2f + style.Sidewalk + style.MaxDepth * Random.Range(1.6f, 4f) + 4f);
                    float x = road.Path[i].X + CityMath.Cos(yaw) * away, z = road.Path[i].Z - CityMath.Sin(yaw) * away;
                    // Leaves ways between them that are wide enough for a squad.
                    if (x * x + z * z < reach * reach && IsFree(x, z, width + 7f, depth + 7f, yaw))
                        TryHouse(style, x, z, width, depth, yaw + (side > 0 ? 90f : -90f));
                }
            }
        }

        private bool TryHouse(CityStyle style, float x, float z, float width, float depth, float yaw)
        {
            if (!IsFree(x, z, width, depth, yaw))
                return false;
            GroundUnder(x, z, width, depth, yaw, out float lowest, out float highest);
            if (highest - lowest > 7f || lowest < 1f)
                return false;

            int floors = Random.Range(style.MinFloors, style.MaxFloors + 1);
            if (highest - lowest < 0.7f && width >= 12f && depth >= 11f && Random.Chance(style.Open))
                OpenHouse(style, x, z, width, depth, yaw, floors);
            else
                House(style, x, z, width, depth, yaw, floors);
            return true;
        }

        /// <summary>
        /// A closed house. Its front looks towards negative Z when `yaw` is 0.
        /// </summary>
        public void House(CityStyle style, float x, float z, float width, float depth, float yaw, int floors)
        {
            Mark(x, z, width, depth, yaw, BUILT);
            GroundUnder(x, z, width, depth, yaw, out float lowest, out float highest);
            int wall = Random.Pick(style.Walls), roof = Random.Pick(style.Roofs);
            float height = floors * style.FloorHeight, y = highest;

            At(x, y, z, yaw, () =>
            {
                float under = highest - lowest + 1.5f;
                Box(0f, -under, 0f, width - 0.1f, under + 0.4f, depth - 0.1f, style.Trim);
                float bottom = 0f;
                if (style.Shops != null)
                {
                    bottom = 3.8f;
                    Box(0f, 0f, 0f, width, bottom, depth, Random.Pick(style.Shops));
                    Box(0f, bottom, 0f, width + 0.5f, 0.3f, depth + 0.5f, style.Trim, -1, 0f, false);
                    height -= style.FloorHeight;
                }
                if (height > 0f)
                    Box(0f, bottom, 0f, width, height, depth, wall, roof);
                Top(style, roof, wall, width, depth, bottom + height);
            });
        }

        private void Top(CityStyle style, int roof, int wall, float width, float depth, float y)
        {
            switch (style.Roof)
            {
                case CityRoof.Gable:
                    Box(0f, y, 0f, width + 0.8f, 0.25f, depth + 0.8f, style.Trim, -1, 0f, false);
                    Gable(0f, y + 0.25f, 0f, width + 0.8f, depth + 0.8f, depth * 0.34f, roof, style.Trim);
                    break;
                case CityRoof.Hip:
                    Box(0f, y, 0f, width + 1f, 0.25f, depth + 1f, style.Trim, -1, 0f, false);
                    Taper(0f, y + 0.25f, 0f, width + 1f, depth + 1f, depth * 0.3f, Math.Max(0f, width - depth), 0f, roof);
                    break;
                case CityRoof.Mansard:
                    Box(0f, y, 0f, width + 0.6f, 0.35f, depth + 0.6f, style.Trim, -1, 0f, false);
                    Taper(0f, y + 0.35f, 0f, width, depth, 3.4f, width - 2.4f, depth - 2.4f, roof);
                    for (float x = -width / 2f + 2.6f; x < width / 2f - 2f; x += 3.6f)
                    {
                        Box(x, y + 0.5f, -depth / 2f + 0.9f, 1.3f, 2.1f, 1.4f, style.Trim, roof, 0f, false);
                        Box(x, y + 0.9f, -depth / 2f + 0.17f, 0.9f, 1.3f, 0.06f, Paint(0x33424A), -1, 0f, false);
                    }
                    Box(-width / 2f + 1.6f, y + 3f, 0f, 0.9f, 2.4f, 2.6f, Paint(0xB08A6C));
                    break;
                default:
                {
                    // A low wall around the roof, and some machines.
                    foreach (int s in new[] { -1, 1 })
                    {
                        Box(0f, y, s * (depth / 2f - 0.15f), width, 0.9f, 0.3f, style.Trim, -1, 0f, false);
                        Box(s * (width / 2f - 0.15f), y, 0f, 0.3f, 0.9f, depth, style.Trim, -1, 0f, false);
                    }
                    if (Random.Chance(0.7f))
                        Box(Random.Range(-width / 4f, width / 4f), y, Random.Range(-depth / 5f, depth / 5f), Random.Range(2.5f, 4.5f), Random.Range(1.6f, 3f), Random.Range(2.5f, 4f), style.Trim, -1, 0f, false);
                    if (Random.Chance(0.4f))
                        Box(Random.Range(-width / 3f, width / 3f), y, depth / 4f, 1.6f, 1.2f, 1.6f, Paint(0xC9CCCB), -1, 0f, false);
                    break;
                }
            }
        }

        /// <summary>
        /// A wall along X with holes. Each hole has its middle, width, bottom and top.
        /// </summary>
        private void Wall(float x, float y, float z, float length, float height, float thickness, int surface, float yaw, params float[] holes)
        {
            At(x, y, z, yaw, () =>
            {
                float from = -length / 2f;
                for (int i = 0; i + 3 < holes.Length; i += 4)
                {
                    float left = holes[i] - holes[i + 1] / 2f, right = holes[i] + holes[i + 1] / 2f;
                    Piece(from, left, 0f, height);
                    Piece(left, right, 0f, holes[i + 2]);
                    Piece(left, right, holes[i + 3], height);
                    from = right;
                }
                Piece(from, length / 2f, 0f, height);

                void Piece(float a, float b, float bottom, float top)
                {
                    if (b - a > 0.02f && top - bottom > 0.02f)
                        Box((a + b) / 2f, bottom, 0f, b - a, top - bottom, thickness, surface);
                }
            });
        }

        /// <summary>
        /// A house with rooms on its two lowest floors. Has doors at the front and the back.
        /// </summary>
        public void OpenHouse(CityStyle style, float x, float z, float width, float depth, float yaw, int floors)
        {
            Mark(x, z, width, depth, yaw, BUILT);
            GroundUnder(x, z, width, depth, yaw, out float lowest, out float highest);
            int roof = Random.Pick(style.Roofs), wall = Random.Pick(style.Walls);
            const float FLOOR = 3.6f, THICK = 0.35f;
            float w = width / 2f, d = depth / 2f;

            At(x, highest, z, yaw, () =>
            {
                float under = highest - lowest + 1.5f;
                Box(0f, -under, 0f, width, under + 0.12f, depth, style.Trim, Planks(0x9A7B58));

                var front = new List<float>();
                var windows = new List<float>();
                int bays = Math.Max(3, (int)(width / 3.8f));
                int door = Random.Range(1, bays);
                for (int i = 0; i < bays; i++)
                {
                    float middle = -w + width * (i + 0.5f) / bays;
                    front.AddRange(i == door ? new[] { middle, 2.2f, 0.12f, 2.7f } : new[] { middle, 1.7f, 1.05f, 2.5f });
                    windows.AddRange(new[] { middle, 1.7f, 0.95f, 2.4f });
                }
                Wall(0f, 0f, -d + THICK / 2f, width, FLOOR, THICK, style.Inside, 0f, front.ToArray());
                Wall(0f, 0f, d - THICK / 2f, width, FLOOR, THICK, style.Inside, 180f, front.ToArray());
                var end = new[] { -depth / 4f, 1.6f, 1.05f, 2.5f, depth / 4f, 1.6f, 1.05f, 2.5f };
                Wall(-w + THICK / 2f, 0f, 0f, depth - THICK * 2f, FLOOR, THICK, style.Inside, 90f, end);
                Wall(w - THICK / 2f, 0f, 0f, depth - THICK * 2f, FLOOR, THICK, style.Inside, 90f, end);

                // The stairs go along the right wall, and the floor above is open there.
                const float STAIRS = 2.4f, LENGTH = 7.2f;
                float stairsX = w - THICK - STAIRS / 2f, stairsZ = -d + THICK + 2.2f + LENGTH / 2f;
                Ramp(stairsX, 0.12f, stairsZ, STAIRS, FLOOR + 0.18f - 0.12f, LENGTH, style.Trim);
                int floor = Planks(0x9A7B58);
                float open = stairsZ + LENGTH / 2f;
                Box(-STAIRS / 2f - THICK / 2f, FLOOR - 0.12f, 0f, width - STAIRS - THICK, 0.3f, depth, floor);
                Box(w - (STAIRS + THICK) / 2f, FLOOR - 0.12f, (open + d) / 2f, STAIRS + THICK, 0.3f, d - open, floor);
                Box(stairsX - STAIRS / 2f - 0.08f, FLOOR + 0.18f, stairsZ - 0.6f, 0.12f, 0.95f, LENGTH - 1.2f, style.Trim);

                Wall(0f, FLOOR, -d + THICK / 2f, width, FLOOR, THICK, style.Inside, 0f, windows.ToArray());
                Wall(0f, FLOOR, d - THICK / 2f, width, FLOOR, THICK, style.Inside, 180f, windows.ToArray());
                Wall(-w + THICK / 2f, FLOOR, 0f, depth - THICK * 2f, FLOOR, THICK, style.Inside, 90f, end);
                Wall(w - THICK / 2f, FLOOR, 0f, depth - THICK * 2f, FLOOR, THICK, style.Inside, 90f, end);

                // Something to hide behind.
                Box(-w * 0.4f, 0.12f, d * 0.2f, 2.6f, 1.05f, 0.9f, Planks(0x7A5C3E));
                Box(-w * 0.55f, FLOOR + 0.18f, -d * 0.25f, 1.1f, 1.05f, 1.1f, Planks(0x7A5C3E));

                float y = FLOOR * 2f;
                Box(0f, y, 0f, width + 0.4f, 0.3f, depth + 0.4f, style.Trim, roof);
                y += 0.3f;
                if (floors > 2)
                {
                    float height = (floors - 2) * style.FloorHeight;
                    Box(0f, y, 0f, width, height, depth, wall, roof);
                    y += height;
                }
                Top(style, roof, wall, width, depth, y);
            });
        }

        #endregion
    }
}

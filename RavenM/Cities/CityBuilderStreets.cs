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
    /// What is around the windows.
    /// </summary>
    public enum CityWindow
    {
        Sills,
        /// <summary>Tall windows with iron bars in front</summary>
        French,
        Shutters,
        /// <summary>Balconies of concrete</summary>
        Balconies,
        /// <summary>Nothing but thin lines, for walls of glass</summary>
        Lines,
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
        public CityWindow Window = CityWindow.Sills;
        /// <summary>Colors of the shutters or the balconies</summary>
        public int[] Accents;
        /// <summary>What the shops are called</summary>
        public string[] Signs = { "SHOP", "BAR", "CAFE", "HOTEL", "FOOD" };
        /// <summary>How often a window has a machine for cool air below it</summary>
        public float Coolers;
        /// <summary>How often there are iron stairs in front of the windows</summary>
        public float FireEscapes;
        /// <summary>How often an upright sign with the name of a shop hangs on a house</summary>
        public float Banners;
        /// <summary>How often a flat roof has a water tank</summary>
        public float Tanks;
        /// <summary>How often there are chairs and tables in front of a shop</summary>
        public float Tables = 0.15f;
        /// <summary>From the edge of the road to the houses</summary>
        public float Sidewalk = 4f;
        /// <summary>How much of the space behind the first houses is used</summary>
        public float Behind = 0.6f;
        /// <summary>Other kinds of houses that stand between these</summary>
        public CityStyle[] Others;
        /// <summary>How many of the houses are of another kind</summary>
        public float Mix = 0.3f;
    }

    public class CityRoad
    {
        public List<V3> Path = new List<V3>();
        public float Width;
        public CityStyle Style;
        /// <summary>What is on it, and next to it</summary>
        public int Surface = -1, Edge = -1;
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
            var road = new CityRoad { Width = width, Style = style, Surface = surface, Edge = edge };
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
        public void Bridge(float ax, float az, float bx, float bz, float width, float rise, int deck, int side, float railing = 1f, bool piers = true, CityBridge kind = CityBridge.Plain)
        {
            float startY = Height(ax, az), endY = Height(bx, bz);
            float length = (float)Math.Sqrt((bx - ax) * (bx - ax) + (bz - az) * (bz - az));
            float yaw = Direction(ax, az, bx, bz);
            int parts = Math.Max(4, (int)(length / (kind == CityBridge.Plain ? 9f : 4.5f)));
            // Flat at both ends, so that vehicles don't get stuck.
            V3 Spot(float t) => new V3(CityMath.Lerp(ax, bx, t), CityMath.Lerp(startY, endY, t) + rise * CityMath.Smooth(0f, 0.38f, Math.Min(t, 1f - t)) + 0.06f, CityMath.Lerp(az, bz, t));

            // The street goes on towards the bridge, and over it.
            int street = Asphalt, curb = Material(CityTexture.Stone, 0xBFBBB0, 0, 4f), line = Paint(0xE3E0D6);
            float lane = width - 4.4f;
            V3 way = new V3(CityMath.Sin(yaw), 0f, CityMath.Cos(yaw)), across = new V3(CityMath.Cos(yaw), 0f, -CityMath.Sin(yaw));
            if (piers)
            {
                foreach (int end in new[] { -1, 1 })
                {
                    V3 at = end < 0 ? Spot(0f) : Spot(1f), away = at + way * (end * 11f);
                    bridgeEnds.Add(at);
                    int edge = Map.GroundMaterials[Map.Ground[(int)CityMath.Clamp((away.Z + CityMap.SIZE / 2f) * 4f / 3f, 0f, CityMap.GROUND_POINTS - 1), (int)CityMath.Clamp((away.X + CityMap.SIZE / 2f) * 4f / 3f, 0f, CityMap.GROUND_POINTS - 1)]];
                    var approach = new CityRoad { Width = lane, Surface = street, Edge = edge };
                    approach.Path.Add(at + way * (end * lane / 2f));
                    approach.Path.Add(away);
                    approaches.Add(approach);
                    Mark((at.X + away.X) / 2f, (at.Z + away.Z) / 2f, lane, 11f, yaw, ROAD);
                }
            }

            for (int i = 0; i < parts; i++)
            {
                V3 a = Spot(i / (float)parts), b = Spot((i + 1) / (float)parts);
                Beam(a, b, width, 1.2f, deck, true, true);
                if (piers)
                {
                    void Strip(float x, float wide, float above, int surface)
                    {
                        V3 l = across * (x - wide / 2f), r = across * (x + wide / 2f), up = new V3(0f, above, 0f);
                        Face(surface, a + l + up, b + l + up, b + r + up, a + r + up, false);
                    }
                    Strip(0f, lane, 0.03f, street);
                    if (i % 2 == 0)
                        Strip(0f, 0.16f, 0.06f, line);
                    foreach (float s in new[] { -1f, 1f })
                    {
                        Strip(s * (lane / 2f + 0.17f), 0.34f, 0.12f, curb);
                        Strip(s * (lane / 2f + 0.34f + 0.9f), 1.8f, 0.12f, deck);
                        V3 foot = across * (s * lane / 2f), up = new V3(0f, 0.12f, 0f);
                        if (s > 0f)
                            Face(curb, a + foot, a + foot + up, b + foot + up, b + foot, false);
                        else
                            Face(curb, b + foot, b + foot + up, a + foot + up, a + foot, false);
                    }
                }
                if (kind == CityBridge.Hanging)
                    SteelDeck(a, b, across, width, deck, side);
                if (kind == CityBridge.Arches)
                    Balustrade(a, b, across, width, side);
                foreach (float edge in new[] { -1f, 1f })
                {
                    var shift = new V3(CityMath.Cos(yaw), 0f, -CityMath.Sin(yaw)) * (edge * (width / 2f - 0.2f));
                    shift.Y = railing / 2f;
                    if (railing > 0f && kind == CityBridge.Plain)
                        Beam(a + shift, b + shift, 0.4f, railing, side);
                }
                if (piers && kind == CityBridge.Plain && i > 0 && i % 3 == 0)
                {
                    float ground = Height(a.X, a.Z);
                    if (a.Y - ground > 3f)
                        Box(a.X, ground - 1f, a.Z, width * 0.7f, a.Y - ground, 2.2f, side, -1, yaw);
                }
            }
            if (kind == CityBridge.Hanging)
                HangingParts(Spot, length, yaw, width, side);
            if (kind == CityBridge.Arches)
                StoneArches(Spot, length, yaw, width, side);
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
            LowerStreets();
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

                if (x * x + z * z < reach * reach && (TryHouse(style, x, z, width, depth, yaw + (side > 0 ? 90f : -90f))
                    || TryHouse(style, x, z, width = style.MinWidth, depth, yaw + (side > 0 ? 90f : -90f))))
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

        #endregion
    }
}

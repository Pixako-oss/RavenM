using System;
using System.Collections.Generic;

namespace RavenM.Cities
{
    /// <summary>
    /// Turns the lines of the roads into streets with smooth edges, gutters, curbs, sidewalks and crossings.
    /// </summary>
    public partial class CityBuilder
    {
        private const float CURB = 0.13f, RISE = 1.6f, WALK = 2.3f;

        /// <summary>
        /// The end of a bridge, where the street has to be level.
        /// </summary>
        private readonly List<V3> bridgeEnds = new List<V3>();
        private readonly List<CityRoad> approaches = new List<CityRoad>();
        private readonly List<V3> crossings = new List<V3>();

        /// <summary>The distance to the edge of the closest street, below 0 on the street</summary>
        private float[,] edges;
        private byte[,] owners;
        private List<CityRoad> paved;

        /// <summary>The distance between two heights of the ground</summary>
        private readonly float spacing;

        private bool IsPaved(CityRoad road)
        {
            if (road.Edge < 0 || road.Surface < 0 || road.Surface >= PALETTE_OFFSET)
                return false;
            var texture = Map.Materials[road.Surface].Texture;
            return texture == CityTexture.Asphalt || texture == CityTexture.Cobbles || texture == CityTexture.Concrete;
        }

        /// <summary>
        /// Lowers the streets a bit, so that there is a curb. Comes before the houses.
        /// </summary>
        private void LowerStreets()
        {
            int COUNT = Map.HeightPoints;
            edges = new float[COUNT, COUNT];
            owners = new byte[COUNT, COUNT];
            for (int row = 0; row < COUNT; row++)
            {
                for (int column = 0; column < COUNT; column++)
                    edges[row, column] = 99f;
            }

            paved = Roads.FindAll(IsPaved);
            paved.AddRange(approaches);
            for (int index = 0; index < paved.Count; index++)
            {
                var road = paved[index];
                var own = new Dictionary<int, float>();
                float reach = road.Width / 2f + 9f;
                for (int i = 0; i + 1 < road.Path.Count; i++)
                {
                    var a = road.Path[i];
                    var b = road.Path[i + 1];
                    float near = reach + Flat(a, b) / 2f;
                    Range((a.X + b.X) / 2f, near, spacing, COUNT, out int west, out int east);
                    Range((a.Z + b.Z) / 2f, near, spacing, COUNT, out int south, out int north);
                    for (int row = south; row <= north; row++)
                    {
                        for (int column = west; column <= east; column++)
                        {
                            float distance = CityMath.DistanceToLine(column * spacing - Map.Size / 2f, row * spacing - Map.Size / 2f, a.X, a.Z, b.X, b.Z, out _) - road.Width / 2f;
                            int key = row * COUNT + column;
                            if (distance < 9f && (!own.TryGetValue(key, out float old) || distance < old))
                                own[key] = distance;
                        }
                    }
                }
                foreach (var spot in own)
                {
                    int row = spot.Key / COUNT, column = spot.Key % COUNT;
                    float before = edges[row, column];
                    if (spot.Value < before)
                        owners[row, column] = (byte)index;
                    // Joins them with round corners.
                    const float ROUND = 6f;
                    float part = Math.Max(0f, ROUND - Math.Abs(before - spot.Value)) / ROUND;
                    edges[row, column] = Math.Min(before, spot.Value) - part * part * ROUND / 4f;
                }
            }

            for (int row = 0; row < COUNT; row++)
            {
                for (int column = 0; column < COUNT; column++)
                {
                    if (edges[row, column] < RISE)
                        Map.Heights[row, column] -= Depth(edges[row, column], column * spacing - Map.Size / 2f, row * spacing - Map.Size / 2f);
                }
            }
        }

        /// <summary>
        /// How much lower the ground is at this distance from the edge.
        /// </summary>
        private float Depth(float edge, float x, float z)
        {
            float depth = CURB * (1f - CityMath.Clamp(edge / RISE, 0f, 1f));
            foreach (var end in bridgeEnds)
            {
                float away = Flat(end, new V3(x, 0f, z));
                if (away < 11f)
                    depth *= CityMath.Smooth(4f, 11f, away);
            }
            return depth;
        }

        /// <summary>
        /// Builds the surface of all streets. The colliders stay those of the ground.
        /// </summary>
        private void PaveStreets()
        {
            if (edges == null)
                return;
            int gutter = Material(CityTexture.Cobbles, 0x8B8883, 0, 1.6f), curb = Material(CityTexture.Stone, 0xBFBBB0, 0, 4f);
            var cell = new List<V3>();
            for (int row = 0; row + 1 < Map.HeightPoints; row++)
            {
                for (int column = 0; column + 1 < Map.HeightPoints; column++)
                {
                    float a = edges[row, column], b = edges[row + 1, column], c = edges[row + 1, column + 1], d = edges[row, column + 1];
                    float lowest = Math.Min(Math.Min(a, b), Math.Min(c, d)), highest = Math.Max(Math.Max(a, b), Math.Max(c, d));
                    if (lowest > WALK)
                        continue;
                    var road = paved[owners[row, column]];
                    float x = column * spacing - Map.Size / 2f, z = row * spacing - Map.Size / 2f;
                    if (Map.Heights[row, column] < 0.5f)
                        continue;
                    // Y is the distance from the edge.
                    cell.Clear();
                    cell.Add(new V3(x, a, z));
                    cell.Add(new V3(x, b, z + spacing));
                    cell.Add(new V3(x + spacing, c, z + spacing));
                    cell.Add(new V3(x + spacing, d, z));

                    if (highest <= -0.45f)
                    {
                        Plain(row, column, road.Surface);
                        continue;
                    }
                    Sheet(Cut(cell, -0.45f, true), road.Surface, false);
                    Sheet(Cut(Cut(cell, -0.45f, false), 0f, true), gutter, false);
                    var walk = Cut(cell, 0f, false);
                    Sheet(Cut(walk, 0.32f, true), curb, true);
                    int ground = Map.GroundMaterials[Map.Ground[(int)((z + spacing / 2f + Map.Size / 2f) * CityMap.GROUND_POINTS / Map.Size), (int)((x + spacing / 2f + Map.Size / 2f) * CityMap.GROUND_POINTS / Map.Size)]];
                    if (ground == road.Edge || ground == road.Surface)
                        Sheet(Cut(Cut(walk, 0.32f, false), WALK, true), road.Edge, true);

                    // The upright side of the curb
                    if (lowest < 0f && highest > 0f)
                    {
                        V3? first = null;
                        for (int i = 0; i < 4; i++)
                        {
                            V3 from = cell[i], to = cell[(i + 1) % 4];
                            if (from.Y < 0f == to.Y < 0f)
                                continue;
                            var spot = V3.Lerp(from, to, from.Y / (from.Y - to.Y));
                            if (first == null)
                            {
                                first = spot;
                                continue;
                            }
                            // The street has to be on its front side.
                            V3 p = from.Y < 0f ? spot : first.Value, q = from.Y < 0f ? first.Value : spot;
                            Face(curb, OnStreet(p, false), OnStreet(p, true), OnStreet(q, true), OnStreet(q, false), false);
                            break;
                        }
                    }
                }
            }
        }

        private readonly Dictionary<long, int> corners = new Dictionary<long, int>();

        /// <summary>
        /// A square in the middle of the street. Shares its corners with the ones next to it.
        /// </summary>
        private void Plain(int row, int column, int surface)
        {
            var mesh = MeshFor(surface, new V3(column * spacing - Map.Size / 2f, 0f, row * spacing - Map.Size / 2f));
            var material = Map.Materials[surface];
            int id = Map.Meshes.IndexOf(mesh);
            int Corner(int r, int c)
            {
                long key = ((long)id * Map.HeightPoints + r) * Map.HeightPoints + c;
                if (corners.TryGetValue(key, out int index))
                    return index;
                index = mesh.Vertices.Count;
                mesh.Vertices.Add(new V3(c * spacing - Map.Size / 2f, Map.Heights[r, c] + 0.04f, r * spacing - Map.Size / 2f));
                mesh.Normals.Add(new V3(0f, 1f, 0f));
                mesh.UV.Add(c * spacing / material.Width);
                mesh.UV.Add(r * spacing / material.Height);
                corners[key] = index;
                return index;
            }
            int a = Corner(row, column), b = Corner(row + 1, column), c2 = Corner(row + 1, column + 1), d = Corner(row, column + 1);
            mesh.Triangles.Add(a);
            mesh.Triangles.Add(b);
            mesh.Triangles.Add(c2);
            mesh.Triangles.Add(a);
            mesh.Triangles.Add(c2);
            mesh.Triangles.Add(d);
        }

        private V3 OnStreet(V3 spot, bool raised)
        {
            float x = CityMath.Clamp(spot.X, -Map.Size / 2f, Map.Size / 2f), z = CityMath.Clamp(spot.Z, -Map.Size / 2f, Map.Size / 2f);
            float height = Height(x, z);
            if (!raised)
                return new V3(x, height + 0.04f, z);
            float top = Depth(0f, x, z), now = Depth(Math.Max(0f, spot.Y), x, z);
            return new V3(x, height + Math.Min(now, top) + 0.045f, z);
        }

        /// <summary>
        /// The part of a flat shape with a Y above or below a value.
        /// </summary>
        private static List<V3> Cut(List<V3> shape, float at, bool below)
        {
            var result = new List<V3>();
            for (int i = 0; i < shape.Count; i++)
            {
                V3 a = shape[i], b = shape[(i + 1) % shape.Count];
                bool isIn = below ? a.Y <= at : a.Y >= at, nextIn = below ? b.Y <= at : b.Y >= at;
                if (isIn)
                    result.Add(a);
                if (isIn != nextIn)
                    result.Add(V3.Lerp(a, b, (at - a.Y) / (b.Y - a.Y)));
            }
            return result;
        }

        private void Sheet(List<V3> shape, int surface, bool raised)
        {
            if (shape.Count < 3)
                return;
            var mesh = MeshFor(surface, shape[0]);
            var material = Map.Materials[surface];
            int first = mesh.Vertices.Count;
            foreach (var spot in shape)
            {
                mesh.Vertices.Add(OnStreet(spot, raised));
                mesh.Normals.Add(new V3(0f, 1f, 0f));
                // The same as on the ground below
                mesh.UV.Add((spot.X + Map.Size / 2f) / material.Width);
                mesh.UV.Add((spot.Z + Map.Size / 2f) / material.Height);
            }
            for (int i = 1; i + 1 < shape.Count; i++)
            {
                mesh.Triangles.Add(first);
                mesh.Triangles.Add(first + i);
                mesh.Triangles.Add(first + i + 1);
            }
        }

        /// <summary>
        /// A flat piece of paint or metal on the street. X is across the way.
        /// </summary>
        private void OnRoad(V3 spot, float yaw, float x, float z, float width, float length, int surface, float above = 0.075f)
        {
            At(spot.X, 0f, spot.Z, yaw, () =>
            {
                V3 On(float px, float pz)
                {
                    var place = World(px, 0f, pz);
                    place.Y = Height(place.X, place.Z) + above;
                    return place;
                }
                float w = width / 2f, l = length / 2f;
                Face(surface, On(x - w, z - l), On(x - w, z + l), On(x + w, z + l), On(x + w, z - l), false);
            });
        }

        /// <summary>
        /// Crossings where streets meet, and lines, repairs and manholes along the way.
        /// </summary>
        public void RoadMarkings(int color = 0xE3E0D6)
        {
            int paint = Paint(color), iron = Paint(0x3C3D3E), patch = Material(CityTexture.Asphalt, 0x434448, 0, 12f), post = Paint(0x3A3330);
            crossings.Clear();
            for (int index = 0; index < Roads.Count; index++)
            {
                var road = Roads[index];
                if (!IsPaved(road) || road.Width < 8f)
                    continue;
                for (int i = 1; i + 1 < road.Path.Count; i++)
                {
                    if (OnOtherRoad(road.Path[i], index))
                        continue;
                    bool ahead = OnOtherRoad(road.Path[i + 1], index), behind = OnOtherRoad(road.Path[i - 1], index);
                    if (ahead == behind)
                        continue;
                    V3 spot = road.Path[i], next = road.Path[ahead ? i + 1 : i - 1];
                    if (Map.Heights[Cell1(spot.Z), Cell1(spot.X)] < 1f)
                        continue;
                    float yaw = Direction(spot.X, spot.Z, next.X, next.Z);
                    crossings.Add(spot);
                    for (float x = -road.Width / 2f + 0.9f; x < road.Width / 2f - 0.6f; x += 1f)
                        OnRoad(spot, yaw, x, 0f, 0.5f, 3f, paint);
                    // The line where cars stop, on the right half
                    OnRoad(spot, yaw, road.Width / 4f, -2.7f, road.Width / 2f - 1.2f, 0.35f, paint);
                    foreach (float side in new[] { -1f, 1f })
                    {
                        for (int k = 0; k < 3; k++)
                        {
                            float px = side * (road.Width / 2f + 0.6f), pz = -2.4f - k * 1.5f;
                            var place = new V3(spot.X + px * CityMath.Cos(yaw) + pz * CityMath.Sin(yaw), 0f, spot.Z - px * CityMath.Sin(yaw) + pz * CityMath.Cos(yaw));
                            if (IsFree(place.X, place.Z, 0.4f, 0.4f, 0f))
                                OnGround(place.X, place.Z, yaw, () => { Solid(0f, 0f, 0f, 0.18f, 1.1f, 0.18f); Only(CityDetail.Near, () => Round(0f, 0f, 0f, 6, post, false, 0.07f, 0f, 0.06f, 0.95f, 0.1f, 0.97f, 0.1f, 1.08f, 0f, 1.16f)); });
                        }
                    }
                }
            }

            for (int index = 0; index < Roads.Count; index++)
            {
                var road = Roads[index];
                if (!IsPaved(road))
                    continue;
                bool isCobbled = Map.Materials[road.Surface].Texture == CityTexture.Cobbles;
                for (int i = 1; i + 2 < road.Path.Count; i++)
                {
                    V3 a = road.Path[i], b = road.Path[i + 1], middle = V3.Lerp(a, b, 0.5f);
                    if (OnOtherRoad(middle, index) || crossings.Exists(x => Flat(x, middle) < 5.5f))
                        continue;
                    float yaw = Direction(a.X, a.Z, b.X, b.Z);
                    if (road.Width >= 15f)
                    {
                        // Two solid lines, and dashes between the lanes
                        OnRoad(middle, yaw, -0.2f, 0f, 0.14f, 4.1f, paint);
                        OnRoad(middle, yaw, 0.2f, 0f, 0.14f, 4.1f, paint);
                        if (i % 2 == 0)
                        {
                            OnRoad(middle, yaw, -road.Width / 4f, 0f, 0.16f, 2.6f, paint);
                            OnRoad(middle, yaw, road.Width / 4f, 0f, 0.16f, 2.6f, paint);
                        }
                    }
                    else if (road.Width >= 9f && !isCobbled && i % 2 == 0)
                    {
                        OnRoad(middle, yaw, 0f, 0f, 0.16f, 2.6f, paint);
                    }
                    if (isCobbled)
                        continue;
                    if (Random.Chance(0.12f))
                        OnRoad(middle, yaw, Random.Range(-0.32f, 0.32f) * road.Width, 0f, Random.Range(0.9f, 2.4f), Random.Range(1.2f, 3.6f), patch, 0.055f);
                    if (Random.Chance(0.14f))
                    {
                        float x = Random.Range(-0.3f, 0.3f) * road.Width;
                        At(middle.X, 0f, middle.Z, yaw, () =>
                        {
                            const int SIDES = 10;
                            V3 On(float angle, float radius)
                            {
                                var place = World(x + CityMath.Cos(angle) * radius, 0f, CityMath.Sin(angle) * radius);
                                place.Y = Height(place.X, place.Z) + 0.07f;
                                return place;
                            }
                            for (int k = 0; k < SIDES; k++)
                                Face(iron, On(0f, 0f), On(0f, 0f), On((k + 1) * 360f / SIDES, 0.38f), On(k * 360f / SIDES, 0.38f), false);
                        });
                    }
                }
            }
        }

        private int Cell1(float value) => (int)CityMath.Clamp((value + Map.Size / 2f) / spacing, 0f, Map.HeightPoints - 1);

        /// <summary>
        /// A low border of stone around every lawn, wherever the ground changes from grass to paving.
        /// </summary>
        private void LawnBorders()
        {
            int stone = Material(CityTexture.Stone, 0xBFBBB0, 0, 4f);
            foreach (var lawn in lawns)
            {
                At(lawn.X, 0f, lawn.Z, lawn.Yaw, () =>
                {
                    for (int side = 0; side < 4; side++)
                    {
                        float length = side % 2 == 0 ? lawn.Width : lawn.Depth, away = (side % 2 == 0 ? lawn.Depth : lawn.Width) / 2f;
                        int parts = Math.Max(1, (int)(length / 2f));
                        At(0f, 0f, 0f, side * 90f, () =>
                        {
                            for (int i = 0; i < parts; i++)
                            {
                                float x = -length / 2f + (i + 0.5f) * length / parts;
                                V3 inside = World(x, 0f, -away + 1.6f), outside = World(x, 0f, -away - 1.6f), at = World(x, 0f, -away);
                                if (!IsLawn(inside) || IsLawn(outside))
                                    continue;
                                Box(x, Height(at.X, at.Z) - 0.2f, -away, length / parts + 0.02f, 0.38f, 1.1f, stone, -1, 0f, false);
                            }
                        });
                    }
                });
            }

            bool IsLawn(V3 spot)
            {
                int row = (int)((spot.Z + Map.Size / 2f) * CityMap.GROUND_POINTS / Map.Size), column = (int)((spot.X + Map.Size / 2f) * CityMap.GROUND_POINTS / Map.Size);
                return row >= 0 && column >= 0 && row < CityMap.GROUND_POINTS && column < CityMap.GROUND_POINTS
                    && Map.Materials[Map.GroundMaterials[Map.Ground[row, column]]].Texture == CityTexture.Grass;
            }
        }

        private struct Lawn
        {
            public float X, Z, Width, Depth, Yaw;
        }

        private readonly List<Lawn> lawns = new List<Lawn>();
    }
}

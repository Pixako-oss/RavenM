using System;
using System.Collections.Generic;

namespace RavenM.Cities
{
    /// <summary>
    /// The tools that all cities are made with. This part has the ground and the basic shapes.
    /// </summary>
    public partial class CityBuilder
    {
        private const int PALETTE_OFFSET = 100000;

        // What covers each square meter.
        private const byte ROAD = 1;
        private const byte RESERVED = 2;
        private const byte BUILT = 4;
        private const byte PROP = 8;

        public readonly CityMap Map;
        public CityRandom Random { get; private set; }

        /// <summary>
        /// The height of the ground before any work, also outside of the map.
        /// </summary>
        private Func<float, float, float> landscape = (x, z) => 4f;

        private readonly byte[,] used = new byte[CityMap.SIZE, CityMap.SIZE];
        private readonly Dictionary<string, int> materials = new Dictionary<string, int>();
        private readonly Dictionary<int, int> palette = new Dictionary<int, int>();
        private Dictionary<long, CityMesh> meshes = new Dictionary<long, CityMesh>();
        private readonly Dictionary<int, CityMesh> solids = new Dictionary<int, CityMesh>();

        public CityBuilder(string id, string name, int seed)
        {
            Map = new CityMap { Id = id, Name = name };
            Random = new CityRandom(seed);
            Map.Materials.Add(new CityMaterial { Texture = CityTexture.Palette });
        }

        #region Materials

        /// <summary>
        /// A plain color.
        /// </summary>
        public int Paint(int color)
        {
            if (!palette.TryGetValue(color, out int index))
            {
                index = Map.Palette.Count;
                if (index >= CityTextures.PALETTE_CELLS * CityTextures.PALETTE_CELLS)
                    throw new InvalidOperationException("Too many colors");
                Map.Palette.Add(color);
                palette[color] = index;
            }
            return PALETTE_OFFSET + index;
        }

        public int Material(CityTexture texture, int color, int accent = 0, float width = 4f, float height = 0f, float gloss = 0f, bool hasWindows = false)
        {
            if (height <= 0f)
                height = width;
            string key = $"{texture} {color} {accent} {(int)(width * 100f)} {(int)(height * 100f)} {hasWindows}";
            if (!materials.TryGetValue(key, out int index))
            {
                index = Map.Materials.Count;
                Map.Materials.Add(new CityMaterial
                {
                    Texture = texture,
                    Color = color,
                    Accent = accent,
                    Width = width,
                    Height = height,
                    Gloss = gloss,
                    HasWindows = hasWindows,
                });
                materials[key] = index;
            }
            return index;
        }

        /// <summary>
        /// The same wall with windows in its picture. Flat models of windows would flicker from far away.
        /// </summary>
        public int WithWindows(int wall, float floorHeight)
        {
            const float WIDTH = 7f;
            if (wall >= PALETTE_OFFSET)
                return Material(CityTexture.Plaster, Map.Palette[wall - PALETTE_OFFSET], 0, WIDTH, floorHeight * 2f, 0f, true);
            var material = Map.Materials[wall];
            return HasWholeTiles(wall) ? wall : Material(material.Texture, material.Color, material.Accent, WIDTH, floorHeight * 2f, material.Gloss, true);
        }

        public int Windows(int wall, int glass = 0x3E5361) => Material(CityTexture.Windows, wall, glass, 7f, 7f);
        public int Glass(int color, int frame = 0x8E979C) => Material(CityTexture.Glass, color, frame, 8f, 14f, 0.6f);
        public int Haussmann(int wall) => Material(CityTexture.Haussmann, wall, 0x3A4850, 5.6f, 7f);
        public int Shops(int wall, int awning) => Material(CityTexture.Shops, wall, awning, 6f, 3.8f);
        public int Brick(int color, int joints = 0xB9AFA0) => Material(CityTexture.Brick, color, joints, 2.4f);
        public int Stone(int color) => Material(CityTexture.Stone, color, 0, 4f);
        public int Plaster(int color) => Material(CityTexture.Plaster, color, 0, 6f);
        public int Concrete(int color = 0xA9A8A2) => Material(CityTexture.Concrete, color, 0, 5f);
        public int Corrugated(int color) => Material(CityTexture.Corrugated, color, 0, 3f);
        public int RoofTiles(int color) => Material(CityTexture.RoofTiles, color, 0, 3f);
        public int Planks(int color = 0x8A6A48) => Material(CityTexture.Planks, color, 0, 2.4f);

        #endregion

        #region Ground

        /// <summary>
        /// Sets the height for the whole map. Has to come first.
        /// </summary>
        public void Landscape(Func<float, float, float> height, int groundMaterial)
        {
            landscape = height;
            float step = CityMap.SIZE / (float)(CityMap.HEIGHT_POINTS - 1);
            for (int row = 0; row < CityMap.HEIGHT_POINTS; row++)
            {
                for (int column = 0; column < CityMap.HEIGHT_POINTS; column++)
                {
                    Map.Heights[row, column] = CityMath.Clamp(
                        height(column * step - CityMap.SIZE / 2f, row * step - CityMap.SIZE / 2f), CityMap.LOWEST, CityMap.HIGHEST);
                }
            }
            GroundLayer(groundMaterial);
        }

        public float Height(float x, float z) => Map.HeightAt(x, z);

        private byte GroundLayer(int material)
        {
            int layer = Map.GroundMaterials.IndexOf(material);
            if (layer == -1)
            {
                layer = Map.GroundMaterials.Count;
                Map.GroundMaterials.Add(material);
            }
            return (byte)layer;
        }

        /// <summary>
        /// Covers the ground wherever `where` is true.
        /// </summary>
        public void Cover(int material, Func<float, float, float, bool> where)
        {
            byte layer = GroundLayer(material);
            float step = CityMap.SIZE / (float)CityMap.GROUND_POINTS;
            for (int row = 0; row < CityMap.GROUND_POINTS; row++)
            {
                for (int column = 0; column < CityMap.GROUND_POINTS; column++)
                {
                    float x = (column + 0.5f) * step - CityMap.SIZE / 2f, z = (row + 0.5f) * step - CityMap.SIZE / 2f;
                    if (where(x, z, Map.HeightAt(x, z)))
                        Map.Ground[row, column] = layer;
                }
            }
        }

        private void CoverNear(float x, float z, float reach, int material, Func<float, float, bool> where)
        {
            byte layer = GroundLayer(material);
            float step = CityMap.SIZE / (float)CityMap.GROUND_POINTS;
            Range(x, reach, step, CityMap.GROUND_POINTS, out int west, out int east);
            Range(z, reach, step, CityMap.GROUND_POINTS, out int south, out int north);
            for (int row = south; row <= north; row++)
            {
                for (int column = west; column <= east; column++)
                {
                    if (where((column + 0.5f) * step - CityMap.SIZE / 2f, (row + 0.5f) * step - CityMap.SIZE / 2f))
                        Map.Ground[row, column] = layer;
                }
            }
        }

        private static void Range(float center, float reach, float step, int count, out int from, out int to)
        {
            from = Math.Max(0, (int)((center - reach + CityMap.SIZE / 2f) / step) - 1);
            to = Math.Min(count - 1, (int)((center + reach + CityMap.SIZE / 2f) / step) + 1);
        }

        /// <summary>
        /// Moves the ground near a spot. `target` returns the wanted height and how much of it to use, from 0 to 1.
        /// </summary>
        private void Move(float x, float z, float reach, Func<float, float, float, V3> target)
        {
            float step = CityMap.SIZE / (float)(CityMap.HEIGHT_POINTS - 1);
            Range(x, reach, step, CityMap.HEIGHT_POINTS, out int west, out int east);
            Range(z, reach, step, CityMap.HEIGHT_POINTS, out int south, out int north);
            for (int row = south; row <= north; row++)
            {
                for (int column = west; column <= east; column++)
                {
                    float height = Map.Heights[row, column];
                    var result = target(column * step - CityMap.SIZE / 2f, row * step - CityMap.SIZE / 2f, height);
                    Map.Heights[row, column] = CityMath.Clamp(
                        CityMath.Lerp(height, result.X, result.Y), CityMap.LOWEST, CityMap.HIGHEST);
                }
            }
        }

        /// <summary>
        /// The distance outside of a turned rectangle, or 0 inside.
        /// </summary>
        private static float OutsideOf(float x, float z, float centerX, float centerZ, float width, float depth, float yaw)
        {
            float cos = CityMath.Cos(yaw), sin = CityMath.Sin(yaw);
            float dx = x - centerX, dz = z - centerZ;
            float localX = Math.Abs(dx * cos - dz * sin) - width / 2f, localZ = Math.Abs(dx * sin + dz * cos) - depth / 2f;
            localX = Math.Max(0f, localX);
            localZ = Math.Max(0f, localZ);
            return (float)Math.Sqrt(localX * localX + localZ * localZ);
        }

        /// <summary>
        /// A level square. With `float.NaN` it takes the height that the middle has now.
        /// </summary>
        public float Plaza(float x, float z, float width, float depth, float yaw, int material = -1, float height = float.NaN, float blend = 10f)
        {
            if (float.IsNaN(height))
                height = Height(x, z);
            float reach = (width + depth) / 2f + blend;
            var roads = RoadsNear(x, z, reach);
            Move(x, z, reach, (px, pz, h) =>
            {
                float outside = OutsideOf(px, pz, x, z, width, depth, yaw);
                return new V3(height, (1f - CityMath.Smooth(0.8f, blend, outside)) * (outside > 0f ? AwayFrom(roads, px, pz) : 1f), 0f);
            });
            if (material >= 0)
            {
                CoverNear(x, z, reach, material, (px, pz) => OutsideOf(px, pz, x, z, width, depth, yaw) <= 0f);
                if (Map.Materials[material].Texture == CityTexture.Grass)
                    lawns.Add(new Lawn { X = x, Z = z, Width = width, Depth = depth, Yaw = yaw });
            }
            return height;
        }

        /// <summary>
        /// A height for a large building that fits the street next to it, if there is one.
        /// </summary>
        private float StreetLevel(float x, float z, float width, float depth, float yaw)
        {
            const float REACH = 14f;
            float height = Height(x, z), closest = REACH, street = height;
            foreach (var road in RoadsNear(x, z, (width + depth) / 2f))
            {
                foreach (var spot in road.Path)
                {
                    float distance = OutsideOf(spot.X, spot.Z, x, z, width, depth, yaw) - road.Width / 2f;
                    if (distance >= closest)
                        continue;
                    closest = distance;
                    street = spot.Y;
                }
            }
            return Math.Abs(street - height) > 5f ? height : CityMath.Lerp(height, street, 0.8f * CityMath.Smooth(REACH, 5f, closest));
        }

        private List<CityRoad> RoadsNear(float x, float z, float reach)
        {
            return Roads.FindAll(road => road.Path.Exists(spot => Flat(spot, new V3(x, 0f, z)) < reach + road.Width / 2f + 12f));
        }

        /// <summary>
        /// 0 on the streets and 1 behind their sidewalks. Keeps a level square from pulling a street next to it up or down.
        /// </summary>
        private static float AwayFrom(List<CityRoad> roads, float x, float z)
        {
            float part = 1f;
            foreach (var road in roads)
            {
                for (int i = 0; i + 1 < road.Path.Count; i++)
                {
                    V3 a = road.Path[i], b = road.Path[i + 1];
                    float distance = CityMath.DistanceToLine(x, z, a.X, a.Z, b.X, b.Z, out _) - road.Width / 2f;
                    if (distance < 7f)
                        part = Math.Min(part, CityMath.Smooth(2.4f, 7.5f, distance));
                }
            }
            return part;
        }

        public float RoundPlaza(float x, float z, float radius, int material = -1, float height = float.NaN, float blend = 10f)
        {
            if (float.IsNaN(height))
                height = Height(x, z);
            float Distance(float px, float pz) => (float)Math.Sqrt((px - x) * (px - x) + (pz - z) * (pz - z));
            var roads = RoadsNear(x, z, radius + blend);
            Move(x, z, radius + blend, (px, pz, h) =>
            {
                float distance = Distance(px, pz);
                return new V3(height, (1f - CityMath.Smooth(radius + 0.8f, radius + blend, distance)) * (distance > radius ? AwayFrom(roads, px, pz) : 1f), 0f);
            });
            if (material >= 0)
                CoverNear(x, z, radius, material, (px, pz) => Distance(px, pz) <= radius);
            return height;
        }

        #endregion

        #region Space

        private static int Cell(float value) => (int)Math.Floor(value + CityMap.SIZE / 2f);

        /// <summary>
        /// Does something for each square meter of a turned rectangle, until it returns false.
        /// </summary>
        private static bool EachCell(float x, float z, float width, float depth, float yaw, Func<int, int, bool> action)
        {
            float cos = CityMath.Cos(yaw), sin = CityMath.Sin(yaw);
            float halfX = (Math.Abs(width * cos) + Math.Abs(depth * sin)) / 2f, halfZ = (Math.Abs(width * sin) + Math.Abs(depth * cos)) / 2f;
            for (int row = Cell(z - halfZ); row <= Cell(z + halfZ); row++)
            {
                for (int column = Cell(x - halfX); column <= Cell(x + halfX); column++)
                {
                    float px = column + 0.5f - CityMap.SIZE / 2f, pz = row + 0.5f - CityMap.SIZE / 2f;
                    if (OutsideOf(px, pz, x, z, width, depth, yaw) <= 0.5f && !action(row, column))
                        return false;
                }
            }
            return true;
        }

        private static bool InMap(int row, int column) => row >= 0 && column >= 0 && row < CityMap.SIZE && column < CityMap.SIZE;

        private void Mark(float x, float z, float width, float depth, float yaw, byte use)
        {
            EachCell(x, z, width, depth, yaw, (row, column) =>
            {
                if (InMap(row, column))
                    used[row, column] |= use;
                return true;
            });
        }

        /// <summary>
        /// Keeps houses and objects away.
        /// </summary>
        public void Reserve(float x, float z, float width, float depth, float yaw = 0f) => Mark(x, z, width, depth, yaw, RESERVED);

        /// <summary>
        /// Keeps obstacles away from a door or another way through.
        /// </summary>
        public void KeepClear(float x, float z, float width, float depth, float yaw = 0f) => Mark(x, z, width, depth, yaw, ROAD | RESERVED);

        /// <summary>
        /// Tells that a small object stands here.
        /// </summary>
        public void MarkProp(float x, float z, float width, float depth, float yaw = 0f) => Mark(x, z, width, depth, yaw, PROP);

        /// <summary>
        /// Whether nothing stands at a spot, which may be on a road.
        /// </summary>
        public bool IsClear(float x, float z, float width, float depth, float yaw) => IsFree(x, z, width, depth, yaw, RESERVED | BUILT | PROP);

        public void ReserveCircle(float x, float z, float radius)
        {
            EachCell(x, z, radius * 2f, radius * 2f, 0f, (row, column) =>
            {
                float dx = column + 0.5f - CityMap.SIZE / 2f - x, dz = row + 0.5f - CityMap.SIZE / 2f - z;
                if (InMap(row, column) && dx * dx + dz * dz <= radius * radius)
                    used[row, column] |= RESERVED;
                return true;
            });
        }

        public bool IsFree(float x, float z, float width, float depth, float yaw, byte uses = 255, float lowest = 0.8f)
        {
            return EachCell(x, z, width, depth, yaw, (row, column) => InMap(row, column) && (used[row, column] & uses) == 0
                && Height(column + 0.5f - CityMap.SIZE / 2f, row + 0.5f - CityMap.SIZE / 2f) > lowest);
        }

        /// <summary>
        /// The lowest and highest ground under a turned rectangle.
        /// </summary>
        private void GroundUnder(float x, float z, float width, float depth, float yaw, out float lowest, out float highest)
        {
            float low = float.MaxValue, high = float.MinValue;
            float cos = CityMath.Cos(yaw), sin = CityMath.Sin(yaw);
            for (int i = -2; i <= 2; i++)
            {
                for (int j = -2; j <= 2; j++)
                {
                    float localX = width * i / 4f, localZ = depth * j / 4f;
                    float height = Height(x + localX * cos + localZ * sin, z - localX * sin + localZ * cos);
                    low = Math.Min(low, height);
                    high = Math.Max(high, height);
                }
            }
            lowest = low;
            highest = high;
        }

        #endregion

        #region Shapes

        private V3 origin;
        private float turn, turnSin, turnCos = 1f;

        /// <summary>
        /// Where a spot of the thing that is being built is on the map.
        /// </summary>
        public V3 WorldSpot(float x, float y, float z) => World(x, y, z);

        public float Turn => turn;

        /// <summary>
        /// Builds something around its own middle. Its front looks towards negative Z.
        /// </summary>
        public void At(float x, float y, float z, float yaw, Action build)
        {
            var oldOrigin = origin;
            float oldTurn = turn;
            origin = Level(x, y, z);
            SetTurn(turn + yaw);
#if HALLS
            var before = Feet.Before(this);
            build();
            Feet.After(this, before);
#else
            build();
#endif
            origin = oldOrigin;
            SetTurn(oldTurn);
        }

        /// <summary>
        /// Builds something on the ground.
        /// </summary>
        public void OnGround(float x, float z, float yaw, Action build, float foot = 0.3f)
        {
            // The side that looks down a slope must not stand in the air.
            float height = Math.Min(Height(x, z), Math.Min(Math.Min(Height(x - foot, z), Height(x + foot, z)), Math.Min(Height(x, z - foot), Height(x, z + foot))));
            // Large things on a cliff would disappear in it.
            height = Math.Max(height, Height(x, z) - Math.Max(0.5f, foot));
            At(x, height, z, yaw, build);
        }

        /// <summary>
        /// Builds something low that lies on the ground and leans with it, like a car or a row of sandbags.
        /// </summary>
        public void AlongGround(float x, float z, float yaw, Action build)
        {
            slopeX = CityMath.Clamp((Height(x + LEAN, z) - Height(x - LEAN, z)) / (2f * LEAN), -0.6f, 0.6f);
            slopeZ = CityMath.Clamp((Height(x, z + LEAN) - Height(x, z - LEAN)) / (2f * LEAN), -0.6f, 0.6f);
            isOnSlope = true;
            At(x, Height(x, z) - Math.Min(0.5f, Hollow(x, z)), z, yaw, build);
            isOnSlope = false;
        }

        private bool isOnSlope;
        private float slopeX, slopeZ;
        private const float LEAN = 1.6f;

        /// <summary>How far the ground around a spot falls below the slope at it</summary>
        private float Hollow(float x, float z)
        {
            float deepest = 0f, height = Height(x, z);
            for (int i = 0; i < 8; i++)
            {
                float sideX = LEAN * CityMath.Sin(i * 45f), sideZ = LEAN * CityMath.Cos(i * 45f);
                deepest = Math.Max(deepest, height + sideX * slopeX + sideZ * slopeZ - Height(x + sideX, z + sideZ));
            }
            return deepest;
        }

        /// <summary>If something low would lie on the ground there, and not stick out of a steep or bumpy slope</summary>
        private bool IsSmooth(float x, float z, float radius)
        {
            float height = Height(x, z);
            for (int i = 0; i < 4; i++)
            {
                float sideX = radius * CityMath.Sin(i * 45f), sideZ = radius * CityMath.Cos(i * 45f);
                float one = Height(x + sideX, z + sideZ), other = Height(x - sideX, z - sideZ);
                if (Math.Abs(one - other) > radius || Math.Abs((one + other) / 2f - height) > 0.35f)
                    return false;
            }
            return true;
        }

        private void SetTurn(float yaw)
        {
            turn = yaw;
            turnSin = CityMath.Sin(yaw);
            turnCos = CityMath.Cos(yaw);
        }

        private V3 World(float x, float y, float z)
        {
            var spot = Level(x, y, z);
            if (isOnSlope)
                spot.Y += (spot.X - origin.X) * slopeX + (spot.Z - origin.Z) * slopeZ;
            return spot;
        }

        /// <summary>Without the slope of the ground</summary>
        private V3 Level(float x, float y, float z)
        {
            return new V3(origin.X + x * turnCos + z * turnSin, origin.Y + y, origin.Z - x * turnSin + z * turnCos);
        }

        private V3 World(V3 p) => World(p.X, p.Y, p.Z);

        private static int ChunkOf(V3 position)
        {
            int count = CityMap.SIZE / CityMap.CHUNK;
            int column = (int)CityMath.Clamp((position.X + CityMap.SIZE / 2f) / CityMap.CHUNK, 0f, count - 1);
            int row = (int)CityMath.Clamp((position.Z + CityMap.SIZE / 2f) / CityMap.CHUNK, 0f, count - 1);
            return row * count + column;
        }

        private CityDetail detail;
        private V3 anchor;

        /// <summary>
        /// Builds something that is only there from close up, or only from far away.
        /// </summary>
        private void Only(CityDetail when, Action build)
        {
            var oldDetail = detail;
            var oldAnchor = anchor;
            if (detail == CityDetail.Always)
                anchor = origin;
            detail = when;
            build();
            detail = oldDetail;
            anchor = oldAnchor;
        }

        /// <summary>
        /// Builds something small in the world that can't be seen from far away.
        /// </summary>
        private void Small(float x, float z, Action build)
        {
            var oldDetail = detail;
            var oldAnchor = anchor;
            if (detail == CityDetail.Always)
            {
                detail = CityDetail.Near;
                anchor = new V3(x, 0f, z);
            }
            build();
            detail = oldDetail;
            anchor = oldAnchor;
        }

        /// <summary>
        /// What happens with the things that are being built.
        /// </summary>
        private enum Stage
        {
            Both,
            /// <summary>Only what they stop, and their colors</summary>
            Plan,
            /// <summary>Only what can be seen</summary>
            Draw,
        }

        private Stage stage;
        private List<CityMesh> drawn;

        /// <summary>
        /// Builds something that only gets its looks when someone comes close. Until then it only stops people and bullets.
        /// Uses its own random numbers, so that it's the same each time.
        /// </summary>
        private void Inside(Action build)
        {
            int seed = Random.Range(0, int.MaxValue), part = PartOf(anchor);
            V3 spot = origin, from = anchor;
            float yaw = turn;
            var usual = Random;

            Random = new CityRandom(seed);
            stage = Stage.Plan;
            build();
            stage = Stage.Both;
            Random = usual;

            Map.Inside.TryGetValue(part, out var others);
            Map.Inside[part] = () =>
            {
                if (others == null)
                {
                    drawn = new List<CityMesh>();
                    meshes = new Dictionary<long, CityMesh>();
                }
                else
                {
                    others();
                }
                Random = new CityRandom(seed);
                stage = Stage.Draw;
                detail = CityDetail.Close;
                origin = spot;
                anchor = from;
                SetTurn(yaw);
                build();
                return drawn;
            };
        }

        private const int PART_SIZE = 48, PARTS = CityMap.SIZE / PART_SIZE;

        private static int PartOf(V3 spot)
        {
            int column = (int)CityMath.Clamp((spot.X + CityMap.SIZE / 2f) / PART_SIZE, 0f, PARTS - 1);
            int row = (int)CityMath.Clamp((spot.Z + CityMap.SIZE / 2f) / PART_SIZE, 0f, PARTS - 1);
            return row * PARTS + column;
        }

        /// <summary>
        /// Glass that breaks. Its lower edge is at `y`.
        /// </summary>
        private void Glazing(float x, float y, float z, float width, float height)
        {
            if (stage != Stage.Draw)
                Map.Panes.Add(new CityPane { Center = World(x, y + height / 2f, z), Yaw = turn, Width = width, Height = height, Part = PartOf(anchor) });
        }

        private CityMesh MeshFor(int surface, V3 position)
        {
            int material = surface >= PALETTE_OFFSET ? 0 : surface;
            long chunk = ChunkOf(position);
            int changing = 0;
            if (detail != CityDetail.Always)
            {
                // A whole house has to change at once.
                changing = PartOf(anchor);
                chunk = 300 + changing + ((int)detail - 1) * PARTS * PARTS;
            }
            for (long part = 0; ; part++)
            {
                // Meshes can't have more than 65535 vertices.
                long key = (part * 10000 + chunk) * 1000 + material;
                if (!meshes.TryGetValue(key, out var mesh))
                {
                    mesh = new CityMesh { Material = material, Detail = detail, Part = changing };
                    meshes[key] = mesh;
                    if (stage == Stage.Draw)
                        drawn.Add(mesh);
                    else
                        Map.Meshes.Add(mesh);
                }
                if (mesh.Vertices.Count < 60000)
                    return mesh;
            }
        }

        private CityMesh SolidFor(V3 position)
        {
            int chunk = ChunkOf(position);
            if (!solids.TryGetValue(chunk, out var solid))
            {
                solid = new CityMesh();
                solids[chunk] = solid;
                Map.Solids.Add(solid);
            }
            return solid;
        }

        /// <summary>
        /// Do the pictures on this surface have to fit completely?
        /// </summary>
        private bool HasWholeTiles(int surface)
        {
            if (surface >= PALETTE_OFFSET)
                return false;
            var texture = Map.Materials[surface].Texture;
            return Map.Materials[surface].HasWindows || texture == CityTexture.Windows || texture == CityTexture.Haussmann || texture == CityTexture.Shops || texture == CityTexture.Glass;
        }

        /// <summary>
        /// Four corners in the world: bottom left, top left, top right and bottom right, as seen from the front.
        /// </summary>
        private CityMesh Face(int surface, V3 a, V3 b, V3 c, V3 d, bool solid)
        {
            var middle = (a + b + c + d) * 0.25f;
            var normal = V3.Cross(b - a, c - a);
            if (normal.Length < 1e-5f)
                normal = V3.Cross(c - a, d - a);
            if (normal.Length < 1e-5f)
                return null;
            normal = normal.Normalized;
            if (stage == Stage.Plan)
            {
                if (solid)
                    AddSolid(middle, a, b, c, d);
                return null;
            }

            var mesh = MeshFor(surface, middle);
            int first = mesh.Vertices.Count;
            mesh.Vertices.Add(a);
            mesh.Vertices.Add(b);
            mesh.Vertices.Add(c);
            mesh.Vertices.Add(d);
            for (int i = 0; i < 4; i++)
                mesh.Normals.Add(normal);

            if (surface >= PALETTE_OFFSET)
            {
                int cell = surface - PALETTE_OFFSET;
                float u = (cell % CityTextures.PALETTE_CELLS + 0.5f) / CityTextures.PALETTE_CELLS;
                float v = (cell / CityTextures.PALETTE_CELLS + 0.5f) / CityTextures.PALETTE_CELLS;
                for (int i = 0; i < 4; i++)
                {
                    mesh.UV.Add(u);
                    mesh.UV.Add(v);
                }
            }
            else
            {
                var material = Map.Materials[surface];
                float bottom = (d - a).Length, top = (c - b).Length, side = Math.Max((b - a).Length, (c - d).Length);
                float across = Math.Max(bottom, top) / material.Width, up = side / material.Height;
                if (HasWholeTiles(surface))
                {
                    // Half of a picture still has whole windows, except for shops.
                    float parts = material.Texture == CityTexture.Shops ? 1f : material.Texture == CityTexture.Glass ? 4f : 2f;
                    across = Math.Max(1f, (float)Math.Floor(across * parts + 0.5f)) / parts;
                    up = Math.Max(1f, (float)Math.Floor(up * parts + 0.5f)) / parts;
                }
                float widest = Math.Max(bottom, top);
                float insetBottom = (1f - bottom / widest) / 2f * across, insetTop = (1f - top / widest) / 2f * across;
                mesh.UV.Add(insetBottom);
                mesh.UV.Add(0f);
                mesh.UV.Add(insetTop);
                mesh.UV.Add(up);
                mesh.UV.Add(across - insetTop);
                mesh.UV.Add(up);
                mesh.UV.Add(across - insetBottom);
                mesh.UV.Add(0f);
            }
            AddTriangles(mesh.Triangles, first, a, b, c, d);
            if (mesh.Detail == CityDetail.Always && Math.Abs(normal.Y) < 0.3f)
                walls.Add(new Side { Mesh = mesh, First = first, Surface = surface, Size = V3.Cross(c - a, d - b).Length / 2f });

            if (solid && stage != Stage.Draw)
                AddSolid(middle, a, b, c, d);
            return mesh;
        }

        private void AddSolid(V3 middle, V3 a, V3 b, V3 c, V3 d)
        {
            var shape = SolidFor(middle);
            int first = shape.Vertices.Count;
            shape.Vertices.Add(a);
            shape.Vertices.Add(b);
            shape.Vertices.Add(c);
            shape.Vertices.Add(d);
            AddTriangles(shape.Triangles, first, a, b, c, d);
        }

        private void AddBox(CityBox box)
        {
            if (stage != Stage.Draw)
                Map.Boxes.Add(box);
        }

        private static void AddTriangles(List<int> triangles, int first, V3 a, V3 b, V3 c, V3 d)
        {
            // Pointed shapes have two corners at the same place.
            if ((b - c).Length > 1e-4f && (b - a).Length > 1e-4f)
            {
                triangles.Add(first);
                triangles.Add(first + 1);
                triangles.Add(first + 2);
            }
            if ((d - a).Length > 1e-4f && (d - c).Length > 1e-4f)
            {
                triangles.Add(first);
                triangles.Add(first + 2);
                triangles.Add(first + 3);
            }
        }

        /// <summary>
        /// A box that stands on its spot. `top` is the surface of its upper side.
        /// </summary>
        public void Box(float x, float y, float z, float width, float height, float depth, int surface, int top = -1, float yaw = 0f, bool solid = true)
        {
            if (width <= 0f || height <= 0f || depth <= 0f)
                return;
            At(x, y, z, yaw, () =>
            {
                float w = width / 2f, d = depth / 2f;
                Sides(w, d, w, d, 0f, height, surface, false);
                Face(top == -1 ? surface : top, World(-w, height, -d), World(-w, height, d), World(w, height, d), World(w, height, -d), false);
                if (origin.Y - Height(origin.X, origin.Z) > 0.6f)
                    Face(top == -1 ? surface : top, World(-w, 0f, d), World(-w, 0f, -d), World(w, 0f, -d), World(w, 0f, d), false);
                if (solid)
                    AddBox(new CityBox { Center = World(0f, height / 2f, 0f), Size = new V3(width, height, depth), Yaw = turn });
            });
        }

        private void Sides(float w0, float d0, float w1, float d1, float y0, float y1, int surface, bool solid, float shiftX = 0f, float shiftZ = 0f)
        {
            V3 Low(float x, float z) => World(x * w0, y0, z * d0);
            V3 High(float x, float z) => World(x * w1 + shiftX, y1, z * d1 + shiftZ);
            Face(surface, Low(-1, -1), High(-1, -1), High(1, -1), Low(1, -1), solid);
            Face(surface, Low(1, -1), High(1, -1), High(1, 1), Low(1, 1), solid);
            Face(surface, Low(1, 1), High(1, 1), High(-1, 1), Low(-1, 1), solid);
            Face(surface, Low(-1, 1), High(-1, 1), High(-1, -1), Low(-1, -1), solid);
        }

        /// <summary>
        /// A single flat piece: bottom left, top left, top right and bottom right, as seen from its front.
        /// </summary>
        public void Panel(V3 a, V3 b, V3 c, V3 d, int surface) => Face(surface, World(a), World(b), World(c), World(d), false);

        /// <summary>
        /// A box whose top has another size than its bottom, for roofs, pyramids and leaning legs.
        /// </summary>
        public void Taper(float x, float y, float z, float width, float depth, float height, float topWidth, float topDepth, int surface,
            int top = -1, float yaw = 0f, bool solid = true, float shiftX = 0f, float shiftZ = 0f)
        {
            At(x, y, z, yaw, () =>
            {
                float w = topWidth / 2f, d = topDepth / 2f;
                Sides(width / 2f, depth / 2f, w, d, 0f, height, surface, solid, shiftX, shiftZ);
                if (topWidth > 0.01f && topDepth > 0.01f)
                {
                    Face(top == -1 ? surface : top, World(shiftX - w, height, shiftZ - d), World(shiftX - w, height, shiftZ + d),
                        World(shiftX + w, height, shiftZ + d), World(shiftX + w, height, shiftZ - d), solid);
                }
            });
        }

        /// <summary>
        /// A roof with two slopes. Its ridge goes along X.
        /// </summary>
        public void Gable(float x, float y, float z, float width, float depth, float height, int surface, int wall, float yaw = 0f, bool solid = true)
        {
            At(x, y, z, yaw, () =>
            {
                float w = width / 2f, d = depth / 2f;
                Face(surface, World(-w, 0, -d), World(-w, height, 0), World(w, height, 0), World(w, 0, -d), solid);
                Face(surface, World(w, 0, d), World(w, height, 0), World(-w, height, 0), World(-w, 0, d), solid);
                Face(wall, World(w, 0, -d), World(w, height, 0), World(w, height, 0), World(w, 0, d), solid);
                Face(wall, World(-w, 0, d), World(-w, height, 0), World(-w, height, 0), World(-w, 0, -d), solid);
            });
        }

        /// <summary>
        /// A slope that can be walked. It starts at the front and is highest at the back.
        /// </summary>
        public void Ramp(float x, float y, float z, float width, float height, float depth, int surface, float yaw = 0f)
        {
            At(x, y, z, yaw, () =>
            {
                float w = width / 2f, d = depth / 2f;
                Face(surface, World(-w, 0, -d), World(-w, height, d), World(w, height, d), World(w, 0, -d), true);
                Face(surface, World(w, 0, d), World(w, height, d), World(-w, height, d), World(-w, 0, d), true);
                Face(surface, World(w, 0, -d), World(w, 0, -d), World(w, height, d), World(w, 0, d), true);
                Face(surface, World(-w, 0, d), World(-w, height, d), World(-w, 0, -d), World(-w, 0, -d), true);
            });
        }

        /// <summary>
        /// A straight piece between two spots. `width` is level, and `height` goes down from the spots if it `hangs`.
        /// </summary>
        public void Beam(V3 from, V3 to, float width, float height, int surface, bool solid = true, bool hangs = false)
        {
            var a = World(from);
            var b = World(to);
            var forward = (b - a).Normalized;
            var right = new V3(forward.Z, 0f, -forward.X);
            right = right.Length < 0.01f ? new V3(1f, 0f, 0f) : right.Normalized;
            var up = V3.Cross(forward, right);
            if (hangs)
            {
                a -= up * (height / 2f);
                b -= up * (height / 2f);
            }
            var r = right * (width / 2f);
            var u = up * (height / 2f);
            Face(surface, a + r - u, a + r + u, b + r + u, b + r - u, false);
            Face(surface, b - r - u, b - r + u, a - r + u, a - r - u, false);
            Face(surface, a - r + u, b - r + u, b + r + u, a + r + u, false);
            Face(surface, a + r - u, b + r - u, b - r - u, a - r - u, false);
            Face(surface, a - r - u, a - r + u, a + r + u, a + r - u, false);
            Face(surface, b + r - u, b + r + u, b - r + u, b - r - u, false);
            if (solid)
            {
                float flat = (float)Math.Sqrt(forward.X * forward.X + forward.Z * forward.Z);
                AddBox(new CityBox
                {
                    Center = (a + b) * 0.5f,
                    Size = new V3(width, height, (b - a).Length),
                    Yaw = flat < 0.01f ? 0f : Angle(forward.X, forward.Z),
                    Pitch = -Angle(forward.Y, flat),
                });
            }
        }

        /// <summary>
        /// The angle in degrees whose sine and cosine have the ratio of these two.
        /// </summary>
        private static float Angle(float sin, float cos)
        {
            // Finds it by halving, as the system's function isn't the same everywhere.
            float length = (float)Math.Sqrt(sin * sin + cos * cos);
            if (length < 1e-6f)
                return 0f;
            float target = Math.Abs(sin) / length, low = 0f, high = 90f;
            for (int i = 0; i < 24; i++)
            {
                float middle = (low + high) / 2f;
                if (CityMath.Sin(middle) < target)
                    low = middle;
                else
                    high = middle;
            }
            float angle = (low + high) / 2f;
            if (cos < 0f)
                angle = 180f - angle;
            return sin < 0f ? -angle : angle;
        }

        /// <summary>
        /// The direction from one spot to another, clockwise from north in degrees.
        /// </summary>
        public static float Direction(float fromX, float fromZ, float toX, float toZ) => Angle(toX - fromX, toZ - fromZ);

        /// <summary>
        /// A round shape made of rings. `profile` has the radius and height of each ring, from the bottom to the top.
        /// </summary>
        public void Round(float x, float y, float z, int sides, int surface, bool solid, params float[] profile)
        {
            At(x, y, z, 0f, () =>
            {
                for (int ring = 0; ring + 3 < profile.Length; ring += 2)
                {
                    float r0 = profile[ring], y0 = profile[ring + 1], r1 = profile[ring + 2], y1 = profile[ring + 3];
                    for (int i = 0; i < sides; i++)
                    {
                        float from = 360f * (i + 0.5f) / sides, to = 360f * (i + 1.5f) / sides;
                        V3 P(float angle, float r, float h) => World(CityMath.Cos(angle) * r, h, CityMath.Sin(angle) * r);
                        Face(surface, P(from, r0, y0), P(from, r1, y1), P(to, r1, y1), P(to, r0, y0), solid);
                    }
                }
                Lid(profile[profile.Length - 2], profile[profile.Length - 1], sides, surface, solid);
            });
        }

        private void Lid(float radius, float height, int sides, int surface, bool solid)
        {
            if (radius < 0.05f)
                return;
            for (int i = 0; i < sides; i++)
            {
                float from = 360f * (i + 0.5f) / sides, to = 360f * (i + 1.5f) / sides;
                Face(surface, World(0f, height, 0f), World(0f, height, 0f),
                    World(CityMath.Cos(to) * radius, height, CityMath.Sin(to) * radius),
                    World(CityMath.Cos(from) * radius, height, CityMath.Sin(from) * radius), solid);
            }
        }

        public void Cylinder(float x, float y, float z, float radius, float height, int surface, int sides = 10, bool solid = true)
        {
            Round(x, y, z, sides, surface, solid, radius, 0f, radius, height);
        }

        /// <summary>
        /// The upper half of a ball. With a larger `height` it's pointed.
        /// </summary>
        public void Dome(float x, float y, float z, float radius, float height, int surface, int sides = 14, bool solid = true)
        {
            var profile = new float[12];
            for (int i = 0; i < 6; i++)
            {
                profile[i * 2] = radius * CityMath.Cos(i * 18f);
                profile[i * 2 + 1] = height * CityMath.Sin(i * 18f);
            }
            profile[10] = 0f;
            Round(x, y, z, sides, surface, solid, profile);
        }

        /// <summary>
        /// Half of a ring that stands upright, for bridges and gates.
        /// </summary>
        public void Arch(float x, float y, float z, float radius, float rise, float thickness, float depth, int surface, float yaw = 0f, int parts = 10, bool solid = true)
        {
            At(x, y, z, yaw, () =>
            {
                for (int i = 0; i < parts; i++)
                {
                    float from = 180f * i / parts, to = 180f * (i + 1) / parts;
                    Beam(new V3(CityMath.Cos(from) * radius, CityMath.Sin(from) * rise, 0f),
                        new V3(CityMath.Cos(to) * radius, CityMath.Sin(to) * rise, 0f), depth, thickness, surface, solid);
                }
            });
        }

        #endregion
    }
}

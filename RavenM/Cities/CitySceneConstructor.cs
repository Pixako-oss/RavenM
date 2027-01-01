using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HarmonyLib;
using MapEditor;
using RavenM.Vehicles;
using UnityEngine;
using Object = UnityEngine.Object;

namespace RavenM.Cities
{
    /// <summary>
    /// Turns a `CityMap` into objects of the game. Takes the place of a file from the map editor, and uses its scene.
    /// </summary>
    public class CitySceneConstructor : ISceneConstructor
    {
        // What the game's own maps have on their ground and houses.
        private const int GROUND_LAYER = 0;

        private static readonly List<SpawnPoint> points = new List<SpawnPoint>();
        private static readonly Dictionary<SpawnPoint, List<VehicleSpawner>> vehicles = new Dictionary<SpawnPoint, List<VehicleSpawner>>();
        private static readonly Dictionary<SpawnPoint, List<TurretSpawner>> turrets = new Dictionary<SpawnPoint, List<TurretSpawner>>();
        /// <summary>Those that bring a vehicle of the mod</summary>
        private static readonly Dictionary<VehicleSpawner, string> models = new Dictionary<VehicleSpawner, string>();

        private readonly Func<CityMap> build;
        private CityMap map;
        private byte[][] pictures;
        private CitySceneRooms.Prepared[] meshes;

        private MapEditorGameAssistant assistant;
        private Transform root;
        /// <summary>Everything that can be seen but not touched</summary>
        private Transform look;
        private float water;
        private Shader shader;

        public CitySceneConstructor(Func<CityMap> build)
        {
            this.build = build;
        }

        #region For the patches

        private static bool IsCityLoaded => points.Count > 0 && points[0] != null;

        private static string loadedId;
        private static int loadedSize;
        /// <summary>The id of the city that is played, or null on other maps</summary>
        public static string LoadedMap => IsCityLoaded ? loadedId : null;

        /// <summary>
        /// Puts the points in the order of the map. Does nothing on other maps.
        /// </summary>
        public static SpawnPoint[] Sort(SpawnPoint[] found)
        {
            if (!IsCityLoaded || found == null)
                return found;
            return found.OrderBy(x => points.Contains(x) ? points.IndexOf(x) : int.MaxValue).ToArray();
        }

        /// <returns>false if this isn't a point of a city</returns>
        public static bool GiveSpawners(SpawnPoint point)
        {
            if (!IsCityLoaded || !points.Contains(point))
                return false;

            UseModels();
            foreach (var spawner in vehicles[point])
            {
                spawner.spawnPoint = point;
                point.vehicleSpawners.Add(spawner);
                point.hasAircraft |= spawner.VehiclePrefabIsAircraft();
                point.hasWatercraft |= spawner.VehiclePrefabIsWatercraft();
            }
            foreach (var spawner in turrets[point])
            {
                spawner.spawnPoint = point;
                point.turretSpawners.Add(spawner);
            }
            return true;
        }

        /// <summary>
        /// The vehicles of the mod are made when the battle starts, which may be later than the map. Until then it's one of the game.
        /// </summary>
        private static void UseModels()
        {
            foreach (var pair in models)
            {
                if (pair.Key != null && pair.Key.prefab == null)
                    pair.Key.prefab = Vehicles.Vehicles.Find(pair.Value)?.Prefab;
            }
        }

        #endregion

        public void StartSceneConstruction()
        {
            assistant = Object.FindObjectOfType<MapEditorGameAssistant>();
            assistant.lateAwake.gameObject.SetActive(false);
            points.Clear();
            vehicles.Clear();
            turrets.Clear();
            models.Clear();
        }

        public IEnumerable<SceneConstructionProgress> ConstructSceneAsync()
        {
            using var steps = ConstructSteps().GetEnumerator();
            while (true)
            {
                try
                {
                    if (!steps.MoveNext())
                        yield break;
                }
                catch (Exception exception)
                {
                    Plugin.logger.LogError($"Could not build the map: {exception}");
                    UI.MapLoadingScreen.Fail();
                    break;
                }
                yield return steps.Current;
            }
            // The rest of the game can't do anything with half a map. The loading screen has a way back to the menu.
            while (true)
                yield return new SceneConstructionProgress("The map could not be built", 0f);
        }

        // Done by several threads, so these only count up.
        private int drawn, prepared;

        private void Build()
        {
            map = build();

            pictures = new byte[map.Materials.Count][];
            Parallel.For(0, pictures.Length, i =>
            {
                pictures[i] = CityTextures.Draw(map, map.Materials[i]);
                Interlocked.Increment(ref drawn);
            });

            meshes = new CitySceneRooms.Prepared[map.Meshes.Count];
            Parallel.For(0, meshes.Length, i =>
            {
                meshes[i] = CitySceneRooms.Prepare(map.Meshes[i]);
                // The map stays for the rooms, but this part of it doesn't have to.
                map.Meshes[i].Clear();
                Interlocked.Increment(ref prepared);
            });
        }

        private IEnumerable<SceneConstructionProgress> ConstructSteps()
        {
            var work = Task.Run((Action)Build);
            float start = Time.realtimeSinceStartup;
            while (!work.IsCompleted)
            {
                if (meshes != null)
                    yield return new SceneConstructionProgress("Preparing the buildings", 0.15f + 0.05f * prepared / meshes.Length);
                else if (pictures != null)
                    yield return new SceneConstructionProgress("Drawing the surfaces", 0.1f + 0.05f * drawn / pictures.Length);
                else // Nobody knows how far this is.
                    yield return new SceneConstructionProgress("Planning the map", 0.1f * (1f - Mathf.Exp((start - Time.realtimeSinceStartup) / 3f)));
            }
            if (work.IsFaulted)
                throw work.Exception;
            // Has to be the same for everyone in the lobby.
            Plugin.logger.LogInfo($"Built {map.Name}: {map.Meshes.Count} meshes, {map.Boxes.Count} boxes, checksum {map.Checksum():X8}");

            foreach (string status in Steps(Ground(), "Leveling the ground"))
                yield return new SceneConstructionProgress(status, 0.2f);
            foreach (string status in Steps(Houses(), "Raising the buildings"))
                yield return new SceneConstructionProgress(status, 0.2f + 0.17f * built);

            yield return new SceneConstructionProgress("Placing flags", 0.38f);
            Points();
            Spawners();
            Cameras();

            yield return new SceneConstructionProgress("Finding paths for bots", 0.4f);
            PathfindingBoxes();
            Physics.SyncTransforms();
            foreach (var progress in PathfindingManager.instance.FindAndScanAsync())
                yield return new SceneConstructionProgress("Finding paths for bots", 0.4f + 0.55f * progress.progress);
            yield return new SceneConstructionProgress("Done", 1f);
        }

        private static IEnumerable<string> Steps(IEnumerator work, string status)
        {
            while (work.MoveNext())
                yield return status;
        }

        public void EndSceneConstruction()
        {
            look.gameObject.SetActive(true);
            root.gameObject.AddComponent<CitySceneView>();
            Sky();
            UseModels();
            assistant.lateAwake.gameObject.SetActive(true);
            PostProcessingManager.FindAndApplyLevelColorGrading(GameManager.GameParameters().nightMode);
        }

        private static Color ToColor(int color)
        {
            return new Color(((color >> 16) & 255) / 255f, ((color >> 8) & 255) / 255f, (color & 255) / 255f);
        }

        private static Vector3 ToVector(V3 v) => new Vector3(v.X, v.Y, v.Z);

        #region Ground

        private IEnumerator Ground()
        {
            var container = assistant.biomeContainer;
            // The paths are found before the rest of the scene wakes up, and need the ground and the water.
            if (!container.gameObject.activeInHierarchy)
            {
                container.transform.SetParent(null, true);
                container.gameObject.SetActive(true);
            }

            var biomes = AssetTable.GetAllBiomes().Where(x => x.biome != null).ToList();
            var biome = biomes.FirstOrDefault(x => x.biome.allowNewMaps);
            if (biome.biome == null)
                biome = biomes.First();
            container.Populate(biome, new BiomeTerrainSettings(map.Size, map.HeightPoints - 1, CityMap.GROUND_POINTS, false));
            if (container.GetBackdrop() != null)
                container.GetBackdrop().SetActive(false);

            // The water already knows its height, so the map goes to the water.
            water = container.GetWaterLevel().transform.position.y;
            root = new GameObject("City").transform;
            root.position = new Vector3(0f, water, 0f);
            // The paths of boats would go around these too, which takes long. The boxes are enough.
            look = Create("Look", root).transform;
            look.gameObject.SetActive(false);
            yield return null;

            var terrain = container.GetTerrain();
            var data = terrain.terrainData;
            const float RANGE = CityMap.HIGHEST - CityMap.LOWEST;
            data.size = new Vector3(map.Size, RANGE, map.Size);
            var heights = new float[map.HeightPoints, map.HeightPoints];
            for (int row = 0; row < map.HeightPoints; row++)
            {
                for (int column = 0; column < map.HeightPoints; column++)
                    heights[row, column] = (map.Heights[row, column] - CityMap.LOWEST) / RANGE;
            }
            data.SetHeights(0, 0, heights);
            terrain.transform.position = new Vector3(-map.Size / 2f, water + CityMap.LOWEST, -map.Size / 2f);
            terrain.gameObject.layer = GROUND_LAYER;
            yield return null;

            data.terrainLayers = map.GroundMaterials.Select(x => new TerrainLayer
            {
                diffuseTexture = Picture(x),
                tileSize = new Vector2(map.Materials[x].Width, map.Materials[x].Height),
                specular = Color.black,
                metallic = 0f,
                smoothness = 0f,
            }).ToArray();

            const int PART = 256;
            for (int south = 0; south < CityMap.GROUND_POINTS; south += PART)
            {
                var part = new float[PART, CityMap.GROUND_POINTS, map.GroundMaterials.Count];
                for (int row = 0; row < PART; row++)
                {
                    for (int column = 0; column < CityMap.GROUND_POINTS; column++)
                        part[row, column, map.Ground[south + row, column]] = 1f;
                }
                data.SetAlphamaps(0, south, part);
                yield return null;
            }

            terrain.basemapDistance = 600f;
            // The streets lie on it, so it has to keep its shape.
            terrain.heightmapPixelError = 2f;
            FixBundleShaders.ApplyTerrainFallbackMaterial(terrain);
            terrain.Flush();
        }

        #endregion

        #region Houses

        private readonly Dictionary<int, Texture2D> textures = new Dictionary<int, Texture2D>();

        private Texture2D Picture(int material)
        {
            if (textures.TryGetValue(material, out var texture))
                return texture;
            bool isPalette = map.Materials[material].Texture == CityTexture.Palette;
            int size = CityTextures.SizeOf(map.Materials[material]);
            var bytes = pictures[material];
            // Smaller versions of the palette would mix its colors.
            texture = new Texture2D(size, size, TextureFormat.RGBA32, !isPalette)
            {
                name = $"{map.Name} {map.Materials[material].Texture} {material}",
                wrapMode = TextureWrapMode.Repeat,
                filterMode = isPalette ? FilterMode.Point : FilterMode.Trilinear,
                anisoLevel = isPalette ? 0 : 4,
            };
            texture.SetPixelData(bytes, 0);
            texture.Apply(!isPalette, true);
            textures[material] = texture;
            return texture;
        }

        private Material CreateMaterial(int index)
        {
            if (shader == null)
            {
                shader = Shader.Find("Standard");
                if (shader == null)
                {
                    shader = AssetTable.GetAllMaterials().Select(x => x.material).Where(x => x != null && x.shader != null)
                        .Select(x => x.shader).First(x => x.name.StartsWith("Standard") || x.name.Contains("Diffuse"));
                }
            }
            var material = new Material(shader)
            {
                name = $"{map.Name} {map.Materials[index].Texture} {index}",
                mainTexture = Picture(index),
                color = Color.white,
            };
            if (material.HasProperty("_Glossiness"))
                material.SetFloat("_Glossiness", map.Materials[index].Gloss);
            if (material.HasProperty("_Metallic"))
                material.SetFloat("_Metallic", 0f);
            if (map.Materials[index].Gloss < 0.3f)
            {
                // Streets and walls must not mirror the sky.
                material.SetFloat("_SpecularHighlights", 0f);
                material.SetFloat("_GlossyReflections", 0f);
                material.EnableKeyword("_SPECULARHIGHLIGHTS_OFF");
                material.EnableKeyword("_GLOSSYREFLECTIONS_OFF");
            }
            return material;
        }

        /// <summary>How much of `Houses` is done</summary>
        private float built;

        private IEnumerator Houses()
        {
            // Long enough to get a lot done, and short enough to keep the loading screen moving.
            const float TURN = 0.04f;
            float turnStart = Time.realtimeSinceStartup;
            bool IsTurnOver()
            {
                if (Time.realtimeSinceStartup - turnStart < TURN)
                    return false;
                turnStart = Time.realtimeSinceStartup;
                return true;
            }

            var materials = new Material[map.Materials.Count];
            Material MaterialOf(int index) => materials[index] != null ? materials[index] : materials[index] = CreateMaterial(index);
            var rooms = look.gameObject.AddComponent<CitySceneRooms>();
            rooms.Setup(MaterialOf);
            var changing = new Dictionary<int, List<Renderer>[]>();
            for (int i = 0; i < map.Meshes.Count; i++)
            {
                var source = map.Meshes[i];
                var mesh = meshes[i].Create();
                meshes[i] = null;

                var part = Create("Houses", look);
                part.AddComponent<MeshFilter>().sharedMesh = mesh;
                var renderer = part.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = MaterialOf(source.Material);
                // The game never reads these again, so they don't have to stay in the memory.
                mesh.UploadMeshData(true);
                if (source.Detail != CityDetail.Always)
                {
                    if (!changing.TryGetValue(source.Part, out var parts))
                    {
                        parts = Enumerable.Range(0, 5).Select(x => new List<Renderer>()).ToArray();
                        changing[source.Part] = parts;
                    }
                    parts[(int)source.Detail].Add(renderer);
                    if (source.Detail == CityDetail.Close || source.Detail == CityDetail.Hollow)
                        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                }
                if (IsTurnOver())
                {
                    built = 0.6f * i / map.Meshes.Count;
                    yield return null;
                }
            }

            if (map.Panes.Count > 0)
            {
                foreach (var glass in CityGlass.Create(map, look, water))
                {
                    if (changing.TryGetValue(glass.Key, out var parts))
                        parts[(int)CityDetail.Near].Add(glass.Value);
                }
            }
            foreach (var parts in changing)
            {
                map.Inside.TryGetValue(parts.Key, out var inside);
                AddDetails(parts.Value, rooms, inside);
            }
            // The rooms need some that nothing else has, and the pictures aren't kept.
            for (int i = 0; i < map.Materials.Count; i++)
                MaterialOf(i);
            built = 0.6f;
            yield return null;

            foreach (var solid in map.Solids)
                Create("Solid", root).AddComponent<MeshCollider>().sharedMesh = CreateMesh(solid);
            yield return null;

            // Boxes with the same turn share an object.
            var holders = new Dictionary<Vector2Int, GameObject>();
            for (int i = 0; i < map.Boxes.Count; i++)
            {
                var box = map.Boxes[i];
                var turn = new Vector2Int(Mathf.RoundToInt(box.Yaw * 1000f), Mathf.RoundToInt(box.Pitch * 1000f));
                if (!holders.TryGetValue(turn, out var holder))
                {
                    holder = Create("Boxes", root);
                    holder.transform.localRotation = Quaternion.Euler(box.Pitch, box.Yaw, 0f);
                    holders[turn] = holder;
                }
                var collider = holder.AddComponent<BoxCollider>();
                collider.center = Quaternion.Inverse(holder.transform.localRotation) * ToVector(box.Center);
                collider.size = ToVector(box.Size);
                if (IsTurnOver())
                {
                    built = 0.6f + 0.4f * i / map.Boxes.Count;
                    yield return null;
                }
            }
        }

        public const float CLOSE = 75f;

        /// <summary>
        /// Shows small things only from close up, and houses with rooms only where someone could see into them.
        /// </summary>
        private void AddDetails(List<Renderer>[] parts, CitySceneRooms rooms, Func<List<CityMesh>> inside)
        {
            const float NEAR = 170f;
            var all = parts.SelectMany(x => x).ToList();
            var bounds = BoundsOf(all[0]);
            foreach (var renderer in all)
                bounds.Encapsulate(BoundsOf(renderer));

            var holder = Create("Details", look);
            holder.transform.localPosition = bounds.center;
            foreach (var renderer in all)
                renderer.transform.SetParent(holder.transform, true);

            var group = holder.AddComponent<LODGroup>();
            var near = parts[(int)CityDetail.Near];
            var hollow = parts[(int)CityDetail.Hollow];
            // The sun would shine in through the windows and out again on the other side of a house, and leave bright spots in its
            // shadow. The plain insides stop it, and stay for that when the real rooms replace them.
            near = near.Concat(hollow.Select(ShadowOf)).ToList();
            // How much of the screen's height a sphere of this size takes up from there, with a normal view of 60 degrees
            float size = Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z);
            float At(float distance) => Mathf.Min(0.95f, size / (2f * (distance + size / 2f) * Mathf.Tan(30f * Mathf.Deg2Rad)));
            group.SetLODs(new[]
            {
                new LOD(At(CLOSE), near.Concat(parts[(int)CityDetail.Close]).Concat(hollow).ToArray()),
                new LOD(At(NEAR), near.Concat(hollow).ToArray()),
                new LOD(0.0005f, parts[(int)CityDetail.Far].ToArray()),
            });
            group.localReferencePoint = Vector3.zero;
            group.size = size;
            group.fadeMode = LODFadeMode.None;
            if (inside != null)
                rooms.Add(inside, group, bounds, hollow);

            Renderer ShadowOf(Renderer renderer)
            {
                var shadow = Create("Shadow", renderer.transform);
                shadow.AddComponent<MeshFilter>().sharedMesh = renderer.GetComponent<MeshFilter>().sharedMesh;
                var copy = shadow.AddComponent<MeshRenderer>();
                copy.sharedMaterial = renderer.sharedMaterial;
                copy.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
                return copy;
            }

            // Renderers don't know their bounds while they are switched off.
            Bounds BoundsOf(Renderer renderer) => renderer.GetComponent<MeshFilter>().sharedMesh.bounds;
        }

        private static Mesh CreateMesh(CityMesh source)
        {
            var mesh = new Mesh();
            if (source.Vertices.Count > 65000)
                mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.SetVertices(source.Vertices.Select(ToVector).ToList());
            mesh.SetTriangles(source.Triangles, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        private static GameObject Create(string name, Transform parent)
        {
            var created = new GameObject(name) { layer = GROUND_LAYER };
            created.transform.SetParent(parent, false);
            return created;
        }

        #endregion

        #region Battle

        private Vector3 InGame(V3 position) => ToVector(position) + Vector3.up * water;

        private void Points()
        {
            var parent = assistant.lateAwake.transform;
            foreach (var source in map.Points)
            {
                var point = Object.Instantiate(assistant.capturePointPrefab, parent).GetComponent<CapturePoint>();
                // Destroying takes a while, so the point must not know them any more.
                if (point.spawnpointContainer != null)
                    Object.Destroy(point.spawnpointContainer.gameObject);
                if (point.contestedSpawnpointContainer != null)
                    Object.Destroy(point.contestedSpawnpointContainer.gameObject);
                point.contestedSpawnpointContainer = null;

                point.name = source.Name;
                point.shortName = source.Name;
                point.transform.SetPositionAndRotation(InGame(source.Position), Quaternion.identity);
                point.defaultOwner = (SpawnPoint.Team)source.Owner;
                point.protectRange = source.ProtectRange;
                point.captureRange = source.CaptureRange;
                point.captureFloor = Math.Max(6f, source.Position.Y + 4f);
                point.captureCeiling = 20f;
                point.captureRate = 1f;

                var container = Create("Spawn Container", point.transform).transform;
                foreach (var position in source.Spawns)
                {
                    var spawn = Create("Spawn", container).transform;
                    spawn.position = InGame(position);
                    spawn.rotation = Quaternion.LookRotation(new Vector3(-position.X, 0f, -position.Z) + Vector3.forward * 0.01f);
                }
                point.spawnpointContainer = container;

                points.Add(point);
                loadedId = map.Id;
                vehicles[point] = new List<VehicleSpawner>();
                turrets[point] = new List<TurretSpawner>();
                RelevantPoint(source.Position, PathfindingRelevantPoint.Type.Ground);
            }

            foreach (var source in map.Jetties)
            {
                int closest = map.ClosestPoint(source.End);
                // Everywhere else there is a beach.
                if (!map.Points[closest].IsAtSea)
                    continue;
                var jetty = Create("Jetty", root).AddComponent<Jetty>();
                jetty.transform.SetPositionAndRotation(InGame(source.End), Quaternion.Euler(0f, source.Yaw, 0f));
                jetty.point = points[closest];
            }

            var links = new Dictionary<Vector2Int, SpawnPointNeighborManager.SpawnPointNeighbor>();
            for (int i = 0; i < map.Points.Count; i++)
            {
                foreach (int other in map.Points[i].Links)
                    Link(i, other).landConnection = true;
                foreach (int other in map.Points[i].WaterLinks)
                    Link(i, other).waterConnection = true;
            }
            assistant.neighbourManager.neighbors = links.Values.ToArray();

            SpawnPointNeighborManager.SpawnPointNeighbor Link(int a, int b)
            {
                var key = new Vector2Int(Math.Min(a, b), Math.Max(a, b));
                if (!links.TryGetValue(key, out var link))
                {
                    link = new SpawnPointNeighborManager.SpawnPointNeighbor
                    {
                        a = points[key.x],
                        b = points[key.y],
                        landConnection = false,
                        waterConnection = false,
                        oneWay = false,
                    };
                    links[key] = link;
                }
                return link;
            }
        }

        private void RelevantPoint(V3 position, PathfindingRelevantPoint.Type type)
        {
            var point = Create("Relevant Point", root);
            point.transform.position = InGame(position);
            point.AddComponent<PathfindingRelevantPoint>().type = type;
        }

        private SpawnPoint Closest(V3 position)
        {
            return points[map.ClosestPoint(position)];
        }

        private void Spawners()
        {
            var parent = assistant.lateAwake.transform;
            foreach (var source in map.Vehicles)
            {
                var spawner = Object.Instantiate(assistant.vehicleSpawnerPrefab, parent).GetComponent<VehicleSpawner>();
                spawner.transform.SetPositionAndRotation(InGame(source.Position), Quaternion.Euler(0f, source.Yaw, 0f));
                spawner.typeToSpawn = source.Model == null ? (VehicleSpawner.VehicleSpawnType)source.Type
                    : CityVehicle.IsShip(source.Type) ? VehicleSpawner.VehicleSpawnType.AttackBoat : VehicleSpawner.VehicleSpawnType.Tank;
                if (source.Model != null)
                    models[spawner] = source.Model;
                spawner.respawnType = VehicleSpawner.RespawnType.AfterDestroyed;
                spawner.spawnTime = source.RespawnTime;
                vehicles[Closest(source.Position)].Add(spawner);
                if (CityVehicle.IsBoat(source.Type))
                    RelevantPoint(new V3(source.Position.X, 0f, source.Position.Z), PathfindingRelevantPoint.Type.Water);
            }

            foreach (var source in map.Turrets)
            {
                var spawner = Object.Instantiate(assistant.turretSpawnerPrefab, parent).GetComponent<TurretSpawner>();
                spawner.transform.SetPositionAndRotation(InGame(source.Position), Quaternion.Euler(0f, source.Yaw, 0f));
                spawner.typeToSpawn = (TurretSpawner.TurretSpawnType)source.Type;
                turrets[Closest(source.Position)].Add(spawner);
            }
        }

        /// <summary>
        /// Makes something flat at least as wide as the map. The game's water may end before that on the largest ones.
        /// </summary>
        private static void Cover(GameObject surface, float width)
        {
            var renderers = surface.GetComponentsInChildren<Renderer>(true);
            if (renderers.Length == 0)
                return;
            var bounds = renderers[0].bounds;
            foreach (var renderer in renderers)
                bounds.Encapsulate(renderer.bounds);
            float least = Mathf.Min(bounds.size.x, bounds.size.z);
            if (least < 1f || least >= width)
                return;
            Plugin.logger.LogInfo($"{surface.name} is {least:0} m wide and has to be {width:0} m");
            surface.transform.localScale *= width / least;
        }

        /// <summary>
        /// The water that the paths of boats are on is an object of the game with a fixed size.
        /// </summary>
        public static void CoverWater(List<GameObject> surfaces)
        {
            if (IsCityLoaded && surfaces != null && surfaces.Count > 0 && surfaces[0] != null)
                Cover(surfaces[0], loadedSize + 20f);
        }

        private void PathfindingBoxes()
        {
            WaterLevelObject().layer = LayerMask.NameToLayer("Water");
            loadedSize = map.Size;
            Cover(WaterLevelObject(), map.Size);

            const float HEIGHT = CityMap.HIGHEST - CityMap.LOWEST + 20f;
            float width = map.Size + 20f;
            var middle = new Vector3(0f, water + (CityMap.HIGHEST + CityMap.LOWEST) / 2f, 0f);
            if (map.Areas.Count == 0)
                Land(middle, width, width);
            // Looking for paths on the bottom of the sea would take very long.
            foreach (var area in map.Areas)
                Land(middle + new Vector3(area.Center.X, 0f, area.Center.Z), area.Size.X, area.Size.Z);
            if (map.HasBoats)
                Box(PathfindingBox.Type.Boat, new Vector3(0f, water, 0f), new Vector3(width, 5f, width), Mathf.Max(1f, map.Size / 2048f), map.BoatRadius, 0.01f, 1f);

            var manager = PathfindingManager.instance;
            if (manager.waterRecastMeshPrefab == null)
            {
                var prefab = GameManager.instance.pathfindingPrefab;
                if (prefab != null)
                    manager.waterRecastMeshPrefab = prefab.GetComponentInChildren<PathfindingManager>(true)?.waterRecastMeshPrefab;
            }

            void Land(Vector3 position, float wide, float length)
            {
                var size = new Vector3(wide, HEIGHT, length);
                Box(PathfindingBox.Type.Infantry, position, size, 0.4f, 0.4f, 0.55f, 45f);
                Box(PathfindingBox.Type.Car, position, size, 0.75f, 1.9f, 0.6f, 32f);
            }

            void Box(PathfindingBox.Type type, Vector3 position, Vector3 size, float cell, float radius, float climb, float slope)
            {
                var box = new GameObject($"{map.Name} {type}").AddComponent<PathfindingBox>();
                box.transform.position = position;
                box.transform.localScale = size;
                box.type = type;
                box.tiled = true;
                box.cellSize = cell;
                box.characterRadius = radius;
                box.climbHeight = climb;
                box.maxSlope = slope;
                box.blockers = new PathfindingBox[0];
            }
        }

        private GameObject WaterLevelObject() => assistant.biomeContainer.GetWaterLevel().gameObject;

        #endregion

        #region Look

        private void Cameras()
        {
            var minimap = assistant.minimapCamera;
            var camera = minimap.GetComponentInChildren<Camera>(true);
            // The view of large maps would be too wide from there.
            float above = Math.Max(399f, map.Radius * 1.14f);
            minimap.transform.position = new Vector3(0f, water + above, 0f);
            camera.transform.position = minimap.transform.position;
            camera.farClipPlane = above + 20f;
            camera.nearClipPlane = above - CityMap.HIGHEST;
            camera.fieldOfView = 2f * Mathf.Atan(map.Radius / above) * Mathf.Rad2Deg;

            var scenery = assistant.sceneryCamera.transform;
            scenery.position = InGame(map.Eye);
            scenery.LookAt(InGame(map.Target));
        }

        private void Sky()
        {
            var time = assistant.timeOfDay;
            var sky = map.Sky;
            var sun = time.GetSunlight();
            sun.color = ToColor(sky.Sun);
            sun.transform.eulerAngles = new Vector3(sky.SunPitch, sky.SunYaw, 0f);

            time.InstantiateSkyboxes();
            var day = time.editorDayAtmosphere;
            day.sky = ToColor(sky.Sky);
            day.equator = ToColor(sky.Equator);
            day.ground = ToColor(sky.Ground);
            day.fog = ToColor(sky.Fog);
            day.fogDensity = sky.FogDensity;
            var skybox = day.skyboxMaterial;
            if (skybox != null && skybox.HasProperty("_SkyTint"))
                skybox.SetColor("_SkyTint", ToColor(sky.Tint));
            if (skybox != null && skybox.HasProperty("_AtmosphereThickness"))
                skybox.SetFloat("_AtmosphereThickness", sky.Thickness);

            assistant.colorGrading.preset = (LevelColorGrading.Preset)sky.Grading;
        }

        #endregion
    }
}

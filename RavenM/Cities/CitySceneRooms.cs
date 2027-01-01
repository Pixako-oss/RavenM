using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

namespace RavenM.Cities
{
    /// <summary>
    /// Builds the looks of the rooms in the houses around the player, and removes them again. A city has thousands of rooms,
    /// which would take too much memory otherwise. Their walls and floors always stop people and bullets.
    /// </summary>
    public class CitySceneRooms : MonoBehaviour
    {
        /// <summary>The rooms have to be there before they can be seen, which is at `CitySceneConstructor.CLOSE`.</summary>
        private const float LOAD = CitySceneConstructor.CLOSE + 40f, UNLOAD = LOAD + 45f;
        private const float INTERVAL = 0.2f;

        private class Part
        {
            public Func<List<CityMesh>> Build;
            public LODGroup Group;
            public LOD[] Empty;
            public Bounds Bounds;
            /// <summary>What is replaced by the rooms</summary>
            public List<Renderer> Hollow;
            public List<GameObject> Rooms;
        }

        /// <summary>
        /// A mesh that only has to be handed over, as that can't be done on another thread.
        /// </summary>
        internal class Prepared
        {
            public int Material;
            public Vector3[] Vertices, Normals;
            public Vector2[] UV;
            public int[] Triangles;

            public Mesh Create()
            {
                var mesh = new Mesh();
                if (Vertices.Length > 65000)
                    mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
                mesh.vertices = Vertices;
                mesh.normals = Normals;
                mesh.uv = UV;
                mesh.triangles = Triangles;
                return mesh;
            }
        }

        private readonly List<Part> parts = new List<Part>();
        private Func<int, Material> material;
        private bool isWorking;
        private float next;

        public void Setup(Func<int, Material> materials) => material = materials;

        public void Add(Func<List<CityMesh>> build, LODGroup group, Bounds bounds, List<Renderer> hollow)
        {
            parts.Add(new Part { Build = build, Group = group, Empty = group.GetLODs(), Bounds = bounds, Hollow = hollow });
        }

        private void Update()
        {
            if (isWorking || Time.unscaledTime < next)
                return;
            next = Time.unscaledTime + INTERVAL;
            var camera = Camera.main;
            if (camera == null)
                return;
            var spot = transform.InverseTransformPoint(camera.transform.position);

            Part closest = null;
            float distance = LOAD * LOAD;
            foreach (var part in parts)
            {
                float away = part.Bounds.SqrDistance(spot);
                if (part.Rooms != null && away > UNLOAD * UNLOAD)
                    Remove(part);
                if (part.Rooms == null && away < distance)
                {
                    distance = away;
                    closest = part;
                }
            }
            if (closest != null)
                StartCoroutine(Load(closest));
        }

        private IEnumerator Load(Part part)
        {
            // Only one at a time, because all of them use the same builder.
            isWorking = true;
            part.Rooms = new List<GameObject>();
            var work = Task.Run(() => part.Build().Select(Prepare).ToList());
            while (!work.IsCompleted)
                yield return null;
            if (work.IsFaulted)
            {
                Plugin.logger.LogError($"Could not build the rooms: {work.Exception}");
                isWorking = false;
                yield break;
            }

            var renderers = new List<Renderer>();
            foreach (var source in work.Result)
            {
                var mesh = source.Create();
                mesh.UploadMeshData(true);

                var room = new GameObject("Rooms");
                room.transform.SetParent(transform, false);
                room.AddComponent<MeshFilter>().sharedMesh = mesh;
                var renderer = room.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = material(source.Material);
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                // They appear together at the end.
                renderer.enabled = false;
                renderers.Add(renderer);
                part.Rooms.Add(room);
                yield return null;
            }
            foreach (var renderer in renderers)
                renderer.enabled = true;
            var levels = part.Empty.ToArray();
            levels[0].renderers = levels[0].renderers.Except(part.Hollow).Concat(renderers).ToArray();
            part.Group.SetLODs(levels);
            isWorking = false;
        }

        internal static Prepared Prepare(CityMesh source)
        {
            var uv = new Vector2[source.Vertices.Count];
            for (int i = 0; i < uv.Length; i++)
                uv[i] = new Vector2(source.UV[i * 2], source.UV[i * 2 + 1]);
            return new Prepared
            {
                Material = source.Material,
                Vertices = source.Vertices.Select(x => new Vector3(x.X, x.Y, x.Z)).ToArray(),
                Normals = source.Normals.Select(x => new Vector3(x.X, x.Y, x.Z)).ToArray(),
                UV = uv,
                Triangles = source.Triangles.ToArray(),
            };
        }

        private static void Remove(Part part)
        {
            part.Group.SetLODs(part.Empty);
            foreach (var room in part.Rooms)
            {
                Destroy(room.GetComponent<MeshFilter>().sharedMesh);
                Destroy(room);
            }
            part.Rooms = null;
        }

        private void OnDestroy()
        {
            foreach (var part in parts.Where(x => x.Rooms != null))
            {
                foreach (var room in part.Rooms.Where(x => x != null))
                    Destroy(room.GetComponent<MeshFilter>().sharedMesh);
            }
        }
    }
}

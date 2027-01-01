using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using HarmonyLib;
using Steamworks;
using UnityEngine;
using Random = UnityEngine.Random;

namespace RavenM.Cities
{
    /// <summary>
    /// The glass in the windows of a city. It has no colliders, so bullets only lose the glass and not their way.
    /// Everyone breaks what they see, and tells the others about it.
    /// </summary>
    public class CityGlass : MonoBehaviour
    {
        private const float CELL = 4f, STEP = 1f;
        /// <summary>4 corners of the glass, and 3 pieces that stay in the frame</summary>
        private const int CORNERS = 4, LEFTOVERS = 9, VERTICES = CORNERS + LEFTOVERS;
        private const float SEND_INTERVAL = 0.1f, SEND_ALL_INTERVAL = 6f, ACTOR_INTERVAL = 0.12f;

        private static CityGlass instance;

        private struct Pane
        {
            public Vector3 Center, Right, Normal;
            public float Width, Height;
            public int Mesh, First;
            public bool IsBroken;
        }

        private Pane[] panes;
        private uint checksum;
        private readonly Dictionary<int, List<int>> cells = new Dictionary<int, List<int>>();
        private readonly List<Mesh> meshes = new List<Mesh>();
        private readonly List<Vector3[]> vertices = new List<Vector3[]>();
        private readonly HashSet<int> changed = new HashSet<int>();
        private readonly List<int> unsent = new List<int>();
        private int broken;
        private float nextSend, nextSendAll, nextActors;

        private ParticleSystem shards;
        private AudioClip sound;
        private AudioSource[] sources;
        private int nextSource, soundsNow;

        #region Creation

        /// <summary>
        /// Builds the glass of the whole map. The renderers belong to the parts with the same number.
        /// </summary>
        public static Dictionary<int, Renderer> Create(CityMap map, Transform parent, float water)
        {
            var glass = new GameObject("Glass").AddComponent<CityGlass>();
            glass.transform.SetParent(parent, false);
            instance = glass;
            return glass.Build(map, water);
        }

        private Dictionary<int, Renderer> Build(CityMap map, float water)
        {
            checksum = map.Checksum();
            panes = new Pane[map.Panes.Count];
            // Always part of the game, unlike most other see-through shaders
            var material = new Material(Shader.Find("Sprites/Default")) { name = "City glass" };
            float light = GameManager.GameParameters().nightMode ? 0.25f : 1f;
            Color low = new Color(0.52f * light, 0.66f * light, 0.72f * light, 0.17f), high = new Color(0.78f * light, 0.88f * light, 0.93f * light, 0.34f);

            var renderers = new Dictionary<int, Renderer>();
            foreach (var part in Enumerable.Range(0, map.Panes.Count).GroupBy(x => map.Panes[x].Part))
            {
                var spots = new List<Vector3>();
                var colors = new List<Color>();
                var triangles = new List<int>();
                foreach (int index in part)
                {
                    var source = map.Panes[index];
                    var turn = Quaternion.Euler(0f, source.Yaw, 0f);
                    var pane = new Pane
                    {
                        Center = new Vector3(source.Center.X, source.Center.Y + water, source.Center.Z),
                        Right = turn * Vector3.right,
                        Normal = turn * Vector3.forward,
                        Width = source.Width,
                        Height = source.Height,
                        Mesh = meshes.Count,
                        First = spots.Count,
                    };
                    panes[index] = pane;

                    var middle = new Vector3(source.Center.X, source.Center.Y, source.Center.Z);
                    Vector3 side = pane.Right * pane.Width / 2f, up = Vector3.up * pane.Height / 2f;
                    spots.Add(middle - side - up);
                    spots.Add(middle - side + up);
                    spots.Add(middle + side + up);
                    spots.Add(middle + side - up);
                    colors.AddRange(new[] { low, high, low, low });
                    triangles.AddRange(new[] { pane.First, pane.First + 1, pane.First + 2, pane.First, pane.First + 2, pane.First + 3 });
                    for (int i = 0; i < LEFTOVERS; i++)
                    {
                        spots.Add(middle);
                        colors.Add(high);
                        triangles.Add(pane.First + CORNERS + i);
                    }

                    // A bit too large, as the way of a bullet is only looked at every STEP meters.
                    float reachX = Mathf.Abs(side.x) + STEP / 2f, reachZ = Mathf.Abs(side.z) + STEP / 2f;
                    for (int x = Mathf.FloorToInt((middle.x - reachX) / CELL); x <= Mathf.FloorToInt((middle.x + reachX) / CELL); x++)
                    {
                        for (int z = Mathf.FloorToInt((middle.z - reachZ) / CELL); z <= Mathf.FloorToInt((middle.z + reachZ) / CELL); z++)
                            AddTo(Key(x, z), index);
                    }
                }

                var mesh = new Mesh();
                if (spots.Count > 65000)
                    mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
                mesh.MarkDynamic();
                mesh.SetVertices(spots);
                mesh.SetColors(colors);
                mesh.SetTriangles(triangles, 0);
                mesh.RecalculateBounds();
                meshes.Add(mesh);
                vertices.Add(spots.ToArray());

                var holder = new GameObject("Panes");
                holder.transform.SetParent(transform.parent, false);
                holder.AddComponent<MeshFilter>().sharedMesh = mesh;
                var renderer = holder.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = material;
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                renderer.receiveShadows = false;
                renderers[part.Key] = renderer;
            }

            CreateShards(material, light);
            CreateSound();
            return renderers;
        }

        private void AddTo(int key, int index)
        {
            if (!cells.TryGetValue(key, out var list))
                cells[key] = list = new List<int>();
            list.Add(index);
        }

        private static int Key(Vector3 position) => Key(Mathf.FloorToInt(position.x / CELL), Mathf.FloorToInt(position.z / CELL));

        private static int Key(int x, int z) => (x + 1024) * 4096 + z + 1024;

        private void CreateShards(Material material, float light)
        {
            var holder = new GameObject("Shards");
            holder.transform.SetParent(transform, false);
            shards = holder.AddComponent<ParticleSystem>();
            shards.Stop();
            var main = shards.main;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.playOnAwake = false;
            main.maxParticles = 700;
            main.gravityModifier = 1.1f;
            main.startLifetime = 1f;
            main.startSpeed = 0f;
            var emission = shards.emission;
            emission.enabled = false;
            var shape = shards.shape;
            shape.enabled = false;
            var turning = shards.rotationOverLifetime;
            turning.enabled = true;
            turning.separateAxes = true;
            turning.x = new ParticleSystem.MinMaxCurve(-6f, 6f);
            turning.y = new ParticleSystem.MinMaxCurve(-6f, 6f);
            turning.z = new ParticleSystem.MinMaxCurve(-6f, 6f);

            var shard = new Mesh();
            shard.SetVertices(new List<Vector3> { new Vector3(-0.5f, -0.4f, 0f), new Vector3(0.1f, 0.6f, 0f), new Vector3(0.5f, -0.2f, 0f) });
            var color = new Color(light, light, light, 1f);
            shard.SetColors(new List<Color> { color, color, color });
            shard.SetTriangles(new[] { 0, 1, 2 }, 0);
            shard.RecalculateNormals();
            var renderer = holder.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Mesh;
            renderer.mesh = shard;
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        /// <summary>
        /// A short crash, followed by the ringing of small pieces.
        /// </summary>
        private void CreateSound()
        {
            const int RATE = 32000, LENGTH = RATE * 7 / 10;
            var random = new System.Random(7);
            var samples = new float[LENGTH];
            float last = 0f;
            for (int i = 0; i < LENGTH; i++)
            {
                float noise = (float)random.NextDouble() * 2f - 1f;
                samples[i] = (noise - last) * 0.32f * Mathf.Exp(-i / (RATE * 0.035f));
                last = noise;
            }
            for (int ping = 0; ping < 34; ping++)
            {
                int start = (int)(Math.Pow(random.NextDouble(), 1.7) * LENGTH * 0.7);
                float pitch = 2600f + (float)random.NextDouble() * 6200f, loud = 0.05f + 0.1f * (float)random.NextDouble(), fade = RATE * (0.012f + 0.035f * (float)random.NextDouble());
                for (int i = start; i < LENGTH; i++)
                    samples[i] += Mathf.Sin((i - start) * pitch * 2f * Mathf.PI / RATE) * loud * Mathf.Exp(-(i - start) / fade);
            }
            for (int i = 0; i < LENGTH; i++)
                samples[i] = Mathf.Clamp(samples[i], -1f, 1f) * Mathf.Clamp01((LENGTH - i) / 800f);
            sound = AudioClip.Create("City glass", LENGTH, 1, RATE, false);
            sound.SetData(samples, 0);

            sources = new AudioSource[6];
            for (int i = 0; i < sources.Length; i++)
            {
                var holder = new GameObject("Sound");
                holder.transform.SetParent(transform, false);
                var source = holder.AddComponent<AudioSource>();
                source.clip = sound;
                source.playOnAwake = false;
                source.spatialBlend = 1f;
                source.minDistance = 4f;
                source.maxDistance = 90f;
                source.rolloffMode = AudioRolloffMode.Linear;
                source.outputAudioMixerGroup = GameManager.instance.worldMixerGroup;
                sources[i] = source;
            }
        }

        #endregion

        #region Breaking

        /// <summary>
        /// Breaks all glass that something flew through.
        /// </summary>
        public static void Hit(Vector3 from, Vector3 to)
        {
            if (instance != null && instance.panes.Length > 0)
                instance.Cross(from, to);
        }

        public static void Explode(Vector3 point, float range)
        {
            if (instance == null)
                return;
            // Panes are in all cells that they reach into, so the next ones don't have to be looked at.
            for (int x = Mathf.FloorToInt((point.x - range) / CELL); x <= Mathf.FloorToInt((point.x + range) / CELL); x++)
            {
                for (int z = Mathf.FloorToInt((point.z - range) / CELL); z <= Mathf.FloorToInt((point.z + range) / CELL); z++)
                {
                    if (!instance.cells.TryGetValue(Key(x, z), out var near))
                        continue;
                    foreach (int index in near)
                    {
                        if (!instance.panes[index].IsBroken && (instance.panes[index].Center - point).sqrMagnitude < range * range)
                            instance.Break(index, (instance.panes[index].Center - point).normalized * 5f, true);
                    }
                }
            }
        }

        private void Cross(Vector3 from, Vector3 to)
        {
            var way = to - from;
            float flat = Mathf.Sqrt(way.x * way.x + way.z * way.z);
            int steps = Mathf.Min(512, Mathf.CeilToInt(flat / STEP));
            int before = int.MinValue;
            for (int step = 0; step <= steps; step++)
            {
                int key = Key(steps == 0 ? from : from + way * (step / (float)steps));
                if (key == before)
                    continue;
                before = key;
                if (!cells.TryGetValue(key, out var near))
                    continue;
                foreach (int index in near)
                {
                    var pane = panes[index];
                    if (pane.IsBroken)
                        continue;
                    float start = Vector3.Dot(from - pane.Center, pane.Normal), end = Vector3.Dot(to - pane.Center, pane.Normal);
                    if (start > 0f == end > 0f)
                        continue;
                    var spot = from + way * (start / (start - end)) - pane.Center;
                    if (Mathf.Abs(spot.y) < pane.Height / 2f && Mathf.Abs(Vector3.Dot(spot, pane.Right)) < pane.Width / 2f)
                        Break(index, way.normalized * 3.5f, true);
                }
            }
        }

        private void Break(int index, Vector3 push, bool isOwn)
        {
            if (index < 0 || index >= panes.Length || panes[index].IsBroken)
                return;
            panes[index].IsBroken = true;
            broken++;
            if (isOwn)
                unsent.Add(index);

            var pane = panes[index];
            var spots = vertices[pane.Mesh];
            var middle = (spots[pane.First] + spots[pane.First + 2]) / 2f;
            Vector3 side = pane.Right * pane.Width / 2f, up = Vector3.up * pane.Height / 2f;
            for (int i = 0; i < CORNERS; i++)
                spots[pane.First + i] = middle;
            // Sharp pieces stay in some corners.
            for (int piece = 0; piece < 3; piece++)
            {
                float x = piece == 1 ? 1f : -1f, y = piece == 2 ? 1f : -1f;
                int first = pane.First + CORNERS + piece * 3;
                var corner = middle + side * x + up * y;
                spots[first] = corner;
                spots[first + 1] = corner - side * (x * Random.Range(0.25f, 1.1f));
                spots[first + 2] = corner - up * (y * Random.Range(0.15f, 0.6f)) - side * (x * Random.Range(0f, 0.2f));
            }
            changed.Add(pane.Mesh);

            var camera = Camera.main;
            if (camera != null && (camera.transform.position - pane.Center).sqrMagnitude > 90f * 90f)
                return;
            int count = Mathf.Clamp((int)(pane.Width * pane.Height * 9f), 5, 16);
            for (int i = 0; i < count; i++)
            {
                shards.Emit(new ParticleSystem.EmitParams
                {
                    position = pane.Center + side * Random.Range(-1f, 1f) + up * Random.Range(-1f, 1f),
                    velocity = push * Random.Range(0.1f, 1f) + Random.insideUnitSphere * 1.2f,
                    startSize = Random.Range(0.08f, 0.26f),
                    startLifetime = Random.Range(0.6f, 1.2f),
                    startColor = new Color(0.82f, 0.92f, 0.96f, 0.6f),
                    rotation3D = Random.insideUnitSphere * 180f,
                }, 1);
            }
            if (soundsNow++ < 3)
            {
                var source = sources[nextSource++ % sources.Length];
                source.transform.position = pane.Center;
                source.pitch = Random.Range(0.85f, 1.15f);
                source.Play();
            }
        }

        private void LateUpdate()
        {
            soundsNow = 0;
            foreach (int index in changed)
                meshes[index].vertices = vertices[index];
            changed.Clear();

            if (Time.time >= nextActors)
            {
                nextActors = Time.time + ACTOR_INTERVAL;
                WalkThrough();
            }
            Send();
        }

        /// <summary>
        /// Glass doesn't stop people who jump through a window.
        /// </summary>
        private void WalkThrough()
        {
            if (ActorManager.instance == null || ActorManager.instance.actors == null)
                return;
            foreach (var actor in ActorManager.instance.actors)
            {
                if (actor == null || actor.dead || actor.IsSeated())
                    continue;
                var way = actor.Velocity();
                way.y = 0f;
                if (way.sqrMagnitude < 1f)
                    continue;
                var middle = actor.Position() + Vector3.up;
                way = way.normalized * 0.45f;
                Cross(middle - way, middle + way);
            }
        }

        #endregion

        #region Network

        private void Send()
        {
            var net = IngameNetManager.instance;
            if (net == null || !net.IsClient)
            {
                unsent.Clear();
                return;
            }
            if (net.IsHost && broken > 0 && Time.unscaledTime >= nextSendAll)
            {
                // For players who joined later
                nextSendAll = Time.unscaledTime + SEND_ALL_INTERVAL;
                unsent.Clear();
                Send(Enumerable.Range(0, panes.Length).Where(x => panes[x].IsBroken).ToList());
            }
            if (unsent.Count == 0 || Time.unscaledTime < nextSend)
                return;
            nextSend = Time.unscaledTime + SEND_INTERVAL;
            Send(unsent);
            unsent.Clear();
        }

        private void Send(List<int> indexes)
        {
            using (var stream = new MemoryStream())
            {
                using (var writer = new ProtocolWriter(stream))
                {
                    writer.Write((int)checksum);
                    writer.Write(indexes.Count);
                    foreach (int index in indexes)
                        writer.Write(index);
                }
                IngameNetManager.instance.SendPacketToServer(stream.ToArray(), PacketType.BreakGlass, Constants.k_nSteamNetworkingSend_Reliable);
            }
        }

        public static void Receive(ProtocolReader reader)
        {
            int map = reader.ReadInt32(), count = reader.ReadInt32();
            // Someone may still be on another map.
            if (instance == null || (int)instance.checksum != map || count > instance.panes.Length)
                return;
            for (int i = 0; i < count; i++)
                instance.Break(reader.ReadInt32(), Random.insideUnitSphere * 2f, false);
        }

        #endregion
    }

    /// <summary>
    /// Bullets and rockets look ahead twice as far as they fly.
    /// </summary>
    [HarmonyPatch(typeof(Projectile), nameof(Projectile.ProjectileRaycast))]
    public class BulletThroughGlassPatch
    {
        static void Postfix(bool __result, Ray ray, RaycastHit hitInfo, float distance)
        {
            Ray way = ray;
            RaycastHit hit = hitInfo;
            CityGlass.Hit(way.origin, way.GetPoint(__result ? Mathf.Min(distance / 2f, hit.distance) : distance / 2f));
        }
    }

    [HarmonyPatch(typeof(GrenadeProjectile), "Update")]
    public class GrenadeThroughGlassPatch
    {
        static void Prefix(GrenadeProjectile __instance, out Vector3 __state) => __state = __instance.transform.position;

        static void Postfix(GrenadeProjectile __instance, Vector3 __state)
        {
            if (__instance != null)
                CityGlass.Hit(__state, __instance.transform.position);
        }
    }

    [HarmonyPatch(typeof(ActorManager), nameof(ActorManager.Explode), typeof(ExplosionInfo), typeof(bool))]
    public class ExplosionBreaksGlassPatch
    {
        static void Postfix(ExplosionInfo info)
        {
            ExplosionInfo explosion = info;
            var size = explosion.configuration;
            if (size != null)
                CityGlass.Explode(explosion.point, Mathf.Max(size.damageRange, size.balanceRange) * 1.3f);
        }
    }
}

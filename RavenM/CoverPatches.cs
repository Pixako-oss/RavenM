using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using HarmonyLib;
using UnityEngine;

namespace RavenM
{
    /// <summary>
    /// The game looks for cover along every wall that bots can walk to. Cities with rooms on every floor have hundreds of
    /// thousands of such places, most of them right next to another one. Only those are left out.
    /// </summary>
    [HarmonyPatch(typeof(CoverPointAnalyzer), "DoCoverRays")]
    public class CoverPointLimitPatch
    {
        /// <summary>More than the maps of the game have, so nothing changes there.</summary>
        private const int MANY = 20000;
        private const int MOST = 80000;
        /// <summary>How far above the ground the floor of a building can be before it counts as an upper one</summary>
        private const float GROUND_FLOOR = 2.5f;

        // The type of the points is private.
        static void Postfix(object __result)
        {
            var points = (IList)__result;
            if (points.Count <= MANY)
                return;

            var watch = Stopwatch.StartNew();
            var position = AccessTools.Field(points[0].GetType(), "position");
            var direction = AccessTools.Field(points[0].GetType(), "direction");
            var terrain = Terrain.activeTerrain;
            int count = points.Count;
            float[] x = new float[count], y = new float[count], z = new float[count], angles = new float[count];
            var isUpper = new bool[count];
            for (int i = 0; i < count; i++)
            {
                var spot = (Vector3)position.GetValue(points[i]);
                var facing = (Vector3)direction.GetValue(points[i]);
                x[i] = spot.x;
                y[i] = spot.y;
                z[i] = spot.z;
                angles[i] = Mathf.Atan2(facing.x, facing.z) * Mathf.Rad2Deg;
                isUpper[i] = terrain != null && spot.y - terrain.transform.position.y - terrain.SampleHeight(spot) > GROUND_FLOOR;
            }

            var kept = CoverGrid.Thin(x, y, z, angles, isUpper, MOST);
            for (int i = 0; i < kept.Count; i++)
                points[i] = points[kept[i]];
            for (int i = count - 1; i >= kept.Count; i--)
                points.RemoveAt(i);
            Plugin.logger.LogInfo($"Kept {kept.Count} of {count} places for cover, {kept.Count(i => !isUpper[i])} of them on streets and ground floors, took {watch.ElapsedMilliseconds} ms");
        }
    }

    [HarmonyPatch(typeof(CoverPointAnalyzer), nameof(CoverPointAnalyzer.GenerateCoverPoints))]
    public class CoverPointTimePatch
    {
        static void Prefix(out Stopwatch __state) => __state = Stopwatch.StartNew();

        static void Postfix(Stopwatch __state) => Plugin.logger.LogInfo($"Found all places for cover in {__state.ElapsedMilliseconds} ms");
    }

    /// <summary>
    /// Does the same as the game, which compares every place for cover with every other one. That takes half an hour and
    /// more in a city.
    /// </summary>
    [HarmonyPatch(typeof(CoverManager), "RuntimeModifyCoverPointScore")]
    public class CoverPointScorePatch
    {
        private const float CLOSE = 3f;

        static bool Prefix(CoverManager __instance)
        {
            var points = __instance.coverPoints;
            if (GameModeBase.activeGameMode.SpawnTurrets())
            {
                foreach (var spawner in Object.FindObjectsOfType<TurretSpawner>())
                {
                    var position = spawner.transform.position;
                    foreach (var point in points)
                    {
                        if (Vector3.Distance(point.position, position) < CLOSE)
                            point.coverage /= 2;
                    }
                }
            }

            var random = new Dictionary<CoverPoint, int>(points.Length);
            foreach (var point in points)
                random.Add(point, point.coverage + Random.Range(0, 20));
            var sorted = points.ToList();
            sorted.Sort((a, b) => random[b].CompareTo(random[a]));

            var grid = new CoverGrid(sorted.Select(a => a.position.x).ToArray(), sorted.Select(a => a.position.y).ToArray(),
                sorted.Select(a => a.position.z).ToArray(), CLOSE);
            var near = new List<List<int>>();
            for (int i = 0; i < sorted.Count; i++)
            {
                var position = sorted[i].position;
                var forward = sorted[i].forward;
                grid.Near(position.x, position.y, position.z, near);
                foreach (var cell in near)
                {
                    foreach (int other in cell)
                    {
                        if (other > i && Vector3.Distance(position, sorted[other].position) < CLOSE && sorted[other].CoversDirection(forward))
                            sorted[other].coverage /= 2;
                    }
                }
            }
            return false;
        }
    }

    /// <summary>
    /// The searches of the bots, with the same rules as in the game. It goes through every place on the map, or casts a ray
    /// for every one in the area, even if a closer one is already found. That is too slow for a city.
    /// </summary>
    public static class CoverSearch
    {
        private const float FARTHEST = 20f;
        /// <summary>A place that can't see the target is no use. After this many, there is most likely a wall in between.</summary>
        private const int MOST_RAYS = 64;

        private static readonly AccessTools.FieldRef<CoverManager, List<CoverPoint>[,]> coverGrid = AccessTools.FieldRefAccess<CoverManager, List<CoverPoint>[,]>("coverGrid");
        private static readonly AccessTools.FieldRef<CoverManager, Vector2> origin = AccessTools.FieldRefAccess<CoverManager, Vector2>("coverGridOrigin");
        private static readonly AccessTools.FieldRef<CoverManager, Vector2> cellSize = AccessTools.FieldRefAccess<CoverManager, Vector2>("coverGridCellSize");

        private static CoverPoint[] points;
        private static CoverGrid grid;
        private static readonly List<List<int>> near = new List<List<int>>();
        private static readonly List<KeyValuePair<float, CoverPoint>> found = new List<KeyValuePair<float, CoverPoint>>();

        /// <param name="coversAway">Does it have to give cover against things that are farther away from the point?</param>
        private static CoverPoint Closest(CoverManager manager, Vector3 point, bool coversAway)
        {
            if (points != manager.coverPoints)
            {
                points = manager.coverPoints;
                grid = new CoverGrid(points.Select(a => a.position.x).ToArray(), points.Select(a => a.position.y).ToArray(),
                    points.Select(a => a.position.z).ToArray(), FARTHEST);
            }

            CoverPoint closest = null;
            float distance = FARTHEST;
            grid.Near(point.x, point.y, point.z, near);
            foreach (var cell in near)
            {
                foreach (int i in cell)
                {
                    var cover = points[i];
                    float away = Vector3.Distance(cover.position, point);
                    if (away < distance && cover.CanBeUsed() && (!coversAway || cover.CoversDirection(cover.position - point)))
                    {
                        distance = away;
                        closest = cover;
                    }
                }
            }
            return closest;
        }

        [HarmonyPatch(typeof(CoverManager), nameof(CoverManager.ClosestVacant))]
        public class ClosestVacantPatch
        {
            static bool Prefix(CoverManager __instance, Vector3 point, ref CoverPoint __result)
            {
                __result = Closest(__instance, point, false);
                return false;
            }
        }

        [HarmonyPatch(typeof(CoverManager), nameof(CoverManager.ClosestVacantCoveringAwayFrom))]
        public class ClosestVacantCoveringAwayFromPatch
        {
            static bool Prefix(CoverManager __instance, Vector3 point, ref CoverPoint __result)
            {
                __result = Closest(__instance, point, true);
                return false;
            }
        }

        private static int Cell(Vector3 position, int axis, float start, float size) => Mathf.FloorToInt((position[axis] - start) / size);

        [HarmonyPatch(typeof(CoverManager), nameof(CoverManager.GetCoverPositionAgainstTarget))]
        public class AgainstTargetPatch
        {
            static bool Prefix(CoverManager __instance, Vector3 point, Vector3 target, ref CoverPoint __result)
            {
                __result = null;
                var cells = coverGrid(__instance);
                int x = Cell(point, 0, origin(__instance).x, cellSize(__instance).x);
                int y = Cell(point, 2, origin(__instance).y, cellSize(__instance).y);
                // The game leaves out the first row and column too.
                if (x <= 0 || x >= cells.GetLength(0) || y <= 0 || y >= cells.GetLength(1))
                    return false;

                var direction = target - point;
                found.Clear();
                foreach (var cover in cells[x, y])
                {
                    float away = Vector3.Distance(cover.position, point);
                    if (away < FARTHEST && cover.CanBeUsed() && cover.CoversDirection(direction) && cover.CoversPoint(target))
                        found.Add(new KeyValuePair<float, CoverPoint>(away, cover));
                }
                found.Sort((a, b) => a.Key.CompareTo(b.Key));
                for (int i = 0; i < found.Count && i < MOST_RAYS; i++)
                {
                    if (!found[i].Value.CanSee(target))
                        continue;
                    __result = found[i].Value;
                    break;
                }
                return false;
            }
        }
    }
}

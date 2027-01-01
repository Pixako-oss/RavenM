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
    /// thousands of such places, and bots check all of them around their position during a battle.
    /// </summary>
    [HarmonyPatch(typeof(CoverPointAnalyzer), "DoCoverRays")]
    public class CoverPointLimitPatch
    {
        /// <summary>More than the maps of the game have, so nothing changes there.</summary>
        private const int MOST = 20000;

        // The type of the points is private.
        static void Postfix(object __result)
        {
            var points = (IList)__result;
            if (points.Count <= MOST)
                return;

            var watch = Stopwatch.StartNew();
            var position = AccessTools.Field(points[0].GetType(), "position");
            int count = points.Count;
            float[] x = new float[count], y = new float[count], z = new float[count];
            for (int i = 0; i < count; i++)
            {
                var spot = (Vector3)position.GetValue(points[i]);
                x[i] = spot.x;
                y[i] = spot.y;
                z[i] = spot.z;
            }

            var kept = CoverGrid.Thin(x, y, z, MOST);
            for (int i = 0; i < kept.Count; i++)
                points[i] = points[kept[i]];
            for (int i = count - 1; i >= kept.Count; i--)
                points.RemoveAt(i);
            Plugin.logger.LogInfo($"Kept {kept.Count} of {count} places for cover, took {watch.ElapsedMilliseconds} ms");
        }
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
                grid.Near(i, near);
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
}

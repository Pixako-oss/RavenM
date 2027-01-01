using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace RavenM.Strategy
{
    /// <summary>
    /// Planes in the battles of the strategy mode. They start from the carrier of their team, or in the air if there is none, and fly off the map to get new ammo.
    /// </summary>
    public static class StrategyPlanes
    {
        public const float START_SPEED = 55f;
        private const float START_DISTANCE = 140f;
        private const float START_GAP = 70f;

        // The ground, buildings, and the places that the game tells planes to avoid.
        public const int OBSTACLES = 4194305;

        private static readonly FieldInfo ENGINE_ON = AccessTools.Field(typeof(Airplane), "engineOnAction");
        private static readonly FieldInfo LIFT_GAIN = AccessTools.Field(typeof(Airplane), "liftGainAction");
        private static readonly FieldInfo TAKEOFF = AccessTools.Field(typeof(AiActorController), "planeTakeoffAction");

        /// <summary>
        /// Skip everything that has to happen on a runway.
        /// </summary>
        public static void FinishTakeoff(Airplane plane)
        {
            // These are over as long as nobody starts them.
            ENGINE_ON.SetValue(plane, new TimedAction(1f));
            LIFT_GAIN.SetValue(plane, new TimedAction(1f));
            plane.engine.enabled = true;
            plane.engine.power = 1f;
            if (plane.HasDriver() && plane.Driver().controller is AiActorController pilot)
                TAKEOFF.SetValue(pilot, new TimedAction(9f));
        }

        private static Vector3 Middle(IEnumerable<SpawnPoint> points)
        {
            var places = points.Select(x => x.transform.position).ToList();
            return places.Count == 0 ? Vector3.zero : places.Aggregate(Vector3.zero, (a, b) => a + b) / places.Count;
        }

        /// <summary>
        /// Behind the own points, above everything on the way to the enemy.
        /// </summary>
        /// <param name="index">The planes of a team start next to each other</param>
        public static void FindStart(int team, int index, out Vector3 position, out Quaternion rotation)
        {
            var points = ActorManager.instance.spawnPoints;
            var all = Middle(points);
            var own = points.Any(x => x.owner == team) ? Middle(points.Where(x => x.owner == team)) : all;
            var enemy = points.Any(x => x.owner == 1 - team) ? Middle(points.Where(x => x.owner == 1 - team)) : all;
            var direction = enemy - own;
            direction.y = 0f;
            direction = direction.sqrMagnitude > 1f ? direction.normalized : Vector3.forward;
            var right = Vector3.Cross(Vector3.up, direction);

            // 0, 1, -1, 2, -2...
            float side = (index + 1) / 2 * (index % 2 == 0 ? -1f : 1f);
            position = own - direction * START_DISTANCE + right * side * START_GAP;
            float highest = WaterLevel.GetHeight();
            for (float distance = -40f; distance < 800f; distance += 40f)
            {
                var above = position + direction * distance;
                above.y = WaterLevel.GetHeight() + 700f;
                if (Physics.SphereCast(above, 20f, Vector3.down, out var hit, 700f, OBSTACLES, QueryTriggerInteraction.Ignore))
                    highest = Mathf.Max(highest, hit.point.y);
            }
            position.y = highest + 90f + index * 20f;
            rotation = Quaternion.LookRotation(direction);
        }

        /// <summary>
        /// The planes of a team that are in the air, or about to start from a carrier.
        /// </summary>
        public static List<Airplane> GetFlying(int team)
        {
            return ActorManager.instance.vehicles.OfType<Airplane>().Where(x => x != null && !x.dead && !x.burning && x.HasDriver()
                && x.Driver().team == team && (x.altitude > 20f || Vehicles.CarrierDeck.IsWaiting(x))).ToList();
        }

        /// <summary>
        /// Keep a bot from flying into a mountain or a tall building. The game only looks at the height of the ground ahead.
        /// </summary>
        public static Vector4 Avoid(Airplane plane, Vector4 input)
        {
            var velocity = plane.rigidbody.velocity;
            float speed = velocity.magnitude;
            if (speed < 15f || !Physics.SphereCast(plane.transform.position, 6f, velocity / speed, out var hit, speed * 4.5f, OBSTACLES, QueryTriggerInteraction.Ignore))
                return input;
            // It has to get close to flat ground to attack someone there.
            if (hit.normal.y > 0.8f && hit.distance > speed * 2.2f)
                return input;
            // Level the wings, and then pull up.
            float bank = Mathf.DeltaAngle(plane.transform.localEulerAngles.z, 0f);
            return new Vector4(0f, 1f, Mathf.Clamp(-0.1f * bank, -1f, 1f), Mathf.Abs(bank) < 70f ? -1f : 0f);
        }
    }

    /// <summary>
    /// The engine and the wings of a plane need some time after a pilot gets in. In the air, it would just fall.
    /// </summary>
    [HarmonyPatch(typeof(Airplane), "OnDriverEntered")]
    public class EnterFlyingPlanePatch
    {
        static void Postfix(Airplane __instance)
        {
            if (__instance.altitude < 20f)
                return;
            StrategyPlanes.FinishTakeoff(__instance);
            // The speed of a plane that somebody else has flown is not known.
            if (__instance.HasDriver() && __instance.Driver().controller is not NetActorController
                && !__instance.rigidbody.isKinematic && __instance.rigidbody.velocity.magnitude < 30f)
                __instance.rigidbody.velocity = __instance.transform.forward * StrategyPlanes.START_SPEED;
        }
    }

    [HarmonyPatch(typeof(AiActorController), "GenerateAirplaneInput")]
    public class AvoidObstaclesPatch
    {
        static void Postfix(AiActorController __instance, ref Vector4 __result)
        {
            if (StrategyGame.Battlefield != null && __instance.actor.IsSeated() && __instance.actor.seat.vehicle is Airplane plane)
                __result = StrategyPlanes.Avoid(plane, __result);
        }
    }
}

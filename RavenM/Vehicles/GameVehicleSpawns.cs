using HarmonyLib;
using RavenM.UI;
using UnityEngine;

namespace RavenM.Vehicles
{
    /// <summary>
    /// The game wants nothing within a circle around a new vehicle. That of a long ship would include the boats and the people next
    /// to it, so it would never appear. This only looks at the place that the ship really needs.
    /// </summary>
    [HarmonyPatch(typeof(VehicleSpawner), nameof(VehicleSpawner.SpawnIsBlocked))]
    public class BigVehicleSpawnPatch
    {
        private const int SPAWN_BLOCK_MASK = 5376;
        private static readonly Collider[] found = new Collider[1];

        static bool Prefix(VehicleSpawner __instance, Vehicle vehicle, ref bool __result)
        {
            if (vehicle == null || !vehicle.TryGetComponent(out VehicleExtras extras) || !extras.isBig)
                return true;
            var place = __instance.transform;
            var half = new Vector3(extras.halfSize.x + 0.5f, 10f, extras.halfSize.z + 0.5f);
            __result = Physics.OverlapBoxNonAlloc(place.position + Vector3.up * 5f, half, found, place.rotation, SPAWN_BLOCK_MASK) > 0;
            return false;
        }
    }

    /// <summary>
    /// Lets the player start on the deck of their team's aircraft carrier, wherever it is. Bots don't, as they can't find a way off it.
    /// </summary>
    public class CarrierSpawn : MonoBehaviour
    {
        /// <summary>Where people fit behind the planes, in the space of the carrier</summary>
        private const float SIDE = 9f, BACK = -84f, FRONT = -61f;
        private const int SOLID = 1 | 1 << 12;

        private static bool isWanted;
        private static VehicleExtras carrier;
        private float nextSearch;

        private void Update()
        {
            if (Time.unscaledTime < nextSearch)
                return;
            nextSearch = Time.unscaledTime + 0.5f;
            carrier = GameManager.instance != null && GameManager.instance.ingame && ActorManager.instance != null && !GameManager.IsSpectating()
                ? Find(GameManager.PlayerTeam()) : null;
        }

        private static VehicleExtras Find(int team)
        {
            foreach (var vehicle in ActorManager.instance.vehicles)
            {
                if (vehicle != null && !vehicle.dead && vehicle.TryGetComponent(out VehicleExtras extras) && extras.deckHeight > 0f && TeamOf(vehicle) == team)
                    return extras;
            }
            return null;
        }

        /// <summary>
        /// Nobody owns a ship before someone gets in. Until then it belongs to the point that it lies at.
        /// </summary>
        private static int TeamOf(Vehicle vehicle)
        {
            if (vehicle.ownerTeam >= 0)
                return vehicle.ownerTeam;
            int team = -1;
            float closest = float.MaxValue;
            foreach (var point in ActorManager.instance.spawnPoints)
            {
                float distance = Vector3.Distance(point.transform.position, vehicle.transform.position);
                if (distance < closest)
                {
                    closest = distance;
                    team = point.owner;
                }
            }
            return team;
        }

        /// <returns>false if the player starts at a point as usual</returns>
        public static bool TryFindPlace(out Vector3 position, out Quaternion rotation)
        {
            position = Vector3.zero;
            rotation = Quaternion.identity;
            if (!isWanted || carrier == null || carrier.Vehicle == null || carrier.Vehicle.dead || TeamOf(carrier.Vehicle) != GameManager.PlayerTeam())
                return false;
            for (int i = 0; i < 20; i++)
            {
                var spot = carrier.transform.TransformPoint(new Vector3(Random.Range(-SIDE, SIDE), carrier.deckHeight, Random.Range(BACK, FRONT)));
                if (Physics.CheckCapsule(spot + Vector3.up * 0.8f, spot + Vector3.up * 1.6f, 0.45f, SOLID, QueryTriggerInteraction.Ignore))
                    continue;
                position = spot + Vector3.up * 0.15f;
                rotation = Quaternion.Euler(0f, carrier.transform.eulerAngles.y, 0f);
                return true;
            }
            return false;
        }

        private void OnGUI()
        {
            if (carrier == null || LoadoutUi.instance == null || !LoadoutUi.IsOpen())
                return;
            // Below the button for planes
            var bar = new Rect(MenuGui.Width / 2f - 200f, 74f, 400f, 54f);
            MenuGui.Fill(bar, MenuGui.BAR);
            isWanted = MenuGui.Toggle(new Rect(bar.x + 14f, bar.y, bar.width - 20f, bar.height), "START ON THE CARRIER", isWanted);
        }
    }

    [HarmonyPatch(typeof(Actor), nameof(Actor.SpawnAt))]
    public class CarrierSpawnPatch
    {
        static void Prefix(Actor __instance, ref Vector3 position, ref Quaternion rotation)
        {
            if (FpsActorController.instance == null || __instance != FpsActorController.instance.actor)
                return;
            if (CarrierSpawn.TryFindPlace(out var place, out var direction))
            {
                position = place;
                rotation = direction;
            }
        }
    }
}

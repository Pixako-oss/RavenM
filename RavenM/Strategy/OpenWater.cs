using System.Linq;
using RavenM.Vehicles;
using UnityEngine;

namespace RavenM.Strategy
{
    /// <summary>
    /// Finds places for ships that are too large for the boat places of a map.
    /// </summary>
    public static class OpenWater
    {
        // The ground, buildings, and vehicles.
        private const int SOLID = 1 | 1 << 12;
        /// <summary>To each side: enough to turn without touching the next ship, or what has to do if there is no such place</summary>
        private const float SPACE = 15f, LEAST_SPACE = 4f;
        private const float CLEAR = 0.7f;
        private const float MAX_DISTANCE = 340f;

        /// <summary>
        /// The closest free place to where the team has its boats, looking to the enemy if possible.
        /// </summary>
        public static bool TryFind(VehicleModel model, int team, out Vector3 position, out Quaternion rotation)
        {
            return TryFind(model, team, SPACE, out position, out rotation) || TryFind(model, team, LEAST_SPACE, out position, out rotation);
        }

        private static bool TryFind(VehicleModel model, int team, float space, out Vector3 position, out Quaternion rotation)
        {
            position = Vector3.zero;
            rotation = Quaternion.identity;
            var points = ActorManager.instance.spawnPoints;
            var own = points.Where(x => x.owner == team).ToList();
            if (own.Count == 0)
                return false;
            var enemies = points.Where(x => x.owner == 1 - team).Select(x => x.transform.position).ToList();
            var boats = own.SelectMany(x => x.vehicleSpawners).Where(x => x != null && x.VehiclePrefabIsWatercraft()).Select(x => x.transform.position).ToList();
            var starts = boats.Count > 0 ? boats : own.Select(x => x.transform.position).ToList();
            var start = starts.Aggregate(Vector3.zero, (a, b) => a + b) / starts.Count;
            float water = WaterLevel.GetHeight();

            for (float distance = 0f; distance <= MAX_DISTANCE; distance += 20f)
            {
                int count = Mathf.Max(1, Mathf.RoundToInt(distance / 5f));
                for (int i = 0; i < count; i++)
                {
                    float angle = i * 2f * Mathf.PI / count;
                    var place = new Vector3(start.x + Mathf.Cos(angle) * distance, water, start.z + Mathf.Sin(angle) * distance);
                    if (!IsDeep(place, model.Draft) || enemies.Any(x => Flat(x - place) < Flat(start - place)))
                        continue;
                    var target = enemies.Count > 0 ? enemies.OrderBy(x => Flat(x - place)).First() : Vector3.zero;
                    float yaw = Mathf.Atan2(target.x - place.x, target.z - place.z) * Mathf.Rad2Deg;
                    // To both sides, further and further away from the enemy.
                    for (int turn = 0; turn < 12; turn++)
                    {
                        var facing = Quaternion.Euler(0f, yaw + (turn + 1) / 2 * (turn % 2 == 0 ? 30f : -30f), 0f);
                        if (!HasRoom(model, place, facing, space))
                            continue;
                        position = place;
                        rotation = facing;
                        return true;
                    }
                }
            }
            return false;
        }

        private static float Flat(Vector3 way) => new Vector2(way.x, way.z).magnitude;

        /// <summary>
        /// There has to be a ground, as the map ends where there is none.
        /// </summary>
        private static bool IsDeep(Vector3 place, float draft)
        {
            return Physics.Raycast(place + Vector3.up * 80f, Vector3.down, out var hit, 300f, SOLID, QueryTriggerInteraction.Ignore)
                && hit.point.y < place.y - draft - CLEAR;
        }

        private static bool HasRoom(VehicleModel model, Vector3 place, Quaternion facing, float space)
        {
            float width = model.Size.X / 2f + space, length = model.Size.Z / 2f + space;
            for (int i = -4; i <= 4; i++)
            {
                for (int side = -1; side <= 1; side++)
                {
                    if (!IsDeep(place + facing * new Vector3(side * width, 0f, i / 4f * length), model.Draft))
                        return false;
                }
            }
            // What is between these points, such as a pier.
            float height = model.Size.Y + CLEAR;
            return !Physics.CheckBox(place + Vector3.up * (height / 2f - model.Draft - CLEAR), new Vector3(width, height / 2f, length), facing, SOLID, QueryTriggerInteraction.Ignore);
        }
    }
}

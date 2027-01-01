using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using UnityEngine;

namespace RavenM.Vehicles
{
    /// <summary>
    /// Connects the ships of a battle with the captains, who decide where the bots steer them.
    /// </summary>
    public class Fleet : MonoBehaviour
    {
        private class Vessel
        {
            public Boat Boat;
            public Ship Ship;
            public AiActorController Captain;
            public Vector3 LastPosition;
            public float SinceCrew = -1f;
            /// <summary>What the squad was allowed to do before we took over</summary>
            public Squad Squad;
            public bool AskedForOrders;
        }

        private const int GROUND = 1;
        private const float INTERVAL = 0.25f, CREW_TIME = 12f;
        private const int CELLS_PER_FRAME = 500;

        private static readonly Dictionary<Vehicle, Vessel> vessels = new Dictionary<Vehicle, Vessel>();
        private static readonly Dictionary<AiActorController, Vessel> captains = new Dictionary<AiActorController, Vessel>();
        private static readonly List<Vehicle> gone = new List<Vehicle>();
        private static readonly RaycastHit[] hits = new RaycastHit[16];

        private static FleetTactics tactics;
        private SeaChart chart;
        private SpawnPoint[] points;
        private int nextCell;
        private float nextUpdate, lastUpdate;

        #region For the guns

        /// <summary>
        /// The ships with someone on board that fight against this team.
        /// </summary>
        public static IEnumerable<Vehicle> Enemies(int team) => vessels.Values.Where(x => x.Boat != null && !x.Boat.dead && x.Ship.Team == 1 - team).Select(x => (Vehicle)x.Boat);

        public static bool IsLarge(Vehicle vehicle) => vessels.TryGetValue(vehicle, out var vessel) && vessel.Ship.Kind != ShipKind.Boat;

        /// <summary>What the captain of this ship wants to fight. Null if there is none.</summary>
        public static Vehicle TargetOf(Vehicle vehicle)
        {
            if (!vessels.TryGetValue(vehicle, out var vessel) || vessel.Ship.Target == null)
                return null;
            return vessels.Values.FirstOrDefault(x => x.Ship == vessel.Ship.Target)?.Boat;
        }

        /// <summary>Also right for ships that somebody else steers over the network</summary>
        public static Vector3 VelocityOf(Vehicle vehicle) => vessels.TryGetValue(vehicle, out var vessel) ? new Vector3(vessel.Ship.SpeedX, 0f, vessel.Ship.SpeedZ) : Vector3.zero;

        #endregion

        private void Update()
        {
            if (GameManager.instance == null || !GameManager.instance.ingame || ActorManager.instance == null || ActorManager.instance.spawnPoints == null
                || ActorManager.instance.spawnPoints.Length == 0 || WaterLevel.instance == null)
            {
                Forget();
                return;
            }
            // Another map, or the same one again
            if (points != ActorManager.instance.spawnPoints)
            {
                Forget();
                points = ActorManager.instance.spawnPoints;
            }
            if (Time.deltaTime <= 0f)
                return;

            if (chart != null && nextCell < chart.Count)
                Survey();
            if (Time.time >= nextUpdate)
            {
                nextUpdate = Time.time + INTERVAL;
                FindShips();
                if (chart == null && vessels.Values.Any(x => x.Captain != null))
                    chart = CreateChart();
                if (tactics != null)
                    Command();
            }
            foreach (var vessel in vessels.Values)
            {
                // The game would steer to the next point otherwise, and leave the ship if it doesn't get there.
                if (vessel.Captain != null && !vessel.Ship.IsIdle && vessel.Captain.HasPath())
                    vessel.Captain.CancelPath();
            }
        }

        private void Forget()
        {
            if (points == null)
                return;
            points = null;
            chart = null;
            tactics = null;
            nextCell = 0;
            nextUpdate = 0f;
            vessels.Clear();
            captains.Clear();
        }

        #region Sea

        private SeaChart CreateChart()
        {
            float minX = float.MaxValue, minZ = float.MaxValue, maxX = float.MinValue, maxZ = float.MinValue;
            foreach (var place in points.Where(x => x != null).Select(x => x.transform.position).Concat(vessels.Keys.Select(x => x.transform.position)))
            {
                minX = Mathf.Min(minX, place.x);
                maxX = Mathf.Max(maxX, place.x);
                minZ = Mathf.Min(minZ, place.z);
                maxZ = Mathf.Max(maxZ, place.z);
            }
            // Ships shouldn't leave the area where the battle is.
            float border = Mathf.Clamp(Mathf.Max(maxX - minX, maxZ - minZ) * 0.35f, 150f, 400f);
            float size = Mathf.Max(maxX - minX, maxZ - minZ) + 2f * border;
            nextCell = 0;
            return new SeaChart(minX - border, minZ - border, maxX + border, maxZ + border, Mathf.Max(8f, size / 190f));
        }

        private void Survey()
        {
            float water = WaterLevel.GetHeight();
            for (int i = 0; i < CELLS_PER_FRAME && nextCell < chart.Count; i++, nextCell++)
            {
                float x = chart.CenterX(nextCell), z = chart.CenterZ(nextCell);
                // Small boats fit below bridges.
                chart.LowDepth[nextCell] = water - GroundAt(x, water + 4f, z);
                chart.HighDepth[nextCell] = water - GroundAt(x, water + 45f, z);
            }
            if (nextCell < chart.Count)
                return;
            tactics = new FleetTactics(chart, UnityEngine.Random.Range(0, 100000));
            foreach (var vessel in vessels.Values)
                tactics.Add(vessel.Ship);
            Plugin.logger.LogInfo($"The captains know the sea, {chart.Width} x {chart.Length} places of {chart.Cell:0} m");
        }

        private static float GroundAt(float x, float from, float z)
        {
            int count = Physics.RaycastNonAlloc(new Vector3(x, from, z), Vector3.down, hits, 300f, GROUND, QueryTriggerInteraction.Ignore);
            float highest = float.MinValue;
            for (int i = 0; i < count; i++)
            {
                // Ships move, and the deck of a carrier counts as ground.
                if (hits[i].rigidbody == null)
                    highest = Mathf.Max(highest, hits[i].point.y);
            }
            // The map ends where there is no ground.
            return highest == float.MinValue ? from : highest;
        }

        #endregion

        #region Ships

        private void FindShips()
        {
            float step = Mathf.Max(0.01f, Time.time - lastUpdate);
            lastUpdate = Time.time;
            gone.Clear();
            foreach (var entry in vessels)
            {
                if (entry.Key == null || entry.Key.dead || entry.Key.ownerTeam != entry.Value.Ship.Team)
                    gone.Add(entry.Key);
            }
            foreach (var vehicle in gone)
            {
                tactics?.Ships.Remove(vessels[vehicle].Ship);
                Release(vessels[vehicle]);
                vessels.Remove(vehicle);
            }

            foreach (var vehicle in ActorManager.instance.vehicles)
            {
                if (!(vehicle is Boat boat) || boat.dead || boat.ownerTeam != 0 && boat.ownerTeam != 1)
                    continue;
                if (!vessels.TryGetValue(boat, out var vessel))
                {
                    // An empty boat is no target.
                    if (!boat.AnySeatsTaken())
                        continue;
                    vessels[boat] = vessel = new Vessel { Boat = boat, LastPosition = boat.transform.position, Ship = Describe(boat) };
                    Measure(vessel, step);
                    tactics?.Add(vessel.Ship);
                }
                else
                {
                    Measure(vessel, step);
                }
                FindCaptain(vessel);
            }
        }

        private static Ship Describe(Boat boat)
        {
            boat.TryGetComponent(out VehicleExtras extras);
            bool isBig = extras != null && extras.isBig;
            float drag = boat.rigidbody == null ? 0f : boat.rigidbody.drag;
            return new Ship
            {
                Kind = !isBig ? ShipKind.Boat : extras.deckHeight > 0f ? ShipKind.Carrier : extras.isSupply ? ShipKind.Convoy : ShipKind.Warship,
                Team = boat.ownerTeam,
                IsUnarmed = boat.seats.All(x => x == null || x.weapons == null || x.weapons.Length == 0),
                HalfLength = extras != null ? extras.halfSize.z : Mathf.Clamp(boat.avoidanceSize.y, 3f, 15f),
                HalfWidth = extras != null ? extras.halfSize.x : Mathf.Clamp(boat.avoidanceSize.x, 1.5f, 6f),
                Draft = extras != null ? extras.draft : 0.8f,
                TopSpeed = Mathf.Clamp(drag > 0.01f ? boat.speed / drag : 15f, 5f, 30f),
            };
        }

        private static void Measure(Vessel vessel, float step)
        {
            var place = vessel.Boat.transform;
            var ship = vessel.Ship;
            var speed = (place.position - vessel.LastPosition) / step;
            vessel.LastPosition = place.position;
            ship.X = place.position.x;
            ship.Z = place.position.z;
            ship.SpeedX = Mathf.Lerp(ship.SpeedX, speed.x, 0.5f);
            ship.SpeedZ = Mathf.Lerp(ship.SpeedZ, speed.z, 0.5f);
            ship.Heading = place.eulerAngles.y * Mathf.Deg2Rad;
            ship.Health = vessel.Boat.maxHealth > 0f ? Mathf.Clamp01(vessel.Boat.health / vessel.Boat.maxHealth) : 1f;
        }

        /// <summary>
        /// Only bots that decide on their own, in ships that are made to fight. Landing craft follow the orders of the game.
        /// </summary>
        private static void FindCaptain(Vessel vessel)
        {
            var boat = vessel.Boat;
            var bot = boat.HasDriver() ? boat.Driver().controller as AiActorController : null;
            var squad = bot == null ? null : bot.squad;
            if (squad == null || bot.actor.dead || squad.HasPlayerLeader() || !bot.isSquadLeader || boat.aiType != Vehicle.AiType.Roam || !boat.inWater)
            {
                Release(vessel);
                vessel.SinceCrew = -1f;
                return;
            }
            if (vessel.SinceCrew < 0f)
                vessel.SinceCrew = Time.time;
            // The rest of the crew may still be on the way.
            if (Time.time - vessel.SinceCrew < CREW_TIME && !squad.members.All(x => x.actor.IsSeated() && x.actor.seat.vehicle == boat))
                return;
            if (vessel.Captain == bot)
                return;
            Release(vessel);
            vessel.Captain = bot;
            captains[bot] = vessel;
        }

        private static void Release(Vessel vessel)
        {
            vessel.Ship.IsLed = false;
            LetSquadDecide(vessel);
            if (!(vessel.Captain is null))
                captains.Remove(vessel.Captain);
            vessel.Captain = null;
        }

        private static void LetSquadDecide(Vessel vessel)
        {
            if (vessel.Squad == null)
                return;
            vessel.Squad.allowRequestNewOrders = vessel.AskedForOrders;
            vessel.Squad = null;
        }

        private void Command()
        {
            tactics.Coasts.Clear();
            foreach (var point in points)
            {
                if (point != null && point.gameObject.activeInHierarchy)
                    tactics.Coasts.Add(new FleetTactics.Coast { X = point.transform.position.x, Z = point.transform.position.z, Owner = point.owner });
            }
            foreach (var vessel in vessels.Values)
                vessel.Ship.IsLed = vessel.Captain != null;
            try
            {
                tactics.Update(Time.time);
            }
            catch (Exception e)
            {
                // Then the game has to do it.
                Plugin.logger.LogError($"The captains don't know what to do: {e}");
                foreach (var vessel in vessels.Values)
                    Release(vessel);
                tactics = null;
                return;
            }
            foreach (var vessel in vessels.Values)
            {
                if (vessel.Captain == null || vessel.Ship.IsIdle)
                {
                    LetSquadDecide(vessel);
                }
                else if (vessel.Squad == null)
                {
                    vessel.Squad = vessel.Captain.squad;
                    vessel.AskedForOrders = vessel.Squad.allowRequestNewOrders;
                    vessel.Squad.allowRequestNewOrders = false;
                }
            }
        }

        #endregion

        /// <summary>
        /// Changes what the bot does with the boat. To the right and ahead, from -1 to 1.
        /// </summary>
        public static void Steer(AiActorController bot, ref Vector2 input)
        {
            if (tactics == null || vessels.Count == 0)
                return;
            if (captains.TryGetValue(bot, out var vessel) && !vessel.Ship.IsIdle)
                input = new Vector2(vessel.Ship.Turn, vessel.Ship.Throttle);
            else if (bot.actor.IsSeated() && vessels.TryGetValue(bot.actor.seat.vehicle, out var boat) && boat.Ship.Kind == ShipKind.Boat
                && tactics.MustGiveWay(boat.Ship, out float turn))
                input = new Vector2(turn, -0.6f);
        }
    }

    [HarmonyPatch(typeof(AiActorController), nameof(AiActorController.GenerateBoatInput))]
    public class FleetSteeringPatch
    {
        static void Postfix(AiActorController __instance, ref Vector2 __result) => Fleet.Steer(__instance, ref __result);
    }
}

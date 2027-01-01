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
            /// <summary>When a bot last steered it for the game</summary>
            public float LastInput = -10f;
            /// <summary>Since when it has to avoid something. Negative if it doesn't.</summary>
            public float WarnedSince = -1f;
        }

        private const int GROUND = 1;
        private const float INTERVAL = 0.25f, CREW_TIME = 12f, PATIENCE = 25f;
        private const int CELLS_PER_FRAME = 300, PARTS = 4;
        /// <summary>In meters. Larger ones would hide the way between two ships at anchor.</summary>
        private const float LARGEST_CELL = 13f;

        private static readonly Dictionary<Vehicle, Vessel> vessels = new Dictionary<Vehicle, Vessel>();
        private static readonly Dictionary<AiActorController, Vessel> captains = new Dictionary<AiActorController, Vessel>();
        /// <summary>Empty boats and wrecks</summary>
        private static readonly Dictionary<Boat, Vessel> obstacles = new Dictionary<Boat, Vessel>();
        private static readonly List<Vehicle> gone = new List<Vehicle>();
        private static readonly RaycastHit[] hits = new RaycastHit[16];

        private static readonly System.Reflection.MethodInfo issueMovement = AccessTools.Method(typeof(Squad), "IssueMovement");
        private static readonly AccessTools.FieldRef<AiActorController, TimedAction> notStuck = AccessTools.FieldRefAccess<AiActorController, TimedAction>("vehicleIsNotStuckAction");

        private static FleetTactics tactics;
        private SeaChart chart;
        private SpawnPoint[] points;
        private int nextCell, part;
        private float nextUpdate, lastUpdate;

        #region For the guns

        /// <summary>
        /// The ships with someone on board that fight against this team.
        /// </summary>
        public static IEnumerable<Vehicle> Enemies(int team) => vessels.Values.Where(x => x.Boat != null && !x.Boat.dead && x.Ship.Team == 1 - team).Select(x => (Vehicle)x.Boat);

        public static bool IsLarge(Vehicle vehicle) => vessels.TryGetValue(vehicle, out var vessel) && vessel.Ship.Kind != ShipKind.Boat;

        /// <summary>How much it is worth in a fight, compared to a destroyer</summary>
        public static float StrengthOf(Vehicle vehicle) => vessels.TryGetValue(vehicle, out var vessel) ? vessel.Ship.Strength : 1f;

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
                nextUpdate = Time.time + INTERVAL / PARTS;
                if (part == 0)
                    FindShips();
                // Early, so that they don't run into each other on their first meters.
                if (chart == null && (vessels.Count > 0 || obstacles.Count > 0))
                    chart = CreateChart();
                if (tactics != null)
                    Command();
                part = (part + 1) % PARTS;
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
            part = 0;
            vessels.Clear();
            obstacles.Clear();
            captains.Clear();
        }

        #region Sea

        private SeaChart CreateChart()
        {
            float minX = float.MaxValue, minZ = float.MaxValue, maxX = float.MinValue, maxZ = float.MinValue;
            foreach (var place in points.Where(x => x != null).Select(x => x.transform.position).Concat(vessels.Keys.Concat(obstacles.Keys).Where(x => x != null).Select(x => x.transform.position)))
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
            return new SeaChart(minX - border, minZ - border, maxX + border, maxZ + border, Mathf.Clamp(size / 190f, 8f, LARGEST_CELL));
        }

        private void Survey()
        {
            float water = WaterLevel.GetHeight();
            for (int i = 0; i < CELLS_PER_FRAME && nextCell < chart.Count; i++, nextCell++)
            {
                float x = chart.CenterX(nextCell), z = chart.CenterZ(nextCell), low = float.MinValue, high = float.MinValue;
                // The middle and the corners, as a pier or a rock can be smaller than a cell.
                for (int corner = 0; corner < 5; corner++)
                {
                    float reach = corner == 4 ? 0f : chart.Cell * 0.36f, toX = x + (corner % 2 * 2 - 1) * reach, toZ = z + (corner / 2 * 2 - 1) * reach;
                    // Small boats fit below bridges.
                    low = Mathf.Max(low, GroundAt(toX, water + 4f, toZ));
                    high = Mathf.Max(high, GroundAt(toX, water + 45f, toZ));
                }
                chart.LowDepth[nextCell] = water - low;
                chart.HighDepth[nextCell] = water - high;
            }
            if (nextCell < chart.Count)
                return;
            tactics = new FleetTactics(chart, UnityEngine.Random.Range(0, 100000));
            foreach (var vessel in vessels.Values)
                tactics.Add(vessel.Ship);
            tactics.Obstacles.AddRange(obstacles.Values.Select(x => x.Ship));
            part = 0;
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
                if (vehicle is Boat wreck && wreck != null)
                    AddObstacle(wreck);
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
                    RemoveObstacle(boat);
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
            FindObstacles(step);
        }

        /// <summary>
        /// What lies around in the water is in the way too: boats without a crew, and wrecks until they are gone.
        /// </summary>
        private static void FindObstacles(float step)
        {
            foreach (var vehicle in ActorManager.instance.vehicles)
            {
                if (vehicle is Boat boat && !vessels.ContainsKey(boat) && !obstacles.ContainsKey(boat))
                    AddObstacle(boat);
            }
            gone.Clear();
            float water = WaterLevel.GetHeight();
            foreach (var entry in obstacles)
            {
                if (entry.Key == null || !entry.Key.gameObject.activeInHierarchy || entry.Key.transform.position.y < water - entry.Value.Ship.Draft - 6f)
                    gone.Add(entry.Key);
                else
                    Measure(entry.Value, step);
            }
            foreach (var vehicle in gone)
                RemoveObstacle((Boat)vehicle);
        }

        private static void AddObstacle(Boat boat)
        {
            var found = new Vessel { Boat = boat, LastPosition = boat.transform.position, Ship = Describe(boat) };
            obstacles[boat] = found;
            Measure(found, 1f);
            tactics?.Obstacles.Add(found.Ship);
        }

        private static void RemoveObstacle(Boat boat)
        {
            if (!obstacles.TryGetValue(boat, out var vessel))
                return;
            tactics?.Obstacles.Remove(vessel.Ship);
            obstacles.Remove(boat);
        }

        private static Ship Describe(Boat boat)
        {
            boat.TryGetComponent(out VehicleExtras extras);
            bool isBig = extras != null && extras.isBig;
            FindArc(boat, out float from, out float to);
            float drag = boat.rigidbody == null ? 0f : boat.rigidbody.drag, turnDrag = boat.rigidbody == null ? 0f : boat.rigidbody.angularDrag;
            return new Ship
            {
                Kind = !isBig ? ShipKind.Boat : extras.deckHeight > 0f ? ShipKind.Carrier : extras.isSupply ? ShipKind.Convoy : ShipKind.Warship,
                Team = boat.ownerTeam,
                IsUnarmed = boat.seats.All(x => x == null || x.weapons == null || x.weapons.Length == 0),
                Strength = isBig ? extras.strength : 1f,
                ArcFrom = from,
                ArcTo = to,
                HalfLength = extras != null ? extras.halfSize.z : Mathf.Clamp(boat.avoidanceSize.y, 3f, 15f),
                HalfWidth = extras != null ? extras.halfSize.x : Mathf.Clamp(boat.avoidanceSize.x, 1.5f, 6f),
                Draft = extras != null ? extras.draft : 0.8f,
                TopSpeed = Mathf.Clamp(drag > 0.01f ? boat.speed / drag : 15f, 5f, 30f),
                TurnRate = Mathf.Clamp(turnDrag > 0.01f ? boat.turnSpeed / turnDrag : 1f, 0.1f, 1.5f),
                Drag = Mathf.Clamp(drag, 0.05f, 3f),
                // Our own ships don't slide, see VehicleExtras.
                SideDrag = Mathf.Clamp(drag, 0.05f, 3f) + (extras != null ? 1.2f : 0f),
                IsTransport = boat.aiType != Vehicle.AiType.Roam,
            };
        }

        /// <summary>
        /// The angles to the side of the bow where all main guns can shoot. In the middle, if there is no such place.
        /// </summary>
        private static void FindArc(Boat boat, out float from, out float to)
        {
            from = 0f;
            to = 180f;
            foreach (var gun in boat.GetComponentsInChildren<ShipGun>(true))
            {
                var weapon = gun.weapon;
                if (!gun.isMain || weapon == null || !weapon.clampX.enabled)
                    continue;
                float yaw = Mathf.Abs(Mathf.DeltaAngle(boat.transform.eulerAngles.y, weapon.bearingTransform.parent.eulerAngles.y));
                from = Mathf.Max(from, yaw - weapon.clampX.max);
                to = Mathf.Min(to, yaw + weapon.clampX.max);
            }
            if (to - from < 20f)
                from = to = (from + to) / 2f;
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
        /// Only bots that decide on their own. Landing craft follow the orders of the game, but the captains can let them wait before they go.
        /// </summary>
        private static void FindCaptain(Vessel vessel)
        {
            var boat = vessel.Boat;
            var bot = boat.HasDriver() ? boat.Driver().controller as AiActorController : null;
            var squad = bot == null ? null : bot.squad;
            if (squad == null || bot.actor.dead || squad.HasPlayerLeader() || !bot.isSquadLeader || !boat.inWater || vessel.Ship.IsTransport && !IsLoaded(boat, squad))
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

        /// <summary>
        /// Is everyone on board, and is nobody of them on the way to or from the coast?
        /// </summary>
        private static bool IsLoaded(Boat boat, Squad squad)
        {
            return squad.squadVehicle == boat && !squad.passengersDroppedoutsideTransportVehicle && !squad.pickingUpPassengers
                && squad.members.All(x => x.actor.IsSeated() && x.actor.seat.vehicle == boat);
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
            var squad = vessel.Squad;
            squad.allowRequestNewOrders = vessel.AskedForOrders;
            vessel.Squad = null;
            // It was on its way to the coast before it had to wait.
            if (vessel.Ship.IsTransport && vessel.Boat != null && !vessel.Boat.dead && !squad.disbanded && squad.order != null && squad.squadVehicle == vessel.Boat
                && squad.Leader() is AiActorController bot && !bot.actor.dead)
                issueMovement.Invoke(squad, null);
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
            {
                vessel.Ship.IsLed = vessel.Captain != null;
                vessel.Ship.HasGameInput = Time.time - vessel.LastInput < 0.5f;
                if (vessel.Boat == null)
                    continue;
                // The speed doesn't change that fast, but the place does.
                var place = vessel.Boat.transform;
                vessel.Ship.X = place.position.x;
                vessel.Ship.Z = place.position.z;
                vessel.Ship.Heading = place.eulerAngles.y * Mathf.Deg2Rad;
            }
            try
            {
                tactics.Update(Time.time, part, PARTS);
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
            if (WaterLevel.instance == null || !bot.actor.IsSeated() || !(bot.actor.seat.vehicle is Boat boat))
                return;
            vessels.TryGetValue(boat, out var vessel);
            bool isFree = vessel == null || tactics == null || vessel.Ship.IsIdle || vessel.Captain != bot;
            if (Ferry.Steer(bot, boat, isFree, ref input, out bool keepsOff))
                return;
            if (tactics == null || vessel == null)
                return;
            var ship = vessel.Ship;
            ship.KeepsOff = keepsOff;
            ship.GameTurn = input.x;
            ship.GameThrottle = input.y;
            vessel.LastInput = Time.time;
            if (ship.IsWarned || !ship.IsIdle && vessel.Captain == bot)
                input = new Vector2(ship.Turn, ship.Throttle);

            if (!ship.IsWarned)
            {
                vessel.WarnedSince = -1f;
                return;
            }
            if (vessel.WarnedSince < 0f)
                vessel.WarnedSince = Time.time;
            // The game would think that it is stuck when it stops for someone, and send the crew into the water.
            if (Time.time - vessel.WarnedSince < PATIENCE)
                notStuck(bot).StartLifetime(2.5f);
        }
    }

    [HarmonyPatch(typeof(AiActorController), nameof(AiActorController.GenerateBoatInput))]
    public class FleetSteeringPatch
    {
        static void Postfix(AiActorController __instance, ref Vector2 __result) => Fleet.Steer(__instance, ref __result);
    }
}

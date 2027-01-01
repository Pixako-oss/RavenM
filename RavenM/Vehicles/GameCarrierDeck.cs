using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RavenM.Strategy;
using UnityEngine;
using Random = UnityEngine.Random;

namespace RavenM.Vehicles
{
    /// <summary>
    /// Starts planes from the deck of an aircraft carrier. They wait at their spots until someone gets in. Then they are pulled to the
    /// middle, and a catapult throws them off the bow. Whoever flies the plane also moves it, so this works for all players.
    /// </summary>
    public class CarrierDeck : MonoBehaviour
    {
        private enum Stage
        {
            Waiting,
            ToMiddle,
            Back,
            Catapult,
        }

        private class Launch
        {
            public Airplane Plane;
            public Stage Stage;
            public Vector3 Place;
            public float Facing, Speed;
        }

        private const float PULL_SPEED = 9f, BACK_SPEED = 25f, TURN_SPEED = 40f;
        private const float ACCELERATION = 14f, END_SPEED = 55f;
        /// <summary>Along the ship. The catapult ends well before the bow, and needs this much space to reach the speed.</summary>
        private const float CATAPULT_START = -42f, CATAPULT_END = 72f;
        private const float SPOT_SPACE = 9f;
        /// <summary>A plane that comes in faster than this crashes like anywhere else. Those that start stay safe for a moment.</summary>
        private const float CRASH_SPEED = 20f, SAFE_TIME = 4f;

        private static readonly List<CarrierDeck> decks = new List<CarrierDeck>();

        private VehicleExtras ship;
        private readonly List<Launch> launches = new List<Launch>();
        private readonly Dictionary<Vehicle, float> launched = new Dictionary<Vehicle, float>();
        /// <summary>Planes that don't touch each other, even if their wings are longer than the space between the spots</summary>
        private readonly List<Airplane> separated = new List<Airplane>();
        private float untilSearch;

        private void Start()
        {
            ship = GetComponent<VehicleExtras>();
            decks.Add(this);
        }

        private void OnDestroy() => decks.Remove(this);

        private bool IsUsable => ship != null && ship.Vehicle != null && !ship.Vehicle.dead;

        #region Places

        /// <summary>
        /// Is this plane at its spot on a deck, and hasn't started yet?
        /// </summary>
        public static bool IsWaiting(Vehicle plane)
        {
            return plane != null && decks.Any(x => x.IsUsable && !x.launched.ContainsKey(plane) && x.launches.All(y => y.Plane != plane || y.Stage == Stage.Waiting)
                && Enumerable.Range(0, x.ship.planeSpots.Length).Any(y => (x.ship.PlaneSpot(y) - plane.transform.position).sqrMagnitude < SPOT_SPACE * SPOT_SPACE));
        }

        /// <summary>
        /// Does this team have a carrier that still swims?
        /// </summary>
        public static bool Exists(int team) => decks.Any(x => x.IsUsable && CarrierSpawn.TeamOf(x.ship.Vehicle) == team);

        /// <summary>
        /// Puts a new plane on a carrier of this team.
        /// </summary>
        /// <returns>null if all spots are taken</returns>
        public static Vehicle TryPlace(GameObject prefab, int team)
        {
            foreach (var deck in decks)
            {
                if (!deck.IsUsable || CarrierSpawn.TeamOf(deck.ship.Vehicle) != team)
                    continue;
                var plane = deck.TryPlace(prefab);
                if (plane != null)
                    return plane;
            }
            return null;
        }

        private Vehicle TryPlace(GameObject prefab)
        {
            for (int i = 0; i < ship.planeSpots.Length; i++)
            {
                var spot = ship.PlaneSpot(i);
                if (ActorManager.instance.vehicles.Any(x => x != null && x != ship.Vehicle && (x.transform.position - spot).sqrMagnitude < SPOT_SPACE * SPOT_SPACE))
                    continue;
                // A new ship still bobs up and down.
                if (Mathf.Abs(ship.Vehicle.rigidbody.velocity.y) > 0.5f)
                    return null;
                var plane = Instantiate(prefab, spot + Vector3.up * 1.5f, ship.DeckRotation).GetComponent<Vehicle>();
                // Planes blow up after a short fall, so the wheels have to be on the deck from the beginning.
                plane.transform.position += Vector3.up * (spot.y + 0.05f - LowestOf(plane));
                if (plane.rigidbody != null)
                {
                    plane.rigidbody.position = plane.transform.position;
                    plane.rigidbody.velocity = ship.VelocityAt(spot);
                }
                Physics.SyncTransforms();
                if (plane is Airplane airplane)
                    Separate(airplane);
                return plane;
            }
            return null;
        }

        private static float LowestOf(Vehicle plane)
        {
            Physics.SyncTransforms();
            float lowest = float.MaxValue;
            foreach (var collider in plane.GetComponentsInChildren<Collider>())
            {
                if (collider.enabled && !collider.isTrigger)
                    lowest = Mathf.Min(lowest, collider.bounds.min.y);
            }
            foreach (var wheel in plane.GetComponentsInChildren<CarWheel>())
                lowest = Mathf.Min(lowest, wheel.transform.position.y - wheel.wheelRadius);
            return lowest == float.MaxValue ? plane.transform.position.y : lowest;
        }

        private void Separate(Airplane plane)
        {
            separated.RemoveAll(x => x == null);
            if (separated.Contains(plane))
                return;
            var own = plane.GetComponentsInChildren<Collider>(true);
            foreach (var other in separated.SelectMany(x => x.GetComponentsInChildren<Collider>(true)))
            {
                foreach (var collider in own)
                    Physics.IgnoreCollision(collider, other);
            }
            separated.Add(plane);
        }

        /// <summary>
        /// Is this plane on a deck, so that a bump doesn't count as a crash? Waves and the catapult would destroy it otherwise.
        /// </summary>
        public static bool IsSafe(Airplane plane)
        {
            foreach (var deck in decks)
            {
                if (!deck.IsUsable)
                    continue;
                if (deck.launches.Any(x => x.Plane == plane) || deck.launched.TryGetValue(plane, out float time) && Time.time - time < SAFE_TIME)
                    return true;
                if (deck.ship.IsOnBoard(plane.transform.position, 0f, deck.ship.deckHeight + 8f) && plane.rigidbody != null
                    && (plane.Velocity() - deck.ship.VelocityAt(plane.transform.position)).magnitude < CRASH_SPEED)
                    return true;
            }
            return false;
        }

        #endregion

        #region Takeoff

        private void FixedUpdate()
        {
            if (!IsUsable || ActorManager.instance == null)
            {
                launches.Clear();
                return;
            }
            untilSearch -= Time.fixedDeltaTime;
            if (untilSearch <= 0f)
            {
                untilSearch = 0.25f;
                FindPilots();
            }
            for (int i = launches.Count - 1; i >= 0; i--)
            {
                if (!Move(launches[i], Time.fixedDeltaTime))
                    launches.RemoveAt(i);
            }
        }

        private static bool IsOurs(Airplane plane)
        {
            return plane != null && !plane.dead && plane.rigidbody != null && plane.HasDriver() && !(plane.Driver().controller is NetActorController);
        }

        private void FindPilots()
        {
            foreach (var plane in launched.Keys.Where(x => x == null || Time.time - launched[x] > 15f).ToList())
                launched.Remove(plane);
            foreach (var vehicle in ActorManager.instance.vehicles)
            {
                // Also those that another player's computer has put there
                if (vehicle is Airplane parked && !parked.dead && ship.IsOnBoard(parked.transform.position, 0f, ship.deckHeight + 8f))
                    Separate(parked);
                if (!(vehicle is Airplane plane) || !IsOurs(plane) || launched.ContainsKey(plane) || launches.Any(x => x.Plane == plane))
                    continue;
                if (!ship.IsOnBoard(plane.transform.position, 0f, ship.deckHeight + 8f) || !ship.StandsOnMe(plane.transform.position, 4f)
                    || (plane.rigidbody.velocity - ship.VelocityAt(plane.transform.position)).magnitude > 4f)
                    continue;
                launches.Add(new Launch
                {
                    Plane = plane,
                    Place = ship.transform.InverseTransformPoint(plane.transform.position),
                    Facing = Mathf.DeltaAngle(ship.transform.eulerAngles.y, plane.transform.eulerAngles.y),
                });
                if (plane.Driver() == LocalPlayer.actor)
                    IngameUI.ShowOverlayText("SPEED UP TO TAKE OFF", 5f);
            }
        }

        /// <returns>false when it is over</returns>
        private bool Move(Launch launch, float step)
        {
            var plane = launch.Plane;
            if (!IsOurs(plane))
                return false;
            float middle = ship.takeoffStart.x, start = Mathf.Min(launch.Place.z, CATAPULT_START);
            float ahead = 0f;
            launch.Facing = Mathf.MoveTowardsAngle(launch.Facing, 0f, launch.Stage == Stage.Waiting ? 0f : TURN_SPEED * step);
            switch (launch.Stage)
            {
                case Stage.Waiting:
                    // Bots want to go at once. There is only one catapult.
                    bool isReady = plane.Driver().aiControlled || plane.Driver().controller.AirplaneInput().y > 0.3f;
                    if (isReady && launches.All(x => x.Stage == Stage.Waiting))
                        launch.Stage = Stage.ToMiddle;
                    break;
                case Stage.ToMiddle:
                    launch.Place.x = Mathf.MoveTowards(launch.Place.x, middle, PULL_SPEED * step);
                    if (launch.Place.x == middle)
                        launch.Stage = Stage.Back;
                    break;
                case Stage.Back:
                    launch.Place.z = Mathf.MoveTowards(launch.Place.z, start, BACK_SPEED * step);
                    ahead = launch.Place.z > start ? -BACK_SPEED : 0f;
                    // It has to stand still first.
                    if (launch.Place.z == start && launch.Facing == 0f && (ship.transform.TransformPoint(launch.Place) - plane.transform.position).ToGround().magnitude < 1f)
                        launch.Stage = Stage.Catapult;
                    break;
                case Stage.Catapult:
                    launch.Speed += ACCELERATION * step;
                    launch.Place.z += launch.Speed * step;
                    ahead = launch.Speed;
                    if (launch.Speed >= END_SPEED || launch.Place.z > CATAPULT_END)
                    {
                        Release(launch);
                        return false;
                    }
                    break;
            }
            ship.Hold(plane, launch.Place, launch.Facing, ahead);
            if (launch.Stage == Stage.Catapult)
            {
                // The wings would already lift it, but the nose could go anywhere.
                var velocity = plane.rigidbody.velocity;
                plane.rigidbody.velocity = new Vector3(velocity.x, Mathf.Clamp(velocity.y, -3f, 0.5f), velocity.z);
                plane.rigidbody.angularVelocity = new Vector3(0f, plane.rigidbody.angularVelocity.y, 0f);
            }
            return true;
        }

        private void Release(Launch launch)
        {
            var plane = launch.Plane;
            launched[plane] = Time.time;
            StrategyPlanes.FinishTakeoff(plane);
            // A bit upwards, so that it doesn't touch the water behind the bow.
            plane.rigidbody.rotation = ship.DeckRotation * Quaternion.Euler(-7f, 0f, 0f);
            plane.rigidbody.angularVelocity = Vector3.zero;
            plane.rigidbody.velocity = ship.VelocityAt(plane.transform.position) + ship.transform.forward * launch.Speed + Vector3.up * 7f;
        }

        #endregion
    }

    /// <summary>
    /// The planes of the game can explode even from a small bump.
    /// </summary>
    [HarmonyPatch(typeof(Vehicle), "OnCollisionEnter")]
    public class CarrierCrashPatch
    {
        static bool Prefix(Vehicle __instance) => !(__instance is Airplane plane) || !CarrierDeck.IsSafe(plane);
    }

    /// <summary>
    /// In battles outside of the strategy mode, carriers bring their own planes. Bots fly some of them, and the others wait for players.
    /// </summary>
    public class CarrierPlanes : MonoBehaviour
    {
        private const int MAX_PLANES = 4, FOR_PLAYERS = 2;
        private const float START_TIME = 8f, NEW_PLANE_TIME = 45f, PILOT_TIME = 20f;

        private class Plane
        {
            public Vehicle Vehicle;
            public Order Order;
            public float NextGoal;
        }

        private VehicleExtras ship;
        private readonly List<Plane> planes = new List<Plane>();
        private float nextPlane, nextPilot, nextUpdate;
        private int count;

        private void Start()
        {
            ship = GetComponent<VehicleExtras>();
            nextPlane = Time.time + START_TIME;
            nextPilot = nextPlane + 10f;
        }

        private void Update()
        {
            if (Time.time < nextUpdate || ship == null || ship.Vehicle == null || ship.Vehicle.dead || ActorManager.instance == null)
                return;
            nextUpdate = Time.time + 1f;
            // The divisions bring their own ones.
            if (StrategyGame.IsFighting || IngameNetManager.instance != null && IngameNetManager.instance.IsClient && !IngameNetManager.instance.IsHost)
                return;
            int team = CarrierSpawn.TeamOf(ship.Vehicle);
            if (team != 0 && team != 1)
                return;

            planes.RemoveAll(x => x.Vehicle == null || x.Vehicle.dead || x.Vehicle.burning);
            if (Time.time >= nextPlane && planes.Count < MAX_PLANES)
            {
                // All of them are there at the beginning.
                nextPlane = Time.time + (count < MAX_PLANES ? 1f : NEW_PLANE_TIME);
                var prefab = GameArsenal.FindVehicle(count % 2 == 0 ? "AttackPlane" : "BomberPlane", team) ?? GameArsenal.FindVehicle("AttackPlane", team);
                var plane = prefab == null || prefab.GetComponent<Airplane>() == null ? null : CarrierDeck.TryPlace(prefab, team);
                count++;
                if (plane != null)
                    planes.Add(new Plane { Vehicle = plane });
            }

            var flying = planes.Where(x => x.Order != null && x.Vehicle.HasDriver()).ToList();
            foreach (var plane in flying.Where(x => Time.time >= x.NextGoal))
                SetGoal(plane, team);
            if (Time.time >= nextPilot && flying.Count(x => x.Vehicle.Driver().aiControlled) < MAX_PLANES - FOR_PLAYERS)
            {
                nextPilot = Time.time + PILOT_TIME;
                var free = planes.Where(x => !x.Vehicle.HasDriver() && CarrierDeck.IsWaiting(x.Vehicle)).ToList();
                if (free.Count > FOR_PLAYERS)
                    Man(free[0], team);
            }
        }

        private static void Man(Plane plane, int team)
        {
            // Who stands around close to the ship is the first choice.
            var pilot = ActorManager.AliveActorsOnTeam(team)
                .Where(x => x.controller is AiActorController bot && !x.IsSeated() && !x.parachuteDeployed && bot.squad != null && !bot.squad.HasPlayerLeader() && !bot.HasTarget())
                .OrderBy(x => Vector3.Distance(x.Position(), plane.Vehicle.transform.position)).FirstOrDefault();
            if (pilot == null)
                return;
            var controller = (AiActorController)pilot.controller;
            var home = ActorManager.instance.spawnPoints.OrderBy(x => x.owner == team ? 0 : 1).First();
            if (!pilot.EnterSeat(plane.Vehicle.seats[0], false, true))
                return;
            controller.squad.DropMember(controller);
            plane.Vehicle.aiType = Vehicle.AiType.Roam;
            plane.Order = new Order(Order.OrderType.Roam, home, home, true);
            SetGoal(plane, team);
            var squad = new Squad(new List<ActorController> { controller }, home, plane.Order, plane.Vehicle, 0f);
            squad.allowRequestNewOrders = false;
        }

        /// <summary>
        /// Flies to someone on the other side.
        /// </summary>
        private static void SetGoal(Plane plane, int team)
        {
            plane.NextGoal = Time.time + Random.Range(8f, 14f);
            var enemies = ActorManager.AliveActorsOnTeam(1 - team).Where(x => !x.IsSeated() || !(x.seat.vehicle is Airplane)).ToList();
            if (enemies.Count > 0)
                plane.Order.SetOverrideTargetPosition(enemies[Random.Range(0, enemies.Count)].Position());
        }
    }
}

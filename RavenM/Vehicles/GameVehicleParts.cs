using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace RavenM.Vehicles
{
    /// <summary>
    /// What our vehicles do besides driving: moving parts, carrying people and planes, and letting bots on board. Everything that
    /// can be seen follows from the position, so that it looks the same for all players.
    /// </summary>
    public class VehicleExtras : MonoBehaviour
    {
        // Only simple types, because these have to survive the copy from the prefab.
        public Vector3 halfSize;
        public bool isShip, isBig;
        /// <summary>It brings supplies, and stays away from fights</summary>
        public bool isSupply;
        /// <summary>How much it is worth in a fight, compared to a destroyer</summary>
        public float strength = 1f;
        public float boardingDistance;
        public float draft;

        public bool hasCenterOfMass;
        public Vector3 centerOfMass;

        public Transform ramp;
        public float rampClosed;
        public Transform[] radars, wheels;
        public float[] wheelRadii;

        /// <summary>0 if planes can't stand on it</summary>
        public float deckHeight;
        /// <summary>Where people stand on the lowest deck after they climbed up, on both sides</summary>
        public Vector3[] boardingSpots;
        /// <summary>Where planes stand, in the space of the ship. They look to its front.</summary>
        public Vector3[] planeSpots;
        public bool hasTakeoff;
        /// <summary>Where planes begin to roll to the front, in the space of the ship</summary>
        public Vector3 takeoffStart;
        /// <summary>A surface for the wheels of planes</summary>
        public GameObject runway;

        public Vehicle Vehicle { get; private set; }
        public bool IsRampOpen => isRampOpen;

        private const int GROUND = 1, VEHICLES = 1 << 12;
        private const float RAMP_LENGTH = 2.75f, RAMP_SPEED = 45f;

        private Rigidbody body;
        private float rampAngle, rampTarget;
        private bool isRampOpen;
        private Vector3[] exits;
        private float untilRamp, untilRiders, untilBoarding;

        // How it moved in the last step of the physics, also if another player steers it
        private Vector3 lastPosition;
        private Quaternion lastRotation;
        private Vector3 velocity;
        private float turning, speed;
        private Vector3 seenPosition;

        private readonly List<Actor> walkers = new List<Actor>();
        private readonly Dictionary<Vehicle, (Vector3 Position, float Yaw)> parked = new Dictionary<Vehicle, (Vector3, float)>();
        private readonly List<Vehicle> gone = new List<Vehicle>();

        private void Awake()
        {
            Vehicle = GetComponent<Vehicle>();
            body = GetComponent<Rigidbody>();
            if (hasCenterOfMass)
                body.centerOfMass = centerOfMass;
            // The game puts everything on the layer of vehicles.
            if (runway != null)
                runway.layer = 0;
            rampAngle = rampTarget = rampClosed;
            lastPosition = seenPosition = transform.position;
            lastRotation = transform.rotation;
        }

        #region Spots for planes

        /// <summary>
        /// Where a parked plane stands right now.
        /// </summary>
        public Vector3 PlaneSpot(int index) => transform.TransformPoint(planeSpots[index]);

        public Vector3 TakeoffStart => transform.TransformPoint(takeoffStart);

        /// <summary>The direction of the deck, for parked planes as well as for those that take off</summary>
        public Quaternion DeckRotation => transform.rotation;

        #endregion

        #region Moving parts

        private void Update()
        {
            if (Time.deltaTime <= 0f)
                return;
            float now = Vector3.Dot(transform.position - seenPosition, transform.forward) / Time.deltaTime;
            seenPosition = transform.position;
            speed = Mathf.Lerp(speed, now, 8f * Time.deltaTime);

            if (Vehicle.dead)
                return;
            foreach (var radar in radars)
                radar.Rotate(0f, 60f * Time.deltaTime, 0f, Space.Self);
            for (int i = 0; i < wheels.Length; i++)
                wheels[i].Rotate(now * Time.deltaTime / wheelRadii[i] * Mathf.Rad2Deg, 0f, 0f, Space.Self);
            if (ramp != null)
                MoveRamp();
        }

        /// <summary>
        /// The ramp opens on its own when the boat is slow and there is a beach in front of it.
        /// </summary>
        private void MoveRamp()
        {
            untilRamp -= Time.deltaTime;
            if (untilRamp <= 0f)
            {
                untilRamp = 0.3f;
                var ahead = transform.position + transform.forward * (halfSize.z + 1.5f);
                // Waits a bit longer before it closes again.
                float height = 0f;
                bool isOpen = Mathf.Abs(speed) < (isRampOpen ? 4f : 2.5f) && FindBeach(ahead, 1.3f, out height);
                if (isOpen && !isRampOpen)
                    rampTarget = Mathf.Clamp(Mathf.Asin(Mathf.Clamp((height + 0.15f - ramp.position.y) / RAMP_LENGTH, -1f, 1f)) * Mathf.Rad2Deg, -12f, 20f);
                else if (!isOpen)
                    rampTarget = rampClosed;
                isRampOpen = isOpen;
                MoveExits();
            }
            if (rampAngle == rampTarget)
                return;
            rampAngle = Mathf.MoveTowards(rampAngle, rampTarget, RAMP_SPEED * Time.deltaTime);
            ramp.localRotation = Quaternion.Euler(-rampAngle, 0f, 0f);
        }

        private static bool FindBeach(Vector3 position, float depth, out float height)
        {
            float water = WaterLevel.instance == null ? position.y : WaterLevel.GetHeight();
            bool isThere = Physics.Raycast(new Vector3(position.x, water + 5f, position.z), Vector3.down, out var hit, 5f + depth, GROUND);
            height = isThere ? hit.point.y : 0f;
            return isThere;
        }

        /// <summary>
        /// While the ramp is open, soldiers leave their seats onto the beach. Bots couldn't find the way out of the boat.
        /// </summary>
        private void MoveExits()
        {
            if (exits == null)
                exits = Vehicle.seats.ConvertAll(x => x.exitOffset).ToArray();
            for (int i = 0; i < exits.Length; i++)
            {
                var seat = Vehicle.seats[i];
                if (seat == null || !seat.CanUsePersonalWeapons())
                    continue;
                seat.exitOffset = exits[i];
                if (!isRampOpen)
                    continue;
                // Next to each other, in rows of three
                var spot = transform.position + transform.forward * (halfSize.z + 2.5f + i / 3 * 1.3f) + transform.right * (i % 3 - 1) * 1.3f;
                if (FindBeach(spot, 1.3f, out float height))
                    seat.exitOffset = seat.transform.InverseTransformPoint(new Vector3(spot.x, height + 0.1f, spot.z));
            }
        }

        #endregion

        #region On board

        private void FixedUpdate()
        {
            float step = Time.fixedDeltaTime;
            var turn = transform.rotation * Quaternion.Inverse(lastRotation);
            velocity = Vector3.Lerp(velocity, (transform.position - lastPosition) / step, 0.3f);
            turning = Mathf.Lerp(turning, Mathf.DeltaAngle(0f, turn.eulerAngles.y) * Mathf.Deg2Rad / step, 0.3f);

            if (!Vehicle.dead)
            {
                if (isShip)
                    Steady();
                if (isShip && Vehicle.seats.Count > 0)
                    BoardBots(step);
                if (isBig)
                    Carry(step, turn);
            }
            lastPosition = transform.position;
            lastRotation = transform.rotation;
        }

        /// <summary>
        /// Ships don't slide to the side like a puck, and don't bounce on the water for long.
        /// </summary>
        private void Steady()
        {
            if (!(Vehicle is Boat boat) || !boat.inWater)
                return;
            var now = body.velocity;
            var side = Vector3.ProjectOnPlane(transform.right, Vector3.up);
            body.AddForce(-side * Vector3.Dot(now, side) * 1.2f - Vector3.up * now.y * 2f, ForceMode.Acceleration);
        }

        public bool IsOnBoard(Vector3 position, float margin, float top)
        {
            var local = transform.InverseTransformPoint(position);
            return Mathf.Abs(local.x) < halfSize.x + margin && Mathf.Abs(local.z) < halfSize.z + margin && local.y > -3f && local.y < top;
        }

        public bool StandsOnMe(Vector3 position, float reach)
        {
            return Physics.Raycast(position + Vector3.up * 0.5f, Vector3.down, out var hit, reach + 0.5f, GROUND | VEHICLES) && hit.rigidbody == body;
        }

        /// <summary>
        /// The game only lets bots get in close to the middle of a vehicle, which they can't reach on a long ship.
        /// </summary>
        private void BoardBots(float step)
        {
            untilBoarding -= step;
            if (untilBoarding > 0f || ActorManager.instance == null)
                return;
            untilBoarding = 0.5f;
            foreach (var actor in ActorManager.instance.actors)
            {
                if (actor == null || actor.dead || actor.IsSeated() || !(actor.controller is AiActorController bot) || bot.targetVehicle != Vehicle)
                    continue;
                if (!actor.CanEnterSeat() || !IsOnBoard(actor.Position(), boardingDistance, halfSize.y * 2f))
                    continue;
                // Like the game does it
                bot.CancelPath();
                if (Vehicle.IsFull())
                {
                    bot.CreateRougeSquad();
                    continue;
                }
                bool canDrive = bot.squad == null || bot.squad.squadVehicle != Vehicle || bot.isSquadLeader || bot.squad.HasPlayerLeader();
                var seat = Vehicle.GetEmptySeat(canDrive);
                if (seat != null)
                    bot.EnterSeat(seat);
            }
        }

        /// <summary>
        /// Takes bots and planes on the deck along. Players are already carried by the game.
        /// </summary>
        private void Carry(float step, Quaternion turn)
        {
            untilRiders -= step;
            if (untilRiders <= 0f && ActorManager.instance != null)
            {
                untilRiders = 0.4f;
                FindRiders();
            }

            foreach (var actor in walkers)
            {
                if (actor == null || actor.dead || actor.IsSeated() || actor.fallenOver)
                    continue;
                var position = actor.Position();
                actor.movingPlatformDelta += transform.position + turn * (position - lastPosition) - position;
            }

            foreach (var ride in parked)
            {
                var other = ride.Key;
                if (other == null || other.dead || other.rigidbody == null)
                    continue;
                Hold(other, ride.Value.Position, ride.Value.Yaw, 0f);
            }
        }

        /// <summary>
        /// The speed of a place on the ship
        /// </summary>
        public Vector3 VelocityAt(Vector3 position) => velocity + Vector3.Cross(Vector3.up * turning, position - transform.position);

        /// <summary>
        /// Holds something at a spot on the deck, but lets the springs and the sea move it up and down.
        /// </summary>
        /// <param name="ahead">How fast the spot itself moves along the deck</param>
        public void Hold(Vehicle other, Vector3 place, float facing, float ahead)
        {
            var spot = transform.TransformPoint(place);
            var wanted = VelocityAt(other.transform.position) + transform.forward * ahead + Vector3.ClampMagnitude((spot - other.transform.position) * 3f, 3f + Mathf.Abs(ahead) * 0.3f);
            other.rigidbody.velocity = new Vector3(wanted.x, other.rigidbody.velocity.y, wanted.z);
            float yaw = Mathf.DeltaAngle(other.transform.eulerAngles.y, transform.eulerAngles.y + facing) * Mathf.Deg2Rad;
            var spin = other.rigidbody.angularVelocity;
            other.rigidbody.angularVelocity = new Vector3(spin.x, turning + Mathf.Clamp(yaw * 3f, -1f, 1f), spin.z);
        }

        private void FindRiders()
        {
            walkers.Clear();
            foreach (var actor in ActorManager.instance.actors)
            {
                // Those of other players follow what is sent over the network.
                if (actor != null && !actor.dead && actor.controller is AiActorController && !actor.IsSeated()
                    && IsOnBoard(actor.Position(), 1f, halfSize.y * 2f) && StandsOnMe(actor.Position(), 0.6f))
                    walkers.Add(actor);
            }

            if (deckHeight <= 0f)
                return;
            gone.Clear();
            foreach (var ride in parked)
            {
                if (!CanPark(ride.Key))
                    gone.Add(ride.Key);
            }
            foreach (var other in gone)
                parked.Remove(other);
            foreach (var other in ActorManager.instance.vehicles)
            {
                if (!parked.ContainsKey(other) && CanPark(other) && (other.rigidbody.velocity - velocity).magnitude < 2.5f)
                    parked[other] = (transform.InverseTransformPoint(other.transform.position), Mathf.DeltaAngle(transform.eulerAngles.y, other.transform.eulerAngles.y));
            }
        }

        /// <summary>
        /// Anything without a driver that stands on the deck. Whoever gets in can drive or fly away.
        /// </summary>
        private bool CanPark(Vehicle other)
        {
            return other != null && other != Vehicle && !other.dead && other.rigidbody != null && !other.HasDriver() && !other.IsWatercraft()
                && IsOnBoard(other.transform.position, 0f, deckHeight + 8f) && StandsOnMe(other.transform.position, 4f);
        }

        #endregion
    }

    /// <summary>
    /// Marks a seat where people stand, because the game puts the player's eyes at the height of someone who sits.
    /// </summary>
    public class VehicleStandingSeat : MonoBehaviour
    {
    }

    [HarmonyPatch(typeof(FpsActorController), nameof(FpsActorController.StartSeated))]
    public class VehicleStandingSeatPatch
    {
        static void Postfix(FpsActorController __instance, Seat seat)
        {
            if (seat != null && seat.GetComponent<VehicleStandingSeat>() != null)
                __instance.fpParent.fpCameraRoot.localPosition = new Vector3(0f, 1.55f, 0.1f);
        }
    }

    /// <summary>
    /// The game measures how far an explosion is from the middle of a vehicle, so most hits on a long ship would do nothing.
    /// </summary>
    [HarmonyPatch(typeof(ActorManager), nameof(ActorManager.Explode), typeof(ExplosionInfo), typeof(bool))]
    public class VehicleExplosionPatch
    {
#pragma warning disable Harmony003
        static void Postfix(ExplosionInfo info) => Hit(info);

        private static void Hit(ExplosionInfo info)
        {
            if (info.configuration == null || ActorManager.instance == null)
                return;
            float range = info.configuration.damageRange;
            foreach (var vehicle in ActorManager.instance.vehicles.ToArray())
            {
                if (vehicle == null || vehicle.dead || !vehicle.TryGetComponent(out VehicleExtras extras) || !vehicle.IsDamagedByRating(info.damageRating))
                    continue;
                var local = vehicle.transform.InverseTransformPoint(info.point);
                if (Mathf.Abs(local.x) > extras.halfSize.x + range || Mathf.Abs(local.z) > extras.halfSize.z + range || Mathf.Abs(local.y) > extras.halfSize.y * 2f + range)
                    continue;
                // The game already counted this one.
                if (Vector3.Distance(vehicle.transform.position, info.point) < range && !Physics.Linecast(info.point, vehicle.transform.position, 1))
                    continue;

                float closest = range;
                var spot = Vector3.zero;
                foreach (var collider in vehicle.colliders)
                {
                    if (collider == null || collider.isTrigger || !collider.enabled || collider.bounds.SqrDistance(info.point) >= closest * closest)
                        continue;
                    var point = collider.ClosestPoint(info.point);
                    float distance = Vector3.Distance(point, info.point);
                    if (distance < closest)
                    {
                        closest = distance;
                        spot = point;
                    }
                }
                if (closest >= range)
                    continue;
                var damage = ActorManager.EvaluateExplosionDamage(info, spot, true);
                damage.healthDamage *= vehicle.GetDamageMultiplier(info.damageRating);
                vehicle.Damage(damage);
            }
#pragma warning restore Harmony003
        }
    }

    /// <summary>
    /// Shows the gunner where the gun points and where the shot will land. Big guns shoot in an arc, which is hard to guess.
    /// </summary>
    public class VehicleGunSight : MonoBehaviour
    {
        public MountedStabilizedTurret weapon;
        public bool hasArc;

        private const int SOLID = 1 | 1 << 12;
        private GUIStyle style;
        private bool isVisible, hits;
        private Vector3 target;
        private float distance;

        private void LateUpdate()
        {
            isVisible = weapon != null && weapon.unholstered && weapon.UserIsPlayer() && weapon.configuration.muzzles.Length > 0;
            if (!isVisible)
                return;
            var muzzle = weapon.configuration.muzzles[0];
            var body = weapon.seat.vehicle.rigidbody;
            Vector3 position = muzzle.position, velocity = muzzle.forward * weapon.projectileSpeed;
            hits = false;
            float water = WaterLevel.instance == null ? float.MinValue : WaterLevel.GetHeight();
            // Long steps are precise enough, since the path between them is almost straight.
            const float STEP = 0.1f;
            for (int i = 0; i < 300 && !hits; i++)
            {
                var next = position + velocity * STEP + weapon.projectileGravity * (STEP * STEP / 2f);
                velocity += weapon.projectileGravity * STEP;
                if (Physics.Linecast(position, next, out var hit, SOLID, QueryTriggerInteraction.Ignore) && hit.rigidbody != body)
                {
                    target = hit.point;
                    hits = true;
                }
                else if (next.y < water)
                {
                    target = Vector3.Lerp(position, next, Mathf.InverseLerp(position.y, next.y, water));
                    hits = true;
                }
                position = next;
                if (!hasArc && i > 40)
                    break;
            }
            if (!hits)
                target = position;
            distance = Vector3.Distance(muzzle.position, target);
        }

        private void OnGUI()
        {
            if (!isVisible || Event.current.type != EventType.Repaint || IngameMenuUi.IsOpen())
                return;
            var camera = FpsActorController.instance.GetActiveCamera();
            if (camera == null || weapon.user == null)
                return;
            if (style == null)
                style = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.UpperCenter, fontStyle = FontStyle.Bold };

            var muzzle = weapon.configuration.muzzles[0];
            var ahead = camera.WorldToScreenPoint(muzzle.position + muzzle.forward * 1000f);
            if (ahead.z > 0f)
            {
                float x = ahead.x, y = Screen.height - ahead.y;
                // A cross with a gap in the middle
                Fill(x - 22f, y - 1f, 14f, 2f);
                Fill(x + 8f, y - 1f, 14f, 2f);
                Fill(x - 1f, y + 8f, 2f, 14f);
                if (hasArc)
                    GUI.Label(new Rect(x - 80f, y + 24f, 160f, 24f), hits ? $"{distance:0} m" : "too far", style);
            }
            if (!hasArc || !hits)
                return;
            var landing = camera.WorldToScreenPoint(target);
            if (landing.z > 0f)
            {
                float x = landing.x, y = Screen.height - landing.y;
                GUI.color = new Color(1f, 0.75f, 0.2f);
                Fill(x - 9f, y - 9f, 18f, 2f);
                Fill(x - 9f, y + 7f, 18f, 2f);
                Fill(x - 9f, y - 9f, 2f, 18f);
                Fill(x + 7f, y - 9f, 2f, 18f);
                GUI.color = Color.white;
            }
        }

        private static void Fill(float x, float y, float width, float height) => GUI.DrawTexture(new Rect(x, y, width, height), Texture2D.whiteTexture);
    }
}

using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;
using Random = UnityEngine.Random;

namespace RavenM.Vehicles
{
    /// <summary>
    /// A mounted gun that we aim, instead of the game. Bots of the game can't hit anything that is far away.
    /// </summary>
    public abstract class BotGun : MonoBehaviour
    {
        // Only simple types, because these have to survive the copy from the prefab.
        public MountedStabilizedTurret weapon;

        protected const int SOLID = 1 | 1 << 12;

        private static readonly Dictionary<ActorController, BotGun> gunners = new Dictionary<ActorController, BotGun>();
        private static readonly Dictionary<MountedStabilizedTurret, BotGun> guns = new Dictionary<MountedStabilizedTurret, BotGun>();
        private static readonly AccessTools.FieldRef<MountedStabilizedTurret, Quaternion> lookDirection =
            AccessTools.FieldRefAccess<MountedStabilizedTurret, Quaternion>("lookDirection");

        protected Vehicle vehicle;
        /// <summary>The bot who sits at the gun. Null for players, and for bots of other computers.</summary>
        protected ActorController gunner;

        /// <summary>
        /// Is this a bot whose gun we aim right now?
        /// </summary>
        public static bool TryGet(ActorController controller, out BotGun gun)
        {
            gun = null;
            return gunners.Count > 0 && gunners.TryGetValue(controller, out gun) && gun != null && gun.IsInControl;
        }

        public static bool TryGet(MountedStabilizedTurret weapon, out BotGun gun)
        {
            gun = null;
            return guns.Count > 0 && guns.TryGetValue(weapon, out gun) && gun != null && gun.IsInControl;
        }

        /// <summary>Does this turn the gun, instead of the mouse or the eyes of a bot?</summary>
        public abstract bool IsInControl { get; }

        /// <summary>Whether the bot pulls the trigger</summary>
        public abstract bool WantsToFire { get; }

        /// <summary>Where the gun points. The other players turn it to there too.</summary>
        public Vector3 Direction => Muzzle.forward;

        protected Transform Muzzle => weapon.configuration.muzzles[0];
        protected bool IsLoaded => weapon.HasLoadedAmmo() && !weapon.reloading;
        protected bool IsPlayer => weapon.unholstered && weapon.UserIsPlayer();

        protected virtual void Start()
        {
            vehicle = weapon.seat.vehicle;
            guns[weapon] = this;
        }

        protected virtual void OnDisable() => SetGunner(null);

        protected virtual void OnDestroy() => guns.Remove(weapon);

        /// <returns>Who sits at the gun</returns>
        protected Actor UpdateGunner()
        {
            var user = weapon.unholstered ? weapon.user : null;
            SetGunner(user != null && !user.dead && user.controller is AiActorController ? user.controller : null);
            return user;
        }

        protected void SetGunner(ActorController value)
        {
            if (gunner == value)
                return;
            if (!(gunner is null))
                gunners.Remove(gunner);
            gunner = value;
            if (gunner != null)
                gunners[gunner] = this;
            OnNewGunner();
        }

        protected virtual void OnNewGunner()
        {
        }

        /// <summary>
        /// The angles that the gun needs for this direction. Negative is up.
        /// </summary>
        protected void AnglesTo(Vector3 direction, out float yaw, out float pitch)
        {
            var local = weapon.bearingTransform.parent.InverseTransformDirection(direction);
            yaw = Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg;
            pitch = -Mathf.Atan2(local.y, new Vector2(local.x, local.z).magnitude) * Mathf.Rad2Deg;
        }

        protected void Turn(Vector3 direction)
        {
            Transform bearing = weapon.bearingTransform, gun = weapon.pitchTransform;
            float step = (weapon.useMaxTurnSpeed ? weapon.maxTurnSpeed : 90f) * Time.deltaTime;
            AnglesTo(direction, out float yaw, out float pitch);
            float now = Mathf.DeltaAngle(0f, bearing.localEulerAngles.y);
            // Not through the bridge behind it
            float turned = weapon.clampX.enabled ? Mathf.MoveTowards(now, Mathf.Clamp(yaw, weapon.clampX.min, weapon.clampX.max), step) : Mathf.MoveTowardsAngle(now, yaw, step);
            bearing.localEulerAngles = new Vector3(0f, turned, 0f);
            gun.localEulerAngles = new Vector3(Mathf.MoveTowardsAngle(gun.localEulerAngles.x, weapon.clampY.ClampAngle(pitch), step), 0f, 0f);
            // The game keeps the gun pointing to there when the vehicle moves.
            lookDirection(weapon) = gun.rotation;
        }
    }

    /// <summary>
    /// The guns of our ships. They hit other ships from far away, and also shell enemies on land that the team has spotted. If there is
    /// nothing like that, the gunner shoots at what they see, like in any other vehicle.
    /// </summary>
    public class ShipGun : BotGun
    {
        /// <summary>The main guns of a destroyer</summary>
        public bool isBig;
        /// <summary>How much stronger it is against small boats</summary>
        public float boatDamage = 1f;

        private const float MAX_RANGE = 1300f, SMALL_RANGE = 600f, COAST_RANGE = 1000f, SAFE_DISTANCE = 35f;

        private Vehicle ship;
        private Sighting coast;
        private Vector3 aim, error;
        private bool canReach, isFree;
        private float nextDecision, nextCheck, nextError;
        private int shots, lastAmmo, team;

        public override bool IsInControl => gunner != null && (ship != null || coast != null);

        public override bool WantsToFire => canReach && isFree && IsLoaded && Vector3.Angle(Muzzle.forward, aim) < (isBig ? 0.6f : 1.2f);

        private float Range => isBig ? MAX_RANGE : SMALL_RANGE;

        protected override void OnNewGunner()
        {
            ship = null;
            coast = null;
            canReach = false;
        }

        private void Update()
        {
            if (Time.deltaTime <= 0f || vehicle == null || ActorManager.instance == null)
                return;
            if (vehicle.dead)
            {
                SetGunner(null);
                return;
            }
            var user = UpdateGunner();
            if (gunner == null)
                return;
            team = user.team;
            if (isBig)
                Sightings.Update();

            if (weapon.ammo < lastAmmo && isBig)
            {
                shots++;
                NewError();
            }
            lastAmmo = weapon.ammo;
            if (!isBig && Time.time >= nextError)
            {
                nextError = Time.time + 0.7f;
                shots++;
                NewError();
            }

            if (Time.time >= nextDecision)
            {
                nextDecision = Time.time + Random.Range(1f, 1.6f);
                Decide();
            }
            UpdateAim();
        }

        private void LateUpdate()
        {
            if (Time.deltaTime > 0f && vehicle != null && !vehicle.dead && IsInControl && canReach)
                Turn(aim);
        }

        #region Targets

        private void Decide()
        {
            Vehicle best = null;
            float most = 0f;
            foreach (var other in Fleet.Enemies(team))
            {
                float distance = Vector3.Distance(other.transform.position, transform.position);
                if (distance > Range || !IsInArc(HullOf(other)))
                    continue;
                bool isLarge = Fleet.IsLarge(other);
                // Shells for the big ones, and the fast guns for boats
                float value = (isBig == isLarge ? 1f : 0.4f) / (distance + 150f);
                if (other == Fleet.TargetOf(vehicle))
                    value *= 1.5f;
                if (other == ship)
                    value *= 1.3f;
                if (value <= most || !IsClear(HullOf(other), other.rigidbody))
                    continue;
                most = value;
                best = other;
            }
            Sighting place = null;
            if (best == null && isBig)
            {
                float closest = COAST_RANGE;
                foreach (var report in Sightings.Of(team))
                {
                    float distance = Vector3.Distance(report.Position, transform.position);
                    if (distance >= closest || distance < 40f || !IsInArc(report.Position) || !IsSafe(report.Position) || !IsClear(report.Position + Vector3.up, null))
                        continue;
                    closest = distance;
                    place = report;
                }
            }
            if (best == ship && place == coast)
                return;
            ship = best;
            coast = place;
            shots = 0;
            canReach = false;
            nextCheck = 0f;
            NewError();
        }

        private static Vector3 HullOf(Vehicle other)
        {
            return other.transform.position + Vector3.up * (other.TryGetComponent(out VehicleExtras extras) ? extras.deckHeight > 0f ? 5f : extras.isBig ? 2.5f : 0.8f : 0.8f);
        }

        private bool IsInArc(Vector3 point)
        {
            AnglesTo(point - Muzzle.position, out float yaw, out _);
            return !weapon.clampX.enabled || yaw > weapon.clampX.min && yaw < weapon.clampX.max;
        }

        private bool IsSafe(Vector3 point)
        {
            foreach (var friend in ActorManager.AliveActorsOnTeam(team))
            {
                if (friend != null && (friend.Position() - point).sqrMagnitude < SAFE_DISTANCE * SAFE_DISTANCE)
                    return false;
            }
            return true;
        }

        /// <summary>
        /// Does nothing stand in the way of the shell, like an island or an own ship?
        /// </summary>
        private bool IsClear(Vector3 point, Rigidbody wanted)
        {
            if (!Solve(point, out var direction, out float time))
                return false;
            var from = Muzzle.position;
            const int STEPS = 8;
            for (int i = 1; i <= STEPS; i++)
            {
                float t = time * i / STEPS * 0.98f;
                var to = Muzzle.position + direction * weapon.projectileSpeed * t + weapon.projectileGravity * (t * t / 2f);
                if (Physics.Linecast(from, to, out var hit, SOLID, QueryTriggerInteraction.Ignore) && hit.rigidbody != vehicle.rigidbody)
                    return wanted != null && hit.rigidbody == wanted || wanted == null && (hit.point - point).sqrMagnitude < 15f * 15f;
                from = to;
            }
            return true;
        }

        #endregion

        #region Aiming

        private void NewError()
        {
            var target = ship != null ? ship.transform.position : coast != null ? coast.Position : transform.position;
            float distance = Vector3.Distance(target, transform.position);
            // Against something small they have to take more care, because there is less to hit.
            bool isSmall = ship != null && !Fleet.IsLarge(ship);
            float size = isSmall ? 1.2f + distance * (isBig ? 0.018f : 0.01f) : 3f + distance * (isBig ? 0.035f : 0.02f);
            size *= Mathf.Max(0.45f, 1f - shots * 0.1f);
            error = Random.insideUnitSphere * size;
            // Too high or too low misses a ship a lot more than too far to the side.
            error.y *= 0.35f;
        }

        /// <summary>
        /// The flat arc to a point.
        /// </summary>
        private bool Solve(Vector3 point, out Vector3 direction, out float time)
        {
            var offset = point - Muzzle.position;
            var flat = offset.ToGround();
            float distance = Mathf.Max(1f, flat.magnitude), speed = weapon.projectileSpeed, gravity = Mathf.Max(0.01f, -weapon.projectileGravity.y), square = speed * speed;
            float root = square * square - gravity * (gravity * distance * distance + 2f * offset.y * square);
            direction = offset.normalized;
            time = distance / speed;
            if (root < 0f)
                return false;
            float angle = Mathf.Atan((square - Mathf.Sqrt(root)) / (gravity * distance));
            direction = flat / distance * Mathf.Cos(angle) + Vector3.up * Mathf.Sin(angle);
            time = distance / (speed * Mathf.Cos(angle));
            return true;
        }

        private void UpdateAim()
        {
            if (ship != null && (ship.dead || ship.ownerTeam == team) || coast != null && (coast.Enemy == null || coast.Enemy.dead || coast.Age > Sightings.LIFETIME))
            {
                ship = null;
                coast = null;
                nextDecision = 0f;
            }
            if (ship == null && coast == null)
            {
                canReach = false;
                return;
            }
            var point = ship != null ? HullOf(ship) : coast.Position;
            canReach = Solve(point + error, out aim, out float time);
            if (ship != null)
                canReach &= Solve(point + error + Fleet.VelocityOf(ship) * time, out aim, out time);
            AnglesTo(aim, out float yaw, out float pitch);
            canReach &= (!weapon.clampX.enabled || yaw > weapon.clampX.min && yaw < weapon.clampX.max) && pitch > weapon.clampY.min && pitch < weapon.clampY.max;
            if (Time.time < nextCheck)
                return;
            nextCheck = Time.time + 0.5f;
            isFree = IsClear(point, ship != null ? ship.rigidbody : null) && (coast == null || IsSafe(point));
        }

        #endregion
    }

    /// <summary>
    /// One attack boat must not sink a warship on its own. The game's armor does nothing against rockets, which are what attack boats have.
    /// </summary>
    [HarmonyPatch(typeof(Vehicle), nameof(Vehicle.Damage))]
    public class ShipArmorPatch
    {
        private const float ARMOR = 0.25f;

        // Damage that another player sent has no weapon, and is already right.
#pragma warning disable Harmony003
        static void Prefix(Vehicle __instance, ref DamageInfo info)
        {
            if (!(__instance is Boat) || info.healthDamage <= 0f || !(info.sourceWeapon is MountedWeapon weapon) || weapon.seat == null || !(weapon.seat.vehicle is Boat attacker))
                return;
            if (IsWarship(__instance))
            {
                if (!IsBig(attacker))
                    info.healthDamage *= ARMOR;
            }
            else if (!IsBig(__instance) && weapon.TryGetComponent(out ShipGun gun))
            {
                info.healthDamage *= gun.boatDamage;
            }
        }
#pragma warning restore Harmony003

        private static bool IsBig(Vehicle ship) => ship.TryGetComponent(out VehicleExtras extras) && extras.isBig;

        private static bool IsWarship(Vehicle ship) => ship.TryGetComponent(out VehicleExtras extras) && extras.isBig && !extras.isSupply;
    }

    /// <summary>
    /// Bots at our guns don't shoot at what they see themselves, like they would in a tank.
    /// </summary>
    [HarmonyPatch(typeof(AiActorController), nameof(AiActorController.WantsToFire))]
    public class BotGunFirePatch
    {
        static void Postfix(AiActorController __instance, ref bool __result)
        {
            if (BotGun.TryGet(__instance, out var gun))
                __result = gun.WantsToFire;
        }
    }

    /// <summary>
    /// The other players get to know the direction of the gun through this.
    /// </summary>
    [HarmonyPatch(typeof(AiActorController), nameof(AiActorController.FacingDirection))]
    public class BotGunDirectionPatch
    {
        static void Postfix(AiActorController __instance, ref Vector3 __result)
        {
            if (BotGun.TryGet(__instance, out var gun))
                __result = gun.Direction;
        }
    }

    [HarmonyPatch(typeof(MountedStabilizedTurret), "GetInput")]
    public class BotGunInputPatch
    {
        static bool Prefix(MountedStabilizedTurret __instance, ref Vector2 __result)
        {
            if (!BotGun.TryGet(__instance, out _))
                return true;
            __result = Vector2.zero;
            return false;
        }
    }
}

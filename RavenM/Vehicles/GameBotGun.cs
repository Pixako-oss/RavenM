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

    public enum GunState
    {
        Ready,
        Loading,
        Turning,
        /// <summary>The ship is in the way, or the target is too far away</summary>
        CantReach,
    }

    /// <summary>
    /// The guns of our ships. They hit other ships from far away, and also shell enemies on land that the team has spotted. If there is
    /// nothing like that, the gunner shoots at what they see, like in any other vehicle. Main guns also work without a gunner, then
    /// the driver of the ship has them.
    /// </summary>
    public class ShipGun : BotGun
    {
        /// <summary>A gun for shells, not a fast one</summary>
        public bool isBig;
        /// <summary>The main guns of a battleship, which reach farther</summary>
        public bool isHeavy;
        /// <summary>How much stronger it is against small boats</summary>
        public float boatDamage = 1f;

        /// <summary>The driver of the ship can use it</summary>
        public bool isMain;
        /// <summary>How long a gun waits for the next shot before it replaces the shells that it has fired</summary>
        private const float IDLE_TIME = 5f;
        private const float HEAVY_RANGE = 1600f, MAX_RANGE = 1300f, SMALL_RANGE = 600f, COAST_RANGE = 1000f, SAFE_DISTANCE = 35f;

        private Vehicle ship;
        private Sighting coast;
        private Vector3 aim, error;
        private bool canReach, isFree;
        private float nextDecision, nextCheck, nextError;
        private int shots, lastAmmo, team;

        private ShipBattery battery;
        private AudioSource sound;
        /// <summary>Who uses the gun right now, from its seat or from the bridge</summary>
        private Actor shooter;
        /// <summary>A player on the bridge aims it</summary>
        private bool isOrdered;
        private float lastShot, silentAt;

        public override bool IsInControl => gunner != null && (isOrdered || HasTarget);

        public override bool WantsToFire => canReach && (isOrdered ? battery.IsFiring : isFree) && IsLoaded && IsAligned && !IsOwnShipAhead();

        public bool HasTarget => ship != null || coast != null;
        /// <summary>The point that it shoots at</summary>
        public Vector3 Target { get; private set; }
        public bool IsManned => weapon.seat != null && weapon.seat.IsOccupied();
        /// <summary>Does it listen to the player on the bridge?</summary>
        public bool IsForDriver => !IsManned || weapon.seat.occupant.controller is AiActorController;
        public GunState State => !canReach && isOrdered ? GunState.CantReach : !IsLoaded ? GunState.Loading : !IsAligned || !isOrdered ? GunState.Turning : GunState.Ready;

        private bool IsAligned => Vector3.Angle(Muzzle.forward, aim) < (isBig ? 0.6f : 1.2f);

        private float Range => isHeavy ? HEAVY_RANGE : isBig ? MAX_RANGE : SMALL_RANGE;

        protected override void Start()
        {
            base.Start();
            battery = vehicle.GetComponent<ShipBattery>();
            sound = GetComponent<AudioSource>();
        }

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
            FindShooter();
            if (silentAt > 0f && Time.time >= silentAt)
            {
                silentAt = 0f;
                sound.Stop();
            }
            if (weapon.ammo < lastAmmo)
            {
                lastShot = Time.time;
                if (isBig)
                {
                    shots++;
                    NewError();
                }
            }
            lastAmmo = weapon.ammo;
            if (shooter == null)
                return;
            team = shooter.team;
            if (!IsManned && !weapon.reloading && !weapon.AmmoFull() && (!weapon.HasLoadedAmmo() || Time.time - lastShot > IDLE_TIME))
                weapon.Reload(true);
            if (isOrdered)
            {
                ship = null;
                coast = null;
                Target = battery.Aim;
                canReach = Solve(Target, out aim, out _) && IsInReach(aim);
                return;
            }

            if (isBig)
                Sightings.Update();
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
            if (Time.deltaTime <= 0f || vehicle == null || vehicle.dead || shooter == null)
                return;
            // As far as possible for a player, so that they see what is in the way.
            if (isOrdered || HasTarget && canReach)
                Turn(aim);
            if (gunner != null || battery.IsRemote)
                return;
            if (WantsToFire && weapon.CanFire())
                FireFor(shooter);
            else if (weapon.configuration.auto && !WantsToFire)
                weapon.StopFire();
        }

        #region From the bridge

        private void FindShooter()
        {
            var user = UpdateGunner();
            var driver = isMain && battery != null ? battery.Driver : null;
            var now = gunner != null ? user : null;
            isOrdered = false;
            if (driver != null && battery.IsAimed)
            {
                if (!IsManned)
                    now = driver;
                isOrdered = !IsManned || gunner != null && battery.HasOrders && user.team == driver.team;
            }
            else if (driver != null && battery.IsBot && !IsManned)
            {
                now = driver;
            }
            if (now == shooter)
                return;
            if (weapon.configuration.auto && !IsManned)
                weapon.StopFire();
            shooter = now;
            OnNewGunner();
        }

        /// <summary>
        /// The game only lets people shoot with the weapon in front of them. This is without a user, but the hits still count for the driver.
        /// </summary>
        private void FireFor(Actor driver)
        {
            weapon.killCredit = driver;
            weapon.Fire(Muzzle.forward, true, true);
            // The next shell doesn't need another click.
            if (!weapon.configuration.auto)
                weapon.StopFire();
        }

        /// <summary>
        /// Is a part of this ship right in front of the barrels?
        /// </summary>
        private bool IsOwnShipAhead()
        {
            return Physics.Raycast(Muzzle.position, Muzzle.forward, out var hit, 80f, SOLID, QueryTriggerInteraction.Ignore) && hit.rigidbody == vehicle.rigidbody;
        }

        public float DistanceToMuzzle(Vector3 position) => Vector3.Distance(Muzzle.position, position);

        /// <summary>
        /// Fire and noise of a shot that came over the network.
        /// </summary>
        public void ShowShot(Vector3 position)
        {
            var muzzle = weapon.configuration.muzzles[0];
            foreach (var other in weapon.configuration.muzzles)
            {
                if ((other.position - position).sqrMagnitude < (muzzle.position - position).sqrMagnitude)
                    muzzle = other;
            }
            var flash = muzzle.GetComponentInChildren<ParticleSystem>();
            if (flash != null)
                flash.Play(true);
            if (sound == null)
                return;
            if (weapon.fireClips.Length > 0)
                sound.PlayOneShot(weapon.fireClips[Random.Range(0, weapon.fireClips.Length)]);
            else if (!weapon.configuration.auto)
                sound.Play();
            else
            {
                // The noise of fast guns goes on until somebody stops it.
                if (!sound.isPlaying)
                    sound.Play();
                silentAt = Time.time + 0.4f;
            }
        }

        /// <summary>
        /// Where to aim to hit a moving ship.
        /// </summary>
        public Vector3 LeadFor(Vehicle other)
        {
            var point = HullOf(other);
            Solve(point, out _, out float time);
            Solve(point + Fleet.VelocityOf(other) * time, out _, out time);
            return point + Fleet.VelocityOf(other) * time;
        }

        #endregion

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
                float value = Suits(other) / (distance + 150f);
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

        /// <summary>
        /// Shells for the big ones, and the fast guns for boats. The heavy guns are too slow for anything small, and everybody else does
        /// little to a ship that is much stronger.
        /// </summary>
        private float Suits(Vehicle other)
        {
            if (!Fleet.IsLarge(other))
                return isHeavy ? 0.12f : isBig ? 0.4f : 1f;
            if (!isBig)
                return 0.4f;
            float strength = Fleet.StrengthOf(other);
            return isHeavy ? 0.7f + 0.3f * strength : 1f;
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

        private bool IsInReach(Vector3 direction)
        {
            AnglesTo(direction, out float yaw, out float pitch);
            return (!weapon.clampX.enabled || yaw > weapon.clampX.min && yaw < weapon.clampX.max) && pitch > weapon.clampY.min && pitch < weapon.clampY.max;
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
            Target = point + error;
            canReach = Solve(Target, out aim, out float time);
            if (ship != null)
            {
                Target += Fleet.VelocityOf(ship) * time;
                canReach &= Solve(Target, out aim, out _);
            }
            canReach &= IsInReach(aim);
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

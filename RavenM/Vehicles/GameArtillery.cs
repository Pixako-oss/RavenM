using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using UnityEngine;
using Random = UnityEngine.Random;

namespace RavenM.Vehicles
{
    /// <summary>
    /// An enemy that someone of the team has seen, and where that was.
    /// </summary>
    public class Sighting
    {
        public Actor Enemy;
        public Vector3 Position, Velocity;
        public float Time;

        public float Age => UnityEngine.Time.time - Time;
    }

    /// <summary>
    /// What the soldiers of each team report to their artillery. Everyone's game works this out on its own, because it only needs to
    /// know where people are and where they look. It does nothing as long as there is no artillery.
    /// </summary>
    public static class Sightings
    {
        /// <summary>A report is worth nothing after this many seconds.</summary>
        public const float LIFETIME = 15f;

        private const float CYCLE = 0.5f;
        private const float SIGHT_RANGE = 300f, VEHICLE_SIGHT_RANGE = 600f;
        private const float MIN_VIEW = 0.25f;

        private static readonly Dictionary<Actor, Sighting>[] reports = { new Dictionary<Actor, Sighting>(), new Dictionary<Actor, Sighting>() };
        private static readonly List<Actor> old = new List<Actor>();
        private static int frame = -1, next;
        private static float waiting;

        /// <summary>
        /// The enemies that this team knows about.
        /// </summary>
        public static IEnumerable<Sighting> Of(int team) => team == 0 || team == 1 ? reports[team].Values : Enumerable.Empty<Sighting>();

        /// <summary>
        /// Is called by each artillery, but only works once per frame.
        /// </summary>
        public static void Update()
        {
            var manager = ActorManager.instance;
            if (frame == Time.frameCount || manager == null || manager.actorCanHearEnemy == null || manager.actors.Count == 0)
                return;
            frame = Time.frameCount;

            foreach (var team in reports)
            {
                old.Clear();
                foreach (var report in team)
                {
                    if (report.Key == null || report.Key.dead || report.Value.Age > LIFETIME)
                        old.Add(report.Key);
                }
                foreach (var enemy in old)
                    team.Remove(enemy);
            }

            // A few people per frame, so that it doesn't matter how many bots there are.
            waiting = Mathf.Min(waiting + manager.actors.Count * Time.deltaTime / CYCLE, manager.actors.Count);
            for (; waiting >= 1f; waiting--)
            {
                next = (next + 1) % manager.actors.Count;
                Look(manager.actors[next]);
            }
        }

        private static void Look(Actor enemy)
        {
            if (enemy == null || enemy.dead || enemy.team != 0 && enemy.team != 1 || enemy.parachuteDeployed)
                return;
            bool isInVehicle = enemy.IsSeated();
            // Shells can't hit those.
            if (isInVehicle && enemy.seat.vehicle.IsAircraft())
                return;
            int team = 1 - enemy.team;
            float range = isInVehicle || enemy.IsHighlighted() ? VEHICLE_SIGHT_RANGE : SIGHT_RANGE;
            var position = enemy.Position();
            foreach (var soldier in ActorManager.AliveActorsOnTeam(team))
            {
                // The game already knows who has a free view at whom.
                if (soldier == null || soldier.controller == null || !ActorManager.ActorsCanSeeEachOther(soldier, enemy))
                    continue;
                var offset = position - soldier.Position();
                float distance = offset.magnitude;
                if (distance > range || distance > 10f && Vector3.Dot(soldier.controller.FacingDirection().normalized, offset / distance) < MIN_VIEW)
                    continue;
                // The artillery relies on others.
                if (soldier.IsSeated() && ArtilleryGun.IsArtillery(soldier.seat.vehicle))
                    continue;
                if (!reports[team].TryGetValue(enemy, out var report))
                    reports[team][enemy] = report = new Sighting { Enemy = enemy };
                report.Position = position;
                report.Velocity = enemy.Velocity();
                report.Time = Time.time;
                return;
            }
        }
    }

    /// <summary>
    /// The gun of the mobile artillery. It bombs enemies that the team has seen, in a high arc over everything in between. Bots do
    /// that on their own and stay behind the front. A player can let it turn to one of these enemies.
    /// </summary>
    public class ArtilleryGun : MonoBehaviour
    {
        public const float GRAVITY = 2f;
        public const int CHARGES = 22;

        /// <summary>
        /// Like a real one, it uses less powder for a closer target. Otherwise it could only shoot flat at anything that isn't very far away.
        /// </summary>
        public static float SpeedOf(int charge) => 55f * Mathf.Pow(1.055f, charge);

        // Only simple types, because these have to survive the copy from the prefab.
        public MountedStabilizedTurret weapon;
        /// <summary>The same shell with different speeds, from slow to fast</summary>
        public GameObject[] charges;

        private const float MIN_RANGE = 150f, MAX_RANGE = 1000f;
        private const float MIN_ANGLE = 42f, MAX_ANGLE = 65f;
        /// <summary>No teammate may be this close to the target.</summary>
        private const float SAFE_DISTANCE = 35f;
        /// <summary>The artillery stops this far from the front, or a bit closer if something is in the way of its shells.</summary>
        private const float FRONT_DISTANCE = 350f, CLOSEST_FRONT_DISTANCE = 180f;
        private const float DANGER_DISTANCE = 130f;
        private const float AIM_PRECISION = 0.5f;
        private const int SOLID = 1 | 1 << 12;

        private static readonly Dictionary<ActorController, ArtilleryGun> gunners = new Dictionary<ActorController, ArtilleryGun>();
        private static readonly HashSet<Vehicle> vehicles = new HashSet<Vehicle>();
        private static readonly AccessTools.FieldRef<MountedStabilizedTurret, Quaternion> lookDirection =
            AccessTools.FieldRefAccess<MountedStabilizedTurret, Quaternion>("lookDirection");

        private Vehicle vehicle;
        private ActorController gunner;
        private float gravity;
        private int team = -1;

        // What it shoots at
        private Sighting target;
        private Vector3 error, aim;
        private bool canReach, isSafe, isReady;
        private float flightTime;
        private float nextCheck, nextDecision, aimingSince;
        private int shots, lastAmmo;
        private Actor lastEnemy;

        // Where it goes
        private Vector3 start;
        private float drivingSince = -1f, nextDriving, retreatUntil, nextRetreat;

        public static bool IsArtillery(Vehicle vehicle) => vehicle != null && vehicles.Contains(vehicle);

        /// <summary>
        /// Is this a bot at the gun of an artillery?
        /// </summary>
        public static bool TryGet(ActorController controller, out ArtilleryGun gun)
        {
            gun = null;
            return gunners.Count > 0 && gunners.TryGetValue(controller, out gun) && gun != null;
        }

        /// <summary>Does this turn the gun, instead of the mouse or the eyes of a bot?</summary>
        public bool IsInControl => gunner != null || target != null && IsPlayer;

        /// <summary>Where the gun points. The other players turn it to there too.</summary>
        public Vector3 Direction => Muzzle.forward;

        /// <summary>Whether the bot pulls the trigger</summary>
        public bool WantsToFire => isReady && weapon.HasLoadedAmmo() && !weapon.reloading;

        private Transform Muzzle => weapon.configuration.muzzles[0];
        private bool IsPlayer => weapon.unholstered && weapon.UserIsPlayer();

        private void Start()
        {
            vehicle = weapon.seat.vehicle;
            vehicles.RemoveWhere(x => x == null);
            vehicles.Add(vehicle);
            gravity = Physics.gravity.magnitude * GRAVITY;
            start = vehicle.transform.position;
            lastAmmo = weapon.ammo;
        }

        private void OnDisable() => SetGunner(null);

        private void OnDestroy() => vehicles.Remove(vehicle);

        private void SetGunner(ActorController value)
        {
            if (gunner == value)
                return;
            if (!(gunner is null))
                gunners.Remove(gunner);
            gunner = value;
            if (gunner != null)
                gunners[gunner] = this;
            SetTarget(null);
        }

        private void SetCharge(int charge)
        {
            var shell = charges[charge];
            if (weapon.configuration.projectilePrefab == shell)
                return;
            weapon.configuration.projectilePrefab = shell;
            weapon.projectileSpeed = SpeedOf(charge);
        }

        private void SetTarget(Sighting value)
        {
            var enemy = value?.Enemy;
            if (enemy != null && enemy != lastEnemy)
            {
                shots = 0;
                lastEnemy = enemy;
            }
            target = value;
            canReach = isReady = false;
            aimingSince = Time.time;
            nextCheck = 0f;
            NewError();
            if (value == null)
                SetCharge(charges.Length - 1);
        }

        /// <summary>
        /// The first shot of a bot is often a bit off. Then it corrects.
        /// </summary>
        private void NewError()
        {
            if (target == null || gunner == null)
            {
                error = Vector3.zero;
                return;
            }
            var offset = Random.insideUnitCircle * (5f + Distance(target.Position) * 0.015f) * Mathf.Max(0.4f, 1f - shots * 0.2f);
            error = new Vector3(offset.x, 0f, offset.y);
        }

        private float Distance(Vector3 position) => (position - vehicle.transform.position).ToGround().magnitude;

        private void Update()
        {
            if (Time.deltaTime <= 0f || vehicle == null || vehicle.dead || ActorManager.instance == null)
            {
                SetGunner(null);
                return;
            }
            Sightings.Update();

            var user = weapon.unholstered ? weapon.user : null;
            SetGunner(user != null && !user.dead && user.controller is AiActorController ? user.controller : null);
            bool isPlayer = user != null && IsPlayer;
            if (user != null)
                team = user.team;
            if (!isPlayer && gunner == null && target != null)
                SetTarget(null);

            if (weapon.ammo < lastAmmo)
            {
                shots++;
                isReady = false;
                aimingSince = Time.time;
                NewError();
            }
            lastAmmo = weapon.ammo;

            if (isPlayer)
                ReadKeys();
            else if (gunner != null && Time.time >= nextDecision)
                Decide();
            if (target != null)
                UpdateAim();

            if (Time.time >= nextDriving)
            {
                nextDriving = Time.time + 0.4f;
                Drive();
            }
        }

        #region Aiming

        /// <summary>
        /// How to hit this point from above: the direction of the gun, the strength of the charge and the seconds until it lands.
        /// </summary>
        private bool Solve(Vector3 point, out Vector3 direction, out int charge, out float time)
        {
            var offset = point - Muzzle.position;
            var flat = offset.ToGround();
            float distance = flat.magnitude;
            direction = Vector3.up;
            time = 0f;
            charge = charges.Length - 1;
            if (distance < 1f)
                return false;
            flat /= distance;
            // On a slope the gun can't go up as far.
            var hull = Vector3.ProjectOnPlane(flat, weapon.bearingTransform.parent.up).normalized;
            float highest = Mathf.Min(MAX_ANGLE, -weapon.clampY.min - 1f + Mathf.Asin(Mathf.Clamp(hull.y, -1f, 1f)) * Mathf.Rad2Deg);

            // The strongest one that works has the steepest arc.
            for (; charge >= 0; charge--)
            {
                float speed = SpeedOf(charge), square = speed * speed;
                float root = square * square - gravity * (gravity * distance * distance + 2f * offset.y * square);
                if (root < 0f)
                    return false;
                float angle = Mathf.Atan2(square + Mathf.Sqrt(root), gravity * distance);
                if (angle * Mathf.Rad2Deg > highest)
                    continue;
                if (angle * Mathf.Rad2Deg < MIN_ANGLE)
                    return false;
                direction = flat * Mathf.Cos(angle) + Vector3.up * Mathf.Sin(angle);
                time = distance / (speed * Mathf.Cos(angle));
                return true;
            }
            return false;
        }

        /// <summary>
        /// Is there nothing in the way, like a roof or a tall building?
        /// </summary>
        private bool IsFree(Vector3 direction, float speed, float time)
        {
            const float STEP = 0.25f;
            var from = Muzzle.position;
            var velocity = direction * speed;
            // Whatever is right above the target gets hit instead, which is close enough.
            float end = time - Mathf.Min(1f, time * 0.15f);
            for (float t = STEP; t < end; t += STEP)
            {
                var to = Muzzle.position + velocity * t + Vector3.down * (gravity * t * t / 2f);
                if (IsBlocked(from, to))
                    return false;
                from = to;
            }
            return true;
        }

        private bool IsBlocked(Vector3 from, Vector3 to)
        {
            return Physics.Linecast(from, to, out var hit, SOLID, QueryTriggerInteraction.Ignore) && hit.rigidbody != vehicle.rigidbody;
        }

        /// <summary>
        /// Where the enemy probably is when the shell lands. Nobody can be sure about it, so this is careful.
        /// </summary>
        private static Vector3 Predict(Sighting report, float time)
        {
            return report.Position + Vector3.ClampMagnitude(report.Velocity.ToGround() * Mathf.Min(time, 8f) * 0.6f, 50f);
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

        private bool IsInRange(Sighting report)
        {
            float distance = Distance(report.Position);
            return distance > MIN_RANGE && distance < MAX_RANGE;
        }

        private bool CanBomb(Sighting report)
        {
            return IsInRange(report) && Solve(Predict(report, 0f), out var direction, out int charge, out float time) && IsFree(direction, SpeedOf(charge), time);
        }

        private void UpdateAim()
        {
            if (target.Enemy == null || target.Enemy.dead || target.Age > Sightings.LIFETIME || gunner != null && !IsInRange(target))
            {
                SetTarget(null);
                nextDecision = 0f;
                return;
            }
            canReach = Solve(Predict(target, flightTime) + error, out aim, out int charge, out flightTime);
            if (canReach)
                SetCharge(charge);
            if (Time.time >= nextCheck)
            {
                nextCheck = Time.time + 0.25f;
                isSafe = IsSafe(Predict(target, flightTime));
            }
            isReady = canReach && isSafe && Vector3.Angle(Muzzle.forward, aim) < AIM_PRECISION && vehicle.rigidbody.velocity.sqrMagnitude < 1f;
        }

        private void LateUpdate()
        {
            if (!IsInControl || Time.deltaTime <= 0f || vehicle == null || vehicle.dead)
                return;
            var direction = target != null && canReach ? aim : RestDirection();
            Turn(direction);
        }

        private Vector3 RestDirection()
        {
            // A player keeps what they have. A bot looks to where enemies could be.
            if (gunner == null)
                return Muzzle.forward;
            var flat = vehicle.transform.forward.ToGround();
            if (FindFront(out var front))
                flat = (front - vehicle.transform.position).ToGround();
            return flat.normalized + Vector3.up * 0.7f;
        }

        private void Turn(Vector3 direction)
        {
            Transform bearing = weapon.bearingTransform, pitch = weapon.pitchTransform;
            float step = weapon.maxTurnSpeed * Time.deltaTime;
            var local = bearing.parent.InverseTransformDirection(direction);
            float yaw = Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg;
            float up = -Mathf.Atan2(local.y, new Vector2(local.x, local.z).magnitude) * Mathf.Rad2Deg;
            bearing.localEulerAngles = new Vector3(0f, Mathf.MoveTowardsAngle(bearing.localEulerAngles.y, yaw, step), 0f);
            pitch.localEulerAngles = new Vector3(Mathf.MoveTowardsAngle(pitch.localEulerAngles.x, weapon.clampY.ClampAngle(up), step), 0f, 0f);
            // The game keeps the gun pointing to there when the vehicle moves.
            lookDirection(weapon) = pitch.rotation;
        }

        #endregion

        #region Bots

        /// <summary>
        /// Picks the spot where a shell does the most.
        /// </summary>
        private void Decide()
        {
            nextDecision = Time.time + 1f;
            // Something must be wrong if it takes this long.
            bool isStuck = target != null && Time.time - aimingSince > 15f;
            if (target != null && !isStuck && canReach && isSafe && shots < 4 && lastAmmo > 0)
                return;

            var reports = Sightings.Of(team).Where(IsInRange).ToList();
            var best = reports.Where(x => !isStuck && shots < 4 || x != target).OrderByDescending(x => ValueOf(x, reports)).Take(6)
                .FirstOrDefault(x => IsSafe(Predict(x, 8f)) && CanBomb(x));
            if (best != target || shots >= 4)
            {
                shots = 0;
                SetTarget(best);
            }
        }

        private float ValueOf(Sighting report, List<Sighting> reports)
        {
            // Groups, vehicles, and those that don't run away
            float value = reports.Count(x => (x.Position - report.Position).sqrMagnitude < 15f * 15f);
            if (report.Enemy.IsSeated())
                value += 2f;
            value -= Mathf.Min(report.Velocity.magnitude, 15f) * 0.15f;
            value -= report.Age * 0.1f;
            return value - Distance(report.Position) * 0.001f;
        }

        /// <summary>
        /// The closest place that doesn't belong to the team.
        /// </summary>
        private bool FindFront(out Vector3 position)
        {
            position = default;
            float closest = float.MaxValue;
            foreach (var spawn in ActorManager.instance.spawnPoints)
            {
                if (spawn == null || !spawn.gameObject.activeInHierarchy || spawn.owner == team)
                    continue;
                float distance = Distance(spawn.transform.position);
                if (distance < closest)
                {
                    closest = distance;
                    position = spawn.transform.position;
                }
            }
            return closest < float.MaxValue;
        }

        /// <summary>
        /// The squad still gets its orders from the game, and drives to the front as usual. This stops it before it gets there, and brings
        /// it back when enemies come close.
        /// </summary>
        private void Drive()
        {
            var driver = vehicle.seats[0].occupant;
            if (driver == null || driver.dead || !(driver.controller is AiActorController bot))
            {
                drivingSince = -1f;
                return;
            }
            team = driver.team;
            var squad = bot.squad;
            // Players decide on their own where their squad goes.
            if (squad == null || squad.HasPlayerLeader() || !bot.isSquadLeader)
                return;
            if (drivingSince < 0f)
                drivingSince = Time.time;

            Sighting closest = null;
            float danger = float.MaxValue;
            foreach (var report in Sightings.Of(team))
            {
                float distance = Distance(report.Position);
                if (distance < danger)
                {
                    danger = distance;
                    closest = report;
                }
            }
            if (danger < DANGER_DISTANCE && Time.time >= nextRetreat)
                Retreat(squad, closest.Position, danger);
            if (Time.time < retreatUntil && bot.HasPath())
                return;

            // Makes room for the next vehicle first.
            if (Distance(start) < 20f && Time.time - drivingSince < 12f)
                return;
            bool stays = target != null && canReach;
            if (!stays)
            {
                float front = FindFront(out var position) ? Distance(position) : float.MaxValue;
                stays = front < CLOSEST_FRONT_DISTANCE || front < FRONT_DISTANCE && HasSky(position);
            }
            if (stays)
                vehicle.SignalHalt(true);
        }

        private bool HasSky(Vector3 front)
        {
            var direction = (front - vehicle.transform.position).ToGround().normalized + Vector3.up * 1.5f;
            var from = vehicle.transform.position + Vector3.up * 2.5f;
            return !IsBlocked(from, from + direction.normalized * 80f);
        }

        private void Retreat(Squad squad, Vector3 enemy, float distance)
        {
            nextRetreat = Time.time + 10f;
            var toEnemy = (enemy - vehicle.transform.position).ToGround().normalized;
            var place = ActorManager.instance.spawnPoints
                .Where(x => x != null && x.gameObject.activeInHierarchy && x.owner == team && (x.transform.position - enemy).ToGround().magnitude > distance + 80f
                    && Vector3.Dot((x.transform.position - vehicle.transform.position).ToGround().normalized, toEnemy) < 0.3f)
                .OrderBy(x => Distance(x.transform.position)).FirstOrDefault();
            if (place == null)
                return;
            squad.MoveTo(place.RandomPositionInCaptureZone());
            retreatUntil = Time.time + 25f;
        }

        #endregion

        #region Players

        private const SteelInput.KeyBinds NEXT_TARGET = SteelInput.KeyBinds.Reload, FREE_AIM = SteelInput.KeyBinds.FireMode;

        private readonly List<Sighting> known = new List<Sighting>();
        private GUIStyle style, smallStyle;

        private void ReadKeys()
        {
            known.Clear();
            known.AddRange(Sightings.Of(team).Where(IsInRange).OrderBy(x => Distance(x.Position)));
            if (IngameMenuUi.IsOpen() || !LocalPlayer.controller.inputEnabled || ChatManager.instance != null && ChatManager.instance.TypeIntention)
                return;
            if (SteelInput.GetButtonDown(FREE_AIM))
                SetTarget(null);
            else if (SteelInput.GetButtonDown(NEXT_TARGET))
                NextTarget();
        }

        private void NextTarget()
        {
            if (known.Count == 0)
                return;
            int index = known.IndexOf(target);
            // The first one is the one that the gun already looks at the most.
            var order = index >= 0 ? known.Skip(index + 1).Concat(known.Take(index))
                : known.OrderBy(x => Vector3.Angle(Muzzle.forward.ToGround(), (x.Position - vehicle.transform.position).ToGround())).AsEnumerable();
            var next = order.FirstOrDefault(CanBomb);
            if (next != null)
                SetTarget(next);
        }

        private string Describe()
        {
            string next = NameOf(NEXT_TARGET);
            if (target == null)
                return known.Count == 0 ? "No enemies spotted by your team" : $"{known.Count} spotted by your team. {next}: aim at one";
            string state = !canReach ? "can't reach it from here" : !isSafe ? "TEAMMATES ARE CLOSE" : Vector3.Angle(Muzzle.forward, aim) > AIM_PRECISION ? "turning..."
                : weapon.reloading || !weapon.HasLoadedAmmo() ? "reloading..." : vehicle.rigidbody.velocity.sqrMagnitude > 1f ? "stop to shoot" : "READY TO FIRE";
            return $"Target at {Distance(target.Position):0} m, {state}\n{next}: next target   {NameOf(FREE_AIM)}: aim on your own";
        }

        private static string NameOf(SteelInput.KeyBinds key)
        {
            var code = SteelInput.GetInput(key).posKeyCode;
            return code == KeyCode.None ? key == NEXT_TARGET ? "Reload" : "Fire mode" : code.ToString();
        }

        private void OnGUI()
        {
            if (vehicle == null || vehicle.dead || !IsPlayer || Event.current.type != EventType.Repaint || IngameMenuUi.IsOpen())
                return;
            var camera = FpsActorController.instance.GetActiveCamera();
            if (camera == null)
                return;
            if (style == null)
            {
                style = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.UpperCenter, fontStyle = FontStyle.Bold, fontSize = 16 };
                smallStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.UpperCenter };
            }

            foreach (var report in known)
            {
                var spot = camera.WorldToScreenPoint(report.Position + Vector3.up);
                if (spot.z <= 0f)
                    continue;
                float x = spot.x, y = Screen.height - spot.y, size = report == target ? 7f : 4f;
                // Older reports fade away.
                GUI.color = new Color(1f, 0.25f, 0.2f, Mathf.Lerp(1f, 0.25f, report.Age / Sightings.LIFETIME));
                GUI.DrawTexture(new Rect(x - size, y - size, size * 2f, size * 2f), Texture2D.whiteTexture);
                GUI.Label(new Rect(x - 50f, y + size, 100f, 22f), $"{Distance(report.Position):0} m", smallStyle);
            }
            var place = new Rect(Screen.width / 2f - 300f, Screen.height * 0.74f, 600f, 50f);
            GUI.color = Color.black;
            GUI.Label(new Rect(place.x + 1f, place.y + 1f, place.width, place.height), Describe(), style);
            GUI.color = Color.white;
            GUI.Label(place, Describe(), style);
        }

        #endregion
    }

    /// <summary>
    /// Bots at the artillery don't shoot at what they see themselves, like they would in a tank.
    /// </summary>
    [HarmonyPatch(typeof(AiActorController), nameof(AiActorController.WantsToFire))]
    public class ArtilleryFirePatch
    {
        static void Postfix(AiActorController __instance, ref bool __result)
        {
            if (ArtilleryGun.TryGet(__instance, out var gun))
                __result = gun.WantsToFire;
        }
    }

    /// <summary>
    /// The other players get to know the direction of the gun through this.
    /// </summary>
    [HarmonyPatch(typeof(AiActorController), nameof(AiActorController.FacingDirection))]
    public class ArtilleryDirectionPatch
    {
        static void Postfix(AiActorController __instance, ref Vector3 __result)
        {
            if (ArtilleryGun.TryGet(__instance, out var gun))
                __result = gun.Direction;
        }
    }

    [HarmonyPatch(typeof(MountedStabilizedTurret), "GetInput")]
    public class ArtilleryInputPatch
    {
        static bool Prefix(MountedStabilizedTurret __instance, ref Vector2 __result)
        {
            if (!ArtilleryGun.IsArtillery(__instance.seat == null ? null : __instance.seat.vehicle) || !__instance.TryGetComponent(out ArtilleryGun gun) || !gun.IsInControl)
                return true;
            __result = Vector2.zero;
            return false;
        }
    }
}

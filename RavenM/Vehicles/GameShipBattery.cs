using System.Linq;
using HarmonyLib;
using UnityEngine;

namespace RavenM.Vehicles
{
    /// <summary>
    /// The main guns of a ship, which whoever drives it can aim and fire all together. A gunner who sits at one of them still has it
    /// for themselves, but bots do what a player at the wheel wants.
    /// </summary>
    public class ShipBattery : MonoBehaviour
    {
        private const int SOLID = 1 | 1 << 12;
        private const float SIGHT = 2000f, NO_HIT = 1500f;
        /// <summary>How long bots wait for the next command after a player gave one</summary>
        private const float ORDER_TIME = 8f;
        private const float ZOOM = 24f, NORMAL_VIEW = 60f, MARK_TIME = 12f;
        /// <summary>The network tells how far away the target is with the length of a direction. Shorter ones are only a direction.</summary>
        private const float LEAST_LENGTH = 20f;

        private static readonly RaycastHit[] hits = new RaycastHit[64];

        public Vehicle Vehicle { get; private set; }
        public ShipGun[] Guns { get; private set; }
        /// <summary>Who drives the ship. Null if nobody does.</summary>
        public Actor Driver { get; private set; }
        /// <summary>A player drives, here or on another computer, and wants the guns to point to Aim.</summary>
        public bool IsAimed { get; private set; }
        public Vector3 Aim { get; private set; }
        /// <summary>The player has used the guns a moment ago, so bots at the guns listen to them.</summary>
        public bool HasOrders => IsAimed && Time.time < orderedUntil;
        public bool IsFiring { get; private set; }
        /// <summary>A bot of this computer drives, and the guns find targets on their own.</summary>
        public bool IsBot { get; private set; }
        /// <summary>The guns of ships that others drive only turn here. The shots come over the network.</summary>
        public bool IsRemote { get; private set; }

        private float orderedUntil;
        private bool isPlayer;
        private Camera zoomed;
        private Vehicle marked;
        private float markedUntil;
        private GUIStyle style;

        /// <summary>How much slower the view has to turn while the player at the wheel looks closer</summary>
        public static float ViewSpeed { get; private set; } = 1f;

        private void Start()
        {
            Vehicle = GetComponent<Vehicle>();
            Guns = GetComponentsInChildren<ShipGun>(true).Where(x => x.isMain).ToArray();
        }

        private void OnDisable() => ResetView();

        private void Update()
        {
            if (Time.deltaTime <= 0f || ActorManager.instance == null)
                return;
            Driver = Vehicle.dead || !Vehicle.HasDriver() ? null : Vehicle.Driver();
            if (Driver != null && Driver.dead)
                Driver = null;
            var controller = Driver == null ? null : Driver.controller;
            isPlayer = controller is FpsActorController;
            IsBot = controller is AiActorController;
            IsRemote = controller is NetActorController;
            IsAimed = IsFiring = false;
            if (Guns.Length == 0)
                return;

            if (isPlayer)
            {
                FindAim();
                IsFiring = controller.WantsToFire();
            }
            else if (controller is NetActorController other)
            {
                var way = other.FacingDirection();
                IsAimed = way.sqrMagnitude > LEAST_LENGTH * LEAST_LENGTH;
                Aim = transform.position + way;
                // Bots pull the trigger themselves.
                IsFiring = (other.Flags & (int)ActorStateFlags.AiControlled) == 0 && other.WantsToFire();
            }
            if (IsFiring || isPlayer && controller.Aiming())
                orderedUntil = Time.time + ORDER_TIME;
        }

        /// <summary>
        /// What the driver looks at: a ship, the coast, or the water.
        /// </summary>
        private void FindAim()
        {
            var camera = FpsActorController.instance.GetActiveCamera();
            if (camera == null)
                return;
            var ray = new Ray(camera.transform.position, camera.transform.forward);
            float closest = NO_HIT;
            Vehicle seen = null;
            int count = Physics.RaycastNonAlloc(ray, hits, SIGHT, SOLID, QueryTriggerInteraction.Ignore);
            bool isHit = false;
            for (int i = 0; i < count; i++)
            {
                if (hits[i].rigidbody == Vehicle.rigidbody || isHit && hits[i].distance >= closest)
                    continue;
                isHit = true;
                closest = hits[i].distance;
                seen = hits[i].rigidbody == null ? null : hits[i].rigidbody.GetComponent<Vehicle>();
            }
            if (WaterLevel.instance != null && ray.direction.y < -0.001f)
            {
                float water = (ray.origin.y - WaterLevel.GetHeight()) / -ray.direction.y;
                if (water > 0f && water < closest)
                {
                    closest = water;
                    seen = null;
                }
            }
            Aim = ray.GetPoint(closest);
            IsAimed = true;
            if (seen != null && !seen.dead && seen.ownerTeam == 1 - Driver.team)
            {
                marked = seen;
                markedUntil = Time.time + MARK_TIME;
            }
            else if (marked != null && (marked.dead || Time.time > markedUntil))
            {
                marked = null;
            }
        }

        /// <summary>
        /// Other players have to know where the main guns point.
        /// </summary>
        public static bool TryGetAim(Actor actor, out Vector3 way)
        {
            way = Vector3.zero;
            if (actor == null || actor.dead || !actor.IsSeated() || !actor.seat.IsDriverSeat() || !actor.seat.vehicle.TryGetComponent(out ShipBattery battery)
                || battery.Driver != actor || battery.IsRemote)
                return false;
            if (battery.IsAimed)
            {
                way = battery.Aim - battery.transform.position;
            }
            else
            {
                var gun = battery.Guns.FirstOrDefault(x => x.HasTarget && !x.IsManned) ?? battery.Guns.FirstOrDefault(x => x.HasTarget);
                if (gun == null)
                    return false;
                way = gun.Target - battery.transform.position;
            }
            return way.sqrMagnitude > LEAST_LENGTH * LEAST_LENGTH;
        }

        /// <summary>
        /// The driver of a ship on another computer fired a gun where nobody sits.
        /// </summary>
        public static void ShowShot(Actor actor, Vector3 position)
        {
            if (actor == null || !actor.IsSeated() || !actor.seat.IsDriverSeat() || !actor.seat.vehicle.TryGetComponent(out ShipBattery battery) || battery.Guns == null)
                return;
            var gun = battery.Guns.Where(x => !x.IsManned).OrderBy(x => x.DistanceToMuzzle(position)).FirstOrDefault();
            if (gun != null && gun.DistanceToMuzzle(position) < 15f)
                gun.ShowShot(position);
        }

        #region For the player at the wheel

        private void LateUpdate()
        {
            var camera = isPlayer && Driver != null && Guns.Length > 0 && Driver.IsSeated() ? Driver.seat.thirdPersonCamera : null;
            if (camera == null || !camera.enabled)
            {
                ResetView();
                return;
            }
            zoomed = camera;
            camera.fieldOfView = Mathf.MoveTowards(camera.fieldOfView, Driver.controller.Aiming() ? ZOOM : NORMAL_VIEW, 180f * Time.deltaTime);
            ViewSpeed = camera.fieldOfView / NORMAL_VIEW;
        }

        private void ResetView()
        {
            if (zoomed is null)
                return;
            if (zoomed != null)
                zoomed.fieldOfView = NORMAL_VIEW;
            zoomed = null;
            ViewSpeed = 1f;
        }

        private void OnGUI()
        {
            if (!isPlayer || Driver == null || !IsAimed || Event.current.type != EventType.Repaint || IngameMenuUi.IsOpen())
                return;
            var camera = FpsActorController.instance.GetActiveCamera();
            if (camera == null)
                return;
            if (style == null)
                style = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.UpperCenter, fontStyle = FontStyle.Bold };

            float x = Screen.width / 2f, y = Screen.height / 2f;
            GUI.color = Color.white;
            Fill(x - 22f, y - 1f, 14f, 2f);
            Fill(x + 8f, y - 1f, 14f, 2f);
            Fill(x - 1f, y + 8f, 2f, 14f);

            // One square for each gun that the driver has
            var own = Guns.Where(g => g.IsForDriver).ToList();
            int ready = own.Count(g => g.State == GunState.Ready);
            for (int i = 0; i < own.Count; i++)
            {
                var state = own[i].State;
                GUI.color = state == GunState.Ready ? new Color(0.3f, 0.95f, 0.35f) : state == GunState.Turning ? new Color(1f, 0.8f, 0.2f)
                    : state == GunState.Loading ? new Color(0.6f, 0.6f, 0.6f) : new Color(0.95f, 0.3f, 0.25f);
                Fill(x + (i - (own.Count - 1) / 2f) * 16f - 5f, y + 30f, 10f, 10f);
            }
            GUI.color = Color.white;
            string text = own.Count == 0 ? "Others have all main guns" : $"{ready} of {own.Count} main guns ready";
            GUI.Label(new Rect(x - 150f, y + 44f, 300f, 24f), $"{text}, {Vector3.Distance(Aim, transform.position):0} m", style);

            DrawLead(camera, own.FirstOrDefault());
        }

        /// <summary>
        /// Where a moving ship will be when the shells arrive.
        /// </summary>
        private void DrawLead(Camera camera, ShipGun gun)
        {
            if (marked == null || gun == null)
                return;
            var place = gun.LeadFor(marked);
            var point = camera.WorldToScreenPoint(place);
            if (point.z <= 0f || Vector3.Angle(place - camera.transform.position, camera.transform.forward) > 25f)
                return;
            float x = point.x, y = Screen.height - point.y;
            GUI.color = new Color(1f, 0.75f, 0.2f);
            Fill(x - 9f, y - 9f, 18f, 2f);
            Fill(x - 9f, y + 7f, 18f, 2f);
            Fill(x - 9f, y - 9f, 2f, 18f);
            Fill(x + 7f, y - 9f, 2f, 18f);
            GUI.color = Color.white;
        }

        private static void Fill(float x, float y, float width, float height) => GUI.DrawTexture(new Rect(x, y, width, height), Texture2D.whiteTexture);

        #endregion
    }

    /// <summary>
    /// The mouse would be much too fast when the driver looks closer.
    /// </summary>
    [HarmonyPatch(typeof(FpsActorController), "SetMouseSensitivity")]
    public class ShipZoomPatch
    {
        static void Prefix(ref float sensitivity) => sensitivity *= ShipBattery.ViewSpeed;
    }
}

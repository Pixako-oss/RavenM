using HarmonyLib;
using Ravenfield.Trigger;
using RavenM.UI;
using UnityEngine;

namespace RavenM.Vehicles
{
    /// <summary>
    /// Lets the player climb up the side of a big ship, from the water, a dock or the roof of a boat. Swimmers can also pull
    /// themselves up onto anything low next to the water.
    /// </summary>
    public class ClimbOnBoard : MonoBehaviour
    {
        private const int GROUND = 1, VEHICLES = 1 << 12;
        /// <summary>How far the player can be from the side of a ship, and from the spot along it</summary>
        private const float ASIDE = 5f, ALONG = 7f;
        /// <summary>How high above the water a swimmer can reach</summary>
        private const float REACH = 2.2f;

        /// <summary>The ship whose side the player can climb up now</summary>
        public static VehicleExtras Ship { get; private set; }

        private static bool canClimb;
        private static Vector3 spot;
        private float nextSearch;

        private void Update()
        {
            if (Time.time < nextSearch && nextSearch - Time.time < 1f)
                return;
            nextSearch = Time.time + 0.15f;
            canClimb = Find(out spot);
        }

        private static Actor Player()
        {
            var player = FpsActorController.instance;
            if (GameManager.instance == null || !GameManager.instance.ingame || ActorManager.instance == null || player == null)
                return null;
            var actor = player.actor;
            return actor == null || actor.dead || actor.fallenOver || actor.IsSeated() || actor.IsOnLadder() || actor.parachuteDeployed ? null : actor;
        }

        private static bool Find(out Vector3 place)
        {
            place = Vector3.zero;
            Ship = null;
            var actor = Player();
            if (actor == null)
                return false;
            foreach (var vehicle in ActorManager.instance.vehicles)
            {
                if (vehicle == null || vehicle.dead || !vehicle.TryGetComponent(out VehicleExtras ship) || !TryShip(ship, actor.Position(), out place))
                    continue;
                Ship = ship;
                return true;
            }
            return actor.IsSwimming() && TryLedge(actor, out place);
        }

        private static bool TryShip(VehicleExtras ship, Vector3 position, out Vector3 place)
        {
            place = Vector3.zero;
            if (ship.boardingSpots == null || ship.boardingSpots.Length == 0)
                return false;
            var local = ship.transform.InverseTransformPoint(position);
            if (local.y < -4f || Mathf.Abs(local.x) > ship.halfSize.x + ASIDE || Mathf.Abs(local.z) > ship.halfSize.z + ALONG)
                return false;
            float best = float.MaxValue;
            foreach (var point in ship.boardingSpots)
            {
                // Whoever is on a deck already has stairs.
                float along = Mathf.Abs(point.z - local.z), aside = local.x * Mathf.Sign(point.x);
                if (along >= best || along > ALONG || aside < 0f || aside > Mathf.Abs(point.x) + ASIDE || local.y > point.y - 1.2f)
                    continue;
                var world = ship.transform.TransformPoint(point);
                if (!IsFree(world))
                    continue;
                best = along;
                place = world;
            }
            return best < float.MaxValue;
        }

        /// <summary>
        /// Looks for a place to stand in front of a swimmer.
        /// </summary>
        private static bool TryLedge(Actor actor, out Vector3 place)
        {
            place = Vector3.zero;
            var camera = FpsActorController.instance.GetActiveCamera();
            if (camera == null)
                return false;
            var ahead = Vector3.ProjectOnPlane(camera.transform.forward, Vector3.up).normalized;
            var start = actor.Position();
            start.y = actor.waterHeight + REACH;
            for (float distance = 0.7f; distance < 2.3f; distance += 0.3f)
            {
                if (!Physics.Raycast(start + ahead * distance, Vector3.down, out var hit, REACH - 0.3f, GROUND, QueryTriggerInteraction.Ignore))
                    continue;
                if (hit.normal.y < 0.75f || !IsFree(hit.point))
                    continue;
                place = hit.point;
                return true;
            }
            return false;
        }

        private static bool IsFree(Vector3 feet)
        {
            return !Physics.CheckCapsule(feet + Vector3.up * 0.6f, feet + Vector3.up * 1.5f, 0.4f, GROUND | VEHICLES, QueryTriggerInteraction.Ignore);
        }

        /// <returns>false if there is nothing to climb</returns>
        public static bool TryClimb()
        {
            // Ships move, so the spot has to be a new one.
            if (!canClimb || !Find(out var place))
                return false;
            var player = FpsActorController.instance;
            player.actor.SetPositionAndRotation(place + Vector3.up * 0.1f, Quaternion.Euler(0f, player.transform.eulerAngles.y, 0f));
            canClimb = false;
            return true;
        }

        private void OnGUI()
        {
            if (!canClimb || Event.current.type != EventType.Repaint || IngameMenuUi.IsOpen() || Player() == null)
                return;
            string key = SteelInput.GetInput(SteelInput.KeyBinds.Use).PositiveLabel();
            var bar = new Rect(MenuGui.Width / 2f - 190f, MenuGui.Height * 0.68f, 380f, 46f);
            MenuGui.Fill(bar, MenuGui.PANEL);
            MenuGui.Label(bar, $"[{key}] {(Ship != null ? "CLIMB ON BOARD" : "CLIMB OUT OF THE WATER")}", 24, MenuGui.TEXT, TextAnchor.MiddleCenter);
        }
    }

    /// <summary>
    /// The use key climbs, unless the player looks at something else that can be used. Without this, it would put swimmers on a seat
    /// of the ship instead of its deck.
    /// </summary>
    [HarmonyPatch(typeof(FpsActorController), "UseButtonHeld")]
    public class ClimbOnBoardPatch
    {
        static bool Prefix(FpsActorController __instance, Seat ___useRayHoverSeat, TriggerUsable ___useRayHoverUsable, ref bool ___useConsumed)
        {
            if (__instance.actor.IsSeated() || __instance.actor.IsOnLadder() || ___useRayHoverUsable != null)
                return true;
            if (___useRayHoverSeat != null && (ClimbOnBoard.Ship == null || ___useRayHoverSeat.vehicle != ClimbOnBoard.Ship.Vehicle))
                return true;
            if (!ClimbOnBoard.TryClimb())
                return true;
            ___useConsumed = true;
            return false;
        }
    }
}

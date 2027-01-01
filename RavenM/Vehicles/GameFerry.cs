using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using UnityEngine;

namespace RavenM.Vehicles
{
    /// <summary>
    /// A pontoon at something that stands in the sea. This is at the middle of its end, and its front looks to the way up.
    /// </summary>
    public class Jetty : MonoBehaviour
    {
        public SpawnPoint point;
    }

    /// <summary>
    /// How bots bring soldiers somewhere by boat, and use the same boat again. The game sends boats to any spot near the flag, which is
    /// below a fort in the sea. So they go to a jetty instead, where the soldiers get out onto the pontoon.
    /// </summary>
    public class Ferry
    {
        private enum Phase
        {
            /// <summary>The game does everything</summary>
            None,
            /// <summary>On the way to the place from where it goes straight to the jetty</summary>
            Sailing,
            /// <summary>All places are taken</summary>
            Waiting,
            Docking,
            Moored,
            /// <summary>Away from a jetty or a beach, before it can turn</summary>
            Leaving,
        }

        /// <summary>A place where a boat can lie with its bow at a jetty.</summary>
        private class Berth
        {
            /// <summary>The middle of the edge</summary>
            public Vector3 Edge;
            /// <summary>From the water to the jetty</summary>
            public Vector3 Way;
            public Ferry User;

            public Vector3 Right => new Vector3(Way.z, 0f, -Way.x);
        }

        private const int GROUND = 1;
        private const float HALF_PONTOON = 3f, LANE_WIDTH = 4f, LONGEST_LINE = 20f;
        private const float WAIT_BEFORE_LINE = 20f, MAX_DOCKING = 75f, MAX_LEAVING = 14f, MAX_PICKUP = 45f, MAX_BEACHING = 25f, ALONE_TIME = 10f, REST_TIME = 30f;

        private static readonly Dictionary<Vehicle, Ferry> ferries = new Dictionary<Vehicle, Ferry>();
        private static readonly Dictionary<SpawnPoint, List<Berth>> berths = new Dictionary<SpawnPoint, List<Berth>>();
        private static SpawnPoint[] known;

        private static readonly System.Reflection.MethodInfo issueMovement = AccessTools.Method(typeof(Squad), "IssueMovement");
        private static readonly AccessTools.FieldRef<Squad, TimedAction> standStill = AccessTools.FieldRefAccess<Squad, TimedAction>("leaderStandStillTimeout");
        private static readonly AccessTools.FieldRef<AiActorController, TimedAction> notStuck = AccessTools.FieldRefAccess<AiActorController, TimedAction>("vehicleIsNotStuckAction");

        private readonly Boat boat;
        private readonly VehicleExtras extras;
        private Phase phase, next;
        private SpawnPoint target;
        private Berth berth;
        private Docking docking;
        /// <summary>How far away from the jetty it stops, because of an empty boat that lies there</summary>
        private float line;
        private Vector3 leftFrom;
        private float since, nextCheck, nextBoarding, room, reachedBeach = -1f, aloneSince = -1f, pickupSince = -1f;
        /// <summary>Did its soldiers get in since it went somewhere?</summary>
        private bool isLoading = true;
        private int exits;
        /// <summary>When the last squad gave it up</summary>
        private float leftAt = -100f;

        private Ferry(Boat boat)
        {
            this.boat = boat;
            boat.TryGetComponent(out extras);
        }

        #region Places

        private static void FindJetties()
        {
            if (ActorManager.instance == null || known == ActorManager.instance.spawnPoints)
                return;
            known = ActorManager.instance.spawnPoints;
            berths.Clear();
            ferries.Clear();
            foreach (var jetty in Object.FindObjectsOfType<Jetty>())
            {
                if (jetty.point == null)
                    continue;
                if (!berths.TryGetValue(jetty.point, out var list))
                    berths[jetty.point] = list = new List<Berth>();
                Vector3 way = jetty.transform.forward, right = jetty.transform.right, end = jetty.transform.position;
                Add(list, end, way);
                // Near the end, so that there is space between the boats and the fort
                foreach (float side in new[] { -1f, 1f })
                    Add(list, end + way * 5f + right * side * HALF_PONTOON, -right * side);
            }
            foreach (var point in berths.Keys.Where(x => berths[x].Count == 0).ToList())
                berths.Remove(point);
            if (berths.Count > 0)
                Plugin.logger.LogInfo($"Boats can land at {berths.Sum(x => x.Value.Count)} places of {berths.Count} points");
        }

        private static void Add(List<Berth> list, Vector3 edge, Vector3 way)
        {
            var found = new Berth { Edge = edge, Way = way };
            // Nothing solid may stand in the way, such as a leg or the hull of a ship at anchor.
            float water = WaterLevel.GetHeight();
            for (float along = 1f; along < Docking.LANE + 8f; along += 1.5f)
            {
                for (float side = -LANE_WIDTH; side <= LANE_WIDTH; side += LANE_WIDTH / 2f)
                {
                    var spot = edge - way * along + found.Right * side;
                    if (Physics.Raycast(new Vector3(spot.x, water + 6f, spot.z), Vector3.down, 7.2f, GROUND, QueryTriggerInteraction.Ignore))
                        return;
                }
            }
            list.Add(found);
        }

        /// <summary>
        /// Where another boat is in the lane of a berth, measured from the jetty.
        /// </summary>
        private static bool IsInLane(Berth berth, Vehicle other, out float from, out float to)
        {
            var offset = other.transform.position - berth.Edge;
            HalfSizeOf(other, out float length, out float width);
            Vector3 front = other.transform.forward, right = other.transform.right;
            float along = -Vector3.Dot(offset, berth.Way), side = Vector3.Dot(offset, berth.Right);
            float reach = Mathf.Abs(Vector3.Dot(front, berth.Way)) * length + Mathf.Abs(Vector3.Dot(right, berth.Way)) * width;
            float wide = Mathf.Abs(Vector3.Dot(front, berth.Right)) * length + Mathf.Abs(Vector3.Dot(right, berth.Right)) * width;
            from = along - reach;
            to = along + reach;
            return Mathf.Abs(side) < wide + 3.2f && to > 0f && from < Docking.LANE;
        }

        private static void HalfSizeOf(Vehicle boat, out float length, out float width)
        {
            bool isOurs = boat.TryGetComponent(out VehicleExtras extras);
            length = isOurs ? extras.halfSize.z : Mathf.Clamp(boat.avoidanceSize.y, 2.5f, 15f);
            width = isOurs ? extras.halfSize.x : Mathf.Clamp(boat.avoidanceSize.x, 1.2f, 6f);
        }

        private static IEnumerable<Boat> OtherBoats(Boat boat)
        {
            foreach (var vehicle in ActorManager.instance.vehicles)
            {
                if (vehicle is Boat other && other != null && other != boat && other.gameObject.activeInHierarchy)
                    yield return other;
            }
        }

        private static bool IsAbandoned(Boat boat) => !boat.dead && !boat.AnySeatsTaken() && boat.IsUnclaimed();

        /// <summary>
        /// Takes the closest free berth.
        /// </summary>
        /// <param name="mayLineUp">Whether it may also stop behind an empty boat</param>
        private bool TakeBerth(bool mayLineUp)
        {
            Berth best = null;
            float least = float.MaxValue, bestLine = 0f;
            foreach (var place in berths[target])
            {
                if (place.User != null && place.User != this && place.User.Holds(place))
                    continue;
                float taken = 0f;
                bool isFree = true;
                foreach (var other in OtherBoats(boat))
                {
                    if (!IsInLane(place, other, out _, out float to))
                        continue;
                    if (!mayLineUp || !IsAbandoned(other) || to > LONGEST_LINE)
                    {
                        isFree = false;
                        break;
                    }
                    taken = Mathf.Max(taken, to + 0.5f);
                }
                if (!isFree)
                    continue;
                float price = Vector3.Distance(boat.transform.position, StartOf(place, taken)) + taken * 10f;
                if (price >= least)
                    continue;
                least = price;
                best = place;
                bestLine = taken;
            }
            Free();
            berth = best;
            line = bestLine;
            if (best == null)
                return false;
            best.User = this;
            docking = null;
            return true;
        }

        private bool Holds(Berth place) => berth == place && boat != null && !boat.dead && !IsAbandoned(boat);

        private void Free()
        {
            if (berth != null && berth.User == this)
                berth.User = null;
            berth = null;
        }

        private static Vector3 StartOf(Berth berth, float line) => berth.Edge - berth.Way * (Docking.LANE + line);

        #endregion

        #region Orders

        private static bool IsFerry(Vehicle vehicle) => vehicle is Boat && vehicle.aiType != Vehicle.AiType.Roam && !vehicle.IsAmphibious();

        private static Ferry Of(Boat boat)
        {
            if (!ferries.TryGetValue(boat, out var ferry))
                ferries[boat] = ferry = new Ferry(boat);
            return ferry;
        }

        private static bool IsPassenger(AiActorController bot, Vehicle boat)
        {
            return bot.actor.IsSeatedInVehicle(boat) && !bot.actor.seat.IsDriverSeat() && !bot.actor.seat.HasAnyMountedWeapons();
        }

        /// <summary>
        /// A squad in a boat is about to go to this point.
        /// </summary>
        /// <returns>Whether we take care of it</returns>
        public static bool GoTo(Squad squad, SpawnPoint point)
        {
            FindJetties();
            if (point == null || !squad.HasSquadVehicle() || !IsFerry(squad.squadVehicle) || squad.HasPlayerLeader())
                return false;
            var boat = (Boat)squad.squadVehicle;
            var ferry = Of(boat);
            bool isAttack = squad.order != null && squad.order.type == Order.OrderType.Attack;
            bool isOurs = berths.ContainsKey(point) && (!isAttack || ferry.extras != null && ferry.extras.ramp != null || squad.aiMembers.Any(x => IsPassenger(x, boat)));
            if (isOurs && ferry.target == point && (ferry.phase == Phase.Docking || ferry.phase == Phase.Moored) && isAttack)
                return true;

            bool isAtJetty = ferry.phase == Phase.Docking || ferry.phase == Phase.Moored || ferry.phase == Phase.Leaving;
            if (isAtJetty && ferry.phase != Phase.Leaving)
                ferry.Leave();
            ferry.Free();
            ferry.target = isOurs && isAttack ? point : null;
            var after = Phase.None;
            if (isOurs && isAttack)
            {
                after = ferry.TakeBerth(false) ? Phase.Sailing : Phase.Waiting;
                ferry.nextCheck = Time.time + 3f;
                squad.MoveTo(after == Phase.Sailing ? StartOf(ferry.berth, ferry.line) : ferry.PlaceToWait(point));
            }
            else if (isOurs)
            {
                // To defend it they don't have to go below it either.
                squad.MoveTo(ferry.PlaceToWait(point));
            }
            if (isAtJetty)
                ferry.next = after;
            else
                ferry.Begin(after);
            return isOurs;
        }

        private Vector3 PlaceToWait(SpawnPoint point)
        {
            var list = berths[point];
            var place = list[Random.Range(0, list.Count)];
            return StartOf(place, 25f) + place.Right * Random.Range(-20f, 20f);
        }

        private void Begin(Phase value)
        {
            if (phase != value)
                since = Time.time;
            phase = value;
        }

        private void Leave()
        {
            next = Phase.None;
            leftFrom = boat.transform.position;
            Begin(Phase.Leaving);
        }

        /// <summary>
        /// Whether the soldiers in the boat should get out now, if they are close enough to the flag.
        /// </summary>
        public static bool MayDrop(Squad squad, bool isClose)
        {
            if (!squad.HasSquadVehicle() || !ferries.TryGetValue(squad.squadVehicle, out var ferry) || !squad.Leader().actor.IsSeatedInVehicle(squad.squadVehicle))
                return isClose;
            if (ferry.phase != Phase.None)
                return ferry.phase == Phase.Moored;
            // Not into deep water when it is still on the way to the beach.
            if (!isClose || ferry.extras == null || ferry.extras.ramp == null || ferry.extras.IsRampOpen || !squad.Leader().HasPath())
                return isClose;
            if (ferry.reachedBeach < 0f)
                ferry.reachedBeach = Time.time;
            return Time.time - ferry.reachedBeach > MAX_BEACHING;
        }

        /// <summary>
        /// The game only waits for soldiers who went on land from some boats.
        /// </summary>
        public static bool IsWaitingForSoldiers(Squad squad)
        {
            return squad.HasSquadVehicle() && (squad.passengersDroppedoutsideTransportVehicle || squad.pickingUpPassengers)
                && ferries.TryGetValue(squad.squadVehicle, out var ferry) && ferry.phase == Phase.Moored;
        }

        #endregion

        #region On the way

        /// <summary>
        /// Changes what a bot does with a boat.
        /// </summary>
        /// <param name="isFree">Whether nobody else wants to steer it, such as a captain who waits for the warships</param>
        /// <param name="keepsOff">Whether it has to stay away from everything solid</param>
        /// <returns>Whether it has to do exactly this</returns>
        public static bool Steer(AiActorController bot, Boat boat, bool isFree, ref Vector2 input, out bool keepsOff)
        {
            keepsOff = false;
            FindJetties();
            if (!IsFerry(boat) || bot.squad == null || bot.squad.HasPlayerLeader() || bot.squad.squadVehicle != boat || !bot.isSquadLeader)
                return false;
            var ferry = Of(boat);
            bool result = ferry.Update(bot, bot.squad, isFree, ref input);
            keepsOff = ferry.phase == Phase.Sailing || ferry.phase == Phase.Waiting;
            return result;
        }

        private bool Update(AiActorController bot, Squad squad, bool isFree, ref Vector2 input)
        {
            bool isAshore = squad.passengersDroppedoutsideTransportVehicle || squad.pickingUpPassengers;
            if (isAshore || !squad.AllSeated())
                isLoading = true;
            if (isAshore)
                CareForSoldiers(squad);
            else
                aloneSince = pickupSince = -1f;
            // They may have left just now.
            if (!bot.actor.IsSeatedInVehicle(boat))
                return true;
            if (isLoading && !isAshore && squad.AllSeated() && bot.HasPath())
            {
                isLoading = false;
                reachedBeach = -1f;
                exits = 0;
                if (phase != Phase.Leaving && phase != Phase.Moored && phase != Phase.Docking && IsLandAhead())
                {
                    var after = phase;
                    Leave();
                    next = after;
                }
            }

            switch (phase)
            {
                case Phase.Sailing:
                    return Sail(bot, squad, isFree);
                case Phase.Waiting:
                    return Wait(bot, squad, isFree);
                case Phase.Docking:
                case Phase.Moored:
                    return Dock(bot, squad, ref input);
                case Phase.Leaving:
                    return GoBack(bot, squad, ref input);
                default:
                    return false;
            }
        }

        private bool IsLandAhead()
        {
            HalfSizeOf(boat, out float length, out _);
            for (float ahead = 1f; ahead <= 7f; ahead += 2f)
            {
                if (IsShallow(boat.transform.position + boat.transform.forward * (length + ahead)))
                    return true;
            }
            return false;
        }

        /// <summary>Is there something to stand on, above or just below the water?</summary>
        private static bool IsShallow(Vector3 spot)
        {
            return Physics.Raycast(new Vector3(spot.x, WaterLevel.GetHeight() + 4f, spot.z), Vector3.down, 5.2f, GROUND, QueryTriggerInteraction.Ignore);
        }

        private bool Sail(AiActorController bot, Squad squad, bool isFree)
        {
            if (!isFree)
                return false;
            if (berth == null)
            {
                Begin(Phase.Waiting);
                return false;
            }
            float distance = (boat.transform.position - StartOf(berth, line)).ToGround().magnitude;
            if (distance > 13f && (bot.HasPath() || distance > 45f || Time.time - since < 4f))
                return false;
            // Someone else may have gone there in the meantime.
            var old = berth;
            float oldLine = line;
            if (!TakeBerth(line > 0f))
            {
                Begin(Phase.Waiting);
                nextCheck = Time.time + 3f;
                squad.MoveTo(PlaceToWait(target));
                return false;
            }
            if (berth != old || Mathf.Abs(line - oldLine) > 5f)
            {
                squad.MoveTo(StartOf(berth, line));
                return false;
            }
            bot.CancelPath();
            docking = new Docking { X = berth.Edge.x - berth.Way.x * line, Z = berth.Edge.z - berth.Way.z * line, WayX = berth.Way.x, WayZ = berth.Way.z };
            nextCheck = 0f;
            isLoading = false;
            Begin(Phase.Docking);
            return false;
        }

        private bool Wait(AiActorController bot, Squad squad, bool isFree)
        {
            if (isFree && !bot.HasPath())
                Stay(bot, squad);
            if (!isFree || target == null || Time.time < nextCheck)
                return false;
            nextCheck = Time.time + 3f;
            if (!TakeBerth(Time.time - since > WAIT_BEFORE_LINE))
                return false;
            Begin(Phase.Sailing);
            squad.MoveTo(StartOf(berth, line));
            return false;
        }

        private bool Dock(AiActorController bot, Squad squad, ref Vector2 input)
        {
            if (berth == null || docking == null)
            {
                Begin(Phase.None);
                return false;
            }
            Stay(bot, squad);
            if (bot.HasPath())
                bot.CancelPath();
            HalfSizeOf(boat, out float length, out _);
            var place = boat.transform;
            if (Time.time >= nextCheck)
            {
                nextCheck = Time.time + 0.4f;
                room = 100f;
                float here = -Vector3.Dot(place.position - berth.Edge, berth.Way);
                foreach (var other in OtherBoats(boat))
                {
                    if (IsInLane(berth, other, out float from, out float to) && from + to < here * 2f)
                        room = Mathf.Min(room, here - length - to);
                }
            }
            float drag = boat.rigidbody.drag, top = Mathf.Clamp(drag > 0.01f ? boat.speed / drag : 15f, 5f, 30f);
            docking.Steer(place.position.x, place.position.z, place.eulerAngles.y * Mathf.Deg2Rad, boat.LocalVelocity().z, length, top, room, out float turn, out float throttle);
            input = new Vector2(turn, throttle);

            if (phase == Phase.Docking)
            {
                if (docking.IsThere)
                {
                    exits = 0;
                    Begin(Phase.Moored);
                }
                else if (Time.time - since > MAX_DOCKING)
                {
                    Leave();
                    Free();
                    next = Phase.Waiting;
                }
                return true;
            }
            BoardSoldiers();
            // The crew of a small boat may have nobody to bring. Then it is their turn.
            if (!isLoading && squad.order != null && squad.order.type == Order.OrderType.Attack && squad.order.target == target && target.owner != squad.team)
            {
                if (!squad.aiMembers.Any(x => IsPassenger(x, boat)))
                    GoAshore(squad);
                else if (boat.aiType != Vehicle.AiType.Transport)
                    squad.DropTransportedPassengers();
            }
            return true;
        }

        private bool GoBack(AiActorController bot, Squad squad, ref Vector2 input)
        {
            Stay(bot, squad);
            HalfSizeOf(boat, out float length, out float width);
            var place = boat.transform;
            bool isBlocked = false;
            foreach (var other in OtherBoats(boat))
            {
                var offset = other.transform.position - place.position;
                HalfSizeOf(other, out float otherLength, out _);
                float behind = -Vector3.Dot(offset, place.forward);
                isBlocked |= behind > 0f && behind < length + otherLength + 4f && Mathf.Abs(Vector3.Dot(offset, place.right)) < width + otherLength;
            }
            isBlocked |= IsShallow(place.position - place.forward * (length + 3f));
            float drag = boat.rigidbody.drag;
            input = new Vector2(0f, isBlocked ? Docking.Push(0f, boat.LocalVelocity().z, 15f) : Docking.Push(-4f, boat.LocalVelocity().z, drag > 0.01f ? boat.speed / drag : 15f));
            if ((place.position - leftFrom).ToGround().magnitude < 16f && Time.time - since < MAX_LEAVING)
                return true;
            Begin(next);
            // The way there begins somewhere else now.
            squad.ReissueLastMoveSegment();
            return true;
        }

        /// <summary>
        /// The game would think that it got stuck, and send everyone into the water.
        /// </summary>
        private static void Stay(AiActorController bot, Squad squad)
        {
            notStuck(bot).StartLifetime(2.5f);
            standStill(squad).Start();
        }

        #endregion

        #region Soldiers

        private void CareForSoldiers(Squad squad)
        {
            var point = squad.order?.target;
            // Nobody comes back, so the crew has to go on. Others can use the boat.
            bool isAlone = squad.AllSeated() && point != null && point.owner != squad.team;
            if (!isAlone)
                aloneSince = -1f;
            else if (aloneSince < 0f)
                aloneSince = Time.time;
            else if (Time.time - aloneSince > ALONE_TIME)
            {
                aloneSince = -1f;
                GoAshore(squad);
                return;
            }

            if (!squad.pickingUpPassengers || squad.AllSeated())
                pickupSince = -1f;
            else if (pickupSince < 0f)
                pickupSince = Time.time;
            else if (Time.time - pickupSince > MAX_PICKUP)
            {
                // Some can't find the way back. They stay as a squad of their own.
                pickupSince = -1f;
                squad.SplitSquad(squad.members.Where(x => !x.actor.IsSeated()).ToList());
            }
        }

        private void GoAshore(Squad squad)
        {
            squad.ExitVehicle();
            if (squad.order != null && !squad.disbanded)
                issueMovement.Invoke(squad, null);
            isLoading = true;
        }

        /// <summary>
        /// Where the next one gets out, if this boat lies at a jetty.
        /// </summary>
        public static bool TryGetExit(Vehicle vehicle, out Vector3 position)
        {
            position = Vector3.zero;
            if (vehicle == null || !ferries.TryGetValue(vehicle, out var ferry) || ferry.phase != Phase.Moored || ferry.berth == null)
                return false;
            const int SPOTS = 9;
            for (int i = 0; i < SPOTS; i++)
            {
                int spot = ferry.exits++ % SPOTS;
                var place = ferry.berth.Edge + ferry.berth.Way * (1f + spot / 3 * 1.4f) + ferry.berth.Right * (spot % 3 - 1) * 1.4f;
                if (!Physics.Raycast(place + Vector3.up * 2f, Vector3.down, out var hit, 3f, GROUND, QueryTriggerInteraction.Ignore))
                    continue;
                position = hit.point + Vector3.up * 0.1f;
                return true;
            }
            return false;
        }

        /// <summary>
        /// Bots get in from the jetty. The game wants them to be closer to the middle of the boat.
        /// </summary>
        private void BoardSoldiers()
        {
            if (Time.time < nextBoarding)
                return;
            nextBoarding = Time.time + 0.5f;
            HalfSizeOf(boat, out float length, out _);
            float reach = length + line + 7f;
            foreach (var actor in ActorManager.instance.actors)
            {
                if (actor == null || actor.dead || actor.IsSeated() || !(actor.controller is AiActorController bot) || bot.targetVehicle != boat || !actor.CanEnterSeat()
                    || (actor.Position() - boat.transform.position).sqrMagnitude > reach * reach)
                    continue;
                bool canDrive = bot.squad == null || bot.squad.squadVehicle != boat || bot.isSquadLeader || bot.squad.HasPlayerLeader();
                var seat = boat.GetEmptySeat(canDrive);
                if (seat == null)
                    return;
                bot.CancelPath();
                bot.EnterSeat(seat);
            }
        }

        /// <summary>
        /// Remembers that a squad gets out for good.
        /// </summary>
        public static void GiveUp(Vehicle vehicle)
        {
            if (vehicle != null && IsFerry(vehicle))
                Of((Boat)vehicle).leftAt = Time.time;
        }

        /// <summary>
        /// An empty boat that someone left at this point, for a squad that has to cross the water.
        /// </summary>
        public static Vehicle FindAbandoned(SpawnPoint point, VehicleFilter filter, int passengers)
        {
            if (filter == null || !filter.watercraft || filter.landcraft || ActorManager.instance == null || WaterLevel.instance == null || point.owner < 0)
                return null;
            FindJetties();
            Vehicle best = null;
            float closest = Mathf.Max(point.protectRange, 60f) + 25f;
            foreach (var vehicle in ActorManager.instance.vehicles)
            {
                if (!(vehicle is Boat boat) || boat == null || !boat.gameObject.activeInHierarchy || !IsFerry(boat) || !IsAbandoned(boat) || boat.burning || boat.isLocked || !boat.inWater
                    || boat.ownerTeam == 1 - point.owner || !filter.VehiclePassesFilter(boat))
                    continue;
                if (passengers >= 0 && (boat.EmptySeats() < passengers || boat.minCrewCount > passengers))
                    continue;
                // Maybe it can't get away from there. Nobody should get in and out all the time.
                if (ferries.TryGetValue(boat, out var ferry) && Time.time - ferry.leftAt < REST_TIME)
                    continue;
                float distance = Vector3.Distance(boat.transform.position, point.transform.position);
                if (distance >= closest || !IsNearLand(boat))
                    continue;
                closest = distance;
                best = boat;
            }
            return best;
        }

        private static bool IsNearLand(Boat boat)
        {
            HalfSizeOf(boat, out float length, out float width);
            foreach (float reach in new[] { 1.5f, 5f })
            {
                for (int i = 0; i < 8; i++)
                {
                    float angle = i * Mathf.PI / 4f;
                    if (IsShallow(boat.transform.TransformPoint(new Vector3(Mathf.Sin(angle) * (width + reach), 0f, Mathf.Cos(angle) * (length + reach)))))
                        return true;
                }
            }
            return false;
        }

        #endregion
    }

    [HarmonyPatch(typeof(Squad), "MoveToSpawnPoint")]
    public class FerryMovePatch
    {
        static bool Prefix(Squad __instance, SpawnPoint spawnPoint) => !Ferry.GoTo(__instance, spawnPoint);
    }

    [HarmonyPatch(typeof(Squad), "IsInsideTargetOrderCaptureRadius")]
    public class FerryDropPatch
    {
        static void Postfix(Squad __instance, ref bool __result) => __result = Ferry.MayDrop(__instance, __result);
    }

    [HarmonyPatch(typeof(Squad), nameof(Squad.ExitVehicle))]
    public class FerryGiveUpPatch
    {
        static void Prefix(Squad __instance) => Ferry.GiveUp(__instance.squadVehicle);
    }

    [HarmonyPatch(typeof(Squad), nameof(Squad.OrderIsDone))]
    public class FerryOrderPatch
    {
        static void Postfix(Squad __instance, ref bool __result)
        {
            if (__result && Ferry.IsWaitingForSoldiers(__instance))
                __result = false;
        }
    }

    [HarmonyPatch(typeof(Seat), nameof(Seat.GetRaycastExitPosition))]
    public class FerryExitPatch
    {
        static void Postfix(Seat __instance, ref Vector3 __result)
        {
            if (Ferry.TryGetExit(__instance.vehicle, out var position))
                __result = position;
        }
    }

    [HarmonyPatch(typeof(SpawnPoint), nameof(SpawnPoint.GetAvailableVehicle), new[] { typeof(VehicleFilter), typeof(byte), typeof(int) },
        new[] { ArgumentType.Normal, ArgumentType.Out, ArgumentType.Normal })]
    public class FerryReusePatch
    {
        static void Postfix(SpawnPoint __instance, VehicleFilter filter, int passengers, ref Vehicle __result)
        {
            if (__result == null)
                __result = Ferry.FindAbandoned(__instance, filter, passengers);
        }
    }
}

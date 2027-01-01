using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace RavenM.Vehicles
{
    /// <summary>
    /// Settles which squad a ship belongs to. The game remembers it in both the squad and the ship. If these differ, the squad gets in,
    /// the game sends everyone out again as soon as they want to go somewhere because it isn't their ship, and then it starts over.
    /// This happened when two squads wanted the same ship, and when one of these was gone later.
    /// </summary>
    [HarmonyPatch(typeof(Squad), "UpdateOrders")]
    public class ShipCrewPatch
    {
        static bool Prefix(Squad __instance) => Settle(__instance);

        /// <returns>false if this squad is no more</returns>
        private static bool Settle(Squad squad)
        {
            var ship = squad.squadVehicle;
            if (ship == null || ship.dead || ship.claimingSquad == squad || !(ship is Boat) && !ship.TryGetComponent(out VehicleExtras _))
                return true;
            var owner = ship.claimingSquad;
            if (owner == null || owner.disbanded || owner.squadVehicle != ship && !owner.HasPlayerLeader())
            {
                ship.SquadClaim(squad);
                return true;
            }
            // It belongs to the others. Who is on board already becomes a part of their crew.
            squad.squadVehicle = null;
            if (squad.aiMembers.Any(x => x.actor.IsSeatedInVehicle(ship)) && !owner.HasPlayerLeader())
            {
                squad.JoinSquad(owner);
                return false;
            }
            foreach (var member in squad.aiMembers.Where(x => x.targetVehicle == ship).ToList())
                member.LeaveVehicle();
            return true;
        }
    }

    /// <summary>
    /// A squad that is gone or gets out must not take the ship away from others.
    /// </summary>
    [HarmonyPatch]
    public class ShipClaimPatch
    {
        static IEnumerable<MethodBase> TargetMethods()
        {
            yield return AccessTools.Method(typeof(Squad), "Disband");
            yield return AccessTools.Method(typeof(Squad), nameof(Squad.DropSquadVehicleClaim));
        }

        static void Prefix(Squad __instance)
        {
            var vehicle = __instance.squadVehicle;
            if (vehicle != null && vehicle.claimingSquad != null && vehicle.claimingSquad != __instance)
                __instance.squadVehicle = null;
        }
    }
}

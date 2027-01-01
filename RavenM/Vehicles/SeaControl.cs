using System.Collections.Generic;
using HarmonyLib;
using RavenM.Cities;
using UnityEngine;

namespace RavenM.Vehicles
{
    /// <summary>
    /// In the open sea, the ships that hold the water around a point take it, as there may be nobody who could go ashore.
    /// The soldiers on land only matter if no ships are there, or those of both teams.
    /// </summary>
    public static class SeaControl
    {
        /// <summary>More than the distance from which warships shell the coast, as long ships stop early, see FleetTactics</summary>
        public const float RANGE = 400f;
        /// <summary>As many soldiers as a ship counts for</summary>
        private const int LARGE_SHIP = 3, BOAT = 1;

        public static bool IsOpenSea => CitySceneConstructor.LoadedMap == CityMaps.OPEN_SEA;

        /// <summary>
        /// Can it still take part in the battle? Landing craft can, but they have to bring someone ashore.
        /// </summary>
        public static bool IsManned(Vehicle vehicle) => vehicle is Boat && !vehicle.dead && !vehicle.burning && vehicle.AnySeatsTaken();

        internal static void Count(CapturePoint point, ActorManager actors, List<int> attackers, ref int blue, ref int red)
        {
            if (!IsOpenSea)
                return;
            var place = point.transform.position;
            int blueShips = 0, redShips = 0;
            var crews = new List<Actor>();
            foreach (var vehicle in actors.vehicles)
            {
                if (vehicle == null || !IsManned(vehicle) || vehicle.aiType != Vehicle.AiType.Roam || vehicle.ownerTeam != 0 && vehicle.ownerTeam != 1)
                    continue;
                var offset = vehicle.transform.position - place;
                if (offset.x * offset.x + offset.z * offset.z > RANGE * RANGE)
                    continue;
                int weight = vehicle.TryGetComponent(out VehicleExtras extras) && extras.isBig ? LARGE_SHIP : BOAT;
                if (vehicle.ownerTeam == 0)
                    blueShips += weight;
                else
                    redShips += weight;
                foreach (var seat in vehicle.seats)
                {
                    if (seat != null && seat.occupant != null && !seat.occupant.dead)
                        crews.Add(seat.occupant);
                }
            }
            if (blueShips == 0 && redShips == 0)
                return;

            foreach (var actor in crews)
            {
                // Shows the player on board how far it is.
                var data = actors.actorData[actor.actorIndex];
                data.SetCurrentPoint(point);
                actors.actorData[actor.actorIndex] = data;
                // The same rule that the game has for soldiers
                bool isAttacker = point.owner >= 0 ? actor.team != point.owner : point.pendingOwner == actor.team;
                if (isAttacker && !attackers.Contains(actor.actorIndex))
                    attackers.Add(actor.actorIndex);
            }
            // Nobody takes it while both are there, unless soldiers fight for it on land.
            if (blueShips > 0 && redShips > 0)
                return;
            blue = blueShips;
            red = redShips;
        }
    }

    [HarmonyPatch(typeof(ActorManager), "UpdateCapturePointCircle")]
    public class SeaControlPatch
    {
        static void Postfix(ActorManager __instance, CapturePoint cp, ref int team0Count, ref int team1Count, List<int> ___attackingActors)
        {
            SeaControl.Count(cp, __instance, ___attackingActors, ref team0Count, ref team1Count);
        }
    }
}

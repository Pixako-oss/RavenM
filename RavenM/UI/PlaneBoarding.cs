using System.Linq;
using RavenM.Strategy;
using UnityEngine;

namespace RavenM.UI
{
    /// <summary>
    /// Lets this player fly one of the planes of their side in a battle of the strategy mode, and brings them new ammo.
    /// </summary>
    public class PlaneBoarding
    {
        private const float REARM_TIME = 15f;
        private const float EDGE = 120f;
        // The planes come after the soldiers.
        private const float START_TIME = 60f;
        private const float MAX_WAIT = 25f;

        private bool wantsPlane;
        private float aliveTime;
        private float battleTime;

        private float awayTime;
        private bool isRearmed;

        private static bool IsPlayerDead => LocalPlayer.actor == null || LocalPlayer.actor.dead;

        public void Update()
        {
            if (!StrategyGame.IsFighting || LocalPlayer.actor == null)
            {
                wantsPlane = false;
                battleTime = aliveTime = awayTime = 0f;
                return;
            }
            battleTime += Time.deltaTime;
            aliveTime = IsPlayerDead ? 0f : aliveTime + Time.deltaTime;

            // The game needs a moment to finish the spawn.
            if (wantsPlane && aliveTime > 0.5f)
                TryEnter();
            UpdateAmmo();
        }

        private void TryEnter()
        {
            // First those that still wait on a carrier, then the one that has the most space below.
            var plane = StrategyPlanes.GetFlying(LocalPlayer.actor.team).Where(x => x.Driver().aiControlled).OrderBy(x => Vehicles.CarrierDeck.IsWaiting(x) ? 0 : 1).ThenByDescending(x => x.altitude).FirstOrDefault();
            if (plane != null)
            {
                wantsPlane = false;
                bool isOnDeck = Vehicles.CarrierDeck.IsWaiting(plane);
                if (LocalPlayer.actor.EnterSeat(plane.seats[0], true, true))
                {
                    awayTime = 0f;
                    isRearmed = false;
                    IngameUI.ShowOverlayText(isOnDeck ? "SPEED UP TO TAKE OFF, AND FLY OFF THE MAP FOR NEW AMMO" : "FLY OFF THE MAP FOR NEW AMMO", 6f);
                }
            }
            else if (aliveTime > MAX_WAIT || battleTime > START_TIME + MAX_WAIT)
            {
                wantsPlane = false;
                IngameUI.ShowOverlayText("NO PLANE IS LEFT");
            }
        }

        private void UpdateAmmo()
        {
            var points = ActorManager.instance.spawnPoints;
            if (IsPlayerDead || points.Length == 0 || !LocalPlayer.actor.IsSeated() || LocalPlayer.actor.seat.vehicle is not Airplane plane)
            {
                awayTime = 0f;
                return;
            }

            var middle = points.Aggregate(Vector3.zero, (sum, x) => sum + x.transform.position) / points.Length;
            float DistanceTo(Vector3 place) => new Vector2(place.x - middle.x, place.z - middle.z).magnitude;
            if (DistanceTo(plane.transform.position) < points.Max(x => DistanceTo(x.transform.position)) + EDGE)
            {
                awayTime = 0f;
                isRearmed = false;
                return;
            }
            if (isRearmed)
                return;

            var weapons = plane.seats.SelectMany(x => x.weapons).Where(x => x != null).ToList();
            if (weapons.All(x => x.AmmoFull() && (x.HasInfiniteSpareAmmo() || x.spareAmmo >= x.configuration.spareAmmo)))
                return;
            if (awayTime == 0f)
                IngameUI.ShowOverlayText($"NEW AMMO IN {REARM_TIME:0} SECONDS, STAY OFF THE MAP");
            awayTime += Time.deltaTime;
            if (awayTime < REARM_TIME)
                return;
            foreach (var weapon in weapons)
            {
                weapon.InstantlyReload();
                if (!weapon.HasInfiniteSpareAmmo())
                    weapon.spareAmmo = weapon.configuration.spareAmmo;
            }
            isRearmed = true;
            awayTime = 0f;
            IngameUI.ShowOverlayText("THE PLANE HAS NEW AMMO");
        }

        public void Draw()
        {
            if (!StrategyGame.IsFighting || LocalPlayer.actor == null || !IsPlayerDead || !LoadoutUi.IsOpen())
                return;

            int count = StrategyPlanes.GetFlying(LocalPlayer.actor.team).Count(x => x.Driver().aiControlled);
            if (count == 0 && battleTime < START_TIME)
                count = StrategyGame.CountPlanes(LocalPlayer.actor.team);
            if (count == 0)
                return;
            if (MenuGui.Button(new Rect(MenuGui.Width / 2f - 200f, 12f, 400f, 54f), $"FLY A PLANE ({count} LEFT)", 24))
            {
                wantsPlane = true;
                LoadoutUi.instance.OnDeployClick();
            }
            // Deploying in the usual way means going on foot.
        }
    }
}

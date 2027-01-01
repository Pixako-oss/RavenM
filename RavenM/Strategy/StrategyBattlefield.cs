using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using UnityEngine;
using Random = UnityEngine.Random;

namespace RavenM.Strategy
{
    /// <summary>
    /// A battle of the strategy mode while it is played. Only the host has it.
    /// It runs in the game's Battle mode with one battalion, whose tickets are the soldiers of the divisions. Nobody comes back,
    /// except for players, who take over from another soldier.
    /// </summary>
    public class StrategyBattlefield
    {
        // A team that holds no point has to leave.
        private const float ROUT_TIME = 25f;
        private const float ROUT_GRACE = 60f;
        private const float DEPLOY_INTERVAL = 5f;

        private class Soldier
        {
            public int Unit;
            public int Group;
            public SoldierGroup Weapons;
            public bool IsDead;
        }

        private class Car
        {
            public int Unit;
            public int Group;
            public int Team;
            public VehicleKind Kind;
            public bool IsDeployed;
            public Vehicle Vehicle;

            // Unity destroys the object some time after the vehicle.
            public bool IsLost => IsDeployed && (Vehicle == null || Vehicle.dead || Vehicle.burning);
        }

        private readonly int[] soldierCounts;
        private readonly List<Soldier>[] soldiers = { new List<Soldier>(), new List<Soldier>() };
        private readonly Dictionary<Actor, Soldier> places = new Dictionary<Actor, Soldier>();
        private readonly int[] nextPlace = new int[2];
        private readonly List<Car> cars = new List<Car>();
        private readonly Dictionary<int, StrategySurvivors> start = new Dictionary<int, StrategySurvivors>();

        private bool isStarted;
        private float startTime;
        private float nextDeploy;
        private readonly float[] routTime = new float[2];
        private readonly bool[] isWarned = new bool[2];

        /// <summary>
        /// The team that has won, or -1 while it is still going on.
        /// </summary>
        public int Winner { get; private set; } = -1;
        public Dictionary<int, StrategySurvivors> Survivors { get; private set; }

        public StrategyBattlefield(StrategyState state, int[] soldierCounts)
        {
            this.soldierCounts = soldierCounts;
            for (int team = 0; team < 2; team++)
            {
                foreach (int id in state.Battle.Units[team])
                {
                    var unit = state.GetUnit(id);
                    var design = state.DesignOf(unit);
                    start[id] = new StrategySurvivors { Soldiers = (int[])unit.Soldiers.Clone(), Vehicles = (int[])unit.Vehicles.Clone() };
                    for (int i = 0; i < unit.Soldiers.Length; i++)
                    {
                        for (int j = 0; j < unit.Soldiers[i]; j++)
                            soldiers[team].Add(new Soldier { Unit = id, Group = i, Weapons = design.Soldiers[i] });
                    }
                    for (int i = 0; i < unit.Vehicles.Length; i++)
                    {
                        for (int j = 0; j < unit.Vehicles[i]; j++)
                            cars.Add(new Car { Unit = id, Group = i, Team = team, Kind = Arsenal.FindVehicle(design.Vehicles[i].Kind) });
                    }
                }
                // Mixed, so that the divisions arrive together.
                soldiers[team] = soldiers[team].OrderBy(x => Random.value).ToList();
            }
            cars = cars.OrderBy(x => Random.value).ToList();
        }

        #region Battle mode

        private static Traverse<T> Field<T>(BattleMode mode, string name) => Traverse.Create(mode).Field<T>(name);

        public void OnStart(BattleMode mode)
        {
            // The level was started again, so nothing has happened yet.
            places.Clear();
            nextPlace[0] = nextPlace[1] = 0;
            foreach (var soldier in soldiers.SelectMany(x => x))
                soldier.IsDead = false;
            foreach (var car in cars)
            {
                car.IsDeployed = false;
                car.Vehicle = null;
            }
            Winner = -1;
            Survivors = null;
            startTime = Time.time;
            isStarted = true;
            for (int i = 0; i < 2; i++)
            {
                routTime[i] = 0f;
                isWarned[i] = false;
            }

            var tickets = Field<int[]>(mode, "tickets").Value;
            for (int team = 0; team < 2; team++)
            {
                tickets[team] = soldierCounts[team];
                mode.maxActiveSoldiersAllowed[team] = soldierCounts[team];
                AccessTools.Method(typeof(BattleMode), "UpdateTicketLabel").Invoke(mode, new object[] { team });
            }
        }

        public void Update(BattleMode mode)
        {
            if (!isStarted || Winner != -1 || GameManager.gameOver)
                return;

            if (Time.time >= nextDeploy)
                DeployVehicles();

            if (Time.time < startTime + ROUT_GRACE)
                return;
            for (int team = 0; team < 2; team++)
            {
                if (ActorManager.instance.spawnPoints.Any(x => x.owner == team))
                {
                    routTime[team] = 0f;
                    isWarned[team] = false;
                    continue;
                }
                routTime[team] += Time.deltaTime;
                if (!isWarned[team])
                {
                    isWarned[team] = true;
                    IngameUI.ShowOverlayText($"{GameManager.instance.GetRichTextColorTeamName(team, ColorVariant.Default)} HAS NO POINTS LEFT AND IS ABOUT TO RETREAT");
                }
                if (routTime[team] >= ROUT_TIME)
                {
                    Retreat(team);
                    return;
                }
            }
        }

        public void OnDeath(Actor actor)
        {
            if (Winner == -1 && places.TryGetValue(actor, out var soldier))
                soldier.IsDead = true;
        }

        /// <summary>
        /// The other team wins, and the soldiers who are left get away.
        /// </summary>
        public void Retreat(int team)
        {
            // Losing the only battalion also tells everyone else that it is over.
            if (Winner == -1 && isStarted && !GameManager.gameOver && GameModeBase.activeGameMode is BattleMode mode)
                AccessTools.Method(typeof(BattleMode), "OnNoTicketsRemaining").Invoke(mode, new object[] { team });
        }

        public void OnWin(BattleMode mode, int winner)
        {
            if (Winner != -1 || winner < 0 || winner > 1)
                return;

            var tickets = Field<int[]>(mode, "tickets").Value;
            var left = start.ToDictionary(x => x.Key, x => new StrategySurvivors
            {
                Soldiers = (int[])x.Value.Soldiers.Clone(),
                Vehicles = (int[])x.Value.Vehicles.Clone(),
            });
            for (int team = 0; team < 2; team++)
            {
                int dead = Mathf.Clamp(soldierCounts[team] - tickets[team], 0, soldierCounts[team]);
                // The deaths of players and of those who replaced them belong to someone too.
                foreach (var soldier in soldiers[team].OrderBy(x => x.IsDead ? 0 : 1).ThenBy(x => Random.value).Take(dead))
                    left[soldier.Unit].Soldiers[soldier.Group]--;
            }
            foreach (var car in cars.Where(x => x.IsLost))
                left[car.Unit].Vehicles[car.Group]--;

            Survivors = left;
            Winner = winner;
        }

        #endregion

        #region Equipment

        /// <returns>null to leave it to the game</returns>
        public WeaponManager.LoadoutSet GetLoadout(Actor actor, WeaponManager.LoadoutSet usual)
        {
            if (!actor.aiControlled || actor.team < 0 || actor.team > 1)
                return null;
            if (!places.TryGetValue(actor, out var soldier))
            {
                var team = soldiers[actor.team];
                if (nextPlace[actor.team] >= team.Count)
                    return null;
                soldier = team[nextPlace[actor.team]++];
                places[actor] = soldier;
            }
            return GameArsenal.CreateLoadout(soldier.Weapons, usual);
        }

        /// <summary>
        /// Put the vehicles of the divisions on the free places of their team. The rest has to wait for more room.
        /// </summary>
        public void DeployVehicles()
        {
            nextDeploy = Time.time + DEPLOY_INTERVAL;
            if (cars.All(x => x.IsDeployed))
                return;

            var spawners = ActorManager.instance.spawnPoints.SelectMany(x => x.vehicleSpawners)
                .Where(x => x != null && x.enabled && x.spawnPoint != null && x.spawnPoint.owner >= 0).Distinct().OrderBy(x => Random.value).ToList();
            foreach (var car in cars.Where(x => !x.IsDeployed))
            {
                try
                {
                    Deploy(car, spawners);
                }
                catch (Exception e)
                {
                    Plugin.logger.LogError($"Cannot bring {car.Kind.Name} into the battle: {e}");
                }
            }
        }

        private static void Deploy(Car car, List<VehicleSpawner> spawners)
        {
            var prefab = GameArsenal.FindVehicle(car.Kind.Id, car.Team);
            var vehicle = prefab != null ? prefab.GetComponent<Vehicle>() : null;
            if (vehicle == null)
                return;

            var spawner = spawners.Where(x => x.spawnPoint.owner == car.Team && Fits(vehicle, x))
                .OrderBy(x => x.typeToSpawn.ToString() == car.Kind.Id ? 0 : x.VehiclePrefabIsAircraft() ? 1 : 2)
                .FirstOrDefault(x => IsFree(x) && !x.SpawnIsBlocked(vehicle));
            if (spawner == null)
                return;
            car.Vehicle = spawner.SpawnVehicle(prefab);
            car.IsDeployed = true;
        }

        private static bool Fits(Vehicle vehicle, VehicleSpawner spawner)
        {
            if (vehicle.IsWatercraft() || spawner.VehiclePrefabIsWatercraft())
                return vehicle.IsWatercraft() && spawner.VehiclePrefabIsWatercraft();
            // Helicopters can start anywhere, but cars don't belong on a runway.
            return vehicle.IsAircraft() || !spawner.VehiclePrefabIsAircraft();
        }

        private static bool IsFree(VehicleSpawner spawner)
        {
            var last = spawner.lastSpawnedVehicle;
            return last == null || last.dead || Vector3.Distance(last.transform.position, spawner.transform.position) > 15f;
        }

        #endregion
    }

    #region Patches

    [HarmonyPatch(typeof(BattleMode), nameof(BattleMode.StartGame))]
    public class StrategyBattleStartPatch
    {
        static void Postfix(BattleMode __instance) => StrategyGame.Battlefield?.OnStart(__instance);
    }

    [HarmonyPatch(typeof(BattleMode), nameof(BattleMode.PlayerAcceptedLoadoutFirstTime))]
    public class StrategyBattleNoBleedingPatch
    {
        static void Postfix(ref float ___allowTicketBleedTime)
        {
            // Tickets are soldiers here, and those don't vanish for a lost point.
            if (StrategyGame.Battlefield != null)
                ___allowTicketBleedTime = float.MaxValue;
        }
    }

    [HarmonyPatch(typeof(BattleMode), "Update")]
    public class StrategyBattleUpdatePatch
    {
        static void Postfix(BattleMode __instance) => StrategyGame.Battlefield?.Update(__instance);
    }

    [HarmonyPatch(typeof(BattleMode), nameof(BattleMode.ActorDied))]
    public class StrategyBattleDeathPatch
    {
        // Before the last ticket ends the battle.
        static void Prefix(Actor actor, bool wasSilentKill)
        {
            if (!wasSilentKill)
                StrategyGame.Battlefield?.OnDeath(actor);
        }
    }

    [HarmonyPatch(typeof(BattleMode), nameof(BattleMode.Win))]
    public class StrategyBattleWinPatch
    {
        static void Prefix(BattleMode __instance, int winningTeam) => StrategyGame.Battlefield?.OnWin(__instance, winningTeam);
    }

    [HarmonyPatch(typeof(GameModeBase), nameof(GameModeBase.GetLoadout))]
    public class StrategyBattleLoadoutPatch
    {
        static void Postfix(Actor actor, ref WeaponManager.LoadoutSet __result)
        {
            try
            {
                __result = StrategyGame.Battlefield?.GetLoadout(actor, __result) ?? __result;
            }
            catch (Exception e)
            {
                Plugin.logger.LogError($"Cannot give a soldier the weapons of the division: {e}");
            }
        }
    }

    /// <summary>
    /// Only the vehicles that belong to the divisions take part.
    /// </summary>
    [HarmonyPatch(typeof(GameManager), "SpawnAllVehicles")]
    public class StrategyBattleVehiclesPatch
    {
        static bool Prefix()
        {
            var battlefield = StrategyGame.Battlefield;
            if (battlefield == null)
                return true;
            foreach (var spawner in UnityEngine.Object.FindObjectsOfType<VehicleSpawner>())
                spawner.respawnType = VehicleSpawner.RespawnType.Never;
            battlefield.DeployVehicles();
            return false;
        }
    }

    #endregion
}

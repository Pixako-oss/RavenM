using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RavenM.RSPatch.Wrapper;
using RavenM.Vehicles;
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
        // Ships need longer to get somewhere and take a point back.
        private const float SEA_ROUT_TIME = 60f;
        // Someone else may get in, but a ship that nobody sails for so long doesn't count.
        private const float ABANDONED_TIME = 90f;
        private const float ROUT_GRACE = 60f;
        private const float DEPLOY_INTERVAL = 5f;
        // So that everyone knows the plane before someone gets in.
        private const float CREW_DELAY = 1f;
        // Planes start in the air if there is no place for them on a carrier until then.
        private const float CARRIER_WAIT = 20f, DECK_WAIT = 90f;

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
            public bool IsLost => IsDeployed && (Vehicle == null || Vehicle.dead || Vehicle.burning || Kind.IsAir && CrewTime == 0f && !Vehicle.HasDriver());

            /// <summary>
            /// Too large for most places of the maps, and too far from the soldiers, so its crew starts on board.
            /// </summary>
            public bool IsLargeShip => Kind.Id == VehicleModels.DESTROYER || Kind.Id == VehicleModels.CRUISER || Kind.Id == VehicleModels.BATTLESHIP || Kind.Id == VehicleModels.AIRCRAFT_CARRIER || Kind.Id == VehicleModels.CONVOY_SHIP;

            /// <summary>
            /// When the pilot of a plane or the crew of a large ship gets in, or 0 if that has happened. -1 if it can't take part.
            /// </summary>
            public float CrewTime;
            /// <summary>Starts from a carrier instead of in the air</summary>
            public bool IsOnDeck;
            public Order Order;
            public float NextGoal;
            /// <summary>When someone was last on board</summary>
            public float LastCrew;
        }

        private readonly int[] soldierCounts;
        private readonly List<Soldier>[] soldiers = { new List<Soldier>(), new List<Soldier>() };
        private readonly Dictionary<Actor, Soldier> places = new Dictionary<Actor, Soldier>();
        private readonly int[] nextPlace = new int[2];
        private readonly List<Car> cars = new List<Car>();
        private readonly Dictionary<int, StrategySurvivors> start = new Dictionary<int, StrategySurvivors>();

        /// <summary>null if this isn't a battle between ships</summary>
        private readonly SeaBattle sea;
        private readonly int attacker;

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
            attacker = state.Battle.Attacker;
            if (Cities.CityMaps.IsOpenSea(state.Battle.MapKey))
                sea = new SeaBattle();
            for (int team = 0; team < 2; team++)
            {
                foreach (int id in state.Battle.Units[team])
                {
                    var unit = state.GetUnit(id);
                    var design = state.DesignOf(unit);
                    start[id] = new StrategySurvivors { Soldiers = (int[])unit.Soldiers.Clone(), Vehicles = (int[])unit.Vehicles.Clone() };
                    // The rest of a division without supplies stays behind, and survives.
                    var readySoldiers = state.GetReadySoldiers(unit);
                    var readyVehicles = state.GetReadyVehicles(unit);
                    for (int i = 0; i < unit.Soldiers.Length; i++)
                    {
                        for (int j = 0; j < readySoldiers[i]; j++)
                            soldiers[team].Add(new Soldier { Unit = id, Group = i, Weapons = design.Soldiers[i] });
                    }
                    for (int i = 0; i < unit.Vehicles.Length; i++)
                    {
                        for (int j = 0; j < readyVehicles[i]; j++)
                            cars.Add(new Car { Unit = id, Group = i, Team = team, Kind = Arsenal.FindVehicle(design.Vehicles[i].Kind) });
                    }
                }
                // Mixed, so that the divisions arrive together.
                // The pilots have to be there first, as some places at the end belong to players.
                soldiers[team] = soldiers[team].OrderBy(x => state.DesignOf(state.GetUnit(x.Unit)).IsAir ? 0 : 1).ThenBy(x => Random.value).ToList();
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
                car.CrewTime = 0f;
                car.Order = null;
                car.IsOnDeck = false;
            }
            Winner = -1;
            Survivors = null;
            startTime = Time.time;
            sea?.Start(startTime + ROUT_GRACE);
            isStarted = true;
            for (int i = 0; i < 2; i++)
            {
                routTime[i] = 0f;
                isWarned[i] = false;
            }

            // The game already sets this for spectators.
            Field<float>(mode, "allowTicketBleedTime").Value = float.MaxValue;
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
            UpdatePlanesAndShips();

            if (Time.time < startTime + ROUT_GRACE)
                return;
            bool isStalemate = false;
            int seaLoser = sea == null ? -1 : FindSeaLoser(mode, out isStalemate);
            for (int team = 0; team < 2; team++)
            {
                // Planes can't hold anything, and nobody could reach them.
                bool hasPoints = ActorManager.instance.spawnPoints.Any(x => x.owner == team);
                bool hasGround = Field<int[]>(mode, "tickets").Value[team] > StrategyPlanes.GetFlying(team).Count;
                if (hasPoints && hasGround && seaLoser != team)
                {
                    routTime[team] = 0f;
                    isWarned[team] = false;
                    continue;
                }
                routTime[team] += Time.deltaTime;
                if (!isWarned[team])
                {
                    isWarned[team] = true;
                    string reason = !hasGround ? "ONLY HAS PLANES LEFT" : !hasPoints ? "HAS NO POINTS LEFT" : isStalemate ? "CAN'T WIN THIS ANY MORE" : "HAS NO SHIPS LEFT";
                    IngameUI.ShowOverlayText($"{GameManager.instance.GetRichTextColorTeamName(team, ColorVariant.Default)} {reason} AND IS ABOUT TO RETREAT");
                }
                if (routTime[team] >= (sea != null && (!hasPoints || isStalemate) ? SEA_ROUT_TIME : ROUT_TIME))
                {
                    Retreat(team);
                    return;
                }
            }
        }

        private int FindSeaLoser(BattleMode mode, out bool isStalemate)
        {
            var points = ActorManager.instance.spawnPoints;
            var tickets = Field<int[]>(mode, "tickets").Value;
            var sides = new SeaBattle.Side[2];
            for (int team = 0; team < 2; team++)
            {
                var ships = cars.Where(x => x.Team == team && IsShip(x)).ToList();
                sides[team] = new SeaBattle.Side
                {
                    Ships = ships.Count(x => CanFight(x, points)),
                    HadShips = ships.Count > 0,
                    Points = points.Count(x => x.owner == team),
                    Soldiers = tickets[team],
                };
            }
            return sea.FindLoser(Time.time, sides, points.Aggregate(0, (sum, x) => sum * 3 + x.owner + 1), attacker, out isStalemate);
        }

        private static bool IsShip(Car car) => car.Kind.IsNaval;

        private bool CanFight(Car car, SpawnPoint[] points)
        {
            if (car.IsLost || car.CrewTime < 0f)
                return false;
            if (car.IsDeployed)
            {
                if (SeaControl.IsManned(car.Vehicle))
                    car.LastCrew = Time.time;
                return Time.time < car.LastCrew + ABANDONED_TIME;
            }
            // It still waits for its crew, or for a place to start from.
            return car.IsLargeShip ? FindPilot(car) != null || Time.time < startTime + ROUT_GRACE + ABANDONED_TIME && soldiers[car.Team].Any(x => x.Unit == car.Unit && !x.IsDead)
                : points.Any(x => x.owner == car.Team && x.vehicleSpawners.Any(s => s != null && s.VehiclePrefabIsWatercraft()));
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
            foreach (var car in cars.Where(x => !x.IsDeployed && !x.Kind.IsAir && !x.IsLargeShip))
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

        private void Deploy(Car car, List<VehicleSpawner> spawners)
        {
            var prefab = GameArsenal.FindVehicle(car.Kind.Id, car.Team);
            var vehicle = prefab != null ? prefab.GetComponent<Vehicle>() : null;
            if (vehicle == null)
                return;

            var spawner = spawners.Where(x => x.spawnPoint.owner == car.Team && Fits(vehicle, x) && !IsReserved(x, car.Team))
                .OrderBy(x => GetRank(x, car, prefab))
                .FirstOrDefault(x => IsFree(x) && !x.SpawnIsBlocked(vehicle));
            if (spawner == null)
                return;
            car.Vehicle = spawner.SpawnVehicle(prefab);
            car.IsDeployed = true;
            car.LastCrew = Time.time;
        }

        /// <summary>
        /// How well a vehicle belongs to this place. Lower is better.
        /// </summary>
        private static int GetRank(VehicleSpawner spawner, Car car, GameObject prefab)
        {
            // The type of a place with its own vehicle is only a stand-in.
            if (spawner.prefab != null)
                return spawner.prefab == prefab ? 0 : 4;
            if (spawner.typeToSpawn.ToString() == car.Kind.Id)
                return 0;
            if (car.Kind.Id == VehicleModels.LANDING_CRAFT && spawner.typeToSpawn == VehicleSpawner.VehicleSpawnType.AttackBoat)
                return 1;
            return spawner.VehiclePrefabIsAircraft() ? 2 : 3;
        }

        /// <summary>
        /// Is this the place of a large ship that hasn't arrived yet?
        /// </summary>
        private bool IsReserved(VehicleSpawner spawner, int team)
        {
            return spawner.prefab != null && cars.Any(x => x.Team == team && x.IsLargeShip && !x.IsDeployed && x.CrewTime >= 0f
                && spawner.prefab == GameArsenal.FindVehicle(x.Kind.Id, team));
        }

        private void UpdatePlanesAndShips()
        {
            foreach (var plane in cars.Where(x => x.Kind.IsAir || x.IsLargeShip))
            {
                try
                {
                    if (plane.Kind.IsAir)
                        UpdatePlane(plane);
                    else
                        UpdateLargeShip(plane);
                }
                catch (Exception e)
                {
                    // Once is enough. It goes back to its base.
                    Plugin.logger.LogError($"Cannot bring {plane.Kind.Name} into the battle: {e}");
                    if (plane.Vehicle != null && plane.CrewTime > 0f)
                        UnityEngine.Object.Destroy(plane.Vehicle.gameObject);
                    plane.Vehicle = null;
                    plane.IsDeployed = false;
                    plane.CrewTime = -1f;
                }
            }
        }

        private void UpdatePlane(Car car)
        {
            if (car.CrewTime < 0f)
                return;
            if (!car.IsDeployed)
            {
                // Those who were assigned to the same division.
                if (FindPilot(car) == null)
                    return;
                var prefab = GameArsenal.FindVehicle(car.Kind.Id, car.Team);
                if (prefab == null || prefab.GetComponent<Airplane>() == null)
                    throw new InvalidOperationException("The game has no such plane.");
                bool hasCarrier = CarrierDeck.Exists(car.Team);
                // The carrier is still on its way.
                if (!hasCarrier && Time.time < startTime + CARRIER_WAIT && cars.Any(x => x.Team == car.Team && x.Kind.Id == VehicleModels.AIRCRAFT_CARRIER && !x.IsDeployed && x.CrewTime >= 0f))
                    return;
                if (hasCarrier)
                {
                    car.Vehicle = CarrierDeck.TryPlace(prefab, car.Team);
                    if (car.Vehicle != null)
                    {
                        car.IsOnDeck = true;
                        car.CrewTime = Time.time + CREW_DELAY;
                        car.IsDeployed = true;
                        car.LastCrew = Time.time;
                        return;
                    }
                    if (Time.time < startTime + DECK_WAIT)
                        return;
                }
                StrategyPlanes.FindStart(car.Team, cars.Count(x => x.Kind.IsAir && x.Team == car.Team && x.IsDeployed), out var position, out var rotation);
                car.Vehicle = UnityEngine.Object.Instantiate(prefab, position, rotation).GetComponent<Vehicle>();
                car.Vehicle.rigidbody.isKinematic = true;
                car.CrewTime = Time.time + CREW_DELAY;
                car.IsDeployed = true;
                car.LastCrew = Time.time;
                return;
            }
            if (car.Vehicle == null || car.Vehicle.dead)
                return;

            if (car.CrewTime > 0f)
            {
                if (Time.time < car.CrewTime)
                    return;
                var pilot = FindPilot(car);
                // All of them were killed on the ground. Another soldier can do it too.
                pilot ??= ActorManager.AliveActorsOnTeam(car.Team).FirstOrDefault(x => x.controller is AiActorController && !x.IsSeated());
                if (pilot == null)
                    return;
                var plane = (Airplane)car.Vehicle;
                if (!car.IsOnDeck)
                {
                    plane.rigidbody.isKinematic = false;
                    plane.rigidbody.velocity = plane.transform.forward * StrategyPlanes.START_SPEED;
                }
                if (!pilot.EnterSeat(plane.seats[0], false, true))
                    throw new InvalidOperationException("The pilot can't get in.");
                if (!car.IsOnDeck)
                    StrategyPlanes.FinishTakeoff(plane);
                car.CrewTime = 0f;

                // On its own, so that nobody waits for passengers.
                var controller = (AiActorController)pilot.controller;
                controller.squad?.DropMember(controller);
                plane.aiType = Vehicle.AiType.Roam;
                var home = ActorManager.instance.spawnPoints.OrderBy(x => x.owner == car.Team ? 0 : 1).First();
                car.Order = new Order(Order.OrderType.Roam, home, home, true);
                SetGoal(car);
                var squad = new Squad(new List<ActorController> { controller }, home, car.Order, plane, 0f);
                squad.allowRequestNewOrders = false;
                return;
            }
            if (Time.time >= car.NextGoal)
                SetGoal(car);
        }

        private void UpdateLargeShip(Car car)
        {
            if (car.CrewTime < 0f || car.IsDeployed && (car.CrewTime == 0f || car.Vehicle == null || car.Vehicle.dead))
                return;
            var model = VehicleModels.Find(car.Kind.Id);
            if (!car.IsDeployed)
            {
                if (FindPilot(car) == null)
                    return;
                var prefab = GameArsenal.FindVehicle(car.Kind.Id, car.Team);
                if (prefab == null)
                    throw new InvalidOperationException("The ship is missing.");
                // Many maps have no place for it, or not enough of them.
                var ship = prefab.GetComponent<Vehicle>();
                var berth = ActorManager.instance.spawnPoints.Where(x => x.owner == car.Team).SelectMany(x => x.vehicleSpawners)
                    .FirstOrDefault(x => x != null && x.enabled && x.prefab == prefab && IsFree(x) && !x.SpawnIsBlocked(ship));
                if (berth != null)
                {
                    car.Vehicle = berth.SpawnVehicle(prefab);
                }
                else if (OpenWater.TryFind(model, car.Team, out var position, out var rotation))
                {
                    car.Vehicle = UnityEngine.Object.Instantiate(prefab, position, rotation).GetComponent<Vehicle>();
                }
                else
                {
                    Plugin.logger.LogInfo($"There is no room for {car.Kind.Name} on this map");
                    car.CrewTime = -1f;
                    return;
                }
                car.CrewTime = Time.time + CREW_DELAY;
                car.IsDeployed = true;
                car.LastCrew = Time.time;
                return;
            }
            if (Time.time < car.CrewTime)
                return;

            // The other large ships of the division need someone too.
            var free = places.Where(x => IsFree(x.Key, x.Value, car)).Select(x => x.Key).ToList();
            int ships = cars.Count(x => x.Unit == car.Unit && x.IsLargeShip && x.CrewTime >= 0f && !(x.IsDeployed && x.CrewTime == 0f));
            int count = Mathf.Min(model.Seats.Count(x => x.Kind != ModelSeatKind.Passenger), Mathf.Max(1, free.Count / Mathf.Max(1, ships)));
            var crew = new List<ActorController>();
            foreach (var actor in free.Take(count))
            {
                if (!actor.EnterSeat(car.Vehicle.seats[crew.Count], false, true))
                    break;
                crew.Add(actor.controller);
            }
            if (crew.Count == 0)
                return;
            car.CrewTime = 0f;
            foreach (AiActorController member in crew)
                member.squad.DropMember(member);
            var place = car.Vehicle.transform.position;
            var home = ActorManager.instance.spawnPoints.OrderBy(x => x.owner == car.Team ? 0 : 1)
                .ThenBy(x => x.vehicleSpawners.Any(s => s != null && s.VehiclePrefabIsWatercraft()) ? 0 : 1)
                .ThenBy(x => Vector3.Distance(x.transform.position, place)).First();
            var squad = new Squad(crew, home, new Order(Order.OrderType.Roam, home, home, true), car.Vehicle, 0f);
            squad.allowRequestNewOrders = false;
        }

        /// <summary>
        /// Fly to someone on the other side, as most maps don't tell planes where to go.
        /// </summary>
        private static void SetGoal(Car car)
        {
            car.NextGoal = Time.time + Random.Range(8f, 14f);
            var enemies = ActorManager.AliveActorsOnTeam(1 - car.Team).Where(x => !x.IsSeated() || x.seat.vehicle is not Airplane).ToList();
            if (enemies.Count > 0)
                car.Order.SetOverrideTargetPosition(enemies[Random.Range(0, enemies.Count)].Position());
        }

        private Actor FindPilot(Car car)
        {
            return places.FirstOrDefault(x => IsFree(x.Key, x.Value, car)).Key;
        }

        private static bool IsFree(Actor actor, Soldier soldier, Car car)
        {
            return soldier.Unit == car.Unit && !soldier.IsDead && actor != null && !actor.dead && !actor.IsSeated()
                && actor.controller is AiActorController controller && controller.squad != null;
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
        // So that nobody waits for a friend who never finishes.
        private const float MAX_WAIT = 120f;
        private static BattleMode readyMode;

        /// <summary>
        /// The soldiers start when the host deploys, who can't do that before everyone is there. A spectator never deploys.
        /// </summary>
        static bool Prefix(BattleMode __instance)
        {
            if (StrategyGame.Battlefield == null || !GameManager.IsSpectating() || readyMode == __instance || FirstDeployPatch.IsEveryoneReady())
                return true;
            __instance.StartCoroutine(Wait(__instance));
            return false;
        }

        private static IEnumerator Wait(BattleMode mode)
        {
            for (float time = 0f; time < MAX_WAIT && !FirstDeployPatch.IsEveryoneReady(); time += 0.5f)
                yield return new WaitForSeconds(0.5f);
            readyMode = mode;
            // Usually sent when the host deploys.
            WLobby.SendNetworkGameObjectsHashesPacket();
            mode.PlayerAcceptedLoadoutFirstTime();
        }

        static void Postfix(ref float ___allowTicketBleedTime)
        {
            // Tickets are soldiers here, and those don't vanish for a lost point.
            if (StrategyGame.Battlefield != null)
                ___allowTicketBleedTime = float.MaxValue;
        }
    }

    /// <summary>
    /// The camera flies around the player at the end, but a spectator has no place on the map.
    /// </summary>
    [HarmonyPatch(typeof(FpsActorController), nameof(FpsActorController.PlayVictoryCameraAnimation))]
    public class SpectatorVictoryPatch
    {
        static bool Prefix(FpsActorController __instance)
        {
            if (!GameManager.IsSpectating() || !LobbySystem.instance.InLobby || !CampaignBattle.IsLobbyInCampaign)
                return true;
            // The same one that goes back to the menu for everyone else.
            __instance.StartCoroutine((IEnumerator)AccessTools.Method(typeof(FpsActorController), "VictoryAnimation").Invoke(__instance, new object[] { 2f, 8f }));
            return false;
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

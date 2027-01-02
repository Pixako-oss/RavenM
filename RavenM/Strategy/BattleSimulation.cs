using System;
using System.Collections.Generic;
using System.Linq;

namespace RavenM.Strategy
{
    /// <summary>
    /// Everyone in a battle that nobody plays: a soldier, or a vehicle with its crew.
    /// </summary>
    public class SimulatedFighter
    {
        public int Team;
        public int Unit;

        /// <summary>The index in the soldiers or vehicles of the division.</summary>
        public int Group;

        /// <summary>The id of its `VehicleKind`, or empty for a soldier.</summary>
        public string Kind = string.Empty;
        public bool IsVehicle => Kind != string.Empty;
        public bool IsPlane;
        public bool IsFlying;
        public bool IsNaval;
        public bool HasAntiArmor;

        /// <summary>Those who go down with it. Land vehicles only have a driver.</summary>
        public int Crew;

        // In meters, from the top left.
        public double X, Y;

        /// <summary>Where it is going, or looking to.</summary>
        public double HeadingX, HeadingY;

        public double Price;
        public double MaxHealth, Health;
        public double Power;
        public double Range, Speed;
        public double Radius;
        public bool IsDead => Health <= 0.0;

        internal SimulatedFighter Target;
        internal double NextTarget, NextShot;
        internal double GoalX, GoalY;

        /// <summary>The part of its speed that keeps the division together on the way.</summary>
        internal double MarchSpeed = 1.0;
    }

    public struct SimulatedShot
    {
        public double Time;
        public int Team;
        public double FromX, FromY, ToX, ToY;
        public bool IsHeavy;
    }

    public struct SimulatedWreck
    {
        public double Time;
        public int Team;
        public double X, Y;
        public double Radius;
        public bool IsVehicle;
        public bool IsSunk;
    }

    /// <summary>
    /// Something on the land that vehicles have to drive around, and that protects soldiers.
    /// </summary>
    public struct SimulatedCover
    {
        public double X, Y, Radius;
        public bool IsHouse;
    }

    /// <summary>
    /// A small battle from above, for those that the players don't want to fight themselves. Blue comes from the left.
    /// It gives the same result for everyone with the same board and seed, so that all players can watch it on their own. Only
    /// the result of the host counts.
    /// </summary>
    public class BattleSimulation
    {
        public const double WIDTH = 400.0, HEIGHT = 250.0;

        /// <summary>How much faster than in reality it is shown.</summary>
        public const double PACE = 8.0;
        private const double STEP = 0.2;

        /// <summary>How long everyone sees the winner, in the time of the battle.</summary>
        private const double END_TIME = 3.5 * PACE;
        /// <summary>After this, everyone fights harder and harder, so that no battle goes on forever.</summary>
        private const double PRESSURE_TIME = 120.0;
        private const double LONGEST_TIME = 420.0;

        /// <summary>The part of its price that each fighter destroys in a second, on average.</summary>
        private const double DAMAGE = 0.022;
        private const double DEFENDER_HEALTH = 1.05;
        private const double PLANE_WAY = 90.0;
        private const int SHORE_POINTS = 9;

        public readonly int Seed;
        public readonly bool IsSea;
        public readonly bool IsCoast;

        /// <summary>Those who are still alive.</summary>
        public readonly List<SimulatedFighter> Fighters = new List<SimulatedFighter>();
        public readonly List<SimulatedShot> Shots = new List<SimulatedShot>();
        public readonly List<SimulatedWreck> Wrecks = new List<SimulatedWreck>();
        public readonly List<SimulatedCover> Cover = new List<SimulatedCover>();

        public double Time { get; private set; }

        /// <summary>The team that has won, or -1</summary>
        public int Winner { get; private set; } = -1;

        /// <summary>Has everyone had the time to see who won?</summary>
        public bool IsOver => Winner != -1 && Time >= endTime + END_TIME;

        /// <summary>What each division has lost.</summary>
        public readonly Dictionary<int, StrategySurvivors> Losses = new Dictionary<int, StrategySurvivors>();

        private readonly Random random;
        private readonly int attacker;
        private readonly double[] shore;
        private readonly double[] luck = new double[2];
        private readonly double[] limits = new double[2];
        private readonly double[] startPower = new double[2];
        private double endTime;
        private double rest;

        /// <param name="ready">For each division in the order of the battle, the soldiers and then the vehicles of its groups that fight</param>
        public BattleSimulation(StrategyState state, StrategyBattle battle, int[] ready, int seed)
        {
            Seed = seed;
            random = new Random(seed);
            attacker = battle.Attacker;

            int next = 0;
            foreach (var unit in battle.Units.SelectMany(x => x).Select(state.GetUnit))
            {
                var soldiers = ready.Skip(next).Take(unit.Soldiers.Length).ToArray();
                var vehicles = ready.Skip(next + unit.Soldiers.Length).Take(unit.Vehicles.Length).ToArray();
                next += unit.Soldiers.Length + unit.Vehicles.Length;
                Losses[unit.Id] = new StrategySurvivors { Soldiers = new int[unit.Soldiers.Length], Vehicles = new int[unit.Vehicles.Length] };
                AddFighters(unit, state.DesignOf(unit), soldiers, vehicles);
                var members = Fighters.Where(x => x.Unit == unit.Id).ToList();
                foreach (var fighter in members)
                    fighter.MarchSpeed = members.Min(x => x.Speed) / fighter.Speed;
            }

            bool hasLand = Fighters.Any(x => !x.IsNaval && !x.IsPlane);
            bool hasShips = Fighters.Any(x => x.IsNaval);
            IsSea = hasShips && !hasLand;
            IsCoast = hasShips && hasLand;
            shore = Enumerable.Range(0, SHORE_POINTS).Select(x => IsSea ? HEIGHT * 2.0 : IsCoast ? HEIGHT * (0.38 + random.NextDouble() * 0.1) : -HEIGHT).ToArray();
            AddCover(battle.City != -1);
            PlaceFighters(battle);

            for (int team = 0; team < 2; team++)
            {
                luck[team] = 0.88 + random.NextDouble() * 0.24;
                startPower[team] = GetPower(team);
                // The losers run away before all of them are dead.
                limits[team] = startPower[team] * (0.05 + random.NextDouble() * 0.15);
            }
        }

        #region Start

        private void AddFighters(StrategyUnit unit, DivisionDesign design, int[] soldiers, int[] vehicles)
        {
            // Everyone is on board, unless the ships had to stay behind.
            bool isAboard = (design.IsNaval || design.IsAir) && vehicles.Sum() > 0;
            int crew = soldiers.Sum(), places = vehicles.Sum();
            for (int i = 0; i < vehicles.Length; i++)
            {
                for (int j = 0; j < vehicles[i]; j++)
                {
                    // Land vehicles only have a driver, and the others walk.
                    int share = isAboard ? (crew + places - 1) / places : Math.Min(crew, 1);
                    crew -= share;
                    for (int k = 0; k < share && !isAboard; k++)
                        soldiers[Array.IndexOf(soldiers, soldiers.Max())]--;
                    places--;
                    var fighter = new SimulatedFighter { Kind = design.Vehicles[i].Kind, Group = i, Crew = share, Price = design.Vehicles[i].Price, IsNaval = design.IsNaval, IsPlane = design.IsAir };
                    SetAbilities(fighter);
                    Add(fighter);
                }
            }
            for (int i = 0; i < soldiers.Length && !isAboard; i++)
            {
                var group = design.Soldiers[i];
                for (int j = 0; j < soldiers[i]; j++)
                {
                    Add(new SimulatedFighter
                    {
                        Group = i, Price = group.Price, IsNaval = design.IsNaval, IsPlane = design.IsAir, IsFlying = design.IsAir, Speed = 4.5, Radius = 2.0,
                        Range = group.Weapons[0] == "@MARKSMAN" ? 80.0 : 55.0,
                        HasAntiArmor = group.Weapons[(int)WeaponSlot.LargeGear] != string.Empty,
                    });
                }
            }

            void Add(SimulatedFighter fighter)
            {
                fighter.Team = unit.Team;
                fighter.Unit = unit.Id;
                fighter.Price = Math.Max(1.0, fighter.Price);
                fighter.MaxHealth = fighter.Health = fighter.Price * (unit.Team == attacker ? 1.0 : DEFENDER_HEALTH);
                // These are worth a lot, but have few weapons.
                var kind = Arsenal.FindVehicle(fighter.Kind);
                fighter.Power = kind != null && (kind.IsConvoy || kind.PlaneRoom > 0) ? fighter.Price / 4.0 : fighter.Price;
                fighter.HeadingX = unit.Team == 0 ? 1.0 : -1.0;
                fighter.NextTarget = random.NextDouble();
                fighter.NextShot = random.NextDouble() * 4.0;
                Fighters.Add(fighter);
            }
        }

        private static void SetAbilities(SimulatedFighter fighter)
        {
            void Set(double range, double speed, double radius)
            {
                fighter.Range = range;
                fighter.Speed = speed;
                fighter.Radius = radius;
            }
            switch (fighter.Kind)
            {
                case "JeepMachineGun": Set(70.0, 11.0, 5.0); break;
                case "Apc": Set(75.0, 8.0, 6.0); break;
                case "Tank": Set(95.0, 7.0, 6.5); break;
                case "mobile_artillery": Set(220.0, 5.0, 6.5); break;
                case "TransportHelicopter": Set(60.0, 16.0, 7.0); break;
                case "AttackHelicopter": Set(85.0, 16.0, 7.0); break;
                case "Rhib": Set(65.0, 12.0, 5.0); break;
                case "AttackBoat": Set(85.0, 11.0, 6.0); break;
                case "landing_craft": Set(60.0, 7.0, 7.0); break;
                case "convoy_ship": Set(60.0, 5.0, 9.0); break;
                case "destroyer": Set(130.0, 7.0, 11.0); break;
                case "cruiser": Set(155.0, 6.0, 13.0); break;
                case "battleship": Set(180.0, 5.0, 15.0); break;
                case "aircraft_carrier": Set(110.0, 4.0, 16.0); break;
                case "AttackPlane": Set(70.0, 34.0, 7.0); break;
                case "BomberPlane": Set(35.0, 27.0, 8.0); break;
                default: Set(55.0, 12.0, 4.5); break;
            }
            fighter.IsFlying = fighter.IsPlane || fighter.Kind.EndsWith("Helicopter");
        }

        private void AddCover(bool isCity)
        {
            if (IsSea)
                return;
            if (isCity)
            {
                // Blocks with streets between them, in the middle and on the side of the defender.
                double left = attacker == 0 ? 0.36 : 0.14;
                for (int column = 0; column < 7; column++)
                {
                    for (int row = 0; row < 7; row++)
                    {
                        double x = WIDTH * left + column * 29.0 + random.NextDouble() * 5.0, y = 22.0 + row * 34.0 + random.NextDouble() * 6.0;
                        double radius = 5.5 + random.NextDouble() * 3.0;
                        if (random.NextDouble() < 0.75 && y > GetShore(x) + 14.0)
                            Cover.Add(new SimulatedCover { X = x, Y = y, Radius = radius, IsHouse = true });
                    }
                }
            }
            for (int i = 0; i < (isCity ? 30 : 70); i++)
            {
                double x = random.NextDouble() * WIDTH, y = random.NextDouble() * HEIGHT, radius = 3.0 + random.NextDouble() * 4.0;
                if (y > GetShore(x) + 8.0 && !Cover.Any(c => c.IsHouse && Distance(c.X - x, c.Y - y) < c.Radius + radius + 3.0))
                    Cover.Add(new SimulatedCover { X = x, Y = y, Radius = radius });
            }
        }

        /// <summary>
        /// Each division has its own part of the field. The defender is already closer to the middle.
        /// </summary>
        private void PlaceFighters(StrategyBattle battle)
        {
            for (int team = 0; team < 2; team++)
            {
                double front = team == attacker ? 0.14 : 0.3;
                foreach (bool isNaval in new[] { false, true })
                {
                    var units = battle.Units[team].Where(x => Fighters.Any(f => f.Unit == x && f.IsNaval == isNaval)).ToList();
                    double top = !IsCoast ? 0.0 : isNaval ? 0.0 : HEIGHT * 0.48;
                    double bottom = IsCoast && isNaval ? HEIGHT * 0.38 : HEIGHT;
                    for (int i = 0; i < units.Count; i++)
                    {
                        double lane = (bottom - top) / units.Count;
                        foreach (var fighter in Fighters.Where(x => x.Unit == units[i] && x.IsNaval == isNaval))
                        {
                            double depth = fighter.IsPlane ? -0.1 - random.NextDouble() * 0.15
                                : fighter.Kind == "mobile_artillery" ? 0.03 + random.NextDouble() * 0.04 : front - random.NextDouble() * 0.11;
                            fighter.X = WIDTH * (team == 0 ? depth : 1.0 - depth);
                            fighter.Y = top + lane * (i + 0.12 + random.NextDouble() * 0.76);
                            fighter.GoalX = WIDTH / 2.0;
                            fighter.GoalY = fighter.Y;
                            if (!fighter.IsPlane)
                                StayInside(fighter);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Everything above this is water.
        /// </summary>
        public double GetShore(double x)
        {
            double place = Math.Max(0.0, Math.Min(0.999, x / WIDTH)) * (SHORE_POINTS - 1);
            int index = (int)place;
            return shore[index] + (shore[index + 1] - shore[index]) * (place - index);
        }

        #endregion

        #region Numbers

        /// <summary>
        /// The soldiers of a team who are still alive, with those in ships and planes.
        /// </summary>
        public int CountSoldiers(int team) => Fighters.Where(x => x.Team == team).Sum(x => x.IsVehicle ? x.Crew : 1);
        public int CountVehicles(int team) => Fighters.Count(x => x.Team == team && x.IsVehicle);

        /// <summary>
        /// How much of its strength a team still has, from 0 to 1.
        /// </summary>
        public double GetStrength(int team) => startPower[team] <= 0.0 ? 0.0 : Math.Min(1.0, GetPower(team) / startPower[team]);

        private double GetPower(int team) => Fighters.Where(x => x.Team == team).Sum(x => x.Power);

        /// <summary>
        /// Planes can't win on their own.
        /// </summary>
        private bool IsBeaten(int team) => Fighters.All(x => x.Team != team || x.IsPlane) || GetPower(team) <= limits[team];

        #endregion

        #region Battle

        /// <param name="time">in real seconds</param>
        public void Advance(double time)
        {
            rest += time * PACE;
            while (rest >= STEP && !IsOver)
            {
                rest -= STEP;
                Step();
            }
        }

        /// <summary>
        /// Don't wait for the rest of it.
        /// </summary>
        public void Finish()
        {
            while (!IsOver)
                Step();
        }

        private void Step()
        {
            Time += STEP;
            Shots.RemoveAll(x => Time > x.Time + 4.0);
            for (int i = 0; i < Fighters.Count; i++)
            {
                var fighter = Fighters[i];
                if (fighter.IsDead)
                    continue;
                if (Winner != -1)
                {
                    // The losers run away, and the others stay where they are.
                    if (fighter.Team != Winner)
                        Walk(fighter, fighter.X + (fighter.Team == 0 ? -100.0 : 100.0), fighter.Y, 1.6);
                    else if (fighter.IsPlane)
                        Fly(fighter);
                }
                else
                    Act(fighter);
            }
            Fighters.RemoveAll(x => x.IsDead);
            if (Winner == -1)
                FindWinner();
        }

        private void FindWinner()
        {
            bool isBlueBeaten = IsBeaten(0), isRedBeaten = IsBeaten(1);
            if (isBlueBeaten && isRedBeaten)
                Winner = 1 - attacker;
            else if (isBlueBeaten || isRedBeaten)
                Winner = isBlueBeaten ? 1 : 0;
            else if (Time >= LONGEST_TIME)
                Winner = GetPower(attacker) > GetPower(1 - attacker) ? attacker : 1 - attacker;
            if (Winner != -1)
                endTime = Time;
        }

        private void Act(SimulatedFighter fighter)
        {
            if (fighter.Target == null || fighter.Target.IsDead || Time >= fighter.NextTarget)
            {
                fighter.Target = FindTarget(fighter);
                fighter.NextTarget = Time + 1.5 + random.NextDouble();
            }
            var target = fighter.Target;
            if (target == null)
                return;

            double x = target.X - fighter.X, y = target.Y - fighter.Y;
            double distance = Distance(x, y);
            if (fighter.IsPlane)
                Fly(fighter);
            else
            {
                // The defenders wait for a while. In the end everyone has to come closer.
                double stop = fighter.Range * (Time < PRESSURE_TIME ? 0.8 : 0.4);
                bool isWaiting = fighter.Team != attacker && Time < 40.0 && distance > fighter.Range * 1.6;
                if (distance > stop && !isWaiting)
                    Walk(fighter, target.X, target.Y, distance > fighter.Range ? fighter.MarchSpeed : 1.0);
                else
                {
                    Walk(fighter, fighter.X, fighter.Y, 0.0);
                    fighter.HeadingX = x / Math.Max(0.1, distance);
                    fighter.HeadingY = y / Math.Max(0.1, distance);
                }
            }
            if (distance <= fighter.Range && Time >= fighter.NextShot)
                Shoot(fighter, target);
        }

        private SimulatedFighter FindTarget(SimulatedFighter fighter)
        {
            SimulatedFighter best = null;
            double bestValue = double.MaxValue;
            foreach (var other in Fighters)
            {
                if (other.Team == fighter.Team || other.IsDead)
                    continue;
                double value = Distance(other.X - fighter.X, other.Y - fighter.Y) / GetEffect(fighter, other);
                // Nobody runs after a plane, and it comes back anyway.
                if (other.IsPlane)
                    value += fighter.Range;
                if (value < bestValue)
                {
                    bestValue = value;
                    best = other;
                }
            }
            return best;
        }

        /// <summary>
        /// How well its weapons work against the other one.
        /// </summary>
        private static double GetEffect(SimulatedFighter fighter, SimulatedFighter target)
        {
            if (target.IsPlane)
                return fighter.Kind == "AttackPlane" ? 1.5 : 0.6;
            if (!fighter.IsVehicle && target.IsVehicle)
                return fighter.HasAntiArmor ? 1.4 : 0.7;
            return 1.0;
        }

        private void Shoot(SimulatedFighter fighter, SimulatedFighter target)
        {
            // A shot of a large gun hits everyone around it.
            double strength = fighter.IsVehicle ? Math.Max(6.0, Math.Min(70.0, fighter.Price / 5.0)) : fighter.Price * 0.5;
            fighter.NextShot = Time + strength / (fighter.Power * DAMAGE) * (0.7 + random.NextDouble() * 0.6);

            double pressure = 1.0 + Math.Max(0.0, Time - PRESSURE_TIME) / 40.0;
            double damage = strength * luck[fighter.Team] * pressure * GetEffect(fighter, target) * random.NextDouble() * 2.0;
            bool isHeavy = strength >= 20.0;
            double x = target.X, y = target.Y;
            Shots.Add(new SimulatedShot
            {
                Time = Time, Team = fighter.Team, FromX = fighter.X, FromY = fighter.Y, IsHeavy = isHeavy,
                ToX = x + (random.NextDouble() - 0.5) * 4.0, ToY = y + (random.NextDouble() - 0.5) * 4.0,
            });
            damage = Hit(target, damage);
            if (!isHeavy || damage <= 0.0)
                return;
            foreach (var other in Fighters.Where(o => o.Team == target.Team && !o.IsDead && o.IsFlying == target.IsFlying && Distance(o.X - x, o.Y - y) < 14.0)
                .OrderBy(o => Distance(o.X - x, o.Y - y)).ToList())
            {
                damage = Hit(other, damage);
                if (damage <= 0.0)
                    return;
            }
        }

        /// <returns>what is left of the damage</returns>
        private double Hit(SimulatedFighter target, double damage)
        {
            if (!target.IsVehicle && Cover.Any(x => Distance(x.X - target.X, x.Y - target.Y) < x.Radius + 2.0))
                damage *= 0.75;
            double left = damage - target.Health;
            target.Health -= damage;
            if (!target.IsDead)
                return 0.0;

            Wrecks.Add(new SimulatedWreck
            {
                Time = Time, Team = target.Team, X = target.X, Y = target.Y, Radius = target.Radius, IsVehicle = target.IsVehicle,
                IsSunk = target.Y < GetShore(target.X),
            });
            var losses = Losses[target.Unit];
            (target.IsVehicle ? losses.Vehicles : losses.Soldiers)[target.Group]++;
            // It doesn't matter who of them is who.
            lostCrews.TryGetValue(target.Unit, out int crew);
            lostCrews[target.Unit] = crew + target.Crew;
            return left;
        }

        private readonly Dictionary<int, int> lostCrews = new Dictionary<int, int>();

        /// <summary>
        /// What is left of a division that had this before the battle.
        /// </summary>
        public StrategySurvivors GetSurvivors(StrategyUnit unit)
        {
            var losses = Losses[unit.Id];
            var left = new StrategySurvivors
            {
                Soldiers = unit.Soldiers.Select((x, i) => x - losses.Soldiers[i]).ToArray(),
                Vehicles = unit.Vehicles.Select((x, i) => x - losses.Vehicles[i]).ToArray(),
            };
            lostCrews.TryGetValue(unit.Id, out int crew);
            for (int i = 0; i < left.Soldiers.Length; i++)
            {
                int lost = Math.Min(left.Soldiers[i], crew);
                left.Soldiers[i] -= lost;
                crew -= lost;
            }
            return left;
        }

        #endregion

        #region Movement

        private static double Distance(double x, double y) => Math.Sqrt(x * x + y * y);

        private void Walk(SimulatedFighter fighter, double goalX, double goalY, double speed)
        {
            double x = goalX - fighter.X, y = goalY - fighter.Y;
            double distance = Distance(x, y);
            double length = fighter.Speed * speed * STEP;
            if (distance > 0.1 && speed > 0.0)
            {
                fighter.HeadingX = x / distance;
                fighter.HeadingY = y / distance;
                fighter.X += fighter.HeadingX * length;
                fighter.Y += fighter.HeadingY * length;
            }

            // Keep some distance from each other.
            foreach (var other in Fighters)
            {
                if (other == fighter || other.IsPlane || other.IsFlying != fighter.IsFlying)
                    continue;
                double space = (fighter.Radius + other.Radius) * (fighter.IsVehicle && other.IsVehicle ? 1.5 : 1.1);
                double awayX = fighter.X - other.X, awayY = fighter.Y - other.Y;
                if (Math.Abs(awayX) >= space || Math.Abs(awayY) >= space)
                    continue;
                double gap = Distance(awayX, awayY);
                if (gap >= space || gap < 0.01)
                    continue;
                // The lighter one makes room.
                double push = Math.Min(space - gap, fighter.Speed * STEP) * 0.5 * (fighter.Radius < other.Radius ? 1.6 : 0.7);
                fighter.X += awayX / gap * push;
                fighter.Y += awayY / gap * push;
            }

            // In the end they go straight on, as some may not find the way.
            if (fighter.IsVehicle && !fighter.IsFlying && !fighter.IsNaval && Time < PRESSURE_TIME)
            {
                foreach (var cover in Cover)
                {
                    double space = cover.Radius + fighter.Radius * 0.7;
                    double awayX = fighter.X - cover.X, awayY = fighter.Y - cover.Y;
                    double gap = Distance(awayX, awayY);
                    if (gap >= space || gap < 0.01)
                        continue;
                    fighter.X = cover.X + awayX / gap * space;
                    fighter.Y = cover.Y + awayY / gap * space;
                    // Around it, on the side that is closer.
                    double side = fighter.HeadingX * awayY - fighter.HeadingY * awayX >= 0.0 ? 1.0 : -1.0;
                    fighter.X -= fighter.HeadingY * side * length * 0.7;
                    fighter.Y += fighter.HeadingX * side * length * 0.7;
                }
            }
            StayInside(fighter);
        }

        private void StayInside(SimulatedFighter fighter)
        {
            // Those who run away may leave.
            if (Winner == -1)
                fighter.X = Math.Max(fighter.Radius, Math.Min(WIDTH - fighter.Radius, fighter.X));
            double top = fighter.Radius, bottom = HEIGHT - fighter.Radius;
            if (IsCoast && fighter.IsNaval)
                bottom = GetShore(fighter.X) - fighter.Radius * 0.6;
            else if (IsCoast && !fighter.IsFlying)
                top = GetShore(fighter.X) + fighter.Radius + 2.0;
            fighter.Y = Math.Max(top, Math.Min(bottom, fighter.Y));
        }

        /// <summary>
        /// Planes can't stop, so they fly over their target and turn around.
        /// </summary>
        private void Fly(SimulatedFighter plane)
        {
            double x = plane.GoalX - plane.X, y = plane.GoalY - plane.Y;
            double distance = Distance(x, y);
            if (distance < 16.0)
            {
                var target = plane.Target;
                double toX = target != null ? target.X : WIDTH / 2.0, toY = target != null ? target.Y : HEIGHT / 2.0;
                x = toX - plane.X;
                y = toY - plane.Y;
                distance = Math.Max(1.0, Distance(x, y));
                plane.GoalX = Math.Max(20.0, Math.Min(WIDTH - 20.0, toX + x / distance * PLANE_WAY + (random.NextDouble() - 0.5) * 60.0));
                plane.GoalY = Math.Max(20.0, Math.Min(HEIGHT - 20.0, toY + y / distance * PLANE_WAY + (random.NextDouble() - 0.5) * 60.0));
                x = plane.GoalX - plane.X;
                y = plane.GoalY - plane.Y;
                distance = Math.Max(1.0, Distance(x, y));
            }
            plane.HeadingX += (x / distance - plane.HeadingX) * 0.14;
            plane.HeadingY += (y / distance - plane.HeadingY) * 0.14;
            double length = Distance(plane.HeadingX, plane.HeadingY);
            if (length < 0.05)
            {
                // Right behind it.
                plane.HeadingX = -y / distance;
                plane.HeadingY = x / distance;
                length = 1.0;
            }
            plane.HeadingX /= length;
            plane.HeadingY /= length;
            plane.X += plane.HeadingX * plane.Speed * STEP;
            plane.Y += plane.HeadingY * plane.Speed * STEP;
        }

        #endregion
    }
}

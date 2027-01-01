using System;
using System.Collections.Generic;
using System.Linq;
using RavenM.Conquest;

namespace RavenM.Strategy
{
    /// <summary>
    /// A place without a city that is worth something to whoever controls the land there.
    /// </summary>
    public class StrategySpot
    {
        public readonly string Name;
        /// <summary>
        /// Only lets the ships of one team through. Otherwise it is an oil field.
        /// </summary>
        public readonly bool IsStrait;
        public readonly BoardPoint Position;
        /// <summary>
        /// The cell of the grid that decides who has it.
        /// </summary>
        public readonly int Cell;

        public StrategySpot(string name, bool isStrait, float latitude, float longitude)
        {
            Name = name;
            IsStrait = isStrait;
            var place = new EarthCity(string.Empty, name, latitude, longitude);
            Position = new BoardPoint(place.X, place.Y);
            if (!EarthGrid.Instance.TryFindNearest(Position, false, 0, 0.02f, out var land))
                throw new InvalidOperationException($"{name} is not on land.");
            Cell = EarthGrid.Instance.CellAt(land);
            if (!isStrait)
                Position = land;
        }
    }

    public partial class StrategyState
    {
        /// <summary>
        /// How much cheaper each oil field makes land vehicles and planes.
        /// </summary>
        public const float OIL_DISCOUNT = 0.08f;
        private const float MAX_OIL_DISCOUNT = 0.4f;
        /// <summary>
        /// Ships of the other team can't get this close to a strait.
        /// </summary>
        private const float STRAIT_RADIUS = 0.006f;

        private static StrategySpot[] spots;

        /// <summary>
        /// The straits come first.
        /// </summary>
        public static StrategySpot[] Spots => spots ??= new[]
        {
            new StrategySpot("Suez Canal", true, 30.5f, 32.4f),
            new StrategySpot("Panama Canal", true, 9.2f, -79.65f),
            new StrategySpot("Bosporus", true, 41.1f, 29.05f),
            new StrategySpot("Strait of Gibraltar", true, 36f, -5.5f),
            new StrategySpot("Persian Gulf oil", false, 29f, 47.3f),
            new StrategySpot("Baku oil", false, 40.3f, 49f),
            new StrategySpot("Siberian oil", false, 61f, 73.5f),
            new StrategySpot("Texas oil", false, 31.8f, -102.3f),
            new StrategySpot("Alaska oil", false, 69.5f, -149f),
            new StrategySpot("Alberta oil", false, 57f, -112f),
            new StrategySpot("Orinoco oil", false, 8.5f, -64f),
            new StrategySpot("Libyan oil", false, 28.5f, 20f),
            new StrategySpot("Angolan oil", false, -9f, 14.5f),
            new StrategySpot("Daqing oil", false, 46.5f, 125f),
            new StrategySpot("Borneo oil", false, -0.5f, 116.5f),
            new StrategySpot("Cooper Basin oil", false, -27.5f, 140.5f),
        };

        // Which seas are still connected, for each set of straits that are closed. They rarely change.
        private static readonly Dictionary<int, SeaBlock> blocks = new Dictionary<int, SeaBlock>();
        private const int MAX_BLOCKS = 4;
        private int[] lastStraits;

        /// <returns>-1 if nobody has it</returns>
        public int OwnerOf(StrategySpot spot) => Control[spot.Cell];

        #region Oil

        public int CountOil(int team) => Spots.Count(x => !x.IsStrait && OwnerOf(x) == team);
        public float GetOilDiscount(int team) => Math.Min(MAX_OIL_DISCOUNT, CountOil(team) * OIL_DISCOUNT);

        /// <summary>
        /// What a team has to pay for a new division. Ships don't get cheaper.
        /// </summary>
        public int GetBuildPrice(int team, DivisionDesign design)
        {
            if (design.IsNaval || team < 0)
                return design.Price;
            return design.Price - (int)Math.Round(design.Vehicles.Sum(x => x.Count * x.Price) * GetOilDiscount(team));
        }

        #endregion

        #region Straits

        /// <summary>
        /// Those that the ships of a team can't pass.
        /// </summary>
        public IEnumerable<StrategySpot> GetClosedStraits(int team) => Spots.Where(x => x.IsStrait && OwnerOf(x) == 1 - team);

        private SeaBlock GetBlock(int team)
        {
            int key = 0;
            for (int i = 0; i < Spots.Length; i++)
            {
                if (Spots[i].IsStrait && OwnerOf(Spots[i]) == 1 - team)
                    key |= 1 << i;
            }
            if (key == 0)
                return null;
            if (!blocks.TryGetValue(key, out var block))
            {
                if (blocks.Count >= MAX_BLOCKS)
                    blocks.Clear();
                blocks[key] = block = Grid.CreateBlock(GetClosedStraits(team).Select(x => x.Position), STRAIT_RADIUS);
            }
            return block;
        }

        private List<BoardPoint> FindWay(StrategyUnit unit, BoardPoint from, BoardPoint to)
        {
            bool isNaval = DesignOf(unit).IsNaval;
            var block = isNaval ? GetBlock(unit.Team) : null;
            if (Grid.GetPart(from, isNaval) != 0)
                return Grid.FindPath(from, to, isNaval, block);
            // It was stopped while it cut a corner of the coast.
            if (!Grid.TryFindNearest(from, isNaval, Grid.GetPart(to, isNaval), 0.01f, out var start))
                return null;
            var way = Grid.FindPath(start, to, isNaval, block);
            way?.Insert(0, start);
            return way;
        }

        private string NoWay(int team)
        {
            var closed = GetClosedStraits(team).Select(x => x.Name).ToArray();
            return "The ships can't get there." + (closed.Length > 0 ? $" The enemy has closed: {string.Join(", ", closed)}." : string.Empty);
        }

        /// <summary>
        /// Ships turn around if the enemy closes a strait on their way.
        /// </summary>
        private void UpdateStraits()
        {
            var owners = Spots.Where(x => x.IsStrait).Select(OwnerOf).ToArray();
            var before = lastStraits;
            lastStraits = owners;
            if (before == null || before.SequenceEqual(owners))
                return;
            for (int i = 0; i < owners.Length; i++)
            {
                if (owners[i] != before[i] && owners[i] != -1)
                    AddLog($"{TeamName(owners[i])} controls the {Spots[i].Name}");
            }
            foreach (var ship in Units.Where(x => DesignOf(x).IsNaval && x.IsMoving))
            {
                var way = FindWay(ship, ship.Position, ship.Path[ship.Path.Count - 1]);
                if (way == null)
                    ClearOrders(ship);
                else
                    ship.Path = way;
                Changed();
            }
        }

        #endregion
    }
}

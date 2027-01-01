using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RavenM.Strategy
{
    /// <summary>
    /// Which land each team controls. Divisions take the land that they move through, so it says nothing about who holds the
    /// cities, and the other way around. Everyone works it out on their own between two boards from the host.
    /// </summary>
    public partial class StrategyState
    {
        /// <summary>
        /// The land that a division controls around itself.
        /// </summary>
        private const float CLAIM_RADIUS = 0.008f;
        private const float START_RADIUS = 0.015f;
        /// <summary>
        /// The land this close to a city belongs to whoever holds it.
        /// </summary>
        private const float CITY_LAND = 0.006f;
        // In seconds. Land that nobody defends slowly joins the side next to it.
        private const int SPREAD_INTERVAL = 3;
        private const int ISLAND_INTERVAL = 12;
        private const int ISLAND_REACH = 6;

        /// <summary>
        /// The team that controls each cell of the grid, or -1.
        /// </summary>
        public readonly sbyte[] Control = Enumerable.Repeat((sbyte)-1, Grid.Count).ToArray();

        // The city that each cell is next to, or -1.
        private int[] cityLand;
        private HashSet<int> cityParts;

        private void FindCityLand()
        {
            if (cityLand != null)
                return;
            cityLand = Enumerable.Repeat(-1, Grid.Count).ToArray();
            cityParts = new HashSet<int>(Cities.Select(x => Grid.GetPart(x.Position, false)));
            foreach (int cell in Cities.SelectMany(x => Grid.LandWithin(x.Position, CITY_LAND)).Distinct())
            {
                var place = Grid.CenterOf(cell);
                cityLand[cell] = Enumerable.Range(0, Cities.Count).OrderBy(x => Cities[x].Position.DistanceTo(place)).First();
            }
        }

        public IEnumerable<int> LandOfCity(StrategyCity city) => Grid.LandWithin(city.Position, CITY_LAND);

        private bool CanTake(int cell, int team) => cityLand[cell] == -1 || Cities[cityLand[cell]].Owner == team;

        /// <summary>
        /// Each team starts with what is around its cities.
        /// </summary>
        private void StartLand()
        {
            FindCityLand();
            foreach (var city in Cities.Where(x => x.Owner != -1))
            {
                int part = Grid.GetPart(city.Position, false);
                foreach (int cell in Grid.LandWithin(city.Position, START_RADIUS))
                {
                    if (Grid.LandPartOf(cell) == part && CanTake(cell, city.Owner))
                        Control[cell] = (sbyte)city.Owner;
                }
            }
            ClaimLand();
        }

        private bool IsOnGround(StrategyUnit unit) => IsLand(unit) && !unit.IsAboard && unit.Retreat <= 0f;

        private void UpdateLand(float time, bool isHost)
        {
            int second = (int)Time;
            if (second == (int)(Time - time))
                return;
            FindCityLand();
            ClaimLand();
            if (second % SPREAD_INTERVAL == 0)
                SpreadLand(second);
            if (second % ISLAND_INTERVAL == 0)
                TakeIslands();
            UpdateSupply(second, isHost);
            if (isHost)
                UpdateStraits();
        }

        private void ClaimLand()
        {
            var units = Units.Where(IsOnGround).ToList();
            foreach (var unit in units)
            {
                var enemies = units.Where(x => x.Team != unit.Team && x.Position.DistanceTo(unit.Position) < CLAIM_RADIUS * 2f).ToList();
                int part = Grid.GetPart(unit.Position, false);
                foreach (int cell in Grid.LandWithin(unit.Position, CLAIM_RADIUS))
                {
                    if (Control[cell] == unit.Team || Grid.LandPartOf(cell) != part || !CanTake(cell, unit.Team)
                        || unit.HoldsFront && Control[cell] != -1)
                        continue;
                    var place = Grid.CenterOf(cell);
                    float distance = place.DistanceTo(unit.Position);
                    if (enemies.All(x => x.Position.DistanceTo(place) > distance))
                        Control[cell] = (sbyte)unit.Team;
                }
            }
            for (int i = 0; i < cityLand.Length; i++)
            {
                if (cityLand[i] != -1 && Cities[cityLand[i]].Owner != -1)
                    Control[i] = (sbyte)Cities[cityLand[i]].Owner;
            }
        }

        /// <summary>
        /// Land is cut off if no city and no division of its team can be reached through land of that team.
        /// </summary>
        private bool[] FindCutOff()
        {
            var isSupplied = new bool[Control.Length];
            var queue = new Queue<int>();
            void Supply(int cell)
            {
                if (isSupplied[cell])
                    return;
                isSupplied[cell] = true;
                queue.Enqueue(cell);
            }

            for (int i = 0; i < Control.Length; i++)
            {
                if (Control[i] != -1 && cityLand[i] != -1)
                    Supply(i);
            }
            foreach (var unit in Units.Where(IsOnGround))
            {
                int cell = Grid.CellAt(unit.Position);
                if (Control[cell] == unit.Team)
                    Supply(cell);
            }
            while (queue.Count > 0)
            {
                int cell = queue.Dequeue();
                for (int i = 0; i < 4; i++)
                {
                    int next = Grid.Step(cell, STEPS_X[i], STEPS_Y[i]);
                    if (next != -1 && Control[next] == Control[cell])
                        Supply(next);
                }
            }

            var isCutOff = new bool[Control.Length];
            for (int i = 0; i < Control.Length; i++)
                isCutOff[i] = Control[i] != -1 && !isSupplied[i] && cityParts.Contains(Grid.LandPartOf(i));
            return isCutOff;
        }

        // The straight ones first.
        private static readonly int[] STEPS_X = { 1, -1, 0, 0, 1, 1, -1, -1 };
        private static readonly int[] STEPS_Y = { 0, 0, 1, -1, 1, -1, 1, -1 };

        private void SpreadLand(int second)
        {
            var isCutOff = FindCutOff();
            var changes = new List<KeyValuePair<int, sbyte>>();
            // Together with the corners in every other step, this grows in all directions at about the same speed.
            int directions = second / SPREAD_INTERVAL % 2 == 0 ? 4 : 8;
            for (int cell = 0; cell < Control.Length; cell++)
            {
                if (Grid.LandPartOf(cell) == 0 || Control[cell] != -1 && !isCutOff[cell])
                    continue;
                // Not everywhere at the same time, so that the borders are not straight. The same for everyone.
                uint chance = Hash(cell, second);
                if (chance % 4 == 0)
                    continue;
                for (int i = 0; i < directions; i++)
                {
                    int next = Grid.Step(cell, STEPS_X[(i + chance / 4) % directions], STEPS_Y[(i + chance / 4) % directions]);
                    if (next == -1 || Control[next] == -1 || Control[next] == Control[cell] || isCutOff[next] || !CanTake(cell, Control[next]))
                        continue;
                    changes.Add(new KeyValuePair<int, sbyte>(cell, Control[next]));
                    break;
                }
            }
            foreach (var change in changes)
                Control[change.Key] = change.Value;
        }

        /// <summary>
        /// Islands without a city go to whoever controls the coast nearby.
        /// </summary>
        private void TakeIslands()
        {
            var changes = new List<KeyValuePair<int, sbyte>>();
            for (int cell = 0; cell < Control.Length; cell++)
            {
                int part = Grid.LandPartOf(cell);
                if (part == 0 || Control[cell] != -1 || cityParts.Contains(part))
                    continue;
                int best = int.MaxValue;
                sbyte owner = -1;
                for (int y = -ISLAND_REACH; y <= ISLAND_REACH; y++)
                {
                    for (int x = -ISLAND_REACH; x <= ISLAND_REACH; x++)
                    {
                        int next = Grid.Step(cell, x, y);
                        if (next == -1 || Control[next] == -1 || x * x + y * y >= best)
                            continue;
                        best = x * x + y * y;
                        owner = Control[next];
                    }
                }
                if (owner != -1)
                    changes.Add(new KeyValuePair<int, sbyte>(cell, owner));
            }
            foreach (var change in changes)
                Control[change.Key] = change.Value;
        }

        private static uint Hash(int cell, int second)
        {
            unchecked
            {
                uint hash = (uint)cell * 2654435761u ^ (uint)second * 2246822519u;
                hash = (hash ^ hash >> 15) * 3266489917u;
                return hash ^ hash >> 13;
            }
        }

        #region Text

        // How many cells of land follow each other, and the letter of who controls them.
        private const string LAND_LETTERS = "nbr";

        private string LandToText()
        {
            var text = new StringBuilder();
            int count = 0, owner = -1;
            void Add()
            {
                if (count > 1)
                    text.Append(count);
                if (count > 0)
                    text.Append(LAND_LETTERS[owner + 1]);
            }
            for (int i = 0; i < Control.Length; i++)
            {
                if (Grid.LandPartOf(i) == 0)
                    continue;
                if (Control[i] != owner)
                {
                    Add();
                    count = 0;
                    owner = Control[i];
                }
                count++;
            }
            Add();
            return text.ToString();
        }

        private void LandFromText(string text)
        {
            int cell = 0, count = 0;
            foreach (char letter in text)
            {
                if (letter >= '0' && letter <= '9')
                {
                    count = Math.Min(Control.Length, count * 10 + letter - '0');
                    continue;
                }
                int owner = LAND_LETTERS.IndexOf(letter) - 1;
                if (owner < -1)
                    throw new FormatException("The land of this strategy board is damaged.");
                for (int left = Math.Max(1, count); left > 0 && cell < Control.Length; cell++)
                {
                    if (Grid.LandPartOf(cell) == 0)
                        continue;
                    Control[cell] = (sbyte)owner;
                    left--;
                }
                count = 0;
            }
        }

        #endregion
    }
}

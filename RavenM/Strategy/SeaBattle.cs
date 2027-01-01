using System;

namespace RavenM.Strategy
{
    /// <summary>
    /// Decides when a battle between ships is over. Points alone can't do that, as the fleets may have nobody to send ashore.
    /// </summary>
    public class SeaBattle
    {
        /// <summary>A battle where nobody is hit and no point is taken for this long is over.</summary>
        public const float PATIENCE = 300f;
        /// <summary>Two fleets could also take the same points from each other forever, so this is how long it goes on without any loss.</summary>
        public const float LONGEST_PEACE = 600f;

        /// <summary>The state of a team</summary>
        public struct Side
        {
            /// <summary>Those that someone sails, or can still sail</summary>
            public int Ships;
            /// <summary>Did it bring any?</summary>
            public bool HadShips;
            public int Points;
            public int Soldiers;
        }

        private Side[] last;
        private int lastOwners;
        private float lastChange, lastLoss;

        public void Start(float now)
        {
            last = null;
            lastChange = lastLoss = now;
        }

        /// <param name="owners">Changes whenever a point has a new owner</param>
        /// <param name="isStalemate">Does it have to leave only because nothing happens any more?</param>
        /// <returns>The team that has to leave, or -1</returns>
        public int FindLoser(float now, Side[] sides, int owners, int attacker, out bool isStalemate)
        {
            if (last == null || IsDifferent(sides[0], last[0]) || IsDifferent(sides[1], last[1]))
                lastChange = lastLoss = now;
            else if (owners != lastOwners)
                lastChange = now;
            last = (Side[])sides.Clone();
            lastOwners = owners;

            isStalemate = false;
            bool isBlueOut = sides[0].HadShips && sides[0].Ships == 0, isRedOut = sides[1].HadShips && sides[1].Ships == 0;
            if (isBlueOut != isRedOut)
                return isBlueOut ? 0 : 1;
            if (isBlueOut)
                return FindWeaker(sides, attacker);
            if (now - lastChange < PATIENCE && now - lastLoss < LONGEST_PEACE)
                return -1;
            isStalemate = true;
            return FindWeaker(sides, attacker);
        }

        private static bool IsDifferent(Side side, Side other) => side.Ships != other.Ships || side.Soldiers != other.Soldiers;

        private static int FindWeaker(Side[] sides, int attacker)
        {
            int difference = sides[0].Points - sides[1].Points;
            if (difference == 0)
                difference = sides[0].Ships - sides[1].Ships;
            if (difference == 0)
                difference = sides[0].Soldiers - sides[1].Soldiers;
            // Those who came to attack have achieved nothing.
            return difference < 0 ? 0 : difference > 0 ? 1 : attacker;
        }
    }
}

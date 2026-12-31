using System;
using System.Linq;

namespace RavenM.Conquest
{
    /// <summary>
    /// Plays a team that no player has taken. Makes one move at a time, so that everyone can follow.
    /// </summary>
    public class ConquestAI
    {
        private readonly int team;
        private readonly Random random;

        // Each battle takes a while to play, so it only starts one in a turn.
        private int lastAttackRound = -1;

        public ConquestAI(int team, Random random)
        {
            this.team = team;
            this.random = random;
        }

        public void MakeMove(ConquestState state)
        {
            if (!TryRecruit(state) && !TryMove(state))
                state.EndTurn(team);
        }

        private bool TryRecruit(ConquestState state)
        {
            var places = Enumerable.Range(0, state.Points.Count).Where(x => state.CanRecruit(team, x)).ToList();
            if (places.Count == 0)
                return false;

            // Where they are closest to the enemy, unless the headquarters need them.
            var fromEnemy = DistancesFrom(state, x => x.Owner == 1 - team);
            int place = places.OrderBy(x => fromEnemy[x]
                - (state.Points[x].Headquarters == team && fromEnemy[x] <= 2 ? 10 : 0)).First();
            return state.Recruit(team, place) == null;
        }

        private bool TryMove(ConquestState state)
        {
            var fromTarget = DistancesFrom(state, x => x.Owner != team);
            var fromEnemy = DistancesFrom(state, x => x.Owner == 1 - team && x.Units > 0);
            double bestScore = 0;
            int bestFrom = -1, bestTo = -1, bestCount = 0;

            for (int from = 0; from < state.Points.Count; from++)
            {
                var source = state.Points[from];
                if (source.Owner != team)
                    continue;

                int available = source.Movable;
                if (source.Headquarters == team)
                    available = Math.Min(available, source.Units - (fromEnemy[from] <= 1 ? 2 : fromEnemy[from] <= 2 ? 1 : 0));

                for (int count = 1; count <= available; count++)
                {
                    foreach (int to in source.Links)
                    {
                        if (state.CheckMove(team, from, to, count) != null)
                            continue;
                        double score = Rate(state, from, to, count, fromTarget) + random.NextDouble();
                        if (score > bestScore)
                        {
                            bestScore = score;
                            bestFrom = from;
                            bestTo = to;
                            bestCount = count;
                        }
                    }
                }
            }

            if (bestFrom == -1)
                return false;
            if (state.IsAttack(team, bestTo))
                lastAttackRound = state.Round;
            return state.Move(team, bestFrom, bestTo, bestCount) == null;
        }

        /// <returns>0 or less if it should not be done at all</returns>
        private double Rate(ConquestState state, int from, int to, int count, int[] fromTarget)
        {
            var target = state.Points[to];
            if (state.IsAttack(team, to))
            {
                if (lastAttackRound == state.Round)
                    return -10;
                int advantage = count - state.GetDefenders(to);
                double value = target.Headquarters != -1 ? 30 : target.IsCamp ? 14 : 8;
                // With a full stack there is nothing left to wait for.
                if (advantage < 0 || advantage == 0 && count < ConquestState.MAX_UNITS && random.NextDouble() < 0.6)
                    return -10;
                return value + advantage * 3;
            }

            // Free land needs only one unit, but the others are of use closer to the enemy.
            if (target.Owner != team)
                return (target.IsCamp ? 20 : target.Owner == -1 ? 10 : 12) - count * 0.5;

            // Move up, all together.
            int closer = fromTarget[from] - fromTarget[to];
            return closer > 0 ? 2 + count * 0.5 : -10;
        }

        private static int[] DistancesFrom(ConquestState state, Func<ConquestPoint, bool> filter)
        {
            return ConquestGenerator.GetDistances(state, Enumerable.Range(0, state.Points.Count).Where(x => filter(state.Points[x])));
        }
    }
}

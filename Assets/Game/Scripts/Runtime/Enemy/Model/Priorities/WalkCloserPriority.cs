using System.Collections.Generic;
using System.Linq;
using Game.Combat;
using UnityEngine;

namespace Game.Enemy
{
    /// <summary>
    /// Goes for the nearest opponent by the shortest way, and stops before a square where it would be in danger. Stays
    /// where it is when it has an opponent in range.
    /// </summary>
    internal class WalkCloserPriority : HeroPriority
    {
        internal override CombatAction ChooseAction(HeroOutlook outlook)
        {
            if (outlook.HasMoved || outlook.Opponents.Any(opponent => IsInRange(outlook.Hero, opponent)))
                return null;

            return SquaresTowardsOpponent(outlook)
                .Select(square => new MoveAction(outlook.Hero.PieceNumber, square))
                .FirstOrDefault(move => IsWorthTheRisk(outlook, outlook.After(move)));
        }

        /// <summary>Where the hero could stop on its way this turn, the furthest first.</summary>
        private static IEnumerable<Vector2Int> SquaresTowardsOpponent(HeroOutlook outlook)
        {
            var shortestPath = outlook.Opponents
                .Select(outlook.PathIntoRangeOf)
                .Where(path => path != null)
                .OrderBy(path => path.Count)
                .FirstOrDefault();
            if (shortestPath != null)
                return shortestPath.Skip(1).Take(outlook.Hero.MoveDistance).Reverse();

            // Every way is blocked, so it gets as close as it can.
            return outlook.SquaresToWalkTo()
                .Where(square => DistanceToOpponents(outlook, square)
                    < DistanceToOpponents(outlook, outlook.Hero.Square))
                .OrderBy(square => DistanceToOpponents(outlook, square));
        }

        private static bool IsWorthTheRisk(HeroOutlook outlook, HeroOutlook afterMove) => afterMove?.Hero != null
            && (!outlook.IsCareful || outlook.IsInDanger || !afterMove.IsInDanger);

        private static bool IsInRange(Piece hero, Piece opponent) =>
            CombatGrid.Distance(hero.Square, opponent.Square) <= hero.AttackRange;

        private static int DistanceToOpponents(HeroOutlook outlook, Vector2Int square) => outlook.Opponents
            .Select(opponent => CombatGrid.Distance(square, opponent.Square))
            .DefaultIfEmpty()
            .Min();
    }
}

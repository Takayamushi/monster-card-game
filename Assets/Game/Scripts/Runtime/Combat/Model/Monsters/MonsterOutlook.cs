using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Game.Combat
{
    /// <summary>The grid as one monster sees it at the start of its turn: who is there and where it can walk.</summary>
    internal class MonsterOutlook
    {
        private readonly WalkMap walkOverSeveralTurns;
        private readonly int stepsThisTurn;

        internal MonsterOutlook(Encounter encounter, MonsterPiece monster)
        {
            Monster = monster;
            Opponents = encounter.Pieces.Where(piece => piece.Side != monster.Side).ToList();
            Allies = encounter.Pieces.Where(piece => piece.Side == monster.Side && piece != monster).ToList();
            OwnHero = encounter.FindHero(monster.Side);
            stepsThisTurn = monster.TurnsHeld > 0 ? 0 : monster.MoveDistance;
            WalkThisTurn = PathFinder.Explore(encounter.Grid, monster.Square, stepsThisTurn);
            walkOverSeveralTurns = PathFinder.Explore(encounter.Grid, monster.Square, int.MaxValue);
        }

        internal MonsterPiece Monster { get; }
        internal IReadOnlyList<Piece> Opponents { get; }

        /// <summary>Its own side, without the monster itself.</summary>
        internal IReadOnlyList<Piece> Allies { get; }

        /// <summary>Null when its side has no hero.</summary>
        internal HeroPiece OwnHero { get; }

        /// <summary>Where it can stop this turn. Only its own square while it is held.</summary>
        internal WalkMap WalkThisTurn { get; }

        internal bool IsInRange(Vector2Int square, Piece target) =>
            CombatGrid.Distance(square, target.Square) <= Monster.AttackRange;

        /// <summary>The opponent it needs the fewest steps to get in range of, going around pieces.</summary>
        internal Piece NearestOpponent() => Opponents
            .OrderBy(opponent => StepsToReach(opponent, Monster.AttackRange))
            .ThenByTargetOrder()
            .First();

        /// <summary>
        /// Where its walk ends this turn when it goes for a piece by the shortest way. Without a way, the closest
        /// square it can reach.
        /// </summary>
        internal Vector2Int Approach(Piece target, int distanceToReach)
        {
            if (TryFindSquareNear(target, distanceToReach, out var destination))
            {
                var path = walkOverSeveralTurns.PathTo(destination);
                return path[Mathf.Min(stepsThisTurn, path.Count - 1)];
            }

            return WalkThisTurn.Squares.OrderBy(square => CombatGrid.Distance(square, target.Square)).First();
        }

        /// <summary>A piece it has no way to counts as further than every piece it has a way to.</summary>
        private int StepsToReach(Piece target, int distanceToReach) =>
            TryFindSquareNear(target, distanceToReach, out var destination)
                ? walkOverSeveralTurns.StepsTo(destination)
                : walkOverSeveralTurns.Squares.Count + CombatGrid.Distance(Monster.Square, target.Square);

        private bool TryFindSquareNear(Piece target, int distanceToReach, out Vector2Int nearSquare)
        {
            foreach (var square in walkOverSeveralTurns.Squares)
            {
                if (CombatGrid.Distance(square, target.Square) > distanceToReach)
                    continue;
                nearSquare = square;
                return true;
            }

            nearSquare = default;
            return false;
        }
    }
}

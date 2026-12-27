using System.Collections.Generic;
using System.Linq;
using Game.Data;
using UnityEngine;

namespace Game.Combat
{
    /// <summary>
    /// Every move of a piece on the grid goes through here, so that Watchful monsters notice all of them.
    /// </summary>
    internal static class PieceMovement
    {
        /// <summary>
        /// Walks a path square by square. A Watchful hit splits the walk in two results. The walk ends early when the
        /// piece is defeated.
        /// </summary>
        internal static void Walk(Encounter encounter, Piece piece, IReadOnlyList<Vector2Int> path,
            List<CombatResult> combatResults)
        {
            var walkedSquares = new List<Vector2Int> { path[0] };
            for (var step = 1; step < path.Count; step++)
            {
                encounter.Grid.Move(piece, path[step]);
                walkedSquares.Add(path[step]);
                var watchfulMonsters = FindWatchfulMonsters(encounter, piece);
                if (watchfulMonsters.Count == 0)
                    continue;

                combatResults.Add(new PieceMovedResult(piece.PieceNumber, walkedSquares));
                TakeWatchfulHits(encounter, piece, watchfulMonsters, combatResults);
                if (piece.IsDefeated)
                    return;
                walkedSquares = new List<Vector2Int> { path[step] };
            }

            if (walkedSquares.Count > 1)
                combatResults.Add(new PieceMovedResult(piece.PieceNumber, walkedSquares));
        }

        /// <summary>
        /// Puts a pushed or jumping piece on a square. The squares on the way do not count for Watchful.
        /// </summary>
        internal static void Land(Encounter encounter, Piece piece, Vector2Int square, CombatResult moveResult,
            List<CombatResult> combatResults)
        {
            encounter.Grid.Move(piece, square);
            combatResults.Add(moveResult);
            TakeWatchfulHits(encounter, piece, FindWatchfulMonsters(encounter, piece), combatResults);
        }

        /// <summary>The opponents next to the piece that can still use their Watchful hit, first placed first.</summary>
        private static List<MonsterPiece> FindWatchfulMonsters(Encounter encounter, Piece piece) =>
            encounter.Pieces.OfType<MonsterPiece>()
                .Where(monster => monster.Side != piece.Side && monster.HasKeyword(MonsterKeyword.Watchful)
                    && monster.LastWatchfulHitRound < encounter.TurnOrder.Round
                    && CombatGrid.Distance(monster.Square, piece.Square) == 1)
                .ToList();

        private static void TakeWatchfulHits(Encounter encounter, Piece piece, List<MonsterPiece> watchfulMonsters,
            List<CombatResult> combatResults)
        {
            foreach (var watchfulMonster in watchfulMonsters)
            {
                if (piece.IsDefeated)
                    return;
                watchfulMonster.LastWatchfulHitRound = encounter.TurnOrder.Round;
                combatResults.Add(new WatchfulHitResult(watchfulMonster.PieceNumber, piece.PieceNumber));
                encounter.DamagePiece(piece, watchfulMonster.AttackDamage, combatResults);
            }
        }
    }
}

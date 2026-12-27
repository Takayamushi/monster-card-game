using System;
using System.Collections.Generic;
using System.Linq;
using Game.Combat;
using UnityEngine;

namespace Game.Enemy
{
    /// <summary>
    /// How much damage pieces could do next round. It counts every piece whose move and range together reach the
    /// square, also when something is in its way, so it can be too high but only cards can make it too low.
    /// </summary>
    internal static class DangerEstimate
    {
        /// <summary>The damage to a piece that stands on a square.</summary>
        internal static int DamageNextRound(Piece target, Vector2Int square, IEnumerable<Piece> opponents) =>
            opponents.Where(opponent => CanReach(opponent, square))
                .Sum(opponent => DamageOfOneHit(opponent.AttackDamage, target));

        /// <summary>One hit after the target's block damage, which never lowers a hit below 1.</summary>
        internal static int DamageOfOneHit(int damage, Piece target) =>
            damage > 0 ? Math.Max(1, damage - target.BlockedDamage) : 0;

        /// <summary>Whether a piece could walk and then hit this square. A held one hits from where it stands.</summary>
        internal static bool CanReach(Piece attacker, Vector2Int square)
        {
            var isHeld = attacker is MonsterPiece monsterPiece && monsterPiece.TurnsHeld > 0;
            return CombatGrid.Distance(attacker.Square, square)
                <= attacker.AttackRange + (isHeld ? 0 : attacker.MoveDistance);
        }
    }
}

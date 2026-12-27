using System.Linq;
using Game.Combat;

namespace Game.Enemy
{
    /// <summary>One attack a hero could make this turn, and what the grid looks like after it.</summary>
    internal class AttackOption
    {
        internal AttackOption(CombatAction firstAction, Piece target, HeroOutlook afterAttack)
        {
            FirstAction = firstAction;
            TargetPieceNumber = target.PieceNumber;
            TargetHealth = target.Health;
            DamageInReachAfter = afterAttack.DamageInReach;
            EndsInDanger = afterAttack.IsInDanger;

            var isDefeated = afterAttack.Opponents.All(opponent => opponent.PieceNumber != target.PieceNumber);
            var isHero = target is HeroPiece;
            TargetRank = isDefeated ? (isHero ? 0 : 1) : (isHero ? 2 : 3);
        }

        /// <summary>The walk to where it can attack, or the attack itself.</summary>
        internal CombatAction FirstAction { get; }

        internal int TargetPieceNumber { get; }
        internal int TargetHealth { get; }

        /// <summary>Lower is better: defeats the hero, defeats a monster, hits the hero, hits a monster.</summary>
        internal int TargetRank { get; }

        internal int DamageInReachAfter { get; }
        internal bool EndsInDanger { get; }
    }
}

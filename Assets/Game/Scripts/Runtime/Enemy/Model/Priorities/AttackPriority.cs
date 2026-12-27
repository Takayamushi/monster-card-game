using System.Collections.Generic;
using System.Linq;
using Game.Combat;

namespace Game.Enemy
{
    /// <summary>
    /// Attacks, walking first when that is needed. It defeats a piece if it can, the hero before monsters. Otherwise it
    /// hits the hero, and otherwise the piece with the least health.
    /// </summary>
    internal class AttackPriority : HeroPriority
    {
        internal override CombatAction ChooseAction(HeroOutlook outlook) => outlook.HasAttacked
            ? null
            : FindOptions(outlook)
                .OrderBy(option => option.TargetRank)
                .ThenBy(option => option.TargetHealth)
                .ThenBy(option => option.TargetPieceNumber)
                .ThenBy(option => option.DamageInReachAfter)
                .Select(option => option.FirstAction)
                .FirstOrDefault();

        /// <summary>Fewest steps first, so of equally good options the shortest walk wins.</summary>
        private static IEnumerable<AttackOption> FindOptions(HeroOutlook outlook)
        {
            foreach (var option in OptionsFrom(outlook, null))
                yield return option;

            foreach (var square in outlook.SquaresToWalkTo())
            {
                var move = new MoveAction(outlook.Hero.PieceNumber, square);
                var afterMove = outlook.After(move);
                // A Watchful hit on the way can defeat the hero.
                if (afterMove.Hero == null)
                    continue;

                foreach (var option in OptionsFrom(afterMove, move))
                {
                    if (!outlook.IsCareful || outlook.IsInDanger || !option.EndsInDanger)
                        yield return option;
                }
            }
        }

        private static IEnumerable<AttackOption> OptionsFrom(HeroOutlook outlook, MoveAction move)
        {
            foreach (var target in outlook.AttackTargets())
            {
                var attack = new AttackAction(outlook.Hero.PieceNumber, target);
                yield return new AttackOption((CombatAction)move ?? attack,
                    outlook.Opponents.First(opponent => opponent.PieceNumber == target), outlook.After(attack));
            }
        }
    }
}

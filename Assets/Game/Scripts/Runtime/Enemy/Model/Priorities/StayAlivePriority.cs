using System.Collections.Generic;
using System.Linq;
using Game.Combat;
using Game.Data;

namespace Game.Enemy
{
    /// <summary>
    /// Only in danger, and only what helps: an attack that ends the danger, a walk to a safe square, a card, and at
    /// last a jump. When nothing helps, the hero fights on.
    /// </summary>
    internal class StayAlivePriority : HeroPriority
    {
        /// <summary>What can lower the danger, in the order it is tried.</summary>
        private static readonly AbilityPurpose[] ProtectingPurposes =
        {
            AbilityPurpose.Damage, AbilityPurpose.Heal, AbilityPurpose.HealthBonus, AbilityPurpose.BlockDamage,
            AbilityPurpose.Hold, AbilityPurpose.Push
        };

        internal override CombatAction ChooseAction(HeroOutlook outlook)
        {
            if (!outlook.IsCareful || !outlook.IsInDanger)
                return null;
            return AttackThatEndsDanger(outlook)
                ?? WalkToSafety(outlook)
                ?? ProtectingPurposes.Select(abilityPurpose => CardThatHelps(outlook, abilityPurpose))
                    .FirstOrDefault(combatAction => combatAction != null)
                ?? JumpToSafety(outlook);
        }

        private static CombatAction AttackThatEndsDanger(HeroOutlook outlook) => outlook.AttackTargets()
            .Select(target => new AttackAction(outlook.Hero.PieceNumber, target))
            .FirstOrDefault(attack => IsSafe(outlook.After(attack)));

        /// <summary>A square from which it can still attack comes first, then the one with the least damage.</summary>
        private static CombatAction WalkToSafety(HeroOutlook outlook) => outlook.SquaresToWalkTo()
            .Select(square => new MoveAction(outlook.Hero.PieceNumber, square))
            .Select(move => (move, after: outlook.After(move)))
            .Where(option => IsSafe(option.after))
            .OrderByDescending(option => option.after.AttackTargets().Count > 0)
            .ThenBy(option => option.after.DamageInReach)
            .Select(option => option.move)
            .FirstOrDefault();

        /// <summary>The card and target that leave the hero the most health after the damage it can expect.</summary>
        private static CombatAction CardThatHelps(HeroOutlook outlook, AbilityPurpose abilityPurpose) =>
            PlaysWith(outlook, abilityPurpose)
            .Select(play => (play, after: outlook.After(play)))
            .Where(option => option.after?.Hero != null && HealthLeft(option.after) > HealthLeft(outlook))
            .OrderByDescending(option => HealthLeft(option.after))
            .Select(option => option.play)
            .FirstOrDefault();

        private static CombatAction JumpToSafety(HeroOutlook outlook) => PlaysWith(outlook, AbilityPurpose.Jump)
            .Select(play => (play, after: outlook.After(play)))
            .Where(option => IsSafe(option.after))
            .OrderBy(option => option.after.DamageInReach)
            .Select(option => option.play)
            .FirstOrDefault();

        private static IEnumerable<CombatAction> PlaysWith(HeroOutlook outlook, AbilityPurpose abilityPurpose) =>
            outlook.Hand
            .Where(card => AbilityPurposes.MainOf(card.Card)?.AbilityPurpose == abilityPurpose)
            .SelectMany(card => CardPlays.Of(outlook, card));

        private static bool IsSafe(HeroOutlook after) => after?.Hero != null && !after.IsInDanger;

        private static int HealthLeft(HeroOutlook outlook) => outlook.Hero.Health - outlook.DamageInReach;
    }
}

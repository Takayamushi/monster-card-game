using System.Collections.Generic;
using System.Linq;
using Game.Combat;
using Game.Data;
using SharedEngine.Abilities;

namespace Game.Enemy
{
    /// <summary>Tells what a card's abilities are for from their scripts and the stats they change.</summary>
    internal static class AbilityPurposes
    {
        /// <summary>In the order they happen. None for a monster card, which is not played for an effect.</summary>
        internal static IEnumerable<CardPurpose> Of(CardDefinition card) => card.cardAbilities.SelectMany(Of);

        /// <summary>A card is judged by its first purpose. Null when it has none.</summary>
        internal static CardPurpose? MainOf(CardDefinition card) =>
            Of(card).Select(cardPurpose => (CardPurpose?)cardPurpose).FirstOrDefault();

        private static IEnumerable<CardPurpose> Of(CardAbilityDefinition cardAbility) =>
            cardAbility.abilityScript switch
            {
                PushScript _ => new[] { new CardPurpose(AbilityPurpose.Push, cardAbility.effectAmount) },
                JumpScript _ => new[] { new CardPurpose(AbilityPurpose.Jump) },
                ChooseTargetScript _ => new[] { new CardPurpose(AbilityPurpose.ChooseTarget) },
                EquipItemScript _ => cardAbility.abilityEffects.SelectMany(OfBonus),
                ChangeStatsScript _ => cardAbility.abilityEffects.SelectMany(OfChange),
                _ => Enumerable.Empty<CardPurpose>()
            };

        private static IEnumerable<CardPurpose> OfChange(AbilityEffect abilityEffect)
        {
            if (CombatAbilityEffects.Damages(abilityEffect))
                yield return new CardPurpose(AbilityPurpose.Damage,
                    -CombatAbilityEffects.HealthChange(abilityEffect));
            else if (CombatAbilityEffects.Heals(abilityEffect))
                yield return new CardPurpose(AbilityPurpose.Heal, CombatAbilityEffects.HealthChange(abilityEffect));
            else if (CombatAbilityEffects.Holds(abilityEffect))
                yield return new CardPurpose(AbilityPurpose.Hold);
        }

        private static IEnumerable<CardPurpose> OfBonus(AbilityEffect abilityEffect)
        {
            var statReferences = StatReferences.Load();
            foreach (var modifier in abilityEffect.modifiers)
            {
                var statDefinition = modifier.statDefinition;
                var amount = (int)modifier.amount;
                if (statDefinition == statReferences.maximumHealth)
                    yield return new CardPurpose(AbilityPurpose.HealthBonus, amount);
                else if (statDefinition == statReferences.attackDamage)
                    yield return new CardPurpose(AbilityPurpose.AttackBonus, amount);
                else if (statDefinition == statReferences.moveDistance)
                    yield return new CardPurpose(AbilityPurpose.MoveBonus, amount);
                else if (statDefinition == statReferences.attackRange)
                    yield return new CardPurpose(AbilityPurpose.RangeBonus, amount);
                else if (statDefinition == statReferences.blockedDamage)
                    yield return new CardPurpose(AbilityPurpose.BlockDamage, amount);
            }
        }
    }
}

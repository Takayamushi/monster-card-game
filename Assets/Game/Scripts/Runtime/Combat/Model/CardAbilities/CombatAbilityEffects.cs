using System.Linq;
using Game.Data;
using SharedEngine.Abilities;
using SharedEngine.Stats;

namespace Game.Combat
{
    /// <summary>Tells from an effect's stats what it does to a piece.</summary>
    public static class CombatAbilityEffects
    {
        /// <summary>Takes health away for good.</summary>
        public static bool Damages(AbilityEffect abilityEffect) =>
            abilityEffect.durationType == AbilityEffectDurationType.Instant && HealthChange(abilityEffect) < 0;

        /// <summary>Gives health back for good.</summary>
        public static bool Heals(AbilityEffect abilityEffect) =>
            abilityEffect.durationType == AbilityEffectDurationType.Instant && HealthChange(abilityEffect) > 0;

        /// <summary>Stops a piece from moving for a number of its turns.</summary>
        public static bool Holds(AbilityEffect abilityEffect) =>
            abilityEffect.durationType == AbilityEffectDurationType.Timed && abilityEffect.modifiers.Any(modifier =>
                modifier.statDefinition == StatReferences.Load().moveDistance
                && modifier.operation == StatModifierOperation.Override && modifier.amount == 0);

        /// <summary>How much it adds to health, negative when it takes health away.</summary>
        public static int HealthChange(AbilityEffect abilityEffect) => (int)abilityEffect.modifiers
            .Where(ChangesHealth)
            .Sum(modifier => modifier.amount);

        internal static bool ChangesHealth(AbilityEffectModifier modifier) =>
            modifier.statDefinition == StatReferences.Load().health
            && modifier.operation == StatModifierOperation.Add;
    }
}

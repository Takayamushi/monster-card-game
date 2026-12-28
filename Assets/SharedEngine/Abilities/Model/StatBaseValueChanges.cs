using System.Collections.Generic;
using System.Linq;
using SharedEngine.Stats;

namespace SharedEngine.Abilities
{
    /// <summary>Changes several base values for good: instant effects and costs.</summary>
    internal static class StatBaseValueChanges
    {
        // A limiting stat changes before the stats it limits, so raising a maximum makes room first.
        // Each stat changes once, with its modifiers combined in the order Stats uses.
        public static void Apply(StatCollection statCollection, IEnumerable<AbilityEffectModifier> modifiers)
        {
            foreach (var statModifiers in modifiers
                         .GroupBy(modifier => modifier.statDefinition)
                         .OrderBy(group => CountLimits(group.Key)))
            {
                float addedAmount = 0;
                float percentagePoints = 0;
                float? overrideValue = null;
                foreach (AbilityEffectModifier modifier in statModifiers)
                {
                    switch (modifier.operation)
                    {
                        case StatModifierOperation.Add: addedAmount += modifier.amount; break;
                        case StatModifierOperation.Percentage: percentagePoints += modifier.amount; break;
                        case StatModifierOperation.Override: overrideValue = modifier.amount; break;
                    }
                }

                float baseValue = statCollection.GetBaseValue(statModifiers.Key);
                statCollection.SetBaseValue(statModifiers.Key,
                    overrideValue ?? (baseValue + addedAmount) * (100 + percentagePoints) / 100);
            }
        }

        private static int CountLimits(StatDefinition statDefinition)
        {
            int limitCount = 0;
            while ((statDefinition = statDefinition.maximumStat) != null) limitCount++;
            return limitCount;
        }
    }
}

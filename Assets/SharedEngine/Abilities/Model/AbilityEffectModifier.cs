using System;
using SharedEngine.Stats;

namespace SharedEngine.Abilities
{
    /// <summary>One stat change in an effect.</summary>
    [Serializable]
    public struct AbilityEffectModifier
    {
        public StatDefinition statDefinition;
        public StatModifierOperation operation;
        public float amount;

        public AbilityEffectModifier(StatDefinition statDefinition, StatModifierOperation operation, float amount)
        {
            this.statDefinition = statDefinition;
            this.operation = operation;
            this.amount = amount;
        }
    }
}

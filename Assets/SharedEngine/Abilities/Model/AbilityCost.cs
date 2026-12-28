using System;
using SharedEngine.Stats;

namespace SharedEngine.Abilities
{
    /// <summary>One stat and the amount to pay.</summary>
    [Serializable]
    public struct AbilityCost
    {
        public StatDefinition statDefinition;
        public float amount;

        public AbilityCost(StatDefinition statDefinition, float amount)
        {
            this.statDefinition = statDefinition;
            this.amount = amount;
        }
    }
}

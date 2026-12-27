using System;

namespace SharedEngine.Stats
{
    /// <summary>One change to the current value of a stat. It never changes once made.</summary>
    public sealed class StatModifier
    {
        public StatDefinition StatDefinition { get; }
        public StatModifierOperation Operation { get; }
        public float Amount { get; }

        /// <summary>What it came from, such as one sword card. Used to remove it.</summary>
        public object Source { get; }

        public StatModifier(StatDefinition statDefinition, StatModifierOperation operation, float amount, object source)
        {
            if (statDefinition == null) throw new ArgumentNullException(nameof(statDefinition));
            StatDefinition = statDefinition;
            Operation = operation;
            Amount = amount;
            Source = source ?? throw new ArgumentNullException(nameof(source));
        }
    }
}

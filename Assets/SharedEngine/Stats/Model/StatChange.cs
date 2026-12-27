namespace SharedEngine.Stats
{
    /// <summary>What a change notice says.</summary>
    public readonly struct StatChange
    {
        public StatDefinition StatDefinition { get; }
        public float OldValue { get; }
        public float NewValue { get; }

        public StatChange(StatDefinition statDefinition, float oldValue, float newValue)
        {
            StatDefinition = statDefinition;
            OldValue = oldValue;
            NewValue = newValue;
        }
    }
}

using System;

namespace SharedEngine.Stats
{
    /// <summary>One stat in a set, with its starting value.</summary>
    [Serializable]
    public struct StatSetEntry
    {
        public StatDefinition statDefinition;
        public float startingValue;

        public StatSetEntry(StatDefinition statDefinition, float startingValue)
        {
            this.statDefinition = statDefinition;
            this.startingValue = startingValue;
        }
    }
}

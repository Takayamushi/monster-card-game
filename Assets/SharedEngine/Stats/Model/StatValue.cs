namespace SharedEngine.Stats
{
    /// <summary>The base and current value of one stat.</summary>
    internal struct StatValue
    {
        /// <summary>Changes for good.</summary>
        public float BaseValue;

        /// <summary>The base value with every modifier applied, rounded and kept within the limits.</summary>
        public float CurrentValue;
    }
}

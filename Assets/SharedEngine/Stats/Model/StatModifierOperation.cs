namespace SharedEngine.Stats
{
    /// <summary>How a modifier changes a stat.</summary>
    public enum StatModifierOperation
    {
        /// <summary>Added to the base value.</summary>
        Add,

        /// <summary>In points: 50 means 50%. All of them are added together, then applied once.</summary>
        Percentage,

        /// <summary>Replaces the result. The latest one wins.</summary>
        Override
    }
}

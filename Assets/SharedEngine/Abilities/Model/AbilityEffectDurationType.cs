namespace SharedEngine.Abilities
{
    /// <summary>How long the changes of an effect last.</summary>
    public enum AbilityEffectDurationType
    {
        /// <summary>Changes the base value for good.</summary>
        Instant,

        /// <summary>Modifiers removed when the time is up.</summary>
        Timed,

        /// <summary>Modifiers removed with their source.</summary>
        UntilRemoved
    }
}

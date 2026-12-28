namespace Game.EncounterPicker
{
    /// <summary>The monster limits the picker offers, in the order they are on screen.</summary>
    public enum MonsterLimitChoice
    {
        /// <summary>The Encounter's own, from the sheet.</summary>
        Usual,

        /// <summary>As few as a side has at the start of the game.</summary>
        Fewest,

        /// <summary>As many as a side has at the end of the game.</summary>
        Most
    }
}

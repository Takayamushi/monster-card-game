namespace SharedEngine.Stats
{
    /// <summary>How the current value of a stat is rounded. Halves go away from zero with Nearest.</summary>
    public enum StatRounding
    {
        KeepDecimals,
        Down,
        Nearest,
        Up
    }
}

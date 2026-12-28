namespace SharedEngine.Abilities
{
    /// <summary>Why an ability cannot be used.</summary>
    public enum AbilityRefusal
    {
        None,
        AbilityNotOwned,
        OnCooldown,
        CostNotCovered,
        RefusedByScript
    }
}

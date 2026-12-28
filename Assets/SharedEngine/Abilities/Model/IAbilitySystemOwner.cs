namespace SharedEngine.Abilities
{
    /// <summary>Anything that can own abilities and have effects put on it.</summary>
    public interface IAbilitySystemOwner
    {
        AbilitySystem AbilitySystem { get; }
    }
}

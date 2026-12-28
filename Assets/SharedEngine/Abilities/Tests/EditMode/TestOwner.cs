using SharedEngine.Stats;

namespace SharedEngine.Abilities.Tests
{
    internal sealed class TestOwner : IAbilitySystemOwner
    {
        public AbilitySystem AbilitySystem { get; }

        public TestOwner(AbilitySystem abilitySystem)
        {
            AbilitySystem = abilitySystem;
        }

        public float Current(StatDefinition statDefinition) =>
            AbilitySystem.StatCollection.GetCurrentValue(statDefinition);

        public float Base(StatDefinition statDefinition) => AbilitySystem.StatCollection.GetBaseValue(statDefinition);

        public TestOwner Copy() => new TestOwner(AbilitySystem.Copy(AbilitySystem.StatCollection.Copy()));
    }
}

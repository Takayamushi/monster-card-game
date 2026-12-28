using NUnit.Framework;
using SharedEngine.Stats;

namespace SharedEngine.Abilities.Tests
{
    public class CostAndCooldownTests
    {
        private readonly AbilityTestData testData = new AbilityTestData();

        [Test]
        public void TheCostIsPaidOnceFromTheBaseValue()
        {
            TestOwner owner = testData.Owner();
            owner.AbilitySystem.StatCollection.AddModifier(
                new StatModifier(testData.Energy, StatModifierOperation.Add, 3, "bonus"));
            AbilityDefinition abilityDefinition = AbilityTestData.Definition();
            abilityDefinition.abilityCosts = new[] { new AbilityCost(testData.Energy, 2) };

            AbilityTestData.Use(owner, owner.AbilitySystem.AddAbility(abilityDefinition, "wand"),
                testData.Owner(), testData.Owner());

            Assert.AreEqual(3, owner.Base(testData.Energy));
            Assert.AreEqual(6, owner.Current(testData.Energy));
        }

        [Test]
        public void TheCooldownCountsDownUntilItCanBeUsedAgain()
        {
            TestOwner owner = testData.Owner();
            AbilityDefinition abilityDefinition = AbilityTestData.Definition();
            abilityDefinition.cooldownDuration = 2;
            Ability ability = owner.AbilitySystem.AddAbility(abilityDefinition, "wand");
            var abilityContext = new AbilityContext(owner);
            AbilityTestData.Use(owner, ability);

            owner.AbilitySystem.AdvanceTime(1);
            Assert.AreEqual(1, ability.RemainingCooldown);
            Assert.AreEqual(AbilityRefusal.OnCooldown,
                owner.AbilitySystem.CheckActivation(ability, abilityContext));

            owner.AbilitySystem.AdvanceTime(1);
            Assert.AreEqual(AbilityRefusal.None, owner.AbilitySystem.CheckActivation(ability, abilityContext));
        }
    }
}

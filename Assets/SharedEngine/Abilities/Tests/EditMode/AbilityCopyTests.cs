using NUnit.Framework;
using static SharedEngine.Abilities.AbilityEffectDurationType;
using static SharedEngine.Stats.StatModifierOperation;

namespace SharedEngine.Abilities.Tests
{
    public class AbilityCopyTests
    {
        private readonly AbilityTestData testData = new AbilityTestData();

        [Test]
        public void UsingOrAdvancingOneLeavesTheOtherAlone()
        {
            TestOwner original = testData.Owner();
            AbilityDefinition abilityDefinition = AbilityTestData.Definition();
            abilityDefinition.cooldownDuration = 2;
            abilityDefinition.abilityCosts = new[] { new AbilityCost(testData.Energy, 2) };
            original.AbilitySystem.AddAbility(abilityDefinition, "wand");
            original.AbilitySystem.ApplyEffect(AbilityTestData.Effect(Timed, 1,
                new AbilityEffectModifier(testData.Power, Add, 2)), "charm");
            TestOwner copy = original.Copy();

            AbilityTestData.Use(copy, copy.AbilitySystem.Abilities[0]);
            copy.AbilitySystem.AdvanceTime(1);

            Assert.AreEqual(5, original.Base(testData.Energy));
            Assert.AreEqual(0, original.AbilitySystem.Abilities[0].RemainingCooldown);
            Assert.AreEqual(6, original.Current(testData.Power));
            Assert.AreEqual(4, copy.Current(testData.Power));

            TestOwner secondCopy = original.Copy();
            original.AbilitySystem.RemoveEffectsFrom("charm");
            Assert.AreEqual(6, secondCopy.Current(testData.Power));
        }
    }
}

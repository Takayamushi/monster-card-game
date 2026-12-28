using NUnit.Framework;
using static SharedEngine.Abilities.AbilityEffectDurationType;
using static SharedEngine.Stats.StatModifierOperation;

namespace SharedEngine.Abilities.Tests
{
    public class RemovalTests
    {
        private readonly AbilityTestData testData = new AbilityTestData();

        [Test]
        public void RemovingASourceLeavesOtherSourcesAlone()
        {
            TestOwner owner = testData.Owner();
            AbilityEffect abilityEffect = AbilityTestData.Effect(UntilRemoved, 0,
                new AbilityEffectModifier(testData.Power, Add, 2));
            owner.AbilitySystem.ApplyEffect(abilityEffect, "sword");
            owner.AbilitySystem.ApplyEffect(abilityEffect, "ring");
            owner.AbilitySystem.AddAbility(AbilityTestData.Definition(), "sword");
            Ability kept = owner.AbilitySystem.AddAbility(AbilityTestData.Definition(), "ring");

            owner.AbilitySystem.RemoveAbilitiesFrom("sword");
            owner.AbilitySystem.RemoveEffectsFrom("sword");

            Assert.AreEqual(6, owner.Current(testData.Power));
            Assert.AreEqual(1, owner.AbilitySystem.ActiveEffects.Count);
            CollectionAssert.AreEqual(new[] { kept }, owner.AbilitySystem.Abilities);
        }

        [Test]
        public void EffectsRemovedTogetherDoNotLoseHealth()
        {
            TestOwner owner = testData.Owner();
            owner.AbilitySystem.ApplyEffect(AbilityTestData.Effect(UntilRemoved, 0,
                new AbilityEffectModifier(testData.MaximumHealth, Add, 5)), "armour");
            owner.AbilitySystem.ApplyEffect(AbilityTestData.Effect(UntilRemoved, 0,
                new AbilityEffectModifier(testData.MaximumHealth, Add, -8)), "armour");
            owner.AbilitySystem.StatCollection.SetBaseValue(testData.Health, 7);

            owner.AbilitySystem.RemoveEffectsFrom("armour");

            Assert.AreEqual(7, owner.Current(testData.Health));
        }
    }
}

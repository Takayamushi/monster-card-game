using System;
using NUnit.Framework;
using static SharedEngine.Abilities.AbilityEffectDurationType;
using static SharedEngine.Stats.StatModifierOperation;

namespace SharedEngine.Abilities.Tests
{
    public class MistakeTests
    {
        private readonly AbilityTestData testData = new AbilityTestData();

        [Test]
        public void ADefinitionWithoutAScriptIsNamed()
        {
            AbilityDefinition abilityDefinition = AbilityTestData.Definition();
            abilityDefinition.abilityScript = null;

            var exception = Assert.Throws<InvalidOperationException>(
                () => testData.Owner().AbilitySystem.AddAbility(abilityDefinition, "wand"));

            StringAssert.Contains("Test ability", exception.Message);
        }

        [Test]
        public void ATimedEffectWithoutADurationIsNamed()
        {
            var exception = Assert.Throws<InvalidOperationException>(
                () => testData.Owner().AbilitySystem.ApplyEffect(AbilityTestData.Effect(Timed, 0), "wand"));

            StringAssert.Contains("Test effect", exception.Message);
        }

        [Test]
        public void AStatATargetLacksStopsTheAbilityBeforeAnythingChanges()
        {
            TestOwner owner = testData.Owner();
            TestOwner target = testData.Owner();
            AbilityDefinition abilityDefinition = AbilityTestData.Definition(testData.Damage(3),
                AbilityTestData.Effect(Instant, 0,
                    new AbilityEffectModifier(AbilityTestData.Stat("Luck"), Add, 1)));
            abilityDefinition.abilityCosts = new[] { new AbilityCost(testData.Energy, 2) };
            Ability ability = owner.AbilitySystem.AddAbility(abilityDefinition, "wand");

            var exception = Assert.Throws<ArgumentException>(
                () => owner.AbilitySystem.Activate(ability, new AbilityContext(owner, target)));

            StringAssert.Contains("Test effect", exception.Message);
            Assert.AreEqual(5, owner.Base(testData.Energy));
            Assert.AreEqual(10, target.Current(testData.Health));
        }
    }
}

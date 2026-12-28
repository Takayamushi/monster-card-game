using NUnit.Framework;
using UnityEngine;

namespace SharedEngine.Abilities.Tests
{
    public class ActivationTests
    {
        private readonly AbilityTestData testData = new AbilityTestData();

        [Test]
        public void AnotherOwnersAbilityIsRefused()
        {
            TestOwner owner = testData.Owner();
            TestOwner other = testData.Owner();
            Ability ability = other.AbilitySystem.AddAbility(AbilityTestData.Definition(testData.Damage(3)), "wand");

            AssertRefused(AbilityRefusal.AbilityNotOwned, owner, ability);
        }

        [Test]
        public void AnAbilityOnCooldownIsRefused()
        {
            TestOwner owner = testData.Owner();
            AbilityDefinition abilityDefinition = AbilityTestData.Definition();
            abilityDefinition.cooldownDuration = 2;
            Ability ability = owner.AbilitySystem.AddAbility(abilityDefinition, "wand");
            AbilityTestData.Use(owner, ability);

            AssertRefused(AbilityRefusal.OnCooldown, owner, ability);
        }

        [Test]
        public void ACostThatIsNotCoveredIsRefused()
        {
            TestOwner owner = testData.Owner();
            AbilityDefinition abilityDefinition = AbilityTestData.Definition(testData.Damage(3));
            abilityDefinition.abilityCosts = new[] { new AbilityCost(testData.Energy, 6) };

            AssertRefused(AbilityRefusal.CostNotCovered, owner,
                owner.AbilitySystem.AddAbility(abilityDefinition, "wand"));
        }

        [Test]
        public void TheScriptCanRefuse()
        {
            TestOwner owner = testData.Owner();
            AbilityDefinition abilityDefinition = AbilityTestData.Definition(testData.Damage(3));
            abilityDefinition.abilityScript = ScriptableObject.CreateInstance<RefusingScript>();
            abilityDefinition.abilityCosts = new[] { new AbilityCost(testData.Energy, 2) };
            abilityDefinition.cooldownDuration = 2;
            Ability ability = owner.AbilitySystem.AddAbility(abilityDefinition, "wand");

            AssertRefused(AbilityRefusal.RefusedByScript, owner, ability);
            Assert.AreEqual(0, ability.RemainingCooldown);
        }

        private void AssertRefused(AbilityRefusal expectedRefusal, TestOwner owner, Ability ability)
        {
            TestOwner target = testData.Owner();
            float energy = owner.Base(testData.Energy);

            Assert.AreEqual(expectedRefusal,
                owner.AbilitySystem.Activate(ability, new AbilityContext(owner, target)));
            Assert.AreEqual(energy, owner.Base(testData.Energy));
            Assert.AreEqual(10, target.Current(testData.Health));
        }
    }
}

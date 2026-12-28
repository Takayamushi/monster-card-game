using NUnit.Framework;
using UnityEngine;

namespace SharedEngine.Abilities.Editor.Tests
{
    public class AbilityAssetIndexTests
    {
        [Test]
        public void AbilitiesAreSortedByName()
        {
            var index = new AbilityAssetIndex(new[] { Ability("Weaken"), Ability("drain") });

            Assert.AreEqual("drain", index.AbilityDefinitions[0].name);
        }

        [Test]
        public void EachAbilityThatListsAnEffectIsCountedOnce()
        {
            var shared = ScriptableObject.CreateInstance<AbilityEffect>();
            var unused = ScriptableObject.CreateInstance<AbilityEffect>();
            var index = new AbilityAssetIndex(new[]
                { Ability("One", shared, shared), Ability("Two", shared), Ability("Three") });

            Assert.AreEqual(2, index.CountUses(shared));
            Assert.AreEqual(0, index.CountUses(unused));
        }

        private static AbilityDefinition Ability(string abilityName, params AbilityEffect[] abilityEffects)
        {
            var abilityDefinition = ScriptableObject.CreateInstance<AbilityDefinition>();
            abilityDefinition.name = abilityName;
            abilityDefinition.abilityEffects = abilityEffects;
            return abilityDefinition;
        }
    }
}

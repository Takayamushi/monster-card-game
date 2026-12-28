using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace SharedEngine.Abilities.Editor.Tests
{
    public class AbilityMistakeListTests
    {
        [Test]
        public void EveryMistakeIsListedWithItsPlace()
        {
            var abilityEffect = ScriptableObject.CreateInstance<AbilityEffect>();
            abilityEffect.durationType = AbilityEffectDurationType.Timed;
            abilityEffect.modifiers = new[] { new AbilityEffectModifier() };
            var abilityDefinition = ScriptableObject.CreateInstance<AbilityDefinition>();
            abilityDefinition.abilityEffects = new[] { abilityEffect, null };
            abilityDefinition.abilityCosts = new[] { new AbilityCost() };

            var abilityMistakes = abilityDefinition.FindMistakes().ToList();

            CollectionAssert.AreEqual(new[]
            {
                "abilityScript", "duration", "modifiers.Array.data[0].statDefinition",
                "abilityEffects.Array.data[1]", "abilityCosts.Array.data[0].statDefinition"
            }, abilityMistakes.Select(abilityMistake => abilityMistake.PropertyPath));
            Assert.AreSame(abilityEffect, abilityMistakes[1].Asset);
        }

        [Test]
        public void AFilledInAbilityHasNoMistakes()
        {
            var abilityDefinition = ScriptableObject.CreateInstance<AbilityDefinition>();
            abilityDefinition.abilityScript = ScriptableObject.CreateInstance<ApplyEffectsScript>();

            Assert.IsEmpty(abilityDefinition.FindMistakes());
        }
    }
}

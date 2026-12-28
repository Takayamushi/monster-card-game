using NUnit.Framework;
using SharedEngine.Stats;
using UnityEngine;

namespace SharedEngine.Abilities.Tests
{
    /// <summary>Made-up stats, effects and abilities, new for each test.</summary>
    internal sealed class AbilityTestData
    {
        public readonly StatDefinition MaximumHealth = Stat("Maximum health");
        public readonly StatDefinition Health = Stat("Health");
        public readonly StatDefinition Power = Stat("Power");
        public readonly StatDefinition Energy = Stat("Energy");

        public AbilityTestData()
        {
            Health.maximumStat = MaximumHealth;
        }

        public static StatDefinition Stat(string statName)
        {
            var statDefinition = ScriptableObject.CreateInstance<StatDefinition>();
            statDefinition.name = statName;
            return statDefinition;
        }

        /// <summary>10 health of 10, 4 power and 5 energy.</summary>
        public TestOwner Owner()
        {
            var statSet = ScriptableObject.CreateInstance<StatSet>();
            statSet.statSetEntries = new[]
            {
                new StatSetEntry(MaximumHealth, 10), new StatSetEntry(Health, 10),
                new StatSetEntry(Power, 4), new StatSetEntry(Energy, 5)
            };
            return new TestOwner(new AbilitySystem(new StatCollection(statSet)));
        }

        public static AbilityEffect Effect(AbilityEffectDurationType durationType, float duration,
            params AbilityEffectModifier[] modifiers)
        {
            var abilityEffect = ScriptableObject.CreateInstance<AbilityEffect>();
            abilityEffect.name = "Test effect";
            abilityEffect.durationType = durationType;
            abilityEffect.duration = duration;
            abilityEffect.modifiers = modifiers;
            return abilityEffect;
        }

        public AbilityEffect Damage(float amount) => Effect(AbilityEffectDurationType.Instant, 0,
            new AbilityEffectModifier(Health, StatModifierOperation.Add, -amount));

        public static AbilityDefinition Definition(params AbilityEffect[] abilityEffects)
        {
            var abilityDefinition = ScriptableObject.CreateInstance<AbilityDefinition>();
            abilityDefinition.name = "Test ability";
            abilityDefinition.abilityScript = ScriptableObject.CreateInstance<ApplyEffectsScript>();
            abilityDefinition.abilityEffects = abilityEffects;
            return abilityDefinition;
        }

        /// <summary>Uses the ability and expects no refusal.</summary>
        public static void Use(TestOwner owner, Ability ability, params IAbilitySystemOwner[] targets) =>
            Assert.AreEqual(AbilityRefusal.None,
                owner.AbilitySystem.Activate(ability, new AbilityContext(owner, targets)));
    }
}

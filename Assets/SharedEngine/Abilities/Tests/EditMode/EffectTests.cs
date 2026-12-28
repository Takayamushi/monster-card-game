using NUnit.Framework;
using static SharedEngine.Abilities.AbilityEffectDurationType;
using static SharedEngine.Stats.StatModifierOperation;

namespace SharedEngine.Abilities.Tests
{
    public class EffectTests
    {
        private readonly AbilityTestData testData = new AbilityTestData();

        [Test]
        public void AnInstantEffectChangesTheBaseValueForGood()
        {
            TestOwner owner = testData.Owner();

            owner.AbilitySystem.ApplyEffect(testData.Damage(3), "wand");
            owner.AbilitySystem.RemoveEffectsFrom("wand");

            Assert.AreEqual(7, owner.Base(testData.Health));
            Assert.IsEmpty(owner.AbilitySystem.ActiveEffects);
        }

        [Test]
        public void TheGameCanGiveTheAmountOfEachModifier()
        {
            TestOwner owner = testData.Owner();

            owner.AbilitySystem.ApplyEffect(testData.Damage(3), "wand", modifier => modifier.amount + 1);

            Assert.AreEqual(8, owner.Current(testData.Health));
        }

        [Test]
        public void ATimedEffectEndsWhenItsTimeIsUp()
        {
            TestOwner owner = testData.Owner();
            owner.AbilitySystem.ApplyEffect(AbilityTestData.Effect(Timed, 2,
                new AbilityEffectModifier(testData.Power, Percentage, -50)), "curse");

            owner.AbilitySystem.AdvanceTime(1);
            Assert.AreEqual(2, owner.Current(testData.Power));

            owner.AbilitySystem.AdvanceTime(1);
            Assert.AreEqual(4, owner.Current(testData.Power));
            Assert.AreEqual(4, owner.Base(testData.Power));
        }

        [Test]
        public void TheSameEffectTwiceEndsOneAtATime()
        {
            TestOwner owner = testData.Owner();
            AbilityEffect abilityEffect = AbilityTestData.Effect(Timed, 2,
                new AbilityEffectModifier(testData.Power, Add, 1));
            owner.AbilitySystem.ApplyEffect(abilityEffect, "charm");
            owner.AbilitySystem.AdvanceTime(1);
            owner.AbilitySystem.ApplyEffect(abilityEffect, "charm");

            owner.AbilitySystem.AdvanceTime(1);

            Assert.AreEqual(5, owner.Current(testData.Power));
        }

        [Test]
        public void AnUntilRemovedEffectStaysWhileTimePasses()
        {
            TestOwner owner = testData.Owner();
            owner.AbilitySystem.ApplyEffect(AbilityTestData.Effect(UntilRemoved, 0,
                new AbilityEffectModifier(testData.Power, Override, 9)), "sword");

            owner.AbilitySystem.AdvanceTime(100);

            Assert.AreEqual(9, owner.Current(testData.Power));
        }

        [Test]
        public void TheMultiplierScalesTheAmount()
        {
            TestOwner owner = testData.Owner();

            owner.AbilitySystem.ApplyEffect(testData.Damage(1), "wand", 5);

            Assert.AreEqual(5, owner.Current(testData.Health));
        }

        [Test]
        public void AnInstantEffectRaisesAMaximumBeforeTheStatItLimits()
        {
            TestOwner owner = testData.Owner();

            owner.AbilitySystem.ApplyEffect(AbilityTestData.Effect(Instant, 0,
                new AbilityEffectModifier(testData.Health, Add, 5),
                new AbilityEffectModifier(testData.MaximumHealth, Add, 5)), "feast");

            Assert.AreEqual(15, owner.Current(testData.Health));
        }

        [Test]
        public void EveryTargetGetsEveryEffect()
        {
            TestOwner owner = testData.Owner();
            TestOwner first = testData.Owner();
            TestOwner second = testData.Owner();
            AbilityDefinition abilityDefinition = AbilityTestData.Definition(testData.Damage(3),
                AbilityTestData.Effect(Timed, 2, new AbilityEffectModifier(testData.Power, Add, -1)));

            AbilityTestData.Use(owner, owner.AbilitySystem.AddAbility(abilityDefinition, "wand"), first, second);

            foreach (TestOwner target in new[] { first, second })
            {
                Assert.AreEqual(7, target.Current(testData.Health));
                Assert.AreEqual(3, target.Current(testData.Power));
            }
        }
    }
}

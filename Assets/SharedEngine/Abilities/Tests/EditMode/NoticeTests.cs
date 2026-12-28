using System.Collections.Generic;
using NUnit.Framework;
using static SharedEngine.Abilities.AbilityEffectDurationType;
using static SharedEngine.Stats.StatModifierOperation;

namespace SharedEngine.Abilities.Tests
{
    public class NoticeTests
    {
        private readonly AbilityTestData testData = new AbilityTestData();

        [Test]
        public void ALastingEffectIsReportedWhenItStartsAndEnds()
        {
            TestOwner owner = testData.Owner();
            var started = new List<ActiveAbilityEffect>();
            var ended = new List<ActiveAbilityEffect>();
            owner.AbilitySystem.EffectStarted += started.Add;
            owner.AbilitySystem.EffectEnded += ended.Add;

            owner.AbilitySystem.ApplyEffect(testData.Damage(1), "wand");
            owner.AbilitySystem.ApplyEffect(AbilityTestData.Effect(Timed, 1,
                new AbilityEffectModifier(testData.Power, Add, 1)), "charm");
            owner.Copy().AbilitySystem.AdvanceTime(1);
            Assert.IsEmpty(ended);
            owner.AbilitySystem.AdvanceTime(1);

            Assert.AreEqual(1, started.Count);
            CollectionAssert.AreEqual(started, ended);
        }
    }
}

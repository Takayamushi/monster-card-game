using System.Collections.Generic;
using NUnit.Framework;
using static SharedEngine.Stats.StatModifierOperation;

namespace SharedEngine.Stats.Tests
{
    public class StatNoticeTests
    {
        [Test]
        public void OneNoticePerRealChange()
        {
            StatDefinition power = StatTestData.Stat("Power", StatRounding.Down);
            StatCollection stats = StatTestData.Collection(power, 4);
            var statChanges = new List<StatChange>();
            stats.CurrentValueChanged += statChanges.Add;

            stats.AddModifier(new StatModifier(power, Add, 2, "sword"));
            stats.AddModifier(new StatModifier(power, Add, 0.5f, "sword"));
            stats.SetBaseValue(power, 4);
            stats.RemoveModifiersFrom("nothing");
            stats.RemoveModifiersFrom("sword");

            Assert.AreEqual(2, statChanges.Count);
            Assert.AreSame(power, statChanges[1].StatDefinition);
            Assert.AreEqual(6, statChanges[1].OldValue);
            Assert.AreEqual(4, statChanges[1].NewValue);
        }

        [Test]
        public void ALimitingStatAlsoReportsTheStatItLimitsAfterBothChanged()
        {
            StatDefinition maximumHealth = StatTestData.Stat("Maximum health");
            StatDefinition health = StatTestData.Stat("Health");
            health.maximumStat = maximumHealth;
            var stats = new StatCollection(StatTestData.Set(
                new StatSetEntry(maximumHealth, 10), new StatSetEntry(health, 10)));
            var healthSeen = new List<float>();
            stats.CurrentValueChanged += statChange => healthSeen.Add(stats.GetCurrentValue(health));

            stats.SetBaseValue(maximumHealth, 7);

            CollectionAssert.AreEqual(new[] { 7f, 7f }, healthSeen);
        }

        [Test]
        public void ACopyTellsNobody()
        {
            StatDefinition power = StatTestData.Stat("Power");
            StatCollection stats = StatTestData.Collection(power, 4);
            int noticeCount = 0;
            stats.CurrentValueChanged += statChange => noticeCount++;

            stats.Copy().ChangeBaseValue(power, 1);

            Assert.AreEqual(0, noticeCount);
        }
    }
}

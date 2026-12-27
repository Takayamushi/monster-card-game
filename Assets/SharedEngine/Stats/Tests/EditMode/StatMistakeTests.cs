using System;
using NUnit.Framework;
using static SharedEngine.Stats.StatModifierOperation;

namespace SharedEngine.Stats.Tests
{
    public class StatMistakeTests
    {
        [Test]
        public void AMissingStatIsNamed()
        {
            StatDefinition luck = StatTestData.Stat("Luck");
            StatCollection stats = StatTestData.Collection(StatTestData.Stat("Power"), 4);

            StringAssert.Contains("Luck", Assert.Throws<ArgumentException>(() => stats.GetCurrentValue(luck)).Message);
            Assert.Throws<ArgumentException>(() => stats.AddModifier(new StatModifier(luck, Add, 1, "charm")));
        }

        [Test]
        public void AStatListedTwiceIsNamed()
        {
            StatDefinition power = StatTestData.Stat("Power");
            StatSet statSet = StatTestData.Set(new StatSetEntry(power, 4));

            var exception = Assert.Throws<ArgumentException>(() => new StatCollection(statSet, statSet));

            StringAssert.Contains("Power", exception.Message);
        }

        [Test]
        public void StatsThatLimitEachOtherAreReported()
        {
            StatDefinition first = StatTestData.Stat("First");
            StatDefinition second = StatTestData.Stat("Second");
            first.maximumStat = second;
            second.maximumStat = first;

            Assert.Throws<ArgumentException>(() => new StatCollection(StatTestData.Set(
                new StatSetEntry(first, 1), new StatSetEntry(second, 1))));
        }

        [Test]
        public void AMissingLimitingStatIsNamed()
        {
            StatDefinition health = StatTestData.Stat("Health");
            health.maximumStat = StatTestData.Stat("Maximum health");

            var exception = Assert.Throws<ArgumentException>(() => StatTestData.Collection(health, 1));

            StringAssert.Contains("Maximum health", exception.Message);
        }
    }
}

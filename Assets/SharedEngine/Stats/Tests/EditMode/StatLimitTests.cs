using NUnit.Framework;
using static SharedEngine.Stats.StatModifierOperation;

namespace SharedEngine.Stats.Tests
{
    public class StatLimitTests
    {
        [Test]
        public void FixedLimitsHoldBothValues()
        {
            StatDefinition power = StatTestData.Stat("Power");
            power.hasMinimumValue = true;
            power.hasMaximumValue = true;
            power.maximumValue = 10;
            StatCollection stats = StatTestData.Collection(power, 4);

            stats.ChangeBaseValue(power, -9);
            Assert.AreEqual(0, stats.GetBaseValue(power));

            stats.ChangeBaseValue(power, 25);
            Assert.AreEqual(10, stats.GetBaseValue(power));

            stats.AddModifier(new StatModifier(power, Add, -15, "curse"));
            Assert.AreEqual(0, stats.GetCurrentValue(power));
        }

        [Test]
        public void HealthDropsWithItsMaximumAndDoesNotComeBack()
        {
            StatDefinition maximumHealth = StatTestData.Stat("Maximum health");
            StatDefinition health = StatTestData.Stat("Health");
            health.maximumStat = maximumHealth;
            // Health is listed first, so the order of the entries does not matter.
            var stats = new StatCollection(StatTestData.Set(
                new StatSetEntry(health, 10), new StatSetEntry(maximumHealth, 10)));

            stats.AddModifier(new StatModifier(maximumHealth, Add, -4, "curse"));
            Assert.AreEqual(6, stats.GetCurrentValue(health));

            stats.RemoveModifiersFrom("curse");
            Assert.AreEqual(6, stats.GetCurrentValue(health));

            stats.ChangeBaseValue(health, 20);
            Assert.AreEqual(10, stats.GetCurrentValue(health));
        }
    }
}

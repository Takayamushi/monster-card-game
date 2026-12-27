using NUnit.Framework;
using static SharedEngine.Stats.StatModifierOperation;

namespace SharedEngine.Stats.Tests
{
    public class StatRemovalTests
    {
        [Test]
        public void RemovingASourceBringsBackTheEarlierValueAndLeavesOthers()
        {
            StatDefinition power = StatTestData.Stat("Power");
            StatDefinition speed = StatTestData.Stat("Speed");
            var stats = new StatCollection(StatTestData.Set(
                new StatSetEntry(power, 4), new StatSetEntry(speed, 3)));

            stats.AddModifier(new StatModifier(power, Add, 1, "ring"));
            stats.AddModifier(new StatModifier(power, Add, 2, "boots"));
            stats.AddModifier(new StatModifier(speed, Add, 2, "boots"));
            stats.RemoveModifiersFrom("boots");

            Assert.AreEqual(5, stats.GetCurrentValue(power));
            Assert.AreEqual(3, stats.GetCurrentValue(speed));

            stats.RemoveModifiersFrom("ring");
            Assert.AreEqual(4, stats.GetCurrentValue(power));
        }
    }
}

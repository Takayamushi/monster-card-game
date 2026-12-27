using NUnit.Framework;
using static SharedEngine.Stats.StatModifierOperation;

namespace SharedEngine.Stats.Tests
{
    public class StatOrderTests
    {
        [Test]
        public void AddThenPercentagesTogetherThenRounding()
        {
            StatDefinition power = StatTestData.Stat("Power", StatRounding.Down);
            StatCollection stats = StatTestData.Collection(power, 4);

            stats.AddModifier(new StatModifier(power, Percentage, 50, "banner"));
            stats.AddModifier(new StatModifier(power, Add, 2, "sword"));
            stats.AddModifier(new StatModifier(power, Percentage, 20, "ring"));

            Assert.AreEqual(10, stats.GetCurrentValue(power));
            Assert.AreEqual(4, stats.GetBaseValue(power));
        }

        [Test]
        public void TheLatestOverrideWinsAndIsStillRoundedAndLimited()
        {
            StatDefinition power = StatTestData.Stat("Power", StatRounding.Up);
            power.hasMaximumValue = true;
            power.maximumValue = 8;
            StatCollection stats = StatTestData.Collection(power, 4);

            stats.AddModifier(new StatModifier(power, Override, 2, "first"));
            stats.AddModifier(new StatModifier(power, Add, 3, "sword"));
            stats.AddModifier(new StatModifier(power, Override, 5.5f, "second"));
            Assert.AreEqual(6, stats.GetCurrentValue(power));

            stats.AddModifier(new StatModifier(power, Override, 20, "third"));
            Assert.AreEqual(8, stats.GetCurrentValue(power));
        }

        [TestCase(StatRounding.KeepDecimals, 2.5f)]
        [TestCase(StatRounding.Down, 2)]
        [TestCase(StatRounding.Nearest, 3)]
        [TestCase(StatRounding.Up, 3)]
        public void EachRounding(StatRounding rounding, float expectedValue)
        {
            StatDefinition power = StatTestData.Stat("Power", rounding);

            Assert.AreEqual(expectedValue, StatTestData.Collection(power, 2.5f).GetCurrentValue(power));
        }

        [Test]
        public void TinyDecimalErrorsDoNotChangeTheRounding()
        {
            StatDefinition power = StatTestData.Stat("Power", StatRounding.Down);
            StatCollection stats = StatTestData.Collection(power, 10);

            stats.AddModifier(new StatModifier(power, Percentage, 10, "banner"));
            stats.AddModifier(new StatModifier(power, Percentage, 20, "ring"));

            Assert.AreEqual(13, stats.GetCurrentValue(power));
        }
    }
}

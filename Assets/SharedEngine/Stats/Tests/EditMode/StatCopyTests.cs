using NUnit.Framework;
using static SharedEngine.Stats.StatModifierOperation;

namespace SharedEngine.Stats.Tests
{
    public class StatCopyTests
    {
        [Test]
        public void ACopyAndItsOriginalChangeOnTheirOwn()
        {
            StatDefinition power = StatTestData.Stat("Power");
            StatCollection original = StatTestData.Collection(power, 4);
            original.AddModifier(new StatModifier(power, Add, 2, "sword"));

            StatCollection copy = original.Copy();
            Assert.AreEqual(6, copy.GetCurrentValue(power));

            copy.RemoveModifiersFrom("sword");
            copy.ChangeBaseValue(power, 1);
            Assert.AreEqual(6, original.GetCurrentValue(power));

            original.ChangeBaseValue(power, 10);
            Assert.AreEqual(5, copy.GetCurrentValue(power));
        }
    }
}

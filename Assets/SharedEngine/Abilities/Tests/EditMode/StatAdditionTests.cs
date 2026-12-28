using NUnit.Framework;
using SharedEngine.Stats;
using static SharedEngine.Stats.StatModifierOperation;

namespace SharedEngine.Abilities.Tests
{
    public class StatAdditionTests
    {
        private readonly AbilityTestData testData = new AbilityTestData();

        [Test]
        public void ModifiersAddedTogetherRecalculateOnceAndKeepHealth()
        {
            TestOwner owner = testData.Owner();
            int noticeCount = 0;
            owner.AbilitySystem.StatCollection.CurrentValueChanged += statChange => noticeCount++;

            owner.AbilitySystem.StatCollection.AddModifiers(new[]
            {
                new StatModifier(testData.MaximumHealth, Override, 1, "first"),
                new StatModifier(testData.MaximumHealth, Override, 10, "second")
            });

            Assert.AreEqual(10, owner.Current(testData.Health));
            Assert.AreEqual(0, noticeCount);
        }
    }
}

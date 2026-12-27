using NUnit.Framework;
using static Game.Cards.Tests.CardTestData;

namespace Game.Cards.Tests
{
    public class ManaPoolTests
    {
        [TestCase(1, 2)]
        [TestCase(2, 3)]
        [TestCase(7, 8)]
        [TestCase(20, 8)]
        public void ManaGrowsEachTurnUpToTheMaximum(int turnNumber, int expectedMana)
        {
            var manaPool = new ManaPool();

            manaPool.Refill(turnNumber, Settings());

            Assert.AreEqual(expectedMana, manaPool.Mana);
        }

        [Test]
        public void UnspentManaIsLostAndMoreThanItHoldsCannotBeSpent()
        {
            var manaPool = new ManaPool();
            manaPool.Refill(1, Settings());

            manaPool.Refill(2, Settings());

            Assert.AreEqual(3, manaPool.Mana);
            Assert.IsFalse(manaPool.CanPay(4));
            Assert.Throws<System.InvalidOperationException>(() => manaPool.Spend(4));
        }
    }
}

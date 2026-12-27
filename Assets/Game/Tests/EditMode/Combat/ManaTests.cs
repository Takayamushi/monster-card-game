using NUnit.Framework;
using static Game.Combat.Tests.CombatTestData;

namespace Game.Combat.Tests
{
    public class ManaTests
    {
        [TestCase(1, 2)]
        [TestCase(2, 3)]
        [TestCase(7, 8)]
        [TestCase(20, 8)]
        public void ManaGrowsEachTurnUpToTheMaximum(int turnNumber, int expectedMana)
        {
            var hero = Started(Wild(At(Monster(), 4, 7))).FindHero(CombatSide.Player);

            hero.RefillMana(turnNumber);

            Assert.AreEqual(expectedMana, hero.Mana);
        }

        [Test]
        public void UnspentManaIsLostAndMoreThanItHoldsCannotBeSpent()
        {
            var hero = Started(Wild(At(Monster(), 4, 7))).FindHero(CombatSide.Player);
            hero.RefillMana(3);

            hero.RefillMana(2);

            Assert.AreEqual(3, hero.Mana);
            Assert.IsFalse(hero.CanPay(4));
            Assert.Throws<System.InvalidOperationException>(() => hero.SpendMana(4));
        }
    }
}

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

            hero.RefillMana(2);

            Assert.AreEqual(3, hero.Mana);
            Assert.IsFalse(hero.CanPay(4));
            Assert.Throws<System.InvalidOperationException>(() => hero.SpendMana(4));
        }

        [Test]
        public void TheEnemyHeroStartsWithTheValuesOfTheEncounter()
        {
            var encounterDefinition = Leader(12, Square(4, 7));
            encounterDefinition.enemyHeroAttackDamage = 4;
            encounterDefinition.enemyHeroMoveDistance = 2;
            encounterDefinition.enemyHeroAttackRange = 3;
            encounterDefinition.enemyHeroStartingMana = 5;
            encounterDefinition.enemyHeroManaPerTurn = 2;
            encounterDefinition.enemyHeroMaximumMana = 6;

            var enemyHero = Started(encounterDefinition).FindHero(CombatSide.Enemy);

            Assert.AreEqual((12, 4, 2, 3, 5, 2, 6), (enemyHero.MaximumHealth, enemyHero.AttackDamage,
                enemyHero.MoveDistance, enemyHero.AttackRange, enemyHero.StartingMana, enemyHero.ManaPerTurn,
                enemyHero.MaximumMana));
        }
    }
}

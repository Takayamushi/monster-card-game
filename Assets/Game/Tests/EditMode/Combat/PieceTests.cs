using NUnit.Framework;
using static Game.Combat.Tests.CombatTestData;

namespace Game.Combat.Tests
{
    public class PieceTests
    {
        [Test]
        public void HeroStatsMatchTheSettings()
        {
            var hero = Started(Wild(At(Monster(), 4, 6))).FindHero(CombatSide.Player);

            Assert.AreEqual((20, 20, 2, 3, 1), (hero.Health, hero.MaximumHealth, hero.AttackDamage,
                hero.MoveDistance, hero.AttackRange));
        }

        [Test]
        public void MonsterStatsMatchTheCard()
        {
            var monsterCard = Monster(health: 6, speed: 4, attackDamage: 2);

            var monsterPiece = (MonsterPiece)new Encounter(Wild(At(monsterCard, 4, 6)), Settings()).FindPiece(1);

            Assert.AreEqual((6, 2, 3, 1, 4), (monsterPiece.Health, monsterPiece.AttackDamage,
                monsterPiece.MoveDistance, monsterPiece.AttackRange, monsterPiece.Speed));
            Assert.AreSame(monsterCard, monsterPiece.MonsterCard);
        }

        [Test]
        public void DamageChangesThePieceAndNotTheCard()
        {
            var monsterCard = Monster(health: 5);
            var encounter = Started(Wild(At(monsterCard, 4, 2)));

            encounter.PerformAction(new AttackAction(PlayerHeroNumber(encounter), 1));

            Assert.AreEqual(3, encounter.FindPiece(1).Health);
            Assert.AreEqual(5, monsterCard.health);
        }
    }
}

using Game.Combat;
using Game.Data;
using NUnit.Framework;
using static Game.Combat.Tests.CombatTestData;
using static Game.Enemy.Tests.EnemyTestData;

namespace Game.Enemy.Tests
{
    public class WinNowTests
    {
        [Test]
        public void ItWalksUpAndDefeatsTheHero()
        {
            var encounter = FightAgainstLeader(2, Square(4, 5));

            PlayTurn(encounter);

            Assert.AreEqual(EncounterPhase.Won, encounter.Phase);
        }

        [Test]
        public void ItAddsUpItsAttackTheDamageCardsAndTheAttackBonus()
        {
            var bolt = Ability(AllowedTarget.AnyEnemy, 3, Effect<DamageEffect>(3));
            var blade = Equipment(Effect<AttackBonusEffect>(1));
            // 2 attack, 1 bonus and 3 damage are exactly enough.
            var encounter = FightAgainstLeader(6, Square(4, 5), bolt, blade);

            PlayTurn(encounter);

            Assert.AreEqual(EncounterPhase.Won, encounter.Phase);
        }

        [Test]
        public void ItUsesAMoveBonusToGetThere()
        {
            var encounter = FightAgainstLeader(2, Square(4, 6), Equipment(Effect<MoveBonusEffect>(1)));

            PlayTurn(encounter);

            Assert.AreEqual(EncounterPhase.Won, encounter.Phase);
        }

        [Test]
        public void ItWinsRatherThanSaveItself()
        {
            var encounter = FightAgainstLeader(2, Square(4, 2));
            Add(encounter, CombatSide.Enemy, Monster(attackDamage: 50), 6, 1);

            Assert.IsInstanceOf<AttackAction>(NextAction(encounter));
        }

        [Test]
        public void CardsItCannotPayForDoNotCount()
        {
            var bolt = Ability(AllowedTarget.AnyEnemy, 3, Effect<DamageEffect>(3));
            SetManaCost(bolt, 3);
            var encounter = FightAgainstLeader(5, Square(4, 4), bolt);

            PlayTurn(encounter);

            Assert.AreEqual(3, EnemyHero(encounter).Health);
        }

        private static void PlayTurn(Encounter encounter)
        {
            var hero = Hero(encounter).PieceNumber;
            while (encounter.TurnOrder.ActivePieceNumber == hero)
                Assert.IsTrue(encounter.PerformAction(NextAction(encounter)).IsAllowed);
        }
    }
}

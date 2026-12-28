using Game.Data;
using NUnit.Framework;
using static Game.Combat.Tests.CombatTestData;

namespace Game.Combat.Tests
{
    /// <summary>Whether a card in hand can be played on anything, and why not.</summary>
    public class CardPlayCheckTests
    {
        [Test]
        public void ACardWithSomewhereToGoCanBePlayedAndNothingChanges()
        {
            var monsterCard = Monster();
            SetManaCost(monsterCard, 2);
            var encounter = StartedWithCards(Wild(At(Monster(), 7, 7)), monsterCard);

            Assert.AreEqual(ActionRefusal.None, Check(encounter, monsterCard));
            Assert.AreEqual(2, encounter.FindHero(CombatSide.Player).Mana);
            Assert.AreEqual(1, encounter.Pieces.Count - 1);
        }

        [Test]
        public void TooLittleManaAndAFullBoardAreNamed()
        {
            var dearCard = Monster();
            SetManaCost(dearCard, 3);
            var monsterCard = Monster();
            var encounterDefinition = Wild(At(Monster(), 7, 7));
            encounterDefinition.playerMonsterLimit = 1;
            var encounter = StartedWithCards(encounterDefinition, dearCard, monsterCard);
            encounter.AddMonster(CombatSide.Player, Monster(), Square(1, 1));

            Assert.AreEqual(ActionRefusal.NotEnoughMana, Check(encounter, dearCard));
            Assert.AreEqual(ActionRefusal.MonsterLimitReached, Check(encounter, monsterCard));
        }

        [Test]
        public void AnAbilityWithoutATargetInReachSaysSo()
        {
            var nearCard = Ability(AllowedTarget.AnyEnemy, 1, Damage(1));
            var farCard = Ability(AllowedTarget.AnyEnemy, 9, Damage(1));
            var encounter = StartedWithCards(Wild(At(Monster(), 7, 7)), nearCard, farCard);

            Assert.AreEqual(ActionRefusal.TargetNotAllowed, Check(encounter, nearCard));
            Assert.AreEqual(ActionRefusal.None, Check(encounter, farCard));
        }

        [Test]
        public void NothingCanBePlayedOutsideTheHerosTurn()
        {
            var monsterCard = Monster();
            var encounter = StartedWithCards(Wild(At(Monster(), 7, 7)), monsterCard);
            var hero = PlayerHeroNumber(encounter);
            var cardNumber = InHand(encounter, monsterCard);

            EndTurn(encounter);

            Assert.AreEqual(ActionRefusal.NotThisPiecesTurn, encounter.CheckCard(hero, cardNumber));
        }

        private static ActionRefusal Check(Encounter encounter, CardDefinition card) =>
            encounter.CheckCard(PlayerHeroNumber(encounter), InHand(encounter, card));
    }
}

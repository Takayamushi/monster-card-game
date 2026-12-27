using System.Linq;
using Game.Cards;
using Game.Data;
using NUnit.Framework;
using static Game.Combat.Tests.CombatTestData;

namespace Game.Combat.Tests
{
    public class CardTurnTests
    {
        [Test]
        public void ManaRefillsAndOneCardIsDrawnEachHeroTurn()
        {
            var cards = Enumerable.Range(0, 5).Select(_ => (CardDefinition)Monster()).ToArray();
            var encounter = new Encounter(Wild(At(Monster(), 7, 7)), Settings(),
                new DeckList(cards, cards.Take(3)));
            encounter.PerformAction(new PlaceHeroAction(Square(4, 1)));
            var player = encounter.CardsOf(CombatSide.Player);

            Assert.AreEqual((2, 4), (encounter.FindHero(CombatSide.Player).Mana, player.Piles.Hand.Count));
            EndTurn(encounter);
            EndTurn(encounter);
            Assert.AreEqual((3, 5), (encounter.FindHero(CombatSide.Player).Mana, player.Piles.Hand.Count));
        }

        [Test]
        public void TheEnemyHeroHasItsOwnDeckAndStartsWithItsChosenHand()
        {
            var chosen = new CardDefinition[] { Monster(), Monster(), Ability(AllowedTarget.AnyEnemy, 3) };
            var others = new CardDefinition[] { Monster(), Monster() };
            var playerCards = Enumerable.Range(0, 5).Select(_ => (CardDefinition)Monster()).ToArray();

            for (var randomSeed = 0; randomSeed < 5; randomSeed++)
            {
                var encounter = new Encounter(LeaderWithDeck(chosen, others), Settings(),
                    new DeckList(playerCards, playerCards.Take(3)), randomSeed);
                var enemy = encounter.CardsOf(CombatSide.Enemy).Piles;

                CollectionAssert.AreEqual(chosen, enemy.Hand.Select(card => card.Card));
                CollectionAssert.AreEquivalent(others, enemy.Deck.Select(card => card.Card));
            }
        }

        [Test]
        public void ALeaderStartsAloneAndCanSummonInItsFirstTurn()
        {
            var monsterCard = Monster();
            SetManaCost(monsterCard, 2);
            var encounter = Started(LeaderWithDeck(
                new CardDefinition[] { monsterCard, Monster(), Monster() }, new CardDefinition[0]));
            Assert.AreEqual(0, encounter.CountMonsters(CombatSide.Enemy));

            EndTurn(encounter);
            var enemyHero = encounter.FindHero(CombatSide.Enemy);
            var card = encounter.CardsOf(CombatSide.Enemy).Piles.Hand.First(inHand => inHand.Card == monsterCard);

            Assert.IsTrue(encounter.PerformAction(
                new PlayMonsterAction(enemyHero.PieceNumber, card.CardNumber, Square(4, 6))).IsAllowed);
            Assert.AreEqual(1, encounter.CountMonsters(CombatSide.Enemy));
        }

        [Test]
        public void AnEnemyDeckThatBreaksTheRulesIsNotAccepted()
        {
            var monsterCard = Monster();
            var twoCopies = LeaderWithDeck(new CardDefinition[] { monsterCard, monsterCard, Monster() },
                new CardDefinition[0]);

            Assert.Throws<System.ArgumentException>(() => new Encounter(twoCopies, Settings()));
        }

        [Test]
        public void AWildEncountersEnemyHasNoCards()
        {
            var cards = new CardDefinition[] { Monster() };
            var encounter = StartedWithCards(Wild(At(Monster(), 7, 7)), cards);

            var enemy = encounter.CardsOf(CombatSide.Enemy).Piles;
            Assert.AreEqual(0, enemy.Hand.Count + enemy.Deck.Count);
        }

        [Test]
        public void ADeckThatBreaksTheRulesIsNotAccepted()
        {
            var monsterCard = Monster();
            var cards = new CardDefinition[] { monsterCard, monsterCard, Monster() };

            Assert.Throws<System.ArgumentException>(() =>
                new Encounter(Wild(At(Monster(), 7, 7)), Settings(), new DeckList(cards, cards)));
        }

        [Test]
        public void CardsPlayedOnACopyLeaveTheRealFightAsItWas()
        {
            var equipmentCard = Equipment(Effect<AttackBonusEffect>(1));
            var encounter = StartedWithCards(Wild(At(Monster(), 7, 7)), equipmentCard);
            var hero = PlayerHeroNumber(encounter);

            var copy = encounter.Copy();
            copy.PerformAction(new PlayEquipmentAction(hero, InHand(copy, equipmentCard), hero));

            var player = encounter.CardsOf(CombatSide.Player);
            Assert.AreEqual((2, 3, 0), (encounter.FindHero(CombatSide.Player).Mana, player.Piles.Hand.Count,
                encounter.FindPiece(hero).Equipment.Count));
        }

        [Test]
        public void TheSameSeedDrawsTheSameCardsInACopyToo()
        {
            var cards = Enumerable.Range(0, 10).Select(_ => (CardDefinition)Monster()).ToArray();
            var encounter = new Encounter(Wild(At(Monster(), 7, 7)), Settings(),
                new DeckList(cards, cards.Take(3)), randomSeed: 7);
            encounter.PerformAction(new PlaceHeroAction(Square(4, 1)));
            var copy = encounter.Copy();

            foreach (var fight in new[] { encounter, copy })
                for (var turn = 0; turn < 8; turn++)
                    EndTurn(fight);

            CollectionAssert.AreEqual(
                encounter.CardsOf(CombatSide.Player).Piles.Hand.Select(card => card.CardNumber),
                copy.CardsOf(CombatSide.Player).Piles.Hand.Select(card => card.CardNumber));
        }
    }
}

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

            Assert.AreEqual((2, 4), (player.ManaPool.Mana, player.Piles.Hand.Count));
            EndTurn(encounter);
            EndTurn(encounter);
            Assert.AreEqual((3, 5), (player.ManaPool.Mana, player.Piles.Hand.Count));
        }

        [Test]
        public void TheEnemyHeroStartsItsMonstersFromTheSameDeck()
        {
            var fielded = Monster();
            var cards = new CardDefinition[] { fielded, Monster(), Monster(), Monster(), Monster() };
            var encounter = new Encounter(Leader(20, Square(4, 7), At(fielded, 1, 7)), Settings(),
                new DeckList(cards, cards.Take(3)));

            var enemy = encounter.CardsOf(CombatSide.Enemy).Piles;
            Assert.AreEqual((3, 1), (enemy.Hand.Count, enemy.Deck.Count));
            Assert.IsFalse(enemy.Hand.Concat(enemy.Deck).Any(card => card.Card == fielded));
            Assert.AreSame(fielded, ((MonsterPiece)encounter.FindPiece(2)).CardInPlay.Card);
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
            var cards = new CardDefinition[] { monsterCard, monsterCard };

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
            Assert.AreEqual((2, 1, 0), (player.ManaPool.Mana, player.Piles.Hand.Count,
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

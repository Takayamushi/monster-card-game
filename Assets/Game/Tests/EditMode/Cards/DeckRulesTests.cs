using System.Linq;
using Game.Data;
using NUnit.Framework;
using static Game.Cards.Tests.CardTestData;

namespace Game.Cards.Tests
{
    public class DeckRulesTests
    {
        [Test]
        public void CopiesAreLimitedByTheTypeOfCard()
        {
            Assert.AreEqual(DeckProblem.TooManyCopies, Check(Card<MonsterCard>(), 2));
            Assert.AreEqual(DeckProblem.None, Check(Card<EquipmentCard>(), 2));
            Assert.AreEqual(DeckProblem.TooManyCopies, Check(Card<EquipmentCard>(), 3));
            Assert.AreEqual(DeckProblem.None, Check(Card<AbilityCard>(), 2));
            Assert.AreEqual(DeckProblem.TooManyCopies, Check(Card<AbilityCard>(), 3));
        }

        [Test]
        public void ADeckHoldsAtMostTwentyCards()
        {
            var cards = Enumerable.Range(0, 21).Select(_ => Card<MonsterCard>()).ToArray();

            Assert.AreEqual(DeckProblem.TooManyCards,
                DeckRules.Check(new DeckList(cards, cards.Take(3)), Settings()));
        }

        [Test]
        public void ADeckHoldsAtLeastAFullStartingHand()
        {
            var cards = Enumerable.Range(0, 3).Select(_ => Card<MonsterCard>()).ToArray();

            Assert.AreEqual(DeckProblem.TooFewCards,
                DeckRules.Check(new DeckList(cards.Take(2), cards.Take(2)), Settings()));
            Assert.AreEqual(DeckProblem.TooFewCards, DeckRules.Check(DeckList.Empty, Settings()));
            Assert.AreEqual(DeckProblem.None, DeckRules.Check(new DeckList(cards, cards), Settings()));
        }

        [Test]
        public void TheStartingHandIsThreeCardsFromTheDeck()
        {
            var cards = Enumerable.Range(0, 4).Select(_ => Card<MonsterCard>()).ToArray();

            Assert.AreEqual(DeckProblem.StartingHandWrongSize,
                DeckRules.Check(new DeckList(cards, cards.Take(2)), Settings()));
            Assert.AreEqual(DeckProblem.StartingHandNotInDeck, DeckRules.Check(
                new DeckList(cards, new[] { cards[0], cards[1], Card<MonsterCard>() }), Settings()));
        }

        private static DeckProblem Check(CardDefinition card, int copies)
        {
            // Other cards fill the deck up to a full starting hand.
            var cards = Enumerable.Repeat(card, copies)
                .Concat(Enumerable.Range(0, 3 - System.Math.Min(copies, 2)).Select(_ => Card<MonsterCard>()))
                .ToArray();
            return DeckRules.Check(new DeckList(cards, cards.Take(3)), Settings());
        }
    }
}

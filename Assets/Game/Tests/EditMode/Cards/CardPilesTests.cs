using System.Linq;
using NUnit.Framework;
using static Game.Cards.Tests.CardTestData;

namespace Game.Cards.Tests
{
    public class CardPilesTests
    {
        [Test]
        public void AnEmptyDeckGetsTheDiscardPileBackAndNothingIsDrawnWhenBothAreEmpty()
        {
            var shuffleRandom = new ShuffleRandom(1);
            var cards = Instances(1);
            var piles = new CardPiles(cards, new CardInstance[0], shuffleRandom);
            piles.RemoveFromHand(cards[0]);
            piles.Discard(cards[0]);

            Assert.AreSame(cards[0], piles.Draw(shuffleRandom, out var discardPileShuffled));
            Assert.IsTrue(discardPileShuffled);
            Assert.IsNull(piles.Draw(shuffleRandom, out discardPileShuffled));
            Assert.IsFalse(discardPileShuffled);
        }

        [Test]
        public void TheSeedDecidesTheOrderOfTheDeck()
        {
            var cards = Instances(10);

            CollectionAssert.AreEqual(Numbers(cards, 5), Numbers(cards, 5));
            CollectionAssert.AreNotEqual(Numbers(cards, 5), Numbers(cards, 6));
        }

        private static int[] Numbers(CardInstance[] cards, int randomSeed) =>
            new CardPiles(new CardInstance[0], cards, new ShuffleRandom(randomSeed)).Deck
                .Select(card => card.CardNumber).ToArray();
    }
}

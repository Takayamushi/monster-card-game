using System.Collections.Generic;

namespace Game.Cards
{
    /// <summary>One side's deck, hand and discard pile. Cards on the grid are in none of them.</summary>
    public class CardPiles
    {
        private readonly List<CardInstance> deck = new List<CardInstance>();
        private readonly List<CardInstance> hand = new List<CardInstance>();
        private readonly List<CardInstance> discardPile = new List<CardInstance>();

        public CardPiles()
        {
        }

        public CardPiles(IEnumerable<CardInstance> startingHand, IEnumerable<CardInstance> restOfDeck,
            ShuffleRandom shuffleRandom)
        {
            hand.AddRange(startingHand);
            deck.AddRange(restOfDeck);
            shuffleRandom.Shuffle(deck);
        }

        private CardPiles(CardPiles original)
        {
            deck.AddRange(original.deck);
            hand.AddRange(original.hand);
            discardPile.AddRange(original.discardPile);
        }

        /// <summary>The top of the deck is its last card.</summary>
        public IReadOnlyList<CardInstance> Deck => deck.AsReadOnly();

        public IReadOnlyList<CardInstance> Hand => hand.AsReadOnly();
        public IReadOnlyList<CardInstance> DiscardPile => discardPile.AsReadOnly();

        public CardPiles Copy() => new CardPiles(this);

        /// <summary>The card in hand with this number, or null.</summary>
        public CardInstance FindInHand(int cardNumber) => hand.Find(card => card.CardNumber == cardNumber);

        /// <summary>
        /// Moves the top card of the deck to the hand. An empty deck first gets the discard pile back, shuffled.
        /// Returns null when both are empty.
        /// </summary>
        public CardInstance Draw(ShuffleRandom shuffleRandom, out bool discardPileShuffled)
        {
            discardPileShuffled = deck.Count == 0 && discardPile.Count > 0;
            if (discardPileShuffled)
            {
                deck.AddRange(discardPile);
                discardPile.Clear();
                shuffleRandom.Shuffle(deck);
            }

            if (deck.Count == 0)
                return null;
            var card = deck[deck.Count - 1];
            deck.RemoveAt(deck.Count - 1);
            hand.Add(card);
            return card;
        }

        public void RemoveFromHand(CardInstance card) => hand.Remove(card);

        public void Discard(CardInstance card) => discardPile.Add(card);
    }
}

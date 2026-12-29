using System.Collections.Generic;
using System.Linq;
using Game.Data;

namespace Game.Cards
{
    /// <summary>Fits a saved deck to the cards and rules the game has now.</summary>
    public static class DeckRepair
    {
        /// <summary>
        /// The saved deck, changed only as far as the rules need, and what was changed. The starter deck takes its
        /// place when too few cards are left to fill the starting hand.
        /// </summary>
        public static DeckList Fit(DeckFile deckFile, IEnumerable<CardDefinition> gameCards, GameSettings settings,
            DeckList starterDeck, out DeckChanges deckChanges)
        {
            var cardsById = gameCards.ToDictionary(card => card.id);
            var removed = new List<string>();
            var cards = new List<CardDefinition>();
            foreach (var entry in deckFile.cards)
            {
                if (!cardsById.TryGetValue(entry.id, out var card))
                    removed.Add(entry.name);
                else if (cards.Count(copy => copy == card) >= DeckRules.CopyLimit(card, settings))
                    removed.Add(card.displayName);
                else
                    cards.Add(card);
            }

            // A card the deck lost a copy of leaves the hand too; it is already listed as removed.
            var hand = new List<CardDefinition>();
            foreach (var entry in deckFile.startingHand)
            {
                if (cardsById.TryGetValue(entry.id, out var card)
                    && hand.Count(copy => copy == card) < cards.Count(copy => copy == card))
                    hand.Add(card);
            }

            var movedOut = new List<CardDefinition>();
            while (hand.Count > settings.startingHand)
            {
                var card = hand.ByManaCost().Last();
                hand.Remove(card);
                movedOut.Add(card);
            }

            while (cards.Count > settings.deckSizeLimit)
            {
                var card = OutsideOf(cards, hand).ByManaCost().Last();
                cards.Remove(card);
                removed.Add(card.displayName);
            }

            if (cards.Count < settings.startingHand)
            {
                deckChanges = DeckChanges.StarterDeck();
                return starterDeck;
            }

            var added = OutsideOf(cards, hand).ByManaCost().Take(settings.startingHand - hand.Count).ToList();
            hand.AddRange(added);
            deckChanges = new DeckChanges(removed, Names(added),
                Names(movedOut.Where(cards.Contains)));
            return new DeckList(cards.ByManaCost(), hand.ByManaCost());
        }

        /// <summary>The copies in the deck that are not in the starting hand.</summary>
        private static List<CardDefinition> OutsideOf(IEnumerable<CardDefinition> cards,
            IEnumerable<CardDefinition> hand)
        {
            var outside = cards.ToList();
            foreach (var card in hand)
                outside.Remove(card);
            return outside;
        }

        private static List<string> Names(IEnumerable<CardDefinition> cards) =>
            cards.Select(card => card.displayName).ToList();
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using Game.Data;

namespace Game.Cards
{
    /// <summary>The deck of one side, and which of its cards it starts with in hand.</summary>
    public class DeckList
    {
        /// <summary>No deck: a side with no cards. The deck rules are not for it.</summary>
        public static readonly DeckList Empty =
            new DeckList(Array.Empty<CardDefinition>(), Array.Empty<CardDefinition>());

        public DeckList(IEnumerable<CardDefinition> cards, IEnumerable<CardDefinition> startingHand)
        {
            Cards = cards.ToList().AsReadOnly();
            StartingHand = startingHand.ToList().AsReadOnly();
        }

        /// <summary>The preset deck of an enemy hero.</summary>
        public static DeckList Of(EnemyDeck enemyDeck) => new DeckList(
            enemyDeck.cards.SelectMany(entry => Enumerable.Repeat(entry.card, entry.copiesInDeck)),
            enemyDeck.cards.SelectMany(entry => Enumerable.Repeat(entry.card, entry.copiesInStartingHand)));

        /// <summary>Every card in the deck, the starting hand included.</summary>
        public IReadOnlyList<CardDefinition> Cards { get; }

        public IReadOnlyList<CardDefinition> StartingHand { get; }
    }
}

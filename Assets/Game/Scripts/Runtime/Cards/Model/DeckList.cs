using System;
using System.Collections.Generic;
using System.Linq;
using Game.Data;

namespace Game.Cards
{
    /// <summary>The deck a player built, and which of its cards they start with in hand.</summary>
    public class DeckList
    {
        public static readonly DeckList Empty =
            new DeckList(Array.Empty<CardDefinition>(), Array.Empty<CardDefinition>());

        public DeckList(IEnumerable<CardDefinition> cards, IEnumerable<CardDefinition> startingHand)
        {
            Cards = cards.ToList().AsReadOnly();
            StartingHand = startingHand.ToList().AsReadOnly();
        }

        /// <summary>Every card in the deck, the starting hand included.</summary>
        public IReadOnlyList<CardDefinition> Cards { get; }

        public IReadOnlyList<CardDefinition> StartingHand { get; }
    }
}

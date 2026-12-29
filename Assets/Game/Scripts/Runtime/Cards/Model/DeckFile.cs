using System;
using System.Linq;
using Game.Data;

namespace Game.Cards
{
    /// <summary>What a saved deck file holds.</summary>
    [Serializable]
    public class DeckFile
    {
        public const int CurrentVersion = 1;

        public int version;
        public DeckFileCard[] cards;
        public DeckFileCard[] startingHand;

        public static DeckFile Of(DeckList deckList) => new DeckFile
        {
            version = CurrentVersion,
            cards = deckList.Cards.Select(Entry).ToArray(),
            startingHand = deckList.StartingHand.Select(Entry).ToArray()
        };

        private static DeckFileCard Entry(CardDefinition card) =>
            new DeckFileCard { id = card.id, name = card.displayName };
    }
}

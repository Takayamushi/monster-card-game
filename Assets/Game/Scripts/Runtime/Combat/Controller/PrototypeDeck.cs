using System.Collections.Generic;
using System.Linq;
using Game.Cards;
using Game.Data;

namespace Game.Combat.Controller
{
    /// <summary>
    /// The player's deck until the deck builder exists: the sheet's cards, a monster, an equipment and an ability in
    /// turn, up to the deck size, with the first of them in the starting hand.
    /// </summary>
    public static class PrototypeDeck
    {
        public static DeckList Create(GameDatabase gameDatabase)
        {
            var cardsByType = new IReadOnlyList<CardDefinition>[]
            {
                gameDatabase.monsters, gameDatabase.equipment, gameDatabase.abilities
            };
            var cards = Enumerable.Range(0, cardsByType.Max(typeCards => typeCards.Count))
                .SelectMany(index => cardsByType.Where(typeCards => index < typeCards.Count)
                    .Select(typeCards => typeCards[index]))
                .Take(gameDatabase.settings.deckSizeLimit)
                .ToList();
            return new DeckList(cards, cards.Take(gameDatabase.settings.startingHand));
        }
    }
}

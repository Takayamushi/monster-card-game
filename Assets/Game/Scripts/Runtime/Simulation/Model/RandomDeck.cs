using System;
using System.Collections.Generic;
using System.Linq;
using Game.Cards;
using Game.Data;

namespace Game.Simulation
{
    /// <summary>A full deck of random cards within the copy limits, the same for the same seed.</summary>
    public static class RandomDeck
    {
        public static DeckList Create(GameDatabase database, int randomSeed)
        {
            var random = new Random(randomSeed);
            var cards = database.monsters.Cast<CardDefinition>()
                .Concat(database.equipment)
                .Concat(database.abilities)
                .SelectMany(card => Enumerable.Repeat(card, DeckRules.CopyLimit(card, database.settings)))
                .OrderBy(card => random.Next())
                .Take(database.settings.deckSizeLimit)
                .ToList();
            return new DeckList(cards, cards.Take(DeckRules.StartingHandSize(cards.Count, database.settings)));
        }
    }
}

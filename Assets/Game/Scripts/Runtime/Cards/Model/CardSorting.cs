using System;
using System.Collections.Generic;
using System.Linq;
using Game.Data;

namespace Game.Cards
{
    /// <summary>The order cards are listed in: cheapest first, then by name.</summary>
    public static class CardSorting
    {
        public static IEnumerable<CardDefinition> ByManaCost(this IEnumerable<CardDefinition> cards) => cards
            .OrderBy(card => card.ManaCost)
            .ThenBy(card => card.displayName, StringComparer.Ordinal);
    }
}

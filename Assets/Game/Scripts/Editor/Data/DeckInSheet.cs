using System.Collections.Generic;

namespace Game.Data.Editor
{
    /// <summary>A deck of the Enemy decks tab, and the cards the Enemy deck cards tab gives it.</summary>
    public class DeckInSheet
    {
        public SheetRow Row;

        public readonly List<DeckCardRow> Cards = new();

        /// <summary>One of its card rows is wrong, so its totals cannot be checked.</summary>
        public bool HasBadCardRow;
    }
}

using System.Collections.Generic;

namespace Game.Cards.Editor
{
    /// <summary>A heading in the list and what is under it.</summary>
    public class CardListGroup
    {
        public readonly string Title;
        public readonly List<CardListEntry> Entries;

        public CardListGroup(string title, List<CardListEntry> entries)
        {
            Title = title;
            Entries = entries;
        }
    }
}

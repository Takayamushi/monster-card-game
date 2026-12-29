using System;
using System.Collections.Generic;

namespace Game.Cards
{
    /// <summary>How a saved deck had to be changed to fit the game, as card names, one for each copy.</summary>
    public class DeckChanges
    {
        public DeckChanges(IReadOnlyList<string> removed, IReadOnlyList<string> addedToHand,
            IReadOnlyList<string> movedOutOfHand)
        {
            Removed = removed;
            AddedToHand = addedToHand;
            MovedOutOfHand = movedOutOfHand;
        }

        private DeckChanges() : this(Array.Empty<string>(), Array.Empty<string>(), Array.Empty<string>())
        {
            IsStarterDeck = true;
        }

        /// <summary>The saved deck could not be kept at all.</summary>
        public static DeckChanges StarterDeck() => new DeckChanges();

        public IReadOnlyList<string> Removed { get; }
        public IReadOnlyList<string> AddedToHand { get; }
        public IReadOnlyList<string> MovedOutOfHand { get; }
        public bool IsStarterDeck { get; }

        public bool HasAny => IsStarterDeck || Removed.Count > 0 || AddedToHand.Count > 0 || MovedOutOfHand.Count > 0;
    }
}

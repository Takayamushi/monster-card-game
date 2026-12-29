using System.Collections.Generic;
using System.Linq;
using Game.Data;

namespace Game.Cards
{
    /// <summary>A deck being built: its cards, its starting hand and whether they differ from the saved deck.</summary>
    public class DeckDraft
    {
        private readonly GameSettings settings;
        private readonly List<CardDefinition> cards;
        private readonly List<CardDefinition> startingHand;
        private DeckList savedDeck;

        public DeckDraft(DeckList deckList, GameSettings gameSettings)
        {
            settings = gameSettings;
            cards = deckList.Cards.ToList();
            startingHand = deckList.StartingHand.ToList();
            savedDeck = deckList;
        }

        public IReadOnlyList<CardDefinition> Cards => cards;
        public IReadOnlyList<CardDefinition> StartingHand => startingHand;
        public int SizeLimit => settings.deckSizeLimit;
        public int StartingHandSize => settings.startingHand;
        public bool IsFull => cards.Count >= SizeLimit;
        public DeckProblem Problem => DeckRules.Check(ToDeckList(), settings);
        public bool HasUnsavedChanges => !HoldsTheSame(cards, savedDeck.Cards)
                                         || !HoldsTheSame(startingHand, savedDeck.StartingHand);

        public int CopiesOf(CardDefinition card) => cards.Count(copy => copy == card);
        public int HandCopiesOf(CardDefinition card) => startingHand.Count(copy => copy == card);
        public int CopyLimit(CardDefinition card) => DeckRules.CopyLimit(card, settings);
        public bool IsAtCopyLimit(CardDefinition card) => CopiesOf(card) >= CopyLimit(card);
        public bool CanAdd(CardDefinition card) => !IsFull && !IsAtCopyLimit(card);
        public bool CanRemove(CardDefinition card) => CopiesOf(card) > 0;

        public bool CanAddToHand(CardDefinition card) =>
            startingHand.Count < StartingHandSize && HandCopiesOf(card) < CopiesOf(card);

        public bool Add(CardDefinition card)
        {
            if (!CanAdd(card))
                return false;
            cards.Add(card);
            return true;
        }

        /// <summary>Takes a copy out of the deck, and out of the starting hand when the deck has no copy left for it.</summary>
        public bool Remove(CardDefinition card)
        {
            if (!cards.Remove(card))
                return false;
            if (HandCopiesOf(card) > CopiesOf(card))
                startingHand.Remove(card);
            return true;
        }

        public bool AddToHand(CardDefinition card)
        {
            if (!CanAddToHand(card))
                return false;
            startingHand.Add(card);
            return true;
        }

        public bool RemoveFromHand(CardDefinition card) => startingHand.Remove(card);

        public void Clear()
        {
            cards.Clear();
            startingHand.Clear();
        }

        /// <summary>The deck as it is now, cheapest cards first.</summary>
        public DeckList ToDeckList() => new DeckList(cards.ByManaCost(), startingHand.ByManaCost());

        /// <summary>The deck to keep, or null when the rules do not allow this one.</summary>
        public DeckList Save()
        {
            if (Problem != DeckProblem.None)
                return null;
            savedDeck = ToDeckList();
            return savedDeck;
        }

        private static bool HoldsTheSame(IReadOnlyCollection<CardDefinition> first,
            IReadOnlyCollection<CardDefinition> second) =>
            first.Count == second.Count
            && first.All(card => first.Count(copy => copy == card) == second.Count(copy => copy == card));
    }
}

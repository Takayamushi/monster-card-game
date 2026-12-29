using System.Linq;
using Game.Data;
using UnityEngine;

namespace Game.Cards
{
    /// <summary>
    /// The deck the player saved for the Encounter picker, shared by the main menu and the fight. It is read from its
    /// file the first time it is needed, and written on Save.
    /// </summary>
    public static class EncounterPickerDeck
    {
        private const string FileName = "encounter-picker-deck.json";

        private static bool isRead;
        private static DeckList saved;
        private static DeckChanges changes;

        public static DeckStore Store { get; } = new DeckStore(FileName);

        /// <summary>Null until one is saved.</summary>
        public static DeckList Saved
        {
            get
            {
                Read();
                return saved;
            }
        }

        /// <summary>What had to be changed in the saved deck and the player has not been told, or null.</summary>
        public static DeckChanges Changes
        {
            get
            {
                Read();
                return changes;
            }
        }

        /// <summary>The deck the next fight gives the player when no other is asked for.</summary>
        public static DeckList Next => Saved ?? PrototypeDeck.Create(GameDatabase.Load());

        /// <summary>Keeps this deck. It is used until the game closes even when the file cannot be written.</summary>
        public static void Save(DeckList deckList)
        {
            isRead = true;
            saved = deckList;
            changes = null;
            Store.Write(DeckFile.Of(deckList));
        }

        /// <summary>The player has been told what changed, so the changed deck is saved.</summary>
        public static void AcceptChanges()
        {
            if (Changes != null)
                Save(saved);
        }

        /// <summary>
        /// Drops what was read, so that the file is read again. Entering Play mode can keep static fields, so this
        /// runs then too.
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Forget()
        {
            isRead = false;
            saved = null;
            changes = null;
        }

        private static void Read()
        {
            if (isRead)
                return;
            isRead = true;
            if (!Store.HasFile)
                return;

            var gameDatabase = GameDatabase.Load();
            var starterDeck = PrototypeDeck.Create(gameDatabase);
            var deckFile = Store.Read();
            if (deckFile == null)
            {
                saved = starterDeck;
                changes = DeckChanges.StarterDeck();
                return;
            }

            var gameCards = gameDatabase.monsters.Cast<CardDefinition>()
                .Concat(gameDatabase.equipment)
                .Concat(gameDatabase.abilities);
            saved = DeckRepair.Fit(deckFile, gameCards, gameDatabase.settings, starterDeck, out var deckChanges);
            changes = deckChanges.HasAny ? deckChanges : null;
        }
    }
}

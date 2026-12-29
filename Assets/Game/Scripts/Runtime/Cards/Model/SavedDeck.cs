using Game.Data;
using UnityEngine;

namespace Game.Cards
{
    /// <summary>
    /// The deck the player saved, shared by the main menu and the fight. Static, so that it outlives the scene. It is
    /// lost on quitting until T-42.4.
    /// </summary>
    public static class SavedDeck
    {
        /// <summary>Null until one is saved.</summary>
        public static DeckList Saved { get; set; }

        /// <summary>The deck the next fight gives the player when no other is asked for.</summary>
        public static DeckList Next => Saved ?? PrototypeDeck.Create(GameDatabase.Load());

        /// <summary>Entering Play mode can keep static fields, so the saved deck is dropped then.</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Forget() => Saved = null;
    }
}

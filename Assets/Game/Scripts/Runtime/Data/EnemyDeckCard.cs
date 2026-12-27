using System;

namespace Game.Data
{
    /// <summary>A card in an enemy deck.</summary>
    [Serializable]
    public class EnemyDeckCard
    {
        public CardDefinition card;
        public int copiesInDeck;

        /// <summary>How many of the copies in the deck start in the hand.</summary>
        public int copiesInStartingHand;
    }
}

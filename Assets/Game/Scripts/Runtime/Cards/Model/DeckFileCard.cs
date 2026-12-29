using System;

namespace Game.Cards
{
    /// <summary>A card in a saved deck file. The name is for telling the player, once the card has left the game.</summary>
    [Serializable]
    public class DeckFileCard
    {
        public string id;
        public string name;
    }
}

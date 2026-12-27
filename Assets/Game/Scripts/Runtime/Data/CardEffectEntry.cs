using System;

namespace Game.Data
{
    /// <summary>One effect on one card, with that card's numbers.</summary>
    [Serializable]
    public class CardEffectEntry
    {
        public CardEffect effect;
        public int effectAmount;
        public int durationInTurns;
    }
}

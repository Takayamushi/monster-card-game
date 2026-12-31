using System;

namespace Game.Data
{
    /// <summary>One effect on one card, with the card's numbers.</summary>
    [Serializable]
    public class CardEffectEntry
    {
        public CardEffectDefinition effect;
        public int effectAmount;
        public int durationInTurns;
    }
}

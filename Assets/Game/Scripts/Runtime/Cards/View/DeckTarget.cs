using Game.Data;

namespace Game.Cards.View
{
    /// <summary>One thing that can be pressed in the deck panel, with its card when it has one.</summary>
    public readonly struct DeckTarget
    {
        public DeckTarget(DeckTargetType deckTargetType, CardDefinition card = null)
        {
            DeckTargetType = deckTargetType;
            Card = card;
        }

        public DeckTargetType DeckTargetType { get; }
        public CardDefinition Card { get; }
    }
}

using Game.Cards;

namespace Game.Combat.View
{
    /// <summary>One card in hand and whether it can be played.</summary>
    public readonly struct HandCardState
    {
        public HandCardState(CardInstance card, ActionRefusal actionRefusal, bool lacksMana)
        {
            Card = card;
            ActionRefusal = actionRefusal;
            LacksMana = lacksMana;
        }

        public CardInstance Card { get; }

        /// <summary>None when the card can be played now.</summary>
        public ActionRefusal ActionRefusal { get; }

        public bool LacksMana { get; }
        public bool IsPlayable => ActionRefusal == ActionRefusal.None;
    }
}

using Game.Cards;

namespace Game.Combat
{
    /// <summary>A card went to the discard pile.</summary>
    public class CardDiscardedResult : CombatResult
    {
        internal CardDiscardedResult(CombatSide side, CardInstance card)
        {
            Side = side;
            Card = card;
        }

        public CombatSide Side { get; }
        public CardInstance Card { get; }
    }
}

using Game.Cards;

namespace Game.Combat
{
    /// <summary>A side drew a card.</summary>
    public class CardDrawnResult : CombatResult
    {
        internal CardDrawnResult(CombatSide side, CardInstance card)
        {
            Side = side;
            Card = card;
        }

        public CombatSide Side { get; }
        public CardInstance Card { get; }
    }
}

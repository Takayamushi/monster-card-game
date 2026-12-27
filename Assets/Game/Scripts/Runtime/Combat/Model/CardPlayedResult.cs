using Game.Cards;

namespace Game.Combat
{
    /// <summary>A card left a hand to be used.</summary>
    public class CardPlayedResult : CombatResult
    {
        internal CardPlayedResult(CombatSide side, CardInstance card)
        {
            Side = side;
            Card = card;
        }

        public CombatSide Side { get; }
        public CardInstance Card { get; }
    }
}

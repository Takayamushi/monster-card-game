using Game.Cards;

namespace Game.Combat
{
    /// <summary>A piece got an equipment card.</summary>
    public class CardEquippedResult : CombatResult
    {
        internal CardEquippedResult(int pieceNumber, CardInstance card)
        {
            PieceNumber = pieceNumber;
            Card = card;
        }

        public int PieceNumber { get; }
        public CardInstance Card { get; }
    }
}

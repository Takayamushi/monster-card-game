using UnityEngine;

namespace Game.Combat
{
    /// <summary>A piece entered the grid.</summary>
    public class PiecePlacedResult : CombatResult
    {
        internal PiecePlacedResult(int pieceNumber, CombatSide side, Vector2Int square)
        {
            PieceNumber = pieceNumber;
            Side = side;
            Square = square;
        }

        public int PieceNumber { get; }
        public CombatSide Side { get; }
        public Vector2Int Square { get; }
    }
}

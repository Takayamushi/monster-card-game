using UnityEngine;

namespace Game.Combat
{
    /// <summary>A piece left the grid.</summary>
    public class PieceDefeatedResult : CombatResult
    {
        internal PieceDefeatedResult(int pieceNumber, CombatSide side, Vector2Int square)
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

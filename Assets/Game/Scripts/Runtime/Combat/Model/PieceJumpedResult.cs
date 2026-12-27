using UnityEngine;
using UnityEngine;

namespace Game.Combat
{
    /// <summary>A piece jumped to another square, over whatever is between.</summary>
    public class PieceJumpedResult : CombatResult
    {
        internal PieceJumpedResult(int pieceNumber, Vector2Int from, Vector2Int to)
        {
            PieceNumber = pieceNumber;
            From = from;
            To = to;
        }

        public int PieceNumber { get; }
        public Vector2Int From { get; }
        public Vector2Int To { get; }
    }
}

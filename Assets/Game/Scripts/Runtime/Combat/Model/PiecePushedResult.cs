using System.Collections.Generic;
using UnityEngine;

namespace Game.Combat
{
    /// <summary>A piece was pushed. The path goes from where it stood to where it stopped, and can pass through pieces.</summary>
    public class PiecePushedResult : CombatResult
    {
        internal PiecePushedResult(int pieceNumber, IReadOnlyList<Vector2Int> path)
        {
            PieceNumber = pieceNumber;
            Path = path;
        }

        public int PieceNumber { get; }
        public IReadOnlyList<Vector2Int> Path { get; }
    }
}

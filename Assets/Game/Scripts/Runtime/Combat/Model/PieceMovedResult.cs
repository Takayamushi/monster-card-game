using System.Collections.Generic;
using UnityEngine;

namespace Game.Combat
{
    /// <summary>A piece moved.</summary>
    public class PieceMovedResult : CombatResult
    {
        internal PieceMovedResult(int pieceNumber, IReadOnlyList<Vector2Int> path)
        {
            PieceNumber = pieceNumber;
            Path = path;
        }

        public int PieceNumber { get; }

        /// <summary>Every square of the walk in order, from where it started to where it stopped.</summary>
        public IReadOnlyList<Vector2Int> Path { get; }
    }
}

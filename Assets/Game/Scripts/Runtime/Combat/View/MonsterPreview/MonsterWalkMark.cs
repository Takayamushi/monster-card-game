using System.Collections.Generic;
using UnityEngine;

namespace Game.Combat.View
{
    /// <summary>Where one monster walks, where it ends and when it acts.</summary>
    public class MonsterWalkMark
    {
        internal MonsterWalkMark(int pieceNumber, IReadOnlyList<Vector2Int> path, int turnNumber, bool arrives)
        {
            PieceNumber = pieceNumber;
            Path = path;
            TurnNumber = turnNumber;
            Arrives = arrives;
        }

        public int PieceNumber { get; }

        /// <summary>Only the square it stands on when it does not walk.</summary>
        public IReadOnlyList<Vector2Int> Path { get; }

        /// <summary>1 for the monster that acts first.</summary>
        public int TurnNumber { get; }

        /// <summary>False when it is defeated on the way, so there is no end square to show.</summary>
        public bool Arrives { get; }

        public bool IsSelected { get; internal set; }
        public bool IsFaded { get; internal set; }
    }
}

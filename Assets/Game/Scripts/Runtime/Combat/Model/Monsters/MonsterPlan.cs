using System.Collections.Generic;
using UnityEngine;

namespace Game.Combat
{
    /// <summary>What a monster does on its turn: a walk, then an attack or a heal.</summary>
    public class MonsterPlan
    {
        internal MonsterPlan(int pieceNumber, IReadOnlyList<Vector2Int> path, MonsterActType monsterActType,
            int targetPieceNumber)
        {
            PieceNumber = pieceNumber;
            Path = path;
            MonsterActType = monsterActType;
            TargetPieceNumber = targetPieceNumber;
        }

        public int PieceNumber { get; }

        /// <summary>
        /// Every square of the walk, from where the monster stands. Only that square when it stays where it is.
        /// </summary>
        public IReadOnlyList<Vector2Int> Path { get; }

        public MonsterActType MonsterActType { get; }

        /// <summary>The piece it attacks or heals, or 0 when it does neither.</summary>
        public int TargetPieceNumber { get; }
    }
}

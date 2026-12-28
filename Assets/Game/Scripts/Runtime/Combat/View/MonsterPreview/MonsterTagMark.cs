using UnityEngine;

namespace Game.Combat.View
{
    /// <summary>A named state over a square.</summary>
    public class MonsterTagMark
    {
        internal MonsterTagMark(int pieceNumber, Vector2Int square, MonsterPreviewTagType monsterPreviewTagType)
        {
            PieceNumber = pieceNumber;
            Square = square;
            MonsterPreviewTagType = monsterPreviewTagType;
        }

        /// <summary>The monster whose plan it is part of.</summary>
        public int PieceNumber { get; }

        public Vector2Int Square { get; }
        public MonsterPreviewTagType MonsterPreviewTagType { get; }
        public bool IsFaded { get; internal set; }
    }
}

using UnityEngine;

namespace Game.Combat.View
{
    /// <summary>An expected attack or heal, from one square to another.</summary>
    public class MonsterArrowMark
    {
        internal MonsterArrowMark(int pieceNumber, Vector2Int from, Vector2Int to, MonsterActType monsterActType)
        {
            PieceNumber = pieceNumber;
            From = from;
            To = to;
            MonsterActType = monsterActType;
        }

        public int PieceNumber { get; }
        public Vector2Int From { get; }
        public Vector2Int To { get; }
        public MonsterActType MonsterActType { get; }
        public bool IsSelected { get; internal set; }
        public bool IsFaded { get; internal set; }
    }
}

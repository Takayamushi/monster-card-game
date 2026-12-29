using UnityEngine;

namespace Game.Combat.View
{
    /// <summary>The damage or healing an aimed action would do on one square.</summary>
    public class AimAmountMark
    {
        internal AimAmountMark(int pieceNumber, Vector2Int square, bool isHeal)
        {
            PieceNumber = pieceNumber;
            Square = square;
            IsHeal = isHeal;
        }

        public int PieceNumber { get; }
        public Vector2Int Square { get; }
        public bool IsHeal { get; }
        public int Amount { get; internal set; }
        public bool IsDefeated { get; internal set; }
    }
}

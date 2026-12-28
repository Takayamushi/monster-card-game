using UnityEngine;

namespace Game.Combat.View
{
    /// <summary>The health one piece is expected to lose or get back on one square, from every monster shown.</summary>
    public class MonsterAmountMark
    {
        internal MonsterAmountMark(Vector2Int square, bool isHeal, int amount,
            MonsterPreviewOutcome monsterPreviewOutcome, bool isFaded)
        {
            Square = square;
            IsHeal = isHeal;
            Amount = amount;
            MonsterPreviewOutcome = monsterPreviewOutcome;
            IsFaded = isFaded;
        }

        public Vector2Int Square { get; }
        public bool IsHeal { get; }
        public int Amount { get; }
        public MonsterPreviewOutcome MonsterPreviewOutcome { get; }
        public bool IsFaded { get; }
    }
}

using UnityEngine;

namespace Game.Combat.View
{
    /// <summary>The health one piece is expected to lose or get back on one square, from the selected monster.</summary>
    public class MonsterAmountMark
    {
        internal MonsterAmountMark(Vector2Int square, bool isHeal, int amount,
            MonsterPreviewOutcome monsterPreviewOutcome)
        {
            Square = square;
            IsHeal = isHeal;
            Amount = amount;
            MonsterPreviewOutcome = monsterPreviewOutcome;
        }

        public Vector2Int Square { get; }
        public bool IsHeal { get; }
        public int Amount { get; }
        public MonsterPreviewOutcome MonsterPreviewOutcome { get; }
    }
}

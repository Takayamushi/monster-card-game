using UnityEngine;

namespace Game.Combat.View
{
    /// <summary>A short word or change over a square.</summary>
    public class AimWordMark
    {
        internal AimWordMark(Vector2Int square, string text)
        {
            Square = square;
            Text = text;
        }

        public Vector2Int Square { get; }
        public string Text { get; }
    }
}

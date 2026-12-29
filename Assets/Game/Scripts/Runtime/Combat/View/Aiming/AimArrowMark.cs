using UnityEngine;

namespace Game.Combat.View
{
    /// <summary>An arrow from the piece that would attack to the piece it would attack.</summary>
    public class AimArrowMark
    {
        internal AimArrowMark(Vector2Int from, Vector2Int to)
        {
            From = from;
            To = to;
        }

        public Vector2Int From { get; }
        public Vector2Int To { get; }
    }
}

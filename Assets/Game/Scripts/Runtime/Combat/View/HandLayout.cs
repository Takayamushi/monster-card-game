using UnityEngine;

namespace Game.Combat.View
{
    /// <summary>
    /// Where the cards of the hand go: side by side while they fit, then overlapping while every name can be read, then
    /// scrolled between two arrows.
    /// </summary>
    public readonly struct HandLayout
    {
        public const float CardWidth = 176f;
        public const float CardGap = 12f;

        /// <summary>The least of a covered card that still shows its name.</summary>
        public const float SmallestStep = 116f;

        /// <summary>The room an arrow and the space beside it take.</summary>
        public const float ArrowRoom = 64f;

        private HandLayout(float left, float step, int firstShown, int shownCount, bool isScrolled)
        {
            Left = left;
            Step = step;
            FirstShown = firstShown;
            ShownCount = shownCount;
            IsScrolled = isScrolled;
        }

        /// <summary>From the left of the hand to the first card shown.</summary>
        public float Left { get; }

        /// <summary>From one card to the next.</summary>
        public float Step { get; }

        public int FirstShown { get; }
        public int ShownCount { get; }
        public bool IsScrolled { get; }

        public static HandLayout Of(int cardCount, float handWidth, int firstShown)
        {
            var step = cardCount < 2
                ? CardWidth + CardGap
                : Mathf.Min(CardWidth + CardGap, (handWidth - CardWidth) / (cardCount - 1));
            if (cardCount < 2 || step >= SmallestStep)
            {
                var width = step * Mathf.Max(0, cardCount - 1) + CardWidth;
                return new HandLayout((handWidth - width) * 0.5f, step, 0, cardCount, false);
            }

            var room = handWidth - ArrowRoom * 2f;
            var shownCount = Mathf.Clamp(Mathf.FloorToInt((room - CardWidth) / SmallestStep) + 1, 1, cardCount);
            var scrolledStep = shownCount < 2 ? 0f : (room - CardWidth) / (shownCount - 1);
            return new HandLayout(ArrowRoom, scrolledStep,
                Mathf.Clamp(firstShown, 0, cardCount - shownCount), shownCount, true);
        }
    }
}

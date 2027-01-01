using System;

namespace Game.Dialogue
{
    /// <summary>
    /// Follows a held input: after a while it skips, and while it skips it says when to go on to the next line.
    /// </summary>
    public class HoldToSkip
    {
        private readonly float holdSeconds;
        private readonly float secondsPerSkippedLine;
        private float heldSeconds;
        private float lineSeconds;

        public HoldToSkip(float holdSeconds, float secondsPerSkippedLine)
        {
            this.holdSeconds = holdSeconds;
            this.secondsPerSkippedLine = secondsPerSkippedLine;
        }

        public bool IsHeld { get; private set; }

        public bool IsSkipping { get; private set; }

        /// <summary>The input went down. It is held until released.</summary>
        public void Press()
        {
            Release();
            IsHeld = true;
        }

        public void Release()
        {
            IsHeld = false;
            IsSkipping = false;
            heldSeconds = 0f;
            lineSeconds = 0f;
        }

        /// <summary>
        /// Time passed with the input held. True when the line being skipped has been shown long enough.
        /// </summary>
        public bool Advance(float passedSeconds)
        {
            if (!IsHeld)
                return false;
            if (!IsSkipping)
            {
                heldSeconds += passedSeconds;
                IsSkipping = heldSeconds >= holdSeconds;
                return false;
            }

            lineSeconds += passedSeconds;
            if (lineSeconds < secondsPerSkippedLine)
                return false;
            lineSeconds = 0f;
            return true;
        }

        /// <summary>
        /// How full the wheel is, from 0 to 1. It stays empty for the first moment, so that a short press shows
        /// nothing, and is full while skipping.
        /// </summary>
        public float WheelFill(float emptySeconds)
        {
            if (IsSkipping)
                return 1f;
            if (!IsHeld || heldSeconds <= emptySeconds)
                return 0f;
            var filling = holdSeconds - emptySeconds;
            return filling <= 0f ? 1f : Math.Min(1f, (heldSeconds - emptySeconds) / filling);
        }
    }
}

using System;

namespace Game.Dialogue
{
    /// <summary>How much of a line is shown while it appears letter by letter.</summary>
    public class LetterReveal
    {
        private readonly float secondsPerLetter;
        private float seconds;

        /// <param name="letterCount">The letters of the whole line.</param>
        /// <param name="secondsPerLetter">0 shows the line at once.</param>
        public LetterReveal(int letterCount, float secondsPerLetter)
        {
            LetterCount = letterCount;
            this.secondsPerLetter = secondsPerLetter;
            if (secondsPerLetter <= 0f)
                ShowAll();
        }

        public int LetterCount { get; }

        public int ShownCount { get; private set; }

        public bool IsComplete => ShownCount >= LetterCount;

        public void Advance(float passedSeconds)
        {
            if (IsComplete)
                return;
            seconds += passedSeconds;
            ShownCount = (int)Math.Min(LetterCount, seconds / secondsPerLetter);
        }

        public void ShowAll() => ShownCount = LetterCount;
    }
}

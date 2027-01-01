using NUnit.Framework;

namespace Game.Dialogue.Tests
{
    public class LetterRevealTests
    {
        [Test]
        public void LettersAppearOverTime()
        {
            var letterReveal = new LetterReveal(10, 0.1f);

            letterReveal.Advance(0.25f);
            Assert.That(letterReveal.ShownCount, Is.EqualTo(2));
            letterReveal.Advance(0.1f);
            Assert.That(letterReveal.ShownCount, Is.EqualTo(3));
            Assert.That(letterReveal.IsComplete, Is.False);
        }

        [Test]
        public void NoMoreThanTheLineIsShown()
        {
            var letterReveal = new LetterReveal(3, 0.1f);

            letterReveal.Advance(5f);

            Assert.That(letterReveal.ShownCount, Is.EqualTo(3));
            Assert.That(letterReveal.IsComplete, Is.True);
        }

        [Test]
        public void ASpeedOfZeroShowsTheLineAtOnce() =>
            Assert.That(new LetterReveal(40, 0f).IsComplete, Is.True);

        [Test]
        public void TheWholeLineCanBeShownEarly()
        {
            var letterReveal = new LetterReveal(40, 0.1f);

            letterReveal.ShowAll();

            Assert.That(letterReveal.ShownCount, Is.EqualTo(40));
        }
    }
}

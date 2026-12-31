using NUnit.Framework;

namespace Game.Dialogue.Tests
{
    public class HoldToSkipTests
    {
        private const float Allowed = 0.001f;

        private HoldToSkip holdToSkip;

        [SetUp]
        public void Press()
        {
            holdToSkip = new HoldToSkip(0.5f, 0.2f);
            holdToSkip.Press();
        }

        [Test]
        public void SkippingStartsAfterTheHoldTime()
        {
            holdToSkip.Advance(0.4f);
            Assert.That(holdToSkip.IsSkipping, Is.False);

            Assert.That(holdToSkip.Advance(0.15f), Is.False, "The line stays when skipping starts.");
            Assert.That(holdToSkip.IsSkipping, Is.True);
        }

        [Test]
        public void EachSkippedLineStaysForItsTime()
        {
            holdToSkip.Advance(0.5f);

            Assert.That(holdToSkip.Advance(0.15f), Is.False);
            Assert.That(holdToSkip.Advance(0.1f), Is.True);
            Assert.That(holdToSkip.Advance(0.15f), Is.False);
            Assert.That(holdToSkip.Advance(0.1f), Is.True);
        }

        [Test]
        public void LettingGoStopsSkipping()
        {
            holdToSkip.Advance(0.5f);

            holdToSkip.Release();

            Assert.That(holdToSkip.IsSkipping, Is.False);
            Assert.That(holdToSkip.Advance(1f), Is.False);
            Assert.That(holdToSkip.WheelFill(0.15f), Is.Zero);
        }

        [Test]
        public void LettingGoHalfwayStartsOver()
        {
            holdToSkip.Advance(0.4f);
            holdToSkip.Press();
            holdToSkip.Advance(0.4f);

            Assert.That(holdToSkip.IsSkipping, Is.False);
        }

        [Test]
        public void TheWheelFillsAfterAShortPressWouldBeOver()
        {
            holdToSkip.Advance(0.1f);
            Assert.That(holdToSkip.WheelFill(0.15f), Is.Zero);
            holdToSkip.Advance(0.225f);
            Assert.That(holdToSkip.WheelFill(0.15f), Is.EqualTo(0.5f).Within(Allowed));
            holdToSkip.Advance(0.3f);
            Assert.That(holdToSkip.WheelFill(0.15f), Is.EqualTo(1f));
        }
    }
}

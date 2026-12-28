using Game.Combat.View;
using NUnit.Framework;

namespace Game.Combat.Tests
{
    /// <summary>Where the cards of the hand go, at the width of a 1920 by 1080 screen.</summary>
    public class HandLayoutTests
    {
        private const float HandWidth = 1224f;

        [Test]
        public void AFewCardsSitSideBySideInTheMiddle()
        {
            var handLayout = HandLayout.Of(4, HandWidth, 0);

            Assert.AreEqual(188f, handLayout.Step);
            Assert.AreEqual((HandWidth - 740f) * 0.5f, handLayout.Left);
            Assert.IsFalse(handLayout.IsScrolled);
        }

        [Test]
        public void TenCardsOverlapWithEveryNameShowing()
        {
            var handLayout = HandLayout.Of(10, HandWidth, 0);

            Assert.That(handLayout.Step, Is.InRange(HandLayout.SmallestStep, HandLayout.CardWidth));
            Assert.AreEqual(10, handLayout.ShownCount);
            Assert.IsFalse(handLayout.IsScrolled);
        }

        [Test]
        public void ALongerHandScrollsAndStopsAtItsEnds()
        {
            var handLayout = HandLayout.Of(14, HandWidth, 99);

            Assert.IsTrue(handLayout.IsScrolled);
            Assert.AreEqual(14, handLayout.FirstShown + handLayout.ShownCount);
            Assert.That(handLayout.Step, Is.GreaterThanOrEqualTo(HandLayout.SmallestStep));
            Assert.AreEqual(0, HandLayout.Of(14, HandWidth, -3).FirstShown);
        }
    }
}

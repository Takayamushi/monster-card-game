using Game.Interface.View;
using NUnit.Framework;
using UnityEngine;

namespace Game.Interface.Tests
{
    /// <summary>The side and bottom gaps of phones and computers. Panels are sized as at 1920 by 1080.</summary>
    public class SafeAreaGapsTests
    {
        private const float Tolerance = 0.5f;

        [Test]
        public void AnIPhoneGetsTheSameGapOnBothSidesAndOneAtTheBottom()
        {
            // An iPhone 16 Pro: 62 points at the sides and 21 at the bottom, at 3 pixels a point.
            var gaps = GapsOf(Rect.MinMaxRect(186f, 63f, 2436f, 1206f), 2622f, 1206f);

            Assert.That(gaps.Side, Is.EqualTo(134.6f).Within(Tolerance));
            Assert.That(gaps.Bottom, Is.EqualTo(35f).Within(Tolerance));
            Assert.That(gaps.BottomShare, Is.EqualTo(35f / 976.6f).Within(0.001f));
        }

        [Test]
        public void TurningAPhoneWithACameraOnOneSideChangesNothing()
        {
            var cameraLeft = GapsOf(Rect.MinMaxRect(100f, 0f, 2400f, 1080f), 2400f, 1080f);
            var cameraRight = GapsOf(Rect.MinMaxRect(0f, 0f, 2300f, 1080f), 2400f, 1080f);

            Assert.That(cameraLeft.Side, Is.EqualTo(73.4f).Within(Tolerance));
            Assert.That(cameraRight.Side, Is.EqualTo(cameraLeft.Side).Within(0.001f));
            Assert.That(cameraLeft.Bottom, Is.Zero);
        }

        [Test]
        public void AComputerGetsNoGaps()
        {
            var gaps = GapsOf(new Rect(0f, 0f, 1920f, 1080f), 1920f, 1080f);

            Assert.That(gaps.Side, Is.Zero);
            Assert.That(gaps.Bottom, Is.Zero);
            Assert.That(gaps.BottomShare, Is.Zero);
        }

        private static SafeAreaGaps GapsOf(Rect safeArea, float width, float height)
        {
            var scale = Mathf.Sqrt(width / 1920f * (height / 1080f));
            return SafeAreaGaps.Of(safeArea, new Vector2(width, height), new Vector2(width, height) / scale);
        }
    }
}

using Game.Zones.Controller;
using NUnit.Framework;
using UnityEngine;

namespace Game.Zones.Tests
{
    /// <summary>Tap, thumbstick or aiming, on a 1920 by 1080 screen with a safe area 100 pixels in from each side.</summary>
    public class TouchWalkInputTests
    {
        private static readonly Vector2 Screen = new Vector2(1920f, 1080f);
        private static readonly Rect SafeArea = new Rect(100f, 0f, 1720f, 1080f);
        private static readonly Vector2 Start = new Vector2(500f, 300f);
        private static readonly Vector2 Elsewhere = new Vector2(1200f, 700f);

        [Test]
        public void AShortTouchIsATap()
        {
            var input = Pressed(Start);
            input.Move(Start + new Vector2(10f, 0f));
            Assert.That(input.Direction, Is.EqualTo(Vector2.zero));
            Assert.That(input.Release(), Is.True);
        }

        [Test]
        public void ADragIsTheThumbstickAndNotATap()
        {
            var input = Pressed(Start);
            input.Move(Start + new Vector2(0f, 90f));
            Assert.That(input.IsStick, Is.True);
            Assert.That(input.Direction, Is.EqualTo(Vector2.up));
            Assert.That(input.Stick.y, Is.EqualTo(0.5f).Within(0.001f));
            Assert.That(input.Release(), Is.False);
            Assert.That(input.Direction, Is.EqualTo(Vector2.zero));
        }

        [Test]
        public void AStickBackInItsMiddleGivesNoDirection()
        {
            var input = Pressed(Start);
            input.Move(Start + new Vector2(90f, 0f));
            input.Move(Start);
            Assert.That(input.IsStick, Is.True);
            Assert.That(input.Direction, Is.EqualTo(Vector2.zero));
        }

        [TestCase(1200f, 300f)]
        [TestCase(500f, 700f)]
        public void APressAwayFromTheBottomLeftAimsAndIsNeverAStick(float x, float y)
        {
            var position = new Vector2(x, y);
            var input = Pressed(position);
            Assert.That(input.IsAiming, Is.True);
            input.Move(position + new Vector2(200f, 0f));
            Assert.That(input.IsAiming, Is.True);
            Assert.That(input.IsStick, Is.False);
            Assert.That(input.Release(), Is.False);
        }

        [Test]
        public void APressAtTheBottomLeftDoesNotAim() => Assert.That(Pressed(Start).IsAiming, Is.False);

        [TestCase(500f, 300f, true)]
        [TestCase(50f, 300f, false)]
        public void APressOnAButtonOrOutsideTheSafeAreaDoesNeither(float x, float y, bool isOnButton)
        {
            var position = new Vector2(x, y);
            var input = new TouchWalkInput(pressed => isOnButton);
            input.Press(position, Screen, SafeArea);
            input.Move(position + new Vector2(200f, 0f));
            Assert.That(input.IsStick, Is.False);
            Assert.That(input.IsAiming, Is.False);
            Assert.That(input.Direction, Is.EqualTo(Vector2.zero));
            Assert.That(input.Release(), Is.False);
        }

        [Test]
        public void AnIgnoredPressAwayFromTheStickDoesNotAim()
        {
            var input = new TouchWalkInput(pressed => true);
            input.Press(Elsewhere, Screen, SafeArea);
            Assert.That(input.IsAiming, Is.False);
        }

        private static TouchWalkInput Pressed(Vector2 position)
        {
            var input = new TouchWalkInput(pressed => false);
            input.Press(position, Screen, SafeArea);
            return input;
        }
    }
}

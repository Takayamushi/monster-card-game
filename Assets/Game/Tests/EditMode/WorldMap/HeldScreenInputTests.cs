using Game.WorldMap.Controller;
using NUnit.Framework;
using UnityEngine;

namespace Game.WorldMap.Tests
{
    /// <summary>The direction of a finger or mouse button held on the screen.</summary>
    public class HeldScreenInputTests
    {
        private static readonly Vector2 ScreenSize = new Vector2(1920f, 1080f);
        private static readonly Vector2 Centre = new Vector2(500f, 300f);

        [Test]
        public void TheDirectionIsWhereThePressIsSeenFromTheCentre()
        {
            Assert.That(Hold(new HeldScreenInput(_ => false), Centre + new Vector2(300f, 0f)),
                Is.EqualTo(Vector2.right));
            Assert.That(Hold(new HeldScreenInput(_ => false), Centre + new Vector2(0f, -200f)),
                Is.EqualTo(Vector2.down));
        }

        [Test]
        public void APressNearTheCentreGivesNoDirection() => Assert.That(
            Hold(new HeldScreenInput(_ => false), Centre + new Vector2(59f, 0f)), Is.EqualTo(Vector2.zero));

        [Test]
        public void APressThatStartedOnAButtonGivesNoDirection() => Assert.That(
            Hold(new HeldScreenInput(_ => true), Centre + new Vector2(300f, 0f)), Is.EqualTo(Vector2.zero));

        [Test]
        public void AStillPressKeepsItsDirectionWhileTheCentreMoves()
        {
            var input = new HeldScreenInput(_ => false);
            var press = Centre + new Vector2(300f, 0f);
            Hold(input, press);

            // The hero has walked past the finger.
            Assert.That(input.Hold(press, press + new Vector2(100f, 0f), ScreenSize), Is.EqualTo(Vector2.right));
        }

        [Test]
        public void AMovedOrNewPressIsSeenFromWhereTheCentreIsNow()
        {
            var input = new HeldScreenInput(_ => false);
            var press = Centre + new Vector2(300f, 0f);
            var passed = press + new Vector2(100f, 0f);
            Hold(input, press);

            Assert.That(input.Hold(press + new Vector2(-20f, 0f), passed, ScreenSize), Is.EqualTo(Vector2.left));

            input.Release();
            Assert.That(input.Hold(press, passed, ScreenSize), Is.EqualTo(Vector2.left));
        }

        private static Vector2 Hold(HeldScreenInput input, Vector2 position) =>
            input.Hold(position, Centre, ScreenSize);
    }
}

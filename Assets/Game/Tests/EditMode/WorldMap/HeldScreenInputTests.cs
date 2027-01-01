using Game.WorldMap.Controller;
using NUnit.Framework;
using UnityEngine;

namespace Game.WorldMap.Tests
{
    /// <summary>The direction of a finger or mouse button held on the screen.</summary>
    public class HeldScreenInputTests
    {
        private static readonly Vector2 ScreenSize = new Vector2(1920f, 1080f);
        private static readonly Vector2 Centre = new Vector2(960f, 540f);

        [Test]
        public void TheDirectionIsWhereThePressIsSeenFromTheCentre()
        {
            Assert.That(HeldScreenInput.Direction(Centre + new Vector2(300f, 0f), ScreenSize, false),
                Is.EqualTo(Vector2.right));
            Assert.That(HeldScreenInput.Direction(Centre + new Vector2(0f, -200f), ScreenSize, false),
                Is.EqualTo(Vector2.down));
        }

        [Test]
        public void APressNearTheCentreGivesNoDirection() => Assert.That(
            HeldScreenInput.Direction(Centre + new Vector2(59f, 0f), ScreenSize, false), Is.EqualTo(Vector2.zero));

        [Test]
        public void APressThatStartedOnAButtonGivesNoDirection() => Assert.That(
            HeldScreenInput.Direction(Centre + new Vector2(300f, 0f), ScreenSize, true), Is.EqualTo(Vector2.zero));
    }
}

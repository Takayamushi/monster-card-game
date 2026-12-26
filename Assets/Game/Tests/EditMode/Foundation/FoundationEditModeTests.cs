using NUnit.Framework;
using UnityEngine;

namespace Game.Foundation.Tests
{
    public class FoundationEditModeTests
    {
        [Test]
        public void GameSoundIsMutedDuringEditModeTests()
        {
            Assert.AreEqual(0f, AudioListener.volume);
        }
    }
}

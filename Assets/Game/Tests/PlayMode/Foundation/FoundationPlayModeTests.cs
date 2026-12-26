using NUnit.Framework;
using UnityEngine;

namespace Game.Foundation.Tests
{
    public class FoundationPlayModeTests
    {
        [Test]
        public void GameSoundIsMutedDuringPlayModeTests()
        {
            Assert.AreEqual(0f, AudioListener.volume);
        }
    }
}

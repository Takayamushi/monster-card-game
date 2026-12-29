using NUnit.Framework;
using UnityEngine;

namespace Game.Settings.Tests
{
    /// <summary>What the player chose is kept, and each change is told once.</summary>
    public class PlayerPreferencesTests
    {
        private bool hadSpeed;
        private int savedSpeed;
        private int changeCount;

        [SetUp]
        public void Forget()
        {
            hadSpeed = PlayerPrefs.HasKey(PlayerPreferences.AnimationSpeedKey);
            savedSpeed = PlayerPrefs.GetInt(PlayerPreferences.AnimationSpeedKey);
            PlayerPrefs.DeleteKey(PlayerPreferences.AnimationSpeedKey);
            changeCount = 0;
            PlayerPreferences.Changed += Count;
        }

        [TearDown]
        public void PutBack()
        {
            PlayerPreferences.Changed -= Count;
            if (hadSpeed)
                PlayerPrefs.SetInt(PlayerPreferences.AnimationSpeedKey, savedSpeed);
            else
                PlayerPrefs.DeleteKey(PlayerPreferences.AnimationSpeedKey);
            PlayerPrefs.Save();
        }

        [Test]
        public void TheSpeedIsKept()
        {
            PlayerPreferences.AnimationSpeed = AnimationSpeed.VeryFast;

            Assert.That(PlayerPreferences.AnimationSpeed, Is.EqualTo(AnimationSpeed.VeryFast));
            Assert.That(PlayerPrefs.GetInt(PlayerPreferences.AnimationSpeedKey),
                Is.EqualTo((int)AnimationSpeed.VeryFast));
        }

        [Test]
        public void ABadSavedValueCountsAsNormal()
        {
            PlayerPrefs.SetInt(PlayerPreferences.AnimationSpeedKey, 99);

            Assert.That(PlayerPreferences.AnimationSpeed, Is.EqualTo(AnimationSpeed.Normal));
        }

        [Test]
        public void EachChangeIsToldOnce()
        {
            PlayerPreferences.AnimationSpeed = AnimationSpeed.Normal;
            PlayerPreferences.AnimationSpeed = AnimationSpeed.Slow;
            PlayerPreferences.AnimationSpeed = AnimationSpeed.Slow;

            Assert.That(changeCount, Is.EqualTo(1));
        }

        private void Count() => changeCount++;
    }
}

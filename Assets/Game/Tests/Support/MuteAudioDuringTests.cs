using Game.Tests.Support;
using NUnit.Framework.Interfaces;
using UnityEngine;
using UnityEngine.TestRunner;

[assembly: TestRunCallback(typeof(MuteAudioDuringTests))]

namespace Game.Tests.Support
{
    /// <summary>Silences the game for the length of a test run.</summary>
    public class MuteAudioDuringTests : ITestRunCallback
    {
        private static float _volumeBeforeRun = 1f;

        public void RunStarted(ITest testsToRun)
        {
            _volumeBeforeRun = AudioListener.volume;
            AudioListener.volume = 0f;
        }

        public void RunFinished(ITestResult testResults)
        {
            AudioListener.volume = _volumeBeforeRun;
        }

        public void TestStarted(ITest test) { }

        public void TestFinished(ITestResult result) { }
    }
}

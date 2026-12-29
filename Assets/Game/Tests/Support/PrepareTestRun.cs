using Game.Tests.Support;
using NUnit.Framework.Interfaces;
using UnityEngine.TestRunner;

[assembly: TestRunCallback(typeof(PrepareTestRun))]

namespace Game.Tests.Support
{
    /// <summary>What every test run needs. Unity takes one callback per assembly, so this one passes on to each.</summary>
    public class PrepareTestRun : ITestRunCallback
    {
        private readonly ITestRunCallback[] callbacks =
        {
            new MuteAudioDuringTests(),
            new UseTemporarySaveFolderDuringTests()
        };

        public void RunStarted(ITest testsToRun)
        {
            foreach (var callback in callbacks)
                callback.RunStarted(testsToRun);
        }

        public void RunFinished(ITestResult testResults)
        {
            foreach (var callback in callbacks)
                callback.RunFinished(testResults);
        }

        public void TestStarted(ITest test) { }

        public void TestFinished(ITestResult result) { }
    }
}

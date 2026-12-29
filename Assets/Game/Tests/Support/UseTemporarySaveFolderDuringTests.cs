using System.IO;
using Game.Data;
using NUnit.Framework.Interfaces;
using UnityEngine.TestRunner;
using UnityEngine;

namespace Game.Tests.Support
{
    /// <summary>Keeps a test run away from the player's own saved files, and starts it with none.</summary>
    public class UseTemporarySaveFolderDuringTests : ITestRunCallback
    {
        public void RunStarted(ITest testsToRun)
        {
            var folder = Path.Combine(Application.temporaryCachePath, "TestSaves");
            if (Directory.Exists(folder))
                Directory.Delete(folder, true);
            Directory.CreateDirectory(folder);
            SaveFolder.UseInstead(folder);
        }

        public void RunFinished(ITestResult testResults) => SaveFolder.UsePlayerData();

        public void TestStarted(ITest test) { }

        public void TestFinished(ITestResult result) { }
    }
}

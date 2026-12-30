using System.Collections.Generic;
using NUnit.Framework;

namespace Game.Builds.Editor
{
    /// <summary>The report lines and the pass or stop result of the check runner, on made-up checks.</summary>
    [TestFixture]
    public class BuildCheckRunnerTests
    {
        [Test]
        public void Run_ReturnsTrueAndWritesPassedWhenNoProblems()
        {
            var report = new List<string>();
            var passed = BuildCheckRunner.Run(new BuildCheck[] { new FakeBuildCheck() }, BuildContextFactory.Good(),
                new List<string>(), report);
            Assert.That(passed, Is.True);
            Assert.That(report, Is.EqualTo(new[] { "PASSED   Fake check [fake]" }));
        }

        [Test]
        public void Run_ReturnsFalseAndWritesFailedWithProblemAndFix()
        {
            var report = new List<string>();
            var check = new FakeBuildCheck { Problems = new[] { "Something is wrong." } };
            var passed = BuildCheckRunner.Run(new BuildCheck[] { check }, BuildContextFactory.Good(),
                new List<string>(), report);
            Assert.That(passed, Is.False);
            Assert.That(report, Is.EqualTo(new[]
            {
                "FAILED   Fake check [fake]",
                "           Something is wrong.",
                "           Fix: Fake fix."
            }));
        }

        [Test]
        public void Run_ReturnsTrueForNoteThatDoesNotStop()
        {
            var report = new List<string>();
            var check = new FakeBuildCheck { Problems = new[] { "Only a note." }, StopsBuild = false };
            var passed = BuildCheckRunner.Run(new BuildCheck[] { check }, BuildContextFactory.Good(),
                new List<string>(), report);
            Assert.That(passed, Is.True);
            Assert.That(report[0], Is.EqualTo("NOTE     Fake check [fake]"));
        }

        [Test]
        public void Run_SkipsCheckWhoseIdIsNamed()
        {
            var report = new List<string>();
            var check = new FakeBuildCheck { Problems = new[] { "Would fail." } };
            var passed = BuildCheckRunner.Run(new BuildCheck[] { check }, BuildContextFactory.Good(),
                new List<string> { "fake" }, report);
            Assert.That(passed, Is.True);
            Assert.That(report, Is.EqualTo(new[] { "SKIPPED  Fake check [fake]" }));
        }

        [Test]
        public void Run_CutsLongProblemListShort()
        {
            var report = new List<string>();
            var problems = new List<string>();
            for (var i = 0; i < 12; i++)
                problems.Add($"Problem {i}");
            var check = new FakeBuildCheck { Problems = problems };
            BuildCheckRunner.Run(new BuildCheck[] { check }, BuildContextFactory.Good(), new List<string>(), report);
            Assert.That(report, Has.Some.EqualTo("           and 2 more"));
            Assert.That(report, Has.None.EqualTo("           Problem 10"));
        }
    }
}

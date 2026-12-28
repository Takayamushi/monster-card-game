using System.Collections.Generic;
using System.Threading.Tasks;
using NUnit.Framework;

namespace SharedEngine.PRViewer.Tests
{
    [Category("EditorTools")]
    public sealed class BranchSwitchTests
    {
        private TestRepository repository;
        private List<string> asked;

        [SetUp]
        public void MakeRepository()
        {
            repository = new TestRepository();
            asked = new List<string>();
        }

        [TearDown]
        public void RemoveRepository() => repository.Dispose();

        [Test]
        public async Task ItSwitchesToABranchThatIsOnlyOnOrigin()
        {
            SwitchResult result = await Switch(TestRepository.Feature, true);

            Assert.That(result.Outcome, Is.EqualTo(SwitchOutcome.Switched));
            Assert.That(repository.CurrentBranch, Is.EqualTo(TestRepository.Feature));
            Assert.That(asked, Is.Empty);
        }

        [Test]
        public async Task ItUpdatesALocalBranch()
        {
            await Switch(TestRepository.Feature, true);
            await Switch("main", true);
            repository.Commit(repository.Other, "feature.txt", "two\n");
            repository.Git(repository.Other, "push", "origin", TestRepository.Feature);

            SwitchResult result = await Switch(TestRepository.Feature, true);

            Assert.That(result.Outcome, Is.EqualTo(SwitchOutcome.Switched));
            Assert.That(repository.Read("feature.txt"), Is.EqualTo("two\n"));
        }

        [Test]
        public async Task ItBringsUncommittedChangesAlongWhenTold()
        {
            repository.Write(repository.Clone, "shared.txt", "mine\n");

            SwitchResult result = await Switch(TestRepository.Feature, true);

            Assert.That(result.Outcome, Is.EqualTo(SwitchOutcome.Switched));
            Assert.That(asked, Is.EqualTo(new[] { "shared.txt" }));
            Assert.That(repository.Read("shared.txt"), Is.EqualTo("mine\n"));
        }

        [Test]
        public async Task ItDoesNotAskAboutFilesThatWereJustSaved()
        {
            repository.Write(repository.Clone, "shared.txt", "mine\n");

            SwitchResult result = await BranchSwitch.Run(
                repository.Clone, TestRepository.Feature, AskedAboutAndRefused, new[] { "shared.txt" });

            Assert.That(result.Outcome, Is.EqualTo(SwitchOutcome.Switched));
            Assert.That(asked, Is.Empty);
            Assert.That(repository.Read("shared.txt"), Is.EqualTo("mine\n"));
        }

        [Test]
        public async Task ItStillAsksWhenOtherFilesHaveChangesToo()
        {
            repository.Write(repository.Clone, "shared.txt", "mine\n");

            SwitchResult result = await BranchSwitch.Run(
                repository.Clone, TestRepository.Feature, AskedAboutAndRefused, new[] { "other.txt" });

            Assert.That(result.Outcome, Is.EqualTo(SwitchOutcome.Cancelled));
            Assert.That(asked, Is.EqualTo(new[] { "shared.txt" }));
        }

        [Test]
        public async Task ItChangesNothingWhenToldNotToBringThem()
        {
            repository.Write(repository.Clone, "shared.txt", "mine\n");

            SwitchResult result = await Switch(TestRepository.Feature, false);

            Assert.That(result.Outcome, Is.EqualTo(SwitchOutcome.Cancelled));
            Assert.That(repository.CurrentBranch, Is.EqualTo("main"));
            Assert.That(repository.Read("shared.txt"), Is.EqualTo("mine\n"));
        }

        [Test]
        public async Task ItStaysWhenGitRefuses()
        {
            repository.Write(repository.Clone, "feature.txt", "mine, not added\n");

            SwitchResult result = await Switch(TestRepository.Feature, true);

            Assert.That(result.Outcome, Is.EqualTo(SwitchOutcome.Refused));
            Assert.That(result.GitMessage, Does.Contain("feature.txt"));
            Assert.That(repository.CurrentBranch, Is.EqualTo("main"));
            Assert.That(repository.Read("feature.txt"), Is.EqualTo("mine, not added\n"));
        }

        [Test]
        public async Task ItLeavesADivergedBranchAsItIs()
        {
            await Switch(TestRepository.Feature, true);
            repository.Commit(repository.Clone, "local.txt", "mine\n");
            repository.Commit(repository.Other, "feature.txt", "two\n");
            repository.Git(repository.Other, "push", "origin", TestRepository.Feature);

            SwitchResult result = await Switch(TestRepository.Feature, true);

            Assert.That(result.Outcome, Is.EqualTo(SwitchOutcome.Diverged));
            Assert.That(repository.Read("feature.txt"), Is.EqualTo("one\n"));
            Assert.That(repository.Read("local.txt"), Is.EqualTo("mine\n"));
        }

        [Test]
        public async Task ItRefusesABranchThatOriginLacks()
        {
            SwitchResult result = await Switch("missing", true);

            Assert.That(result.Outcome, Is.EqualTo(SwitchOutcome.Refused));
            Assert.That(repository.CurrentBranch, Is.EqualTo("main"));
        }

        [Test]
        public void ItReadsChangedAndRenamedFiles()
        {
            List<string> files = BranchSwitch.ReadChangedFiles(" M a b.txt\0R  new.txt\0old.txt\0D  gone.txt\0");

            Assert.That(files, Is.EqualTo(new[] { "a b.txt", "new.txt", "gone.txt" }));
        }

        private bool AskedAboutAndRefused(IReadOnlyList<string> files)
        {
            asked.AddRange(files);
            return false;
        }

        private Task<SwitchResult> Switch(string branch, bool bringAlong) =>
            BranchSwitch.Run(repository.Clone, branch, files =>
            {
                asked.AddRange(files);
                return bringAlong;
            });
    }
}

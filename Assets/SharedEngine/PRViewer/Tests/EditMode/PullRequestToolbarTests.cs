using System.IO;
using NUnit.Framework;

namespace SharedEngine.PRViewer.Tests
{
    [Category("EditorTools")]
    public sealed class PullRequestToolbarTests
    {
        private const string Config =
            "[core]\n\tbare = false\n" +
            "[remote \"other\"]\n\turl = https://github.com/someone/else.git\n" +
            "[remote \"origin\"]\n\turl = https://github.com/owner/game.git\n\tfetch = +refs/heads/*\n";

        private string folder;

        [SetUp]
        public void MakeFolder()
        {
            folder = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            Directory.CreateDirectory(folder);
        }

        [TearDown]
        public void RemoveFolder() => Directory.Delete(folder, true);

        [Test]
        public void ItReadsTheBranchAndTheRepository()
        {
            Write(".git/HEAD", "ref: refs/heads/claude/enemies\n");
            Write(".git/config", Config);

            Assert.That(GitCheckout.TryRead(folder, out GitCheckout checkout), Is.True);
            Assert.That(checkout.Branch, Is.EqualTo("claude/enemies"));
            Assert.That(checkout.Repository, Is.EqualTo("owner/game"));
        }

        [Test]
        public void ItReadsACommitWithoutABranch()
        {
            Write(".git/HEAD", "86d1a06c\n");
            Write(".git/config", Config);

            Assert.That(GitCheckout.TryRead(folder, out GitCheckout checkout), Is.True);
            Assert.That(checkout.Branch, Is.Empty);
            Assert.That(checkout.Commit, Is.EqualTo("86d1a06c"));
        }

        [Test]
        public void ItReadsAWorktree()
        {
            Write("main/.git/config", Config);
            Write("main/.git/worktrees/verify/HEAD", "ref: refs/heads/prices\n");
            Write("main/.git/worktrees/verify/commondir", "../..\n");
            Write("verify/.git", "gitdir: ../main/.git/worktrees/verify\n");

            Assert.That(GitCheckout.TryRead(Path.Combine(folder, "verify"), out GitCheckout checkout), Is.True);
            Assert.That(checkout.Branch, Is.EqualTo("prices"));
            Assert.That(checkout.Repository, Is.EqualTo("owner/game"));
        }

        [Test]
        public void ItReadsAProjectInASubfolderOfItsRepository()
        {
            Write(".git/HEAD", "ref: refs/heads/enemies\n");
            Write(".git/config", Config);
            string project = Path.Combine(folder, "games", "project");
            Directory.CreateDirectory(project);

            Assert.That(GitCheckout.TryRead(project, out GitCheckout checkout), Is.True);
            Assert.That(checkout.Branch, Is.EqualTo("enemies"));
        }

        [Test]
        public void AFolderWithoutGitIsNoCheckout()
        {
            Assert.That(GitCheckout.TryRead(folder, out _), Is.False);
        }

        [TestCase("https://github.com/owner/game", "owner/game")]
        [TestCase("git@github.com:owner/my.game.git", "owner/my.game")]
        [TestCase("https://gitlab.com/owner/game.git", "")]
        public void ItFindsTheRepositoryInTheAddress(string address, string expected)
        {
            string config = $"[remote \"origin\"]\n\turl = {address}\n";
            Assert.That(GitCheckout.FindRepository(config), Is.EqualTo(expected));
        }

        [Test]
        public void AnOpenPullRequestComesBeforeANewerClosedOne()
        {
            PullRequest picked = PullRequest.Pick(
                "[{\"number\":6,\"title\":\"Menu\",\"state\":\"closed\",\"merged_at\":null}," +
                "{\"number\":5,\"title\":\"Puzzles\",\"state\":\"open\",\"merged_at\":null}]");
            Assert.That(picked.Label, Is.EqualTo("PR 5: Puzzles"));
        }

        [Test]
        public void WithoutAnOpenOneTheNewestIsShownWithItsStatus()
        {
            PullRequest picked = PullRequest.Pick(
                "[{\"number\":6,\"title\":\"Menu\",\"state\":\"closed\",\"merged_at\":\"2026-12-24T10:00:00Z\"}," +
                "{\"number\":5,\"title\":\"Puzzles\",\"state\":\"closed\",\"merged_at\":null}]");
            Assert.That(picked.Label, Is.EqualTo("PR 6 (merged): Menu"));
        }

        [Test]
        public void ABranchWithoutPullRequestsHasNone()
        {
            Assert.That(PullRequest.Pick("[]"), Is.Null);
        }

        [Test]
        public void ItReadsTheDefaultBranch()
        {
            Write(".git/HEAD", "ref: refs/heads/enemies\n");
            Write(".git/refs/remotes/origin/HEAD", "ref: refs/remotes/origin/main\n");

            Assert.That(GitCheckout.ReadDefaultBranch(folder), Is.EqualTo("main"));
        }

        [Test]
        public void ItReadsTheBranchAndTheDraftFlagOfEachListedPullRequest()
        {
            PullRequest[] open = PullRequest.ReadList(
                "[{\"number\":7,\"draft\":true," +
                "\"head\":{\"ref\":\"decks\",\"repo\":{\"full_name\":\"owner/game\"}}," +
                "\"base\":{\"ref\":\"main\",\"repo\":{\"full_name\":\"owner/game\"}}}]");

            Assert.That(open[0].Branch, Is.EqualTo("decks"));
            Assert.That(open[0].draft, Is.True);
            Assert.That(open[0].IsFromFork, Is.False);
        }

        [TestCase("{\"full_name\":\"someone/game\"}")]
        [TestCase("null")]
        public void APullRequestFromAForkOrADeletedRepositoryIsMarked(string headRepository)
        {
            PullRequest[] open = PullRequest.ReadList(
                "[{\"number\":8,\"head\":{\"ref\":\"typo\",\"repo\":" + headRepository + "}," +
                "\"base\":{\"ref\":\"main\",\"repo\":{\"full_name\":\"owner/game\"}}}]");

            Assert.That(open[0].IsFromFork, Is.True);
        }

        private void Write(string path, string text)
        {
            string fullPath = Path.Combine(folder, path);
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
            File.WriteAllText(fullPath, text);
        }
    }
}

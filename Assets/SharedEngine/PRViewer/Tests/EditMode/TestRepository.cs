using System;
using System.IO;

namespace SharedEngine.PRViewer.Tests
{
    /// <summary>
    /// A temporary origin with a main and a feature branch, the clone that is switched,
    /// and a second clone to push new commits from.
    /// </summary>
    public sealed class TestRepository : IDisposable
    {
        public const string Feature = "feature";

        private readonly string root = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());

        public TestRepository()
        {
            Directory.CreateDirectory(root);
            Git(root, "init", "--bare", "--initial-branch=main", "origin");
            CloneOrigin("other");
            Configure(Other);
            Git(Other, "switch", "-c", "main");
            Commit(Other, "shared.txt", "one\n");
            Git(Other, "push", "origin", "main");
            CloneOrigin("clone");
            Configure(Clone);
            Git(Other, "switch", "-c", Feature);
            Commit(Other, "feature.txt", "one\n");
            Git(Other, "push", "origin", Feature);
        }

        public string Clone => Path.Combine(root, "clone");

        public string Other => Path.Combine(root, "other");

        public string CurrentBranch => Git(Clone, "branch", "--show-current").Trim();

        public void Commit(string folder, string file, string text)
        {
            Write(folder, file, text);
            Git(folder, "add", file);
            Git(folder, "commit", "-m", file);
        }

        public void Write(string folder, string file, string text) =>
            File.WriteAllText(Path.Combine(folder, file), text);

        public string Read(string file) => File.ReadAllText(Path.Combine(Clone, file));

        public string Git(string folder, params string[] arguments)
        {
            // Run on another thread: waiting here would block the thread that the answer comes back to.
            GitResult result = System.Threading.Tasks.Task.Run(() => GitCommand.Run(folder, arguments)).Result;
            if (!result.Succeeded)
                throw new InvalidOperationException(result.Message);
            return result.Output;
        }

        public void Dispose()
        {
            // Git marks its object files read-only, which stops Windows from deleting them.
            foreach (string file in Directory.GetFiles(root, "*", SearchOption.AllDirectories))
                File.SetAttributes(file, FileAttributes.Normal);
            Directory.Delete(root, true);
        }

        // Line endings are set while cloning: changed after the checkout, the files would look modified.
        private void CloneOrigin(string folder) => Git(root, "clone", "-c", "core.autocrlf=false", "origin", folder);

        private void Configure(string folder)
        {
            Git(folder, "config", "user.name", "Test");
            Git(folder, "config", "user.email", "test@example.com");
            Git(folder, "config", "commit.gpgsign", "false");
        }
    }
}

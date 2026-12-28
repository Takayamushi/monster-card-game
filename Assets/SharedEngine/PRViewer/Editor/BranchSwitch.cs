using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SharedEngine.PRViewer
{
    /// <summary>
    /// Checks out a branch of origin and brings it up to date. It never resets, stashes, cleans,
    /// restores or forces: when Git refuses a step, nothing more is done.
    /// </summary>
    public static class BranchSwitch
    {
        /// <summary>
        /// Asks bringAlong before uncommitted changes to tracked files are carried to the branch.
        /// It is not asked when all of them are in savedFiles, which are named from the folder.
        /// </summary>
        public static async Task<SwitchResult> Run(
            string folder, string branch, Func<IReadOnlyList<string>, bool> bringAlong,
            IReadOnlyCollection<string> savedFiles = null)
        {
            // Git would read such a name as an option.
            if (string.IsNullOrEmpty(branch) || branch.StartsWith("-", StringComparison.Ordinal))
                return new SwitchResult(SwitchOutcome.Refused, $"\"{branch}\" is not a branch name.");

            GitResult status = await GitCommand.Run(
                folder, "status", "--porcelain", "-z", "--untracked-files=no");
            if (!status.Succeeded)
                return Refused(status);

            List<string> changedFiles = ReadChangedFiles(status.Output);
            var saved = new HashSet<string>();
            if (savedFiles != null && changedFiles.Count > 0)
            {
                // Git names files from the top of the repository, which can be above the folder.
                GitResult prefix = await GitCommand.Run(folder, "rev-parse", "--show-prefix");
                if (!prefix.Succeeded)
                    return Refused(prefix);

                saved.UnionWith(savedFiles.Select(file => prefix.Output.Trim() + file));
            }

            if (!changedFiles.All(saved.Contains) && !bringAlong(changedFiles))
                return new SwitchResult(SwitchOutcome.Cancelled);

            string local = $"refs/heads/{branch}";
            string remote = $"refs/remotes/origin/{branch}";
            // Naming both ends also works in a clone that was made for one branch only.
            GitResult fetch = await GitCommand.Run(folder, "fetch", "origin", $"+{local}:{remote}");
            if (!fetch.Succeeded)
                return Refused(fetch);

            GitResult localBranch = await GitCommand.Run(folder, "rev-parse", "--verify", "--quiet", local);
            GitResult switched = localBranch.Succeeded
                ? await GitCommand.Run(folder, "switch", branch)
                : await GitCommand.Run(folder, "switch", "--track", $"origin/{branch}");
            if (!switched.Succeeded)
                return Refused(switched);

            if (!await IsAncestor(folder, "HEAD", remote) && !await IsAncestor(folder, remote, "HEAD"))
                return new SwitchResult(SwitchOutcome.Diverged);

            GitResult update = await GitCommand.Run(folder, "merge", "--ff-only", remote);
            return update.Succeeded
                ? new SwitchResult(SwitchOutcome.Switched)
                : new SwitchResult(SwitchOutcome.NotUpdated, update.Message);
        }

        /// <summary>Reads the file names from "git status --porcelain -z".</summary>
        public static List<string> ReadChangedFiles(string status)
        {
            var files = new List<string>();
            string[] entries = status.Split(new[] { '\0' }, StringSplitOptions.RemoveEmptyEntries);
            for (int index = 0; index < entries.Length; index++)
            {
                // Two letters and a space come before the name.
                string entry = entries[index];
                files.Add(entry.Substring(3));
                // A renamed or copied file is followed by the name it had.
                if (entry[0] == 'R' || entry[0] == 'C')
                    index++;
            }

            return files;
        }

        private static async Task<bool> IsAncestor(string folder, string older, string newer) =>
            (await GitCommand.Run(folder, "merge-base", "--is-ancestor", older, newer)).Succeeded;

        private static SwitchResult Refused(GitResult result) =>
            new SwitchResult(SwitchOutcome.Refused, result.Message);
    }
}

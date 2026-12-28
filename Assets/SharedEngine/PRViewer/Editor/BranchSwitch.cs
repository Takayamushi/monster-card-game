using System;
using System.Collections.Generic;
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
        /// </summary>
        public static async Task<SwitchResult> Run(
            string folder, string branch, Func<IReadOnlyList<string>, bool> bringAlong)
        {
            // Git would read such a name as an option.
            if (string.IsNullOrEmpty(branch) || branch.StartsWith("-", StringComparison.Ordinal))
                return new SwitchResult(SwitchOutcome.Refused, $"\"{branch}\" is not a branch name.");

            GitResult status = await GitCommand.Run(
                folder, "status", "--porcelain", "-z", "--untracked-files=no");
            if (!status.Succeeded)
                return Refused(status);

            List<string> changedFiles = ReadChangedFiles(status.Output);
            if (changedFiles.Count > 0 && !bringAlong(changedFiles))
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

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;

namespace SharedEngine.PRViewer
{
    /// <summary>
    /// Switches branches from inside Unity: checks that it is safe, asks and reports in dialogs,
    /// and has Unity load what changed.
    /// </summary>
    public static class BranchSwitchController
    {
        private const string DialogTitle = "Switch Branch";
        // Unity cuts off long dialog texts.
        private const int FilesNamed = 10;

        /// <summary>Raised when a switch starts or ends.</summary>
        public static event Action Changed;

        /// <summary>The branch being switched to, or empty.</summary>
        public static string Target { get; private set; } = "";

        /// <summary>Why Unity cannot switch at the moment, or empty.</summary>
        public static string Blocker
        {
            get
            {
                if (Target != "")
                    return $"Switching to {Target}...";
                bool busy = EditorApplication.isPlayingOrWillChangePlaymode ||
                    EditorApplication.isCompiling || EditorApplication.isUpdating;
                return busy ? "Stop Play (or wait for compiling) to switch." : "";
            }
        }

        public static async void SwitchTo(string branch)
        {
            if (Blocker != "")
                return;

            List<string> unsaved = UnsavedWork.Find();
            if (unsaved.Count > 0)
            {
                Tell($"Save or close these, then pick again:\n\n{Bullets(unsaved)}");
                return;
            }

            Target = branch;
            Changed?.Invoke();
            // Unity must not load files while Git is still writing them.
            AssetDatabase.DisallowAutoRefresh();
            bool filesMayHaveChanged = false;
            try
            {
                string folder = Path.GetDirectoryName(Application.dataPath);
                SwitchResult result = await BranchSwitch.Run(folder, branch, files => AskToBring(files, branch));
                filesMayHaveChanged = result.Outcome != SwitchOutcome.Cancelled &&
                    result.Outcome != SwitchOutcome.Refused;
                await Report(folder, branch, result);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                Tell($"The switch stopped with an error. See the Console.\n\n{exception.Message}");
            }
            finally
            {
                AssetDatabase.AllowAutoRefresh();
                Target = "";
                Changed?.Invoke();
                if (filesMayHaveChanged)
                    AssetDatabase.Refresh();
            }
        }

        private static bool AskToBring(IReadOnlyList<string> files, string branch)
        {
            string changes = files.Count == 1 ? "1 file has changes" : $"{files.Count} files have changes";
            return EditorUtility.DisplayDialog(
                "Uncommitted files",
                $"{changes} that are not committed. They will come with you to {branch}.\n\n" +
                Bullets(files.Select(Path.GetFileName).ToList()),
                "Bring Them",
                "Cancel");
        }

        private static async Task Report(string folder, string branch, SwitchResult result)
        {
            switch (result.Outcome)
            {
                case SwitchOutcome.Refused:
                    GitResult current = await GitCommand.Run(folder, "branch", "--show-current");
                    string stillOn = current.Output.Trim();
                    Tell((stillOn == "" ? "Nothing changed." : $"Still on {stillOn}.") + $"\n\n{result.GitMessage}");
                    break;
                case SwitchOutcome.Diverged:
                    Tell($"Switched to your copy of {branch}. It was not updated, because it has commits GitHub lacks.");
                    break;
                case SwitchOutcome.NotUpdated:
                    Tell($"Switched to {branch}, but it was not updated.\n\n{result.GitMessage}");
                    break;
            }
        }

        private static void Tell(string message) => EditorUtility.DisplayDialog(DialogTitle, message, "OK");

        private static string Bullets(IReadOnlyList<string> names)
        {
            string list = string.Join("\n", names.Take(FilesNamed).Select(name => $"• {name}"));
            return names.Count > FilesNamed ? $"{list}\n• and {names.Count - FilesNamed} more" : list;
        }
    }
}

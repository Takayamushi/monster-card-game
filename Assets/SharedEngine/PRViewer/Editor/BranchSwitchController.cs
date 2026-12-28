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
        // The buttons of DisplayDialogComplex, by the number it returns.
        private const int SaveChoice = 0;
        private const int CancelChoice = 1;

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

            if (!SaveOrRevert(branch, out List<string> savedFiles))
                return;

            Target = branch;
            Changed?.Invoke();
            // Unity must not load files while Git is still writing them.
            AssetDatabase.DisallowAutoRefresh();
            bool filesMayHaveChanged = false;
            try
            {
                string folder = Path.GetDirectoryName(Application.dataPath);
                SwitchResult result = await BranchSwitch.Run(
                    folder, branch, files => AskToBring(files, branch), savedFiles);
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

        // Returns true when nothing is unsaved any more, so that the switch can go on.
        private static bool SaveOrRevert(string branch, out List<string> savedFiles)
        {
            savedFiles = new List<string>();
            List<UnsavedItem> unsaved = UnsavedWork.Find();
            if (unsaved.Count == 0)
                return true;

            int choice = EditorUtility.DisplayDialogComplex(
                "Unsaved changes",
                Listing(
                    "These have unsaved changes in Unity:\n\n",
                    Names(unsaved),
                    $"\n\nSave them and bring them to {branch}, or go back to the last save. " +
                    "Reverted changes can't be recovered."),
                "Save and Switch",
                "Cancel",
                "Revert and Switch");
            if (choice == CancelChoice)
                return false;

            bool save = choice == SaveChoice;
            if (save)
                savedFiles = UnsavedWork.Save(unsaved);
            else
                UnsavedWork.Revert(unsaved);

            List<UnsavedItem> left = UnsavedWork.Find();
            if (left.Count == 0)
                return true;

            EditorUtility.DisplayDialog(
                save ? "Something could not be saved" : "Something could not be reverted",
                Listing("Still unsaved, so the branch was not switched:\n\n", Names(left), ""),
                "OK");
            return false;
        }

        private static bool AskToBring(IReadOnlyList<string> files, string branch)
        {
            string changes = files.Count == 1 ? "1 file has changes" : $"{files.Count} files have changes";
            return EditorUtility.DisplayDialog(
                "Uncommitted files",
                Listing(
                    $"{changes} that are not committed. They will come with you to {branch}.\n\n",
                    files.Select(Path.GetFileName).ToList(),
                    ""),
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

        private static List<string> Names(IReadOnlyList<UnsavedItem> items) =>
            items.Select(item => item.Name).Distinct().ToList();

        // The list is shortened, never the sentences around it.
        private static string Listing(string before, IReadOnlyList<string> names, string after) =>
            before + DialogList.Format(names, DialogList.DialogCharacters - before.Length - after.Length) + after;
    }
}

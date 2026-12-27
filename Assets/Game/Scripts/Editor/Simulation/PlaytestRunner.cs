using System;
using System.Diagnostics;
using System.IO;
using Game.Data;
using UnityEditor;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace Game.Simulation.Editor
{
    /// <summary>Runs a playtest session and saves its file. The steps are in PLAYTEST.md.</summary>
    public static class PlaytestRunner
    {
        private const string Folder = "Playtests";
        private const string NoteArgument = "-playtestNote";

        [MenuItem("Game/Run playtest session")]
        public static void RunFromMenu()
        {
            try
            {
                Run("Run from the Game menu", progress => !EditorUtility.DisplayCancelableProgressBar(
                    "Playtest session", $"{progress:P0} of the fights played", progress));
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
        }

        /// <summary>For batch mode: -executeMethod Game.Simulation.Editor.PlaytestRunner.RunFromCommandLine</summary>
        public static void RunFromCommandLine()
        {
            var arguments = Environment.GetCommandLineArgs();
            var noteIndex = Array.IndexOf(arguments, NoteArgument);
            if (noteIndex < 0 || noteIndex + 1 >= arguments.Length)
                throw new ArgumentException($"Say what changed with {NoteArgument} \"...\".");

            Run(arguments[noteIndex + 1], null);
        }

        private static void Run(string note, Func<float, bool> shouldContinue)
        {
            var codeVersion = ReadCodeVersion();
            var result = new PlaytestSession(GameDatabase.Load(), new PlaytestPlan()).Run(shouldContinue);
            if (result == null)
            {
                Debug.Log("The playtest session was stopped. Nothing was saved.");
                return;
            }

            var now = DateTime.Now;
            Directory.CreateDirectory(Folder);
            var path = Path.Combine(Folder, now.ToString("yyyy-MM-dd-HHmmss") + ".json");
            File.WriteAllText(path + ".tmp", PlaytestJson.Write(result, now, codeVersion, note));
            File.Move(path + ".tmp", path);
            Debug.Log($"Playtest session saved to {path}.");
        }

        /// <summary>The short id of the commit, marked when there are changes that are not committed.</summary>
        private static string ReadCodeVersion()
        {
            try
            {
                var commit = Git("rev-parse --short HEAD");
                return Git("status --porcelain --untracked-files=no").Length == 0 ? commit : commit + " with changes";
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"The code version could not be read from Git: {exception.Message}");
                return "unknown";
            }
        }

        private static string Git(string arguments)
        {
            var startInfo = new ProcessStartInfo("git", arguments)
            {
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            using (var process = Process.Start(startInfo))
            {
                var output = process.StandardOutput.ReadToEnd().Trim();
                process.WaitForExit();
                if (process.ExitCode != 0)
                    throw new InvalidOperationException($"git {arguments} failed.");
                return output;
            }
        }
    }
}

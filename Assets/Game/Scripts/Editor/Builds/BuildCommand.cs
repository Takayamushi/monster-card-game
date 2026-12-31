using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Game.Builds.Editor
{
    /// <summary>What Tools/build-game.ps1 runs in Unity: the checks, the build and a check of the result.</summary>
    public static class BuildCommand
    {
        private const int Succeeded = 0;
        private const int Crashed = 1;
        private const int StoppedByCheck = 2;
        private const int BuildFailed = 3;
        private const int FinishedBuildFailed = 4;

        /// <summary>
        /// For batch mode, without -quit: -executeMethod Game.Builds.Editor.BuildCommand.Run -buildPlatform Windows
        /// -buildReport file, with -buildFolder folder to build or -checkOnly, and -skipChecks "id,id".
        /// </summary>
        public static void Run()
        {
            var report = new List<string>();
            var exitCode = Crashed;
            try
            {
                exitCode = Build(report);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                report.Add($"The build stopped with an error: {exception.Message}");
            }

            foreach (var line in report)
                Debug.Log(line);

            var reportPath = Argument("-buildReport");
            if (reportPath != null)
                File.WriteAllLines(reportPath, report);
            EditorApplication.Exit(exitCode);
        }

        private static int Build(List<string> report)
        {
            var platform = FindPlatform(Argument("-buildPlatform"));
            var skippedIds = (Argument("-skipChecks") ?? string.Empty)
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(id => id.Trim()).ToArray();
            // A clean build, so that every scene is processed and nothing comes from an earlier one.
            var options = BuildOptions.CleanBuildCache;
            var context = ProjectReader.Read(platform, options);

            var checks = new BuildCheck[]
                {
                    new SceneCheck(), new TestCodeCheck(), new EditorOnlyCodeCheck(), new LooseScriptCheck(),
                    new TemplateNameCheck(), new CardProblemCheck(), new PlatformSupportCheck()
                }
                .Concat(platform.OwnChecks)
                .Concat(new BuildCheck[]
                {
                    new MissingSceneCheck(), new UnusedSharedCodeCheck(), new UncommittedFilesCheck()
                });
            if (!BuildCheckRunner.Run(checks, context, skippedIds, report))
                return StoppedByCheck;
            if (Environment.GetCommandLineArgs().Contains("-checkOnly"))
                return Succeeded;

            var folder = Argument("-buildFolder") ?? throw new ArgumentException("No -buildFolder was given.");
            var buildPath = Path.Combine(folder, platform.FileName(context.ProductName));
            platform.Prepare();
            SceneRecorder.Scenes.Clear();
            var result = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = context.BuildScenes,
                locationPathName = buildPath,
                target = platform.Target,
                targetGroup = platform.TargetGroup,
                options = options
            });
            if (result.summary.result != BuildResult.Succeeded)
            {
                report.Add($"Unity's build failed with {result.summary.totalErrors} errors.");
                return BuildFailed;
            }

            context.BuiltScenes = SceneRecorder.Scenes.ToList();
            context.BuiltAssemblies = AssemblyList.Parse(platform.ReadAssemblyList(buildPath));
            var passed = BuildCheckRunner.Run(new BuildCheck[] { new BuildContentCheck() }, context, skippedIds, report);
            return passed ? Succeeded : FinishedBuildFailed;
        }

        private static BuildPlatform FindPlatform(string name)
        {
            var platforms = new BuildPlatform[] { new WindowsPlatform(), new AndroidPlatform() };
            return platforms.FirstOrDefault(platform => platform.Name == name)
                ?? throw new ArgumentException($"There is no platform named {name}.");
        }

        private static string Argument(string name)
        {
            var arguments = Environment.GetCommandLineArgs();
            var index = Array.IndexOf(arguments, name);
            return index >= 0 && index + 1 < arguments.Length ? arguments[index + 1] : null;
        }
    }
}

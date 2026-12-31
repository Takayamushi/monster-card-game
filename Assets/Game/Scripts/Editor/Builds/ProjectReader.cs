using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Game.Cards.Editor;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Compilation;
using UnityEngine;
using UnityEngine.Rendering;
using Assembly = UnityEditor.Compilation.Assembly;
using Debug = UnityEngine.Debug;

namespace Game.Builds.Editor
{
    /// <summary>Fills a BuildContext from the open project.</summary>
    public static class ProjectReader
    {
        private const string AssetsFolder = "Assets/";

        public static BuildContext Read(BuildPlatform platform, BuildOptions options)
        {
            var buildScenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path)
                .ToArray();
            var playerAssemblies = OwnAssemblies(AssembliesType.PlayerWithoutTestAssemblies);
            var gameScenes = AssetDatabase.FindAssets("t:Scene", new[] { SceneCheck.SceneFolder })
                .Select(AssetDatabase.GUIDToAssetPath).ToArray();
            var context = new BuildContext
            {
                Platform = platform,
                Options = options,
                BuildScenes = buildScenes,
                GameScenes = gameScenes,
                ExistingScenes = new HashSet<string>(buildScenes.Where(File.Exists)),
                PlayerAssemblies = playerAssemblies,
                CompanyName = PlayerSettings.companyName,
                ProductName = PlayerSettings.productName,
                AndroidId = PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Android),
                ProjectFolderName = new DirectoryInfo(Path.GetDirectoryName(Application.dataPath)).Name,
                UsedAssemblies = UsedAssemblies(buildScenes.Union(gameScenes)),
                UncommittedFiles = UncommittedFiles(),
                CardProblems = Game.Cards.Editor.CardProblems.All(new CardCatalog())
            };

            context.EditorOnlyAssemblies = new HashSet<string>(
                OwnAssemblies(AssembliesType.Editor).Select(assembly => assembly.Name)
                    .Except(playerAssemblies.Select(assembly => assembly.Name)));
            return context;
        }

        /// <summary>The assemblies with sources under Assets, so not those of packages.</summary>
        private static List<BuildAssembly> OwnAssemblies(AssembliesType type)
        {
            return CompilationPipeline.GetAssemblies(type)
                .Where(assembly => assembly.sourceFiles.Any(
                    file => file.StartsWith(AssetsFolder, StringComparison.Ordinal)))
                .Select(assembly => new BuildAssembly
                {
                    Name = assembly.name,
                    SourceFiles = assembly.sourceFiles,
                    References = assembly.assemblyReferences.Select((Assembly reference) => reference.name).ToArray()
                })
                .ToList();
        }

        /// <summary>
        /// What the scenes, Resources folders and settings refer to. A game scene left out of the build counts too: its
        /// code is the game's, and the missing scene is reported on its own.
        /// </summary>
        private static HashSet<string> UsedAssemblies(IEnumerable<string> scenes)
        {
            var loadedAssets = scenes
                .Concat(AssetDatabase.GetAllAssetPaths().Where(path =>
                    path.StartsWith(AssetsFolder, StringComparison.Ordinal) && path.Contains("/Resources/")))
                .Concat(PlayerSettings.GetPreloadedAssets().Where(asset => asset != null)
                    .Select(AssetDatabase.GetAssetPath))
                .Concat(new RenderPipelineAsset[] { GraphicsSettings.defaultRenderPipeline }
                    .Where(asset => asset != null).Select(AssetDatabase.GetAssetPath))
                .ToArray();

            return new HashSet<string>(AssetDatabase.GetDependencies(loadedAssets, true)
                .Where(path => path.EndsWith(".cs", StringComparison.Ordinal))
                .Select(CompilationPipeline.GetAssemblyNameFromScriptPath)
                .Where(name => !string.IsNullOrEmpty(name))
                .Select(AssemblyList.WithoutDll));
        }

        private static List<string> UncommittedFiles()
        {
            try
            {
                var startInfo = new ProcessStartInfo("git", "status --porcelain")
                {
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };
                using var process = Process.Start(startInfo);
                var output = process.StandardOutput.ReadToEnd();
                process.WaitForExit();
                return output.Split('\n').Where(line => line.Length > 3).Select(line => line.Substring(3).Trim())
                    .ToList();
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"Git could not list the uncommitted files: {exception.Message}");
                return new List<string> { "unknown, because Git could not be run" };
            }
        }
    }
}

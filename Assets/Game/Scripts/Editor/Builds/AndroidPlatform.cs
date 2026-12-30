using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using UnityEditor;

namespace Game.Builds.Editor
{
    /// <summary>One APK for 64-bit Android phones, signed with Unity's debug key.</summary>
    public class AndroidPlatform : BuildPlatform
    {
        private const string ListEntry = "assets/bin/Data/ScriptingAssemblies.json";
        private const string ExternalTools =
            "UnityEditor.Android.AndroidExternalToolsSettings, UnityEditor.Android.Extensions";

        public override string Name => "Android";

        public override BuildTarget Target => BuildTarget.Android;

        public override BuildTargetGroup TargetGroup => BuildTargetGroup.Android;

        protected override string Extension => ".apk";

        public override IEnumerable<BuildCheck> OwnChecks => new BuildCheck[] { new AndroidArchitectureCheck() };

        public override IEnumerable<string> FindMissingSupport()
        {
            if (!BuildPipeline.IsBuildTargetSupported(TargetGroup, Target))
            {
                yield return "Unity has no Android Build Support module.";
                yield break;
            }

            var engineFolder = BuildPipeline.GetPlaybackEngineDirectory(Target, BuildOptions.None);
            foreach (var (tool, property, folder) in new[]
                     {
                         ("Android SDK", "sdkRootPath", "SDK"),
                         ("Android NDK", "ndkRootPath", "NDK"),
                         ("JDK", "jdkRootPath", "OpenJDK")
                     })
            {
                // The path chosen in Unity's preferences, or else the one installed with the module.
                var chosenPath = Type.GetType(ExternalTools)?.GetProperty(property)?.GetValue(null) as string;
                var path = string.IsNullOrEmpty(chosenPath) ? Path.Combine(engineFolder, folder) : chosenPath;
                if (!Directory.Exists(path))
                    yield return $"The {tool} was not found at {path}.";
            }
        }

        public override void Prepare() => EditorUserBuildSettings.buildAppBundle = false;

        public override string ReadAssemblyList(string buildPath)
        {
            if (!File.Exists(buildPath))
                return null;

            using var archive = new ZipArchive(File.OpenRead(buildPath), ZipArchiveMode.Read);
            var entry = archive.GetEntry(ListEntry);
            if (entry == null)
                return null;

            using var reader = new StreamReader(entry.Open());
            return reader.ReadToEnd();
        }
    }
}

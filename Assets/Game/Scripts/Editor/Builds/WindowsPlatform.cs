using System.IO;
using UnityEditor;

namespace Game.Builds.Editor
{
    /// <summary>64-bit Windows.</summary>
    public class WindowsPlatform : BuildPlatform
    {
        public override string Name => "Windows";

        public override BuildTarget Target => BuildTarget.StandaloneWindows64;

        public override BuildTargetGroup TargetGroup => BuildTargetGroup.Standalone;

        protected override string Extension => ".exe";

        public override string ReadAssemblyList(string buildPath)
        {
            var dataFolder = Path.Combine(
                Path.GetDirectoryName(buildPath), Path.GetFileNameWithoutExtension(buildPath) + "_Data");
            var listPath = Path.Combine(dataFolder, "ScriptingAssemblies.json");
            return File.Exists(listPath) ? File.ReadAllText(listPath) : null;
        }
    }
}

using System.Collections.Generic;
using UnityEditor;

namespace Game.Builds.Editor
{
    /// <summary>A platform that is made up for the tests, so no real Build Support is needed.</summary>
    public class FakeBuildPlatform : BuildPlatform
    {
        public bool MissingSupport;

        public override string Name => "Fake";

        public override BuildTarget Target => BuildTarget.StandaloneWindows64;

        public override BuildTargetGroup TargetGroup => BuildTargetGroup.Standalone;

        protected override string Extension => ".exe";

        public override IEnumerable<string> FindMissingSupport()
        {
            if (MissingSupport)
                yield return "Unity has no Fake Build Support module.";
        }

        public override string ReadAssemblyList(string buildPath) => null;
    }
}

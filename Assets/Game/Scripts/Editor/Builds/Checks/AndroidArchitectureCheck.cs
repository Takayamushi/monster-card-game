using System.Collections.Generic;
using UnityEditor;

namespace Game.Builds.Editor
{
    /// <summary>The APK is for 64-bit phones only.</summary>
    public class AndroidArchitectureCheck : BuildCheck
    {
        public override string Id => "android-architecture";

        public override string Title => "The APK is for 64-bit phones";

        public override string Fix =>
            "In Project Settings > Player > Android, set Target Architectures to ARM64 only.";

        public override IEnumerable<string> FindProblems(BuildContext context)
        {
            var architectures = PlayerSettings.Android.targetArchitectures;
            if (architectures != AndroidArchitecture.ARM64)
                yield return $"The target architectures are {architectures}.";
        }
    }
}

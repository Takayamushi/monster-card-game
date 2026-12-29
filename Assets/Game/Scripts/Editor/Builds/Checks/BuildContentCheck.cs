using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.Builds.Editor
{
    /// <summary>Looks at the finished build. A problem marks the build as failed.</summary>
    public class BuildContentCheck : BuildCheck
    {
        /// <summary>
        /// The Unity Pipeline package's assemblies that can control a running game. Its Attributes assembly holds
        /// only attributes and is always there.
        /// </summary>
        private static readonly string[] RemoteControlAssemblies =
            { "Unity.Pipeline", "Unity.Pipeline.IlInterpreter", "Unity.Pipeline.ScenePreview" };

        private static readonly string[] TestNames = { "nunit", "TestRunner", "TestFramework" };

        public override string Id => "build-content";

        public override string Title => "The finished build holds only what is expected";

        public override string Fix =>
            "For Unity.Pipeline, turn off Project Settings > Pipeline > Runtime > Enable in Release Builds.";

        public override IEnumerable<string> FindProblems(BuildContext context)
        {
            foreach (var scene in context.BuildScenes.Except(context.BuiltScenes))
                yield return $"{scene} was not put into the build.";
            foreach (var scene in context.BuiltScenes.Except(context.BuildScenes).Distinct())
                yield return $"{scene} is in the build but not in the scene list.";

            if (context.BuiltAssemblies == null)
            {
                yield return "The build's list of assemblies could not be read.";
                yield break;
            }

            foreach (var name in context.BuiltAssemblies)
            {
                if (RemoteControlAssemblies.Contains(name))
                    yield return $"{name}, the Unity Pipeline package's remote control, is in the build.";
                else if (context.EditorOnlyAssemblies.Contains(name))
                    yield return $"{name} is editor code, but is in the build.";
                else if (TestNames.Any(testName => name.IndexOf(testName, StringComparison.OrdinalIgnoreCase) >= 0))
                    yield return $"{name} is test code, but is in the build.";
            }
        }
    }
}

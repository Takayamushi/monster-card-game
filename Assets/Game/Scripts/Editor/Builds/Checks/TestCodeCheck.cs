using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;

namespace Game.Builds.Editor
{
    /// <summary>No test code goes in.</summary>
    public class TestCodeCheck : BuildCheck
    {
        public override string Id => "test-code";

        public override string Title => "No test code goes in, and it is no development build";

        public override string Fix =>
            "Give the test folder an assembly definition that is editor only or needs UNITY_INCLUDE_TESTS.";

        public override IEnumerable<string> FindProblems(BuildContext context)
        {
            if ((context.Options & BuildOptions.IncludeTestAssemblies) != 0)
                yield return "The build includes test assemblies.";
            if ((context.Options & BuildOptions.Development) != 0)
                yield return "The build is a development build.";

            foreach (var assembly in context.PlayerAssemblies)
            {
                var isTest = assembly.References.Contains("UnityEngine.TestRunner")
                    || assembly.SourceFiles.Any(file => file.IndexOf("/Tests/", StringComparison.Ordinal) >= 0);
                if (isTest)
                    yield return $"{assembly.Name} is test code.";
            }
        }
    }
}

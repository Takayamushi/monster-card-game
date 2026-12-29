using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.Builds.Editor
{
    /// <summary>Reports a shared system that is in the build although the game does not use it.</summary>
    public class UnusedSharedCodeCheck : BuildCheck
    {
        private const string SharedFolder = "Assets/SharedEngine/";

        public override string Id => "unused-shared-code";

        public override string Title => "Every shared system in the build is used";

        public override string Fix => "Nothing to do until a screen uses it.";

        public override bool Stops => false;

        public override IEnumerable<string> FindProblems(BuildContext context)
        {
            var reachable = context.ReachableAssemblies();
            return context.PlayerAssemblies
                .Where(assembly => !reachable.Contains(assembly.Name)
                    && assembly.SourceFiles.Any(file => file.StartsWith(SharedFolder, StringComparison.Ordinal)))
                .Select(assembly => $"{assembly.Name} is in the build but unused.");
        }
    }
}

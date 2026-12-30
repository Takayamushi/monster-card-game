using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.Builds.Editor
{
    /// <summary>Every script belongs to an assembly definition.</summary>
    public class LooseScriptCheck : BuildCheck
    {
        /// <summary>Unity's own assemblies for scripts without a definition start with this.</summary>
        private const string LoosePrefix = "Assembly-CSharp";

        public override string Id => "loose-scripts";

        public override string Title => "No loose scripts outside an assembly";

        public override string Fix => "Move the script into an Editor folder or under an assembly definition.";

        public override IEnumerable<string> FindProblems(BuildContext context)
        {
            return context.PlayerAssemblies
                .Where(assembly => assembly.Name.StartsWith(LoosePrefix, StringComparison.Ordinal))
                .SelectMany(assembly => assembly.SourceFiles)
                .Select(file => $"{file} is in no assembly definition.");
        }
    }
}

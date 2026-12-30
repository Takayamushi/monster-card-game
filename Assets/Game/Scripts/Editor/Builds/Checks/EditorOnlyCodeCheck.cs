using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.Builds.Editor
{
    /// <summary>Every game assembly in the build is one the game reaches.</summary>
    public class EditorOnlyCodeCheck : BuildCheck
    {
        private const string GameFolder = "Assets/Game/";

        public override string Id => "editor-code";

        public override string Title => "No code goes in that only the editor or tests use";

        public override string Fix =>
            "Make the assembly editor only (includePlatforms: Editor), or use it from the game.";

        public override IEnumerable<string> FindProblems(BuildContext context)
        {
            var reachable = context.ReachableAssemblies();
            return context.PlayerAssemblies
                .Where(assembly => !reachable.Contains(assembly.Name)
                    && assembly.SourceFiles.Any(file => file.StartsWith(GameFolder, StringComparison.Ordinal)))
                .Select(assembly => $"No scene or loaded asset reaches {assembly.Name}.");
        }
    }
}

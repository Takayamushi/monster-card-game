using System.Collections.Generic;
using System.Linq;

namespace Game.Builds.Editor
{
    /// <summary>Reports files that make the build differ from its commit.</summary>
    public class UncommittedFilesCheck : BuildCheck
    {
        public override string Id => "uncommitted-files";

        public override string Title => "Every file is committed";

        public override string Fix => "Commit them, or keep in mind that the build holds them.";

        public override bool Stops => false;

        public override IEnumerable<string> FindProblems(BuildContext context) =>
            context.UncommittedFiles.Select(file => $"Uncommitted: {file}");
    }
}

using System.Collections.Generic;

namespace Game.Builds.Editor
{
    /// <summary>Unity has what the platform needs.</summary>
    public class PlatformSupportCheck : BuildCheck
    {
        public override string Id => "platform-support";

        public override string Title => "Unity has what the platform needs";

        public override string Fix => "In Unity Hub: Installs, Add modules on this Unity version.";

        public override IEnumerable<string> FindProblems(BuildContext context) =>
            context.Platform.FindMissingSupport();
    }
}

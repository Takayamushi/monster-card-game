using System.Collections.Generic;
using System.Linq;

namespace Game.Builds.Editor
{
    /// <summary>Reports a game scene that was left out of the build.</summary>
    public class MissingSceneCheck : BuildCheck
    {
        public override string Id => "missing-scenes";

        public override string Title => "Every game scene is in the build";

        public override string Fix => "Add it to the scene list in File > Build Profiles.";

        public override bool Stops => false;

        public override IEnumerable<string> FindProblems(BuildContext context) =>
            context.GameScenes.Except(context.BuildScenes).Select(scene => $"{scene} is not in the build.");
    }
}

using System.Collections.Generic;

namespace Game.Builds.Editor
{
    /// <summary>A check that reports the problems it is given, for the runner tests.</summary>
    public class FakeBuildCheck : BuildCheck
    {
        public IEnumerable<string> Problems = new string[0];
        public bool StopsBuild = true;

        public override string Id => "fake";

        public override string Title => "Fake check";

        public override string Fix => "Fake fix.";

        public override bool Stops => StopsBuild;

        public override IEnumerable<string> FindProblems(BuildContext context) => Problems;
    }
}

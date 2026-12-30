using System.Collections.Generic;

namespace Game.Builds.Editor
{
    /// <summary>One rule about what may go into a build.</summary>
    public abstract class BuildCheck
    {
        /// <summary>What "build anyway" names to skip it.</summary>
        public abstract string Id { get; }

        public abstract string Title { get; }

        /// <summary>How to put a problem right.</summary>
        public abstract string Fix { get; }

        /// <summary>False when a problem is only reported and the build goes on.</summary>
        public virtual bool Stops => true;

        public abstract IEnumerable<string> FindProblems(BuildContext context);
    }
}

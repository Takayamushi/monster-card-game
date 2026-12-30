using System.Collections.Generic;
using UnityEditor;

namespace Game.Builds.Editor
{
    /// <summary>A platform the game can be built for. A new one is also added to BuildCommand.</summary>
    public abstract class BuildPlatform
    {
        public abstract string Name { get; }

        public abstract BuildTarget Target { get; }

        public abstract BuildTargetGroup TargetGroup { get; }

        /// <summary>The ending of the file Unity writes, with its dot.</summary>
        protected abstract string Extension { get; }

        /// <summary>Checks that only this platform needs, on top of the shared ones.</summary>
        public virtual IEnumerable<BuildCheck> OwnChecks => new BuildCheck[0];

        public string FileName(string productName) => productName + Extension;

        /// <summary>What Unity lacks to build for this platform.</summary>
        public virtual IEnumerable<string> FindMissingSupport()
        {
            if (!BuildPipeline.IsBuildTargetSupported(TargetGroup, Target))
                yield return $"Unity has no {Name} Build Support module.";
        }

        /// <summary>Editor choices that the build depends on. Runs just before it.</summary>
        public virtual void Prepare()
        {
        }

        /// <summary>The finished build's list of assemblies, or null when it cannot be found.</summary>
        public abstract string ReadAssemblyList(string buildPath);
    }
}

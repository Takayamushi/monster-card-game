using System.Collections.Generic;
using UnityEditor;

namespace Game.Builds.Editor
{
    /// <summary>
    /// Everything the checks look at. ProjectReader fills it from the project, so that tests can make up their own.
    /// </summary>
    public class BuildContext
    {
        public BuildPlatform Platform;
        public BuildOptions Options;

        /// <summary>The scenes switched on in the build settings, in their order.</summary>
        public string[] BuildScenes = new string[0];

        /// <summary>Every scene in the game's scene folder.</summary>
        public string[] GameScenes = new string[0];

        /// <summary>Those of the build scenes whose file is there.</summary>
        public HashSet<string> ExistingScenes = new HashSet<string>();

        /// <summary>The project's assemblies that a player build compiles.</summary>
        public List<BuildAssembly> PlayerAssemblies = new List<BuildAssembly>();

        /// <summary>The project's assemblies that only the editor compiles.</summary>
        public HashSet<string> EditorOnlyAssemblies = new HashSet<string>();

        /// <summary>The assemblies of the scripts that a build scene or a loaded asset holds.</summary>
        public HashSet<string> UsedAssemblies = new HashSet<string>();

        /// <summary>What is wrong with the cards and effects, one line each.</summary>
        public List<string> CardProblems = new List<string>();

        public string CompanyName;
        public string ProductName;
        public string AndroidId;
        public string ProjectFolderName;
        public List<string> UncommittedFiles = new List<string>();

        // Known only after the build.
        public string[] BuiltAssemblies;
        public List<string> BuiltScenes = new List<string>();

        /// <summary>The player assemblies that a used one reaches through its references, itself included.</summary>
        public HashSet<string> ReachableAssemblies()
        {
            var byName = new Dictionary<string, BuildAssembly>();
            foreach (var assembly in PlayerAssemblies)
                byName[assembly.Name] = assembly;

            var reachable = new HashSet<string>();
            var waiting = new Stack<string>(UsedAssemblies);
            while (waiting.Count > 0)
            {
                var name = waiting.Pop();
                if (!byName.TryGetValue(name, out var assembly) || !reachable.Add(name))
                    continue;
                foreach (var reference in assembly.References)
                    waiting.Push(reference);
            }

            return reachable;
        }
    }
}

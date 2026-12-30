using System;
using System.Linq;
using UnityEngine;

namespace Game.Builds.Editor
{
    /// <summary>The ScriptingAssemblies.json that Unity puts into a build.</summary>
    [Serializable]
    public class AssemblyList
    {
        public string[] names;

        /// <summary>The names without .dll, or null when there is no list to read.</summary>
        public static string[] Parse(string json)
        {
            if (string.IsNullOrEmpty(json))
                return null;

            return JsonUtility.FromJson<AssemblyList>(json).names?.Select(WithoutDll).ToArray();
        }

        /// <summary>Assembly names hold dots, so only .dll itself is cut off.</summary>
        public static string WithoutDll(string fileName) =>
            fileName.EndsWith(".dll", StringComparison.Ordinal) ? fileName.Substring(0, fileName.Length - 4) : fileName;
    }
}

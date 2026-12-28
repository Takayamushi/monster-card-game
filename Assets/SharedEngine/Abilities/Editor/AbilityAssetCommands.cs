using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace SharedEngine.Abilities.Editor
{
    /// <summary>Creates, duplicates, renames and deletes asset files. Asks nothing.</summary>
    public static class AbilityAssetCommands
    {
        private const string TestFrameworkAssembly = "nunit.framework";

        /// <summary>The types of this kind that can be made into an asset. Types made for tests are left out.</summary>
        public static List<Type> FindCreatableTypes<T>() where T : ScriptableObject =>
            TypeCache.GetTypesDerivedFrom<T>()
                .Append(typeof(T))
                .Where(type => !type.IsAbstract && !type.IsGenericTypeDefinition && !IsTestType(type))
                .OrderBy(type => type.Name, StringComparer.Ordinal)
                .ToList();

        public static T Create<T>(Type type, string assetPath) where T : ScriptableObject
        {
            var asset = (T)ScriptableObject.CreateInstance(type);
            AssetDatabase.CreateAsset(asset, assetPath);
            AssetDatabase.SaveAssetIfDirty(asset);
            return asset;
        }

        /// <summary>A copy next to the original, under a free name, with changes not yet saved.</summary>
        public static T Duplicate<T>(T asset) where T : ScriptableObject
        {
            AssetDatabase.SaveAssetIfDirty(asset);
            string assetPath = AssetDatabase.GetAssetPath(asset);
            string copyPath = AssetDatabase.GenerateUniqueAssetPath(assetPath);
            return AssetDatabase.CopyAsset(assetPath, copyPath) ? AssetDatabase.LoadAssetAtPath<T>(copyPath) : null;
        }

        /// <summary>Renames the file. Returns why it could not, or an empty string.</summary>
        public static string Rename(ScriptableObject asset, string newName) =>
            string.IsNullOrWhiteSpace(newName)
                ? "A name is needed."
                : AssetDatabase.RenameAsset(AssetDatabase.GetAssetPath(asset), newName.Trim());

        public static bool MoveToTrash(ScriptableObject asset) =>
            AssetDatabase.MoveAssetToTrash(AssetDatabase.GetAssetPath(asset));

        private static bool IsTestType(Type type) => type.Assembly.GetReferencedAssemblies()
            .Any(assemblyName => assemblyName.Name == TestFrameworkAssembly);
    }
}

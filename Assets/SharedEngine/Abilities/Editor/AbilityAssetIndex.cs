using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace SharedEngine.Abilities.Editor
{
    /// <summary>The abilities of the project, and how many of them use each effect.</summary>
    public sealed class AbilityAssetIndex
    {
        private const string ProjectFolder = "Assets";

        private readonly List<AbilityDefinition> abilityDefinitions;

        /// <summary>Sorted by name.</summary>
        public IReadOnlyList<AbilityDefinition> AbilityDefinitions => abilityDefinitions;

        public AbilityAssetIndex(IEnumerable<AbilityDefinition> foundAbilityDefinitions)
        {
            abilityDefinitions = foundAbilityDefinitions
                .OrderBy(abilityDefinition => abilityDefinition.name, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        /// <summary>Every ability asset in the project, including a game's own types.</summary>
        public static AbilityAssetIndex FindInProject() => new AbilityAssetIndex(FindAssets<AbilityDefinition>());

        public static IEnumerable<T> FindAssets<T>() where T : ScriptableObject =>
            AssetDatabase.FindAssets($"t:{typeof(T).Name}", new[] { ProjectFolder })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Distinct()
                .Select(AssetDatabase.LoadAssetAtPath<T>)
                .Where(asset => asset != null);

        /// <summary>Counts abilities only, not a game's own code or other assets.</summary>
        public int CountUses(AbilityEffect abilityEffect) => abilityDefinitions.Count(abilityDefinition =>
            abilityDefinition != null && abilityDefinition.abilityEffects.Contains(abilityEffect));
    }
}

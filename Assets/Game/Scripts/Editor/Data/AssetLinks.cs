using System.Collections.Generic;
using UnityEngine;

namespace Game.Data.Editor
{
    /// <summary>The assets built so far, by ID.</summary>
    public class AssetLinks
    {
        public readonly Dictionary<string, ScriptableObject> Assets = new();

        /// <summary>By the name the Effects tab uses.</summary>
        public readonly Dictionary<string, CardAbilityScript> AbilityScripts = new();

        public T Get<T>(string id) where T : ScriptableObject =>
            string.IsNullOrEmpty(id) ? null : (T)Assets[id];
    }
}

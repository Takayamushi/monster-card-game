using System.Collections.Generic;

namespace Game.Data.Editor
{
    /// <summary>The assets built so far, by ID.</summary>
    public class AssetLinks
    {
        public readonly Dictionary<string, DataDefinition> Assets = new();

        public T Get<T>(string id) where T : DataDefinition =>
            string.IsNullOrEmpty(id) ? null : (T)Assets[id];
    }
}

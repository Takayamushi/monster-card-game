using System;
using UnityEngine;

namespace Game.Data.Editor
{
    /// <summary>One row: its ID and name, and how to copy its values onto its asset.</summary>
    public class SheetEntry<T> where T : ScriptableObject, ISheetAsset
    {
        public string Id;
        public string Name;

        /// <summary>The class of the asset, which may be a subclass of T.</summary>
        public Type AssetType = typeof(T);

        public Action<T, AssetLinks> Apply;
    }
}

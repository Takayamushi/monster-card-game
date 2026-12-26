using System;

namespace Game.Data.Editor
{
    /// <summary>One row: its ID and name, and how to copy its values onto its asset.</summary>
    public class SheetEntry<T> where T : DataDefinition
    {
        public string Id;
        public string Name;
        public Action<T, AssetLinks> Apply;
    }
}

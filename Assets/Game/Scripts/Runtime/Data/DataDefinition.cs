using UnityEngine;

namespace Game.Data
{
    /// <summary>
    /// A data asset with an ID and a name. Cards and effects are made in the Card Editor; the rest are written by the
    /// import from the balancing sheet and are edited there.
    /// </summary>
    public abstract class DataDefinition : ScriptableObject, ISheetAsset
    {
        public string id;
        public string displayName;

        string ISheetAsset.SheetId
        {
            get => id;
            set => id = value;
        }

        string ISheetAsset.SheetName
        {
            get => displayName;
            set => displayName = value;
        }
    }
}

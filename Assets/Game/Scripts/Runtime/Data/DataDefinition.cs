using UnityEngine;

namespace Game.Data
{
    /// <summary>A sheet entry stored as an asset. Assets are written by the import; edit the sheet instead.</summary>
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

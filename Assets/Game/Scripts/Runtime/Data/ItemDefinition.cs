using SharedEngine.Items;

namespace Game.Data
{
    /// <summary>An item from the Items tab. Written by the import; edit the sheet instead.</summary>
    public class ItemDefinition : ItemData, ISheetAsset
    {
        public string id;
        public ItemCategory itemCategory;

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

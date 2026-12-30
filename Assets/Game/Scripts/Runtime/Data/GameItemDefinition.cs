using SharedEngine.Items;

namespace Game.Data
{
    /// <summary>An item from the Items tab. Written by the import; edit the sheet instead.</summary>
    public class GameItemDefinition : ItemData, ISheetAsset
    {
        public string id;
        public GameItemCategory gameItemCategory;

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

using SharedEngine.Crafting;

namespace Game.Data
{
    /// <summary>The items that craft one copy of a card, from the Recipes tab.</summary>
    public class CardRecipe : CraftingRecipe, ISheetAsset
    {
        public string id;
        public CardDefinition card;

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

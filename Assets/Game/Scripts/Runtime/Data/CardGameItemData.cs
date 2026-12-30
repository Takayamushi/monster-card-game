using SharedEngine.Items;

namespace Game.Data
{
    /// <summary>
    /// Stands for a card as the output of a recipe, because a recipe can only make items. It is saved inside its
    /// recipe and never shown in the inventory.
    /// </summary>
    public class CardGameItemData : ItemData
    {
        public CardDefinition card;
    }
}

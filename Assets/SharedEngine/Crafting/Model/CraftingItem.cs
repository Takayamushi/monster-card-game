using System;
using SharedEngine.Items;

namespace SharedEngine.Crafting
{
    /// <summary>One input or output of a recipe: a kind of item and how many of it.</summary>
    [Serializable]
    public struct CraftingItem
    {
        public ItemData itemData;
        public int count;

        public CraftingItem(ItemData itemData, int count)
        {
            this.itemData = itemData;
            this.count = count;
        }
    }
}

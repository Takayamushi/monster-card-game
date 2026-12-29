using System;
using System.Collections.Generic;
using SharedEngine.Items;
using UnityEngine;

namespace SharedEngine.Crafting
{
    /// <summary>What is used up and what is made, as an asset.</summary>
    [CreateAssetMenu(menuName = "Shared Engine/Crafting/Crafting recipe")]
    public class CraftingRecipe : ScriptableObject
    {
        /// <summary>The name shown to the player.</summary>
        public string displayName;

        [TextArea]
        public string description;

        public Sprite icon;

        public List<CraftingItem> inputItems = new List<CraftingItem>();
        public List<CraftingItem> outputItems = new List<CraftingItem>();

        /// <summary>How many times the container's items allow it. Does not look at room for the outputs.</summary>
        public int CountCraftable(IItemContainer itemContainer)
        {
            if (itemContainer == null)
                throw new ArgumentNullException(nameof(itemContainer));
            CheckForMistakes();

            int craftableCount = int.MaxValue;
            foreach (CraftingItem inputItem in inputItems)
                craftableCount = Math.Min(craftableCount, itemContainer.CountOf(inputItem.itemData) / inputItem.count);
            return craftableCount;
        }

        /// <summary>Why the recipe cannot be crafted that many times, or None.</summary>
        public CraftingRefusal CheckCrafting(IItemContainer itemContainer, int craftCount = 1)
        {
            if (craftCount < 1)
                throw new ArgumentOutOfRangeException(nameof(craftCount), craftCount,
                    $"The recipe '{name}' must be crafted at least once.");
            if (CountCraftable(itemContainer) < craftCount)
                return CraftingRefusal.NotEnoughItems;

            // No container can hold more of one item than a count can say.
            foreach (CraftingItem outputItem in outputItems)
                if ((long)outputItem.count * craftCount > int.MaxValue)
                    return CraftingRefusal.NotEnoughSpace;

            return itemContainer.CanExchange(Multiply(inputItems, craftCount), Multiply(outputItems, craftCount))
                ? CraftingRefusal.None
                : CraftingRefusal.NotEnoughSpace;
        }

        /// <summary>Uses up the inputs and adds the outputs, or changes nothing and says why.</summary>
        public CraftingRefusal Craft(IItemContainer itemContainer, int craftCount = 1)
        {
            CraftingRefusal craftingRefusal = CheckCrafting(itemContainer, craftCount);
            if (craftingRefusal != CraftingRefusal.None)
                return craftingRefusal;

            return itemContainer.Exchange(Multiply(inputItems, craftCount), Multiply(outputItems, craftCount))
                ? CraftingRefusal.None
                : CraftingRefusal.NotEnoughSpace;
        }

        private static ItemCount[] Multiply(List<CraftingItem> craftingItems, int craftCount)
        {
            var itemCounts = new ItemCount[craftingItems.Count];
            for (int i = 0; i < itemCounts.Length; i++)
                itemCounts[i] = new ItemCount(craftingItems[i].itemData, craftingItems[i].count * craftCount);
            return itemCounts;
        }

        /// <summary>Reports a recipe that was filled in wrongly.</summary>
        private void CheckForMistakes()
        {
            CheckForMistakes(inputItems, "input");
            CheckForMistakes(outputItems, "output");
        }

        private void CheckForMistakes(List<CraftingItem> craftingItems, string listName)
        {
            if (craftingItems == null || craftingItems.Count == 0)
                throw new InvalidOperationException($"The recipe '{name}' has no {listName} items.");
            for (int i = 0; i < craftingItems.Count; i++)
            {
                ItemData itemData = craftingItems[i].itemData;
                if (itemData == null)
                    throw new InvalidOperationException($"The recipe '{name}' has a missing {listName} item.");
                if (craftingItems[i].count < 1)
                    throw new InvalidOperationException(
                        $"The recipe '{name}' has a count below 1 for the {listName} item '{itemData.name}'.");
                for (int earlier = 0; earlier < i; earlier++)
                    if (craftingItems[earlier].itemData == itemData)
                        throw new InvalidOperationException(
                            $"The recipe '{name}' lists '{itemData.name}' twice as an {listName}.");
            }
        }
    }
}

using System.Linq;
using SharedEngine.Items;
using UnityEngine;

namespace SharedEngine.Inventories.Tests
{
    /// <summary>Made-up items for the tests.</summary>
    internal static class InventoryTestData
    {
        public static ItemData Data(string displayName, int maximumStack = 0)
        {
            var itemData = ScriptableObject.CreateInstance<ItemData>();
            itemData.name = displayName;
            itemData.displayName = displayName;
            itemData.maximumStack = maximumStack;
            return itemData;
        }

        /// <summary>The count in each slot, in order.</summary>
        public static int[] Counts(Inventory inventory) =>
            inventory.InventoryItems.Select(inventoryItem => inventoryItem.Count).ToArray();
    }
}

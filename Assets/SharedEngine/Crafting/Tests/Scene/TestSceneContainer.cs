using System.Collections.Generic;
using SharedEngine.Items;
using UnityEngine;

namespace SharedEngine.Crafting.TestScene
{
    /// <summary>A stand-in inventory for the test scene, so Crafting can be tried without the Inventory system.</summary>
    public class TestSceneContainer : MonoBehaviour, IItemContainer
    {
        [SerializeField]
        private List<ItemCount> itemCounts = new List<ItemCount>();

        /// <summary>The most kinds of item it holds. 0 means no limit.</summary>
        [SerializeField, Min(0)]
        private int maximumKinds;

        private List<ItemCount> startingItemCounts;

        private void Awake() => startingItemCounts = new List<ItemCount>(itemCounts);

        public void RestoreStartingItems() => itemCounts = new List<ItemCount>(startingItemCounts);

        public int CountOf(ItemData itemData) => CountIn(itemCounts, itemData);

        public bool CanExchange(IReadOnlyList<ItemCount> removedItems, IReadOnlyList<ItemCount> addedItems) =>
            Exchanged(removedItems, addedItems) != null;

        public bool Exchange(IReadOnlyList<ItemCount> removedItems, IReadOnlyList<ItemCount> addedItems)
        {
            List<ItemCount> exchangedItemCounts = Exchanged(removedItems, addedItems);
            if (exchangedItemCounts == null)
                return false;
            itemCounts = exchangedItemCounts;
            return true;
        }

        /// <summary>What it would hold after the exchange, or null when the exchange is not possible.</summary>
        private List<ItemCount> Exchanged(IReadOnlyList<ItemCount> removedItems, IReadOnlyList<ItemCount> addedItems)
        {
            var exchangedItemCounts = new List<ItemCount>(itemCounts);
            foreach (ItemCount removedItem in removedItems)
            {
                if (CountIn(exchangedItemCounts, removedItem.itemData) < removedItem.count)
                    return null;
                Change(exchangedItemCounts, removedItem.itemData, -removedItem.count);
            }
            foreach (ItemCount addedItem in addedItems)
                Change(exchangedItemCounts, addedItem.itemData, addedItem.count);
            return maximumKinds > 0 && exchangedItemCounts.Count > maximumKinds ? null : exchangedItemCounts;
        }

        private static int CountIn(List<ItemCount> itemCountList, ItemData itemData)
        {
            int count = 0;
            foreach (ItemCount itemCount in itemCountList)
                if (itemCount.itemData == itemData)
                    count += itemCount.count;
            return count;
        }

        /// <summary>Changes one kind's count, keeping its place in the list.</summary>
        private static void Change(List<ItemCount> itemCountList, ItemData itemData, int change)
        {
            int newCount = CountIn(itemCountList, itemData) + change;
            int index = itemCountList.FindIndex(itemCount => itemCount.itemData == itemData);
            itemCountList.RemoveAll(itemCount => itemCount.itemData == itemData);
            if (newCount > 0)
                itemCountList.Insert(index < 0 ? itemCountList.Count : index, new ItemCount(itemData, newCount));
        }
    }
}

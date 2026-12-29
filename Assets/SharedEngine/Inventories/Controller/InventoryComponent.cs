using System.Collections.Generic;
using SharedEngine.Items;
using UnityEngine;

namespace SharedEngine.Inventories
{
    /// <summary>Gives one object its own inventory. It is lost with its object unless the game saves it.</summary>
    public class InventoryComponent : MonoBehaviour
    {
        /// <summary>0 means no limit. Read when the inventory is first used.</summary>
        [Min(0)] public int maximumSlots;

        public List<ItemCount> startingItems = new List<ItemCount>();

        private Inventory inventory;

        /// <summary>Made on first use, so another object's Awake can use it too.</summary>
        public Inventory Inventory
        {
            get
            {
                if (inventory == null) CreateInventory();
                return inventory;
            }
        }

        public bool AddItem(ItemData itemData, int count) => Inventory.AddItem(itemData, count);

        public bool AddItem(Item item) => Inventory.AddItem(item);

        public bool RemoveItem(ItemData itemData, int count) => Inventory.RemoveItem(itemData, count);

        public bool RemoveItem(InventoryItem inventoryItem, int count) => Inventory.RemoveItem(inventoryItem, count);

        public int CountOf(ItemData itemData) => Inventory.CountOf(itemData);

        public bool HasItem(ItemData itemData, int count = 1) => Inventory.HasItem(itemData, count);

        public int CountThatFits(ItemData itemData) => Inventory.CountThatFits(itemData);

        private void Awake()
        {
            if (inventory == null) CreateInventory();
        }

        private void CreateInventory()
        {
            inventory = new Inventory(maximumSlots);
            foreach (ItemCount startingItem in startingItems)
            {
                if (startingItem.itemData == null || startingItem.count < 1)
                    Debug.LogError($"'{name}' has a starting item without item data or with a count below 1.", this);
                else if (!inventory.AddItem(startingItem.itemData, startingItem.count))
                    Debug.LogError(
                        $"'{name}' has no room for {startingItem.count} of '{startingItem.itemData.name}'.", this);
            }
        }
    }
}

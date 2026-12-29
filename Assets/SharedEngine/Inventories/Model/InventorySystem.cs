using SharedEngine.Items;
using UnityEngine;

namespace SharedEngine.Inventories
{
    /// <summary>The global inventory. It lasts through scene changes and starts empty each time the game starts.</summary>
    public static class InventorySystem
    {
        public static Inventory Inventory { get; private set; } = new Inventory();

        public static bool AddItem(ItemData itemData, int count) => Inventory.AddItem(itemData, count);

        public static bool AddItem(Item item) => Inventory.AddItem(item);

        public static bool RemoveItem(ItemData itemData, int count) => Inventory.RemoveItem(itemData, count);

        public static bool RemoveItem(InventoryItem inventoryItem, int count) =>
            Inventory.RemoveItem(inventoryItem, count);

        public static int CountOf(ItemData itemData) => Inventory.CountOf(itemData);

        public static bool HasItem(ItemData itemData, int count = 1) => Inventory.HasItem(itemData, count);

        public static int CountThatFits(ItemData itemData) => Inventory.CountThatFits(itemData);

        // Play mode can start without reloading scripts, which would otherwise keep the last game's items.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void StartEmpty() => Inventory = new Inventory();
    }
}

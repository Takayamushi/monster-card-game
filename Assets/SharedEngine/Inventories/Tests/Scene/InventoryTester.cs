using System.Linq;
using SharedEngine.Items;
using UnityEngine;

namespace SharedEngine.Inventories.Tests
{
    /// <summary>
    /// Tries the inventory by hand in the test scene. Press Play, select this object and pick an action from the
    /// component's menu. Each action writes its result and the contents to the Console.
    /// </summary>
    public class InventoryTester : MonoBehaviour
    {
        public InventoryComponent bag;
        public InventoryComponent chest;
        public ItemData wood;
        public ItemData rope;
        public ItemData sword;

        private void Start()
        {
            bag.Inventory.CountChanged += inventoryChange => LogChange("Bag", inventoryChange);
            chest.Inventory.CountChanged += inventoryChange => LogChange("Chest", inventoryChange);
            InventorySystem.Inventory.CountChanged += inventoryChange => LogChange("Global", inventoryChange);
            LogContents();
        }

        [ContextMenu("Add 5 wood to the bag")]
        private void AddWood() => Run("Add 5 wood to the bag", () => bag.AddItem(wood, 5));

        [ContextMenu("Add 1 rope to the bag")]
        private void AddRope() => Run("Add 1 rope to the bag", () => bag.AddItem(rope, 1));

        [ContextMenu("Add 1 sword to the bag")]
        private void AddSword() => Run("Add 1 sword to the bag", () => bag.AddItem(sword, 1));

        [ContextMenu("Remove 4 wood from the bag")]
        private void RemoveWood() => Run("Remove 4 wood from the bag", () => bag.RemoveItem(wood, 4));

        [ContextMenu("Move the bag's first slot to the chest")]
        private void MoveToChest() => Run("Move to the chest", () => MoveFirstSlot(bag, chest));

        [ContextMenu("Move the chest's first slot to the bag")]
        private void MoveToBag() => Run("Move to the bag", () => MoveFirstSlot(chest, bag));

        [ContextMenu("Exchange 2 wood and 1 rope for 1 sword in the bag")]
        private void ExchangeForSword() => Run("Exchange for a sword", () => bag.Inventory.Exchange(
            new[] { new ItemCount(wood, 2), new ItemCount(rope, 1) }, new[] { new ItemCount(sword, 1) }));

        [ContextMenu("Add 5 wood to the global inventory")]
        private void AddGlobalWood() => Run("Add 5 wood to the global inventory",
            () => InventorySystem.AddItem(wood, 5));

        [ContextMenu("Clear the bag")]
        private void ClearBag() => Run("Clear the bag", () =>
        {
            bag.Inventory.Clear();
            return true;
        });

        private static bool MoveFirstSlot(InventoryComponent source, InventoryComponent target)
        {
            if (source.Inventory.InventoryItems.Count == 0) return false;
            InventoryItem inventoryItem = source.Inventory.InventoryItems[0];
            return source.Inventory.MoveItem(inventoryItem, inventoryItem.Count, target.Inventory);
        }

        private void Run(string actionName, System.Func<bool> action)
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning("Press Play before using the inventory tester.", this);
                return;
            }

            bool succeeded = action();
            Debug.Log($"{actionName}: {(succeeded ? "done" : "refused, nothing changed")}", this);
            LogContents();
        }

        private void LogContents() => Debug.Log(string.Join("    |    ",
            Describe("Bag", bag.Inventory), Describe("Chest", chest.Inventory),
            Describe("Global", InventorySystem.Inventory)), this);

        private static string Describe(string inventoryName, Inventory inventory)
        {
            string slotLimit = inventory.MaximumSlots == 0 ? "no limit" : inventory.MaximumSlots.ToString();
            string slots = string.Join(", ", inventory.InventoryItems.Select(
                inventoryItem => $"{inventoryItem.Item.ItemData.displayName} x{inventoryItem.Count}"));
            return $"{inventoryName} ({inventory.InventoryItems.Count} slots of {slotLimit}): " +
                   (slots.Length == 0 ? "empty" : slots);
        }

        private void LogChange(string inventoryName, InventoryChange inventoryChange) => Debug.Log(
            $"Notice from {inventoryName}: {inventoryChange.ItemData.displayName} " +
            $"{inventoryChange.OldCount} -> {inventoryChange.NewCount}", this);
    }
}

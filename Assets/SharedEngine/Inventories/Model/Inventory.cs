using System;
using System.Collections.Generic;
using System.Linq;
using SharedEngine.Items;

namespace SharedEngine.Inventories
{
    /// <summary>
    /// Items in slots, in the order they arrived. Every change happens in full or not at all, and its notices come
    /// after the whole change.
    /// </summary>
    public sealed class Inventory : IItemContainer
    {
        private readonly List<InventoryItem> inventoryItems = new List<InventoryItem>();
        private int maximumSlots;

        public IReadOnlyList<InventoryItem> InventoryItems => inventoryItems;

        /// <summary>0 means no limit. Lowering it keeps the items already there.</summary>
        public int MaximumSlots
        {
            get => maximumSlots;
            set => maximumSlots = value >= 0 ? value : throw new ArgumentOutOfRangeException(nameof(value));
        }

        /// <summary>The count of one kind of item changed.</summary>
        public event Action<InventoryChange> CountChanged;

        public Inventory(int maximumSlots = 0)
        {
            MaximumSlots = maximumSlots;
        }

        public int CountOf(ItemData itemData)
        {
            CheckItemData(itemData);
            return inventoryItems.Where(inventoryItem => inventoryItem.Item.ItemData == itemData)
                .Sum(inventoryItem => inventoryItem.Count);
        }

        public bool HasItem(ItemData itemData, int count = 1)
        {
            CheckCount(count);
            return CountOf(itemData) >= count;
        }

        /// <summary>How many more of this kind of item would fit. int.MaxValue when slots have no limit.</summary>
        public int CountThatFits(ItemData itemData)
        {
            CheckItemData(itemData);
            if (MaximumSlots == 0) return int.MaxValue;

            Item newItem = itemData.CreateItem();
            long countInStacks = inventoryItems.Where(inventoryItem => CanStack(inventoryItem.Item, newItem))
                .Sum(inventoryItem => (long)RoomIn(inventoryItem));
            long freeSlots = Math.Max(0, MaximumSlots - inventoryItems.Count);
            long countInFreeSlots = freeSlots * CountPerSlot(newItem);
            return (int)Math.Min(int.MaxValue, countInStacks + countInFreeSlots);
        }

        /// <summary>Adds them all, or returns false and adds none.</summary>
        public bool AddItem(ItemData itemData, int count)
        {
            CheckItemData(itemData);
            CheckCount(count);
            return ChangeAndNotify(() => TryPut(itemData.CreateItem(), count, itemData.CreateItem));
        }

        /// <summary>Adds this one item, to a stack it can join or to a slot of its own.</summary>
        public bool AddItem(Item item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            return ChangeAndNotify(() => TryPut(item, 1, () => item));
        }

        /// <summary>Removes the oldest first. Returns false and removes none when there are too few.</summary>
        public bool RemoveItem(ItemData itemData, int count)
        {
            CheckItemData(itemData);
            CheckCount(count);
            return ChangeAndNotify(() => TryTake(itemData, count));
        }

        /// <summary>Removes from that exact slot. Returns false if it is not here or holds too few.</summary>
        public bool RemoveItem(InventoryItem inventoryItem, int count)
        {
            if (inventoryItem == null) throw new ArgumentNullException(nameof(inventoryItem));
            CheckCount(count);
            return ChangeAndNotify(() => TryTake(inventoryItem, count));
        }

        public bool CanExchange(IReadOnlyList<ItemCount> removedItems, IReadOnlyList<ItemCount> addedItems)
        {
            CheckItemCounts(removedItems, nameof(removedItems));
            CheckItemCounts(addedItems, nameof(addedItems));
            return TryChange(() => TryTakeThenPut(removedItems, addedItems), false, out _);
        }

        public bool Exchange(IReadOnlyList<ItemCount> removedItems, IReadOnlyList<ItemCount> addedItems)
        {
            CheckItemCounts(removedItems, nameof(removedItems));
            CheckItemCounts(addedItems, nameof(addedItems));
            return ChangeAndNotify(() => TryTakeThenPut(removedItems, addedItems));
        }

        /// <summary>
        /// Moves from one slot to another inventory, keeping the same item object. Returns false and changes
        /// neither if the slot is not here, holds too few or they do not fit. Moving to itself changes nothing.
        /// </summary>
        public bool MoveItem(InventoryItem inventoryItem, int count, Inventory targetInventory)
        {
            if (inventoryItem == null) throw new ArgumentNullException(nameof(inventoryItem));
            if (targetInventory == null) throw new ArgumentNullException(nameof(targetInventory));
            CheckCount(count);
            if (!inventoryItems.Contains(inventoryItem) || inventoryItem.Count < count) return false;
            if (targetInventory == this) return true;

            Item item = inventoryItem.Item;
            if (!targetInventory.TryChange(() => targetInventory.TryPut(item, count, () => item), true,
                    out List<InventoryChange> targetChanges))
                return false;
            TryChange(() => TryTake(inventoryItem, count), true, out List<InventoryChange> sourceChanges);

            // Both have changed before either tells, so a listener never sees the items in two places.
            Notify(sourceChanges);
            targetInventory.Notify(targetChanges);
            return true;
        }

        public void Clear() => ChangeAndNotify(() =>
        {
            inventoryItems.Clear();
            return true;
        });

        private bool ChangeAndNotify(Func<bool> changeItems)
        {
            if (!TryChange(changeItems, true, out List<InventoryChange> inventoryChanges)) return false;
            Notify(inventoryChanges);
            return true;
        }

        /// <summary>
        /// Runs a change and puts every slot back if it fails or is not to be kept. The same InventoryItem objects
        /// stay, so whoever holds one still has it.
        /// </summary>
        private bool TryChange(Func<bool> changeItems, bool keepChange, out List<InventoryChange> inventoryChanges)
        {
            InventoryItem[] previousItems = inventoryItems.ToArray();
            int[] previousCounts = Array.ConvertAll(previousItems, inventoryItem => inventoryItem.Count);

            bool succeeded = changeItems();
            inventoryChanges = succeeded && keepChange ? ChangesSince(previousItems, previousCounts) : null;
            if (succeeded && keepChange) return true;

            for (int index = 0; index < previousItems.Length; index++)
                previousItems[index].Count = previousCounts[index];
            inventoryItems.Clear();
            inventoryItems.AddRange(previousItems);
            return succeeded;
        }

        private List<InventoryChange> ChangesSince(InventoryItem[] previousItems, int[] previousCounts)
        {
            var oldCounts = new Dictionary<ItemData, int>();
            for (int index = 0; index < previousItems.Length; index++)
            {
                ItemData itemData = previousItems[index].Item.ItemData;
                oldCounts.TryGetValue(itemData, out int oldCount);
                oldCounts[itemData] = oldCount + previousCounts[index];
            }

            return previousItems.Concat(inventoryItems)
                .Select(inventoryItem => inventoryItem.Item.ItemData)
                .Distinct()
                .Select(itemData => new InventoryChange(itemData,
                    oldCounts.TryGetValue(itemData, out int oldCount) ? oldCount : 0, CountOf(itemData)))
                .Where(inventoryChange => inventoryChange.OldCount != inventoryChange.NewCount)
                .ToList();
        }

        private void Notify(List<InventoryChange> inventoryChanges)
        {
            foreach (InventoryChange inventoryChange in inventoryChanges) CountChanged?.Invoke(inventoryChange);
        }

        private bool TryTakeThenPut(IReadOnlyList<ItemCount> removedItems, IReadOnlyList<ItemCount> addedItems)
        {
            foreach (ItemCount removedItem in removedItems)
                if (!TryTake(removedItem.itemData, removedItem.count))
                    return false;
            foreach (ItemCount addedItem in addedItems)
                if (!TryPut(addedItem.itemData.CreateItem(), addedItem.count, addedItem.itemData.CreateItem))
                    return false;
            return true;
        }

        /// <summary>
        /// Fills the stacks with room, oldest first, then free slots. May stop half way, so only TryChange calls it.
        /// </summary>
        private bool TryPut(Item item, int count, Func<Item> createNextItem)
        {
            int remainingCount = count;
            foreach (InventoryItem inventoryItem in inventoryItems)
            {
                if (!CanStack(inventoryItem.Item, item)) continue;
                int addedCount = Math.Min(remainingCount, RoomIn(inventoryItem));
                inventoryItem.Count += addedCount;
                remainingCount -= addedCount;
                if (remainingCount == 0) return true;
            }

            while (remainingCount > 0)
            {
                if (MaximumSlots > 0 && inventoryItems.Count >= MaximumSlots) return false;
                int addedCount = Math.Min(remainingCount, CountPerSlot(item));
                inventoryItems.Add(new InventoryItem(item, addedCount));
                remainingCount -= addedCount;
                if (remainingCount > 0) item = createNextItem();
            }

            return true;
        }

        private bool TryTake(ItemData itemData, int count)
        {
            if (CountOf(itemData) < count) return false;

            int remainingCount = count;
            for (int index = 0; remainingCount > 0; index++)
            {
                InventoryItem inventoryItem = inventoryItems[index];
                if (inventoryItem.Item.ItemData != itemData) continue;
                int takenCount = Math.Min(remainingCount, inventoryItem.Count);
                remainingCount -= takenCount;
                if (TakeFrom(inventoryItem, takenCount)) index--;
            }

            return true;
        }

        private bool TryTake(InventoryItem inventoryItem, int count)
        {
            if (!inventoryItems.Contains(inventoryItem) || inventoryItem.Count < count) return false;
            TakeFrom(inventoryItem, count);
            return true;
        }

        /// <summary>Returns whether that emptied the slot and freed it.</summary>
        private bool TakeFrom(InventoryItem inventoryItem, int count)
        {
            inventoryItem.Count -= count;
            if (inventoryItem.Count > 0) return false;
            inventoryItems.Remove(inventoryItem);
            return true;
        }

        private static bool CanStack(Item storedItem, Item addedItem) =>
            storedItem.ItemData == addedItem.ItemData && storedItem.CanStackWith(addedItem);

        private static int MaximumCountOf(ItemData itemData) =>
            itemData.maximumStack > 0 ? itemData.maximumStack : int.MaxValue;

        private static int RoomIn(InventoryItem inventoryItem) =>
            Math.Max(0, MaximumCountOf(inventoryItem.Item.ItemData) - inventoryItem.Count);

        /// <summary>An item that does not stack even with itself takes a slot of its own.</summary>
        private static int CountPerSlot(Item item) => item.CanStackWith(item) ? MaximumCountOf(item.ItemData) : 1;

        private static void CheckItemData(ItemData itemData)
        {
            if (itemData == null) throw new ArgumentNullException(nameof(itemData));
        }

        private static void CheckCount(int count)
        {
            if (count < 1) throw new ArgumentOutOfRangeException(nameof(count), "A count is 1 or more.");
        }

        private static void CheckItemCounts(IReadOnlyList<ItemCount> itemCounts, string parameterName)
        {
            if (itemCounts == null) throw new ArgumentNullException(parameterName);
            foreach (ItemCount itemCount in itemCounts)
            {
                CheckItemData(itemCount.itemData);
                CheckCount(itemCount.count);
            }
        }
    }
}

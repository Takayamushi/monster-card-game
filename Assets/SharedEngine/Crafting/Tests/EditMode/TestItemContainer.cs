using System.Collections.Generic;
using SharedEngine.Items;

namespace SharedEngine.Crafting.Tests
{
    /// <summary>A made-up container that can hold a limited number of kinds of item.</summary>
    internal sealed class TestItemContainer : IItemContainer
    {
        private Dictionary<ItemData, int> counts = new Dictionary<ItemData, int>();

        /// <summary>0 means no limit.</summary>
        public int MaximumKinds { get; set; }

        public int KindCount => counts.Count;

        public void Add(ItemData itemData, int count) => counts[itemData] = CountOf(itemData) + count;

        public int CountOf(ItemData itemData) => counts.TryGetValue(itemData, out int count) ? count : 0;

        public bool CanExchange(IReadOnlyList<ItemCount> removedItems, IReadOnlyList<ItemCount> addedItems) =>
            Exchanged(removedItems, addedItems) != null;

        public bool Exchange(IReadOnlyList<ItemCount> removedItems, IReadOnlyList<ItemCount> addedItems)
        {
            Dictionary<ItemData, int> exchangedCounts = Exchanged(removedItems, addedItems);
            if (exchangedCounts == null)
                return false;
            counts = exchangedCounts;
            return true;
        }

        private Dictionary<ItemData, int> Exchanged(IReadOnlyList<ItemCount> removedItems,
            IReadOnlyList<ItemCount> addedItems)
        {
            var exchangedCounts = new Dictionary<ItemData, int>(counts);
            foreach (ItemCount removedItem in removedItems)
            {
                exchangedCounts.TryGetValue(removedItem.itemData, out int count);
                if (count < removedItem.count)
                    return null;
                if (count == removedItem.count)
                    exchangedCounts.Remove(removedItem.itemData);
                else
                    exchangedCounts[removedItem.itemData] = count - removedItem.count;
            }
            foreach (ItemCount addedItem in addedItems)
            {
                exchangedCounts.TryGetValue(addedItem.itemData, out int count);
                exchangedCounts[addedItem.itemData] = count + addedItem.count;
            }
            return MaximumKinds > 0 && exchangedCounts.Count > MaximumKinds ? null : exchangedCounts;
        }
    }
}

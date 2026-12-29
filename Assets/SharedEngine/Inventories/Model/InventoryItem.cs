using SharedEngine.Items;

namespace SharedEngine.Inventories
{
    /// <summary>One slot of an inventory: an item and how many of it. Only the inventory changes the count.</summary>
    public sealed class InventoryItem
    {
        public Item Item { get; }
        public int Count { get; internal set; }

        internal InventoryItem(Item item, int count)
        {
            Item = item;
            Count = count;
        }
    }
}

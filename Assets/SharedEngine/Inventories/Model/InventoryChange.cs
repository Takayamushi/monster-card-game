using SharedEngine.Items;

namespace SharedEngine.Inventories
{
    /// <summary>What a change notice says.</summary>
    public readonly struct InventoryChange
    {
        public ItemData ItemData { get; }
        public int OldCount { get; }
        public int NewCount { get; }

        public InventoryChange(ItemData itemData, int oldCount, int newCount)
        {
            ItemData = itemData;
            OldCount = oldCount;
            NewCount = newCount;
        }
    }
}

using System;

namespace SharedEngine.Items
{
    /// <summary>A kind of item and how many of it.</summary>
    [Serializable]
    public struct ItemCount
    {
        public ItemData itemData;
        public int count;

        public ItemCount(ItemData itemData, int count)
        {
            this.itemData = itemData;
            this.count = count;
        }
    }
}

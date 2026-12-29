using System;

namespace SharedEngine.Items
{
    /// <summary>
    /// The actual item. A game derives from it to add what can change, such as wear. An item that stacks
    /// must hold nothing that changes, because the whole stack is one item.
    /// </summary>
    public class Item
    {
        public ItemData ItemData { get; }

        public Item(ItemData itemData)
        {
            if (itemData == null)
                throw new ArgumentNullException(nameof(itemData));
            ItemData = itemData;
        }

        /// <summary>
        /// Whether both can share one entry with a count. Two plain items of the same data can.
        /// A derived item never does unless it overrides this.
        /// </summary>
        public virtual bool CanStackWith(Item otherItem) =>
            otherItem != null
            && GetType() == typeof(Item)
            && otherItem.GetType() == typeof(Item)
            && otherItem.ItemData == ItemData;
    }
}

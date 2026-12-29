using System.Collections.Generic;

namespace SharedEngine.Items
{
    /// <summary>Anything that holds items, such as an inventory.</summary>
    public interface IItemContainer
    {
        int CountOf(ItemData itemData);

        /// <summary>Whether the removed items are there and the added ones fit once they are gone.</summary>
        bool CanExchange(IReadOnlyList<ItemCount> removedItems, IReadOnlyList<ItemCount> addedItems);

        /// <summary>Makes the whole exchange, or returns false and changes nothing.</summary>
        bool Exchange(IReadOnlyList<ItemCount> removedItems, IReadOnlyList<ItemCount> addedItems);
    }
}

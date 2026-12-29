using SharedEngine.Items;

namespace SharedEngine.Inventories.Tests
{
    /// <summary>A made-up item that never stacks.</summary>
    internal sealed class SingleItem : Item
    {
        public SingleItem(ItemData itemData) : base(itemData)
        {
        }
    }
}

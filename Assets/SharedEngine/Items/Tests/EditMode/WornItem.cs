namespace SharedEngine.Items.Tests
{
    /// <summary>A made-up item with something that changes.</summary>
    internal class WornItem : Item
    {
        public int wear;

        public WornItem(ItemData itemData) : base(itemData)
        {
        }
    }
}

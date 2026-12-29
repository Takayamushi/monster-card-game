using SharedEngine.Items;

namespace SharedEngine.Inventories.Tests
{
    /// <summary>Made-up data whose items never stack.</summary>
    internal sealed class SingleItemData : ItemData
    {
        public override Item CreateItem() => new SingleItem(this);
    }
}

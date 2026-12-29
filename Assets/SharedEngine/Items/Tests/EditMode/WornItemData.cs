namespace SharedEngine.Items.Tests
{
    /// <summary>Made-up data whose items are worn items.</summary>
    internal class WornItemData : ItemData
    {
        public override Item CreateItem() => new WornItem(this);
    }
}

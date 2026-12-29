using UnityEngine;

namespace SharedEngine.Items.Tests
{
    /// <summary>Made-up items for the tests.</summary>
    internal static class ItemTestData
    {
        public static ItemData Data(string displayName)
        {
            var itemData = ScriptableObject.CreateInstance<ItemData>();
            itemData.displayName = displayName;
            return itemData;
        }
    }
}

using UnityEngine;

namespace SharedEngine.Items
{
    /// <summary>One kind of item, as an asset. A game can derive from it to add more.</summary>
    [CreateAssetMenu(menuName = "Shared Engine/Items/Item data")]
    public class ItemData : ScriptableObject
    {
        /// <summary>The name shown to the player.</summary>
        public string displayName;

        [TextArea]
        public string description;

        public Sprite icon;

        /// <summary>The most that one slot can hold. 0 means no limit.</summary>
        [Min(0)]
        public int maximumStack;

        /// <summary>Makes an item of this kind. A game overrides it to make its own type of item.</summary>
        public virtual Item CreateItem() => new Item(this);
    }
}

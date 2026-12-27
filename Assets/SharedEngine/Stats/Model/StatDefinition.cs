using UnityEngine;

namespace SharedEngine.Stats
{
    /// <summary>One kind of number, such as health. The asset's name is the stat's name.</summary>
    [CreateAssetMenu(menuName = "Shared Engine/Stats/Stat definition")]
    public class StatDefinition : ScriptableObject
    {
        public StatRounding rounding;

        public bool hasMinimumValue;
        public float minimumValue;

        public bool hasMaximumValue;
        public float maximumValue;

        /// <summary>A stat whose current value this one never passes, such as maximum health. Optional.</summary>
        public StatDefinition maximumStat;
    }
}

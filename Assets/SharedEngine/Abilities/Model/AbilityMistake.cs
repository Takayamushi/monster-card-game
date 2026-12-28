using UnityEngine;

namespace SharedEngine.Abilities
{
    /// <summary>One thing filled in wrongly, and where it is.</summary>
    public sealed class AbilityMistake
    {
        /// <summary>The asset that holds the wrong value.</summary>
        public Object Asset { get; }

        /// <summary>The wrong field, as a serialized property path inside the asset.</summary>
        public string PropertyPath { get; }

        public string Message { get; }

        public AbilityMistake(Object asset, string propertyPath, string message)
        {
            Asset = asset;
            PropertyPath = propertyPath;
            Message = message;
        }
    }
}

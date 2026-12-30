using UnityEngine;

namespace SharedEngine.SimpleDialogueSystem
{
    /// <summary>Someone who speaks in dialogues, as an asset.</summary>
    [CreateAssetMenu(menuName = "Shared Engine/Dialogue speaker")]
    public class DialogueSpeaker : ScriptableObject
    {
        /// <summary>The name shown to the player.</summary>
        public string displayName;

        /// <summary>Can be empty.</summary>
        public Sprite icon;
    }
}

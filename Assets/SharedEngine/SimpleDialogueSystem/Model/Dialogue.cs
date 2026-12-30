using System.Collections.Generic;
using UnityEngine;

namespace SharedEngine.SimpleDialogueSystem
{
    /// <summary>What is said, in the order it appears, as an asset. It never changes while the game runs.</summary>
    [CreateAssetMenu(menuName = "Shared Engine/Dialogue")]
    public class Dialogue : ScriptableObject
    {
        public List<DialogueEntry> dialogueEntries = new List<DialogueEntry>();
    }
}

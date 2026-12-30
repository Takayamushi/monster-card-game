using System;
using UnityEngine;

namespace SharedEngine.SimpleDialogueSystem
{
    /// <summary>One thing said in a dialogue.</summary>
    [Serializable]
    public class DialogueEntry
    {
        /// <summary>Who says it. Empty for a narrator.</summary>
        public DialogueSpeaker dialogueSpeaker;

        [TextArea]
        public string dialogueText;

        public DialogueEntry()
        {
        }

        public DialogueEntry(DialogueSpeaker dialogueSpeaker, string dialogueText)
        {
            this.dialogueSpeaker = dialogueSpeaker;
            this.dialogueText = dialogueText;
        }

        /// <summary>The speaker's name, or an empty text for a narrator.</summary>
        public string SpeakerName =>
            dialogueSpeaker != null ? dialogueSpeaker.displayName ?? string.Empty : string.Empty;

        /// <summary>The speaker's icon, or null.</summary>
        public Sprite SpeakerIcon => dialogueSpeaker != null ? dialogueSpeaker.icon : null;
    }
}

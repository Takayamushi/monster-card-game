using UnityEngine;

namespace SharedEngine.SimpleDialogueSystem.Tests
{
    /// <summary>Made-up speakers and dialogues, new for each test.</summary>
    internal static class DialogueTestData
    {
        public static DialogueSpeaker NewSpeaker(string displayName)
        {
            var dialogueSpeaker = ScriptableObject.CreateInstance<DialogueSpeaker>();
            dialogueSpeaker.displayName = displayName;
            return dialogueSpeaker;
        }

        /// <summary>A dialogue told by a narrator, one entry for each text.</summary>
        public static Dialogue NewDialogue(params string[] dialogueTexts)
        {
            var dialogue = ScriptableObject.CreateInstance<Dialogue>();
            dialogue.name = "Test dialogue";
            foreach (string dialogueText in dialogueTexts)
                dialogue.dialogueEntries.Add(new DialogueEntry(null, dialogueText));
            return dialogue;
        }
    }
}

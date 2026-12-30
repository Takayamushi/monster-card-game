using UnityEngine;

namespace SharedEngine.SimpleDialogueSystem.Tests
{
    /// <summary>
    /// Tries dialogue by hand in the test scene. Press Play, select this object and pick an action from the
    /// component's menu. Each entry and each ending is written to the Console.
    /// </summary>
    public class DialogueTester : MonoBehaviour
    {
        public Dialogue dialogue;

        private void OnEnable()
        {
            DialogueSystem.EntryShown += LogEntry;
            DialogueSystem.DialogueEnded += LogEnded;
            DialogueSystem.DialogueCancelled += LogCancelled;
        }

        private void OnDisable()
        {
            DialogueSystem.Cancel();
            DialogueSystem.EntryShown -= LogEntry;
            DialogueSystem.DialogueEnded -= LogEnded;
            DialogueSystem.DialogueCancelled -= LogCancelled;
        }

        private void Start() =>
            Debug.Log("Dialogue test: use the menu of Dialogue Tester on this object.", this);

        [ContextMenu("Show the sample dialogue")]
        private void ShowDialogue()
        {
            if (!IsPlaying())
                return;
            if (!DialogueSystem.Show(dialogue, () => Debug.Log("onEnded ran: rewards would be given here.", this)))
                Debug.Log("Refused: a dialogue is already showing.", this);
        }

        [ContextMenu("Show next entry")]
        private void ShowNextEntry()
        {
            if (!IsPlaying())
                return;
            if (!DialogueSystem.IsShowing)
                Debug.Log("No dialogue is showing.", this);
            DialogueSystem.ShowNextEntry();
        }

        [ContextMenu("Cancel")]
        private void Cancel()
        {
            if (!IsPlaying())
                return;
            if (!DialogueSystem.IsShowing)
                Debug.Log("No dialogue is showing.", this);
            DialogueSystem.Cancel();
        }

        private void LogEntry(DialogueEntry dialogueEntry)
        {
            string speakerName = dialogueEntry.SpeakerName.Length == 0 ? "Narrator" : dialogueEntry.SpeakerName;
            string lastEntryNote = DialogueSystem.IsLastEntry ? " (last entry)" : string.Empty;
            Debug.Log($"{speakerName}: {dialogueEntry.dialogueText}{lastEntryNote}", this);
        }

        private void LogEnded(Dialogue endedDialogue) =>
            Debug.Log($"DialogueEnded: '{endedDialogue.name}'.", this);

        private void LogCancelled(Dialogue cancelledDialogue) =>
            Debug.Log($"DialogueCancelled: '{cancelledDialogue.name}'.", this);

        private bool IsPlaying()
        {
            if (!Application.isPlaying)
                Debug.LogWarning("Press Play before using the dialogue tester.", this);
            return Application.isPlaying;
        }
    }
}

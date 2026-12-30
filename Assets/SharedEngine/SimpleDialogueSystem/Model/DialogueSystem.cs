using System;
using UnityEngine;

namespace SharedEngine.SimpleDialogueSystem
{
    /// <summary>
    /// Shows one dialogue at a time, entry by entry. It draws nothing: the game's screen listens to its events.
    /// It lasts through scene changes and pauses nothing.
    /// </summary>
    public static class DialogueSystem
    {
        private static int entryIndex;
        private static Action onDialogueEnded;

        public static bool IsShowing => CurrentDialogue != null;

        public static Dialogue CurrentDialogue { get; private set; }

        public static DialogueEntry CurrentEntry => IsShowing ? CurrentDialogue.dialogueEntries[entryIndex] : null;

        public static bool IsLastEntry => IsShowing && entryIndex == CurrentDialogue.dialogueEntries.Count - 1;

        /// <summary>Raised for each entry, the first one included.</summary>
        public static event Action<DialogueEntry> EntryShown;

        /// <summary>Raised once the last entry has been read.</summary>
        public static event Action<Dialogue> DialogueEnded;

        /// <summary>Raised when a dialogue is stopped before its end.</summary>
        public static event Action<Dialogue> DialogueCancelled;

        /// <summary>Shows the first entry. False, changing nothing, while another dialogue is showing.</summary>
        /// <param name="onEnded">Runs once the last entry has been read. It does not run if the dialogue is
        /// cancelled.</param>
        public static bool Show(Dialogue dialogue, Action onEnded = null)
        {
            CheckForMistakes(dialogue);
            if (IsShowing)
                return false;

            CurrentDialogue = dialogue;
            entryIndex = 0;
            onDialogueEnded = onEnded;
            EntryShown(CurrentEntry);
            return true;
        }

        /// <summary>Shows the next entry, or ends the dialogue after the last one.</summary>
        public static void ShowNextEntry()
        {
            if (!IsShowing)
                return;

            if (!IsLastEntry)
            {
                entryIndex++;
                EntryShown?.Invoke(CurrentEntry);
                return;
            }

            // Nothing is showing by the time anyone is told, so they can show the next dialogue.
            Action onEnded = onDialogueEnded;
            Dialogue endedDialogue = Close();
            DialogueEnded?.Invoke(endedDialogue);
            onEnded?.Invoke();
        }

        /// <summary>Stops the dialogue. onEnded does not run.</summary>
        public static void Cancel()
        {
            if (!IsShowing)
                return;

            Dialogue cancelledDialogue = Close();
            DialogueCancelled?.Invoke(cancelledDialogue);
        }

        private static Dialogue Close()
        {
            Dialogue closedDialogue = CurrentDialogue;
            CurrentDialogue = null;
            entryIndex = 0;
            onDialogueEnded = null;
            return closedDialogue;
        }

        /// <summary>Reports a dialogue that cannot be shown.</summary>
        private static void CheckForMistakes(Dialogue dialogue)
        {
            if (dialogue == null)
                throw new ArgumentNullException(nameof(dialogue));
            if (dialogue.dialogueEntries == null || dialogue.dialogueEntries.Count == 0)
                throw new InvalidOperationException($"The dialogue '{dialogue.name}' has no entries.");
            for (int i = 0; i < dialogue.dialogueEntries.Count; i++)
                if (string.IsNullOrWhiteSpace(dialogue.dialogueEntries[i]?.dialogueText))
                    throw new InvalidOperationException(
                        $"Entry {i + 1} of the dialogue '{dialogue.name}' has no text.");
            // Without a screen the player would wait on a dialogue nobody can see.
            if (EntryShown == null)
                throw new InvalidOperationException(
                    $"Nothing listens to EntryShown, so the dialogue '{dialogue.name}' would not be seen.");
        }

        // Play mode can start without reloading scripts, which would otherwise keep the last game's dialogue.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        internal static void StartFresh()
        {
            Close();
            EntryShown = null;
            DialogueEnded = null;
            DialogueCancelled = null;
        }
    }
}

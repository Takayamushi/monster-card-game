using Game.Dialogue.View;
using Game.Interface.Controller;
using SharedEngine.SimpleDialogueSystem;
using UnityEngine;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UIElements;

namespace Game.Dialogue.Controller
{
    /// <summary>
    /// The screen of the dialogue system: any scene that has one can show dialogues. It runs the appearing text and the
    /// skipping, and asks the system for the next entry. While <see cref="HoldsInput"/> is true, the game must not walk
    /// or open a menu.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public class DialogueController : MonoBehaviour
    {
        [SerializeField] private VisualTreeAsset screenTemplate;
        [SerializeField] private DialogueViewSettings dialogueViewSettings;

        private readonly InputDeviceTracker inputDeviceTracker = new InputDeviceTracker();

        private LetterReveal letterReveal;
        private HoldToSkip holdToSkip;
        private ButtonControl heldButton;

        /// <summary>
        /// Set when a dialogue opens or ends, so that the press that did it is not read a second time.
        /// </summary>
        private bool isWaitingForRelease;

        public DialogueView DialogueView { get; private set; }

        public DialogueViewSettings DialogueViewSettings
        {
            get => dialogueViewSettings;
            set => dialogueViewSettings = value;
        }

        /// <summary>A dialogue is open, or the press that closed one is still down.</summary>
        public bool HoldsInput => DialogueSystem.IsShowing || isWaitingForRelease;

        /// <summary>Set by the scene builder.</summary>
        public void Connect(VisualTreeAsset screen, DialogueViewSettings settings)
        {
            screenTemplate = screen;
            dialogueViewSettings = settings;
        }

        private void OnEnable()
        {
            DialogueView = new DialogueView(GetComponent<UIDocument>().rootVisualElement, screenTemplate);
            inputDeviceTracker.Poll();
            ShowHint();
            DialogueSystem.EntryShown += ShowEntry;
            DialogueSystem.DialogueEnded += Close;
            DialogueSystem.DialogueCancelled += Close;
        }

        private void OnDisable()
        {
            // Without its screen the dialogue could never be read to its end.
            DialogueSystem.Cancel();
            DialogueSystem.EntryShown -= ShowEntry;
            DialogueSystem.DialogueEnded -= Close;
            DialogueSystem.DialogueCancelled -= Close;
        }

        private void Update()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            if (root != null)
                DialogueView.AttachTo(root);

            // Names must not move under a finger or the mouse button.
            inputDeviceTracker.Poll();
            if (!InputDeviceTracker.IsPointerBusy)
                ShowHint();

            if (!DialogueSystem.IsShowing)
            {
                isWaitingForRelease &= DialogueKeys.IsAnyHeld;
                return;
            }

            var passedSeconds = Time.unscaledDeltaTime;
            letterReveal.Advance(passedSeconds);
            ReadInput(passedSeconds);
            if (!DialogueSystem.IsShowing)
                return;
            DialogueView.ShowLetters(letterReveal.ShownCount);
            DialogueView.ShowWheel(holdToSkip?.WheelFill(dialogueViewSettings.emptyWheelSeconds) ?? 0f);
        }

        private void ReadInput(float passedSeconds)
        {
            if (isWaitingForRelease)
            {
                isWaitingForRelease = DialogueKeys.IsAnyHeld;
                return;
            }

            if (heldButton == null)
            {
                var pressed = DialogueKeys.ReadPress();
                if (pressed != null)
                    Press(pressed);
            }
            else if (!heldButton.isPressed)
            {
                Release();
            }
            else
            {
                var wasSkipping = holdToSkip.IsSkipping;
                var isLineDone = holdToSkip.Advance(passedSeconds);
                if (holdToSkip.IsSkipping && !wasSkipping)
                    letterReveal.ShowAll();
                if (isLineDone)
                    DialogueSystem.ShowNextEntry();
            }
        }

        /// <summary>Shows the whole line, or goes on if it is already whole.</summary>
        private void Press(ButtonControl pressed)
        {
            heldButton = pressed;
            holdToSkip = new HoldToSkip(dialogueViewSettings.holdSeconds, dialogueViewSettings.secondsPerSkippedLine);
            holdToSkip.Press();
            if (letterReveal.IsComplete)
                DialogueSystem.ShowNextEntry();
            else
                letterReveal.ShowAll();
        }

        private void Release()
        {
            heldButton = null;
            holdToSkip?.Release();
        }

        private void ShowEntry(DialogueEntry dialogueEntry)
        {
            // The first entry of a dialogue: whatever opened it must be let go first.
            if (!DialogueView.IsShown)
            {
                Release();
                isWaitingForRelease = true;
            }

            var dialogueText = dialogueEntry.dialogueText;
            letterReveal = new LetterReveal(dialogueText.Length, dialogueViewSettings.secondsPerLetter);
            if (holdToSkip != null && holdToSkip.IsSkipping)
                letterReveal.ShowAll();
            DialogueView.ShowLine(dialogueEntry.SpeakerName, dialogueEntry.SpeakerIcon, dialogueText,
                DialogueSystem.IsLastEntry);
            DialogueView.ShowLetters(letterReveal.ShownCount);
            DialogueView.ShowWheel(holdToSkip?.WheelFill(dialogueViewSettings.emptyWheelSeconds) ?? 0f);
        }

        private void Close(SharedEngine.SimpleDialogueSystem.Dialogue dialogue)
        {
            Release();
            isWaitingForRelease = true;
            DialogueView.ShowWheel(0f);
            DialogueView.Hide();
        }

        private void ShowHint() =>
            DialogueView.ShowHint(DialogueKeys.PressName(inputDeviceTracker.InputDeviceType));
    }
}

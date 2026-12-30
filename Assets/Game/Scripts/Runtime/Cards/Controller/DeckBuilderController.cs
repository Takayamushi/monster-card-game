using System;
using System.Linq;
using Game.Cards.View;
using Game.Data;
using Game.Interface.Controller;
using Game.Interface.View;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Cards.Controller
{
    /// <summary>
    /// Runs the deck builder: keeps the screen in step with the deck being built, moves the keyboard and gamepad
    /// cursor, and tells whoever opened it what was saved.
    /// </summary>
    public class DeckBuilderController : MonoBehaviour
    {
        private const int FilterCount = 4;
        private const int LeaveChoiceCount = 3;

        [SerializeField, Tooltip("On its own object, which is off while the screen is closed")]
        private UIDocument uiDocument;

        [SerializeField] private VisualTreeAsset screenTemplate;
        [SerializeField] private VisualTreeAsset deckCardTemplate;
        [SerializeField] private VisualTreeAsset deckRowTemplate;

        private readonly InputDeviceTracker inputDeviceTracker = new InputDeviceTracker();

        /// <summary>The input whose button names are on screen.</summary>
        private InputDeviceType hintDevice;

        private CardTypeFilter cardTypeFilter;
        private CardDefinition selectedCard;
        /// <summary>The place of the cursor in the deck panel, or -1 while it is among the cards.</summary>
        private int deckTarget = -1;
        private LeaveChoice leaveChoice;

        /// <summary>A deck that keeps to the rules was saved.</summary>
        public event Action<DeckList> Saved;

        public event Action Closed;

        public bool IsOpen => DeckBuilderView != null;
        public DeckBuilderView DeckBuilderView { get; private set; }
        public DeckDraft DeckDraft { get; private set; }

        /// <summary>Set by the scene builder.</summary>
        public void Connect(UIDocument document, VisualTreeAsset screen, VisualTreeAsset card, VisualTreeAsset row)
        {
            uiDocument = document;
            screenTemplate = screen;
            deckCardTemplate = card;
            deckRowTemplate = row;
        }

        /// <summary>Shows the screen with a copy of this deck to change.</summary>
        public void Open(GameDatabase gameDatabase, DeckList deckList)
        {
            if (IsOpen)
                return;
            uiDocument.gameObject.SetActive(true);
            DeckDraft = new DeckDraft(deckList, gameDatabase.settings);
            var cards = gameDatabase.monsters.Cast<CardDefinition>()
                .Concat(gameDatabase.equipment)
                .Concat(gameDatabase.abilities);
            DeckBuilderView = new DeckBuilderView(uiDocument.rootVisualElement, screenTemplate, deckCardTemplate,
                deckRowTemplate, cards);
            DeckBuilderView.CardPressed += PressCard;
            DeckBuilderView.CardRemoveRequested += card =>
            {
                Select(card);
                RemoveCopy(card);
            };
            DeckBuilderView.FilterPressed += ShowFilter;
            DeckBuilderView.BackPressed += Back;
            DeckBuilderView.CardPreviewView.AddPressed += AddCopy;
            DeckBuilderView.CardPreviewView.RemovePressed += RemoveCopy;
            DeckBuilderView.DeckPanelView.TargetPressed += PressTarget;
            DeckBuilderView.LeaveDialogView.Chosen += Choose;
            DeckBuilderView.SaveDialogView.SavePressed += SaveAndClose;
            DeckBuilderView.SaveDialogView.KeepEditingPressed += DeckBuilderView.HideSaveDialog;

            cardTypeFilter = CardTypeFilter.All;
            selectedCard = null;
            deckTarget = -1;
            inputDeviceTracker.Poll();
            hintDevice = inputDeviceTracker.InputDeviceType;
            Show();
        }

        /// <summary>Notes that this input was used, and shows its button names.</summary>
        public void UseInputDevice(InputDeviceType inputDeviceType)
        {
            inputDeviceTracker.Use(inputDeviceType);
            hintDevice = inputDeviceType;
            if (IsOpen)
                ShowHints();
        }

        /// <summary>A first press on a card opens it, and a press on the open card adds a copy.</summary>
        public void PressCard(CardDefinition card)
        {
            var isSelectedAlready = card == selectedCard && deckTarget < 0;
            Select(card);
            if (isSelectedAlready)
                AddCopy(card);
        }

        /// <summary>Leaves the screen, asking first when there are unsaved changes.</summary>
        public void Back()
        {
            if (!DeckDraft.HasUnsavedChanges)
            {
                Close();
                return;
            }

            leaveChoice = DeckDraft.Problem == DeckProblem.None ? LeaveChoice.Save : LeaveChoice.KeepEditing;
            ShowLeaveDialog();
        }

        /// <summary>What Save does: asks first, when the rules allow the deck.</summary>
        public void AskToSave()
        {
            if (DeckDraft.Problem == DeckProblem.None)
                DeckBuilderView.ShowSaveDialog();
        }

        private void SaveAndClose()
        {
            var deckList = DeckDraft.Save();
            if (deckList == null)
                return;
            Saved?.Invoke(deckList);
            Close();
        }

        private void Update()
        {
            if (!IsOpen)
                return;
            inputDeviceTracker.Poll();
            if (hintDevice != inputDeviceTracker.InputDeviceType && !InputDeviceTracker.IsPointerBusy)
                UseInputDevice(inputDeviceTracker.InputDeviceType);
            Perform(DeckBuilderKeys.Read());
        }

        /// <summary>What a key or gamepad button does.</summary>
        public void Perform(DeckBuilderCommand command)
        {
            if (command == DeckBuilderCommand.None || !IsOpen)
                return;
            if (DeckBuilderView.LeaveDialogView.IsShown)
            {
                PerformInDialog(command);
                return;
            }

            if (DeckBuilderView.SaveDialogView.IsShown)
            {
                PerformInSaveDialog(command);
                return;
            }

            var target = deckTarget >= 0 ? DeckBuilderView.DeckPanelView.Targets[deckTarget] : default;
            var card = deckTarget >= 0 ? target.Card : selectedCard;
            switch (command)
            {
                case DeckBuilderCommand.Up:
                    Move(0, -1);
                    break;
                case DeckBuilderCommand.Down:
                    Move(0, 1);
                    break;
                case DeckBuilderCommand.Left:
                    Move(-1, 0);
                    break;
                case DeckBuilderCommand.Right:
                    Move(1, 0);
                    break;
                case DeckBuilderCommand.Press:
                    if (deckTarget >= 0)
                        DeckBuilderView.DeckPanelView.Press(deckTarget);
                    else if (card != null)
                        AddCopy(card);
                    break;
                case DeckBuilderCommand.RemoveCopy:
                    if (card != null)
                        RemoveCopy(card);
                    break;
                case DeckBuilderCommand.AddToHand:
                    if (card != null)
                        AddToHand(card);
                    break;
                case DeckBuilderCommand.PreviousFilter:
                    ShowFilter((CardTypeFilter)(((int)cardTypeFilter + FilterCount - 1) % FilterCount));
                    break;
                case DeckBuilderCommand.NextFilter:
                    ShowFilter((CardTypeFilter)(((int)cardTypeFilter + 1) % FilterCount));
                    break;
                case DeckBuilderCommand.SwitchArea:
                    SwitchArea();
                    break;
                case DeckBuilderCommand.Save:
                    AskToSave();
                    break;
                case DeckBuilderCommand.Back:
                    Back();
                    break;
            }
        }

        private void PerformInDialog(DeckBuilderCommand command)
        {
            switch (command)
            {
                case DeckBuilderCommand.Left:
                case DeckBuilderCommand.Right:
                    var step = command == DeckBuilderCommand.Left ? -1 : 1;
                    leaveChoice = (LeaveChoice)Mathf.Clamp((int)leaveChoice + step, 0, LeaveChoiceCount - 1);
                    ShowLeaveDialog();
                    break;
                case DeckBuilderCommand.Press:
                    DeckBuilderView.LeaveDialogView.Press(leaveChoice);
                    break;
                case DeckBuilderCommand.Back:
                    Choose(LeaveChoice.KeepEditing);
                    break;
            }
        }

        private void PerformInSaveDialog(DeckBuilderCommand command)
        {
            var saveDialogView = DeckBuilderView.SaveDialogView;
            switch (command)
            {
                case DeckBuilderCommand.Left:
                    saveDialogView.FocusSave();
                    break;
                case DeckBuilderCommand.Right:
                    saveDialogView.FocusKeepEditing();
                    break;
                case DeckBuilderCommand.Press:
                    saveDialogView.PressFocused();
                    break;
                case DeckBuilderCommand.Back:
                    DeckBuilderView.HideSaveDialog();
                    break;
            }
        }

        private void ShowLeaveDialog()
        {
            var missing = DeckDraft.StartingHandSize - DeckDraft.StartingHand.Count;
            var reason = DeckDraft.Problem == DeckProblem.None
                ? ""
                : DeckDraft.Cards.Count < DeckDraft.StartingHandSize
                    ? $"{DeckPanelView.Hint(DeckDraft)} to save."
                    : $"Choose {missing} more for your starting hand to save.";
            DeckBuilderView.ShowLeaveDialog(reason, leaveChoice);
        }

        private void Choose(LeaveChoice choice)
        {
            switch (choice)
            {
                case LeaveChoice.Save:
                    SaveAndClose();
                    break;
                case LeaveChoice.Discard:
                    Close();
                    break;
                default:
                    DeckBuilderView.HideLeaveDialog();
                    break;
            }
        }

        private void Close()
        {
            DeckBuilderView.Remove();
            DeckBuilderView = null;
            uiDocument.gameObject.SetActive(false);
            Closed?.Invoke();
        }

        private void Select(CardDefinition card)
        {
            selectedCard = card;
            deckTarget = -1;
            Show();
        }

        private void AddCopy(CardDefinition card)
        {
            if (DeckDraft.Add(card))
                Show();
        }

        private void RemoveCopy(CardDefinition card)
        {
            if (DeckDraft.Remove(card))
                Show();
        }

        private void AddToHand(CardDefinition card)
        {
            if (DeckDraft.AddToHand(card))
                Show();
        }

        private void PressTarget(DeckTarget target)
        {
            switch (target.DeckTargetType)
            {
                case DeckTargetType.HandSlot:
                    DeckDraft.RemoveFromHand(target.Card);
                    break;
                case DeckTargetType.AddToHand:
                    DeckDraft.AddToHand(target.Card);
                    break;
                case DeckTargetType.Clear:
                    DeckDraft.Clear();
                    break;
                default:
                    AskToSave();
                    return;
            }

            Show();
        }

        /// <summary>Another tab selects its first card. The open tab keeps the selection.</summary>
        private void ShowFilter(CardTypeFilter filter)
        {
            var isAnotherTab = filter != cardTypeFilter;
            cardTypeFilter = filter;
            deckTarget = -1;
            Show();
            if (!isAnotherTab)
                return;
            Select(DeckBuilderView.ShownCards.FirstOrDefault()?.Card);
            DeckBuilderView.ScrollToTop();
        }

        private void SwitchArea()
        {
            if (deckTarget >= 0)
            {
                Select(selectedCard ?? DeckBuilderView.ShownCards.FirstOrDefault()?.Card);
                return;
            }

            deckTarget = 0;
            Show();
        }

        private void Move(int columns, int rows)
        {
            if (deckTarget >= 0)
            {
                // The deck is one list from the top down; Clear and Save sit side by side at its end.
                deckTarget = Mathf.Max(0, deckTarget + (rows != 0 ? rows : columns));
                Show();
                return;
            }

            var cards = DeckBuilderView.ShownCards.Select(cardView => cardView.Card).ToList();
            if (cards.Count == 0)
                return;
            var index = cards.IndexOf(selectedCard);
            var next = index < 0 ? 0 : index + columns + rows * DeckBuilderView.ColumnCount;
            if (next < 0 || next >= cards.Count)
                next = index;
            Select(cards[next]);
            DeckBuilderView.ScrollTo(cards[next]);
        }

        /// <summary>Puts the deck and the cursor on screen. The preview follows the card the cursor is on.</summary>
        private void Show()
        {
            DeckBuilderView.Show(DeckDraft, cardTypeFilter, selectedCard, deckTarget);
            if (deckTarget >= 0)
            {
                var targets = DeckBuilderView.DeckPanelView.Targets;
                deckTarget = Mathf.Clamp(deckTarget, 0, targets.Count - 1);
                selectedCard = targets[deckTarget].Card != null ? targets[deckTarget].Card : selectedCard;
                DeckBuilderView.Show(DeckDraft, cardTypeFilter, selectedCard, deckTarget);
            }

            ShowHints();
        }

        /// <summary>
        /// Names the buttons for the input in use. In the deck, Press is for the chosen row, so Add has no name there.
        /// </summary>
        private void ShowHints()
        {
            var isCursorInDeck = deckTarget >= 0;
            var hasRemovableCard = !isCursorInDeck || DeckBuilderView.DeckPanelView.Targets[deckTarget].Card != null;
            DeckBuilderView.ShowHints(
                NameOf(DeckBuilderCommand.PreviousFilter),
                NameOf(DeckBuilderCommand.NextFilter),
                NameOf(DeckBuilderCommand.Back),
                isCursorInDeck ? null : NameOf(DeckBuilderCommand.Press),
                hasRemovableCard ? NameOf(DeckBuilderCommand.RemoveCopy) : null,
                NameOf(DeckBuilderCommand.SwitchArea),
                isCursorInDeck);
        }

        private string NameOf(DeckBuilderCommand command) => DeckBuilderKeys.Name(command, hintDevice);
    }
}

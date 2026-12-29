using System;
using System.Collections.Generic;
using System.Linq;
using Game.Data;
using UnityEngine.UIElements;

namespace Game.Cards.View
{
    /// <summary>The deck being built: its size, starting hand, cards, Clear and Save.</summary>
    public class DeckPanelView
    {
        private const string HiddenClass = "deck-panel__hidden";

        private readonly Label sizeLabel;
        private readonly VisualElement bar;
        private readonly Label chosenLabel;
        private readonly ScrollView slots;
        private readonly ScrollView list;
        private readonly Label emptyLabel;
        private readonly Label hintLabel;
        private readonly OutlineButton clearButton;
        private readonly OutlineButton saveButton;
        private readonly VisualTreeAsset deckRowTemplate;
        private readonly List<DeckTarget> targets = new List<DeckTarget>();
        private readonly List<OutlineButton> targetButtons = new List<OutlineButton>();
        private List<CardDefinition> shownHand;

        internal DeckPanelView(VisualElement root, VisualTreeAsset rowTemplate)
        {
            var panel = root.Q("deck-panel");
            deckRowTemplate = rowTemplate;
            sizeLabel = panel.Q<Label>("size");
            bar = panel.Q("bar-fill");
            chosenLabel = panel.Q<Label>("chosen");
            slots = panel.Q<ScrollView>("slots");
            slots.focusable = false;
            slots.verticalScroller.slider.focusable = false;
            list = panel.Q<ScrollView>("list");
            list.focusable = false;
            list.verticalScroller.slider.focusable = false;
            emptyLabel = panel.Q<Label>("empty");
            hintLabel = panel.Q<Label>("hint");
            clearButton = panel.Q<OutlineButton>("clear");
            saveButton = panel.Q<OutlineButton>("save");
            clearButton.Pressed += () => TargetPressed?.Invoke(new DeckTarget(DeckTargetType.Clear));
            saveButton.Pressed += () => TargetPressed?.Invoke(new DeckTarget(DeckTargetType.Save));
        }

        public event Action<DeckTarget> TargetPressed;

        /// <summary>What can be pressed, from the top down.</summary>
        public IReadOnlyList<DeckTarget> Targets => targets;

        public string SizeText => sizeLabel.text;
        public string HintText => hintLabel.text;
        public bool CanSave => saveButton.IsAvailable;
        public int SlotCount => slots.contentContainer.childCount;

        /// <summary>Whether there are more starting hand slots than are shown at once.</summary>
        public bool IsHandScrolling => slots.contentContainer.layout.height > slots.contentViewport.layout.height;

        /// <summary>Presses one of <see cref="Targets"/>, unless it is unavailable.</summary>
        public void Press(int targetIndex) => targetButtons[targetIndex].Press();

        /// <summary>What still has to be done before this deck can be saved. Empty when nothing has.</summary>
        public static string Hint(DeckDraft deckDraft)
        {
            var missingCards = deckDraft.StartingHandSize - deckDraft.Cards.Count;
            if (missingCards > 0)
                return $"Add at least {missingCards} more card{(missingCards > 1 ? "s" : "")}";
            var missingFromHand = deckDraft.StartingHandSize - deckDraft.StartingHand.Count;
            return missingFromHand > 0 ? $"Choose {missingFromHand} more to save" : "";
        }

        /// <summary>A negative index puts the ring on nothing.</summary>
        internal void Show(DeckDraft deckDraft, int focusedTarget)
        {
            targets.Clear();
            targetButtons.Clear();
            sizeLabel.text = $"{deckDraft.Cards.Count} / {deckDraft.SizeLimit}";
            bar.style.width = Length.Percent(100f * deckDraft.Cards.Count / deckDraft.SizeLimit);
            chosenLabel.text = $"{deckDraft.StartingHand.Count} of {deckDraft.StartingHandSize} chosen";
            ShowSlots(deckDraft);
            ShowList(deckDraft);

            var hint = Hint(deckDraft);
            hintLabel.text = hint;
            hintLabel.EnableInClassList(HiddenClass, hint.Length == 0);
            clearButton.IsAvailable = deckDraft.Cards.Count > 0;
            AddTarget(new DeckTarget(DeckTargetType.Clear), clearButton);
            saveButton.IsAvailable = deckDraft.Problem == DeckProblem.None;
            AddTarget(new DeckTarget(DeckTargetType.Save), saveButton);

            for (var index = 0; index < targetButtons.Count; index++)
                targetButtons[index].IsFocused = index == focusedTarget;
            if (focusedTarget >= 0 && focusedTarget < targetButtons.Count)
            {
                var button = targetButtons[focusedTarget];
                if (targets[focusedTarget].DeckTargetType == DeckTargetType.HandSlot)
                    ScrollIntoView(slots, button);
                else if (targets[focusedTarget].DeckTargetType == DeckTargetType.AddToHand)
                    ScrollIntoView(list, button.parent);
            }
        }

        /// <summary>Once the element has its place, which it gets after this frame's layout.</summary>
        private static void ScrollIntoView(ScrollView scrollView, VisualElement element) => element.schedule.Execute(() =>
        {
            if (element.panel != null)
                scrollView.ScrollTo(element);
        });

        private void ShowSlots(DeckDraft deckDraft)
        {
            slots.Clear();
            var chosen = deckDraft.StartingHand.ByManaCost().ToList();
            var addedSlot = AddedSlot(chosen);
            shownHand = chosen;
            for (var index = 0; index < deckDraft.StartingHandSize; index++)
            {
                var slot = new OutlineButton();
                slot.AddToClassList("deck-panel__slot");
                slot.EnableInClassList("deck-panel__slot--first", index == 0);
                slots.Add(slot);
                if (index == addedSlot)
                    ScrollIntoView(slots, slot);
                if (index >= chosen.Count)
                {
                    slot.Text = "Empty";
                    slot.IsAvailable = false;
                    continue;
                }

                var card = chosen[index];
                slot.AddToClassList("deck-panel__slot--filled");
                slot.Text = $"{card.ManaCost} \u00B7 {card.displayName}";
                var cross = new Label("\u00D7") { pickingMode = PickingMode.Ignore };
                cross.AddToClassList("deck-panel__slot-cross");
                slot.Add(cross);
                var target = new DeckTarget(DeckTargetType.HandSlot, card);
                slot.Pressed += () => TargetPressed?.Invoke(target);
                AddTarget(target, slot);
            }
        }

        /// <summary>The slot of the card that joined the hand since it was last shown, or -1.</summary>
        private int AddedSlot(IReadOnlyList<CardDefinition> chosen)
        {
            if (shownHand == null || chosen.Count <= shownHand.Count)
                return -1;
            for (var index = 0; index < shownHand.Count; index++)
            {
                if (chosen[index] != shownHand[index])
                    return index;
            }

            return shownHand.Count;
        }

        private void ShowList(DeckDraft deckDraft)
        {
            list.Clear();
            emptyLabel.EnableInClassList(HiddenClass, deckDraft.Cards.Count > 0);
            list.EnableInClassList(HiddenClass, deckDraft.Cards.Count == 0);
            foreach (var card in deckDraft.Cards.Distinct().ByManaCost())
            {
                var row = deckRowTemplate.Instantiate();
                row.AddToClassList("deck-row");
                CardTypeLook.Colour(row, card);
                var copies = deckDraft.CopiesOf(card);
                row.Q<Label>("cost").text = card.ManaCost.ToString();
                row.Q<CardIcon>("type-icon").Shape = CardTypeLook.ShapeOf(card);
                row.Q<Label>("card-name").text = copies > 1 ? $"{card.displayName} \u00D7{copies}" : card.displayName;

                var button = row.Q<OutlineButton>("hand");
                var inHand = deckDraft.HandCopiesOf(card);
                button.Text = inHand > 0 && inHand >= copies ? "In hand" : "+ Hand";
                button.IsAvailable = deckDraft.CanAddToHand(card);
                var target = new DeckTarget(DeckTargetType.AddToHand, card);
                button.Pressed += () => TargetPressed?.Invoke(target);
                list.Add(row);
                // Unavailable rows can still be reached, so that X removes from them and the cursor does not jump.
                AddTarget(target, button);
            }
        }

        private void AddTarget(DeckTarget deckTarget, OutlineButton button)
        {
            targets.Add(deckTarget);
            targetButtons.Add(button);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using Game.Data;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Cards.View
{
    /// <summary>The deck builder screen: the tabs, every card, the preview, the deck and the save and leave prompts.</summary>
    public class DeckBuilderView
    {
        private const string SelectedTabClass = "deck-builder__tab--selected";

        private readonly VisualElement layer;
        private readonly ScrollView grid;
        private readonly Label sortingLabel;
        private readonly OutlineButton[] tabs;
        private readonly List<DeckCardView> cardViews = new List<DeckCardView>();
        private readonly VisualTreeAsset deckCardTemplate;

        public DeckBuilderView(VisualElement root, VisualTreeAsset screenTemplate, VisualTreeAsset cardTemplate,
            VisualTreeAsset rowTemplate, IEnumerable<CardDefinition> cards)
        {
            deckCardTemplate = cardTemplate;
            layer = screenTemplate.Instantiate();
            layer.AddToClassList("deck-builder-layer");
            root.Add(layer);

            grid = layer.Q<ScrollView>("grid");
            grid.focusable = false;
            grid.verticalScroller.slider.focusable = false;
            sortingLabel = layer.Q<Label>("sorting");
            foreach (var card in cards.ByManaCost())
            {
                var cardView = new DeckCardView(grid.contentContainer, deckCardTemplate, card);
                cardView.Pressed += pressed => CardPressed?.Invoke(pressed);
                cardView.RemoveRequested += pressed => CardRemoveRequested?.Invoke(pressed);
                cardViews.Add(cardView);
            }

            tabs = new[] { "tab-all", "tab-monsters", "tab-equipment", "tab-abilities" }
                .Select(tabName => layer.Q<OutlineButton>(tabName))
                .ToArray();
            for (var index = 0; index < tabs.Length; index++)
            {
                var cardTypeFilter = (CardTypeFilter)index;
                tabs[index].Pressed += () => FilterPressed?.Invoke(cardTypeFilter);
            }

            layer.Q<OutlineButton>("back").Pressed += () => BackPressed?.Invoke();
            CardPreviewView = new CardPreviewView(layer);
            DeckPanelView = new DeckPanelView(layer, rowTemplate);
            LeaveDialogView = new LeaveDialogView(layer);
            SaveDialogView = new SaveDialogView(layer);
        }

        public event Action<CardDefinition> CardPressed;
        public event Action<CardDefinition> CardRemoveRequested;
        public event Action<CardTypeFilter> FilterPressed;
        public event Action BackPressed;

        public CardPreviewView CardPreviewView { get; }
        public DeckPanelView DeckPanelView { get; }
        public LeaveDialogView LeaveDialogView { get; }
        public SaveDialogView SaveDialogView { get; }

        /// <summary>The cards listed under the chosen tab, in order.</summary>
        public IReadOnlyList<DeckCardView> ShownCards { get; private set; }

        /// <summary>How many cards are in the first row of the list, which depends on the width of the screen.</summary>
        public int ColumnCount
        {
            get
            {
                if (ShownCards == null || ShownCards.Count == 0)
                    return 1;
                var firstRow = ShownCards[0].Element.layout.y;
                return Math.Max(1, ShownCards.Count(cardView => Math.Abs(cardView.Element.layout.y - firstRow) < 1f));
            }
        }

        public void Show(DeckDraft deckDraft, CardTypeFilter cardTypeFilter, CardDefinition selectedCard,
            int focusedDeckTarget)
        {
            for (var index = 0; index < tabs.Length; index++)
                tabs[index].EnableInClassList(SelectedTabClass, index == (int)cardTypeFilter);

            ShownCards = cardViews.Where(cardView => IsListed(cardView.Card, cardTypeFilter)).ToList();
            sortingLabel.text =
                $"{ShownCards.Count} card{(ShownCards.Count == 1 ? "" : "s")}, sorted by mana cost";
            foreach (var cardView in cardViews)
            {
                cardView.Element.style.display = ShownCards.Contains(cardView) ? DisplayStyle.Flex : DisplayStyle.None;
                cardView.Show(deckDraft, cardView.Card == selectedCard);
            }

            CardPreviewView.Show(deckDraft, selectedCard);
            DeckPanelView.Show(deckDraft, focusedDeckTarget);
        }

        public void ScrollTo(CardDefinition card)
        {
            var cardView = cardViews.FirstOrDefault(view => view.Card == card);
            if (cardView != null && ShownCards.Contains(cardView))
                grid.ScrollTo(cardView.Element);
        }

        public void ScrollToTop() => grid.scrollOffset = Vector2.zero;

        public void ShowLeaveDialog(string reason, LeaveChoice focused) => LeaveDialogView.Show(reason, focused);

        public void HideLeaveDialog() => LeaveDialogView.Hide();

        public void ShowSaveDialog() => SaveDialogView.Show();

        public void HideSaveDialog() => SaveDialogView.Hide();

        public void Remove() => layer.RemoveFromHierarchy();

        private static bool IsListed(CardDefinition card, CardTypeFilter cardTypeFilter) => cardTypeFilter switch
        {
            CardTypeFilter.Monsters => card is MonsterCard,
            CardTypeFilter.Equipment => card is EquipmentCard,
            CardTypeFilter.Abilities => card is AbilityCard,
            _ => true
        };
    }
}

using System;
using Game.Data;
using UnityEngine.UIElements;

namespace Game.Cards.View
{
    /// <summary>The selected card in full, with the buttons that add and remove it.</summary>
    public class CardPreviewView
    {
        private const string EmptyClass = "card-preview--empty";

        private readonly VisualElement element;
        private readonly Label costLabel;
        private readonly Label nameLabel;
        private readonly CardIcon artIcon;
        private readonly CardIcon kindIcon;
        private readonly Label kindLabel;
        private readonly VisualElement rules;
        private readonly VisualElement stats;
        private readonly Label noteLabel;
        private readonly OutlineButton addButton;
        private readonly OutlineButton removeButton;
        private readonly OutlineButton handButton;
        private CardDefinition shownCard;

        internal CardPreviewView(VisualElement root)
        {
            element = root.Q("card-preview");
            costLabel = element.Q<Label>("cost");
            nameLabel = element.Q<Label>("card-name");
            artIcon = element.Q<CardIcon>("art-icon");
            kindIcon = element.Q<CardIcon>("kind-icon");
            kindLabel = element.Q<Label>("kind");
            rules = element.Q("rules");
            stats = element.Q("stats");
            noteLabel = element.Q<Label>("note");
            addButton = element.Q<OutlineButton>("add");
            removeButton = element.Q<OutlineButton>("remove");
            handButton = element.Q<OutlineButton>("hand");
            addButton.Pressed += () => AddPressed?.Invoke(shownCard);
            removeButton.Pressed += () => RemovePressed?.Invoke(shownCard);
            handButton.Pressed += () => HandPressed?.Invoke(shownCard);
        }

        public event Action<CardDefinition> AddPressed;
        public event Action<CardDefinition> RemovePressed;
        public event Action<CardDefinition> HandPressed;

        public CardDefinition ShownCard => shownCard;

        /// <summary>A null card shows the line that asks for one.</summary>
        internal void Show(DeckDraft deckDraft, CardDefinition card)
        {
            element.EnableInClassList(EmptyClass, card == null);
            if (card != null && card != shownCard)
                Fill(card);
            shownCard = card;
            if (card == null)
                return;

            addButton.IsAvailable = deckDraft.CanAdd(card);
            removeButton.IsAvailable = deckDraft.CanRemove(card);
            handButton.IsAvailable = deckDraft.CanAddToHand(card);
            noteLabel.text = deckDraft.IsAtCopyLimit(card)
                ? $"{deckDraft.CopiesOf(card)} of {deckDraft.CopyLimit(card)} already in your deck"
                : deckDraft.IsFull
                    ? "Your deck is full"
                    : "";
            noteLabel.EnableInClassList("card-preview__hidden", noteLabel.text.Length == 0);
        }

        private void Fill(CardDefinition card)
        {
            CardTypeLook.Colour(element, card);
            costLabel.text = card.ManaCost.ToString();
            nameLabel.text = card.displayName;
            artIcon.Shape = CardTypeLook.ShapeOf(card);
            kindIcon.Shape = CardTypeLook.ShapeOf(card);
            kindLabel.text = CardText.KindLine(card);

            rules.Clear();
            foreach (var (ruleName, ruleText) in CardText.Rules(card))
            {
                var rule = new VisualElement();
                rule.AddToClassList("card-preview__rule");
                if (ruleName != null)
                    rule.Add(Text(ruleName + ".", "card-preview__rule-name"));
                rule.Add(Text(ruleText, "card-preview__rule-text"));
                rules.Add(rule);
            }

            stats.Clear();
            if (!(card is MonsterCard monsterCard))
                return;
            foreach (var (statName, statValue) in CardText.Stats(monsterCard))
            {
                var cell = new VisualElement();
                cell.AddToClassList("card-preview__stat");
                cell.Add(Text(statValue, "card-preview__stat-value"));
                cell.Add(Text(statName, "card-preview__stat-name"));
                stats.Add(cell);
            }
        }

        private static Label Text(string text, string className)
        {
            var label = new Label(text);
            label.AddToClassList(className);
            return label;
        }
    }
}

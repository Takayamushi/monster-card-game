using System;
using Game.Data;
using UnityEngine.UIElements;

namespace Game.Cards.View
{
    /// <summary>One card in the list of all cards, with how many of it the deck holds.</summary>
    public class DeckCardView
    {
        private const string SelectedClass = "deck-card--selected";
        private const string AtLimitClass = "deck-card--at-limit";

        private readonly VisualElement element;
        private readonly Label countLabel;

        internal DeckCardView(VisualElement parent, VisualTreeAsset deckCardTemplate, CardDefinition card)
        {
            Card = card;
            element = deckCardTemplate.Instantiate();
            element.AddToClassList("deck-card");
            CardTypeLook.Colour(element, card);
            element.Q<Label>("cost").text = card.ManaCost.ToString();
            element.Q<Label>("card-name").text = card.displayName;
            element.Q<CardIcon>("art-icon").Shape = CardTypeLook.ShapeOf(card);
            element.Q<CardIcon>("type-icon").Shape = CardTypeLook.ShapeOf(card);
            element.Q<Label>("type-name").text = CardTypeLook.NameOf(card);
            countLabel = element.Q<Label>("count");

            var monsterCard = card as MonsterCard;
            element.Q("monster-values").EnableInClassList("deck-card__no-values", monsterCard == null);
            if (monsterCard != null)
            {
                element.Q<Label>("health").text = monsterCard.Health.ToString();
                element.Q<Label>("attack").text = monsterCard.AttackDamage.ToString();
            }

            var face = element.Q("face");
            face.RegisterCallback<ClickEvent>(click => Pressed?.Invoke(Card));
            face.RegisterCallback<PointerDownEvent>(pointer =>
            {
                if (pointer.button == 1)
                    RemoveRequested?.Invoke(Card);
            });
            parent.Add(element);
        }

        /// <summary>A click or tap.</summary>
        public event Action<CardDefinition> Pressed;

        /// <summary>A right click.</summary>
        public event Action<CardDefinition> RemoveRequested;

        public CardDefinition Card { get; }
        public VisualElement Element => element;
        public string CountText => countLabel.text;

        internal void Show(DeckDraft deckDraft, bool isSelected)
        {
            var isAtLimit = deckDraft.IsAtCopyLimit(Card);
            element.EnableInClassList(AtLimitClass, isAtLimit);
            element.EnableInClassList(SelectedClass, isSelected);
            countLabel.text = $"{(isAtLimit ? "\u2713 " : "")}{deckDraft.CopiesOf(Card)} of "
                              + $"{deckDraft.CopyLimit(Card)} in deck";
        }
    }
}

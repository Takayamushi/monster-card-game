using Game.Cards.View;
using System;
using Game.Data;
using UnityEngine.UIElements;

namespace Game.Combat.View
{
    /// <summary>One card in the hand.</summary>
    public class HandCardView
    {
        private const string PlayableClass = "hand-card--playable";
        private const string UnplayableClass = "hand-card--unplayable";
        private const string LacksManaClass = "hand-card--lacks-mana";
        private const string SelectedClass = "hand-card--selected";
        private const string EnteringClass = "hand-card--entering";

        private readonly VisualElement element;

        internal HandCardView(VisualElement parent, VisualTreeAsset handCardTemplate, HandCardState handCardState,
            bool isEntering)
        {
            CardNumber = handCardState.Card.CardNumber;
            var card = handCardState.Card.Card;
            element = handCardTemplate.Instantiate();
            element.AddToClassList("hand-card");
            CardTypeLook.Colour(element, card);
            element.Q<Label>("cost").text = handCardState.Card.ManaCost.ToString();
            element.Q<Label>("card-name").text = card.displayName;
            element.Q<CardIcon>("type-icon").Shape = CardTypeLook.ShapeOf(card);
            element.Q<CardIcon>("art-icon").Shape = CardTypeLook.ShapeOf(card);

            var monsterCard = card as MonsterCard;
            element.Q("monster-values").EnableInClassList("hand-card__hidden", monsterCard == null);
            var typeLabel = element.Q<Label>("type-name");
            typeLabel.EnableInClassList("hand-card__hidden", monsterCard != null);
            typeLabel.text = CardTypeLook.NameOf(card);
            if (monsterCard != null)
            {
                element.Q<Label>("health").text = monsterCard.Health.ToString();
                element.Q<Label>("attack").text = monsterCard.AttackDamage.ToString();
            }

            // The face rises when selected. The area the pointer is over stays where it is.
            var hit = element.Q("hit");
            hit.RegisterCallback<PointerEnterEvent>(pointer =>
            {
                if (pointer.pointerType == UnityEngine.UIElements.PointerType.mouse)
                    Entered?.Invoke(CardNumber);
            });
            hit.RegisterCallback<PointerLeaveEvent>(pointer =>
            {
                if (pointer.pointerType == UnityEngine.UIElements.PointerType.mouse)
                    Left?.Invoke(CardNumber);
            });
            hit.RegisterCallback<ClickEvent>(click => Pressed?.Invoke(CardNumber));

            parent.Add(element);
            if (isEntering)
            {
                element.AddToClassList(EnteringClass);
                element.schedule.Execute(() => element.RemoveFromClassList(EnteringClass)).StartingIn(20);
            }
        }

        public event Action<int> Entered;
        public event Action<int> Left;
        public event Action<int> Pressed;

        public int CardNumber { get; }
        public bool IsPlayable => element.ClassListContains(PlayableClass);
        public bool IsSelected => element.ClassListContains(SelectedClass);
        public bool IsShown => element.resolvedStyle.display != DisplayStyle.None;

        internal void Show(HandCardState handCardState, bool isSelected)
        {
            element.EnableInClassList(PlayableClass, handCardState.IsPlayable);
            element.EnableInClassList(UnplayableClass, !handCardState.IsPlayable);
            element.EnableInClassList(LacksManaClass, handCardState.LacksMana);
            element.EnableInClassList(SelectedClass, isSelected);
        }

        /// <summary>Puts the card this far from the left of the hand, or hides it when the hand is scrolled.</summary>
        internal void Place(float left, bool isShown)
        {
            element.style.left = left;
            element.style.display = isShown ? DisplayStyle.Flex : DisplayStyle.None;
        }

        internal void BringToFront() => element.BringToFront();

        internal void Remove() => element.RemoveFromHierarchy();
    }
}

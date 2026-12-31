using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Combat.View
{
    /// <summary>The player's cards along the bottom of the screen.</summary>
    public class HandView
    {
        private const float SwipeDistance = 60f;
        private const string HiddenClass = "hand__hidden";
        private const float GlyphRoom = 60f;
        private const float GlyphWidth = 44f;
        private const float GlyphBesideTop = 86f;

        /// <summary>Keeps the buttons of a scrolling hand clear of the card details, which a side gap moves in.</summary>
        private const float GlyphInset = 64f;

        private readonly VisualElement hand;
        private readonly VisualElement cards;
        private readonly Label emptyLabel;
        private readonly VisualElement leftArrow;
        private readonly VisualElement rightArrow;
        private readonly Label previousGlyph;
        private readonly Label nextGlyph;
        private readonly VisualTreeAsset handCardTemplate;
        private readonly List<HandCardView> handCardViews = new List<HandCardView>();

        private int firstShown;
        private int selectedCardNumber;
        private Vector2 pointerDownPosition;
        private bool hasShownCards;
        private bool hasSideGap;

        internal HandView(VisualElement root, VisualTreeAsset handCardTemplate)
        {
            this.handCardTemplate = handCardTemplate;
            hand = root.Q("hand");
            cards = hand.Q("hand-cards");
            emptyLabel = hand.Q<Label>("hand-empty");
            leftArrow = hand.Q("hand-left");
            rightArrow = hand.Q("hand-right");

            previousGlyph = hand.Q<Label>("hand-glyph-previous");
            nextGlyph = hand.Q<Label>("hand-glyph-next");

            leftArrow.RegisterCallback<ClickEvent>(click => Scroll(-1));
            rightArrow.RegisterCallback<ClickEvent>(click => Scroll(1));
            hand.RegisterCallback<WheelEvent>(wheel => Scroll(wheel.delta.y > 0f ? 1 : -1));
            hand.RegisterCallback<PointerDownEvent>(pointer => pointerDownPosition = pointer.position,
                TrickleDown.TrickleDown);
            hand.RegisterCallback<PointerUpEvent>(Swipe, TrickleDown.TrickleDown);
            hand.RegisterCallback<GeometryChangedEvent>(geometry => Arrange());
        }

        public event Action<int> CardEntered;
        public event Action<int> CardLeft;
        public event Action<int> CardPressed;

        /// <summary>A card began to be dragged out of the hand.</summary>
        public event Action<int> CardDragStarted;

        /// <summary>The card, and the point of the panel it is dragged to.</summary>
        public event Action<int, Vector2> CardDragged;

        /// <summary>The card, and the point of the panel it was let go on.</summary>
        public event Action<int, Vector2> CardDropped;

        public event Action<int> CardDragCancelled;

        /// <summary>Shows the buttons that step through the hand. Null or empty for none.</summary>
        public void ShowGlyphs(string previousButtonName, string nextButtonName)
        {
            ShowGlyph(previousGlyph, previousButtonName);
            ShowGlyph(nextGlyph, nextButtonName);
            Arrange();
        }

        /// <summary>The room the hand is moved in from its usual place for the safe area.</summary>
        internal void SetSideGap(float sideGap)
        {
            hasSideGap = sideGap > 0f;
            Arrange();
        }

        /// <summary>The middle of a card's top edge, on the panel. Zero when the card is not in the hand.</summary>
        public Vector2 TopOfCard(int cardNumber)
        {
            var handCardView = handCardViews.Find(view => view.CardNumber == cardNumber);
            return handCardView?.TopMiddle ?? Vector2.zero;
        }

        public IReadOnlyList<HandCardView> HandCardViews => handCardViews;

        /// <summary>Shows these cards in this order, with one of them raised, or none for 0.</summary>
        public void Show(IReadOnlyList<HandCardState> handCardStates, int shownCardNumber)
        {
            foreach (var handCardView in handCardViews.ToList())
            {
                if (handCardStates.Any(state => state.Card.CardNumber == handCardView.CardNumber))
                    continue;
                handCardView.Remove();
                handCardViews.Remove(handCardView);
            }

            // New cards join on the right and the others keep their order.
            foreach (var handCardState in handCardStates)
            {
                if (handCardViews.Any(view => view.CardNumber == handCardState.Card.CardNumber))
                    continue;
                var handCardView = new HandCardView(cards, handCardTemplate, handCardState, hasShownCards);
                handCardView.Entered += cardNumber => CardEntered?.Invoke(cardNumber);
                handCardView.Left += cardNumber => CardLeft?.Invoke(cardNumber);
                handCardView.Pressed += cardNumber => CardPressed?.Invoke(cardNumber);
                handCardView.DragStarted += cardNumber => CardDragStarted?.Invoke(cardNumber);
                handCardView.Dragged += (cardNumber, position) => CardDragged?.Invoke(cardNumber, position);
                handCardView.Dropped += (cardNumber, position) => CardDropped?.Invoke(cardNumber, position);
                handCardView.DragCancelled += cardNumber => CardDragCancelled?.Invoke(cardNumber);
                handCardViews.Add(handCardView);
            }

            hasShownCards = true;
            foreach (var handCardState in handCardStates)
                handCardViews.Find(view => view.CardNumber == handCardState.Card.CardNumber)
                    .Show(handCardState, handCardState.Card.CardNumber == shownCardNumber);

            emptyLabel.EnableInClassList(HiddenClass, handCardViews.Count > 0);
            if (shownCardNumber != selectedCardNumber)
            {
                selectedCardNumber = shownCardNumber;
                ScrollTo(shownCardNumber);
            }

            Arrange();
        }

        /// <summary>Forgets the cards, for another fight.</summary>
        public void Clear()
        {
            foreach (var handCardView in handCardViews)
                handCardView.Remove();
            handCardViews.Clear();
            firstShown = 0;
            selectedCardNumber = 0;
            hasShownCards = false;
        }

        private void Scroll(int cardCount)
        {
            firstShown += cardCount;
            Arrange();
        }

        private void ScrollTo(int cardNumber)
        {
            var index = handCardViews.FindIndex(view => view.CardNumber == cardNumber);
            var handLayout = HandLayout.Of(handCardViews.Count, hand.layout.width, firstShown);
            if (index < 0 || !handLayout.IsScrolled)
                return;
            if (index < handLayout.FirstShown)
                firstShown = index;
            else if (index >= handLayout.FirstShown + handLayout.ShownCount)
                firstShown = index - handLayout.ShownCount + 1;
        }

        private void Swipe(PointerUpEvent pointer)
        {
            var distance = pointer.position.x - pointerDownPosition.x;
            // Mostly upwards is a card being dragged to the board.
            if (pointer.pointerType == UnityEngine.UIElements.PointerType.mouse
                || Mathf.Abs(distance) < SwipeDistance
                || pointerDownPosition.y - pointer.position.y > Mathf.Abs(distance))
                return;
            Scroll(distance < 0f ? 1 : -1);
        }

        private void Arrange()
        {
            var width = hand.layout.width;
            if (float.IsNaN(width) || width <= 0f)
                return;

            var handLayout = HandLayout.Of(handCardViews.Count, width, firstShown);
            firstShown = handLayout.FirstShown;
            for (var index = 0; index < handCardViews.Count; index++)
            {
                var position = index - handLayout.FirstShown;
                handCardViews[index].Place(handLayout.Left + position * handLayout.Step,
                    position >= 0 && position < handLayout.ShownCount);
            }

            // Left to right, with the raised card over its neighbours.
            foreach (var handCardView in handCardViews)
                handCardView.BringToFront();
            handCardViews.Find(view => view.CardNumber == selectedCardNumber)?.BringToFront();

            PlaceGlyphs(handLayout, width);
            ShowArrow(leftArrow, handLayout.IsScrolled, handLayout.FirstShown);
            ShowArrow(rightArrow, handLayout.IsScrolled,
                handCardViews.Count - handLayout.FirstShown - handLayout.ShownCount);
        }

        /// <summary>Beside the cards where there is room, else over the ends of the hand.</summary>
        private void PlaceGlyphs(HandLayout handLayout, float handWidth)
        {
            var isBeside = !handLayout.IsScrolled && handLayout.Left >= GlyphRoom;
            var cardsRight = handWidth - handLayout.Left;
            var endInset = hasSideGap && handLayout.IsScrolled ? GlyphInset : 0f;
            previousGlyph.style.left = isBeside ? handLayout.Left - GlyphRoom : endInset;
            nextGlyph.style.left = isBeside
                ? cardsRight + GlyphRoom - GlyphWidth
                : handWidth - GlyphWidth - endInset;
            previousGlyph.style.top = nextGlyph.style.top = isBeside ? GlyphBesideTop : -GlyphRoom;
        }

        private static void ShowGlyph(Label glyph, string buttonName)
        {
            glyph.text = buttonName ?? "";
            glyph.EnableInClassList("input-glyph--hidden", string.IsNullOrEmpty(buttonName));
        }

        private static void ShowArrow(VisualElement arrow, bool isScrolled, int hiddenCount)
        {
            arrow.EnableInClassList(HiddenClass, !isScrolled);
            arrow.EnableInClassList("hand__arrow--off", hiddenCount == 0);
            arrow.Q<Label>("hidden-count").text = hiddenCount.ToString();
        }
    }
}

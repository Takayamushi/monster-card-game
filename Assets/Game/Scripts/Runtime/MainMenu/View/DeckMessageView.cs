using System;
using System.Collections.Generic;
using System.Linq;
using Game.Cards;
using UnityEngine.UIElements;

namespace Game.MainMenu.View
{
    /// <summary>Tells the player how their saved deck had to be changed.</summary>
    public class DeckMessageView
    {
        private const string HiddenClass = "quit-question--hidden";
        private const string HiddenSectionClass = "deck-message__section--hidden";
        private const string FocusedClass = "quit-question__ring--focused";

        private const string ChangedTitle = "Your deck has changed";
        private const string ChangedLine = "The game’s cards or deck rules changed since you saved it.";
        private const string StarterTitle = "You have the starter deck";
        private const string StarterLine = "Your saved deck could not be opened, or too few of its cards are left. "
                                           + "You can build a new one in the deck builder.";

        private readonly VisualElement message;
        private readonly Label title;
        private readonly Label line;
        private readonly VisualElement okRing;
        private readonly VisualElement deckBuilderRing;

        internal DeckMessageView(VisualElement root)
        {
            message = root.Q("deck-message");
            title = message.Q<Label>("deck-message-title");
            line = message.Q<Label>("deck-message-line");
            okRing = message.Q("deck-message-ok-ring");
            deckBuilderRing = message.Q("deck-message-deck-builder-ring");

            var ok = message.Q("deck-message-ok");
            var deckBuilder = message.Q("deck-message-deck-builder");
            ok.RegisterCallback<ClickEvent>(click => OkPressed?.Invoke());
            deckBuilder.RegisterCallback<ClickEvent>(click => DeckBuilderPressed?.Invoke());
            ok.RegisterCallback<PointerEnterEvent>(pointer => FocusOk());
            deckBuilder.RegisterCallback<PointerEnterEvent>(pointer => FocusDeckBuilder());
            // A right click goes one step back.
            message.RegisterCallback<PointerDownEvent>(pointer =>
            {
                if (pointer.button == 1)
                    OkPressed?.Invoke();
            });
        }

        public event Action OkPressed;
        public event Action DeckBuilderPressed;

        /// <summary>The message opened or closed.</summary>
        public event Action ShownChanged;

        public bool IsShown => !message.ClassListContains(HiddenClass);
        public bool IsOkFocused => okRing.ClassListContains(FocusedClass);
        public string Title => title.text;

        /// <summary>Opens the message with OK focused. Only the lists that apply are shown.</summary>
        public void Show(DeckChanges deckChanges)
        {
            title.text = deckChanges.IsStarterDeck ? StarterTitle : ChangedTitle;
            line.text = deckChanges.IsStarterDeck ? StarterLine : ChangedLine;
            ShowList("deck-message-removed", deckChanges.Removed);
            ShowList("deck-message-added", deckChanges.AddedToHand);
            ShowList("deck-message-moved", deckChanges.MovedOutOfHand);
            message.RemoveFromClassList(HiddenClass);
            FocusOk();
            ShownChanged?.Invoke();
        }

        public void Close()
        {
            message.AddToClassList(HiddenClass);
            ShownChanged?.Invoke();
        }

        public void FocusOk() => Focus(true);

        public void FocusDeckBuilder() => Focus(false);

        /// <summary>Does what the focused button does.</summary>
        public void PressFocused()
        {
            if (!IsShown)
                return;
            if (IsOkFocused)
                OkPressed?.Invoke();
            else
                DeckBuilderPressed?.Invoke();
        }

        /// <summary>Several copies of one card are named once, with their number.</summary>
        private void ShowList(string sectionName, IReadOnlyList<string> cardNames)
        {
            var section = message.Q(sectionName);
            section.EnableInClassList(HiddenSectionClass, cardNames.Count == 0);
            section.Q<Label>(className: "deck-message__names").text = string.Join(", ", cardNames
                .GroupBy(cardName => cardName)
                .Select(copies => copies.Count() > 1 ? $"{copies.Key} ×{copies.Count()}" : copies.Key));
        }

        private void Focus(bool isOk)
        {
            okRing.EnableInClassList(FocusedClass, isOk);
            deckBuilderRing.EnableInClassList(FocusedClass, !isOk);
        }
    }
}

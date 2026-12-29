using System;
using UnityEngine.UIElements;

namespace Game.MainMenu.View
{
    /// <summary>The question asked before the game is quit.</summary>
    public class QuitQuestionView
    {
        private const string HiddenClass = "main-menu--hidden";
        private const string FocusedClass = "main-menu__ring--focused";

        private readonly VisualElement question;
        private readonly VisualElement savedDeckLine;
        private readonly VisualElement stayRing;
        private readonly VisualElement quitRing;

        internal QuitQuestionView(VisualElement root)
        {
            question = root.Q("quit-question");
            savedDeckLine = question.Q("saved-deck-line");
            stayRing = question.Q("stay-ring");
            quitRing = question.Q("confirm-quit-ring");
            question.Q("stay").RegisterCallback<ClickEvent>(click => StayPressed?.Invoke());
            question.Q("confirm-quit").RegisterCallback<ClickEvent>(click => QuitPressed?.Invoke());
        }

        public event Action StayPressed;
        public event Action QuitPressed;

        public bool IsAsking => !question.ClassListContains(HiddenClass);
        public bool IsStayFocused => stayRing.ClassListContains(FocusedClass);
        public bool IsSavedDeckLineShown => !savedDeckLine.ClassListContains(HiddenClass);

        /// <summary>Opens the question with Stay focused.</summary>
        public void Ask(bool hasSavedDeck)
        {
            savedDeckLine.EnableInClassList(HiddenClass, !hasSavedDeck);
            question.RemoveFromClassList(HiddenClass);
            FocusStay();
        }

        public void Close() => question.AddToClassList(HiddenClass);

        public void FocusStay() => Focus(true);

        public void FocusQuit() => Focus(false);

        /// <summary>Does what the focused button does.</summary>
        public void PressFocused()
        {
            if (!IsAsking)
                return;
            if (IsStayFocused)
                StayPressed?.Invoke();
            else
                QuitPressed?.Invoke();
        }

        private void Focus(bool isStay)
        {
            stayRing.EnableInClassList(FocusedClass, isStay);
            quitRing.EnableInClassList(FocusedClass, !isStay);
        }
    }
}

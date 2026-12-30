using System;
using UnityEngine.UIElements;

namespace Game.Interface.View
{
    /// <summary>The question asked before the game is quit, shared by every menu that can quit.</summary>
    public class QuitQuestionView
    {
        private const string HiddenClass = "quit-question--hidden";
        private const string FocusedClass = "quit-question__ring--focused";

        private readonly VisualElement question;
        private readonly Label line;
        private readonly VisualElement stayRing;
        private readonly VisualElement quitRing;

        public QuitQuestionView(VisualElement root)
        {
            question = root.Q("quit-question");
            line = question.Q<Label>("quit-question-line");
            stayRing = question.Q("stay-ring");
            quitRing = question.Q("confirm-quit-ring");
            question.Q("stay").RegisterCallback<ClickEvent>(click => StayPressed?.Invoke());
            question.Q("confirm-quit").RegisterCallback<ClickEvent>(click => QuitPressed?.Invoke());
            // A right click goes one step back.
            question.RegisterCallback<PointerDownEvent>(pointer =>
            {
                if (pointer.button == 1)
                    StayPressed?.Invoke();
            });
        }

        public event Action StayPressed;
        public event Action QuitPressed;

        /// <summary>The question opened or closed.</summary>
        public event Action ShownChanged;

        public bool IsAsking => !question.ClassListContains(HiddenClass);
        public bool IsStayFocused => stayRing.ClassListContains(FocusedClass);
        public bool IsLineShown => !line.ClassListContains(HiddenClass);

        /// <summary>Opens the question with Stay focused, and what is lost by quitting when something is.</summary>
        public void Ask(string whatIsLost = null)
        {
            line.text = whatIsLost ?? "";
            line.EnableInClassList(HiddenClass, whatIsLost == null);
            question.RemoveFromClassList(HiddenClass);
            FocusStay();
            ShownChanged?.Invoke();
        }

        public void Close()
        {
            question.AddToClassList(HiddenClass);
            ShownChanged?.Invoke();
        }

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

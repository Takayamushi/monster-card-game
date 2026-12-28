using System;
using UnityEngine.UIElements;

namespace Game.Combat.View
{
    /// <summary>The Encounters button top right, and the question it asks before a fight is left.</summary>
    public class LeaveFightView
    {
        private const string HiddenClass = "leave-fight--hidden";
        private const string FocusedClass = "leave-fight__ring--focused";

        private readonly VisualElement backButton;
        private readonly VisualElement question;
        private readonly VisualElement keepRing;
        private readonly VisualElement leaveRing;

        internal LeaveFightView(VisualElement root)
        {
            backButton = root.Q("leave-back");
            question = root.Q("leave-question");
            keepRing = question.Q("keep-ring");
            leaveRing = question.Q("leave-ring");
            backButton.RegisterCallback<ClickEvent>(click => BackPressed?.Invoke());
            question.Q("keep-fighting").RegisterCallback<ClickEvent>(click => KeepFightingPressed?.Invoke());
            question.Q("leave").RegisterCallback<ClickEvent>(click => LeavePressed?.Invoke());
        }

        /// <summary>The Encounters button was used.</summary>
        public event Action BackPressed;

        public event Action KeepFightingPressed;
        public event Action LeavePressed;

        public bool IsBackShown => !backButton.ClassListContains(HiddenClass);
        public bool IsAsking => !question.ClassListContains(HiddenClass);

        public void SetBackShown(bool isShown) => backButton.EnableInClassList(HiddenClass, !isShown);

        /// <summary>Opens the question with Keep fighting focused.</summary>
        public void Ask()
        {
            question.RemoveFromClassList(HiddenClass);
            FocusKeepFighting();
        }

        public void Close() => question.AddToClassList(HiddenClass);

        public void FocusKeepFighting() => Focus(true);

        public void FocusLeave() => Focus(false);

        /// <summary>Does what the focused button does.</summary>
        public void PressFocused()
        {
            if (!IsAsking)
                return;
            if (keepRing.ClassListContains(FocusedClass))
                KeepFightingPressed?.Invoke();
            else
                LeavePressed?.Invoke();
        }

        private void Focus(bool isKeepFighting)
        {
            keepRing.EnableInClassList(FocusedClass, isKeepFighting);
            leaveRing.EnableInClassList(FocusedClass, !isKeepFighting);
        }
    }
}

using System;
using UnityEngine.UIElements;

namespace Game.Cards.View
{
    /// <summary>Asks what to do with unsaved changes.</summary>
    public class LeaveDialogView
    {
        private const string HiddenClass = "leave-dialog--hidden";

        private readonly VisualElement element;
        private readonly Label reasonLabel;
        private readonly OutlineButton[] buttons;

        internal LeaveDialogView(VisualElement root)
        {
            element = root.Q("leave-dialog");
            reasonLabel = element.Q<Label>("reason");
            buttons = new[]
            {
                element.Q<OutlineButton>("save"),
                element.Q<OutlineButton>("discard"),
                element.Q<OutlineButton>("keep-editing")
            };
            for (var index = 0; index < buttons.Length; index++)
            {
                var leaveChoice = (LeaveChoice)index;
                buttons[index].Pressed += () => Chosen?.Invoke(leaveChoice);
            }
        }

        public event Action<LeaveChoice> Chosen;

        public bool IsShown => !element.ClassListContains(HiddenClass);

        public void Press(LeaveChoice leaveChoice) => buttons[(int)leaveChoice].Press();

        /// <summary>An empty reason means the deck can be saved.</summary>
        internal void Show(string reason, LeaveChoice focused)
        {
            element.RemoveFromClassList(HiddenClass);
            reasonLabel.text = reason;
            reasonLabel.EnableInClassList("leave-dialog__no-reason", reason.Length == 0);
            buttons[(int)LeaveChoice.Save].IsAvailable = reason.Length == 0;
            for (var index = 0; index < buttons.Length; index++)
                buttons[index].IsFocused = index == (int)focused;
        }

        internal void Hide() => element.AddToClassList(HiddenClass);
    }
}

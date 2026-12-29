using System;
using UnityEngine.UIElements;

namespace Game.Cards.View
{
    /// <summary>Asks before the deck is saved, because saving leaves the deck builder.</summary>
    public class SaveDialogView
    {
        private const string HiddenClass = "leave-dialog--hidden";

        private readonly VisualElement element;
        private readonly OutlineButton saveButton;
        private readonly OutlineButton keepEditingButton;

        internal SaveDialogView(VisualElement root)
        {
            element = root.Q("save-dialog");
            saveButton = element.Q<OutlineButton>("confirm-save");
            keepEditingButton = element.Q<OutlineButton>("cancel-save");

            saveButton.Pressed += () => SavePressed?.Invoke();
            keepEditingButton.Pressed += () => KeepEditingPressed?.Invoke();
            saveButton.RegisterCallback<PointerEnterEvent>(pointer => FocusSave());
            keepEditingButton.RegisterCallback<PointerEnterEvent>(pointer => FocusKeepEditing());
            // A right click goes one step back.
            element.RegisterCallback<PointerDownEvent>(pointer =>
            {
                if (pointer.button == 1)
                    KeepEditingPressed?.Invoke();
            });
        }

        public event Action SavePressed;
        public event Action KeepEditingPressed;

        public bool IsShown => !element.ClassListContains(HiddenClass);
        public bool IsSaveFocused => saveButton.IsFocused;

        /// <summary>Opens the question with Save focused.</summary>
        internal void Show()
        {
            element.RemoveFromClassList(HiddenClass);
            FocusSave();
        }

        internal void Hide() => element.AddToClassList(HiddenClass);

        public void FocusSave() => Focus(true);

        public void FocusKeepEditing() => Focus(false);

        /// <summary>Does what the focused button does.</summary>
        public void PressFocused()
        {
            if (IsShown)
                (IsSaveFocused ? saveButton : keepEditingButton).Press();
        }

        private void Focus(bool isSave)
        {
            saveButton.IsFocused = isSave;
            keepEditingButton.IsFocused = !isSave;
        }
    }
}

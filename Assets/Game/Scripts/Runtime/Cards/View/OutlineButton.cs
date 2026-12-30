using System;
using Game.Interface.View;
using UnityEngine.UIElements;

namespace Game.Cards.View
{
    /// <summary>
    /// A button with a painted outline, so that it can be dashed when unavailable, and a ring around it when the
    /// keyboard or gamepad is on it. It takes no UI Toolkit focus: its screen moves the cursor itself.
    /// </summary>
    [UxmlElement]
    public partial class OutlineButton : VisualElement
    {
        private const string BlockClass = "outline-button";
        private const string UnavailableClass = "outline-button--unavailable";
        private const string FocusedClass = "outline-button--focused";

        private readonly Label label;
        private InputHint inputHint;

        public OutlineButton()
        {
            AddToClassList(BlockClass);
            label = new Label { pickingMode = PickingMode.Ignore };
            label.AddToClassList("outline-button__label");
            Add(label);
            var outline = new OutlineShape();
            outline.AddToClassList("outline-button__outline");
            Add(outline);
            var ring = new OutlineShape();
            ring.AddToClassList("outline-button__ring");
            Add(ring);
            RegisterCallback<ClickEvent>(click => Press());
        }

        public event Action Pressed;

        [UxmlAttribute]
        public string Text
        {
            get => label.text;
            set => label.text = value;
        }

        public bool IsAvailable
        {
            get => !ClassListContains(UnavailableClass);
            set => EnableInClassList(UnavailableClass, !value);
        }

        public bool IsFocused
        {
            get => ClassListContains(FocusedClass);
            set => EnableInClassList(FocusedClass, value);
        }

        /// <summary>
        /// Shows the key or gamepad button that presses this, inside it, before the text or after it. Null hides it.
        /// </summary>
        public void ShowHint(string buttonName, bool isAfterText = false)
        {
            if (inputHint == null)
            {
                if (string.IsNullOrEmpty(buttonName))
                    return;
                inputHint = new InputHint();
                inputHint.AddToClassList(isAfterText ? "input-hint--after-text" : "input-hint--before-text");
                Insert(IndexOf(label) + (isAfterText ? 1 : 0), inputHint);
            }

            inputHint.ButtonName = buttonName;
        }

        /// <summary>What a press does, for any input. Nothing while unavailable.</summary>
        public void Press()
        {
            if (IsAvailable)
                Pressed?.Invoke();
        }
    }
}

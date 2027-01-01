using System;
using System.Collections.Generic;
using Game.Interface.View;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.WorldMap.View
{
    /// <summary>
    /// What lies over the map while travelling: the button above the hero with its message, the first hint and the
    /// direction ring.
    /// </summary>
    public class WorldMapPromptView
    {
        private const string HiddenClass = "world-map__hidden";
        private const string CloseClass = "world-map__button--close";
        private const string ButtonClass = "world-map__button";

        private readonly VisualElement root;
        private readonly VisualElement prompt;
        private readonly VisualElement message;
        private readonly VisualElement hintRow;
        private readonly Label buttonLabel;
        private readonly Label closeLabel;
        private readonly Label messageTitleLabel;
        private readonly Label messageTextLabel;
        private readonly InputHint buttonHint;
        private readonly Dictionary<InputDeviceType, Label> hints;

        public WorldMapPromptView(VisualElement root)
        {
            this.root = root;
            prompt = root.Q("prompt");
            message = root.Q("message");
            Button = root.Q("button");
            hintRow = root.Q("hint");
            buttonHint = root.Q<InputHint>("button-hint");
            buttonLabel = root.Q<Label>("button-text");
            closeLabel = root.Q<Label>("close-text");
            messageTitleLabel = root.Q<Label>("message-title");
            messageTextLabel = root.Q<Label>("message-text");
            WalkRingView = root.Q<WalkRingView>("walk-ring");
            hints = new Dictionary<InputDeviceType, Label>
            {
                { InputDeviceType.Keyboard, root.Q<Label>("hint-keyboard") },
                { InputDeviceType.Gamepad, root.Q<Label>("hint-gamepad") },
                { InputDeviceType.Touch, root.Q<Label>("hint-touch") },
                { InputDeviceType.Mouse, root.Q<Label>("hint-mouse") }
            };
            Button.RegisterCallback<ClickEvent>(click => ButtonPressed?.Invoke());
            HideButton();
        }

        public event Action ButtonPressed;

        public VisualElement Button { get; }

        public VisualElement Message => message;

        public WalkRingView WalkRingView { get; }

        public bool IsButtonShown => !prompt.ClassListContains(HiddenClass);

        public bool IsMessageShown => IsButtonShown && !message.ClassListContains(HiddenClass);

        /// <summary>The words of the button, as shown now.</summary>
        public string ButtonText => Button.ClassListContains(CloseClass) ? closeLabel.text : buttonLabel.text;

        /// <summary>The first hint on screen, or null.</summary>
        public Label ShownHint
        {
            get
            {
                if (hintRow.ClassListContains(HiddenClass))
                    return null;
                foreach (var hint in hints.Values)
                {
                    if (!hint.ClassListContains(HiddenClass))
                        return hint;
                }

                return null;
            }
        }

        /// <summary>Whether a button is at a screen position, measured from the bottom left.</summary>
        public bool IsOnButton(Vector2 screenPosition) =>
            ButtonPress.IsOnButton(root, screenPosition, ButtonClass);

        /// <summary>Shows the button, and the message above it when that is open.</summary>
        public void ShowButton(string buttonText, bool isMessageOpen, string messageTitle, string messageText)
        {
            prompt.EnableInClassList(HiddenClass, false);
            buttonLabel.text = buttonText;
            messageTitleLabel.text = messageTitle;
            messageTextLabel.text = messageText;
            message.EnableInClassList(HiddenClass, !isMessageOpen);
            Button.EnableInClassList(CloseClass, isMessageOpen);
        }

        public void HideButton() => prompt.EnableInClassList(HiddenClass, true);

        /// <summary>Puts the button over a node, given where that is on screen, from the bottom left as shares.</summary>
        public void Place(Vector2 viewportPoint)
        {
            prompt.style.left = Length.Percent(viewportPoint.x * 100f);
            prompt.style.top = Length.Percent((1f - viewportPoint.y) * 100f);
        }

        /// <summary>Puts the direction ring around the hero, given like the button's node.</summary>
        public void PlaceRing(Vector2 viewportPoint)
        {
            WalkRingView.style.left = Length.Percent(viewportPoint.x * 100f);
            WalkRingView.style.top = Length.Percent((1f - viewportPoint.y) * 100f);
        }

        /// <summary>Names the key on the button and picks the words of the hint.</summary>
        public void ShowInput(InputDeviceType inputDeviceType, string buttonName)
        {
            buttonHint.ButtonName = buttonName;
            foreach (var hint in hints)
                hint.Value.EnableInClassList(HiddenClass, hint.Key != inputDeviceType);
        }

        public void HideHint() => hintRow.EnableInClassList(HiddenClass, true);
    }
}

using System;
using UnityEngine.UIElements;

namespace Game.Combat.View
{
    /// <summary>The deck and discard counts and the End turn button, bottom right.</summary>
    public class TurnPanelView
    {
        private const string OffClass = "turn-panel__button--off";

        private readonly Label deckLabel;
        private readonly Label discardLabel;
        private readonly VisualElement button;
        private readonly Label buttonLabel;

        internal TurnPanelView(VisualElement root)
        {
            var panel = root.Q("turn-panel");
            deckLabel = panel.Q<Label>("deck-count");
            discardLabel = panel.Q<Label>("discard-count");
            button = panel.Q("end-turn");
            buttonLabel = button.Q<Label>();
            button.RegisterCallback<ClickEvent>(click => Press());
        }

        /// <summary>The button was used while it was on.</summary>
        public event Action Pressed;

        public string ButtonText => buttonLabel.text;
        public bool IsButtonOn => !button.ClassListContains(OffClass);
        public string DeckText => deckLabel.text;
        public string DiscardText => discardLabel.text;

        internal void Show(int deckCount, int discardCount, string buttonText, bool isButtonOn)
        {
            deckLabel.text = deckCount.ToString();
            discardLabel.text = discardCount.ToString();
            buttonLabel.text = buttonText;
            button.EnableInClassList(OffClass, !isButtonOn);
        }

        internal void Press()
        {
            if (IsButtonOn)
                Pressed?.Invoke();
        }
    }
}

using System;
using UnityEngine.UIElements;

namespace Game.Combat.View
{
    /// <summary>The deck and discard counts and the End turn button, bottom right.</summary>
    public class TurnPanelView
    {
        private const string OffClass = "turn-panel__button--off";
        private const string HiddenClass = "turn-panel--hidden";
        private const string FocusedClass = "turn-result__ring--focused";

        private readonly Label deckLabel;
        private readonly Label discardLabel;
        private readonly VisualElement button;
        private readonly Label buttonLabel;
        private readonly Label glyphLabel;

        private readonly VisualElement turnPanel;
        private readonly VisualElement result;
        private readonly Label resultLabel;
        private readonly VisualElement playAgainRing;
        private readonly VisualElement leaveRing;

        internal TurnPanelView(VisualElement root)
        {
            turnPanel = root.Q("turn-panel");
            result = root.Q("turn-result");
            resultLabel = result.Q<Label>("result-title");
            playAgainRing = result.Q("play-again-ring");
            leaveRing = result.Q("leave-ring");
            result.Q("play-again").RegisterCallback<ClickEvent>(click => PlayAgainPressed?.Invoke());
            result.Q("to-encounters").RegisterCallback<ClickEvent>(click => LeavePressed?.Invoke());

            var panel = root.Q("turn-panel");
            deckLabel = panel.Q<Label>("deck-count");
            discardLabel = panel.Q<Label>("discard-count");
            button = panel.Q("end-turn");
            buttonLabel = button.Q<Label>();
            glyphLabel = button.Q<Label>("end-turn-glyph");
            button.RegisterCallback<ClickEvent>(click => Press());
        }

        /// <summary>The button was used while it was on.</summary>
        public event Action Pressed;

        /// <summary>Play again was chosen on the result panel.</summary>
        public event Action PlayAgainPressed;

        /// <summary>Going back was chosen on the result panel.</summary>
        public event Action LeavePressed;

        public bool IsShowingResult => !result.ClassListContains(HiddenClass);
        public string ResultText => resultLabel.text;
        public string ButtonText => buttonLabel.text;
        public bool IsButtonOn => !button.ClassListContains(OffClass);
        public string DeckText => deckLabel.text;
        public string DiscardText => discardLabel.text;

        /// <summary>The key or gamepad button shown on the button. Null or empty for none.</summary>
        public void ShowGlyph(string buttonName, bool isRound = false)
        {
            glyphLabel.text = buttonName ?? "";
            glyphLabel.EnableInClassList("input-glyph--hidden", string.IsNullOrEmpty(buttonName));
            glyphLabel.EnableInClassList("input-glyph--round", isRound);
        }

        public string GlyphText => glyphLabel.text;

        public void Show(int deckCount, int discardCount, string buttonText, bool isButtonOn)
        {
            deckLabel.text = deckCount.ToString();
            discardLabel.text = discardCount.ToString();
            buttonLabel.text = buttonText;
            button.EnableInClassList(OffClass, !isButtonOn);
        }

        /// <summary>Shows who won in place of the counts and the button, with going back focused.</summary>
        public void ShowResult(string title)
        {
            resultLabel.text = title;
            if (IsShowingResult)
                return;
            turnPanel.AddToClassList(HiddenClass);
            result.RemoveFromClassList(HiddenClass);
            FocusLeave();
        }

        public void HideResult()
        {
            turnPanel.RemoveFromClassList(HiddenClass);
            result.AddToClassList(HiddenClass);
        }

        public void FocusPlayAgain() => Focus(true);

        public void FocusLeave() => Focus(false);

        /// <summary>Does what the focused button of the result panel does.</summary>
        public void PressFocusedResult()
        {
            if (!IsShowingResult)
                return;
            if (playAgainRing.ClassListContains(FocusedClass))
                PlayAgainPressed?.Invoke();
            else
                LeavePressed?.Invoke();
        }

        private void Focus(bool isPlayAgain)
        {
            playAgainRing.EnableInClassList(FocusedClass, isPlayAgain);
            leaveRing.EnableInClassList(FocusedClass, !isPlayAgain);
        }

        public void Press()
        {
            if (IsButtonOn)
                Pressed?.Invoke();
        }
    }
}

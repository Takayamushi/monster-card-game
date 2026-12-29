using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;

namespace Game.Combat.View
{
    /// <summary>The panel on the right while aiming: what to choose, what will happen and the buttons.</summary>
    public class AimPanelView
    {
        private const string HiddenClass = "aim-panel--hidden";
        private const string EmptyClass = "aim-panel__part--hidden";

        private readonly VisualElement panel;
        private readonly Label titleLabel;
        private readonly Label instructionLabel;
        private readonly Label resultLabel;
        private readonly VisualElement promptRows;

        internal AimPanelView(VisualElement root)
        {
            panel = root.Q("aim-panel");
            titleLabel = panel.Q<Label>("aim-title");
            instructionLabel = panel.Q<Label>("aim-instruction");
            resultLabel = panel.Q<Label>("aim-result");
            promptRows = panel.Q("aim-prompts");
        }

        public bool IsShown => !panel.ClassListContains(HiddenClass);
        public string TitleText => titleLabel.text;
        public string InstructionText => instructionLabel.text;
        public string ResultText => resultLabel.text;

        /// <summary>Each row as "button: action".</summary>
        public IReadOnlyList<string> PromptTexts => promptRows.Children()
            .Select(row => $"{row.Q<Label>(className: "aim-panel__button-name").text}: "
                           + row.Q<Label>(className: "aim-panel__action-name").text)
            .ToList();

        public void Show(string title, string instruction, string result, IReadOnlyList<AimPrompt> aimPrompts)
        {
            panel.RemoveFromClassList(HiddenClass);
            titleLabel.text = title;
            instructionLabel.text = instruction;
            resultLabel.text = result;
            resultLabel.EnableInClassList(EmptyClass, string.IsNullOrEmpty(result));
            promptRows.Clear();
            foreach (var aimPrompt in aimPrompts)
                AddPrompt(aimPrompt);
        }

        public void Hide() => panel.AddToClassList(HiddenClass);

        private void AddPrompt(AimPrompt aimPrompt)
        {
            var row = new VisualElement { pickingMode = PickingMode.Ignore };
            row.AddToClassList("aim-panel__prompt");
            var buttonName = new Label(aimPrompt.ButtonName) { pickingMode = PickingMode.Ignore };
            buttonName.AddToClassList("aim-panel__button-name");
            buttonName.EnableInClassList("aim-panel__button-name--round", aimPrompt.IsRound);
            row.Add(buttonName);
            var actionName = new Label(aimPrompt.ActionName) { pickingMode = PickingMode.Ignore };
            actionName.AddToClassList("aim-panel__action-name");
            row.Add(actionName);
            promptRows.Add(row);
        }
    }
}

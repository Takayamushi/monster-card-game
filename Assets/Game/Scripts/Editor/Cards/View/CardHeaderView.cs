using System;
using System.Collections.Generic;
using Game.Data;
using UnityEngine.UIElements;

namespace Game.Cards.Editor
{
    /// <summary>The name, ID and buttons of a card or effect, and what is wrong with it.</summary>
    public class CardHeaderView
    {
        private const string HiddenClass = "card-editor__hidden";
        private const string OffClass = "card-editor__off";

        private readonly TextField name;
        private readonly Label id;
        private readonly Button delete;
        private readonly VisualElement problems;
        private readonly Label problemsTitle;
        private readonly VisualElement problemRows;

        public CardHeaderView(VisualElement parent)
        {
            var root = new VisualElement();
            parent.Add(root);
            CardEditorLayouts.CloneInto(root, "CardHeader");
            name = root.Q<TextField>("name");
            id = root.Q<Label>("id");
            delete = root.Q<Button>("delete");
            problems = root.Q("problems");
            problemsTitle = root.Q<Label>("problems-title");
            problemRows = root.Q("problem-rows");

            name.RegisterValueChangedCallback(change => NameChanged?.Invoke(change.newValue));
            root.Q<Button>("show").clicked += () => ShowRequested?.Invoke();
            root.Q<Button>("duplicate").clicked += () => DuplicateRequested?.Invoke();
            delete.clicked += () => DeleteRequested?.Invoke();
        }

        public event Action<string> NameChanged;
        public event Action ShowRequested;
        public event Action DuplicateRequested;
        public event Action DeleteRequested;
        public event Action<CardProblem> GoToRequested;

        public void FocusName()
        {
            name.Focus();
            name.SelectAll();
        }

        /// <summary>The delete button is off, and says why, while something uses what is shown.</summary>
        public void Show(DataDefinition definition, List<CardProblem> found, string whyNotDeleted)
        {
            name.SetValueWithoutNotify(definition.displayName);
            id.text = definition.id;
            delete.EnableInClassList(OffClass, whyNotDeleted != null);
            delete.tooltip = whyNotDeleted ?? "";

            problems.EnableInClassList(HiddenClass, found.Count == 0);
            problemsTitle.text = found.Count == 1
                ? "⚠ 1 problem. A build stops until it is fixed."
                : $"⚠ {found.Count} problems. A build stops until they are fixed.";
            problemRows.Clear();
            foreach (var problem in found)
            {
                var row = new VisualElement();
                row.AddToClassList("card-problems__row");
                var message = new Label(problem.Message);
                message.AddToClassList("card-problems__message");
                row.Add(message);
                row.Add(new Button(() => GoToRequested?.Invoke(problem)) { text = "Go to" });
                problemRows.Add(row);
            }
        }
    }
}

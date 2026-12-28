using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace SharedEngine.Abilities.Editor
{
    /// <summary>The list of abilities, with its search. Shows them and reports what is asked.</summary>
    internal sealed class AbilityListView
    {
        private const string HiddenClass = "ability-hidden";

        private readonly ToolbarSearchField searchField;
        private readonly ListView listView;
        private readonly Label countLabel;
        private readonly List<AbilityDefinition> shownDefinitions = new List<AbilityDefinition>();
        private IReadOnlyList<AbilityDefinition> abilityDefinitions = Array.Empty<AbilityDefinition>();
        private AbilityDefinition selectedDefinition;

        public event Action<AbilityDefinition> SelectionRequested;
        public event Action NewRequested;
        public event Action<AbilityDefinition> DuplicateRequested;
        public event Action<AbilityDefinition> DeleteRequested;

        public AbilityListView(VisualElement pane, VisualTreeAsset rowLayout)
        {
            searchField = pane.Q<ToolbarSearchField>("search");
            listView = pane.Q<ListView>("abilities");
            countLabel = pane.Q<Label>("count");
            pane.Q<Button>("new").clicked += () => NewRequested?.Invoke();
            searchField.RegisterValueChangedCallback(_ => Filter());

            listView.itemsSource = shownDefinitions;
            listView.makeItem = () => MakeRow(rowLayout);
            listView.bindItem = BindRow;
            listView.selectionChanged += selection =>
            {
                selectedDefinition = selection.OfType<AbilityDefinition>().FirstOrDefault();
                SelectionRequested?.Invoke(selectedDefinition);
            };

            // The Delete key and the Edit menu reach the focused view as commands.
            listView.RegisterCallback<ValidateCommandEvent>(validateEvent =>
            {
                if (IsDeleteCommand(validateEvent.commandName)) validateEvent.StopPropagation();
            });
            listView.RegisterCallback<ExecuteCommandEvent>(executeEvent =>
            {
                if (!IsDeleteCommand(executeEvent.commandName) || selectedDefinition == null) return;
                executeEvent.StopPropagation();
                DeleteRequested?.Invoke(selectedDefinition);
            });
        }

        public void Show(IReadOnlyList<AbilityDefinition> foundDefinitions, AbilityDefinition selection)
        {
            abilityDefinitions = foundDefinitions;
            selectedDefinition = selection;
            Filter();
        }

        /// <summary>Updates names and warning counts.</summary>
        public void Refresh() => listView.RefreshItems();

        public void FocusSearch() => searchField.Focus();

        private void Filter()
        {
            string searchText = searchField.value ?? "";
            shownDefinitions.Clear();
            shownDefinitions.AddRange(abilityDefinitions.Where(abilityDefinition => abilityDefinition != null &&
                abilityDefinition.name.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0));
            listView.RefreshItems();

            int selectedIndex = shownDefinitions.IndexOf(selectedDefinition);
            listView.SetSelectionWithoutNotify(selectedIndex < 0 ? Array.Empty<int>() : new[] { selectedIndex });

            string noun = abilityDefinitions.Count == 1 ? "ability" : "abilities";
            countLabel.text = searchText.Length == 0
                ? $"{abilityDefinitions.Count} {noun}"
                : $"{shownDefinitions.Count} of {abilityDefinitions.Count} {noun}";
        }

        private VisualElement MakeRow(VisualTreeAsset rowLayout)
        {
            var row = new VisualElement();
            rowLayout.CloneTree(row);
            row.AddToClassList("ability-list__item");
            row.Q<Image>("warning-icon").image = AbilityFieldMarks.WarningImage();
            row.AddManipulator(new ContextualMenuManipulator(menuEvent =>
            {
                if (row.userData is not AbilityDefinition abilityDefinition) return;
                menuEvent.menu.AppendAction("Duplicate", _ => DuplicateRequested?.Invoke(abilityDefinition));
                menuEvent.menu.AppendAction("Delete", _ => DeleteRequested?.Invoke(abilityDefinition));
            }));
            return row;
        }

        private void BindRow(VisualElement row, int index)
        {
            AbilityDefinition abilityDefinition = shownDefinitions[index];
            row.userData = abilityDefinition;
            if (abilityDefinition == null) return;

            int mistakeCount = abilityDefinition.FindMistakes().Count();
            row.Q<Label>("name").text = abilityDefinition.name;
            row.Q<Label>("warning-count").text = mistakeCount.ToString();
            row.Q("warning").EnableInClassList(HiddenClass, mistakeCount == 0);
        }

        private static bool IsDeleteCommand(string commandName) =>
            commandName == "Delete" || commandName == "SoftDelete";
    }
}

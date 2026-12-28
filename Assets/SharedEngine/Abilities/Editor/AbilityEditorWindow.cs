using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.ShortcutManagement;
using UnityEngine;
using UnityEngine.UIElements;

namespace SharedEngine.Abilities.Editor
{
    /// <summary>Creates and edits abilities: the list on the left and the selected one on the right.</summary>
    public sealed class AbilityEditorWindow : EditorWindow
    {
        private const string SelectionSetting = "SharedEngine.AbilityEditor.Selected";
        private const string ShortcutFolder = "Shared Engine/Ability Editor/";
        private const string HiddenClass = "ability-hidden";

        private AbilityListView listView;
        private AbilityDetailView detailView;
        private AbilityAssetIndex abilityAssetIndex;
        private AbilityDefinition selectedDefinition;

        [MenuItem("Window/Shared Engine/Ability Editor")]
        private static void OpenFromMenu() => Open();

        public static AbilityEditorWindow Open()
        {
            var window = GetWindow<AbilityEditorWindow>();
            window.titleContent = new GUIContent("Ability Editor");
            window.minSize = new Vector2(600, 300);
            return window;
        }

        // A double click on an ability asset opens it here.
        [OnOpenAsset]
        private static bool OpenAbility(int instanceId, int line)
        {
            if (EditorUtility.EntityIdToObject(instanceId) is not AbilityDefinition abilityDefinition) return false;

            Open().Select(abilityDefinition);
            return true;
        }

        private void CreateGUI()
        {
            AbilityEditorLayouts.Load(this, "AbilityEditorWindow").CloneTree(rootVisualElement);

            listView = new AbilityListView(rootVisualElement.Q("list-pane"),
                AbilityEditorLayouts.Load(this, "AbilityListRow"));
            listView.SelectionRequested += Select;
            listView.NewRequested += NewAbility;
            listView.DuplicateRequested += Duplicate;
            listView.DeleteRequested += Delete;

            detailView = new AbilityDetailView(rootVisualElement.Q("detail"), this,
                worldBound => position.position + worldBound.position);
            detailView.RenameRequested += Rename;
            detailView.DuplicateRequested += () => Duplicate(selectedDefinition);
            detailView.DeleteRequested += () => Delete(selectedDefinition);
            detailView.Changed += listView.Refresh;

            rootVisualElement.Q<Button>("create").clicked += NewAbility;

            if (selectedDefinition == null)
            {
                string guid = EditorUserSettings.GetConfigValue(SelectionSetting);
                if (!string.IsNullOrEmpty(guid))
                    selectedDefinition =
                        AssetDatabase.LoadAssetAtPath<AbilityDefinition>(AssetDatabase.GUIDToAssetPath(guid));
            }
            Reload();
        }

        private void OnEnable() => Undo.undoRedoPerformed += RefreshViews;

        private void OnDisable() => Undo.undoRedoPerformed -= RefreshViews;

        private void OnProjectChange() => Reload();

        public void Select(AbilityDefinition abilityDefinition)
        {
            selectedDefinition = abilityDefinition;
            EditorUserSettings.SetConfigValue(SelectionSetting, abilityDefinition == null
                ? ""
                : AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(abilityDefinition)));
            // Before the window has built itself, the selection is only remembered.
            if (listView != null) Reload();
        }

        private void Reload()
        {
            if (listView == null) return;

            abilityAssetIndex = AbilityAssetIndex.FindInProject();
            listView.Show(abilityAssetIndex.AbilityDefinitions, selectedDefinition);
            detailView.Show(selectedDefinition, abilityAssetIndex);

            bool hasNone = abilityAssetIndex.AbilityDefinitions.Count == 0;
            rootVisualElement.Q("empty").EnableInClassList(HiddenClass, selectedDefinition != null);
            rootVisualElement.Q("detail-scroll").EnableInClassList(HiddenClass, selectedDefinition == null);
            rootVisualElement.Q<Label>("empty-title").text = hasNone ? "No abilities yet" : "No ability selected";
            rootVisualElement.Q<Label>("empty-text").text = hasNone
                ? "Abilities are saved as assets wherever you choose."
                : "Choose one in the list, or create a new one.";
        }

        private void RefreshViews()
        {
            if (listView == null) return;

            detailView.Refresh();
            listView.Refresh();
        }

        private void NewAbility() => AbilityAssetDialogs.Create<AbilityDefinition>(
            rootVisualElement.Q<Button>("new").worldBound, "Save new ability", "New ability", Select);

        private void Duplicate(AbilityDefinition abilityDefinition)
        {
            if (abilityDefinition == null) return;

            AbilityDefinition copy = AbilityAssetCommands.Duplicate(abilityDefinition);
            if (copy != null) Select(copy);
        }

        private void Delete(AbilityDefinition abilityDefinition)
        {
            if (abilityDefinition == null || !EditorUtility.DisplayDialog($"Delete “{abilityDefinition.name}”?",
                    "The file moves to the recycle bin. Its effects and script stay.", "Delete", "Cancel"))
                return;

            var others = abilityAssetIndex.AbilityDefinitions.ToList();
            int deletedIndex = others.IndexOf(abilityDefinition);
            others.Remove(abilityDefinition);
            bool wasSelected = abilityDefinition == selectedDefinition;
            if (!AbilityAssetCommands.MoveToTrash(abilityDefinition)) return;

            if (wasSelected)
                Select(others.Count == 0 ? null : others[Math.Clamp(deletedIndex, 0, others.Count - 1)]);
            else
                Reload();
        }

        private void Rename(string newName)
        {
            string error = AbilityAssetCommands.Rename(selectedDefinition, newName);
            if (!string.IsNullOrEmpty(error))
                EditorUtility.DisplayDialog("Cannot rename", error, "OK");
            EditorApplication.delayCall += () =>
            {
                if (this == null || listView == null) return;
                Reload();
                // Puts the old name back in the field after a refused name.
                rootVisualElement.Q<TextField>("name")?.SetValueWithoutNotify(
                    selectedDefinition == null ? "" : selectedDefinition.name);
            };
        }

        // Shortcuts of the window come before the editor's own while it has the focus.
        [Shortcut(ShortcutFolder + "Search", typeof(AbilityEditorWindow), KeyCode.F, ShortcutModifiers.Action)]
        private static void SearchShortcut(ShortcutArguments shortcutArguments) =>
            ((AbilityEditorWindow)shortcutArguments.context).listView?.FocusSearch();

        [Shortcut(ShortcutFolder + "New ability", typeof(AbilityEditorWindow), KeyCode.N, ShortcutModifiers.Action)]
        private static void NewShortcut(ShortcutArguments shortcutArguments) =>
            ((AbilityEditorWindow)shortcutArguments.context).NewAbility();

        [Shortcut(ShortcutFolder + "Duplicate", typeof(AbilityEditorWindow), KeyCode.D, ShortcutModifiers.Action)]
        private static void DuplicateShortcut(ShortcutArguments shortcutArguments)
        {
            var window = (AbilityEditorWindow)shortcutArguments.context;
            window.Duplicate(window.selectedDefinition);
        }

        [Shortcut(ShortcutFolder + "Save", typeof(AbilityEditorWindow), KeyCode.S, ShortcutModifiers.Action)]
        private static void SaveShortcut(ShortcutArguments shortcutArguments) => AssetDatabase.SaveAssets();
    }
}

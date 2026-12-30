using Game.Data;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.ShortcutManagement;
using UnityEngine;

namespace Game.Cards.Editor
{
    /// <summary>The Card Editor window. Its controller does the work.</summary>
    public sealed class CardEditorWindow : EditorWindow
    {
        private const string ShortcutFolder = "Game/Card Editor/";

        // Kept by the window, so a recompile does not forget what it has made.
        [SerializeField] private CreationHistory creationHistory;

        private CardEditorController controller;

        [MenuItem("Game/Card editor")]
        private static void OpenFromMenu() => Open();

        private static CardEditorWindow Open()
        {
            var window = GetWindow<CardEditorWindow>();
            window.titleContent = new GUIContent("Card Editor");
            window.minSize = new Vector2(640, 360);
            return window;
        }

        // A double click on a card or effect opens it here.
        [OnOpenAsset]
        private static bool OpenAsset(int instanceId, int line)
        {
            var asset = EditorUtility.EntityIdToObject(instanceId);
            if (asset is not (CardDefinition or CardEffectDefinition))
            {
                return false;
            }

            Open().controller?.Select((DataDefinition)asset);
            return true;
        }

        private void CreateGUI()
        {
            if (creationHistory == null)
            {
                creationHistory = CreateInstance<CreationHistory>();
                creationHistory.hideFlags = HideFlags.DontSave;
            }

            controller = new CardEditorController(rootVisualElement, creationHistory);
        }

        private void OnEnable() => Undo.undoRedoPerformed += OnUndoRedo;

        private void OnDisable() => Undo.undoRedoPerformed -= OnUndoRedo;

        private void OnProjectChange() => controller?.Reload();

        private void OnUndoRedo() => controller?.AfterUndo();

        // Shortcuts of the window come before the editor's own while it has the focus.
        [Shortcut(ShortcutFolder + "Search", typeof(CardEditorWindow), KeyCode.F, ShortcutModifiers.Action)]
        private static void SearchShortcut(ShortcutArguments arguments) =>
            ((CardEditorWindow)arguments.context).controller?.FocusSearch();

        [Shortcut(ShortcutFolder + "New", typeof(CardEditorWindow), KeyCode.N, ShortcutModifiers.Action)]
        private static void NewShortcut(ShortcutArguments arguments) =>
            ((CardEditorWindow)arguments.context).controller?.New();

        [Shortcut(ShortcutFolder + "Duplicate", typeof(CardEditorWindow), KeyCode.D, ShortcutModifiers.Action)]
        private static void DuplicateShortcut(ShortcutArguments arguments) =>
            ((CardEditorWindow)arguments.context).controller?.Duplicate();

        [Shortcut(ShortcutFolder + "Save", typeof(CardEditorWindow), KeyCode.S, ShortcutModifiers.Action)]
        private static void SaveShortcut(ShortcutArguments arguments) => AssetDatabase.SaveAssets();
    }
}

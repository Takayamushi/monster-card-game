using Game.Combat.Controller;
using UnityEditor;
using UnityEngine;

namespace Game.Combat.Editor
{
    /// <summary>
    /// Menu items for reaching the deck builder until the in-game menu exists, and for starting a fight with the saved
    /// deck. Remove them once T-45 is built.
    /// </summary>
    public static class DeckBuilderMenu
    {
        private const string OpenPath = "Game/Open deck builder";
        private const string RestartPath = "Game/Start the fight again";

        [MenuItem(OpenPath)]
        public static void Open()
        {
            var deckBuilderEntry = Object.FindFirstObjectByType<DeckBuilderEntry>();
            if (deckBuilderEntry == null)
            {
                EditorUtility.DisplayDialog("Open deck builder", "Open the Combat scene and press Play first.", "OK");
                return;
            }

            deckBuilderEntry.Open();
            // An unfocused Game view takes the first click for itself. Focused after the menu has closed, because
            // closing it gives the focus back to the window it was opened from.
            EditorApplication.delayCall += () => EditorApplication.ExecuteMenuItem("Window/General/Game");
        }

        [MenuItem(RestartPath)]
        public static void Restart()
        {
            var combatSceneController = Object.FindFirstObjectByType<CombatSceneController>();
            if (combatSceneController != null)
                combatSceneController.StartLineUp(combatSceneController.ShownLineUp);
            EditorApplication.delayCall += () => EditorApplication.ExecuteMenuItem("Window/General/Game");
        }

        [MenuItem(OpenPath, true)]
        [MenuItem(RestartPath, true)]
        private static bool CanUse() => Application.isPlaying;
    }
}

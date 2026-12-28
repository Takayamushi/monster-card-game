using System;
using UnityEditor;
using UnityEngine;

namespace SharedEngine.Abilities.Editor
{
    /// <summary>Asks which type and where to save, then creates the asset.</summary>
    internal static class AbilityAssetDialogs
    {
        private const string FolderSetting = "SharedEngine.AbilityEditor.Folder";
        private const string ProjectFolder = "Assets";

        /// <summary>Shows a menu of types only when there is more than one.</summary>
        public static void Create<T>(Rect menuPosition, string dialogTitle, string defaultName, Action<T> created)
            where T : ScriptableObject
        {
            var types = AbilityAssetCommands.FindCreatableTypes<T>();
            if (types.Count == 1)
            {
                SaveAs(types[0], dialogTitle, defaultName, created);
                return;
            }

            var menu = new GenericMenu();
            foreach (Type type in types)
                menu.AddItem(new GUIContent(ObjectNames.NicifyVariableName(type.Name)), false,
                    () => SaveAs(type, dialogTitle, defaultName, created));
            menu.DropDown(menuPosition);
        }

        private static void SaveAs<T>(Type type, string dialogTitle, string defaultName, Action<T> created)
            where T : ScriptableObject
        {
            string folder = EditorUserSettings.GetConfigValue(FolderSetting);
            if (string.IsNullOrEmpty(folder) || !AssetDatabase.IsValidFolder(folder)) folder = ProjectFolder;

            string assetPath = EditorUtility.SaveFilePanelInProject(dialogTitle, defaultName, "asset", "", folder);
            if (string.IsNullOrEmpty(assetPath)) return;

            EditorUserSettings.SetConfigValue(FolderSetting,
                assetPath.Substring(0, assetPath.LastIndexOf('/')));
            created(AbilityAssetCommands.Create<T>(type, assetPath));
        }
    }
}

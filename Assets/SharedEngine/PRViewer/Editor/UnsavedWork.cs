using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SharedEngine.PRViewer
{
    /// <summary>Finds what is unsaved in Unity. It saves and discards nothing.</summary>
    public static class UnsavedWork
    {
        /// <summary>The names of the unsaved scenes, prefab, assets and editor windows.</summary>
        public static List<string> Find()
        {
            var names = new List<string>();

            for (int index = 0; index < SceneManager.sceneCount; index++)
            {
                Scene scene = SceneManager.GetSceneAt(index);
                if (scene.isDirty)
                    Add(names, string.IsNullOrEmpty(scene.path) ? "Untitled scene" : Path.GetFileName(scene.path));
            }

            PrefabStage prefabStage = PrefabStageUtility.GetCurrentPrefabStage();
            if (prefabStage != null && prefabStage.scene.isDirty)
                Add(names, Path.GetFileName(prefabStage.assetPath));

            foreach (UnityEngine.Object loaded in Resources.FindObjectsOfTypeAll<UnityEngine.Object>())
            {
                if (!EditorUtility.IsPersistent(loaded) || !EditorUtility.IsDirty(loaded))
                    continue;

                // Only files that Git can see. Unity also marks some of its own objects.
                string path = AssetDatabase.GetAssetPath(loaded);
                if (path.StartsWith("Assets/", StringComparison.Ordinal) ||
                    path.StartsWith("ProjectSettings/", StringComparison.Ordinal))
                    Add(names, Path.GetFileName(path));
            }

            foreach (EditorWindow window in Resources.FindObjectsOfTypeAll<EditorWindow>())
            {
                if (window.hasUnsavedChanges)
                    Add(names, window.titleContent.text);
            }

            return names;
        }

        private static void Add(List<string> names, string name)
        {
            if (!names.Contains(name))
                names.Add(name);
        }
    }
}

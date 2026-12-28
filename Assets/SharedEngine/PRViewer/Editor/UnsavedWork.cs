using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SharedEngine.PRViewer
{
    /// <summary>Finds, saves and reverts what is unsaved in Unity.</summary>
    public static class UnsavedWork
    {
        /// <summary>The unsaved scenes, prefab, assets, import settings and editor windows.</summary>
        public static List<UnsavedItem> Find()
        {
            var items = new List<UnsavedItem>();

            for (int index = 0; index < SceneManager.sceneCount; index++)
            {
                Scene scene = SceneManager.GetSceneAt(index);
                if (scene.isDirty)
                    items.Add(new UnsavedScene(scene));
            }

            PrefabStage prefabStage = PrefabStageUtility.GetCurrentPrefabStage();
            if (prefabStage != null && prefabStage.scene.isDirty)
                items.Add(new UnsavedPrefab(prefabStage));

            var assets = new Dictionary<string, UnsavedAsset>();
            foreach (UnityEngine.Object loaded in Resources.FindObjectsOfTypeAll<UnityEngine.Object>())
            {
                if (!EditorUtility.IsDirty(loaded))
                    continue;

                if (loaded is AssetImporter importer)
                {
                    if (IsSeenByGit(importer.assetPath))
                        items.Add(new UnsavedImportSettings(importer));
                    continue;
                }

                if (!EditorUtility.IsPersistent(loaded))
                    continue;

                string path = AssetDatabase.GetAssetPath(loaded);
                if (!IsSeenByGit(path) || IsOnlyImported(loaded, path))
                    continue;

                if (!assets.TryGetValue(path, out UnsavedAsset asset))
                {
                    asset = new UnsavedAsset(path);
                    assets.Add(path, asset);
                    items.Add(asset);
                }

                asset.Add(loaded);
            }

            foreach (EditorWindow window in Resources.FindObjectsOfTypeAll<EditorWindow>())
            {
                if (window.hasUnsavedChanges)
                    items.Add(new UnsavedWindow(window));
            }

            return items;
        }

        /// <summary>
        /// Saves the items and returns the files that were written to, as far as they are known.
        /// What could not be saved is found again by Find.
        /// </summary>
        public static List<string> Save(IEnumerable<UnsavedItem> items)
        {
            var files = new List<string>();
            foreach (UnsavedItem item in PrefabFirst(items))
            {
                Attempt(item.Save);
                // Read afterwards: a new scene only has a file once it is saved.
                string path = item.FilePath;
                if (path == "")
                    continue;

                files.Add(path);
                files.Add(path + ".meta");
            }

            return files;
        }

        /// <summary>Goes back to the last save. What could not be reverted is found again by Find.</summary>
        public static void Revert(IEnumerable<UnsavedItem> items)
        {
            foreach (UnsavedItem item in PrefabFirst(items))
                Attempt(item.Revert);
        }

        // Scenes can hold the open prefab, and opening one leaves prefab mode.
        private static IEnumerable<UnsavedItem> PrefabFirst(IEnumerable<UnsavedItem> items) =>
            items.OrderBy(item => item is UnsavedPrefab ? 0 : 1).ToList();

        // One item that fails must not keep the others from being tried.
        private static void Attempt(Action step)
        {
            try
            {
                step();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }
        }

        // Unity also marks some of its own objects.
        private static bool IsSeenByGit(string path) =>
            path.StartsWith("Assets/", StringComparison.Ordinal) ||
            path.StartsWith("ProjectSettings/", StringComparison.Ordinal);

        // Unity can mark a font or a theme as changed while drawing, but never writes to such a file.
        // Prefabs are imported too, and are written to.
        private static bool IsOnlyImported(UnityEngine.Object loaded, string path) =>
            path.StartsWith("Assets/", StringComparison.Ordinal) &&
            !path.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase) &&
            AssetDatabase.IsForeignAsset(loaded);
    }
}

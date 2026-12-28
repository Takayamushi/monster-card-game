using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace SharedEngine.PRViewer
{
    /// <summary>An asset or project settings file with unsaved changes.</summary>
    public sealed class UnsavedAsset : UnsavedItem
    {
        private const string SettingsFolder = "ProjectSettings/";

        private readonly string path;
        private readonly List<UnityEngine.Object> changedObjects = new List<UnityEngine.Object>();

        public UnsavedAsset(string path) => this.path = path;

        public override string Name => System.IO.Path.GetFileName(path);

        public override string FilePath => path;

        /// <summary>A file can hold several objects, such as a card and its abilities.</summary>
        public void Add(UnityEngine.Object changedObject) => changedObjects.Add(changedObject);

        public override void Save()
        {
            // Settings files are not in the asset database, so they cannot be saved one by one.
            if (path.StartsWith(SettingsFolder, StringComparison.Ordinal))
            {
                AssetDatabase.SaveAssets();
                return;
            }

            foreach (UnityEngine.Object changedObject in changedObjects)
                AssetDatabase.SaveAssetIfDirty(changedObject);
        }

        /// <summary>Loads the file again. Unity cannot do that for settings files, so they stay unsaved.</summary>
        public override void Revert()
        {
            if (path.StartsWith(SettingsFolder, StringComparison.Ordinal))
                return;

            foreach (UnityEngine.Object changedObject in changedObjects)
            {
                if (changedObject == null)
                    continue;

                EditorUtility.ClearDirty(changedObject);
                // Unity cannot unload parts of a prefab. Importing the file again replaces them.
                if (!(changedObject is GameObject) && !(changedObject is Component))
                    Resources.UnloadAsset(changedObject);
            }

            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        }
    }
}

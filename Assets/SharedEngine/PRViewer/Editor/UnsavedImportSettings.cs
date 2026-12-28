using UnityEditor;
using UnityEngine;

namespace SharedEngine.PRViewer
{
    /// <summary>The import settings of a file, with unsaved changes.</summary>
    public sealed class UnsavedImportSettings : UnsavedItem
    {
        private readonly AssetImporter importer;
        private readonly string path;

        public UnsavedImportSettings(AssetImporter importer)
        {
            this.importer = importer;
            path = importer.assetPath;
        }

        public override string Name => System.IO.Path.GetFileName(path);

        public override string FilePath => path;

        public override void Save() => importer.SaveAndReimport();

        public override void Revert()
        {
            // Unloaded first, so that importing reads the settings from the .meta file.
            EditorUtility.ClearDirty(importer);
            Resources.UnloadAsset(importer);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        }
    }
}

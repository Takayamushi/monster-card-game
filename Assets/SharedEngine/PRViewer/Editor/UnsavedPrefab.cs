using UnityEditor;
using UnityEditor.SceneManagement;

namespace SharedEngine.PRViewer
{
    /// <summary>The prefab open in prefab mode, with unsaved changes.</summary>
    public sealed class UnsavedPrefab : UnsavedItem
    {
        private readonly PrefabStage prefabStage;

        public UnsavedPrefab(PrefabStage prefabStage) => this.prefabStage = prefabStage;

        public override string Name => System.IO.Path.GetFileName(prefabStage.assetPath);

        public override string FilePath => prefabStage.assetPath;

        public override void Save()
        {
            PrefabUtility.SaveAsPrefabAsset(prefabStage.prefabContentsRoot, prefabStage.assetPath, out bool saved);
            if (saved)
                prefabStage.ClearDirtiness();
        }

        public override void Revert()
        {
            string path = prefabStage.assetPath;
            // Leaving prefab mode would otherwise ask about, or save, the changes.
            prefabStage.ClearDirtiness();
            StageUtility.GoToMainStage();
            PrefabStageUtility.OpenPrefab(path);
        }
    }
}

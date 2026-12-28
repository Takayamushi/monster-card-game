using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace SharedEngine.PRViewer
{
    /// <summary>An open scene with unsaved changes.</summary>
    public sealed class UnsavedScene : UnsavedItem
    {
        private readonly Scene scene;

        public UnsavedScene(Scene scene) => this.scene = scene;

        public override string Name =>
            string.IsNullOrEmpty(scene.path) ? "Untitled scene" : System.IO.Path.GetFileName(scene.path);

        public override string FilePath => scene.path;

        /// <summary>A scene that was never saved asks where. Cancelling there leaves it unsaved.</summary>
        public override void Save()
        {
            string path = scene.path;
            if (string.IsNullOrEmpty(path))
                path = EditorUtility.SaveFilePanelInProject("Save Scene", "Untitled", "unity", "");
            if (!string.IsNullOrEmpty(path))
                EditorSceneManager.SaveScene(scene, path);
        }

        /// <summary>Reopens the scene from its file, or closes it if it has none.</summary>
        public override void Revert()
        {
            string path = scene.path;
            bool neverSaved = string.IsNullOrEmpty(path);
            if (SceneManager.sceneCount == 1)
            {
                if (neverSaved)
                    EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
                else
                    EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                return;
            }

            if (neverSaved)
            {
                EditorSceneManager.CloseScene(scene, true);
                return;
            }

            // With other scenes open, only this one is closed and opened again, where it was.
            bool wasActive = SceneManager.GetActiveScene() == scene;
            Scene following = FindFollowing();
            EditorSceneManager.CloseScene(scene, true);
            Scene reopened = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
            if (following.IsValid())
                EditorSceneManager.MoveSceneBefore(reopened, following);
            if (wasActive)
                SceneManager.SetActiveScene(reopened);
        }

        private Scene FindFollowing()
        {
            for (int index = 0; index < SceneManager.sceneCount - 1; index++)
            {
                if (SceneManager.GetSceneAt(index) == scene)
                    return SceneManager.GetSceneAt(index + 1);
            }

            return default;
        }
    }
}

using System.Collections.Generic;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine.SceneManagement;

namespace Game.Builds.Editor
{
    /// <summary>
    /// Notes each scene Unity puts into a build. The builds are clean ones, so that no scene is taken from a cache.
    /// </summary>
    public class SceneRecorder : IProcessSceneWithReport
    {
        public static List<string> Scenes { get; } = new List<string>();

        public int callbackOrder => 0;

        public void OnProcessScene(Scene scene, BuildReport report)
        {
            // There is no report when Play mode processes a scene.
            if (report != null)
                Scenes.Add(scene.path);
        }
    }
}

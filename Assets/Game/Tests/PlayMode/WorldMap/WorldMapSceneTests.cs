#if UNITY_EDITOR
using System.Collections;
using Game.WorldMap.Controller;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Game.WorldMap.PlayTests
{
    /// <summary>The world map scene shows the map. It is loaded by path, as it is not in the build.</summary>
    public class WorldMapSceneTests
    {
        private const string ScenePath = "Assets/Game/Scenes/WorldMap.unity";

        [UnityTest]
        public IEnumerator TheSceneShowsFiveNodesFourPathsAndOneClosedGate()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath,
                new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;

            var controller = Object.FindFirstObjectByType<WorldMapSceneController>();
            var worldMapView = controller.WorldMapView;
            Assert.That(worldMapView.ShownNodeIds.Count, Is.EqualTo(5));
            Assert.That(worldMapView.ShownPathCount, Is.EqualTo(4));
            Assert.That(worldMapView.ShownClosedGateCount, Is.EqualTo(1));
            Assert.That(worldMapView.HeroNodeId, Is.EqualTo(controller.WorldMap.startNodeId));
        }
    }
}
#endif

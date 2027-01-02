#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using Game.OverworldMenu.Controller;
using Game.WorldMap.Controller;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Game.OverworldMenu.PlayTests
{
    /// <summary>The menu over the world map scene.</summary>
    public class OverworldMenuWorldMapTests
    {
        private const string ScenePath = "Assets/Game/Scenes/WorldMap.unity";

        private OverworldMenuController menu;
        private WorldMapTravelController travelController;

        [UnitySetUp]
        public IEnumerator LoadScene()
        {
            OverworldMenuController.ForgetLastScreen();
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath,
                new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            menu = Object.FindFirstObjectByType<OverworldMenuController>();
            travelController = Object.FindFirstObjectByType<WorldMapTravelController>();
        }

        [UnityTest]
        public IEnumerator TravelStopsWhileTheMenuIsOpen()
        {
            menu.Open();
            Assert.That(travelController.IsPaused, Is.True);

            menu.Close();
            Assert.That(travelController.IsPaused, Is.False);
            yield break;
        }

        [UnityTest]
        public IEnumerator EscClosesAnOpenMessageBeforeItOpensTheMenu()
        {
            WalkTo("crossroads");
            WalkTo("old-gate");
            travelController.Interact();

            menu.Perform(OverworldMenuCommand.Escape);
            Assert.That(menu.IsOpen, Is.False);

            travelController.Back();
            menu.Perform(OverworldMenuCommand.Escape);
            Assert.That(menu.IsOpen, Is.True);
            yield break;
        }

        /// <summary>Walks to a neighbouring node at once, so that no real input can get in between.</summary>
        private void WalkTo(string nodeId)
        {
            var travel = travelController.Travel;
            travelController.Walk(Vector2.zero, 0.1f);
            var direction = travel.Exits().Single(exit => exit.DestinationNodeId == nodeId).Direction;
            for (var step = 0; step < 300 && travel.NodeId != nodeId; step++)
                travelController.Walk(direction, 0.1f);
            Assert.That(travel.NodeId, Is.EqualTo(nodeId));
        }
    }
}
#endif

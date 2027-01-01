#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using Game.Interface.Controller;
using Game.Interface.View;
using Game.Tests.SafeArea;
using Game.WorldMap.Controller;
using Game.WorldMap.View;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace Game.WorldMap.PlayTests
{
    /// <summary>
    /// The world map scene shows the map and the hero travels on it. It is loaded by path, as it is not in the build.
    /// </summary>
    public class WorldMapSceneTests
    {
        private const string ScenePath = "Assets/Game/Scenes/WorldMap.unity";

        private WorldMapSceneController sceneController;

        private WorldMapView WorldMapView => sceneController.WorldMapView;
        private WorldMapTravelController TravelController => sceneController.TravelController;
        private WorldMapPromptView PromptView => TravelController.PromptView;

        [UnitySetUp]
        public IEnumerator LoadScene()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath,
                new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            sceneController = Object.FindFirstObjectByType<WorldMapSceneController>();
        }

        [TearDown]
        public void Restore()
        {
            SafeAreaTestScreen.UseDevice();
            // The last input is remembered between scenes, so other tests would get it.
            new InputDeviceTracker().Use(InputDeviceType.Mouse);
        }

        [UnityTest]
        public IEnumerator TheSceneShowsSixNodesFivePathsAndOneClosedGate()
        {
            Assert.That(WorldMapView.ShownNodeIds.Count, Is.EqualTo(6));
            Assert.That(WorldMapView.ShownPathCount, Is.EqualTo(5));
            Assert.That(WorldMapView.ShownClosedGateCount, Is.EqualTo(1));
            Assert.That(WorldMapView.HeroNodeId, Is.EqualTo(sceneController.WorldMap.startNodeId));
            Assert.That(TravelController.ArrowsView.ShownArrowCount, Is.EqualTo(1));
            Assert.That(PromptView.IsButtonShown, Is.False);
            Assert.That(PromptView.ShownHint, Is.Not.Null);
            yield break;
        }

        [UnityTest]
        public IEnumerator TheHintGoesWhenTheHeroReachesANode()
        {
            WalkTo("crossroads");

            Assert.That(PromptView.ShownHint, Is.Null);
            Assert.That(WorldMapView.HeroNodeId, Is.EqualTo("crossroads"));
            Assert.That(TravelController.ArrowsView.ShownArrowCount, Is.EqualTo(4));
            Assert.That(PromptView.IsButtonShown, Is.False);
            yield break;
        }

        [UnityTest]
        public IEnumerator TheGatesMessageOpensAndClosesWithEachControl()
        {
            WalkTo("crossroads");
            WalkTo("old-gate");

            foreach (var (inputDeviceType, buttonName) in new[]
                     {
                         (InputDeviceType.Keyboard, "Enter"), (InputDeviceType.Gamepad, "A"),
                         (InputDeviceType.Mouse, ""), (InputDeviceType.Touch, "")
                     })
            {
                TravelController.UseInputDevice(inputDeviceType);
                Assert.That(PromptView.IsButtonShown, Is.True);
                Assert.That(PromptView.ButtonText, Is.EqualTo("Look at the gate"));
                Assert.That(PromptView.Button.Q<InputHint>().ButtonName, Is.EqualTo(buttonName));

                TravelController.Interact();
                Assert.That(PromptView.IsMessageShown, Is.True, inputDeviceType.ToString());
                Assert.That(PromptView.ButtonText, Is.EqualTo("Close"));

                TravelController.Interact();
                Assert.That(PromptView.IsMessageShown, Is.False, inputDeviceType.ToString());
            }

            TravelController.Interact();
            TravelController.Back();
            Assert.That(PromptView.IsMessageShown, Is.False);

            TravelController.Interact();
            WalkTo("crossroads");
            Assert.That(PromptView.IsButtonShown, Is.False);
            yield break;
        }

        [UnityTest]
        public IEnumerator PushingOnTheLockedGateShakesThePadlock()
        {
            WalkTo("crossroads");
            WalkTo("old-gate");

            TravelController.Walk(Vector2.zero, 0.1f);
            TravelController.Walk(Vector2.right, 0.1f);

            Assert.That(WorldMapView.IsPadlockShaking, Is.True);
            Assert.That(WorldMapView.HeroNodeId, Is.EqualTo("old-gate"));
            yield break;
        }

        [UnityTest]
        public IEnumerator TheOpenGateHasNoButtonAndLetsTheHeroThrough()
        {
            WalkTo("crossroads");
            WalkTo("old-gate");

            TravelController.SetGateOpen(true);

            Assert.That(WorldMapView.ShownOpenGateCount, Is.EqualTo(1));
            Assert.That(PromptView.IsButtonShown, Is.False);
            Assert.That(TravelController.ArrowsView.ShownArrowCount, Is.EqualTo(2));
            WalkTo("roads-end");
            yield break;
        }

        [UnityTest]
        public IEnumerator TheHintButtonAndMessageAreInsideAPhonesSafeArea()
        {
            SafeAreaTestScreen.UseIPhone();
            TravelController.UseInputDevice(InputDeviceType.Touch);
            yield return SafeAreaTestScreen.Settle();
            SafeAreaTestScreen.AssertInside(PromptView.ShownHint);

            WalkTo("crossroads");
            WalkTo("old-gate");
            TravelController.Interact();
            yield return SafeAreaTestScreen.Settle();

            SafeAreaTestScreen.AssertInside(PromptView.Button);
            SafeAreaTestScreen.AssertInside(PromptView.Message);
        }

        /// <summary>Walks to a neighbouring node at once, so that no real input can get in between.</summary>
        private void WalkTo(string nodeId)
        {
            var travel = TravelController.Travel;
            TravelController.Walk(Vector2.zero, 0.1f);
            var direction = travel.Exits().Single(exit => exit.DestinationNodeId == nodeId).Direction;
            for (var step = 0; step < 300 && travel.NodeId != nodeId; step++)
                TravelController.Walk(direction, 0.1f);
            Assert.That(travel.NodeId, Is.EqualTo(nodeId));
        }
    }
}
#endif

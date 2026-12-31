#if UNITY_EDITOR
using System.Collections;
using Game.Zones.Controller;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Game.Zones.PlayTests
{
    /// <summary>The zone scene shows the forest's rooms. It is loaded by path, as it is not in the build.</summary>
    public class ForestSceneTests
    {
        private const string ScenePath = "Assets/Game/Scenes/Zone.unity";

        [UnityTest]
        public IEnumerator TheSceneShowsEachOfTheNineRoomsOnItsOwn()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath,
                new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;

            var controller = Object.FindFirstObjectByType<ZoneSceneController>();
            var zoneView = controller.ZoneView;
            Assert.That(controller.Zone.rooms.Length, Is.EqualTo(9));
            Assert.That(zoneView.ShownRoomId, Is.EqualTo(controller.Zone.entranceRoomId));
            for (var roomNumber = 1; roomNumber <= controller.Zone.rooms.Length; roomNumber++)
            {
                controller.ShownRoomNumber = roomNumber;
                yield return null;

                Assert.That(zoneView.ShownRoomId, Is.EqualTo(controller.Zone.rooms[roomNumber - 1].id));
                Assert.That(zoneView.VisibleRoomCount, Is.EqualTo(1));
            }
        }
    }
}
#endif

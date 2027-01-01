#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using Game.Zones.Controller;
using Game.Zones.View;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Game.Zones.PlayTests
{
    /// <summary>Walking in the zone scene, which needs Game > Set up walking in the forest to have been run.</summary>
    public class ZoneWalkTests
    {
        private const string ScenePath = "Assets/Game/Scenes/Zone.unity";

        /// <summary>Walking is done in steps of this many seconds, a quarter of a metre.</summary>
        private const float Step = 0.05f;

        /// <summary>How near a marker the hero must get. A chest stands on its own marker.</summary>
        private const float MarkerReach = 2.5f;

        private InputTestFixture input;
        private Mouse mouse;
        private ZoneSceneController sceneController;
        private ZoneWalkController walkController;

        private ZoneView ZoneView => sceneController.ZoneView;
        private Vector3 Hero => ZoneView.HeroPosition;

        [UnitySetUp]
        public IEnumerator LoadTheScene()
        {
            input = new InputTestFixture();
            input.Setup();
            mouse = InputSystem.AddDevice<Mouse>();
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath,
                new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            sceneController = Object.FindFirstObjectByType<ZoneSceneController>();
            walkController = Object.FindFirstObjectByType<ZoneWalkController>();
        }

        [TearDown]
        public void RestoreInput() => input.TearDown();

        [UnityTest]
        public IEnumerator MovingTheHeldMouseMovesTheTarget()
        {
            yield return Enter(1);
            ZoneView.Hero.Place(Vector3.zero);
            var viewCamera = Object.FindFirstObjectByType<ZoneCamera>().GetComponent<Camera>();

            input.Set(mouse.position, (Vector2)viewCamera.WorldToScreenPoint(new Vector3(-8f, 0f, 0f)),
                queueEventOnly: true);
            input.Press(mouse.leftButton, queueEventOnly: true);
            yield return null;
            Assert.That(ZoneView.Hero.Destination.x, Is.EqualTo(-8f).Within(1f));

            input.Set(mouse.position, (Vector2)viewCamera.WorldToScreenPoint(new Vector3(8f, 0f, 0f)),
                queueEventOnly: true);
            yield return null;
            Assert.That(ZoneView.Hero.Destination.x, Is.EqualTo(8f).Within(1f));

            input.Release(mouse.leftButton, queueEventOnly: true);
            yield return null;
            Assert.That(ZoneView.Hero.IsWalkingToSpot, Is.True);
        }

        [UnityTest]
        public IEnumerator EveryExitAndPlaceOfEveryRoomCanBeReachedOnFoot()
        {
            for (var roomNumber = 1; roomNumber <= sceneController.Zone.rooms.Length; roomNumber++)
            {
                yield return Enter(roomNumber);

                var markers = ZoneView.GetComponentsInChildren<RoomMarker>()
                    .Where(marker => marker.markerType != RoomMarkerType.Puzzle).ToList();
                var exits = markers.Where(marker => marker.markerType == RoomMarkerType.Exit).ToList();
                foreach (var exit in exits)
                foreach (var marker in markers.Where(marker => marker != exit))
                    AssertWalkable(exit, marker, $"room {roomNumber}: {exit.name} to {marker.name}");
            }
        }

        [UnityTest]
        public IEnumerator SteeringIntoWaterAtAnAngleSlidesAlongIt()
        {
            yield return Enter(2);
            ZoneView.Hero.Place(new Vector3(4f, 0f, -3f));

            Steer(new Vector2(1f, 1f), 3f, () => Assert.That(Hero.z, Is.LessThan(2.5f)));

            Assert.That(Hero.x, Is.GreaterThan(10f));
        }

        [UnityTest]
        public IEnumerator TheHeroStaysOutOfTheWaystone()
        {
            yield return Enter(3);
            ZoneView.Hero.Place(new Vector3(0f, 0f, -5.5f));

            Steer(Vector2.up, 2f,
                () => Assert.That(Mathf.Abs(Hero.x) < 0.8f && Mathf.Abs(Hero.z) < 0.55f, Is.False));
        }

        [UnityTest]
        public IEnumerator TheHeroDoesNotWalkOffTheRoom()
        {
            yield return Enter(3);
            foreach (var direction in new[]
                     {
                         new Vector2(1f, 1f), new Vector2(-1f, 1f), new Vector2(1f, -1f), new Vector2(-1f, -1f)
                     })
            {
                Steer(direction, 8f, () =>
                {
                    Assert.That(Mathf.Abs(Hero.x), Is.LessThanOrEqualTo(20f));
                    Assert.That(Mathf.Abs(Hero.z), Is.LessThanOrEqualTo(14f));
                });
                while (walkController.IsChangingRoom)
                    yield return null;
                yield return Enter(3);
            }
        }

        [UnityTest]
        public IEnumerator AClickInTheStreamEndsAtTheNearestPlaceOnABank()
        {
            yield return Enter(2);
            ZoneView.Hero.Place(new Vector3(8f, 0f, -3f));
            var spot = new Vector3(8f, 0f, 3.8f);

            walkController.WalkTo(spot);
            FinishWalkToSpot();

            Assert.That(Vector2.Distance(new Vector2(Hero.x, Hero.z), new Vector2(spot.x, spot.z)),
                Is.LessThan(3.5f));
            Assert.That(Mathf.Abs(Hero.z - spot.z), Is.GreaterThan(1.5f));
        }

        [UnityTest]
        public IEnumerator SteeringEndsAWalkToASpot()
        {
            yield return Enter(1);
            ZoneView.Hero.Place(Vector3.zero);
            walkController.WalkTo(new Vector3(-8f, 0f, 0f));
            Assert.That(ZoneView.Hero.IsWalkingToSpot, Is.True);

            walkController.Walk(Vector2.right, Step);

            Assert.That(ZoneView.Hero.IsWalkingToSpot, Is.False);
        }

        [UnityTest]
        public IEnumerator WalkingOffAPathArrivesInsideTheNextRoom()
        {
            yield return Enter(1);
            ZoneView.Hero.Place(new Vector3(-16f, 0f, 0f));

            Steer(Vector2.left, 1f, () => { });
            Assert.That(walkController.IsChangingRoom, Is.True);
            while (walkController.IsChangingRoom)
                yield return null;

            Assert.That(ZoneView.ShownRoomId, Is.EqualTo("stream-crossing"));
            Assert.That(sceneController.ShownRoomNumber, Is.EqualTo(2));
            Assert.That(Hero.x, Is.EqualTo(16f).Within(0.5f));
            Assert.That(Hero.z, Is.EqualTo(0f).Within(0.5f));
        }

        [UnityTest]
        public IEnumerator TheWayToTheWorldMapOnlyStopsTheHero()
        {
            yield return Enter(1);
            ZoneView.Hero.Place(new Vector3(16f, 0f, 0f));

            Steer(Vector2.right, 2f, () => Assert.That(Hero.x, Is.LessThanOrEqualTo(20f)));
            // The banner beside the path is not in the way.
            Assert.That(Hero.x, Is.GreaterThan(18f));

            Assert.That(walkController.IsChangingRoom, Is.False);
            Assert.That(ZoneView.ShownRoomId, Is.EqualTo("forest-edge"));
        }

        [UnityTest]
        public IEnumerator TheWorldMapIsNamedOnlyWhereThereIsAWayToItAndNotDuringTheFade()
        {
            yield return Enter(2);
            yield return null;
            Assert.That(walkController.ExitNameView.IsShown, Is.False);

            yield return Enter(1);
            yield return null;
            Assert.That(walkController.ExitNameView.IsShown, Is.True);

            ZoneView.Hero.Place(new Vector3(-16f, 0f, 0f));
            Steer(Vector2.left, 1f, () => { });
            yield return null;
            Assert.That(walkController.IsChangingRoom, Is.True);
            Assert.That(walkController.ExitNameView.IsShown, Is.False);
        }

        [UnityTest]
        public IEnumerator TheCameraStandsStillInTodaysRoomsAndFollowsInALargerOne()
        {
            yield return Enter(1);
            var zoneCamera = Object.FindFirstObjectByType<ZoneCamera>();
            var start = zoneCamera.transform.position;
            ZoneView.Hero.Place(new Vector3(10f, 0f, 0f));
            yield return null;
            Assert.That(zoneCamera.transform.position, Is.EqualTo(start));

            zoneCamera.Follow(ZoneView.Hero.transform, new Vector2(72f, 46f));

            Assert.That(zoneCamera.Pan.x, Is.EqualTo(Hero.x).Within(0.01f));
            Assert.That(zoneCamera.transform.position.x, Is.EqualTo(Hero.x).Within(0.01f));
        }

        private IEnumerator Enter(int roomNumber)
        {
            sceneController.ShownRoomNumber = roomNumber;
            yield return null;
        }

        private void Steer(Vector2 direction, float seconds, Action check)
        {
            for (var passed = 0f; passed < seconds && !walkController.IsChangingRoom; passed += Step)
            {
                walkController.Walk(direction.normalized, Step);
                check();
            }
        }

        private void FinishWalkToSpot()
        {
            for (var step = 0; step < 1000 && ZoneView.Hero.IsWalkingToSpot; step++)
                walkController.Walk(Vector2.zero, Step);
            Assert.That(ZoneView.Hero.IsWalkingToSpot, Is.False);
        }

        private static void AssertWalkable(RoomMarker from, RoomMarker to, string message)
        {
            Assert.That(NavMesh.SamplePosition(from.transform.position, out var start, MarkerReach, NavMesh.AllAreas),
                Is.True, message);
            Assert.That(NavMesh.SamplePosition(to.transform.position, out var end, MarkerReach, NavMesh.AllAreas),
                Is.True, message);
            var path = new NavMeshPath();
            NavMesh.CalculatePath(start.position, end.position, NavMesh.AllAreas, path);
            Assert.That(path.status, Is.EqualTo(NavMeshPathStatus.PathComplete), message);
        }
    }
}
#endif

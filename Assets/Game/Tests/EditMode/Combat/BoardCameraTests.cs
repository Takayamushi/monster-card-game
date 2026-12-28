using Game.Combat.View;
using NUnit.Framework;
using UnityEngine;

namespace Game.Combat.Tests
{
    /// <summary>The camera follows the view settings, and its starting values show the whole board.</summary>
    public class BoardCameraTests
    {
        private const float Tolerance = 0.001f;

        private BoardViewSettings boardViewSettings;
        private BoardCamera boardCamera;

        [SetUp]
        public void CreateCamera()
        {
            boardViewSettings = ScriptableObject.CreateInstance<BoardViewSettings>();
            boardCamera = new GameObject("Camera", typeof(Camera)).AddComponent<BoardCamera>();
            boardCamera.BoardViewSettings = boardViewSettings;
        }

        [TearDown]
        public void DestroyCamera()
        {
            Object.DestroyImmediate(boardCamera.gameObject);
            Object.DestroyImmediate(boardViewSettings);
        }

        [TestCase(16f / 9f)]
        [TestCase(16f / 10f)]
        [TestCase(21f / 9f)]
        [TestCase(4f / 3f)]
        public void StartingValuesShowTheWholeBoardAboveTheHand(float aspectRatio)
        {
            boardCamera.Camera.aspect = aspectRatio;
            boardCamera.Apply();

            foreach (var corner in BoardLayout.Corners(7, 7))
            {
                var seen = boardCamera.Camera.WorldToViewportPoint(corner);
                Assert.That(seen.x, Is.InRange(0.05f, 0.95f));
                Assert.That(seen.y, Is.InRange(0.2f - Tolerance, 0.88f + Tolerance));
            }
        }

        [TestCase(16f / 9f)]
        [TestCase(16f / 10f)]
        [TestCase(21f / 9f)]
        [TestCase(4f / 3f)]
        public void FittingKeepsTheWholeBoardBetweenTheTwoEdges(float aspectRatio)
        {
            boardCamera.Camera.aspect = aspectRatio;

            boardCamera.FitBetween(0.22f, 0.73f, 7, 7);

            foreach (var corner in BoardLayout.Corners(7, 7))
            {
                var seen = boardCamera.Camera.WorldToViewportPoint(corner);
                Assert.That(seen.x, Is.InRange(0.22f - Tolerance, 0.73f + Tolerance));
            }
        }

        [TestCase(35f, 0f)]
        [TestCase(55f, 30f)]
        [TestCase(80f, -45f)]
        public void AnglesTurnTheCameraWithoutMovingItCloser(float pitch, float yaw)
        {
            boardCamera.Apply();
            var distanceBefore = boardCamera.transform.position.magnitude;
            var middleBefore = boardCamera.Camera.WorldToViewportPoint(Vector3.zero);

            boardViewSettings.cameraPitch = pitch;
            boardViewSettings.cameraYaw = yaw;
            boardCamera.Apply();
            var middle = boardCamera.Camera.WorldToViewportPoint(Vector3.zero);

            Assert.That(boardCamera.transform.position.magnitude, Is.EqualTo(distanceBefore).Within(Tolerance));
            Assert.That(middle.x, Is.EqualTo(middleBefore.x).Within(Tolerance));
            Assert.That(middle.y, Is.EqualTo(middleBefore.y).Within(Tolerance));
        }

        [Test]
        public void DistanceSetsHowFarTheCameraIs()
        {
            boardViewSettings.cameraDistance = 30f;
            boardCamera.Apply();

            var alongTheView = Vector3.Dot(-boardCamera.transform.position, boardCamera.transform.forward);
            Assert.That(alongTheView, Is.EqualTo(30f).Within(Tolerance));
        }

        [Test]
        public void CameraMatchesTheViewSettings()
        {
            boardViewSettings.cameraPitch = 48f;
            boardViewSettings.cameraYaw = 20f;
            boardViewSettings.cameraFieldOfView = 35f;
            boardCamera.Apply();

            Assert.That(boardCamera.transform.eulerAngles.x, Is.EqualTo(48f).Within(Tolerance));
            Assert.That(boardCamera.transform.eulerAngles.y, Is.EqualTo(340f).Within(Tolerance));
            Assert.That(boardCamera.Camera.fieldOfView, Is.EqualTo(35f).Within(Tolerance));
        }

        [Test]
        public void TheCameraIsTurnedTowardsTheLastColumn()
        {
            boardCamera.Apply();
            var viewCamera = boardCamera.Camera;
            Vector3 Seen(int column, int row) => viewCamera.WorldToViewportPoint(
                BoardLayout.SquareCentre(new Vector2Int(column, row), 7, 7));

            // A row further away is up and to the right; a column towards G is down and to the right.
            Assert.That(Seen(1, 2).x, Is.GreaterThan(Seen(1, 1).x));
            Assert.That(Seen(1, 2).y, Is.GreaterThan(Seen(1, 1).y));
            Assert.That(Seen(2, 1).x, Is.GreaterThan(Seen(1, 1).x));
            Assert.That(Seen(2, 1).y, Is.LessThan(Seen(1, 1).y));
        }
    }
}

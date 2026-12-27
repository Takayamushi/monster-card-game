using System.Linq;
using Game.Combat.View;
using NUnit.Framework;
using UnityEngine;

namespace Game.Combat.Tests
{
    /// <summary>The camera keeps the board inside the margins and follows the view settings.</summary>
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
        public void WholeBoardStaysInsideTheMargins(float aspectRatio)
        {
            boardCamera.Camera.aspect = aspectRatio;
            boardCamera.Frame(7, 7);

            var seen = BoardLayout.Corners(7, 7).Select(boardCamera.Camera.WorldToViewportPoint).ToArray();
            var left = seen.Min(point => point.x);
            var right = seen.Max(point => point.x);
            var bottom = seen.Min(point => point.y);
            var top = seen.Max(point => point.y);
            var side = boardViewSettings.marginAtEachSide;

            Assert.That(left, Is.GreaterThanOrEqualTo(side - Tolerance));
            Assert.That(right, Is.LessThanOrEqualTo(1f - side + Tolerance));
            Assert.That(bottom, Is.GreaterThanOrEqualTo(boardViewSettings.marginBelow - Tolerance));
            Assert.That(top, Is.LessThanOrEqualTo(1f - boardViewSettings.marginAbove + Tolerance));

            // As large as it can be: it touches the margins one way or the other.
            var fillsAcross = right - left >= 1f - side * 2f - Tolerance;
            var fillsUpAndDown = top - bottom
                >= 1f - boardViewSettings.marginAbove - boardViewSettings.marginBelow - Tolerance;
            Assert.That(fillsAcross || fillsUpAndDown);
        }

        [Test]
        public void CameraMatchesTheViewSettings()
        {
            boardViewSettings.cameraPitch = 48f;
            boardViewSettings.cameraYaw = 20f;
            boardViewSettings.cameraFieldOfView = 35f;
            boardCamera.Frame(7, 7);

            Assert.That(boardCamera.transform.eulerAngles.x, Is.EqualTo(48f).Within(Tolerance));
            Assert.That(boardCamera.transform.eulerAngles.y, Is.EqualTo(340f).Within(Tolerance));
            Assert.That(boardCamera.Camera.fieldOfView, Is.EqualTo(35f).Within(Tolerance));
        }

        [Test]
        public void TheCameraIsTurnedTowardsTheLastColumn()
        {
            boardCamera.Frame(7, 7);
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

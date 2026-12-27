using UnityEngine;

namespace Game.Combat.View
{
    /// <summary>Applies the view settings to the camera, every frame so that edits show at once.</summary>
    [RequireComponent(typeof(Camera))]
    public class BoardCamera : MonoBehaviour
    {
        [SerializeField] private BoardViewSettings boardViewSettings;

        private Vector3[] boardCorners;

        public BoardViewSettings BoardViewSettings
        {
            get => boardViewSettings;
            set => boardViewSettings = value;
        }

        public Camera Camera => GetComponent<Camera>();

        /// <summary>Points the camera at a board of this many squares.</summary>
        public void Frame(int gridWidth, int gridHeight)
        {
            boardCorners = BoardLayout.Corners(gridWidth, gridHeight);
            Apply();
        }

        public void Apply()
        {
            if (boardCorners == null || boardViewSettings == null)
                return;

            var viewCamera = Camera;
            viewCamera.fieldOfView = boardViewSettings.cameraFieldOfView;
            viewCamera.clearFlags = CameraClearFlags.SolidColor;
            viewCamera.backgroundColor = boardViewSettings.backgroundColor;
            transform.SetPositionAndRotation(
                BoardCameraFit.Position(boardCorners, boardViewSettings, viewCamera.aspect),
                BoardCameraFit.Rotation(boardViewSettings));
        }

        private void LateUpdate() => Apply();
    }
}

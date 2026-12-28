using UnityEngine;

namespace Game.Combat.View
{
    /// <summary>Applies the view settings to the camera, every frame so that edits show at once.</summary>
    [RequireComponent(typeof(Camera))]
    public class BoardCamera : MonoBehaviour
    {
        [SerializeField] private BoardViewSettings boardViewSettings;

        private Vector3[] fittedCorners;
        private float fittedLeftShare;
        private float fittedRightShare;

        public BoardViewSettings BoardViewSettings
        {
            get => boardViewSettings;
            set => boardViewSettings = value;
        }

        public Camera Camera => GetComponent<Camera>();

        /// <summary>
        /// Keeps the board between two shares of the screen width, stepping back from the set distance when it does
        /// not fit there.
        /// </summary>
        public void FitBetween(float leftShare, float rightShare, int gridWidth, int gridHeight)
        {
            fittedLeftShare = leftShare;
            fittedRightShare = rightShare;
            fittedCorners = BoardLayout.Corners(gridWidth, gridHeight);
            Apply();
        }

        /// <summary>Points the camera at the board.</summary>
        public void Apply()
        {
            if (boardViewSettings == null)
                return;

            var viewCamera = Camera;
            viewCamera.fieldOfView = boardViewSettings.cameraFieldOfView;
            viewCamera.clearFlags = CameraClearFlags.SolidColor;
            viewCamera.backgroundColor = boardViewSettings.backgroundColor;
            var position = fittedCorners == null
                ? BoardCameraOrbit.Position(boardViewSettings)
                : BoardCameraOrbit.FittedPosition(boardViewSettings, viewCamera.aspect, fittedLeftShare,
                    fittedRightShare, fittedCorners);
            transform.SetPositionAndRotation(position, BoardCameraOrbit.Rotation(boardViewSettings));
        }

        private void LateUpdate() => Apply();
    }
}

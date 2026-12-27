using UnityEngine;

namespace Game.Combat.View
{
    /// <summary>Applies the view settings to the camera, every frame so that edits show at once.</summary>
    [RequireComponent(typeof(Camera))]
    public class BoardCamera : MonoBehaviour
    {
        [SerializeField] private BoardViewSettings boardViewSettings;

        public BoardViewSettings BoardViewSettings
        {
            get => boardViewSettings;
            set => boardViewSettings = value;
        }

        public Camera Camera => GetComponent<Camera>();

        /// <summary>Points the camera at the board.</summary>
        public void Apply()
        {
            if (boardViewSettings == null)
                return;

            var viewCamera = Camera;
            viewCamera.fieldOfView = boardViewSettings.cameraFieldOfView;
            viewCamera.clearFlags = CameraClearFlags.SolidColor;
            viewCamera.backgroundColor = boardViewSettings.backgroundColor;
            transform.SetPositionAndRotation(BoardCameraOrbit.Position(boardViewSettings),
                BoardCameraOrbit.Rotation(boardViewSettings));
        }

        private void LateUpdate() => Apply();
    }
}

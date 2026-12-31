using UnityEngine;

namespace Game.Zones.View
{
    /// <summary>Looks down on the room at a fixed angle and shows all of it on every screen shape.</summary>
    [RequireComponent(typeof(Camera))]
    public class ZoneCamera : MonoBehaviour
    {
        /// <summary>The screen shape the field of view is given for.</summary>
        private const float ReferenceAspect = 16f / 9f;

        [SerializeField] private ZoneViewSettings zoneViewSettings;

        /// <summary>Set by the scene builder.</summary>
        public void Connect(ZoneViewSettings settings)
        {
            zoneViewSettings = settings;
            Apply();
        }

        public void Apply()
        {
            if (zoneViewSettings == null)
                return;

            var viewCamera = GetComponent<Camera>();
            viewCamera.orthographic = false;
            viewCamera.fieldOfView = VerticalFieldOfView(zoneViewSettings.fieldOfView, viewCamera.aspect);
            viewCamera.clearFlags = CameraClearFlags.SolidColor;
            viewCamera.backgroundColor = zoneViewSettings.backgroundColor;

            var rotation = Quaternion.Euler(zoneViewSettings.cameraPitch, 0f, 0f);
            var position = zoneViewSettings.lookAtOffset
                           - rotation * Vector3.forward * zoneViewSettings.cameraDistance;
            transform.SetPositionAndRotation(position, rotation);
        }

        private static float VerticalFieldOfView(float referenceFieldOfView, float aspect)
        {
            if (aspect >= ReferenceAspect)
                return referenceFieldOfView;

            var halfHeight = Mathf.Tan(referenceFieldOfView * 0.5f * Mathf.Deg2Rad);
            return 2f * Mathf.Atan(halfHeight * ReferenceAspect / aspect) * Mathf.Rad2Deg;
        }

        private void LateUpdate() => Apply();
    }
}

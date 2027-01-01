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

        private Transform followed;
        private Vector2 roomSize;
        private Vector2 pan;
        private Vector2 panSpeed;

        /// <summary>How far the camera has moved from the middle of the room, in metres, with y north.</summary>
        public Vector2 Pan => pan;

        /// <summary>Follows an object in a room of this size, centred on the origin. It starts there at once.</summary>
        public void Follow(Transform target, Vector2 size)
        {
            followed = target;
            roomSize = size;
            SnapToTarget();
        }

        /// <summary>Goes to where it belongs without moving there softly.</summary>
        public void SnapToTarget()
        {
            pan = TargetPan();
            panSpeed = Vector2.zero;
            Apply();
        }

        /// <summary>
        /// The pan that keeps the focus in the middle without showing more past an edge than a framed room does.
        /// </summary>
        public static Vector2 PanFor(Vector2 focus, Vector2 size, Vector2 framedArea)
        {
            var limit = Vector2.Max((size - framedArea) * 0.5f, Vector2.zero);
            return new Vector2(Mathf.Clamp(focus.x, -limit.x, limit.x), Mathf.Clamp(focus.y, -limit.y, limit.y));
        }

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
            var position = zoneViewSettings.lookAtOffset + new Vector3(pan.x, 0f, pan.y)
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

        private Vector2 TargetPan() => followed == null || zoneViewSettings == null
            ? Vector2.zero
            : PanFor(new Vector2(followed.position.x, followed.position.z), roomSize, zoneViewSettings.framedArea);

        private void LateUpdate()
        {
            if (zoneViewSettings != null)
            {
                var target = TargetPan();
                pan = zoneViewSettings.followSeconds > 0f && Application.isPlaying
                    ? Vector2.SmoothDamp(pan, target, ref panSpeed, zoneViewSettings.followSeconds)
                    : target;
            }

            Apply();
        }
    }
}

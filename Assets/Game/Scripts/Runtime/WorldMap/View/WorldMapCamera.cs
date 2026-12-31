using UnityEngine;

namespace Game.WorldMap.View
{
    /// <summary>Looks straight at the flat map and fits it to the shape of the screen.</summary>
    [RequireComponent(typeof(Camera))]
    public class WorldMapCamera : MonoBehaviour
    {
        private const float Distance = 10f;

        [SerializeField] private WorldMapViewSettings worldMapViewSettings;

        public Camera Camera => GetComponent<Camera>();

        /// <summary>Set by the scene builder.</summary>
        public void Connect(WorldMapViewSettings settings)
        {
            worldMapViewSettings = settings;
            Apply();
        }

        /// <summary>
        /// Shows the whole height of the area, or its whole width when the screen is narrower than the area. Wider
        /// screens show more land at the sides.
        /// </summary>
        public void Apply()
        {
            if (worldMapViewSettings == null)
                return;

            var viewCamera = Camera;
            var area = worldMapViewSettings.alwaysShownArea;
            viewCamera.orthographic = true;
            viewCamera.orthographicSize = Mathf.Max(area.y, area.x / viewCamera.aspect) * 0.5f;
            viewCamera.clearFlags = CameraClearFlags.SolidColor;
            viewCamera.backgroundColor = worldMapViewSettings.landColor;
            transform.SetPositionAndRotation(new Vector3(0f, 0f, -Distance), Quaternion.identity);
        }

        private void LateUpdate() => Apply();
    }
}

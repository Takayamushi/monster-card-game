using UnityEngine;

namespace Game.Zones.View
{
    /// <summary>How a zone is looked at. Edit the asset in the Inspector; it applies while the game runs.</summary>
    public class ZoneViewSettings : ScriptableObject
    {
        [Tooltip("How steeply the camera looks down, in degrees")]
        [Range(10f, 90f)] public float cameraPitch = 46f;

        [Tooltip("From the camera to the point it looks at, in metres")]
        [Range(10f, 150f)] public float cameraDistance = 52f;

        [Tooltip("Upwards, on a 16:9 screen. Narrower screens show more above and below, so no side is cut off")]
        [Range(10f, 90f)] public float fieldOfView = 32f;

        [Tooltip("The point the camera looks at, from the middle of the room")]
        public Vector3 lookAtOffset = new Vector3(0f, 0f, 0.5f);

        public Color backgroundColor = new Color32(0x17, 0x19, 0x2B, 0xFF);
    }
}

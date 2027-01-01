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

        [Tooltip("How much of a room the camera frames, in metres from west to east and south to north. In a larger "
                 + "room it follows the hero and stops at the edges")]
        public Vector2 framedArea = new Vector2(40f, 28f);

        [Tooltip("How softly the camera follows: about the seconds it takes to catch up. 0 follows at once")]
        [Range(0f, 2f)] public float followSeconds = 0.25f;

        [Tooltip("In metres a second, for every control")]
        [Range(1f, 15f)] public float walkingSpeed = 5f;

        [Tooltip("Seconds to darken the screen between rooms, and the same again to clear it")]
        [Range(0f, 2f)] public float fadeSeconds = 0.25f;

        public Color backgroundColor = new Color32(0x17, 0x19, 0x2B, 0xFF);
    }
}

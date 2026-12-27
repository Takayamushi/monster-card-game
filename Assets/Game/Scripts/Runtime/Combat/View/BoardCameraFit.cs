using System.Collections.Generic;
using UnityEngine;

namespace Game.Combat.View
{
    /// <summary>Works out where the camera goes so that the board fits inside the margins.</summary>
    public static class BoardCameraFit
    {
        public static Quaternion Rotation(BoardViewSettings boardViewSettings) =>
            Quaternion.Euler(boardViewSettings.cameraPitch, -boardViewSettings.cameraYaw, 0f);

        /// <summary>
        /// The closest camera position, at the settings' angle and field of view, from which every point is inside
        /// the margins.
        /// </summary>
        public static Vector3 Position(IReadOnlyList<Vector3> points, BoardViewSettings boardViewSettings,
            float aspectRatio)
        {
            var rotation = Rotation(boardViewSettings);
            var tangentUp = Mathf.Tan(boardViewSettings.cameraFieldOfView * 0.5f * Mathf.Deg2Rad);
            var tangentAcross = tangentUp * aspectRatio;

            // The slopes, seen from the camera, of the four lines that the points must stay between.
            var left = (-1f + 2f * boardViewSettings.marginAtEachSide) * tangentAcross;
            var right = (1f - 2f * boardViewSettings.marginAtEachSide) * tangentAcross;
            var bottom = (-1f + 2f * boardViewSettings.marginBelow) * tangentUp;
            var top = (1f - 2f * boardViewSettings.marginAbove) * tangentUp;

            float rightmost = float.MinValue, leftmost = float.MaxValue;
            float topmost = float.MinValue, bottommost = float.MaxValue;
            foreach (var point in points)
            {
                var seen = Quaternion.Inverse(rotation) * point;
                rightmost = Mathf.Max(rightmost, seen.x - right * seen.z);
                leftmost = Mathf.Min(leftmost, seen.x - left * seen.z);
                topmost = Mathf.Max(topmost, seen.y - top * seen.z);
                bottommost = Mathf.Min(bottommost, seen.y - bottom * seen.z);
            }

            // How far forward the camera can be before the points no longer fit across or up and down.
            var depth = Mathf.Min((leftmost - rightmost) / (right - left), (bottommost - topmost) / (top - bottom));
            var across = (rightmost + right * depth + leftmost + left * depth) * 0.5f;
            var up = (topmost + top * depth + bottommost + bottom * depth) * 0.5f;
            return rotation * new Vector3(across, up, depth);
        }
    }
}

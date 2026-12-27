using UnityEngine;

namespace Game.Combat.View
{
    /// <summary>
    /// Where the camera is: circling the middle of the board at the set distance, so that changing an angle never
    /// moves it closer or further.
    /// </summary>
    public static class BoardCameraOrbit
    {
        public static Quaternion Rotation(BoardViewSettings boardViewSettings) =>
            Quaternion.Euler(boardViewSettings.cameraPitch, -boardViewSettings.cameraYaw, 0f);

        /// <summary>
        /// The distance is measured along the view. The camera is also slid down its own up direction, which puts
        /// the middle of the board at the set height on screen whatever the angles are.
        /// </summary>
        public static Vector3 Position(BoardViewSettings boardViewSettings)
        {
            var viewHeight = 2f * boardViewSettings.cameraDistance
                * Mathf.Tan(boardViewSettings.cameraFieldOfView * 0.5f * Mathf.Deg2Rad);
            var down = (boardViewSettings.boardHeightOnScreen - 0.5f) * viewHeight;
            return Rotation(boardViewSettings) * new Vector3(0f, -down, -boardViewSettings.cameraDistance);
        }
    }
}

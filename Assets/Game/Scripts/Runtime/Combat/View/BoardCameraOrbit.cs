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
        /// The middle can be raised from that height by a share of the screen height.
        /// </summary>
        public static Vector3 Position(BoardViewSettings boardViewSettings, float raisedShare = 0f) =>
            Position(boardViewSettings, boardViewSettings.cameraDistance, 0f, raisedShare);

        /// <summary>
        /// Where the camera is so that the corners appear between two shares of the screen width: slid sideways to
        /// the middle of that part, and further back than the set distance only when they do not fit.
        /// </summary>
        public static Vector3 FittedPosition(BoardViewSettings boardViewSettings, float aspect, float leftShare,
            float rightShare, Vector3[] corners)
        {
            // A point shows at 0.5 + (x - slide) / (depth * widthPerDepth) across the screen.
            var widthPerDepth = 2f * Mathf.Tan(boardViewSettings.cameraFieldOfView * 0.5f * Mathf.Deg2Rad) * aspect;
            var toCamera = Quaternion.Inverse(Rotation(boardViewSettings));
            var lowestSlide = float.MinValue;
            var highestSlide = float.MaxValue;
            foreach (var corner in corners)
            {
                var seen = toCamera * corner;
                var width = (seen.z + boardViewSettings.cameraDistance) * widthPerDepth;
                lowestSlide = Mathf.Max(lowestSlide, seen.x - (rightShare - 0.5f) * width);
                highestSlide = Mathf.Min(highestSlide, seen.x - (leftShare - 0.5f) * width);
            }

            var stepBack = Mathf.Max(0f,
                (lowestSlide - highestSlide) / ((rightShare - leftShare) * widthPerDepth));
            lowestSlide -= (rightShare - 0.5f) * widthPerDepth * stepBack;
            highestSlide -= (leftShare - 0.5f) * widthPerDepth * stepBack;
            return Position(boardViewSettings, boardViewSettings.cameraDistance + stepBack,
                (lowestSlide + highestSlide) * 0.5f, 0f);
        }

        private static Vector3 Position(BoardViewSettings boardViewSettings, float distance, float slide,
            float raisedShare)
        {
            var viewHeight = 2f * distance * Mathf.Tan(boardViewSettings.cameraFieldOfView * 0.5f * Mathf.Deg2Rad);
            var down = (boardViewSettings.boardHeightOnScreen + raisedShare - 0.5f) * viewHeight;
            return Rotation(boardViewSettings) * new Vector3(slide, -down, -distance);
        }
    }
}

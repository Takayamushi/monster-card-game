using UnityEngine;

namespace Game.Combat.View
{
    /// <summary>Where the squares of the board are in the world. The board is centred on the origin.</summary>
    public static class BoardLayout
    {
        /// <summary>The art style guide makes one square 2 metres.</summary>
        public const float SquareSize = 2f;

        public const float FrameWidth = 0.5f;
        public const float FrameDepth = 0.45f;

        /// <summary>The middle of the top of a square. Columns run along x and rows along z, both from 1.</summary>
        public static Vector3 SquareCentre(Vector2Int square, int gridWidth, int gridHeight) => new Vector3(
            (square.x - (gridWidth + 1) * 0.5f) * SquareSize, 0f, (square.y - (gridHeight + 1) * 0.5f) * SquareSize);

        /// <summary>The eight corners of the board and its frame.</summary>
        public static Vector3[] Corners(int gridWidth, int gridHeight)
        {
            var halfWidth = gridWidth * SquareSize * 0.5f + FrameWidth;
            var halfLength = gridHeight * SquareSize * 0.5f + FrameWidth;
            var corners = new Vector3[8];
            for (var index = 0; index < corners.Length; index++)
            {
                corners[index] = new Vector3((index & 1) == 0 ? -halfWidth : halfWidth,
                    (index & 2) == 0 ? -FrameDepth : 0f, (index & 4) == 0 ? -halfLength : halfLength);
            }

            return corners;
        }
    }
}

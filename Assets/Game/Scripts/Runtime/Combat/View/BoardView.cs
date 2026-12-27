using UnityEngine;

namespace Game.Combat.View
{
    /// <summary>Draws the squares and the frame.</summary>
    public static class BoardView
    {
        private const float Gap = 0.1f;
        private const float TileHeight = 0.05f;

        public static GameObject Build(Transform parent, int gridWidth, int gridHeight,
            BoardViewSettings boardViewSettings, PlainShapeBuilder plainShapeBuilder)
        {
            var board = new GameObject("Board");
            board.transform.SetParent(parent, false);

            var frameSize = new Vector3(gridWidth * BoardLayout.SquareSize + BoardLayout.FrameWidth * 2f,
                BoardLayout.FrameDepth - TileHeight,
                gridHeight * BoardLayout.SquareSize + BoardLayout.FrameWidth * 2f);
            plainShapeBuilder.AddBox(board.transform, "Frame", boardViewSettings.frameColor,
                new Vector3(0f, -BoardLayout.FrameDepth, 0f), frameSize);

            var tileSize = new Vector3(BoardLayout.SquareSize - Gap, TileHeight, BoardLayout.SquareSize - Gap);
            for (var column = 1; column <= gridWidth; column++)
            {
                for (var row = 1; row <= gridHeight; row++)
                {
                    var color = (column + row) % 2 == 0
                        ? boardViewSettings.darkSquareColor
                        : boardViewSettings.lightSquareColor;
                    var centre = BoardLayout.SquareCentre(new Vector2Int(column, row), gridWidth, gridHeight);
                    plainShapeBuilder.AddBox(board.transform, $"Square {column},{row}", color,
                        centre + Vector3.down * TileHeight, tileSize);
                }
            }

            return board;
        }
    }
}

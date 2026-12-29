using UnityEngine;
using UnityEngine.Rendering;

namespace Game.Combat.View
{
    /// <summary>Draws the lit squares, brackets and outlines on the board, under the pieces.</summary>
    internal class AimGroundView
    {
        private const float LitSize = 1.7f;
        private const float AimedSize = 1.8f;
        private const float EdgeWidth = 0.07f;
        private const float AimedEdgeWidth = 0.14f;
        private const float DotDiameter = 0.32f;
        private const float BracketSize = 1.8f;
        private const float BracketLength = 0.5f;
        private const float BracketWidth = 0.11f;
        private const float DashCount = 4;
        private const float Thickness = 0.006f;
        private const float FillHeight = 0.006f;
        private const float LineHeight = 0.014f;
        private const float LitShare = 0.25f;
        private const float AimedShare = 0.5f;

        private readonly BoardViewSettings boardViewSettings;
        private readonly PlainShapeBuilder plainShapeBuilder;
        private readonly Vector2Int gridSize;

        private GameObject shown;

        internal AimGroundView(BoardViewSettings boardViewSettings, Vector2Int gridSize)
        {
            this.boardViewSettings = boardViewSettings;
            this.gridSize = gridSize;
            plainShapeBuilder = new PlainShapeBuilder(boardViewSettings);
        }

        internal void Show(Transform parent, AimPicture aimPicture)
        {
            Clear();
            shown = new GameObject("Aim marks");
            shown.transform.SetParent(parent, false);
            var lineColor = boardViewSettings.previewLineColor;

            foreach (var square in aimPicture.LitSquares)
            {
                if (square == aimPicture.AimedSquare)
                    continue;
                AddFill(square, LitShare);
                AddOutline(square, LitSize, EdgeWidth, lineColor);
                plainShapeBuilder.AddDisc(shown.transform, "Dot", lineColor,
                    Centre(square) + Vector3.up * LineHeight,
                    new Vector3(DotDiameter, Thickness, DotDiameter));
            }

            foreach (var square in aimPicture.BracketSquares)
            {
                if (square != aimPicture.AimedSquare)
                    AddBrackets(square);
            }

            if (aimPicture.OpenSquare.HasValue)
                AddOutline(aimPicture.OpenSquare.Value, AimedSize, EdgeWidth, lineColor);
            if (aimPicture.AimedSquare.HasValue)
            {
                AddFill(aimPicture.AimedSquare.Value, AimedShare);
                AddOutline(aimPicture.AimedSquare.Value, AimedSize, AimedEdgeWidth, lineColor);
            }

            if (aimPicture.RefusedSquare.HasValue)
                AddDashedOutline(aimPicture.RefusedSquare.Value);

            foreach (var meshRenderer in shown.GetComponentsInChildren<MeshRenderer>())
            {
                meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
                meshRenderer.receiveShadows = false;
            }
        }

        internal void Clear()
        {
            if (shown == null)
                return;
            shown.SetActive(false);
            if (Application.isPlaying)
                Object.Destroy(shown);
            else
                Object.DestroyImmediate(shown);
            shown = null;
        }

        internal void Dispose()
        {
            Clear();
            plainShapeBuilder.Dispose();
        }

        private void AddFill(Vector2Int square, float lineShare)
        {
            var squareColor = (square.x + square.y) % 2 == 0
                ? boardViewSettings.darkSquareColor
                : boardViewSettings.lightSquareColor;
            plainShapeBuilder.AddBox(shown.transform, "Fill",
                Color.Lerp(squareColor, boardViewSettings.previewLineColor, lineShare),
                Centre(square) + Vector3.up * FillHeight, new Vector3(LitSize, Thickness, LitSize));
        }

        private void AddOutline(Vector2Int square, float size, float width, Color color)
        {
            var centre = Centre(square) + Vector3.up * LineHeight;
            var half = (size - width) * 0.5f;
            foreach (var side in new[] { -1f, 1f })
            {
                AddEdge(centre + new Vector3(0f, 0f, side * half), new Vector3(size, Thickness, width), color);
                AddEdge(centre + new Vector3(side * half, 0f, 0f), new Vector3(width, Thickness, size), color);
            }
        }

        private void AddDashedOutline(Vector2Int square)
        {
            var centre = Centre(square) + Vector3.up * LineHeight;
            var half = (AimedSize - EdgeWidth) * 0.5f;
            var step = AimedSize / DashCount;
            var color = boardViewSettings.previewLineColor;
            for (var dash = 0; dash < DashCount; dash++)
            {
                var along = -AimedSize * 0.5f + step * (dash + 0.5f);
                foreach (var side in new[] { -1f, 1f })
                {
                    AddEdge(centre + new Vector3(along, 0f, side * half),
                        new Vector3(step * 0.6f, Thickness, EdgeWidth), color);
                    AddEdge(centre + new Vector3(side * half, 0f, along),
                        new Vector3(EdgeWidth, Thickness, step * 0.6f), color);
                }
            }
        }

        private void AddBrackets(Vector2Int square)
        {
            var centre = Centre(square) + Vector3.up * LineHeight;
            var color = boardViewSettings.previewLineColor;
            var corner = BracketSize * 0.5f;
            foreach (var sideX in new[] { -1f, 1f })
            {
                foreach (var sideZ in new[] { -1f, 1f })
                {
                    AddEdge(centre + new Vector3(sideX * (corner - BracketLength * 0.5f), 0f, sideZ * corner),
                        new Vector3(BracketLength, Thickness, BracketWidth), color);
                    AddEdge(centre + new Vector3(sideX * corner, 0f, sideZ * (corner - BracketLength * 0.5f)),
                        new Vector3(BracketWidth, Thickness, BracketLength), color);
                }
            }
        }

        private void AddEdge(Vector3 position, Vector3 size, Color color) =>
            plainShapeBuilder.AddBox(shown.transform, "Edge", color, position, size);

        private Vector3 Centre(Vector2Int square) => BoardLayout.SquareCentre(square, gridSize.x, gridSize.y);
    }
}

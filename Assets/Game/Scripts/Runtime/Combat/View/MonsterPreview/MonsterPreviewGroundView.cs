using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game.Combat.View
{
    /// <summary>
    /// The marks that lie on the board, so that pieces stand in front of them: walk lines with a dot per square, a
    /// dashed ring on each end square, and the selected monster's ghost there.
    /// </summary>
    public class MonsterPreviewGroundView
    {
        private const float LineWidth = 0.12f;
        private const float SelectedLineWidth = 0.2f;
        private const float OutlineWidth = 0.06f;
        private const float OutlineHeight = 0.004f;
        private const float LineHeight = 0.012f;
        private const float Thickness = 0.006f;
        private const float RingRadius = 0.85f;
        private const float RingWidth = 0.1f;
        private const int RingDashCount = 12;
        private const float RingDashShare = 0.62f;
        private const float FadedShare = 0.65f;

        private readonly BoardViewSettings boardViewSettings;
        private readonly PlainShapeBuilder plainShapeBuilder;
        private readonly Vector2Int gridSize;

        private GameObject shown;

        internal MonsterPreviewGroundView(BoardViewSettings boardViewSettings, Vector2Int gridSize)
        {
            this.boardViewSettings = boardViewSettings;
            this.gridSize = gridSize;
            plainShapeBuilder = new PlainShapeBuilder(boardViewSettings);
        }

        internal void Show(Transform parent, MonsterPreviewPicture picture, Encounter encounter)
        {
            Clear();
            shown = new GameObject("Monster preview");
            shown.transform.SetParent(parent, false);
            // Faded ones first, so that the selected walk lies on top.
            foreach (var walkMark in picture.WalkMarks.OrderBy(walkMark => walkMark.IsSelected))
                AddWalk(walkMark);
            foreach (var walkMark in picture.WalkMarks.Where(walkMark =>
                         walkMark.IsSelected && walkMark.Arrives && walkMark.Path.Count > 1))
                AddGhost(walkMark, (MonsterPiece)encounter.FindPiece(walkMark.PieceNumber));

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
            Object.Destroy(shown);
            shown = null;
        }

        internal void Dispose()
        {
            Clear();
            plainShapeBuilder.Dispose();
        }

        private void AddWalk(MonsterWalkMark walkMark)
        {
            var lineColor = Faded(boardViewSettings.previewLineColor, walkMark.IsFaded);
            var outlineColor = Faded(boardViewSettings.previewOutlineColor, walkMark.IsFaded);
            var width = walkMark.IsSelected ? SelectedLineWidth : LineWidth;
            // The selected walk lies a little higher, so that it covers walks it crosses.
            var lift = walkMark.IsSelected ? LineHeight : 0f;
            var path = walkMark.Path.Select(Centre).ToArray();

            for (var step = 1; step < path.Length; step++)
            {
                var from = path[step - 1];
                var to = path[step];
                // The line stops at the ring, when there is one.
                if (walkMark.Arrives && step == path.Length - 1)
                    to = Vector3.MoveTowards(to, from, RingRadius);
                AddStrip(from, to, width + OutlineWidth * 2f, outlineColor, lift + OutlineHeight);
                AddStrip(from, to, width, lineColor, lift + LineHeight);
                if (step == path.Length - 1)
                    continue;
                AddDisc(path[step], width * 2.4f + OutlineWidth, outlineColor, lift + OutlineHeight * 2f);
                AddDisc(path[step], width * 2.4f, lineColor, lift + LineHeight + Thickness);
            }

            if (!walkMark.Arrives)
                return;

            var centre = path[path.Length - 1];
            var dashLength = 2f * Mathf.PI * RingRadius / RingDashCount * RingDashShare;
            for (var dash = 0; dash < RingDashCount; dash++)
            {
                var angle = dash * 2f * Mathf.PI / RingDashCount;
                var outward = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                var along = new Vector3(-outward.z, 0f, outward.x) * (dashLength * 0.5f);
                var middle = centre + outward * RingRadius;
                AddStrip(middle - along * 1.15f, middle + along * 1.15f, RingWidth + OutlineWidth * 2f,
                    outlineColor, lift + OutlineHeight);
                AddStrip(middle - along, middle + along, RingWidth, lineColor, lift + LineHeight);
            }
        }

        private void AddGhost(MonsterWalkMark walkMark, MonsterPiece monster)
        {
            var ghost = new GameObject("Ghost");
            ghost.transform.SetParent(shown.transform, false);
            ghost.transform.position = Centre(walkMark.Path[walkMark.Path.Count - 1]);
            plainShapeBuilder.BuildMonster(ghost.transform, monster.MonsterCard.id);
            PieceView.TurnGrey(ghost);
        }

        private void AddStrip(Vector3 from, Vector3 to, float width, Color color, float height)
        {
            var direction = to - from;
            if (direction.sqrMagnitude <= 0f)
                return;
            var strip = new GameObject("Line").transform;
            strip.SetParent(shown.transform, false);
            strip.SetPositionAndRotation((from + to) * 0.5f + Vector3.up * height,
                Quaternion.LookRotation(direction));
            plainShapeBuilder.AddBox(strip, "Strip", color, Vector3.zero,
                new Vector3(width, Thickness, direction.magnitude));
        }

        private void AddDisc(Vector3 centre, float diameter, Color color, float height) =>
            plainShapeBuilder.AddDisc(shown.transform, "Dot", color, centre + Vector3.up * height,
                new Vector3(diameter, Thickness, diameter));

        private Vector3 Centre(Vector2Int square) => BoardLayout.SquareCentre(square, gridSize.x, gridSize.y);

        private Color Faded(Color color, bool isFaded) =>
            isFaded ? Color.Lerp(color, boardViewSettings.darkSquareColor, FadedShare) : color;
    }
}

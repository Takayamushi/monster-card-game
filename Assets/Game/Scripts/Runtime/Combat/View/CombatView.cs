using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Combat.View
{
    /// <summary>Creates the board and pieces from the running fight. It only reads the fight.</summary>
    [DefaultExecutionOrder(100)] // After the camera has moved, so that the badges follow it.
    public class CombatView : MonoBehaviour
    {
        private const float PickHeight = 1.8f;
        private const float OutlineThickness = 0.1f;
        private const float OutlineHeight = 0.02f;

        /// <summary>The agreed outline of the selected square, the same as the main text colour.</summary>
        private static readonly Color OutlineColor = new Color32(0xFD, 0xF4, 0xDC, 0xFF);

        [SerializeField] private BoardViewSettings boardViewSettings;
        [SerializeField] private BoardCamera boardCamera;
        [SerializeField] private UIDocument uiDocument;
        [SerializeField] private VisualTreeAsset badgeTemplate;
        [SerializeField] private VisualTreeAsset effectLabelTemplate;

        [Tooltip("Multiplies the playback speed in the view settings. Changes made while playing are not kept.")]
        [SerializeField, Range(0.25f, 4f)] private float runtimeSpeedMultiplier = 1f;

        private readonly List<PieceView> pieceViews = new List<PieceView>();
        private readonly List<PieceBadgeView> pieceBadgeViews = new List<PieceBadgeView>();
        private readonly List<EffectLabelView> effectLabelViews = new List<EffectLabelView>();

        private PlainShapeBuilder plainShapeBuilder;
        private GameObject shown;
        private GameObject squareOutline;
        private VisualElement overlay;

        public IReadOnlyList<PieceView> PieceViews => pieceViews;
        public IReadOnlyList<PieceBadgeView> PieceBadgeViews => pieceBadgeViews;
        public IReadOnlyList<EffectLabelView> EffectLabelViews => effectLabelViews;
        public BoardCamera BoardCamera => boardCamera;
        public UIDocument UiDocument => uiDocument;

        /// <summary>Multiplies the playback speed in the view settings for this run only.</summary>
        public float RuntimeSpeedMultiplier
        {
            get => runtimeSpeedMultiplier;
            set => runtimeSpeedMultiplier = Mathf.Clamp(value, 0.25f, 4f);
        }

        /// <summary>Multiplies the playback speed by the speed the player chose.</summary>
        public float ChosenSpeedMultiplier { get; set; } = 1f;

        /// <summary>While true, what is being played stands still and goes on from there afterwards.</summary>
        public bool IsPlaybackPaused { get; set; }

        /// <summary>The speed the playback runs at.</summary>
        public float ActualPlaybackSpeed =>
            boardViewSettings.playbackSpeed * runtimeSpeedMultiplier * ChosenSpeedMultiplier;

        private Vector2Int gridSize;

        /// <summary>Off for a board that is only decoration. Applies to the pieces shown from then on.</summary>
        public bool ShowsBadges { get; set; } = true;

        /// <summary>Holds the badges and effect labels, under the rest of the interface.</summary>
        private VisualElement Overlay
        {
            get
            {
                var root = uiDocument.rootVisualElement;
                if (overlay != null && overlay.parent == root)
                    return overlay;
                overlay = new VisualElement { pickingMode = PickingMode.Ignore };
                overlay.style.position = Position.Absolute;
                overlay.style.left = overlay.style.top = overlay.style.right = overlay.style.bottom = 0f;
                root.Insert(0, overlay);
                return overlay;
            }
        }

        /// <summary>Set by the scene builder.</summary>
        public void Connect(BoardViewSettings settings, BoardCamera viewCamera, UIDocument document,
            VisualTreeAsset template, VisualTreeAsset effectTemplate)
        {
            boardViewSettings = settings;
            boardCamera = viewCamera;
            uiDocument = document;
            badgeTemplate = template;
            effectLabelTemplate = effectTemplate;
        }

        /// <summary>Draws the fight as it stands, in place of anything shown before.</summary>
        public void Show(Encounter encounter)
        {
            Clear();
            plainShapeBuilder = new PlainShapeBuilder(boardViewSettings);
            shown = new GameObject("Shown fight");
            shown.transform.SetParent(transform, false);

            gridSize = new Vector2Int(encounter.Grid.Width, encounter.Grid.Height);
            BoardView.Build(shown.transform, gridSize.x, gridSize.y, boardViewSettings, plainShapeBuilder);
            boardCamera.Apply();

            foreach (var piece in encounter.Pieces)
                AddPiece(piece);
            SortBadges();
            PlaceOverlays();
        }

        /// <summary>
        /// Shows what happened after one action, one result at a time. The fight has already changed; this catches the
        /// picture up with it.
        /// </summary>
        public IEnumerator Play(Encounter encounter, IReadOnlyList<CombatResult> combatResults) =>
            new CombatPlayback(this).Play(encounter, combatResults);

        /// <summary>
        /// Outlines a square and adds the name and maximum health to the badge of the piece on it, fading the others.
        /// Null takes the selection away, and a null piece outlines an empty square.
        /// </summary>
        public void Select(Vector2Int? square, Piece piece, IReadOnlyCollection<int> litPieceNumbers = null)
        {
            if (squareOutline != null)
                DestroyShown(squareOutline);
            squareOutline = null;
            if (square.HasValue && shown != null)
                squareOutline = BuildSquareOutline(square.Value);

            foreach (var pieceBadgeView in pieceBadgeViews)
            {
                var isSelected = piece != null && pieceBadgeView.PieceView.PieceNumber == piece.PieceNumber;
                if (isSelected)
                    pieceBadgeView.ShowDetail($"/ {piece.MaximumHealth} {PieceName.Of(piece)}");
                else
                    pieceBadgeView.HideDetail();
                var isLit = litPieceNumbers != null
                            && litPieceNumbers.Contains(pieceBadgeView.PieceView.PieceNumber);
                var isAnyPickedOut = piece != null || litPieceNumbers != null && litPieceNumbers.Count > 0;
                pieceBadgeView.SetFaded(isAnyPickedOut && !isSelected && !isLit);
                if (isSelected)
                    pieceBadgeView.BringToFront();
            }
        }

        /// <summary>
        /// The square under a point of the screen, given as a share of the panel from its top left corner. A piece
        /// counts for its whole height, so that pointing at its head does not pick the square behind it.
        /// </summary>
        public bool TryPickSquare(Vector2 panelShare, out Vector2Int square)
        {
            square = default;
            if (shown == null)
                return false;
            var ray = boardCamera.Camera.ViewportPointToRay(new Vector3(panelShare.x, 1f - panelShare.y, 0f));

            return TryPickPiece(ray, pieceViews, out square) || TryPickGround(ray, out square);
        }

        /// <summary>
        /// The square under a point of the screen while aiming. A target's badge and body come first, then a lit
        /// square, which wins over a piece that is no target standing in front of it.
        /// </summary>
        public bool TryPickTarget(Vector2 panelShare, IReadOnlyCollection<Vector2Int> targetSquares,
            out Vector2Int square)
        {
            square = default;
            if (shown == null)
                return false;

            var root = uiDocument.rootVisualElement;
            var panelPoint = root.worldBound.position
                             + Vector2.Scale(panelShare, root.worldBound.size);
            var targetViews = pieceViews.Where(pieceView => targetSquares.Contains(pieceView.Square)).ToList();
            foreach (var targetView in targetViews)
            {
                var badgeView = FindBadgeView(targetView.PieceNumber);
                if (badgeView != null && badgeView.Contains(panelPoint))
                {
                    square = targetView.Square;
                    return true;
                }
            }

            var ray = boardCamera.Camera.ViewportPointToRay(new Vector3(panelShare.x, 1f - panelShare.y, 0f));
            if (TryPickPiece(ray, targetViews, out square))
                return true;
            if (TryPickGround(ray, out var groundSquare) && targetSquares.Contains(groundSquare))
            {
                square = groundSquare;
                return true;
            }

            return TryPickSquare(panelShare, out square);
        }

        private bool TryPickPiece(Ray ray, IEnumerable<PieceView> candidates, out Vector2Int square)
        {
            square = default;
            var nearestDistance = float.MaxValue;
            foreach (var pieceView in candidates)
            {
                var bounds = new Bounds(pieceView.transform.position + Vector3.up * (PickHeight * 0.5f),
                    new Vector3(PlainShapeBuilder.BaseRadius * 1.4f, PickHeight,
                        PlainShapeBuilder.BaseRadius * 1.4f));
                if (bounds.IntersectRay(ray, out var distance) && distance < nearestDistance)
                {
                    nearestDistance = distance;
                    square = pieceView.Square;
                }
            }

            return nearestDistance < float.MaxValue;
        }

        private bool TryPickGround(Ray ray, out Vector2Int square)
        {
            square = default;
            if (!new Plane(Vector3.up, Vector3.zero).Raycast(ray, out var groundDistance))
                return false;
            var point = ray.GetPoint(groundDistance);
            square = new Vector2Int(Mathf.RoundToInt(point.x / BoardLayout.SquareSize + (gridSize.x + 1) * 0.5f),
                Mathf.RoundToInt(point.z / BoardLayout.SquareSize + (gridSize.y + 1) * 0.5f));
            return square.x >= 1 && square.x <= gridSize.x && square.y >= 1 && square.y <= gridSize.y;
        }

        private GameObject BuildSquareOutline(Vector2Int square)
        {
            var outline = new GameObject("Selected square");
            outline.transform.SetParent(shown.transform, false);
            var centre = SquareCentre(square);
            var half = (BoardLayout.SquareSize - OutlineThickness) * 0.5f;
            var alongX = new Vector3(BoardLayout.SquareSize, OutlineHeight, OutlineThickness);
            var alongZ = new Vector3(OutlineThickness, OutlineHeight, BoardLayout.SquareSize);
            foreach (var side in new[] { -1f, 1f })
            {
                plainShapeBuilder.AddBox(outline.transform, "Edge", OutlineColor,
                    centre + new Vector3(0f, 0f, side * half), alongX);
                plainShapeBuilder.AddBox(outline.transform, "Edge", OutlineColor,
                    centre + new Vector3(side * half, 0f, 0f), alongZ);
            }

            return outline;
        }

        internal Vector3 SquareCentre(Vector2Int square) =>
            BoardLayout.SquareCentre(square, gridSize.x, gridSize.y);

        /// <summary>The view of a piece, or null when it is not shown.</summary>
        internal PieceView FindPieceView(int pieceNumber) =>
            pieceViews.Find(pieceView => pieceView.PieceNumber == pieceNumber);

        /// <summary>The badge of a piece, or null when it has none.</summary>
        internal PieceBadgeView FindBadgeView(int pieceNumber) =>
            pieceBadgeViews.Find(badgeView => badgeView.PieceView.PieceNumber == pieceNumber);

        internal PieceView AddPiece(Piece piece)
        {
            var pieceView = PieceView.Create(shown.transform, piece, SquareCentre(piece.Square), plainShapeBuilder);
            pieceViews.Add(pieceView);
            if (ShowsBadges)
                pieceBadgeViews.Add(new PieceBadgeView(Overlay, badgeTemplate, pieceView,
                    piece.Health));
            return pieceView;
        }

        internal void RemoveBadge(int pieceNumber)
        {
            var badgeView = FindBadgeView(pieceNumber);
            if (badgeView == null)
                return;
            badgeView.Remove();
            pieceBadgeViews.Remove(badgeView);
        }

        internal void RemovePiece(int pieceNumber)
        {
            RemoveBadge(pieceNumber);
            var pieceView = FindPieceView(pieceNumber);
            if (pieceView == null)
                return;
            pieceViews.Remove(pieceView);
            DestroyShown(pieceView.gameObject);
        }

        internal EffectLabelView AddEffectLabel(EffectLabelKind effectLabelKind, PieceView pieceView)
        {
            var effectLabelView = new EffectLabelView(Overlay, effectLabelTemplate,
                effectLabelKind, pieceView);
            effectLabelViews.Add(effectLabelView);
            PlaceOverlays();
            return effectLabelView;
        }

        internal void RemoveEffectLabel(EffectLabelView effectLabelView)
        {
            effectLabelView.Remove();
            effectLabelViews.Remove(effectLabelView);
        }

        /// <summary>Badges of nearer pieces are drawn over those of farther ones.</summary>
        internal void SortBadges()
        {
            var forward = boardCamera.transform.forward;
            foreach (var pieceBadgeView in pieceBadgeViews.OrderByDescending(view =>
                         Vector3.Dot(view.PieceView.transform.position, forward)))
                pieceBadgeView.BringToFront();
        }

        private void LateUpdate() => PlaceOverlays();

        private void OnDestroy() => Clear();

        /// <summary>
        /// Each badge sits at the edge of its piece's base that is nearest the camera, and each effect label above its
        /// piece.
        /// </summary>
        private void PlaceOverlays()
        {
            if (pieceBadgeViews.Count == 0 && effectLabelViews.Count == 0)
                return;

            var viewCamera = boardCamera.Camera;
            var towardsViewer = -Vector3.ProjectOnPlane(viewCamera.transform.forward, Vector3.up).normalized;
            foreach (var pieceBadgeView in pieceBadgeViews)
                pieceBadgeView.MoveTo(PanelShare(pieceBadgeView.PieceView.transform.position
                                                 + towardsViewer * PlainShapeBuilder.BaseRadius));
            foreach (var effectLabelView in effectLabelViews)
                effectLabelView.MoveTo(PanelShare(effectLabelView.Anchor));
        }

        /// <summary>Where a point of the world appears, as a share of the panel from its top left corner.</summary>
        private Vector2 PanelShare(Vector3 position)
        {
            var viewportPoint = boardCamera.Camera.WorldToViewportPoint(position);
            return new Vector2(viewportPoint.x, 1f - viewportPoint.y);
        }

        private static void DestroyShown(GameObject shownObject)
        {
            shownObject.SetActive(false);
            if (Application.isPlaying)
                Destroy(shownObject);
            else
                DestroyImmediate(shownObject);
        }

        private void Clear()
        {
            foreach (var pieceBadgeView in pieceBadgeViews)
                pieceBadgeView.Remove();
            pieceBadgeViews.Clear();
            pieceViews.Clear();
            foreach (var effectLabelView in effectLabelViews)
                effectLabelView.Remove();
            effectLabelViews.Clear();

            if (shown != null)
                DestroyShown(shown);
            squareOutline = null;

            plainShapeBuilder?.Dispose();
            plainShapeBuilder = null;
        }
    }
}

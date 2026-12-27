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

        /// <summary>The speed the playback runs at.</summary>
        public float ActualPlaybackSpeed => boardViewSettings.playbackSpeed * runtimeSpeedMultiplier;

        private Vector2Int gridSize;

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
            pieceBadgeViews.Add(new PieceBadgeView(uiDocument.rootVisualElement, badgeTemplate, pieceView,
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
            var effectLabelView = new EffectLabelView(uiDocument.rootVisualElement, effectLabelTemplate,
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

            plainShapeBuilder?.Dispose();
            plainShapeBuilder = null;
        }
    }
}

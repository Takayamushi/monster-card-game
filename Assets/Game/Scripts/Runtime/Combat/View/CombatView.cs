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

        private readonly List<PieceView> pieceViews = new List<PieceView>();
        private readonly List<PieceBadgeView> pieceBadgeViews = new List<PieceBadgeView>();

        private PlainShapeBuilder plainShapeBuilder;
        private GameObject shown;

        public IReadOnlyList<PieceView> PieceViews => pieceViews;
        public IReadOnlyList<PieceBadgeView> PieceBadgeViews => pieceBadgeViews;
        public BoardCamera BoardCamera => boardCamera;

        /// <summary>Set by the scene builder.</summary>
        public void Connect(BoardViewSettings settings, BoardCamera viewCamera, UIDocument document,
            VisualTreeAsset template)
        {
            boardViewSettings = settings;
            boardCamera = viewCamera;
            uiDocument = document;
            badgeTemplate = template;
        }

        /// <summary>Draws the fight as it stands, in place of anything shown before.</summary>
        public void Show(Encounter encounter)
        {
            Clear();
            plainShapeBuilder = new PlainShapeBuilder(boardViewSettings);
            shown = new GameObject("Shown fight");
            shown.transform.SetParent(transform, false);

            var width = encounter.Grid.Width;
            var height = encounter.Grid.Height;
            BoardView.Build(shown.transform, width, height, boardViewSettings, plainShapeBuilder);
            boardCamera.Frame(width, height);

            foreach (var piece in encounter.Pieces)
            {
                var pieceView = PieceView.Create(shown.transform, piece,
                    BoardLayout.SquareCentre(piece.Square, width, height), plainShapeBuilder);
                pieceViews.Add(pieceView);
                pieceBadgeViews.Add(new PieceBadgeView(uiDocument.rootVisualElement, badgeTemplate, pieceView,
                    piece.Health));
            }

            // Badges of nearer pieces are drawn over those of farther ones.
            var forward = boardCamera.transform.forward;
            foreach (var pieceBadgeView in pieceBadgeViews.OrderByDescending(view =>
                         Vector3.Dot(view.PieceView.transform.position, forward)))
                pieceBadgeView.BringToFront();
            PlaceBadges();
        }

        private void LateUpdate() => PlaceBadges();

        private void OnDestroy() => Clear();

        /// <summary>Each badge sits at the edge of its piece's base that is nearest the camera.</summary>
        private void PlaceBadges()
        {
            if (pieceBadgeViews.Count == 0)
                return;

            var viewCamera = boardCamera.Camera;
            var towardsViewer = -Vector3.ProjectOnPlane(viewCamera.transform.forward, Vector3.up).normalized;
            foreach (var pieceBadgeView in pieceBadgeViews)
            {
                var anchor = pieceBadgeView.PieceView.transform.position
                             + towardsViewer * PlainShapeBuilder.BaseRadius;
                var viewportPoint = viewCamera.WorldToViewportPoint(anchor);
                pieceBadgeView.MoveTo(new Vector2(viewportPoint.x, 1f - viewportPoint.y));
            }
        }

        private void Clear()
        {
            foreach (var pieceBadgeView in pieceBadgeViews)
                pieceBadgeView.Remove();
            pieceBadgeViews.Clear();
            pieceViews.Clear();

            if (shown != null)
            {
                shown.SetActive(false);
                if (Application.isPlaying)
                    Destroy(shown);
                else
                    DestroyImmediate(shown);
            }

            plainShapeBuilder?.Dispose();
            plainShapeBuilder = null;
        }
    }
}

using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Combat.View
{
    /// <summary>The health badge under a piece.</summary>
    public class PieceBadgeView
    {
        private const string LayerClass = "piece-badge-layer";
        private const string EnemyClass = "piece-badge--enemy";

        private readonly VisualElement layer;
        private readonly VisualElement anchor;
        private readonly BadgeShape badge;
        private readonly Label healthLabel;
        private readonly Label detailLabel;

        internal PieceBadgeView(VisualElement root, VisualTreeAsset badgeTemplate, PieceView pieceView, int health)
        {
            PieceView = pieceView;
            layer = badgeTemplate.Instantiate();
            layer.AddToClassList(LayerClass);
            layer.pickingMode = PickingMode.Ignore;
            anchor = layer.Q<VisualElement>("anchor");
            badge = layer.Q<BadgeShape>();
            healthLabel = layer.Q<Label>("health");
            detailLabel = layer.Q<Label>("detail");
            badge.EnableInClassList(EnemyClass, pieceView.Side == CombatSide.Enemy);
            SetHealth(health);
            root.Add(layer);
        }

        public PieceView PieceView { get; }
        public string HealthText => healthLabel.text;
        public bool IsShown => layer.parent != null;
        public bool IsPointed => badge.EndPointWidth > 0f;
        public float OutlineWidth => badge.OutlineWidth;

        /// <summary>How far the badge is to the side of the point it belongs to, in panel pixels.</summary>
        public float CentreOffset => badge.worldBound.center.x - anchor.worldBound.center.x;

        public string FontName => healthLabel.resolvedStyle.unityFontDefinition.font?.name;

        /// <summary>Moves the badge to a point given as a share of the panel, from its top left corner.</summary>
        internal void MoveTo(Vector2 panelShare)
        {
            anchor.style.left = Length.Percent(panelShare.x * 100f);
            anchor.style.top = Length.Percent(panelShare.y * 100f);
        }

        internal void SetHealth(int health) => healthLabel.text = health.ToString();

        public string DetailText => detailLabel.text;

        /// <summary>Adds the maximum health and name of the selected piece.</summary>
        internal void ShowDetail(string detail)
        {
            detailLabel.text = detail;
            badge.AddToClassList("piece-badge--selected");
            badge.MarkDirtyRepaint();
        }

        internal void HideDetail()
        {
            detailLabel.text = "";
            badge.RemoveFromClassList("piece-badge--selected");
        }

        /// <summary>The other badges fade while a piece is selected.</summary>
        internal void SetFaded(bool isFaded) => badge.EnableInClassList("piece-badge--faded", isFaded);

        /// <summary>Whether a point of the panel is on the badge.</summary>
        internal bool Contains(Vector2 panelPoint) => badge.worldBound.Contains(panelPoint);

        internal void BringToFront() => layer.BringToFront();

        internal void Remove() => layer.RemoveFromHierarchy();
    }
}

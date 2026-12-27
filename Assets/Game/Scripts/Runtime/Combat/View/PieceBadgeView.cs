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
        private readonly BadgeShape badge;
        private readonly Label healthLabel;

        internal PieceBadgeView(VisualElement root, VisualTreeAsset badgeTemplate, PieceView pieceView, int health)
        {
            PieceView = pieceView;
            layer = badgeTemplate.Instantiate();
            layer.AddToClassList(LayerClass);
            layer.pickingMode = PickingMode.Ignore;
            badge = layer.Q<BadgeShape>();
            healthLabel = layer.Q<Label>("health");
            badge.EnableInClassList(EnemyClass, pieceView.Side == CombatSide.Enemy);
            SetHealth(health);
            root.Add(layer);
        }

        public PieceView PieceView { get; }
        public string HealthText => healthLabel.text;
        public bool IsShown => layer.parent != null;
        public bool IsPointed => badge.EndPointWidth > 0f;
        public float OutlineWidth => badge.OutlineWidth;
        public string FontName => healthLabel.resolvedStyle.unityFontDefinition.font?.name;

        /// <summary>Moves the badge to a point given as a share of the panel, from its top left corner.</summary>
        internal void MoveTo(Vector2 panelShare)
        {
            badge.style.left = Length.Percent(panelShare.x * 100f);
            badge.style.top = Length.Percent(panelShare.y * 100f);
        }

        internal void SetHealth(int health) => healthLabel.text = health.ToString();

        internal void BringToFront() => layer.BringToFront();

        internal void Remove() => layer.RemoveFromHierarchy();
    }
}

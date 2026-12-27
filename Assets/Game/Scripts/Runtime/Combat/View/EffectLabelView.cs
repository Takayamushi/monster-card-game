using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Combat.View
{
    /// <summary>A number or word that pops up over a piece, drifts up and fades.</summary>
    public class EffectLabelView
    {
        private const string LayerClass = "effect-label-layer";
        private const string EnemyClass = "effect-label--enemy";
        private const float AnchorHeight = 1.6f;
        private const float DriftPixels = 20f;
        private const float FadeFromShare = 0.7f;

        private readonly VisualElement layer;
        private readonly VisualElement label;
        private readonly PieceView pieceView;
        private readonly Vector3 startPosition;

        internal EffectLabelView(VisualElement root, VisualTreeAsset effectLabelTemplate,
            EffectLabelKind effectLabelKind, PieceView pieceView)
        {
            EffectLabelKind = effectLabelKind;
            this.pieceView = pieceView;
            // The label stays where it appeared while its piece shakes or sinks.
            startPosition = pieceView.transform.position;
            layer = effectLabelTemplate.Instantiate();
            layer.AddToClassList(LayerClass);
            layer.pickingMode = PickingMode.Ignore;
            label = layer.Q("effect-label");
            label.AddToClassList($"effect-label--{effectLabelKind.ToString().ToLowerInvariant()}");
            label.EnableInClassList(EnemyClass, pieceView.Side == CombatSide.Enemy);
            root.Add(layer);
        }

        public EffectLabelKind EffectLabelKind { get; }
        public int PieceNumber => pieceView.PieceNumber;

        internal Vector3 Anchor => startPosition + Vector3.up * AnchorHeight;

        /// <summary>Damage is given below zero and healing above it.</summary>
        internal void ShowAmount(int amount)
        {
            var sign = EffectLabelKind == EffectLabelKind.Heal ? "+" : "\u2212";
            label.Q<Label>("amount").text = sign + Mathf.Abs(amount);
        }

        internal void MoveTo(Vector2 panelShare)
        {
            label.style.left = Length.Percent(panelShare.x * 100f);
            label.style.top = Length.Percent(panelShare.y * 100f);
        }

        /// <summary>How far through its time the label is, from 0 to 1.</summary>
        internal void Drift(float share)
        {
            label.style.marginTop = -DriftPixels * share;
            label.style.opacity = 1f - Mathf.InverseLerp(FadeFromShare, 1f, share);
        }

        internal void Remove() => layer.RemoveFromHierarchy();
    }
}

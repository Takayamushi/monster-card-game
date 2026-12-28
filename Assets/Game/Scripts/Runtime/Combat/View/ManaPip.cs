using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Combat.View
{
    /// <summary>One point of mana: filled, striped, an empty ring or a small dot.</summary>
    [UxmlElement]
    public partial class ManaPip : VisualElement
    {
        private const float RingWidth = 2f;
        private const float LaterDotShare = 0.38f;
        private const float StripeWidth = 3f;

        private static readonly CustomStyleProperty<Color> PipColor =
            new CustomStyleProperty<Color>("--pip-color");

        private static readonly CustomStyleProperty<Color> LaterColor =
            new CustomStyleProperty<Color>("--pip-later-color");

        private Color pipColor;
        private Color laterColor;
        private ManaPipState manaPipState;

        public ManaPip()
        {
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Paint;
            RegisterCallback<CustomStyleResolvedEvent>(ReadStyle);
        }

        public ManaPipState State
        {
            get => manaPipState;
            internal set
            {
                manaPipState = value;
                MarkDirtyRepaint();
            }
        }

        private void ReadStyle(CustomStyleResolvedEvent resolved)
        {
            resolved.customStyle.TryGetValue(PipColor, out pipColor);
            resolved.customStyle.TryGetValue(LaterColor, out laterColor);
            MarkDirtyRepaint();
        }

        private void Paint(MeshGenerationContext context)
        {
            var radius = Mathf.Min(layout.width, layout.height) * 0.5f;
            if (radius <= 0f)
                return;

            var painter = context.painter2D;
            var centre = new Vector2(layout.width * 0.5f, layout.height * 0.5f);
            painter.fillColor = manaPipState == ManaPipState.Later ? laterColor : pipColor;
            painter.strokeColor = pipColor;

            if (manaPipState == ManaPipState.Available || manaPipState == ManaPipState.Later)
            {
                painter.BeginPath();
                painter.Arc(centre, manaPipState == ManaPipState.Later ? radius * LaterDotShare : radius, 0f, 360f);
                painter.Fill();
                return;
            }

            var ringRadius = radius - RingWidth * 0.5f;
            painter.lineWidth = RingWidth;
            painter.BeginPath();
            painter.Arc(centre, ringRadius, 0f, 360f);
            painter.ClosePath();
            painter.Stroke();
            if (manaPipState != ManaPipState.WouldSpend)
                return;

            // Diagonal stripes, each cut to the circle.
            painter.lineWidth = StripeWidth;
            var along = new Vector2(1f, 1f).normalized;
            var across = new Vector2(1f, -1f).normalized;
            for (var offset = -ringRadius + StripeWidth; offset < ringRadius; offset += StripeWidth * 2f)
            {
                var half = Mathf.Sqrt(ringRadius * ringRadius - offset * offset);
                painter.BeginPath();
                painter.MoveTo(centre + across * offset - along * half);
                painter.LineTo(centre + across * offset + along * half);
                painter.Stroke();
            }
        }
    }
}

using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Combat.View
{
    /// <summary>The eight pointed burst behind a damage number, with the colours the style sheet names.</summary>
    [UxmlElement]
    public partial class BurstShape : VisualElement
    {
        private const int CornerCount = 16;
        private const float InnerShare = 0.64f;

        private static readonly CustomStyleProperty<Color> FillColor =
            new CustomStyleProperty<Color>("--burst-fill-color");

        private static readonly CustomStyleProperty<Color> BorderColor =
            new CustomStyleProperty<Color>("--burst-border-color");

        private static readonly CustomStyleProperty<float> BorderWidth =
            new CustomStyleProperty<float>("--burst-border-width");

        private Color fillColor;
        private Color borderColor;
        private float borderWidth;

        public BurstShape()
        {
            generateVisualContent += Paint;
            RegisterCallback<CustomStyleResolvedEvent>(ReadStyle);
        }

        private void ReadStyle(CustomStyleResolvedEvent resolved)
        {
            resolved.customStyle.TryGetValue(FillColor, out fillColor);
            resolved.customStyle.TryGetValue(BorderColor, out borderColor);
            resolved.customStyle.TryGetValue(BorderWidth, out borderWidth);
            MarkDirtyRepaint();
        }

        private void Paint(MeshGenerationContext context)
        {
            var outerRadius = (Mathf.Min(layout.width, layout.height) - borderWidth) * 0.5f;
            if (outerRadius <= 0f)
                return;

            var centre = new Vector2(layout.width, layout.height) * 0.5f;
            var painter = context.painter2D;
            painter.fillColor = fillColor;
            painter.strokeColor = borderColor;
            painter.lineWidth = borderWidth;
            painter.BeginPath();
            for (var corner = 0; corner < CornerCount; corner++)
            {
                var radius = corner % 2 == 0 ? outerRadius : outerRadius * InnerShare;
                var angle = corner * 2f * Mathf.PI / CornerCount;
                var point = centre + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
                if (corner == 0)
                    painter.MoveTo(point);
                else
                    painter.LineTo(point);
            }

            painter.ClosePath();
            painter.Fill();
            painter.Stroke();
        }
    }
}

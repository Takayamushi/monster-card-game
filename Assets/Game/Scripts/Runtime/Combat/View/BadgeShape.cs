using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Combat.View
{
    /// <summary>
    /// The outline of a badge: round ends, or points when the style sheet gives a point width. UI Toolkit borders
    /// cannot draw points, so the shape is painted with the colours the style sheet names.
    /// </summary>
    [UxmlElement]
    public partial class BadgeShape : VisualElement
    {
        private static readonly CustomStyleProperty<Color> FillColor =
            new CustomStyleProperty<Color>("--badge-fill-color");

        private static readonly CustomStyleProperty<Color> BorderColor =
            new CustomStyleProperty<Color>("--badge-border-color");

        private static readonly CustomStyleProperty<float> BorderWidth =
            new CustomStyleProperty<float>("--badge-border-width");

        private static readonly CustomStyleProperty<float> PointWidth =
            new CustomStyleProperty<float>("--badge-point-width");

        private Color fillColor;
        private Color borderColor;
        private float borderWidth;
        private float pointWidth;

        public float OutlineWidth => borderWidth;
        public float EndPointWidth => pointWidth;

        public BadgeShape()
        {
            generateVisualContent += Paint;
            RegisterCallback<CustomStyleResolvedEvent>(ReadStyle);
        }

        private void ReadStyle(CustomStyleResolvedEvent resolved)
        {
            resolved.customStyle.TryGetValue(FillColor, out fillColor);
            resolved.customStyle.TryGetValue(BorderColor, out borderColor);
            resolved.customStyle.TryGetValue(BorderWidth, out borderWidth);
            pointWidth = resolved.customStyle.TryGetValue(PointWidth, out var width) ? width : 0f;
            MarkDirtyRepaint();
        }

        private void Paint(MeshGenerationContext context)
        {
            var area = new Rect(borderWidth * 0.5f, borderWidth * 0.5f, layout.width - borderWidth,
                layout.height - borderWidth);
            if (area.width <= 0f || area.height <= 0f)
                return;

            var painter = context.painter2D;
            painter.fillColor = fillColor;
            painter.strokeColor = borderColor;
            painter.lineWidth = borderWidth;
            painter.BeginPath();
            var middle = area.center.y;
            if (pointWidth > 0f)
            {
                painter.MoveTo(new Vector2(area.xMin, middle));
                painter.LineTo(new Vector2(area.xMin + pointWidth, area.yMin));
                painter.LineTo(new Vector2(area.xMax - pointWidth, area.yMin));
                painter.LineTo(new Vector2(area.xMax, middle));
                painter.LineTo(new Vector2(area.xMax - pointWidth, area.yMax));
                painter.LineTo(new Vector2(area.xMin + pointWidth, area.yMax));
            }
            else
            {
                var radius = area.height * 0.5f;
                painter.MoveTo(new Vector2(area.xMin + radius, area.yMin));
                painter.LineTo(new Vector2(area.xMax - radius, area.yMin));
                painter.Arc(new Vector2(area.xMax - radius, middle), radius, -90f, 90f);
                painter.LineTo(new Vector2(area.xMin + radius, area.yMax));
                painter.Arc(new Vector2(area.xMin + radius, middle), radius, 90f, 270f);
            }

            painter.ClosePath();
            painter.Fill();
            painter.Stroke();
        }
    }
}

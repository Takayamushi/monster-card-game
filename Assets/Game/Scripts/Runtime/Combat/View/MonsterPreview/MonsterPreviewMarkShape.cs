using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Combat.View
{
    /// <summary>
    /// The dashed outline of an expected result: a burst, a circle or a box, with the colours the style sheet names.
    /// UI Toolkit borders cannot be dashed, so the shape is painted.
    /// </summary>
    [UxmlElement]
    public partial class MonsterPreviewMarkShape : VisualElement
    {
        private const int BurstCornerCount = 16;
        private const float BurstInnerShare = 0.72f;
        private const int CircleCornerCount = 48;

        private static readonly CustomStyleProperty<string> Outline =
            new CustomStyleProperty<string>("--preview-shape");

        private static readonly CustomStyleProperty<Color> FillColor =
            new CustomStyleProperty<Color>("--preview-fill-color");

        private static readonly CustomStyleProperty<Color> BorderColor =
            new CustomStyleProperty<Color>("--preview-border-color");

        private static readonly CustomStyleProperty<float> BorderWidth =
            new CustomStyleProperty<float>("--preview-border-width");

        private static readonly CustomStyleProperty<float> DashLength =
            new CustomStyleProperty<float>("--preview-dash-length");

        private string outline;
        private Color fillColor;
        private Color borderColor;
        private float borderWidth;
        private float dashLength;

        public MonsterPreviewMarkShape()
        {
            generateVisualContent += Paint;
            RegisterCallback<CustomStyleResolvedEvent>(ReadStyle);
        }

        private void ReadStyle(CustomStyleResolvedEvent resolved)
        {
            resolved.customStyle.TryGetValue(Outline, out outline);
            resolved.customStyle.TryGetValue(FillColor, out fillColor);
            resolved.customStyle.TryGetValue(BorderColor, out borderColor);
            resolved.customStyle.TryGetValue(BorderWidth, out borderWidth);
            resolved.customStyle.TryGetValue(DashLength, out dashLength);
            MarkDirtyRepaint();
        }

        private void Paint(MeshGenerationContext context)
        {
            var area = new Rect(borderWidth * 0.5f, borderWidth * 0.5f, layout.width - borderWidth,
                layout.height - borderWidth);
            if (area.width <= 0f || area.height <= 0f)
                return;

            var corners = Corners(area);
            var painter = context.painter2D;
            painter.fillColor = fillColor;
            painter.BeginPath();
            painter.MoveTo(corners[0]);
            for (var index = 1; index < corners.Length; index++)
                painter.LineTo(corners[index]);
            painter.ClosePath();
            painter.Fill();

            painter.strokeColor = borderColor;
            painter.lineWidth = borderWidth;
            PaintDashes(painter, corners);
        }

        private Vector2[] Corners(Rect area)
        {
            if (outline == "box")
                return new[]
                {
                    new Vector2(area.xMin, area.yMin), new Vector2(area.xMax, area.yMin),
                    new Vector2(area.xMax, area.yMax), new Vector2(area.xMin, area.yMax)
                };

            var isBurst = outline == "burst";
            var corners = new Vector2[isBurst ? BurstCornerCount : CircleCornerCount];
            var outerRadius = Mathf.Min(area.width, area.height) * 0.5f;
            for (var index = 0; index < corners.Length; index++)
            {
                var radius = isBurst && index % 2 != 0 ? outerRadius * BurstInnerShare : outerRadius;
                var angle = index * 2f * Mathf.PI / corners.Length;
                corners[index] = area.center + new Vector2(Mathf.Sin(angle), -Mathf.Cos(angle)) * radius;
            }

            return corners;
        }

        /// <summary>Draws every other stretch of the closed outline, carrying each dash round its corners.</summary>
        private void PaintDashes(Painter2D painter, Vector2[] corners)
        {
            var dash = dashLength > 0f ? dashLength : float.MaxValue;
            var drawing = true;
            var left = dash;
            for (var index = 0; index < corners.Length; index++)
            {
                var from = corners[index];
                var to = corners[(index + 1) % corners.Length];
                var length = Vector2.Distance(from, to);
                var travelled = 0f;
                while (travelled < length)
                {
                    var step = Mathf.Min(left, length - travelled);
                    if (drawing)
                    {
                        painter.BeginPath();
                        painter.MoveTo(Vector2.Lerp(from, to, travelled / length));
                        painter.LineTo(Vector2.Lerp(from, to, (travelled + step) / length));
                        painter.Stroke();
                    }

                    travelled += step;
                    left -= step;
                    if (left > 0f)
                        continue;
                    drawing = !drawing;
                    left = dash;
                }
            }
        }
    }
}

using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Combat.View
{
    /// <summary>
    /// A rounded outline around its parent, solid or dashed, with an optional glow. UI Toolkit borders can be neither
    /// dashed nor glowing, so it is painted with the values the style sheet names.
    /// </summary>
    [UxmlElement]
    public partial class OutlineShape : VisualElement
    {
        private const int GlowRingCount = 6;
        private const int PointsPerCorner = 6;

        private static readonly CustomStyleProperty<Color> LineColor =
            new CustomStyleProperty<Color>("--outline-color");

        private static readonly CustomStyleProperty<float> LineWidth =
            new CustomStyleProperty<float>("--outline-width");

        private static readonly CustomStyleProperty<float> CornerRadius =
            new CustomStyleProperty<float>("--outline-radius");

        private static readonly CustomStyleProperty<float> DashLength =
            new CustomStyleProperty<float>("--outline-dash");

        private static readonly CustomStyleProperty<Color> GlowColor =
            new CustomStyleProperty<Color>("--outline-glow-color");

        private static readonly CustomStyleProperty<float> GlowWidth =
            new CustomStyleProperty<float>("--outline-glow-width");

        private Color lineColor;
        private Color glowColor;
        private float lineWidth;
        private float cornerRadius;
        private float dashLength;
        private float glowWidth;

        public OutlineShape()
        {
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Paint;
            RegisterCallback<CustomStyleResolvedEvent>(ReadStyle);
        }

        private void ReadStyle(CustomStyleResolvedEvent resolved)
        {
            var customStyle = resolved.customStyle;
            lineColor = customStyle.TryGetValue(LineColor, out var color) ? color : Color.clear;
            lineWidth = customStyle.TryGetValue(LineWidth, out var width) ? width : 0f;
            cornerRadius = customStyle.TryGetValue(CornerRadius, out var radius) ? radius : 0f;
            dashLength = customStyle.TryGetValue(DashLength, out var dash) ? dash : 0f;
            glowColor = customStyle.TryGetValue(GlowColor, out var glow) ? glow : Color.clear;
            glowWidth = customStyle.TryGetValue(GlowWidth, out var spread) ? spread : 0f;
            MarkDirtyRepaint();
        }

        private void Paint(MeshGenerationContext context)
        {
            if (layout.width <= lineWidth || layout.height <= lineWidth)
                return;

            var painter = context.painter2D;
            var area = new Rect(lineWidth * 0.5f, lineWidth * 0.5f, layout.width - lineWidth,
                layout.height - lineWidth);

            // Rings that fade with their distance from the outline.
            for (var ring = 0; ring < GlowRingCount && glowWidth > 0f; ring++)
            {
                var ringWidth = glowWidth / GlowRingCount;
                var color = glowColor;
                color.a *= 1f - (ring + 0.5f) / GlowRingCount;
                painter.strokeColor = color;
                painter.lineWidth = ringWidth;
                var spread = lineWidth * 0.5f + ringWidth * (ring + 0.5f);
                Stroke(painter, Outline(Grow(area, spread), cornerRadius + spread), 0f);
            }

            if (lineWidth <= 0f)
                return;
            painter.strokeColor = lineColor;
            painter.lineWidth = lineWidth;
            Stroke(painter, Outline(area, cornerRadius), dashLength);
        }

        private static Rect Grow(Rect area, float amount) => Rect.MinMaxRect(area.xMin - amount, area.yMin - amount,
            area.xMax + amount, area.yMax + amount);

        /// <summary>The points of a rounded rectangle, ending where it starts.</summary>
        private static Vector2[] Outline(Rect area, float radius)
        {
            radius = Mathf.Min(radius, area.width * 0.5f, area.height * 0.5f);
            var centres = new[]
            {
                new Vector2(area.xMax - radius, area.yMin + radius),
                new Vector2(area.xMax - radius, area.yMax - radius),
                new Vector2(area.xMin + radius, area.yMax - radius),
                new Vector2(area.xMin + radius, area.yMin + radius)
            };
            var points = new Vector2[centres.Length * PointsPerCorner + 1];
            for (var corner = 0; corner < centres.Length; corner++)
            {
                for (var step = 0; step < PointsPerCorner; step++)
                {
                    var angle = (corner - 1 + step / (PointsPerCorner - 1f)) * Mathf.PI * 0.5f;
                    points[corner * PointsPerCorner + step] =
                        centres[corner] + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
                }
            }

            points[points.Length - 1] = points[0];
            return points;
        }

        /// <summary>A gap is as long as a dash. A dash length of 0 gives a solid line.</summary>
        private static void Stroke(Painter2D painter, Vector2[] points, float dashLength)
        {
            painter.BeginPath();
            painter.MoveTo(points[0]);
            var isDrawing = true;
            var leftInDash = dashLength;
            for (var index = 1; index < points.Length; index++)
            {
                var from = points[index - 1];
                var to = points[index];
                var length = Vector2.Distance(from, to);
                var travelled = 0f;
                while (dashLength > 0f && length - travelled > leftInDash)
                {
                    travelled += leftInDash;
                    var turn = Vector2.Lerp(from, to, travelled / length);
                    if (isDrawing)
                        painter.LineTo(turn);
                    else
                        painter.MoveTo(turn);
                    isDrawing = !isDrawing;
                    leftInDash = dashLength;
                }

                leftInDash -= length - travelled;
                if (isDrawing)
                    painter.LineTo(to);
                else
                    painter.MoveTo(to);
            }

            painter.Stroke();
        }
    }
}

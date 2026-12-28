using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Combat.View
{
    /// <summary>
    /// A curved arrow through points of the panel: solid for an attack, dotted for a heal, with an outline so that
    /// it stands out from the board.
    /// </summary>
    [UxmlElement]
    public partial class MonsterPreviewArrowShape : VisualElement
    {
        private const float DotSpacing = 14f;
        private const float HeadHalfAngle = 0.5f;

        private static readonly CustomStyleProperty<Color> LineColor =
            new CustomStyleProperty<Color>("--preview-line-color");

        private static readonly CustomStyleProperty<Color> OutlineColor =
            new CustomStyleProperty<Color>("--preview-outline-color");

        private static readonly CustomStyleProperty<float> LineWidth =
            new CustomStyleProperty<float>("--preview-line-width");

        private static readonly CustomStyleProperty<float> OutlineWidth =
            new CustomStyleProperty<float>("--preview-outline-width");

        private static readonly CustomStyleProperty<float> HeadLength =
            new CustomStyleProperty<float>("--preview-head-length");

        private readonly List<Vector2> points = new List<Vector2>();
        private bool isDotted;
        private Color lineColor;
        private Color outlineColor;
        private float lineWidth;
        private float outlineWidth;
        private float headLength;

        public MonsterPreviewArrowShape()
        {
            generateVisualContent += Paint;
            RegisterCallback<CustomStyleResolvedEvent>(ReadStyle);
        }

        internal void Draw(IReadOnlyList<Vector2> panelPoints, bool dotted)
        {
            points.Clear();
            points.AddRange(panelPoints);
            isDotted = dotted;
            MarkDirtyRepaint();
        }

        private void ReadStyle(CustomStyleResolvedEvent resolved)
        {
            resolved.customStyle.TryGetValue(LineColor, out lineColor);
            resolved.customStyle.TryGetValue(OutlineColor, out outlineColor);
            resolved.customStyle.TryGetValue(LineWidth, out lineWidth);
            resolved.customStyle.TryGetValue(OutlineWidth, out outlineWidth);
            resolved.customStyle.TryGetValue(HeadLength, out headLength);
            MarkDirtyRepaint();
        }

        private void Paint(MeshGenerationContext context)
        {
            if (points.Count < 3)
                return;

            var painter = context.painter2D;
            painter.lineCap = LineCap.Round;
            painter.lineJoin = LineJoin.Round;

            var end = points[points.Count - 1];
            var direction = (end - points[points.Count - 3]).normalized;
            var tip = end + direction * (headLength * 0.6f);
            var angle = Mathf.Atan2(direction.y, direction.x);

            StrokePath(painter, outlineColor, lineWidth + outlineWidth * 2f);
            PaintHead(painter, tip, angle, outlineColor, outlineWidth * 2f);
            if (isDotted)
                PaintDots(painter);
            else
                StrokePath(painter, lineColor, lineWidth);
            PaintHead(painter, tip, angle, lineColor, 0f);
        }

        private void StrokePath(Painter2D painter, Color color, float width)
        {
            painter.strokeColor = color;
            painter.lineWidth = width;
            painter.BeginPath();
            painter.MoveTo(points[0]);
            for (var index = 1; index < points.Count; index++)
                painter.LineTo(points[index]);
            painter.Stroke();
        }

        private void PaintDots(Painter2D painter)
        {
            painter.fillColor = lineColor;
            var nextDot = 0f;
            var travelled = 0f;
            for (var index = 1; index < points.Count; index++)
            {
                var length = Vector2.Distance(points[index - 1], points[index]);
                while (length > 0f && nextDot <= travelled + length)
                {
                    painter.BeginPath();
                    painter.Arc(Vector2.Lerp(points[index - 1], points[index], (nextDot - travelled) / length),
                        lineWidth * 0.5f, 0f, 360f);
                    painter.Fill();
                    nextDot += DotSpacing;
                }

                travelled += length;
            }
        }

        private void PaintHead(Painter2D painter, Vector2 tip, float angle, Color color, float border)
        {
            painter.fillColor = color;
            painter.strokeColor = color;
            painter.lineWidth = border;
            painter.BeginPath();
            painter.MoveTo(tip);
            painter.LineTo(tip - Direction(angle - HeadHalfAngle) * headLength);
            painter.LineTo(tip - Direction(angle + HeadHalfAngle) * headLength);
            painter.ClosePath();
            painter.Fill();
            if (border > 0f)
                painter.Stroke();
        }

        private static Vector2 Direction(float angle) => new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
    }
}

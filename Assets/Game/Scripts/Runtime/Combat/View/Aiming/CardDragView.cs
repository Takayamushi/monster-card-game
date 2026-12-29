using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Combat.View
{
    /// <summary>The dotted line from a dragged card to the pointer, with a ring where it would be let go.</summary>
    [UxmlElement]
    public partial class CardDragView : VisualElement
    {
        private const int PointCount = 80;
        private const float DotSpacing = 16f;
        private const float DotRadius = 4f;
        private const float DotBorder = 3f;
        private const float RingRadius = 34f;
        private const float RingWidth = 4f;
        private const float Bend = 0.25f;

        private static readonly CustomStyleProperty<Color> LineColor =
            new CustomStyleProperty<Color>("--drag-line-color");

        private static readonly CustomStyleProperty<Color> OutlineColor =
            new CustomStyleProperty<Color>("--drag-outline-color");

        private Color lineColor;
        private Color outlineColor;
        private Vector2 start;
        private Vector2 end;

        public CardDragView()
        {
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Paint;
            RegisterCallback<CustomStyleResolvedEvent>(resolved =>
            {
                resolved.customStyle.TryGetValue(LineColor, out lineColor);
                resolved.customStyle.TryGetValue(OutlineColor, out outlineColor);
                MarkDirtyRepaint();
            });
        }

        public bool IsShown { get; private set; }

        /// <summary>Draws the line between two points of the panel.</summary>
        public void Show(Vector2 fromPanelPoint, Vector2 toPanelPoint)
        {
            IsShown = true;
            start = this.WorldToLocal(fromPanelPoint);
            end = this.WorldToLocal(toPanelPoint);
            MarkDirtyRepaint();
        }

        public void Hide()
        {
            IsShown = false;
            MarkDirtyRepaint();
        }

        private void Paint(MeshGenerationContext context)
        {
            if (!IsShown)
                return;

            var painter = context.painter2D;
            var control = new Vector2((start.x + end.x) * 0.5f - (end - start).magnitude * Bend * 0.3f,
                (start.y + end.y) * 0.5f - (end - start).magnitude * Bend * 0.3f);
            var previous = start;
            var travelled = DotSpacing;
            for (var index = 1; index <= PointCount; index++)
            {
                var share = index / (float)PointCount;
                var point = Vector2.Lerp(Vector2.Lerp(start, control, share), Vector2.Lerp(control, end, share),
                    share);
                travelled += Vector2.Distance(previous, point);
                previous = point;
                if (travelled < DotSpacing)
                    continue;
                travelled = 0f;
                Disc(painter, point, DotRadius + DotBorder, outlineColor);
                Disc(painter, point, DotRadius, lineColor);
            }

            Ring(painter, outlineColor, RingWidth + DotBorder * 2f);
            Ring(painter, lineColor, RingWidth);
        }

        private static void Disc(Painter2D painter, Vector2 centre, float radius, Color color)
        {
            painter.fillColor = color;
            painter.BeginPath();
            painter.Arc(centre, radius, 0f, 360f);
            painter.Fill();
        }

        private void Ring(Painter2D painter, Color color, float width)
        {
            painter.strokeColor = color;
            painter.lineWidth = width;
            painter.BeginPath();
            painter.Arc(end, RingRadius, 0f, 360f);
            painter.ClosePath();
            painter.Stroke();
        }
    }
}

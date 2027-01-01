using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Zones.View
{
    /// <summary>
    /// The ring on the clicked spot, lying on the ground: a light ring with a dark edge. The colours are in the style
    /// sheet: the text colour is the ring, and the custom property the edge.
    /// </summary>
    [UxmlElement]
    public partial class WalkTargetView : VisualElement
    {
        /// <summary>The outer radius of the dark edge, in metres.</summary>
        private const float Radius = 1.35f;

        private static readonly CustomStyleProperty<Color> EdgeColor =
            new CustomStyleProperty<Color>("--walk-target-edge-color");

        private Color edgeColor;

        public WalkTargetView()
        {
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Paint;
            RegisterCallback<CustomStyleResolvedEvent>(resolved =>
            {
                resolved.customStyle.TryGetValue(EdgeColor, out edgeColor);
                MarkDirtyRepaint();
            });
            Hide();
        }

        public bool IsShown => style.display != DisplayStyle.None;

        /// <summary>Lies the ring around a spot as the camera sees it.</summary>
        public void Show(Camera viewCamera, Vector3 spot)
        {
            var centre = viewCamera.WorldToViewportPoint(spot);
            var across = Mathf.Abs(viewCamera.WorldToViewportPoint(spot + Vector3.right * Radius).x - centre.x);
            var along = Mathf.Abs(viewCamera.WorldToViewportPoint(spot + Vector3.forward * Radius).y - centre.y);
            style.left = Length.Percent((centre.x - across) * 100f);
            style.top = Length.Percent((1f - centre.y - along) * 100f);
            style.width = Length.Percent(across * 200f);
            style.height = Length.Percent(along * 200f);
            style.display = DisplayStyle.Flex;
            MarkDirtyRepaint();
        }

        public void Hide() => style.display = DisplayStyle.None;

        private void Paint(MeshGenerationContext context)
        {
            var painter = context.painter2D;
            Ring(painter, edgeColor, 1f, 0.56f);
            Ring(painter, resolvedStyle.color, 0.91f, 0.64f);
        }

        /// <summary>An oval ring, its two edges as shares of the element's size.</summary>
        private void Ring(Painter2D painter, Color color, float outer, float inner)
        {
            painter.fillColor = color;
            painter.BeginPath();
            Oval(painter, outer);
            Oval(painter, inner);
            painter.Fill(FillRule.OddEven);
        }

        private void Oval(Painter2D painter, float share)
        {
            const int Points = 36;
            var centre = contentRect.center;
            var radius = contentRect.size * (0.5f * share);
            for (var index = 0; index <= Points; index++)
            {
                var angle = Mathf.PI * 2f * index / Points;
                var point = centre + new Vector2(Mathf.Cos(angle) * radius.x, Mathf.Sin(angle) * radius.y);
                if (index == 0)
                    painter.MoveTo(point);
                else
                    painter.LineTo(point);
            }

            painter.ClosePath();
        }
    }
}

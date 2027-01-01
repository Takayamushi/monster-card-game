using UnityEngine.UIElements;
using UnityEngine;

namespace Game.Dialogue.View
{
    /// <summary>The shape after Next, a triangle pointing down, and after Close, a square.</summary>
    [UxmlElement]
    public partial class NextMark : VisualElement
    {
        private bool isClose;

        public NextMark()
        {
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Paint;
        }

        public bool IsClose
        {
            get => isClose;
            set
            {
                if (isClose == value)
                    return;
                isClose = value;
                MarkDirtyRepaint();
            }
        }

        private void Paint(MeshGenerationContext context)
        {
            var area = contentRect;
            var painter = context.painter2D;
            painter.fillColor = resolvedStyle.color;
            painter.BeginPath();
            if (isClose)
            {
                var inset = area.width * 0.1f;
                painter.MoveTo(new Vector2(area.xMin + inset, area.yMin + inset));
                painter.LineTo(new Vector2(area.xMax - inset, area.yMin + inset));
                painter.LineTo(new Vector2(area.xMax - inset, area.yMax - inset));
                painter.LineTo(new Vector2(area.xMin + inset, area.yMax - inset));
            }
            else
            {
                var top = area.center.y - area.height * 0.35f;
                painter.MoveTo(new Vector2(area.xMin, top));
                painter.LineTo(new Vector2(area.xMax, top));
                painter.LineTo(new Vector2(area.center.x, top + area.height * 0.7f));
            }

            painter.ClosePath();
            painter.Fill();
        }
    }
}

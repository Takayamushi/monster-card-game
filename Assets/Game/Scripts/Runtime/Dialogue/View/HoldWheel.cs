using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Dialogue.View
{
    /// <summary>
    /// A wheel that fills clockwise from the top. Its ring and size are in the style sheet, and the text colour there
    /// is the colour of the fill.
    /// </summary>
    [UxmlElement]
    public partial class HoldWheel : VisualElement
    {
        private float fill;

        public HoldWheel()
        {
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Paint;
        }

        /// <summary>From 0, empty, to 1, full.</summary>
        public float Fill
        {
            get => fill;
            set
            {
                var clamped = Mathf.Clamp01(value);
                if (Mathf.Approximately(clamped, fill))
                    return;
                fill = clamped;
                MarkDirtyRepaint();
            }
        }

        private void Paint(MeshGenerationContext context)
        {
            if (fill <= 0f)
                return;
            var centre = contentRect.center;
            var radius = Mathf.Min(contentRect.width, contentRect.height) * 0.5f;
            var painter = context.painter2D;
            painter.fillColor = resolvedStyle.color;
            painter.BeginPath();
            painter.MoveTo(centre);
            painter.Arc(centre, radius, -90f, -90f + 360f * fill);
            painter.ClosePath();
            painter.Fill();
        }
    }
}

using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Combat.View
{
    /// <summary>The play triangle, stop square or replay arrow on the demo button.</summary>
    [UxmlElement]
    public partial class DemoButtonIcon : VisualElement
    {
        private static readonly CustomStyleProperty<Color> IconColor =
            new CustomStyleProperty<Color>("--icon-color");

        private Color iconColor;
        private DemoButtonState demoButtonState;

        public DemoButtonIcon()
        {
            generateVisualContent += Paint;
            RegisterCallback<CustomStyleResolvedEvent>(ReadStyle);
        }

        internal void Show(DemoButtonState state)
        {
            demoButtonState = state;
            MarkDirtyRepaint();
        }

        private void ReadStyle(CustomStyleResolvedEvent resolved)
        {
            resolved.customStyle.TryGetValue(IconColor, out iconColor);
            MarkDirtyRepaint();
        }

        private void Paint(MeshGenerationContext context)
        {
            var size = Mathf.Min(layout.width, layout.height);
            if (size <= 0f)
                return;

            var painter = context.painter2D;
            painter.fillColor = iconColor;
            painter.strokeColor = iconColor;
            painter.lineWidth = size / 6f;
            painter.BeginPath();
            switch (demoButtonState)
            {
                case DemoButtonState.Play:
                    painter.MoveTo(new Vector2(size * 0.1f, 0f));
                    painter.LineTo(new Vector2(size * 0.95f, size * 0.5f));
                    painter.LineTo(new Vector2(size * 0.1f, size));
                    break;
                case DemoButtonState.Stop:
                    painter.MoveTo(new Vector2(size * 0.05f, size * 0.05f));
                    painter.LineTo(new Vector2(size * 0.95f, size * 0.05f));
                    painter.LineTo(new Vector2(size * 0.95f, size * 0.95f));
                    painter.LineTo(new Vector2(size * 0.05f, size * 0.95f));
                    break;
                default:
                    // Most of a circle, then an arrow head at its open end.
                    var centre = new Vector2(size * 0.5f, size * 0.5f);
                    painter.Arc(centre, size * 0.42f, 0f, 300f);
                    painter.Stroke();
                    painter.BeginPath();
                    painter.MoveTo(new Vector2(size * 0.55f, 0f));
                    painter.LineTo(new Vector2(size, size * 0.12f));
                    painter.LineTo(new Vector2(size * 0.68f, size * 0.45f));
                    break;
            }

            painter.ClosePath();
            painter.Fill();
        }
    }
}

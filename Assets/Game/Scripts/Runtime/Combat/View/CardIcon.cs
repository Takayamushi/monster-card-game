using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Combat.View
{
    /// <summary>
    /// A card type's shape, a heart or crossed swords, painted so that it needs no font or picture. The style sheet
    /// gives the colour.
    /// </summary>
    [UxmlElement]
    public partial class CardIcon : VisualElement
    {
        private static readonly CustomStyleProperty<Color> IconColor =
            new CustomStyleProperty<Color>("--icon-color");

        private Color iconColor;
        private CardIconShape cardIconShape;

        public CardIcon()
        {
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Paint;
            RegisterCallback<CustomStyleResolvedEvent>(ReadStyle);
        }

        [UxmlAttribute]
        public CardIconShape Shape
        {
            get => cardIconShape;
            set
            {
                cardIconShape = value;
                MarkDirtyRepaint();
            }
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

            var origin = new Vector2((layout.width - size) * 0.5f, (layout.height - size) * 0.5f);
            Vector2 At(float x, float y) => origin + new Vector2(x, y) * size;

            var painter = context.painter2D;
            painter.fillColor = iconColor;
            painter.strokeColor = iconColor;
            painter.BeginPath();
            switch (cardIconShape)
            {
                case CardIconShape.Circle:
                    painter.Arc(At(0.5f, 0.5f), size * 0.5f, 0f, 360f);
                    break;
                case CardIconShape.Square:
                    painter.MoveTo(At(0.05f, 0.05f));
                    painter.LineTo(At(0.95f, 0.05f));
                    painter.LineTo(At(0.95f, 0.95f));
                    painter.LineTo(At(0.05f, 0.95f));
                    break;
                case CardIconShape.Triangle:
                    painter.MoveTo(At(0.5f, 0.02f));
                    painter.LineTo(At(1f, 0.95f));
                    painter.LineTo(At(0f, 0.95f));
                    break;
                case CardIconShape.Heart:
                    painter.MoveTo(At(0.5f, 0.95f));
                    painter.BezierCurveTo(At(-0.25f, 0.45f), At(0.1f, -0.15f), At(0.5f, 0.28f));
                    painter.BezierCurveTo(At(0.9f, -0.15f), At(1.25f, 0.45f), At(0.5f, 0.95f));
                    break;
                default:
                    painter.lineWidth = size * 0.12f;
                    painter.MoveTo(At(0.08f, 0.08f));
                    painter.LineTo(At(0.92f, 0.92f));
                    painter.MoveTo(At(0.92f, 0.08f));
                    painter.LineTo(At(0.08f, 0.92f));
                    // The guards.
                    painter.MoveTo(At(0.55f, 0.88f));
                    painter.LineTo(At(0.88f, 0.55f));
                    painter.MoveTo(At(0.12f, 0.55f));
                    painter.LineTo(At(0.45f, 0.88f));
                    painter.Stroke();
                    return;
            }

            painter.ClosePath();
            painter.Fill();
        }
    }
}

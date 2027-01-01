using UnityEngine;
using UnityEngine.UIElements;

namespace Game.WorldMap.View
{
    /// <summary>
    /// The ring in the center of the screen that points where a held finger or mouse button walks. Its looks are in
    /// WalkRing.uss.
    /// </summary>
    [UxmlElement]
    public partial class WalkRingView : VisualElement
    {
        private const string HiddenClass = "walk-ring--hidden";

        private Vector2 direction;

        public WalkRingView()
        {
            pickingMode = PickingMode.Ignore;
            AddToClassList("walk-ring");
            AddToClassList(HiddenClass);
            generateVisualContent += Paint;
        }

        public bool IsShown => !ClassListContains(HiddenClass);

        /// <summary>Which way it points, with y upwards. Zero hides it.</summary>
        public Vector2 Direction
        {
            get => direction;
            set
            {
                if (direction == value)
                    return;
                direction = value;
                EnableInClassList(HiddenClass, value == Vector2.zero);
                MarkDirtyRepaint();
            }
        }

        private void Paint(MeshGenerationContext context)
        {
            var radius = Mathf.Min(contentRect.width, contentRect.height) * 0.5f;
            var centre = contentRect.center;
            // Screen y goes down.
            var along = new Vector2(direction.x, -direction.y);
            var across = new Vector2(-along.y, along.x);
            var painter = context.painter2D;
            painter.fillColor = resolvedStyle.color;

            painter.BeginPath();
            painter.MoveTo(centre + along * (radius * 0.87f));
            painter.LineTo(centre + along * (radius * 0.4f) + across * (radius * 0.33f));
            painter.LineTo(centre + along * (radius * 0.4f) - across * (radius * 0.33f));
            painter.ClosePath();
            painter.Fill();

            painter.BeginPath();
            painter.Arc(centre, radius * 0.12f, 0f, 360f);
            painter.Fill();
        }
    }
}

using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Zones.View
{
    /// <summary>
    /// The name over a way to the world map: it sits above the banner, stays inside the safe area and takes no press.
    /// </summary>
    public class ExitNameView
    {
        private readonly VisualElement name;

        public ExitNameView(VisualElement root)
        {
            name = root.Q("exit-name");
            Hide();
        }

        public bool IsShown => name.style.display != DisplayStyle.None;

        public void Show(Camera viewCamera, Vector3 anchor, Rect safeArea)
        {
            if (name.panel == null)
                return;

            name.style.display = DisplayStyle.Flex;
            var screenPoint = viewCamera.WorldToScreenPoint(anchor);
            var safeMinimum = ToPanel(new Vector2(safeArea.xMin, safeArea.yMax));
            var safeMaximum = ToPanel(new Vector2(safeArea.xMax, safeArea.yMin));
            var size = new Vector2(name.resolvedStyle.width, name.resolvedStyle.height);
            // The size is not known in the first frame it shows.
            if (float.IsNaN(size.x) || float.IsNaN(size.y))
                size = Vector2.zero;
            var bottomCentre = Keep(ToPanel(screenPoint), size,
                Rect.MinMaxRect(safeMinimum.x, safeMinimum.y, safeMaximum.x, safeMaximum.y));
            name.style.left = bottomCentre.x;
            name.style.top = bottomCentre.y;
        }

        public void Hide() => name.style.display = DisplayStyle.None;

        /// <summary>
        /// Where the middle of a box's underside goes so that the box is inside an area, with y downwards.
        /// </summary>
        public static Vector2 Keep(Vector2 bottomCentre, Vector2 size, Rect area) => new Vector2(
            Mathf.Clamp(bottomCentre.x, area.xMin + size.x * 0.5f, area.xMax - size.x * 0.5f),
            Mathf.Clamp(bottomCentre.y, area.yMin + size.y, area.yMax));

        /// <param name="screenPosition">Measured from the bottom left.</param>
        private Vector2 ToPanel(Vector2 screenPosition) => RuntimePanelUtils.ScreenToPanel(name.panel,
            new Vector2(screenPosition.x, Screen.height - screenPosition.y));
    }
}

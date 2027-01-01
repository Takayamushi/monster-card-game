using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Zones.View
{
    /// <summary>The ring and knob of the thumbstick, where the thumb landed.</summary>
    public class ThumbstickView
    {
        private readonly VisualElement ring;
        private readonly VisualElement knob;

        public ThumbstickView(VisualElement root)
        {
            ring = root.Q("thumbstick");
            knob = root.Q("thumbstick-knob");
            Hide();
        }

        public bool IsShown => ring.style.display != DisplayStyle.None;

        /// <param name="screenCentre">Where the thumb landed, in screen pixels from the bottom left.</param>
        /// <param name="stick">The stick's place, of length 1 at the ring, with y up.</param>
        public void Show(Vector2 screenCentre, Vector2 stick)
        {
            if (ring.panel == null)
                return;

            var centre = RuntimePanelUtils.ScreenToPanel(ring.panel,
                new Vector2(screenCentre.x, Screen.height - screenCentre.y));
            ring.style.display = DisplayStyle.Flex;
            ring.style.left = centre.x;
            ring.style.top = centre.y;
            var reach = ring.resolvedStyle.width * 0.5f;
            if (float.IsNaN(reach))
                return;
            knob.style.translate = new Translate(stick.x * reach, -stick.y * reach);
        }

        public void Hide() => ring.style.display = DisplayStyle.None;
    }
}

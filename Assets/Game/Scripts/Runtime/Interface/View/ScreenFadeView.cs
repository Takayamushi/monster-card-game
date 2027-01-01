using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Interface.View
{
    /// <summary>Darkens the whole screen and clears it again, over an element that covers it.</summary>
    public class ScreenFadeView
    {
        private readonly VisualElement cover;

        public ScreenFadeView(VisualElement cover)
        {
            this.cover = cover;
            Darkness = 0f;
        }

        /// <summary>From 0, clear, to 1, dark.</summary>
        public float Darkness
        {
            get => cover.style.opacity.value;
            set
            {
                var darkness = Mathf.Clamp01(value);
                cover.style.opacity = darkness;
                cover.style.display = darkness > 0f ? DisplayStyle.Flex : DisplayStyle.None;
            }
        }
    }
}

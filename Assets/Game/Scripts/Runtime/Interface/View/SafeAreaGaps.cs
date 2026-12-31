using UnityEngine;

namespace Game.Interface.View
{
    /// <summary>
    /// The room a screen leaves beside and below its panels, on top of their own margins, to keep clear of a phone's
    /// camera, rounded corners and swipe bar. Sizes are in panel pixels. Both are 0 where the whole screen is safe.
    /// </summary>
    public readonly struct SafeAreaGaps
    {
        /// <summary>The space kept between a panel and the edge of the safe area.</summary>
        private const float SafeMargin = 8f;

        /// <summary>The margin panels already keep from the edge of the screen, as --screen-margin.</summary>
        private const float ScreenMargin = 24f;

        private SafeAreaGaps(float side, float bottom, float bottomShare)
        {
            Side = side;
            Bottom = bottom;
            BottomShare = bottomShare;
        }

        /// <summary>The same on the left and right, so that nothing moves when the phone is turned round.</summary>
        public float Side { get; }

        public float Bottom { get; }

        /// <summary>The bottom gap as a share of the panel's height.</summary>
        public float BottomShare { get; }

        /// <summary>
        /// The gaps for a safe area given in screen pixels from the bottom left corner, on a panel that covers the
        /// screen.
        /// </summary>
        public static SafeAreaGaps Of(Rect safeArea, Vector2 screenSize, Vector2 panelSize)
        {
            var panelPerScreen = panelSize.x / screenSize.x;
            var sideInset = Mathf.Max(safeArea.xMin, screenSize.x - safeArea.xMax) * panelPerScreen;
            var bottomInset = safeArea.yMin * panelPerScreen;
            var bottom = GapFor(bottomInset);
            return new SafeAreaGaps(GapFor(sideInset), bottom, bottom / panelSize.y);
        }

        private static float GapFor(float inset) => Mathf.Max(0f, inset + SafeMargin - ScreenMargin);
    }
}

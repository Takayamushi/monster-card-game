using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Interface.View
{
    /// <summary>Tells whether a press on the screen is on a button, as such a press never walks.</summary>
    public static class ButtonPress
    {
        /// <summary>The class of elements over the world that a press does not walk from.</summary>
        public const string WalkBlockingClass = "walk-blocking";

        /// <param name="screenPosition">Measured from the bottom left, as the input devices give it.</param>
        /// <param name="buttonClass">The class that marks the screen's buttons.</param>
        public static bool IsOnButton(VisualElement root, Vector2 screenPosition, string buttonClass)
        {
            if (root.panel == null)
                return false;

            var panelPosition = RuntimePanelUtils.ScreenToPanel(root.panel,
                new Vector2(screenPosition.x, Screen.height - screenPosition.y));
            for (var element = root.panel.Pick(panelPosition); element != null; element = element.parent)
            {
                if (element.ClassListContains(buttonClass))
                    return true;
            }

            return false;
        }
    }
}

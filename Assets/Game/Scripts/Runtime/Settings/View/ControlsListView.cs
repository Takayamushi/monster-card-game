using UnityEngine.UIElements;

namespace Game.Settings.View
{
    /// <summary>The list of what every button does. Its words are in the layout.</summary>
    public class ControlsListView
    {
        private const string HiddenClass = "overlay--hidden";

        private readonly VisualElement page;

        internal ControlsListView(VisualElement root)
        {
            page = root.Q("controls-page");
        }

        public bool IsShown => !page.ClassListContains(HiddenClass);

        internal void SetShown(bool isShown) => page.EnableInClassList(HiddenClass, !isShown);
    }
}

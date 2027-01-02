#if UNITY_EDITOR
using Game.OverworldMenu.Controller;
using UnityEngine.UIElements;

namespace Game.OverworldMenu.PlayTests
{
    /// <summary>
    /// A made-up screen with a right side, standing in for the screens that are not built yet. It notes what the menu
    /// asks of it.
    /// </summary>
    public class TestPanelScreen : OverworldMenuPanelScreen
    {
        private Label contents;

        public string ScreenName { get; set; }
        public bool IsShown => contents != null;
        public bool IsEntered { get; private set; }
        public OverworldMenuCommand LastCommand { get; private set; }

        public override string EntryName => ScreenName;

        public override void Show(VisualElement panel)
        {
            contents = new Label(ScreenName);
            panel.Add(contents);
        }

        public override void Enter() => IsEntered = true;

        public override void Leave() => IsEntered = false;

        public override void Perform(OverworldMenuCommand overworldMenuCommand) => LastCommand = overworldMenuCommand;

        public override void Close()
        {
            contents?.RemoveFromHierarchy();
            contents = null;
        }
    }
}
#endif

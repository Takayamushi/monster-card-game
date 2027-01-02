using UnityEngine.UIElements;

namespace Game.OverworldMenu.Controller
{
    /// <summary>
    /// A screen shown on the right of the menu as soon as its entry is chosen. Going into it moves the keys to it.
    /// </summary>
    public abstract class OverworldMenuPanelScreen : OverworldMenuScreen
    {
        /// <summary>What Enter or A does inside it, for the key names under the list. Null for nothing.</summary>
        public virtual string PressActionText => null;

        /// <summary>Puts its contents into the right side of the menu. <see cref="OverworldMenuScreen.Close"/> takes
        /// them out again.</summary>
        public abstract void Show(VisualElement panel);

        /// <summary>The keys are now its own.</summary>
        public virtual void Enter()
        {
        }

        /// <summary>The keys are back with the list.</summary>
        public virtual void Leave()
        {
        }
    }
}

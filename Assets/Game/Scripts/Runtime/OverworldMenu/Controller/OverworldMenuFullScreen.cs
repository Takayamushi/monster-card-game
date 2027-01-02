using System;
using UnityEngine.UIElements;

namespace Game.OverworldMenu.Controller
{
    /// <summary>
    /// A screen that opens over the menu only when its entry is pressed, and returns to the same entry when closed.
    /// </summary>
    public abstract class OverworldMenuFullScreen : OverworldMenuScreen
    {
        /// <summary>It was closed, so the menu shows again.</summary>
        public event Action Closed;

        /// <summary>It was closed by the button that leaves all menus at once.</summary>
        public event Action MenusLeft;

        public abstract bool IsOpen { get; }

        /// <summary>Whether keys belong to this screen, so that the menu leaves them alone.</summary>
        public virtual bool HoldsInput => false;

        public abstract void Open(VisualElement root);

        protected void RaiseClosed() => Closed?.Invoke();

        protected void RaiseMenusLeft() => MenusLeft?.Invoke();
    }
}

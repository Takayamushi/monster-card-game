using UnityEngine;

namespace Game.OverworldMenu.Controller
{
    /// <summary>
    /// What every screen of the overworld menu shares: its name, whether it is listed, its keys and closing. A new
    /// screen derives from <see cref="OverworldMenuPanelScreen"/> or <see cref="OverworldMenuFullScreen"/> and is added
    /// to the menu's list of screens, without changing the menu.
    /// </summary>
    public abstract class OverworldMenuScreen : MonoBehaviour
    {
        /// <summary>The words of its entry in the list.</summary>
        public abstract string EntryName { get; }

        /// <summary>An unavailable screen has no entry.</summary>
        public virtual bool IsAvailable => true;

        /// <summary>A key or gamepad button the menu passes on while the screen is being used.</summary>
        public virtual void Perform(OverworldMenuCommand overworldMenuCommand)
        {
        }

        public abstract void Close();
    }
}

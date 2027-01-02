using UnityEngine;

namespace Game.OverworldMenu.Controller
{
    /// <summary>
    /// The part of the overworld under the menu: it says whether the menu may open and stops while it is open. The world
    /// itself knows nothing of the menu.
    /// </summary>
    public abstract class OverworldMenuWorld : MonoBehaviour
    {
        /// <summary>False during a conversation and other things the menu must not cover.</summary>
        public virtual bool CanOpenMenu => true;

        /// <summary>Esc has something to close in the world first, so it does not open the menu.</summary>
        public virtual bool TakesEscape => false;

        public abstract void SetStopped(bool isStopped);
    }
}

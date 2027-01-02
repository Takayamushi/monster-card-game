using Game.Zones.Controller;
using SharedEngine.SimpleDialogueSystem;
using UnityEngine;

namespace Game.OverworldMenu.Controller
{
    /// <summary>The menu in a zone: not during a dialogue or a change of rooms, and no walking while it is open.
    /// </summary>
    public class ZoneMenuWorld : OverworldMenuWorld
    {
        [SerializeField] private ZoneWalkController zoneWalkController;

        public override bool CanOpenMenu => !DialogueSystem.IsShowing && !zoneWalkController.IsChangingRoom;

        /// <summary>Set by the scene builder.</summary>
        public void Connect(ZoneWalkController walkController) => zoneWalkController = walkController;

        public override void SetStopped(bool isStopped) => zoneWalkController.IsPaused = isStopped;
    }
}

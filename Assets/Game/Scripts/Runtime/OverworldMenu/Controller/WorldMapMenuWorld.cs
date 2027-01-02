using Game.WorldMap.Controller;
using UnityEngine;

namespace Game.OverworldMenu.Controller
{
    /// <summary>The menu on the world map: Esc closes an open message first, and no travel while it is open.</summary>
    public class WorldMapMenuWorld : OverworldMenuWorld
    {
        [SerializeField] private WorldMapTravelController worldMapTravelController;

        public override bool TakesEscape => worldMapTravelController.PromptView is { IsMessageShown: true };

        /// <summary>Set by the scene builder.</summary>
        public void Connect(WorldMapTravelController travelController) => worldMapTravelController = travelController;

        public override void SetStopped(bool isStopped) => worldMapTravelController.IsPaused = isStopped;
    }
}

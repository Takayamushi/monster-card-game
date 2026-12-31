using Game.WorldMap.View;
using UnityEngine;

namespace Game.WorldMap.Controller
{
    /// <summary>Shows the map with the hero on the starting node.</summary>
    public class WorldMapSceneController : MonoBehaviour
    {
        [SerializeField] private WorldMapDefinition worldMap;
        [SerializeField] private WorldMapView worldMapView;

        public WorldMapDefinition WorldMap => worldMap;
        public WorldMapView WorldMapView => worldMapView;

        /// <summary>Set by the scene builder.</summary>
        public void Connect(WorldMapDefinition shownWorldMap, WorldMapView view)
        {
            worldMap = shownWorldMap;
            worldMapView = view;
        }

        private void Start() => worldMapView.Show(worldMap, worldMap.startNodeId);
    }
}

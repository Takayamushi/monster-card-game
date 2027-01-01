using Game.WorldMap.View;
using UnityEngine;

namespace Game.WorldMap.Controller
{
    /// <summary>Shows the map with the hero on the starting node, and starts the travel there.</summary>
    public class WorldMapSceneController : MonoBehaviour
    {
        [SerializeField] private WorldMapDefinition worldMap;
        [SerializeField] private WorldMapViewSettings worldMapViewSettings;
        [SerializeField] private WorldMapView worldMapView;
        [SerializeField] private WorldMapTravelController worldMapTravelController;

        [SerializeField, Tooltip("Opens the gate, until the key item does (T-86)")]
        private bool isGateOpen;

        private bool hasBeenEdited;

        public WorldMapDefinition WorldMap => worldMap;
        public WorldMapView WorldMapView => worldMapView;
        public WorldMapTravelController TravelController => worldMapTravelController;

        /// <summary>Set by the scene builder.</summary>
        public void Connect(WorldMapDefinition shownWorldMap, WorldMapViewSettings settings, WorldMapView view,
            WorldMapTravelController travelController)
        {
            worldMap = shownWorldMap;
            worldMapViewSettings = settings;
            worldMapView = view;
            worldMapTravelController = travelController;
        }

        private void Start()
        {
            worldMapView.Show(worldMap, worldMap.startNodeId, isGateOpen);
            var travel = new WorldMapTravel(worldMap, worldMap.startNodeId) { IsGateOpen = isGateOpen };
            worldMapTravelController.Begin(travel, worldMapViewSettings);
        }

        /// <summary>So that ticking the checkbox while the game runs shows at once.</summary>
        private void Update()
        {
            if (!hasBeenEdited)
                return;
            hasBeenEdited = false;
            worldMapTravelController.SetGateOpen(isGateOpen);
        }

        /// <summary>Shapes cannot be made in here, so the change is made in the next Update.</summary>
        private void OnValidate() => hasBeenEdited = Application.isPlaying;
    }
}

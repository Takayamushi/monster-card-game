using System.IO;
using Game.WorldMap.Controller;
using Game.WorldMap.View;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.WorldMap.Editor
{
    /// <summary>
    /// Creates the world map scene and its assets. Assets that exist are kept, with any values edited in them. The
    /// scene is left out of the build until the main menu can open it.
    /// </summary>
    public static class WorldMapSceneBuilder
    {
        public const string ScenePath = "Assets/Game/Scenes/WorldMap.unity";
        public const string WorldMapAssetPath = "Assets/Game/Data/WorldMap/WorldMap.asset";
        private const string ViewSettingsPath = "Assets/Game/Data/WorldMap/WorldMapViewSettings.asset";
        private const string MaterialPath = "Assets/Game/Art/Materials/FlatShape.mat";
        private const string ShaderName = "Universal Render Pipeline/Unlit";
        private const string PanelSettingsPath = "Assets/Game/UI/Combat/CombatPanelSettings.asset";
        private const string ScreenPath = "Assets/Game/UI/WorldMap/WorldMap.uxml";

        [MenuItem("Game/Build world map scene")]
        public static void Build()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var worldMap = LoadOrCreate(WorldMapAssetPath, CreateStartingWorldMap);
            var worldMapViewSettings = LoadOrCreate(ViewSettingsPath, CreateViewSettings);

            var cameraObject = new GameObject("Map camera", typeof(Camera), typeof(AudioListener))
                { tag = "MainCamera" };
            var worldMapCamera = cameraObject.AddComponent<WorldMapCamera>();
            // So that the Game view looks right before the scene is played.
            worldMapCamera.Connect(worldMapViewSettings);

            var mapObject = new GameObject("World map");
            var uiDocument = mapObject.AddComponent<UIDocument>();
            uiDocument.panelSettings = Load<PanelSettings>(PanelSettingsPath);
            uiDocument.visualTreeAsset = Load<VisualTreeAsset>(ScreenPath);
            var worldMapView = mapObject.AddComponent<WorldMapView>();
            worldMapView.Connect(worldMapViewSettings, worldMapCamera, uiDocument);
            var arrowsView = mapObject.AddComponent<WorldMapArrowsView>();
            arrowsView.Connect(worldMapViewSettings);
            var travelController = mapObject.AddComponent<WorldMapTravelController>();
            travelController.Connect(worldMapView, arrowsView, worldMapCamera, uiDocument);
            mapObject.AddComponent<WorldMapSceneController>()
                .Connect(worldMap, worldMapViewSettings, worldMapView, travelController);

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
        }

        private static WorldMapViewSettings CreateViewSettings()
        {
            var worldMapViewSettings = ScriptableObject.CreateInstance<WorldMapViewSettings>();
            worldMapViewSettings.shapeMaterial = LoadOrCreate(MaterialPath,
                () => new Material(Shader.Find(ShaderName)));
            return worldMapViewSettings;
        }

        /// <summary>The approved layout, in metres: a hundredth of the pixels of the 1920 by 1080 picture.</summary>
        private static WorldMapDefinition CreateStartingWorldMap()
        {
            var worldMap = ScriptableObject.CreateInstance<WorldMapDefinition>();
            worldMap.startNodeId = "old-road";
            worldMap.nodes = new[]
            {
                Node("old-road", "Old Road", WorldMapNodeType.Stop, new Vector2(-5.4f, -3.1f),
                    new Vector2(0f, -0.54f), WorldMapNameSide.Centre),
                Node("crossroads", "Crossroads", WorldMapNodeType.Stop, new Vector2(-1.4f, -0.8f),
                    new Vector2(-0.48f, 0.36f), WorldMapNameSide.Left),
                Node("old-forest", "Old Forest", WorldMapNodeType.Zone, new Vector2(-3.2f, 2.9f),
                    new Vector2(0f, -0.84f), WorldMapNameSide.Centre),
                Node("standing-stones", "Standing Stones", WorldMapNodeType.Lore, new Vector2(0.5f, -3.75f),
                    new Vector2(0f, -0.51f), WorldMapNameSide.Centre),
                Gate("old-gate", "Old Gate", new Vector2(2.2f, -0.2f), new Vector2(-0.12f, -0.54f),
                    "Look at the gate", "The gate is locked.", "The key is somewhere in Old Forest."),
                Node("roads-end", "Road’s End", WorldMapNodeType.End, new Vector2(5.3f, 2.1f),
                    new Vector2(0.5f, -0.04f), WorldMapNameSide.Right)
            };
            worldMap.paths = new[]
            {
                Path("old-road", "crossroads", new Vector2(-4.2f, -3.3f), new Vector2(-3.2f, -1f)),
                Path("crossroads", "old-forest", new Vector2(-1.1f, 0.7f), new Vector2(0.5f, 0.7f),
                    new Vector2(0f, 1.8f), new Vector2(-0.5f, 2.9f), new Vector2(-1.7f, 2.1f)),
                Path("crossroads", "standing-stones", new Vector2(-1.5f, -2.5f), new Vector2(-1f, -3.6f)),
                Path("crossroads", "old-gate", new Vector2(0.2f, -1f), new Vector2(0.8f, -0.2f)),
                Path("old-gate", "roads-end", new Vector2(3.7f, -0.2f), new Vector2(3.7f, 1.7f))
            };
            worldMap.paths[4].isBehindGate = true;
            return worldMap;
        }

        private static WorldMapNode Node(string id, string displayName, WorldMapNodeType nodeType, Vector2 position,
            Vector2 nameOffset, WorldMapNameSide nameSide) => new WorldMapNode
        {
            id = id, displayName = displayName, nodeType = nodeType, position = position, nameOffset = nameOffset,
            nameSide = nameSide
        };

        private static WorldMapNode Gate(string id, string displayName, Vector2 position, Vector2 nameOffset,
            string buttonText, string messageTitle, string messageText)
        {
            var gate = Node(id, displayName, WorldMapNodeType.Gate, position, nameOffset, WorldMapNameSide.Centre);
            gate.buttonText = buttonText;
            gate.messageTitle = messageTitle;
            gate.messageText = messageText;
            return gate;
        }

        private static WorldMapPath Path(string fromNodeId, string toNodeId, params Vector2[] curvePoints) =>
            new WorldMapPath { fromNodeId = fromNodeId, toNodeId = toNodeId, curvePoints = curvePoints };

        private static TAsset LoadOrCreate<TAsset>(string path, System.Func<TAsset> create) where TAsset : Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<TAsset>(path);
            if (asset != null)
                return asset;

            Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path));
            AssetDatabase.Refresh();
            asset = create();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static TAsset Load<TAsset>(string path) where TAsset : Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<TAsset>(path);
            if (asset == null)
                throw new FileNotFoundException(path);
            return asset;
        }
    }
}

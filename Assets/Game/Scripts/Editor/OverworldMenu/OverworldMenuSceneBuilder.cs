using System.IO;
using System.Linq;
using Game.OverworldMenu.Controller;
using Game.Settings.Controller;
using Game.WorldMap.Controller;
using Game.Zones.Controller;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.OverworldMenu.Editor
{
    /// <summary>
    /// Adds the overworld menu to the zone and world map scenes. Run it again after rebuilding either of them.
    /// </summary>
    public static class OverworldMenuSceneBuilder
    {
        private const string ZoneScenePath = "Assets/Game/Scenes/Zone.unity";
        private const string WorldMapScenePath = "Assets/Game/Scenes/WorldMap.unity";
        private const string MenuPath = "Assets/Game/UI/OverworldMenu/OverworldMenu.uxml";
        private const string EntryPath = "Assets/Game/UI/OverworldMenu/OverworldMenuEntry.uxml";
        private const string SettingsPath = "Assets/Game/UI/Settings/Settings.uxml";
        private const string QuitQuestionPath = "Assets/Game/UI/Interface/QuitQuestion.uxml";
        private const string PanelSettingsPath = "Assets/Game/UI/Combat/CombatPanelSettings.asset";
        private const string ObjectName = "Overworld menu";

        /// <summary>Above the screens of the world, below the dialogue screen.</summary>
        private const int SortingOrder = 20;

        [MenuItem("Game/Add overworld menu to zone and world map scenes")]
        public static void Build()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            Add(ZoneScenePath, menuObject =>
            {
                var world = menuObject.AddComponent<ZoneMenuWorld>();
                world.Connect(Find<ZoneWalkController>());
                return world;
            });
            Add(WorldMapScenePath, menuObject =>
            {
                var world = menuObject.AddComponent<WorldMapMenuWorld>();
                world.Connect(Find<WorldMapTravelController>());
                return world;
            });
        }

        private static void Add(string scenePath, System.Func<GameObject, OverworldMenuWorld> addWorld)
        {
            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            foreach (var oldObject in scene.GetRootGameObjects().Where(root => root.name == ObjectName))
                Object.DestroyImmediate(oldObject);

            var menuObject = new GameObject(ObjectName);
            var uiDocument = menuObject.AddComponent<UIDocument>();
            uiDocument.panelSettings = Load<PanelSettings>(PanelSettingsPath);
            uiDocument.sortingOrder = SortingOrder;

            var settingsController = menuObject.AddComponent<SettingsController>();
            settingsController.Connect(Load<VisualTreeAsset>(SettingsPath));
            var settingsScreen = menuObject.AddComponent<SettingsMenuScreen>();
            settingsScreen.Connect(settingsController);
            var quitScreen = menuObject.AddComponent<QuitMenuScreen>();
            quitScreen.Connect(Load<VisualTreeAsset>(QuitQuestionPath));

            menuObject.AddComponent<OverworldMenuController>().Connect(Load<VisualTreeAsset>(MenuPath),
                Load<VisualTreeAsset>(EntryPath), addWorld(menuObject),
                new OverworldMenuScreen[] { settingsScreen, quitScreen });

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        private static TComponent Find<TComponent>() where TComponent : Component
        {
            var component = Object.FindFirstObjectByType<TComponent>();
            if (component == null)
                throw new System.InvalidOperationException(
                    $"The scene has no {typeof(TComponent).Name}. Build the scene first.");
            return component;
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

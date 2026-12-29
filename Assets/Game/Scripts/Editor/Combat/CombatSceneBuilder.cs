using System.IO;
using System.Linq;
using Game.Cards.Controller;
using Game.Combat.Controller;
using Game.Combat.View;
using Game.Data;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

namespace Game.Combat.Editor
{
    /// <summary>
    /// Creates the Combat scene and the assets it uses. Assets that exist are kept, with any values edited in them.
    /// </summary>
    public static class CombatSceneBuilder
    {
        public const string ScenePath = "Assets/Game/Scenes/Combat.unity";
        public const string SettingsPath = "Assets/Game/Data/BoardViewSettings.asset";
        private const string MaterialPath = "Assets/Game/Art/Materials/PlainShape.mat";
        private const string PanelSettingsPath = "Assets/Game/UI/Combat/CombatPanelSettings.asset";
        private const string ThemePath = "Assets/Game/UI/Combat/CombatTheme.tss";
        private const string ScreenPath = "Assets/Game/UI/Combat/CombatScreen.uxml";
        private const string BadgePath = "Assets/Game/UI/Combat/PieceBadge.uxml";

        private const string EffectLabelPath = "Assets/Game/UI/Combat/EffectLabel.uxml";
        private const string HudPath = "Assets/Game/UI/Combat/CombatHud.uxml";
        private const string HandCardPath = "Assets/Game/UI/Combat/HandCard.uxml";
        private const string MonsterPreviewPath = "Assets/Game/UI/Combat/MonsterPreview.uxml";

        private const string DeckBuilderPanelSettingsPath = "Assets/Game/UI/Cards/DeckBuilderPanelSettings.asset";
        private const string DeckBuilderPath = "Assets/Game/UI/Cards/DeckBuilder.uxml";
        private const string DeckCardPath = "Assets/Game/UI/Cards/DeckCard.uxml";
        private const string DeckRowPath = "Assets/Game/UI/Cards/DeckRow.uxml";

        [MenuItem("Game/Build combat scene")]
        public static void Build()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var boardViewSettings = LoadOrCreateSettings();
            var panelSettings = LoadOrCreatePanelSettings();

            var cameraObject = new GameObject("Board camera", typeof(Camera), typeof(AudioListener))
                { tag = "MainCamera" };
            var boardCamera = cameraObject.AddComponent<BoardCamera>();
            boardCamera.BoardViewSettings = boardViewSettings;
            // So that the Game view looks right before the scene is played.
            boardCamera.Apply();

            var lightObject = new GameObject("Light", typeof(Light));
            var light = lightObject.GetComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.1f;
            light.shadows = LightShadows.Soft;
            lightObject.transform.rotation = Quaternion.Euler(50f, 20f, 0f);
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.55f, 0.55f, 0.62f);

            var combatObject = new GameObject("Combat");
            var uiDocument = combatObject.AddComponent<UIDocument>();
            uiDocument.panelSettings = panelSettings;
            uiDocument.visualTreeAsset = Load<VisualTreeAsset>(ScreenPath);
            var combatView = combatObject.AddComponent<CombatView>();
            combatView.Connect(boardViewSettings, boardCamera, uiDocument,
                Load<VisualTreeAsset>(BadgePath), Load<VisualTreeAsset>(EffectLabelPath));
            var firstLineUp = GameDatabase.Load().encounters.OrderBy(encounter => encounter.id).Last();
            var combatSceneController = combatObject.AddComponent<CombatSceneController>();
            combatSceneController.Connect(firstLineUp, combatView);
            var combatHudController = combatObject.AddComponent<CombatHudController>();
            combatHudController.Connect(combatSceneController, Load<VisualTreeAsset>(HudPath),
                Load<VisualTreeAsset>(HandCardPath));
            var monsterPreviewView = combatObject.AddComponent<MonsterPreviewView>();
            monsterPreviewView.Connect(combatView, Load<VisualTreeAsset>(MonsterPreviewPath));
            combatObject.AddComponent<MonsterPreviewController>()
                .Connect(combatSceneController, combatHudController, monsterPreviewView);

            var deckBuilderObject = new GameObject("Deck builder");
            var deckBuilderDocument = deckBuilderObject.AddComponent<UIDocument>();
            deckBuilderDocument.panelSettings = Load<PanelSettings>(DeckBuilderPanelSettingsPath);
            deckBuilderDocument.visualTreeAsset = Load<VisualTreeAsset>(ScreenPath);
            // On only while the screen is open.
            deckBuilderObject.SetActive(false);
            var deckBuilderController = combatObject.AddComponent<DeckBuilderController>();
            deckBuilderController.Connect(deckBuilderDocument, Load<VisualTreeAsset>(DeckBuilderPath),
                Load<VisualTreeAsset>(DeckCardPath), Load<VisualTreeAsset>(DeckRowPath));
            combatObject.AddComponent<DeckBuilderEntry>()
                .Connect(combatSceneController, combatHudController, deckBuilderController);

            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            EditorSceneManager.SaveScene(scene, ScenePath);
            AddToBuildSettings();
            AssetDatabase.SaveAssets();
        }

        private static BoardViewSettings LoadOrCreateSettings()
        {
            var boardViewSettings = AssetDatabase.LoadAssetAtPath<BoardViewSettings>(SettingsPath);
            if (boardViewSettings != null)
                return boardViewSettings;

            Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath));
            Directory.CreateDirectory(Path.GetDirectoryName(MaterialPath));
            var material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.SetFloat("_Smoothness", 0.1f);
            AssetDatabase.CreateAsset(material, MaterialPath);

            boardViewSettings = ScriptableObject.CreateInstance<BoardViewSettings>();
            boardViewSettings.shapeMaterial = material;
            AssetDatabase.CreateAsset(boardViewSettings, SettingsPath);
            return boardViewSettings;
        }

        private static PanelSettings LoadOrCreatePanelSettings()
        {
            var panelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>(PanelSettingsPath);
            if (panelSettings != null)
                return panelSettings;

            panelSettings = ScriptableObject.CreateInstance<PanelSettings>();
            panelSettings.themeStyleSheet = Load<ThemeStyleSheet>(ThemePath);
            panelSettings.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            panelSettings.referenceResolution = new Vector2Int(1920, 1080);
            panelSettings.match = 0.5f;
            AssetDatabase.CreateAsset(panelSettings, PanelSettingsPath);
            return panelSettings;
        }

        private static TAsset Load<TAsset>(string path) where TAsset : Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<TAsset>(path);
            if (asset == null)
                throw new FileNotFoundException(path);
            return asset;
        }

        /// <summary>
        /// A listed Combat scene keeps its place; a new one goes first. Entries for scenes that no longer exist are
        /// dropped.
        /// </summary>
        private static void AddToBuildSettings()
        {
            var scenes = EditorBuildSettings.scenes.Where(entry => File.Exists(entry.path)).ToList();
            if (scenes.All(entry => entry.path != ScenePath))
                scenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}

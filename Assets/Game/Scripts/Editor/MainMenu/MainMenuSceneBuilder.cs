using System.IO;
using System.Linq;
using Game.Cards.Controller;
using Game.Combat.Editor;
using Game.Combat.View;
using Game.Data;
using Game.EncounterPicker.Controller;
using Game.EncounterPicker.Editor;
using Game.MainMenu.Controller;
using Game.Settings.Controller;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

namespace Game.MainMenu.Editor
{
    /// <summary>
    /// Creates the main menu scene, makes it the first scene of a build and gives the Encounter picker its way back to
    /// it. Needs the Combat and Encounter picker scenes' assets. Run it again after rebuilding the picker scene.
    /// </summary>
    public static class MainMenuSceneBuilder
    {
        public const string ScenePath = "Assets/Game/Scenes/MainMenu.unity";
        private const string DecorationEncounterId = "ENC-005";
        private const string PanelSettingsPath = "Assets/Game/UI/Combat/CombatPanelSettings.asset";
        private const string ScreenPath = "Assets/Game/UI/Combat/CombatScreen.uxml";
        private const string BadgePath = "Assets/Game/UI/Combat/PieceBadge.uxml";
        private const string EffectLabelPath = "Assets/Game/UI/Combat/EffectLabel.uxml";
        private const string MenuPath = "Assets/Game/UI/MainMenu/MainMenu.uxml";
        private const string SettingsScreenPath = "Assets/Game/UI/Settings/Settings.uxml";
        private const string DeckBuilderPanelSettingsPath = "Assets/Game/UI/Cards/DeckBuilderPanelSettings.asset";
        private const string DeckBuilderPath = "Assets/Game/UI/Cards/DeckBuilder.uxml";
        private const string DeckCardPath = "Assets/Game/UI/Cards/DeckCard.uxml";
        private const string DeckRowPath = "Assets/Game/UI/Cards/DeckRow.uxml";

        [MenuItem("Game/Build main menu scene")]
        public static void Build()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            GiveThePickerItsWayBack();
            BuildMenuScene();
            PutFirstInBuildSettings();
            AssetDatabase.SaveAssets();
        }

        private static void GiveThePickerItsWayBack()
        {
            var scene = EditorSceneManager.OpenScene(EncounterPickerSceneBuilder.ScenePath, OpenSceneMode.Single);
            var encounterPickerController = Object.FindFirstObjectByType<EncounterPickerController>();
            encounterPickerController.BackSceneName = Path.GetFileNameWithoutExtension(ScenePath);
            EditorUtility.SetDirty(encounterPickerController);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        private static void BuildMenuScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var boardViewSettings = Load<BoardViewSettings>(CombatSceneBuilder.SettingsPath);

            var cameraObject = new GameObject("Board camera", typeof(Camera), typeof(AudioListener))
                { tag = "MainCamera" };
            var boardCamera = cameraObject.AddComponent<BoardCamera>();
            boardCamera.BoardViewSettings = boardViewSettings;
            boardCamera.Apply();

            var lightObject = new GameObject("Light", typeof(Light));
            var light = lightObject.GetComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.1f;
            light.shadows = LightShadows.Soft;
            lightObject.transform.rotation = Quaternion.Euler(50f, 20f, 0f);
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.55f, 0.55f, 0.62f);

            var menuObject = new GameObject("Main menu");
            var uiDocument = menuObject.AddComponent<UIDocument>();
            uiDocument.panelSettings = Load<PanelSettings>(PanelSettingsPath);
            uiDocument.visualTreeAsset = Load<VisualTreeAsset>(ScreenPath);
            var combatView = menuObject.AddComponent<CombatView>();
            combatView.Connect(boardViewSettings, boardCamera, uiDocument,
                Load<VisualTreeAsset>(BadgePath), Load<VisualTreeAsset>(EffectLabelPath));

            var deckBuilderObject = new GameObject("Deck builder");
            var deckBuilderDocument = deckBuilderObject.AddComponent<UIDocument>();
            deckBuilderDocument.panelSettings = Load<PanelSettings>(DeckBuilderPanelSettingsPath);
            deckBuilderDocument.visualTreeAsset = Load<VisualTreeAsset>(ScreenPath);
            // On only while the screen is open.
            deckBuilderObject.SetActive(false);
            var deckBuilderController = menuObject.AddComponent<DeckBuilderController>();
            deckBuilderController.Connect(deckBuilderDocument, Load<VisualTreeAsset>(DeckBuilderPath),
                Load<VisualTreeAsset>(DeckCardPath), Load<VisualTreeAsset>(DeckRowPath));

            var settingsController = menuObject.AddComponent<SettingsController>();
            settingsController.Connect(Load<VisualTreeAsset>(SettingsScreenPath));

            var encounters = GameDatabase.Load().encounters;
            var decorationEncounter = encounters.FirstOrDefault(encounter => encounter.id == DecorationEncounterId)
                                      ?? encounters.First();
            menuObject.AddComponent<MainMenuController>().Connect(combatView, decorationEncounter,
                Load<VisualTreeAsset>(MenuPath), deckBuilderController, settingsController);

            EditorSceneManager.SaveScene(scene, ScenePath);
        }

        private static TAsset Load<TAsset>(string path) where TAsset : Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<TAsset>(path);
            if (asset == null)
                throw new FileNotFoundException(path);
            return asset;
        }

        private static void PutFirstInBuildSettings() => EditorBuildSettings.scenes =
            new[] { new EditorBuildSettingsScene(ScenePath, true) }
                .Concat(EditorBuildSettings.scenes.Where(entry => entry.path != ScenePath))
                .ToArray();
    }
}

using System.IO;
using System.Linq;
using Game.Combat.Editor;
using Game.Combat.View;
using Game.EncounterPicker.Controller;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

namespace Game.EncounterPicker.Editor
{
    /// <summary>
    /// Creates the Encounter picker scene, with a board and camera made from the same parts as the Combat scene's, and
    /// makes it the first scene of a build. Needs the assets the Combat scene builder creates.
    /// </summary>
    public static class EncounterPickerSceneBuilder
    {
        public const string ScenePath = "Assets/Game/Scenes/EncounterPicker.unity";
        private const string PanelSettingsPath = "Assets/Game/UI/Combat/CombatPanelSettings.asset";
        private const string ScreenPath = "Assets/Game/UI/Combat/CombatScreen.uxml";
        private const string BadgePath = "Assets/Game/UI/Combat/PieceBadge.uxml";
        private const string EffectLabelPath = "Assets/Game/UI/Combat/EffectLabel.uxml";
        private const string PickerPath = "Assets/Game/UI/EncounterPicker/EncounterPicker.uxml";
        private const string EntryPath = "Assets/Game/UI/EncounterPicker/EncounterEntry.uxml";
        private const string EnemyPath = "Assets/Game/UI/EncounterPicker/EnemyRow.uxml";

        [MenuItem("Game/Build encounter picker scene")]
        public static void Build()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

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

            var pickerObject = new GameObject("Encounter picker");
            var uiDocument = pickerObject.AddComponent<UIDocument>();
            uiDocument.panelSettings = Load<PanelSettings>(PanelSettingsPath);
            uiDocument.visualTreeAsset = Load<VisualTreeAsset>(ScreenPath);
            var combatView = pickerObject.AddComponent<CombatView>();
            combatView.Connect(boardViewSettings, boardCamera, uiDocument,
                Load<VisualTreeAsset>(BadgePath), Load<VisualTreeAsset>(EffectLabelPath));
            pickerObject.AddComponent<EncounterPickerController>().Connect(combatView,
                Load<VisualTreeAsset>(PickerPath), Load<VisualTreeAsset>(EntryPath),
                Load<VisualTreeAsset>(EnemyPath));

            EditorSceneManager.SaveScene(scene, ScenePath);
            PutFirstInBuildSettings();
            AssetDatabase.SaveAssets();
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

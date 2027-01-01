using System.IO;
using System.Linq;
using Game.Dialogue.Controller;
using Game.Dialogue.View;
using SharedEngine.SimpleDialogueSystem;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;
using DialogueAsset = SharedEngine.SimpleDialogueSystem.Dialogue;

namespace Game.Dialogue.Editor
{
    /// <summary>
    /// Adds the dialogue screen and a sample dialogue to the zone scene. Assets that exist are kept. Run it again after
    /// rebuilding the zone scene.
    /// </summary>
    public static class DialogueSceneBuilder
    {
        private const string ScenePath = "Assets/Game/Scenes/Zone.unity";
        private const string ScreenPath = "Assets/Game/UI/Dialogue/Dialogue.uxml";
        private const string PanelSettingsPath = "Assets/Game/UI/Combat/CombatPanelSettings.asset";
        private const string DataFolder = "Assets/Game/Data/Dialogue";
        private const string PictureFolder = "Assets/Game/Art/Textures/Dialogue";
        private const string ObjectName = "Dialogue screen";
        private const int PictureSize = 174;

        [MenuItem("Game/Add dialogue screen to zone scene")]
        public static void Build()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            Directory.CreateDirectory(DataFolder);
            Directory.CreateDirectory(PictureFolder);
            AssetDatabase.Refresh();

            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            foreach (var oldObject in scene.GetRootGameObjects().Where(root => root.name == ObjectName))
                Object.DestroyImmediate(oldObject);

            var settings = LoadOrCreate($"{DataFolder}/DialogueViewSettings.asset",
                ScriptableObject.CreateInstance<DialogueViewSettings>);
            var sample = LoadOrCreate($"{DataFolder}/SampleDialogue.asset", CreateSampleDialogue);

            var screenObject = new GameObject(ObjectName);
            var uiDocument = screenObject.AddComponent<UIDocument>();
            uiDocument.panelSettings = Load<PanelSettings>(PanelSettingsPath);
            // Above whatever else is on the screen.
            uiDocument.sortingOrder = 100;
            screenObject.AddComponent<DialogueController>().Connect(Load<VisualTreeAsset>(ScreenPath), settings);
            screenObject.AddComponent<DialogueSampleStarter>().Connect(sample);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
        }

        private static DialogueAsset CreateSampleDialogue()
        {
            var woodcutter = CreateSpeaker("Woodcutter", new Color32(0xB0, 0x8D, 0x4F, 0xFF));
            var cardmancer = CreateSpeaker("Cardmancer", new Color32(0x6B, 0x55, 0x86, 0xFF));
            var dialogue = ScriptableObject.CreateInstance<DialogueAsset>();
            dialogue.dialogueEntries.Add(new DialogueEntry(null,
                "A woodcutter waits beside the waystone, one hand on his axe."));
            dialogue.dialogueEntries.Add(new DialogueEntry(woodcutter,
                "You came up the forest road on your own? Then you are braver than most, or nobody warned you."));
            dialogue.dialogueEntries.Add(new DialogueEntry(cardmancer, "Both, I think. What is out there?"));
            dialogue.dialogueEntries.Add(new DialogueEntry(woodcutter,
                "Hounds by the stream, and worse past the sunken path. Rest here before you go on. "
                + "The stone keeps them away at night, and it will bring you back if you fall."));
            dialogue.dialogueEntries.Add(new DialogueEntry(cardmancer,
                "Then I will come back in one piece. Thank you."));
            return dialogue;
        }

        private static DialogueSpeaker CreateSpeaker(string speakerName, Color32 colour)
        {
            var picture = CreatePicture($"{PictureFolder}/{speakerName}.png", colour);
            return LoadOrCreate($"{DataFolder}/{speakerName}.asset", () =>
            {
                var speaker = ScriptableObject.CreateInstance<DialogueSpeaker>();
                speaker.displayName = speakerName;
                speaker.icon = picture;
                return speaker;
            });
        }

        /// <summary>A placeholder portrait in one colour: a robe, a face and a pointed hat.</summary>
        private static Sprite CreatePicture(string path, Color32 colour)
        {
            if (!File.Exists(path))
            {
                var texture = new Texture2D(PictureSize, PictureSize, TextureFormat.RGBA32, false);
                var background = new Color32(0x2E, 0x46, 0x44, 0xFF);
                var face = new Color32(0xE3, 0xD6, 0xC4, 0xFF);
                const int middle = PictureSize / 2;
                for (var x = 0; x < PictureSize; x++)
                for (var y = 0; y < PictureSize; y++)
                {
                    var fromMiddle = Mathf.Abs(x - middle);
                    var pixel = background;
                    if (y < 80 && fromMiddle < (80 - y) / 2 + 16)
                        pixel = colour;
                    if (new Vector2(x - middle, y - 90).magnitude < 26f)
                        pixel = face;
                    if (y >= 104 && y < 154 && fromMiddle < (154 - y) * 0.9f)
                        pixel = colour;
                    texture.SetPixel(x, y, pixel);
                }

                File.WriteAllBytes(path, texture.EncodeToPNG());
                Object.DestroyImmediate(texture);
                AssetDatabase.ImportAsset(path);
                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.mipmapEnabled = false;
                importer.SaveAndReimport();
            }

            return Load<Sprite>(path);
        }

        private static TAsset Load<TAsset>(string path) where TAsset : Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<TAsset>(path);
            if (asset == null)
                throw new FileNotFoundException(path);
            return asset;
        }

        private static TAsset LoadOrCreate<TAsset>(string path, System.Func<TAsset> create) where TAsset : Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<TAsset>(path);
            if (asset != null)
                return asset;
            asset = create();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }
    }
}

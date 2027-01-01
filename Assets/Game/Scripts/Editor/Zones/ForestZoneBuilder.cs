using System.IO;
using Game.Zones.Controller;
using Game.Zones.View;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game.Zones.Editor
{
    /// <summary>
    /// Creates the zone scene, the forest's zone asset and its room prefabs. Assets that exist are kept, because rooms are
    /// edited by hand afterwards. The scene is left out of the build until the game can open it.
    /// </summary>
    public static class ForestZoneBuilder
    {
        public const string ScenePath = "Assets/Game/Scenes/Zone.unity";
        public const string ZoneAssetPath = "Assets/Game/Data/Zones/Forest.asset";
        private const string ViewSettingsPath = "Assets/Game/Data/Zones/ZoneViewSettings.asset";
        private const string RoomFolder = "Assets/Game/Prefabs/Zones/Forest";
        private const string HeroPrefabPath = "Assets/Game/Prefabs/Zones/ZoneHero.prefab";

        [MenuItem("Game/Build forest zone")]
        public static void Build()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var shapes = new RoomShapes();
            var zone = LoadOrCreate(ZoneAssetPath, () => CreateStartingZone(shapes));
            var heroPrefab = LoadOrCreatePrefab(HeroPrefabPath, () => CreateHero(shapes));
            var zoneViewSettings = LoadOrCreate(ViewSettingsPath, ScriptableObject.CreateInstance<ZoneViewSettings>);

            var cameraObject = new GameObject("Zone camera", typeof(Camera), typeof(AudioListener))
                { tag = "MainCamera" };
            cameraObject.AddComponent<ZoneCamera>().Connect(zoneViewSettings);
            AddDaylight();

            var zoneObject = new GameObject("Zone");
            var zoneView = zoneObject.AddComponent<ZoneView>();
            zoneView.Connect(heroPrefab);
            zoneObject.AddComponent<ZoneSceneController>().Connect(zone, zoneView);

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            RoomWalkSetup.Run();
        }

        private static void AddDaylight()
        {
            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color32(0xFF, 0xF0, 0xD8, 0xFF);
            sun.intensity = 1.1f;
            sun.shadows = LightShadows.Soft;
            // From the west, high up and a little in front.
            sun.transform.rotation = Quaternion.LookRotation(new Vector3(50f, -95f, 45f));

            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color32(0x8A, 0x8C, 0xA6, 0xFF);
        }

        /// <summary>The approved nine rooms and their connections.</summary>
        private static ZoneDefinition CreateStartingZone(RoomShapes shapes)
        {
            var rooms = new ZoneRoom[ForestRoomBuilder.RoomCount];
            var roomBuilder = new ForestRoomBuilder(shapes);
            for (var index = 0; index < rooms.Length; index++)
            {
                var roomNumber = index + 1;
                var fileName = $"Room{roomNumber}{ForestRoomBuilder.RoomName(roomNumber)}"
                    .Replace(" ", "").Replace("’", "");
                rooms[index] = new ZoneRoom
                {
                    id = ForestRoomBuilder.RoomId(roomNumber),
                    displayName = ForestRoomBuilder.RoomName(roomNumber),
                    prefab = LoadOrCreatePrefab($"{RoomFolder}/{fileName}.prefab",
                        () => roomBuilder.Build(roomNumber))
                };
            }

            var zone = ScriptableObject.CreateInstance<ZoneDefinition>();
            zone.entranceRoomId = ForestRoomBuilder.RoomId(1);
            zone.rooms = rooms;
            zone.connections = new[]
            {
                ToWorldMap(1, RoomExitSide.East),
                Connection(1, RoomExitSide.West, 2, RoomExitSide.East),
                Connection(2, RoomExitSide.North, 3, RoomExitSide.South),
                Connection(3, RoomExitSide.East, 4, RoomExitSide.West),
                Connection(3, RoomExitSide.West, 5, RoomExitSide.East),
                Connection(5, RoomExitSide.North, 6, RoomExitSide.South),
                Connection(6, RoomExitSide.West, 7, RoomExitSide.East),
                Connection(6, RoomExitSide.East, 8, RoomExitSide.West),
                // The shortcut.
                Connection(8, RoomExitSide.South, 3, RoomExitSide.North),
                Connection(8, RoomExitSide.East, 9, RoomExitSide.West),
                ToWorldMap(9, RoomExitSide.East)
            };
            return zone;
        }

        private static ZoneConnection Connection(int fromRoom, RoomExitSide fromSide, int toRoom,
            RoomExitSide toSide) => new ZoneConnection
        {
            fromRoomId = ForestRoomBuilder.RoomId(fromRoom), fromSide = fromSide,
            toRoomId = ForestRoomBuilder.RoomId(toRoom), toSide = toSide
        };

        private static ZoneConnection ToWorldMap(int fromRoom, RoomExitSide fromSide) => new ZoneConnection
        {
            fromRoomId = ForestRoomBuilder.RoomId(fromRoom), fromSide = fromSide, toRoomId = ""
        };

        /// <summary>The Cardmancer in plain shapes, on the round base of your side.</summary>
        private static GameObject CreateHero(RoomShapes shapes)
        {
            var hero = new GameObject("Zone hero");
            var robe = new Color32(0x6B, 0x55, 0x86, 0xFF);
            var hat = new Color32(0x3F, 0x33, 0x54, 0xFF);
            var parent = hero.transform;
            shapes.Column(parent, "Base", new Color32(0xB0, 0xC4, 0xE0, 0xFF), Vector3.zero, 1.7f, 1.7f, 0.12f, 24);
            shapes.Column(parent, "Robe", robe, Vector3.zero, 1.05f, 0f, 2.6f, 10);
            shapes.Ball(parent, "Face", new Color32(0xE3, 0xD6, 0xC4, 0xFF), new Vector3(0f, 2.7f, 0f), 0.55f);
            shapes.Column(parent, "Brim", hat, new Vector3(0f, 3f, 0f), 1.1f, 1.1f, 0.15f, 12);
            shapes.Column(parent, "Hat", hat, new Vector3(0f, 3.1f, 0f), 0.6f, 0f, 1.7f, 10);
            return hero;
        }

        /// <summary>The prefab at the path, or a new one saved from a temporary object.</summary>
        private static GameObject LoadOrCreatePrefab(string path, System.Func<GameObject> create)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab != null)
                return prefab;

            CreateFolderFor(path);
            var instance = create();
            prefab = PrefabUtility.SaveAsPrefabAsset(instance, path);
            Object.DestroyImmediate(instance);
            return prefab;
        }

        private static TAsset LoadOrCreate<TAsset>(string path, System.Func<TAsset> create) where TAsset : Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<TAsset>(path);
            if (asset != null)
                return asset;

            CreateFolderFor(path);
            asset = create();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static void CreateFolderFor(string path)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            AssetDatabase.Refresh();
        }
    }
}

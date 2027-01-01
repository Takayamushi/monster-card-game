using System.IO;
using System.Linq;
using Game.Zones.Controller;
using Game.Zones.View;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;

namespace Game.Zones.Editor
{
    /// <summary>
    /// Makes the forest's rooms walkable and adds walking to the zone scene. In the room prefabs it adds colliders to
    /// the solid shapes, marks water as not walkable, lowers the bridge of the stream joins the stepping stones and puts a
    /// banner at each way to the world map, and changes nothing else. What is already there is left alone, so it can be run again.
    /// </summary>
    public static class RoomWalkSetup
    {
        private const string ScreenPath = "Assets/Game/UI/Zones/ZoneWalk.uxml";
        private const string PanelSettingsPath = "Assets/Game/UI/Combat/CombatPanelSettings.asset";
        private const string ViewSettingsPath = "Assets/Game/Data/Zones/ZoneViewSettings.asset";
        private const string ScreenName = "Walking screen";
        private const string WaterAreaName = "Water area";
        private const string PlateName = "Stepping plate";

        /// <summary>A bridge log is this near the middle of the room from west to east.</summary>
        private const float BridgeHalfWidth = 2.5f;

        private const float BridgeDrop = 0.6f;

        /// <summary>
        /// Water is marked from below the ground to this far above it: higher than the water, lower than the bridge and
        /// the stepping stones, which so stay walkable.
        /// </summary>
        private const float WaterTop = 0.3f;

        private const int PondSlices = 6;

        private static readonly string[] Ground =
            { "Ground", "Platform edge", "Platform", "Stepping stone", "Lower platform", "Upper platform" };

        private static readonly string[] Obstacles =
        {
            "Trunk", "Tree", "Bush", "Signpost", "Sign", "Waystone", "Gate post", "Chest", "Sluice", "Sluice axle",
            "Den rock", "Bone", "Lamp post", "Standing stone"
        };

        [MenuItem("Game/Set up walking in the forest")]
        public static void Run()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            var zone = Load<ZoneDefinition>(ForestZoneBuilder.ZoneAssetPath);
            foreach (var room in zone.rooms)
                SetUpRoom(zone, room);
            // Writes the rooms' sizes into the asset.
            EditorUtility.SetDirty(zone);
            AddWalkingToScene();
            AssetDatabase.SaveAssets();
        }

        private static void SetUpRoom(ZoneDefinition zone, ZoneRoom zoneRoom)
        {
            var path = AssetDatabase.GetAssetPath(zoneRoom.prefab);
            var room = PrefabUtility.LoadPrefabContents(path);
            try
            {
                var isChanged = false;
                var hasWaterAreas = room.transform.Find(WaterAreaName) != null;
                foreach (var shape in room.transform.Cast<Transform>().ToList())
                    isChanged |= SetUpShape(room.transform, shape, hasWaterAreas);
                if (room.transform.Find("Stepping stone") != null && room.transform.Find(PlateName) == null)
                {
                    AddPlate(room.transform);
                    isChanged = true;
                }

                foreach (var connection in zone.connections)
                {
                    if (connection.LeadsToWorldMap && connection.fromRoomId == zoneRoom.id)
                        isChanged |= new WorldMapExitMarkBuilder().Add(room.transform, connection.fromSide,
                            zoneRoom.size.x);
                }

                if (isChanged)
                    PrefabUtility.SaveAsPrefabAsset(room, path);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(room);
            }
        }

        private static bool SetUpShape(Transform room, Transform shape, bool hasWaterAreas)
        {
            var name = shape.name;
            if (name == "Stream" || name == "Pond")
            {
                if (hasWaterAreas)
                    return false;
                if (name == "Stream")
                    AddWaterArea(room, shape, shape.localPosition, shape.localScale.x, shape.localScale.z);
                else
                    AddPondAreas(room, shape);
                return true;
            }

            if (shape.GetComponent<Collider>() != null)
                return false;

            if (name == "Log" && Mathf.Abs(shape.localPosition.x) < BridgeHalfWidth)
            {
                // A flat top, so that the logs make one floor.
                shape.localPosition += Vector3.down * BridgeDrop;
                var box = shape.gameObject.AddComponent<BoxCollider>();
                box.center = new Vector3(0f, 0.5f, 0f);
                box.size = Vector3.one;
                return true;
            }

            var isObstacle = name == "Log" || Obstacles.Contains(name);
            if (!isObstacle && !Ground.Contains(name))
                return false;

            shape.gameObject.AddComponent<MeshCollider>().sharedMesh = shape.GetComponent<MeshFilter>().sharedMesh;
            if (isObstacle)
            {
                var modifier = shape.gameObject.AddComponent<NavMeshModifier>();
                modifier.overrideArea = true;
                modifier.area = NotWalkable;
            }

            return true;
        }

        private static int NotWalkable => NavMesh.GetAreaFromName("Not Walkable");

        private static void AddWaterArea(Transform room, Transform water, Vector3 position, float length, float width)
        {
            var area = new GameObject(WaterAreaName).AddComponent<NavMeshModifierVolume>();
            area.transform.SetParent(room, false);
            area.transform.localPosition = new Vector3(position.x, 0f, position.z);
            area.transform.localRotation = water.localRotation;
            area.center = Vector3.zero;
            area.size = new Vector3(length, WaterTop * 2f, width);
            area.area = NotWalkable;
        }

        /// <summary>The oval pond in strips from west to east.</summary>
        private static void AddPondAreas(Transform room, Transform pond)
        {
            var halfWidth = pond.localScale.x * 0.5f;
            var halfDepth = pond.localScale.z * 0.5f;
            var sliceDepth = halfDepth * 2f / PondSlices;
            for (var slice = 0; slice < PondSlices; slice++)
            {
                var z = -halfDepth + sliceDepth * (slice + 0.5f);
                var length = 2f * halfWidth * Mathf.Sqrt(1f - z * z / (halfDepth * halfDepth));
                AddWaterArea(room, pond, pond.localPosition + new Vector3(0f, 0f, z), length, sliceDepth);
            }
        }

        /// <summary>An unseen floor under the stepping stones, from one bank of the pond to the other.</summary>
        private static void AddPlate(Transform room)
        {
            var plate = new GameObject(PlateName).AddComponent<BoxCollider>();
            plate.transform.SetParent(room, false);
            plate.transform.localPosition = new Vector3(0f, 0f, 5f);
            plate.center = new Vector3(0f, 0.25f, 0f);
            plate.size = new Vector3(2.4f, 0.5f, 9.8f);
        }

        private static void AddWalkingToScene()
        {
            var scene = EditorSceneManager.OpenScene(ForestZoneBuilder.ScenePath, OpenSceneMode.Single);
            var roots = scene.GetRootGameObjects();
            foreach (var oldScreen in roots.Where(root => root.name == ScreenName).ToList())
                Object.DestroyImmediate(oldScreen);

            var sceneController = Find<ZoneSceneController>();
            var zoneCamera = Find<ZoneCamera>();
            var screen = new GameObject(ScreenName);
            var uiDocument = screen.AddComponent<UIDocument>();
            uiDocument.panelSettings = Load<PanelSettings>(PanelSettingsPath);
            uiDocument.visualTreeAsset = Load<VisualTreeAsset>(ScreenPath);
            // Below the dialogue screen.
            uiDocument.sortingOrder = 10;
            screen.AddComponent<ZoneWalkController>()
                .Connect(sceneController, Load<ZoneViewSettings>(ViewSettingsPath), zoneCamera);

            var serializedController = new SerializedObject(sceneController);
            serializedController.FindProperty("zoneCamera").objectReferenceValue = zoneCamera;
            serializedController.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        private static TComponent Find<TComponent>() where TComponent : Component
        {
            var component = Object.FindFirstObjectByType<TComponent>();
            if (component == null)
                throw new System.InvalidOperationException(
                    $"The zone scene has no {typeof(TComponent).Name}. Run Game > Build forest zone first.");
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

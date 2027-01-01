using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.WorldMap.View
{
    /// <summary>Draws the paths, nodes, names, gate and hero of the map from its data. It only reads the map.</summary>
    [DefaultExecutionOrder(100)] // After the camera has moved, so that the names follow it.
    public class WorldMapView : MonoBehaviour
    {
        private const string NamesElement = "names";
        private const string NameClass = "world-map__name";

        private const float PathEdgeDepth = 2f;
        private const float PathDepth = 1.9f;
        private const float GateDepth = 1.4f;
        private const float NodeDepth = 1.2f;
        private const float HeroDepth = 0.5f;

        /// <summary>How far each part of a small drawing is in front of the one before.</summary>
        private const float DepthStep = 0.01f;

        /// <summary>The gate stands just past its node, across the path that leads on.</summary>
        private const float GateOffset = 0.7f;

        private const float ShakeSeconds = 0.4f;
        private const float ShakeDistance = 0.08f;
        private const float ShakeCount = 3f;

        [SerializeField] private WorldMapViewSettings worldMapViewSettings;
        [SerializeField] private WorldMapCamera worldMapCamera;
        [SerializeField] private UIDocument uiDocument;

        private readonly List<string> shownNodeIds = new List<string>();
        private readonly List<(Label label, Vector2 position)> nameLabels = new List<(Label, Vector2)>();

        private FlatMeshes flatMeshes;
        private GameObject shown;
        private Transform gate;
        private Transform padlock;
        private Transform hero;
        private WorldMapDefinition shownWorldMap;
        private float shakeTime = ShakeSeconds;

        public IReadOnlyList<string> ShownNodeIds => shownNodeIds;
        public int ShownPathCount { get; private set; }
        public int ShownClosedGateCount { get; private set; }
        public int ShownOpenGateCount { get; private set; }
        public bool IsPadlockShaking => shakeTime < ShakeSeconds;


        /// <summary>The node the hero stands on, or null on a path or when there is no hero.</summary>
        public string HeroNodeId { get; private set; }

        /// <summary>Set by the scene builder.</summary>
        public void Connect(WorldMapViewSettings settings, WorldMapCamera viewCamera, UIDocument document)
        {
            worldMapViewSettings = settings;
            worldMapCamera = viewCamera;
            uiDocument = document;
        }

        /// <summary>Draws the map in place of anything shown before.</summary>
        public void Show(WorldMapDefinition worldMap, string heroNodeId, bool isGateOpen = false)
        {
            Clear();
            shownWorldMap = worldMap;
            flatMeshes = new FlatMeshes(worldMapViewSettings.shapeMaterial);
            shown = new GameObject("Shown map");
            shown.transform.SetParent(transform, false);
            worldMapCamera.Apply();

            WorldMapLandView.Build(shown.transform, worldMap, worldMapViewSettings, flatMeshes);
            foreach (var path in worldMap.paths)
                BuildPath(worldMap, path);
            foreach (var node in worldMap.nodes)
            {
                BuildNode(node);
                AddName(node);
                shownNodeIds.Add(node.id);
            }

            var heroNode = worldMap.FindNode(heroNodeId);
            if (heroNode != null)
                BuildHero(heroNode.position);
            HeroNodeId = heroNode?.id;
            SetGateOpen(isGateOpen);
            PlaceNames();
        }

        /// <summary>Moves the hero. The node is null on a path.</summary>
        public void MoveHero(Vector2 position, string nodeId)
        {
            HeroNodeId = nodeId;
            if (hero != null)
                hero.localPosition = new Vector3(position.x, position.y, HeroDepth);
        }

        /// <summary>Draws the gate closed or open at its node, if the map has one.</summary>
        public void SetGateOpen(bool isOpen)
        {
            if (gate != null)
            {
                gate.gameObject.SetActive(false);
                Discard(gate.gameObject);
                gate = null;
                padlock = null;
            }

            ShownClosedGateCount = 0;
            ShownOpenGateCount = 0;
            var gateNode = shownWorldMap.nodes.FirstOrDefault(node => node.nodeType == WorldMapNodeType.Gate);
            if (gateNode != null)
                BuildGate(gateNode.position + new Vector2(GateOffset, 0f), isOpen);
        }

        public void ShakePadlock()
        {
            if (padlock != null)
                shakeTime = 0f;
        }

        private void BuildPath(WorldMapDefinition worldMap, WorldMapPath path)
        {
            var points = worldMap.PathPoints(path);
            flatMeshes.AddBand(shown.transform, "Path edge", worldMapViewSettings.pathEdgeColor, PathEdgeDepth,
                worldMapViewSettings.pathEdgeWidth, points);
            flatMeshes.AddBand(shown.transform, "Path", worldMapViewSettings.pathColor, PathDepth,
                worldMapViewSettings.pathWidth, points);
            ShownPathCount++;
        }

        private void BuildGate(Vector2 gatePoint, bool isOpen)
        {
            gate = NewGroup(isOpen ? "Open gate" : "Closed gate", gatePoint, GateDepth);
            var outline = worldMapViewSettings.outlineColor;
            var depth = 0f;
            foreach (var bottom in new[] { 0.26f, -0.82f })
            {
                flatMeshes.AddShape(gate, "Post", worldMapViewSettings.gatePostColor, outline, 0.03f, depth,
                    FlatMeshes.Rectangle(-0.14f, bottom, 0.14f, bottom + 0.62f));
                flatMeshes.AddShape(gate, "Roof", worldMapViewSettings.gateRoofColor, outline, 0.03f,
                    depth -= DepthStep, new[]
                    {
                        new Vector2(-0.2f, bottom + 0.62f), new Vector2(0f, bottom + 0.86f),
                        new Vector2(0.2f, bottom + 0.62f)
                    });
                depth -= DepthStep;
            }

            if (isOpen)
            {
                flatMeshes.AddShape(gate, "Door", worldMapViewSettings.gateDoorColor, outline, 0.03f, depth, new[]
                {
                    new Vector2(0.06f, 0.26f), new Vector2(0.58f, 0.5f), new Vector2(0.58f, 0.34f),
                    new Vector2(0.06f, 0.08f)
                });
                ShownOpenGateCount++;
                return;
            }

            flatMeshes.AddShape(gate, "Door", worldMapViewSettings.gateDoorColor, outline, 0.03f, depth,
                FlatMeshes.Rectangle(-0.1f, -0.22f, 0.1f, 0.28f));

            // The padlock, beside the gate.
            padlock = new GameObject("Padlock").transform;
            padlock.SetParent(gate, false);
            var shackle = new List<Vector2> { new Vector2(0.41f, 0.1f) };
            for (var step = 0; step <= 8; step++)
            {
                var angle = Mathf.PI * (1f - step / 8f);
                shackle.Add(new Vector2(0.5f, 0.18f) + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * 0.09f);
            }

            shackle.Add(new Vector2(0.59f, 0.1f));
            flatMeshes.AddBand(padlock, "Shackle edge", outline, 0f, 0.1f, shackle);
            flatMeshes.AddBand(padlock, "Shackle", worldMapViewSettings.lightColor, -DepthStep, 0.05f, shackle);
            flatMeshes.AddShape(padlock, "Lock", worldMapViewSettings.lightColor, outline, 0.03f, -2f * DepthStep,
                FlatMeshes.Rectangle(0.35f, -0.13f, 0.65f, 0.11f));
            flatMeshes.AddPolygon(padlock, "Keyhole", outline, -3f * DepthStep,
                FlatMeshes.Ellipse(new Vector2(0.5f, -0.01f), new Vector2(0.04f, 0.04f)));
            ShownClosedGateCount++;
        }

        private void BuildNode(WorldMapNode node)
        {
            var group = NewGroup(node.displayName, node.position, NodeDepth);
            var outline = worldMapViewSettings.outlineColor;
            var light = worldMapViewSettings.lightColor;
            if (node.nodeType == WorldMapNodeType.Zone)
            {
                flatMeshes.AddShape(group, "Diamond", worldMapViewSettings.zoneNodeColor, outline, 0.05f, 0f, new[]
                {
                    new Vector2(0f, 0.48f), new Vector2(0.58f, 0f), new Vector2(0f, -0.48f), new Vector2(-0.58f, 0f)
                });
                flatMeshes.AddPolygon(group, "Tree", outline, -DepthStep,
                    new[] { new Vector2(0f, 0.3f), new Vector2(0.18f, -0.1f), new Vector2(-0.18f, -0.1f) });
                flatMeshes.AddPolygon(group, "Trunk", outline, -DepthStep,
                    FlatMeshes.Rectangle(-0.04f, -0.21f, 0.04f, -0.1f));
                return;
            }

            flatMeshes.AddShape(group, "Stop", light, outline, 0.05f, 0f,
                FlatMeshes.Ellipse(Vector2.zero, new Vector2(0.34f, 0.24f)));
            flatMeshes.AddPolygon(group, "Middle", worldMapViewSettings.pathColor, -DepthStep,
                FlatMeshes.Ellipse(Vector2.zero, new Vector2(0.2f, 0.13f)));
            if (node.nodeType != WorldMapNodeType.End)
                return;

            flatMeshes.AddBand(group, "Pole", outline, -2f * DepthStep, 0.09f,
                new[] { new Vector2(0f, 0.04f), new Vector2(0f, 0.92f) });
            flatMeshes.AddShape(group, "Flag", light, outline, 0.04f, -3f * DepthStep,
                new[] { new Vector2(0f, 0.92f), new Vector2(0.58f, 0.74f), new Vector2(0f, 0.54f) });
        }

        private void BuildHero(Vector2 position)
        {
            hero = NewGroup("Hero", position, HeroDepth);
            var outline = worldMapViewSettings.outlineColor;
            flatMeshes.AddShape(hero, "Base", worldMapViewSettings.heroBaseColor, outline, 0.04f, 0f,
                FlatMeshes.Ellipse(Vector2.zero, new Vector2(0.26f, 0.11f)));
            flatMeshes.AddShape(hero, "Robe", worldMapViewSettings.heroRobeColor, outline, 0.03f, -DepthStep, new[]
            {
                new Vector2(-0.11f, 0.48f), new Vector2(0.11f, 0.48f), new Vector2(0.2f, -0.02f),
                new Vector2(-0.2f, -0.02f)
            });
            flatMeshes.AddShape(hero, "Face", worldMapViewSettings.heroFaceColor, outline, 0.03f, -2f * DepthStep,
                FlatMeshes.Ellipse(new Vector2(0f, 0.56f), new Vector2(0.11f, 0.11f)));
            flatMeshes.AddShape(hero, "Hat", worldMapViewSettings.heroHatColor, outline, 0.03f, -3f * DepthStep,
                new[]
                {
                    new Vector2(-0.25f, 0.59f), new Vector2(-0.1f, 0.66f), new Vector2(0f, 0.98f),
                    new Vector2(0.1f, 0.66f), new Vector2(0.25f, 0.59f)
                });
        }

        private Transform NewGroup(string groupName, Vector2 position, float depth)
        {
            var group = new GameObject(groupName).transform;
            group.SetParent(shown.transform, false);
            group.localPosition = new Vector3(position.x, position.y, depth);
            return group;
        }

        private void AddName(WorldMapNode node)
        {
            var label = new Label(node.displayName) { pickingMode = PickingMode.Ignore };
            label.AddToClassList(NameClass);
            label.AddToClassList($"{NameClass}--{node.nameSide.ToString().ToLowerInvariant()}");
            uiDocument.rootVisualElement.Q(NamesElement).Add(label);
            nameLabels.Add((label, node.position + node.nameOffset));
        }

        private void Update()
        {
            if (!IsPadlockShaking)
                return;
            shakeTime += Time.deltaTime;
            if (padlock == null)
                return;
            var share = Mathf.Clamp01(shakeTime / ShakeSeconds);
            padlock.localPosition = new Vector3(
                Mathf.Sin(share * ShakeCount * 2f * Mathf.PI) * ShakeDistance * (1f - share), 0f, 0f);
        }

        private void LateUpdate() => PlaceNames();

        private void PlaceNames()
        {
            var viewCamera = worldMapCamera.Camera;
            foreach (var (label, position) in nameLabels)
            {
                var viewportPoint = viewCamera.WorldToViewportPoint(position);
                label.style.left = Length.Percent(viewportPoint.x * 100f);
                label.style.top = Length.Percent((1f - viewportPoint.y) * 100f);
            }
        }

        private void OnDestroy() => Clear();

        private void Clear()
        {
            foreach (var (label, _) in nameLabels)
                label.RemoveFromHierarchy();
            nameLabels.Clear();
            shownNodeIds.Clear();
            ShownPathCount = 0;
            ShownClosedGateCount = 0;
            ShownOpenGateCount = 0;
            HeroNodeId = null;
            gate = null;
            padlock = null;
            hero = null;
            shakeTime = ShakeSeconds;

            if (shown != null)
            {
                shown.SetActive(false);
                Discard(shown);
            }

            flatMeshes?.Dispose();
            flatMeshes = null;
        }

        private static void Discard(GameObject discarded)
        {
            if (Application.isPlaying)
                Destroy(discarded);
            else
                DestroyImmediate(discarded);
        }
    }
}

using System.Collections.Generic;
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

        [SerializeField] private WorldMapViewSettings worldMapViewSettings;
        [SerializeField] private WorldMapCamera worldMapCamera;
        [SerializeField] private UIDocument uiDocument;

        private readonly List<string> shownNodeIds = new List<string>();
        private readonly List<(Label label, Vector2 position)> nameLabels = new List<(Label, Vector2)>();

        private FlatMeshes flatMeshes;
        private GameObject shown;

        public IReadOnlyList<string> ShownNodeIds => shownNodeIds;
        public int ShownPathCount { get; private set; }
        public int ShownClosedGateCount { get; private set; }

        /// <summary>The node the hero stands on, or null when there is no hero.</summary>
        public string HeroNodeId { get; private set; }

        /// <summary>Set by the scene builder.</summary>
        public void Connect(WorldMapViewSettings settings, WorldMapCamera viewCamera, UIDocument document)
        {
            worldMapViewSettings = settings;
            worldMapCamera = viewCamera;
            uiDocument = document;
        }

        /// <summary>Draws the map with its gate closed, in place of anything shown before.</summary>
        public void Show(WorldMapDefinition worldMap, string heroNodeId)
        {
            Clear();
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
            PlaceNames();
        }

        private void BuildPath(WorldMapDefinition worldMap, WorldMapPath path)
        {
            var points = worldMap.PathPoints(path);
            flatMeshes.AddBand(shown.transform, "Path edge", worldMapViewSettings.pathEdgeColor, PathEdgeDepth,
                worldMapViewSettings.pathEdgeWidth, points);
            flatMeshes.AddBand(shown.transform, "Path", worldMapViewSettings.pathColor, PathDepth,
                worldMapViewSettings.pathWidth, points);
            ShownPathCount++;

            if (path.hasGate)
                BuildClosedGate(WorldMapCurve.PointAt(points, path.gatePosition));
        }

        private void BuildClosedGate(Vector2 gatePoint)
        {
            var gate = NewGroup("Closed gate", gatePoint, GateDepth);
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

            flatMeshes.AddShape(gate, "Door", worldMapViewSettings.gateDoorColor, outline, 0.03f, depth,
                FlatMeshes.Rectangle(-0.1f, -0.22f, 0.1f, 0.28f));

            // The padlock, beside the gate.
            var shackle = new List<Vector2> { new Vector2(-0.61f, 0.1f) };
            for (var step = 0; step <= 8; step++)
            {
                var angle = Mathf.PI * (1f - step / 8f);
                shackle.Add(new Vector2(-0.52f, 0.18f) + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * 0.09f);
            }

            shackle.Add(new Vector2(-0.43f, 0.1f));
            flatMeshes.AddBand(gate, "Shackle edge", outline, 0f, 0.1f, shackle);
            flatMeshes.AddBand(gate, "Shackle", worldMapViewSettings.lightColor, -DepthStep, 0.05f, shackle);
            flatMeshes.AddShape(gate, "Lock", worldMapViewSettings.lightColor, outline, 0.03f, -2f * DepthStep,
                FlatMeshes.Rectangle(-0.67f, -0.13f, -0.37f, 0.11f));
            flatMeshes.AddPolygon(gate, "Keyhole", outline, -3f * DepthStep,
                FlatMeshes.Ellipse(new Vector2(-0.52f, -0.01f), new Vector2(0.04f, 0.04f)));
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
            var hero = NewGroup("Hero", position, HeroDepth);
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
            HeroNodeId = null;

            if (shown != null)
            {
                shown.SetActive(false);
                if (Application.isPlaying)
                    Destroy(shown);
                else
                    DestroyImmediate(shown);
            }

            flatMeshes?.Dispose();
            flatMeshes = null;
        }
    }
}

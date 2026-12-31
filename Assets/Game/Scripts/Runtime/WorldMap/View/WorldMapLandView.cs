using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = System.Random;

namespace Game.WorldMap.View
{
    /// <summary>
    /// The plain land of the map: the ground, trees, the ridge the gate closes, hills and the standing stones. It
    /// stands in for a painted picture. The numbers are pixels of the approved 1920 by 1080 picture, y down.
    /// </summary>
    public static class WorldMapLandView
    {
        private const float GroundDepth = 5f;
        private const float RegionDepth = 4f;
        private const float HillDepth = 3.5f;
        private const float GrowthDepth = 3f;
        private const float StoneDepth = 1.6f;

        /// <summary>A tree or peak lower on the screen is drawn over a higher one.</summary>
        private const float DepthPerMetre = 0.01f;

        private const int TreeCount = 175;
        private const int TreeAttemptLimit = 20000;
        private const int TreeSeed = 7;
        private const int StepsPerCurve = 16;
        private const float EastStartsAt = 1100f;

        public static void Build(Transform parent, WorldMapDefinition worldMap, WorldMapViewSettings settings,
            FlatMeshes flatMeshes)
        {
            BuildGround(parent, settings, flatMeshes);
            BuildHills(parent, settings, flatMeshes);
            BuildTrees(parent, worldMap, settings, flatMeshes);
            BuildRidge(parent, settings, flatMeshes);
            BuildStandingStones(parent, worldMap, settings, flatMeshes);
        }

        private static void BuildGround(Transform parent, WorldMapViewSettings settings, FlatMeshes flatMeshes)
        {
            flatMeshes.AddPolygon(parent, "Ground", settings.landColor, GroundDepth,
                Line(-400, -600, 2320, -600, 2320, 1680, -400, 1680));

            var forest = Line(-400, -600, 1090, -600);
            forest.AddRange(Curve(1090, 0, 1000, 160, 900, 420, 640, 440));
            forest.AddRange(Curve(640, 440, 420, 460, 300, 560, -400, 560));
            flatMeshes.AddPolygon(parent, "Forest ground", settings.forestLandColor, RegionDepth, forest);

            var east = Line(1180, -600, 2320, -600, 2320, 1680, 1260, 1680);
            east.AddRange(Curve(1260, 1080, 1330, 860, 1220, 700, 1200, 560));
            east.AddRange(Curve(1200, 560, 1180, 380, 1240, 180, 1180, 0).Skip(1));
            flatMeshes.AddPolygon(parent, "East ground", settings.eastLandColor, RegionDepth, east);

            var south = Curve(-400, 960, -60, 900, 180, 1010, 420, 1000);
            south.AddRange(Curve(420, 1000, 640, 990, 760, 1040, 860, 1080).Skip(1));
            south.AddRange(Line(960, 1680, -400, 1680));
            flatMeshes.AddPolygon(parent, "South ground", settings.southLandColor, RegionDepth, south);
        }

        private static void BuildHills(Transform parent, WorldMapViewSettings settings, FlatMeshes flatMeshes)
        {
            foreach (var foot in Line(1390, 860, 1560, 700, 1810, 560, 1960, 300, 1700, 180, 2150, 480))
            {
                var hill = new List<Vector2>();
                for (var step = 0; step <= StepsPerCurve; step++)
                {
                    var share = step / (float)StepsPerCurve;
                    // A quadratic curve, 90 pixels high at the control point.
                    hill.Add(foot + new Vector2(Mathf.Lerp(-1.3f, 1.3f, share), 1.8f * share * (1f - share)));
                }

                flatMeshes.AddPolygon(parent, "Hill", settings.hillColor, HillDepth, hill);
            }
        }

        private static void BuildTrees(Transform parent, WorldMapDefinition worldMap, WorldMapViewSettings settings,
            FlatMeshes flatMeshes)
        {
            var pathPoints = worldMap.paths.SelectMany(worldMap.PathPoints).ToList();
            var random = new Random(TreeSeed);
            var trees = new List<Vector2>();
            for (var attempt = 0; attempt < TreeAttemptLimit && trees.Count < TreeCount; attempt++)
            {
                var x = Between(random, -380f, 1060f);
                var y = Between(random, 60f, 520f);
                var size = Between(random, 0.75f, 1.15f);
                var foot = ToMap(x, y);
                if (y > 500f - Mathf.Max(0f, x - 200f) * 0.12f || !IsClear(foot, worldMap, pathPoints, trees))
                    continue;
                trees.Add(foot);
                BuildTree(parent, foot, size, x < EastStartsAt, settings, flatMeshes);
            }

            foreach (var foot in Line(300, 700, 250, 770, 150, 860, 610, 930, 1120, 1010, 1700, 850, 1760, 900,
                         1610, 960, 1900, 720, 2060, 840, -120, 740, -230, 900))
                BuildTree(parent, foot, 0.8f, foot.x < ToMap(EastStartsAt, 0f).x, settings, flatMeshes);
        }

        /// <summary>Trees keep off the paths, the nodes, their names and each other.</summary>
        private static bool IsClear(Vector2 foot, WorldMapDefinition worldMap, List<Vector2> pathPoints,
            List<Vector2> trees)
        {
            var middle = foot + new Vector2(0f, 0.3f);
            return pathPoints.TrueForAll(point =>
                       Vector2.Distance(point, middle) >= 0.66f && Vector2.Distance(point, foot) >= 0.5f)
                   && worldMap.nodes.All(node => Vector2.Distance(node.position, middle) >= 1.05f
                       && !IsNearName(foot, node.position + node.nameOffset))
                   && trees.TrueForAll(tree => Vector2.Distance(tree, foot) >= 0.34f);
        }

        private static bool IsNearName(Vector2 foot, Vector2 name) =>
            Mathf.Abs(foot.x - name.x) < 2f && foot.y > name.y - 0.6f && foot.y < name.y + 0.6f;

        private static void BuildTree(Transform parent, Vector2 foot, float size, bool isInForest,
            WorldMapViewSettings settings, FlatMeshes flatMeshes)
        {
            var color = isInForest ? settings.forestTreeColor : settings.eastTreeColor;
            var edgeColor = isInForest ? settings.forestTreeEdgeColor : settings.eastTreeEdgeColor;
            var depth = GrowthDepth + foot.y * DepthPerMetre;
            flatMeshes.AddShape(parent, "Tree", color, edgeColor, 0.02f, depth, new[]
            {
                foot + new Vector2(0f, 0.7f) * size, foot + new Vector2(0.27f, 0f) * size,
                foot + new Vector2(-0.27f, 0f) * size
            });
            flatMeshes.AddPolygon(parent, "Trunk", edgeColor, depth, FlatMeshes.Rectangle(foot.x - 0.04f * size,
                foot.y - 0.12f * size, foot.x + 0.04f * size, foot.y));
        }

        private static void BuildRidge(Transform parent, WorldMapViewSettings settings, FlatMeshes flatMeshes)
        {
            var peaks = new (float x, float y, float size)[]
            {
                (1150, 150, 1f), (1215, 235, 1.15f), (1160, 330, 1.1f), (1225, 420, 1.05f), (1150, 455, 0.75f),
                (1215, 745, 1f), (1275, 835, 1.15f), (1205, 925, 1f), (1295, 1010, 1.1f), (1235, 1085, 1f),
                (1180, 60, 0.9f)
            };
            foreach (var (x, y, size) in peaks)
            {
                var foot = ToMap(x, y);
                var depth = GrowthDepth + foot.y * DepthPerMetre;
                var top = foot + new Vector2(0f, 1.2f) * size;
                var right = foot + new Vector2(0.8f, 0f) * size;
                flatMeshes.AddShape(parent, "Peak", settings.mountainColor, settings.mountainEdgeColor, 0.02f, depth,
                    new[] { top, right, foot + new Vector2(-0.8f, 0f) * size });
                flatMeshes.AddPolygon(parent, "Shade", settings.mountainShadeColor, depth - 0.0005f, new[]
                {
                    top, right, foot + new Vector2(0.12f, 0f) * size, foot + new Vector2(-0.1f, 0.5f) * size
                });
            }
        }

        private static void BuildStandingStones(Transform parent, WorldMapDefinition worldMap,
            WorldMapViewSettings settings, FlatMeshes flatMeshes)
        {
            var loreNode = worldMap.nodes.FirstOrDefault(node => node.nodeType == WorldMapNodeType.Lore);
            if (loreNode == null)
                return;

            var stones = new (float x, float y, float height)[]
            {
                (-0.65f, 0.53f, 0.46f), (-0.25f, 0.67f, 0.62f), (0.25f, 0.65f, 0.56f), (0.68f, 0.47f, 0.44f)
            };
            foreach (var (x, y, height) in stones)
            {
                var foot = loreNode.position + new Vector2(x, y);
                flatMeshes.AddShape(parent, "Standing stone", settings.standingStoneColor, settings.pathEdgeColor,
                    0.025f, StoneDepth, new[]
                    {
                        foot + new Vector2(-0.11f, 0f), foot + new Vector2(-0.08f, height),
                        foot + new Vector2(0.07f, height + 0.06f), foot + new Vector2(0.12f, 0f)
                    });
            }
        }

        private static float Between(Random random, float lowest, float highest) =>
            lowest + (float)random.NextDouble() * (highest - lowest);

        private static Vector2 ToMap(float x, float y) => new Vector2((x - 960f) * 0.01f, (540f - y) * 0.01f);

        /// <summary>Points given as x, y pairs in pixels of the picture.</summary>
        private static List<Vector2> Line(params float[] pixels)
        {
            if (pixels.Length % 2 != 0)
                throw new ArgumentException("Points come as x, y pairs.");
            var points = new List<Vector2>();
            for (var index = 0; index < pixels.Length; index += 2)
                points.Add(ToMap(pixels[index], pixels[index + 1]));
            return points;
        }

        /// <summary>One cubic curve, given as its start, two handles and end.</summary>
        private static List<Vector2> Curve(params float[] pixels)
        {
            var points = Line(pixels);
            return WorldMapCurve.Sample(points[0], new[] { points[1], points[2] }, points[3], StepsPerCurve);
        }
    }
}

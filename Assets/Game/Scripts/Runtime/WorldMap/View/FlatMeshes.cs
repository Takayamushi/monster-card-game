using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Game.WorldMap.View
{
    /// <summary>
    /// Makes the flat shapes of the map: filled polygons, bands along a line and outlines. A smaller depth is drawn
    /// over a larger one.
    /// </summary>
    public class FlatMeshes : IDisposable
    {
        private const int RoundCorners = 24;

        /// <summary>How far an outline is drawn in front of its fill.</summary>
        private const float OutlineDepthStep = 0.0002f;

        private readonly Material shapeMaterial;
        private readonly Dictionary<Color, Material> materialsByColor = new Dictionary<Color, Material>();
        private readonly List<Mesh> meshes = new List<Mesh>();

        public FlatMeshes(Material shapeMaterial)
        {
            this.shapeMaterial = shapeMaterial;
        }

        /// <summary>A filled polygon without holes, its corners given in either direction.</summary>
        public GameObject AddPolygon(Transform parent, string name, Color color, float depth,
            IReadOnlyList<Vector2> corners)
        {
            var vertices = new List<Vector3>();
            foreach (var corner in corners)
                vertices.Add(corner);
            return Add(parent, name, color, depth, vertices, Triangulate(corners));
        }

        /// <summary>A polygon with a line around it. A width of 0 leaves the line out.</summary>
        public GameObject AddShape(Transform parent, string name, Color color, Color outlineColor, float outlineWidth,
            float depth, IReadOnlyList<Vector2> corners)
        {
            var shape = AddPolygon(parent, name, color, depth, corners);
            if (outlineWidth > 0f)
                AddBand(shape.transform, "Outline", outlineColor, -OutlineDepthStep, outlineWidth, corners, true);
            return shape;
        }

        /// <summary>A line of one width with round corners and ends.</summary>
        public GameObject AddBand(Transform parent, string name, Color color, float depth, float width,
            IReadOnlyList<Vector2> points, bool isClosed = false)
        {
            var vertices = new List<Vector3>();
            var triangles = new List<int>();
            var stepCount = isClosed ? points.Count : points.Count - 1;
            for (var index = 0; index < stepCount; index++)
            {
                var from = points[index];
                var to = points[(index + 1) % points.Count];
                var side = Vector2.Perpendicular((to - from).normalized) * (width * 0.5f);
                AddFan(vertices, triangles, new[] { from + side, to + side, to - side, from - side });
            }

            foreach (var point in points)
                AddFan(vertices, triangles, Ellipse(point, new Vector2(width, width) * 0.5f));

            return Add(parent, name, color, depth, vertices, triangles);
        }

        public static Vector2[] Ellipse(Vector2 centre, Vector2 radii)
        {
            var corners = new Vector2[RoundCorners];
            for (var index = 0; index < RoundCorners; index++)
            {
                var angle = 2f * Mathf.PI * index / RoundCorners;
                corners[index] = centre + new Vector2(Mathf.Cos(angle) * radii.x, Mathf.Sin(angle) * radii.y);
            }

            return corners;
        }

        public static Vector2[] Rectangle(float left, float bottom, float right, float top) => new[]
        {
            new Vector2(left, bottom), new Vector2(left, top), new Vector2(right, top), new Vector2(right, bottom)
        };

        public void Dispose()
        {
            foreach (var material in materialsByColor.Values)
                Destroy(material);
            materialsByColor.Clear();
            foreach (var mesh in meshes)
                Destroy(mesh);
            meshes.Clear();
        }

        private GameObject Add(Transform parent, string name, Color color, float depth, List<Vector3> vertices,
            List<int> triangles)
        {
            FaceTheCamera(vertices, triangles);
            var mesh = new Mesh();
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            meshes.Add(mesh);

            var shape = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            shape.transform.SetParent(parent, false);
            shape.transform.localPosition = new Vector3(0f, 0f, depth);
            shape.GetComponent<MeshFilter>().sharedMesh = mesh;
            shape.GetComponent<MeshRenderer>().sharedMaterial = MaterialOf(color);
            return shape;
        }

        private Material MaterialOf(Color color)
        {
            if (!materialsByColor.TryGetValue(color, out var material))
            {
                material = new Material(shapeMaterial) { color = color };
                materialsByColor.Add(color, material);
            }

            return material;
        }

        /// <summary>The camera looks along z, so a triangle is seen when its corners go clockwise.</summary>
        private static void FaceTheCamera(List<Vector3> vertices, List<int> triangles)
        {
            for (var index = 0; index < triangles.Count; index += 3)
            {
                var first = vertices[triangles[index]];
                var turn = Vector3.Cross(vertices[triangles[index + 1]] - first,
                    vertices[triangles[index + 2]] - first).z;
                if (turn > 0f)
                    (triangles[index + 1], triangles[index + 2]) = (triangles[index + 2], triangles[index + 1]);
            }
        }

        /// <summary>Adds a convex polygon.</summary>
        private static void AddFan(List<Vector3> vertices, List<int> triangles, IReadOnlyList<Vector2> corners)
        {
            var first = vertices.Count;
            foreach (var corner in corners)
                vertices.Add(corner);
            for (var index = 1; index + 1 < corners.Count; index++)
                triangles.AddRange(new[] { first, first + index, first + index + 1 });
        }

        /// <summary>Cuts off one ear after another, which also works for a polygon with dents.</summary>
        private static List<int> Triangulate(IReadOnlyList<Vector2> corners)
        {
            var area = 0f;
            for (var index = 0; index < corners.Count; index++)
                area += Cross(corners[index], corners[(index + 1) % corners.Count]);
            var direction = Mathf.Sign(area);

            var remaining = new List<int>();
            for (var index = 0; index < corners.Count; index++)
                remaining.Add(index);

            var triangles = new List<int>();
            while (remaining.Count > 3)
            {
                var ear = FindEar(corners, remaining, direction);
                triangles.AddRange(new[]
                {
                    remaining[(ear + remaining.Count - 1) % remaining.Count], remaining[ear],
                    remaining[(ear + 1) % remaining.Count]
                });
                remaining.RemoveAt(ear);
            }

            triangles.AddRange(remaining);
            return triangles;
        }

        private static int FindEar(IReadOnlyList<Vector2> corners, List<int> remaining, float direction)
        {
            for (var index = 0; index < remaining.Count; index++)
            {
                var before = remaining[(index + remaining.Count - 1) % remaining.Count];
                var tip = remaining[index];
                var after = remaining[(index + 1) % remaining.Count];
                var a = corners[before];
                var b = corners[tip];
                var c = corners[after];
                if (Cross(b - a, c - b) * direction <= 0f)
                    continue;

                var holdsCorner = remaining.Exists(other => other != before && other != tip && other != after
                    && Cross(b - a, corners[other] - a) * direction >= 0f
                    && Cross(c - b, corners[other] - b) * direction >= 0f
                    && Cross(a - c, corners[other] - c) * direction >= 0f);
                if (!holdsCorner)
                    return index;
            }

            // Only for corners on one straight line, where any cut will do.
            return 0;
        }

        private static float Cross(Vector2 a, Vector2 b) => a.x * b.y - a.y * b.x;

        private static void Destroy(Object unityObject)
        {
            if (Application.isPlaying)
                Object.Destroy(unityObject);
            else
                Object.DestroyImmediate(unityObject);
        }
    }
}

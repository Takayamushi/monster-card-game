using System.Collections.Generic;
using UnityEngine;

namespace Game.Combat.View
{
    /// <summary>Makes the flat-shaded meshes that the plain shapes are put together from.</summary>
    public static class PlainMeshes
    {
        /// <summary>A box 1 wide, 1 high and 1 long, standing on the origin.</summary>
        public static Mesh Box()
        {
            var corner = Mathf.Sqrt(0.5f);
            return Tapered(new[] { corner, corner, corner, corner }, 1f, 45f);
        }

        /// <summary>A round column of height 1 standing on the origin. A top of 0 makes a cone.</summary>
        public static Mesh Cone(float bottomRadius, float topRadius, int sides)
        {
            var radii = new float[sides];
            for (var index = 0; index < sides; index++)
                radii[index] = bottomRadius;
            return Tapered(radii, topRadius / bottomRadius, 0f);
        }

        /// <summary>A star of height 1 standing on the origin.</summary>
        public static Mesh Star(float outerRadius, float innerRadius, int points)
        {
            var radii = new float[points * 2];
            for (var index = 0; index < radii.Length; index++)
                radii[index] = index % 2 == 0 ? outerRadius : innerRadius;
            return Tapered(radii, 1f, 0f);
        }

        /// <summary>A ball 1 across, centred on the origin.</summary>
        public static Mesh Ball(int sides, int bands)
        {
            var vertices = new List<Vector3>();
            for (var band = 0; band < bands; band++)
                AddSides(vertices, BallRing(sides, bands, band), BallRing(sides, bands, band + 1));
            return Create(vertices);
        }

        private static Vector3[] BallRing(int sides, int bands, int ring)
        {
            var angle = Mathf.PI * ring / bands - Mathf.PI * 0.5f;
            var points = new Vector3[sides];
            for (var index = 0; index < sides; index++)
                points[index] = OnRing(index, sides, Mathf.Cos(angle) * 0.5f, Mathf.Sin(angle) * 0.5f, 0f);
            return points;
        }

        private static Mesh Tapered(float[] radii, float topScale, float turn)
        {
            var bottom = new Vector3[radii.Length];
            var top = new Vector3[radii.Length];
            for (var index = 0; index < radii.Length; index++)
            {
                bottom[index] = OnRing(index, radii.Length, radii[index], 0f, turn);
                top[index] = OnRing(index, radii.Length, radii[index] * topScale, 1f, turn);
            }

            var vertices = new List<Vector3>();
            AddSides(vertices, bottom, top);
            for (var index = 0; index < radii.Length; index++)
            {
                var next = (index + 1) % radii.Length;
                vertices.AddRange(new[] { Vector3.up, top[next], top[index] });
                vertices.AddRange(new[] { Vector3.zero, bottom[index], bottom[next] });
            }

            return Create(vertices);
        }

        private static Vector3 OnRing(int index, int count, float radius, float height, float turn)
        {
            var angle = 2f * Mathf.PI * index / count + turn * Mathf.Deg2Rad;
            return new Vector3(Mathf.Cos(angle) * radius, height, Mathf.Sin(angle) * radius);
        }

        private static void AddSides(List<Vector3> vertices, Vector3[] lower, Vector3[] upper)
        {
            for (var index = 0; index < lower.Length; index++)
            {
                var next = (index + 1) % lower.Length;
                vertices.AddRange(new[] { lower[index], upper[index], upper[next] });
                vertices.AddRange(new[] { lower[index], upper[next], lower[next] });
            }
        }

        /// <summary>Each triangle has its own vertices, which keeps its faces flat.</summary>
        private static Mesh Create(List<Vector3> vertices)
        {
            var mesh = new Mesh();
            mesh.SetVertices(vertices);
            var triangles = new int[vertices.Count];
            for (var index = 0; index < triangles.Length; index++)
                triangles[index] = index;
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}

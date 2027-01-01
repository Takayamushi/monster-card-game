using Game.Zones.View;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;

namespace Game.Zones.Editor
{
    /// <summary>
    /// Puts the banner of a way to the world map into a room: a pole at the back of the path with a crossbar and a blue
    /// banner, and an arrow on the path pointing out. Only the pole is in the way.
    /// </summary>
    public class WorldMapExitMarkBuilder
    {
        private const string MarkName = "World map exit";

        /// <summary>From the room's side edge to the banner and to the arrow, in metres.</summary>
        private const float BannerInset = 2.9f;

        private const float ArrowInset = 4.6f;

        private const float BannerZ = 3.1f;

        private static readonly Color32 Trunk = new Color32(0x3A, 0x2F, 0x33, 0xFF);
        private static readonly Color32 Blue = new Color32(0xB0, 0xC4, 0xE0, 0xFF);
        private static readonly Color32 BlueGlow = new Color32(0x2C, 0x38, 0x54, 0xFF);
        private static readonly Color32 Dark = new Color32(0x17, 0x19, 0x2B, 0xFF);
        private static readonly Color32 Cream = new Color32(0xFD, 0xF4, 0xDC, 0xFF);

        private readonly RoomShapes shapes = new RoomShapes();

        /// <summary>Adds the banner on a side of the room. False when the room already has one.</summary>
        public bool Add(Transform room, RoomExitSide side, float roomWidth)
        {
            if (room.Find(MarkName) != null)
                return false;
            if (side != RoomExitSide.East && side != RoomExitSide.West)
                throw new System.NotSupportedException("A way to the world map is on the east or west side.");

            var outwards = side == RoomExitSide.East ? 1f : -1f;
            var mark = new GameObject(MarkName).AddComponent<WorldMapExitMark>().transform;
            mark.SetParent(room, false);
            mark.localPosition = new Vector3(outwards * (roomWidth * 0.5f - BannerInset), 0f, BannerZ);

            AddPole(mark);
            shapes.Box(mark, "Crossbar", Trunk, new Vector3(0f, 6.1f, 0.05f), new Vector3(2.9f, 0.2f, 0.2f));
            shapes.GlowingBox(mark, "Banner", Blue, BlueGlow, new Vector3(0f, 2.9f, 0f),
                new Vector3(2.3f, 3.2f, 0.12f));
            shapes.Flat(mark, "Star", Dark, "Flat Star", Star, new Vector3(0f, 4.5f, -0.1f), 1f);

            // From the mark to the arrow on the middle of the path.
            var arrow = new Vector3(outwards * (BannerInset - ArrowInset), 0f, -BannerZ);
            var meshName = outwards > 0f ? "Flat Arrow East" : "Flat Arrow West";
            shapes.Flat(mark, "Arrow edge", Dark, meshName, () => Arrow(outwards),
                arrow + Vector3.up * 0.09f, 1.28f);
            shapes.Flat(mark, "Arrow", Cream, meshName, () => Arrow(outwards), arrow + Vector3.up * 0.11f, 1f);
            return true;
        }

        private void AddPole(Transform mark)
        {
            var pole = shapes.Column(mark, "Pole", Trunk, new Vector3(0f, 0f, 0.45f), 0.2f, 0.16f, 6.4f, 8);
            pole.AddComponent<MeshCollider>().sharedMesh = pole.GetComponent<MeshFilter>().sharedMesh;
            var modifier = pole.AddComponent<NavMeshModifier>();
            modifier.overrideArea = true;
            modifier.area = NavMesh.GetAreaFromName("Not Walkable");
        }

        /// <summary>A four-point star standing upright, seen from the south.</summary>
        private static Mesh Star()
        {
            var vertices = new Vector3[9];
            var triangles = new int[24];
            for (var index = 0; index < 8; index++)
            {
                var angle = index * Mathf.PI / 4f;
                var length = index % 2 == 0 ? 1.15f : 0.36f;
                vertices[index + 1] = new Vector3(Mathf.Sin(angle) * length, Mathf.Cos(angle) * length * 1.15f, 0f);
                triangles[index * 3 + 1] = index + 1;
                triangles[index * 3 + 2] = (index + 1) % 8 + 1;
            }

            return Create(vertices, triangles);
        }

        /// <summary>A notched arrow head lying flat, pointing east or west.</summary>
        private static Mesh Arrow(float outwards)
        {
            var vertices = new[]
            {
                new Vector3(outwards, 0f, 0f), new Vector3(-0.8f * outwards, 0f, 0.85f),
                new Vector3(-0.4f * outwards, 0f, 0f), new Vector3(-0.8f * outwards, 0f, -0.85f)
            };
            // Clockwise from above. Mirroring the shape turns the order round.
            var triangles = outwards > 0f ? new[] { 0, 2, 1, 0, 3, 2 } : new[] { 0, 1, 2, 0, 2, 3 };
            return Create(vertices, triangles);
        }

        private static Mesh Create(Vector3[] vertices, int[] triangles)
        {
            var mesh = new Mesh { vertices = vertices, triangles = triangles };
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}

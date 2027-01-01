using System.Collections.Generic;
using System.IO;
using Game.Combat.View;
using UnityEditor;
using UnityEngine;

namespace Game.Zones.Editor
{
    /// <summary>
    /// Puts plain shapes into a room. Positions are in metres from the middle of the room: x to the right, z away from
    /// the camera, and y the height of the shape's underside (of its centre for a ball). Each mesh and each colour is
    /// one asset, shared by every shape that uses it.
    /// </summary>
    public class RoomShapes
    {
        private const string MeshFolder = "Assets/Game/Art/Models/Zones";
        private const string MaterialFolder = "Assets/Game/Art/Materials/Zones";
        private const string TemplateMaterialPath = "Assets/Game/Art/Materials/PlainShape.mat";

        private readonly Dictionary<string, Mesh> meshesByName = new Dictionary<string, Mesh>();
        private readonly Dictionary<string, Material> materialsByName = new Dictionary<string, Material>();

        public GameObject Box(Transform parent, string name, Color32 color, Vector3 position, Vector3 size,
            float yaw = 0f) =>
            Add(parent, name, MeshAsset("Box", PlainMeshes.Box), MaterialAsset(color), position, size,
                Quaternion.Euler(0f, yaw, 0f));

        /// <summary>A box that gives off its own light colour.</summary>
        public GameObject GlowingBox(Transform parent, string name, Color32 color, Color32 glowColor,
            Vector3 position, Vector3 size) =>
            Add(parent, name, MeshAsset("Box", PlainMeshes.Box), MaterialAsset(color, glowColor), position, size,
                Quaternion.identity);

        /// <summary>A round column. A top radius of 0 makes a cone.</summary>
        public GameObject Column(Transform parent, string name, Color32 color, Vector3 position, float bottomRadius,
            float topRadius, float height, int sides) =>
            Add(parent, name, ColumnMesh(topRadius / bottomRadius, sides), MaterialAsset(color), position,
                new Vector3(bottomRadius * 2f, height, bottomRadius * 2f), Quaternion.identity);

        /// <summary>A log lying on the ground, its middle at the position, turned from north towards east.</summary>
        public GameObject Log(Transform parent, Color32 color, Vector3 middle, float radius, float length, float yaw)
        {
            var rotation = Quaternion.Euler(90f, yaw, 0f);
            return Add(parent, "Log", ColumnMesh(1f, 10), MaterialAsset(color),
                middle - rotation * Vector3.up * (length * 0.5f), new Vector3(radius * 2f, length, radius * 2f),
                rotation);
        }

        public GameObject Ball(Transform parent, string name, Color32 color, Vector3 centre, float radius) =>
            Add(parent, name, MeshAsset("Ball", () => PlainMeshes.Ball(10, 6)), MaterialAsset(color), centre,
                Vector3.one * (radius * 2f), Quaternion.identity);

        /// <summary>A flat shape, its mesh made once under its name.</summary>
        public GameObject Flat(Transform parent, string name, Color32 color, string meshName, System.Func<Mesh> create,
            Vector3 position, float scale) =>
            Add(parent, name, MeshAsset(meshName, create), MaterialAsset(color), position, Vector3.one * scale,
                Quaternion.identity);

        /// <summary>A warm light around one point.</summary>
        public void AddLight(Transform parent, Vector3 position, float range, float intensity)
        {
            var light = new GameObject("Light").AddComponent<Light>();
            light.transform.SetParent(parent, false);
            light.transform.localPosition = position;
            light.type = LightType.Point;
            light.color = new Color32(0xFF, 0xB8, 0x60, 0xFF);
            light.range = range;
            light.intensity = intensity;
        }

        private Mesh ColumnMesh(float topScale, int sides) => MeshAsset(
            $"Column {sides} {Mathf.RoundToInt(topScale * 100f)}",
            () => PlainMeshes.Cone(0.5f, 0.5f * topScale, sides));

        private Mesh MeshAsset(string meshName, System.Func<Mesh> create)
        {
            if (!meshesByName.TryGetValue(meshName, out var mesh))
            {
                mesh = LoadOrCreate($"{MeshFolder}/{meshName}.asset", create);
                meshesByName.Add(meshName, mesh);
            }

            return mesh;
        }

        private Material MaterialAsset(Color32 color, Color32? glowColor = null)
        {
            var materialName = ColorUtility.ToHtmlStringRGB(color) + (glowColor.HasValue ? " glow" : "");
            if (!materialsByName.TryGetValue(materialName, out var material))
            {
                material = LoadOrCreate($"{MaterialFolder}/{materialName}.mat", () => NewMaterial(color, glowColor));
                materialsByName.Add(materialName, material);
            }

            return material;
        }

        private static Material NewMaterial(Color32 color, Color32? glowColor)
        {
            var template = AssetDatabase.LoadAssetAtPath<Material>(TemplateMaterialPath);
            if (template == null)
                throw new FileNotFoundException(TemplateMaterialPath);

            var material = new Material(template) { color = color };
            if (glowColor.HasValue)
            {
                material.EnableKeyword("_EMISSION");
                material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
                material.SetColor("_EmissionColor", (Color)glowColor.Value);
            }

            return material;
        }

        private static GameObject Add(Transform parent, string name, Mesh mesh, Material material, Vector3 position,
            Vector3 size, Quaternion rotation)
        {
            var shape = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            shape.transform.SetParent(parent, false);
            shape.transform.localPosition = position;
            shape.transform.localRotation = rotation;
            shape.transform.localScale = size;
            shape.GetComponent<MeshFilter>().sharedMesh = mesh;
            shape.GetComponent<MeshRenderer>().sharedMaterial = material;
            return shape;
        }

        private static TAsset LoadOrCreate<TAsset>(string path, System.Func<TAsset> create)
            where TAsset : Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<TAsset>(path);
            if (asset != null)
                return asset;

            Directory.CreateDirectory(Path.GetDirectoryName(path));
            AssetDatabase.Refresh();
            asset = create();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }
    }
}

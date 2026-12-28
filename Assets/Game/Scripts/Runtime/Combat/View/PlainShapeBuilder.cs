using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Game.Combat.View
{
    /// <summary>
    /// Builds each plain silhouette and the round or spiked base. A real model can replace one later without
    /// anything else changing.
    /// </summary>
    public class PlainShapeBuilder : IDisposable
    {
        public const float BaseHeight = 0.18f;
        public const float BaseRadius = 0.75f;

        private readonly BoardViewSettings boardViewSettings;
        private readonly Dictionary<Color, Material> materialsByColor = new Dictionary<Color, Material>();

        private readonly Mesh box = PlainMeshes.Box();
        private readonly Mesh cylinder = PlainMeshes.Cone(0.5f, 0.5f, 14);
        private readonly Mesh cone = PlainMeshes.Cone(0.5f, 0f, 12);
        private readonly Mesh taperedCone = PlainMeshes.Cone(0.5f, 0.18f, 12);
        private readonly Mesh star = PlainMeshes.Star(0.86f, 0.62f, 8);
        private readonly Mesh ball = PlainMeshes.Ball(10, 6);
        private readonly Mesh gem = PlainMeshes.Ball(6, 3);

        public PlainShapeBuilder(BoardViewSettings boardViewSettings)
        {
            this.boardViewSettings = boardViewSettings;
        }

        /// <summary>A round base for the player's side and a spiked one for the enemy's.</summary>
        public void BuildBase(Transform parent, CombatSide side)
        {
            if (side == CombatSide.Player)
                Add(parent, "Round base", cylinder, boardViewSettings.playerBaseColor, Vector3.zero,
                    new Vector3(BaseRadius * 2f, BaseHeight, BaseRadius * 2f));
            else
                Add(parent, "Spiked base", star, boardViewSettings.enemyBaseColor, Vector3.zero,
                    new Vector3(1f, BaseHeight, 1f));
        }

        public void BuildHero(Transform parent, CombatSide side)
        {
            var robe = side == CombatSide.Player
                ? boardViewSettings.playerHeroColor
                : boardViewSettings.enemyHeroColor;
            var gold = new Color32(0xC9, 0x9B, 0x55, 0xFF);
            Add(parent, "Robe", taperedCone, robe, At(0f, 0f, 0f), new Vector3(1.05f, 1.35f, 1.05f));
            Add(parent, "Face", cylinder, new Color32(0xD8, 0xCF, 0xBC, 0xFF), At(0f, 1.3f, 0f),
                new Vector3(0.36f, 0.22f, 0.36f));
            Add(parent, "Brim", cylinder, robe, At(0f, 1.5f, 0f), new Vector3(0.9f, 0.08f, 0.9f));
            Add(parent, "Hat", cone, robe, At(0f, 1.56f, 0f), new Vector3(0.6f, 0.6f, 0.6f));
            Add(parent, "Card", box, gold, At(0.45f, 0.65f, 0.15f), new Vector3(0.08f, 0.42f, 0.3f));
        }

        /// <summary>The silhouette of a prototype monster, chosen by the ID of its card.</summary>
        public void BuildMonster(Transform parent, string monsterCardId)
        {
            switch (monsterCardId)
            {
                case "MON-001":
                    BuildGravehound(parent);
                    break;
                case "MON-002":
                    BuildBarrowWarden(parent);
                    break;
                case "MON-003":
                    BuildHollowOwl(parent);
                    break;
                case "MON-004":
                    BuildPaleLurker(parent);
                    break;
                case "MON-005":
                    BuildCandleWisp(parent);
                    break;
                default:
                    BuildUnknownMonster(parent);
                    break;
            }
        }

        public void Dispose()
        {
            foreach (var material in materialsByColor.Values)
                Destroy(material);
            materialsByColor.Clear();
            foreach (var mesh in new[] { box, cylinder, cone, taperedCone, star, ball, gem })
                Destroy(mesh);
        }

        /// <summary>A coloured copy of the settings' material, shared by every shape of that colour.</summary>
        public Material MaterialOf(Color color)
        {
            if (!materialsByColor.TryGetValue(color, out var material))
            {
                material = new Material(boardViewSettings.shapeMaterial) { color = color };
                materialsByColor.Add(color, material);
            }

            return material;
        }

        public void AddBox(Transform parent, string name, Color color, Vector3 position, Vector3 size) =>
            Add(parent, name, box, color, position, size);

        public void AddDisc(Transform parent, string name, Color color, Vector3 position, Vector3 size) =>
            Add(parent, name, cylinder, color, position, size);

        private void BuildGravehound(Transform parent)
        {
            var hide = new Color32(0x8C, 0x84, 0x74, 0xFF);
            var dark = new Color32(0x4A, 0x44, 0x3E, 0xFF);
            Add(parent, "Body", box, hide, At(0f, 0.45f, -0.1f), new Vector3(0.52f, 0.42f, 1f));
            for (var leg = 0; leg < 4; leg++)
                Add(parent, "Leg", box, dark, At(leg % 2 == 0 ? -0.18f : 0.18f, 0f, leg < 2 ? -0.48f : 0.28f),
                    new Vector3(0.14f, 0.47f, 0.14f));
            Add(parent, "Head", box, hide, At(0f, 0.7f, 0.5f), new Vector3(0.42f, 0.36f, 0.4f));
            Add(parent, "Snout", box, dark, At(0f, 0.72f, 0.76f), new Vector3(0.24f, 0.18f, 0.22f));
            Add(parent, "Ear", cone, dark, At(-0.13f, 1.04f, 0.48f), new Vector3(0.18f, 0.3f, 0.18f));
            Add(parent, "Ear", cone, dark, At(0.13f, 1.04f, 0.48f), new Vector3(0.18f, 0.3f, 0.18f));
        }

        private void BuildBarrowWarden(Transform parent)
        {
            var stone = new Color32(0x6C, 0x6A, 0x62, 0xFF);
            var moss = new Color32(0x55, 0x6B, 0x5A, 0xFF);
            Add(parent, "Body", box, moss, At(0f, 0f, 0f), new Vector3(0.7f, 1f, 0.5f));
            Add(parent, "Head", box, moss, At(0f, 1f, 0f), new Vector3(0.46f, 0.4f, 0.4f));
            Add(parent, "Arm", box, moss, At(-0.47f, 0.2f, 0.05f), new Vector3(0.22f, 0.8f, 0.32f));
            Add(parent, "Arm", box, moss, At(0.47f, 0.2f, 0.05f), new Vector3(0.22f, 0.8f, 0.32f));
            Add(parent, "Shield", box, stone, At(-0.12f, 0.08f, 0.34f), new Vector3(0.6f, 0.82f, 0.16f));
        }

        private void BuildHollowOwl(Transform parent)
        {
            var feather = new Color32(0xB3, 0x99, 0x6E, 0xFF);
            var wing = new Color32(0x7A, 0x66, 0x49, 0xFF);
            var dark = new Color32(0x2C, 0x26, 0x2C, 0xFF);
            Add(parent, "Perch", cylinder, dark, At(0f, 0f, 0f), new Vector3(0.2f, 0.7f, 0.2f));
            Add(parent, "Body", ball, feather, At(0f, 1.05f, 0f), new Vector3(0.8f, 0.85f, 0.75f));
            Add(parent, "Wing", box, wing, At(-0.45f, 0.75f, -0.05f), new Vector3(0.1f, 0.6f, 0.4f));
            Add(parent, "Wing", box, wing, At(0.45f, 0.75f, -0.05f), new Vector3(0.1f, 0.6f, 0.4f));
            Add(parent, "Tuft", cone, feather, At(-0.2f, 1.36f, 0f), new Vector3(0.18f, 0.32f, 0.18f));
            Add(parent, "Tuft", cone, feather, At(0.2f, 1.36f, 0f), new Vector3(0.18f, 0.32f, 0.18f));
            Add(parent, "Eye", ball, dark, At(-0.15f, 1.15f, 0.35f), Vector3.one * 0.2f);
            Add(parent, "Eye", ball, dark, At(0.15f, 1.15f, 0.35f), Vector3.one * 0.2f);
        }

        private void BuildPaleLurker(Transform parent)
        {
            var pale = new Color32(0xB9, 0xB7, 0xBE, 0xFF);
            Add(parent, "Body", taperedCone, pale, At(0f, 0f, 0f), new Vector3(0.75f, 1.45f, 0.6f));
            Add(parent, "Head", ball, pale, At(0f, 1.6f, 0.08f), Vector3.one * 0.4f);
            Add(parent, "Eye", gem, new Color32(0x8D, 0x5C, 0xC4, 0xFF), At(0.1f, 1.64f, 0.28f),
                Vector3.one * 0.13f);
            Add(parent, "Upper arm", box, pale, At(-0.35f, 1.08f, 0.05f), new Vector3(0.6f, 0.09f, 0.09f));
            Add(parent, "Forearm", box, pale, At(-0.66f, 0.68f, 0.05f), new Vector3(0.09f, 0.49f, 0.09f));
        }

        private void BuildCandleWisp(Transform parent)
        {
            Add(parent, "Holder", cylinder, new Color32(0x74, 0x5C, 0x3C, 0xFF), At(0f, 0f, 0f),
                new Vector3(0.66f, 0.18f, 0.66f));
            Add(parent, "Candle", cylinder, new Color32(0xC9, 0xC2, 0xAE, 0xFF), At(0f, 0.18f, 0f),
                new Vector3(0.3f, 0.65f, 0.3f));
            Add(parent, "Flame", gem, new Color32(0x45, 0xC9, 0xB5, 0xFF), At(0f, 1.08f, 0f),
                new Vector3(0.5f, 0.55f, 0.5f));
        }

        /// <summary>For a monster added to the sheet before it has a silhouette of its own.</summary>
        private void BuildUnknownMonster(Transform parent)
        {
            var grey = new Color32(0x8A, 0x8A, 0x8A, 0xFF);
            Add(parent, "Body", cylinder, grey, At(0f, 0f, 0f), new Vector3(0.6f, 0.9f, 0.6f));
            Add(parent, "Head", ball, grey, At(0f, 1.15f, 0f), Vector3.one * 0.5f);
        }

        /// <summary>A position measured from the top of the base.</summary>
        private static Vector3 At(float x, float height, float z) => new Vector3(x, BaseHeight + height, z);

        private void Add(Transform parent, string name, Mesh mesh, Color color, Vector3 position, Vector3 size)
        {
            var shape = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            shape.transform.SetParent(parent, false);
            shape.transform.localPosition = position;
            shape.transform.localScale = size;
            shape.GetComponent<MeshFilter>().sharedMesh = mesh;
            shape.GetComponent<MeshRenderer>().sharedMaterial = MaterialOf(color);
        }

        private static void Destroy(Object unityObject)
        {
            if (Application.isPlaying)
                Object.Destroy(unityObject);
            else
                Object.DestroyImmediate(unityObject);
        }
    }
}

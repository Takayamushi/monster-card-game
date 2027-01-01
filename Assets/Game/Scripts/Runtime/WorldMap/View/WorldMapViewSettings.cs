using UnityEngine;

namespace Game.WorldMap.View
{
    /// <summary>
    /// How the world map looks. Edit the asset in the Inspector: the shown area applies while the game runs, the rest
    /// when the map is next shown.
    /// </summary>
    public class WorldMapViewSettings : ScriptableObject
    {
        [Header("Camera")]
        [Tooltip("The area around the middle that the screen always shows, in metres. It is 4:3")]
        public Vector2 alwaysShownArea = new Vector2(14.4f, 10.8f);

        [Tooltip("The unlit material every flat shape is a coloured copy of")]
        public Material shapeMaterial;

        [Header("Travel")]
        [Range(0.2f, 5f), Tooltip("In metres a second: 1.1 is 110 pixels a second on a 1920 by 1080 screen")]
        public float walkingSpeed = 1.1f;

        [Range(0.5f, 2f), Tooltip("1 is 34 by 40 pixels on a 1920 by 1080 screen")]
        public float arrowSize = 1f;

        [Header("Paths")]
        [Range(0.05f, 1f)] public float pathWidth = 0.24f;
        [Range(0.05f, 1f)] public float pathEdgeWidth = 0.34f;
        public Color pathColor = new Color32(0xB9, 0xAE, 0x97, 0xFF);
        public Color pathEdgeColor = new Color32(0x23, 0x26, 0x3A, 0xFF);

        [Header("Nodes and gate")]
        public Color outlineColor = new Color32(0x17, 0x19, 0x2B, 0xFF);
        public Color lightColor = new Color32(0xFD, 0xF4, 0xDC, 0xFF);
        public Color zoneNodeColor = new Color32(0xB0, 0xC4, 0xE0, 0xFF);
        public Color gatePostColor = new Color32(0x8D, 0x89, 0x9C, 0xFF);
        public Color gateRoofColor = new Color32(0x6A, 0x66, 0x78, 0xFF);
        public Color gateDoorColor = new Color32(0x4A, 0x3B, 0x36, 0xFF);

        [Header("Land")]
        public Color landColor = new Color32(0x3B, 0x41, 0x50, 0xFF);
        public Color forestLandColor = new Color32(0x2F, 0x3B, 0x42, 0xFF);
        public Color eastLandColor = new Color32(0x4A, 0x46, 0x56, 0xFF);
        public Color southLandColor = new Color32(0x34, 0x3A, 0x4A, 0xFF);
        public Color hillColor = new Color32(0x5A, 0x55, 0x67, 0xFF);
        public Color forestTreeColor = new Color32(0x4B, 0x64, 0x60, 0xFF);
        public Color forestTreeEdgeColor = new Color32(0x1F, 0x2A, 0x30, 0xFF);
        public Color eastTreeColor = new Color32(0x5F, 0x5B, 0x6D, 0xFF);
        public Color eastTreeEdgeColor = new Color32(0x2B, 0x28, 0x38, 0xFF);
        public Color mountainColor = new Color32(0x6A, 0x66, 0x78, 0xFF);
        public Color mountainShadeColor = new Color32(0x56, 0x52, 0x66, 0xFF);
        public Color mountainEdgeColor = new Color32(0x23, 0x26, 0x3A, 0xFF);
        public Color standingStoneColor = new Color32(0x96, 0x93, 0xA3, 0xFF);

        [Header("Hero")]
        public Color heroBaseColor = new Color32(0xB0, 0xC4, 0xE0, 0xFF);
        public Color heroRobeColor = new Color32(0x6B, 0x55, 0x86, 0xFF);
        public Color heroFaceColor = new Color32(0xE3, 0xD6, 0xC4, 0xFF);
        public Color heroHatColor = new Color32(0x3F, 0x33, 0x54, 0xFF);
    }
}

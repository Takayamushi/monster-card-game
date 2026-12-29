using UnityEngine;

namespace Game.Combat.View
{
    /// <summary>
    /// How the board looks. Edit the asset in the Inspector: the camera values apply while the game runs, the
    /// colours when the next line-up is shown.
    /// </summary>
    [CreateAssetMenu(menuName = "Game/Board view settings")]
    public class BoardViewSettings : ScriptableObject
    {
        [Header("Camera")]
        [Range(10f, 90f), Tooltip("How far the camera looks down, in degrees")]
        public float cameraPitch = 55f;

        [Range(-90f, 90f), Tooltip("How far the camera is turned towards the last column, in degrees")]
        public float cameraYaw = 30f;

        [Range(5f, 80f), Tooltip("Vertical field of view, in degrees")]
        public float cameraFieldOfView = 30f;

        [Range(10f, 120f), Tooltip("How far the camera is from the middle of the board, in metres")]
        public float cameraDistance = 46f;

        [Range(0f, 1f), Tooltip("Where the middle of the board appears, from the bottom of the screen to the top")]
        public float boardHeightOnScreen = 0.588f;

        [Header("Playback")]
        [Range(0.25f, 4f), Tooltip("How fast moves, attacks and defeats play. 1 is normal speed")]
        public float playbackSpeed = 1f;

        [Range(0.25f, 1f), Tooltip("Times the playback speed when the player chooses Slow")]
        public float slowSpeedMultiplier = 0.5f;

        [Range(1f, 8f), Tooltip("Times the playback speed when the player chooses Fast")]
        public float fastSpeedMultiplier = 2f;

        [Range(1f, 8f), Tooltip("Times the playback speed when the player chooses Very fast")]
        public float veryFastSpeedMultiplier = 4f;

        [Header("Board")]
        [Tooltip("The lit material every plain shape is a coloured copy of")]
        public Material shapeMaterial;

        public Color backgroundColor = new Color32(0x1D, 0x1C, 0x31, 0xFF);
        public Color frameColor = new Color32(0x36, 0x39, 0x4C, 0xFF);
        public Color darkSquareColor = new Color32(0x52, 0x56, 0x69, 0xFF);
        public Color lightSquareColor = new Color32(0x60, 0x64, 0x76, 0xFF);

        [Header("Monster preview")]
        public Color previewLineColor = new Color32(0xFD, 0xF4, 0xDC, 0xFF);
        public Color previewOutlineColor = new Color32(0x1A, 0x1D, 0x2E, 0xFF);

        [Header("Pieces")]
        public Color playerBaseColor = new Color32(0xB0, 0xC4, 0xE0, 0xFF);
        public Color enemyBaseColor = new Color32(0xC4, 0x5C, 0x68, 0xFF);
        public Color playerHeroColor = new Color32(0x6B, 0x55, 0x86, 0xFF);
        public Color enemyHeroColor = new Color32(0x72, 0x2F, 0x3D, 0xFF);
    }
}

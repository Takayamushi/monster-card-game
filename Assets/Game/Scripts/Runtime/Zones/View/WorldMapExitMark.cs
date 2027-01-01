using UnityEngine;

namespace Game.Zones.View
{
    /// <summary>The banner at a way that leads to the world map. The way's name is shown above it.</summary>
    public class WorldMapExitMark : MonoBehaviour
    {
        [Tooltip("How high above this object the name sits, in metres")]
        [SerializeField, Min(0f)] private float nameHeight = 6.9f;

        /// <summary>The middle of the name's underside.</summary>
        public Vector3 NamePosition => transform.position + Vector3.up * nameHeight;
    }
}

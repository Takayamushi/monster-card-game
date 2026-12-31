using UnityEngine;

namespace Game.Zones.View
{
    /// <summary>
    /// A place in a room prefab that a later task puts content on. Move it in the prefab to move the content. It shows
    /// as a coloured ball in the Scene view only.
    /// </summary>
    public class RoomMarker : MonoBehaviour
    {
        private const float GizmoRadius = 0.6f;

        public RoomMarkerType markerType;

        [Tooltip("Which person, fight, puzzle, chest or checkpoint: a fight has the ID of its Encounter")]
        public string id;

        [Tooltip("Only for an exit")]
        public RoomExitSide exitSide;

        private void OnDrawGizmos()
        {
            Gizmos.color = markerType switch
            {
                RoomMarkerType.Exit => Color.cyan,
                RoomMarkerType.Person => Color.green,
                RoomMarkerType.Fight => Color.red,
                RoomMarkerType.Puzzle => Color.magenta,
                RoomMarkerType.Chest => Color.yellow,
                _ => Color.white
            };
            Gizmos.DrawWireSphere(transform.position + Vector3.up * GizmoRadius, GizmoRadius);
        }
    }
}

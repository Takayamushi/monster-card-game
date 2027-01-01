using System;
using UnityEngine;

namespace Game.Zones
{
    /// <summary>One room of a zone.</summary>
    [Serializable]
    public class ZoneRoom
    {
        /// <summary>How close to the edge counts as walking off it, and how far to either side of the path.</summary>
        private const float ExitDepth = 1.2f;

        private const float ExitHalfWidth = 3f;

        public string id;
        public string displayName;
        public GameObject prefab;

        /// <summary>In metres, from west to east and from south to north, centred on the room's origin.</summary>
        public Vector2 size = new Vector2(40f, 28f);

        /// <summary>
        /// Whether a position, in metres from the room's middle with y north, is at the end of the path on that side.
        /// </summary>
        public bool IsWalkingOff(RoomExitSide side, Vector2 position)
        {
            var isAcross = side == RoomExitSide.East || side == RoomExitSide.West;
            var isPositive = side == RoomExitSide.East || side == RoomExitSide.North;
            var towards = (isAcross ? position.x : position.y) * (isPositive ? 1f : -1f);
            var aside = Mathf.Abs(isAcross ? position.y : position.x);
            var halfLength = (isAcross ? size.x : size.y) * 0.5f;
            return towards >= halfLength - ExitDepth && aside <= ExitHalfWidth;
        }
    }
}

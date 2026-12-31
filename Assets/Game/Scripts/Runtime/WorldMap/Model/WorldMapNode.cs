using System;
using UnityEngine;

namespace Game.WorldMap
{
    /// <summary>One node of the world map.</summary>
    [Serializable]
    public class WorldMapNode
    {
        public string id;
        public string displayName;
        public WorldMapNodeType nodeType;

        [Tooltip("In metres from the middle of the map, x to the right and y up")]
        public Vector2 position;

        [Tooltip("Where the name is, from the node")]
        public Vector2 nameOffset;

        public WorldMapNameSide nameSide;
    }
}

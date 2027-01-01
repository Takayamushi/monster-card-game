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

        [Tooltip("What the button above the hero says here. Empty for a node with nothing to do")]
        public string buttonText;

        [Tooltip("The first line of the message the button shows")]
        public string messageTitle;

        [Tooltip("The second line of that message")]
        public string messageText;
    }
}

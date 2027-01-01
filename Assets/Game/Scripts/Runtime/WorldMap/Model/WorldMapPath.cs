using System;
using UnityEngine;

namespace Game.WorldMap
{
    /// <summary>A path between two nodes, drawn as one or more cubic curves.</summary>
    [Serializable]
    public class WorldMapPath
    {
        public string fromNodeId;
        public string toNodeId;

        [Tooltip("The points between the two nodes: two handles for the first curve, then for each further curve "
                 + "the point where it starts and its two handles")]
        public Vector2[] curvePoints;

        [Tooltip("A closed gate blocks this path")]
        public bool isBehindGate;
    }
}

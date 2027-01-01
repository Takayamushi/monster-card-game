using UnityEngine;

namespace Game.WorldMap
{
    /// <summary>A way the hero can go from where they stand: along a path, forwards or back.</summary>
    public class WorldMapExit
    {
        public WorldMapExit(WorldMapPath path, bool isForward, Vector2 direction)
        {
            Path = path;
            IsForward = isForward;
            Direction = direction;
        }

        public WorldMapPath Path { get; }

        /// <summary>True when it leads towards the path's second node.</summary>
        public bool IsForward { get; }

        /// <summary>The way the path leaves the hero's place, of length 1.</summary>
        public Vector2 Direction { get; }

        /// <summary>The node it leads to.</summary>
        public string DestinationNodeId => IsForward ? Path.toNodeId : Path.fromNodeId;
    }
}

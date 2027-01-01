using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Game.WorldMap
{
    /// <summary>
    /// The world map: its nodes, the paths between them and where the game starts. Edited in Unity, not in the
    /// balancing sheet.
    /// </summary>
    public class WorldMapDefinition : ScriptableObject
    {
        private const int StepsPerCurve = 40;

        public string startNodeId;
        public WorldMapNode[] nodes;
        public WorldMapPath[] paths;

        public WorldMapNode FindNode(string nodeId) => nodes.FirstOrDefault(node => node.id == nodeId);

        /// <summary>The line of a path, from its first node to its second.</summary>
        public List<Vector2> PathPoints(WorldMapPath path) => WorldMapCurve.Sample(
            FindNode(path.fromNodeId).position, path.curvePoints, FindNode(path.toNodeId).position, StepsPerCurve);

        /// <summary>The nodes that can be reached from the start. A closed gate blocks its path.</summary>
        public HashSet<string> ReachableNodeIds(bool isGateOpen)
        {
            var reachable = new HashSet<string>();
            var waiting = new Stack<string>();
            waiting.Push(startNodeId);
            while (waiting.Count > 0)
            {
                var nodeId = waiting.Pop();
                if (!reachable.Add(nodeId))
                    continue;
                foreach (var path in paths.Where(path => isGateOpen || !path.isBehindGate))
                {
                    if (path.fromNodeId == nodeId)
                        waiting.Push(path.toNodeId);
                    else if (path.toNodeId == nodeId)
                        waiting.Push(path.fromNodeId);
                }
            }

            return reachable;
        }
    }
}

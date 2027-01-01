using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Game.WorldMap
{
    /// <summary>
    /// Where the hero is on the map, which paths they can take and what a held direction does. It knows nothing of
    /// the inputs or the screen.
    /// </summary>
    public class WorldMapTravel
    {
        /// <summary>A path is taken from a standstill when the held direction is no further from it than this.</summary>
        private const float ChooseAngle = 60f;

        /// <summary>While walking, the held direction is looked at again only when it has changed by more.</summary>
        private const float ChangeAngle = 45f;

        /// <summary>The hero turns round only when the new direction is further from the way they walk.</summary>
        private const float TurnRoundAngle = 110f;

        /// <summary>How far along a path its direction is judged, about where its arrow is drawn.</summary>
        private const float LookAhead = 0.78f;

        /// <summary>How far ahead the way the hero walks is judged.</summary>
        private const float HeadingLookAhead = 0.3f;

        private readonly WorldMapDefinition worldMap;
        private readonly Dictionary<WorldMapPath, List<Vector2>> points =
            new Dictionary<WorldMapPath, List<Vector2>>();

        private readonly Dictionary<WorldMapPath, float> lengths = new Dictionary<WorldMapPath, float>();

        private WorldMapPath path;

        /// <summary>How far along the path the hero is, from its first node.</summary>
        private float distance;

        private bool isForward;
        private bool isWalking;
        private bool mustRelease;

        /// <summary>The direction that was held when the way was last chosen.</summary>
        private Vector2 chosenDirection;

        public WorldMapTravel(WorldMapDefinition worldMap, string startNodeId)
        {
            this.worldMap = worldMap;
            foreach (var mapPath in worldMap.paths)
            {
                points[mapPath] = worldMap.PathPoints(mapPath);
                lengths[mapPath] = LengthOf(points[mapPath]);
            }

            NodeId = startNodeId;
            Position = worldMap.FindNode(startNodeId).position;
        }

        public bool IsGateOpen { get; set; }

        /// <summary>The node the hero stands on, or null on a path.</summary>
        public string NodeId { get; private set; }

        public WorldMapNode Node => NodeId == null ? null : worldMap.FindNode(NodeId);

        /// <summary>The node whose button is offered: one with something to do, and not an open gate.</summary>
        public WorldMapNode ActionNode
        {
            get
            {
                var node = Node;
                if (node == null || string.IsNullOrEmpty(node.buttonText))
                    return null;
                return node.nodeType == WorldMapNodeType.Gate && IsGateOpen ? null : node;
            }
        }

        public Vector2 Position { get; private set; }

        /// <summary>The ways open from here. A closed gate's path is not one of them.</summary>
        public IReadOnlyList<WorldMapExit> Exits() => AllExits().Where(exit => !IsClosed(exit.Path)).ToList();

        /// <summary>The point a distance along an exit, and the direction of the path there.</summary>
        public (Vector2 point, Vector2 direction) AlongExit(WorldMapExit exit, float ahead)
        {
            var start = NodeId == null ? distance : exit.IsForward ? 0f : Length(exit.Path);
            var there = Mathf.Clamp(start + (exit.IsForward ? ahead : -ahead), 0f, Length(exit.Path));
            var point = PointAt(exit.Path, there);
            var behind = PointAt(exit.Path, there + (exit.IsForward ? -0.05f : 0.05f));
            var direction = point - behind;
            return (point, direction.sqrMagnitude > 0f ? direction.normalized : exit.Direction);
        }

        /// <summary>
        /// Does what holding a direction for long enough to cover this length does. No direction means it was
        /// released, which stops the hero. The hero never passes a node, and stays on it until the release.
        /// </summary>
        /// <returns>True when the direction pushes at the closed gate.</returns>
        public bool Walk(Vector2 heldDirection, float length)
        {
            if (heldDirection == Vector2.zero)
            {
                isWalking = false;
                mustRelease = false;
                return false;
            }

            if (mustRelease || length <= 0f)
                return false;

            if (!isWalking)
            {
                var exit = Closest(AllExits(), heldDirection);
                if (exit == null || Vector2.Angle(exit.Direction, heldDirection) > ChooseAngle)
                    return false;
                if (IsClosed(exit.Path))
                    return true;

                Take(exit);
                chosenDirection = heldDirection;
                isWalking = true;
            }
            else if (Vector2.Angle(chosenDirection, heldDirection) > ChangeAngle)
            {
                if (Vector2.Angle(Heading(), heldDirection) > TurnRoundAngle)
                    isForward = !isForward;
                chosenDirection = heldDirection;
            }

            Advance(length);
            return false;
        }

        private IEnumerable<WorldMapExit> AllExits()
        {
            if (NodeId == null)
            {
                yield return ExitFrom(path, true, distance);
                yield return ExitFrom(path, false, distance);
                yield break;
            }

            foreach (var mapPath in worldMap.paths)
            {
                if (mapPath.fromNodeId == NodeId)
                    yield return ExitFrom(mapPath, true, 0f);
                else if (mapPath.toNodeId == NodeId)
                    yield return ExitFrom(mapPath, false, Length(mapPath));
            }
        }

        private WorldMapExit ExitFrom(WorldMapPath mapPath, bool forward, float start)
        {
            var ahead = PointAt(mapPath, start + (forward ? LookAhead : -LookAhead));
            return new WorldMapExit(mapPath, forward, (ahead - PointAt(mapPath, start)).normalized);
        }

        private static WorldMapExit Closest(IEnumerable<WorldMapExit> exits, Vector2 direction) =>
            exits.OrderBy(exit => Vector2.Angle(exit.Direction, direction)).FirstOrDefault();

        private bool IsClosed(WorldMapPath mapPath) => mapPath.isBehindGate && !IsGateOpen;

        private void Take(WorldMapExit exit)
        {
            if (NodeId != null)
            {
                path = exit.Path;
                distance = exit.IsForward ? 0f : Length(path);
                NodeId = null;
            }

            isForward = exit.IsForward;
        }

        private Vector2 Heading()
        {
            var ahead = Mathf.Clamp(distance + (isForward ? HeadingLookAhead : -HeadingLookAhead), 0f, Length(path));
            var direction = PointAt(path, ahead) - Position;
            return direction.normalized;
        }

        private void Advance(float length)
        {
            var pathLength = Length(path);
            distance = Mathf.Clamp(distance + (isForward ? length : -length), 0f, pathLength);
            if (isForward && distance >= pathLength)
                Arrive(path.toNodeId);
            else if (!isForward && distance <= 0f)
                Arrive(path.fromNodeId);
            else
                Position = PointAt(path, distance);
        }

        private void Arrive(string nodeId)
        {
            NodeId = nodeId;
            Position = worldMap.FindNode(nodeId).position;
            isWalking = false;
            mustRelease = true;
        }

        private float Length(WorldMapPath mapPath) => lengths[mapPath];

        private static float LengthOf(IReadOnlyList<Vector2> line)
        {
            var length = 0f;
            for (var index = 1; index < line.Count; index++)
                length += Vector2.Distance(line[index - 1], line[index]);
            return length;
        }

        private Vector2 PointAt(WorldMapPath mapPath, float along) =>
            WorldMapCurve.PointAt(points[mapPath], along / Length(mapPath));
    }
}

using UnityEngine;
using UnityEngine.AI;

namespace Game.Zones.View
{
    /// <summary>
    /// Moves the hero over the walkable ground: steered in a direction, sliding along what is in the way, or along the
    /// path to a spot.
    /// </summary>
    public class ZoneHeroView : MonoBehaviour
    {
        /// <summary>How far from a position the walkable ground is looked for, in metres.</summary>
        private const float GroundReach = 2f;

        /// <summary>How far from a spot that cannot be walked on the nearest ground is looked for.</summary>
        private const float SpotReach = 30f;

        /// <summary>The turns tried, in degrees, when the way straight ahead is blocked.</summary>
        private static readonly float[] SlideAngles = { 15f, 30f, 45f, 60f, 70f };

        private Vector3[] corners = new Vector3[0];
        private int nextCorner;

        /// <summary>Whether it is on its way to a spot.</summary>
        public bool IsWalkingToSpot => nextCorner < corners.Length;

        /// <summary>The end of the walk to a spot: the spot itself, or the nearest place that can be reached.</summary>
        public Vector3 Destination { get; private set; }

        /// <summary>Puts the hero on the ground at a position and ends any walk.</summary>
        public void Place(Vector3 position)
        {
            Stop();
            transform.position = NavMesh.SamplePosition(position, out var hit, GroundReach, NavMesh.AllAreas)
                ? hit.position
                : position;
        }

        public void Stop()
        {
            corners = new Vector3[0];
            nextCorner = 0;
        }

        /// <summary>Walks a distance in a direction, with y north. It ends a walk to a spot.</summary>
        public void Steer(Vector2 direction, float distance)
        {
            Stop();
            var offset = new Vector3(direction.x, 0f, direction.y).normalized * distance;
            if (TryMove(offset))
                return;

            // The smallest turn that is free, made shorter so that it is as fast as sliding along the obstacle.
            foreach (var angle in SlideAngles)
            {
                var length = Mathf.Cos(angle * Mathf.Deg2Rad);
                if (TryMove(Quaternion.Euler(0f, angle, 0f) * offset * length)
                    || TryMove(Quaternion.Euler(0f, -angle, 0f) * offset * length))
                    return;
            }

            // Up to the obstacle.
            if (NavMesh.Raycast(transform.position, transform.position + offset, out var hit, NavMesh.AllAreas))
                MoveToGround(hit.position);
        }

        /// <summary>Sets off for a spot, or for the nearest place to it that can be reached.</summary>
        public void WalkTo(Vector3 spot)
        {
            if (!NavMesh.SamplePosition(spot, out var target, SpotReach, NavMesh.AllAreas))
                return;

            var path = new NavMeshPath();
            if (!NavMesh.CalculatePath(transform.position, target.position, NavMesh.AllAreas, path)
                || path.corners.Length < 2)
                return;

            corners = path.corners;
            nextCorner = 1;
            Destination = corners[corners.Length - 1];
        }

        /// <summary>Follows the walk to a spot for a distance.</summary>
        public void Advance(float distance)
        {
            var position = transform.position;
            while (distance > 0f && IsWalkingToSpot)
            {
                var toCorner = corners[nextCorner] - position;
                toCorner.y = 0f;
                var length = toCorner.magnitude;
                if (length <= distance)
                {
                    position = corners[nextCorner];
                    distance -= length;
                    nextCorner++;
                }
                else
                {
                    position += toCorner / length * distance;
                    distance = 0f;
                }
            }

            MoveToGround(position);
        }

        private bool TryMove(Vector3 offset)
        {
            var target = transform.position + offset;
            if (NavMesh.Raycast(transform.position, target, out _, NavMesh.AllAreas))
                return false;
            MoveToGround(target);
            return true;
        }

        /// <summary>Takes the height of the ground there.</summary>
        private void MoveToGround(Vector3 position)
        {
            if (NavMesh.SamplePosition(position, out var hit, GroundReach, NavMesh.AllAreas))
                position.y = hit.position.y;
            transform.position = position;
        }
    }
}

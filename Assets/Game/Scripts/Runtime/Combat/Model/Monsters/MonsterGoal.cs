using UnityEngine;

namespace Game.Combat
{
    /// <summary>Who a behaviour goes for, and the square it wants to end its walk on this turn.</summary>
    internal class MonsterGoal
    {
        internal MonsterGoal(Piece target, Vector2Int destination)
        {
            Target = target;
            Destination = destination;
        }

        /// <summary>An opponent to attack or an ally to heal. It can still be out of range. Null for neither.</summary>
        internal Piece Target { get; }

        internal Vector2Int Destination { get; }
    }
}

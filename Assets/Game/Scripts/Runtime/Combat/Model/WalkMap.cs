using System.Collections.Generic;
using UnityEngine;

namespace Game.Combat
{
    /// <summary>The squares found by walking outwards from one square, with the shortest path to each.</summary>
    internal class WalkMap
    {
        private readonly List<Vector2Int> squares = new List<Vector2Int>();
        private readonly Dictionary<Vector2Int, Vector2Int> previousSquares = new Dictionary<Vector2Int, Vector2Int>();
        private readonly Vector2Int startSquare;

        internal WalkMap(Vector2Int startSquare)
        {
            this.startSquare = startSquare;
            Add(startSquare, startSquare);
        }

        /// <summary>Fewest steps first, so the start square is the first. The order is always the same.</summary>
        internal IReadOnlyList<Vector2Int> Squares => squares;

        internal bool Contains(Vector2Int square) => previousSquares.ContainsKey(square);

        internal int StepsTo(Vector2Int square) => PathTo(square).Count - 1;

        /// <summary>Every square from the start to this one, both included.</summary>
        internal IReadOnlyList<Vector2Int> PathTo(Vector2Int square)
        {
            var path = new List<Vector2Int> { square };
            while (path[path.Count - 1] != startSquare)
                path.Add(previousSquares[path[path.Count - 1]]);
            path.Reverse();
            return path;
        }

        /// <summary>The square in the fewest steps from where the target is at most this far away.</summary>
        internal bool TryFindSquareNear(Vector2Int targetSquare, int distanceToReach, out Vector2Int nearSquare)
        {
            foreach (var square in squares)
            {
                if (CombatGrid.Distance(square, targetSquare) > distanceToReach)
                    continue;
                nearSquare = square;
                return true;
            }

            nearSquare = default;
            return false;
        }

        internal void Add(Vector2Int square, Vector2Int previousSquare)
        {
            squares.Add(square);
            previousSquares.Add(square, previousSquare);
        }
    }
}

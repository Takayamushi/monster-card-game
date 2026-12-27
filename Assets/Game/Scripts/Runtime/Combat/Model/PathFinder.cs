using System.Collections.Generic;
using UnityEngine;

namespace Game.Combat
{
    /// <summary>
    /// Where a piece can walk. A walk goes through the sides of squares and never through a piece. Of several
    /// equally short paths, the same one is always found.
    /// </summary>
    public static class PathFinder
    {
        /// <summary>The squares the piece can stop on with one move, nearest first.</summary>
        public static IReadOnlyList<Vector2Int> ReachableSquares(CombatGrid grid, Piece piece)
        {
            var reachableSquares = new List<Vector2Int>();
            Walk(grid, piece, reachableSquares);
            return reachableSquares;
        }

        /// <summary>
        /// The squares from where the piece stands to the destination, both included. Null when the piece cannot
        /// get there with one move.
        /// </summary>
        public static IReadOnlyList<Vector2Int> ShortestPath(CombatGrid grid, Piece piece, Vector2Int destination)
        {
            var previousSquares = Walk(grid, piece, new List<Vector2Int>());
            if (destination == piece.Square || !previousSquares.ContainsKey(destination))
                return null;

            var path = new List<Vector2Int> { destination };
            while (path[path.Count - 1] != piece.Square)
                path.Add(previousSquares[path[path.Count - 1]]);
            path.Reverse();
            return path;
        }

        /// <summary>Walks outwards one step at a time. Returns, for each square found, the square before it.</summary>
        private static Dictionary<Vector2Int, Vector2Int> Walk(CombatGrid grid, Piece piece,
            List<Vector2Int> reachableSquares)
        {
            var previousSquares = new Dictionary<Vector2Int, Vector2Int> { { piece.Square, piece.Square } };
            var edge = new List<Vector2Int> { piece.Square };
            for (var step = 0; step < piece.MoveDistance && edge.Count > 0; step++)
            {
                var nextEdge = new List<Vector2Int>();
                foreach (var square in edge)
                {
                    foreach (var neighbour in grid.Neighbours(square))
                    {
                        if (!grid.IsFree(neighbour) || previousSquares.ContainsKey(neighbour))
                            continue;
                        previousSquares.Add(neighbour, square);
                        nextEdge.Add(neighbour);
                        reachableSquares.Add(neighbour);
                    }
                }

                edge = nextEdge;
            }

            return previousSquares;
        }
    }
}

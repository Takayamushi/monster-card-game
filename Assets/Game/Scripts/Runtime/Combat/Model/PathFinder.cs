using System.Collections.Generic;
using System.Linq;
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
        public static IReadOnlyList<Vector2Int> ReachableSquares(CombatGrid grid, Piece piece) =>
            Explore(grid, piece.Square, piece.MoveDistance).Squares.Skip(1).ToList();

        /// <summary>
        /// The squares from where the piece stands to the destination, both included. Null when the piece cannot
        /// get there with one move.
        /// </summary>
        public static IReadOnlyList<Vector2Int> ShortestPath(CombatGrid grid, Piece piece, Vector2Int destination)
        {
            var walkMap = Explore(grid, piece.Square, piece.MoveDistance);
            return destination == piece.Square || !walkMap.Contains(destination) ? null : walkMap.PathTo(destination);
        }

        /// <summary>Walks outwards from a square, one step at a time, for at most this many steps.</summary>
        internal static WalkMap Explore(CombatGrid grid, Vector2Int startSquare, int maximumSteps)
        {
            var walkMap = new WalkMap(startSquare);
            var edge = new List<Vector2Int> { startSquare };
            for (var step = 0; step < maximumSteps && edge.Count > 0; step++)
            {
                var nextEdge = new List<Vector2Int>();
                foreach (var square in edge)
                {
                    foreach (var neighbour in grid.Neighbours(square))
                    {
                        if (!grid.IsFree(neighbour) || walkMap.Contains(neighbour))
                            continue;
                        walkMap.Add(neighbour, square);
                        nextEdge.Add(neighbour);
                    }
                }

                edge = nextEdge;
            }

            return walkMap;
        }
    }
}

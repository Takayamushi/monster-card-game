using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Game.Combat.Controller
{
    /// <summary>Finds the next lit target in a direction. The four directions reach every target.</summary>
    public static class TargetStepper
    {
        /// <summary>
        /// Left and right stay in the row while it has a target that way. Up and down go to the nearest row that has
        /// one. Null when no target lies that way.
        /// </summary>
        public static Vector2Int? Next(IEnumerable<Vector2Int> targetSquares, Vector2Int from, Vector2Int direction)
        {
            var isHorizontal = direction.x != 0;
            var ahead = targetSquares
                .Where(square => (square.x - from.x) * direction.x + (square.y - from.y) * direction.y > 0)
                .OrderBy(square => isHorizontal && square.y != from.y ? 1 : 0)
                .ThenBy(square => isHorizontal ? Math.Abs(square.x - from.x) : Math.Abs(square.y - from.y))
                .ThenBy(square => isHorizontal ? Math.Abs(square.y - from.y) : Math.Abs(square.x - from.x))
                .ToList();
            return ahead.Count == 0 ? (Vector2Int?)null : ahead[0];
        }

        /// <summary>The target with the fewest squares between it and here. Null when there is none.</summary>
        public static Vector2Int? Nearest(IEnumerable<Vector2Int> targetSquares, Vector2Int from)
        {
            var nearest = targetSquares.OrderBy(square => CombatGrid.Distance(from, square)).ToList();
            return nearest.Count == 0 ? (Vector2Int?)null : nearest[0];
        }
    }
}

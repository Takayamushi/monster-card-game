using System;
using System.Collections.Generic;
using Game.Data;
using UnityEngine;

namespace Game.Combat
{
    /// <summary>
    /// Pushes the target away from the hero, through any pieces. A target off the hero's row and column zig-zags:
    /// one step forwards or back, then one across. It stops on the furthest free square of the way.
    /// </summary>
    internal class PushResolver : CardEffectResolver
    {
        internal override ActionRefusal Check(Encounter encounter, AbilityTargets targets, CardEffectEntry entry)
        {
            if (targets.TargetPiece == targets.Hero)
                return ActionRefusal.TargetNotAllowed;
            return PushPath(encounter.Grid, targets, entry.effectAmount) == null
                ? ActionRefusal.TargetCannotBePushed
                : ActionRefusal.None;
        }

        internal override void Apply(Encounter encounter, AbilityTargets targets, CardEffectEntry entry,
            List<CombatResult> combatResults)
        {
            var path = PushPath(encounter.Grid, targets, entry.effectAmount);
            // An earlier effect of the same card can leave nowhere to go.
            if (path == null)
                return;
            PieceMovement.Land(encounter, targets.TargetPiece, path[path.Count - 1],
                new PiecePushedResult(targets.TargetPiece.PieceNumber, path), combatResults);
        }

        /// <summary>The squares from the target to where it stops. Null when it cannot move.</summary>
        private static List<Vector2Int> PushPath(CombatGrid grid, AbilityTargets targets, int pushDistance)
        {
            var square = targets.TargetPiece.Square;
            var offset = square - targets.Hero.Square;
            var forwardStep = new Vector2Int(0, Math.Sign(offset.y));
            var sideStep = new Vector2Int(Math.Sign(offset.x), 0);
            var path = new List<Vector2Int> { square };
            var squaresToLanding = 0;
            for (var step = 0; step < pushDistance; step++)
            {
                if (offset.x == 0)
                    square += forwardStep;
                else if (offset.y == 0)
                    square += sideStep;
                else
                    square += step % 2 == 0 ? forwardStep : sideStep;

                if (!grid.Contains(square))
                    break;
                path.Add(square);
                if (grid.IsFree(square))
                    squaresToLanding = path.Count;
            }

            return squaresToLanding == 0 ? null : path.GetRange(0, squaresToLanding);
        }
    }
}

using System;
using System.Collections.Generic;
using Game.Data;
using SharedEngine.Abilities;
using UnityEngine;

namespace Game.Combat
{
    /// <summary>
    /// Pushes the target away from the hero, through any pieces. A target off the hero's row and column zig-zags:
    /// one step forwards or back, then one across. It stops on the furthest free square of the way.
    /// </summary>
    [SheetScript("Push", UsesAmount = true)]
    public class PushScript : CombatAbilityScript
    {
        internal override ActionRefusal CheckUse(CardAbilityDefinition cardAbility, CombatAbilityContext context)
        {
            if (context.TargetPiece == null)
                return ActionRefusal.PieceNotOnGrid;
            if (context.TargetPiece == context.User)
                return ActionRefusal.TargetNotAllowed;
            return PushPath(context, cardAbility.effectAmount) == null
                ? ActionRefusal.TargetCannotBePushed
                : ActionRefusal.None;
        }

        internal override void Perform(Ability ability, CombatAbilityContext context)
        {
            var path = PushPath(context, ((CardAbilityDefinition)ability.AbilityDefinition).effectAmount);
            PieceMovement.Land(context.Encounter, context.TargetPiece, path[path.Count - 1],
                new PiecePushedResult(context.TargetPiece.PieceNumber, path), context.CombatResults);
        }

        /// <summary>The squares from the target to where it stops. Null when it cannot move.</summary>
        private static List<Vector2Int> PushPath(CombatAbilityContext context, int pushDistance)
        {
            var grid = context.Encounter.Grid;
            var square = context.TargetPiece.Square;
            var offset = square - context.User.Square;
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

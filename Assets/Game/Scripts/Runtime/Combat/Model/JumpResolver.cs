using System.Collections.Generic;
using Game.Data;

namespace Game.Combat
{
    /// <summary>The hero jumps to a free square near them. It is not the hero's move.</summary>
    internal class JumpResolver : CardEffectResolver
    {
        internal override ActionRefusal Check(Encounter encounter, AbilityTargets targets, CardEffectEntry entry)
        {
            if (!encounter.Grid.Contains(targets.TargetSquare))
                return ActionRefusal.SquareOutsideGrid;
            if (CombatGrid.Distance(targets.Hero.Square, targets.TargetSquare) > targets.RangeFromHero)
                return ActionRefusal.TargetOutOfRange;
            return encounter.Grid.IsFree(targets.TargetSquare) ? ActionRefusal.None : ActionRefusal.SquareTaken;
        }

        internal override void Apply(Encounter encounter, AbilityTargets targets, CardEffectEntry entry,
            List<CombatResult> combatResults)
        {
            var from = targets.Hero.Square;
            PieceMovement.Land(encounter, targets.Hero, targets.TargetSquare,
                new PieceJumpedResult(targets.Hero.PieceNumber, from, targets.TargetSquare), combatResults);
        }
    }
}

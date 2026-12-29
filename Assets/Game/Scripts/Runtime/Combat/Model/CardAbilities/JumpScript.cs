using Game.Data;
using SharedEngine.Abilities;

namespace Game.Combat
{
    /// <summary>The hero jumps to a free square near them. It is not the hero's move.</summary>
    [SheetScript("Jump")]
    public class JumpScript : CombatAbilityScript
    {
        internal override bool UsesSquare => true;

        internal override ActionRefusal CheckUse(CardAbilityDefinition cardAbility, CombatAbilityContext context)
        {
            var grid = context.Encounter.Grid;
            if (!grid.Contains(context.TargetSquare))
                return ActionRefusal.SquareOutsideGrid;
            if (CombatGrid.Distance(context.User.Square, context.TargetSquare) > context.Card.RangeFromHero)
                return ActionRefusal.TargetOutOfRange;
            return grid.IsFree(context.TargetSquare) ? ActionRefusal.None : ActionRefusal.SquareTaken;
        }

        internal override void Perform(Ability ability, CombatAbilityContext context)
        {
            var from = context.User.Square;
            PieceMovement.Land(context.Encounter, context.User, context.TargetSquare,
                new PieceJumpedResult(context.User.PieceNumber, from, context.TargetSquare), context.CombatResults);
        }
    }
}

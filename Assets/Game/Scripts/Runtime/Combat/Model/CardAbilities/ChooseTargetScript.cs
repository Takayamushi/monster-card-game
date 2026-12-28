using Game.Data;
using SharedEngine.Abilities;

namespace Game.Combat
{
    /// <summary>Tells a monster which opponent to attack. Its behaviour reads this on its turn.</summary>
    [SheetScript("Choose target", UsesDuration = true)]
    public class ChooseTargetScript : CombatAbilityScript
    {
        internal override ActionRefusal CheckUse(CardAbilityDefinition cardAbility, CombatAbilityContext context)
        {
            if (!(context.TargetPiece is MonsterPiece monsterPiece))
                return ActionRefusal.TargetNotAllowed;
            if (context.ChosenTarget == null || context.ChosenTarget.Side == monsterPiece.Side)
                return ActionRefusal.ChosenTargetNotAllowed;
            return context.Encounter.TurnOrder.CanStillActThisRound(monsterPiece)
                ? ActionRefusal.None
                : ActionRefusal.MonsterCannotActThisTurn;
        }

        internal override void Perform(Ability ability, CombatAbilityContext context)
        {
            var monsterPiece = (MonsterPiece)context.TargetPiece;
            var durationInTurns = ((CardAbilityDefinition)ability.AbilityDefinition).durationInTurns;
            monsterPiece.ChosenTargetPieceNumber = context.ChosenTarget.PieceNumber;
            monsterPiece.TurnsWithChosenTarget = durationInTurns;
            context.CombatResults.Add(new TargetChosenResult(monsterPiece.PieceNumber,
                context.ChosenTarget.PieceNumber, durationInTurns));
        }
    }
}

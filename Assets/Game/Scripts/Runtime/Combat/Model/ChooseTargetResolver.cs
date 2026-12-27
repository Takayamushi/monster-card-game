using System.Collections.Generic;
using Game.Data;

namespace Game.Combat
{
    /// <summary>Tells a monster which opponent to attack. Its behaviour reads this on its turn.</summary>
    internal class ChooseTargetResolver : CardEffectResolver
    {
        internal override ActionRefusal Check(Encounter encounter, AbilityTargets targets, CardEffectEntry entry)
        {
            if (!(targets.TargetPiece is MonsterPiece monsterPiece))
                return ActionRefusal.TargetNotAllowed;
            if (targets.ChosenTarget == null || targets.ChosenTarget.Side == monsterPiece.Side)
                return ActionRefusal.ChosenTargetNotAllowed;
            return encounter.TurnOrder.CanStillActThisRound(monsterPiece)
                ? ActionRefusal.None
                : ActionRefusal.MonsterCannotActThisTurn;
        }

        internal override void Apply(Encounter encounter, AbilityTargets targets, CardEffectEntry entry,
            List<CombatResult> combatResults)
        {
            var monsterPiece = (MonsterPiece)targets.TargetPiece;
            monsterPiece.ChosenTargetPieceNumber = targets.ChosenTarget.PieceNumber;
            monsterPiece.TurnsWithChosenTarget = entry.durationInTurns;
            combatResults.Add(new TargetChosenResult(monsterPiece.PieceNumber, targets.ChosenTarget.PieceNumber,
                entry.durationInTurns));
        }
    }
}

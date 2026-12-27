using System;
using System.Collections.Generic;
using Game.Data;

namespace Game.Combat
{
    /// <summary>Stops a monster from moving on its next turns.</summary>
    internal class HoldResolver : CardEffectResolver
    {
        internal override ActionRefusal Check(Encounter encounter, AbilityTargets targets, CardEffectEntry entry) =>
            targets.TargetPiece is MonsterPiece ? ActionRefusal.None : ActionRefusal.TargetNotAllowed;

        internal override void Apply(Encounter encounter, AbilityTargets targets, CardEffectEntry entry,
            List<CombatResult> combatResults)
        {
            var monsterPiece = (MonsterPiece)targets.TargetPiece;
            monsterPiece.TurnsHeld = Math.Max(monsterPiece.TurnsHeld, entry.durationInTurns);
            combatResults.Add(new PieceHeldResult(monsterPiece.PieceNumber, entry.durationInTurns));
        }
    }
}

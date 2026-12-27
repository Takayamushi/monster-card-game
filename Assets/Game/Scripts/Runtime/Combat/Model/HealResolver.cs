using System;
using System.Collections.Generic;
using Game.Data;

namespace Game.Combat
{
    /// <summary>Gives the target health back, never above its maximum.</summary>
    internal class HealResolver : CardEffectResolver
    {
        internal override ActionRefusal Check(Encounter encounter, AbilityTargets targets, CardEffectEntry entry) =>
            targets.TargetPiece.Health >= targets.TargetPiece.MaximumHealth
                ? ActionRefusal.TargetAtFullHealth
                : ActionRefusal.None;

        internal override void Apply(Encounter encounter, AbilityTargets targets, CardEffectEntry entry,
            List<CombatResult> combatResults)
        {
            var target = targets.TargetPiece;
            var healthRestored = Math.Max(0, Math.Min(entry.effectAmount, target.MaximumHealth - target.Health));
            target.Health += healthRestored;
            combatResults.Add(new PieceHealedResult(target.PieceNumber, healthRestored, target.Health));
        }
    }
}

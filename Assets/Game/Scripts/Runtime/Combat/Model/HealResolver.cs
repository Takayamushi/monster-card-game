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
            List<CombatResult> combatResults) =>
            encounter.HealPiece(targets.TargetPiece, entry.effectAmount, combatResults);
    }
}

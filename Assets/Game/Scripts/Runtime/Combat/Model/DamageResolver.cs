using System.Collections.Generic;
using Game.Data;

namespace Game.Combat
{
    /// <summary>Damages the target.</summary>
    internal class DamageResolver : CardEffectResolver
    {
        internal override void Apply(Encounter encounter, AbilityTargets targets, CardEffectEntry entry,
            List<CombatResult> combatResults) =>
            encounter.DamagePiece(targets.TargetPiece, entry.effectAmount, combatResults);
    }
}

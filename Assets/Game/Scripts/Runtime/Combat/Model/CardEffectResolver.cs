using System.Collections.Generic;
using Game.Data;

namespace Game.Combat
{
    /// <summary>What one kind of one-time effect does on the grid.</summary>
    internal abstract class CardEffectResolver
    {
        /// <summary>Why the effect cannot be used on these targets, or None. Changes nothing.</summary>
        internal virtual ActionRefusal Check(Encounter encounter, AbilityTargets targets, CardEffectEntry entry) =>
            ActionRefusal.None;

        /// <summary>Changes the fight and adds what happened. Only called when the check allows it.</summary>
        internal abstract void Apply(Encounter encounter, AbilityTargets targets, CardEffectEntry entry,
            List<CombatResult> combatResults);
    }
}

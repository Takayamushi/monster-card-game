using System.Collections.Generic;

namespace Game.Combat
{
    /// <summary>
    /// Something a side asks to do. Refers to pieces by number, so the same action also works on a copy of the fight.
    /// Use it through <see cref="Encounter.CheckAction"/> and <see cref="Encounter.PerformAction"/>.
    /// </summary>
    public abstract class CombatAction
    {
        /// <summary>Why the action is not allowed now, or None. Changes nothing.</summary>
        internal abstract ActionRefusal Check(Encounter encounter);

        /// <summary>Changes the fight and adds what happened, in order. Only called when the check allows it.</summary>
        internal abstract void Perform(Encounter encounter, List<CombatResult> combatResults);
    }
}

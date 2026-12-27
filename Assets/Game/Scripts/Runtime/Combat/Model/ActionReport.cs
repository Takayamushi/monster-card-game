using System;
using System.Collections.Generic;

namespace Game.Combat
{
    /// <summary>The answer to an action: why it was refused, or everything that happened, in order.</summary>
    public class ActionReport
    {
        internal ActionReport(ActionRefusal actionRefusal)
        {
            ActionRefusal = actionRefusal;
            CombatResults = Array.Empty<CombatResult>();
        }

        internal ActionReport(List<CombatResult> combatResults)
        {
            ActionRefusal = ActionRefusal.None;
            CombatResults = combatResults.AsReadOnly();
        }

        public ActionRefusal ActionRefusal { get; }

        /// <summary>Empty when the action was refused.</summary>
        public IReadOnlyList<CombatResult> CombatResults { get; }

        public bool IsAllowed => ActionRefusal == ActionRefusal.None;
    }
}

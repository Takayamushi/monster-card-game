using System.Collections.Generic;

namespace Game.Combat
{
    /// <summary>What a monster will do on its next turn if its hero does nothing more.</summary>
    public class MonsterTurnPreview
    {
        internal MonsterTurnPreview(MonsterPlan monsterPlan, List<CombatResult> combatResults)
        {
            MonsterPlan = monsterPlan;
            CombatResults = combatResults.AsReadOnly();
        }

        public MonsterPlan MonsterPlan { get; }

        /// <summary>What will happen, in order. A Watchful opponent can stop the plan before its end.</summary>
        public IReadOnlyList<CombatResult> CombatResults { get; }
    }
}

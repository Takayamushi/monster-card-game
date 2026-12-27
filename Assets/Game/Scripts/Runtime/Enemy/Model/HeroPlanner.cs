using System;
using Game.Combat;
using Game.Data;

namespace Game.Enemy
{
    /// <summary>
    /// Decides what a hero does on its turn, one action at a time. After each action it looks at the grid again.
    /// Nothing is random, so the same fight always gives the same action.
    /// </summary>
    public static class HeroPlanner
    {
        /// <summary>
        /// The next action of the hero whose turn it is, on either side. Ends the turn when nothing useful is left.
        /// Changes nothing.
        /// </summary>
        public static CombatAction ChooseNextAction(Encounter encounter, EnemyAiTemplate enemyAiTemplate)
        {
            if (!(encounter.FindPiece(encounter.TurnOrder.ActivePieceNumber) is HeroPiece hero))
                throw new InvalidOperationException("It is no hero's turn.");

            var outlook = new HeroOutlook(encounter, hero.PieceNumber, enemyAiTemplate);
            foreach (var heroPriorityType in enemyAiTemplate.heroPriorities)
            {
                var combatAction = HeroPriorities.For(heroPriorityType).ChooseAction(outlook);
                if (combatAction != null)
                    return combatAction;
            }

            return new EndHeroTurnAction(hero.PieceNumber);
        }
    }
}

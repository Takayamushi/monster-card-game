using System.Collections.Generic;
using System.Linq;

namespace Game.Combat
{
    /// <summary>Plans a monster's turn and carries it out, in the real fight or in a copy.</summary>
    internal static class MonsterTurn
    {
        internal static MonsterPlan Perform(Encounter encounter, MonsterPiece monster,
            List<CombatResult> combatResults)
        {
            var monsterPlan = MonsterPlanner.Plan(encounter, monster);
            PieceMovement.Walk(encounter, monster, monsterPlan.Path, combatResults);
            // A Watchful opponent can defeat it on the way.
            if (encounter.IsOver || monster.IsDefeated)
                return monsterPlan;

            var target = encounter.FindPiece(monsterPlan.TargetPieceNumber);
            if (monsterPlan.MonsterActType == MonsterActType.Attack)
                encounter.AttackPiece(monster, target, combatResults);
            else if (monsterPlan.MonsterActType == MonsterActType.Heal)
                Heal(encounter, monster, target, combatResults);
            return monsterPlan;
        }

        private static void Heal(Encounter encounter, MonsterPiece monster, Piece target,
            List<CombatResult> combatResults)
        {
            var abilitySystem = monster.AbilityOwner.AbilitySystem;
            var abilityContext = new CombatAbilityContext(encounter, monster, null, target, default, null,
                combatResults);
            foreach (var ability in abilitySystem.Abilities.Where(ability =>
                         ability.AbilityDefinition.abilityEffects.Any(CombatAbilityEffects.Heals)).ToList())
                abilitySystem.Activate(ability, abilityContext);
        }
    }
}

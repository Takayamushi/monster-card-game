using System.Collections.Generic;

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
                encounter.HealPiece(target, monster.HealAmount, combatResults);
            return monsterPlan;
        }
    }
}

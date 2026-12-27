using System.Collections.Generic;
using Game.Data;

namespace Game.Combat
{
    /// <summary>
    /// Plans a monster's turn from the grid as it stands, and changes nothing. The preview and the real turn both use
    /// it. The rules of a new behaviour are added here.
    /// </summary>
    internal static class MonsterPlanner
    {
        private static readonly Dictionary<MonsterBehaviour, BehaviourRules> RulesByBehaviour =
            new Dictionary<MonsterBehaviour, BehaviourRules>
            {
                { MonsterBehaviour.Hunter, new HunterRules() },
                { MonsterBehaviour.Guardian, new GuardianRules() },
                { MonsterBehaviour.Sniper, new SniperRules() },
                { MonsterBehaviour.Stalker, new StalkerRules() },
                { MonsterBehaviour.Supporter, new SupporterRules() }
            };

        internal static bool HasRulesFor(MonsterBehaviour monsterBehaviour) =>
            RulesByBehaviour.ContainsKey(monsterBehaviour);

        internal static MonsterPlan Plan(Encounter encounter, MonsterPiece monster)
        {
            var behaviourRules = FindRules(encounter, monster);
            if (behaviourRules == null)
                return new MonsterPlan(monster.PieceNumber, new[] { monster.Square }, MonsterActType.None, 0);

            var outlook = new MonsterOutlook(encounter, monster);
            var goal = behaviourRules.ChooseGoal(outlook);
            var target = goal.Target != null && outlook.IsInRange(goal.Destination, goal.Target)
                ? goal.Target
                : behaviourRules.ChooseOtherTarget(outlook, goal.Destination);
            return new MonsterPlan(monster.PieceNumber, outlook.WalkThisTurn.PathTo(goal.Destination),
                ActOn(monster, target), target?.PieceNumber ?? 0);
        }

        /// <summary>Null for a monster without a behaviour, which passes its turn. The sheet gives every card one.</summary>
        private static BehaviourRules FindRules(Encounter encounter, MonsterPiece monster)
        {
            var chosenTarget = encounter.FindPiece(monster.ChosenTargetPieceNumber);
            if (chosenTarget != null)
                return new ChosenTargetRules(chosenTarget);
            return monster.Behaviour == null ? null : RulesByBehaviour[monster.Behaviour.monsterBehaviour];
        }

        private static MonsterActType ActOn(MonsterPiece monster, Piece target)
        {
            if (target == null)
                return MonsterActType.None;
            return target.Side == monster.Side ? MonsterActType.Heal : MonsterActType.Attack;
        }
    }
}

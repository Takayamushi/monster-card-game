using System.Linq;
using UnityEngine;

namespace Game.Combat
{
    /// <summary>How one behaviour chooses who to go for and where to stand.</summary>
    internal abstract class BehaviourRules
    {
        internal abstract MonsterGoal ChooseGoal(MonsterOutlook outlook);

        /// <summary>
        /// Who it acts on when its goal is out of range after the walk: the weakest opponent in range, or null.
        /// </summary>
        internal virtual Piece ChooseOtherTarget(MonsterOutlook outlook, Vector2Int square) =>
            TargetOrder.Weakest(outlook.Opponents.Where(opponent => outlook.IsInRange(square, opponent)));

        /// <summary>Goes for a piece by the shortest way, and stops as soon as it is in range.</summary>
        protected static MonsterGoal GoFor(MonsterOutlook outlook, Piece target) =>
            new MonsterGoal(target, outlook.Approach(target, outlook.Monster.AttackRange));
    }
}

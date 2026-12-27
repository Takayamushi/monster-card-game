using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Game.Combat
{
    /// <summary>
    /// Follows the ally that lost the most health and heals it. When it has no support to give, it is a Hunter.
    /// </summary>
    internal class SupporterRules : HunterRules
    {
        internal override MonsterGoal ChooseGoal(MonsterOutlook outlook)
        {
            var mostWoundedAlly = MostWounded(HurtAllies(outlook));
            return mostWoundedAlly == null ? base.ChooseGoal(outlook) : GoFor(outlook, mostWoundedAlly);
        }

        internal override Piece ChooseOtherTarget(MonsterOutlook outlook, Vector2Int square) =>
            MostWounded(HurtAllies(outlook).Where(ally => outlook.IsInRange(square, ally)))
            ?? base.ChooseOtherTarget(outlook, square);

        /// <summary>None when the monster cannot heal.</summary>
        private static IEnumerable<Piece> HurtAllies(MonsterOutlook outlook) =>
            outlook.Allies.Where(ally => outlook.Monster.HealAmount > 0 && ally.LostHealth > 0);

        private static Piece MostWounded(IEnumerable<Piece> allies) =>
            allies.OrderByDescending(ally => ally.LostHealth).ThenByTargetOrder().FirstOrDefault();
    }
}

using System.Linq;

namespace Game.Combat
{
    /// <summary>Goes for the opposing hero, or the monster worth the most points when there is no hero.</summary>
    internal class StalkerRules : BehaviourRules
    {
        internal override MonsterGoal ChooseGoal(MonsterOutlook outlook)
        {
            var opposingHero = outlook.Opponents.FirstOrDefault(opponent => opponent is HeroPiece);
            return GoFor(outlook, opposingHero ?? outlook.Opponents
                .OrderByDescending(opponent => ((MonsterPiece)opponent).MonsterCard.balancePoints)
                .ThenByTargetOrder()
                .First());
        }
    }
}

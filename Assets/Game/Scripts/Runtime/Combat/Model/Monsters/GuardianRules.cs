using System.Linq;

namespace Game.Combat
{
    /// <summary>
    /// Stays next to its hero, and attacks the weakest opponent it can hit from there. Without a hero it is a Hunter.
    /// </summary>
    internal class GuardianRules : HunterRules
    {
        private const int NextToHero = 1;

        internal override MonsterGoal ChooseGoal(MonsterOutlook outlook)
        {
            var hero = outlook.OwnHero;
            if (hero == null)
                return base.ChooseGoal(outlook);

            var guardSquares = outlook.WalkThisTurn.Squares
                .Where(square => CombatGrid.Distance(square, hero.Square) == NextToHero)
                .ToList();
            var target = TargetOrder.Weakest(outlook.Opponents.Where(opponent =>
                guardSquares.Any(square => outlook.IsInRange(square, opponent))));
            return target == null
                ? new MonsterGoal(null, outlook.Approach(hero, NextToHero))
                : new MonsterGoal(target, guardSquares.First(square => outlook.IsInRange(square, target)));
        }
    }
}

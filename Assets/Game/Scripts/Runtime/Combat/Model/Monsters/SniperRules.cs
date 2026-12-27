using System.Linq;

namespace Game.Combat
{
    /// <summary>
    /// Attacks the weakest opponent it can hit this turn, from the square furthest from every opponent. When it can hit
    /// none, it walks towards the nearest.
    /// </summary>
    internal class SniperRules : BehaviourRules
    {
        internal override MonsterGoal ChooseGoal(MonsterOutlook outlook)
        {
            var squares = outlook.WalkThisTurn.Squares;
            var target = TargetOrder.Weakest(outlook.Opponents.Where(opponent =>
                squares.Any(square => outlook.IsInRange(square, opponent))));
            if (target == null)
                return GoFor(outlook, outlook.NearestOpponent());

            // The squares are sorted by steps, and sorting keeps that order between equal squares.
            var safestSquare = squares
                .Where(square => outlook.IsInRange(square, target))
                .OrderByDescending(square =>
                    outlook.Opponents.Min(opponent => CombatGrid.Distance(square, opponent.Square)))
                .First();
            return new MonsterGoal(target, safestSquare);
        }
    }
}

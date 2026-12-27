using NUnit.Framework;
using static Game.Combat.Tests.CombatTestData;

namespace Game.Combat.Tests
{
    public class MovementTests
    {
        [Test]
        public void AWalkGoesAroundPieces()
        {
            var encounter = Started(Wild(At(Monster(), 4, 2)));
            var hero = PlayerHeroNumber(encounter);

            Assert.AreEqual(ActionRefusal.SquareOutOfReach,
                encounter.CheckAction(new MoveAction(hero, Square(4, 3))), "4 steps around the monster");
            var actionReport = encounter.PerformAction(new MoveAction(hero, Square(5, 2)));

            var path = ((PieceMovedResult)actionReport.CombatResults[0]).Path;
            CollectionAssert.AreEqual(new[] { Square(4, 1), Square(5, 1), Square(5, 2) }, path);
            Assert.AreEqual(Square(5, 2), encounter.FindPiece(hero).Square);
            Assert.IsNull(encounter.Grid.PieceAt(Square(4, 1)));
        }

        [Test]
        public void ABlockedOrTooFarSquareIsRefused()
        {
            var encounter = Started(Wild(At(Monster(), 2, 1), At(Monster(), 1, 2)), 4, 1);
            var hero = PlayerHeroNumber(encounter);

            Assert.AreEqual(ActionRefusal.SquareOutOfReach,
                encounter.CheckAction(new MoveAction(hero, Square(1, 1))), "walled in");
            Assert.AreEqual(ActionRefusal.SquareOutOfReach,
                encounter.CheckAction(new MoveAction(hero, Square(4, 5))), "too far");
            Assert.AreEqual(ActionRefusal.SquareTaken, encounter.CheckAction(new MoveAction(hero, Square(2, 1))));
            Assert.AreEqual(ActionRefusal.SquareOutsideGrid,
                encounter.CheckAction(new MoveAction(hero, Square(4, 0))));
        }

        [Test]
        public void EquallyShortPathsAlwaysResolveTheSameWay()
        {
            var encounter = Started(Wild(At(Monster(), 4, 7)));
            var hero = PlayerHeroNumber(encounter);

            var actionReport = encounter.PerformAction(new MoveAction(hero, Square(5, 2)));

            CollectionAssert.AreEqual(new[] { Square(4, 1), Square(4, 2), Square(5, 2) },
                ((PieceMovedResult)actionReport.CombatResults[0]).Path);
        }

        [Test]
        public void ReachableSquaresAreTheOnesAMoveAllows()
        {
            var encounter = Started(Wild(At(Monster(), 4, 2)));
            var hero = PlayerHeroNumber(encounter);
            var reachableSquares = encounter.FindReachableSquares(hero);

            for (var column = 1; column <= 7; column++)
            {
                for (var row = 1; row <= 7; row++)
                {
                    var square = Square(column, row);
                    Assert.AreEqual(encounter.CheckAction(new MoveAction(hero, square)) == ActionRefusal.None,
                        System.Linq.Enumerable.Contains(reachableSquares, square), square.ToString());
                }
            }
        }
    }
}

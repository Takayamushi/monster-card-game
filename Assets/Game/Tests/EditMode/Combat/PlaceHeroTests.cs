using NUnit.Framework;
using static Game.Combat.Tests.CombatTestData;

namespace Game.Combat.Tests
{
    public class PlaceHeroTests
    {
        [TestCase(1, 1)]
        [TestCase(7, 2)]
        public void TheHeroCanStartInTheTwoNearestRows(int column, int row)
        {
            var encounter = new Encounter(Wild(At(Monster(), 4, 6)), Settings());

            var actionReport = encounter.PerformAction(new PlaceHeroAction(Square(column, row)));

            Assert.IsTrue(actionReport.IsAllowed);
            Assert.AreEqual(EncounterPhase.Fighting, encounter.Phase);
            var placed = (PiecePlacedResult)actionReport.CombatResults[0];
            Assert.AreEqual((2, CombatSide.Player, Square(column, row)), (placed.PieceNumber, placed.Side, placed.Square));
        }

        [TestCase(8, 1, ActionRefusal.SquareOutsideGrid)]
        [TestCase(4, 0, ActionRefusal.SquareOutsideGrid)]
        [TestCase(4, 3, ActionRefusal.SquareOutsideStartRows)]
        [TestCase(4, 2, ActionRefusal.SquareTaken)]
        public void ABadSquareIsRefusedAndNothingChanges(int column, int row, ActionRefusal expectedRefusal)
        {
            var encounter = new Encounter(Wild(At(Monster(), 4, 2)), Settings());

            var actionReport = encounter.PerformAction(new PlaceHeroAction(Square(column, row)));

            Assert.AreEqual(expectedRefusal, actionReport.ActionRefusal);
            Assert.IsEmpty(actionReport.CombatResults);
            Assert.AreEqual(EncounterPhase.PlacingHero, encounter.Phase);
            Assert.AreEqual(1, encounter.Pieces.Count);
        }

        [Test]
        public void TheHeroCannotBePlacedTwice()
        {
            var encounter = Started(Wild(At(Monster(), 4, 6)));

            var actionReport = encounter.PerformAction(new PlaceHeroAction(Square(1, 1)));

            Assert.AreEqual(ActionRefusal.HeroAlreadyPlaced, actionReport.ActionRefusal);
            Assert.AreEqual(2, encounter.Pieces.Count);
        }
    }
}

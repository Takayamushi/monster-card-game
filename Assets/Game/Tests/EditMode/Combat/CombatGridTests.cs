using System;
using System.Linq;
using NUnit.Framework;
using static Game.Combat.Tests.CombatTestData;

namespace Game.Combat.Tests
{
    public class CombatGridTests
    {
        [Test]
        public void TheSizeFollowsTheSettings()
        {
            var settings = Settings();
            settings.gridWidth = 5;
            settings.gridHeight = 6;

            var grid = new Encounter(Wild(), settings).Grid;

            Assert.IsTrue(grid.Contains(Square(5, 6)));
            Assert.IsFalse(grid.Contains(Square(6, 6)));
            Assert.IsFalse(grid.Contains(Square(5, 7)));
            Assert.IsFalse(grid.Contains(Square(0, 1)));
        }

        [Test]
        public void CornersAndEdgesHaveOnlyTheNeighboursOnTheGrid()
        {
            var grid = new CombatGrid(7, 7);

            CollectionAssert.AreEquivalent(new[] { Square(2, 1), Square(1, 2) }, grid.Neighbours(Square(1, 1)));
            CollectionAssert.AreEquivalent(new[] { Square(6, 7), Square(7, 6) }, grid.Neighbours(Square(7, 7)));
            Assert.AreEqual(3, grid.Neighbours(Square(4, 1)).Count());
            Assert.AreEqual(4, grid.Neighbours(Square(4, 4)).Count());
        }

        [Test]
        public void DistanceIsCountedAlongTheSides()
        {
            Assert.AreEqual(1, CombatGrid.Distance(Square(4, 4), Square(4, 5)));
            Assert.AreEqual(2, CombatGrid.Distance(Square(4, 4), Square(5, 5)));
            Assert.AreEqual(12, CombatGrid.Distance(Square(1, 1), Square(7, 7)));
        }

        [Test]
        public void TwoPiecesCanNeverShareASquare()
        {
            var encounter = new Encounter(Wild(At(Monster(), 4, 6)), Settings());

            Assert.Throws<InvalidOperationException>(() =>
                encounter.AddMonster(CombatSide.Player, Monster(), Square(4, 6)));
            Assert.AreEqual(1, encounter.Pieces.Count);
        }
    }
}

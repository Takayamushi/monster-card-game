using System.Linq;
using NUnit.Framework;
using static Game.Combat.Tests.CombatTestData;

namespace Game.Combat.Tests
{
    /// <summary>Whole fights played by actions alone.</summary>
    public class FullFightTests
    {
        [Test]
        public void AFightCanBePlayedFromPlacingTheHeroToAWin()
        {
            var encounter = Play(playerAttacks: true);

            Assert.AreEqual(EncounterPhase.Won, encounter.Phase);
        }

        [Test]
        public void AFightCanBePlayedFromPlacingTheHeroToALoss()
        {
            var encounter = Play(playerAttacks: false);

            Assert.AreEqual(EncounterPhase.Lost, encounter.Phase);
        }

        /// <summary>
        /// Each hero walks towards the other and attacks when in range. The player's hero can stand still instead.
        /// </summary>
        private static Encounter Play(bool playerAttacks)
        {
            var encounter = new Encounter(Leader(10, Square(4, 7), At(Monster(), 1, 7)), Settings());
            Assert.IsTrue(encounter.PerformAction(new PlaceHeroAction(Square(4, 1))).IsAllowed);

            for (var turn = 0; turn < 100 && !encounter.IsOver; turn++)
            {
                var activePiece = encounter.FindPiece(encounter.TurnOrder.ActivePieceNumber);
                if (activePiece is HeroPiece && (playerAttacks || activePiece.Side == CombatSide.Enemy))
                    Fight(encounter, activePiece);
                if (!encounter.IsOver)
                    Assert.IsTrue(EndTurn(encounter).IsAllowed);
            }

            return encounter;
        }

        private static void Fight(Encounter encounter, Piece hero)
        {
            var opponent = encounter.FindHero(hero.Side == CombatSide.Player ? CombatSide.Enemy : CombatSide.Player);
            var closestSquare = encounter.FindReachableSquares(hero.PieceNumber)
                .OrderBy(square => CombatGrid.Distance(square, opponent.Square))
                .First();
            if (CombatGrid.Distance(hero.Square, opponent.Square) > 1)
                Assert.IsTrue(encounter.PerformAction(new MoveAction(hero.PieceNumber, closestSquare)).IsAllowed);

            encounter.PerformAction(new AttackAction(hero.PieceNumber, opponent.PieceNumber));
        }
    }
}

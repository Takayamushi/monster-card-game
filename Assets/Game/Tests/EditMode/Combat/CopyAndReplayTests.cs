using NUnit.Framework;
using static Game.Combat.Tests.CombatTestData;

namespace Game.Combat.Tests
{
    public class CopyAndReplayTests
    {
        [Test]
        public void ActionsOnACopyLeaveTheRealFightAsItWas()
        {
            var encounter = Started(Wild(At(Monster(health: 2), 4, 3), At(Monster(), 1, 7)));
            var heroNumber = PlayerHeroNumber(encounter);

            var copy = encounter.Copy();
            copy.PerformAction(new MoveAction(heroNumber, Square(4, 2)));
            copy.PerformAction(new AttackAction(heroNumber, 1));
            EndTurn(copy);

            Assert.IsNull(copy.FindPiece(1));
            Assert.AreEqual(2, encounter.FindPiece(1).Health);
            Assert.AreEqual(Square(4, 1), encounter.FindPiece(heroNumber).Square);
            Assert.AreEqual(heroNumber, encounter.TurnOrder.ActivePieceNumber);
            Assert.IsFalse(encounter.TurnOrder.HasMoved);
            Assert.IsFalse(encounter.TurnOrder.HasAttacked);
        }

        [Test]
        public void TheSameActionsGiveTheSameResultsTwice()
        {
            Assert.AreEqual(PlayARound(), PlayARound());
        }

        private static string PlayARound()
        {
            var encounter = Started(Wild(At(Monster(speed: 3), 4, 3), At(Monster(speed: 3), 1, 7)));
            var heroNumber = PlayerHeroNumber(encounter);
            var results = Describe(encounter.PerformAction(new MoveAction(heroNumber, Square(4, 2))));
            results += Describe(encounter.PerformAction(new AttackAction(heroNumber, 1)));
            for (var turn = 0; turn < 3; turn++)
                results += Describe(EndTurn(encounter));
            return results;
        }
    }
}

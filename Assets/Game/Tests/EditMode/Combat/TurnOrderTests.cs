using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using static Game.Combat.Tests.CombatTestData;

namespace Game.Combat.Tests
{
    public class TurnOrderTests
    {
        [Test]
        public void TheFourStepsRunInOrderAndFasterMonstersGoFirst()
        {
            var encounter = new Encounter(
                Leader(20, Square(4, 7), At(Monster(speed: 2), 1, 7), At(Monster(speed: 5), 7, 7)), Settings());
            var slowAlly = encounter.AddMonster(CombatSide.Player, Monster(speed: 1), Square(1, 1)).PieceNumber;
            var fastAlly = encounter.AddMonster(CombatSide.Player, Monster(speed: 4), Square(7, 1)).PieceNumber;
            encounter.PerformAction(new PlaceHeroAction(Square(4, 1)));
            var hero = PlayerHeroNumber(encounter);

            CollectionAssert.AreEqual(new[] { hero, fastAlly, slowAlly, 1, 3, 2, hero },
                new[] { encounter.TurnOrder.ActivePieceNumber }.Concat(NextTurns(encounter, 6)));
            Assert.AreEqual((2, TurnStep.PlayerHero), (encounter.TurnOrder.Round, encounter.TurnOrder.TurnStep));
        }

        [Test]
        public void AWildEncounterSkipsTheEnemyHero()
        {
            var encounter = Started(Wild(At(Monster(), 4, 6)));
            var hero = PlayerHeroNumber(encounter);

            CollectionAssert.AreEqual(new[] { 1, hero }, NextTurns(encounter, 2));
        }

        [Test]
        public void OnEqualSpeedTheMonsterPlacedFirstGoesFirstEveryRound()
        {
            var encounter = Started(Wild(At(Monster(speed: 3), 7, 7), At(Monster(speed: 3), 1, 7)));
            var hero = PlayerHeroNumber(encounter);

            CollectionAssert.AreEqual(new[] { 1, 2, hero, 1, 2, hero }, NextTurns(encounter, 6));
        }

        [Test]
        public void ADefeatedMonsterIsSkipped()
        {
            var encounter = Started(Wild(At(Monster(health: 2, speed: 5), 4, 2), At(Monster(speed: 1), 1, 7)));
            var hero = PlayerHeroNumber(encounter);

            encounter.PerformAction(new AttackAction(hero, 1));

            CollectionAssert.AreEqual(new[] { 2, hero }, NextTurns(encounter, 2));
        }

        [Test]
        public void ANewlyPlacedMonsterWaitsForTheNextRound()
        {
            var encounter = Started(Wild(At(Monster(), 4, 6)));
            var hero = PlayerHeroNumber(encounter);

            var ally = encounter.AddMonster(CombatSide.Player, Monster(speed: 9), Square(1, 1)).PieceNumber;

            CollectionAssert.AreEqual(new[] { 1, hero, ally, 1 }, NextTurns(encounter, 4));
        }

        [Test]
        public void ASecondMoveOrAttackInOneTurnIsRefused()
        {
            var encounter = Started(Wild(At(Monster(), 4, 2)));
            var hero = PlayerHeroNumber(encounter);
            encounter.PerformAction(new AttackAction(hero, 1));
            encounter.PerformAction(new MoveAction(hero, Square(3, 1)));

            Assert.AreEqual(ActionRefusal.AlreadyMoved,
                encounter.CheckAction(new MoveAction(hero, Square(2, 1))));
            Assert.AreEqual(ActionRefusal.AlreadyAttacked, encounter.CheckAction(new AttackAction(hero, 1)));

            EndTurn(encounter);
            EndTurn(encounter);
            Assert.AreEqual(ActionRefusal.None, encounter.CheckAction(new MoveAction(hero, Square(2, 1))));
        }

        [Test]
        public void NobodyActsOutOfTurn()
        {
            var encounter = Started(Leader(20, Square(4, 7), At(Monster(), 4, 2)));
            var hero = PlayerHeroNumber(encounter);
            var enemyHero = encounter.FindHero(CombatSide.Enemy).PieceNumber;

            Assert.AreEqual(ActionRefusal.NoMonsterTurn, encounter.CheckAction(new TakeMonsterTurnAction()));
            Assert.AreEqual(ActionRefusal.NotThisPiecesTurn,
                encounter.CheckAction(new EndHeroTurnAction(enemyHero)));
            EndTurn(encounter);
            Assert.AreEqual(enemyHero, encounter.TurnOrder.ActivePieceNumber);
            Assert.AreEqual(ActionRefusal.NotThisPiecesTurn, encounter.CheckAction(new AttackAction(hero, 2)));
        }

        [Test]
        public void MonstersCannotBeCommanded()
        {
            var encounter = Started(Wild(At(Monster(), 4, 2)));
            EndTurn(encounter);

            Assert.AreEqual(ActionRefusal.PieceActsOnItsOwn,
                encounter.CheckAction(new MoveAction(1, Square(4, 3))));
        }

        [Test]
        public void NothingButPlacingTheHeroWorksBeforeTheHeroIsPlaced()
        {
            var encounter = new Encounter(Leader(20, Square(4, 7), At(Monster(), 4, 2)), Settings());

            Assert.AreEqual(ActionRefusal.HeroNotPlaced, encounter.CheckAction(new EndHeroTurnAction(1)));
            Assert.AreEqual(ActionRefusal.HeroNotPlaced, encounter.CheckAction(new TakeMonsterTurnAction()));
            Assert.AreEqual(ActionRefusal.HeroNotPlaced, encounter.CheckAction(new MoveAction(1, Square(4, 6))));
            Assert.AreEqual(ActionRefusal.HeroNotPlaced, encounter.CheckAction(new AttackAction(1, 2)));
        }

        /// <summary>Who gets the next turns.</summary>
        private static IEnumerable<int> NextTurns(Encounter encounter, int count)
        {
            var pieceNumbers = new List<int>();
            for (var turn = 0; turn < count; turn++)
            {
                EndTurn(encounter);
                pieceNumbers.Add(encounter.TurnOrder.ActivePieceNumber);
            }

            return pieceNumbers;
        }
    }
}

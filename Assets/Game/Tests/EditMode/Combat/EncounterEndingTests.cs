using System.Linq;
using NUnit.Framework;
using static Game.Combat.Tests.CombatTestData;

namespace Game.Combat.Tests
{
    public class EncounterEndingTests
    {
        [Test]
        public void AWildEncounterIsWonWhenEveryEnemyMonsterIsDefeated()
        {
            var encounter = Started(Wild(At(Monster(health: 2), 4, 2), At(Monster(health: 2), 3, 1)));
            var hero = PlayerHeroNumber(encounter);

            encounter.PerformAction(new AttackAction(hero, 1));
            Assert.AreEqual(EncounterPhase.Fighting, encounter.Phase);
            NextHeroTurn(encounter, hero);
            var actionReport = encounter.PerformAction(new AttackAction(hero, 2));

            Assert.AreEqual(EncounterPhase.Won, encounter.Phase);
            Assert.AreEqual(CombatSide.Player,
                ((EncounterEndedResult)actionReport.CombatResults.Last()).WinningSide);
        }

        [Test]
        public void ALeaderEncounterIsWonWithTheEnemyHeroEvenWithMonstersStanding()
        {
            var encounter = Started(Leader(2, Square(4, 2), At(Monster(), 1, 7)));

            encounter.PerformAction(new AttackAction(PlayerHeroNumber(encounter), 1));

            Assert.AreEqual(EncounterPhase.Won, encounter.Phase);
            Assert.IsNotNull(encounter.FindPiece(2));
        }

        [Test]
        public void TheEncounterIsLostWhenThePlayersHeroIsDefeated()
        {
            var settings = Settings();
            settings.heroHealth = 2;
            var encounter = new Encounter(Leader(20, Square(4, 2), At(Monster(), 1, 7)), settings);
            encounter.PerformAction(new PlaceHeroAction(Square(4, 1)));
            var hero = PlayerHeroNumber(encounter);
            EndTurn(encounter);

            var actionReport = encounter.PerformAction(new AttackAction(1, hero));

            Assert.AreEqual(EncounterPhase.Lost, encounter.Phase);
            Assert.AreEqual(CombatSide.Enemy,
                ((EncounterEndedResult)actionReport.CombatResults.Last()).WinningSide);
        }

        [Test]
        public void LosingAMonsterDoesNotEndTheEncounter()
        {
            var encounter = Started(Leader(20, Square(4, 3), At(Monster(), 1, 7)));
            var ally = encounter.AddMonster(CombatSide.Player, Monster(health: 2), Square(4, 2)).PieceNumber;
            EndTurn(encounter);

            encounter.PerformAction(new AttackAction(1, ally));

            Assert.IsNull(encounter.FindPiece(ally));
            Assert.AreEqual(EncounterPhase.Fighting, encounter.Phase);
        }

        [Test]
        public void NothingCanHappenAfterTheEncounterIsOver()
        {
            var encounter = Started(Leader(2, Square(4, 2), At(Monster(), 1, 7)));
            var hero = PlayerHeroNumber(encounter);
            encounter.PerformAction(new AttackAction(hero, 1));

            Assert.AreEqual(0, encounter.TurnOrder.ActivePieceNumber);
            foreach (var combatAction in new CombatAction[]
                     {
                         new PlaceHeroAction(Square(1, 1)), new MoveAction(hero, Square(3, 1)),
                         new EndHeroTurnAction(hero), new TakeMonsterTurnAction()
                     })
                Assert.AreEqual(ActionRefusal.EncounterOver, encounter.CheckAction(combatAction));
        }

        private static void NextHeroTurn(Encounter encounter, int heroNumber)
        {
            do
                EndTurn(encounter);
            while (encounter.TurnOrder.ActivePieceNumber != heroNumber);
        }
    }
}

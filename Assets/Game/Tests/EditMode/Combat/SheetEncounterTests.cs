using System.Linq;
using Game.Data;
using NUnit.Framework;

namespace Game.Combat.Tests
{
    public class SheetEncounterTests
    {
        [Test]
        public void EveryEncounterInTheSheetStartsWithTheRightPiecesSquaresAndNumbers()
        {
            var database = GameDatabase.Load();
            Assert.AreEqual(8, database.encounters.Length);

            foreach (var encounterDefinition in database.encounters)
            {
                var encounter = new Encounter(encounterDefinition, database.settings);
                var isLeader = encounterDefinition.encounterType == EncounterType.Leader;
                var expected = encounterDefinition.monsters
                    .Select(encounterMonster => encounterMonster.square)
                    .ToList();
                if (isLeader)
                    expected.Insert(0, encounterDefinition.enemyHeroSquare);

                CollectionAssert.AreEqual(expected, encounter.Pieces.Select(piece => piece.Square),
                    encounterDefinition.id);
                CollectionAssert.AreEqual(Enumerable.Range(1, expected.Count),
                    encounter.Pieces.Select(piece => piece.PieceNumber), encounterDefinition.id);
                CollectionAssert.AreEqual(encounterDefinition.monsters.Select(entry => entry.monster),
                    encounter.Pieces.OfType<MonsterPiece>().Select(piece => piece.MonsterCard), encounterDefinition.id);
                Assert.IsTrue(encounter.Pieces.All(piece => piece.Side == CombatSide.Enemy), encounterDefinition.id);
                if (isLeader)
                    Assert.AreEqual(encounterDefinition.enemyHeroHealth,
                        encounter.FindHero(CombatSide.Enemy).Health, encounterDefinition.id);
            }
        }

        [Test]
        public void EveryEncounterInTheSheetPlaysAndItsMonstersReachTheHero()
        {
            var database = GameDatabase.Load();
            foreach (var encounterDefinition in database.encounters)
            {
                var encounter = CombatTestData.Started(encounterDefinition);
                for (var turn = 0; turn < 200 && !encounter.IsOver; turn++)
                    Assert.IsTrue(CombatTestData.EndTurn(encounter).IsAllowed, encounterDefinition.id);

                Assert.AreEqual(EncounterPhase.Lost, encounter.Phase, encounterDefinition.id);
            }
        }

        [Test]
        public void EveryBehaviourHasRules()
        {
            foreach (MonsterBehaviour monsterBehaviour in System.Enum.GetValues(typeof(MonsterBehaviour)))
                Assert.IsTrue(MonsterPlanner.HasRulesFor(monsterBehaviour), monsterBehaviour.ToString());
        }
    }
}

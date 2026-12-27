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
                    Assert.AreEqual(
                        encounterDefinition.enemyHeroStatSet.StartingValueOf(
                            CombatStatDefinitions.Load().maximumHealth),
                        encounter.FindHero(CombatSide.Enemy).Health, encounterDefinition.id);
            }
        }

        [Test]
        public void EveryWildEncounterInTheSheetPlaysAndItsMonstersReachTheHero()
        {
            // A leader starts without monsters. Its fights are in the tests of the Enemy feature.
            var wildEncounters = GameDatabase.Load().encounters
                .Where(encounterDefinition => encounterDefinition.encounterType == EncounterType.Wild);
            foreach (var encounterDefinition in wildEncounters)
            {
                var encounter = CombatTestData.Started(encounterDefinition);
                for (var turn = 0; turn < 200 && !encounter.IsOver; turn++)
                    Assert.IsTrue(CombatTestData.EndTurn(encounter).IsAllowed, encounterDefinition.id);

                Assert.AreEqual(EncounterPhase.Lost, encounter.Phase, encounterDefinition.id);
            }
        }

        [Test]
        public void EveryLeaderInTheSheetStartsAloneWithItsOwnFullHand()
        {
            var database = GameDatabase.Load();
            foreach (var leader in database.encounters.Where(entry => entry.encounterType == EncounterType.Leader))
            {
                var encounter = new Encounter(leader, database.settings);

                Assert.AreEqual(0, encounter.CountMonsters(CombatSide.Enemy), leader.id);
                Assert.AreEqual(database.settings.startingHand,
                    encounter.CardsOf(CombatSide.Enemy).Piles.Hand.Count, leader.id);
                Assert.IsNotNull(leader.enemyAiTemplate, leader.id);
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

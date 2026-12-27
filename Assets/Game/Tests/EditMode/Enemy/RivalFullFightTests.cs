using System.Collections.Generic;
using System.Linq;
using Game.Cards;
using Game.Combat;
using Game.Data;
using NUnit.Framework;
using static Game.Combat.Tests.CombatTestData;
using static Game.Enemy.Tests.EnemyTestData;

namespace Game.Enemy.Tests
{
    /// <summary>Whole fights of the Leader in the sheet, with the planner on both sides.</summary>
    public class RivalFullFightTests
    {
        private const int FightCount = 60;

        /// <summary>Some time after the rival stops protecting itself.</summary>
        private const int LastRound = 60;

        [Test]
        public void EveryFightEndsWithoutARefusedAction()
        {
            var database = GameDatabase.Load();
            var leader = SheetLeader(database);
            var outcomes = new HashSet<EncounterPhase>();
            for (var randomSeed = 0; randomSeed < FightCount; randomSeed++)
            {
                // Every second fight is against a different random deck.
                var playerDeck = randomSeed % 2 == 0
                    ? DeckList.Of(leader.enemyDeck)
                    : RandomDeck(database, randomSeed);
                var encounter = RivalAgainst(database, playerDeck, randomSeed);

                PlayBothSides(encounter, leader.enemyAiTemplate, LastRound, (combatAction, actionReport) =>
                    Assert.IsTrue(actionReport.IsAllowed,
                        $"Seed {randomSeed}: {actionReport.ActionRefusal} for {DescribeAction(combatAction)}"));

                Assert.IsTrue(encounter.IsOver, $"Seed {randomSeed} was still going in round {LastRound}.");
                outcomes.Add(encounter.Phase);
            }

            Assert.AreEqual(2, outcomes.Count, "One side won every fight.");
        }

        [Test]
        public void TheRivalSummonsAMonsterInItsFirstTurn()
        {
            var database = GameDatabase.Load();
            var leader = SheetLeader(database);
            var encounter = RivalAgainstItself(database, randomSeed: 0);
            EndTurn(encounter);

            Assert.IsInstanceOf<PlayMonsterAction>(HeroPlanner.ChooseNextAction(encounter, leader.enemyAiTemplate));
        }

        private static DeckList RandomDeck(GameDatabase database, int randomSeed)
        {
            var cards = database.monsters
                .Concat<CardDefinition>(database.equipment).Concat(database.equipment)
                .Concat(database.abilities).Concat(database.abilities).ToList();
            new ShuffleRandom(randomSeed).Shuffle(cards);
            return new DeckList(cards.Take(database.settings.deckSizeLimit),
                cards.Take(database.settings.startingHand));
        }
    }
}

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
    public class FairPlayTests
    {
        [Test]
        public void ThePlayersCardsDoNotChangeWhatTheRivalDoes()
        {
            var database = GameDatabase.Load();
            var harmless = new CardDefinition[]
                { Equipment(), Equipment(), Equipment(), Equipment(), Equipment(), Equipment() };
            var dangerous = Enumerable.Range(0, 6).Select(_ => (CardDefinition)Ability(AllowedTarget.AnyEnemy, 9,
                Effect<DamageEffect>(20))).ToArray();

            Assert.AreEqual(FirstRivalTurns(database, harmless), FirstRivalTurns(database, dangerous));
        }

        [Test]
        public void TheSameFightGivesTheSameActionsAndPlanningChangesNothing()
        {
            var database = GameDatabase.Load();
            var leader = SheetLeader(database);
            var firstTime = new List<string>();
            var secondTime = new List<string>();
            foreach (var actions in new[] { firstTime, secondTime })
            {
                var encounter = RivalAgainstItself(database, randomSeed: 5);
                PlayBothSides(encounter, leader.enemyAiTemplate, 100, (combatAction, _) =>
                {
                    actions.Add(DescribeAction(combatAction));
                    // Asking again without acting gives the same answer.
                    if (encounter.FindPiece(encounter.TurnOrder.ActivePieceNumber) is HeroPiece)
                        Assert.AreEqual(
                            DescribeAction(HeroPlanner.ChooseNextAction(encounter, leader.enemyAiTemplate)),
                            DescribeAction(HeroPlanner.ChooseNextAction(encounter, leader.enemyAiTemplate)));
                });
            }

            CollectionAssert.AreEqual(firstTime, secondTime);
        }

        /// <summary>What the rival does in three rounds against a player who only ends their turns.</summary>
        private static string FirstRivalTurns(GameDatabase database, CardDefinition[] playerCards)
        {
            var leader = SheetLeader(database);
            var encounter = new Encounter(leader, database.settings, new DeckList(playerCards, playerCards.Take(3)), 1);
            encounter.PerformAction(new PlaceHeroAction(Square(4, 1)));
            var actions = new List<string>();
            while (!encounter.IsOver && encounter.TurnOrder.Round <= 3)
            {
                var piece = encounter.FindPiece(encounter.TurnOrder.ActivePieceNumber);
                if (!(piece is HeroPiece) || piece.Side == CombatSide.Player)
                {
                    EndTurn(encounter);
                    continue;
                }

                var combatAction = HeroPlanner.ChooseNextAction(encounter, leader.enemyAiTemplate);
                actions.Add(DescribeAction(combatAction));
                encounter.PerformAction(combatAction);
            }

            Assert.Greater(actions.Count, 3);
            return string.Join("\n", actions);
        }
    }
}

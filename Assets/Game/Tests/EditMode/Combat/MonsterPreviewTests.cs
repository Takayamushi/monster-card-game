using System.Linq;
using Game.Data;
using NUnit.Framework;
using static Game.Combat.Tests.CombatTestData;

namespace Game.Combat.Tests
{
    public class MonsterPreviewTests
    {
        [Test]
        public void ThePreviewIsWhatThenHappensInManyDifferentFights()
        {
            var previewedTurns = 0;
            for (var seed = 0; seed < 300; seed++)
            {
                var random = new System.Random(seed);
                var encounter = RandomFight(random);
                for (var round = 0; round < 8 && !encounter.IsOver; round++)
                {
                    var before = State(encounter);
                    var previews = encounter.PreviewMonsterTurns();
                    Assert.AreEqual(before, State(encounter), $"The preview changed fight {seed}.");

                    EndTurn(encounter);
                    foreach (var preview in previews)
                    {
                        var side = encounter.FindPiece(encounter.TurnOrder.ActivePieceNumber).Side;
                        Assert.AreEqual(preview.MonsterPlan.PieceNumber, encounter.TurnOrder.ActivePieceNumber);
                        Assert.AreEqual(CombatSide.Player, side);
                        // The real turn goes on to start the next one.
                        StringAssert.StartsWith(Describe(preview.CombatResults), Describe(EndTurn(encounter)));
                        previewedTurns++;
                    }

                    while (!encounter.IsOver && encounter.TurnOrder.ActivePieceNumber != PlayerHeroNumber(encounter))
                        EndTurn(encounter);
                }
            }

            Assert.Greater(previewedTurns, 1000);
        }

        [Test]
        public void ItNeverListsTheOtherSide()
        {
            var encounter = Started(Leader(20, Square(4, 7), At(Behaving(MonsterBehaviour.Hunter), 4, 4)));

            Assert.IsEmpty(encounter.PreviewMonsterTurns());
            EndTurn(encounter);
            EndTurn(encounter);
            // Now a monster acts, and it is no hero's turn.
            Assert.IsEmpty(encounter.PreviewMonsterTurns());
        }

        [Test]
        public void ItCountsWhatTheMonstersBeforeDoAndFollowsTheHero()
        {
            var encounter = Started(Wild(At(Monster(health: 3), 4, 3), At(Monster(), 4, 7)));
            var first = encounter.AddMonster(CombatSide.Player,
                With(MonsterKeyword.BattleReady, Behaving(MonsterBehaviour.Hunter, speed: 5)), Square(3, 3)).PieceNumber;
            var second = encounter.AddMonster(CombatSide.Player,
                With(MonsterKeyword.BattleReady, Behaving(MonsterBehaviour.Hunter, speed: 2)), Square(5, 3)).PieceNumber;

            var previews = encounter.PreviewMonsterTurns();

            CollectionAssert.AreEqual(new[] { first, second },
                previews.Select(preview => preview.MonsterPlan.PieceNumber));
            Assert.AreEqual(1, previews[0].MonsterPlan.TargetPieceNumber);
            // The first defeats its target, so the second goes for the other.
            Assert.AreEqual((Square(5, 6), MonsterActType.None, 0), Summary(previews[1].MonsterPlan));

            encounter.PerformAction(new MoveAction(PlayerHeroNumber(encounter), Square(4, 2)));
            encounter.PerformAction(new AttackAction(PlayerHeroNumber(encounter), 1));
            Assert.AreEqual(1, encounter.PreviewMonsterTurns()[0].MonsterPlan.TargetPieceNumber);
            Assert.AreEqual(3, encounter.FindPiece(1).Health + 2);
        }

        private static Encounter RandomFight(System.Random random)
        {
            var enemies = Enumerable.Range(0, 3).Select(index => At(RandomMonster(random), 1 + index * 2, 5 + random.Next(2)))
                .ToArray();
            var encounter = Started(random.Next(2) == 0 ? Wild(enemies) : Leader(20, Square(4, 7), enemies));
            for (var index = 0; index < 3; index++)
                encounter.AddMonster(CombatSide.Player, RandomMonster(random), Square(1 + index * 2, 2 + random.Next(2)));
            foreach (var piece in encounter.Pieces)
                piece.Health -= random.Next(3);
            return encounter;
        }

        private static MonsterCard RandomMonster(System.Random random)
        {
            var monsterCard = Behaving((MonsterBehaviour)random.Next(5), 4 + random.Next(6), 1 + random.Next(5),
                1 + random.Next(4), 1 + random.Next(4), 1 + random.Next(3));
            if (monsterCard.behaviour.monsterBehaviour == MonsterBehaviour.Supporter)
                monsterCard.cardEffects = new[] { Effect<HealAllyEffect>(2) };
            var keywordRoll = random.Next(4);
            return keywordRoll < 2 ? With((MonsterKeyword)keywordRoll, monsterCard) : monsterCard;
        }

        private static string State(Encounter encounter) => string.Join("; ", encounter.Pieces.Select(piece =>
                $"{piece.PieceNumber} {piece.Square} {piece.Health} {(piece as MonsterPiece)?.LastWatchfulHitRound}"))
            + $" {encounter.TurnOrder.Round} {encounter.TurnOrder.ActivePieceNumber} "
            + string.Join(",", encounter.CardsOf(CombatSide.Player).Piles.Hand.Select(card => card.CardNumber));
    }
}

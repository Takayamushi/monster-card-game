using System.Linq;
using Game.Combat.View;
using Game.Data;
using NUnit.Framework;
using static Game.Combat.Tests.CombatTestData;

namespace Game.Combat.Tests
{
    /// <summary>The marks and words the preview shows.</summary>
    public class MonsterPreviewReaderTests
    {
        [Test]
        public void ASelectedMonsterShowsItsWalkItsArrowAndTheExpectedDamage()
        {
            var encounter = Started(Wild(At(Monster(health: 9), 4, 5), At(Monster(), 7, 7)));
            var hunter = AddHunter(encounter, 4, 2);

            var picture = MonsterPreviewReader.Read(encounter, hunter);

            var walkMark = picture.WalkMarks.Single();
            Assert.That(walkMark.Path.Last(), Is.EqualTo(Square(4, 4)));
            Assert.That(walkMark.TurnNumber, Is.EqualTo(1));
            Assert.That(picture.ArrowMarks.Single().To, Is.EqualTo(Square(4, 5)));
            Assert.That(picture.AmountMarks.Single().Amount, Is.EqualTo(3));
            Assert.That(picture.PlanDescription.Title, Is.EqualTo("Acts 1st"));
        }

        [Test]
        public void NothingShowsUnlessOneOfThePlayersMonstersIsSelected()
        {
            var encounter = Started(Wild(At(Monster(), 7, 7)));
            AddHunter(encounter, 4, 2);
            var enemyPieceNumber = encounter.Pieces.First(piece => piece.Side == CombatSide.Enemy).PieceNumber;

            foreach (var pieceNumber in new[] { 0, enemyPieceNumber })
            {
                var picture = MonsterPreviewReader.Read(encounter, pieceNumber);

                Assert.That(picture.WalkMarks, Is.Empty);
                Assert.That(picture.ArrowMarks, Is.Empty);
                Assert.That(picture.AmountMarks, Is.Empty);
                Assert.That(picture.TagMarks, Is.Empty);
                Assert.That(picture.PlanDescription, Is.Null);
            }
        }

        [Test]
        public void TwoOnOneTargetShowOnlyTheSelectedMonstersShare()
        {
            var encounter = Started(Wild(At(Monster(health: 6), 4, 4), At(Monster(), 7, 7)));
            var first = AddHunter(encounter, 3, 4);
            var second = AddHunter(encounter, 5, 4);

            var firstShare = MonsterPreviewReader.Read(encounter, first).AmountMarks.Single();
            var lastShare = MonsterPreviewReader.Read(encounter, second).AmountMarks.Single();

            Assert.That(firstShare.Amount, Is.EqualTo(3));
            Assert.That(firstShare.MonsterPreviewOutcome, Is.EqualTo(MonsterPreviewOutcome.None));
            Assert.That(lastShare.Amount, Is.EqualTo(3));
            Assert.That(lastShare.MonsterPreviewOutcome, Is.EqualTo(MonsterPreviewOutcome.Defeated));
        }

        [Test]
        public void AfterTheWinningHitNobodyElseHasAPlan()
        {
            var encounter = Started(Wild(At(Monster(health: 3), 4, 4)));
            var first = AddHunter(encounter, 3, 4);
            var second = AddHunter(encounter, 5, 4);

            var winning = MonsterPreviewReader.Read(encounter, first);
            var afterwards = MonsterPreviewReader.Read(encounter, second);

            Assert.That(winning.AmountMarks.Single().MonsterPreviewOutcome, Is.EqualTo(MonsterPreviewOutcome.Won));
            Assert.That(afterwards.WalkMarks, Is.Empty);
            Assert.That(afterwards.TagMarks, Is.Empty);
        }

        [Test]
        public void AHeldMonsterAndAJustPlacedOneAreNamed()
        {
            var encounter = Started(Wild(At(Monster(), 7, 7)));
            var held = AddHunter(encounter, 1, 1);
            HoldStill(encounter.FindPiece(held));
            var justPlaced = encounter
                .AddMonster(CombatSide.Player, Behaving(MonsterBehaviour.Hunter), Square(2, 2)).PieceNumber;

            var heldTag = MonsterPreviewReader.Read(encounter, held).TagMarks.Single();
            var waitingTag = MonsterPreviewReader.Read(encounter, justPlaced).TagMarks.Single();

            Assert.That(heldTag.MonsterPreviewTagType, Is.EqualTo(MonsterPreviewTagType.Held));
            Assert.That(waitingTag.MonsterPreviewTagType, Is.EqualTo(MonsterPreviewTagType.NextRound));
        }

        [Test]
        public void NothingShowsOutsideThePlayersHeroTurn()
        {
            var encounter = Started(Wild(At(Monster(), 7, 7)));
            var hunter = AddHunter(encounter, 4, 2);

            EndTurn(encounter);

            Assert.That(MonsterPreviewReader.Read(encounter, hunter).WalkMarks, Is.Empty);
        }

        /// <summary>A Battle-Ready Hunter of the player, which acts in the round it is placed.</summary>
        private static int AddHunter(Encounter encounter, int column, int row) =>
            encounter.AddMonster(CombatSide.Player,
                    With(MonsterKeyword.BattleReady, Behaving(MonsterBehaviour.Hunter)), Square(column, row))
                .PieceNumber;
    }
}

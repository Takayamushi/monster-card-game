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
        public void AMonsterShowsItsWalkItsArrowAndTheExpectedDamage()
        {
            var encounter = Started(Wild(At(Monster(health: 9), 4, 5), At(Monster(), 7, 7)));
            var hunter = AddHunter(encounter, 4, 2);

            var picture = MonsterPreviewReader.Read(encounter);

            var walkMark = picture.WalkMarks.Single();
            Assert.That(walkMark.Path.Last(), Is.EqualTo(Square(4, 4)));
            Assert.That(walkMark.TurnNumber, Is.EqualTo(1));
            Assert.That(picture.ArrowMarks.Single().To, Is.EqualTo(Square(4, 5)));
            Assert.That(picture.AmountMarks.Single().Amount, Is.EqualTo(3));
            Assert.That(picture.PlanDescription, Is.Null);
            Assert.That(MonsterPreviewReader.Read(encounter, hunter).PlanDescription.Title, Is.EqualTo("Acts 1st"));
        }

        [Test]
        public void TwoOnOneTargetShowOneTotalAndASelectedMonsterItsOwnShare()
        {
            var encounter = Started(Wild(At(Monster(health: 6), 4, 4), At(Monster(), 7, 7)));
            var first = AddHunter(encounter, 3, 4);
            AddHunter(encounter, 5, 4);

            var total = MonsterPreviewReader.Read(encounter).AmountMarks.Single();
            var share = MonsterPreviewReader.Read(encounter, first).AmountMarks.Single();

            Assert.That(total.Amount, Is.EqualTo(6));
            Assert.That(total.MonsterPreviewOutcome, Is.EqualTo(MonsterPreviewOutcome.Defeated));
            Assert.That(share.Amount, Is.EqualTo(3));
            Assert.That(share.MonsterPreviewOutcome, Is.EqualTo(MonsterPreviewOutcome.None));
        }

        [Test]
        public void AfterTheWinningHitNobodyElseHasAPlan()
        {
            var encounter = Started(Wild(At(Monster(health: 3), 4, 4)));
            AddHunter(encounter, 3, 4);
            AddHunter(encounter, 5, 4);

            var picture = MonsterPreviewReader.Read(encounter);

            Assert.That(picture.WalkMarks.Count, Is.EqualTo(1));
            Assert.That(picture.TagMarks, Is.Empty);
            Assert.That(picture.AmountMarks.Single().MonsterPreviewOutcome, Is.EqualTo(MonsterPreviewOutcome.Won));
        }

        [Test]
        public void AHeldMonsterAndAJustPlacedOneAreNamed()
        {
            var encounter = Started(Wild(At(Monster(), 7, 7)));
            var held = AddHunter(encounter, 1, 1);
            HoldStill(encounter.FindPiece(held));
            encounter.AddMonster(CombatSide.Player, Behaving(MonsterBehaviour.Hunter), Square(2, 2));

            var tags = MonsterPreviewReader.Read(encounter).TagMarks.Select(tag => tag.MonsterPreviewTagType);

            Assert.That(tags, Is.EquivalentTo(new[]
                { MonsterPreviewTagType.Held, MonsterPreviewTagType.NextRound }));
        }

        [Test]
        public void NothingShowsOutsideThePlayersHeroTurn()
        {
            var encounter = Started(Wild(At(Monster(), 7, 7)));
            AddHunter(encounter, 4, 2);

            EndTurn(encounter);

            Assert.That(MonsterPreviewReader.Read(encounter).WalkMarks, Is.Empty);
        }

        /// <summary>A Battle-Ready Hunter of the player, which acts in the round it is placed.</summary>
        private static int AddHunter(Encounter encounter, int column, int row) =>
            encounter.AddMonster(CombatSide.Player,
                    With(MonsterKeyword.BattleReady, Behaving(MonsterBehaviour.Hunter)), Square(column, row))
                .PieceNumber;
    }
}

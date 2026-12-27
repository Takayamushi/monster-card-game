using System.Linq;
using Game.Data;
using NUnit.Framework;
using static Game.Combat.Tests.CombatTestData;

namespace Game.Combat.Tests
{
    public class MonsterPlanningTests
    {
        [Test]
        public void OfEquallyNearTargetsTheOneWithLessHealthThenTheOnePlacedFirstIsAttacked()
        {
            var encounter = Started(Wild(At(Behaving(MonsterBehaviour.Hunter), 4, 5)));
            var strong = encounter.AddMonster(CombatSide.Player, Monster(health: 6), Square(4, 4)).PieceNumber;
            var weakAndFirst = encounter.AddMonster(CombatSide.Player, Monster(health: 4), Square(3, 5)).PieceNumber;
            encounter.AddMonster(CombatSide.Player, Monster(health: 4), Square(5, 5));

            Assert.AreEqual((Square(4, 5), MonsterActType.Attack, weakAndFirst), Summary(PlanOf(encounter, 1)));
            encounter.FindPiece(strong).Health = 1;
            Assert.AreEqual((Square(4, 5), MonsterActType.Attack, strong), Summary(PlanOf(encounter, 1)));
        }

        [Test]
        public void AMonsterWalksAroundPiecesInItsWay()
        {
            var encounter = Started(Wild(At(Behaving(MonsterBehaviour.Hunter, moveDistance: 5), 4, 4), At(Monster(), 4, 3),
                At(Monster(), 3, 3), At(Monster(), 4, 2)));

            var path = PlanOf(encounter, 1).Path;

            CollectionAssert.AreEqual(
                new[] { Square(4, 4), Square(5, 4), Square(5, 3), Square(5, 2), Square(5, 1) }, path);
        }

        [Test]
        public void ATargetTooFarAwayIsWalkedTowardsAsFarAsPossible()
        {
            var encounter = Started(Wild(At(Behaving(MonsterBehaviour.Hunter), 4, 7)));

            Assert.AreEqual((Square(4, 4), MonsterActType.None, 0), Summary(PlanOf(encounter, 1)));
        }

        [Test]
        public void WithoutAWayAMonsterGoesToTheClosestSquareAndThenStays()
        {
            // The hero stands in the corner behind two monsters.
            var encounter = Started(Wild(At(Behaving(MonsterBehaviour.Hunter), 1, 5), At(Monster(), 1, 2),
                At(Monster(), 2, 1)), 1, 1);

            Assert.AreEqual((Square(1, 3), MonsterActType.None, 0), Summary(PlanOf(encounter, 1)));
            PlayMonsterTurn(encounter, 1);
            // B2 is as close as A3, so there is nothing to gain by walking on.
            Assert.AreEqual((Square(1, 3), MonsterActType.None, 0), Summary(PlanOf(encounter, 1)));
        }

        [Test]
        public void AnotherOpponentInRangeIsAttackedWhenTheTargetIsStillOutOfRange()
        {
            // The Stalker wants the hero, and ends its walk next to an ally of the hero.
            var encounter = Started(Wild(At(Behaving(MonsterBehaviour.Stalker), 4, 7)));
            var ally = encounter.AddMonster(CombatSide.Player, Monster(), Square(3, 4)).PieceNumber;

            Assert.AreEqual((Square(4, 4), MonsterActType.Attack, ally), Summary(PlanOf(encounter, 1)));
        }

        [Test]
        public void AChosenTargetGoesBeforeTheOwnBehaviourUntilItIsGone()
        {
            var encounter = Started(Wild(At(Behaving(MonsterBehaviour.Hunter), 4, 3)));
            var ally = encounter.AddMonster(CombatSide.Player, Monster(), Square(4, 6)).PieceNumber;
            var monster = (MonsterPiece)encounter.FindPiece(1);
            var hero = PlayerHeroNumber(encounter);
            monster.ChosenTargetPieceNumber = ally;
            monster.TurnsWithChosenTarget = 1;

            Assert.AreEqual((Square(4, 5), MonsterActType.Attack, ally), Summary(PlanOf(encounter, 1)));
            encounter.RemovePiece(encounter.FindPiece(ally));
            Assert.AreEqual((Square(4, 2), MonsterActType.Attack, hero), Summary(PlanOf(encounter, 1)));
        }

        [Test]
        public void AHeldMonsterStaysAndStillAttacksWhatIsInRange()
        {
            var encounter = Started(Wild(At(Behaving(MonsterBehaviour.Hunter), 4, 5)));
            ((MonsterPiece)encounter.FindPiece(1)).TurnsHeld = 1;

            Assert.AreEqual((Square(4, 5), MonsterActType.None, 0), Summary(PlanOf(encounter, 1)));
            var ally = encounter.AddMonster(CombatSide.Player, Monster(), Square(4, 6)).PieceNumber;
            Assert.AreEqual((Square(4, 5), MonsterActType.Attack, ally), Summary(PlanOf(encounter, 1)));
        }

        [Test]
        public void AMonsterTurnMovesThenAttacksAndCanEndTheFight()
        {
            var encounter = Started(Wild(At(Behaving(MonsterBehaviour.Hunter, attackDamage: HeroHealth), 4, 4)));

            var actionReport = PlayMonsterTurn(encounter, 1);

            CollectionAssert.AreEqual(
                new[]
                {
                    typeof(PieceMovedResult), typeof(PieceAttackedResult), typeof(PieceDamagedResult),
                    typeof(PieceDefeatedResult), typeof(EncounterEndedResult)
                },
                actionReport.CombatResults.Select(combatResult => combatResult.GetType()));
            Assert.AreEqual(EncounterPhase.Lost, encounter.Phase);
        }
    }
}

using NUnit.Framework;
using static Game.Combat.Tests.CombatTestData;

namespace Game.Combat.Tests
{
    public class AttackTests
    {
        [Test]
        public void AnAttackWorksAtTheEdgeOfTheRangeAndNotOneSquareFurther()
        {
            var settings = Settings();
            settings.heroAttackRange = 2;
            var encounter = new Encounter(Wild(At(Monster(), 5, 2), At(Monster(), 6, 2)), settings);
            encounter.PerformAction(new PlaceHeroAction(Square(4, 1)));
            var hero = PlayerHeroNumber(encounter);

            CollectionAssert.AreEqual(new[] { 1 }, encounter.FindAttackTargets(hero));
            Assert.AreEqual(ActionRefusal.TargetOutOfRange, encounter.CheckAction(new AttackAction(hero, 2)));
            Assert.AreEqual(ActionRefusal.None, encounter.CheckAction(new AttackAction(hero, 1)));
        }

        [Test]
        public void TheDamageIsTheAttackStat()
        {
            var encounter = Started(Wild(At(Monster(health: 5), 4, 2)));

            var actionReport = encounter.PerformAction(new AttackAction(PlayerHeroNumber(encounter), 1));

            var attacked = (PieceAttackedResult)actionReport.CombatResults[0];
            Assert.AreEqual((PlayerHeroNumber(encounter), 1),
                (attacked.AttackerPieceNumber, attacked.TargetPieceNumber));
            var damaged = (PieceDamagedResult)actionReport.CombatResults[1];
            Assert.AreEqual((1, 2, 3), (damaged.PieceNumber, damaged.Damage, damaged.HealthLeft));
        }

        [Test]
        public void APieceCannotAttackItsOwnSideOrAPieceThatIsGone()
        {
            var encounter = Started(Wild(At(Monster(), 4, 6)));
            var hero = PlayerHeroNumber(encounter);
            var ally = encounter.AddMonster(CombatSide.Player, Monster(), Square(4, 2)).PieceNumber;

            Assert.AreEqual(ActionRefusal.TargetOnOwnSide, encounter.CheckAction(new AttackAction(hero, ally)));
            Assert.AreEqual(ActionRefusal.PieceNotOnGrid, encounter.CheckAction(new AttackAction(hero, 99)));
        }

        [Test]
        public void ADefeatedPieceLeavesTheGridAndItsSquareIsFree()
        {
            var encounter = Started(Wild(At(Monster(health: 1), 4, 2), At(Monster(), 1, 7)));
            var hero = PlayerHeroNumber(encounter);

            var actionReport = encounter.PerformAction(new AttackAction(hero, 1));

            Assert.IsInstanceOf<PieceDefeatedResult>(actionReport.CombatResults[2]);
            Assert.AreEqual(0, ((PieceDamagedResult)actionReport.CombatResults[1]).HealthLeft);
            Assert.IsNull(encounter.FindPiece(1));
            Assert.IsTrue(encounter.PerformAction(new MoveAction(hero, Square(4, 2))).IsAllowed);
        }
    }
}

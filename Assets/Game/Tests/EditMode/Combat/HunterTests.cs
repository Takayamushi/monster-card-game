using System.Linq;
using Game.Data;
using NUnit.Framework;
using static Game.Combat.Tests.CombatTestData;

namespace Game.Combat.Tests
{
    public class HunterTests
    {
        [Test]
        public void ItAttacksTheNearestOpponent()
        {
            var encounter = Started(Wild(At(Behaving(MonsterBehaviour.Hunter), 4, 4)));
            encounter.AddMonster(CombatSide.Player, Monster(health: 1), Square(7, 7));

            Assert.AreEqual((Square(4, 2), MonsterActType.Attack, PlayerHeroNumber(encounter)),
                Summary(PlanOf(encounter, 1)));
        }

        [Test]
        public void NearestIsCountedInStepsToWalkAndNotInAStraightLine()
        {
            // Behind the wall is only 3 away in a line, but far to walk.
            var encounter = Started(Wild(At(Behaving(MonsterBehaviour.Hunter), 2, 5), At(Monster(), 1, 4),
                At(Monster(), 2, 4), At(Monster(), 3, 4), At(Monster(), 4, 4)), 7, 1);
            encounter.AddMonster(CombatSide.Player, Monster(), Square(2, 2));
            var openAlly = encounter.AddMonster(CombatSide.Player, Monster(), Square(6, 6)).PieceNumber;

            var path = PlanOf(encounter, 1).Path;
            Assert.Less(CombatGrid.Distance(path[path.Count - 1], encounter.FindPiece(openAlly).Square), 5);
            PlayMonsterTurn(encounter, 1);
            Assert.AreEqual((MonsterActType.Attack, openAlly),
                (PlanOf(encounter, 1).MonsterActType, PlanOf(encounter, 1).TargetPieceNumber));
        }

        [Test]
        public void ItStopsAsSoonAsItsTargetIsInRange()
        {
            var encounter = Started(Wild(At(Behaving(MonsterBehaviour.Hunter, attackRange: 3), 4, 5)));

            Assert.AreEqual((Square(4, 4), MonsterActType.Attack, PlayerHeroNumber(encounter)),
                Summary(PlanOf(encounter, 1)));
        }
    }
}

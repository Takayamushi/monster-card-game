using System.Linq;
using Game.Data;
using NUnit.Framework;
using static Game.Combat.Tests.CombatTestData;

namespace Game.Combat.Tests
{
    public class SniperTests
    {
        [Test]
        public void ItAttacksTheWeakestOpponentItCanHitAndNotTheNearest()
        {
            var encounter = Started(Wild(At(Behaving(MonsterBehaviour.Sniper, attackRange: 2), 4, 5)));
            encounter.AddMonster(CombatSide.Player, Monster(health: 5), Square(4, 4));
            var weakest = encounter.AddMonster(CombatSide.Player, Monster(health: 2), Square(7, 7)).PieceNumber;

            var monsterPlan = PlanOf(encounter, 1);

            Assert.AreEqual((MonsterActType.Attack, weakest),
                (monsterPlan.MonsterActType, monsterPlan.TargetPieceNumber));
        }

        [Test]
        public void ItStandsAsFarFromOpponentsAsItsRangeAllows()
        {
            var encounter = Started(Wild(At(Behaving(MonsterBehaviour.Sniper, attackRange: 3), 4, 2)));

            Assert.AreEqual((Square(4, 4), MonsterActType.Attack, PlayerHeroNumber(encounter)),
                Summary(PlanOf(encounter, 1)));
        }

        [Test]
        public void WithNobodyToHitItWalksTowardsTheNearestOpponent()
        {
            var encounter = Started(Wild(At(Behaving(MonsterBehaviour.Sniper, moveDistance: 1, attackRange: 2), 4, 7)));

            Assert.AreEqual((Square(4, 6), MonsterActType.None, 0), Summary(PlanOf(encounter, 1)));
        }

        [Test]
        public void HeldItAttacksTheWeakestInRange()
        {
            var encounter = Started(Wild(At(Behaving(MonsterBehaviour.Sniper, attackRange: 3), 4, 4)));
            var weakest = encounter.AddMonster(CombatSide.Player, Monster(health: 2), Square(4, 5)).PieceNumber;
            ((MonsterPiece)encounter.FindPiece(1)).TurnsHeld = 1;

            Assert.AreEqual((Square(4, 4), MonsterActType.Attack, weakest), Summary(PlanOf(encounter, 1)));
        }
    }
}

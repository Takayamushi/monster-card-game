using Game.Combat;
using Game.Data;
using NUnit.Framework;
using static Game.Combat.Tests.CombatTestData;
using static Game.Enemy.Tests.EnemyTestData;

namespace Game.Enemy.Tests
{
    public class PlaceMonsterTests
    {
        [Test]
        public void ItPlacesTheMonsterWithTheHighestCostItCanPay()
        {
            var cheap = Costing(1);
            var affordable = Costing(2);
            var encounter = FightAgainstLeader(20, Square(4, 7), cheap, affordable, Costing(3));

            Assert.AreEqual(InHand(encounter, affordable), ((PlayMonsterAction)NextAction(encounter)).CardNumber);
        }

        [Test]
        public void OnEqualCostItPlacesTheOneHeldLongest()
        {
            var first = Costing(2);
            var encounter = FightAgainstLeader(20, Square(4, 7), first, Costing(2));

            Assert.AreEqual(InHand(encounter, first), ((PlayMonsterAction)NextAction(encounter)).CardNumber);
        }

        [Test]
        public void ShortRangeGoesClosestToTheHeroAndLongRangeFurthestFromEveryone()
        {
            var archer = Monster();
            SetAttackRange(archer, 3);
            var close = FightAgainstLeader(20, Square(4, 7), Monster());
            var far = FightAgainstLeader(20, Square(7, 1), archer);

            Assert.AreEqual(Square(4, 3), ((PlayMonsterAction)NextAction(close)).Square);
            Assert.AreEqual(Square(2, 1), ((PlayMonsterAction)NextAction(far)).Square);
        }

        [Test]
        public void ItKeepsToTheMonsterLimit()
        {
            var encounter = FightAgainstLeader(20, Square(4, 7), Monster());
            for (var column = 1; column <= encounter.MonsterLimit; column++)
                Add(encounter, CombatSide.Player, Monster(), column, 7);

            Assert.IsNotInstanceOf<PlayMonsterAction>(NextAction(encounter));
        }

        private static MonsterCard Costing(int manaCost)
        {
            var monsterCard = Monster();
            SetManaCost(monsterCard, manaCost);
            return monsterCard;
        }
    }
}

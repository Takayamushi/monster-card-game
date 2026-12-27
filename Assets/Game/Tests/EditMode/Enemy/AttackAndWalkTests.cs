using Game.Combat;
using Game.Data;
using NUnit.Framework;
using static Game.Combat.Tests.CombatTestData;
using static Game.Enemy.Tests.EnemyTestData;

namespace Game.Enemy.Tests
{
    public class AttackAndWalkTests
    {
        [Test]
        public void ItDefeatsAMonsterRatherThanHitTheHero()
        {
            var encounter = FightAgainstLeader(20, Square(3, 1));
            var weak = Add(encounter, CombatSide.Enemy, Monster(health: 2), 5, 1);

            Assert.AreEqual(weak, ((AttackAction)NextAction(encounter)).TargetPieceNumber);
        }

        [Test]
        public void ItHitsTheHeroRatherThanAMonsterItCannotDefeat()
        {
            var encounter = FightAgainstLeader(20, Square(3, 1));
            Add(encounter, CombatSide.Enemy, Monster(health: 3), 5, 1);

            Assert.AreEqual(EnemyHero(encounter).PieceNumber,
                ((AttackAction)NextAction(encounter)).TargetPieceNumber);
        }

        [Test]
        public void ItHitsTheMonsterWithTheLeastHealth()
        {
            var encounter = FightAgainstLeader(20, Square(7, 7));
            Add(encounter, CombatSide.Enemy, Monster(health: 9), 3, 1);
            var weaker = Add(encounter, CombatSide.Enemy, Monster(health: 8), 5, 1);

            Assert.AreEqual(weaker, ((AttackAction)NextAction(encounter)).TargetPieceNumber);
        }

        [Test]
        public void ItAttacksFromTheSquareWithTheLeastDamageInReach()
        {
            var encounter = FightAgainstLeader(20, Square(4, 3));
            // Its reach covers D2 and E3, not C3.
            var archer = Monster(attackDamage: 5);
            SetMoveDistance(archer, 0);
            SetAttackRange(archer, 2);
            Add(encounter, CombatSide.Enemy, archer, 5, 1);

            Assert.AreEqual(Square(3, 3),
                ((MoveAction)HeroPlanner.ChooseNextAction(encounter, Template(HeroPriorityType.Attack))).Destination);
        }

        [Test]
        public void ItDoesNotWalkIntoDangerToAttack()
        {
            var encounter = FightAgainstLeader(20, Square(4, 7));
            var archer = Monster(health: 9, attackDamage: 5);
            SetMoveDistance(archer, 0);
            Add(encounter, CombatSide.Enemy, archer, 4, 4);
            Hero(encounter).Health = 5;

            Assert.IsInstanceOf<EndHeroTurnAction>(
                HeroPlanner.ChooseNextAction(encounter, Template(HeroPriorityType.Attack)));
        }

        [Test]
        public void ItDoesNotTakeAWalkWhoseWatchfulHitDefeatsIt()
        {
            var encounter = FightAgainstLeader(20, Square(7, 7));
            var watcher = With(MonsterKeyword.Watchful, Monster(health: 9, attackDamage: 5));
            SetMoveDistance(watcher, 0);
            Add(encounter, CombatSide.Enemy, watcher, 4, 3);
            Hero(encounter).Health = 5;
            var reckless = Template(HeroPriorityType.Attack, HeroPriorityType.WalkCloser);
            reckless.stopsProtectingItselfFromRound = 1;

            Assert.IsInstanceOf<EndHeroTurnAction>(HeroPlanner.ChooseNextAction(encounter, reckless));
        }

        [Test]
        public void ItWalksTheShortestWayAroundPieces()
        {
            var encounter = FightAgainstLeader(20, Square(4, 7));
            // The only gap in the wall on row 2 is column A.
            for (var column = 2; column <= 7; column++)
                Add(encounter, CombatSide.Player, Monster(), column, 2);

            var move = (MoveAction)HeroPlanner.ChooseNextAction(encounter, Template(HeroPriorityType.WalkCloser));

            Assert.AreEqual(Square(1, 1), move.Destination);
        }

        [Test]
        public void ItGetsAsCloseAsItCanWhenEveryWayIsBlocked()
        {
            var encounter = FightAgainstLeader(20, Square(4, 7));
            for (var column = 1; column <= 7; column++)
                Add(encounter, CombatSide.Player, Monster(), column, 3);

            var move = (MoveAction)HeroPlanner.ChooseNextAction(encounter, Template(HeroPriorityType.WalkCloser));

            Assert.AreEqual(Square(4, 2), move.Destination);
        }

        [Test]
        public void ItStaysWhereItIsWithATargetInRange()
        {
            var encounter = FightAgainstLeader(20, Square(4, 2));

            Assert.IsInstanceOf<EndHeroTurnAction>(
                HeroPlanner.ChooseNextAction(encounter, Template(HeroPriorityType.WalkCloser)));
        }
    }
}

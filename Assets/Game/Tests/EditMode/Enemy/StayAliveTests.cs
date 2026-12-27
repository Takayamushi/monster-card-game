using System.Linq;
using Game.Combat;
using Game.Data;
using NUnit.Framework;
using static Game.Combat.Tests.CombatTestData;
using static Game.Enemy.Tests.EnemyTestData;

namespace Game.Enemy.Tests
{
    public class StayAliveTests
    {
        [Test]
        public void ItWalksOutOfReachWhenItCouldBeDefeated()
        {
            var encounter = FightAgainstLeader(20, Square(7, 7));
            Add(encounter, CombatSide.Enemy, Slow(), 4, 3);
            Hero(encounter).Health = 3;

            var move = (MoveAction)NextAction(encounter);

            Assert.Greater(CombatGrid.Distance(move.Destination, Square(4, 3)), 2);
        }

        [Test]
        public void ItComesForwardWhenItWouldSurvive()
        {
            var encounter = FightAgainstLeader(20, Square(7, 7));
            Add(encounter, CombatSide.Enemy, Slow(), 4, 3);
            Hero(encounter).Health = 4;

            Assert.IsNull(StayAlive(encounter));
            Assert.AreEqual(Square(4, 2), ((MoveAction)NextAction(encounter)).Destination);
        }

        [Test]
        public void ItDefeatsWhatThreatensItWhenThatIsEnough()
        {
            var encounter = FightAgainstLeader(20, Square(7, 7));
            var threat = Add(encounter, CombatSide.Enemy, Monster(health: 2), 4, 2);
            Hero(encounter).Health = 3;

            Assert.AreEqual(threat, ((AttackAction)StayAlive(encounter)).TargetPieceNumber);
        }

        [Test]
        public void WithoutASafeSquareItUsesTheCardThatHelps()
        {
            AssertPlaysWhenCornered(Ability(AllowedTarget.HeroOrOwnMonster, 3, Effect<HealEffect>(3)));
            AssertPlaysWhenCornered(Ability(AllowedTarget.EnemyMonster, 3, Effect<HoldEffect>(durationInTurns: 1)));
            AssertPlaysWhenCornered(Ability(AllowedTarget.AnyEnemy, 3, Effect<DamageEffect>(5)));
            AssertPlaysWhenCornered(Equipment(Effect<BlockDamageEffect>(1)));
        }

        [Test]
        public void ItPushesAwayAThreatThatCannotComeBackInTime()
        {
            var push = Ability(AllowedTarget.AnyPiece, 3, Effect<PushEffect>(2));
            var encounter = Cornered(push, Monster(), 4, 3, moveDistance: 2);

            Assert.AreEqual(InHand(encounter, push), ((PlayAbilityAction)StayAlive(encounter)).CardNumber);
        }

        [Test]
        public void ItJumpsToASafeSquareAtLast()
        {
            var jump = Ability(AllowedTarget.Hero, 3, Effect<JumpEffect>());
            var encounter = Cornered(jump, Monster(), 4, 3, moveDistance: 1);

            var play = (PlayAbilityAction)StayAlive(encounter);

            Assert.Greater(CombatGrid.Distance(play.TargetSquare, Square(4, 3)), 2);
        }

        [Test]
        public void ItFightsOnWhenNothingHelps()
        {
            var encounter = FightAgainstLeader(20, Square(7, 7));
            var threat = Add(encounter, CombatSide.Enemy, Fast(), 4, 2);
            Hero(encounter).Health = 1;

            Assert.IsNull(StayAlive(encounter));
            Assert.AreEqual(threat, ((AttackAction)NextAction(encounter)).TargetPieceNumber);
        }

        [Test]
        public void AHeldMonsterOnlyThreatensFromWhereItStands()
        {
            var encounter = FightAgainstLeader(20, Square(7, 7));
            var monster = Add(encounter, CombatSide.Enemy, Fast(), 4, 4);
            Hero(encounter).Health = 1;
            ((MonsterPiece)encounter.FindPiece(monster)).TurnsHeld = 1;

            Assert.IsNull(StayAlive(encounter));
        }

        [Test]
        public void FromASetRoundItNoLongerProtectsItself()
        {
            var encounter = FightAgainstLeader(20, Square(7, 7));
            Add(encounter, CombatSide.Enemy, Slow(), 4, 3);
            Hero(encounter).Health = 3;
            var reckless = Template(StandardOrder);
            reckless.stopsProtectingItselfFromRound = 1;

            Assert.AreEqual(Square(4, 2),
                ((MoveAction)HeroPlanner.ChooseNextAction(encounter, reckless)).Destination);
        }

        private static MonsterCard Slow() => WithMove(Monster(), 1);

        private static MonsterCard Fast() => WithMove(Monster(), 20);

        private static MonsterCard WithMove(MonsterCard monsterCard, int moveDistance)
        {
            SetMoveDistance(monsterCard, moveDistance);
            return monsterCard;
        }

        private static CombatAction StayAlive(Encounter encounter)
        {
            var combatAction = HeroPlanner.ChooseNextAction(encounter, Template(HeroPriorityType.StayAlive));
            return combatAction is EndHeroTurnAction ? null : combatAction;
        }

        /// <summary>A hero with 3 health that has used its move, with a monster in reach and one card.</summary>
        private static Encounter Cornered(CardDefinition card, MonsterCard threat, int column, int row,
            int moveDistance)
        {
            var encounter = FightAgainstLeader(20, Square(7, 7), card);
            Add(encounter, CombatSide.Enemy, WithMove(threat, moveDistance), column, row);
            Hero(encounter).Health = 3;
            encounter.TurnOrder.HasMoved = true;
            return encounter;
        }

        private static void AssertPlaysWhenCornered(CardDefinition card)
        {
            var encounter = Cornered(card, Monster(), 4, 3, moveDistance: 3);

            Assert.AreEqual(InHand(encounter, card), ((PlayCardAction)StayAlive(encounter)).CardNumber,
                card.cardEffects.Single().effect.GetType().Name);
        }
    }
}

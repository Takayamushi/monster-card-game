using System.Linq;
using Game.Combat;
using Game.Data;
using NUnit.Framework;
using static Game.Combat.Tests.CombatTestData;
using static Game.Enemy.Tests.EnemyTestData;

namespace Game.Enemy.Tests
{
    public class PlayCardTests
    {
        [Test]
        public void EveryEffectOfACardHasARule()
        {
            var effectTypes = typeof(CardEffect).Assembly.GetTypes().Where(type => !type.IsAbstract
                && (typeof(OneTimeEffect).IsAssignableFrom(type) || typeof(WhileHeldEffect).IsAssignableFrom(type)));

            foreach (var effectType in effectTypes)
                Assert.IsTrue(CardUses.HasRuleFor(effectType), effectType.Name);
        }

        [Test]
        public void DamageDefeatsAMonsterOrHitsTheHeroButNeverJustHurtsAMonster()
        {
            var bolt = Ability(AllowedTarget.AnyEnemy, 3, Effect<DamageEffect>(3));
            var encounter = FightAgainstLeader(20, Square(4, 4), bolt);
            var monster = Add(encounter, CombatSide.Enemy, Monster(health: 4), 3, 3);

            Assert.AreEqual(EnemyHero(encounter).PieceNumber, PlayedAbility(PlayCard(encounter)).TargetPieceNumber);

            encounter.FindPiece(monster).Health = 3;
            Assert.AreEqual(monster, PlayedAbility(PlayCard(encounter)).TargetPieceNumber);

            var heroOutOfReach = FightAgainstLeader(20, Square(4, 7), bolt);
            Add(heroOutOfReach, CombatSide.Enemy, Monster(health: 4), 3, 3);
            Assert.IsNull(PlayCard(heroOutOfReach));
        }

        [Test]
        public void ChooseTargetSendsAMonsterAtTheHeroOnlyWhenItWouldNotGoThereItself()
        {
            var scent = Ability(AllowedTarget.OwnMonster, 3, Effect<ChooseTargetEffect>(durationInTurns: 1));
            var encounter = FightAgainstLeader(20, Square(2, 5), scent);
            // A Hunter goes for the nearest opponent, which is the monster on C5.
            var hunter = Add(encounter, CombatSide.Player, BattleReadyHunter(), 4, 4);
            var decoy = Add(encounter, CombatSide.Enemy, Monster(health: 9), 4, 5);

            var play = PlayedAbility(PlayCard(encounter));
            Assert.AreEqual((hunter, EnemyHero(encounter).PieceNumber),
                (play.TargetPieceNumber, play.ChosenTargetPieceNumber));

            encounter.RemovePiece(encounter.FindPiece(decoy));
            Assert.IsNull(PlayCard(encounter));
        }

        [Test]
        public void HoldStopsTheStrongestMonsterThatHasToWalkToHit()
        {
            var snare = Ability(AllowedTarget.EnemyMonster, 3, Effect<HoldEffect>(durationInTurns: 1));
            var encounter = FightAgainstLeader(20, Square(7, 7), snare);
            Add(encounter, CombatSide.Enemy, Monster(attackDamage: 9), 4, 2);
            Assert.IsNull(PlayCard(encounter), "It hits from where it stands, so holding it is no use.");

            Add(encounter, CombatSide.Enemy, Monster(attackDamage: 2), 3, 3);
            var strongest = Add(encounter, CombatSide.Enemy, Monster(attackDamage: 3), 5, 3);
            Assert.AreEqual(strongest, PlayedAbility(PlayCard(encounter)).TargetPieceNumber);
        }

        [Test]
        public void HealWaitsUntilNothingIsWastedAndGoesToTheHeroFirst()
        {
            var mend = Ability(AllowedTarget.HeroOrOwnMonster, 3, Effect<HealEffect>(3));
            var encounter = FightAgainstLeader(20, Square(7, 7), mend);
            var monster = Add(encounter, CombatSide.Player, Monster(health: 9), 4, 2);
            Hero(encounter).Health = HeroHealth - 2;
            Assert.IsNull(PlayCard(encounter));

            encounter.FindPiece(monster).Health = 6;
            Assert.AreEqual(monster, PlayedAbility(PlayCard(encounter)).TargetPieceNumber);

            Hero(encounter).Health = HeroHealth - 3;
            Assert.AreEqual(Hero(encounter).PieceNumber, PlayedAbility(PlayCard(encounter)).TargetPieceNumber);
        }

        [Test]
        public void FightingEquipmentGoesToTheHealthiestMonsterAndProtectionToTheHero()
        {
            foreach (var fighting in new[]
                     { Effect<AttackBonusEffect>(1), Effect<MoveBonusEffect>(1), Effect<RangeBonusEffect>(1) })
            {
                var encounter = FightAgainstLeader(20, Square(7, 7), Equipment(fighting));
                Assert.AreEqual(Hero(encounter).PieceNumber, HolderOf(PlayCard(encounter)));

                Add(encounter, CombatSide.Player, Monster(health: 4), 3, 1);
                var healthiest = Add(encounter, CombatSide.Player, Monster(health: 5), 5, 1);
                Assert.AreEqual(healthiest, HolderOf(PlayCard(encounter)));
            }

            foreach (var protecting in new[] { Effect<HealthBonusEffect>(1), Effect<BlockDamageEffect>(1) })
            {
                var encounter = FightAgainstLeader(20, Square(7, 7), Equipment(protecting));
                Add(encounter, CombatSide.Player, Monster(), 3, 1);
                Assert.AreEqual(Hero(encounter).PieceNumber, HolderOf(PlayCard(encounter)));
            }
        }

        [Test]
        public void PushAndJumpAreKeptForDanger()
        {
            var encounter = FightAgainstLeader(20, Square(4, 3),
                Ability(AllowedTarget.AnyPiece, 3, Effect<PushEffect>(2)),
                Ability(AllowedTarget.Hero, 3, Effect<JumpEffect>()));

            Assert.IsNull(PlayCard(encounter));
        }

        private static CombatAction PlayCard(Encounter encounter)
        {
            var combatAction = HeroPlanner.ChooseNextAction(encounter, Template(HeroPriorityType.PlayCard));
            return combatAction is EndHeroTurnAction ? null : combatAction;
        }

        private static PlayAbilityAction PlayedAbility(CombatAction combatAction) => (PlayAbilityAction)combatAction;

        private static int HolderOf(CombatAction combatAction) =>
            ((PlayEquipmentAction)combatAction).TargetPieceNumber;

        private static MonsterCard BattleReadyHunter() =>
            With(MonsterKeyword.BattleReady, Behaving(MonsterBehaviour.Hunter));
    }
}

using System;
using Game.Combat;
using Game.Data;
using NUnit.Framework;
using static Game.Combat.Tests.CombatTestData;
using static Game.Enemy.Tests.EnemyTestData;

namespace Game.Enemy.Tests
{
    public class EnemyAiTemplateTests
    {
        [Test]
        public void EveryPriorityHasRules()
        {
            foreach (HeroPriorityType heroPriorityType in Enum.GetValues(typeof(HeroPriorityType)))
                Assert.IsTrue(HeroPriorities.Has(heroPriorityType), heroPriorityType.ToString());
        }

        [Test]
        public void TheOrderOfTheTemplateDecidesWhatComesFirst()
        {
            var encounter = FightAgainstLeader(20, Square(4, 2), Monster());

            Assert.IsInstanceOf<PlayMonsterAction>(HeroPlanner.ChooseNextAction(encounter,
                Template(HeroPriorityType.PlaceMonster, HeroPriorityType.Attack)));
            Assert.IsInstanceOf<AttackAction>(HeroPlanner.ChooseNextAction(encounter,
                Template(HeroPriorityType.Attack, HeroPriorityType.PlaceMonster)));
        }

        [Test]
        public void APriorityThatIsLeftOutIsNeverConsidered()
        {
            var encounter = FightAgainstLeader(20, Square(4, 7), Monster());

            Assert.IsInstanceOf<EndHeroTurnAction>(
                HeroPlanner.ChooseNextAction(encounter, Template(HeroPriorityType.Attack)));
        }
    }
}

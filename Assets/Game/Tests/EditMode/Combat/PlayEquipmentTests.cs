using Game.Data;
using NUnit.Framework;
using static Game.Combat.Tests.CombatTestData;

namespace Game.Combat.Tests
{
    public class PlayEquipmentTests
    {
        [Test]
        public void EquipmentAddsItsBonusesToItsHolder()
        {
            var equipmentCard = Equipment(Effect<HealthBonusEffect>(4), Effect<AttackBonusEffect>(1),
                Effect<MoveBonusEffect>(-1), Effect<RangeBonusEffect>(2));
            var encounter = StartedWithCards(Wild(At(Monster(), 7, 7)), equipmentCard);
            var hero = encounter.FindHero(CombatSide.Player);

            encounter.PerformAction(new PlayEquipmentAction(hero.PieceNumber, InHand(encounter, equipmentCard),
                hero.PieceNumber));

            Assert.AreEqual((24, 24, 3, 2, 3), (hero.Health, hero.MaximumHealth, hero.AttackDamage,
                hero.MoveDistance, hero.AttackRange));
            Assert.AreEqual(1, hero.Equipment.Count);
        }

        [Test]
        public void EquipmentReachesAnOwnMonsterAtAnyDistanceButNeverAnEnemy()
        {
            var equipmentCard = Equipment(Effect<AttackBonusEffect>(1));
            var encounter = StartedWithCards(Wild(At(Monster(), 7, 6)), equipmentCard);
            var ally = encounter.AddMonster(CombatSide.Player, Monster(), Square(1, 7)).PieceNumber;
            var hero = PlayerHeroNumber(encounter);
            var cardNumber = InHand(encounter, equipmentCard);

            Assert.AreEqual(ActionRefusal.TargetNotAllowed,
                encounter.CheckAction(new PlayEquipmentAction(hero, cardNumber, 1)));
            Assert.AreEqual(ActionRefusal.None,
                encounter.CheckAction(new PlayEquipmentAction(hero, cardNumber, ally)));
        }

        [Test]
        public void BlockDamageLowersAHitButNeverBelowOne()
        {
            var equipmentCard = Equipment(Effect<BlockDamageEffect>(5));
            var encounter = StartedWithCards(Wild(At(Monster(), 7, 7)), equipmentCard);
            var hero = encounter.FindHero(CombatSide.Player);
            encounter.PerformAction(new PlayEquipmentAction(hero.PieceNumber, InHand(encounter, equipmentCard),
                hero.PieceNumber));

            encounter.DamagePiece(hero, 3, new System.Collections.Generic.List<CombatResult>());

            Assert.AreEqual(HeroHealth - 1, hero.Health);
        }

        [Test]
        public void EquipmentOfADefeatedMonsterGoesToTheDiscardPile()
        {
            var equipmentCard = Equipment(Effect<HealthBonusEffect>(1));
            var encounter = StartedWithCards(Wild(At(Monster(), 7, 7)), equipmentCard);
            var ally = encounter.AddMonster(CombatSide.Player, Monster(health: 2), Square(1, 1)).PieceNumber;
            encounter.PerformAction(new PlayEquipmentAction(PlayerHeroNumber(encounter),
                InHand(encounter, equipmentCard), ally));

            encounter.DamagePiece(encounter.FindPiece(ally), 9, new System.Collections.Generic.List<CombatResult>());

            Assert.AreSame(equipmentCard, encounter.CardsOf(CombatSide.Player).Piles.DiscardPile[0].Card);
        }
    }
}

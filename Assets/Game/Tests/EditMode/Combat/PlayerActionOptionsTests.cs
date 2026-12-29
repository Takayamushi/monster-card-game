using System.Linq;
using Game.Data;
using NUnit.Framework;
using static Game.Combat.Tests.CombatTestData;

namespace Game.Combat.Tests
{
    public class PlayerActionOptionsTests
    {
        [Test]
        public void PlacementLightsTheFreeStartSquares()
        {
            var encounter = new Encounter(Wild(At(Monster(), 4, 2)), Settings());

            var placementOptions = PlayerActionOptions.ForPlacement(encounter);

            Assert.AreEqual(13, placementOptions.Count);
            Assert.IsFalse(placementOptions.Any(option => option.Square == Square(4, 2)));
            Assert.AreEqual(ActionRefusal.SquareTaken,
                PlayerActionOptions.RefusalForPlacementAt(encounter, Square(4, 2)));
            Assert.AreEqual(ActionRefusal.SquareOutsideStartRows,
                PlayerActionOptions.RefusalForPlacementAt(encounter, Square(4, 3)));
        }

        [Test]
        public void TheHerosOptionsAreWalksAndAttacksTheRulesAllow()
        {
            var encounter = Started(Wild(At(Monster(), 4, 2), At(Monster(), 7, 7)));
            var hero = PlayerHeroNumber(encounter);

            var heroOptions = PlayerActionOptions.ForHero(encounter, hero);

            Assert.IsTrue(heroOptions.All(option =>
                encounter.CheckAction(option.CombatAction) == ActionRefusal.None));
            CollectionAssert.AreEqual(new[] { 1 },
                heroOptions.Where(option => option.PieceNumber != 0).Select(option => option.PieceNumber));
            CollectionAssert.AreEquivalent(encounter.FindReachableSquares(hero),
                heroOptions.Where(option => option.PieceNumber == 0).Select(option => option.Square));
            Assert.AreNotEqual(ActionRefusal.None,
                PlayerActionOptions.RefusalForHeroAt(encounter, hero, Square(7, 7)));
            Assert.AreEqual(ActionRefusal.None,
                PlayerActionOptions.RefusalForHeroAt(encounter, hero, Square(4, 1)));
        }

        [Test]
        public void ADamageCardLightsOnlyEnemiesInReach()
        {
            var card = Ability(AllowedTarget.AnyEnemy, 3, Damage(3));
            var encounter = StartedWithCards(Wild(At(Monster(), 4, 4), At(Monster(), 7, 7)), card);
            var hero = PlayerHeroNumber(encounter);
            var cardNumber = InHand(encounter, card);

            var cardOptions = PlayerActionOptions.ForCard(encounter, hero, cardNumber);

            CollectionAssert.AreEqual(new[] { 1 }, cardOptions.Select(option => option.PieceNumber));
            Assert.AreEqual(ActionRefusal.TargetOutOfRange,
                PlayerActionOptions.RefusalForCardAt(encounter, hero, cardNumber, Square(7, 7)));
            Assert.IsFalse(PlayerActionOptions.UsesSquare(card));
        }

        [Test]
        public void AMonsterCardLightsFreeSquaresNearTheHero()
        {
            var card = Monster();
            var encounter = StartedWithCards(Wild(At(Monster(), 4, 2)), card);
            var hero = PlayerHeroNumber(encounter);

            var cardOptions = PlayerActionOptions.ForCard(encounter, hero, InHand(encounter, card));

            Assert.IsNotEmpty(cardOptions);
            Assert.IsTrue(cardOptions.All(option => encounter.Grid.IsFree(option.Square)
                                                    && CombatGrid.Distance(option.Square, Square(4, 1)) <= 2));
            Assert.IsTrue(PlayerActionOptions.UsesSquare(card));
        }

        [Test]
        public void ACardWithTwoChoicesListsEachPair()
        {
            var card = Ability(AllowedTarget.OwnMonster, 3, ChooseTarget(1));
            var encounter = StartedWithCards(Wild(At(Monster(), 6, 7), At(Monster(), 7, 7)), card);
            var ally = (MonsterPiece)encounter.FindPiece(
                encounter.AddMonster(CombatSide.Player, Monster(), Square(3, 1)).PieceNumber);
            ally.PlacedInRound = 0;

            var cardOptions = PlayerActionOptions.ForCard(encounter, PlayerHeroNumber(encounter),
                InHand(encounter, card));

            Assert.AreEqual(2, cardOptions.Count);
            Assert.IsTrue(cardOptions.All(option => option.PieceNumber == ally.PieceNumber));
            CollectionAssert.AreEquivalent(new[] { Square(6, 7), Square(7, 7) },
                cardOptions.Select(option => option.ChosenTargetSquare));
        }
    }
}

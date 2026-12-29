using NUnit.Framework;
using static Game.Combat.Tests.CombatTestData;

namespace Game.Combat.Tests
{
    public class PlayMonsterTests
    {
        [Test]
        public void AMonsterIsPlacedNearTheHeroForItsManaAndWaitsForTheNextRound()
        {
            var monsterCard = Monster(speed: 9);
            SetManaCost(monsterCard, 2);
            var encounter = StartedWithCards(Wild(At(Monster(speed: 1), 7, 7)), monsterCard);
            var hero = PlayerHeroNumber(encounter);

            var report = encounter.PerformAction(
                new PlayMonsterAction(hero, InHand(encounter, monsterCard), Square(3, 2)));

            Assert.AreEqual(ActionRefusal.None, report.ActionRefusal);
            var ally = (MonsterPiece)encounter.FindPiece(3);
            Assert.AreEqual((CombatSide.Player, Square(3, 2)), (ally.Side, ally.Square));
            Assert.AreEqual(0, encounter.FindHero(CombatSide.Player).Mana);
            // Only the two cards that fill up the starting hand are left.
            Assert.AreEqual(2, encounter.CardsOf(CombatSide.Player).Piles.Hand.Count);
            EndTurn(encounter);
            Assert.AreNotEqual(ally.PieceNumber, encounter.TurnOrder.ActivePieceNumber);
        }

        [Test]
        public void APlacementThatBreaksARuleIsRefusedAndChangesNothing()
        {
            var monsterCard = Monster();
            var dearCard = Monster();
            SetManaCost(dearCard, 3);
            var encounter = StartedWithCards(Wild(At(Monster(), 4, 2)), monsterCard, dearCard);
            var hero = PlayerHeroNumber(encounter);
            var cardNumber = InHand(encounter, monsterCard);

            Assert.AreEqual(ActionRefusal.TooFarFromHero,
                encounter.CheckAction(new PlayMonsterAction(hero, cardNumber, Square(5, 3))));
            Assert.AreEqual(ActionRefusal.SquareTaken,
                encounter.CheckAction(new PlayMonsterAction(hero, cardNumber, Square(4, 2))));
            Assert.AreEqual(ActionRefusal.SquareOutsideGrid,
                encounter.CheckAction(new PlayMonsterAction(hero, cardNumber, Square(4, 0))));
            Assert.AreEqual(ActionRefusal.NotEnoughMana, encounter.PerformAction(
                new PlayMonsterAction(hero, InHand(encounter, dearCard), Square(3, 1))).ActionRefusal);
            Assert.AreEqual(ActionRefusal.CardNotInHand,
                encounter.CheckAction(new PlayMonsterAction(hero, 99, Square(3, 1))));
            Assert.AreEqual(3, encounter.CardsOf(CombatSide.Player).Piles.Hand.Count);
            Assert.AreEqual(2, encounter.FindHero(CombatSide.Player).Mana);
        }

        [Test]
        public void ASideCannotGoOverTheEncountersMonsterLimit()
        {
            var monsterCard = Monster();
            var encounterDefinition = Wild(At(Monster(), 7, 7));
            encounterDefinition.playerMonsterLimit = 1;
            var encounter = StartedWithCards(encounterDefinition, monsterCard);
            encounter.AddMonster(CombatSide.Player, Monster(), Square(1, 1));

            Assert.AreEqual(ActionRefusal.MonsterLimitReached, encounter.CheckAction(new PlayMonsterAction(
                PlayerHeroNumber(encounter), InHand(encounter, monsterCard), Square(3, 1))));
        }

        [Test]
        public void AChosenMonsterLimitReplacesTheEncountersAndCopiesKeepIt()
        {
            var encounterDefinition = Wild(At(Monster(), 7, 7));
            encounterDefinition.playerMonsterLimit = 2;

            Assert.That(new Encounter(encounterDefinition, Settings()).MonsterLimit, Is.EqualTo(2));
            var encounter = new Encounter(encounterDefinition, Settings(), monsterLimit: 1);
            Assert.That(encounter.MonsterLimit, Is.EqualTo(1));
            Assert.That(encounter.Copy().MonsterLimit, Is.EqualTo(1));
        }

        [Test]
        public void ADefeatedMonstersCardGoesToTheDiscardPile()
        {
            var monsterCard = Monster(health: 1);
            SetManaCost(monsterCard, 1);
            var encounterDefinition = Wild(At(Monster(), 7, 7));
            var encounter = StartedWithCards(encounterDefinition, monsterCard);
            encounter.PerformAction(new PlayMonsterAction(PlayerHeroNumber(encounter),
                InHand(encounter, monsterCard), Square(3, 1)));
            var ally = encounter.FindPiece(3);

            encounter.DamagePiece(ally, 1, new System.Collections.Generic.List<CombatResult>());

            Assert.AreSame(monsterCard, encounter.CardsOf(CombatSide.Player).Piles.DiscardPile[0].Card);
        }
    }
}

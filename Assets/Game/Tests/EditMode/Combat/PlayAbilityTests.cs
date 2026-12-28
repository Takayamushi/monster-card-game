using System.Linq;
using Game.Data;
using NUnit.Framework;
using static Game.Combat.Tests.CombatTestData;

namespace Game.Combat.Tests
{
    public class PlayAbilityTests
    {
        [Test]
        public void DamageHitsAnEnemyInReachAndCanWinTheFight()
        {
            var card = Ability(AllowedTarget.AnyEnemy, 3, Damage(3));
            var encounter = StartedWithCards(Wild(At(Monster(health: 3), 4, 4)), card);
            var hero = PlayerHeroNumber(encounter);

            encounter.PerformAction(new PlayAbilityAction(hero, InHand(encounter, card), 1));

            Assert.IsNull(encounter.FindPiece(1));
            Assert.AreEqual(EncounterPhase.Won, encounter.Phase);
            Assert.AreSame(card, encounter.CardsOf(CombatSide.Player).Piles.DiscardPile[0].Card);
        }

        [Test]
        public void ATargetOutOfReachOrOfTheWrongKindIsRefused()
        {
            var card = Ability(AllowedTarget.AnyEnemy, 3, Damage(3));
            var encounter = StartedWithCards(Wild(At(Monster(), 4, 5)), card);
            var hero = PlayerHeroNumber(encounter);
            var cardNumber = InHand(encounter, card);

            Assert.AreEqual(ActionRefusal.TargetOutOfRange,
                encounter.CheckAction(new PlayAbilityAction(hero, cardNumber, 1)));
            Assert.AreEqual(ActionRefusal.TargetNotAllowed,
                encounter.CheckAction(new PlayAbilityAction(hero, cardNumber, hero)));
            Assert.AreEqual(ActionRefusal.PieceNotOnGrid,
                encounter.CheckAction(new PlayAbilityAction(hero, cardNumber, 50)));
        }

        [Test]
        public void HealingStopsAtMaximumHealthAndIsRefusedAtFullHealth()
        {
            var card = Ability(AllowedTarget.HeroOrOwnMonster, 3, Heal(3));
            var encounter = StartedWithCards(Wild(At(Monster(), 7, 7)), card);
            var hero = encounter.FindHero(CombatSide.Player);
            var play = new PlayAbilityAction(hero.PieceNumber, InHand(encounter, card), hero.PieceNumber);

            Assert.AreEqual(ActionRefusal.TargetAtFullHealth, encounter.CheckAction(play));
            hero.Health -= 1;
            encounter.PerformAction(play);

            Assert.AreEqual(HeroHealth, hero.Health);
        }

        [Test]
        public void AJumpPassesPiecesAndDoesNotUseTheMove()
        {
            var card = Ability(AllowedTarget.Hero, 3, Jump());
            var encounter = StartedWithCards(Wild(At(Monster(), 4, 2)), card);
            var hero = PlayerHeroNumber(encounter);
            var cardNumber = InHand(encounter, card);

            Assert.AreEqual(ActionRefusal.SquareTaken,
                encounter.CheckAction(new PlayAbilityAction(hero, cardNumber, Square(4, 2))));
            Assert.AreEqual(ActionRefusal.TargetOutOfRange,
                encounter.CheckAction(new PlayAbilityAction(hero, cardNumber, Square(4, 5))));
            encounter.PerformAction(new PlayAbilityAction(hero, cardNumber, Square(4, 4)));

            Assert.AreEqual(Square(4, 4), encounter.FindPiece(hero).Square);
            Assert.IsFalse(encounter.TurnOrder.HasMoved);
        }

        [Test]
        public void APushInLineGoesStraightThroughPieces()
        {
            var encounter = Pushed(Square(4, 2), out var target, Square(4, 3));

            Assert.AreEqual(Square(4, 4), encounter.FindPiece(target).Square);
        }

        [Test]
        public void APushOffTheLineZigZagsForwardThenAcross()
        {
            var encounter = Pushed(Square(5, 2), out var target);

            Assert.AreEqual(Square(6, 3), encounter.FindPiece(target).Square);
        }

        [Test]
        public void APushStopsOnTheFurthestFreeSquareOfTheWay()
        {
            var encounter = Pushed(Square(4, 2), out var target, Square(4, 4));

            Assert.AreEqual(Square(4, 3), encounter.FindPiece(target).Square);
        }

        [Test]
        public void APushWithNowhereToGoAndAPushOfTheOwnHeroAreRefused()
        {
            var card = Ability(AllowedTarget.AnyPiece, 3, Push(2));
            var encounter = StartedWithCards(Wild(At(Monster(), 1, 1)), card);
            var hero = PlayerHeroNumber(encounter);
            var cardNumber = InHand(encounter, card);

            Assert.AreEqual(ActionRefusal.TargetCannotBePushed,
                encounter.CheckAction(new PlayAbilityAction(hero, cardNumber, 1)));
            Assert.AreEqual(ActionRefusal.TargetNotAllowed,
                encounter.CheckAction(new PlayAbilityAction(hero, cardNumber, hero)));
        }

        [Test]
        public void AMonsterCanBeSentAtAnEnemyForThisTurnOnly()
        {
            var card = Ability(AllowedTarget.OwnMonster, 3, ChooseTarget(1));
            var encounter = StartedWithCards(Wild(At(Monster(), 7, 7)), card);
            var ally = (MonsterPiece)encounter.FindPiece(
                encounter.AddMonster(CombatSide.Player, Monster(), Square(3, 1)).PieceNumber);
            var hero = PlayerHeroNumber(encounter);
            var cardNumber = InHand(encounter, card);

            // Placed this round, so it cannot act yet.
            ally.PlacedInRound = encounter.TurnOrder.Round;
            Assert.AreEqual(ActionRefusal.MonsterCannotActThisTurn,
                encounter.CheckAction(new PlayAbilityAction(hero, cardNumber, ally.PieceNumber, 1)));
            ally.PlacedInRound = 0;
            Assert.AreEqual(ActionRefusal.ChosenTargetNotAllowed,
                encounter.CheckAction(new PlayAbilityAction(hero, cardNumber, ally.PieceNumber, hero)));
            encounter.PerformAction(new PlayAbilityAction(hero, cardNumber, ally.PieceNumber, 1));

            Assert.AreEqual(1, ally.ChosenTargetPieceNumber);
            EndTurn(encounter);
            EndTurn(encounter);
            Assert.AreEqual(0, ally.ChosenTargetPieceNumber);
        }

        [Test]
        public void AHeldMonsterStaysHeldUntilItsNextTurnEnds()
        {
            var card = Ability(AllowedTarget.EnemyMonster, 3, Hold(1));
            var encounter = StartedWithCards(Wild(At(Monster(), 4, 3)), card);
            var enemy = (MonsterPiece)encounter.FindPiece(1);

            encounter.PerformAction(new PlayAbilityAction(PlayerHeroNumber(encounter), InHand(encounter, card), 1));
            EndTurn(encounter);

            Assert.AreEqual(1, enemy.TurnsHeld);
            EndTurn(encounter);
            Assert.AreEqual(0, enemy.TurnsHeld);
        }

        [Test]
        public void TheAbilitiesOfACardRunInOrderForOnePayment()
        {
            var card = Ability(AllowedTarget.AnyEnemy, 3, Damage(2), Push(2));
            var encounter = StartedWithCards(Wild(At(Monster(health: 5), 4, 2)), card);
            var hero = encounter.FindHero(CombatSide.Player);
            var manaBefore = hero.Mana;

            var actionReport = encounter.PerformAction(
                new PlayAbilityAction(hero.PieceNumber, InHand(encounter, card), 1));

            Assert.AreEqual(3, encounter.FindPiece(1).Health);
            Assert.AreEqual(Square(4, 4), encounter.FindPiece(1).Square);
            Assert.AreEqual(manaBefore - card.ManaCost, hero.Mana);
            var happened = actionReport.CombatResults
                .Where(result => result is PieceDamagedResult || result is PiecePushedResult)
                .Select(result => result.GetType());
            CollectionAssert.AreEqual(new[] { typeof(PieceDamagedResult), typeof(PiecePushedResult) }, happened);
        }

        [Test]
        public void EveryAbilityIsCheckedBeforeTheFirstOneRuns()
        {
            var card = Ability(AllowedTarget.HeroOrOwnMonster, 3, Damage(2), Heal(3));
            var encounter = StartedWithCards(Wild(At(Monster(), 7, 7)), card);
            var hero = encounter.FindHero(CombatSide.Player);
            var manaBefore = hero.Mana;

            var actionReport = encounter.PerformAction(
                new PlayAbilityAction(hero.PieceNumber, InHand(encounter, card), hero.PieceNumber));

            Assert.AreEqual(ActionRefusal.TargetAtFullHealth, actionReport.ActionRefusal);
            Assert.AreEqual((HeroHealth, manaBefore), (hero.Health, hero.Mana));
        }

        [Test]
        public void TheLaterAbilitiesAreLostWithTheMainTarget()
        {
            var card = Ability(AllowedTarget.AnyEnemy, 3, Damage(9), Push(2));
            var encounter = StartedWithCards(Wild(At(Monster(health: 3), 4, 2), At(Monster(), 7, 7)), card);

            var actionReport = encounter.PerformAction(
                new PlayAbilityAction(PlayerHeroNumber(encounter), InHand(encounter, card), 1));

            Assert.IsNull(encounter.FindPiece(1));
            Assert.IsFalse(actionReport.CombatResults.OfType<PiecePushedResult>().Any());
        }

        [Test]
        public void AScriptThatReachesTwoPiecesChangesBothEvenWhenTheFirstIsDefeated()
        {
            var bolt = Damage(3);
            bolt.abilityScript = UnityEngine.ScriptableObject.CreateInstance<TwoPieceScript>();
            var card = Ability(AllowedTarget.AnyEnemy, 3, bolt);
            var encounter = StartedWithCards(Wild(At(Monster(health: 3), 4, 3), At(Monster(health: 9), 7, 7)), card);

            encounter.PerformAction(new PlayAbilityAction(PlayerHeroNumber(encounter), InHand(encounter, card), 1));

            Assert.IsNull(encounter.FindPiece(1));
            Assert.AreEqual(6, encounter.FindPiece(2).Health);
        }

        [Test]
        public void AnEffectOnACopyOfTheFightLeavesTheOriginalAlone()
        {
            var encounter = StartedWithCards(Wild(At(Monster(), 4, 3)));
            var copy = encounter.Copy();

            HoldStill(copy.FindPiece(1));

            Assert.AreEqual(0, ((MonsterPiece)encounter.FindPiece(1)).TurnsHeld);
            Assert.AreEqual(3, encounter.FindPiece(1).MoveDistance);
            Assert.AreEqual(0, copy.FindPiece(1).MoveDistance);
        }

        /// <summary>A fight with the hero on D1 after pushing the first monster 2 squares.</summary>
        private static Encounter Pushed(UnityEngine.Vector2Int targetSquare, out int targetPieceNumber,
            params UnityEngine.Vector2Int[] otherSquares)
        {
            var card = Ability(AllowedTarget.AnyPiece, 3, Push(2));
            var monsters = new[] { targetSquare }.Concat(otherSquares)
                .Select(square => At(Monster(), square.x, square.y)).ToArray();
            var encounter = StartedWithCards(Wild(monsters), card);
            targetPieceNumber = 1;
            encounter.PerformAction(new PlayAbilityAction(PlayerHeroNumber(encounter), InHand(encounter, card), 1));
            return encounter;
        }
    }
}

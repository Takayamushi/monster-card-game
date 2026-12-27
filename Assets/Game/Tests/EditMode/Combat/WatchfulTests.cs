using System.Collections.Generic;
using System.Linq;
using Game.Data;
using NUnit.Framework;
using UnityEngine;
using static Game.Combat.Tests.CombatTestData;

namespace Game.Combat.Tests
{
    public class WatchfulTests
    {
        [Test]
        public void WalkingPastIsHitOnTheFirstSquareNextToIt()
        {
            var encounter = Started(Wild(At(Watchful(), 3, 2)));
            var hero = PlayerHeroNumber(encounter);

            // D1 to D2 is next to the Watchful monster, D3 and D4 are not.
            var results = encounter.PerformAction(new MoveAction(hero, Square(4, 4))).CombatResults;

            CollectionAssert.AreEqual(
                new[]
                {
                    typeof(PieceMovedResult), typeof(WatchfulHitResult), typeof(PieceDamagedResult), typeof(PieceMovedResult)
                }, results.Select(combatResult => combatResult.GetType()));
            CollectionAssert.AreEqual(new[] { Square(4, 1), Square(4, 2) }, ((PieceMovedResult)results[0]).Path);
            CollectionAssert.AreEqual(new[] { Square(4, 2), Square(4, 3), Square(4, 4) },
                ((PieceMovedResult)results[3]).Path);
            Assert.AreEqual((Square(4, 4), HeroHealth - 3),
                (encounter.FindPiece(hero).Square, encounter.FindPiece(hero).Health));
        }

        [Test]
        public void ItHitsOncePerRound()
        {
            var encounter = Started(Wild(At(Watchful(), 3, 3)));
            var hero = PlayerHeroNumber(encounter);
            var ally = encounter.AddMonster(CombatSide.Player, Monster(), Square(2, 2)).PieceNumber;
            encounter.PerformAction(new MoveAction(hero, Square(4, 3)));
            Assert.AreEqual(HeroHealth - 3, encounter.FindPiece(hero).Health);

            Walk(encounter, ally, Square(2, 2), Square(2, 3));
            Assert.AreEqual(5, encounter.FindPiece(ally).Health);

            PlayMonsterTurn(encounter, 1);
            Walk(encounter, ally, Square(2, 3), Square(2, 2), Square(2, 3));
            Assert.AreEqual(2, encounter.FindPiece(ally).Health);
        }

        [Test]
        public void OnlyOpponentsOnTheFourSidesAreHit()
        {
            var encounter = Started(Wild(At(Watchful(attackRange: 3), 3, 3), At(Monster(), 1, 3)));
            var hero = PlayerHeroNumber(encounter);

            encounter.PerformAction(new MoveAction(hero, Square(4, 2)));
            Walk(encounter, 2, Square(1, 3), Square(2, 3));

            Assert.AreEqual((HeroHealth, 5), (encounter.FindPiece(hero).Health, encounter.FindPiece(2).Health));
        }

        [Test]
        public void PlacingAMonsterNextToItIsNotHit()
        {
            var monsterCard = Monster();
            var encounter = StartedWithCards(Wild(At(Watchful(), 4, 3)), monsterCard);
            var hero = PlayerHeroNumber(encounter);

            var actionReport =
                encounter.PerformAction(new PlayMonsterAction(hero, InHand(encounter, monsterCard), Square(4, 2)));

            Assert.IsTrue(actionReport.IsAllowed);
            Assert.IsFalse(actionReport.CombatResults.Any(combatResult => combatResult is WatchfulHitResult));
        }

        [Test]
        public void APushOrAJumpIsHitOnlyWhereItLands()
        {
            var jump = Ability(AllowedTarget.Hero, 4, Effect<JumpEffect>());
            var encounter = StartedWithCards(Wild(At(Watchful(), 3, 2), At(Watchful(), 5, 5)), jump);
            var hero = PlayerHeroNumber(encounter);

            var results = encounter.PerformAction(
                new PlayAbilityAction(hero, InHand(encounter, jump), Square(4, 5))).CombatResults;

            Assert.AreEqual(new[] { 2 }, results.OfType<WatchfulHitResult>().Select(hit => hit.WatchfulPieceNumber));
        }

        [Test]
        public void APushedMonsterIsHitWhereItLandsAndAHeldWatchfulMonsterStillHits()
        {
            var push = Ability(AllowedTarget.AnyEnemy, 2, Effect<PushEffect>(2));
            var encounter = StartedWithCards(Wild(At(Monster(), 4, 2)), push);
            var hero = PlayerHeroNumber(encounter);
            var watcher = encounter.AddMonster(CombatSide.Player, Watchful(), Square(3, 4)).PieceNumber;
            var passed = encounter.AddMonster(CombatSide.Player, Watchful(), Square(5, 3)).PieceNumber;
            ((MonsterPiece)encounter.FindPiece(watcher)).TurnsHeld = 1;

            var results = encounter.PerformAction(
                new PlayAbilityAction(hero, InHand(encounter, push), 1)).CombatResults;

            Assert.AreEqual(new[] { watcher }, results.OfType<WatchfulHitResult>().Select(hit => hit.WatchfulPieceNumber));
            Assert.AreEqual(0, ((MonsterPiece)encounter.FindPiece(passed)).LastWatchfulHitRound);
        }

        [Test]
        public void OfSeveralTheOnePlacedFirstHitsFirstAndADefeatedPieceIsNotHitAgain()
        {
            var encounter = Started(Wild(At(Watchful(), 5, 3), At(Watchful(), 3, 3)));
            var ally = encounter.AddMonster(CombatSide.Player, Monster(health: 3), Square(4, 2)).PieceNumber;

            var results = Walk(encounter, ally, Square(4, 2), Square(4, 3), Square(4, 4));

            Assert.AreEqual(new[] { 1 }, results.OfType<WatchfulHitResult>().Select(hit => hit.WatchfulPieceNumber));
            Assert.IsNull(encounter.FindPiece(ally));
            Assert.IsTrue(encounter.Grid.IsFree(Square(4, 3)));
            Assert.IsTrue(encounter.Grid.IsFree(Square(4, 4)));
        }

        [Test]
        public void BlockDamageLowersTheHit()
        {
            var shield = Equipment(Effect<BlockDamageEffect>(1));
            var encounter = StartedWithCards(Wild(At(Watchful(), 3, 2)), shield);
            var hero = PlayerHeroNumber(encounter);
            encounter.PerformAction(new PlayEquipmentAction(hero, InHand(encounter, shield), hero));

            encounter.PerformAction(new MoveAction(hero, Square(4, 2)));

            Assert.AreEqual(HeroHealth - 2, encounter.FindPiece(hero).Health);
        }

        [Test]
        public void AHitCanEndTheFightDuringAWalk()
        {
            var encounter = Started(Wild(At(Watchful(attackDamage: HeroHealth), 3, 2)));
            var hero = PlayerHeroNumber(encounter);

            var results = encounter.PerformAction(new MoveAction(hero, Square(4, 4))).CombatResults;

            Assert.IsInstanceOf<EncounterEndedResult>(results.Last());
            Assert.AreEqual(EncounterPhase.Lost, encounter.Phase);
        }

        [Test]
        public void AMonsterDefeatedOnItsWalkDoesNotAttackAndTheNextPieceGetsItsTurn()
        {
            var encounter = Started(Wild(At(Behaving(MonsterBehaviour.Hunter, health: 1), 4, 4), At(Monster(), 7, 7)));
            var hero = PlayerHeroNumber(encounter);
            encounter.AddMonster(CombatSide.Player, Watchful(), Square(5, 3));
            ((MonsterPiece)encounter.FindPiece(1)).ChosenTargetPieceNumber = hero;

            PlayMonsterTurn(encounter, 1);

            Assert.IsNull(encounter.FindPiece(1));
            Assert.AreEqual(HeroHealth, encounter.FindPiece(hero).Health);
            Assert.AreEqual(2, encounter.TurnOrder.ActivePieceNumber);
        }

        private static MonsterCard Watchful(int attackDamage = 3, int attackRange = 1)
        {
            var monsterCard = With(MonsterKeyword.Watchful, Monster(attackDamage: attackDamage));
            SetAttackRange(monsterCard, attackRange);
            return monsterCard;
        }

        /// <summary>Walks any piece along a path, whoever's turn it is.</summary>
        private static List<CombatResult> Walk(Encounter encounter, int pieceNumber, params Vector2Int[] path)
        {
            var combatResults = new List<CombatResult>();
            PieceMovement.Walk(encounter, encounter.FindPiece(pieceNumber), path, combatResults);
            return combatResults;
        }
    }
}

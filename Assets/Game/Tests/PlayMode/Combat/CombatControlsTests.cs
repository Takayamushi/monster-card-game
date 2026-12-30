using Game.Interface.Controller;
using Game.Interface.View;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Game.Combat.Controller;
using Game.Combat.View;
using Game.Data;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Game.Combat.PlayTests
{
    /// <summary>A whole fight can be played with each input, through the calls its presses and buttons make.</summary>
    public class CombatControlsTests
    {
        private const float TestSpeed = 1000f;
        private const float TimeLimitSeconds = 60f;
        private const int TurnLimit = 100;

        private static readonly (CombatCommand, Vector2Int)[] DirectionCommands =
        {
            (CombatCommand.Up, Vector2Int.up), (CombatCommand.Down, Vector2Int.down),
            (CombatCommand.Left, Vector2Int.left), (CombatCommand.Right, Vector2Int.right)
        };

        private CombatSceneController combatSceneController;
        private CombatHudController combatHudController;
        private BoardViewSettings boardViewSettings;
        private float speedBefore;

        private Encounter Encounter => combatSceneController.Encounter;
        private CombatAiming CombatAiming => combatHudController.CombatAiming;

        [UnitySetUp]
        public IEnumerator LoadScene()
        {
            yield return SceneManager.LoadSceneAsync("Combat", LoadSceneMode.Single);
            yield return null;
            combatSceneController = Object.FindFirstObjectByType<CombatSceneController>();
            combatHudController = Object.FindFirstObjectByType<CombatHudController>();
            boardViewSettings = combatSceneController.CombatView.BoardCamera.BoardViewSettings;
            speedBefore = boardViewSettings.playbackSpeed;
            boardViewSettings.playbackSpeed = TestSpeed;
        }

        [TearDown]
        public void RestoreSpeed() => boardViewSettings.playbackSpeed = speedBefore;

        /// <summary>The last input is remembered between scenes, so later tests would get it.</summary>
        [TearDown]
        public void RestoreInput() => new InputDeviceTracker().Use(InputDeviceType.Mouse);

        [UnityTest]
        public IEnumerator AFightCanBePlayedWithTheMouse() =>
            PlayAFight(InputDeviceType.Mouse, square => combatHudController.PressTarget(square));

        [UnityTest]
        public IEnumerator AFightCanBePlayedByTouch() =>
            PlayAFight(InputDeviceType.Touch, square =>
            {
                combatHudController.PressTarget(square, true);
                combatHudController.PressTarget(square, true);
            });

        [UnityTest]
        public IEnumerator AFightCanBePlayedWithTheKeyboard() =>
            PlayAFight(InputDeviceType.Keyboard, ChooseWithButtons);

        [UnityTest]
        public IEnumerator AFightCanBePlayedWithAGamepad() =>
            PlayAFight(InputDeviceType.Gamepad, ChooseWithButtons);

        [UnityTest]
        public IEnumerator OneTouchOnlyAims()
        {
            var square = CombatAiming.TargetSquares[0];

            combatHudController.PressTarget(square, true);

            Assert.That(Encounter.Phase, Is.EqualTo(EncounterPhase.PlacingHero));
            Assert.That(CombatAiming.AimedSquare, Is.EqualTo(square));
            yield break;
        }

        [UnityTest]
        public IEnumerator ADraggedCardIsPlayedWhereItIsDropped()
        {
            combatHudController.PressTarget(CombatAiming.TargetSquares[0]);
            yield return WaitForTurns();
            var piles = Encounter.CardsOf(CombatSide.Player).Piles;
            var heroNumber = Encounter.FindHero(CombatSide.Player).PieceNumber;
            var cardInstance = piles.Hand.FirstOrDefault(card =>
                PlayerActionOptions.ForCard(Encounter, heroNumber, card.CardNumber)
                    .Any(option => option.ChosenTargetPieceNumber == 0));
            Assume.That(cardInstance, Is.Not.Null, "No card of the starting hand can be played yet.");

            combatHudController.StartDrag(cardInstance.CardNumber);
            var square = CombatAiming.TargetSquares[0];
            combatHudController.DragOver(square);
            combatHudController.DropCard(square);
            yield return WaitForTurns();

            Assert.That(piles.FindInHand(cardInstance.CardNumber), Is.Null);
        }

        [UnityTest]
        public IEnumerator ACardDroppedOffTheBoardIsClosed()
        {
            combatHudController.PressTarget(CombatAiming.TargetSquares[0]);
            yield return WaitForTurns();
            var piles = Encounter.CardsOf(CombatSide.Player).Piles;
            var handCount = piles.Hand.Count;

            combatHudController.StartDrag(piles.Hand[0].CardNumber);
            combatHudController.DropCard(null);

            Assert.That(piles.Hand.Count, Is.EqualTo(handCount));
            Assert.That(CombatAiming.IsAiming, Is.False);
        }

        /// <summary>
        /// Places the hero, then each turn plays a card if one can be, attacks or walks closer, and ends the turn.
        /// </summary>
        private IEnumerator PlayAFight(InputDeviceType inputDeviceType, Action<Vector2Int> choose)
        {
            combatHudController.UseInputDevice(inputDeviceType);
            choose(CombatAiming.TargetSquares[0]);
            yield return WaitForTurns();
            Assert.That(Encounter.Phase, Is.Not.EqualTo(EncounterPhase.PlacingHero));

            for (var turn = 0; turn < TurnLimit && !Encounter.IsOver; turn++)
            {
                var hand = Encounter.CardsOf(CombatSide.Player).Piles.Hand.Select(card => card.CardNumber).ToList();
                foreach (var cardNumber in hand)
                {
                    if (Encounter.IsOver)
                        break;
                    combatHudController.PressCard(cardNumber);
                    // A card with two choices takes two goes.
                    for (var choice = 0; choice < 2 && CombatAiming.AimingSourceType == AimingSourceType.Card
                                                    && CombatAiming.IsAiming; choice++)
                    {
                        choose(CombatAiming.TargetSquares[0]);
                        yield return WaitForTurns();
                    }

                    combatHudController.Run(CombatCommand.Close);
                }

                for (var action = 0; action < 2 && !Encounter.IsOver; action++)
                {
                    var hero = Encounter.FindHero(CombatSide.Player);
                    if (CombatAiming.AimingSourceType != AimingSourceType.Hero)
                        combatHudController.PressSquare(hero.Square);
                    if (!CombatAiming.IsAiming)
                        break;
                    choose(BestSquare(CombatAiming.TargetSquares));
                    yield return WaitForTurns();
                }

                if (!Encounter.IsOver)
                    combatHudController.Run(CombatCommand.EndTurn);
                yield return WaitForTurns();
            }

            Assert.That(Encounter.IsOver, Is.True);
        }

        /// <summary>An enemy to attack, else the square closest to one.</summary>
        private Vector2Int BestSquare(IReadOnlyList<Vector2Int> targetSquares)
        {
            var enemySquares = Encounter.Pieces.Where(piece => piece.Side == CombatSide.Enemy)
                .Select(piece => piece.Square)
                .ToList();
            return targetSquares.OrderBy(square => enemySquares.Min(enemy => CombatGrid.Distance(square, enemy)))
                .First();
        }

        /// <summary>Moves the aim to a target with the directions, then confirms.</summary>
        private void ChooseWithButtons(Vector2Int square)
        {
            if (CombatAiming.AimingSourceType == AimingSourceType.Placement)
                StepSquareBySquare(square);
            else
                StepBetweenTargets(square);
            Assert.That(CombatAiming.AimedSquare, Is.EqualTo(square));
            combatHudController.Run(CombatCommand.Confirm);
        }

        private void StepSquareBySquare(Vector2Int square)
        {
            // The first press goes to the nearest target.
            combatHudController.Run(CombatCommand.Confirm);
            for (var step = 0; step < 14 && CombatAiming.AimedSquare != square; step++)
            {
                var current = CombatAiming.AimedSquare ?? CombatAiming.RefusedSquare.Value;
                combatHudController.Run(current.x < square.x ? CombatCommand.Right
                    : current.x > square.x ? CombatCommand.Left
                    : current.y < square.y ? CombatCommand.Up
                    : CombatCommand.Down);
            }
        }

        private void StepBetweenTargets(Vector2Int square)
        {
            combatHudController.Run(CombatCommand.Confirm);
            var routes = new Dictionary<Vector2Int, List<CombatCommand>>
            {
                { CombatAiming.AimedSquare.Value, new List<CombatCommand>() }
            };
            var open = new Queue<Vector2Int>(routes.Keys);
            while (open.Count > 0 && !routes.ContainsKey(square))
            {
                var from = open.Dequeue();
                foreach (var (combatCommand, direction) in DirectionCommands)
                {
                    var next = TargetStepper.Next(CombatAiming.TargetSquares, from, direction);
                    if (!next.HasValue || routes.ContainsKey(next.Value))
                        continue;
                    routes.Add(next.Value, new List<CombatCommand>(routes[from]) { combatCommand });
                    open.Enqueue(next.Value);
                }
            }

            foreach (var combatCommand in routes[square])
                combatHudController.Run(combatCommand);
        }

        private IEnumerator WaitForTurns()
        {
            var deadline = Time.realtimeSinceStartup + TimeLimitSeconds;
            while (combatHudController.IsPlayingTurns && Time.realtimeSinceStartup < deadline)
                yield return null;
            Assert.That(combatHudController.IsPlayingTurns, Is.False);
        }
    }
}

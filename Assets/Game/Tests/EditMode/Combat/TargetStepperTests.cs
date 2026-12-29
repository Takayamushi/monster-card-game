using System.Collections.Generic;
using System.Linq;
using Game.Combat.Controller;
using NUnit.Framework;
using UnityEngine;
using static Game.Combat.Tests.CombatTestData;

namespace Game.Combat.Tests
{
    public class TargetStepperTests
    {
        private static readonly Vector2Int[] Directions =
            { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

        [Test]
        public void TheFourDirectionsReachEveryTarget()
        {
            var targetSquares = new[] { Square(1, 1), Square(7, 1), Square(4, 2), Square(2, 5), Square(6, 7) };

            var reached = new HashSet<Vector2Int> { targetSquares[0] };
            var open = new Queue<Vector2Int>(reached);
            while (open.Count > 0)
            {
                var from = open.Dequeue();
                foreach (var direction in Directions)
                {
                    var next = TargetStepper.Next(targetSquares, from, direction);
                    if (next.HasValue && reached.Add(next.Value))
                        open.Enqueue(next.Value);
                }
            }

            CollectionAssert.AreEquivalent(targetSquares, reached);
        }

        [Test]
        public void LeftAndRightStayInTheRowAndUpGoesToTheNearestRow()
        {
            var targetSquares = new[] { Square(4, 2), Square(6, 2), Square(5, 3), Square(4, 5) };

            Assert.AreEqual(Square(6, 2), TargetStepper.Next(targetSquares, Square(4, 2), Vector2Int.right));
            Assert.AreEqual(Square(5, 3), TargetStepper.Next(targetSquares, Square(4, 2), Vector2Int.up));
            Assert.IsNull(TargetStepper.Next(targetSquares, Square(4, 2), Vector2Int.down));
            Assert.AreEqual(Square(4, 2), TargetStepper.Nearest(targetSquares, Square(4, 1)));
            Assert.IsNull(TargetStepper.Nearest(Enumerable.Empty<Vector2Int>(), Square(4, 1)));
        }

        [Test]
        public void AimingKeepsTheFirstOfTwoChoicesUntilItIsTakenBack()
        {
            var card = Ability(Game.Data.AllowedTarget.OwnMonster, 3, ChooseTarget(1));
            var encounter = StartedWithCards(Wild(At(Monster(), 7, 7)), card);
            var ally = (MonsterPiece)encounter.FindPiece(
                encounter.AddMonster(CombatSide.Player, Monster(), Square(3, 1)).PieceNumber);
            ally.PlacedInRound = 0;
            var combatAiming = new CombatAiming();
            combatAiming.Open(encounter, AimingSourceType.Card, PlayerHeroNumber(encounter),
                InHand(encounter, card));

            combatAiming.PointAt(ally.Square);
            Assert.IsTrue(combatAiming.IsAimingFirstOfTwo);
            Assert.IsNull(combatAiming.Confirm());
            Assert.AreEqual(ally.PieceNumber, combatAiming.FirstChoicePieceNumber);
            CollectionAssert.AreEqual(new[] { Square(7, 7) }, combatAiming.TargetSquares);
            combatAiming.PointAt(Square(7, 7));
            Assert.IsInstanceOf<PlayAbilityAction>(combatAiming.Confirm());

            Assert.IsTrue(combatAiming.TryGoBackToFirstChoice());
            Assert.IsFalse(combatAiming.TryGoBackToFirstChoice());
            CollectionAssert.AreEqual(new[] { ally.Square }, combatAiming.TargetSquares);
        }
    }
}

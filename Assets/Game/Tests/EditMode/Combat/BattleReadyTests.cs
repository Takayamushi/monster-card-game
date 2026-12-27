using System.Linq;
using Game.Data;
using NUnit.Framework;
using static Game.Combat.Tests.CombatTestData;

namespace Game.Combat.Tests
{
    public class BattleReadyTests
    {
        [Test]
        public void ItMovesAndAttacksOnTheTurnItIsPlacedAndOthersWait()
        {
            var battleReady = With(MonsterKeyword.BattleReady, Behaving(MonsterBehaviour.Hunter, speed: 1));
            var other = Behaving(MonsterBehaviour.Hunter, speed: 9);
            var encounter = StartedWithCards(Wild(At(Monster(health: 9), 4, 5)), battleReady, other);
            var hero = PlayerHeroNumber(encounter);
            encounter.CardsOf(CombatSide.Player).ManaPool.Refill(9, encounter.Settings);
            Play(encounter, new PlayMonsterAction(hero, InHand(encounter, battleReady), Square(4, 2)));
            Play(encounter, new PlayMonsterAction(hero, InHand(encounter, other), Square(3, 2)));

            EndTurn(encounter);

            Assert.AreEqual(3, encounter.TurnOrder.ActivePieceNumber);
            EndTurn(encounter);
            Assert.AreEqual((Square(4, 4), 6), (encounter.FindPiece(3).Square, encounter.FindPiece(1).Health));
            Assert.AreEqual(1, encounter.TurnOrder.ActivePieceNumber);
        }

        [Test]
        public void ItCanBeGivenATargetOnTheTurnItIsPlacedAndOthersCannot()
        {
            var bloodScent = Ability(AllowedTarget.OwnMonster, 3, Effect<ChooseTargetEffect>(durationInTurns: 1));
            var encounter = StartedWithCards(Wild(At(Monster(), 4, 5)), bloodScent);
            var hero = PlayerHeroNumber(encounter);
            encounter.AddMonster(CombatSide.Player, With(MonsterKeyword.BattleReady, Monster()), Square(4, 2));
            encounter.AddMonster(CombatSide.Player, Monster(), Square(3, 1));
            var cardNumber = InHand(encounter, bloodScent);

            Assert.AreEqual(ActionRefusal.None, encounter.CheckAction(new PlayAbilityAction(hero, cardNumber, 3, 1)));
            Assert.AreEqual(ActionRefusal.MonsterCannotActThisTurn,
                encounter.CheckAction(new PlayAbilityAction(hero, cardNumber, 4, 1)));
        }

        private static void Play(Encounter encounter, CombatAction combatAction) =>
            Assert.AreEqual(ActionRefusal.None, encounter.PerformAction(combatAction).ActionRefusal);
    }
}

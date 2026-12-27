using System.Linq;
using Game.Data;
using NUnit.Framework;
using static Game.Combat.Tests.CombatTestData;

namespace Game.Combat.Tests
{
    public class SupporterTests
    {
        [Test]
        public void ItHealsTheAllyThatLostTheMostHealth()
        {
            var encounter = Started(Leader(20, Square(1, 7), At(Healer(2), 4, 7), At(Monster(health: 5), 7, 7)));
            encounter.FindPiece(1).Health = 15;
            encounter.FindPiece(3).Health = 1;

            Assert.AreEqual((Square(2, 7), MonsterActType.Heal, 1), Summary(PlanOf(encounter, 2)));
            PlayMonsterTurn(encounter, 2);
            Assert.AreEqual(17, encounter.FindPiece(1).Health);
        }

        [Test]
        public void AHealNeverGoesAboveTheMaximum()
        {
            var encounter = Started(Wild(At(Healer(3), 4, 7), At(Monster(health: 5), 5, 7)));
            encounter.FindPiece(2).Health = 4;

            var healed = (PieceHealedResult)PlayMonsterTurn(encounter, 1).CombatResults[0];

            Assert.AreEqual((2, 1, 5), (healed.PieceNumber, healed.HealthRestored, healed.Health));
        }

        [Test]
        public void WhenTheMostWoundedIsTooFarItHealsAnotherAllyInRange()
        {
            var encounter = Started(Wild(At(Healer(2), 1, 7), At(Monster(health: 9), 7, 7), At(Monster(health: 5), 4, 6)));
            encounter.FindPiece(2).Health = 1;
            encounter.FindPiece(3).Health = 4;

            Assert.AreEqual((Square(4, 7), MonsterActType.Heal, 3), Summary(PlanOf(encounter, 1)));
        }

        [Test]
        public void WhenItCannotHealAnybodyAfterItsWalkItAttacksWhatIsInRange()
        {
            var encounter = Started(Wild(At(Healer(2), 1, 7), At(Monster(health: 9), 7, 7)));
            encounter.FindPiece(2).Health = 1;
            var opponent = encounter.AddMonster(CombatSide.Player, Monster(), Square(4, 6)).PieceNumber;

            Assert.AreEqual((Square(4, 7), MonsterActType.Attack, opponent), Summary(PlanOf(encounter, 1)));
        }

        [Test]
        public void WithNobodyHurtItAttacksTheNearestOpponent()
        {
            var encounter = Started(Wild(At(Healer(2), 4, 4), At(Monster(), 5, 4)));

            Assert.AreEqual((Square(4, 2), MonsterActType.Attack, PlayerHeroNumber(encounter)),
                Summary(PlanOf(encounter, 1)));
        }

        [Test]
        public void WithoutASupportingEffectItAttacksEvenWhenAnAllyIsHurt()
        {
            var encounter = Started(Wild(At(Behaving(MonsterBehaviour.Supporter), 4, 4), At(Monster(), 5, 4)));
            encounter.FindPiece(2).Health = 1;

            Assert.AreEqual((Square(4, 2), MonsterActType.Attack, PlayerHeroNumber(encounter)),
                Summary(PlanOf(encounter, 1)));
        }

        [Test]
        public void HeldItStillHealsAnAllyInRange()
        {
            var encounter = Started(Wild(At(Healer(2), 4, 6), At(Monster(), 5, 6)));
            encounter.FindPiece(2).Health = 1;
            ((MonsterPiece)encounter.FindPiece(1)).TurnsHeld = 1;

            Assert.AreEqual((Square(4, 6), MonsterActType.Heal, 2), Summary(PlanOf(encounter, 1)));
        }
    }
}

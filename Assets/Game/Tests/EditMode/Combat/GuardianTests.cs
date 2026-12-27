using System.Linq;
using Game.Data;
using NUnit.Framework;
using static Game.Combat.Tests.CombatTestData;

namespace Game.Combat.Tests
{
    public class GuardianTests
    {
        [Test]
        public void ItAttacksTheWeakestOpponentItCanHitFromNextToItsHero()
        {
            var encounter = Started(Leader(20, Square(4, 6), At(Behaving(MonsterBehaviour.Guardian), 5, 6)));
            encounter.AddMonster(CombatSide.Player, Monster(health: 5), Square(6, 6));
            var weakest = encounter.AddMonster(CombatSide.Player, Monster(health: 2), Square(3, 5)).PieceNumber;
            // Weaker, but it cannot be hit from a square next to the hero.
            encounter.AddMonster(CombatSide.Player, Monster(health: 1), Square(6, 4));

            Assert.AreEqual((Square(4, 5), MonsterActType.Attack, weakest), Summary(PlanOf(encounter, 2)));
        }

        [Test]
        public void WithNobodyToHitItStaysNextToItsHero()
        {
            var encounter = Started(Leader(20, Square(4, 6), At(Behaving(MonsterBehaviour.Guardian), 5, 6)));

            Assert.AreEqual((Square(5, 6), MonsterActType.None, 0), Summary(PlanOf(encounter, 2)));
        }

        [Test]
        public void FarFromItsHeroItGoesBackAndAttacksWhatIsInRangeThere()
        {
            var encounter = Started(Leader(20, Square(1, 7), At(Behaving(MonsterBehaviour.Guardian), 7, 7)));

            Assert.AreEqual((Square(4, 7), MonsterActType.None, 0), Summary(PlanOf(encounter, 2)));
            var ally = encounter.AddMonster(CombatSide.Player, Monster(), Square(4, 6)).PieceNumber;
            Assert.AreEqual((Square(4, 7), MonsterActType.Attack, ally), Summary(PlanOf(encounter, 2)));
        }

        [Test]
        public void WithoutAHeroItHuntsTheNearestOpponent()
        {
            var encounter = Started(Wild(At(Behaving(MonsterBehaviour.Guardian), 4, 4)));

            Assert.AreEqual((Square(4, 2), MonsterActType.Attack, PlayerHeroNumber(encounter)),
                Summary(PlanOf(encounter, 1)));
        }

        [Test]
        public void HeldAwayFromItsHeroItAttacksWhatIsInRange()
        {
            var encounter = Started(Leader(20, Square(1, 7), At(Behaving(MonsterBehaviour.Guardian), 7, 7)));
            var ally = encounter.AddMonster(CombatSide.Player, Monster(), Square(7, 6)).PieceNumber;
            ((MonsterPiece)encounter.FindPiece(2)).TurnsHeld = 1;

            Assert.AreEqual((Square(7, 7), MonsterActType.Attack, ally), Summary(PlanOf(encounter, 2)));
        }
    }
}

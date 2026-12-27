using System.Linq;
using Game.Data;
using NUnit.Framework;
using static Game.Combat.Tests.CombatTestData;

namespace Game.Combat.Tests
{
    public class StalkerTests
    {
        [Test]
        public void ItGoesForTheHeroPastNearerOpponents()
        {
            var encounter = Started(Wild(At(Behaving(MonsterBehaviour.Stalker), 4, 4)));
            encounter.AddMonster(CombatSide.Player, Monster(health: 1), Square(4, 5));

            Assert.AreEqual((Square(4, 2), MonsterActType.Attack, PlayerHeroNumber(encounter)),
                Summary(PlanOf(encounter, 1)));
        }

        [Test]
        public void WithoutAHeroItGoesForTheMonsterWorthTheMostPoints()
        {
            var valuable = Monster(health: 9);
            valuable.balancePoints = 19.5f;
            var alsoValuable = Monster(health: 9);
            alsoValuable.balancePoints = 19.5f;
            var encounter = Started(Wild(At(Monster(health: 1), 4, 3), At(valuable, 7, 4), At(alsoValuable, 1, 4)));
            var stalker = encounter.AddMonster(CombatSide.Player, Behaving(MonsterBehaviour.Stalker), Square(4, 4))
                .PieceNumber;

            Assert.AreEqual((Square(6, 4), MonsterActType.Attack, 2), Summary(PlanOf(encounter, stalker)));
        }

        [Test]
        public void HeldItAttacksAnotherOpponentInRange()
        {
            var encounter = Started(Wild(At(Behaving(MonsterBehaviour.Stalker), 4, 4)));
            var ally = encounter.AddMonster(CombatSide.Player, Monster(), Square(4, 5)).PieceNumber;
            ((MonsterPiece)encounter.FindPiece(1)).TurnsHeld = 1;

            Assert.AreEqual((Square(4, 4), MonsterActType.Attack, ally), Summary(PlanOf(encounter, 1)));
        }
    }
}

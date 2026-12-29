using Game.Data;
using NUnit.Framework;
using static Game.Combat.Tests.CombatTestData;

namespace Game.Combat.Tests
{
    public class ActionPreviewTests
    {
        [Test]
        public void ThePreviewMatchesTheRealActionAndChangesNothing()
        {
            var card = Ability(AllowedTarget.AnyEnemy, 3, Damage(3));
            var encounter = StartedWithCards(Wild(At(Monster(health: 3), 4, 4)), card);
            var playAbility = new PlayAbilityAction(PlayerHeroNumber(encounter), InHand(encounter, card), 1);
            var mana = encounter.FindHero(CombatSide.Player).Mana;

            var actionPreview = encounter.PreviewAction(playAbility);

            Assert.IsNotNull(encounter.FindPiece(1));
            Assert.AreEqual(mana, encounter.FindHero(CombatSide.Player).Mana);
            Assert.AreEqual(EncounterPhase.Fighting, encounter.Phase);
            Assert.AreEqual(EncounterPhase.Won, actionPreview.Outcome.Phase);
            Assert.AreEqual(Describe(actionPreview.ActionReport), Describe(encounter.PerformAction(playAbility)));
        }

        [Test]
        public void ARefusedActionSaysWhy()
        {
            var encounter = Started(Wild(At(Monster(), 7, 7)));

            var actionPreview = encounter.PreviewAction(new AttackAction(PlayerHeroNumber(encounter), 1));

            Assert.IsFalse(actionPreview.ActionReport.IsAllowed);
            Assert.AreNotEqual(ActionRefusal.None, actionPreview.ActionReport.ActionRefusal);
        }
    }
}

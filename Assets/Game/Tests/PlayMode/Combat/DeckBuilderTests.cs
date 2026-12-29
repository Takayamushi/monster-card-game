using System.Collections;
using System.Linq;
using Game.Cards;
using Game.Cards.Controller;
using Game.Cards.View;
using Game.Combat.Controller;
using Game.Data;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Game.Combat.PlayTests
{
    /// <summary>The deck builder opens over the fight, and a saved deck is used by the next one.</summary>
    public class DeckBuilderTests
    {
        private CombatSceneController combatSceneController;
        private CombatHudController combatHudController;
        private DeckBuilderEntry deckBuilderEntry;

        private DeckBuilderController DeckBuilderController => deckBuilderEntry.DeckBuilderController;

        [UnitySetUp]
        public IEnumerator LoadScene()
        {
            yield return SceneManager.LoadSceneAsync("Combat", LoadSceneMode.Single);
            yield return null;
            combatSceneController = Object.FindFirstObjectByType<CombatSceneController>();
            combatHudController = Object.FindFirstObjectByType<CombatHudController>();
            deckBuilderEntry = Object.FindFirstObjectByType<DeckBuilderEntry>();
        }

        /// <summary>A saved deck outlives its scene, so other tests would get it.</summary>
        [TearDown]
        public void ForgetTheSavedDeck() => combatSceneController.PlayerDeck = null;

        [UnityTest]
        public IEnumerator TheSavedDeckIsStillThereAfterAnotherSceneLoad()
        {
            var deckList = combatSceneController.NextDeck;
            combatSceneController.PlayerDeck = deckList;

            yield return LoadScene();

            Assert.That(combatSceneController.PlayerDeck, Is.SameAs(deckList));
        }

        [UnityTest]
        public IEnumerator ASavedDeckIsUsedByTheNextFight()
        {
            deckBuilderEntry.Open();
            yield return null;
            Assert.That(DeckBuilderController.IsOpen, Is.True);
            Assert.That(combatHudController.enabled, Is.False);
            var view = DeckBuilderController.DeckBuilderView;

            // Clear, then three cards, each also put in the starting hand, and Save.
            view.DeckPanelView.Press(view.DeckPanelView.Targets.Count - 2);
            Assert.That(view.DeckPanelView.CanSave, Is.False);
            var chosen = view.ShownCards.Take(3).Select(cardView => cardView.Card).ToList();
            foreach (var card in chosen)
            {
                DeckBuilderController.PressCard(card);
                DeckBuilderController.PressCard(card);
                DeckBuilderController.Perform(DeckBuilderCommand.AddToHand);
            }

            Assert.That(view.DeckPanelView.CanSave, Is.True);
            DeckBuilderController.Save();
            DeckBuilderController.Back();

            Assert.That(DeckBuilderController.IsOpen, Is.False);
            Assert.That(combatHudController.enabled, Is.True);
            combatSceneController.StartLineUp(combatSceneController.ShownLineUp);
            var piles = combatSceneController.Encounter.CardsOf(CombatSide.Player).Piles;
            Assert.That(piles.Hand.Count + piles.Deck.Count, Is.EqualTo(chosen.Count));
            Assert.That(piles.Hand.Select(card => card.Card), Is.SupersetOf(chosen));
        }

        [UnityTest]
        public IEnumerator TheStartingHandHasASlotPerCardAndScrollsPastFour()
        {
            var settings = GameDatabase.Load().settings;
            var startingHandBefore = settings.startingHand;
            try
            {
                foreach (var startingHandSize in new[] { 2, 4, 6 })
                {
                    settings.startingHand = startingHandSize;
                    deckBuilderEntry.Open();
                    yield return null;
                    yield return null;
                    var deckPanelView = DeckBuilderController.DeckBuilderView.DeckPanelView;

                    Assert.That(deckPanelView.SlotCount, Is.EqualTo(startingHandSize));
                    Assert.That(deckPanelView.IsHandScrolling, Is.EqualTo(startingHandSize > 4),
                        $"{startingHandSize} cards");
                    // Nothing was changed, so this leaves without asking.
                    DeckBuilderController.Back();
                }
            }
            finally
            {
                settings.startingHand = startingHandBefore;
            }
        }

        [UnityTest]
        public IEnumerator LeavingWithChangesAsksFirst()
        {
            deckBuilderEntry.Open();
            yield return null;
            var view = DeckBuilderController.DeckBuilderView;
            view.DeckPanelView.Press(view.DeckPanelView.Targets.Count - 2);

            DeckBuilderController.Back();
            Assert.That(view.LeaveDialogView.IsShown, Is.True);
            view.LeaveDialogView.Press(LeaveChoice.Save);
            Assert.That(DeckBuilderController.IsOpen, Is.True, "An empty deck cannot be saved.");

            view.LeaveDialogView.Press(LeaveChoice.Discard);
            Assert.That(DeckBuilderController.IsOpen, Is.False);
            Assert.That(combatSceneController.PlayerDeck, Is.Null);
        }
    }
}

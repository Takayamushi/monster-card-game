using System.Collections;
using System.Linq;
using Game.Cards;
using Game.Combat.Controller;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Game.Combat.PlayTests
{
    /// <summary>A fight uses the deck saved in an earlier session.</summary>
    public class SavedDeckFightTests
    {
        [TearDown]
        public void DeleteTheSavedDeck()
        {
            EncounterPickerDeck.Store.Delete();
            EncounterPickerDeck.Forget();
        }

        [UnityTest]
        public IEnumerator AFightUsesTheDeckReadFromTheFile()
        {
            var starterDeck = EncounterPickerDeck.Next;
            var smallerDeck = new DeckList(starterDeck.Cards.Take(starterDeck.StartingHand.Count),
                starterDeck.Cards.Take(starterDeck.StartingHand.Count));
            EncounterPickerDeck.Save(smallerDeck);
            EncounterPickerDeck.Forget();

            yield return SceneManager.LoadSceneAsync("Combat", LoadSceneMode.Single);
            yield return null;

            var piles = Object.FindFirstObjectByType<CombatSceneController>().Encounter
                .CardsOf(CombatSide.Player).Piles;
            Assert.That(piles.Hand.Count + piles.Deck.Count, Is.EqualTo(smallerDeck.Cards.Count));
        }
    }
}

using System.Collections.Generic;
using System.Linq;
using Game.Data;
using NUnit.Framework;
using static Game.Cards.Tests.CardTestData;

namespace Game.Cards.Tests
{
    /// <summary>Fitting a saved deck to cards and rules that changed since it was saved.</summary>
    public class DeckRepairTests
    {
        private GameSettings settings;
        private List<CardDefinition> gameCards;
        private DeckList starterDeck;

        [SetUp]
        public void MakeCards()
        {
            settings = Settings();
            // "1" costs 1 mana, "2" costs 2, and so on.
            gameCards = Enumerable.Range(1, 6).Select(cost => Named<AbilityCard>($"{cost}", cost)).ToList();
            starterDeck = new DeckList(gameCards.Take(3), gameCards.Take(3));
        }

        [Test]
        public void ADeckThatFitsIsKept()
        {
            var deckList = Fit(Saved("23456", "456"), out var deckChanges);

            Assert.AreEqual("23456", Ids(deckList.Cards));
            Assert.AreEqual("456", Ids(deckList.StartingHand));
            Assert.IsFalse(deckChanges.HasAny);
        }

        [Test]
        public void ABiggerHandIsToppedUpWithTheCheapestCards()
        {
            settings.startingHand = 4;

            var deckList = Fit(Saved("23456", "456"), out var deckChanges);

            Assert.AreEqual("2456", Ids(deckList.StartingHand));
            CollectionAssert.AreEqual(new[] { "2" }, deckChanges.AddedToHand);
        }

        [Test]
        public void ASmallerHandLosesItsMostExpensiveCards()
        {
            settings.startingHand = 2;

            var deckList = Fit(Saved("23456", "456"), out var deckChanges);

            Assert.AreEqual("23456", Ids(deckList.Cards));
            Assert.AreEqual("45", Ids(deckList.StartingHand));
            CollectionAssert.AreEqual(new[] { "6" }, deckChanges.MovedOutOfHand);
        }

        [Test]
        public void ACardThatLeftTheGameIsRemovedAndTheHandToppedUp()
        {
            var deckFile = Saved("23456", "456");
            gameCards.RemoveAt(4);

            var deckList = Fit(deckFile, out var deckChanges);

            Assert.AreEqual("2346", Ids(deckList.Cards));
            Assert.AreEqual("246", Ids(deckList.StartingHand));
            CollectionAssert.AreEqual(new[] { "5" }, deckChanges.Removed);
            CollectionAssert.AreEqual(new[] { "2" }, deckChanges.AddedToHand);
        }

        [Test]
        public void ALowerCopyLimitTakesTheExtraCopies()
        {
            var deckFile = Saved("22345", "223");
            settings.copiesOfEachAbility = 1;

            var deckList = Fit(deckFile, out var deckChanges);

            Assert.AreEqual("2345", Ids(deckList.Cards));
            Assert.AreEqual("234", Ids(deckList.StartingHand));
            CollectionAssert.AreEqual(new[] { "2" }, deckChanges.Removed);
        }

        [Test]
        public void ASmallerDeckLosesItsMostExpensiveCardsOutsideTheHand()
        {
            settings.deckSizeLimit = 4;

            var deckList = Fit(Saved("23456", "236"), out var deckChanges);

            Assert.AreEqual("2346", Ids(deckList.Cards));
            CollectionAssert.AreEqual(new[] { "5" }, deckChanges.Removed);
        }

        [Test]
        public void TooFewCardsGiveTheStarterDeck()
        {
            var deckFile = Saved("456", "456");
            gameCards.RemoveAt(5);

            var deckList = Fit(deckFile, out var deckChanges);

            Assert.AreSame(starterDeck, deckList);
            Assert.IsTrue(deckChanges.IsStarterDeck);
        }

        private static CardDefinition Named<TCard>(string id, int manaCost) where TCard : CardDefinition
        {
            var card = Card<TCard>();
            card.cardStatSet = CombatStatSets.Card(null, manaCost, 0);
            card.id = id;
            card.displayName = id;
            return card;
        }

        /// <summary>A file holding the cards with these one letter IDs.</summary>
        private DeckFile Saved(string cards, string startingHand) =>
            DeckFile.Of(new DeckList(cards.Select(Find), startingHand.Select(Find)));

        private CardDefinition Find(char id) => gameCards.First(card => card.id == id.ToString());

        private DeckList Fit(DeckFile deckFile, out DeckChanges deckChanges) =>
            DeckRepair.Fit(deckFile, gameCards, settings, starterDeck, out deckChanges);

        private static string Ids(IEnumerable<CardDefinition> cards) => string.Concat(cards.Select(card => card.id));
    }
}

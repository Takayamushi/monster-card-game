using System.Linq;
using Game.Data;
using NUnit.Framework;
using static Game.Cards.Tests.CardTestData;

namespace Game.Cards.Tests
{
    /// <summary>Building a deck: limits, the starting hand, saving and unsaved changes.</summary>
    public class DeckDraftTests
    {
        private static DeckDraft Empty() => new DeckDraft(DeckList.Empty, Settings());

        [Test]
        public void CopiesStopAtTheLimitOfTheCardType()
        {
            var deckDraft = Empty();
            var monster = Card<MonsterCard>();
            var ability = Card<AbilityCard>();

            Assert.IsTrue(deckDraft.Add(monster));
            Assert.IsFalse(deckDraft.Add(monster));
            Assert.IsTrue(deckDraft.Add(ability));
            Assert.IsTrue(deckDraft.Add(ability));
            Assert.IsFalse(deckDraft.Add(ability));
        }

        [Test]
        public void AFullDeckTakesNoMoreCards()
        {
            var deckDraft = Empty();
            foreach (var card in Enumerable.Range(0, 20).Select(_ => Card<MonsterCard>()))
                Assert.IsTrue(deckDraft.Add(card));

            Assert.IsFalse(deckDraft.Add(Card<MonsterCard>()));
        }

        [Test]
        public void TakingOutTheLastCopyTakesItOutOfTheHand()
        {
            var deckDraft = Empty();
            var ability = Card<AbilityCard>();
            deckDraft.Add(ability);
            deckDraft.Add(ability);
            deckDraft.AddToHand(ability);

            deckDraft.Remove(ability);
            Assert.AreEqual(1, deckDraft.HandCopiesOf(ability));
            Assert.IsFalse(deckDraft.AddToHand(ability));

            deckDraft.Remove(ability);
            Assert.AreEqual(0, deckDraft.HandCopiesOf(ability));
        }

        [TestCase(2)]
        [TestCase(4)]
        [TestCase(6)]
        public void TheStartingHandHoldsAsManyCardsAsTheSettingSays(int startingHandSize)
        {
            var settings = Settings();
            settings.startingHand = startingHandSize;
            var deckDraft = new DeckDraft(DeckList.Empty, settings);
            var cards = Enumerable.Range(0, startingHandSize + 1).Select(_ => Card<MonsterCard>()).ToArray();
            foreach (var card in cards)
                deckDraft.Add(card);
            foreach (var card in cards.Take(startingHandSize))
                Assert.IsTrue(deckDraft.AddToHand(card));

            Assert.IsFalse(deckDraft.AddToHand(cards[startingHandSize]));
            Assert.AreEqual(DeckProblem.None, deckDraft.Problem);
        }

        [Test]
        public void SavingNeedsAFullStartingHandAndEndsTheUnsavedChanges()
        {
            var deckDraft = Empty();
            var cards = Enumerable.Range(0, 3).Select(_ => Card<MonsterCard>()).ToArray();
            foreach (var card in cards)
                deckDraft.Add(card);
            deckDraft.AddToHand(cards[0]);
            deckDraft.AddToHand(cards[1]);

            Assert.IsNull(deckDraft.Save());
            Assert.IsTrue(deckDraft.HasUnsavedChanges);

            deckDraft.AddToHand(cards[2]);
            var deckList = deckDraft.Save();

            Assert.AreEqual(3, deckList.Cards.Count);
            Assert.IsFalse(deckDraft.HasUnsavedChanges);
            deckDraft.Clear();
            Assert.IsTrue(deckDraft.HasUnsavedChanges);
            Assert.AreEqual(3, deckList.Cards.Count);
        }
    }
}

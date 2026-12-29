using System.IO;
using System.Linq;
using Game.Data;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using static Game.Cards.Tests.CardTestData;

namespace Game.Cards.Tests
{
    /// <summary>Writing a deck to its file and reading it back, in the temporary save folder.</summary>
    public class DeckStoreTests
    {
        private readonly DeckStore deckStore = new DeckStore("deck-store-test.json");

        private string TemporaryPath => deckStore.FilePath + ".tmp";

        [TearDown]
        public void DeleteTheFiles()
        {
            deckStore.Delete();
            if (Directory.Exists(TemporaryPath))
                Directory.Delete(TemporaryPath);
        }

        [Test]
        public void WhatIsWrittenIsReadBack()
        {
            Assert.IsTrue(deckStore.Write(File("first")));
            Assert.IsTrue(deckStore.Write(File("second")));

            var deckFile = deckStore.Read();

            CollectionAssert.AreEqual(new[] { "second" }, deckFile.cards.Select(card => card.id));
            CollectionAssert.AreEqual(new[] { "second" }, deckFile.startingHand.Select(card => card.id));
        }

        [Test]
        public void AFailedWriteKeepsTheOldFile()
        {
            deckStore.Write(File("first"));
            // A folder where the temporary file goes makes the write fail.
            Directory.CreateDirectory(TemporaryPath);
            LogAssert.ignoreFailingMessages = true;

            Assert.IsFalse(deckStore.Write(File("second")));

            Assert.AreEqual("first", deckStore.Read().cards.Single().id);
        }

        [TestCase("not a deck")]
        [TestCase("{}")]
        public void AFileThatHoldsNoDeckReadsAsNothing(string text)
        {
            System.IO.File.WriteAllText(deckStore.FilePath, text);
            LogAssert.ignoreFailingMessages = true;

            Assert.IsNull(deckStore.Read());
        }

        private static DeckFile File(string id)
        {
            var card = Card<MonsterCard>();
            card.id = id;
            return DeckFile.Of(new DeckList(new[] { card }, new[] { card }));
        }
    }
}

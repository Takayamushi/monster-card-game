using System;
using NUnit.Framework;
using static SharedEngine.SimpleDialogueSystem.Tests.DialogueTestData;

namespace SharedEngine.SimpleDialogueSystem.Tests
{
    /// <summary>Each mistake is reported and shows nothing.</summary>
    public class MistakeTests
    {
        [SetUp]
        public void SetUp() => DialogueSystem.StartFresh();

        [TearDown]
        public void CleanUp() => DialogueSystem.StartFresh();

        [Test]
        public void AMissingDialogueIsReported()
        {
            Listen();

            Assert.Throws<ArgumentNullException>(() => DialogueSystem.Show(null));
        }

        [Test]
        public void ADialogueWithoutEntriesIsReported()
        {
            Listen();

            AssertRefused(NewDialogue());
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void AnEntryWithoutTextIsReported(string dialogueText)
        {
            Listen();

            AssertRefused(NewDialogue("First", dialogueText));
        }

        [Test]
        public void ShowingWithNothingListeningIsReported()
        {
            AssertRefused(NewDialogue("First"));
        }

        private static void Listen() => DialogueSystem.EntryShown += dialogueEntry => { };

        private static void AssertRefused(Dialogue dialogue)
        {
            Assert.Throws<InvalidOperationException>(() => DialogueSystem.Show(dialogue));
            Assert.IsFalse(DialogueSystem.IsShowing);
        }
    }
}

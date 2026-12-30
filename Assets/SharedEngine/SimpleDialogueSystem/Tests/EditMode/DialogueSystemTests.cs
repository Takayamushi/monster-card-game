using System;
using System.Collections.Generic;
using NUnit.Framework;
using static SharedEngine.SimpleDialogueSystem.Tests.DialogueTestData;

namespace SharedEngine.SimpleDialogueSystem.Tests
{
    /// <summary>The order of entries, ending, cancelling and showing a second dialogue.</summary>
    public class DialogueSystemTests
    {
        private List<string> shownTexts;
        private List<Dialogue> endedDialogues;
        private List<Dialogue> cancelledDialogues;
        private int onEndedCount;
        private Dialogue dialogue;

        [SetUp]
        public void SetUp()
        {
            DialogueSystem.StartFresh();
            shownTexts = new List<string>();
            endedDialogues = new List<Dialogue>();
            cancelledDialogues = new List<Dialogue>();
            onEndedCount = 0;
            dialogue = NewDialogue("First", "Second", "Third");

            DialogueSystem.EntryShown += dialogueEntry => shownTexts.Add(dialogueEntry.dialogueText);
            DialogueSystem.DialogueEnded += endedDialogues.Add;
            DialogueSystem.DialogueCancelled += cancelledDialogues.Add;
        }

        [TearDown]
        public void CleanUp() => DialogueSystem.StartFresh();

        [Test]
        public void ShowGivesTheFirstEntry()
        {
            Assert.IsTrue(Show());

            Assert.IsTrue(DialogueSystem.IsShowing);
            Assert.AreSame(dialogue, DialogueSystem.CurrentDialogue);
            Assert.AreSame(dialogue.dialogueEntries[0], DialogueSystem.CurrentEntry);
            Assert.IsFalse(DialogueSystem.IsLastEntry);
            CollectionAssert.AreEqual(new[] { "First" }, shownTexts);
        }

        [Test]
        public void EntriesComeInOrder()
        {
            Show();
            DialogueSystem.ShowNextEntry();
            DialogueSystem.ShowNextEntry();

            CollectionAssert.AreEqual(new[] { "First", "Second", "Third" }, shownTexts);
            Assert.IsTrue(DialogueSystem.IsLastEntry);
            Assert.AreEqual(0, onEndedCount);
            Assert.IsEmpty(endedDialogues);
        }

        [Test]
        public void ContinuingAfterTheLastEntryEndsOnce()
        {
            Show();
            ShowEveryEntry();
            DialogueSystem.ShowNextEntry();

            Assert.AreEqual(1, onEndedCount);
            CollectionAssert.AreEqual(new[] { dialogue }, endedDialogues);
            Assert.IsEmpty(cancelledDialogues);
            AssertNothingIsShowing();
        }

        [Test]
        public void DialogueEndedComesBeforeOnEnded()
        {
            var order = new List<string>();
            DialogueSystem.DialogueEnded += endedDialogue => order.Add("DialogueEnded");

            DialogueSystem.Show(dialogue, () => order.Add("onEnded"));
            ShowEveryEntry();

            CollectionAssert.AreEqual(new[] { "DialogueEnded", "onEnded" }, order);
        }

        [Test]
        public void ADialogueNeedsNoOnEnded()
        {
            DialogueSystem.Show(dialogue);
            ShowEveryEntry();

            CollectionAssert.AreEqual(new[] { dialogue }, endedDialogues);
        }

        [Test]
        public void CancelStopsWithoutRunningOnEnded()
        {
            Show();
            DialogueSystem.Cancel();
            DialogueSystem.ShowNextEntry();

            CollectionAssert.AreEqual(new[] { dialogue }, cancelledDialogues);
            CollectionAssert.AreEqual(new[] { "First" }, shownTexts);
            Assert.AreEqual(0, onEndedCount);
            Assert.IsEmpty(endedDialogues);
            AssertNothingIsShowing();
        }

        [Test]
        public void ACancelledOnEndedNeverRunsLater()
        {
            Show();
            DialogueSystem.Cancel();

            DialogueSystem.Show(NewDialogue("Other"));
            DialogueSystem.ShowNextEntry();

            Assert.AreEqual(0, onEndedCount);
        }

        [Test]
        public void ContinuingAndCancellingDoNothingWhenNothingIsShowing()
        {
            DialogueSystem.ShowNextEntry();
            DialogueSystem.Cancel();

            Assert.IsEmpty(shownTexts);
            Assert.IsEmpty(endedDialogues);
            Assert.IsEmpty(cancelledDialogues);
        }

        [Test]
        public void ASecondDialogueIsRefusedWhileOneIsShowing()
        {
            Show();
            DialogueSystem.ShowNextEntry();

            Assert.IsFalse(DialogueSystem.Show(NewDialogue("Other"), () => Assert.Fail()));

            Assert.AreSame(dialogue, DialogueSystem.CurrentDialogue);
            Assert.AreSame(dialogue.dialogueEntries[1], DialogueSystem.CurrentEntry);
            CollectionAssert.AreEqual(new[] { "First", "Second" }, shownTexts);
            DialogueSystem.ShowNextEntry();
            DialogueSystem.ShowNextEntry();
            Assert.AreEqual(1, onEndedCount);
        }

        [Test]
        public void OnEndedCanShowTheNextDialogue()
        {
            Dialogue nextDialogue = NewDialogue("Next");

            DialogueSystem.Show(dialogue, () => Assert.IsTrue(DialogueSystem.Show(nextDialogue)));
            ShowEveryEntry();

            Assert.AreSame(nextDialogue, DialogueSystem.CurrentDialogue);
        }

        [Test]
        public void ADialogueEndedListenerCanShowTheNextDialogue()
        {
            Dialogue nextDialogue = NewDialogue("Next");
            DialogueSystem.DialogueEnded += endedDialogue =>
            {
                if (endedDialogue == dialogue)
                    DialogueSystem.Show(nextDialogue);
            };

            Show();
            ShowEveryEntry();

            Assert.AreSame(nextDialogue, DialogueSystem.CurrentDialogue);
            Assert.AreEqual(1, onEndedCount);
        }

        [Test]
        public void AFreshStartForgetsTheDialogueAndEveryListener()
        {
            Show();

            DialogueSystem.StartFresh();

            AssertNothingIsShowing();
            Assert.Throws<InvalidOperationException>(() => DialogueSystem.Show(dialogue));
            Assert.AreEqual(0, onEndedCount);
            Assert.IsEmpty(cancelledDialogues);
        }

        private bool Show() => DialogueSystem.Show(dialogue, () => onEndedCount++);

        private void ShowEveryEntry()
        {
            for (int i = 0; i < dialogue.dialogueEntries.Count; i++)
                DialogueSystem.ShowNextEntry();
        }

        private static void AssertNothingIsShowing()
        {
            Assert.IsFalse(DialogueSystem.IsShowing);
            Assert.IsNull(DialogueSystem.CurrentDialogue);
            Assert.IsNull(DialogueSystem.CurrentEntry);
            Assert.IsFalse(DialogueSystem.IsLastEntry);
        }
    }
}

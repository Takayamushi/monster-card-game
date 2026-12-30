using NUnit.Framework;
using UnityEngine;
using static SharedEngine.SimpleDialogueSystem.Tests.DialogueTestData;

namespace SharedEngine.SimpleDialogueSystem.Tests
{
    /// <summary>Names and icons with and without a speaker.</summary>
    public class DialogueEntryTests
    {
        [Test]
        public void AnEntryGivesItsSpeakersNameAndIcon()
        {
            DialogueSpeaker dialogueSpeaker = NewSpeaker("Villager");
            dialogueSpeaker.icon = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 1, 1), Vector2.zero);

            var dialogueEntry = new DialogueEntry(dialogueSpeaker, "Hello.");

            Assert.AreEqual("Villager", dialogueEntry.SpeakerName);
            Assert.AreSame(dialogueSpeaker.icon, dialogueEntry.SpeakerIcon);
        }

        [Test]
        public void ASpeakerNeedsNoIcon()
        {
            var dialogueEntry = new DialogueEntry(NewSpeaker("Villager"), "Hello.");

            Assert.IsTrue(dialogueEntry.SpeakerIcon == null);
        }

        [Test]
        public void ANarratorHasAnEmptyNameAndNoIcon()
        {
            var dialogueEntry = new DialogueEntry(null, "Night falls.");

            Assert.AreEqual(string.Empty, dialogueEntry.SpeakerName);
            Assert.IsTrue(dialogueEntry.SpeakerIcon == null);
        }
    }
}

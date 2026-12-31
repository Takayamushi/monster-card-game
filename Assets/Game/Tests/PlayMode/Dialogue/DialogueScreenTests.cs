#if UNITY_EDITOR
using System;
using System.Collections;
using Game.Dialogue.Controller;
using Game.Dialogue.View;
using Game.Interface.Controller;
using Game.Interface.View;
using Game.Tests.SafeArea;
using NUnit.Framework;
using SharedEngine.SimpleDialogueSystem;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using DialogueAsset = SharedEngine.SimpleDialogueSystem.Dialogue;
using Object = UnityEngine.Object;

namespace Game.Dialogue.PlayTests
{
    /// <summary>The dialogue screen in the zone scene, which is loaded by path as it is not in the build.</summary>
    public class DialogueScreenTests
    {
        private const string ScenePath = "Assets/Game/Scenes/Zone.unity";
        private const string FirstLine = "The first line of a dialogue that is long enough to take a while.";
        private const string SecondLine = "The second line.";
        private const float TimeLimitSeconds = 10f;

        private InputTestFixture input;
        private Keyboard keyboard;
        private Mouse mouse;
        private Gamepad gamepad;
        private Touchscreen touchscreen;

        private DialogueController dialogueController;
        private DialogueViewSettings viewSettings;
        private DialogueSpeaker speaker;
        private DialogueAsset dialogue;
        private int endedCount;

        private DialogueView View => dialogueController.DialogueView;

        private VisualElement Root => dialogueController.GetComponent<UIDocument>().rootVisualElement;

        [UnitySetUp]
        public IEnumerator LoadScene()
        {
            input = new InputTestFixture();
            input.Setup();
            keyboard = InputSystem.AddDevice<Keyboard>();
            mouse = InputSystem.AddDevice<Mouse>();
            gamepad = InputSystem.AddDevice<Gamepad>();
            touchscreen = InputSystem.AddDevice<Touchscreen>();
            new InputDeviceTracker().Use(InputDeviceType.Mouse);

            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath,
                new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            dialogueController = Object.FindFirstObjectByType<DialogueController>();
            // Slow enough that no line finishes by itself while a test looks at it.
            viewSettings = ScriptableObject.CreateInstance<DialogueViewSettings>();
            viewSettings.secondsPerLetter = 1f;
            dialogueController.DialogueViewSettings = viewSettings;

            speaker = ScriptableObject.CreateInstance<DialogueSpeaker>();
            speaker.displayName = "Woodcutter";
            dialogue = ScriptableObject.CreateInstance<DialogueAsset>();
            dialogue.dialogueEntries.Add(new DialogueEntry(null, FirstLine));
            dialogue.dialogueEntries.Add(new DialogueEntry(speaker, SecondLine));
            endedCount = 0;
        }

        [TearDown]
        public void Restore()
        {
            DialogueSystem.Cancel();
            SafeAreaTestScreen.UseDevice();
            new InputDeviceTracker().Use(InputDeviceType.Mouse);
            input.TearDown();
        }

        [UnityTest]
        public IEnumerator ADialogueIsReadToItsEndWithTheMouse() => ReadWith(() => mouse.leftButton);

        [UnityTest]
        public IEnumerator ADialogueIsReadToItsEndWithTheKeyboard() => ReadWith(() => keyboard.enterKey);

        [UnityTest]
        public IEnumerator ADialogueIsReadToItsEndWithAGamepad() => ReadWith(() => gamepad.buttonSouth);

        [UnityTest]
        public IEnumerator ADialogueIsReadToItsEndByTouch()
        {
            yield return Open();
            for (var press = 0; press < 4; press++)
            {
                input.BeginTouch(1, new Vector2(10f, 10f), queueEventOnly: true, screen: touchscreen);
                yield return null;
                input.EndTouch(1, new Vector2(10f, 10f), queueEventOnly: true, screen: touchscreen);
                yield return null;
            }

            Assert.That(DialogueSystem.IsShowing, Is.False);
            Assert.That(endedCount, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator ThePressThatOpensADialogueDoesNothingElse()
        {
            Press(keyboard.enterKey);
            Show();
            yield return WaitSeconds(viewSettings.holdSeconds + 0.3f);

            Assert.That(View.ShownLetters, Is.LessThan(FirstLine.Length));
            Assert.That(View.WheelFill, Is.Zero);
            Release(keyboard.enterKey);
        }

        [UnityTest]
        public IEnumerator HoldingSkipsToTheEndOnceAndMustThenBeLetGo()
        {
            yield return Open();

            Press(keyboard.spaceKey);
            yield return WaitUntil(() => !DialogueSystem.IsShowing);

            Assert.That(endedCount, Is.EqualTo(1));
            Assert.That(dialogueController.HoldsInput, Is.True);
            Show();
            yield return WaitSeconds(viewSettings.holdSeconds + 0.3f);
            Assert.That(View.Line, Is.EqualTo(FirstLine), "The same hold does not skip the next dialogue.");
            Release(keyboard.spaceKey);
        }

        [UnityTest]
        public IEnumerator LettingGoStopsSkipping()
        {
            viewSettings.secondsPerSkippedLine = 5f;
            yield return Open();

            Press(keyboard.enterKey);
            yield return WaitUntil(() => View.WheelFill >= 1f);
            Release(keyboard.enterKey);
            yield return null;
            yield return null;

            Assert.That(View.WheelFill, Is.Zero);
            Assert.That(DialogueSystem.IsShowing, Is.True);
        }

        [UnityTest]
        public IEnumerator ANarratorHasNoNameOrPictureAndASpeakerWithoutAPictureKeepsTheName()
        {
            viewSettings.secondsPerLetter = 0f;
            yield return Open();

            Assert.That(View.SpeakerName, Is.Empty);
            Assert.That(View.HasPicture, Is.False);
            Assert.That(View.NextWord, Is.EqualTo("Next"));
            DialogueSystem.ShowNextEntry();
            Assert.That(View.SpeakerName, Is.EqualTo("Woodcutter"));
            Assert.That(View.HasPicture, Is.False);
            Assert.That(View.NextWord, Is.EqualTo("Close"));
        }

        [UnityTest]
        public IEnumerator NextAppearsOnceTheWholeLineIsShown()
        {
            yield return Open();
            Assert.That(View.IsNextShown, Is.False);

            yield return Tap(keyboard.enterKey);

            Assert.That(View.ShownLetters, Is.EqualTo(FirstLine.Length));
            Assert.That(View.IsNextShown, Is.True);
        }

        [UnityTest]
        public IEnumerator TheHintsFollowTheInputUsedLast()
        {
            yield return Open();
            Assert.That(View.HintName, Is.Empty);
            Assert.That(View.SkipLine, Is.EqualTo("Hold to skip"));

            yield return Tap(keyboard.enterKey);
            Assert.That(View.HintName, Is.EqualTo("Enter"));
            Assert.That(View.SkipLine, Is.EqualTo("Hold Enter to skip"));

            Press(gamepad.buttonNorth);
            yield return null;
            yield return null;
            Assert.That(View.HintName, Is.EqualTo("A"));
            Assert.That(View.SkipLine, Is.EqualTo("Hold A to skip"));
            Release(gamepad.buttonNorth);
        }

        /// <summary>The words must stay where they are while their letters appear.</summary>
        [UnityTest]
        public IEnumerator TheTextKeepsItsSizeWhileLettersAppear()
        {
            yield return Open();
            var text = Root.Q<Label>("dialogue-text");
            View.ShowLetters(FirstLine.Length);
            yield return null;
            var whole = text.layout.size;

            for (var letters = 0; letters < FirstLine.Length; letters += 5)
            {
                View.ShowLetters(letters);
                yield return null;
                Assert.That(text.layout.size, Is.EqualTo(whole), $"{letters} letters");
            }
        }

        [UnityTest]
        public IEnumerator ThePanelIsStillThereAfterTheScreensRootIsReplaced()
        {
            var document = dialogueController.GetComponent<UIDocument>();
            document.enabled = false;
            document.enabled = true;
            yield return null;

            yield return Open();

            Assert.That(Root.Q("dialogue-panel"), Is.Not.Null);
        }

        [UnityTest]
        public IEnumerator ThePanelStaysInAPhonesSafeArea()
        {
            SafeAreaTestScreen.UseIPhone();
            yield return Open();
            yield return SafeAreaTestScreen.Settle();

            SafeAreaTestScreen.AssertInside(Root.Q("dialogue-panel"));
            SafeAreaTestScreen.AssertCoversScreen(Root.Q("dialogue"));
        }

        /// <summary>Each line is pressed once to show it whole and once to go on.</summary>
        private IEnumerator ReadWith(Func<ButtonControl> button)
        {
            yield return Open();
            yield return Tap(button());
            Assert.That(View.ShownLetters, Is.EqualTo(FirstLine.Length));
            yield return Tap(button());
            Assert.That(View.Line, Is.EqualTo(SecondLine));
            yield return Tap(button());
            yield return Tap(button());

            Assert.That(DialogueSystem.IsShowing, Is.False);
            Assert.That(View.IsShown, Is.False);
            Assert.That(endedCount, Is.EqualTo(1));
        }

        private IEnumerator Open()
        {
            Show();
            yield return null;
            yield return null;
        }

        private void Show() => Assert.That(DialogueSystem.Show(dialogue, () => endedCount++), Is.True);

        /// <summary>Queued, so that the game sees the press in the next frame.</summary>
        private void Press(ButtonControl button) => input.Press(button, queueEventOnly: true);

        private void Release(ButtonControl button) => input.Release(button, queueEventOnly: true);

        private IEnumerator Tap(ButtonControl button)
        {
            Press(button);
            yield return null;
            Release(button);
            yield return null;
        }

        private static IEnumerator WaitSeconds(float seconds)
        {
            yield return new WaitForSecondsRealtime(seconds);
        }

        private static IEnumerator WaitUntil(Func<bool> isDone)
        {
            var limit = Time.realtimeSinceStartup + TimeLimitSeconds;
            while (!isDone() && Time.realtimeSinceStartup < limit)
                yield return null;
            Assert.That(isDone(), Is.True, "Timed out.");
        }
    }
}
#endif

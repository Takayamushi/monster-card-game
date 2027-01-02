#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using Game.Interface.Controller;
using Game.Interface.View;
using Game.OverworldMenu.Controller;
using Game.Tests.SafeArea;
using Game.Zones.Controller;
using NUnit.Framework;
using SharedEngine.SimpleDialogueSystem;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using DialogueAsset = SharedEngine.SimpleDialogueSystem.Dialogue;
using Object = UnityEngine.Object;

namespace Game.OverworldMenu.PlayTests
{
    /// <summary>
    /// The menu over the zone scene, which needs Game > Add overworld menu to zone and world map scenes to have been
    /// run. The scene is loaded by path, as it is not in the build.
    /// </summary>
    public class OverworldMenuTests
    {
        private const string ScenePath = "Assets/Game/Scenes/Zone.unity";

        private InputTestFixture input;
        private Keyboard keyboard;
        private OverworldMenuController menu;
        private ZoneWalkController walkController;

        private SettingsMenuScreen SettingsScreen => menu.GetComponent<SettingsMenuScreen>();
        private QuitMenuScreen QuitScreen => menu.GetComponent<QuitMenuScreen>();

        [UnitySetUp]
        public IEnumerator LoadScene()
        {
            input = new InputTestFixture();
            input.Setup();
            keyboard = InputSystem.AddDevice<Keyboard>();
            OverworldMenuController.ForgetLastScreen();
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath,
                new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            menu = Object.FindFirstObjectByType<OverworldMenuController>();
            walkController = Object.FindFirstObjectByType<ZoneWalkController>();
        }

        [TearDown]
        public void Restore()
        {
            DialogueSystem.Cancel();
            SafeAreaTestScreen.UseDevice();
            OverworldMenuController.ForgetLastScreen();
            // The last input is remembered between scenes, so other tests would get it.
            new InputDeviceTracker().Use(InputDeviceType.Mouse);
            input.TearDown();
        }

        [UnityTest]
        public IEnumerator TheMenuListsOnlyScreensThatExist()
        {
            Assert.That(menu.IsOpen, Is.False);
            Assert.That(menu.OverworldMenuView.IsShown, Is.False);

            menu.Open();

            Assert.That(menu.ListedScreens.Select(screen => screen.EntryName),
                Is.EqualTo(new[] { "Settings", "Quit game" }));
            Assert.That(menu.ChosenScreen, Is.SameAs(SettingsScreen));
            Assert.That(menu.OverworldMenuView.IsShown, Is.True);
            Assert.That(menu.OverworldMenuView.IsPanelShown, Is.False);
            yield break;
        }

        [UnityTest]
        public IEnumerator TheEscKeyOpensAndClosesTheMenu()
        {
            input.Press(keyboard.escapeKey, queueEventOnly: true);
            yield return null;
            Assert.That(menu.IsOpen, Is.True);
            input.Release(keyboard.escapeKey, queueEventOnly: true);
            yield return null;

            input.Press(keyboard.escapeKey, queueEventOnly: true);
            yield return null;
            Assert.That(menu.IsOpen, Is.False);
        }

        [UnityTest]
        public IEnumerator TheGamepadsMenuButtonOpensAndClosesButBDoesNotOpen()
        {
            menu.Perform(OverworldMenuCommand.Back);
            Assert.That(menu.IsOpen, Is.False);

            menu.Perform(OverworldMenuCommand.Menu);
            Assert.That(menu.IsOpen, Is.True);
            menu.Perform(OverworldMenuCommand.Menu);
            Assert.That(menu.IsOpen, Is.False);

            menu.Perform(OverworldMenuCommand.Menu);
            menu.Perform(OverworldMenuCommand.Back);
            Assert.That(menu.IsOpen, Is.False);
            yield break;
        }

        [UnityTest]
        public IEnumerator NothingWalksWhileTheMenuIsOpen()
        {
            var hero = Object.FindFirstObjectByType<ZoneSceneController>().ZoneView.Hero;
            var start = hero.transform.position;
            menu.Open();

            walkController.Walk(Vector2.up, 0.2f);
            Assert.That(walkController.IsPaused, Is.True);
            Assert.That(hero.transform.position, Is.EqualTo(start));

            menu.Close();
            walkController.Walk(Vector2.up, 0.2f);
            Assert.That(walkController.IsPaused, Is.False);
            Assert.That(hero.transform.position, Is.Not.EqualTo(start));
            yield break;
        }

        [UnityTest]
        public IEnumerator TheMenuStaysShutDuringAConversation()
        {
            var dialogue = ScriptableObject.CreateInstance<DialogueAsset>();
            dialogue.dialogueEntries.Add(new DialogueEntry(null, "A test line."));
            DialogueSystem.Show(dialogue);

            menu.Perform(OverworldMenuCommand.Menu);
            Assert.That(menu.IsOpen, Is.False);
            menu.Open();
            Assert.That(menu.IsOpen, Is.False);

            DialogueSystem.Cancel();
            menu.Open();
            Assert.That(menu.IsOpen, Is.True);
            yield break;
        }

        [UnityTest]
        public IEnumerator SettingsOpensOverTheMenuAndReturnsToItsEntry()
        {
            menu.Perform(OverworldMenuCommand.Menu);
            menu.Perform(OverworldMenuCommand.Confirm);
            Assert.That(SettingsScreen.IsOpen, Is.True);
            Assert.That(menu.OverworldMenuView.IsShown, Is.False);

            SettingsScreen.SettingsController.Back();
            yield return null;

            Assert.That(menu.IsOpen, Is.True);
            Assert.That(menu.OverworldMenuView.IsShown, Is.True);
            Assert.That(menu.ChosenScreen, Is.SameAs(SettingsScreen));
        }

        [UnityTest]
        public IEnumerator TheMenuButtonClosesEverythingFromSettings()
        {
            menu.Open();
            menu.Press(SettingsScreen);

            SettingsScreen.SettingsController.Perform(Game.Settings.Controller.SettingsCommand.LeaveMenus);

            Assert.That(SettingsScreen.IsOpen, Is.False);
            Assert.That(menu.IsOpen, Is.False);
            Assert.That(walkController.IsPaused, Is.False);
            yield break;
        }

        [UnityTest]
        public IEnumerator QuitAsksFirstAndStayReturnsToTheMenu()
        {
            menu.Perform(OverworldMenuCommand.Menu);
            menu.Perform(OverworldMenuCommand.Down);
            menu.Perform(OverworldMenuCommand.Confirm);
            Assert.That(QuitScreen.QuitQuestionView.IsAsking, Is.True);
            Assert.That(QuitScreen.QuitQuestionView.IsStayFocused, Is.True);

            // Keys do nothing to the menu behind the question.
            menu.Perform(OverworldMenuCommand.Up);
            Assert.That(menu.ChosenScreen, Is.SameAs(QuitScreen));

            menu.Perform(OverworldMenuCommand.Confirm);
            Assert.That(QuitScreen.IsOpen, Is.False);
            Assert.That(menu.OverworldMenuView.IsShown, Is.True);
            yield break;
        }

        [UnityTest]
        public IEnumerator PhonesHaveNoQuitEntry()
        {
            QuitScreen.HasQuit = false;

            menu.Open();

            Assert.That(menu.ListedScreens.Select(screen => screen.EntryName), Is.EqualTo(new[] { "Settings" }));
            yield break;
        }

        [UnityTest]
        public IEnumerator AScreenShowsAsSoonAsItIsChosenAndIsEnteredAndLeft()
        {
            var (character, inventory) = AddTestScreens();
            menu.Perform(OverworldMenuCommand.Menu);
            Assert.That(character.IsShown, Is.True);
            Assert.That(menu.OverworldMenuView.IsPanelShown, Is.True);

            menu.Perform(OverworldMenuCommand.Down);
            Assert.That(inventory.IsShown, Is.True);
            Assert.That(character.IsShown, Is.False);

            menu.Perform(OverworldMenuCommand.Right);
            Assert.That(inventory.IsEntered, Is.True);
            menu.Perform(OverworldMenuCommand.Down);
            Assert.That(inventory.LastCommand, Is.EqualTo(OverworldMenuCommand.Down));
            Assert.That(menu.ChosenScreen, Is.SameAs(inventory));

            menu.Perform(OverworldMenuCommand.Escape);
            Assert.That(inventory.IsEntered, Is.False);
            Assert.That(menu.IsOpen, Is.True);
            menu.Perform(OverworldMenuCommand.Escape);
            Assert.That(menu.IsOpen, Is.False);
            Assert.That(inventory.IsShown, Is.False);
            yield break;
        }

        [UnityTest]
        public IEnumerator ShoulderButtonsChangeScreenWithoutGoingBackAndSkipSettings()
        {
            var (character, inventory) = AddTestScreens();
            menu.Open();
            menu.GoIn();

            menu.Perform(OverworldMenuCommand.NextScreen);
            Assert.That(inventory.IsEntered, Is.True);
            Assert.That(character.IsEntered, Is.False);

            menu.Perform(OverworldMenuCommand.NextScreen);
            Assert.That(menu.ChosenScreen, Is.SameAs(inventory));
            menu.Perform(OverworldMenuCommand.PreviousScreen);
            Assert.That(menu.ChosenScreen, Is.SameAs(character));
            yield break;
        }

        [UnityTest]
        public IEnumerator TheRightSideKeepsItsScreenAndTheLastOneIsRemembered()
        {
            var (_, inventory) = AddTestScreens();
            menu.Open();
            menu.Choose(inventory);
            menu.Choose(SettingsScreen);
            Assert.That(inventory.IsShown, Is.True);
            menu.Choose(inventory);
            menu.Close();

            menu.Open();

            Assert.That(menu.ChosenScreen, Is.SameAs(inventory));
            Assert.That(inventory.IsShown, Is.True);
            yield break;
        }

        [UnityTest]
        public IEnumerator KeyNamesAndTheRingFollowTheInputUsedLast()
        {
            var view = menu.OverworldMenuView;
            menu.Open();

            menu.UseInputDevice(InputDeviceType.Keyboard);
            Assert.That(view.OpenHint, Is.EqualTo("Esc"));
            Assert.That(view.IsRingShown, Is.True);

            menu.UseInputDevice(InputDeviceType.Gamepad);
            Assert.That(view.OpenHint, Is.EqualTo("Start"));

            menu.UseInputDevice(InputDeviceType.Mouse);
            Assert.That(view.OpenHint, Is.Empty);

            menu.UseInputDevice(InputDeviceType.Touch);
            Assert.That(view.IsRingShown, Is.False);
            yield break;
        }

        [UnityTest]
        public IEnumerator TheButtonAndTheMenuAreInsideAPhonesSafeArea()
        {
            var view = menu.OverworldMenuView;
            SafeAreaTestScreen.UseIPhone();
            menu.UseInputDevice(InputDeviceType.Touch);
            yield return SafeAreaTestScreen.Settle();
            SafeAreaTestScreen.AssertInside(view.OpenButton);

            menu.Open();
            yield return SafeAreaTestScreen.Settle();

            SafeAreaTestScreen.AssertInside(view.CloseButton);
            SafeAreaTestScreen.AssertInside(view.Entry(0));
            SafeAreaTestScreen.AssertInside(view.Entry(1));
        }

        private (TestPanelScreen character, TestPanelScreen inventory) AddTestScreens()
        {
            var character = AddTestScreen("Character", 0);
            return (character, AddTestScreen("Inventory", 1));
        }

        private TestPanelScreen AddTestScreen(string screenName, int place)
        {
            var screen = menu.gameObject.AddComponent<TestPanelScreen>();
            screen.ScreenName = screenName;
            menu.AddScreen(screen, place);
            return screen;
        }
    }
}
#endif

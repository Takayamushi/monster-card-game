using System.Collections;
using System.Linq;
using Game.Cards;
using Game.Cards.Controller;
using Game.Cards.View;
using Game.Combat.Controller;
using Game.Data;
using Game.EncounterPicker.Controller;
using Game.Interface.Controller;
using Game.Interface.View;
using Game.MainMenu.Controller;
using Game.MainMenu.View;
using Game.Settings.Controller;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace Game.MainMenu.PlayTests
{
    /// <summary>The main menu opens the picker and the deck builder, and asks before quitting.</summary>
    public class MainMenuTests
    {
        private MainMenuController mainMenuController;

        private QuitQuestionView QuitQuestionView => mainMenuController.MainMenuView.QuitQuestionView;
        private DeckBuilderController DeckBuilderController => mainMenuController.DeckBuilderController;

        [UnitySetUp]
        public IEnumerator LoadScene()
        {
            yield return Load("MainMenu");
            mainMenuController = Object.FindFirstObjectByType<MainMenuController>();
            mainMenuController.HasQuit = true;
            mainMenuController.Choose(MainMenuButton.Encounters);
        }

        /// <summary>A saved deck outlives its scene and the run, so other tests would get it.</summary>
        [TearDown]
        public void DeleteTheSavedDeck()
        {
            EncounterPickerDeck.Store.Delete();
            EncounterPickerDeck.Forget();
        }

        /// <summary>The last input is remembered between scenes, so other tests would get it.</summary>
        [TearDown]
        public void RestoreInput() => new InputDeviceTracker().Use(InputDeviceType.Mouse);

        [UnityTest]
        public IEnumerator TheDeckBuilderNamesTheButtonsOfTheInputUsedLast()
        {
            DeckBuilderController.UseInputDevice(InputDeviceType.Gamepad);
            mainMenuController.Press(MainMenuButton.DeckBuilder);
            var deckBuilderView = DeckBuilderController.DeckBuilderView;
            // Read before a frame passes, so that no real device can change it.
            DeckBuilderController.PressCard(deckBuilderView.ShownCards.First().Card);
            Assert.That(deckBuilderView.ShownHints, Is.EqualTo(new[] { "B", "LB", "RB", "A", "X", "RS" }));

            DeckBuilderController.UseInputDevice(InputDeviceType.Keyboard);
            Assert.That(deckBuilderView.ShownHints,
                Is.EqualTo(new[] { "Esc", "Q", "E", "Enter", "Del", "Tab" }));
            Assert.That(deckBuilderView.SwitchText, Is.EqualTo("Go to your deck"));

            DeckBuilderController.Perform(DeckBuilderCommand.SwitchArea);
            Assert.That(deckBuilderView.ShownHints, Is.EqualTo(new[] { "Esc", "Q", "E", "Del", "Tab" }));
            Assert.That(deckBuilderView.SwitchText, Is.EqualTo("Go to the cards"));

            foreach (var inputDeviceType in new[] { InputDeviceType.Mouse, InputDeviceType.Touch })
            {
                DeckBuilderController.UseInputDevice(inputDeviceType);
                Assert.That(deckBuilderView.ShownHints, Is.Empty, inputDeviceType.ToString());
            }

            DeckBuilderController.Back();
            yield break;
        }

        [UnityTest]
        public IEnumerator OnlyTheChosenButtonNamesWhatPressesIt()
        {
            var mainMenuView = mainMenuController.MainMenuView;
            // Read before a frame passes, so that no real device can change it.
            mainMenuController.UseInputDevice(InputDeviceType.Keyboard);
            Assert.That(mainMenuView.HintOn(MainMenuButton.Encounters), Is.EqualTo("Enter"));
            Assert.That(mainMenuView.HintOn(MainMenuButton.DeckBuilder), Is.Empty);

            mainMenuController.UseInputDevice(InputDeviceType.Gamepad);
            mainMenuController.Perform(MainMenuCommand.Down);
            Assert.That(mainMenuView.HintOn(MainMenuButton.Encounters), Is.Empty);
            Assert.That(mainMenuView.HintOn(MainMenuButton.DeckBuilder), Is.EqualTo("A"));

            foreach (var inputDeviceType in new[] { InputDeviceType.Mouse, InputDeviceType.Touch })
            {
                mainMenuController.UseInputDevice(inputDeviceType);
                Assert.That(mainMenuView.HintOn(MainMenuButton.DeckBuilder), Is.Empty, inputDeviceType.ToString());
            }

            yield break;
        }

        [UnityTest]
        public IEnumerator TheHintHidesWhileTheQuitQuestionIsOpen()
        {
            var mainMenuView = mainMenuController.MainMenuView;
            mainMenuController.UseInputDevice(InputDeviceType.Keyboard);

            mainMenuController.Perform(MainMenuCommand.Back);
            Assert.That(mainMenuView.HintOn(MainMenuButton.Encounters), Is.Empty);

            mainMenuController.Perform(MainMenuCommand.Back);
            Assert.That(mainMenuView.HintOn(MainMenuButton.Encounters), Is.EqualTo("Enter"));
            yield break;
        }

        [UnityTest]
        public IEnumerator TheHintHidesWhileTheDeckMessageIsOpen()
        {
            yield return StartWithADeckThatLostACard();
            var mainMenuView = mainMenuController.MainMenuView;
            var chosenButton = mainMenuController.ChosenButton;
            mainMenuController.UseInputDevice(InputDeviceType.Keyboard);
            Assert.That(mainMenuView.HintOn(chosenButton), Is.Empty);

            mainMenuController.Perform(MainMenuCommand.Back);

            Assert.That(mainMenuView.HintOn(chosenButton), Is.EqualTo("Enter"));
        }

        [UnityTest]
        public IEnumerator EveryButtonHasTheSameColour()
        {
            yield return null;
            var root = Object.FindFirstObjectByType<Game.Combat.View.CombatView>().UiDocument.rootVisualElement;

            var colours = new[] { "encounters", "deck-builder", "settings", "quit" }
                .Select(buttonName => root.Q(buttonName).resolvedStyle.backgroundColor);

            Assert.That(colours.Distinct().Count(), Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator BackFromThePickerReturnsWithEncountersChosen()
        {
            mainMenuController.Perform(MainMenuCommand.Press);
            yield return null;
            yield return null;
            var encounterPickerController = Object.FindFirstObjectByType<EncounterPickerController>();
            Assert.That(encounterPickerController.EncounterPickerView.IsBackShown, Is.True);

            encounterPickerController.GoBack();
            yield return null;
            yield return null;

            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("MainMenu"));
            Assert.That(Object.FindFirstObjectByType<MainMenuController>().ChosenButton,
                Is.EqualTo(MainMenuButton.Encounters));
        }

        [UnityTest]
        public IEnumerator ADeckSavedFromTheMenuIsUsedByTheNextFight()
        {
            mainMenuController.Press(MainMenuButton.DeckBuilder);
            yield return null;
            var deckBuilderView = DeckBuilderController.DeckBuilderView;
            deckBuilderView.DeckPanelView.Press(deckBuilderView.DeckPanelView.Targets.Count - 2);
            var chosen = deckBuilderView.ShownCards.Take(3).Select(cardView => cardView.Card).ToList();
            foreach (var card in chosen)
            {
                DeckBuilderController.PressCard(card);
                DeckBuilderController.PressCard(card);
                DeckBuilderController.Perform(DeckBuilderCommand.AddToHand);
            }

            DeckBuilderController.AskToSave();
            deckBuilderView.SaveDialogView.PressFocused();
            Assert.That(DeckBuilderController.IsOpen, Is.False);
            Assert.That(EncounterPickerDeck.Saved.Cards, Is.EquivalentTo(chosen));
            // As after quitting: only the file is left.
            EncounterPickerDeck.Forget();

            yield return Load("Combat");
            var encounter = Object.FindFirstObjectByType<CombatSceneController>().Encounter;
            var piles = encounter.CardsOf(Game.Combat.CombatSide.Player).Piles;
            Assert.That(piles.Hand.Count + piles.Deck.Count, Is.EqualTo(chosen.Count));
        }

        [UnityTest]
        public IEnumerator SaveAsksFirstAndKeepEditingSavesNothing()
        {
            mainMenuController.Press(MainMenuButton.DeckBuilder);
            yield return null;
            var saveDialogView = DeckBuilderController.DeckBuilderView.SaveDialogView;

            // The starter deck keeps to the rules, so Save asks even with nothing changed.
            DeckBuilderController.Perform(DeckBuilderCommand.Save);
            Assert.That(saveDialogView.IsShown, Is.True);
            Assert.That(saveDialogView.IsSaveFocused, Is.True);

            DeckBuilderController.Perform(DeckBuilderCommand.Back);
            Assert.That(saveDialogView.IsShown, Is.False);

            DeckBuilderController.Perform(DeckBuilderCommand.Save);
            DeckBuilderController.Perform(DeckBuilderCommand.Right);
            DeckBuilderController.Perform(DeckBuilderCommand.Save);
            DeckBuilderController.Perform(DeckBuilderCommand.Press);

            Assert.That(saveDialogView.IsShown, Is.False);
            Assert.That(DeckBuilderController.IsOpen, Is.True);
            Assert.That(EncounterPickerDeck.Saved, Is.Null);
            DeckBuilderController.Back();
        }

        [UnityTest]
        public IEnumerator AnotherDeckBuilderTabSelectsItsFirstCard()
        {
            mainMenuController.Press(MainMenuButton.DeckBuilder);
            yield return null;
            var deckBuilderView = DeckBuilderController.DeckBuilderView;

            // Monsters, equipment, abilities and back to all.
            for (var tab = 0; tab < 4; tab++)
            {
                DeckBuilderController.Perform(DeckBuilderCommand.NextFilter);

                Assert.That(deckBuilderView.ShownCards.First().Element.ClassListContains("deck-card--selected"),
                    Is.True);
                Assert.That(deckBuilderView.ShownCards.Count(cardView =>
                    cardView.Element.ClassListContains("deck-card--selected")), Is.EqualTo(1));
            }

            DeckBuilderController.Back();
        }

        [UnityTest]
        public IEnumerator ADeckTheRulesRefuseIsNotAskedAbout()
        {
            mainMenuController.Press(MainMenuButton.DeckBuilder);
            yield return null;
            var view = DeckBuilderController.DeckBuilderView;
            view.DeckPanelView.Press(view.DeckPanelView.Targets.Count - 2);

            DeckBuilderController.Perform(DeckBuilderCommand.Save);

            Assert.That(view.SaveDialogView.IsShown, Is.False);
            DeckBuilderController.Back();
            view.LeaveDialogView.Press(LeaveChoice.Discard);
        }

        [UnityTest]
        public IEnumerator QuitAsksFirstAndStayChangesNothing()
        {
            mainMenuController.Perform(MainMenuCommand.Back);
            Assert.That(QuitQuestionView.IsAsking, Is.True);
            Assert.That(QuitQuestionView.IsStayFocused, Is.True);
            Assert.That(QuitQuestionView.IsLineShown, Is.False);

            mainMenuController.Perform(MainMenuCommand.Down);
            mainMenuController.Press(MainMenuButton.DeckBuilder);
            Assert.That(mainMenuController.ChosenButton, Is.EqualTo(MainMenuButton.Encounters));
            Assert.That(DeckBuilderController.IsOpen, Is.False);

            mainMenuController.Perform(MainMenuCommand.Press);
            Assert.That(QuitQuestionView.IsAsking, Is.False);
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("MainMenu"));
            yield break;
        }

        [UnityTest]
        public IEnumerator KeysDoNothingBehindTheDeckBuilder()
        {
            mainMenuController.Press(MainMenuButton.DeckBuilder);
            yield return null;

            mainMenuController.Perform(MainMenuCommand.Down);
            mainMenuController.Perform(MainMenuCommand.Back);

            Assert.That(mainMenuController.ChosenButton, Is.EqualTo(MainMenuButton.DeckBuilder));
            Assert.That(QuitQuestionView.IsAsking, Is.False);
            DeckBuilderController.Back();
        }

        [UnityTest]
        public IEnumerator SettingsOpensAndReturnsWithItsButtonStillChosen()
        {
            mainMenuController.Press(MainMenuButton.Settings);
            var settingsController = mainMenuController.SettingsController;
            Assert.That(settingsController.IsOpen, Is.True);
            yield return null;

            mainMenuController.Perform(MainMenuCommand.Down);
            settingsController.Perform(SettingsCommand.Back);

            Assert.That(settingsController.IsOpen, Is.False);
            Assert.That(mainMenuController.ChosenButton, Is.EqualTo(MainMenuButton.Settings));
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
                    mainMenuController.Press(MainMenuButton.DeckBuilder);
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
        public IEnumerator LeavingTheDeckBuilderWithChangesAsksFirst()
        {
            mainMenuController.Press(MainMenuButton.DeckBuilder);
            yield return null;
            var view = DeckBuilderController.DeckBuilderView;
            view.DeckPanelView.Press(view.DeckPanelView.Targets.Count - 2);

            DeckBuilderController.Back();
            Assert.That(view.LeaveDialogView.IsShown, Is.True);
            view.LeaveDialogView.Press(LeaveChoice.Save);
            Assert.That(DeckBuilderController.IsOpen, Is.True, "An empty deck cannot be saved.");

            view.LeaveDialogView.Press(LeaveChoice.Discard);
            Assert.That(DeckBuilderController.IsOpen, Is.False);
            Assert.That(EncounterPickerDeck.Saved, Is.Null);
        }

        [UnityTest]
        public IEnumerator WithoutQuitThereIsNoWayToAsk()
        {
            mainMenuController.HasQuit = false;

            for (var step = 0; step < 3; step++)
                mainMenuController.Perform(MainMenuCommand.Down);
            Assert.That(mainMenuController.ChosenButton, Is.EqualTo(MainMenuButton.Settings));
            mainMenuController.Perform(MainMenuCommand.Back);

            Assert.That(mainMenuController.MainMenuView.IsQuitShown, Is.False);
            Assert.That(QuitQuestionView.IsAsking, Is.False);
            yield break;
        }

        [UnityTest]
        public IEnumerator TheBoardHasNoBadgesAndStaysClearOfTheButtons()
        {
            yield return null;
            var combatView = Object.FindFirstObjectByType<Game.Combat.View.CombatView>();
            var root = combatView.UiDocument.rootVisualElement;
            var column = root.Q("column");
            var camera = combatView.BoardCamera.Camera;

            Assert.That(combatView.PieceViews, Is.Not.Empty);
            Assert.That(combatView.PieceBadgeViews, Is.Empty);
            foreach (var pieceView in combatView.PieceViews)
                Assert.That(camera.WorldToViewportPoint(pieceView.transform.position).x,
                    Is.GreaterThan(column.worldBound.xMax / root.worldBound.width));
        }

        [UnityTest]
        public IEnumerator AChangedDeckIsToldOnce()
        {
            yield return StartWithADeckThatLostACard();
            var deckMessageView = mainMenuController.MainMenuView.DeckMessageView;
            Assert.That(deckMessageView.IsShown, Is.True);
            Assert.That(deckMessageView.IsOkFocused, Is.True);
            mainMenuController.Press(MainMenuButton.DeckBuilder);
            Assert.That(DeckBuilderController.IsOpen, Is.False);

            mainMenuController.Perform(MainMenuCommand.Back);

            Assert.That(deckMessageView.IsShown, Is.False);
            Assert.That(QuitQuestionView.IsAsking, Is.False);
            yield return StartAgain();
            Assert.That(mainMenuController.MainMenuView.DeckMessageView.IsShown, Is.False);
        }

        [UnityTest]
        public IEnumerator TheMessageOpensTheDeckBuilder()
        {
            yield return StartWithADeckThatLostACard();

            mainMenuController.Perform(MainMenuCommand.Right);
            mainMenuController.Perform(MainMenuCommand.Press);

            Assert.That(mainMenuController.MainMenuView.DeckMessageView.IsShown, Is.False);
            Assert.That(DeckBuilderController.IsOpen, Is.True);
            Assert.That(EncounterPickerDeck.Changes, Is.Null);
            DeckBuilderController.Back();
        }

        private IEnumerator StartWithADeckThatLostACard()
        {
            var deckFile = DeckFile.Of(EncounterPickerDeck.Next);
            deckFile.cards = deckFile.cards
                .Append(new DeckFileCard { id = "no such card", name = "Gone" })
                .ToArray();
            EncounterPickerDeck.Store.Write(deckFile);
            yield return StartAgain();
        }

        private IEnumerator StartAgain()
        {
            EncounterPickerDeck.Forget();
            yield return Load("MainMenu");
            mainMenuController = Object.FindFirstObjectByType<MainMenuController>();
        }

        private static IEnumerator Load(string sceneName)
        {
            yield return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
            yield return null;
        }
    }
}

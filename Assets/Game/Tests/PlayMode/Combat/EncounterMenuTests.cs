using System.Collections;
using System.Linq;
using Game.Combat.Controller;
using Game.Combat.View;
using Game.Settings;
using Game.Settings.Controller;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Game.Combat.PlayTests
{
    /// <summary>The menu of an Encounter: opening and going back, the fight waiting, Settings and quitting.</summary>
    public class EncounterMenuTests
    {
        private const float TestSpeed = 1000f;
        private const float TimeLimitSeconds = 60f;

        private CombatSceneController combatSceneController;
        private CombatHudController combatHudController;
        private EncounterMenuController encounterMenuController;
        private BoardViewSettings boardViewSettings;
        private float speedBefore;
        private AnimationSpeed chosenSpeedBefore;

        private SettingsController SettingsController => encounterMenuController.SettingsController;
        private EncounterMenuView EncounterMenuView => encounterMenuController.EncounterMenuView;

        [UnitySetUp]
        public IEnumerator LoadScene()
        {
            chosenSpeedBefore = PlayerPreferences.AnimationSpeed;
            PlayerPreferences.AnimationSpeed = AnimationSpeed.Normal;
            yield return SceneManager.LoadSceneAsync("Combat", LoadSceneMode.Single);
            yield return null;
            combatSceneController = Object.FindFirstObjectByType<CombatSceneController>();
            combatHudController = Object.FindFirstObjectByType<CombatHudController>();
            encounterMenuController = Object.FindFirstObjectByType<EncounterMenuController>();
            encounterMenuController.HasQuit = true;
            boardViewSettings = combatSceneController.CombatView.BoardCamera.BoardViewSettings;
            speedBefore = boardViewSettings.playbackSpeed;
            boardViewSettings.playbackSpeed = TestSpeed;
        }

        [TearDown]
        public void RestoreSpeeds()
        {
            boardViewSettings.playbackSpeed = speedBefore;
            PlayerPreferences.AnimationSpeed = chosenSpeedBefore;
        }

        [UnityTest]
        public IEnumerator EscAndTheMenuButtonOpenItAndGoBack()
        {
            combatHudController.Run(CombatCommand.Escape);
            Assert.That(encounterMenuController.IsOpen, Is.True);
            Assert.That(encounterMenuController.ChosenButton, Is.EqualTo(EncounterMenuButton.Settings));

            combatHudController.Run(CombatCommand.Escape);
            Assert.That(encounterMenuController.IsOpen, Is.False);

            combatHudController.Run(CombatCommand.Menu);
            combatHudController.Run(CombatCommand.Menu);
            Assert.That(encounterMenuController.IsOpen, Is.False);
            yield break;
        }

        [UnityTest]
        public IEnumerator EscClosesAnOpenCardFirst()
        {
            yield return PlaceHero();
            var card = combatSceneController.Encounter.CardsOf(CombatSide.Player).Piles.Hand.First();
            combatHudController.PressCard(card.CardNumber);

            combatHudController.Run(CombatCommand.Escape);
            Assert.That(encounterMenuController.IsOpen, Is.False);

            combatHudController.Run(CombatCommand.Escape);
            Assert.That(encounterMenuController.IsOpen, Is.True);
        }

        [UnityTest]
        public IEnumerator TheFightDoesNotReactWhileItIsOpen()
        {
            yield return PlaceHero();
            var round = combatSceneController.Encounter.TurnOrder.Round;
            encounterMenuController.Open();

            combatHudController.Run(CombatCommand.EndTurn);
            combatHudController.Run(CombatCommand.NextCard);

            Assert.That(combatHudController.IsPlayingTurns, Is.False);
            Assert.That(combatSceneController.Encounter.TurnOrder.Round, Is.EqualTo(round));
            Assert.That(combatHudController.CombatHudView.DetailsPanelView.IsShown, Is.False);
        }

        [UnityTest]
        public IEnumerator TheFightWaitsAndGoesOnAfterwards()
        {
            yield return PlaceHero();
            boardViewSettings.playbackSpeed = 1f;
            combatHudController.Run(CombatCommand.EndTurn);
            Assert.That(combatHudController.IsPlayingTurns, Is.True);
            encounterMenuController.Open();
            yield return null;
            var pieceViews = combatSceneController.CombatView.PieceViews;
            var positions = pieceViews.Select(view => view.transform.position).ToList();

            yield return new WaitForSeconds(2f);

            Assert.That(combatHudController.IsPlayingTurns, Is.True);
            Assert.That(pieceViews.Select(view => view.transform.position), Is.EqualTo(positions));
            boardViewSettings.playbackSpeed = TestSpeed;
            encounterMenuController.Close();
            yield return WaitForTurns();
        }

        [UnityTest]
        public IEnumerator SettingsGoesBackOneStepAtATime()
        {
            encounterMenuController.Open();
            encounterMenuController.Press(EncounterMenuButton.Settings);
            Assert.That(SettingsController.IsOpen, Is.True);
            yield return null;

            SettingsController.Perform(SettingsCommand.Back);
            Assert.That(SettingsController.IsOpen, Is.False);
            Assert.That(encounterMenuController.IsOpen, Is.True);
            Assert.That(EncounterMenuView.IsShown, Is.True);

            encounterMenuController.Press(EncounterMenuButton.Settings);
            SettingsController.Perform(SettingsCommand.LeaveMenus);
            Assert.That(encounterMenuController.IsOpen, Is.False);
        }

        [UnityTest]
        public IEnumerator ASpeedChosenDuringAFightAppliesAtOnceAndToTheNextFight()
        {
            var combatView = combatSceneController.CombatView;
            boardViewSettings.playbackSpeed = 1f;

            PlayerPreferences.AnimationSpeed = AnimationSpeed.Fast;

            Assert.That(combatView.ActualPlaybackSpeed, Is.EqualTo(boardViewSettings.fastSpeedMultiplier));
            yield return SceneManager.LoadSceneAsync("Combat", LoadSceneMode.Single);
            yield return null;
            Assert.That(Object.FindFirstObjectByType<CombatSceneController>().CombatView.ActualPlaybackSpeed,
                Is.EqualTo(boardViewSettings.fastSpeedMultiplier));
        }

        [UnityTest]
        public IEnumerator QuittingAsksWithStayChosenAndSaysTheFightIsLost()
        {
            encounterMenuController.Open();
            encounterMenuController.Press(EncounterMenuButton.Quit);
            var quitQuestionView = EncounterMenuView.QuitQuestionView;
            Assert.That(quitQuestionView.IsAsking, Is.True);
            Assert.That(quitQuestionView.IsStayFocused, Is.True);
            Assert.That(quitQuestionView.IsLineShown, Is.True);

            combatHudController.Run(CombatCommand.Confirm);

            Assert.That(quitQuestionView.IsAsking, Is.False);
            Assert.That(encounterMenuController.IsOpen, Is.True);
            yield break;
        }

        [UnityTest]
        public IEnumerator WithoutQuitThereIsOnlySettings()
        {
            encounterMenuController.HasQuit = false;
            encounterMenuController.Open();

            combatHudController.Run(CombatCommand.Down);

            Assert.That(EncounterMenuView.IsQuitShown, Is.False);
            Assert.That(encounterMenuController.ChosenButton, Is.EqualTo(EncounterMenuButton.Settings));
            yield break;
        }

        private IEnumerator PlaceHero()
        {
            Assert.That(combatHudController.TryPerform(new PlaceHeroAction(new Vector2Int(4, 1))), Is.True);
            yield return WaitForTurns();
        }

        private IEnumerator WaitForTurns()
        {
            var deadline = Time.realtimeSinceStartup + TimeLimitSeconds;
            while (combatHudController.IsPlayingTurns && Time.realtimeSinceStartup < deadline)
                yield return null;
            Assert.That(combatHudController.IsPlayingTurns, Is.False);
        }
    }
}

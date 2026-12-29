using Game.Combat.View;
using Game.Interface.Controller;
using Game.Settings.Controller;
using UnityEngine;

namespace Game.Combat.Controller
{
    /// <summary>
    /// Opens and closes the menu of an Encounter. The fight waits while it is open. It opens Settings and asks before
    /// the game is quit.
    /// </summary>
    public class EncounterMenuController : MonoBehaviour
    {
        private const string FightLostLine = "This fight will not be kept.";

        [SerializeField] private CombatSceneController combatSceneController;
        [SerializeField] private CombatHudController combatHudController;
        [SerializeField] private SettingsController settingsController;

        private CombatHudView combatHudView;
        private bool hasQuit;

        public bool IsOpen { get; private set; }
        public EncounterMenuButton ChosenButton { get; private set; }
        public EncounterMenuView EncounterMenuView => combatHudView?.EncounterMenuView;
        public SettingsController SettingsController => settingsController;

        /// <summary>Whether Settings has the keys, so that the fight and this menu leave them alone.</summary>
        public bool HoldsInput => settingsController.HoldsInput;

        /// <summary>Phones and tablets quit in their own way, so they have no Quit game button.</summary>
        public bool HasQuit
        {
            get => hasQuit;
            set
            {
                hasQuit = value;
                EncounterMenuView?.SetQuitShown(value);
                if (!value && ChosenButton == EncounterMenuButton.Quit)
                    Choose(EncounterMenuButton.Settings);
            }
        }

        /// <summary>Set by the scene builder.</summary>
        public void Connect(CombatSceneController sceneController, CombatHudController hudController,
            SettingsController settings)
        {
            combatSceneController = sceneController;
            combatHudController = hudController;
            settingsController = settings;
        }

        /// <summary>Takes over the menu of the interface once it exists.</summary>
        public void Show(CombatHudView hudView)
        {
            combatHudView = hudView;
            var encounterMenuView = hudView.EncounterMenuView;
            encounterMenuView.OpenPressed += Open;
            encounterMenuView.BackPressed += Close;
            encounterMenuView.ButtonPressed += Press;
            encounterMenuView.ButtonPointedAt += Choose;
            encounterMenuView.QuitQuestionView.StayPressed += Stay;
            encounterMenuView.QuitQuestionView.QuitPressed += GameQuit.Quit;
            HasQuit = !Application.isMobilePlatform;
        }

        /// <summary>Does nothing while the question about leaving the fight is on screen.</summary>
        public void Open()
        {
            if (IsOpen || combatHudController.IsAskingToLeave)
                return;
            IsOpen = true;
            combatHudController.CancelDrag();
            combatSceneController.CombatView.IsPlaybackPaused = true;
            combatHudView.BringToFront();
            EncounterMenuView.SetRingShown(!Application.isMobilePlatform);
            Choose(EncounterMenuButton.Settings);
            EncounterMenuView.SetShown(true);
        }

        /// <summary>Back to the fight, from the menu or anything opened from it.</summary>
        public void Close()
        {
            if (!IsOpen)
                return;
            IsOpen = false;
            settingsController.Close();
            EncounterMenuView.QuitQuestionView.Close();
            EncounterMenuView.SetShown(false);
            combatSceneController.CombatView.IsPlaybackPaused = false;
        }

        public void Choose(EncounterMenuButton encounterMenuButton)
        {
            ChosenButton = encounterMenuButton;
            EncounterMenuView.ShowChosen(encounterMenuButton);
        }

        /// <summary>What a press on a button does, for any input.</summary>
        public void Press(EncounterMenuButton encounterMenuButton)
        {
            if (!IsOpen || settingsController.IsOpen || EncounterMenuView.QuitQuestionView.IsAsking)
                return;
            Choose(encounterMenuButton);
            // Each of them takes the place of the menu on screen.
            EncounterMenuView.SetShown(false);
            if (encounterMenuButton == EncounterMenuButton.Settings)
                settingsController.Open(combatSceneController.CombatView.UiDocument.rootVisualElement);
            else
                EncounterMenuView.QuitQuestionView.Ask(combatSceneController.Encounter.IsOver
                    ? null
                    : FightLostLine);
        }

        /// <summary>What a key or gamepad button does while the menu is open.</summary>
        public void Perform(CombatCommand combatCommand)
        {
            // Settings reads its own keys.
            if (!IsOpen || settingsController.IsOpen)
                return;
            if (combatCommand == CombatCommand.Menu)
            {
                Close();
                return;
            }

            var quitQuestionView = EncounterMenuView.QuitQuestionView;
            if (quitQuestionView.IsAsking)
            {
                PerformInQuestion(combatCommand);
                return;
            }

            EncounterMenuView.SetRingShown(true);
            switch (combatCommand)
            {
                case CombatCommand.Up:
                    Choose(EncounterMenuButton.Settings);
                    break;
                case CombatCommand.Down:
                    if (HasQuit)
                        Choose(EncounterMenuButton.Quit);
                    break;
                case CombatCommand.Confirm:
                    Press(ChosenButton);
                    break;
                case CombatCommand.Close:
                case CombatCommand.Escape:
                    Close();
                    break;
            }
        }

        private void PerformInQuestion(CombatCommand combatCommand)
        {
            var quitQuestionView = EncounterMenuView.QuitQuestionView;
            switch (combatCommand)
            {
                case CombatCommand.Left:
                    quitQuestionView.FocusStay();
                    break;
                case CombatCommand.Right:
                    quitQuestionView.FocusQuit();
                    break;
                case CombatCommand.Confirm:
                    quitQuestionView.PressFocused();
                    break;
                case CombatCommand.Close:
                case CombatCommand.Escape:
                    Stay();
                    break;
            }
        }

        private void Stay()
        {
            EncounterMenuView.QuitQuestionView.Close();
            EncounterMenuView.SetShown(true);
        }

        private void ShowAgain()
        {
            if (IsOpen)
                EncounterMenuView.SetShown(true);
        }

        private void OnEnable()
        {
            settingsController.Closed += ShowAgain;
            settingsController.MenusLeft += Close;
            combatSceneController.LineUpStarted += Close;
        }

        private void OnDisable()
        {
            settingsController.Closed -= ShowAgain;
            settingsController.MenusLeft -= Close;
            combatSceneController.LineUpStarted -= Close;
        }
    }
}

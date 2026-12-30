using Game.Cards;
using Game.Cards.Controller;
using Game.Combat;
using Game.Combat.View;
using Game.Data;
using Game.Interface.Controller;
using Game.Interface.View;
using Game.MainMenu.View;
using Game.Settings.Controller;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace Game.MainMenu.Controller
{
    /// <summary>
    /// The main menu: opens what is chosen, asks before quitting and remembers the last button used. The board beside
    /// the buttons is decoration.
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        private const string EncounterPickerSceneName = "EncounterPicker";

        private static MainMenuButton rememberedButton;

        [SerializeField] private CombatView combatView;

        [SerializeField, Tooltip("Whose enemies stand on the board beside the buttons")]
        private EncounterDefinition decorationEncounter;

        [SerializeField] private VisualTreeAsset screenTemplate;
        [SerializeField] private DeckBuilderController deckBuilderController;
        [SerializeField] private SettingsController settingsController;

        private readonly InputDeviceTracker inputDeviceTracker = new InputDeviceTracker();

        /// <summary>The input whose button name is on screen.</summary>
        private InputDeviceType hintDevice;

        private GameSettings settings;
        private bool hasQuit;
        private int deckBuilderClosedFrame = -1;

        public MainMenuView MainMenuView { get; private set; }
        public DeckBuilderController DeckBuilderController => deckBuilderController;
        public SettingsController SettingsController => settingsController;
        public MainMenuButton ChosenButton { get; private set; }

        /// <summary>Phones and tablets quit in their own way, so they have no Quit button.</summary>
        public bool HasQuit
        {
            get => hasQuit;
            set
            {
                hasQuit = value;
                MainMenuView?.SetQuitShown(value);
                if (!value && ChosenButton == MainMenuButton.Quit)
                    Choose(MainMenuButton.Encounters);
            }
        }

        /// <summary>Set by the scene builder.</summary>
        public void Connect(CombatView view, EncounterDefinition decoration, VisualTreeAsset screen,
            DeckBuilderController builderController, SettingsController settingsScreen)
        {
            settingsController = settingsScreen;
            combatView = view;
            decorationEncounter = decoration;
            screenTemplate = screen;
            deckBuilderController = builderController;
        }

        public void Choose(MainMenuButton mainMenuButton)
        {
            ChosenButton = mainMenuButton;
            MainMenuView.ShowChosen(mainMenuButton);
        }

        /// <summary>Notes that this input was used, and shows its button name.</summary>
        public void UseInputDevice(InputDeviceType inputDeviceType)
        {
            inputDeviceTracker.Use(inputDeviceType);
            hintDevice = inputDeviceType;
            MainMenuView?.ShowHint(MainMenuKeys.PressName(hintDevice));
        }

        /// <summary>What a press on a button does, for any input.</summary>
        public void Press(MainMenuButton mainMenuButton)
        {
            if (deckBuilderController.IsOpen || settingsController.IsOpen || MainMenuView.QuitQuestionView.IsAsking
                || MainMenuView.DeckMessageView.IsShown)
                return;
            Choose(mainMenuButton);
            rememberedButton = mainMenuButton;
            switch (mainMenuButton)
            {
                case MainMenuButton.Encounters:
                    SceneManager.LoadScene(EncounterPickerSceneName);
                    break;
                case MainMenuButton.DeckBuilder:
                    deckBuilderController.Open(GameDatabase.Load(), EncounterPickerDeck.Next);
                    break;
                case MainMenuButton.Settings:
                    settingsController.Open(combatView.UiDocument.rootVisualElement);
                    break;
                case MainMenuButton.Quit:
                    AskToQuit();
                    break;
            }
        }

        /// <summary>What a key or gamepad button does.</summary>
        public void Perform(MainMenuCommand command)
        {
            // The deck builder and Settings read their own keys.
            if (command == MainMenuCommand.None || MainMenuView == null || deckBuilderController.IsOpen
                || settingsController.HoldsInput)
                return;
            if (MainMenuView.DeckMessageView.IsShown)
            {
                PerformInDeckMessage(command);
                return;
            }

            var quitQuestionView = MainMenuView.QuitQuestionView;
            if (quitQuestionView.IsAsking)
            {
                PerformInQuestion(command);
                return;
            }

            MainMenuView.SetRingShown(true);
            switch (command)
            {
                case MainMenuCommand.Up:
                    Step(-1);
                    break;
                case MainMenuCommand.Down:
                    Step(1);
                    break;
                case MainMenuCommand.Press:
                    Press(ChosenButton);
                    break;
                case MainMenuCommand.Back:
                    if (HasQuit)
                        AskToQuit();
                    break;
            }
        }

        private void PerformInQuestion(MainMenuCommand command)
        {
            var quitQuestionView = MainMenuView.QuitQuestionView;
            switch (command)
            {
                case MainMenuCommand.Left:
                    quitQuestionView.FocusStay();
                    break;
                case MainMenuCommand.Right:
                    quitQuestionView.FocusQuit();
                    break;
                case MainMenuCommand.Press:
                    quitQuestionView.PressFocused();
                    break;
                case MainMenuCommand.Back:
                    quitQuestionView.Close();
                    break;
            }
        }

        private void PerformInDeckMessage(MainMenuCommand command)
        {
            var deckMessageView = MainMenuView.DeckMessageView;
            switch (command)
            {
                case MainMenuCommand.Left:
                    deckMessageView.FocusOk();
                    break;
                case MainMenuCommand.Right:
                    deckMessageView.FocusDeckBuilder();
                    break;
                case MainMenuCommand.Press:
                    deckMessageView.PressFocused();
                    break;
                case MainMenuCommand.Back:
                    CloseDeckMessage();
                    break;
            }
        }

        private void CloseDeckMessage()
        {
            EncounterPickerDeck.AcceptChanges();
            MainMenuView.DeckMessageView.Close();
        }

        private void OpenDeckBuilderFromMessage()
        {
            CloseDeckMessage();
            Press(MainMenuButton.DeckBuilder);
        }

        private void Start()
        {
            settings = GameDatabase.Load().settings;
            combatView.ShowsBadges = false;
            // Without a deck or a hero, only the enemies are on the board.
            combatView.Show(new Encounter(decorationEncounter, settings));

            MainMenuView = new MainMenuView(combatView.UiDocument.rootVisualElement, screenTemplate,
                !Application.isMobilePlatform);
            MainMenuView.ButtonPressed += Press;
            MainMenuView.ButtonPointedAt += Choose;
            MainMenuView.BoardAreaChanged += FitBoard;
            MainMenuView.QuitQuestionView.StayPressed += MainMenuView.QuitQuestionView.Close;
            MainMenuView.QuitQuestionView.QuitPressed += GameQuit.Quit;
            MainMenuView.DeckMessageView.OkPressed += CloseDeckMessage;
            MainMenuView.DeckMessageView.DeckBuilderPressed += OpenDeckBuilderFromMessage;
            deckBuilderController.Saved += EncounterPickerDeck.Save;
            deckBuilderController.Closed += NoteClosedFrame;

            HasQuit = !Application.isMobilePlatform;
            Choose(rememberedButton);
            inputDeviceTracker.Poll();
            UseInputDevice(inputDeviceTracker.InputDeviceType);
            if (EncounterPickerDeck.Changes != null)
                MainMenuView.DeckMessageView.Show(EncounterPickerDeck.Changes);
        }

        private void OnDestroy()
        {
            if (deckBuilderController == null)
                return;
            deckBuilderController.Saved -= EncounterPickerDeck.Save;
            deckBuilderController.Closed -= NoteClosedFrame;
        }

        private void Update()
        {
            // So that a screen opened from here names the buttons of this input at once.
            inputDeviceTracker.Poll();
            if (hintDevice != inputDeviceTracker.InputDeviceType && !InputDeviceTracker.IsPointerBusy)
                UseInputDevice(inputDeviceTracker.InputDeviceType);
            // The key that closed the deck builder must not also ask to quit.
            if (Time.frameCount != deckBuilderClosedFrame)
                Perform(MainMenuKeys.Read());
        }

        private void Step(int step)
        {
            var last = HasQuit ? MainMenuButton.Quit : MainMenuButton.Settings;
            Choose((MainMenuButton)Mathf.Clamp((int)ChosenButton + step, (int)MainMenuButton.Encounters, (int)last));
        }

        private void AskToQuit() => MainMenuView.QuitQuestionView.Ask();

        private void NoteClosedFrame() => deckBuilderClosedFrame = Time.frameCount;

        private void FitBoard(float leftShare, float rightShare) =>
            combatView.BoardCamera.FitBetween(leftShare, rightShare, settings.gridWidth, settings.gridHeight);

        /// <summary>Entering Play mode can keep static fields, so the last button is dropped then.</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Forget() => rememberedButton = MainMenuButton.Encounters;
    }
}

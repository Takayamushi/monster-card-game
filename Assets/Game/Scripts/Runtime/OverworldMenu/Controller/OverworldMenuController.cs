using System.Collections.Generic;
using System.Linq;
using Game.Interface.Controller;
using Game.Interface.View;
using Game.OverworldMenu.View;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.OverworldMenu.Controller
{
    /// <summary>
    /// The overworld menu: opens and closes it over the world, switches screens with every input and remembers the last
    /// one used. The world stops while it is open.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    [DefaultExecutionOrder(-10)] // Before the world reads the same Esc.
    public class OverworldMenuController : MonoBehaviour
    {
        [SerializeField] private VisualTreeAsset menuTemplate;
        [SerializeField] private VisualTreeAsset entryTemplate;
        [SerializeField] private OverworldMenuWorld overworldMenuWorld;

        [SerializeField, Tooltip("The screens, in the order of the list")]
        private List<OverworldMenuScreen> screens = new List<OverworldMenuScreen>();

        private static string rememberedEntryName;
        private static string rememberedPanelEntryName;

        private readonly InputDeviceTracker inputDeviceTracker = new InputDeviceTracker();

        private List<OverworldMenuScreen> listedScreens = new List<OverworldMenuScreen>();

        /// <summary>The input whose key names are on screen.</summary>
        private InputDeviceType shownDevice;

        /// <summary>The press on the Menu button began when the menu could not open.</summary>
        private bool isPressBlocked;

        public OverworldMenuView OverworldMenuView { get; private set; }
        public bool IsOpen { get; private set; }
        public OverworldMenuScreen ChosenScreen { get; private set; }

        /// <summary>The screen on the right side, or null.</summary>
        public OverworldMenuPanelScreen ShownPanelScreen { get; private set; }

        /// <summary>The keys belong to the screen on the right, not the list.</summary>
        public bool IsInScreen { get; private set; }

        public IReadOnlyList<OverworldMenuScreen> ListedScreens => listedScreens;

        private IEnumerable<OverworldMenuPanelScreen> PanelScreens => listedScreens.OfType<OverworldMenuPanelScreen>();

        private OverworldMenuFullScreen OpenFullScreen =>
            listedScreens.OfType<OverworldMenuFullScreen>().FirstOrDefault(screen => screen.IsOpen || screen.HoldsInput);

        /// <summary>Set by the scene builder.</summary>
        public void Connect(VisualTreeAsset menu, VisualTreeAsset entry, OverworldMenuWorld world,
            IEnumerable<OverworldMenuScreen> menuScreens)
        {
            menuTemplate = menu;
            entryTemplate = entry;
            overworldMenuWorld = world;
            screens = menuScreens.ToList();
        }

        /// <summary>Adds a screen at a place in the list, from the next time the menu opens.</summary>
        public void AddScreen(OverworldMenuScreen screen, int place)
        {
            screens.Insert(place, screen);
            if (screen is OverworldMenuFullScreen fullScreen)
                Follow(fullScreen);
        }

        public void Open()
        {
            if (IsOpen || !overworldMenuWorld.CanOpenMenu)
                return;
            listedScreens = screens.Where(screen => screen.IsAvailable).ToList();
            if (listedScreens.Count == 0)
                return;
            IsOpen = true;
            overworldMenuWorld.SetStopped(true);

            OverworldMenuView.ShowEntries(listedScreens.Select(screen => screen.EntryName).ToList(),
                listedScreens.FindIndex(screen => screen is OverworldMenuFullScreen));
            // The right side starts with the last screen shown, also when a screen without one is chosen.
            var panelScreen = Remembered(PanelScreens, rememberedPanelEntryName);
            if (panelScreen != null)
                ShowPanel(panelScreen);
            Choose(Remembered(listedScreens, rememberedEntryName));
            OverworldMenuView.SetShown(true);
        }

        /// <summary>Back to the world, from the menu or anything opened from it.</summary>
        public void Close()
        {
            if (!IsOpen)
                return;
            // Set first, so that a screen that closes does not bring the menu back.
            IsOpen = false;
            LeaveScreen();
            foreach (var fullScreen in listedScreens.OfType<OverworldMenuFullScreen>())
                fullScreen.Close();
            ClosePanel();
            OverworldMenuView.SetShown(false);
            overworldMenuWorld.SetStopped(false);
        }

        /// <summary>Moves the list to a screen, and shows it on the right if it has something to show there.</summary>
        public void Choose(OverworldMenuScreen screen)
        {
            LeaveScreen();
            ChosenScreen = screen;
            // A question about quitting is no place to come back to.
            if (!(screen is QuitMenuScreen))
                rememberedEntryName = screen.EntryName;
            if (screen is OverworldMenuPanelScreen panelScreen)
            {
                ShowPanel(panelScreen);
                rememberedPanelEntryName = screen.EntryName;
            }

            Refresh();
        }

        /// <summary>What a click or tap on an entry does, and Enter or A on the chosen one.</summary>
        public void Press(OverworldMenuScreen screen)
        {
            if (!IsOpen || OpenFullScreen != null)
                return;
            Choose(screen);
            if (screen is OverworldMenuFullScreen fullScreen)
            {
                // It takes the place of the menu on screen.
                OverworldMenuView.SetShown(false);
                fullScreen.Open(OverworldMenuView.Root);
            }
        }

        /// <summary>Moves the keys into the screen on the right.</summary>
        public void GoIn()
        {
            if (!IsOpen || IsInScreen || ShownPanelScreen == null || OpenFullScreen != null)
                return;
            if (ChosenScreen != ShownPanelScreen)
                Choose(ShownPanelScreen);
            IsInScreen = true;
            ShownPanelScreen.Enter();
            Refresh();
        }

        /// <summary>One step back: from a screen to the list, then from the list to the world.</summary>
        public void Back()
        {
            if (IsInScreen)
            {
                LeaveScreen();
                Refresh();
            }
            else
                Close();
        }

        /// <summary>What a key or gamepad button does, whether the menu is open or not.</summary>
        public void Perform(OverworldMenuCommand command)
        {
            if (command == OverworldMenuCommand.None)
                return;
            if (!IsOpen)
            {
                if (command == OverworldMenuCommand.Menu
                    || command == OverworldMenuCommand.Escape && !overworldMenuWorld.TakesEscape)
                    Open();
                return;
            }

            var fullScreen = OpenFullScreen;
            // Settings reads its own keys, and its Menu button is reported by MenusLeft.
            if (fullScreen != null)
            {
                if (command == OverworldMenuCommand.Menu && !fullScreen.HoldsInput)
                    Close();
                else
                    fullScreen.Perform(command);
                return;
            }

            if (command == OverworldMenuCommand.Menu)
            {
                Close();
                return;
            }

            switch (command)
            {
                case OverworldMenuCommand.Escape:
                case OverworldMenuCommand.Back:
                    Back();
                    return;
                case OverworldMenuCommand.PreviousScreen:
                    StepScreen(-1);
                    return;
                case OverworldMenuCommand.NextScreen:
                    StepScreen(1);
                    return;
            }

            if (IsInScreen)
            {
                ShownPanelScreen.Perform(command);
                return;
            }

            switch (command)
            {
                case OverworldMenuCommand.Up:
                    Step(-1);
                    break;
                case OverworldMenuCommand.Down:
                    Step(1);
                    break;
                case OverworldMenuCommand.Right:
                    // Settings and Quit game open only with a press.
                    if (ChosenScreen is OverworldMenuPanelScreen)
                        GoIn();
                    break;
                case OverworldMenuCommand.Confirm:
                    if (ChosenScreen is OverworldMenuPanelScreen)
                        GoIn();
                    else
                        Press(ChosenScreen);
                    break;
            }
        }

        /// <summary>Notes that this input was used, and shows its key names.</summary>
        public void UseInputDevice(InputDeviceType inputDeviceType)
        {
            inputDeviceTracker.Use(inputDeviceType);
            shownDevice = inputDeviceType;
            Refresh();
        }

        private void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            OverworldMenuView = new OverworldMenuView(root, menuTemplate, entryTemplate);
            OverworldMenuView.OpenPressed += PressOpen;
            OverworldMenuView.ClosePressed += Close;
            OverworldMenuView.BackPressed += Back;
            OverworldMenuView.EntryPressed += PressEntry;
            OverworldMenuView.PanelPressed += GoIn;
            foreach (var fullScreen in screens.OfType<OverworldMenuFullScreen>())
                Follow(fullScreen);
            inputDeviceTracker.Poll();
            UseInputDevice(inputDeviceTracker.InputDeviceType);
        }

        private void OnDisable()
        {
            Close();
            foreach (var fullScreen in screens.OfType<OverworldMenuFullScreen>())
            {
                fullScreen.Closed -= ShowAgain;
                fullScreen.MenusLeft -= Close;
            }

            OverworldMenuView.Remove();
        }

        private void Update()
        {
            inputDeviceTracker.Poll();
            if (shownDevice != inputDeviceTracker.InputDeviceType && !InputDeviceTracker.IsPointerBusy)
                UseInputDevice(inputDeviceTracker.InputDeviceType);

            if (!overworldMenuWorld.CanOpenMenu)
                isPressBlocked = true;
            else if (!InputDeviceTracker.IsPointerBusy)
                isPressBlocked = false;

            Perform(OverworldMenuKeys.Read());
        }

        private void PressOpen()
        {
            // The tap that ended a conversation must not also open the menu.
            if (!isPressBlocked)
                Open();
        }

        private void PressEntry(int place) => Press(listedScreens[place]);

        private void Follow(OverworldMenuFullScreen fullScreen)
        {
            fullScreen.Closed += ShowAgain;
            fullScreen.MenusLeft += Close;
        }

        private void ShowAgain()
        {
            if (IsOpen)
                OverworldMenuView.SetShown(true);
        }

        private void Step(int step)
        {
            var place = Mathf.Clamp(listedScreens.IndexOf(ChosenScreen) + step, 0, listedScreens.Count - 1);
            Choose(listedScreens[place]);
        }

        /// <summary>To the next screen with a right side, without going back to the list.</summary>
        private void StepScreen(int step)
        {
            var panelScreens = PanelScreens.ToList();
            if (panelScreens.Count == 0)
                return;
            var shownPlace = panelScreens.IndexOf(ShownPanelScreen);
            var place = Mathf.Clamp(shownPlace + step, 0, panelScreens.Count - 1);
            // Past an end, a screen that is being used is left as it is.
            if (IsInScreen && place == shownPlace)
                return;
            var wasInScreen = IsInScreen;
            Choose(panelScreens[place]);
            if (wasInScreen)
                GoIn();
        }

        private void LeaveScreen()
        {
            if (!IsInScreen)
                return;
            IsInScreen = false;
            ShownPanelScreen.Leave();
        }

        private void ShowPanel(OverworldMenuPanelScreen panelScreen)
        {
            if (ShownPanelScreen == panelScreen)
                return;
            ClosePanel();
            ShownPanelScreen = panelScreen;
            panelScreen.Show(OverworldMenuView.Panel);
            OverworldMenuView.SetPanelShown(true);
        }

        private void ClosePanel()
        {
            if (ShownPanelScreen != null)
                ShownPanelScreen.Close();
            ShownPanelScreen = null;
            OverworldMenuView.SetPanelShown(false);
        }

        private static TScreen Remembered<TScreen>(IEnumerable<TScreen> candidates, string entryName)
            where TScreen : OverworldMenuScreen =>
            candidates.FirstOrDefault(screen => screen.EntryName == entryName) ?? candidates.FirstOrDefault();

        private void Refresh()
        {
            OverworldMenuView.ShowOpenHint(OverworldMenuKeys.OpenName(shownDevice));
            if (!IsOpen)
                return;
            // The ring marks where the keys are. A finger chooses nothing before it taps.
            OverworldMenuView.ShowChosen(listedScreens.IndexOf(ChosenScreen),
                !IsInScreen && shownDevice != InputDeviceType.Touch);

            if (IsInScreen)
            {
                var pressActionText = ShownPanelScreen.PressActionText;
                OverworldMenuView.ShowKeyNames(
                    (pressActionText == null ? null : OverworldMenuKeys.PressName(shownDevice), pressActionText),
                    (null, null),
                    (PanelScreens.Count() > 1 ? OverworldMenuKeys.OtherScreenName(shownDevice) : null, "Other screen"),
                    (OverworldMenuKeys.BackName(shownDevice), "Back"));
            }
            else
            {
                OverworldMenuView.ShowKeyNames((null, null),
                    (OverworldMenuKeys.ChooseName(shownDevice), "Choose"),
                    (null, null),
                    (OverworldMenuKeys.BackName(shownDevice), "Close"));
            }
        }

        /// <summary>
        /// Opens on the first screen again. Entering Play mode can keep static fields, so it is also done then.
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void ForgetLastScreen()
        {
            rememberedEntryName = null;
            rememberedPanelEntryName = null;
        }
    }
}

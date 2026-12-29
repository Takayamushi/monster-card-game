using System;
using Game.Settings.View;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Settings.Controller
{
    /// <summary>
    /// Opens the Settings screen over the menu that asks for it, moves its cursor and changes what is chosen. A change
    /// works at once and is kept, so there is nothing to save.
    /// </summary>
    public class SettingsController : MonoBehaviour
    {
        private const int WindowWidth = 1280;
        private const int WindowHeight = 720;

        [SerializeField] private VisualTreeAsset settingsTemplate;

        private SettingsRow chosenRow;
        private bool isFullScreen;
        private int openedFrame = -1;
        private int closedFrame = -1;

        /// <summary>The screen was closed.</summary>
        public event Action Closed;

        /// <summary>It was closed by the button that leaves all menus at once.</summary>
        public event Action MenusLeft;

        public bool IsOpen => SettingsView != null;
        public SettingsView SettingsView { get; private set; }
        public SettingsRow ChosenRow => chosenRow;

        /// <summary>
        /// Whether keys belong to this screen: while it is open, and in the frame it closes, so that the key that
        /// closed it does nothing behind it.
        /// </summary>
        public bool HoldsInput => IsOpen || closedFrame == Time.frameCount;

        /// <summary>Set by the scene builder.</summary>
        public void Connect(VisualTreeAsset template) => settingsTemplate = template;

        /// <summary>Shows the screen on top of everything in this root.</summary>
        public void Open(VisualElement root)
        {
            if (IsOpen)
                return;
            openedFrame = Time.frameCount;
            // Phones and tablets are always full screen.
            var isDesktop = !Application.isMobilePlatform;
            SettingsView = new SettingsView(root, settingsTemplate, isDesktop, isDesktop);
            SettingsView.BackPressed += Back;
            SettingsView.SpeedPressed += ChooseSpeed;
            SettingsView.ScreenPressed += ChooseScreen;
            SettingsView.ControlsPressed += ShowControls;
            SettingsView.RowPointedAt += Choose;

            isFullScreen = Screen.fullScreenMode != FullScreenMode.Windowed;
            SettingsView.ShowSpeed(PlayerPreferences.AnimationSpeed);
            SettingsView.ShowScreen(isFullScreen);
            Choose(SettingsRow.AnimationSpeed);
        }

        /// <summary>One step back: from the list of controls to the settings, else closes the screen.</summary>
        public void Back()
        {
            if (!IsOpen)
                return;
            if (SettingsView.ControlsListView.IsShown)
                SettingsView.ShowControls(false);
            else
                Close();
        }

        public void Close()
        {
            if (!IsOpen)
                return;
            SettingsView.Remove();
            SettingsView = null;
            closedFrame = Time.frameCount;
            Closed?.Invoke();
        }

        /// <summary>What a key or gamepad button does.</summary>
        public void Perform(SettingsCommand settingsCommand)
        {
            if (settingsCommand == SettingsCommand.None || !IsOpen)
                return;
            if (settingsCommand == SettingsCommand.LeaveMenus)
            {
                Close();
                MenusLeft?.Invoke();
                return;
            }

            if (settingsCommand == SettingsCommand.Back)
            {
                Back();
                return;
            }

            if (SettingsView.ControlsListView.IsShown)
                return;
            SettingsView.SetRingShown(true);
            switch (settingsCommand)
            {
                case SettingsCommand.Up:
                    Step(-1);
                    break;
                case SettingsCommand.Down:
                    Step(1);
                    break;
                case SettingsCommand.Left:
                    Change(-1);
                    break;
                case SettingsCommand.Right:
                    Change(1);
                    break;
                case SettingsCommand.Press:
                    if (chosenRow == SettingsRow.Controls)
                        ShowControls();
                    break;
            }
        }

        private void Update()
        {
            // The key that opened the screen must not also act on it.
            if (IsOpen && Time.frameCount != openedFrame)
                Perform(SettingsKeys.Read());
        }

        private void Choose(SettingsRow settingsRow)
        {
            chosenRow = settingsRow;
            SettingsView.ShowChosen(settingsRow);
        }

        private void Step(int step)
        {
            var next = (SettingsRow)Mathf.Clamp((int)chosenRow + step, 0, (int)SettingsRow.Controls);
            if (next == SettingsRow.Screen && !SettingsView.HasScreenRow)
                next = (SettingsRow)((int)next + step);
            Choose(next);
        }

        private void Change(int step)
        {
            if (chosenRow == SettingsRow.AnimationSpeed)
                ChooseSpeed((AnimationSpeed)Mathf.Clamp((int)PlayerPreferences.AnimationSpeed + step,
                    (int)AnimationSpeed.Slow, (int)AnimationSpeed.VeryFast));
            else if (chosenRow == SettingsRow.Screen)
                ChooseScreen(step < 0);
        }

        private void ChooseSpeed(AnimationSpeed animationSpeed)
        {
            PlayerPreferences.AnimationSpeed = animationSpeed;
            SettingsView.ShowSpeed(animationSpeed);
        }

        /// <summary>Unity keeps this choice itself.</summary>
        private void ChooseScreen(bool isFullScreenChosen)
        {
            if (isFullScreenChosen == isFullScreen)
                return;
            isFullScreen = isFullScreenChosen;
            if (isFullScreen)
                Screen.SetResolution(Display.main.systemWidth, Display.main.systemHeight,
                    FullScreenMode.FullScreenWindow);
            else
                Screen.SetResolution(WindowWidth, WindowHeight, FullScreenMode.Windowed);
            SettingsView.ShowScreen(isFullScreen);
        }

        private void ShowControls() => SettingsView.ShowControls(true);
    }
}

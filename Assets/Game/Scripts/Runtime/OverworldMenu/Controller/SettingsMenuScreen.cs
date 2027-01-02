using Game.Settings.Controller;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.OverworldMenu.Controller
{
    /// <summary>The Settings entry: opens the shared Settings screen over the menu, which reads its own keys.</summary>
    public class SettingsMenuScreen : OverworldMenuFullScreen
    {
        [SerializeField] private SettingsController settingsController;

        public SettingsController SettingsController => settingsController;

        public override string EntryName => "Settings";

        public override bool IsOpen => settingsController.IsOpen;

        public override bool HoldsInput => settingsController.HoldsInput;

        /// <summary>Set by the scene builder.</summary>
        public void Connect(SettingsController settings) => settingsController = settings;

        public override void Open(VisualElement root) => settingsController.Open(root);

        public override void Close() => settingsController.Close();

        private void OnEnable()
        {
            settingsController.Closed += RaiseClosed;
            settingsController.MenusLeft += RaiseMenusLeft;
        }

        private void OnDisable()
        {
            settingsController.Closed -= RaiseClosed;
            settingsController.MenusLeft -= RaiseMenusLeft;
        }
    }
}

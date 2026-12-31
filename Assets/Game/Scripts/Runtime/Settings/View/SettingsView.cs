using System;
using System.Collections.Generic;
using Game.Interface.View;
using UnityEngine.UIElements;

namespace Game.Settings.View
{
    /// <summary>
    /// The Settings screen over whatever opened it: the rows and their choices, which row the cursor is on, and the
    /// list of controls.
    /// </summary>
    public class SettingsView
    {
        private const string LayerClass = "overlay-layer";
        private const string HiddenClass = "overlay--hidden";
        private const string ChosenRowClass = "settings__row--chosen";
        private const string ChosenChoiceClass = "settings__choice--chosen";

        private readonly VisualElement layer;
        private readonly VisualElement settingsPage;
        private readonly Dictionary<SettingsRow, VisualElement> rows;
        private readonly Dictionary<AnimationSpeed, VisualElement> speedChoices;
        private readonly VisualElement fullScreenChoice;
        private readonly VisualElement windowChoice;

        private SettingsRow chosenRow;
        private bool isRingShown;

        public SettingsView(VisualElement root, VisualTreeAsset settingsTemplate, bool hasScreenRow,
            bool isRingShownAtFirst)
        {
            layer = settingsTemplate.Instantiate();
            layer.AddToClassList(LayerClass);
            root.Add(layer);
            SafeAreaFitter.Fit(layer);
            isRingShown = isRingShownAtFirst;
            settingsPage = layer.Q("settings-page");
            ControlsListView = new ControlsListView(layer);

            rows = new Dictionary<SettingsRow, VisualElement>
            {
                { SettingsRow.AnimationSpeed, layer.Q("animation-speed-row") },
                { SettingsRow.Screen, layer.Q("screen-row") },
                { SettingsRow.Controls, layer.Q("controls-row") }
            };
            speedChoices = new Dictionary<AnimationSpeed, VisualElement>
            {
                { AnimationSpeed.Slow, layer.Q("speed-slow") },
                { AnimationSpeed.Normal, layer.Q("speed-normal") },
                { AnimationSpeed.Fast, layer.Q("speed-fast") },
                { AnimationSpeed.VeryFast, layer.Q("speed-very-fast") }
            };
            fullScreenChoice = layer.Q("full-screen");
            windowChoice = layer.Q("window");
            rows[SettingsRow.Screen].EnableInClassList(HiddenClass, !hasScreenRow);

            foreach (var row in rows)
            {
                var settingsRow = row.Key;
                row.Value.RegisterCallback<PointerEnterEvent>(pointer =>
                {
                    if (pointer.pointerType != PointerType.mouse)
                        return;
                    SetRingShown(true);
                    RowPointedAt?.Invoke(settingsRow);
                });
            }

            foreach (var choice in speedChoices)
            {
                var animationSpeed = choice.Key;
                choice.Value.RegisterCallback<ClickEvent>(click => SpeedPressed?.Invoke(animationSpeed));
            }

            fullScreenChoice.RegisterCallback<ClickEvent>(click => ScreenPressed?.Invoke(true));
            windowChoice.RegisterCallback<ClickEvent>(click => ScreenPressed?.Invoke(false));
            layer.Q("show-controls").RegisterCallback<ClickEvent>(click => ControlsPressed?.Invoke());
            layer.Q("settings-back").RegisterCallback<ClickEvent>(click => BackPressed?.Invoke());
            layer.RegisterCallback<PointerDownEvent>(pointer =>
            {
                if (pointer.button == 1)
                    BackPressed?.Invoke();
                else if (pointer.pointerType == PointerType.touch)
                    SetRingShown(false);
            }, TrickleDown.TrickleDown);
        }

        /// <summary>The Back button or a right click.</summary>
        public event Action BackPressed;

        public event Action<AnimationSpeed> SpeedPressed;

        /// <summary>True for full screen, false for a window.</summary>
        public event Action<bool> ScreenPressed;

        public event Action ControlsPressed;

        /// <summary>The mouse came over a row.</summary>
        public event Action<SettingsRow> RowPointedAt;

        public ControlsListView ControlsListView { get; }

        public bool HasScreenRow => !rows[SettingsRow.Screen].ClassListContains(HiddenClass);

        public void ShowSpeed(AnimationSpeed animationSpeed)
        {
            foreach (var choice in speedChoices)
                choice.Value.EnableInClassList(ChosenChoiceClass, choice.Key == animationSpeed);
        }

        public void ShowScreen(bool isFullScreen)
        {
            fullScreenChoice.EnableInClassList(ChosenChoiceClass, isFullScreen);
            windowChoice.EnableInClassList(ChosenChoiceClass, !isFullScreen);
        }

        public void ShowChosen(SettingsRow settingsRow)
        {
            chosenRow = settingsRow;
            foreach (var row in rows)
                row.Value.EnableInClassList(ChosenRowClass, isRingShown && row.Key == chosenRow);
        }

        public void SetRingShown(bool isShown)
        {
            isRingShown = isShown;
            ShowChosen(chosenRow);
        }

        /// <summary>Shows the list of controls in place of the settings, or the settings again.</summary>
        public void ShowControls(bool isShown)
        {
            settingsPage.EnableInClassList(HiddenClass, isShown);
            ControlsListView.SetShown(isShown);
        }

        public void Remove() => layer.RemoveFromHierarchy();
    }
}

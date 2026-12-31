using System;
using System.Collections.Generic;
using Game.Interface.View;
using UnityEngine.UIElements;

namespace Game.MainMenu.View
{
    /// <summary>The title and the buttons of the main menu, which button is chosen and what presses it.</summary>
    public class MainMenuView
    {
        private const string LayerClass = "main-menu-layer";
        private const string HiddenClass = "main-menu--hidden";
        private const string NarrowClass = "main-menu-layer--narrow";
        private const string FocusedClass = "main-menu__ring--focused";

        /// <summary>Screens narrower than this, such as 4:3, get a narrower column.</summary>
        private const float NarrowAspect = 1.5f;

        /// <summary>The room kept between the board and the buttons or the edge of the screen.</summary>
        private const float BoardMargin = 24f;

        private readonly VisualElement layer;
        private readonly VisualElement column;
        private readonly Dictionary<MainMenuButton, VisualElement> buttons;
        private readonly Dictionary<MainMenuButton, VisualElement> rings;

        private readonly Dictionary<MainMenuButton, InputHint> hints;

        private MainMenuButton chosenButton;
        private string pressName;
        private bool isRingShown;
        private float sideGap;

        public MainMenuView(VisualElement root, VisualTreeAsset screenTemplate, bool isRingShownAtFirst)
        {
            layer = screenTemplate.Instantiate();
            layer.AddToClassList(LayerClass);
            layer.pickingMode = PickingMode.Ignore;
            root.Add(layer);
            column = layer.Q("column");
            isRingShown = isRingShownAtFirst;

            buttons = new Dictionary<MainMenuButton, VisualElement>
            {
                { MainMenuButton.Encounters, layer.Q("encounters") },
                { MainMenuButton.DeckBuilder, layer.Q("deck-builder") },
                { MainMenuButton.Settings, layer.Q("settings") },
                { MainMenuButton.Quit, layer.Q("quit") }
            };
            rings = new Dictionary<MainMenuButton, VisualElement>
            {
                { MainMenuButton.Encounters, layer.Q("encounters-ring") },
                { MainMenuButton.DeckBuilder, layer.Q("deck-builder-ring") },
                { MainMenuButton.Settings, layer.Q("settings-ring") },
                { MainMenuButton.Quit, layer.Q("quit-ring") }
            };
            hints = new Dictionary<MainMenuButton, InputHint>
            {
                { MainMenuButton.Encounters, layer.Q<InputHint>("hint-encounters") },
                { MainMenuButton.DeckBuilder, layer.Q<InputHint>("hint-deck-builder") },
                { MainMenuButton.Settings, layer.Q<InputHint>("hint-settings") },
                { MainMenuButton.Quit, layer.Q<InputHint>("hint-quit") }
            };
            foreach (var button in buttons)
            {
                var mainMenuButton = button.Key;
                button.Value.RegisterCallback<ClickEvent>(click => ButtonPressed?.Invoke(mainMenuButton));
                button.Value.RegisterCallback<PointerEnterEvent>(pointer =>
                {
                    if (pointer.pointerType != PointerType.mouse)
                        return;
                    SetRingShown(true);
                    ButtonPointedAt?.Invoke(mainMenuButton);
                });
            }

            // A finger chooses nothing before it taps, so the ring goes away.
            root.RegisterCallback<PointerDownEvent>(pointer =>
            {
                if (pointer.pointerType == PointerType.touch)
                    SetRingShown(false);
            }, TrickleDown.TrickleDown);
            layer.RegisterCallback<GeometryChangedEvent>(changed => FitToScreen());
            column.RegisterCallback<GeometryChangedEvent>(changed => ReportBoardArea());
            QuitQuestionView = new QuitQuestionView(layer);
            DeckMessageView = new DeckMessageView(layer);
            QuitQuestionView.ShownChanged += RefreshHint;
            DeckMessageView.ShownChanged += RefreshHint;
            SafeAreaFitter.Fit(layer, gaps =>
            {
                sideGap = gaps.Side;
                ReportBoardArea();
            });
        }

        /// <summary>A button was clicked or tapped.</summary>
        public event Action<MainMenuButton> ButtonPressed;

        /// <summary>The mouse came over a button.</summary>
        public event Action<MainMenuButton> ButtonPointedAt;

        /// <summary>
        /// The part of the screen left for the board changed: its left and right edge as shares of the width.
        /// </summary>
        public event Action<float, float> BoardAreaChanged;

        public QuitQuestionView QuitQuestionView { get; }

        public DeckMessageView DeckMessageView { get; }

        public bool IsQuitShown => !rings[MainMenuButton.Quit].ClassListContains(HiddenClass);

        public void SetQuitShown(bool isShown) =>
            rings[MainMenuButton.Quit].EnableInClassList(HiddenClass, !isShown);

        /// <summary>The button name in this button, or empty while it shows none.</summary>
        public string HintOn(MainMenuButton mainMenuButton) => hints[mainMenuButton].ButtonName;

        /// <summary>
        /// Names what presses the chosen button. A null name shows nothing, and so does a question or message over the
        /// menu.
        /// </summary>
        public void ShowHint(string buttonName)
        {
            pressName = buttonName;
            RefreshHint();
        }

        public void ShowChosen(MainMenuButton mainMenuButton)
        {
            chosenButton = mainMenuButton;
            foreach (var ring in rings)
                ring.Value.EnableInClassList(FocusedClass, isRingShown && ring.Key == chosenButton);
            RefreshHint();
        }

        public void SetRingShown(bool isShown)
        {
            isRingShown = isShown;
            ShowChosen(chosenButton);
        }

        private void RefreshHint()
        {
            var isCovered = QuitQuestionView.IsAsking || DeckMessageView.IsShown;
            foreach (var hint in hints)
                hint.Value.ButtonName = !isCovered && hint.Key == chosenButton ? pressName : null;
        }

        private void FitToScreen()
        {
            var size = layer.layout.size;
            if (size.x > 0f && size.y > 0f)
                layer.EnableInClassList(NarrowClass, size.x / size.y < NarrowAspect);
            ReportBoardArea();
        }

        private void ReportBoardArea()
        {
            var width = layer.layout.width;
            if (!(width > 0f) || !(column.layout.width > 0f))
                return;
            BoardAreaChanged?.Invoke((column.layout.xMax + BoardMargin) / width, (width - BoardMargin - sideGap) / width);
        }
    }
}

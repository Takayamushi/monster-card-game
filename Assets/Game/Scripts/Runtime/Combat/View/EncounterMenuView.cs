using System;
using Game.Interface.View;
using UnityEngine.UIElements;

namespace Game.Combat.View
{
    /// <summary>The menu button top right, the menu it opens over the fight and which of its buttons is chosen.</summary>
    public class EncounterMenuView
    {
        private const string HiddenClass = "overlay--hidden";
        private const string FocusedClass = "encounter-menu__ring--focused";

        private readonly VisualElement menu;
        private readonly VisualElement settingsRing;
        private readonly VisualElement quitRing;

        private EncounterMenuButton chosenButton;
        private bool isRingShown;

        internal EncounterMenuView(VisualElement root)
        {
            menu = root.Q("encounter-menu");
            settingsRing = root.Q("menu-settings-ring");
            quitRing = root.Q("menu-quit-ring");
            QuitQuestionView = new QuitQuestionView(root);

            root.Q("encounter-menu-button").RegisterCallback<ClickEvent>(click => OpenPressed?.Invoke());
            root.Q("encounter-menu-back").RegisterCallback<ClickEvent>(click => BackPressed?.Invoke());
            Register(root.Q("menu-settings"), EncounterMenuButton.Settings);
            Register(root.Q("menu-quit"), EncounterMenuButton.Quit);
            menu.RegisterCallback<PointerDownEvent>(pointer =>
            {
                if (pointer.button == 1)
                    BackPressed?.Invoke();
                else if (pointer.pointerType == PointerType.touch)
                    SetRingShown(false);
            }, TrickleDown.TrickleDown);
        }

        /// <summary>The menu button top right.</summary>
        public event Action OpenPressed;

        /// <summary>The Back button or a right click.</summary>
        public event Action BackPressed;

        public event Action<EncounterMenuButton> ButtonPressed;

        /// <summary>The mouse came over a button.</summary>
        public event Action<EncounterMenuButton> ButtonPointedAt;

        public QuitQuestionView QuitQuestionView { get; }

        public bool IsShown => !menu.ClassListContains(HiddenClass);

        public bool IsQuitShown => !quitRing.ClassListContains(HiddenClass);

        public void SetShown(bool isShown) => menu.EnableInClassList(HiddenClass, !isShown);

        public void SetQuitShown(bool isShown) => quitRing.EnableInClassList(HiddenClass, !isShown);

        public void ShowChosen(EncounterMenuButton encounterMenuButton)
        {
            chosenButton = encounterMenuButton;
            settingsRing.EnableInClassList(FocusedClass,
                isRingShown && chosenButton == EncounterMenuButton.Settings);
            quitRing.EnableInClassList(FocusedClass, isRingShown && chosenButton == EncounterMenuButton.Quit);
        }

        public void SetRingShown(bool isShown)
        {
            isRingShown = isShown;
            ShowChosen(chosenButton);
        }

        private void Register(VisualElement button, EncounterMenuButton encounterMenuButton)
        {
            button.RegisterCallback<ClickEvent>(click => ButtonPressed?.Invoke(encounterMenuButton));
            button.RegisterCallback<PointerEnterEvent>(pointer =>
            {
                if (pointer.pointerType != PointerType.mouse)
                    return;
                SetRingShown(true);
                ButtonPointedAt?.Invoke(encounterMenuButton);
            });
        }
    }
}

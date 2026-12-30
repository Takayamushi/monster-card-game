using System;
using System.Linq;
using Game.Combat;
using Game.Combat.Controller;
using Game.Combat.View;
using Game.Data;
using Game.EncounterPicker.View;
using Game.Interface.Controller;
using Game.Interface.View;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace Game.EncounterPicker.Controller
{
    /// <summary>
    /// The Encounter picker: what is picked is shown on the board, and Start sends it to the Combat scene. The choices
    /// are remembered for when the player comes back.
    /// </summary>
    public class EncounterPickerController : MonoBehaviour
    {
        private const string CombatSceneName = "Combat";

        private static string rememberedId;
        private static MonsterLimitChoice rememberedLimit;

        [SerializeField] private CombatView combatView;
        [SerializeField] private VisualTreeAsset screenTemplate;
        [SerializeField] private VisualTreeAsset entryTemplate;
        [SerializeField] private VisualTreeAsset enemyTemplate;

        [SerializeField, Tooltip("The scene Back opens, such as a main menu. Empty hides the button")]
        private string backSceneName = "";

        private readonly InputDeviceTracker inputDeviceTracker = new InputDeviceTracker();

        /// <summary>The input whose button names are on screen.</summary>
        private InputDeviceType hintDevice;

        private EncounterDefinition[] encounterDefinitions;
        private GameSettings settings;

        public EncounterPickerView EncounterPickerView { get; private set; }

        /// <summary>The fight on the board. The player's hero is not on it and no turn has started.</summary>
        public Encounter Preview { get; private set; }

        public int PickedIndex { get; private set; }
        public EncounterDefinition Picked => encounterDefinitions[PickedIndex];
        public MonsterLimitChoice MonsterLimitChoice { get; private set; }

        /// <summary>The limit a fight starts with. Null for the Encounter's own.</summary>
        public int? MonsterLimit => MonsterLimitChoice switch
        {
            MonsterLimitChoice.Fewest => settings.monstersOnGridAtFirst,
            MonsterLimitChoice.Most => settings.monstersOnGridAtEnd,
            _ => null
        };

        /// <summary>The scene Back opens. Empty while there is none, which hides the button.</summary>
        public string BackSceneName
        {
            get => backSceneName;
            set
            {
                backSceneName = value;
                EncounterPickerView?.SetBackShown(CanGoBack);
                ShowHints();
            }
        }

        private bool CanGoBack => !string.IsNullOrEmpty(backSceneName);

        /// <summary>Set by the scene builder.</summary>
        public void Connect(CombatView view, VisualTreeAsset screen, VisualTreeAsset entry, VisualTreeAsset enemy)
        {
            combatView = view;
            screenTemplate = screen;
            entryTemplate = entry;
            enemyTemplate = enemy;
        }

        /// <summary>What a press on an entry does, for any input.</summary>
        public void Pick(int index)
        {
            PickedIndex = Mathf.Clamp(index, 0, encounterDefinitions.Length - 1);
            rememberedId = Picked.id;
            // Without a deck or a hero, only the enemies are on the board.
            Preview = new Encounter(Picked, settings);
            combatView.Show(Preview);
            EncounterPickerView.ShowPicked(PickedIndex, Picked, Preview);
            ShowLimit();
        }

        public void ChooseLimit(MonsterLimitChoice monsterLimitChoice)
        {
            MonsterLimitChoice = monsterLimitChoice;
            rememberedLimit = monsterLimitChoice;
            ShowLimit();
        }

        /// <summary>Notes that this input was used, and shows its button names.</summary>
        public void UseInputDevice(InputDeviceType inputDeviceType)
        {
            inputDeviceTracker.Use(inputDeviceType);
            hintDevice = inputDeviceType;
            ShowHints();
        }

        public void StartFight()
        {
            FightRequest.Send(new FightRequest(Picked, MonsterLimit, returnScene: gameObject.scene.name));
            SceneManager.LoadScene(CombatSceneName);
        }

        /// <summary>Does nothing while there is no scene to go back to.</summary>
        public void GoBack()
        {
            if (CanGoBack)
                SceneManager.LoadScene(backSceneName);
        }

        private void Start()
        {
            var gameDatabase = GameDatabase.Load();
            settings = gameDatabase.settings;
            encounterDefinitions = gameDatabase.encounters
                .OrderBy(encounterDefinition => encounterDefinition.id, StringComparer.Ordinal)
                .ToArray();

            EncounterPickerView = new EncounterPickerView(combatView.UiDocument.rootVisualElement, screenTemplate,
                entryTemplate, enemyTemplate);
            EncounterPickerView.EntryPressed += Pick;
            EncounterPickerView.LimitPressed += ChooseLimit;
            EncounterPickerView.StartPressed += StartFight;
            EncounterPickerView.BackPressed += GoBack;
            EncounterPickerView.BoardAreaChanged += FitBoard;
            EncounterPickerView.SetBackShown(CanGoBack);
            EncounterPickerView.ShowList(encounterDefinitions);
            inputDeviceTracker.Poll();
            UseInputDevice(inputDeviceTracker.InputDeviceType);

            MonsterLimitChoice = rememberedLimit;
            Pick(Array.FindIndex(encounterDefinitions, encounterDefinition => encounterDefinition.id == rememberedId));
        }

        private void Update()
        {
            if (encounterDefinitions == null)
                return;
            inputDeviceTracker.Poll();
            if (hintDevice != inputDeviceTracker.InputDeviceType && !InputDeviceTracker.IsPointerBusy)
                UseInputDevice(inputDeviceTracker.InputDeviceType);
            switch (EncounterPickerKeys.Read())
            {
                case EncounterPickerCommand.Previous:
                    Pick(PickedIndex - 1);
                    break;
                case EncounterPickerCommand.Next:
                    Pick(PickedIndex + 1);
                    break;
                case EncounterPickerCommand.LowerLimit:
                    StepThroughLimits(-1);
                    break;
                case EncounterPickerCommand.HigherLimit:
                    StepThroughLimits(1);
                    break;
                case EncounterPickerCommand.Start:
                    StartFight();
                    break;
                case EncounterPickerCommand.Back:
                    GoBack();
                    break;
            }
        }

        private void ShowHints() => EncounterPickerView?.ShowHints(
            NameOf(EncounterPickerCommand.LowerLimit),
            NameOf(EncounterPickerCommand.HigherLimit),
            CanGoBack ? NameOf(EncounterPickerCommand.Back) : null,
            NameOf(EncounterPickerCommand.Start));

        private string NameOf(EncounterPickerCommand command) => EncounterPickerKeys.Name(command, hintDevice);

        private void StepThroughLimits(int step) => ChooseLimit((MonsterLimitChoice)Mathf.Clamp(
            (int)MonsterLimitChoice + step, (int)MonsterLimitChoice.Usual, (int)MonsterLimitChoice.Most));

        private void ShowLimit() => EncounterPickerView.ShowLimit(MonsterLimitChoice, Picked.playerMonsterLimit,
            settings.monstersOnGridAtFirst, settings.monstersOnGridAtEnd);

        private void FitBoard(float leftShare, float rightShare) =>
            combatView.BoardCamera.FitBetween(leftShare, rightShare, settings.gridWidth, settings.gridHeight);

        /// <summary>Entering Play mode can keep static fields, so the choices are dropped then.</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Forget()
        {
            rememberedId = null;
            rememberedLimit = MonsterLimitChoice.Usual;
        }
    }
}
